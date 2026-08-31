# -*- coding: utf-8 -*-
"""
server_launcher.py — UI khởi động nhanh LS -> GS (tool khởi động game server V24 China)

Quy trình: Start LS (loginServer.exe) -> chờ LS nghe port game-login -> Start GS (RxjhServer.exe)
UI tkinter (stdlib): chỉnh config LS + GS (kể cả SQL) ngay trong app rồi lưu về INI trước khi start.

Chạy:  python tools/server_launcher.py
"""
import os
import socket
import subprocess
import sys
import threading
import time
import tkinter as tk
from tkinter import ttk, messagebox, scrolledtext

APP_TITLE = "V24 China — Trình khởi động LS/GS"

# ROOT = thư mục chứa project V24_China.
# - Chạy bằng python: tools/ nằm trong <repo>/tools/ -> ROOT = cha của tools/
# - Chạy bằng .exe (PyInstaller): exe nằm ở <repo>/ (copy tự do) -> dò ngược cho tới khi thấy LS/GS
if getattr(sys, "frozen", False):
    _base = os.path.dirname(os.path.abspath(sys.executable))
else:
    _base = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))


def _detect_root():
    cand = _base
    for _ in range(4):
        if any(os.path.isfile(os.path.join(cand, *p)) for p in (
                ("LS", "bin", "Debug", "net461", "loginServer.exe"),
                ("GS", "bin", "Debug", "net461", "RxjhServer.exe"),
                ("GS", "bin", "Release", "net461", "RxjhServer.exe"))):
            return cand
        cand = os.path.dirname(cand)
    return _base


ROOT = _detect_root()

LS_DIR_CANDIDATES = [
    os.path.join(ROOT, "LS", "bin", "Debug", "net461"),
    os.path.join(ROOT, "LS", "bin", "Release", "net461"),
    os.path.join(ROOT, "GS", "bin", "Debug", "net461", "LS"),
]
GS_DIR_CANDIDATES = [
    os.path.join(ROOT, "GS", "bin", "Debug", "net461"),
    os.path.join(ROOT, "GS", "bin", "Release", "net461"),
]

LS_EXE = "loginServer.exe"
GS_EXE = "RxjhServer.exe"

# Các key đưa lên UI (GIỮ NGUYÊN tên key trong INI — server đọc bằng đúng tên này, CẤM đổi)
LS_FIELDS = [
    ("sql_server",  "[LoginServer] Server",   ("LoginServer", "Server")),
    ("sql_user",    "[LoginServer] UserName", ("LoginServer", "UserName")),
    ("sql_pass",    "[LoginServer] PassWord", ("LoginServer", "PassWord")),
    ("sql_db",      "[LoginServer] DataName", ("LoginServer", "DataName")),
    ("port_auth",   "Cong xac thuc TK",       ("LoginServer", "帐号验证服务器端口")),
    ("port_login",  "Cong login game",        ("LoginServer", "游戏登陆服务器端口")),
    ("port_gw",     "Cong gateway",           ("LoginServer", "转发器网关服务端口")),
    ("atport",      "AtPort (LS noi bo)",     ("LoginServer", "AtPort")),
    ("server_name", "Ten may chu",            ("LoginServer", "服务器名")),
]
GS_SQL_SECTIONS = ["WebDb", "BBG", "rxjhaccount", "PublicDb", "GameLog", "GameServer"]
GS_SQL_FIELDS = [
    ("Server",   "May chu SQL"),
    ("UserName", "User"),
    ("PassWord", "Mat khau"),
    ("DataName", "Ten DB"),
]
GS_FIELDS = [
    ("ls_ip",   "IP may chu xac thuc (LS)",   ("GameServer", "IP Máy Chủ Xác Thực Tài Khoản")),
    ("ls_port", "Port may chu xac thuc (LS)", ("GameServer", "Port Máy Chủ Xác Thực Tài Khoản")),
    ("gs_port", "Cong may chu tro choi",      ("GameServer", "Cổng Máy Chủ Trò Chơi")),
]


