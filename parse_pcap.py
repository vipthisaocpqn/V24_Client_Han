import struct, sys
from pathlib import Path

def parse_pcapng(path):
    data = Path(path).read_bytes()
    pos = 0
    n = len(data)
    blocks = []
    linktype = 1
    while pos + 12 <= n:
        # Find section header magic
        if data[pos:pos+4] == b'\x0a\x0d\x0d\x0a':
            (bt, blen) = struct.unpack_from('<II', data, pos+4)
            if blen < 12 or blen > n - pos:
                print(f'Bad block len {blen} at {pos}')
                break
            body = data[pos+8:pos+blen-4]
            if bt == 1:
                # SHB: byteorder magic at body[0:4]
                if body[0:4] == b'\x4d\x3c\x2b\x1a':
                    byteorder = '<'
                else:
                    byteorder = '>'
                linktype = struct.unpack_from(byteorder+'H', body, 16)[0]
            elif bt == 3:
                # IDB
                byteorder = '<' if body[:4] == b'\x01\x00\x00\x00' else '>'
                linktype = struct.unpack_from(byteorder+'H', body, 0)[0]
            elif bt == 6:
                # EPB: interface_id(4) timestamp_high(4) timestamp_low(4) caplen(4) origlen(4)
                (ifid, tshigh, tslow, caplen, origlen) = struct.unpack_from('<IIIII', body, 0)
                pkt = body[20:20+caplen]
                blocks.append((pkt, caplen))
            pos += blen
        else:
            pos += 1
    return blocks, linktype

def decode_link(pkt):
    if len(pkt) < 14: return None
    ethertype = struct.unpack('>H', pkt[12:14])[0]
    ip_start = 14
    if ethertype == 0x0800:
        ip = pkt[ip_start:]
    elif ethertype == 0x8100 and len(pkt) > 18:
        ip = pkt[ip_start+4:]
    else:
        return None
    if len(ip) < 20: return None
    proto = ip[9]
    src = '.'.join(str(b) for b in ip[12:16])
    dst = '.'.join(str(b) for b in ip[16:20])
    ihl = (ip[0] & 0x0f) * 4
    if proto == 6:
        tcp = ip[ihl:]
        if len(tcp) < 20: return None
        sport, dport = struct.unpack('>HH', tcp[0:4])
        doff = ((tcp[12] >> 4) & 0x0f) * 4
        payload = tcp[doff:]
        return (src, sport, dst, dport, payload)
    elif proto == 17:
        udp = ip[ihl:]
        if len(udp) < 8: return None
        sport, dport = struct.unpack('>HH', udp[0:4])
        return (src, sport, dst, dport, udp[8:])
    return None

path = sys.argv[1]
blocks, lt = parse_pcapng(path)
print(f'File: {path}')
print(f'Total packets: {len(blocks)}, linktype: {lt}')

ports = (1303, 1991, 1445, 1300, 8080, 38864, 38865)
count = 0
for i, (pkt, caplen) in enumerate(blocks):
    if caplen < 40: continue
    r = decode_link(pkt)
    if r is None: continue
    src, sport, dst, dport, payload = r
    if dport in ports or sport in ports:
        count += 1
        print(f'[{i}] {src}:{sport} -> {dst}:{dport} len={len(payload)}')
        if payload:
            print(f'  hex: {payload[:100].hex()}')
            ascii_repr = ''.join(chr(b) if 32 <= b < 127 else '.' for b in payload[:100])
            print(f'  asc: {ascii_repr}')
print(f'\nTotal packets on game ports: {count}')
