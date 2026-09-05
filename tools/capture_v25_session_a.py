# -*- coding: utf-8 -*-
"""Deep capture for V25 Session A against local LS/GS through project launcher.

Run from an elevated PowerShell. Captures only local test ports 1303/13140/1991
and records process/endpoint snapshots. Does not send or replay packets.
"""
from __future__ import annotations
import argparse, ctypes, datetime as dt, json, subprocess, time
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]

def admin():
 try:return bool(ctypes.windll.shell32.IsUserAnAdmin())
 except:return False

def ps_snapshot():
 script=r'''$out=@(Get-CimInstance Win32_Process -ErrorAction SilentlyContinue | Where-Object {$_.Name -match '^(YGOnline|Launcher|YBOnline|loginServer|RxjhServer)(\.exe)?$'} | ForEach-Object {$processId=[int]$_.ProcessId;$c=@(Get-NetTCPConnection -OwningProcess $processId -ErrorAction SilentlyContinue | Select-Object LocalAddress,LocalPort,RemoteAddress,RemotePort,State);[ordered]@{pid=$processId;name=$_.Name;path=$_.ExecutablePath;cmd=$_.CommandLine;connections=$c}});$out|ConvertTo-Json -Depth 8 -Compress'''
 p=subprocess.run(['powershell','-NoProfile','-Command',script],capture_output=True,text=True,encoding='utf-8',errors='replace')
 try:return json.loads(p.stdout) if p.stdout.strip() else []
 except:return []

def pkt(*args):
 p=subprocess.run(['pktmon',*args],capture_output=True,text=True,encoding='utf-8',errors='replace')
 if p.returncode: raise RuntimeError((p.stdout+p.stderr).strip())
 return p.stdout+p.stderr

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--out',default=str(ROOT/'tools'/'v25_session_a'));ap.add_argument('--duration',type=int,default=0);a=ap.parse_args()
 out=Path(a.out);out.parent.mkdir(parents=True,exist_ok=True);etl=out.with_suffix('.etl');pcap=out.with_suffix('.pcapng');mon=out.with_name(out.name+'_monitor.jsonl')
 if not admin(): print('ERROR: Run elevated PowerShell.',flush=True);return 5
 # Clear stale pktmon state from an interrupted prior capture. This does not
 # stop Launcher/YGOnline/LS/GS processes; it only stops the capture driver.
 subprocess.run(['pktmon','stop'],capture_output=True,text=True)
 pkt('filter','remove')
 # Capture both the local test path and the authorized HKFree remote GS path.
 # pktmon filters are port-oriented; monitor.jsonl records the remote IP/PID.
 for port in ['1303','13140','1991','29901','29904']:
  pkt('filter','add','-p',port,'-t','TCP')

 pkt('start','--capture','--pkt-size','0','--file-name',str(etl),'--file-size','1024');print('CAPTURE_STARTED',out,flush=True)
 try:
  deadline=time.monotonic()+a.duration if a.duration else None
  with mon.open('w',encoding='utf-8') as f:
   while deadline is None or time.monotonic()<deadline:
    f.write(json.dumps({'time':dt.datetime.now(dt.timezone.utc).isoformat(),'processes':ps_snapshot()},ensure_ascii=False)+'\n');f.flush();time.sleep(2)
 except KeyboardInterrupt: print('STOPPING',flush=True)
 finally:
  try:pkt('stop')
  finally:
   try:pkt('etl2pcap',str(etl),'--out',str(pcap))
   finally:pkt('filter','remove')
 print('CAPTURE_DONE',pcap,mon,flush=True);return 0
if __name__=='__main__':raise SystemExit(main())
