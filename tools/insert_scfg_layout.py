# -*- coding: utf-8 -*-
"""Chen ham 得到分区包新 (packet 0x8017 layout moi u16 — byte-for-byte capture goc)
vao Player.cs + doi case 0x8051 dung ham moi. Atomic, verify truoc khi ghi."""
import io

P = r"d:\V24 cu\Truyen_ky\V24_China\LS\loginServer\Player.cs"
s = io.open(P, encoding="utf-8").read()

# 1. sua dong bi din (neu con)
merged = "{\t\t\tServerClass serverClass = World.ServerList[分区id];"
fixed = "{\n\t\t\tServerClass serverClass = World.ServerList[分区id];"
if merged in s:
    s = s.replace(merged, fixed)
    print("da sua dong din")

# 2. chen ham moi TRUOC 得到分区包
NEW_FN = """		public byte[] 得到分区包新(int 分区id)
		{
			// Phương ngữ mới (client đời mới) — khớp BYTE-FOR-BYTE capture gốc 62B:
			// [17 80][len2=body][zone_idx u16][name_len u16][zone_name CP1258]
			// [01 00 00 00][01 00][chan_cnt u16][load u16]
			// per-chan: [idx u16][name_len u16][name CP1258][00 00] (+[03 00] trừ kênh cuối)
			ServerClass serverClass = World.ServerList[分区id];
			int num = serverClass.ServerCount;
			if (num > 20)
			{
				num = 20;
			}
			byte[] zname = Encoding.Default.GetBytes(serverClass.SERVER_NAME);
			byte[] body;
			using (MemoryStream ms = new MemoryStream())
			using (BinaryWriter w = new BinaryWriter(ms))
			{
				w.Write((ushort)(分区id + 1));
				w.Write((ushort)zname.Length);
				w.Write(zname);
				w.Write(1);            // 01 00 00 00 — trạng thái zone (on)
				w.Write((ushort)1);    // 01 00
				w.Write((ushort)num);  // chan_cnt
				w.Write((ushort)111);  // load (on = 111 như capture)
				for (int i = 0; i < num; i++)
				{
					byte[] cname = Encoding.Default.GetBytes(serverClass.ServerList[i].SERVER_NAME);
					w.Write((ushort)(i + 1));
					w.Write((ushort)cname.Length);
					w.Write(cname);
					w.Write((ushort)0);
					if (i < num - 1)
					{
						w.Write((ushort)3);
					}
				}
				w.Flush();
				body = ms.ToArray();
			}
			byte[] pk = new byte[6 + body.Length];
			pk[0] = 0x17;
			pk[1] = 0x80;
			Buffer.BlockCopy(BitConverter.GetBytes((ushort)body.Length), 0, pk, 2, 2);
			Buffer.BlockCopy(body, 0, pk, 6, body.Length);
			return pk;
		}

"""
anchor = "\t\tpublic byte[] 得到分区包(int 分区id)"
if "得到分区包新" in s:
    print("ham moi DA CO — bo qua chen")
elif anchor not in s:
    raise SystemExit("KHONG tim thay anchor 得到分区包!")
else:
    s = s.replace(anchor, NEW_FN + anchor, 1)
    print("da chen 得到分区包新")

# 3. doi case 0x8051 dung ham moi
old_call = "byte[] arrayPush = 得到分区包(k);"
new_call = "byte[] arrayPush = 得到分区包新(k);"
if old_call in s:
    s = s.replace(old_call, new_call, 1)
    print("case 0x8051 -> dung 得到分区包新")
elif new_call in s:
    print("case 0x8051 da dung ham moi tu truoc")
else:
    raise SystemExit("KHONG tim thay call 得到分区包(k) trong case 0x8051!")

# 4. using IO (MemoryStream/BinaryWriter)
if "using System.IO;" not in s:
    s = s.replace("using System;", "using System;\nusing System.IO;", 1)
    print("da them using System.IO")

io.open(P, "w", encoding="utf-8", newline="").write(s)
print("GHI OK")