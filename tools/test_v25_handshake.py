# -*- coding: utf-8 -*-
"""Regression vector for the captured V25 Korea 0x055F -> 0x0560 handshake."""
from pathlib import Path
import struct

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / 'GS' / 'hkfree_frames_20260905'


def main():
    request = next(SRC.glob('*op055f_309.bin')).read_bytes()
    expected = next(SRC.glob('*op0560_309.bin')).read_bytes()
    assert len(request) == len(expected) == 309
    reply = bytearray(request)
    struct.pack_into('<I', reply, 4, 169)
    struct.pack_into('<H', reply, 8, 0x0560)
    reply[283] = 0x20
    reply[303] = 0x02
    assert bytes(reply) == expected
    assert reply[:2] == b'\xAA\x55' and reply[-2:] == b'\x55\xAA'
    assert struct.unpack_from('<H', reply, 2)[0] + 6 == len(reply)
    print('V25 0x055F -> 0x0560 vector PASS')


if __name__ == '__main__':
    main()
