# -*- coding: utf-8 -*-
"""Generate a guarded Phoenix KONGFU migration; never executes SQL."""
from __future__ import annotations

from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / "GS" / "migrations" / "20260905_phoenix_kongfu.sql"

# Phoenix's four records are confirmed in V25 YBi. Combat metadata is copied from
# existing four-record thần thú template job 20 and must be reviewed before apply.
rows = [
    (790100, "Thần Phượng Điều Luyện", 0, 0, 0, 15, 0, 0, 0, 0, 0, -1, 1, -1, "", 0, 0, 0, 0, 0, 1, 0, 0, 0, "Thần Phượng Điều Luyện", 1000),
    (790101, "Lạc Phượng Thần Công", 100, 100, 0, 15, 0, 0, 0, 1, 0, 301, 1, 0, "", 0, 0, 0, 0, 0, 1, 0, 1200, 1000, "", 1000),
    (790102, "Phong Trảm Thần Công", 150, 150, 0, 50, 0, 0, 0, 2, 0, 302, 2, 0, "", 0, 0, 0, 0, 0, 1, 0, 1200, 1000, "", 1000),
    (790103, "Phượng Hậu Thần Công", 200, 200, 0, 75, 0, 0, 0, 3, 0, 303, 3, 0, "", 0, 0, 0, 0, 0, 1, 0, 1200, 1000, "", 1000),
]
cols = [
    "FLD_PID", "FLD_NAME", "FLD_SOURCE_AT", "FLD_AT", "FLD_MP", "FLD_LEVEL",
    "FLD_NEEDEXP", "FLD_JOB", "FLD_ZX", "FLD_JOBLEVEL", "FLD_TYPE", "FLD_EFFERT",
    "FLD_INDEX", "FLD_攻击数量", "FLD_武功类型", "FLD_每级危害", "FLD_每级加危害",
    "FLD_每级加MP", "FLD_每级加历练", "FLD_每级加修炼等级", "FLD_每级武功点数",
    "FLD_武功最高级别", "FLD_TIME", "FLD_DEATHTIME", "FLD_CDTIME", "FLD_DES", "FLD_CDTIME2",
]

def sql_string(value: str) -> str:
    return "N'" + value.replace("'", "''") + "'"

lines = [
    "-- Phoenix KONGFU migration generated from V25 YBi evidence.",
    "-- STATUS: REVIEW REQUIRED; this file is not executed by the generator.",
    "-- IMPORTANT: FLD_JOB is intentionally 0 until Phoenix job/pet mapping is confirmed.",
    "-- Do not apply while any GS instance is writing PublicDB.",
    "SET XACT_ABORT ON;",
    "BEGIN TRANSACTION;",
    "IF OBJECT_ID(N'dbo.TBL_XWWL_KONGFU_Phoenix_Backup_20260905', N'U') IS NULL",
    "BEGIN",
    "    SELECT k.* INTO dbo.TBL_XWWL_KONGFU_Phoenix_Backup_20260905",
    "    FROM dbo.TBL_XWWL_KONGFU k WHERE k.FLD_PID IN (790100,790101,790102,790103);",
    "END;",
    "",
]

col_sql = ", ".join(f"[{c}]" for c in cols)
for row in rows:
    vals = []
    for v in row:
        if isinstance(v, str):
            vals.append(sql_string(v))
        else:
            vals.append("NULL" if v is None else str(v))
    lines.extend([
        f"IF NOT EXISTS (SELECT 1 FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID={row[0]})",
        f"INSERT INTO dbo.TBL_XWWL_KONGFU ({col_sql}) VALUES ({', '.join(vals)});",
    ])

lines.extend([
    "",
    "-- Review gate: do not commit until all four rows and FLD_JOB mapping are verified.",
    "SELECT FLD_PID, FLD_JOB, FLD_NAME FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID IN (790100,790101,790102,790103);",
    "-- COMMIT TRANSACTION; -- operator must explicitly enable after review",
    "ROLLBACK TRANSACTION; -- dry-run default",
    "",
    "-- Rollback after an applied migration (separate operator-reviewed script):",
    "-- DELETE FROM dbo.TBL_XWWL_KONGFU WHERE FLD_PID IN (790100,790101,790102,790103);",
    "-- INSERT INTO dbo.TBL_XWWL_KONGFU SELECT * FROM dbo.TBL_XWWL_KONGFU_Phoenix_Backup_20260905;",
])

OUT.parent.mkdir(parents=True, exist_ok=True)
OUT.write_text("\n".join(lines) + "\n", encoding="utf-8")
print(OUT)
