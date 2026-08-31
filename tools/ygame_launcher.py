# -*- coding: utf-8 -*-
"""
ygame_launcher.py — Launcher đăng nhập game V24 (client Yulgang China mod Việt hóa)

Flow (decode từ pcap 42.96.13.210 + đối chiếu LS/loginServer/Player.cs):
  1. TCP tới LS port (client mod hardcode 8688; LS src mặc định 1303)
  2. 0x8000 得到ID: user/pass -> LS verify DB -> OK trả packet marker 0x33
  3. 0x800A 版本验证: LS trả "LOGIN_SERVER_00..."
  4. 0x8016 得到服务器列表: server list + kênh
  5. 0x800C 选定服务器列表: chọn server -> trả IP:port GS -> launch YGOnline.exe

Chạy:  python tools/ygame_launcher.py
"""
import os
import re
import socket
import struct
import subprocess
import sys
import time
import tkinter as tk
from tkinter import ttk

APP_TITLE = "V24 — Launcher đăng nhập"
ROOT = (
    os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    if not getattr(sys, "frozen", False)
    else os.path.dirname(os.path.abspath(sys.executable))
)

LS_HOST_DEFAULT = "127.0.0.1"
LS_PORT_DEFAULT = 1303
# Thu muc client (mod): sua 2 dong duoi neu client o cho khac
CLIENT_ROOT = r"D:\V24 cu\YulgangOnline"
CLIENT_EXE = os.path.join(CLIENT_ROOT, "Client", "YGOnline.exe")
CLIENT_DIR = os.path.join(CLIENT_ROOT, "Client")


def hx(s, n=None):
    """Hai chế độ:
    - s là string hex ("0080") -> trả BYTES (dùng khi dựng frame)
    - s là bytes -> trả hex string cắt n byte (dùng khi log)
    """
    if isinstance(s, str):
        b = bytes.fromhex(s.replace(" ", ""))
        return b
    b = s if (n is None or len(s) <= n) else s[:n]
    return b.hex(" ")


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
        """0x8000 — sao chép CHÍNH XÁC frame login client thật (pcap 8688, 48+18 bytes):

        [00 80][len2][ulen2 LE][user][plen2 LE][pass][04 00 00 00][01 00][30 00 00 00][18x00]

        LS (得到ID) đọc: data[4]=ulen(byte thấp), user@6, data[6+ulen]=plen, pass@8+ulen.
        Pass plaintext OK (LS so FLD_PASSWORD trực tiếp khi len < 36).
        18 byte zero cuối = pad — LS đọc pass cần đủ độ dài frame.
        """
        u = user.encode("gb18030")
        p = passw.encode("gb18030")
        data = (
            struct.pack("<H", len(u)) + u      # ulen2 + user
            + struct.pack("<H", len(p)) + p    # plen2 + pass
            + hx("04000000")                    # 04 00 00 00
            + hx("0100")                        # 01 00
            + hx("30000000")                    # 30 00 00 00
            + b"\x00" * 18                      # zero pad như client thật
        )
        frame_len = 2 + 2 + len(data) - 20      # trừ phần pad (LS chỉ cần tới hết pass)
        body = hx("0080") + struct.pack("<H", frame_len) + data
        self.sock.sendall(body)
        self.log("→ 0x8000 login (user=%s, frame=%d bytes)" % (user, len(body)))

    def recv_packet(self, timeout=5):
        """Nhận 1 frame từ LS — KHÔNG dựa vào length field (LS tính len thiếu/loạn giữa
        các loại packet: SetMsg tính len2 = msg+1; login-ok chỉ ghi 1 byte length vào [2]
        và tính thiếu; serverlist ghi thân...). Thay vào đó: đọc liên tục tới khi LS im
        350ms (packet LS luôn gửi trọn trong 1 cú) — đơn giản, đúng với mọi loại.
        """
        self.sock.settimeout(timeout)
        frame = self.recv_exact(1)
        # đọc tiếp tới khi im 350ms
        while True:
            try:
                self.sock.settimeout(0.35)
                more = self.sock.recv(65536)
                if not more:
                    break
                frame += more
            except socket.timeout:
                break
        return frame

    def request_version(self):
        """0x800A 版本验证 — Player.cs: case 32778 (=0x800A). Gửi bare opcode 2 byte LE."""
        self.sock.sendall(hx("0a80"))
        self.log("→ 0x800A version")

    def request_serverlist(self):
        """0x8016 得到服务器列表 — case 32790."""
        self.sock.sendall(hx("1680"))
        self.log("→ 0x8016 serverlist")

    def select_server(self, server_idx, channel_idx):
        """0x800C 选定服务器列表 — Player.cs L442-443: data[4]=số server, data[8]=số kênh (1-based).

        Frame: [0c 80][len2][?][sidx][?? ??][chidx]... — sidx/chidx đặt tại offset tuyệt đối 4 và 8.
        Reply 0x8064: [64 80][len2][ip_len2@4][ip][port2][...][namelen][name][namelen][name]
        """
        b = bytearray(10)
        b[0:2] = hx("0c80")
        struct.pack_into("<H", b, 2, 10)          # len2 = tổng frame (10)
        b[4] = server_idx + 1                     # data[4] = server (1-based)
        b[8] = channel_idx + 1                    # data[8] = kênh (1-based)
        self.sock.sendall(bytes(b))
        self.log("→ 0x800C select server=%d kênh=%d" % (server_idx + 1, channel_idx + 1))

    def parse_gs_endpoint(self, frame):
        """Parse reply 0x8064 từ 选定服务器列表 → trả (ip, port).

        Layout từ hex thật (LS thật 31/8): 64 80 | 25 00 | 09 00 | "127.0.0.1" | c7 07 | 0a 00 | <tên kênh> x2
        - [4:6]  = ip_len 2 byte LE
        - [6:6+iplen] = IP ASCII
        - [6+iplen:8+iplen] = port uint16 LE  (c7 07 = 1991)
        - kế: channellen2 + tên kênh (x2)
        """
        if frame[:2] != b"\x64\x80":
            return None
        ip_len = struct.unpack("<H", frame[4:6])[0]
        ip = frame[6:6 + ip_len].decode("ascii", "replace")
        port = struct.unpack("<H", frame[6 + ip_len:8 + ip_len])[0]
        return ip, port


