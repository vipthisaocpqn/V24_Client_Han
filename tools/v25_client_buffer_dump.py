#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Đọc READ-ONLY các bảng trạng thái skill trong bộ nhớ client V25 đang chạy.

Mục đích: lấy ground truth cho câu hỏi "vì sao 7000601/7000602 hiển thị 0".
Không ghi, không sửa, không inject. Chỉ OpenProcess(PROCESS_VM_READ) + ReadProcessMemory.

Bảng cần đọc (từ disassembly YGOnline.exe):
  0x24371E8  36 entry x 8B (pid, level)  <- parser 0xA69090 (body+0x320)
  0x243AEA8  36 entry x 8B (pid, level)  <- parser 0xA699F0 (body+0x320)
  0x2437308  18 dword                    <- body+0x2d6
  0x24375A0  class id (int) do client suy ra từ char+0x28
  0x3CEFF4A..0x3CEFF52  các cờ class (byte) điều khiển mapper nhãn/nhóm

Cách dùng:
  python tools/v25_client_buffer_dump.py            # tự tìm YGOnline.exe
  python tools/v25_client_buffer_dump.py --pid 1234
  python tools/v25_client_buffer_dump.py --loop 10  # lấy 10 mẫu, mỗi 2 giây
"""
from __future__ import annotations

import argparse
import ctypes
import struct
import sys
import time
from ctypes import wintypes

PROCESS_VM_READ = 0x0010
PROCESS_QUERY_INFORMATION = 0x0400

BASE1 = 0x24371E8
BASE2 = 0x243AEA8
TABLE_18 = 0x2437308
# Client handler 0xA69480 copies three auxiliary arrays from the same
# character-status body.  The class-23 special family 7000600 consumes these
# arrays at 0x705A77..0x705C12 instead of reading BASE1 directly.
AUX_RANK_PID = 0x24339F0       # 76 x uint32, source body +0x58
AUX_RANK_LEVEL = 0x2433B20     # 76 x uint16, source body +0x188
AUX_RANK_MAX = 0x2433BB8       # 76 x uint16, source body +0x220
AUX_RANK_ENTRIES = 76
CLASS_ID = 0x24375A0
FLAGS = [(name, 0x3CEFF40 + i) for i, name in enumerate(
    ["4A", "4B", "4C", "4D", "4E", "4F", "50", "51", "52"], start=0x0A)]
# flags are contiguous bytes 0x3CEFF4A..0x3CEFF52
FLAG_ADDR = 0x3CEFF4A
FLAG_NAMES = {
    0x3CEFF4A: "class11 (0x0B)",
    0x3CEFF4B: "class12 (0x0C)",
    0x3CEFF4C: "class13 (0x0D)",
    0x3CEFF4D: "class14 (0x0E)",
    0x3CEFF4E: "class16 (0x10)",
    0x3CEFF4F: "class17 (0x11)",
    0x3CEFF50: "class18 (0x12)",
    0x3CEFF51: "class19 (0x13)",
    0x3CEFF52: "class23 (0x17)",
}

k32 = ctypes.WinDLL("kernel32", use_last_error=True)

# --- group-anchor probing -------------------------------------------------
# builder1 (0xC1AE60) gets a per-group anchor by `group`:
#     mov edx, [0x3CEBBD4]
#     mov edx, [edx + group*4 + 0x53C]
# This anchor may register PIDs at +0x150 with stride 0x1A0.
#
# IMPORTANT: after matching a PID, C1AE60 creates a 0x570-byte CHILD via
# E121C0 and passes that child to E18900 at C1B3B9. E18900 writes the child
# fields +0x544/+0x548.  In the live class-23 sample, group 18 itself resolves
# to the 7000601 E121C0 child, so never infer rank from this anchor alone.
PANEL_PTR = 0x3CEBBD4
GROUP_CONTAINER_ARRAY = 0x53C # panel + group*4
CONTAINER_COUNT = 0x334       # PIDs registered in this group container
CONTAINER_ENTRIES = 0x150     # PID entries, stride 0x1A0
ENTRY_STRIDE = 0x1A0

# E121C0 constructs the object passed to E18900 by C1AE60.  Its constructor
# writes this vtable, and its catalog lookup writes the exact skill PID at
# child+0x54.  These two invariant fields allow a read-only heap scan to find
# the real rank child without guessing a panel array offset.
RANK_CHILD_VTABLE = 0x11B5710
RANK_CHILD_SIZE = 0x570
RANK_CHILD_PID = 0x54
RANK_CHILD_REQUIRED_JOB = 0xB8
RANK_CHILD_CONFIG_EFFECT = 0x394
RANK_CHILD_UI_GATE = 0x2FE
RANK_CHILD_LEVEL = 0x544
RANK_CHILD_MAX_LEVEL = 0x548
PARENT_CHILD_ARRAY = 0x338
PARENT_CHILD_COUNT = 0x334
RANK_CHILD_PROBE_PIDS = (
    7004101, 7004102,  # known-good 1/10 controls
    7000601, 7000602,  # reported 0/1 controls
    7006101, 7006102, 7006201, 7006202,
)

MEM_COMMIT = 0x1000
MEM_PRIVATE = 0x20000
READABLE_PROTECT = {0x02, 0x04, 0x08, 0x20, 0x40, 0x80}


class MEMORY_BASIC_INFORMATION(ctypes.Structure):
    _fields_ = [
        ("BaseAddress", ctypes.c_void_p),
        ("AllocationBase", ctypes.c_void_p),
        ("AllocationProtect", wintypes.DWORD),
        ("RegionSize", ctypes.c_size_t),
        ("State", wintypes.DWORD),
        ("Protect", wintypes.DWORD),
        ("Type", wintypes.DWORD),
    ]


def slot_group(slot):
    """Nhóm hiển thị theo nhánh class-23 (nhánh client đang chạy)."""
    return (slot // 3) * 3


def slot_group_class12(slot):
    """Nhóm hiển thị theo nhánh class-12 (nhánh báo cáo 76 giả định)."""
    if slot < 0x12:
        return (slot // 3) * 3
    return 0x12 + ((slot - 0x12) // 4) * 4


def find_pid(exe_name="YGOnline.exe"):
    import subprocess
    out = subprocess.run(
        ["tasklist", "/FI", "IMAGENAME eq %s" % exe_name, "/FO", "CSV", "/NH"],
        capture_output=True, text=True).stdout
    for line in out.splitlines():
        parts = [p.strip('"') for p in line.split('","')]
        if len(parts) >= 2 and parts[0].lower() == exe_name.lower():
            return int(parts[1])
    return None


def open_proc(pid):
    h = k32.OpenProcess(PROCESS_VM_READ | PROCESS_QUERY_INFORMATION, False, pid)
    if not h:
        raise OSError("OpenProcess failed (err=%d). Cần quyền Administrator/SeDebugPrivilege." % ctypes.get_last_error())
    return h


def read(h, addr, size):
    buf = ctypes.create_string_buffer(size)
    n = ctypes.c_size_t(0)
    ok = k32.ReadProcessMemory(h, ctypes.c_void_p(addr), buf, size, ctypes.byref(n))
    if not ok or n.value != size:
        return None
    return buf.raw


def dump(pid, show_all=False, scan_children=False):
    h = open_proc(pid)
    try:
        print("=" * 72)
        print("PID %d   thời điểm %s" % (pid, time.strftime("%Y-%m-%d %H:%M:%S")))
        for cname, caddr in (("class id A [0x24375A0] (char+0x28)", CLASS_ID),
                             ("class id B [0x24338E0] (entity job)", 0x24338E0),
                             ("class id C [0x3CF029C] (per-slot 0x88 stride)", 0x3CF029C)):
            raw = read(h, caddr, 4)
            print("%-42s = %s" % (cname, struct.unpack("<i", raw)[0] if raw else "(unreadable)"))
        fraw = read(h, FLAG_ADDR, 9)
        if fraw:
            active = [FLAG_NAMES.get(FLAG_ADDR + i, hex(FLAG_ADDR + i))
                      for i, b in enumerate(fraw) if b]
            print("cờ class bật      : %s" % (", ".join(active) if active else "(không cờ nào)"))
            print("  raw 0x3CEFF4A..52: %s" % fraw.hex(" "))

        for label, base in (("table1 0x24371E8", BASE1), ("table2 0x243AEA8", BASE2)):
            raw = read(h, base, 36 * 8)
            print("\n--- %s (36 x pid/level) ---" % label)
            if not raw:
                print("  (không đọc được)")
                continue
            hits = []
            for i in range(36):
                pid_v, lv = struct.unpack_from("<II", raw, i * 8)
                if pid_v or lv:
                    hits.append((i, pid_v, lv))
            if not hits:
                print("  (toàn bộ = 0)")
            for i, pid_v, lv in (hits if show_all else hits):
                tag = ""
                if 7000000 <= pid_v <= 7009999:
                    tag = "  <-- job14 family %d" % (pid_v - pid_v % 10)
                print("  idx %2d  pid=%-9d level=%-4d%s" % (i, pid_v, lv, tag))

        raw = read(h, TABLE_18, 18 * 4)
        if raw:
            print("\n--- 0x2437308 (18 dword, từ body+0x2d6) ---")
            print("  " + " ".join("0x%08X" % v for v in struct.unpack("<18I", raw)))

        dump_class23_special_rank_contract(h)

        dump_group_containers(h)
        if scan_children:
            dump_rank_children(h)

    finally:
        k32.CloseHandle(h)


def dump_class23_special_rank_contract(h):
    """Show the separate rank contract used by class-23 family 7000600.

    This is deliberately read-only.  For parent PID 7000600, the client
    builder at 0x705A14 fixes base index 18 and writes child+0x544/+0x548
    only when AUX_RANK_MAX[index] > 1.  BASE1 can therefore contain rank 7
    while the rendered widget remains its constructor default 0/1.
    """
    raw_pid = read(h, AUX_RANK_PID, AUX_RANK_ENTRIES * 4)
    raw_level = read(h, AUX_RANK_LEVEL, AUX_RANK_ENTRIES * 2)
    raw_max = read(h, AUX_RANK_MAX, AUX_RANK_ENTRIES * 2)
    print("\n--- class23 special-rank auxiliary contract (handler body +0x58/+0x188/+0x220) ---")
    if not raw_pid or not raw_level or not raw_max:
        print("  (không đọc được một hoặc nhiều bảng phụ)")
        return

    pids = struct.unpack("<%dI" % AUX_RANK_ENTRIES, raw_pid)
    levels = struct.unpack("<%dH" % AUX_RANK_ENTRIES, raw_level)
    maxima = struct.unpack("<%dH" % AUX_RANK_ENTRIES, raw_max)
    focus = set(range(16, 24))
    focus.update(i for i, value in enumerate(pids) if value in (7000601, 7000602))
    for index in sorted(focus):
        pid_v, level, maximum = pids[index], levels[index], maxima[index]
        note = ""
        if index in (18, 19):
            note = "  <-- special family indexes expected by 0x705A14"
        if pid_v in (7000601, 7000602):
            note += "  <-- special PID"
        print("  idx %2d  pid=%-9d rankWord=%-4d maxWord=%-4d%s" %
              (index, pid_v, level, maximum, note))


def dump_group_containers(h, focus_slots=(20, 21), probes=((7000601, 7), (7000602, 7))):
    """Read a group anchor; it may itself be an E121C0 rank child.

    --scan-children is authoritative for displayed level/max-level fields.
    """
    praw = read(h, PANEL_PTR, 4)
    print("\n--- group-anchor probe (may be an E121C0 rank child; not rank evidence) ---")
    if not praw:
        print("  không đọc được con trỏ panel [0x%08X]" % PANEL_PTR)
        return
    panel = struct.unpack("<I", praw)[0]
    print("  panel [0x%08X] = 0x%08X" % (PANEL_PTR, panel))
    if not panel:
        print("  panel NULL — chưa vào world hoặc chưa mở bảng kỹ năng.")
        return

    # inspect class-23 and class-12 group containers for the focus slots
    groups = {}
    for slot in focus_slots:
        for gname, g in (("class23", slot_group(slot)), ("class12", slot_group_class12(slot))):
            groups.setdefault(g, []).append((gname, slot))

    for g in sorted(groups):
        addr = panel + GROUP_CONTAINER_ARRAY + g * 4
        wraw = read(h, addr, 4)
        wp = struct.unpack("<I", wraw)[0] if wraw else None
        print("\n  group %-3d (panel+0x%X) container=0x%08X   used by %s"
              % (g, GROUP_CONTAINER_ARRAY + g * 4, wp or 0,
                 ", ".join("%s slot %d" % (n, s) for n, s in groups[g])))
        if not wp:
            print("       -> group container has not been created")
            continue
        cnt = read(h, wp + CONTAINER_COUNT, 4)
        n = struct.unpack("<i", cnt)[0] if cnt else 0
        print("       +0x334 registeredPidCount = %d" % n)
        # PID list registered in this group container (+0x150, stride 0x1A0)
        reg = []
        for k in range(max(0, min(n, 40))):
            e = read(h, wp + CONTAINER_ENTRIES + k * ENTRY_STRIDE, 4)
            if e:
                v = struct.unpack("<i", e)[0]
                if v:
                    reg.append(v)
        print("       registered PIDs = %s" % (reg if reg else "(empty)"))
        for pid_want, lvl_want in probes:
            print("       %s trong danh sách? %s" % (pid_want, "CÓ" if pid_want in reg else "KHÔNG"))


def iter_private_readable_regions(h):
    """Yield committed, readable private regions; read-only VirtualQueryEx."""
    k32.VirtualQueryEx.argtypes = [wintypes.HANDLE, ctypes.c_void_p,
                                   ctypes.POINTER(MEMORY_BASIC_INFORMATION), ctypes.c_size_t]
    k32.VirtualQueryEx.restype = ctypes.c_size_t
    address = 0x10000
    limit = 0x80000000  # YGOnline.exe is a 32-bit process.
    mbi = MEMORY_BASIC_INFORMATION()
    while address < limit:
        result = k32.VirtualQueryEx(h, ctypes.c_void_p(address), ctypes.byref(mbi), ctypes.sizeof(mbi))
        if not result:
            break
        base = int(mbi.BaseAddress or 0)
        size = int(mbi.RegionSize)
        if size <= 0:
            break
        protect = int(mbi.Protect) & 0xFF
        if (mbi.State == MEM_COMMIT and mbi.Type == MEM_PRIVATE and
                protect in READABLE_PROTECT and not (int(mbi.Protect) & 0x100)):
            yield base, size
        address = max(address + 0x1000, base + size)


def dump_rank_children(h, wanted=RANK_CHILD_PROBE_PIDS):
    """Find actual E121C0 children by vtable + child+0x54 PID.

    Multiple candidates are possible after UI refreshes.  Every result is an
    actual child-shaped object and its +0x544/+0x548 fields can be compared to
    the incoming status table.  No process memory is written.
    """
    print("\n--- E121C0 rank-child scan (read-only heap scan) ---")
    wanted_bytes = {pid: struct.pack("<I", pid) for pid in wanted}
    matches = []
    chunk_size = 1024 * 1024
    for base, size in iter_private_readable_regions(h):
        offset = 0
        carry = b""
        while offset < size:
            take = min(chunk_size, size - offset)
            block = read(h, base + offset, take)
            if not block:
                offset += take
                carry = b""
                continue
            data = carry + block
            data_base = base + offset - len(carry)
            for pid, pattern in wanted_bytes.items():
                cursor = 0
                while True:
                    found = data.find(pattern, cursor)
                    if found < 0:
                        break
                    child = data_base + found - RANK_CHILD_PID
                    cursor = found + 1
                    raw = read(h, child, RANK_CHILD_SIZE)
                    if not raw or len(raw) != RANK_CHILD_SIZE:
                        continue
                    vtable, child_pid = struct.unpack_from("<II", raw, 0)[0], struct.unpack_from("<I", raw, RANK_CHILD_PID)[0]
                    if vtable != RANK_CHILD_VTABLE or child_pid != pid:
                        continue
                    required_job = struct.unpack_from("<b", raw, RANK_CHILD_REQUIRED_JOB)[0]
                    config_effect = struct.unpack_from("<i", raw, RANK_CHILD_CONFIG_EFFECT)[0]
                    ui_gate = struct.unpack_from("<H", raw, RANK_CHILD_UI_GATE)[0]
                    level = struct.unpack_from("<I", raw, RANK_CHILD_LEVEL)[0]
                    max_level = struct.unpack_from("<I", raw, RANK_CHILD_MAX_LEVEL)[0]
                    item = (child, pid, required_job, config_effect, ui_gate, level, max_level)
                    if item not in matches:
                        matches.append(item)
            carry = data[-(RANK_CHILD_PID + 4):]
            offset += take
    if not matches:
        print("  no E121C0 child found for %s" % (", ".join(str(x) for x in wanted)))
        print("  Open the ascension skill tab, then rerun with the same elevation as YGOnline.exe.")
        return
    for child, pid, required_job, config_effect, ui_gate, level, max_level in sorted(matches):
        print("  child=0x%08X pid=%d level=%d maxLevel=%d requiredJob=%d effect=%d uiGate=%d"
              % (child, pid, level, max_level, required_job, config_effect, ui_gate))
    dump_rank_child_references(h, matches)


def dump_rank_child_references(h, matches):
    """Find read-only references to actual rank children.

    The confirmed rank writer at 0x705FD5 addresses a child as
    ``parent + index*4 + 0x338``.  This probe distinguishes a visible child
    that is attached to that updater array from one only attached directly to
    the panel's group-anchor array.
    """
    print("\n--- E121C0 child reference probe (read-only) ---")
    children = {item[0]: item[1] for item in matches}
    patterns = {child: struct.pack("<I", child) for child in children}
    refs = {child: [] for child in children}
    panel_raw = read(h, PANEL_PTR, 4)
    panel = struct.unpack("<I", panel_raw)[0] if panel_raw else 0
    chunk_size = 1024 * 1024
    for base, size in iter_private_readable_regions(h):
        offset = 0
        carry = b""
        while offset < size:
            take = min(chunk_size, size - offset)
            block = read(h, base + offset, take)
            if not block:
                offset += take
                carry = b""
                continue
            data = carry + block
            data_base = base + offset - len(carry)
            for child, pattern in patterns.items():
                cursor = 0
                while True:
                    found = data.find(pattern, cursor)
                    if found < 0:
                        break
                    ref = data_base + found
                    cursor = found + 1
                    if ref != child and ref not in refs[child]:
                        refs[child].append(ref)
            carry = data[-3:]
            offset += take

    for child, pid in sorted(children.items()):
        shown = 0
        print("  pid=%d child=0x%08X" % (pid, child))
        for ref in sorted(refs[child]):
            role = None
            if panel and ref >= panel + GROUP_CONTAINER_ARRAY and (ref - panel - GROUP_CONTAINER_ARRAY) % 4 == 0:
                group = (ref - panel - GROUP_CONTAINER_ARRAY) // 4
                if 0 <= group < 64:
                    role = "panel group-anchor[%d]" % group
            parent = ref - PARENT_CHILD_ARRAY
            parent_raw = read(h, parent, PARENT_CHILD_ARRAY + 4)
            if parent_raw:
                vtable = struct.unpack_from("<I", parent_raw, 0)[0]
                count = struct.unpack_from("<i", parent_raw, PARENT_CHILD_COUNT)[0]
                if 0x01000000 <= vtable <= 0x02000000 and 0 <= count <= 16:
                    role = (role + "; " if role else "") + "updater-array parent=0x%08X count=%d vtable=0x%08X" % (parent, count, vtable)
            if role:
                print("    ref=0x%08X  %s" % (ref, role))
                shown += 1
                if shown >= 12:
                    print("    ... additional references omitted")
                    break
        if not shown:
            print("    no panel/updater-array reference identified")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--pid", type=int)
    ap.add_argument("--loop", type=int, default=1)
    ap.add_argument("--interval", type=float, default=2.0)
    ap.add_argument("--all", action="store_true")
    ap.add_argument("--scan-children", action="store_true",
                    help="read-only scan for selected normal and exceptional E121C0 rank children")
    args = ap.parse_args()

    pid = args.pid or find_pid()
    if not pid:
        print("Không tìm thấy YGOnline.exe đang chạy. Mở client rồi chạy lại, hoặc dùng --pid.")
        return 2
    for i in range(max(1, args.loop)):
        dump(pid, args.all, args.scan_children)
        if i + 1 < args.loop:
            time.sleep(args.interval)
    return 0


if __name__ == "__main__":
    sys.exit(main())
