# -*- coding: utf-8 -*-
"""
ygame_launcher.py — Launcher đăng nhập game V24 (client Yulgang China mod Việt hóa)

Flow thực của YGOnline.exe build SHA-256 45fccb...d7c9e7f:
  1. Khôi phục resource #500 của YulgangLogin.exe thành datas/fx/s.cfg.
  2. Chạy client bằng hợp đồng: IP PORT 0 1000 USER PASSWORD_OR_TOKEN.
  3. Mặc định proxy chỉ TRACE/chuyển tiếp nguyên byte, để giữ đúng flow gốc:
     0x8000 -> 0x8001(mode=10) -> 0x8051 -> LS push 0x8017 -> 0x800C -> 0x8064.
  4. Chế độ LEGACY BRIDGE là fallback riêng cho LS cũ: đổi reply 0x8001 cũ sang
     layout mới và dùng nhánh tương thích 0x8052(1) -> 0x8016 của client.

Launcher KHÔNG đăng nhập bằng một socket thứ hai và KHÔNG inject lại font.dll:
YGOnline.exe đã import font.dll trong PE, nên DllMain chạy trước WinMain.

Chạy:  python tools/ygame_launcher.py
"""
import os
import base64
import hashlib
import json
import queue
import re
import socket
import struct
import subprocess
import sys
import threading
import time
import tkinter as tk
import zlib
from tkinter import ttk

APP_TITLE = "V24/V25 — Launcher đăng nhập"
STATE_INI = os.path.join(os.path.dirname(os.path.abspath(__file__)), "launcher_state.ini")
ROOT = (
    os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    if not getattr(sys, "frozen", False)
    else os.path.dirname(os.path.abspath(sys.executable))
)

LS_HOST_DEFAULT = "127.0.0.1"
LS_PORT_DEFAULT = 1303
# Client profiles. V24 remains the default; V25 uses the project proxy directly
# and must not stage the V24 YulgangLogin.exe resource into its own root.
CLIENT_PROFILES = {
    "v24": {
        "root": r"D:\V24 cu\YulgangOnline",
        "sha256": "45fccb817281e6efb6e0231afcacdb895e3b80bc2e1d261a34a64b8ebd7c9e7f",
        "stage_s_cfg": True,
    },
    "v25": {
        "root": r"D:\HKV25\HKF_V25_2",
        "sha256": "036eebc5b54a66b2297a56f486454ba81f64ca030bf8f7036b9f8b42a7bbaefb",
        # Giữ hash gốc làm baseline; hash thứ hai là bản vá cục bộ chỉ mở
        # nhãn cấp độ cho class-23 status slots 18/19 (7000601/7000602).
        "accepted_sha256": (
            "036eebc5b54a66b2297a56f486454ba81f64ca030bf8f7036b9f8b42a7bbaefb",
            "930b8a8ef89f76853e6030963762a7b78e6c5651a45916fd6af4a775dcbb0989",
        ),
        "stage_s_cfg": False,
    },
}

def resolve_client_profile(name=None):
    profile = (name or os.environ.get("V24_CLIENT_PROFILE") or "v24").strip().lower()
    if profile not in CLIENT_PROFILES:
        raise ValueError("Client profile không hợp lệ: %s (chọn v24 hoặc v25)" % profile)
    spec = dict(CLIENT_PROFILES[profile])
    spec["name"] = profile
    spec["client_exe"] = os.path.join(spec["root"], "Client", "YGOnline.exe")
    spec["client_dir"] = os.path.join(spec["root"], "Client")
    spec["native_login_exe"] = os.path.join(spec["root"], "YulgangLogin.exe")
    spec["s_cfg_path"] = os.path.join(spec["root"], "datas", "fx", "s.cfg")
    if profile == "v25":
        spec["hhha_dll"] = os.path.join(spec["client_dir"], "hhha.dll")
        spec["hhha_injector"] = os.path.join(
            os.path.dirname(os.path.abspath(__file__)),
            "V25HhhaInjector", "bin", "Release", "net8.0-windows",
            "win-x86", "V25HhhaInjector.exe")
    return spec

DEFAULT_CLIENT_PROFILE = resolve_client_profile()
CLIENT_ROOT = DEFAULT_CLIENT_PROFILE["root"]
CLIENT_EXE = DEFAULT_CLIENT_PROFILE["client_exe"]
CLIENT_DIR = DEFAULT_CLIENT_PROFILE["client_dir"]
NATIVE_LOGIN_EXE = DEFAULT_CLIENT_PROFILE["native_login_exe"]
S_CFG_PATH = DEFAULT_CLIENT_PROFILE["s_cfg_path"]
CLIENT_SHA256 = DEFAULT_CLIENT_PROFILE["sha256"]

# YulgangLogin.exe SHA-256 aa4d...937d, RT_RCDATA #500.
# Các tọa độ này được khóa bằng cả SHA-256 của launcher lẫn SHA-256/CRC32 payload.
NATIVE_LOGIN_SHA256 = "aa4d484d8cadd3f2bdc606dfe9101082b468ae816953fe41be79f867a371937d"
S_CFG_RESOURCE_RAW = 0x2ECA78
S_CFG_RESOURCE_SIZE = 0xE800
S_CFG_SHA256 = "da083f1537f8ceb9f52a00abf1a7baf2acbc1f88d6b7ef83adb9f0c513294ad3"
S_CFG_CRC32 = 0x645D8DE0
PROXY_HOST = "127.0.0.1"
PROXY_PORT_DEFAULT = 13040
# Proxy thứ hai cho đường GS: rewrite port trong reply 0x8064 của LS trỏ tới
# proxy này để mọi packet AA55 client↔GS đều hiện trong trace.
GS_PROXY_PORT_DEFAULT = 13140
MAX_LS_FRAME_PAYLOAD = 1024 * 1024


class CaptureSession:
    """Ghi telemetry full-fidelity theo từng phiên launcher."""

    def __init__(self, log_file):
        stamp = time.strftime("%Y%m%d_%H%M%S")
        base = os.path.dirname(os.path.abspath(log_file))
        self.root = os.path.join(base, "captures", "session_" + stamp)
        os.makedirs(os.path.join(self.root, "packets"), exist_ok=True)
        self.events_path = os.path.join(self.root, "events.jsonl")
        self.state_path = os.path.join(self.root, "state.json")
        self._lock = threading.Lock()
        self._counter = 0
        self._dropped = 0
        # Writer ngoài luồng forwarding: pump chỉ enqueue; mọi I/O đĩa (file
        # .bin + events.jsonl) chạy ở thread nền để trace không chặn byte game.
        self._queue = queue.Queue(maxsize=16384)
        self._writer = threading.Thread(target=self._writer_loop, daemon=True)
        self._writer.start()
        self._write_event({"event": "session_started", "capture": self.root})

    @staticmethod
    def _timestamp():
        return time.strftime("%Y-%m-%dT%H:%M:%S.") + "%03dZ" % (
            int((time.time() % 1) * 1000))

    def _write_event(self, event):
        event = dict(event)
        event["time"] = self._timestamp()
        with self._lock:
            with open(self.events_path, "a", encoding="utf-8") as stream:
                stream.write(json.dumps(event, ensure_ascii=True) + "\n")

    def record(self, channel, direction, data):
        if not data:
            return
        try:
            self._queue.put_nowait((channel, direction, data))
        except queue.Full:
            with self._lock:
                self._dropped += 1

    def _writer_loop(self):
        while True:
            item = self._queue.get()
            if item is None:
                break
            self._write_capture(*item)

    def _write_capture(self, channel, direction, data):
        with self._lock:
            self._counter += 1
            number = self._counter
        safe_direction = direction.replace("→", "-").replace("<", "").replace(">", "")
        name = "%06d_%s_%s.bin" % (number, channel, safe_direction)
        path = os.path.join(self.root, "packets", name)
        with open(path, "wb") as stream:
            stream.write(data)
        opcode = None
        framing = "raw"
        if data[:2] == b"\xAA\x55" and len(data) >= 10:
            opcode = "0x%04X" % struct.unpack_from("<H", data, 8)[0]
            framing = "gs_aa55_chunk"
        elif len(data) >= 2:
            opcode = "0x%04X" % struct.unpack_from("<H", data, 0)[0]
            framing = "ls_plain_chunk"
        self._write_event({
            "event": "tcp_chunk",
            "channel": channel,
            "direction": direction,
            "bytes": len(data),
            "opcode_guess": opcode,
            "framing": framing,
            "hex": data.hex(" "),
            "raw_file": os.path.relpath(path, self.root),
        })

    def close(self, timeout=5.0):
        """Xả hàng đợi capture trước khi thoát; ghi số chunk bị drop."""
        try:
            self._queue.put_nowait(None)
        except queue.Full:
            pass
        self._writer.join(timeout)
        self.set_state(dropped_chunks=self._dropped)

    def set_state(self, **values):
        state = dict(values)
        state["dropped_chunks"] = self._dropped
        state["updated"] = self._timestamp()
        with self._lock:
            with open(self.state_path, "w", encoding="utf-8") as stream:
                json.dump(state, stream, ensure_ascii=True, indent=2)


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


