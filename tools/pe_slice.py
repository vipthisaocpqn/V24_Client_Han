#!/usr/bin/env python3
"""Small read-only PE disassembler/xref helper used by CLIENT_DEEP_MAP.md."""

from __future__ import annotations

import argparse
import pathlib
import struct

import pefile
from capstone import CS_ARCH_X86, CS_MODE_32, CS_MODE_64, Cs
from capstone.x86_const import X86_OP_IMM, X86_OP_MEM, X86_REG_RIP


def section_for_rva(pe: pefile.PE, rva: int):
    for section in pe.sections:
        start = section.VirtualAddress
        end = start + max(section.Misc_VirtualSize, section.SizeOfRawData)
        if start <= rva < end:
            return section
    return None


def rva_to_raw(pe: pefile.PE, rva: int) -> int | None:
    section = section_for_rva(pe, rva)
    if section is None:
        return rva if rva < pe.OPTIONAL_HEADER.SizeOfHeaders else None
    delta = rva - section.VirtualAddress
    if delta >= section.SizeOfRawData:
        return None
    return section.PointerToRawData + delta


def raw_to_rva(pe: pefile.PE, raw: int) -> int | None:
    for section in pe.sections:
        if section.PointerToRawData <= raw < section.PointerToRawData + section.SizeOfRawData:
            return section.VirtualAddress + raw - section.PointerToRawData
    return raw if raw < pe.OPTIONAL_HEADER.SizeOfHeaders else None


def integer(value: str) -> int:
    return int(value, 0)


def print_disassembly(pe: pefile.PE, data: bytes, rva: int, size: int) -> None:
    raw = rva_to_raw(pe, rva)
    if raw is None:
        raise SystemExit(f"RVA 0x{rva:X} has no bytes in the file")
    mode = CS_MODE_64 if pe.FILE_HEADER.Machine == 0x8664 else CS_MODE_32
    engine = Cs(CS_ARCH_X86, mode)
    engine.skipdata = True
    base = pe.OPTIONAL_HEADER.ImageBase
    for insn in engine.disasm(data[raw : raw + size], base + rva):
        insn_rva = insn.address - base
        insn_raw = rva_to_raw(pe, insn_rva)
        print(
            f"VA=0x{insn.address:08X} RVA=0x{insn_rva:08X} "
            f"RAW=0x{insn_raw:08X}  {insn.bytes.hex(' '):<26} "
            f"{insn.mnemonic:<8} {insn.op_str}"
        )


def executable_ranges(pe: pefile.PE):
    for section in pe.sections:
        if section.Characteristics & 0x20000000:
            yield section.PointerToRawData, section.PointerToRawData + section.SizeOfRawData


def print_xrefs(pe: pefile.PE, data: bytes, target_va: int) -> None:
    if pe.FILE_HEADER.Machine == 0x8664:
        engine = Cs(CS_ARCH_X86, CS_MODE_64)
        engine.detail = True
        base = pe.OPTIONAL_HEADER.ImageBase
        for section in pe.sections:
            if not section.Characteristics & 0x20000000:
                continue
            start = section.PointerToRawData
            end = start + section.SizeOfRawData
            section_va = base + section.VirtualAddress
            for insn in engine.disasm(data[start:end], section_va):
                matched = False
                for operand in insn.operands:
                    if operand.type == X86_OP_MEM and operand.mem.base == X86_REG_RIP:
                        matched = insn.address + insn.size + operand.mem.disp == target_va
                    elif operand.type == X86_OP_IMM:
                        matched = operand.imm == target_va
                    if matched:
                        break
                if not matched:
                    continue
                rva = insn.address - base
                raw = rva_to_raw(pe, rva)
                print(
                    f"rip-relative     VA=0x{insn.address:016X} RVA=0x{rva:08X} "
                    f"RAW=0x{raw:08X}  {insn.bytes.hex(' '):<26} "
                    f"{insn.mnemonic:<8} {insn.op_str}"
                )
        return

    needle = struct.pack("<I", target_va)
    base = pe.OPTIONAL_HEADER.ImageBase
    for start, end in executable_ranges(pe):
        cursor = start
        while True:
            found = data.find(needle, cursor, end)
            if found < 0:
                break
            instruction_raw = found
            kind = "imm32"
            if found >= 2 and data[found - 2 : found] == b"\xff\x15":
                instruction_raw = found - 2
                kind = "call [iat]"
            elif found >= 2 and data[found - 2 : found] == b"\xff\x25":
                instruction_raw = found - 2
                kind = "jmp [iat]"
            elif found >= 1 and data[found - 1] in (0x68, 0xA1, 0xA3, 0xB8, 0xB9, 0xBA, 0xBB, 0xBC, 0xBD, 0xBE, 0xBF):
                instruction_raw = found - 1
                kind = "absolute operand"
            rva = raw_to_rva(pe, instruction_raw)
            if rva is not None:
                context = data[max(0, instruction_raw - 12) : instruction_raw + 18]
                print(
                    f"{kind:<16} VA=0x{base + rva:08X} RVA=0x{rva:08X} "
                    f"RAW=0x{instruction_raw:08X}  {context.hex(' ')}"
                )
            cursor = found + 1