def find_dir(candidates, marker):
    for c in candidates:
        if os.path.isfile(os.path.join(c, marker)):
            return c
    return None


def port_open(host, port, timeout=0.4):
    try:
        with socket.create_connection((host, port), timeout=timeout):
            return True
    except OSError:
        return False


class IniEditor:
    """Đọc/ghi INI GIỮ NGUYÊN cấu trúc + GIỮ NGUYÊN encoding (GS = UTF-8, LS = GB18030)."""

    def __init__(self, path):
        self.path = path
        raw = open(path, "rb").read()
        enc_used = "utf-8"
        try:
            text = raw.decode("utf-8")
        except UnicodeDecodeError:
            enc_used = "gb18030"
            text = raw.decode("gb18030")
        self.encoding = enc_used
        self.lines = text.splitlines()

    def get(self, section, key, default=""):
        cur = None
        for line in self.lines:
            s = line.strip()
            if s.startswith("[") and s.endswith("]"):
                cur = s[1:-1].strip()
                continue
            if "=" in s and cur == section:
                k, v = s.split("=", 1)
                if k.strip() == key:
                    return v.strip()
        return default

    def set(self, section, key, value):
        cur = None
        found = False
        for i, line in enumerate(self.lines):
            s = line.strip()
            if s.startswith("[") and s.endswith("]"):
                cur = s[1:-1].strip()
                continue
            if "=" in s and cur == section:
                k, _ = s.split("=", 1)
                if k.strip() == key:
                    self.lines[i] = "%s=%s" % (k, value)
                    found = True
                    break
        if not found:
            insert_at = len(self.lines)
            for i, line in enumerate(self.lines):
                s = line.strip()
                if s.startswith("[") and s.endswith("]"):
                    if s[1:-1].strip() == section:
                        j = i + 1
                        while j < len(self.lines) and not self.lines[j].strip().startswith("["):
                            j += 1
                        insert_at = j
                        break
            self.lines.insert(insert_at, "%s=%s" % (key, value))

    def save(self):
        data = ("\n".join(self.lines) + "\n").encode(self.encoding)
        with open(self.path, "wb") as f:
            f.write(data)


