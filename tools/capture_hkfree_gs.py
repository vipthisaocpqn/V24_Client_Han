# -*- coding: utf-8 -*-
"""Capture authorized Hiệp Khách Free V25 GS traffic on Windows.

Run from an elevated PowerShell:
    python tools\\capture_hkfree_gs.py

The script records process/endpoint telemetry and starts pktmon filters for
known GS endpoints. It does not send packets, replay traffic, or stop games.
Press Ctrl+C after the test flow; ETL is converted to PCAPNG automatically.
"""
from __future__ import annotations

import argparse
import ctypes
import datetime as dt
import json
import os
import re
import subprocess
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
TOOLS = ROOT / "tools"
DEFAULT_OUT = TOOLS / "hkfree_capture"
KNOWN_IP = "14.180.187.230"
KNOWN_PORTS = (29901, 29904)


def is_admin() -> bool:
    try:
        return bool(ctypes.windll.shell32.IsUserAnAdmin())
    except Exception:
        return False


def run(args, check=False):
    return subprocess.run(args, capture_output=True, text=True, encoding="utf-8", errors="replace", check=check)


def snapshot_processes():
    # WMI output is JSON produced by PowerShell; this avoids fragile text parsing.
    script = r"""
$names = 'Launcher','YGOnline','YBOnline','Yulgang_LowCPU','Game','Client'
$items = @(Get-CimInstance Win32_Process -ErrorAction SilentlyContinue |
  Where-Object { $_.Name -match '^(Launcher|YGOnline|YBOnline|Yulgang_LowCPU|Game|Client)(\.exe)?$' } |
  ForEach-Object {
    $processId = [int]$_.ProcessId
    $connections = @(Get-NetTCPConnection -OwningProcess $processId -ErrorAction SilentlyContinue |
      Select-Object LocalAddress,LocalPort,RemoteAddress,RemotePort,State)
    [ordered]@{ pid=$processId; name=$_.Name; executable_path=$_.ExecutablePath; command_line=$_.CommandLine; connections=$connections }
  })
$items | ConvertTo-Json -Depth 8 -Compress
"""
    p = run(["powershell", "-NoProfile", "-Command", script])
    if p.returncode != 0 or not p.stdout.strip():
        return []
    try:
        data = json.loads(p.stdout)
    except json.JSONDecodeError:
        return []
    return data if isinstance(data, list) else [data]


def pktmon(*args):
    p = run(["pktmon", *args])
    text = (p.stdout or "") + (p.stderr or "")
    if p.returncode != 0:
        raise RuntimeError(text.strip() or f"pktmon failed: {p.returncode}")
    return text


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--ip", default=KNOWN_IP)
    ap.add_argument("--ports", default=",".join(map(str, KNOWN_PORTS)))
    ap.add_argument("--out", default=str(DEFAULT_OUT))
    ap.add_argument("--duration", type=int, default=0, help="seconds; 0 means until Ctrl+C")
    args = ap.parse_args()
    out = Path(args.out)
    out.parent.mkdir(parents=True, exist_ok=True)
    etl = out.with_suffix(".etl")
    pcap = out.with_suffix(".pcapng")
    monitor = out.with_name(out.name + "_monitor.jsonl")
    ports = [int(x.strip()) for x in args.ports.split(",") if x.strip()]

    print("Hiệp Khách Free V25 capture tool")
    print("Output:", out)
    print("Target:", args.ip, ports)
    if not is_admin():
        print("ERROR: hãy mở PowerShell bằng Run as administrator rồi chạy lại.", file=sys.stderr)
        return 5

    pktmon("filter", "remove")
    for port in ports:
        pktmon("filter", "add", "-p", str(port), "-t", "TCP")
    print("Starting pktmon capture...")
    pktmon("start", "--capture", "--pkt-size", "0", "--file-name", str(etl), "--file-size", "1024")
    started = dt.datetime.now(dt.timezone.utc).isoformat()
    print("CAPTURE_STARTED", started)
    print("Bây giờ hãy thực hiện login/create/map/inventory/item flow rồi nhấn Ctrl+C.")

    try:
        deadline = time.monotonic() + args.duration if args.duration > 0 else None
        with monitor.open("w", encoding="utf-8") as f:
            while deadline is None or time.monotonic() < deadline:
                row = {"time": dt.datetime.now(dt.timezone.utc).isoformat(), "processes": snapshot_processes()}
                f.write(json.dumps(row, ensure_ascii=False) + "\n")
                f.flush()
                time.sleep(2)
    except KeyboardInterrupt:
        print("Stopping capture...")
    finally:
        try:
            pktmon("stop")
        finally:
            try:
                pktmon("etl2pcap", str(etl), "--out", str(pcap))
            finally:
                pktmon("filter", "remove")
    print("CAPTURE_DONE")
    print("ETL:", etl)
    print("PCAPNG:", pcap)
    print("MONITOR:", monitor)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
