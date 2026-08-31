# -*- coding: utf-8 -*-
"""Doc CRC table cua font.dll @VA 0x1000F600 — xac dinh poly."""
import sys

sys.path.insert(0, r"d:\V24 cu\Truyen_ky\V24_China\tools\.analysis-deps")
import pefile

DLL = r"D:\V24 cu\YulgangOnline\Client\font.dll"
VA = 0x1000F600

pe = pefile.PE(DLL)
base = pe.OPTIONAL_HEADER.ImageBase
raw = open(DLL, "rb").read()

off = None
for s in pe.sections:
    if s.VirtualAddress <= (VA - base) < s.VirtualAddress + s.Misc_VirtualSize:
        off = s.PointerToRawData + (VA - base - s.VirtualAddress)
        break
assert off is not None

vals = [int.from_bytes(raw[off + i * 4: off + i * 4 + 4], "little") for i in range(8)]
names = ["table[0]", "table[1]", "table[2]", "table[3]", "table[4]", "table[5]", "table[6]", "table[7]"]
std = [0x00000000, 0x77073096, 0xEE0E612C, 0x09095E6C, 0x076DC419, 0x706AF48F, 0xE963A535, 0x9E6495A3]
for n, v, c in zip(names, vals, std):
    print("%s = 0x%08X   (CRC32 chuan = 0x%08X  %s)" % (n, v, c, "OK" if v == c else "<<KHAC"))
