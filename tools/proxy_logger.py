# -*- coding: utf-8 -*-
"""
proxy_logger.py — TCP proxy 1303 <-> LS thật, log mọi bytes 2 chiều (hex + decode).

Mục đích: bắt chính xác client YGOnline gửi/nhận gì với LS để debug pha client thoát.
LS thật phải đang nghe port khác (vd 1304) — proxy nghe 1303 forward sang.

Dùng:
  1. Đổi LS port sang 1304 (config LS: 游戏登陆服务器端口=1304) — hoặc chạy LS thật trên 1303
     và proxy nghe 1305... (xem hướng dẫn trong launcher)
  2. python tools/proxy_logger.py <listen_port> <target_host> <target_port>
"""
import socket
import struct
import threading
import sys


def hx(b, n=None):
    if n:
        b = b[:n]
    return b.hex(" ")


def decode_packet(b):
    """Cố gắng decode 1 frame LS: 01 80/17 80/0b 81/64 80... trả mô tả."""
    if len(b) < 2:
        return "?"
    head = b[:2]
    names = {b"\x01\x80": "MSG/LOGIN-OK", b"\x17\x80": "SERVERLIST",
             b"\x0b\x81": "VERSION", b"\x64\x80": "GS-ENDPOINT", b"\x00\x80": "LOGIN-REQ"}
    name = names.get(head, head.hex(" "))
    return name


class Pipe(threading.Thread):
    def __init__(self, src, dst, label):
        super().__init__(daemon=True)
        self.src = src
        self.dst = dst
        self.label = label
        self.alive = True

    def run(self):
        try:
            buf = b""
            while self.alive:
                data = self.src.recv(65536)
                if not data:
                    break
                buf += data
                # in ra theo chunk kèm decode header đầu
                print("[%s] %d bytes: %s %s" % (self.label, len(data), hx(data, 32), decode_packet(data) if len(data) > 4 else ""))
                try:
                    self.dst.sendall(data)
                except OSError:
                    break
        except OSError:
            pass


def main():
    listen_port = int(sys.argv[1]) if len(sys.argv) > 1 else 1305
    target_host = sys.argv[2] if len(sys.argv) > 2 else "127.0.0.1"
    target_port = int(sys.argv[3]) if len(sys.argv) > 3 else 1303
    srv = socket.socket()
    srv.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    srv.bind(("0.0.0.0", listen_port))
    srv.listen(5)
    print("PROXY nghe 0.0.0.0:%d -> %s:%d (log tung byte 2 chieu)" % (listen_port, target_host, target_port))
    while True:
        c, a = srv.accept()
        print("=== client nối:", a)
        try:
            t = socket.create_connection((target_host, target_port), timeout=5)
        except Exception as e:
            print("Không nối được target:", e)
            c.close()
            continue
        Pipe(c, t, "C->LS").start()
        Pipe(t, c, "LS->C").start()


if __name__ == "__main__":
    main()
