# -*- coding: utf-8 -*-
"""
test_ls_sim.py — LS giả theo đúng Player.cs của LS src V24 (chỉ dùng để test launcher).

Chạy:  python tools/test_ls_sim.py
Rồi chạy launcher, nhập user/pass bất kỳ + 127.0.0.1:8688 -> Đăng nhập.
Kỳ vọng: login OK (0x800C), version trả LOGIN_SERVER_00..., serverlist trả packet 0x8017.
"""
import socket
import struct
import threading


def hx(s):
    return bytes.fromhex(s.replace(" ", ""))


def set_msg(msg):
    """Y hệt Player.SetMsg: 01 80 [len2] 17 00 03 00 <msg>"""
    b = msg.encode("gb18030")
    out = bytearray(hx("0180040017000300"))
    out += b
    struct.pack_into("<H", out, 2, len(out))
    struct.pack_into("<H", out, 6, len(b))
    return bytes(out)


def handle(conn, addr):
    print("client:", addr)
    try:
        while True:
            head = conn.recv(2)
            if not head or len(head) < 2:
                break
            # Player.cs: BlockCopy 2 byte dau vao mang 4 byte zero-padded -> ToInt32
            opcode32 = head[0] | (head[1] << 8)
            print("  <- opcode:", hex(opcode32))
            if opcode32 == 0x8000:
                # 得到ID: đọc len2 + phần còn lại (frame: [00 80][len2][data])
                ln = struct.unpack("<H", conn.recv(2))[0]
                rest = b""
                while len(rest) < ln - 4:
                    rest += conn.recv(ln - 4 - len(rest))
                print("LOGIN packet, len", ln, rest[:40].hex(" "))
                ok = bytearray(hx("01800C000000330001016061646D696E2000"))
                struct.pack_into("<H", ok, 2, len(ok))
                conn.sendall(bytes(ok))
            elif opcode32 == 0x800E:
                # 版本验证 — trả cố định như Player.cs
                conn.sendall(hx("0B8128004C4F47494E5F5345525645525F3030000159424F6E6C696E652D2D31323535363334313137005546"))
            elif opcode32 == 0x8016:
                # 得到服务器列表 — trả 1 server mẫu
                body = bytearray()
                body += hx("1700")  # vớ vẩn: format thật từ 得到分区包 — rút gọn
                conn.sendall(hx("178000") + struct.pack("<H", 6 + 8) + b"\x01\x00" + hx("00000000") + body)
            else:
                print("opcode khac:", hex(opcode32))
                try:
                    conn.sendall(set_msg("Opcode chua ho tro trong LS sim"))
                except OSError:
                    pass
    except Exception as e:
        print("err:", e)
    finally:
        conn.close()


def main():
    srv = socket.socket()
    srv.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
    srv.bind(("127.0.0.1", 8688))
    srv.listen(5)
    print("LS sim đang nghe 127.0.0.1:8688 — chờ launcher...")
    while True:
        c, a = srv.accept()
        threading.Thread(target=handle, args=(c, a), daemon=True).start()


if __name__ == "__main__":
    main()
