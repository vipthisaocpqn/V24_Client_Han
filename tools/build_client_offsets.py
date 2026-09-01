# -*- coding: utf-8 -*-
"""Sinh CLIENT_OFFSETS.csv từ đúng các binary đã reverse.

Mỗi row được chuyển VA -> RVA -> RAW bằng PE section table và trích hex trực tiếp,
nhờ đó tài liệu offset có thể tái kiểm chứng sau này thay vì chép tay.
"""
import csv
import hashlib
import os
import sys

try:
    import pefile
except ImportError:
    sys.path.insert(0, os.path.join(os.path.dirname(__file__), ".analysis-deps"))
    import pefile


ROOT = r"D:\V24 cu\YulgangOnline"
OUT = os.path.join(os.path.dirname(__file__), "CLIENT_OFFSETS.csv")


MODULES = {
    "YGOnline.exe": {
        "path": os.path.join(ROOT, "Client", "YGOnline.exe"),
        "sha256": "45fccb817281e6efb6e0231afcacdb895e3b80bc2e1d261a34a64b8ebd7c9e7f",
        "points": [
            (0x00D26FFB, 16, "PE entry point", "static-disassembly", "EP RVA 0x926FFB"),
            (0x00D26F2D, 5, "CRT call WinMain", "static-disassembly", "call 0x006E6160"),
            (0x006E6160, 16, "WinMain", "static-disassembly", "native client main"),
            (0x006E68B1, 5, "sscanf command line", "static-disassembly", "format has 9 %s"),
            (0x006E687F, 41, "sscanf argument pushes", "static-disassembly", "maps token 1..9 to client globals/local"),
            (0x00ED467C, 28, "argv format string", "static-data", "%s x9"),
            (0x00962277, 48, "required argument gate", "static-disassembly", "checks token 1,2,3,5,6"),
            (0x00964FA0, 16, "create CUT_WSClient", "static-disassembly", "network object startup"),
            (0x009650E1, 5, "call login builder", "static-disassembly", "calls 0x00B46810 after connect"),
            (0x0058ED1D5, 4, "font.dll ordinal-1 IAT slot", "static-import", "load-only import; no code xref"),
            (0x00DFD070, 4, "DirectDrawCreateEx IAT", "static-import", "ddraw proxy is graphics/font path"),
            (0x006E639C, 6, "call DirectDrawCreateEx", "static-disassembly", "calls IAT 0x00DFD070"),
            (0x00B436C0, 16, "CUT_WSClient constructor", "static-disassembly", "LS network class"),
            (0x00B437EA, 8, "initialize LS plain mode", "static-disassembly", "this+0x1591 = 0"),
            (0x00F01D1C, 20, "CUT_WSClient vtable", "static-data", "vfunc +4 -> 0x00B44200"),
            (0x00B44200, 16, "CUT_WSClient Connect wrapper", "static-disassembly", "calls base connect"),
            (0x00B3ECE0, 16, "base socket connect", "static-disassembly", "host/port resolution"),
            (0x00B3EDA6, 6, "call socket", "static-disassembly", "WS2_32!socket"),
            (0x00B3EE63, 6, "call WSAAsyncSelect", "static-disassembly", "message 0x480 mask 0x3F"),
            (0x00B3EED3, 6, "call connect", "static-disassembly", "WS2_32!connect"),
            (0x00B3EF90, 16, "connect success path", "static-disassembly", "sets connected state"),
            (0x00B3F420, 16, "socket receive pump", "static-disassembly", "base recv routine"),
            (0x00B3F464, 16, "FIONREAD query", "static-disassembly", "ioctlsocket"),
            (0x00B3F4AE, 16, "receive chunk", "static-disassembly", "chunk size 0x2000"),
            (0x00B3F730, 16, "socket send queue", "static-disassembly", "base send routine"),
            (0x00B3F7DF, 6, "call send", "static-disassembly", "WS2_32!send"),
            (0x00B44370, 16, "LS frame sender", "static-disassembly", "plain or AA55 mode"),
            (0x00B443E0, 16, "write LS length", "static-disassembly", "writes total_size-4 at frame+2"),
            (0x00B4448F, 20, "AA55 encoded branch", "static-disassembly", "not selected for LS object"),
            (0x00B44553, 5, "enqueue framed send", "static-disassembly", "calls base send queue"),
            (0x00B43AA0, 16, "CUT_WSClient receive callback", "static-disassembly", "feeds dispatcher"),
            (0x00B44590, 16, "LS opcode dispatcher", "static-disassembly", "switch by u16 opcode"),
            (0x00B44820, 14, "dispatch compare 0x8052", "static-disassembly", "optional compatibility reply"),
            (0x00B44895, 52, "parse 0x8052 payload", "static-disassembly", "u16 payload must equal 1"),
            (0x00B448C2, 5, "0x8052 -> request 0x8016", "static-disassembly", "calls 0x00B47070"),
            (0x00B44A90, 16, "handle login reply 0x8001", "static-disassembly", "modern reply parser"),
            (0x00B44E43, 45, "read login mode", "static-disassembly", "final u16 after session string"),
            (0x00B44EBA, 46, "mode=10 state path", "static-disassembly", "calls state dispatcher with 3"),
            (0x00B44930, 16, "login state dispatcher", "static-disassembly", "jump table"),
            (0x00B44A46, 5, "state 3 calls 0x8051 builder", "static-disassembly", "call 0x00B43D00"),
            (0x00B43D00, 16, "build 0x8051", "static-disassembly", "device digest request"),
            (0x00B43DC1, 16, "append opcode 0x8051", "static-disassembly", "packet builder"),
            (0x00B43DDD, 10, "call device fingerprint helper", "static-disassembly", "DL=1, 32-byte output"),
            (0x00B43F45, 8, "send 0x8051", "static-disassembly", "frame total 38 bytes"),
            (0x00969490, 16, "device fingerprint helper", "static-disassembly", "SID plus local system data"),
            (0x00B46810, 16, "build login request 0x8000", "static-disassembly", "true client frame"),
            (0x00B469C3, 5, "append username", "static-disassembly", "length-prefixed string"),
            (0x00B469D3, 5, "append password/token", "static-disassembly", "length-prefixed string"),
            (0x00B469EA, 5, "append argv token 3", "static-disassembly", "normally ASCII 0"),
            (0x00B46A57, 16, "append opcode 0x8000", "static-disassembly", "login packet"),
            (0x00B46B08, 8, "send 0x8000", "static-disassembly", "calls LS frame sender"),
            (0x00B47070, 16, "build request 0x8016", "static-disassembly", "4-byte frame 16 80 00 00"),
            (0x00B470B5, 8, "send request 0x8016", "static-disassembly", "compatibility path"),
            (0x00B45F30, 16, "handle 0x8017", "static-disassembly", "server list parser"),
            (0x00B45D40, 16, "handle 0x8064", "static-disassembly", "GS endpoint parser"),
            (0x00B45DB8, 16, "skip header/read GS IP", "static-disassembly", "length-prefixed string"),
            (0x00B45DC4, 40, "read GS port", "static-disassembly", "u16 after IP"),
            (0x00B45DE9, 16, "GS endpoint storage base", "static-disassembly", "IP destination is CUT_WSClient+0x450"),
            (0x00B45E60, 14, "store GS port", "static-disassembly", "writes parsed u16 to CUT_WSClient+0x4A0"),
            (0x00B45EB8, 36, "enqueue endpoint-ready event", "static-disassembly", "ring slot stride 0x4018; event code 0x439"),
            (0x0079FE68, 36, "main event queue consumer", "static-disassembly", "reads queue count/index globals 0x315B7C4/0x315B7C0"),
            (0x0079FEB8, 35, "dispatch queued client event", "static-disassembly", "looks up handler table 0x314CD50 and calls vfunc+4"),
            (0x00B8A480, 128, "generic event queue writer", "static-disassembly", "same 0x800-slot ring and 0x4018-byte slot layout"),
            (0x008A593E, 11, "font detour target 2", "static-disassembly", "font.dll overwrites first 9 bytes; replaces %d with comma-formatted text"),
            (0x008A5A20, 14, "font detour target 1", "static-disassembly", "font.dll overwrites first 7 bytes; replaces %I64d with comma-formatted text"),
            (0x0094BB9A, 12, "font detour target 3", "static-disassembly", "font.dll overwrites first 5 bytes; changes renderer argument list from %s%m path"),
            (0x009874E3, 8, "font detour target 4", "static-disassembly", "font.dll overwrites all 8 bytes; formats [edi+0x2c] with thousands separators"),
            (0x008A8A50, 16, "UI text renderer variant A", "static-disassembly", "continuation used by hook target 4"),
            (0x008A8B50, 16, "UI text renderer variant B", "static-disassembly", "continuation used by hook targets 1..3"),
            (0x00EC8CC0, 8, "renderer format %s%m", "static-data", "used at detour target 3"),
            (0x00EC8CC8, 8, "renderer format %I64d%m", "static-data", "replaced by detour target 1"),
            (0x00ED0048, 8, "renderer format %d%m", "static-data", "replaced by detour target 2"),
            (0x00DFD7EC, 4, "connect IAT", "static-import", "WS2_32!connect"),
            (0x00DFD7F0, 4, "socket IAT", "static-import", "WS2_32!socket"),
            (0x00DFD84C, 4, "WSAAsyncSelect IAT", "static-import", "WS2_32!WSAAsyncSelect"),
            (0x00DFD87C, 4, "send IAT", "static-import", "WS2_32!send"),
            (0x00DFD884, 4, "recv IAT", "static-import", "WS2_32!recv"),
            (0x00DFD88C, 4, "WSAStartup IAT", "static-import", "WS2_32!WSAStartup"),
            (0x00DFD194, 4, "ExitProcess IAT", "static-import", "KERNEL32!ExitProcess; use API breakpoint to attribute exits"),
            (0x00CFE732, 6, "direct ExitProcess call 1", "static-disassembly", "runtime/CRT termination path; not reached from font CRC worker"),
            (0x00D7F7E9, 6, "direct ExitProcess call 2", "static-disassembly", "runtime/CRT termination path"),
        ],
    },
    "font.dll": {
        "path": os.path.join(ROOT, "Client", "font.dll"),
        "sha256": "0fc2e754517e14242f48fde68acacb85c6f3bb3969634672556cdb0af2deb617",
        "points": [
            (0x100013E0, 16, "CRC32 routine", "static-disassembly", "fopen rb; fread chunks 0x400"),
            (0x1000192E, 5, "CRC Welcome.bmp call", "static-disassembly", "first protected asset"),
            (0x1000194A, 5, "CRC s.cfg call", "static-disassembly", "second protected asset"),
            (0x1000194F, 12, "CRC compare constants", "static-disassembly", "F79A83B8 then 645D8DE0"),
            (0x10001960, 6, "active second CRC branch", "local-state", "currently six-byte NOP"),
            (0x10001A8C, 11, "normal startup Sleep", "static-disassembly", "Sleep(2000), not the CRC failure delay"),
            (0x10001AFD, 82, "inline detour installer 1", "static-disassembly", "VirtualProtect and JMP YGOnline VA 0x008A5A20 -> font 0x10002970"),
            (0x10001B54, 84, "inline detour installer 2", "static-disassembly", "JMP YGOnline VA 0x008A593E -> font 0x100029A0"),
            (0x10001BA8, 87, "inline detour installer 3", "static-disassembly", "JMP YGOnline VA 0x0094BB9A -> font 0x100029D0"),
            (0x10001BF5, 80, "inline detour installer 4", "static-disassembly", "JMP YGOnline VA 0x009874E3 -> font 0x100029F0"),
            (0x10001D2E, 16, "CRC failure path", "static-disassembly", "CreateThread for CRC error"),
            (0x10001D43, 16, "CRC failure Sleep", "static-disassembly", "push 0x1388 = 5000 ms"),
            (0x10001D50, 8, "CRC failure ExitProcess", "static-disassembly", "exit code 0"),
            (0x1000C670, 30, "Welcome.bmp path", "static-data", "ROOT\\Client\\GameGuard\\Welcome.bmp"),
            (0x1000C690, 24, "s.cfg path", "static-data", "ROOT\\datas\\fx\\s.cfg"),
            (0x10002630, 64, "comma formatter", "static-disassembly", "formats signed integer from 0x1000FA14 into text at 0x1000FA20"),
            (0x10002777, 32, "group every three digits", "static-disassembly", "division by 3 and insertion of ASCII comma"),
            (0x1000283E, 24, "restore negative sign", "static-disassembly", "inserts ASCII '-' when source was negative"),
            (0x10002889, 15, "copy formatted result", "static-disassembly", "copies <=32 bytes to global output buffer"),
            (0x10002970, 43, "detour stub 1", "static-disassembly", "format int64 low dword and resume YGOnline 0x008A5A2E"),
            (0x100029A0, 42, "detour stub 2", "static-disassembly", "format int32 and resume YGOnline 0x008A5949"),
            (0x100029D0, 24, "detour stub 3", "static-disassembly", "rewrite renderer arguments and resume YGOnline 0x0094BBA6"),
            (0x100029F0, 44, "detour stub 4", "static-disassembly", "format [edi+0x2c] and resume YGOnline 0x0098752A"),
            (0x10003C40, 64, "signed int to decimal string", "static-disassembly", "helper used by comma formatter"),
            (0x1000FA14, 4, "formatter integer input", "static-data", "written by detour stubs"),
            (0x1000FA20, 32, "formatter text output", "static-data", "comma-formatted NUL-terminated text"),
            (0x10008900, 16, "ordinal 1 export", "static-export", "imported by YGOnline.exe"),
        ],
    },
    "font.dll.bak": {
        "path": os.path.join(ROOT, "Client", "font.dll.bak"),
        "sha256": "1a94bacee0f642e09be30c71585bdd7360729905e9f44e347db5c3e21b4384f8",
        "points": [
            (0x1000194F, 23, "baseline CRC gate", "static-disassembly", "second jne still original"),
        ],
    },
    "YulgangLogin.exe": {
        "path": os.path.join(ROOT, "YulgangLogin.exe"),
        "sha256": "aa4d484d8cadd3f2bdc606dfe9101082b468ae816953fe41be79f867a371937d",
        "points": [
            (0x140015860, 16, "resource extraction function", "static-disassembly", "stages s.cfg"),
            (0x140015943, 32, "FindResourceW resource 500", "static-disassembly", "type 10; id 500"),
            (0x1400159A9, 8, "call LoadResource", "static-disassembly", "resource chain"),
            (0x1400159FF, 8, "call SizeofResource", "static-disassembly", "59392 bytes"),
            (0x140015A14, 8, "call LockResource", "static-disassembly", "resource pointer"),
            (0x140015A67, 12, "reference s.cfg output path", "static-disassembly", "datas\\fx\\s.cfg"),
            (0x140015ABA, 8, "call CreateFileW", "static-disassembly", "CREATE_ALWAYS"),
            (0x140015B45, 16, "WriteFile and FlushFileBuffers", "static-disassembly", "writes resource"),
            (0x140015C80, 16, "s.cfg cleanup function", "static-disassembly", "post-game cleanup"),
            (0x140015D56, 16, "reference cleanup path", "static-disassembly", "same s.cfg path"),
            (0x140015D82, 8, "call DeleteFileW", "static-disassembly", "deletes staged file"),
            (0x1402640F8, 32, "s.cfg UTF-16 string", "static-data", "\\datas\\fx\\s.cfg"),
            (0x140264208, 20, "TokenPassword response key", "static-data", "HTTP LoginService XML field"),
            (0x140264342, 48, "LoginService endpoint path", "static-data", "LoginService.asmx/Login"),
            (0x1402F5478, 16, "RT_RCDATA 500 payload", "static-resource", "MZ; size 0xE800"),
        ],
    },
    ".Launcher.dat": {
        "path": os.path.join(ROOT, ".Launcher.dat"),
        "sha256": "73df70b4ea2bdc8d2f7065ea9febd88df6299ebdc525ee0b91e9bab891f08f54",
        "points": [
            (0x00402050, 32, "managed Main method", "managed-il", "RVA 0x2050; IL code size 0x288; assembles host port 0 1000 user pass"),
            (0x004021D3, 32, "post-launch delay", "managed-il", "IL_0177 log then Thread.Sleep(3000) before optional injection"),
            (0x00402222, 64, "font/imm32 injection calls", "managed-il", "IL_01C6 at RVA 0x2222 and IL_01F1 at RVA 0x224D; results only logged"),
            (0x00402300, 32, "managed InjectDll method", "managed-il", "RVA 0x2300; ASCII path lacks explicit NUL; no wait/exit-code validation"),
            (0x00403B9A, 16, "CLR native entry stub", "static-disassembly", "jumps through mscoree!_CorExeMain"),
        ],
    },
    "ddraw.dll": {
        "path": os.path.join(ROOT, "Client", "ddraw.dll"),
        "sha256": "273b34c267e82301b72e2e16d276f84558fc0464a33df804415b4fe45c616297",
        "points": [
            (0x10034642, 16, "PE entry point", "static-disassembly", "FontMod proxy initialization"),
            (0x10024DD2, 6, "DirectDrawCreateEx export", "static-export", "ordinal 72; YGOnline imports this proxy export"),
            (0x10050000, 4, "AddFontResourceExW IAT", "static-import", "GDI32 font loading; no socket/WinInet imports"),
            (0x10050008, 4, "CreateFontIndirectExW IAT", "static-import", "GDI32 font creation"),
            (0x1005000C, 4, "CreateFontIndirectW IAT", "static-import", "GDI32 font creation"),
            (0x1000619E, 6, "CreateFontIndirectW call A", "static-disassembly", "calls IAT 0x1005000C"),
            (0x100061F3, 6, "CreateFontIndirectW call B", "static-disassembly", "calls IAT 0x1005000C"),
            (0x1005DCE8, 16, "SimSun font name", "static-data", "FontMod substitution input"),
            (0x1005DD2F, 24, "Microsoft YaHei font name", "static-data", "FontMod substitution output"),
            (0x1005DFDC, 32, "FontMod.yaml UTF-16 path", "static-data", "external font replacement configuration"),
        ],
    },
    "Launcher.exe": {
        "path": os.path.join(ROOT, "Launcher.exe"),
        "sha256": "982a2796ea954d9792cb7f0ca0b84289deded4aea25d687b2f363445d77b396f",
        "points": [
            (0x14001A590, 16, "PE entry point", "static-disassembly", "native x64 custom/reconstructed launcher"),
            (0x14001D098, 8, "CreateProcessW IAT", "static-import", "launches child process"),
            (0x14001D608, 8, "socket IAT", "static-import", "WS2_32 socket"),
            (0x14001D610, 8, "connect IAT", "static-import", "WS2_32 connect"),
            (0x1400202D8, 48, "hard-coded web root", "static-data", "http://42.96.13.210/"),
            (0x140020308, 32, "YGOnline.exe UTF-16", "static-data", "client process name"),
            (0x14002F6F8, 32, "hard-coded test host", "static-data", "116.118.44.168"),
            (0x14002F720, 24, "hard-coded test user", "static-data", "testgame1; evidence this is a lab/custom launcher"),
            (0x14002F766, 20, "font.dll UTF-16", "static-data", "optional injection path"),
            (0x14002F778, 24, "imm32.dll UTF-16", "static-data", "optional injection path"),
        ],
    },
    "s.cfg": {
        # Đọc trực tiếp từ RT_RCDATA #500 để map vẫn tái tạo được sau khi
        # native launcher xóa file s.cfg tạm khỏi datas\\fx.
        "path": os.path.join(ROOT, "YulgangLogin.exe"),
        "slice": (0x2ECA78, 0xE800),
        "sha256": "da083f1537f8ceb9f52a00abf1a7baf2acbc1f88d6b7ef83adb9f0c513294ad3",
        "points": [
            (0x0041100A, 16, "PE entry point", "static-disassembly", "incremental-link thunk; PE32 GUI EXE, not a DLL"),
            (0x00411357, 5, "WinMain thunk", "static-disassembly", "jumps to application body 0x00411760"),
            (0x00411760, 32, "application body", "static-disassembly", "only product logic is a warning MessageBoxW"),
            (0x00411786, 14, "warning string setup", "static-disassembly", "title 0x00417B30; body 0x00417B48"),
            (0x004117A2, 6, "call MessageBoxW", "static-disassembly", "MB_ICONINFORMATION; then returns zero"),
            (0x00417B30, 16, "warning title", "static-data", "HKGH.VN"),
            (0x00417B48, 256, "launcher-only warning", "static-data", "asks user to launch through Autoupdate tools"),
            (0x0041B098, 4, "MessageBoxW IAT", "static-import", "only direct product API import"),
        ],
    },
}