def sha256_file(path):
    digest = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def crc32_file(path):
    value = 0
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            value = zlib.crc32(chunk, value)
    return value & 0xFFFFFFFF


def protect_saved_password(password):
    """Mã hóa mật khẩu cho user Windows hiện tại bằng DPAPI."""
    if not password:
        return ""
    if os.name != "nt":
        raise RuntimeError("DPAPI chỉ hỗ trợ Windows")
    import ctypes
    from ctypes import wintypes

    class DATA_BLOB(ctypes.Structure):
        _fields_ = [
            ("cbData", wintypes.DWORD),
            ("pbData", ctypes.POINTER(ctypes.c_ubyte)),
        ]

    raw = password.encode("utf-8")
    raw_buffer = ctypes.create_string_buffer(raw)
    input_blob = DATA_BLOB(
        len(raw),
        ctypes.cast(raw_buffer, ctypes.POINTER(ctypes.c_ubyte)))
    output_blob = DATA_BLOB()
    crypt32 = ctypes.windll.crypt32
    kernel32 = ctypes.windll.kernel32
    crypt32.CryptProtectData.argtypes = [
        ctypes.POINTER(DATA_BLOB), wintypes.LPCWSTR,
        ctypes.POINTER(DATA_BLOB), ctypes.c_void_p, ctypes.c_void_p,
        wintypes.DWORD, ctypes.POINTER(DATA_BLOB),
    ]
    crypt32.CryptProtectData.restype = wintypes.BOOL
    kernel32.LocalFree.argtypes = [ctypes.c_void_p]
    kernel32.LocalFree.restype = ctypes.c_void_p
    if not crypt32.CryptProtectData(
            ctypes.byref(input_blob), None, None, None, None, 0x01,
            ctypes.byref(output_blob)):
        raise ctypes.WinError()
    try:
        encrypted = ctypes.string_at(output_blob.pbData, output_blob.cbData)
    finally:
        kernel32.LocalFree(output_blob.pbData)
    return "dpapi:" + base64.b64encode(encrypted).decode("ascii")


def unprotect_saved_password(value):
    """Giải mã DPAPI; vẫn đọc được giá trị plaintext cũ để tự migration."""
    if not value:
        return ""
    if not value.startswith("dpapi:"):
        return value
    if os.name != "nt":
        raise RuntimeError("DPAPI chỉ hỗ trợ Windows")
    import ctypes
    from ctypes import wintypes

    class DATA_BLOB(ctypes.Structure):
        _fields_ = [
            ("cbData", wintypes.DWORD),
            ("pbData", ctypes.POINTER(ctypes.c_ubyte)),
        ]

    encrypted = base64.b64decode(value[6:].encode("ascii"))
    encrypted_buffer = ctypes.create_string_buffer(encrypted)
    input_blob = DATA_BLOB(
        len(encrypted),
        ctypes.cast(encrypted_buffer, ctypes.POINTER(ctypes.c_ubyte)))
    output_blob = DATA_BLOB()
    crypt32 = ctypes.windll.crypt32
    kernel32 = ctypes.windll.kernel32
    crypt32.CryptUnprotectData.argtypes = [
        ctypes.POINTER(DATA_BLOB), ctypes.c_void_p,
        ctypes.POINTER(DATA_BLOB), ctypes.c_void_p, ctypes.c_void_p,
        wintypes.DWORD, ctypes.POINTER(DATA_BLOB),
    ]
    crypt32.CryptUnprotectData.restype = wintypes.BOOL
    kernel32.LocalFree.argtypes = [ctypes.c_void_p]
    kernel32.LocalFree.restype = ctypes.c_void_p
    if not crypt32.CryptUnprotectData(
            ctypes.byref(input_blob), None, None, None, None, 0x01,
            ctypes.byref(output_blob)):
        raise ctypes.WinError()
    try:
        raw = ctypes.string_at(output_blob.pbData, output_blob.cbData)
    finally:
        kernel32.LocalFree(output_blob.pbData)
    return raw.decode("utf-8")


def prepare_s_cfg(profile=None, log=print):
    """Stage resource #500 đúng byte-for-byte tại client profile.

    V25 không stage resource V24; profile V24 giữ hành vi cũ.
    """
    profile = profile or DEFAULT_CLIENT_PROFILE
    if not profile.get("stage_s_cfg", True):
        log("✓ profile %s không cần stage s.cfg V24" % profile["name"])
        return {"created": False, "backup": None}
    native_login_exe = profile["native_login_exe"]
    s_cfg_path = profile["s_cfg_path"]

    state = {"created": False, "backup": None}
    if os.path.isfile(s_cfg_path):
        if (os.path.getsize(s_cfg_path) == S_CFG_RESOURCE_SIZE
                and sha256_file(s_cfg_path) == S_CFG_SHA256
                and crc32_file(s_cfg_path) == S_CFG_CRC32):
            log("✓ s.cfg đã đúng SHA-256/CRC32 — giữ nguyên")
            return state

        backup = s_cfg_path + ".v24launcher.backup"
        if os.path.exists(backup):
            raise RuntimeError("s.cfg sai hash và backup đã tồn tại: %s" % backup)
        os.replace(s_cfg_path, backup)
        state["backup"] = backup
        log("⚠ s.cfg cũ sai hash — đã chuyển sang %s" % backup)

    if not os.path.isfile(native_login_exe):
        raise FileNotFoundError("Thiếu launcher nguồn resource: %s" % native_login_exe)
    actual_launcher_hash = sha256_file(native_login_exe)
    if actual_launcher_hash != NATIVE_LOGIN_SHA256:
        raise RuntimeError(
            "YulgangLogin.exe khác build đã map: %s (expected %s)"
            % (actual_launcher_hash, NATIVE_LOGIN_SHA256))

    with open(native_login_exe, "rb") as f:
        f.seek(S_CFG_RESOURCE_RAW)
        payload = f.read(S_CFG_RESOURCE_SIZE)
    payload_hash = hashlib.sha256(payload).hexdigest()
    payload_crc = zlib.crc32(payload) & 0xFFFFFFFF
    if (len(payload) != S_CFG_RESOURCE_SIZE or payload[:2] != b"MZ"
            or payload_hash != S_CFG_SHA256 or payload_crc != S_CFG_CRC32):
        raise RuntimeError(
            "Resource #500 không khớp: size=%d sha256=%s crc32=%08X"
            % (len(payload), payload_hash, payload_crc))

    os.makedirs(os.path.dirname(s_cfg_path), exist_ok=True)
    temp_path = s_cfg_path + ".v24launcher.tmp"
    try:
        with open(temp_path, "wb") as f:
            f.write(payload)
            f.flush()
            os.fsync(f.fileno())
        os.replace(temp_path, s_cfg_path)
    finally:
        if os.path.exists(temp_path):
            os.remove(temp_path)
    state["created"] = True
    state["s_cfg_path"] = s_cfg_path
    log("✓ Đã stage resource #500 → datas\\fx\\s.cfg (CRC32=%08X)" % payload_crc)
    return state


