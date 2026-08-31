# -*- coding: utf-8 -*-
"""Patch font.dll: NOP jne tai VA 0x10001960 — bo qua CRC check
(cmp esi,0xF79A83B8 / cmp eax,0x645D8DE0 / jne CRC-Error path).
Backup font.dll -> font.dll.bak truoc khi patch. Verify bytes truoc/sau."""
import os
import shutil
import sys

sys.path.insert(0, r"d:\V24 cu\Truyen_ky\V24_China\tools\.analysis-deps")
import pefile

DLL = r"D:\V24 cu\YulgangOnline\Client\font.dll"
BAK = DLL + ".bak"
PATCH_VA = 0x10001960
OLD = bytes.fromhex("0f85c8030000")           # jne 0x10001d2e
NEW = bytes.fromhex("660f1f440000")           # 6-byte NOP (multi-byte nop)
NOPs = bytes.fromhex("9090")                  # du 8? khong — OLD la 6 byte, NEW 6 byte

pe = pefile.PE(DLL)
base = pe.OPTIONAL_HEADER.ImageBase
raw = open(DLL, "rb").read()

sec = None
for s in pe.sections:
    if s.VirtualAddress <= (PATCH_VA - base) < s.VirtualAddress + s.Misc_VirtualSize:
        sec = s
        break
assert sec, "khong tim thay section"
off = sec.PointerToRawData + (PATCH_VA - base - sec.VirtualAddress)
print("section=%s  raw_offset=0x%X" % (sec.Name.decode().strip("\x00"), off))

cur = raw[off:off + 6]
print("bytes hien tai @0x%08X: %s" % (PATCH_VA, cur.hex()))
if cur == NEW:
    print(">>> DA PATCH TU TRUOC — khong lam gi.")
    sys.exit(0)
if cur != OLD:
    print("!!! BYTES KHONG KHOP jne — DUNG LAI (khong patch mù).")
    sys.exit(1)

if not os.path.exists(BAK):
    shutil.copy2(DLL, BAK)
    print("backup -> %s" % BAK)

data = bytearray(raw)
data[off:off + 6] = NEW
open(DLL, "wb").write(bytes(data))

chk = open(DLL, "rb").read()[off:off + 6]
print("bytes sau patch    : %s" % chk.hex())
print(">>> OK — CRC check da bi vo hieu hoa (jne -> NOP).")
