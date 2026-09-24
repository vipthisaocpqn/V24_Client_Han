# -*- coding: utf-8 -*-
"""Unit/integration tests cho dialect bridge của ygame_launcher.py."""
import json
import os
import socket
import struct
import tempfile
import threading
import time
import unittest

import ygame_launcher as y


USER = "vipthisaocp"
PASSWORD = "h3wM56B60QML"


def old_login_ok(user):
    raw = user.encode("gb18030")
    packet = bytearray(b"\x01\x80\x00\x00\x00\x00\x33\x00")
    packet += struct.pack("<H", len(raw)) + raw
    packet += b"\x00"
    packet += struct.pack("<H", len(raw)) + raw + b"\x00"
    struct.pack_into("<H", packet, 2, len(packet) - 5)
    return bytes(packet)


class FakeOldLs:
    def __init__(self):
        self.server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        self.server.bind(("127.0.0.1", 0))
        self.server.listen(1)
        self.port = self.server.getsockname()[1]
        self.seen = []
        self.error = None
        self.thread = threading.Thread(target=self.run, daemon=True)

    def start(self):
        self.thread.start()

    def run(self):
        try:
            conn, _ = self.server.accept()
            with conn:
                while True:
                    try:
                        frame = y.recv_client_frame(conn)
                    except ConnectionError:
                        break
                    opcode = struct.unpack_from("<H", frame)[0]
                    self.seen.append(opcode)
                    if opcode == 0x8000:
                        user, password = y.parse_client_login_frame(frame)
                        if (user, password) != (USER, PASSWORD):
                            raise AssertionError("credential lệch")
                        conn.sendall(old_login_ok(user))
                    elif opcode == 0x8016:
                        conn.sendall(b"\x17\x80\x02\x00\x01\x00")
                    elif opcode == 0x800C:
                        ip = b"127.0.0.1"
                        payload = struct.pack("<H", len(ip)) + ip + struct.pack("<H", 1991)
                        conn.sendall(b"\x64\x80" + struct.pack("<H", len(payload)) + payload)
                    else:
                        raise AssertionError("opcode ngoài dự kiến 0x%04X" % opcode)
        except Exception as exc:  # lưu để test thread không nuốt lỗi
            self.error = exc
        finally:
            self.server.close()


class FakeModernLs:
    def __init__(self):
        self.server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.server.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        self.server.bind(("127.0.0.1", 0))
        self.server.listen(1)
        self.port = self.server.getsockname()[1]
        self.seen = []
        self.error = None
        self.thread = threading.Thread(target=self.run, daemon=True)

    def start(self):
        self.thread.start()

    def run(self):
        try:
            conn, _ = self.server.accept()
            with conn:
                login = y.recv_client_frame(conn)
                self.seen.append(struct.unpack_from("<H", login)[0])
                user, password = y.parse_client_login_frame(login)
                conn.sendall(y.build_modern_login_reply(
                    user, password, session="KRN60B20260831135326"))

                digest = y.recv_client_frame(conn)
                self.seen.append(struct.unpack_from("<H", digest)[0])
                conn.sendall(b"\x17\x80\x02\x00\x01\x00")
                conn.sendall(b"\x17\x80\x02\x00\x01\x00")

                selected = y.recv_client_frame(conn)
                self.seen.append(struct.unpack_from("<H", selected)[0])
                ip = b"127.0.0.1"
                payload = struct.pack("<H", len(ip)) + ip + struct.pack("<H", 1991)
                conn.sendall(b"\x64\x80" + struct.pack("<H", len(payload)) + payload)
        except Exception as exc:
            self.error = exc
        finally:
            self.server.close()


