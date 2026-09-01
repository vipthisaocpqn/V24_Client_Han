# -*- coding: utf-8 -*-
"""Vá GIỚI HẠN KÊNH trong 得到分区包新 (hàm mới): 20 → 14
Client 0xB45F30: mảng cố định mỗi phân khu 0x134 = 0x1c + 14×0x14
→ chan_cnt > 14 = ghi tràn = 0xC0000374. Chỉ sửa trong hàm 得到分区包新."""
import io

P = r"d:\V24 cu\Truyen_ky\V24_China\LS\loginServer\Player.cs"
s = io.open(P, encoding="utf-8").read()

start = s.find("public byte[] 得到分区包新(int 分区id)")
assert start > 0, "khong tim thay ham 得到分区包新"
end = s.find("public byte[] 得到分区包(int 分区id)", start)
assert end > start, "khong tim thay ham cu de gioi han vung tim"
seg = s[start:end]

old = """			int num = serverClass.ServerCount;
			if (num > 20)
			{
				num = 20;
			}"""
new = """			int num = serverClass.ServerCount;
			// GIỚI HẠN CHẾT CỦA CLIENT (disasm 0xB45F30): mảng cố định mỗi phân khu
			// = 0x134 bytes (0xB465D6 add edi,0x134) = 0x1c header + 14 ô kênh × 0x14
			// → chan_cnt > 14 làm client ghi tràn mảng → 0xC0000374 heap corruption
			// (server gốc chỉ bao giờ gửi ≤2 kênh/packet nên không chạm giới hạn này)
			if (num > 14)
			{
				num = 14;
			}"""
assert old in seg, "khong thay khoi num>20 trong ham moi!"
seg2 = seg.replace(old, new, 1)
s = s[:start] + seg2 + s[end:]
io.open(P, "w", encoding="utf-8", newline="").write(s)
print("OK — ham 得到分区包新: chan_cnt gioi han 14")