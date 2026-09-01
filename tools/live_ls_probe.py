# -*- coding: utf-8 -*-
"""Probe giao thức LS thật mà không khởi động YGOnline.exe.

Credential chỉ lấy từ V24_USER/V24_PASS và không bao giờ được in ra.  Probe gửi
đúng ba frame mà client native gửi: 0x8000, 0x8051 và 0x800C.  Mục tiêu là tách
việc xác minh wire protocol/SQL khỏi UAC và giao diện của game.
"""

import os
import socket
import struct
import sys

import ygame_launcher as launcher


DEVICE_DIGEST = bytes.fromhex(
    "8E D9 E4 B1 F2 D9 E4 B4 F7 DC E2 B3 F5 D0 E8 B6 "
    "F7 D8 E0 B3 F5 DA E4 BB F0 DF E7 B3 F3 D8 E1 B3"
)


def require_environment(name):
    value = os.environ.get(name)
    if not value:
        raise RuntimeError("Thiếu biến môi trường " + name)
    return value


def parse_endpoint(reply):
    if len(reply) < 8 or reply[:2] != b"\x64\x80":
        raise ValueError("Không nhận được reply 0x8064")
    ip_size = struct.unpack_from("<H", reply, 4)[0]
    ip_start = 6
    ip_end = ip_start + ip_size
    if ip_end + 2 > len(reply):
        raise ValueError("0x8064 bị cắt giữa endpoint")
    host = reply[ip_start:ip_end].decode("ascii", "strict")
    port = struct.unpack_from("<H", reply, ip_end)[0]
    return host, port


def main():
    user = require_environment("V24_USER")
    password = require_environment("V24_PASS")
    host = os.environ.get("V24_LS_HOST", "127.0.0.1")
    port = int(os.environ.get("V24_LS_PORT", "1303"))

    with socket.create_connection((host, port), timeout=5.0) as connection:
        connection.sendall(launcher.build_client_login_frame(user, password))
        login_reply = launcher.recv_ls_idle(connection)
        if not launcher._modern_login_success(login_reply):
            raise RuntimeError(
                "0x8001 không phải modern success; bytes=%d head=%s"
                % (len(login_reply), login_reply[:12].hex(" "))
            )
        if not login_reply.endswith(b"\x0a\x00"):
            raise RuntimeError("0x8001 thiếu mode 10 ở cuối")
        print("LOGIN opcode=0x8001 bytes=%d mode=10" % len(login_reply))

        digest_frame = b"\x51\x80\x22\x00\x20\x00" + DEVICE_DIGEST
        connection.sendall(digest_frame)
        server_list = launcher.recv_ls_idle(connection)
        packet_count = server_list.count(b"\x17\x80")
        if packet_count < 1:
            raise RuntimeError(
                "LS không push 0x8017; bytes=%d head=%s"
                % (len(server_list), server_list[:16].hex(" "))
            )
        print("SERVERLIST opcode=0x8017 packets=%d bytes=%d" % (
            packet_count, len(server_list)))

        select_frame = bytes.fromhex(
            "0C 80 09 00 01 00 00 00 01 00 00 00 E8"
        )
        connection.sendall(select_frame)
        select_reply = launcher.recv_ls_idle(connection)
        endpoint_host, endpoint_port = parse_endpoint(select_reply)
        print("SELECT opcode=0x8064 bytes=%d endpoint=%s:%d" % (
            len(select_reply), endpoint_host, endpoint_port))

    expected_host = os.environ.get("V24_EXPECT_GS_HOST", "127.0.0.1")
    expected_port = int(os.environ.get("V24_EXPECT_GS_PORT", "1991"))
    if (endpoint_host, endpoint_port) != (expected_host, expected_port):
        raise RuntimeError(
            "Endpoint sai: nhận %s:%d, cần %s:%d"
            % (endpoint_host, endpoint_port, expected_host, expected_port)
        )
    print("LIVE_LS_PROBE=PASS")
    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except Exception as error:
        print("LIVE_LS_PROBE=FAIL " + str(error), file=sys.stderr)
        raise
