# -*- coding: utf-8 -*-
"""Quet strings trong font.dll — tim danh sach file bi CRC-check + cho CRC Error."""
import re
import sys
import zlib

DLL = r"D:\V24 cu\YulgangOnline\Client\font.dll"
data = open(DLL, "rb").read()
print("font.dll size:", len(data))

# ASCII strings >= 6
ascii_strings = [(m.start(), m.group().decode("ascii", "replace"))
                 for m in re.finditer(rb"[\x20-\x7e]{6,}", data)]
# UTF-16LE strings >= 6 chars
u16 = []
for m in re.finditer(rb"(?:[\x20-\x7e]\x00){6,}", data):
    u16.append((m.start(), m.group().decode("utf-16-le", "replace")))

kw = re.compile(r"(?i)(\.bmp|\.cfg|\.ini|\.dat|\.pak|\.dll|\.exe|\.txt|crc|gameguard|error|exitprocess|checkfile|\.bin|\.map|\.yz)")
print("\n=== ASCII strings khop khoa ===")
seen = set()
for off, s in ascii_strings:
    if kw.search(s) and s not in seen:
        seen.add(s)
        print("0x%06X  %s" % (off, s[:110]))

print("\n=== UTF-16LE strings khop khoa ===")
seen2 = set()
for off, s in u16:
    if kw.search(s) and s not in seen2:
        seen2.add(s)
        print("0x%06X  %s" % (off, s[:110]))

# CRC32 cac file GameGuard de doi chieu
print("\n=== CRC32 file trong GameGuard ===")
import glob
import os
for f in glob.glob(r"D:\V24 cu\YulgangOnline\Client\GameGuard\*"):
    if os.path.isfile(f):
        b = open(f, "rb").read()
        print("%-24s size=%-9d crc32=%08X" % (os.path.basename(f), len(b), zlib.crc32(b) & 0xFFFFFFFF))
