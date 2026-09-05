# -*- coding: utf-8 -*-
"""Read-only header/hash comparison for encrypted client resource tables."""
from __future__ import annotations

import hashlib
import json
from pathlib import Path

V24 = Path(r"D:\V24 cu\YulgangOnline\Client")
V25 = Path(r"D:\HKV25\HKF_V25_2\Client")
NAMES = [
    "resource.cfg", "resource1.cfg", "resource2.cfg", "resource3.cfg",
    "resource4.cfg", "resource5.cfg", "resource6.cfg", "resource_mob.cfg",
    "resource_pet.cfg", "resource_soulpet.cfg", "resource_weapon.cfg",
    "resource_weapon_match.cfg",
]

def one(root: Path, name: str):
    p = root / name
    if not p.is_file():
        return None
    data = p.read_bytes()
    return {
        "size": len(data),
        "sha256": hashlib.sha256(data).hexdigest(),
        "header_hex_32": data[:32].hex(),
        "header_byte7": data[7] if len(data) > 7 else None,
        "header_byte8": data[8] if len(data) > 8 else None,
    }

def main():
    out = {}
    for name in NAMES:
        out[name] = {"v24": one(V24, name), "v25": one(V25, name)}
    target = Path(__file__).resolve().parents[1] / "GS" / "resource_delta_audit.json"
    target.write_text(json.dumps(out, ensure_ascii=False, indent=2), encoding="utf-8")
    print(target)

if __name__ == "__main__":
    main()
