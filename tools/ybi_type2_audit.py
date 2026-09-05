# -*- coding: utf-8 -*-
"""Read-only audit of full V25 ybi_type2.cfg against PublicDB items."""
from __future__ import annotations
import json, struct
from pathlib import Path
import pyodbc

ROOT=Path(__file__).resolve().parents[1]
BIN=ROOT/'GS'/'YBi_type2_V25_decoded.bin'
OUT=ROOT/'GS'/'ybi_type2_db_diff.json'
STRIDE=852

def main():
 d=BIN.read_bytes(); records=[]
 for i in range((len(d)-8)//STRIDE):
  off=8+i*STRIDE; pid=struct.unpack_from('<i',d,off)[0]
  if pid==0: break
  if not 0<pid<100_000_000: break
  name=d[off+8:off+72].split(b'\0')[0]
  records.append({'slot':i,'pid':pid,'name_cp1258':name.decode('cp1258','replace')})
 pids=sorted({x['pid'] for x in records if x['slot']>0})
 c=pyodbc.connect('DRIVER={ODBC Driver 17 for SQL Server};SERVER=PC-CUA-THINH-VL;DATABASE=PublicDB;UID=sa;PWD=123')
 cur=c.cursor(); found=set()
 for j in range(0,len(pids),900):
  part=pids[j:j+900]; marks=','.join('?' for _ in part)
  cur.execute(f'SELECT FLD_PID FROM TBL_XWWL_ITEM WHERE FLD_PID IN ({marks})',part)
  found.update(r[0] for r in cur.fetchall())
 c.close()
 out={'source':str(BIN),'stride':STRIDE,'records':len(records),'unique_pids':len(pids),'db_found':len(found),'db_missing':len(pids)-len(found),'missing':[x for x in records if x['slot']>0 and x['pid'] not in found]}
 OUT.write_text(json.dumps(out,ensure_ascii=False,indent=2),encoding='utf-8')
 print(OUT)
 print('records',len(records),'unique',len(pids),'db_found',len(found),'missing',len(pids)-len(found))
if __name__=='__main__': main()
