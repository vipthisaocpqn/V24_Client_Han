#!/usr/bin/env python3
"""Patch the V25 class-23 skill UI to render ranks for status slots 18/19.

The client already receives the correct PID/level pairs in opcode 0x006B.  Its
class-23 label mapper, however, returns -1 for both slots, so the rank binding
is skipped.  This patch adds exact mappings 18 -> label 12 and 19 -> label 13,
and lets status slot 19 share the same parent UI group as slot 18.

Only the fixed, hash-checked YGOnline.exe image is changed.  YBOnline.exe stays
as the pristine comparison image.  A byte-identical backup is created before
the first write.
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
    args = parser.parse_args()

    data = args.client.read_bytes()
    pe = pefile.PE(data=data, fast_load=True)
    current_state = state(data, pe)
    print(f"state={current_state}|sha256={sha256(data)}|path={args.client.resolve()}")

    if not args.apply:
        return
    if current_state == "patched":
        print("result=already_patched")
        return
    if current_state != "original" or sha256(data) != ORIGINAL_SHA256:
        raise SystemExit("refusing to patch: client bytes/hash do not match the audited image")

    if args.backup.exists():
        backup_data = args.backup.read_bytes()
        if sha256(backup_data) != ORIGINAL_SHA256:
            raise SystemExit("refusing to overwrite a non-matching existing backup")
    else:
        shutil.copy2(args.client, args.backup)

    patched = bytearray(data)
    label_offset = raw_offset(pe, LABEL_MAPPER_VA)
    group_offset = raw_offset(pe, GROUP_EXCLUSION_IMMEDIATE_VA)
    patched[label_offset : label_offset + len(PATCHED_LABEL_MAPPER)] = PATCHED_LABEL_MAPPER
    patched[group_offset] = 0x7F
    args.client.write_bytes(patched)

    written = args.client.read_bytes()
    written_pe = pefile.PE(data=written, fast_load=True)
    if state(written, written_pe) != "patched":
        raise SystemExit("post-write verification failed")
    print(
        f"result=patched|sha256={sha256(written)}|backup={args.backup.resolve()}"
    )


if __name__ == "__main__":
    main()
