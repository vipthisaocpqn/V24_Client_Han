# -*- coding: utf-8 -*-
"""Tim expected CRC constants trong font.dll:
- xref toi 2 string path (Welcome.bmp, s.cfg) trong .text
- disasm vung quanh xref -> thay cmp/mov imm32 (expected CRC)
- so sanh voi CRC32 thuc te cua file hien tai
"""
import os
import struct
import sys
import zlib

sys.path.insert(0, r"d:\V24 cu\Truyen_ky\V24_China\tools\.analysis-deps")
import pefile
from capstone import CS_ARCH_X86, CS_MODE_32, Cs

DLL = r"D:\V24 cu\YulgangOnline\Client\font.dll"
CLIENT = r"D:\V24 cu\YulgangOnline\Client"

TARGETS = {
    # font.dll: GetModuleFileNameA(tự nó) → cắt 2 cấp (font.dll → Client → ROOT) → append chuỗi
    # `\Client\GameGuard\Welcome.bmp` / `\datas\fx\s.cfg` → cả 2 đều TÍNH TỪ GAME ROOT
    # (RE xác nhận: find_last_of("\\/") ×2 — sửa từ bản cũ check sai Client\datas\fx)
    "Welcome.bmp": os.path.join(CLIENT, "GameGuard", "Welcome.bmp"),
    "s.cfg": os.path.join(os.path.dirname(CLIENT), "datas", "fx", "s.cfg"),
}

pe = pefile.PE(DLL)
base = pe.OPTIONAL_HEADER.ImageBase
raw_dll = open(DLL, "rb").read()

# tim offset + VA cua 2 string
strs = {}
for name, pat in [("Welcome.bmp", b"\\Client\\GameGuard\\Welcome.bmp\x00"),
                  ("s.cfg", b"\\datas\\fx\\s.cfg\x00")]:
    off = raw_dll.find(pat)
    rva = off  # se chinh bang sec; tim section chua off
    for s in pe.sections:
        if s.PointerToRawData <= off < s.PointerToRawData + s.SizeOfRawData:
            rva = s.VirtualAddress + (off - s.PointerToRawData)
            break
    strs[name] = (off, base + rva)
    print("%-12s raw=0x%06X VA=0x%08X" % (name, off, base + rva))

text = None
for s in pe.sections:
    if b".text" in s.Name:
        text = s
assert text
code = raw_dll[text.PointerToRawData:text.PointerToRawData + text.SizeOfRawData]
text_va = base + text.VirtualAddress

md = Cs(CS_ARCH_X86, CS_MODE_32)
md.detail = False

# disasm toan bo .text 1 lan, luu instructions (kha nho: ~60KB code)
insns = list(md.disasm(code, text_va))
print("instructions: %d" % len(insns))

for name, (off, va) in strs.items():
    print("\n=== XREF to %s (VA 0x%08X) ===" % (name, va))
    for i, ins in enumerate(insns):
        if ("0x%x" % va) in ins.op_str:
            lo = max(0, i - 12)
            hi = min(len(insns), i + 40)
            for j in range(lo, hi):
                t = insns[j]
                mark = " >>>" if j == i else "    "
                print("%s 0x%08X  %-24s %s %s" % (mark, t.address, t.bytes.hex(), t.mnemonic, t.op_str))
            break

# CRC thuc te cua file hien tai
print("\n=== FILE HIEN TAI ===")
for name, p in TARGETS.items():
    if os.path.isfile(p):
        b = open(p, "rb").read()
        print("%-12s size=%-9d crc32=%08X" % (name, len(b), zlib.crc32(b) & 0xFFFFFFFF))
    else:
        print("%-12s *** KHONG TON TAI *** (%s)" % (name, p))

# Tim cac cmp/mov imm32 trong vung sau xref (ung vien expected CRC)
print("\n=== IMM32 candidates sau tung xref (dang cmp reg, imm / mov reg, imm) ===")
for name, (off, va) in strs.items():
    idx = None
    for i, ins in enumerate(insns):
        if ("0x%x" % va) in ins.op_str:
            idx = i
            break
    if idx is None:
        continue
    cands = []
    for j in range(idx, min(len(insns), idx + 80)):
        t = insns[j]
        if t.mnemonic in ("cmp", "mov", "test", "sub", "xor") and "0x" in t.op_str:
            for tok in t.op_str.split(","):
                tok = tok.strip()
                if tok.startswith("0x"):
                    try:
                        v = int(tok, 16)
                        if 0x10000 <= v <= 0xFFFFFFFF:
                            cands.append((t.address, t.mnemonic, v))
                    except ValueError:
                        pass
    print("%s:" % name)
    seen = set()
    for a, m, v in cands:
        if v in seen:
            continue
        seen.add(v)
        print("   0x%08X %-5s 0x%08X" % (a, m, v))