def patch_session_cfg(cfg_path, ls_host, ls_port, count=3):
    """Patch Session.cfg của client: các dòng `N|hostname|` và `N|port|`.

    Format (đọc từ client mod): dòng đánh số 1-10 = hostname LS, 11-15 = port.
    Tìm theo PREFIX SỐ (không dùng index cố định — file có dòng trống xen kẽ).
    Backup .bak trước khi sửa. Trả về list mô tả thay đổi.
    """
    with open(cfg_path, "r", encoding="gb18030", errors="replace") as f:
        lines = f.read().splitlines()
    bak = cfg_path + ".bak"
    if not os.path.exists(bak):
        with open(bak, "w", encoding="gb18030") as f:
            f.write("\n".join(lines) + "\n")
    changed = []
    hosts_patched = 0
    ports_patched = 0
    for i, line in enumerate(lines):
        parts = line.split("|")
        if len(parts) < 2:
            continue
        try:
            num = int(parts[0])
        except ValueError:
            continue
        if 1 <= num <= 10 and hosts_patched < 1:
            parts[1] = ls_host
            lines[i] = "|".join(parts)
            changed.append("L%d host=%s" % (num, ls_host))
            hosts_patched += 1
        elif 11 <= num <= 15 and ports_patched < count:
            parts[1] = str(ls_port)
            lines[i] = "|".join(parts)
            changed.append("L%d port=%s" % (num, ls_port))
            ports_patched += 1
    with open(cfg_path, "w", encoding="gb18030") as f:
        f.write("\n".join(lines) + "\n")
    return changed

