# -*- coding: utf-8 -*-
"""Disasm ham CRC cua font.dll @VA 0x100013E0 (xem algorithm: CRC32 table? custom?)."""
import sys

sys.path.insert(0, r"d:\V24 cu\Truyen_ky\V24_China\tools\.analysis-deps")
import pefile
from capstone import CS_ARCH_X86, CS_MODE_32, Cs

DLL = r"D:\V24 cu\YulgangOnline\Client\font.dll"
FN_VA = 0x100013E0
SIZE = 0x180

pe = pefile.PE(DLL)
base = pe.OPTIONAL_HEADER.ImageBase
raw = open(DLL, "rb").read()

sec = None
for s in pe.sections:
    if s.VirtualAddress <= (FN_VA - base) < s.VirtualAddress + s.Misc_VirtualSize:
        sec = s
        break
off = sec.PointerToRawData + (FN_VA - base - sec.VirtualAddress)
code = raw[off:off + SIZE]

# IAT map (de goi ten ham duoc call)
iat = {}
for entry in pe.DIRECTORY_ENTRY_IMPORT:
    for imp in entry.imports:
        if imp.address:
            iat[base + imp.address - base] = imp.name.decode() if imp.name else "ord%d" % imp.ordinal

md = Cs(CS_ARCH_X86, CS_MODE_32)
for t in md.disasm(code, FN_VA):
    note = ""
    if t.mnemonic in ("call", "jmp") and "ptr [" in t.op_str:
        try:
            addr = int(t.op_str.split("[")[1].split("]")[0].strip(), 16)
            if addr in iat:
                note = "   ; -> " + iat[addr]
        except ValueError:
            pass
    print("0x%08X  %-22s %s %s%s" % (t.address, t.bytes.hex(), t.mnemonic, t.op_str, note))
