# -*- coding: utf-8 -*-
# Giai ma YBi.cfg cua patch 2081 (legacy overlay) bang YbiDecrypt.
# NOTE: tool nay chi danh cho patch_2081 cu stride 852; full client V25
# HKF_V25_2 dung layout item 876 byte va phai dung tools/v25_audit.py.
import struct, json, re, os, sys

KEY = [18,29,7,25,15,31,22,27,9,26,3,13,19,14,20,11,5,2,23,16,10,24,28,17,6,30,0,21,12,8,4,1,
       26,31,17,10,30,16,24,2,29,8,20,15,28,11,13,4,19,23,0,12,14,27,6,18,21,3,9,7,22,1,25,5]
def dec(v):
    n, i = 0, 0
    while v:
        if v & 1: n += 1 << KEY[i]
        v >>= 1; i += 1
    return n & 0xFFFFFFFF

SOURCE = os.environ.get('YBI_2081_SOURCE', r'D:\V24 cu\patch_2081\client\YBi.cfg')
if not os.path.isfile(SOURCE):
    raise SystemExit(f'Khong tim thay patch YBi: {SOURCE}')
data = open(SOURCE,'rb').read()
h1, h2 = struct.unpack_from('<II', data, 0)
print(f'2081 YBi: {len(data):,} bytes, h1={h1}, h2={h2} (hien tai: 4688/151001)')
end = ((len(data)-8)//4)*4+8
plain = bytearray(data[:8])
for off in range(8, end, 4):
    (v,) = struct.unpack_from('<I', data, off)
    plain += struct.pack('<I', dec(v))
d = bytes(plain)
open('YBi_2081_decoded.bin','wb').write(d)
print('Giai ma xong → YBi_2081_decoded.bin')

# Dem item
n_item = 0
for i in range(30000):
    pid = struct.unpack_from('<i', d, 8+i*852)[0]
    if pid == 0: break
    n_item += 1
print(f'So item slot: {n_item} (V24 hien tai: 13444)')
