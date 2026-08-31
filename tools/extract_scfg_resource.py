# -*- coding: utf-8 -*-
"""Extract RT_RCDATA resources tu YulgangLogin.exe:
- Tim resource id=500 (s.cfg, ~59KB, CRC32 phai = 0x645D8DE0)
- Liet ke tat ca RCDATA size + CRC32 (tim Welcome.bmp CRC 0xF79A83B8 neu co)
- Ghi s.cfg -> D:\\V24 cu\\YulgangOnline\\datas\\fx\\s.cfg (vi tri font.dll check)
"""
import os
import sys
import zlib

sys.path.insert(0, r"d:\V24 cu\Truyen_ky\V24_China\tools\.analysis-deps")
import pefile

EXE = r"D:\V24 cu\YulgangOnline\YulgangLogin.exe"
OUT_CFG = r"D:\V24 cu\YulgangOnline\datas\fx\s.cfg"

pe = pefile.PE(EXE)
found = {}
rt = None
for entry in pe.DIRECTORY_ENTRY_RESOURCE.entries:
    if entry.id == 10:  # RT_RCDATA
        rt = entry
        break
if rt is None:
    print("KHONG co RT_RCDATA!")
    sys.exit(1)

print("=== RT_RCDATA entries ===")
for res in rt.directory.entries:
    rid = res.id if res.id is not None else res.name
    for lang in res.directory.entries:
        data_rva = lang.data.struct.OffsetToData
        size = lang.data.struct.Size
        raw = pe.get_memory_mapped_image()[data_rva:data_rva + size]
        crc = zlib.crc32(raw) & 0xFFFFFFFF
        tag = ""
        if crc == 0x645D8DE0:
            tag = "  <<<< S.CFG (expected)!"
        if crc == 0xF79A83B8:
            tag = "  <<<< WELCOME.BMP expected CRC!"
        print("id=%-6s size=%-9d crc32=%08X%s" % (rid, size, crc, tag))
        found[str(rid)] = raw

# Ghi s.cfg
if "500" in found:
    raw = found["500"]
    os.makedirs(os.path.dirname(OUT_CFG), exist_ok=True)
    with open(OUT_CFG, "wb") as f:
        f.write(raw)
    chk = open(OUT_CFG, "rb").read()
    print("\n>>> DA GHI %s (%d bytes, crc32=%08X)" % (OUT_CFG, len(chk), zlib.crc32(chk) & 0xFFFFFFFF))
    print("    MZ header:", chk[:2])
else:
    print("\n!!! khong thay resource id 500")
