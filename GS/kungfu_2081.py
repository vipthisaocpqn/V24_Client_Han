# -*- coding: utf-8 -*-
# Trich toan bo vo cong + khi cong 2081 theo mo hinh [PID][ten] scan
import struct, json
d = open('YBi_2081_decoded.bin','rb').read()

def scan(start, end):
    out = {}
    i = start
    while i < end:
        pid = struct.unpack_from('<i', d, i)[0]
        if 0 < pid < 10000000:
            raw = d[i+4:i+60].split(b'\x00')[0]
            if len(raw) >= 3 and all(0x20 <= t <= 0xFE for t in raw):
                try:
                    ten = raw.decode('cp949')
                    if pid not in out:
                        out[pid] = ten
                    i += 4 + len(raw) + 1
                    continue
                except Exception:
                    pass
        i += 1
    return out

# Vung vo cong/khi cong 2081: 12.2M - 13.5M
vc = scan(12_150_000, 13_600_000)
print(f'Vo cong/khi cong 2081: {len(vc)} ten')
json.dump(vc, open('ybi2081_kongfu.json','w',encoding='utf-8'), ensure_ascii=False, indent=0)
# Tim job moi: V24 co job vo cong 1-13 + 15/20-22 (vo cong than cong)
# V24 co 100100 (job 1), 400100? Kiem tra dai PID:
pids = sorted(vc)
print('PID range:', pids[0], '→', pids[-1])
# in cac nhom theo hang nghin:
from collections import Counter
groups = Counter(p // 1000 for p in pids)
print('Nhom PID (nghin):', sorted(groups.items())[:20])
# Tim 780000+ (than cong 22+) hoac moi ngoai V24
v24_kf = json.load(open('ybi_kongfu_names.json', encoding='utf-8'))
v24_pids = set(int(k) for k in v24_kf)
new_in_2081 = [p for p in pids if p not in v24_pids]
print(f'\nVo cong 2081 KHONG CO trong V24: {len(new_in_2081)}')
for p in new_in_2081[:20]:
    print(f'  {p}: {vc[p]!r}')
