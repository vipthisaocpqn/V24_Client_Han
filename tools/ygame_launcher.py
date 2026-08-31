# -*- coding: utf-8 -*-
"""
ygame_launcher.py — Launcher đăng nhập game V24 (client Yulgang China mod Việt hóa)

Flow (decode từ pcap 42.96.13.210 + đối chiếu LS/loginServer/Player.cs):
  1. TCP tới LS port (client mod hardcode 8688; LS src mặc định 1303)
  2. 0x8000 得到ID: user/pass -> LS verify DB -> OK trả 0x800C packet
  3. 0x800E 版本验证: LS trả "LOGIN_SERVER_00..."
  4. 0x8016 得到服务器列表: server list + kênh
  5. 0x8010 选定服务器列表: chọn server -> trả IP:port GS -> launch YGOnline.exe

Chạy:  python tools/ygame_launcher.py
"""
import os
import socket
import struct
import subprocess
import sys
import tkinter as tk
from tkinter import ttk

APP_TITLE = "V24 — Launcher đăng nhập"
ROOT = (
    os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    if not getattr(sys, "frozen", False)
    else os.path.dirname(os.path.abspath(sys.executable))
)

LS_HOST_DEFAULT = "127.0.0.1"
LS_PORT_DEFAULT = 8688
CLIENT_EXE = os.path.join(ROOT, "Client", "YGOnline.exe")
CLIENT_DIR = os.path.join(ROOT, "Client")


def hx(s):
    return bytes.fromhex(s.replace(" ", ""))


class LsClient:
    """TCP tới LS, nói protocol login Yulgang China (theo Player.cs)."""

    def __init__(self, host, port, log=print):
        self.host = host
        self.port = port
        self.log = log
        self.sock = None

    def connect(self):
        self.sock = socket.create_connection((self.host, self.port), timeout=5)
        self.log("Đã nối LS %s:%s" % (self.host, self.port))

    def close(self):
        if self.sock:
            try:
                self.sock.close()
            except OSError:
                pass
            self.sock = None

    def recv_exact(self, n):
        buf = b""
        while len(buf) < n:
            chunk = self.sock.recv(n - len(buf))
            if not chunk:
                raise ConnectionError("LS ngắt kết nối")
            buf += chunk
        return buf

    def send_login(self, user, passw):
        """0x8000 — frame: [00 80][len2][userlen1][user][passlen1][pass][extra].

        len2 = số byte TỪ đầu opcode tới cuối frame (= 2 + 2 + data_len).
        Data khả sát pcap: 0b 00 <user> 0c 00 <pass> 04 00 00 00 01 00
        """
        u = user.encode("gb18030")
        p = passw.encode("gb18030")
        data = (
            bytes([len(u)]) + u
            + bytes([len(p)]) + p
            + hx("04000000")      # 04 00 00 00
            + hx("0100")          # 01 00
        )
        frame_len = 2 + 2 + len(data)  # opcode(2) + len field(2) + data
        body = hx("0080") + struct.pack("<H", frame_len) + data
        self.sock.sendall(body)
        self.log("→ 0x8000 login (user=%s, frame=%d bytes)" % (user, len(body)))

    def recv_packet(self, timeout=5):
        """Nhận 1 frame từ LS. 3 dạng thấy trong code Player.cs:
        1. `01 80 [len2 LE] ...`    — msg/login-ok (len LE, gồm cả header 4 byte)
        2. `0B 81 [len2 BE] ...`    — version reply (0B81...; len = 0x28xx BE chứa cả frame)
        3. `17 80 [len2 LE] ...`    — serverlist
        """
        self.sock.settimeout(timeout)
        head = self.recv_exact(2)
        if head == b"\x01\x80" or head == b"\x17\x80":
            ln = struct.unpack("<H", self.recv_exact(2))[0]
            rest = self.recv_exact(max(0, ln - 4))
            return head + struct.pack("<H", ln) + rest
        if head == b"\x0b\x81":
            # version reply: len LE tại [2:4] = số byte SAU header 4 byte (gồm cả đuôi 55 46)
            ln = struct.unpack("<H", self.recv_exact(2))[0]
            rest = self.recv_exact(ln)
            return head + struct.pack("<H", ln) + rest
        # không nhận diện — đọc thêm 1 lần nua coi có gì (trả raw cho debug)
        try:
            self.sock.settimeout(0.5)
            more = self.sock.recv(4096)
        except OSError:
            more = b""
        return head + more

    def request_version(self):
        """0x800E — gửi bare opcode 2 byte (Player.cs chỉ switch 2 byte đầu; handler tự đọc thêm nếu cần)."""
        self.sock.sendall(hx("0e80"))
        self.log("→ 0x800E version")

    def request_serverlist(self):
        self.sock.sendall(hx("1680"))
        self.log("→ 0x8016 serverlist")

    def select_server(self, idx):
        self.sock.sendall(hx("1080") + struct.pack("<H", idx))
        self.log("→ 0x8010 select server %d" % idx)


def main():
    root = tk.Tk()
    root.title(APP_TITLE)
    root.geometry("440x320")
    ttk.Label(root, text="Đăng nhập V24", font=("", 13, "bold")).pack(pady=8)
    frm = ttk.Frame(root)
    frm.pack()
    ttk.Label(frm, text="Tài khoản:").grid(row=0, column=0, sticky="e", padx=4, pady=4)
    e_user = ttk.Entry(frm, width=26)
    e_user.grid(row=0, column=1, pady=4)
    ttk.Label(frm, text="Mật khẩu:").grid(row=1, column=0, sticky="e", padx=4, pady=4)
    e_pass = ttk.Entry(frm, width=26, show="*")
    e_pass.grid(row=1, column=1, pady=4)
    ttk.Label(frm, text="LS host:port").grid(row=2, column=0, sticky="e", padx=4, pady=4)
    e_ls = ttk.Entry(frm, width=26)
    e_ls.insert(0, "%s:%s" % (LS_HOST_DEFAULT, LS_PORT_DEFAULT))
    e_ls.grid(row=2, column=1, pady=4)
    log_box = tk.Text(root, height=10, state="disabled")
    log_box.pack(fill="both", expand=True, padx=8, pady=6)

    def log(msg):
        log_box.configure(state="normal")
        log_box.insert("end", msg + "\n")
        log_box.see("end")
        log_box.configure(state="disabled")

    def do_login():
        user, passw = e_user.get().strip(), e_pass.get()
        host, _, port = e_ls.get().partition(":")
        try:
            c = LsClient(host.strip(), int(port or 8688), log)
            c.connect()
            c.send_login(user, passw)
            rep = c.recv_packet()
            log("← reply %s" % rep[:48].hex(" "))
            if rep[:2] == b"\x01\x80" and len(rep) > 4 and rep[4] == 0x17:
                log("THẤT BẠI: " + rep[8:].decode("gb18030", "replace"))
                c.close()
                return
            log("Login reply OK")
            c.request_version()
            rep2 = c.recv_packet()
            log("← version: %s" % rep2[:48].hex(" "))
            c.request_serverlist()
            rep3 = c.recv_packet()
            log("← serverlist: %d bytes, head=%s" % (len(rep3), rep3[:16].hex(" ")))
            c.close()
            log("HOÀN TẤT luồng LS — bước launch YGOnline sẽ bổ sung sau khi test với LS thật")
        except Exception as e:
            log("LỖI: %s" % e)

    ttk.Button(root, text="Đăng nhập", command=do_login).pack(pady=6)
    root.mainloop()


if __name__ == "__main__":
    main()