def cleanup_s_cfg(state, log=print):
    """Dọn file tạm có kiểm chứng và khôi phục file cũ nếu đã backup."""
    if not state or not state.get("created"):
        return
    backup = state.get("backup")
    s_cfg_path = state.get("s_cfg_path", S_CFG_PATH)
    if os.path.isfile(s_cfg_path):
        if (os.path.getsize(s_cfg_path) == S_CFG_RESOURCE_SIZE
                and sha256_file(s_cfg_path) == S_CFG_SHA256
                and crc32_file(s_cfg_path) == S_CFG_CRC32):
            os.remove(s_cfg_path)
            log("✓ Đã xóa s.cfg tạm do launcher tạo")
        else:
            log("⚠ s.cfg đã thay đổi trong lúc game chạy — không tự xóa")
            return
    if backup and os.path.isfile(backup):
        os.replace(backup, s_cfg_path)
        log("✓ Đã khôi phục s.cfg cũ từ backup")


def build_client_login_frame(user, passw, machine_id=0, token3="0"):
    """Dựng frame 0x8000 đúng layout YGOnline.exe/capture gốc."""
    u = user.encode("gb18030")
    p = passw.encode("gb18030")
    t = token3.encode("gb18030")
    if max(len(u), len(p), len(t)) > 0xFFFF:
        raise ValueError("Trường login quá dài")
    payload = (
        struct.pack("<H", len(u)) + u
        + struct.pack("<H", len(p)) + p
        + struct.pack("<H", 4)
        + struct.pack("<I", machine_id & 0xFFFFFFFF)
        + struct.pack("<H", len(t)) + t
        + b"\x00" * 12
    )
    return b"\x00\x80" + struct.pack("<H", len(payload)) + payload


def parse_client_login_frame(frame):
    if len(frame) < 8 or frame[:2] != b"\x00\x80":
        raise ValueError("Không phải frame login 0x8000")
    payload_len = struct.unpack_from("<H", frame, 2)[0]
    if len(frame) != payload_len + 4:
        raise ValueError("Độ dài login không khớp header")
    offset = 4

    def read_text():
        nonlocal offset
        if offset + 2 > len(frame):
            raise ValueError("Thiếu length của chuỗi login")
        size = struct.unpack_from("<H", frame, offset)[0]
        offset += 2
        if offset + size > len(frame):
            raise ValueError("Chuỗi login vượt frame")
        raw = frame[offset:offset + size]
        offset += size
        return raw.decode("gb18030", "strict")

    return read_text(), read_text()


def build_modern_login_reply(user, passw, session=None):
    """Reply 0x8001 mà handler @YGOnline+0x744A90 thực sự đọc.

    Length field 0x0020 là hằng quan sát trong capture gốc, không phải payload length.
    Field cuối u16 mode=10 là điều kiện đưa client vào state gửi 0x8051.
    """
    u = user.encode("gb18030")
    p = passw.encode("gb18030")
    if session is None:
        session = "KRN60B" + time.strftime("%Y%m%d%H%M%S")
    s = session.encode("ascii")
    if len(s) != 20:
        raise ValueError("Session login mới phải đúng 20 byte")
    payload = (
        struct.pack("<HHH", 0, 0, 1000)
        + struct.pack("<H", len(u)) + u
        + struct.pack("<H", len(p)) + p
        + struct.pack("<H", len(s)) + s
        + struct.pack("<H", 10)
    )
    return b"\x01\x80\x20\x00" + payload


def _modern_login_success(reply):
    return (
        len(reply) >= 16
        and reply[:2] == b"\x01\x80"
        and reply[4:8] == b"\x00\x00\x00\x00"
        and reply[8:10] == b"\xE8\x03"
    )


def _old_login_success(reply):
    return len(reply) >= 8 and reply[:2] == b"\x01\x80" and reply[6:8] == b"\x33\x00"


def recv_exact(sock, size):
    chunks = []
    remaining = size
    while remaining:
        chunk = sock.recv(remaining)
        if not chunk:
            raise ConnectionError("Kết nối đóng giữa frame")
        chunks.append(chunk)
        remaining -= len(chunk)
    return b"".join(chunks)


def recv_client_frame(sock):
    header = recv_exact(sock, 4)
    payload_len = struct.unpack_from("<H", header, 2)[0]
    if payload_len > MAX_LS_FRAME_PAYLOAD:
        raise ValueError("Frame client quá lớn: %d" % payload_len)
    return header + recv_exact(sock, payload_len)


def recv_ls_idle(sock, first_timeout=8.0, idle_timeout=0.35):
    """LS cũ có length field không nhất quán; lấy tới khi đường truyền im."""
    sock.settimeout(first_timeout)
    first = sock.recv(65536)
    if not first:
        raise ConnectionError("LS đóng kết nối")
    chunks = [first]
    sock.settimeout(idle_timeout)
    while True:
        try:
            part = sock.recv(65536)
            if not part:
                break
            chunks.append(part)
        except socket.timeout:
            break
    return b"".join(chunks)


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
        """0x8000 — đúng frame mà YGOnline.exe tự dựng tại VA 0xB46810."""
        body = build_client_login_frame(user, passw)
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
        """0x8016 得到服务器列表 — frame 4 byte do client builder tạo."""
        self.sock.sendall(hx("16800000"))
        self.log("→ 0x8016 serverlist")

    def select_server(self, server_idx, channel_idx):
        """0x800C 选定服务器列表 — Player.cs L442-443: data[4]=số server, data[8]=số kênh (1-based).

        Frame: [0c 80][len2][?][sidx][?? ??][chidx]... — sidx/chidx đặt tại offset tuyệt đối 4 và 8.
        Reply 0x8064: [64 80][len2][ip_len2@4][ip][port2][...][namelen][name][namelen][name]
        """
        payload = (
            struct.pack("<I", server_idx + 1)
            + struct.pack("<I", channel_idx + 1)
            + b"\xE8"
        )
        frame = hx("0c80") + struct.pack("<H", len(payload)) + payload
        self.sock.sendall(frame)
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