def file_hash(path):
    digest = hashlib.sha256()
    with open(path, "rb") as f:
        for block in iter(lambda: f.read(1024 * 1024), b""):
            digest.update(block)
    return digest.hexdigest()


def main():
    rows = []
    for module, spec in MODULES.items():
        path = spec["path"]
        with open(path, "rb") as source:
            data = source.read()
        if "slice" in spec:
            start, size = spec["slice"]
            data = data[start:start + size]
            if len(data) != size:
                raise RuntimeError("%s resource slice is truncated" % module)
        pe = pefile.PE(data=data, fast_load=True)
        image_base = pe.OPTIONAL_HEADER.ImageBase
        sha256 = hashlib.sha256(data).hexdigest()
        expected_sha256 = spec.get("sha256")
        if expected_sha256 and sha256.lower() != expected_sha256.lower():
            raise RuntimeError(
                "%s changed: sha256=%s expected=%s" %
                (module, sha256, expected_sha256))
        for va, size, symbol, evidence, notes in spec["points"]:
            rva = va - image_base
            raw = pe.get_offset_from_rva(rva)
            data = pe.__data__[raw:raw + size]
            rows.append({
                "module": module,
                "sha256": sha256,
                "symbol": symbol,
                "va": "0x%08X" % va if va <= 0xFFFFFFFF else "0x%X" % va,
                "rva": "0x%08X" % rva,
                "raw": "0x%08X" % raw,
                "size": size,
                "hex": data.hex(" "),
                "evidence": evidence,
                "notes": notes,
            })
    with open(OUT, "w", newline="", encoding="utf-8-sig") as f:
        writer = csv.DictWriter(f, fieldnames=list(rows[0]))
        writer.writeheader()
        writer.writerows(rows)
    print("Wrote %s rows=%d" % (OUT, len(rows)))


if __name__ == "__main__":
    main()
