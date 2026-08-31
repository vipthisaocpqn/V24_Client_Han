# -*- coding: utf-8 -*-
"""
analyze_pcap.py — Phân tích pcap/pcapng: tái tạo luồng TCP, phát hiện khung packet game.

Mục đích: so sánh protocol client Hàn (KR) với server V24 China TRƯỚC khi quyết định
đầu tư thời gian đồng bộ protocol (B2 trong quy trình reverse).

Dùng:
  python tools/analyze_pcap.py file.pcapng [file2 ...] [--ports 1303,1445,1991] [--top 10] [--dump DIR]

In ra: mỗi luồng TCP 2 chiều — số packet, bytes, 16 byte đầu (hex),
tỷ lệ mở bằng AA55 / kết thúc 55AA, độ dài phổ biến. --dump để xuất stream ra .bin.
"""
import struct
import sys
from pathlib import Path
from collections import defaultdict


def iter_pcap(path):
    """Yield (linktype, ts, raw_packet). Hỗ trợ pcapng + classic pcap."""
    data = Path(path).read_bytes()
    n = len(data)
    if data[:4] in (b"\xa1\xb2\xc3\xd4", b"\xd4\xc3\xb2\xa1"):
        le = data[:4] == b"\xd4\xc3\xb2\xa1"
        linktype = struct.unpack_from(("<" if le else ">") + "I", data, 20)[0]
        pos = 24
        while pos + 16 <= n:
            ts_sec, ts_usec, incl, orig = struct.unpack_from(("<" if le else ">") + "IIII", data, pos)
            pos += 16
            yield linktype, ts_sec + ts_usec / 1e6, data[pos:pos + incl]
            pos += incl
        return
    endian = "<"
    linktype = 1
    pos = 0
    while pos + 12 <= n:
        (bt, blen) = struct.unpack_from(endian + "II", data, pos)
        if blen < 12 or pos + blen > n:
            pos += 1  # recovery: block hong -> scan tim block hop le ke tiep
            continue
        body = data[pos + 8:pos + blen - 4]
        if bt == 0x0A0D0D0A:  # SHB — chot endian tu BOM
            endian = "<" if body[:4] == b"\x4d\x3c\x2b\x1a" else ">"
        elif bt == 1:  # IDB
            linktype = struct.unpack_from(endian + "H", body, 0)[0]
        elif bt == 6:  # EPB
            caplen = struct.unpack_from(endian + "I", body, 12)[0]
            if 0 < caplen <= len(body) - 20:
                pkt = body[20:20 + caplen]
                tsh, tsl = struct.unpack_from(endian + "II", body, 4)
                yield linktype, (tsh << 32 | tsl) / 1e6, pkt
        pos += blen


def strip_l2(linktype, pkt):
    if linktype == 1 and len(pkt) >= 14:
        et = struct.unpack_from(">H", pkt, 12)[0]
        off = 14
        while et in (0x8100, 0x88a8) and len(pkt) > off + 4:
            et = struct.unpack_from(">H", pkt, off + 2)[0]
            off += 4
        return et, off
    if linktype == 113 and len(pkt) >= 16:
        return 0x0800, 16
    if linktype in (101, 12, 14):
        return 0x0800, 0
    return None


def tcp_streams(path, port_filter=None):
    streams = defaultdict(list)
    for linktype, _ts, pkt in iter_pcap(path):
        l2 = strip_l2(linktype, pkt)
        if not l2:
            continue
        et, off = l2
        if et != 0x0800:
            continue
        ip = pkt[off:]
        if len(ip) < 20 or (ip[0] >> 4) != 4:
            continue
        ihl = (ip[0] & 0x0F) * 4
        if ip[9] != 6:
            continue
        src = ".".join(str(b) for b in ip[12:16])
        dst = ".".join(str(b) for b in ip[16:20])
        tcp = ip[ihl:]
        if len(tcp) < 20:
            continue
        sport, dport = struct.unpack_from(">HH", tcp, 0)
        if port_filter and sport not in port_filter and dport not in port_filter:
            continue
        doff = ((tcp[12] >> 4) & 0x0F) * 4
        payload = tcp[doff:]
        if not payload:
            continue
        seq = struct.unpack_from(">I", tcp, 4)[0]
        streams[(src, sport, dst, dport)].append((seq, payload))
    return streams


