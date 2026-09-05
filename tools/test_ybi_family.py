# -*- coding: utf-8 -*-
"""Round-trip tests for YBi-family files; read-only inputs, temp outputs."""
from __future__ import annotations
import hashlib
import tempfile
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "GS"))
from ybi_tool import decode, encode  # noqa: E402

CASES = [
    (Path(r"D:\HKV25\HKF_V25_2\Client\YBi.cfg"), "v25-main"),
    (Path(r"D:\HKV25\HKF_V25_2\Client\ybi_type2.cfg"), "v25-type2"),
    (Path(r"D:\V24 cu\YulgangOnline\Client\YBi.cfg"), "v24-main"),
]

def digest(p: Path) -> str:
    return hashlib.sha256(p.read_bytes()).hexdigest()

def main():
    with tempfile.TemporaryDirectory(prefix="ybi-family-test-") as td:
        td = Path(td)
        for src, label in CASES:
            if not src.is_file():
                print(label, "SKIP missing", src)
                continue
            plain = td / f"{label}.bin"
            rebuilt = td / f"{label}.cfg"
            decode(str(src), str(plain))
            encode(str(plain), str(rebuilt))
            ok = digest(src) == digest(rebuilt) and src.stat().st_size == rebuilt.stat().st_size
            print(label, "PASS" if ok else "FAIL", src.stat().st_size)
            if not ok:
                raise SystemExit(1)

if __name__ == "__main__":
    main()
