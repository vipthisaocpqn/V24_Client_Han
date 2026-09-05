# -*- coding: utf-8 -*-
"""Create a read-only baseline for using full Client V25 with local LS/GS."""
from __future__ import annotations
import hashlib, json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
V25=Path(r"D:\HKV25\HKF_V25_2")
FILES=[
 'Client/YGOnline.exe','Client/YBOnline.exe','Client/YBi.cfg','Client/ybi_type2.cfg',
 'Client/resource.cfg','Client/resource_pet.cfg','Client/resource_soulpet.cfg',
 'Client/resource_weapon.cfg','Client/resource_weapon_match.cfg','Client/ybmsg-new.cfg',
 'Launcher.exe','Accounts.ini'
]

def file_info(p):
 if not p.is_file(): return None
 h=hashlib.sha256()
 with p.open('rb') as f:
  for b in iter(lambda:f.read(1024*1024),b''): h.update(b)
 return {'path':str(p),'size':p.stat().st_size,'sha256':h.hexdigest()}

def main():
 out={'client_root':str(V25),'files':{x:file_info(V25/x) for x in FILES}}
 for p in [ROOT/'LS/bin/Debug/net461/config/config.ini',ROOT/'GS/bin/Debug/net461/config/config.ini']:
  if p.is_file():
   out.setdefault('runtime_configs',{})[str(p.relative_to(ROOT))]=p.read_text(encoding='utf-8',errors='replace')
 target=ROOT/'GS'/'v25_runtime_baseline.json'
 target.write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')
 print(target)
if __name__=='__main__': main()