class LauncherUI:
    def __init__(self, root):
        self.root = root
        root.title(APP_TITLE)
        root.geometry("1000x780")

        self.ls_dir = find_dir(LS_DIR_CANDIDATES, LS_EXE)
        self.gs_dir = find_dir(GS_DIR_CANDIDATES, GS_EXE)
        self.ls_ini_path = os.path.join(self.ls_dir, "config.ini") if self.ls_dir else None
        self.gs_ini_path = os.path.join(self.gs_dir, "config", "config.ini") if self.gs_dir else None

        self.proc_ls = None
        self.proc_gs = None
        self.ls_ready = False
        self.stop_watcher = False
        self.gs_vars = {}
        self.ls_vars = {}
        self.gs_sql_vars = {}

        self._build_ui()
        self._load_all()
        self._refresh_states()

    def _build_ui(self):
        pad = {"padx": 6, "pady": 4}

        top = ttk.Frame(self.root)
        top.pack(fill="x", **pad)
        ttk.Label(top, text="LS dir:").pack(side="left")
        ttk.Label(top, text=(self.ls_dir or "KHONG TIM THAY"), foreground="#0a5").pack(side="left", padx=(2, 14))
        ttk.Label(top, text="GS dir:").pack(side="left")
        ttk.Label(top, text=(self.gs_dir or "KHONG TIM THAY"), foreground="#0a5").pack(side="left", padx=2)

        nb = ttk.Notebook(self.root)
        nb.pack(fill="both", expand=True, **pad)

        # ---- Tab LS ----
        tab_ls = ttk.Frame(nb)
        nb.add(tab_ls, text=" Login Server ")
        frm = ttk.LabelFrame(tab_ls, text="Ket noi SQL + cong cua LS")
        frm.pack(fill="x", **pad)
        for i, (fid, label, _) in enumerate(LS_FIELDS):
            r, c = divmod(i, 2)
            ttk.Label(frm, text=label).grid(row=r, column=c * 2, sticky="e", padx=4, pady=3)
            var = tk.StringVar()
            show = "*" if "pass" in fid else None
            ttk.Entry(frm, textvariable=var, width=30, show=show).grid(row=r, column=c * 2 + 1, sticky="w", padx=4, pady=3)
            self.ls_vars[fid] = var

        # ---- Tab GS ----
        tab_gs = ttk.Frame(nb)
        nb.add(tab_gs, text=" Game Server ")
        frm_sql = ttk.LabelFrame(tab_gs, text="Ket noi SQL (6 database cua GS)")
        frm_sql.pack(fill="x", **pad)
        grid = ttk.Frame(frm_sql)
        grid.pack(fill="x", padx=4, pady=2)
        headers = ["Section"] + [h for _, h in GS_SQL_FIELDS]
        for c, h in enumerate(headers):
            ttk.Label(grid, text=h, font=("", 9, "bold")).grid(row=0, column=c, padx=6, sticky="w")
        for r, sec in enumerate(GS_SQL_SECTIONS, start=1):
            ttk.Label(grid, text="[" + sec + "]").grid(row=r, column=0, padx=6, sticky="w")
            for c, (k, _) in enumerate(GS_SQL_FIELDS, start=1):
                var = tk.StringVar()
                show = "*" if k == "PassWord" else None
                ttk.Entry(grid, textvariable=var, width=22, show=show).grid(row=r, column=c, padx=4, pady=2, sticky="w")
                self.gs_sql_vars[(sec, k)] = var

        frm_gs = ttk.LabelFrame(tab_gs, text="Cong + lien ket ve LS")
        frm_gs.pack(fill="x", **pad)
        for i, (fid, label, _) in enumerate(GS_FIELDS):
            r, c = divmod(i, 2)
            ttk.Label(frm_gs, text=label).grid(row=r, column=c * 2, sticky="e", padx=4, pady=3)
            var = tk.StringVar()
            ttk.Entry(frm_gs, textvariable=var, width=30).grid(row=r, column=c * 2 + 1, sticky="w", padx=4, pady=3)
            self.gs_vars[fid] = var

        # ---- Tab trang thai ----
        tab_rt = ttk.Frame(nb)
        nb.add(tab_rt, text=" Trang thai ")
        self.ls_status = tk.StringVar(value="LS: CHUA CHAY")
        self.gs_status = tk.StringVar(value="GS: CHUA CHAY")
        ttk.Label(tab_rt, textvariable=self.ls_status, font=("", 11, "bold"), foreground="#06c").pack(anchor="w", **pad)
        ttk.Label(tab_rt, textvariable=self.gs_status, font=("", 11, "bold"), foreground="#0a5").pack(anchor="w", **pad)
        ttk.Label(tab_rt, text="PID LS:").pack(anchor="w", padx=6)
        self.ls_pid = tk.StringVar(value="-")
        ttk.Label(tab_rt, textvariable=self.ls_pid).pack(anchor="w", padx=14)
        ttk.Label(tab_rt, text="PID GS:").pack(anchor="w", padx=6)
        self.gs_pid = tk.StringVar(value="-")
        ttk.Label(tab_rt, textvariable=self.gs_pid).pack(anchor="w", padx=14)

        # ---- Log ----
        logf = ttk.LabelFrame(self.root, text="Log")
        logf.pack(fill="both", expand=True, padx=6, pady=(0, 4))
        self.log = scrolledtext.ScrolledText(logf, height=9, state="disabled")
        self.log.pack(fill="both", expand=True, padx=4, pady=4)

        # ---- Buttons ----
        btns = ttk.Frame(self.root)
        btns.pack(fill="x", padx=6, pady=(0, 8))
        ttk.Button(btns, text="Nap lai config", command=self._load_all).pack(side="left", padx=4)
        ttk.Button(btns, text="Luu config", command=self._save_all).pack(side="left", padx=4)
        self.btn_ls = ttk.Button(btns, text="▶ Start LS", command=self._start_ls)
        self.btn_ls.pack(side="left", padx=18)
        self.btn_gs = ttk.Button(btns, text="▶ Start GS", command=self._start_gs, state="disabled")
        self.btn_gs.pack(side="left", padx=4)
        ttk.Button(btns, text="■ Stop tat ca", command=self._stop_all).pack(side="right", padx=4)

    # ---------------- helpers ----------------
    def _log(self, msg):
        self.log.configure(state="normal")
        self.log.insert("end", time.strftime("[%H:%M:%S] ") + msg + "\n")
        self.log.see("end")
        self.log.configure(state="disabled")

    def _load_all(self):
        try:
            if not self.ls_ini_path or not os.path.isfile(self.ls_ini_path):
                messagebox.showerror(APP_TITLE, "Khong tim thay config.ini cua LS:\n%s" % self.ls_ini_path)
                return
            if not self.gs_ini_path or not os.path.isfile(self.gs_ini_path):
                messagebox.showerror(APP_TITLE, "Khong tim thay config\\config.ini cua GS:\n%s" % self.gs_ini_path)
                return
            ls = IniEditor(self.ls_ini_path)
            for fid, _, (sec, key) in LS_FIELDS:
                self.ls_vars[fid].set(ls.get(sec, key))
            gs = IniEditor(self.gs_ini_path)
            for sec in GS_SQL_SECTIONS:
                for k, _ in GS_SQL_FIELDS:
                    self.gs_sql_vars[(sec, k)].set(gs.get(sec, k))
            for fid, _, (sec, key) in GS_FIELDS:
                self.gs_vars[fid].set(gs.get(sec, key))
            self._log("Da nap config LS + GS.")
        except Exception as e:
            messagebox.showerror(APP_TITLE, "Loi nap config:\n%s" % e)

    def _save_all(self):
        try:
            ls = IniEditor(self.ls_ini_path)
            for fid, _, (sec, key) in LS_FIELDS:
                ls.set(sec, key, self.ls_vars[fid].get().strip())
            ls.save()
            gs = IniEditor(self.gs_ini_path)
            for sec in GS_SQL_SECTIONS:
                for k, _ in GS_SQL_FIELDS:
                    gs.set(sec, k, self.gs_sql_vars[(sec, k)].get().strip())
            for fid, _, (sec, key) in GS_FIELDS:
                gs.set(sec, key, self.gs_vars[fid].get().strip())
            gs.save()
            self._log("Da luu config LS + GS.")
        except Exception as e:
            messagebox.showerror(APP_TITLE, "Loi luu config:\n%s" % e)

    def _refresh_states(self):
        self.ls_status.set("LS: CHUA CHAY" if self.proc_ls is None else "LS: DANG CHAY (PID %s)" % self.proc_ls.pid)
        self.gs_status.set("GS: CHUA CHAY" if self.proc_gs is None else "GS: DANG CHAY (PID %s)" % self.proc_gs.pid)
        self.ls_pid.set("-" if self.proc_ls is None else str(self.proc_ls.pid))
        self.gs_pid.set("-" if self.proc_gs is None else str(self.proc_gs.pid))
        self.btn_gs.configure(state="normal" if (self.ls_ready and self.proc_gs is None) else "disabled")

    # ---------------- start/stop ----------------
    def _start_ls(self):
        if self.proc_ls is not None:
            messagebox.showinfo(APP_TITLE, "LS dang chay roi.")
            return
        try:
            self._save_all()
            exe = os.path.join(self.ls_dir, LS_EXE)
            self._log("Khoi dong LS: " + exe)
            self.proc_ls = subprocess.Popen([exe], cwd=self.ls_dir)
            self.ls_ready = False
            self._refresh_states()
            threading.Thread(target=self._watch_ls, daemon=True).start()
        except Exception as e:
            messagebox.showerror(APP_TITLE, "Khong start duoc LS:\n%s" % e)

    def _watch_ls(self):
        try:
            port = int(self.ls_vars["port_login"].get() or "1303")
        except ValueError:
            port = 1303
        host = "127.0.0.1"
        self._log("Cho LS nghe port %s:%s ..." % (host, port))
        deadline = time.time() + 90
        ok = False
        while time.time() < deadline and not self.stop_watcher:
            if self.proc_ls is None or self.proc_ls.poll() is not None:
                self._log("LS da thoat truoc khi nghe port!")
                self.root.after(0, self._on_ls_exited)
                return
            if port_open(host, port):
                ok = True
                break
            time.sleep(0.5)
        if ok:
            self.ls_ready = True
            self._log("LS SAN SANG (port %s da nghe). Mo nut Start GS." % port)
            self.root.after(0, self._refresh_states)
        else:
            self._log("Het thoi gian cho LS (90s). Kiem tra log LS / cong trong config.")

    def _start_gs(self):
        if not self.ls_ready:
            messagebox.showwarning(APP_TITLE, "LS chua san sang — phai start LS truoc!")
            return
        if self.proc_gs is not None:
            messagebox.showinfo(APP_TITLE, "GS dang chay roi.")
            return
        try:
            self._save_all()
            exe = os.path.join(self.gs_dir, GS_EXE)
            self._log("Khoi dong GS: " + exe)
            self.proc_gs = subprocess.Popen([exe], cwd=self.gs_dir)
            self._refresh_states()
            threading.Thread(target=self._watch_gs, daemon=True).start()
        except Exception as e:
            messagebox.showerror(APP_TITLE, "Khong start duoc GS:\n%s" % e)

    def _watch_gs(self):
        try:
            port = int(self.gs_vars["gs_port"].get() or "1991")
        except ValueError:
            port = 1991
        host = "127.0.0.1"
        deadline = time.time() + 120
        while time.time() < deadline and not self.stop_watcher:
            if self.proc_gs is None or self.proc_gs.poll() is not None:
                self._log("GS da thoat!")
                self.root.after(0, self._refresh_states)
                return
            if port_open(host, port):
                self._log("GS SAN SANG (port %s da nghe)." % port)
                return
            time.sleep(0.5)
        self._log("GS chua nghe port sau 120s — co the van dang nap DB, xem log GS.")

    def _on_ls_exited(self):
        self.proc_ls = None
        self.ls_ready = False
        self._refresh_states()

    def _stop_all(self):
        self.stop_watcher = True
        for name, proc in (("GS", self.proc_gs), ("LS", self.proc_ls)):
            if proc is not None and proc.poll() is None:
                try:
                    proc.terminate()
                    self._log("Da gui terminate toi " + name)
                except Exception as e:
                    self._log("Loi terminate %s: %s" % (name, e))
        self.proc_gs = None
        self.proc_ls = None
        self.ls_ready = False
        self.stop_watcher = False
        self._refresh_states()

    def on_close(self):
        if (self.proc_ls and self.proc_ls.poll() is None) or (self.proc_gs and self.proc_gs.poll() is None):
            if not messagebox.askyesno(APP_TITLE, "Server dang chay. Thoat tool — server van chay tiep?"):
                return
        self.stop_watcher = True
        self.root.destroy()


def main():
    root = tk.Tk()
    try:
        from tkinter import font as tkfont
        tkfont.nametofont("TkDefaultFont").configure(family="Segoe UI", size=9)
    except Exception:
        pass
    app = LauncherUI(root)
    root.protocol("WM_DELETE_WINDOW", app.on_close)
    root.mainloop()


if __name__ == "__main__":
    main()



