# -*- coding: utf-8 -*-
"""Tim hex-string AA55... (UTF-16LE) trong GS goc + tim case 5696/5638 trong switch."""
import re
import struct

d = open(r"D:\V24 cu\Truyen_ky\GameServer\GameServer\RxjhServer.exe", "rb").read()
print("size", len(d))

# 1. UTF-16LE strings bat dau AA55
pat = bytes([0x41, 0, 0x41, 0, 0x35, 0, 0x35, 0])
hits = []
pos = 0
while True:
    o = d.find(pat, pos)
    if o < 0:
        break
    s = d[o:o + 400].decode("utf-16-le", errors="replace")
    s = s.split("\x00")[0]
    if len(s) > 10 and re.match(r"^AA55[0-9A-Fa-f]+$", s):
        hits.append((o, s))
    pos = o + 1
print("so hex-string AA55...:", len(hits))
for o, s in hits[:30]:
    print(hex(o), s[:104])

# 2. Switch table: tim chuoi ldc.i4.s (0x1f XX) cho so nho hoac jump table int32 chua 5696
p5696 = struct.pack("<i", 5696)
p5638 = struct.pack("<i", 5638)
print("\n=== int32 5696 (0x1638) xuat hien: ===")
pos = 0
h1 = []
while True:
    o = d.find(p5696, pos)
    if o < 0:
        break
    h1.append(o)
    pos = o + 1
print([hex(x) for x in h1[:10]], "tong", len(h1))
print("=== int32 5638 (0x1606) xuat hien: ===")
pos = 0
h2 = []
while True:
    o = d.find(p5638, pos)
    if o < 0:
        break
    h2.append(o)
    pos = o + 1
print([hex(x) for x in h2[:10]], "tong", len(h2))