def _trace_tcp_chunk(direction, data, log, verbose, capture=None, channel="LS"):
    """Log một TCP chunk mà không giả rằng ranh giới recv là ranh giới packet.

    Chế độ verbose ghi toàn bộ chunk để phục vụ phát triển client/GS.
    Packet GS (AA55...) hiện thêm command tại offset 8 (sau 2 byte magic + 2 len
    + 2 id-reserved + 2 cmd) cho trace đường game dễ đối chiếu log GS.
    """
    if capture is not None:
        capture.record(channel, direction, data)
    opcode = struct.unpack_from("<H", data, 0)[0] if len(data) >= 2 else None
    if data[:2] == b"\xAA\x55" and len(data) >= 10:
        cmd = struct.unpack_from("<H", data, 8)[0]
        opcode_text = "AA55 cmd=0x%04X" % cmd
        opcode = "AA55"
        credential = False
    elif opcode is not None:
        opcode_text = "0x%04X" % opcode
        credential = opcode in (0x8000, 0x8001)
    else:
        opcode_text = "<partial>"
        credential = False
    if verbose:
        log("[native %s] first=%s, TCP chunk=%d B: %s" % (
            direction, opcode_text, len(data), hx(data, 256)))
    else:
        log("[native %s] first=%s, TCP chunk=%d B" % (
            direction, opcode_text, len(data)))


def _attach_hhha_safely(injector, pid, dll, log):
    """Attach hhha.dll vào client V25 ĐANG SỐNG (mode --attach của injector).

    Được gọi bằng threading.Timer sau khi client đã qua init render. Nếu client
    đã thoát (poll khác None) thì bỏ qua im lặng — đây là đường chẩn đoán, không
    ném lỗi về luồng chính.
    """
    try:
        result = subprocess.run(
            [injector, "--attach", str(pid), dll],
            capture_output=True, text=True, timeout=30)
        line = (result.stdout or "").strip().splitlines()
        msg = line[-1] if line else "no output"
        if "HHHA_ATTACH_OK" in msg:
            log("[V25 attach] %s (sau khi client ổn định)" % msg)
        else:
            log("[V25 attach] KHÔNG thành công: %s (exit=%s)" % (
                msg, result.returncode))
    except Exception as exc:
        log("[V25 attach] lỗi: %s" % exc)


def build_gs_login_0001(user, ip="127.0.0.1"):
    """Frame 0x0001 连接登陆 vào GS, đúng layout capture HKFree session A (134 B).

    Một số đường khởi động V25 tự phát 0x0001, một số đường cần launcher bơm;
    hàm này chỉ dùng cho trường hợp thiếu frame, không được gửi trùng.
    Handler GS 连接登陆 chỉ đọc: user (Seek10, ReadString 30 — dừng ở \\0) và IP
    (Seek78, ReadString 28); các byte khác zero an toàn. Đã đối chiếu field với
    frame remote: header/name/serverid/IP khớp tuyệt đối (digest LS không đọc).
    """
    u = user.encode("gb18030")
    if not 1 <= len(u) <= 16:
        raise ValueError("user phải 1..16 byte cho field 16 B")
    b = bytearray(134)
    b[0], b[1] = 0xAA, 0x55
    struct.pack_into("<H", b, 2, 128)      # LN
    struct.pack_into("<H", b, 8, 0x0001)   # opcode
    struct.pack_into("<H", b, 10, 120)     # plen
    b[12:12 + len(u)] = u                  # name @12 (16 B field)
    b[43:47] = b"1000"                     # serverid — giữ như capture
    b[76:80] = b"\x7e\x00\x01\x00"         # machine-flag pattern như capture
    ipb = ip.encode("ascii")
    b[80:80 + len(ipb)] = ipb              # IP @80 (handler offset 78 sau strip)
    b[132], b[133] = 0x55, 0xAA
    return bytes(b)


def build_gs_character_select(slot):
    """Frame 0x0005 chọn nhân vật đã quan sát trong capture V25.

    Wire layout cố định 19B: slot nằm tại offset 12; các byte CE03/C600 là
    phần đuôi client gửi kèm. Chỉ dùng cho smoke-test có opt-in rõ ràng.
    """
    slot = int(slot)
    if slot < 0 or slot > 3:
        raise ValueError("slot nhân vật phải trong khoảng 0..3")
    # Frame đã bắt được từ client thật: đúng 19 byte. Không thêm byte 00
    # giữa slot và CE03; byte slot nằm tại offset 12.
    frame = bytearray.fromhex("AA550D00000000000500050000CE03C60055AA")
    frame[12] = slot
    return bytes(frame)


def _contains_gs_opcode(data, opcode):
    """Return True when a TCP chunk contains a complete AA55 opcode frame.

    TCP receive boundaries are not packet boundaries, so checking only
    ``data[:2]`` or searching for the opcode bytes can mistake payload bytes
    for a command.  The V25 login guard only needs a conservative detector:
    it validates the AA55 marker and the command position at +8.
    """
    if not data or len(data) < 10:
        return False
    marker = 0
    while True:
        marker = data.find(b"\xaa\x55", marker)
        if marker < 0:
            return False
        if marker + 10 <= len(data):
            try:
                if struct.unpack_from("<H", data, marker + 8)[0] == opcode:
                    return True
            except struct.error:
                pass
        marker += 2


