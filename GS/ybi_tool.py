# -*- coding: utf-8 -*-
"""
YBi.cfg FAMILY TOOL — decode/encode cho client Yulgang V24
Nhung file dung YbiDecrypt (bit-scatter key 64B):
  - YBi.cfg    : 20.000 item slot x 852B + vo cong/khi cong/tieu de/ten map/NPC event
  - YBdrop.cfg : model 3D/texture theo item
  - SetItem.cfg: 207 set trang bi (ten set + item)
  - ybnpcinfo  : KHONG (ma hoa khac — loai RESOURCE-ENC)
Cach dung:
  python ybi_tool.py decode <file.cfg> <out.bin>
  python ybi_tool.py encode <in.bin> <out.cfg>
"""
import struct, sys

KEY = [18,29,7,25,15,31,22,27,9,26,3,13,19,14,20,11,5,2,23,16,10,24,28,17,6,30,0,21,12,8,4,1,
       26,31,17,10,30,16,24,2,29,8,20,15,28,11,13,4,19,23,0,12,14,27,6,18,21,3,9,7,22,1,25,5]
INV = [0]*32
for i, k in enumerate(KEY[:32]):
    INV[k] = i

def ybi_decrypt(v):
    n, i = 0, 0
    while v:
        if v & 1: n += 1 << KEY[i]
        v >>= 1; i += 1
    return n & 0xFFFFFFFF

def ybi_encrypt(p):
    n = 0
    for pos in range(32):
        if (p >> pos) & 1:
            n |= 1 << INV[pos]
    return n & 0xFFFFFFFF

def decode(path, out):
    data = open(path, 'rb').read()
    end = ((len(data)-8)//4)*4+8
    res = bytearray(data[:8])
    for o in range(8, end, 4):
        (v,) = struct.unpack_from('<I', data, o)
        res += struct.pack('<I', ybi_decrypt(v))
    res += data[end:]
    open(out, 'wb').write(bytes(res))
    print(f'decode {path} → {out} ({len(res):,} bytes)')

def encode(path, out):
    data = open(path, 'rb').read()
    end = ((len(data)-8)//4)*4+8
    res = bytearray(data[:8])
    for o in range(8, end, 4):
        (p,) = struct.unpack_from('<I', data, o)
        res += struct.pack('<I', ybi_encrypt(p))
    res += data[end:]
    open(out, 'wb').write(bytes(res))
    print(f'encode {path} → {out} ({len(res):,} bytes)')

if __name__ == '__main__':
    cmd = sys.argv[1]
    if cmd == 'decode':
        decode(sys.argv[2], sys.argv[3])
    else:
        encode(sys.argv[2], sys.argv[3])