def print_strings(pe: pefile.PE, data: bytes, rva: int, size: int, minimum: int = 3) -> None:
    raw = rva_to_raw(pe, rva)
    if raw is None:
        raise SystemExit(f"RVA 0x{rva:X} has no bytes in the file")
    chunk = data[raw : raw + size]
    base = pe.OPTIONAL_HEADER.ImageBase

    index = 0
    while index < len(chunk):
        start = index
        while index < len(chunk) and (chunk[index] in (9, 10, 13) or 0x20 <= chunk[index] <= 0x7E):
            index += 1
        if index - start >= minimum:
            text = chunk[start:index].decode("ascii", errors="replace")
            print(
                f"ASCII   VA=0x{base + rva + start:08X} RVA=0x{rva + start:08X} "
                f"RAW=0x{raw + start:08X}  {text!r}"
            )
        index = max(index + 1, start + 1)

    index = 0
    while index + minimum * 2 <= len(chunk):
        start = index
        chars = []
        while index + 1 < len(chunk) and chunk[index + 1] == 0 and 0x20 <= chunk[index] <= 0x7E:
            chars.append(chr(chunk[index]))
            index += 2
        if len(chars) >= minimum:
            print(
                f"UTF16LE VA=0x{base + rva + start:08X} RVA=0x{rva + start:08X} "
                f"RAW=0x{raw + start:08X}  {''.join(chars)!r}"
            )
            index += 2
        else:
            index = start + 1


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("path", type=pathlib.Path)
    coordinate = parser.add_mutually_exclusive_group()
    coordinate.add_argument("--va", type=integer)
    coordinate.add_argument("--rva", type=integer)
    coordinate.add_argument("--raw", type=integer)
    parser.add_argument("--size", type=integer, default=0x100)
    parser.add_argument("--xref-va", type=integer)
    parser.add_argument("--strings", action="store_true", help="extract strings instead of disassembly")
    return parser.parse_args()


def main() -> int:
    args = parse_args()
    data = args.path.read_bytes()
    pe = pefile.PE(data=data, fast_load=False)
    if args.xref_va is not None:
        print_xrefs(pe, data, args.xref_va)
        return 0
    if args.va is not None:
        rva = args.va - pe.OPTIONAL_HEADER.ImageBase
    elif args.raw is not None:
        rva = raw_to_rva(pe, args.raw)
        if rva is None:
            raise SystemExit(f"RAW 0x{args.raw:X} is not mapped")
    elif args.rva is not None:
        rva = args.rva
    else:
        rva = pe.OPTIONAL_HEADER.AddressOfEntryPoint
    if args.strings:
        print_strings(pe, data, rva, args.size)
    else:
        print_disassembly(pe, data, rva, args.size)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
