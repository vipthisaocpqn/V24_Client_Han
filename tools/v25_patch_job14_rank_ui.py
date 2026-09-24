#!/usr/bin/env python3
"""Audit or restore the rejected V25 Job14 rank-UI client experiment.

Runtime testing disproved the old executable patch.  Static re-audit also
showed that the modified mapper branch belongs to class 12, not class 23.
Applying the patch is therefore disabled.  ``--restore`` is retained so any
experimental image can be returned to the exact audited baseline.
"""
from __future__ import annotations

import argparse
import hashlib
import shutil
from pathlib import Path

import pefile


ORIGINAL_SHA256 = "036eebc5b54a66b2297a56f486454ba81f64ca030bf8f7036b9f8b42a7bbaefb"
LABEL_MAPPER_VA = 0x00C1BBA5
GROUP_EXCLUSION_IMMEDIATE_VA = 0x00C1BDF8

ORIGINAL_LABEL_MAPPER = bytes.fromhex(
    "8b 4d 08 89 4d f0 83 7d f0 13 74 0e 83 7d f0 17 74 08 "
    "83 7d f0 1b 74 02 eb 08 83 c8 ff e9 e5 00 00 00"
)
PATCHED_LABEL_MAPPER = bytes.fromhex(
    "8b 45 08 83 f8 12 74 0c 83 f8 13 75 15 b8 0d 00 00 00 "
    "eb 05 b8 0c 00 00 00 e9 e9 00 00 00 90 90 90 90"
)


def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def raw_offset(pe: pefile.PE, va: int) -> int:
    return int(pe.get_offset_from_rva(va - int(pe.OPTIONAL_HEADER.ImageBase)))


def state(data: bytes, pe: pefile.PE) -> str:
    label_offset = raw_offset(pe, LABEL_MAPPER_VA)
    group_offset = raw_offset(pe, GROUP_EXCLUSION_IMMEDIATE_VA)
    label = data[label_offset : label_offset + len(ORIGINAL_LABEL_MAPPER)]
    group = data[group_offset : group_offset + 1]
    if label == ORIGINAL_LABEL_MAPPER and group == b"\x13":
        return "original"
    if label == PATCHED_LABEL_MAPPER and group == b"\x7f":
        return "patched"
    return "unknown"


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--client", type=Path, default=Path("Client/YGOnline.exe"))
    parser.add_argument(
        "--backup",
        type=Path,
        default=Path("Client/YGOnline.exe.pre_v25_job14_rank_ui_20260924.bak"),
    )
    parser.add_argument("--apply", action="store_true")
    parser.add_argument("--restore", action="store_true")
    args = parser.parse_args()

    data = args.client.read_bytes()
    pe = pefile.PE(data=data, fast_load=True)
    current_state = state(data, pe)
    print(f"state={current_state}|sha256={sha256(data)}|path={args.client.resolve()}")

    if args.apply:
        raise SystemExit(
            "refusing to apply: hypothesis rejected; class 23 uses the default mapper branch"
        )
    if not args.restore:
        return
    if current_state == "original":
        print("result=already_restored")
        return
    if current_state != "patched":
        raise SystemExit("refusing to restore: client is neither the audited original nor rejected patch")
    if not args.backup.exists() or sha256(args.backup.read_bytes()) != ORIGINAL_SHA256:
        raise SystemExit("refusing to restore: audited original backup is unavailable")
    shutil.copy2(args.backup, args.client)
    written = args.client.read_bytes()
    if sha256(written) != ORIGINAL_SHA256:
        raise SystemExit("post-restore verification failed")
    print(f"result=restored|sha256={sha256(written)}|source={args.backup.resolve()}")


if __name__ == "__main__":
    main()
