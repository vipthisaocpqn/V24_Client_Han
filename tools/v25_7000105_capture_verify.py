# -*- coding: utf-8 -*-
"""Xác minh capture remote 7000105: delta 006B khi học + contract login sau relog.

Chạy: python tools\\v25_7000105_capture_verify.py
Không sửa dữ liệu, chỉ đọc c0_inner_records.json + markers.jsonl.
"""
import json
import os

CAP_ROOT = r"D:\HKV25\HKF_V25_2"
BASE_CAP = "CAP_UI_20260917_184808_V25_login_ch_n_server_ch_n_nhan_vat_vao_map"
TARGET_CAPS = [
    "CAP_UI_20260922_110005_V25_thao_t_c",
    "CAP_UI_20260922_110138_V25_thao_t_c",
]

PID_7000105_LE = bytes.fromhex("29d06a00")   # 7000105 = 0x6AD029
PID_7000104_LE = bytes.fromhex("10ab6a00")   # 7000104 = 0x6AAB10


def load_records(cap):
    path = os.path.join(CAP_ROOT, cap, "c0_inner_records.json")
    with open(path, encoding="utf-8") as f:
        doc = json.load(f)
    if isinstance(doc, dict) and "records" in doc:
        recs = doc["records"]
    elif isinstance(doc, list):
        recs = doc
    else:
        recs = list(doc.values())[0]
    return recs


def body_of(rec):
    return bytes.fromhex((rec.get("body_hex") or "").replace(" ", ""))


def op_of(rec):
    return (rec.get("opcode_hex") or "").lower().replace(" ", "")


def label_of(rec):
    return (rec.get("operation_label") or rec.get("operation_step_id") or "").strip()


def idx_of(rec):
    return rec.get("outer_frame_index")


def summarize(cap):
    recs = load_records(cap)
    print("=" * 72)
    print("CAPTURE:", cap)
    print("total_c0_records=%d" % len(recs))
    ops = {}
    for r in recs:
        ops[op_of(r)] = ops.get(op_of(r), 0) + 1
    print("op_histogram=" + ", ".join(
        "%s x%d" % (k, v) for k, v in sorted(ops.items(), key=lambda kv: -kv[1])))

    sixb = [r for r in recs if op_of(r) in ("0x006b", "0x6b")]
    print("006B_count=%d" % len(sixb))
    bodies = [body_of(r) for r in sixb]
    for i, (r, b) in enumerate(zip(sixb, bodies)):
        off105 = b.find(PID_7000105_LE)
        off104 = b.find(PID_7000104_LE)
        print("  006B#%d frame=%s len=%d off7000105=%s off7000104=%s v402=%d v554=%d label=%r" % (
            i, idx_of(r), len(b),
            off105, off104,
            b[402] if len(b) > 402 else -1,
            b[554] if len(b) > 554 else -1,
            label_of(r)[:48]))
        if off105 >= 0:
            print("    record8B_at_%d: %s" % (
                off105, b[off105:off105 + 8].hex(" ")))

    for i in range(1, len(bodies)):
        a, b = bodies[i - 1], bodies[i]
        if len(a) != len(b):
            print("  DIFF 006B#%d->%d: len %d -> %d" % (i - 1, i, len(a), len(b)))
            continue
        diffs = [j for j in range(len(a)) if a[j] != b[j]]
        if diffs:
            print("  DIFF 006B#%d->%d: %d byte thay doi, offsets=%s" % (
                i - 1, i, len(diffs), diffs[:24]))

    for want in ("0x0045", "0x000a", "0x0561", "0x0009", "0x0076"):
        rows = [r for r in recs if op_of(r) == want]
        if rows:
            print("  op %s: %d lan (frames=%s)" % (
                want, len(rows), [idx_of(r) for r in rows][:20]))
    return recs, sixb, bodies


def markers(cap):
    path = os.path.join(CAP_ROOT, cap, "markers.jsonl")
    if not os.path.exists(path):
        return
    print("-- markers --")
    with open(path, encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line:
                continue
            try:
                m = json.loads(line)
            except ValueError:
                continue
            print("   %s | %s" % (m.get("ts") or m.get("time") or "?",
                                   m.get("label") or m.get("note") or m))


def main():
    base_recs = load_records(BASE_CAP)
    base_bodies = [body_of(r) for r in base_recs if op_of(r) in ("0x006b", "0x6b")]
    print("BASELINE %s: 006B_count=%d lens=%s" % (
        BASE_CAP, len(base_bodies), sorted(set(len(b) for b in base_bodies))))

    results = {}
    for cap in TARGET_CAPS:
        results[cap] = summarize(cap)
        markers(cap)

    print("=" * 72)
    print("SO SANH CHEO 006B")
    b105 = results[TARGET_CAPS[0]][2]
    b138 = results[TARGET_CAPS[1]][2]
    for j, bb in enumerate(base_bodies):
        for k, c in enumerate(b105):
            if len(bb) == len(c):
                d = [t for t in range(len(bb)) if bb[t] != c[t]]
                if len(d) <= 8:
                    print("  baseline#%d vs 110005#%d: %d byte thay doi, offsets=%s" % (
                        j, k, len(d), d[:24]))
    for k, c in enumerate(b138):
        for m, e in enumerate(b105):
            if len(c) == len(e):
                d = [t for t in range(len(c)) if c[t] != e[t]]
                if len(d) <= 4:
                    print("  110005#%d vs 110138#%d: %d byte thay doi, offsets=%s" % (
                        m, k, len(d), d[:24]))
        for m, e in enumerate(base_bodies):
            if len(c) == len(e):
                d = [t for t in range(len(c)) if c[t] != e[t]]
                if len(d) <= 8:
                    print("  baseline#%d vs 110138#%d: %d byte thay doi, offsets=%s" % (
                        m, k, len(d), d[:24]))


if __name__ == "__main__":
    main()
