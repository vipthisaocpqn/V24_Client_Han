# -*- coding: utf-8 -*-
"""Đếm mật độ C0/006B trong capture remote V25 (baseline server gốc).

Dùng: python tools\\v25_006b_density_audit.py <c0_inner_records.json> [cap_root]
In số lần gửi 006B, thời điểm tương đối so với record đầu, và kích thước body.
"""
import collections
import json
import sys


def records(doc):
    if isinstance(doc, list):
        return doc
    if isinstance(doc, dict):
        for key in ("records", "inner_records", "items", "c0_inner_records"):
            if key in doc and isinstance(doc[key], list):
                return doc[key]
        for value in doc.values():
            if isinstance(value, list) and value and isinstance(value[0], dict):
                return value
    raise SystemExit("Khong tim thay danh sach record trong JSON")


def main():
    path = sys.argv[1]
    with open(path, encoding="utf-8") as f:
        doc = json.load(f)
    recs = records(doc)
    print("total_records=%d" % len(recs))
    if recs:
        print("keys=" + ",".join(sorted(recs[0].keys())))
    def op_of(r):
        for k in ("inner_opcode", "opcode", "inner_op", "op"):
            if k in r:
                return r[k]
        return None
    def ts_of(r):
        for k in ("ts", "timestamp", "time", "t", "ts_ms", "time_ms"):
            if k in r:
                return r[k]
        return None
    def body_of(r):
        for k in ("body_bytes", "body_len", "inner_body_len", "len", "size"):
            if k in r:
                return r[k]
        return None
    ops = collections.Counter(op_of(r) for r in recs)
    print("top_ops=%s" % ops.most_common(15))
    target = 0x006B if 0x006B in ops else 107 if 107 in ops else None
    if target is None:
        for op, count in ops.items():
            if str(op) in ("107", "0x6b", "0x006B", "006b"):
                target = op
                break
    print("006B_op_key=%r" % (target,))
    if target is None:
        return
    rows = [r for r in recs if op_of(r) == target]
    print("006B_count=%d" % len(rows))
    base = None
    for r in rows:
        ts = ts_of(r)
        if base is None and ts is not None:
            base = ts
        rel = None if (ts is None or base is None) else (ts - base)
        print("006B ts=%r rel=%r body=%r frame_keys=%s" % (
            ts, rel, body_of(r), ",".join(sorted(r.keys()))))


if __name__ == "__main__":
    main()
