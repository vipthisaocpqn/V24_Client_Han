# -*- coding: utf-8 -*-
"""Read-only V25 uplift audit for Client V24/V25, GS, LS and SQL databases.

The tool intentionally does not UPDATE/INSERT/DELETE any database or runtime file.
It writes a compact JSON evidence bundle that can be reviewed before any port.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import os
import re
import struct
import subprocess
from collections import Counter
from pathlib import Path

try:
    import pyodbc
except ImportError:  # pragma: no cover
    pyodbc = None

ROOT = Path(__file__).resolve().parents[1]
V24_ROOT = Path(r"D:\V24 cu\YulgangOnline")
V25_ROOT = Path(r"D:\HKV25\HKF_V25_2")
GS_ROOT = ROOT / "GS"
LS_ROOT = ROOT / "LS"


def sha256(path: Path) -> str | None:
    if not path.is_file():
        return None
    h = hashlib.sha256()
    with path.open("rb") as f:
        for block in iter(lambda: f.read(1024 * 1024), b""):
            h.update(block)
    return h.hexdigest()


def file_inventory(root: Path) -> dict[str, dict[str, int]]:
    out = {}
    if not root.is_dir():
        return out
    for p in root.rglob("*"):
        if p.is_file():
            try:
                out[p.relative_to(root).as_posix().lower()] = {"size": p.stat().st_size}
            except OSError:
                pass
    return out


def inventory_diff(v24: dict, v25: dict) -> dict:
    a, b = set(v24), set(v25)
    common = a & b
    return {
        "v24_count": len(v24),
        "v25_count": len(v25),
        "only_v25": len(b - a),
        "only_v24": len(a - b),
        "common": len(common),
        "common_size_changed": sum(v24[x]["size"] != v25[x]["size"] for x in common),
        "only_v25_extensions": dict(Counter(Path(x).suffix.lower() or "<none>" for x in b - a)),
    }


def ybi_summary(path: Path, stride: int, decoded_path: Path | None = None) -> dict:
    if not path.is_file():
        return {"exists": False}
    data = path.read_bytes()
    # YBi is encoded after its eight-byte header. Counts must come from a decoded
    # companion file; parsing the encrypted words would produce false boundaries.
    result = {
        "exists": True,
        "size": len(data),
        "sha256": sha256(path),
        "stride": stride,
        "encoded_header_hex": data[:8].hex(),
        "decoded_companion_required": True,
    }
    decoded = decoded_path or path.with_name(path.stem + "_decoded.bin")
    if decoded.is_file():
        plain = decoded.read_bytes()
        count = 0
        first_zero = None
        for i in range((len(plain) - 8) // stride):
            pid = struct.unpack_from("<i", plain, 8 + i * stride)[0]
            if pid == 0:
                first_zero = i
                break
            if 0 < pid < 100_000_000:
                count += 1
            else:
                break
        result.update({
            "decoded_companion": str(decoded),
            "decoded_size": len(plain),
            "nonzero_item_slots": count,
            "first_zero_slot": first_zero,
        })
    else:
        result["decoded_companion"] = None
    return result


def exe_job_summary(path: Path) -> dict:
    if not path.is_file():
        return {"exists": False}
    data = path.read_bytes()
    icons = {}
    for n in range(1, 32):
        c = data.count(f"jobinfo_icon{n}".encode())
        if c:
            icons[str(n)] = c
    return {
        "exists": True,
        "size": len(data),
        "sha256": sha256(path),
        "jobinfo_icons": icons,
        "has_icon14_reference": b"jobinfo_icon14" in data,
    }


def source_markers() -> dict:
    files = [
        GS_ROOT / "RxjhServer" / "Players.cs",
        GS_ROOT / "RxjhServer" / "World.cs",
        LS_ROOT / "loginServer" / "Player.cs",
        ROOT / "tools" / "ygame_launcher.py",
    ]
    needles = [
        "790100", "710200", "700200", "750100", "Player_Job == 14",
        "0x8051", "0x8017", "0x8064", "mode", "Cho Phép IP Local Khi Test",
        "TBL_XWWL_KONGFU", "TBL_XWWL_SKILL", "TBL_XWWL_ITEM",
    ]
    out = {}
    for p in files:
        if not p.is_file():
            continue
        text = p.read_text(encoding="utf-8", errors="replace")
        out[str(p.relative_to(ROOT))] = {
            needle: [i + 1 for i, line in enumerate(text.splitlines()) if needle in line][:20]
            for needle in needles
            if needle in text
        }
    return out


def sql_snapshot() -> dict:
    if pyodbc is None:
        return {"error": "pyodbc unavailable"}
    result = {}
    cfg = {
        "PublicDB": "PublicDB",
        "rxjhgame": "rxjhgame",
        "rxjhaccount": "rxjhaccount",
        "bbg": "bbg",
    }
    for label, db in cfg.items():
        try:
            conn = pyodbc.connect(
                "DRIVER={ODBC Driver 17 for SQL Server};"
                f"SERVER=PC-CUA-THINH-VL;DATABASE={db};UID=sa;PWD=123",
                timeout=8,
            )
            cur = conn.cursor()
            cur.execute(
                "SELECT t.name, SUM(p.rows) FROM sys.tables t "
                "JOIN sys.partitions p ON t.object_id=p.object_id "
                "WHERE p.index_id IN (0,1) GROUP BY t.name ORDER BY t.name"
            )
            tables = {str(row[0]): int(row[1] or 0) for row in cur.fetchall()}
            entry = {"database": db, "tables": tables}
            if db == "PublicDB":
                for table, sql in {
                    "item_count": "SELECT COUNT(*) FROM dbo.TBL_XWWL_ITEM",
                    "kongfu_count": "SELECT COUNT(*) FROM dbo.TBL_XWWL_KONGFU",
                    "skill_count": "SELECT COUNT(*) FROM dbo.TBL_XWWL_SKILL",
                    "job_counts": "SELECT FLD_JOB, COUNT(*) FROM dbo.TBL_XWWL_KONGFU GROUP BY FLD_JOB ORDER BY FLD_JOB",
                    "job14_skill_counts": "SELECT FLD_JOB, COUNT(*) FROM dbo.TBL_XWWL_SKILL GROUP BY FLD_JOB ORDER BY FLD_JOB",
                }.items():
                    cur.execute(sql)
                    entry[table] = [list(r) for r in cur.fetchall()]
                for label2, pids in {
                    "gumiho": [710200, 710201, 710202, 710203],
                    "tam_vi": [700200, 700201, 700202, 700203],
                    "phoenix": [790100, 790101, 790102, 790103],
                    "job14": [750100, 750101, 750102, 750103],
                }.items():
                    marks = ",".join("?" for _ in pids)
                    cur.execute(f"SELECT FLD_PID, FLD_JOB, FLD_NAME FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID IN ({marks})", pids)
                    entry[label2] = [list(r) for r in cur.fetchall()]
            result[label] = entry
            conn.close()
        except Exception as exc:
            result[label] = {"database": db, "error": str(exc)}
    return result


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--out", default=str(GS_ROOT / "v25_uplift_audit.json"))
    ap.add_argument("--no-sql", action="store_true")
    args = ap.parse_args()

    v24_files = file_inventory(V24_ROOT / "Client")
    v25_files = file_inventory(V25_ROOT / "Client")
    v24_data = file_inventory(V24_ROOT / "datas")
    v25_data = file_inventory(V25_ROOT / "datas")
    report = {
        "scope": {
            "v24_client": str(V24_ROOT / "Client"),
            "v25_client": str(V25_ROOT / "Client"),
            "v24_datas": str(V24_ROOT / "datas"),
            "v25_datas": str(V25_ROOT / "datas"),
            "gs": str(GS_ROOT),
            "ls": str(LS_ROOT),
            "read_only": True,
        },
        "client_tree": {
            "client": inventory_diff(v24_files, v25_files),
            "datas": inventory_diff(v24_data, v25_data),
        },
        "binary": {
            "v24_exe": exe_job_summary(V24_ROOT / "Client" / "YGOnline.exe"),
            "v25_exe": exe_job_summary(V25_ROOT / "Client" / "YGOnline.exe"),
            "v24_ybi": ybi_summary(V24_ROOT / "Client" / "YBi.cfg", 852, GS_ROOT / "YBi_V24_decoded.bin"),
            "v25_ybi": ybi_summary(V25_ROOT / "Client" / "YBi.cfg", 876, GS_ROOT / "YBi_V25_decoded.bin"),
        },
        "source_markers": source_markers(),
        "sql": None if args.no_sql else sql_snapshot(),
    }
    out = Path(args.out)
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")
    print(out)


if __name__ == "__main__":
    main()
