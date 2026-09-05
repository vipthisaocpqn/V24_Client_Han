# -*- coding: utf-8 -*-
"""Wire-level regression vectors for the V25 0x800C server selection request."""
import struct


def parse_select(frame: bytes, zones: int, channels: list[int]):
    if len(frame) < 13:
        raise ValueError('short 0x800C')
    if frame[:2] != b'\x0c\x80':
        raise ValueError('opcode')
    zone = struct.unpack_from('<I', frame, 4)[0]
    channel = struct.unpack_from('<I', frame, 8)[0]
    if not 1 <= zone <= zones:
        raise ValueError('zone')
    if not 1 <= channel <= channels[zone - 1]:
        raise ValueError('channel')
    return zone, channel


def main():
    # Capture: 0c 80 09 00 01 00 00 00 01 00 00 00 e8
    frame = bytes.fromhex('0c8009000100000001000000e8')
    assert parse_select(frame, 2, [2, 1]) == (1, 1)
    # Ensure the parser does not truncate a valid u32 index to its low byte.
    high = b'\x0c\x80\x09\x00' + struct.pack('<II', 257, 1) + b'\xe8'
    assert parse_select(high, 300, [1] * 300) == (257, 1)
    invalid_channel = b'\x0c\x80\x09\x00' + struct.pack('<II', 257, 2) + b'\xe8'
    try:
        parse_select(invalid_channel, 300, [1] * 300)
    except ValueError:
        pass
    else:
        raise AssertionError('out-of-range channel accepted')
    print('V25 0x800C vectors PASS')


if __name__ == '__main__':
    main()