class LauncherProtocolTests(unittest.TestCase):
    def test_client_login_frame_matches_capture(self):
        frame = y.build_client_login_frame(
            USER, PASSWORD, machine_id=0x2B94CDF9, token3="0")
        expected = bytes.fromhex(
            "00 80 30 00 0b 00 76 69 70 74 68 69 73 61 6f 63 70 "
            "0c 00 68 33 77 4d 35 36 42 36 30 51 4d 4c "
            "04 00 f9 cd 94 2b 01 00 30 " + "00 " * 12)
        self.assertEqual(frame, expected)
        self.assertEqual(y.parse_client_login_frame(frame), (USER, PASSWORD))

    def test_modern_login_reply_has_mode_10(self):
        reply = y.build_modern_login_reply(
            USER, PASSWORD, session="KRN60B20260831135326")
        self.assertEqual(len(reply), 61)
        self.assertEqual(reply[:10], bytes.fromhex("01 80 20 00 00 00 00 00 e8 03"))
        self.assertEqual(reply[-2:], b"\x0a\x00")
        self.assertIn(b"KRN60B20260831135326", reply)

    def test_old_ls_bridge_full_login_sequence(self):
        fake = FakeOldLs()
        fake.start()
        ready = threading.Event()
        stop = threading.Event()
        state = {}
        logs = []
        proxy = threading.Thread(
            target=y.run_compat_proxy,
            args=(0, "127.0.0.1", fake.port, logs.append),
            kwargs={"ready_event": ready, "stop_event": stop, "state": state},
            daemon=True)
        proxy.start()
        self.assertTrue(ready.wait(2))
        self.assertNotIn("error", state)

        client = socket.create_connection(("127.0.0.1", state["port"]), timeout=2)
        try:
            login = y.build_client_login_frame(USER, PASSWORD)
            client.sendall(login)
            expected_login = y.build_modern_login_reply(
                USER, PASSWORD, session="KRN60B20260831135326")
            modern = y.recv_exact(client, len(expected_login))
            self.assertEqual(modern[:10], expected_login[:10])
            self.assertEqual(modern[-2:], b"\x0a\x00")

            digest = bytes(range(32))
            client.sendall(b"\x51\x80\x22\x00\x20\x00" + digest)
            self.assertEqual(y.recv_exact(client, 6), b"\x52\x80\x02\x00\x01\x00")

            client.sendall(b"\x16\x80\x00\x00")
            self.assertEqual(y.recv_exact(client, 6), b"\x17\x80\x02\x00\x01\x00")

            select_payload = struct.pack("<II", 1, 1) + b"\xE8"
            client.sendall(b"\x0c\x80\x09\x00" + select_payload)
            endpoint = y.recv_exact(client, 17)
            self.assertEqual(endpoint[:2], b"\x64\x80")
            self.assertIn(b"127.0.0.1", endpoint)
        finally:
            client.close()
            stop.set()
        time.sleep(0.1)
        self.assertIsNone(fake.error)
        self.assertEqual(fake.seen, [0x8000, 0x8016, 0x800C])
        self.assertTrue(any("SQL xác thực OK" in line for line in logs))

    def test_native_proxy_is_byte_for_byte_and_keeps_original_flow(self):
        fake = FakeModernLs()
        fake.start()
        ready = threading.Event()
        stop = threading.Event()
        state = {}
        logs = []
        proxy = threading.Thread(
            target=y.run_transparent_proxy,
            args=(0, "127.0.0.1", fake.port, logs.append),
            kwargs={"ready_event": ready, "stop_event": stop, "state": state},
            daemon=True)
        proxy.start()
        self.assertTrue(ready.wait(2))
        self.assertNotIn("error", state)

        client = socket.create_connection(("127.0.0.1", state["port"]), timeout=2)
        try:
            login = y.build_client_login_frame(USER, PASSWORD)
            client.sendall(login)
            modern = y.recv_exact(client, 61)
            self.assertEqual(modern, y.build_modern_login_reply(
                USER, PASSWORD, session="KRN60B20260831135326"))

            digest = bytes(range(32))
            client.sendall(b"\x51\x80\x22\x00\x20\x00" + digest)
            self.assertEqual(
                y.recv_exact(client, 12),
                b"\x17\x80\x02\x00\x01\x00" * 2)

            select_payload = struct.pack("<II", 1, 1) + b"\xE8"
            client.sendall(b"\x0c\x80\x09\x00" + select_payload)
            endpoint = y.recv_exact(client, 17)
            self.assertEqual(endpoint[:2], b"\x64\x80")
            self.assertIn(b"127.0.0.1", endpoint)
        finally:
            client.close()
            stop.set()
        time.sleep(0.1)
        self.assertIsNone(fake.error)
        self.assertEqual(fake.seen, [0x8000, 0x8051, 0x800C])
        password_hex = PASSWORD.encode("gb18030").hex(" ")
        self.assertTrue(any(password_hex in line for line in logs))

    def test_capture_session_writes_full_raw_event(self):
        with tempfile.TemporaryDirectory() as temp_dir:
            log_file = os.path.join(temp_dir, "launcher.log")
            capture = y.CaptureSession(log_file)
            raw = b"\xaa\x55\x08\x00\x01\x00\x00\x00\x01\x00\x55\xaa"
            capture.record("GS", "C-GS", raw)

            with open(capture.events_path, encoding="utf-8") as stream:
                events = [json.loads(line) for line in stream]
            packet_event = events[-1]
            self.assertEqual(packet_event["channel"], "GS")
            self.assertEqual(packet_event["opcode_guess"], "0x0001")
            self.assertEqual(packet_event["bytes"], len(raw))
            with open(os.path.join(capture.root, packet_event["raw_file"]), "rb") as stream:
                self.assertEqual(stream.read(), raw)


if __name__ == "__main__":
    unittest.main(verbosity=2)
