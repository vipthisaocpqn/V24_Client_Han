# -*- coding: utf-8 -*-
"""test_e2e.py — LS sim + launcher flow trong 1 process (output chắc chắn)."""
import socket
import struct
import sys
import threading
import time

sys.path.insert(0, "tools")
from ygame_launcher import LsClient


def hx(s):
    return bytes.fromhex(s.replace(" ", ""))


def set_msg(msg):
    b = msg.encode("gb18030")
    out = bytearray(hx("0180040017000300")) + b
    struct.pack_into("<H", out, 2, len(out))
    struct.pack_into("<H", out, 6, len(b))
    return bytes(out)


got_opcodes = []


def handle(conn):
    try:
        while True:
            head = conn.recv(2)
            if not head or len(head) < 2:
                break
            opcode32 = head[0] | (head[1] << 8)
            got_opcodes.append(hex(opcode32))
            print("  LS <- opcode:", hex(opcode32))
            if opcode32 == 0x8000:
                ln = struct.unpack("<H", conn.recv(2))[0]
                rest = b""
                while len(rest) < ln - 4:
                    chunk = conn.recv(ln - 4 - len(rest))
                    if not chunk:
                        break
                    rest += chunk
                print("  LS <- login data:", rest[:44].hex(" "))
                ok = bytearray(hx("01800C000000330001016061646D696E2000"))
                struct.pack_into("<H", ok, 2, len(ok))
                conn.sendall(bytes(ok))
            elif opcode32 == 0x800E:
                conn.sendall(hx("0B8128004C4F47494E5F5345525645525F3030000159424F6E6C696E652D2D31323535363334313137005546"))
            elif opcode32 == 0x8016:
                conn.sendall(hx("1780") + struct.pack("<H", 14) + b"\x01\x00" + hx("0000000000000000"))
            else:
                conn.sendall(set_msg("Opcode chua ho tro: %s" % hex(opcode32)))
    except OSError as e:
        print("  LS sim conn err:", e)
    finally:
        try:
            conn.close()
        except OSError:
            pass


def main():
    srv = socket.socket()
    srv.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    srv.bind(("127.0.0.1", 8688))
    srv.listen(5)
    threading.Thread(target=lambda: ([handle(c) for c in iter(lambda: srv.accept()[0], None)]), daemon=True).start()
    time.sleep(0.3)

    msgs = []
    c = LsClient("127.0.0.1", 8688, lambda m: msgs.append(m))
    c.connect()
    c.send_login("vipthisaocp", "test123")
    rep = c.recv_packet()
    print("login reply:", rep.hex(" "))
    assert rep[:2] == b"\x01\x80" and len(rep) > 6 and rep[6] == 0x33, "login FAIL"
    c.request_version()
    rep2 = c.recv_packet()
    print("version reply:", rep2[:60].hex(" "))
    assert b"LOGIN_SERVER_00" in rep2, "version FAIL"
    c.request_serverlist()
    rep3 = c.recv_packet()
    print("serverlist len:", len(rep3), "head:", rep3[:16].hex(" "))
    assert rep3[:2] == b"\x17\x80", "serverlist FAIL"
    c.close()
    print("\n=== ALL_LS_FLOW_OK ===")
    print("opcodes lan luot:", got_opcodes)


if __name__ == "__main__":
    main()