def inject_dll(pid, dll_path):
    """DLL injection cổ điển (giống YGOnline.Program.InjectDll trong .Launcher.dat):
    OpenProcess -> VirtualAllocEx -> WriteProcessMemory(dll path) -> CreateRemoteThread(LoadLibraryA)."""
    import ctypes
    PROCESS_ALL_ACCESS = 0x1F0FFF
    MEM_COMMIT = 0x1000
    MEM_RESERVE = 0x2000
    PAGE_READWRITE = 0x04
    k32 = ctypes.windll.kernel32
    h = k32.OpenProcess(PROCESS_ALL_ACCESS, False, pid)
    if not h:
        return False
    try:
        dll_bytes = dll_path.encode("ascii") + b"\x00"
        addr = k32.VirtualAllocEx(h, None, len(dll_bytes), MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE)
        if not addr:
            return False
        written = ctypes.c_size_t(0)
        if not k32.WriteProcessMemory(h, addr, dll_bytes, len(dll_bytes), ctypes.byref(written)):
            return False
        loadlib = k32.GetProcAddress(k32.GetModuleHandleA(b"kernel32.dll"), b"LoadLibraryA")
        if not loadlib:
            return False
        thread = k32.CreateRemoteThread(h, None, 0, loadlib, addr, 0, None)
        if not thread:
            return False
        k32.WaitForSingleObject(thread, 5000)
        k32.CloseHandle(thread)
        return True
    finally:
        k32.CloseHandle(h)


def run_proxy(listen_port, target_host, target_port, log):
    """Proxy TCP log 2 chiều — chạy trong thread (giống proxy_logger.py)."""
    import threading
    srv = socket.socket()
    srv.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    try:
        srv.bind(("0.0.0.0", listen_port))
    except OSError as e:
        log("[proxy] LỖI bind %d: %s" % (listen_port, e))
        return
    srv.listen(5)
    log("[proxy] nghe 0.0.0.0:%d -> %s:%d" % (listen_port, target_host, target_port))

    def pipe(src, dst, label):
        try:
            while True:
                data = src.recv(65536)
                if not data:
                    break
                names = {b"\x01\x80": "LOGIN-OK/MSG", b"\x17\x80": "SERVERLIST",
                         b"\x0b\x81": "VERSION", b"\x64\x80": "GS-ENDPOINT",
                         b"\x00\x80": "LOGIN-REQ", b"\x0a\x80": "VERSION-REQ",
                         b"\x16\x80": "SERVERLIST-REQ", b"\x0c\x80": "SELECT-REQ"}
                tag = names.get(data[:2], "")
                log("[proxy %s] %d B: %s %s" % (label, len(data), hx(data, 24), tag))
                dst.sendall(data)
        except OSError:
            pass

    while True:
        c, a = srv.accept()
        log("[proxy] client nối: %s:%s" % a[:2])
        try:
            t = socket.create_connection((target_host, target_port), timeout=5)
        except OSError as e:
            log("[proxy] nối target lỗi: %s" % e)
            c.close()
            continue
        threading.Thread(target=pipe, args=(c, t, "C->LS"), daemon=True).start()
        threading.Thread(target=pipe, args=(t, c, "LS->C"), daemon=True).start()


