# -*- coding: utf-8 -*-
"""Compare CFG header classes in Client V24 and full Client V25."""
from __future__ import annotations
import json, re, struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
V24 = Path(r"D:\V24 cu\YulgangOnline\Client")
V25 = Path(r"D:\HKV25\HKF_V25_2\Client")

def classify(p: Path):
    d=p.read_bytes(); h=d[:8]
    if h.startswith(b'\x7d\x85\x84\xf2'): kind='RESOURCE-ENC'
    elif h.startswith(b'<?xml'): kind='XML'
    elif h.startswith(b'vietnam') or h.startswith(b'korea'): kind='TEXT'
    elif h.startswith(b'{\n') or h.startswith(b'{\r\n'): kind='JSON'
    else: kind='BINARY/OTHER'
    return {'size':len(d),'kind':kind,'header_hex':h.hex()}

def run(root):
    return {p.name.lower():classify(p) for p in sorted(root.glob('*.cfg'))}

a=run(V24); b=run(V25)
out={'v24':a,'v25':b,'only_v25':sorted(set(b)-set(a)),'changed':sorted(k for k in set(a)&set(b) if a[k]!=b[k])}
path=ROOT/'GS'/'cfg_class_compare.json'; path.write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')
print(path)
print('V24 cfg',len(a),'V25 cfg',len(b),'only V25',len(out['only_v25']),'changed',len(out['changed']))
for k in out['only_v25']: print('NEW',k,b[k])
for k in out['changed']: print('CHANGED',k,a[k]['size'],b[k]['size'],a[k]['kind'],b[k]['kind'])