def run_transparent_proxy(listen_port, target_host, target_port, log=print,
                          ready_event=None, stop_event=None, state=None,
                          verbose=True, direction_prefix="LS",
                          rewrite_gs_endpoint=None, capture=None,
                          inject_gs_login_user=None, auto_select_slot=None):
    """Proxy trace thuần TCP: không parse, không sửa và không sinh packet LS.

    Đây là mode mặc định cho LS đã bật `新协议=1`. Việc log theo TCP chunk chỉ
    phục vụ quan sát; mọi byte được forward nguyên thứ tự, kể cả khi nhiều frame
    bị gộp trong một recv.

    direction_prefix: nhãn log ("LS" cho đường login, "GS" cho đường game).
    rewrite_gs_endpoint: (host, port) — nếu đặt, mọi reply 0x8064 của LS sẽ bị
    rewrite IP/port GS trỏ tới proxy GS để client nối qua proxy (bắt được cả
    đường game). Reply 0x8064 layout: [64 80][len2][ip_len2@4][ip][port2]...
    """
    if stop_event is None:
        stop_event = threading.Event()
    if state is None:
        state = {}
    server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    try:
        server.bind((PROXY_HOST, listen_port))
        server.listen(2)
        server.settimeout(0.5)
    except OSError as exc:
        state["error"] = str(exc)
        log("[%s] LỖI bind %s:%d: %s" % (direction_prefix, PROXY_HOST, listen_port, exc))
        if ready_event:
            ready_event.set()
        server.close()
        return

    def rewrite_8064(buf):
        """Rewrite IP/port GS trong mọi frame 0x8064 có trong buf (trả buf mới).

        Frame: [64 80][len2][ip_len2@4][ip@6..][port u16 LE]. Chỉ sửa khi frame
        nằm trọn trong buf; IP mới dài hơn/bằng cũ không được (đổi len frame),
        nên chỉ hỗ trợ IP ASCII cùng độ dài (127.0.0.1 → 127.0.0.1) và luôn ghi
        đè port. Frame 0x8064 xuất hiện ở đầu reply LS, không nằm giữa chunk.
        """
        if rewrite_gs_endpoint is None:
            return buf, False
        new_host, new_port = rewrite_gs_endpoint
        host_bytes = new_host.encode("ascii")
        out = bytearray(buf)
        pos = 0
        complete = False
        while True:
            idx = out.find(b"\x64\x80", pos)
            if idx < 0 or idx + 8 > len(out):
                break
            ip_len = struct.unpack_from("<H", out, idx + 4)[0]
            port_off = idx + 6 + ip_len
            if ip_len < 1 or ip_len > 64 or port_off + 2 > len(out):
                pos = idx + 2
                continue
            complete = True
            old_ip = bytes(out[idx + 6:idx + 6 + ip_len]).decode("ascii", "replace")
            old_port = struct.unpack_from("<H", out, port_off)[0]
            if ip_len != len(host_bytes):
                log("[%s] ⚠ rewrite 0x8064 bỏ qua: IP cũ %r dài khác IP mới %r"
                    % (direction_prefix, old_ip, new_host))
            else:
                out[idx + 6:idx + 6 + ip_len] = host_bytes
            struct.pack_into("<H", out, port_off, new_port)
            log("[%s] rewrite 0x8064: %s:%d → %s:%d"
                % (direction_prefix, old_ip, old_port, new_host, new_port))
            pos = port_off + 2
        return bytes(out), complete

    def handle_session(client, address):
        target = None
        session_done = threading.Event()
        try:
            target = socket.create_connection((target_host, target_port), timeout=8)
            client.settimeout(0.5)
            target.settimeout(0.5)
            log("[%s] YGOnline socket %s:%s đã nối %s thật"
                % (direction_prefix, address[0], address[1], direction_prefix))

            # Buffer nhỏ cho rewrite 0x8064. TCP có thể tách marker/header/port
            # thành nhiều recv; không được forward 0x8064 nửa chừng với port GS thật.
            rewrite_pending = rewrite_gs_endpoint is not None
            rewrite_stream = bytearray()

            def pump(source, destination, direction):
                nonlocal rewrite_pending
                injected_login = False
                client_login_seen = False
                injected_select = False
                char_list_frames = 0
                try:
                    while not stop_event.is_set() and not session_done.is_set():
                        try:
                            data = source.recv(65536)
                        except socket.timeout:
                            continue
                        if not data:
                            break
                        # Some V25 launch paths already send the legacy 0x0001
                        # connection-login frame themselves.  The old guard only
                        # looked for 0x1606 and therefore injected a duplicate;
                        # GS then treated the second frame as an illegal login and
                        # disconnected the character-list session.  Record the
                        # client frame first and inject only when it is absent.
                        if (direction == "C→%s" % direction_prefix
                                and _contains_gs_opcode(data, 0x0001)):
                            client_login_seen = True
                            log("[%s] client đã gửi 0x0001 连接登陆; bỏ qua inject trùng"
                                % direction_prefix)
                        if (inject_gs_login_user and not injected_login
                                and not client_login_seen
                                and direction == "C→%s" % direction_prefix
                                and _contains_gs_opcode(data, 0x1606)):
                            login_frame = build_gs_login_0001(inject_gs_login_user)
                            destination.sendall(login_frame)
                            if capture is not None:
                                capture.record(direction_prefix,
                                               "proxy→%s" % direction_prefix,
                                               login_frame)
                            log("[%s] proxy đã inject 0x0001 连接登陆 (user=%s, %d B)"
                                % (direction_prefix, inject_gs_login_user,
                                   len(login_frame)))
                            injected_login = True
                        if rewrite_pending and direction == "%s→C" % direction_prefix:
                            rewrite_stream.extend(data)
                            marker = rewrite_stream.find(b"\x64\x80")
                            if marker < 0:
                                # Forward everything except a trailing 0x64 that
                                # may be the first half of the marker.
                                keep = 1 if rewrite_stream[-1:] == b"\x64" else 0
                                if len(rewrite_stream) > keep:
                                    if keep:
                                        forwarded = bytes(rewrite_stream[:-1])
                                        del rewrite_stream[:-1]
                                    else:
                                        forwarded = bytes(rewrite_stream)
                                        rewrite_stream.clear()
                                    destination.sendall(forwarded)
                                    _trace_tcp_chunk(direction, forwarded, log, verbose, capture, direction_prefix)
                                continue
                            if marker > 0:
                                forwarded = bytes(rewrite_stream[:marker])
                                destination.sendall(forwarded)
                                _trace_tcp_chunk(direction, forwarded, log, verbose, capture, direction_prefix)
                                del rewrite_stream[:marker]
                            rewritten, complete = rewrite_8064(bytes(rewrite_stream))
                            if not complete:
                                continue
                            data = rewritten
                            rewrite_stream.clear()
                            rewrite_pending = False
                        # Smoke-test opt-in: sau khi GS đã phát đủ bốn row
                        # 0x0011 (capture hiện tại có bốn nhân vật), phát lại
                        # frame chọn slot đã thấy trên wire để đi tiếp vào
                        # flow khởi tạo world. Mặc định không inject.
                        if (auto_select_slot is not None and not injected_select
                                and direction == "%s→C" % direction_prefix
                                and data[:2] == b"\xaa\x55" and len(data) >= 3491
                                and struct.unpack_from("<H", data, 8)[0] == 0x0011):
                            char_list_frames += 1
                            if char_list_frames >= 4:
                                select_frame = build_gs_character_select(auto_select_slot)
                                target.sendall(select_frame)
                                if capture is not None:
                                    capture.record(direction_prefix,
                                                   "proxy→%s" % direction_prefix,
                                                   select_frame)
                                log("[%s] proxy đã inject 0x0005 chọn slot=%d (%d B)"
                                    % (direction_prefix, auto_select_slot,
                                       len(select_frame)))
                                injected_select = True
                        destination.sendall(data)
                        _trace_tcp_chunk(direction, data, log, verbose, capture, direction_prefix)
                except (ConnectionError, OSError) as exc:
                    if not stop_event.is_set():
                        log("[%s] %s dừng: %s" % (direction_prefix, direction, exc))
                finally:
                    session_done.set()
                    try:
                        destination.shutdown(socket.SHUT_WR)
                    except OSError:
                        pass

            up = threading.Thread(
                target=pump, args=(client, target, "C→%s" % direction_prefix), daemon=True)
            down = threading.Thread(
                target=pump, args=(target, client, "%s→C" % direction_prefix), daemon=True)
            up.start()
            down.start()
            while not stop_event.is_set() and not session_done.wait(0.25):
                pass
        except (ConnectionError, OSError) as exc:
            log("[%s] đóng phiên: %s" % (direction_prefix, exc))
        finally:
            session_done.set()
            try:
                client.close()
            except OSError:
                pass
            if target is not None:
                try:
                    target.close()
                except OSError:
                    pass

    actual_port = None
    try:
        server_bind = server.getsockname()
        actual_port = server_bind[1]
    except OSError:
        pass
    state["listening"] = True
    state["port"] = actual_port or listen_port
    log("[%s] trace nguyên byte %s:%d -> %s:%d" % (
        direction_prefix, PROXY_HOST, listen_port, target_host, target_port))
    if ready_event:
        ready_event.set()
    try:
        while not stop_event.is_set():
            try:
                client, address = server.accept()
            except socket.timeout:
                continue
            threading.Thread(
                target=handle_session, args=(client, address), daemon=True).start()
    finally:
        server.close()
        state["listening"] = False