def reassemble(segments):
    """Ghép segment theo seq (đơn giản: sắp xếp, cắt overlap, đánh dấu GAP)."""
    if not segments:
        return b""
    base = min(s for s, _ in segments)
    segs = sorted((s - base, p) for s, p in segments)
    out = bytearray()
    end = 0
    for off, payload in segs:
        if off >= end:
            if off > end:
                out += b"|GAP|"
            out += payload
            end = off + len(payload)
        elif off + len(payload) > end:
            out += payload[end - off:]
            end = off + len(payload)
    return bytes(out)


def framing_stats(chunks):
    total = len(chunks)
    aa55 = sum(1 for c in chunks if len(c) >= 2 and c[:2] == b"\xaa\x55")
    tail = sum(1 for c in chunks if len(c) >= 2 and c[-2:] == b"\x55\xaa")
    lens = defaultdict(int)
    for c in chunks:
        lens[len(c)] += 1
    common = sorted(lens.items(), key=lambda kv: -kv[1])[:6]
    return aa55, tail, total, common


def analyze(path, port_filter=None, top=10, dump_dir=None):
    print("=== %s ===" % Path(path).name)
    streams = tcp_streams(path, port_filter)
    conv = defaultdict(list)
    for (src, sp, dst, dp), segs in streams.items():
        key = tuple(sorted([(src, sp), (dst, dp)]))
        conv[key].append(((src, sp, dst, dp), segs))
    ranked = sorted(conv.items(), key=lambda kv: -sum(len(s) for _, ss in kv[1] for s in ss))
    print("streams=%d  conversations=%d" % (len(streams), len(conv)))
    shown = 0
    for key, dirs in ranked:
        total_pkts = sum(len(s) for _, ss in dirs for s in ss)
        if total_pkts < 3:
            continue
        if shown >= top:
            break
        shown += 1
        print("\n--- Conv %s:%s <-> %s:%s (%d pkts) ---" % (
            key[0][0], key[0][1], key[1][0], key[1][1], total_pkts))
        for (src, sp, dst, dp), segs in dirs:
            data = reassemble(segs)
            chunks = [p for _, p in sorted(segs)]
            aa, tail, total, common = framing_stats(chunks)
            print("  %s:%s -> %s:%s  pkts=%d bytes=%d" % (src, sp, dst, dp, total, len(data)))
            print("    first16: %s" % data[:16].hex(" "))
            print("    starts_AA55=%d/%d  ends_55AA=%d/%d" % (aa, total, tail, total))
            print("    top_lens: " + ", ".join("%d x%d" % (l, c) for l, c in common))
            if dump_dir:
                d = Path(dump_dir)
                d.mkdir(parents=True, exist_ok=True)
                name = "%s__%d-%s__%d-%s.bin" % (Path(path).stem, sp, src.replace(".", "_"), dp, dst.replace(".", "_"))
                (d / name).write_bytes(data)
    print()


def main():
    args = sys.argv[1:]
    ports, top, dump, files = None, 10, None, []
    i = 0
    while i < len(args):
        a = args[i]
        if a == "--ports" and i + 1 < len(args):
            ports = set(int(x) for x in args[i + 1].split(","))
            i += 2
        elif a == "--top" and i + 1 < len(args):
            top = int(args[i + 1])
            i += 2
        elif a == "--dump" and i + 1 < len(args):
            dump = args[i + 1]
            i += 2
        else:
            files.append(a)
            i += 1
    if not files:
        print(__doc__)
        return
    for f in files:
        analyze(f, ports, top, dump)


if __name__ == "__main__":
    main()

