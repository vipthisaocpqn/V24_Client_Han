# -*- coding: utf-8 -*-
from pathlib import Path
import hashlib,re,json
try: import pefile
except ImportError: pefile=None
ROOT=Path(__file__).resolve().parents[1]
roots={'v24_client':Path(r'D:\V24 cu\YulgangOnline\Client'),'v25_client':Path(r'D:\HKV25\HKF_V25_2\Client'),'hk_root':Path(r'D:\HKV25\HKF_V25_2')}
names={'YGOnline.exe','YBOnline.exe','font.dll','ddraw.dll','Launcher.exe','Login.dll','YulgangLogin.exe','.Launcher.dat','.Launcher.exe'}
needles=[b'LoadLibrary',b'CreateRemoteThread',b'WriteProcessMemory',b'VirtualAllocEx',b'font.dll',b'ddraw.dll',b'imm32.dll',b'YBOnline.exe',b'YGOnline.exe',b'127.0.0.1',b'hiepkhachfree.com',b'42.96.13.210']
def one(p):
 d=p.read_bytes();out={'path':str(p),'size':len(d),'sha256':hashlib.sha256(d).hexdigest()}
 hits=[]
 for n in needles:
  if n.lower() in d.lower():hits.append(n.decode('latin1'))
 out['string_hits']=hits
 if pefile:
  try:
   pe=pefile.PE(str(p),fast_load=True);pe.parse_data_directories(directories=[pefile.DIRECTORY_ENTRY['IMAGE_DIRECTORY_ENTRY_IMPORT']]);im=[]
   for x in getattr(pe,'DIRECTORY_ENTRY_IMPORT',[]):
    dll=x.dll.decode(errors='replace')
    if dll.lower() in ['font.dll','ddraw.dll','imm32.dll','kernel32.dll','user32.dll','ws2_32.dll']:
     im.append({'dll':dll,'symbols':[i.name.decode(errors='replace') if i.name else 'ord'+str(i.ordinal) for i in x.imports]})
   out['imports']=im
  except Exception as e:out['pe_error']=str(e)
 return out
res={}
for tag,root in roots.items():
 res[tag]=[]
 if root.exists():
  for n in names:
   p=root/n
   if p.is_file():res[tag].append(one(p))
out=ROOT/'GS'/'client_hook_audit.json';out.write_text(json.dumps(res,ensure_ascii=False,indent=2),encoding='utf-8');print(out)
