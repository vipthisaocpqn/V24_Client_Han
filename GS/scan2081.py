# -*- coding: utf-8 -*-
import struct
d = open('YBi_2081_decoded.bin','rb').read()
n = len(d)
hits = []
i = 8
while i < n - 70:
    pid = struct.unpack_from('<i', d, i)[0]
    if 100000 <= pid <= 900000000:
        raw = d[i+4:i+50].split(b'\x00')[0]
        if len(raw) >= 2:
            ok = all(0x20 <= t <= 0xFE for t in raw)
            han = sum(1 for t in raw if t >= 0x81)
            if ok and (han >= 2 or raw[:3].isascii()):
                hits.append((i, pid, raw))
                i += 4 + len(raw) + 1
                continue
    i += 1
print('Tong cap PID-ten:', len(hits))
for h in hits[:12]:
    try:
        t = h[2].decode('cp949', errors='replace')
    except Exception:
        t = str(h[2])
    print('  @%12d PID=%-9d %r' % (h[0], h[1], t[:30]))
offs = [h[0] for h in hits]
if offs:
    from collections import Counter
    dd = Counter(offs[k+1]-offs[k] for k in range(min(400, len(offs)-1)))
    print('Stride pho bien:', dd.most_common(8))
    print('Dia chi 20 dau:', offs[:20])
