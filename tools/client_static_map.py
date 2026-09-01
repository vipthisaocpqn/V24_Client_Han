#!/usr/bin/env python3
"""Deterministic PE mapper for the YGOnline client and companion DLLs.

The output uses three coordinate systems everywhere:

* VA   - preferred virtual address for the image's preferred ImageBase.
* RVA  - address relative to ImageBase (stable under ASLR).
* RAW  - byte offset in the file on disk.

This is a read-only static-analysis helper.  It does not patch, inject, or run
the target binary.
"""

from __future__ import annotations

import argparse
import datetime as dt
import hashlib
import json
import pathlib
import struct
from typing import Any, Iterable

import pefile
from capstone import CS_ARCH_X86, CS_MODE_32, CS_MODE_64, Cs


NETWORK_SYMBOLS = {
    "WS2_32.dll": {
        "accept",
        "bind",
        "closesocket",
        "connect",
        "gethostbyname",
        "getpeername",
        "getsockname",
        "htons",
        "inet_addr",
        "inet_ntoa",
        "ioctlsocket",
        "listen",
        "ntohs",
        "recv",
        "recvfrom",
        "select",
        "send",
        "sendto",
        "setsockopt",
        "shutdown",
        "socket",
        "WSAAsyncSelect",
        "WSAConnect",
        "WSARecv",
        "WSASend",
        "WSAStartup",
    },
    "KERNEL32.dll": {
        "CreateProcessA",
        "CreateProcessW",
        "ExitProcess",
        "CreateFileW",
        "DeleteFileW",
        "FindResourceW",
        "FlushFileBuffers",
        "GetCommandLineA",
        "GetCommandLineW",
        "GetEnvironmentVariableA",
        "GetEnvironmentVariableW",
        "GetProcAddress",
        "LoadLibraryA",
        "LoadLibraryW",
        "LoadResource",
        "LockResource",
        "SizeofResource",
        "TerminateProcess",
        "WriteFile",
    },
}