def main():
    # Client YGOnline.exe có manifest requireAdministrator -> launcher phải elevated
    # để Popen không bắn WinError 740. Tự elevate 1 lần qua UAC.
    if not getattr(sys, "frozen", False) or True:  # áp cho cả script lẫn exe
        try:
            import ctypes
            is_admin = ctypes.windll.shell32.IsUserAnAdmin() != 0
        except Exception:
            is_admin = False
        if not is_admin:
            params = " ".join('"%s"' % a for a in sys.argv)
            python_exe = sys.executable
            if getattr(sys, "frozen", False):
                # exe: chạy lại chính exe với UAC
                ctypes.windll.shell32.ShellExecuteW(
                    None, "runas", sys.executable, params, None, 1)
            else:
                # script: chạy lại python.exe với script + args
                ctypes.windll.shell32.ShellExecuteW(
                    None, "runas", python_exe, '"%s" %s' % (os.path.abspath(__file__), params),
                    None, 1)
            sys.exit(0)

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
    ttk.Label(frm, text="LS that host:port").grid(row=2, column=0, sticky="e", padx=4, pady=4)
    e_ls = ttk.Entry(frm, width=26)
    e_ls.insert(0, "%s:%s" % (LS_HOST_DEFAULT, LS_PORT_DEFAULT))
    e_ls.grid(row=2, column=1, pady=4)
    var_proxy = tk.BooleanVar(value=False)
    cb_proxy = ttk.Checkbutton(frm, text="Debug proxy (packet client<->LS qua 127.0.0.1:13040)",
                               variable=var_proxy)
    cb_proxy.grid(row=3, column=0, columnspan=2, sticky="w", padx=4, pady=2)
    proxy_log_box = tk.Text(root, height=8, state="disabled", fg="#06c")
    proxy_log_box.pack(fill="x", padx=8, pady=2)
    log_box = tk.Text(root, height=8, state="disabled")
    log_box.pack(fill="both", expand=True, padx=8, pady=6)

    def plog(msg):
        log_file = os.environ.get("V24_LOG_FILE")
        if log_file:
            with open(log_file, "a", encoding="utf-8") as f:
                f.write("[proxy] " + msg + "\n")
        proxy_log_box.configure(state="normal")
        proxy_log_box.insert("end", msg + "\n")
        proxy_log_box.see("end")
        proxy_log_box.configure(state="disabled")

    def log(msg):
        log_file = os.environ.get("V24_LOG_FILE")
        if log_file:
            with open(log_file, "a", encoding="utf-8") as f:
                f.write(msg + "\n")
        log_box.configure(state="normal")
        log_box.insert("end", msg + "\n")
        log_box.see("end")
        log_box.configure(state="disabled")

    def do_login():
        user, passw = e_user.get().strip(), e_pass.get()
        host, _, port = e_ls.get().partition(":")
        host = host.strip()
        real_port = int(port or 1303)
        connect_port = real_port
        proxy_port = 13040
        if var_proxy.get():
            # Proxy chỉ phục vụ CLIENT (bắt flow client) — launcher login TRỰC TIẾP LS
            import threading
            threading.Thread(target=run_proxy, args=(proxy_port, host, real_port, plog), daemon=True).start()
            time.sleep(0.5)
            log("⚙ Proxy bật trên 127.0.0.1:%d — CLIENT sẽ đi qua đây (launcher đi trực tiếp)" % proxy_port)
        try:
            c = LsClient(host, real_port, log)
            c.connect()
            c.send_login(user, passw)
            rep = c.recv_packet()
            log("← login (%d B): %s" % (len(rep), rep[:64].hex(" ")))
            if rep[:2] == b"\x01\x80" and len(rep) > 6 and rep[6] == 0x33:
                log("✓ ĐĂNG NHẬP THÀNH CÔNG (LS đã verify SQL)")
            else:
                msg = rep[8:].decode("gb18030", "replace") if rep[:2] == b"\x01\x80" else "?"
                log("✗ THẤT BẠI: %s" % msg)
                c.close()
                return
            c.request_version()
            rep2 = c.recv_packet()
            log("← version (%d B): %s" % (len(rep2), rep2[:64].hex(" ")))
            if b"LOGIN_SERVER" in rep2:
                log("✓ Version OK")
            c.request_serverlist()
            rep3 = c.recv_packet()
            log("← serverlist (%d B): %s" % (len(rep3), rep3[:64].hex(" ")))
            if rep3[:2] == b"\x17\x80":
                cnt = struct.unpack("<H", rep3[4:6])[0] if len(rep3) >= 6 else 0
                log("✓ Serverlist OK — %d server" % cnt)
                # đếm tên server ASCII trong thân
                names = re.findall(rb"[A-Za-z0-9 -]{3,20}", rep3[6:])
                for n in names[:6]:
                    log("    · " + n.decode("ascii", "replace"))
            else:
                log("✗ Serverlist không đúng định dạng — dừng")
                c.close()
                return
            # --- 0x800C: chọn server 1, kênh 1 (mặc định) ---
            c.select_server(0, 0)
            rep4 = c.recv_packet()
            log("← select reply (%d B): %s" % (len(rep4), rep4[:64].hex(" ")))
            ep = c.parse_gs_endpoint(rep4)
            if ep:
                log("✓ GS endpoint: %s:%d" % ep)
            else:
                log("⚠ Không parse được IP:port GS từ reply")
            # --- Launch client: launcher tự làm chain (args + env + inject font.dll/imm32.dll) ---
            try:
                # Thứ tự được xác nhận từ YGLauncher/GameLauncher.cs:
                # YGOnline.exe <ip> <port> 0 1000 <user> <pass>  (hop dong RE — xem GM_TOOL_LEDGER)
                args_str = "%s %d 0 1000 %s %s" % (host, proxy_port if var_proxy.get() else real_port, user, passw)  # RE: sscanf 9%s @VA0x6E68B1 token5=user (loginID)
                env = dict(os.environ)
                env["LRCodePage"] = "1258"
                env["LRLCID"] = "1066"
                log("→ Launch YGOnline.exe [%s] + env VN" % args_str)
                # Client gốc được chạy với working directory là thư mục game,
                # không phải Client: Session.cfg nằm ở thư mục cha.
                proc = subprocess.Popen(
                    [CLIENT_EXE, host, str(proxy_port if var_proxy.get() else real_port),
                     "0", "1000", user, passw],
                    cwd=CLIENT_ROOT, env=env)
                log("Client PID %d — chờ cửa sổ game để inject DLL" % proc.pid)
                # Launcher C# gốc chờ cửa sổ game xuất hiện (tối đa 15 giây)
                # rồi mới hook; inject quá sớm có thể bị client từ chối.
                time.sleep(1.5)
                log("Bắt đầu inject DLL sau thời gian khởi tạo client")
                font_path = os.path.join(CLIENT_DIR, "font.dll")
                imm32_path = os.path.join(CLIENT_DIR, "imm32.dll")
                if os.path.isfile(font_path):
                    ok_font = inject_dll(proc.pid, font_path)
                    log("Inject font.dll: %s" % ("OK" if ok_font else "FAIL"))
                else:
                    log("⚠ Thiếu font.dll: %s" % font_path)
                if os.path.isfile(imm32_path):
                    ok_imm32 = inject_dll(proc.pid, imm32_path)
                    log("Inject imm32.dll: %s" % ("OK" if ok_imm32 else "FAIL"))
                else:
                    log("⚠ Thiếu imm32.dll — bỏ qua IME hook")
                log("Theo dõi client 30 giây...")
                # GIỮ connection LS của launcher sống (client có thể cần — như launcher cũ giữ)
                import subprocess as sp
                for i in range(30):
                    time.sleep(1)
                    if proc.poll() is not None:
                        log("✗ Client thoát lúc giây %d, exit=%s" % (i + 1, proc.returncode))
                        break
                    try:
                        out = sp.check_output("netstat -ano | findstr %d" % proc.pid,
                                              shell=True, text=True, errors="replace")
                        conns = [l.strip() for l in out.splitlines() if "ESTABLISHED" in l or "SYN_SENT" in l]
                        if conns:
                            for cc in conns[:3]:
                                log("  [%ds] %s" % (i + 1, cc))
                    except Exception:
                        pass
                else:
                    log("✓ Client sống qua 30 giây — có thể đang chạy game!")
                if proc.poll() is None:
                    log("→ Giữ launcher mở. Client đang chạy.")
                    # KHÔNG đóng connection LS — giữ process sống
                    proc.wait()
                c.close()
                return
            except Exception as e2:
                log("LỖI launch: %s" % e2)
            c.close()
        except Exception as e:
            log("LỖI: %s" % e)

    ttk.Button(root, text="Đăng nhập", command=do_login).pack(pady=6)
    # Chế độ tự động cho smoke-test/runtime: không lưu credential trong source.
    # Ví dụ PowerShell: $env:V24_AUTO_LOGIN='1'; $env:V24_USER='001100';
    # $env:V24_PASS='963963'; python tools\ygame_launcher.py
    if os.environ.get("V24_AUTO_LOGIN") == "1":
        e_user.insert(0, os.environ.get("V24_USER", ""))
        e_pass.insert(0, os.environ.get("V24_PASS", ""))
        root.after(300, do_login)
    root.mainloop()


if __name__ == "__main__":
    main()

