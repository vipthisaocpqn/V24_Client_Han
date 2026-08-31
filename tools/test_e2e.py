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


def drain(conn):
    """Đọc-bỏ mọi byte còn đọng trong buffer (pad sau frame — LS thật bỏ qua chúng)."""
    try:
        conn.settimeout(0.15)
        while True:
            b = conn.recv(4096)
            if not b:
                break
    except OSError:
        pass
    try:
        conn.settimeout(5)
    except OSError:
        pass


def handle(conn):
    try:
        while True:
            head = conn.recv(2)
            if not head or len(head) < 2:
                break
            opcode32 = head[0] | (head[1] << 8)
            # Bo qua pad/frame rac (opcode that luon co byte cao = 0x80)
            if (opcode32 >> 8) != 0x80:
                print("  LS <- bo qua rac:", head.hex(" "))
                continue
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
                # rest = data[4:]: rest[0:2]=ulen2 LE, rest[2:2+ulen]=user,
                # rest[2+ulen:4+ulen]=plen2 LE, rest[4+ulen:4+ulen+plen]=pass
                ulen = struct.unpack("<H", rest[0:2])[0]
                user = rest[2:2 + ulen].decode("gb18030")
                off = 2 + ulen
                plen = struct.unpack("<H", rest[off:off + 2])[0]
                pwd = rest[off + 2:off + 2 + plen].decode("gb18030")
                print("  LS <- login user=%r pass=%r" % (user, pwd))
                assert user == "vipthisaocp" and pwd == "test123", "user/pass bi lech!"
                # MO PHONG CHINH XAC reply LS that (quan sat 31/8):
                # 01 80 15 00 00 00 33 00 06 00 <user> 00 06 00 30 30 (21 byte theo len,
                # nhung thuc te con tail username lan 2 — LS gui nguyen array25)
                u2 = user.encode("gb18030")
                ok = bytearray(hx("01800C0000003300") + bytes([len(u2)]) + u2)
                # array25 thuc: 01800C0000003300 + ulen1 + user + 3 pad + ulen1 + user
                ok = bytearray(hx("01800C0000003300") + bytes([len(u2)]) + u2 + b"\\x00\\x00\\x00" + bytes([len(u2)]) + u2)
                struct.pack_into("<H", ok, 2, 0x15)  # 21 — như LS thật (tính thiếu 5)
                conn.sendall(bytes(ok))
                # KHÔNG drain — LS thật xử lý frame đầu rồi chờ; pad sẽ bị bỏ qua
                # ở vòng recv kế (opcode 0x0000 không match case nào -> sim bỏ qua, như dưới)
            elif opcode32 == 0x800A:
                conn.sendall(hx("0B8128004C4F47494E5F5345525645525F3030000159424F6E6C696E652D2D31323535363334313137005546"))
            elif opcode32 == 0x8016:
                # 得到服务器列表: 17 80 [len2 = thân] [count2] <entries...>
                entry = hx("0300") + "Kenh 1".encode("gb18030") + hx("0000000000000000")
                body = struct.pack("<H", 1) + entry
                conn.sendall(hx("1780") + struct.pack("<H", len(body)) + body)
            elif opcode32 == 0x800C:
                # 选定服务器列表 — LS trả 0x8064 (layout hex thật):
                # [64 80][len2][ip_len2 LE][ip][port2 LE][chan_len2][tên kênh]x2
                ip = b"127.0.0.1"
                port = struct.pack("<H", 1991)
                name = "Kenh 1".encode("gb18030")
                cl = struct.pack("<H", len(name))
                payload = struct.pack("<H", len(ip)) + ip + port + cl + name + cl + name
                conn.sendall(hx("6480") + struct.pack("<H", len(payload)) + payload)
                # 得到服务器列表: 17 80 [len2 = thân] [count2] <entries...>
                entry = hx("0300") + "Kenh 1".encode("gb18030") + hx("0000000000000000")
                body = struct.pack("<H", 1) + entry
                conn.sendall(hx("1780") + struct.pack("<H", len(body)) + body)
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
    # 0x800C chọn server 1 kênh 1
    c.select_server(0, 0)
    rep4 = c.recv_packet()
    print("select reply:", rep4[:48].hex(" "))
    ep = c.parse_gs_endpoint(rep4)
    assert ep == ("127.0.0.1", 1991), "gs endpoint FAIL: %r" % (ep,)
    print("GS endpoint:", ep)
    c.close()
    print("\n=== ALL_LS_FLOW_OK ===")
    print("opcodes lan luot:", got_opcodes)


if __name__ == "__main__":
    main()