def sha256(path: pathlib.Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def section_name(section: pefile.SectionStructure) -> str:
    return section.Name.rstrip(b"\0").decode("ascii", errors="replace")


def raw_to_rva(pe: pefile.PE, raw: int) -> int | None:
    for section in pe.sections:
        start = section.PointerToRawData
        end = start + section.SizeOfRawData
        if start <= raw < end:
            return section.VirtualAddress + raw - start
    if raw < pe.OPTIONAL_HEADER.SizeOfHeaders:
        return raw
    return None


def rva_to_raw(pe: pefile.PE, rva: int) -> int | None:
    for section in pe.sections:
        start = section.VirtualAddress
        end = start + max(section.Misc_VirtualSize, section.SizeOfRawData)
        if start <= rva < end:
            delta = rva - start
            if delta >= section.SizeOfRawData:
                return None
            return section.PointerToRawData + delta
    if rva < pe.OPTIONAL_HEADER.SizeOfHeaders:
        return rva
    return None


def locate_section(pe: pefile.PE, rva: int) -> str | None:
    for section in pe.sections:
        start = section.VirtualAddress
        end = start + max(section.Misc_VirtualSize, section.SizeOfRawData)
        if start <= rva < end:
            return section_name(section)
    return None


def decode_name(value: bytes | None, ordinal: int | None = None) -> str:
    if value:
        return value.decode("ascii", errors="replace")
    return f"ordinal_{ordinal}"


def iter_imports(pe: pefile.PE) -> Iterable[dict[str, Any]]:
    for descriptor in getattr(pe, "DIRECTORY_ENTRY_IMPORT", []):
        dll = descriptor.dll.decode("ascii", errors="replace")
        for imported in descriptor.imports:
            yield {
                "dll": dll,
                "name": decode_name(imported.name, imported.ordinal),
                "iat_va": imported.address,
                "iat_rva": imported.address - pe.OPTIONAL_HEADER.ImageBase,
                "ordinal": imported.ordinal if imported.name is None else None,
            }


def interesting_import(entry: dict[str, Any]) -> bool:
    dll_lower = entry["dll"].lower()
    symbol = entry["name"]
    if dll_lower in {"font.dll", "ddraw.dll", "imm32.dll"}:
        return True
    for dll, symbols in NETWORK_SYMBOLS.items():
        if dll_lower == dll.lower() and symbol in symbols:
            return True
    return False


def executable_ranges(pe: pefile.PE) -> Iterable[tuple[int, int]]:
    image_scn_mem_execute = 0x20000000
    for section in pe.sections:
        if section.Characteristics & image_scn_mem_execute:
            yield section.PointerToRawData, section.PointerToRawData + section.SizeOfRawData


def find_all(data: bytes, needle: bytes, ranges: Iterable[tuple[int, int]]) -> Iterable[int]:
    for start, end in ranges:
        cursor = start
        while True:
            found = data.find(needle, cursor, end)
            if found < 0:
                break
            yield found
            cursor = found + 1


def md_engine(pe: pefile.PE) -> Cs:
    mode = CS_MODE_64 if pe.FILE_HEADER.Machine == 0x8664 else CS_MODE_32
    engine = Cs(CS_ARCH_X86, mode)
    engine.detail = False
    engine.skipdata = True
    return engine


def disasm_window(
    pe: pefile.PE,
    data: bytes,
    raw_center: int,
    before: int = 24,
    after: int = 32,
) -> list[dict[str, Any]]:
    start = max(0, raw_center - before)
    end = min(len(data), raw_center + after)
    start_rva = raw_to_rva(pe, start)
    if start_rva is None:
        return []
    base_va = pe.OPTIONAL_HEADER.ImageBase + start_rva
    records: list[dict[str, Any]] = []
    for insn in md_engine(pe).disasm(data[start:end], base_va):
        insn_rva = insn.address - pe.OPTIONAL_HEADER.ImageBase
        insn_raw = rva_to_raw(pe, insn_rva)
        records.append(
            {
                "va": insn.address,
                "rva": insn_rva,
                "raw": insn_raw,
                "bytes": insn.bytes.hex(" "),
                "mnemonic": insn.mnemonic,
                "operands": insn.op_str,
            }
        )
    return records


def classify_reference(data: bytes, pointer_raw: int) -> tuple[int, str]:
    # pointer_raw points at the imm32 bytes.  Common x86 IAT forms are:
    # FF 15 <iat-va>  call dword ptr [iat]
    # FF 25 <iat-va>  jmp  dword ptr [iat] (import thunk)
    if pointer_raw >= 2:
        prefix = data[pointer_raw - 2 : pointer_raw]
        if prefix == b"\xff\x15":
            return pointer_raw - 2, "call_iat"
        if prefix == b"\xff\x25":
            return pointer_raw - 2, "jmp_iat_thunk"
    return pointer_raw, "pointer_reference"


def import_references(
    pe: pefile.PE,
    data: bytes,
    entry: dict[str, Any],
) -> list[dict[str, Any]]:
    if pe.FILE_HEADER.Machine == 0x8664:
        # PE32+ import thunks use `FF 15 disp32` / `FF 25 disp32`, where the
        # effective IAT address is RIP(next instruction) + signed displacement.
        records: list[dict[str, Any]] = []
        for start, end in executable_ranges(pe):
            cursor = start
            while cursor + 6 <= end:
                prefix = data[cursor : cursor + 2]
                if prefix not in (b"\xff\x15", b"\xff\x25"):
                    cursor += 1
                    continue
                rva = raw_to_rva(pe, cursor)
                if rva is None:
                    cursor += 1
                    continue
                displacement = struct.unpack_from("<i", data, cursor + 2)[0]
                next_va = pe.OPTIONAL_HEADER.ImageBase + rva + 6
                if next_va + displacement == entry["iat_va"]:
                    records.append(
                        {
                            "kind": "call_iat_rip" if prefix == b"\xff\x15" else "jmp_iat_rip",
                            "va": pe.OPTIONAL_HEADER.ImageBase + rva,
                            "rva": rva,
                            "raw": cursor,
                            "window": disasm_window(pe, data, cursor),
                        }
                    )
                cursor += 1
        return records
    needle = struct.pack("<I", entry["iat_va"])
    records: list[dict[str, Any]] = []
    ranges = list(executable_ranges(pe))
    for pointer_raw in find_all(data, needle, ranges):
        instruction_raw, kind = classify_reference(data, pointer_raw)
        rva = raw_to_rva(pe, instruction_raw)
        if rva is None:
            continue
        records.append(
            {
                "kind": kind,
                "va": pe.OPTIONAL_HEADER.ImageBase + rva,
                "rva": rva,
                "raw": instruction_raw,
                "pointer_raw": pointer_raw,
                "section": locate_section(pe, rva),
                "hex": data[instruction_raw : min(len(data), instruction_raw + 6)].hex(" "),
                "context_hex": data[
                    max(0, instruction_raw - 12) : min(len(data), instruction_raw + 18)
                ].hex(" "),
                "disassembly": disasm_window(pe, data, instruction_raw),
            }
        )
    return records


def exports(pe: pefile.PE) -> list[dict[str, Any]]:
    directory = getattr(pe, "DIRECTORY_ENTRY_EXPORT", None)
    if directory is None:
        return []
    result = []
    for symbol in directory.symbols:
        result.append(
            {
                "name": decode_name(symbol.name, symbol.ordinal),
                "ordinal": symbol.ordinal,
                "va": pe.OPTIONAL_HEADER.ImageBase + symbol.address,
                "rva": symbol.address,
                "raw": rva_to_raw(pe, symbol.address),
                "forwarder": symbol.forwarder.decode("ascii", errors="replace")
                if symbol.forwarder
                else None,
            }
        )
    return result


def extract_strings(data: bytes, minimum: int = 5) -> list[dict[str, Any]]:
    result: list[dict[str, Any]] = []

    start = None
    for index, value in enumerate(data + b"\0"):
        printable = value in (9, 10, 13) or 0x20 <= value <= 0x7E
        if printable and start is None:
            start = index
        elif not printable and start is not None:
            if index - start >= minimum:
                text = data[start:index].decode("ascii", errors="replace")
                result.append({"encoding": "ascii", "raw": start, "text": text})
            start = None

    # Conservative UTF-16LE ASCII subset.  It catches filenames, API names and
    # command-line text without treating arbitrary binary words as strings.
    index = 0
    while index + minimum * 2 <= len(data):
        start = index
        chars = []
        while index + 1 < len(data):
            lo, hi = data[index], data[index + 1]
            if hi == 0 and 0x20 <= lo <= 0x7E:
                chars.append(chr(lo))
                index += 2
            else:
                break
        if len(chars) >= minimum:
            result.append({"encoding": "utf16le", "raw": start, "text": "".join(chars)})
            index += 2
        else:
            index = start + 1
    return result


def filtered_strings(
    pe: pefile.PE,
    strings: list[dict[str, Any]],
    patterns: list[str],
) -> list[dict[str, Any]]:
    lowered = [pattern.lower() for pattern in patterns]
    result = []
    for item in strings:
        text_lower = item["text"].lower()
        if not any(pattern in text_lower for pattern in lowered):
            continue
        rva = raw_to_rva(pe, item["raw"])
        enriched = dict(item)
        enriched["rva"] = rva
        enriched["va"] = pe.OPTIONAL_HEADER.ImageBase + rva if rva is not None else None
        enriched["section"] = locate_section(pe, rva) if rva is not None else None
        result.append(enriched)
    return result


def pe_timestamp(value: int) -> str:
    return dt.datetime.fromtimestamp(value, tz=dt.timezone.utc).isoformat()


def analyze(path: pathlib.Path, patterns: list[str]) -> dict[str, Any]:
    data = path.read_bytes()
    pe = pefile.PE(data=data, fast_load=False)
    pe.parse_data_directories()
    imports = list(iter_imports(pe))
    selected = [entry for entry in imports if interesting_import(entry)]
    for entry in selected:
        entry["references"] = import_references(pe, data, entry)

    entry_rva = pe.OPTIONAL_HEADER.AddressOfEntryPoint
    entry_raw = rva_to_raw(pe, entry_rva)
    strings = extract_strings(data)
    return {
        "path": str(path.resolve()),
        "size": len(data),
        "sha256": sha256(path),
        "machine": pe.FILE_HEADER.Machine,
        "timestamp": pe.FILE_HEADER.TimeDateStamp,
        "timestamp_utc": pe_timestamp(pe.FILE_HEADER.TimeDateStamp),
        "image_base": pe.OPTIONAL_HEADER.ImageBase,
        "entry_point": {
            "va": pe.OPTIONAL_HEADER.ImageBase + entry_rva,
            "rva": entry_rva,
            "raw": entry_raw,
            "hex": data[entry_raw : entry_raw + 16].hex(" ") if entry_raw is not None else None,
            "disassembly": disasm_window(pe, data, entry_raw, before=0, after=96)
            if entry_raw is not None
            else [],
        },
        "size_of_image": pe.OPTIONAL_HEADER.SizeOfImage,
        "sections": [
            {
                "name": section_name(section),
                "rva": section.VirtualAddress,
                "virtual_size": section.Misc_VirtualSize,
                "raw": section.PointerToRawData,
                "raw_size": section.SizeOfRawData,
                "characteristics": section.Characteristics,
            }
            for section in pe.sections
        ],
        "imports_count": len(imports),
        "imported_dlls": sorted({entry["dll"] for entry in imports}, key=str.lower),
        "imports": imports,
        "interesting_imports": selected,
        "exports": exports(pe),
        "strings": filtered_strings(pe, strings, patterns),
    }


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("paths", nargs="+", type=pathlib.Path, help="PE file(s) to map")
    parser.add_argument(
        "--pattern",
        action="append",
        default=[],
        help="case-insensitive string substring (repeatable)",
    )
    parser.add_argument("--output", type=pathlib.Path, help="write JSON to this path")
    return parser.parse_args()


def main() -> int:
    args = parse_args()
    patterns = args.pattern or [
        "session",
        "launcher",
        "ygonline",
        "font.dll",
        "imm32.dll",
        "ddraw.dll",
        "LRCodePage",
        "LRLCID",
        "connect",
        "disconnect",
        "login",
        "server",
        "gameguard",
        "s.cfg",
        "webview2",
        "error",
        "127.0.0.1",
        "116.118.44.168",
        "42.96.13.210",
        "8688",
        "1303",
        "5801",
    ]
    payload = {"schema": 1, "files": [analyze(path, patterns) for path in args.paths]}
    text = json.dumps(payload, ensure_ascii=False, indent=2)
    if args.output:
        # Keep generated evidence stable across Windows/Linux checkouts.  The
        # repository audits trailing whitespace, where CRLF can otherwise be
        # reported as a changed carriage return on every generated line.
        with args.output.open("w", encoding="utf-8", newline="\n") as stream:
            stream.write(text + "\n")
    else:
        print(text)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