def run_compat_proxy(listen_port, target_host, target_port, log=print,
                     ready_event=None, stop_event=None, state=None, verbose=True,
                     capture=None):
    """Cầu nối protocol client mới → LS V24 cũ, chỉ nghe localhost.

    Không giả xác thực: 0x8000 luôn được gửi tới LS thật trước. Chỉ sau khi reply
    của LS chứng minh login thành công mới dựng lại layout 0x8001 mà client mới đọc.
    """
    if stop_event is None:
        stop_event = threading.Event()
    if state is None:
        state = {}
    server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    try:
        server.bind((PROXY_HOST, listen_port))
        server.listen(2)
        server.settimeout(0.5)
    except OSError as exc:
        state["error"] = str(exc)
        log("[compat] LỖI bind %s:%d: %s" % (PROXY_HOST, listen_port, exc))
        if ready_event:
            ready_event.set()
        server.close()
        return

    actual_port = server.getsockname()[1]
    state["listening"] = True
    state["port"] = actual_port
    log("[compat] nghe %s:%d -> %s:%d" % (
        PROXY_HOST, actual_port, target_host, target_port))
    if ready_event:
        ready_event.set()

    def handle_session(client, address):
        target = None
        authenticated = False
        login_user = None
        login_password = None
        try:
            client.settimeout(30)
            target = socket.create_connection((target_host, target_port), timeout=8)
            log("[compat] YGOnline PID-socket %s:%s đã nối LS thật" % address[:2])
            while not stop_event.is_set():
                frame = recv_client_frame(client)
                if capture is not None:
                    capture.record("LS", "C→LS", frame)
                opcode = struct.unpack_from("<H", frame, 0)[0]

                if opcode == 0x8000:
                    login_user, login_password = parse_client_login_frame(frame)
                    log("[C→LS] 0x8000 login user=%s, %d B (password đã ẩn)" % (
                        login_user, len(frame)))
                    target.sendall(frame)
                    reply = recv_ls_idle(target)
                    if capture is not None:
                        capture.record("LS", "LS→C", reply)
                    if not (_old_login_success(reply) or _modern_login_success(reply)):
                        log("[LS→C] login bị từ chối, chuyển nguyên reply %d B: %s" % (
                            len(reply), hx(reply, 32)))
                        client.sendall(reply)
                        continue
                    authenticated = True
                    modern = build_modern_login_reply(login_user, login_password)
                    client.sendall(modern)
                    if capture is not None:
                        capture.record("LS", "LS→C", modern)
                    log("[LS→C] SQL xác thực OK; chuẩn hóa 0x8001 thành %d B, mode=10" % len(modern))
                    continue

                if opcode == 0x8051:
                    if not authenticated:
                        raise PermissionError("Nhận 0x8051 trước khi LS xác thực 0x8000")
                    if len(frame) != 38 or frame[4:6] != b"\x20\x00":
                        raise ValueError("0x8051 sai layout: %d B" % len(frame))
                    digest = frame[6:38]
                    if not any(digest):
                        raise ValueError("0x8051 device digest rỗng")
                    # Handler 0x8052 của client: payload u16=1 -> tự gửi 0x8016.
                    client.sendall(b"\x52\x80\x02\x00\x01\x00")
                    if capture is not None:
                        capture.record("LS", "LS→C", b"\x52\x80\x02\x00\x01\x00")
                    log("[C→compat] 0x8051 digest 32 B; [compat→C] 0x8052(1)")
                    continue

                if opcode not in (0x800A, 0x8016, 0x800C):
                    raise ValueError("Opcode LS chưa map: 0x%04X" % opcode)
                if opcode in (0x8016, 0x800C) and not authenticated:
                    raise PermissionError("Opcode 0x%04X trước xác thực" % opcode)

                names = {0x800A: "version", 0x8016: "serverlist", 0x800C: "select"}
                if verbose:
                    log("[C→LS] 0x%04X %s, %d B: %s" % (
                        opcode, names[opcode], len(frame), hx(frame, 32)))
                target.sendall(frame)
                reply = recv_ls_idle(target)
                client.sendall(reply)
                if capture is not None:
                    capture.record("LS", "LS→C", reply)
                log("[LS→C] %s, %d B: %s" % (
                    names[opcode], len(reply), hx(reply, 48) if verbose else hx(reply, 8)))
        except (ConnectionError, OSError, ValueError, PermissionError) as exc:
            log("[compat] đóng phiên: %s" % exc)
        finally:
            try:
                client.close()
            except OSError:
                pass
            if target is not None:
                try:
                    target.close()
                except OSError:
                    pass

    try:
        while not stop_event.is_set():
            try:
                client, address = server.accept()
            except socket.timeout:
                continue
            thread = threading.Thread(
                target=handle_session, args=(client, address), daemon=True)
            thread.start()
    finally:
        server.close()
        state["listening"] = False


# Tên cũ được giữ làm wrapper để script ngoài không vỡ; hành vi nay là proxy tương thích.
def run_proxy(listen_port, target_host, target_port, log):
    return run_compat_proxy(listen_port, target_host, target_port, log)


def main():
    # Các cờ CLI không chứa credential và được giữ nguyên qua ShellExecuteW
    # khi launcher tự nâng quyền. Biến môi trường có thể bị mất ở ranh giới UAC,
    # nên smoke-test tự động ưu tiên cờ này rồi dùng user/pass đã lưu cục bộ.
    cli_args = sys.argv[1:]
    profile_name = os.environ.get("V24_CLIENT_PROFILE", "v24").strip().lower()
    if "--client-profile" in cli_args:
        profile_index = cli_args.index("--client-profile")
        if profile_index + 1 < len(cli_args):
            profile_name = cli_args[profile_index + 1].strip().lower()
    selected_profile = resolve_client_profile(profile_name)
    profile_state_ini = os.path.join(
        os.path.dirname(os.path.abspath(__file__)),
        "launcher_state_%s.ini" % selected_profile["name"])
    auto_login_requested = (
        os.environ.get("V24_AUTO_LOGIN") == "1"
        or "--auto-login" in cli_args
    )
    runtime_log_file = os.environ.get("V24_LOG_FILE")
    if "--log-file" in cli_args:
        log_index = cli_args.index("--log-file")
        if log_index + 1 < len(cli_args):
            runtime_log_file = os.path.abspath(cli_args[log_index + 1])
    # Luôn giữ một raw capture trên đĩa. Khi launcher tự nâng quyền qua UAC,
    # biến môi trường có thể không đi qua; mặc định này bảo đảm phiên native
    # vẫn có bằng chứng LS/GS thay vì chỉ còn log trong cửa sổ Tk.
    if not runtime_log_file:
        runtime_log_file = os.path.join(
            os.path.dirname(os.path.abspath(__file__)),
            "runtime_capture_%s.log" % time.strftime("%Y%m%d_%H%M%S"))

    # Client YGOnline.exe có manifest requireAdministrator -> launcher phải elevated
    # để Popen không bắn WinError 740. Tự elevate 1 lần qua UAC.
    if True:  # áp cho cả script lẫn exe
        try:
            import ctypes
            is_admin = ctypes.windll.shell32.IsUserAnAdmin() != 0
        except Exception:
            is_admin = False
        if not is_admin:
            python_exe = sys.executable
            if getattr(sys, "frozen", False):
                # exe: chạy lại chính exe với UAC
                params = subprocess.list2cmdline(sys.argv[1:])
                ctypes.windll.shell32.ShellExecuteW(
                    None, "runas", sys.executable, params, None, 1)
            else:
                # script: chạy lại python.exe với script + args
                params = subprocess.list2cmdline(
                    [os.path.abspath(__file__)] + sys.argv[1:])
                ctypes.windll.shell32.ShellExecuteW(
                    None, "runas", python_exe, params,
                    None, 1)
            sys.exit(0)

    root = tk.Tk()
    root.title(APP_TITLE)
    root.geometry("760x620")
    ttk.Label(root, text="Đăng nhập Client %s" % selected_profile["name"].upper(), font=("", 13, "bold")).pack(pady=8)
    frm = ttk.Frame(root)
    frm.pack()
    ttk.Label(frm, text="Tài khoản:").grid(row=0, column=0, sticky="e", padx=4, pady=4)
    e_user = ttk.Entry(frm, width=26)
    e_user.grid(row=0, column=1, pady=4)
    ttk.Label(frm, text="Mật khẩu:").grid(row=1, column=0, sticky="e", padx=4, pady=4)
    e_pass = ttk.Entry(frm, width=26, show="*")
    e_pass.grid(row=1, column=1, pady=4)
    ttk.Label(frm, text="LoginServer host:port:").grid(row=2, column=0, sticky="e", padx=4, pady=4)
    e_ls = ttk.Entry(frm, width=26)
    e_ls.insert(0, "%s:%s" % (LS_HOST_DEFAULT, LS_PORT_DEFAULT))
    e_ls.grid(row=2, column=1, pady=4)
    var_verbose = tk.BooleanVar(value=True)
    var_protocol = tk.StringVar(
        value=os.environ.get("V24_PROTOCOL_MODE", "native").strip().lower())
    if var_protocol.get() not in ("native", "legacy"):
        var_protocol.set("native")
    ttk.Radiobutton(
        frm,
        text="Native trace — LS mới, chuyển tiếp nguyên byte (khuyên dùng)",
        variable=var_protocol,
        value="native").grid(
            row=3, column=0, columnspan=2, sticky="w", padx=4, pady=2)
    ttk.Radiobutton(
        frm,
        text="Legacy bridge — chỉ dùng với LS cũ chưa hỗ trợ 0x8051",
        variable=var_protocol,
        value="legacy").grid(
            row=4, column=0, columnspan=2, sticky="w", padx=4, pady=2)
    var_remember = tk.BooleanVar(value=True)
    cb_remember = ttk.Checkbutton(
        frm,
        text="Ghi nhớ mật khẩu",
        variable=var_remember)
    cb_remember.grid(row=5, column=0, columnspan=2, sticky="w", padx=4, pady=2)
    cb_proxy = ttk.Checkbutton(
        frm,
        text="Ghi hex chi tiết (credential luôn được che)",
        variable=var_verbose)
    cb_proxy.grid(row=6, column=0, columnspan=2, sticky="w", padx=4, pady=2)
    # Nút Đăng nhập LÊN TRÊN — tạo sớm (lambda resolve do_login lúc click),
    # pack ngay dưới form nhập nên luôn thấy không phải kéo giãn khung.
    login_button = ttk.Button(root, text="Đăng nhập", command=lambda: do_login())
    login_button.pack(pady=6)
    proxy_log_box = tk.Text(root, height=13, state="disabled", fg="#0659b7")
    proxy_log_box.pack(fill="x", padx=8, pady=2)
    log_box = tk.Text(root, height=10, state="disabled")
    log_box.pack(fill="both", expand=True, padx=8, pady=6)

    def append_box(box, msg):
        def write_now():
            try:
                box.configure(state="normal")
                box.insert("end", msg + "\n")
                # Giới hạn độ dài widget: hex log tích vô hạn làm Tk treo dần.
                lines = int(box.index("end-1c").split(".")[0])
                if lines > 500:
                    box.delete("1.0", "%d.0" % (lines - 500))
                box.see("end")
                box.configure(state="disabled")
            except tk.TclError:
                pass
        if threading.current_thread() is threading.main_thread():
            write_now()
        else:
            try:
                root.after(0, write_now)
            except tk.TclError:
                pass

    def load_saved_state():
        """Đọc user/pass/LS đã lưu từ lần trước — tự điền ô input."""
        try:
            state_path = profile_state_ini if os.path.isfile(profile_state_ini) else STATE_INI
            if not os.path.isfile(state_path):
                return {}
            saved = {}
            with open(state_path, encoding="utf-8") as f:
                for line in f:
                    if "=" in line:
                        k, v = line.split("=", 1)
                        saved[k.strip()] = v.strip()
            if saved.get("user"):
                e_user.insert(0, saved["user"])
            if saved.get("pass") and saved.get("remember") == "1":
                e_pass.insert(0, unprotect_saved_password(saved["pass"]))
            if saved.get("ls"):
                e_ls.delete(0, "end")
                e_ls.insert(0, saved["ls"])
            var_remember.set(saved.get("remember", "1") == "1")
            return saved
        except Exception:
            return {}

    def save_saved_state(user, passw, ls_hostport, remember):
        """Ghi state riêng theo profile; mật khẩu được bảo vệ bằng Windows DPAPI."""
        try:
            protected_password = protect_saved_password(passw) if remember else ""
            with open(profile_state_ini, "w", encoding="utf-8") as f:
                f.write("user=%s\n" % user)
                f.write("pass=%s\n" % protected_password)
                f.write("ls=%s\n" % ls_hostport)
                f.write("remember=%d\n" % (1 if remember else 0))
                f.write("profile=%s\n" % selected_profile["name"])
        except Exception:
            pass

    def plog(msg):
        if runtime_log_file:
            with open(runtime_log_file, "a", encoding="utf-8") as f:
                f.write(msg + "\n")
        append_box(proxy_log_box, msg)

    def log(msg):
        if runtime_log_file:
            with open(runtime_log_file, "a", encoding="utf-8") as f:
                f.write(msg + "\n")
        append_box(log_box, msg)

    def set_button_enabled(enabled):
        try:
            login_button.configure(state="normal" if enabled else "disabled")
        except tk.TclError:
            pass

    def login_worker(user, passw, host, real_port, protocol_mode, verbose, profile=None):
        profile = profile or selected_profile
        stage_state = None
        proxy_stop = threading.Event()
        process = None
        capture = None
        try:
            capture = CaptureSession(runtime_log_file)
            capture.set_state(protocol=protocol_mode, user=user, ls_host=host,
                              ls_port=real_port, gs_proxy_port=GS_PROXY_PORT_DEFAULT)
            client_exe = profile["client_exe"]
            client_dir = profile["client_dir"]
            if not os.path.isfile(client_exe):
                raise FileNotFoundError("Thiếu client profile %s: %s" % (profile["name"], client_exe))
            actual_client_hash = sha256_file(client_exe)
            accepted_client_hashes = profile.get(
                "accepted_sha256", (profile["sha256"],))
            if actual_client_hash not in accepted_client_hashes:
                raise RuntimeError(
                    "YGOnline.exe profile %s khác hash đã map: %s" % (profile["name"], actual_client_hash))

            stage_state = prepare_s_cfg(profile, log)
            ready = threading.Event()
            proxy_state = {}
            proxy_target = (
                run_transparent_proxy if protocol_mode == "native"
                else run_compat_proxy)
            proxy_kwargs = {
                "ready_event": ready,
                "stop_event": proxy_stop,
                "state": proxy_state,
                "verbose": verbose,
                "capture": capture,
            }
            if protocol_mode == "native":
                # Rewrite IP/port GS trong reply 0x8064 của LS để client nối GS
                # qua proxy thứ hai → bắt được toàn bộ packet AA55 client↔GS.
                # GS thật lấy từ biến môi trường (mặc định 127.0.0.1:1991).
                gs_host = os.environ.get("V24_EXPECT_GS_HOST", "127.0.0.1")
                try:
                    gs_port = int(os.environ.get("V24_EXPECT_GS_PORT", "1991"))
                except ValueError:
                    gs_port = 1991
                proxy_kwargs["direction_prefix"] = "LS"
                proxy_kwargs["rewrite_gs_endpoint"] = (gs_host, GS_PROXY_PORT_DEFAULT)
            proxy_thread = threading.Thread(
                target=proxy_target,
                args=(PROXY_PORT_DEFAULT, host, real_port, plog),
                kwargs=proxy_kwargs,
                daemon=True)
            proxy_thread.start()
            if not ready.wait(3):
                raise TimeoutError("Proxy %s không khởi động sau 3 giây" % protocol_mode)
            if proxy_state.get("error"):
                raise OSError(proxy_state["error"])

            # Proxy đường GS (forward 2 chiều + log mọi chunk AA55 client↔GS).
            if protocol_mode == "native":
                gs_ready = threading.Event()
                gs_proxy_state = {}
                gs_host = os.environ.get("V24_EXPECT_GS_HOST", "127.0.0.1")
                try:
                    gs_port = int(os.environ.get("V24_EXPECT_GS_PORT", "1991"))
                except ValueError:
                    gs_port = 1991
                gs_proxy_thread = threading.Thread(
                    target=run_transparent_proxy,
                    args=(GS_PROXY_PORT_DEFAULT, gs_host, gs_port, plog),
                    kwargs={
                        "ready_event": gs_ready,
                        "stop_event": proxy_stop,
                        "state": gs_proxy_state,
                        "verbose": verbose,
                        "direction_prefix": "GS",
                        "capture": capture,
                        "inject_gs_login_user": user,
                    },
                    daemon=True)
                gs_proxy_thread.start()
                if not gs_ready.wait(3):
                    raise TimeoutError("Proxy GS không khởi động sau 3 giây")
                if gs_proxy_state.get("error"):
                    raise OSError(gs_proxy_state["error"])

            env = dict(os.environ)
            env["LRCodePage"] = "1258"
            env["LRLCID"] = "1066"
            args = [
                client_exe, PROXY_HOST, str(PROXY_PORT_DEFAULT),
                "0", "1000", user, passw,
            ]
            log("→ YGOnline.exe 127.0.0.1 %d 0 1000 %s <password>" % (
                PROXY_PORT_DEFAULT, user))
            log("  protocol=%s (%s)" % (
                protocol_mode,
                "nguyên byte" if protocol_mode == "native" else "cầu nối LS cũ"))
            log("  profile=%s; exe=%s; hash=%s" % (profile["name"], client_exe, actual_client_hash))
            log("  cwd=%s; LRCodePage=1258; LRLCID=1066" % client_dir)
            if profile["name"] == "v25" and os.environ.get("V25_DISABLE_HHHA") != "1":
                # V25 YGOnline.exe không import font.dll. Bằng chứng 8/9: inject
                # TRƯỚC resume (CREATE_SUSPENDED + LoadLibrary trước main) làm
                # client teardown ngay tại 'Login Interface 성공' (13:16 exit giây 8,
                # log_30800 chỉ có InvalidateDeviceObjects, chưa mở socket nào) —
                # DllMain của FontHookx32 chạy quá sớm, thấy image/pattern chưa sẵn
                # sàng. Bằng chứng ngược: phiên no-hook 06:44 đi tới world-init.
                # Chuyển sang ATTACH SAU: client tự khởi động bình thường qua Popen,
                # chờ nó qua giai đoạn init render (12s — sau 'Login Interface' theo
                # log client), rồi attach hhha.dll bằng --attach vào PID đang sống.
                # V24 giữ nguyên đường Popen cũ.
                hhha_dll = profile["hhha_dll"]
                injector = profile["hhha_injector"]
                if not os.path.isfile(hhha_dll):
                    raise FileNotFoundError("Thiếu V25 hook DLL: %s" % hhha_dll)
                if not os.path.isfile(injector):
                    raise FileNotFoundError(
                        "Thiếu injector x86; build tools\\V25HhhaInjector trước: %s" % injector)
                process = subprocess.Popen(args, cwd=client_dir, env=env)
                client_pid = process.pid
                log("  V25 client PID %d khởi động no-hook; sẽ attach hhha.dll sau khi ổn định" % client_pid)
                try:
                    attach_delay = int(os.environ.get("V25_HHHA_ATTACH_DELAY", "12"))
                except ValueError:
                    attach_delay = 12
                threading.Timer(attach_delay, _attach_hhha_safely,
                                args=(injector, client_pid, hhha_dll, log)).start()
            elif profile["name"] == "v25":
                # Diagnostic-only escape hatch: prove the V25 network/handshake
                # independently from hhha.dll. It is opt-in and leaves V24
                # behavior unchanged; production V25 keeps pre-resume injection.
                log("  V25 chẩn đoán: bỏ qua hhha.dll (V25_DISABLE_HHHA=1)")
                process = subprocess.Popen(args, cwd=client_dir, env=env)
                client_pid = process.pid
            else:
                log("  font.dll được PE loader nạp tự động; không inject DLL")
                process = subprocess.Popen(args, cwd=client_dir, env=env)
                client_pid = process.pid
            capture.set_state(protocol=protocol_mode, user=user, ls_host=host,
                              ls_port=real_port, gs_proxy_port=GS_PROXY_PORT_DEFAULT,
                              client_pid=client_pid)
            log("Client PID %d — theo dõi handshake 30 giây..." % client_pid)

            for second in range(1, 31):
                time.sleep(1)
                if process.poll() is not None:
                    log("✗ Client thoát lúc giây %d, exit=%s" % (
                        second, process.returncode))
                    break
            else:
                log("✓ Client sống qua 30 giây; giữ launcher/proxy cho tới khi game đóng")

            if process.poll() is None:
                process.wait()
                log("Client đã đóng, exit=%s" % process.returncode)
        except Exception as exc:
            log("LỖI: %s" % exc)
        finally:
            proxy_stop.set()
            if capture is not None:
                try:
                    capture.close()
                except Exception:
                    pass
            if process is None or process.poll() is not None:
                try:
                    cleanup_s_cfg(stage_state, log)
                except Exception as cleanup_exc:
                    log("⚠ Không dọn được s.cfg tạm: %s" % cleanup_exc)
            try:
                root.after(0, lambda: set_button_enabled(True))
            except tk.TclError:
                pass

    def do_login():
        user = e_user.get().strip()
        passw = e_pass.get()
        endpoint = e_ls.get().strip()
        host, separator, port_text = endpoint.rpartition(":")
        if not separator:
            host, port_text = endpoint, str(LS_PORT_DEFAULT)
        host = host.strip()
        try:
            real_port = int(port_text)
        except ValueError:
            log("LỖI: port LS không hợp lệ: %s" % port_text)
            return
        if not user or not passw or not host or not (1 <= real_port <= 65535):
            log("LỖI: cần đủ tài khoản, mật khẩu và host:port hợp lệ")
            return
        save_saved_state(user, passw, "%s:%s" % (host, real_port), var_remember.get())
        set_button_enabled(False)
        threading.Thread(
            target=login_worker,
                args=(
                user, passw, host, real_port,
                var_protocol.get(), var_verbose.get(), selected_profile),

            daemon=True).start()

    # Chế độ tự động cho smoke-test/runtime: không lưu credential trong source.
    # Ví dụ PowerShell: $env:V24_AUTO_LOGIN='1'; $env:V24_USER='001100';
    # $env:V24_PASS='963963'; python tools\ygame_launcher.py
    load_saved_state()
    if auto_login_requested:
        # Env chỉ override khi thực sự có giá trị. Nếu không có, giữ credential
        # đã nhớ từ launcher_state_<profile>.ini để double-click vẫn auto-login.
        env_user = os.environ.get("V24_USER", "").strip()
        env_pass = os.environ.get("V24_PASS", "")
        if env_user:
            e_user.delete(0, "end")
            e_user.insert(0, env_user)
        if env_pass:
            e_pass.delete(0, "end")
            e_pass.insert(0, env_pass)
        if e_user.get().strip() and e_pass.get():
            root.after(300, do_login)
        else:
            log("ℹ Auto-login chưa có credential đã lưu; nhập một lần, giữ bật 'Ghi nhớ mật khẩu'.")
    root.mainloop()


if __name__ == "__main__":
    main()
