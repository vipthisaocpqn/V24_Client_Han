using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using loginServer.DbClss;
using loginServer.HelperTools;

namespace loginServer
{
	public class Player
	{
		public string uidd;

		public int loginprocess;

		public int 在线人数;

		public NetState Client;

		public Player(NetState client)
		{
			uidd = "";
			Client = client;
		}

		public void ManagePacket(byte[] data, int length)
		{
			try
			{
				byte[] array = new byte[4];
				Buffer.BlockCopy(data, 0, array, 0, 2);
				switch (BitConverter.ToInt32(array, 0))
				{
				case 32768:
					得到ID(data, length);
					return;
				case 32778:
					版本验证(data, length);
					return;
				case 32780:
					选定服务器列表(data, length);
					return;
				case 32790:
					得到服务器列表(data, length);
					return;
				case 0x8050:
					// Alias từ server chính chủ (IL: 32848 → GetID) — dùng cho client build mới
					得到ID(data, length);
					return;
				case 0x8051:
					// Server chính chủ (IL 32849) → GetServerList — client build mới hỏi list qua 0x8051
					if (World.新协议 == 1)
					{
						if (loginprocess >= 1 && Client != null)
						{
							int serverCount2 = World.ServerCount;
							for (int k = 0; k < serverCount2; k++)
							{
								// 得到分区包新 trả về PACKET HOÀN CHỈNH (17 80 + len2 + body)
								// — KHÔNG bọc thêm header nào nữa (double-wrap làm client không đọc được)
								byte[] packetPush = 得到分区包新(k);
								Client.Send(packetPush, packetPush.Length);
							}
							loginprocess = 2;
							Form1.WriteLine(2, "0x8051 digest — đã push " + serverCount2 + " serverlist (phương thức mới)");
						}
						return;
					}
					break;
				}
				if (Client != null)
				{
					Client.Dispose();
					Client = null;
				}
			}
			catch (Exception ex)
			{
				int opcode = (data != null && data.Length >= 2)
					? BitConverter.ToUInt16(data, 0)
					: -1;
				string diagnostic = DateTime.Now.ToString("O")
					+ " opcode=0x" + opcode.ToString("X4")
					+ " length=" + length
					+ " loginprocess=" + loginprocess
					+ Environment.NewLine + ex + Environment.NewLine;
				try
				{
					Form1.WriteLine(1, "[Player.ManagePacket] " + diagnostic);
					File.AppendAllText(
						Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "manage_packet_error.log"),
						diagnostic,
						Encoding.UTF8);
				}
				catch
				{
				}
				byte[] array2 = SetMsg("系统错误,请重新登陆");
				if (Client != null)
				{
					Client.Send(array2, array2.Length);
					Client.Dispose();
					Client = null;
				}
			}
		}

		public byte[] SetMsg(string msg)
		{
			byte[] array = Converter.hexStringToByte("0180040017000300");
			// ROUND-15d: client doc thong bao theo GBK — Encoding.Default tren may VN (1258) lam chu Trung thanh mojibake ("lằng ngoàng"). Fix: encode GBK cu the.
			byte[] bytes = Encoding.GetEncoding(936).GetBytes(msg);
			byte[] array2 = new byte[array.Length + bytes.Length + 1];
			Buffer.BlockCopy(array, 0, array2, 0, array.Length);
			Buffer.BlockCopy(bytes, 0, array2, 8, bytes.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(bytes.Length + 1), 0, array2, 2, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(bytes.Length), 0, array2, 6, 2);
			return array2;
		}

		public void 得到ID(byte[] data, int length)
		{
			bool flag = false;
			byte[] array = Converter.hexStringToByte("018004000A000300");
			Converter.hexStringToByte("018004000B000300");
			Converter.hexStringToByte("0180040009000300");
			try
			{
				string text = RxjhClass.GetUserIpadds(Client.ToString()).Replace("  ", "").Trim();
				if (World.封地区 != "")
				{
					bool flag2 = false;
					string[] array2 = World.封地区.Split(',');
					for (int i = 0; i < array2.Length; i++)
					{
						if (text.IndexOf(array2[i]) == -1)
						{
							continue;
						}
						if (World.解地区 != "")
						{
							string 解地区 = World.解地区;
							char[] separator = new char[1] { ',' };
							string[] array3 = 解地区.Split(separator);
							string[] array4 = array3;
							string[] array5 = array4;
							foreach (string value in array5)
							{
								if (text.IndexOf(value) != -1)
								{
									flag2 = true;
								}
							}
						}
						if (!flag2)
						{
							byte[] array6 = SetMsg("该地区已经被禁止登陆,请联系客服处理");
							Form1.WriteLine(1, text + "用户登陆[" + Client.ToString() + "]被封" + array2[i]);
							Client.Send(array6, array6.Length);
							return;
						}
					}
				}
				if (World.封IP段 != "")
				{
					string[] array7 = World.封IP段.Split(',');
					for (int k = 0; k < array7.Length; k++)
					{
						if (Client.ToString().Remove(6) == array7[k].Remove(6))
						{
							byte[] array8 = SetMsg("你的IP段已被管理员停封");
							Form1.WriteLine(1, text + "用户登陆[" + Client.ToString() + "]IP段被封" + array7[k].Remove(6) + "开头");
							Client.Send(array8, array8.Length);
							return;
						}
					}
				}
				if (RxjhClass.GetUserIP(Client.ToString()) == -1)
				{
					byte[] array9 = SetMsg("你的IP已被管理员停封");
					Form1.WriteLine(2, "用户登陆[" + Client.ToString() + "]被封");
					Client.Send(array9, array9.Length);
					return;
				}
				string text2;
				try
				{
					byte[] array10 = new byte[data[4]];
					Buffer.BlockCopy(data, 6, array10, 0, array10.Length);
					text2 = Encoding.Default.GetString(array10).Trim();
				}
				catch (Exception ex)
				{
					byte[] array11 = SetMsg("系统错误,请联系客服人员1");
					Form1.WriteLine(1, "getid_得到ID  系统错误" + ex.Message);
					Client.Send(array11, array11.Length);
					return;
				}
				string text3;
				try
				{
					byte[] array12 = new byte[data[6 + data[4]]];
					Buffer.BlockCopy(data, 8 + data[4], array12, 0, array12.Length);
					text3 = Encoding.Default.GetString(array12).Trim();
				}
				catch (Exception ex2)
				{
					byte[] array13 = SetMsg("系统错误,请联系客服人员2");
					Form1.WriteLine(1, "getid_得到pwd  系统错误" + ex2.Message);
					Client.Send(array13, array13.Length);
					return;
				}
				if (RxjhClass.DAXIE(text2) == -1)
				{
					byte[] array14 = SetMsg("检查到你用复制注入软件\r\n请重新登录游戏");
					Client.Send(array14, array14.Length);
					return;
				}
				if (RxjhClass.ReplaceComma(text2) == -1)
				{
					byte[] array15 = SetMsg("检查到你输入了非法字符,请重新填写");
					Client.Send(array15, array15.Length);
					return;
				}
				if (World.KillList.TryGetValue(text2, out var value2) && value2.conn >= 3)
				{
					Form1.WriteLine(2, "用户登陆[" + text2 + "]-密码错误多次");
					byte[] array16 = SetMsg("帐号密码错误多次，请5分钟以后再试。");
					Client.Send(array16, array16.Length);
					return;
				}
				if (World.KillList.TryGetValue(Client.ToString(), out value2) && value2.conn >= 3)
				{
					Form1.WriteLine(2, "用户登陆IP[" + Client.ToString() + "]-多次输入不存在的帐号");
					byte[] array17 = SetMsg("帐号不存在多次，请5分钟以后再试。");
					Client.Send(array17, array17.Length);
					return;
				}
				int num = -2;
				try
				{
					num = RxjhClass.GetUserId(text2, text3, Client.ToString());
				}
				catch (Exception ex3)
				{
					Form1.WriteLine(1, Converter.ToString(data));
					Form1.WriteLine(1, ex3.Message);
				}
				// Explicitly scoped local test escape hatch.  This does not remove the
				// account/password check: GetUserId has already validated those.  It only
				// converts a timed/status lock into the normal success path for the one
				// configured test account over loopback.  Production is off by default.
				if ((num > 0 || num == -3) && World.LocalTestBypassAccountStatus &&
					World.LocalTestAccountId.Length > 0 &&
					string.Equals(text2, World.LocalTestAccountId, StringComparison.OrdinalIgnoreCase) &&
					IsLoopbackClient(Client))
				{
					Form1.WriteLine(2, "LOCAL_TEST_ACCOUNT_STATUS_BYPASS_APPLIED|account=" + text2 +
						"|status=" + num + "|ip=" + Client + "|passwordCheck=1|loopbackOnly=1");
					num = -99;
				}
				switch (num)
				{
				case -3:
				{
					byte[] array23 = SetMsg("帐号已锁定登陆IP地址\r\n请到网站[帐号管理]处解锁\r\n" + World.注册网站地址);
					Form1.WriteLine(2, "用户登陆[" + text2 + "]账号已受保护");
					Client.Send(array23, array23.Length);
					return;
				}
				case -2:
				{
					byte[] array18 = SetMsg("系统错误,请联系客服人员3");
					Client.Send(array18, array18.Length);
					return;
				}
				case -1:
				{
					if (World.KillList.TryGetValue(Client.ToString(), out var value3))
					{
						if (value3.conn < 3)
						{
							value3.conn++;
							byte[] array19 = SetMsg("账号不存在。");
							Form1.WriteLine(2, "用户登陆IP[" + Client.ToString() + "]账号不存在-2");
							Client.Send(array19, array19.Length);
						}
						else
						{
							value3.time = DateTime.Now.AddMinutes(5.0);
							Form1.WriteLine(2, "用户登陆IP[" + Client.ToString() + "]账号不存在-3");
							byte[] array20 = SetMsg("你输入的帐号不存在多次，请5分钟以后再试。");
							Client.Send(array20, array20.Length);
						}
					}
					else
					{
						World.KillList.Add(Client.ToString(), new KillClass
						{
							UserId = Client.ToString(),
							conn = 1
						});
						byte[] array21 = SetMsg("账号不存在。");
						Form1.WriteLine(2, "用户登陆IP[" + Client.ToString() + "]账号不存在-1");
						Client.Send(array21, array21.Length);
					}
					return;
				}
				case 0:
				{
					if (World.KillList.TryGetValue(text2, out var value4))
					{
						if (value4.conn < 3)
						{
							value4.conn++;
							Form1.WriteLine(2, "用户登陆[" + text2 + "]-[" + text3 + "]密码错误");
							Client.Send(array, array.Length);
						}
						else
						{
							value4.time = DateTime.Now.AddMinutes(5.0);
							Form1.WriteLine(2, "用户登陆[" + text2 + "]-[" + text3 + "]密码错误");
							byte[] array22 = SetMsg("你输入的帐号密码错误多次，请5分钟以后再试。");
							Client.Send(array22, array22.Length);
						}
					}
					else
					{
						World.KillList.Add(text2, new KillClass
						{
							UserId = text2,
							conn = 1
						});
						Form1.WriteLine(2, "用户登陆[" + text2 + "]-[" + text3 + "]密码错误");
						Client.Send(array, array.Length);
					}
					return;
				}
				}
				if (num > 0)
				{
					byte[] array24 = SetMsg("帐号已被停封\r\n距离解封还有" + num / 24 + "天" + (double)(num % 24) + "小时!");
					Form1.WriteLine(2, "用户登陆[" + text2 + "]账号已被停封");
					Client.Send(array24, array24.Length);
					return;
				}
				if (num != -99)
				{
					return;
				}
				if (World.KillList.ContainsKey(text2))
				{
					World.KillList.Remove(text2);
				}
				if (World.KillList.ContainsKey(Client.ToString()))
				{
					World.KillList.Remove(Client.ToString());
				}
				byte[] array25 = new byte[11 + text2.Length + text2.Length + 3];
				byte[] array26 = Converter.hexStringToByte("01800C0000003300");
				try
				{
					Buffer.BlockCopy(array26, 0, array25, 0, array26.Length);
				}
				catch (Exception ex4)
				{
					byte[] array27 = SetMsg("系统错误,请联系客服人员4");
					Form1.WriteLine(1, "getid_bySend  1错误" + array25.Length + "  " + array26.Length + ex4.Message);
					Client.Send(array27, array27.Length);
					return;
				}
				byte[] array28 = new byte[0];
				byte[] bytes;
				try
				{
					Buffer.BlockCopy(BitConverter.GetBytes(text2.Length), 0, array25, 8, 1);
					Buffer.BlockCopy(BitConverter.GetBytes(text2.Length), 0, array25, 8 + text2.Length + 3, 1);
					Buffer.BlockCopy(BitConverter.GetBytes(7 + text2.Length + text2.Length + 2), 0, array25, 2, 1);
					bytes = Encoding.Default.GetBytes(text2);
				}
				catch (Exception ex5)
				{
					byte[] array29 = SetMsg("系统错误,请联系客服人员5");
					Form1.WriteLine(1, "getid_bySend  2错误" + array25.Length + "  " + array28.Length + ex5.Message);
					Client.Send(array29, array29.Length);
					return;
				}
				try
				{
					Buffer.BlockCopy(bytes, 0, array25, 10, bytes.Length);
					Buffer.BlockCopy(bytes, 0, array25, 10 + text2.Length + 3, bytes.Length);
				}
				catch (Exception ex6)
				{
					byte[] array30 = SetMsg("系统错误,请联系客服人员6");
					Form1.WriteLine(1, "getid_bySend  错误" + array25.Length + "  " + bytes.Length + ex6.Message);
					Client.Send(array30, array30.Length);
					return;
				}
				try
				{
					string[] array31 = World.分区号.Split(';');
					if (array31.Length > 1)
					{
						for (int l = 0; l < array31.Length; l++)
						{
							if (RxjhClass.得到分区ID(text2) == array31[l])
							{
								flag = true;
								break;
							}
						}
					}
				}
				catch
				{
					byte[] array32 = SetMsg("系统错误,未设置正确的登陆分区,请联系管理员7");
					Client.Send(array32, array32.Length);
					return;
				}
				if (!flag)
				{
					byte[] array33 = SetMsg("帐号未激活或进错分区,请联系管理员8");
					Client.Send(array33, array33.Length);
					return;
				}
				if (!World.登录玩家(text2))
				{
					byte[] array34 = SetMsg("系统错误,请联系客服人员,请重新登陆9");
					Client.Send(array34, array34.Length);
					return;
				}
				if (World.新协议 == 1)
				{
					// Phương ngữ mới (client đời mới): reply 0x8001 khớp capture gốc.
					// Session = "KRN60B" + yyyyMMddHHmmss (20 byte), sau session BẮT BUỘC
					// có u16 mode=10. Handler YGOnline.exe @RVA 0x744A90 dùng mode này để
					// chuyển state và dựng packet 0x8051; thiếu 0A 00 thì login dừng im lặng.
					try
					{
						string session = "KRN60B" + DateTime.Now.ToString("yyyyMMddHHmmss");
						byte[] uB = Encoding.GetEncoding(936).GetBytes(text2);
						byte[] pB = Encoding.GetEncoding(936).GetBytes(text3);
						byte[] sB = Encoding.GetEncoding(936).GetBytes(session);
						byte[] pk = new byte[4 + 4 + 2 + 2 + uB.Length + 2 + pB.Length + 2 + sB.Length + 2];
						pk[0] = 1;
						pk[1] = 128;
						Buffer.BlockCopy(BitConverter.GetBytes(32), 0, pk, 2, 2);
						// [4..7] = 00000000, [8..9] = e8 03 (1000)
						pk[8] = 0xe8;
						pk[9] = 0x03;
						Buffer.BlockCopy(BitConverter.GetBytes((ushort)uB.Length), 0, pk, 10, 2);
						Buffer.BlockCopy(uB, 0, pk, 12, uB.Length);
						Buffer.BlockCopy(BitConverter.GetBytes((ushort)pB.Length), 0, pk, 12 + uB.Length, 2);
						Buffer.BlockCopy(pB, 0, pk, 14 + uB.Length, pB.Length);
						Buffer.BlockCopy(BitConverter.GetBytes((ushort)sB.Length), 0, pk, 14 + uB.Length + pB.Length, 2);
						Buffer.BlockCopy(sB, 0, pk, 16 + uB.Length + pB.Length, sB.Length);
						Buffer.BlockCopy(BitConverter.GetBytes((ushort)10), 0, pk, 16 + uB.Length + pB.Length + sB.Length, 2);
						Client.Send(pk, pk.Length);
					}
					catch (Exception exNew)
					{
						Form1.WriteLine(1, "reply 0x8001 mới lỗi: " + exNew.Message);
						Client.Send(array25, array25.Length);
					}
				}
				else
				{
					Client.Send(array25, array25.Length);
				}
				uidd = text2;
				World.踢出非本线ID(text2);
				RxjhClass.更新登陆IP(text2, Client.ToString());
				if (World.Players.TryGetValue(text2, out var value5))
				{
					value5.UserIp = Client.ToString();
				}
				loginprocess = 1;
				Form1.WriteLine(2, "用户登陆[" + text2 + "]-[" + text3 + "]登陆成功  " + text + "  " + Client.ToString());
			}
			catch (Exception ex7)
			{
				byte[] array35 = SetMsg("系统错误,请联系客服人员10");
				Form1.WriteLine(1, "getid系统错误" + ex7.Message);
				Client.Send(array35, array35.Length);
			}
		}

		private static bool IsLoopbackClient(NetState client)
		{
			if (client == null)
			{
				return false;
			}
			string endpoint = client.ToString();
			if (endpoint == null)
			{
				return false;
			}
			string host = endpoint.Trim();
			int colon = host.IndexOf(':');
			if (colon > 0)
			{
				host = host.Substring(0, colon);
			}
			return string.Equals(host, "127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(host, "::1", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase);
		}

		public void 版本验证(byte[] data, int length)
		{
			byte[] array = Converter.hexStringToByte("0B8128004C4F47494E5F5345525645525F3030000159424F6E6C696E652D2D31323535363334313137005546");
			Client.Send(array, array.Length);
		}

		public void 选定服务器列表(byte[] data, int length)
		{
			try
			{
				if (RxjhClass.DAXIE(uidd) == -1)
				{
					if (World.KillList.TryGetValue(uidd, out var value))
					{
						if (value.move < 3)
						{
							value.move++;
							byte[] array = SetMsg("检查到你使用非法复制软件\r\n连续3次使用非法注入封永久\r\n请重新登录游戏(2)");
							Client.Send(array, array.Length);
						}
						else
						{
							DBA.ExeSqlCommand("UPDATE  TBL_ACCOUNT  SET  FLD_ZT=99999  WHERE  FLD_ID='" + uidd + "'", "rxjhaccount");
							byte[] array2 = SetMsg("检查到你使用非法复制软件\r\n连续3次使用非法注入封永久\r\n请重新登录游戏(3)");
							Client.Send(array2, array2.Length);
						}
					}
					else
					{
						World.KillList.Add(uidd, new KillClass
						{
							UserId = uidd,
							move = 1
						});
						byte[] array3 = SetMsg("检查到你使用非法复制软件\r\n连续3次使用非法注入封永久\r\n请重新登录游戏(1)");
						Client.Send(array3, array3.Length);
					}
					return;
				}
				playerS playerS2 = World.查询玩家(uidd);
				if (playerS2 != null)
				{
					if (playerS2.LoginOut)
					{
						byte[] array4 = SetMsg("已踢出离线或卡号人物\r\n请重新登录游戏");
						Client.Send(array4, array4.Length);
						return;
					}
						// V25 wire: 0x800C + body_len, then u32 zone/channel indexes and 0xE8.
						// The previous byte reads only worked for indexes whose low byte matched.
						if (length < 13)
						{
							Form1.WriteLine(1, "0x800C thiếu payload: " + length);
							return;
						}
						int num = BitConverter.ToInt32(data, 4);
						int num2 = BitConverter.ToInt32(data, 8);
						if (num <= 0 || num > World.ServerList.Count || num2 <= 0 || num2 > World.ServerList[num - 1].ServerCount)
						{
							Form1.WriteLine(1, "0x800C index ngoài phạm vi: zone=" + num + " channel=" + num2);
							return;
						}
						ServerClass serverClass = World.ServerList[num - 1];

					byte[] bytes = Encoding.Default.GetBytes(serverClass.ServerList[num2 - 1].SERVER_IP);
					byte[] bytes2 = BitConverter.GetBytes(int.Parse(serverClass.ServerList[num2 - 1].SERVER_PORT));
					byte[] bytes3 = Encoding.Default.GetBytes(serverClass.ServerList[num2 - 1].SERVER_NAME);
					byte[] bytes4 = BitConverter.GetBytes(bytes.Length);
					byte[] bytes5 = BitConverter.GetBytes(bytes3.Length);
					byte[] array5 = new byte[6 + bytes.Length + bytes2.Length + bytes3.Length + 2 + bytes3.Length];
					array5[0] = 100;
					array5[1] = 128;
					array5[4] = bytes4[0];
					Buffer.BlockCopy(BitConverter.GetBytes(array5.Length - 4), 0, array5, 2, 2);
					Buffer.BlockCopy(bytes, 0, array5, 6, bytes.Length);
					Buffer.BlockCopy(bytes2, 0, array5, 6 + bytes.Length, bytes2.Length);
					Buffer.BlockCopy(bytes3, 0, array5, array5.Length - bytes3.Length - bytes3.Length - 2, bytes3.Length);
					Buffer.BlockCopy(bytes3, 0, array5, array5.Length - bytes3.Length, bytes3.Length);
					array5[array5.Length - bytes3.Length - 2] = bytes5[0];
					array5[array5.Length - bytes3.Length - 2 - bytes3.Length - 2] = bytes5[0];
					byte[] array6 = new byte[array5.Length + 4];
					Buffer.BlockCopy(array5, 0, array6, 0, array5.Length);
					Buffer.BlockCopy(BitConverter.GetBytes(serverClass.ServerList[num2 - 1].ServerZId), 0, array6, array6.Length - 2, 2);
					if (World.新协议 == 1)
					{
						// Phương ngữ mới (capture gốc 41B): [64 80][25 00][0c 00][ip ASCII][port u16 LE][chan_len2][tên][00 00]
						byte[] pkNew = new byte[4 + 2 + bytes.Length + 2 + 2 + bytes3.Length + 2];
						pkNew[0] = 100;
						pkNew[1] = 128;
						Buffer.BlockCopy(BitConverter.GetBytes(pkNew.Length - 4), 0, pkNew, 2, 2);
						Buffer.BlockCopy(BitConverter.GetBytes((ushort)bytes.Length), 0, pkNew, 4, 2);
						Buffer.BlockCopy(bytes, 0, pkNew, 6, bytes.Length);
						byte[] port2 = BitConverter.GetBytes((ushort)int.Parse(serverClass.ServerList[num2 - 1].SERVER_PORT));
						Buffer.BlockCopy(port2, 0, pkNew, 6 + bytes.Length, 2);
						Buffer.BlockCopy(BitConverter.GetBytes((ushort)bytes3.Length), 0, pkNew, 8 + bytes.Length, 2);
						Buffer.BlockCopy(bytes3, 0, pkNew, 10 + bytes.Length, bytes3.Length);
						Client.Send(pkNew, pkNew.Length);
					}
					else
					{
						Client.Send(array6, array6.Length);
					}
					playerS2.原服务器序号 = serverClass.ServerList[num2 - 1].ServerId;
					playerS2.原服务器IP = serverClass.ServerList[num2 - 1].SERVER_IP;
					playerS2.原服务器端口 = serverClass.ServerList[num2 - 1].SERVER_PORT;
					playerS2.原服务器ID = serverClass.ServerList[num2 - 1].ServerZId;
					playerS2.银币广场服务器IP = serverClass.ServerList[20].SERVER_IP;
					playerS2.银币广场服务器端口 = serverClass.ServerList[20].SERVER_PORT;
					loginprocess = 3;
				}
				else
				{
					byte[] array7 = SetMsg("已踢出离线或卡号人物\r\n请重新登录游戏");
					Client.Send(array7, array7.Length);
				}
			}
			catch (Exception ex)
			{
				byte[] array8 = SetMsg("系统错误,请联系客服人员");
				Form1.WriteLine(1, "选定服务器列表  错误" + ex.Message);
				Client.Send(array8, array8.Length);
			}
		}

		public void 得到服务器列表(byte[] data, int length)
		{
			List<byte[]> list = new List<byte[]>();
			int serverCount = World.ServerCount;
			int num = 0;
			for (int i = 0; i < serverCount; i++)
			{
				byte[] array = 得到分区包(i);
				list.Add(array);
				num += array.Length;
			}
			byte[] array2 = new byte[num];
			int num2 = 0;
			for (int j = 0; j < serverCount; j++)
			{
				byte[] array3 = list[j];
				Buffer.BlockCopy(array3, 0, array2, num2, array3.Length);
				num2 += array3.Length;
			}
			byte[] bytes = BitConverter.GetBytes(array2.Length);
			byte[] array4 = new byte[6 + array2.Length];
			Buffer.BlockCopy(bytes, 0, array4, 2, 2);
			array4[0] = 23;
			array4[1] = 128;
			array4[4] = (byte)serverCount;
			array4[5] = 0;
			Buffer.BlockCopy(array2, 0, array4, 6, array2.Length);
			Client.Send(array4, array4.Length);
			loginprocess = 2;
		}

		public byte[] 得到分线包(int 分区线路状态, int id, int Zid, string 分线名)
		{
			double num = -1.0;
			double num2 = 1000.0;
			double num4;
			try
			{
				SockClient sockClient = World.查询服务器(Zid.ToString());
				if (sockClient != null)
				{
					num = sockClient.当前在线;
					num2 = sockClient.最大在线;
				}
				if (num != -1.0)
				{
					if (num > 0.0)
					{
						if (num < num2)
						{
							double num3 = num2 / 100.0;
							num4 = num / num3;
						}
						else
						{
							num4 = -1.0;
						}
					}
					else
					{
						num4 = 0.0;
					}
				}
				else
				{
					num4 = 101.0;
				}
			}
			catch
			{
				num4 = 101.0;
			}
			byte[] bytes = Encoding.Default.GetBytes(分线名);
			byte[] bytes2 = BitConverter.GetBytes(id + 1);
			byte[] array;
			if (World.真实线路切换 != 0)
			{
				array = BitConverter.GetBytes((int)num4);
			}
			else
			{
				bool flag = false;
				if (1 == 0)
				{
				}
				byte[] array2 = 分区线路状态 switch
				{
					1 => BitConverter.GetBytes(-1), 
					2 => BitConverter.GetBytes(92), 
					3 => BitConverter.GetBytes(55), 
					4 => BitConverter.GetBytes(22), 
					_ => BitConverter.GetBytes(101), 
				};
				if (1 == 0)
				{
				}
				byte[] array3 = array2;
				bool flag2 = false;
				array = array3;
			}
			byte[] bytes3 = BitConverter.GetBytes(bytes.Length);
			byte[] array4;
			if (World.ver == 0)
			{
				array4 = new byte[6 + bytes.Length];
				array4[0] = bytes2[0];
				array4[2] = bytes3[0];
				array4[array4.Length - 2] = array[0];
			}
			else
			{
				array4 = new byte[8 + bytes.Length];
				array4[0] = bytes2[0];
				array4[2] = bytes3[0];
				array4[array4.Length - 4] = array[0];
				array4[array4.Length - 2] = 3;
			}
			Buffer.BlockCopy(bytes, 0, array4, 4, bytes.Length);
			return array4;
		}

		public byte[] 得到分区包新(int 分区id)
		{
			// Phương ngữ mới (client đời mới) — khớp BYTE-FOR-BYTE capture gốc 62B:
			// [17 80][len2=body][zone_idx u16][name_len u16][zone_name CP1258]
			// [01 00 00 00][01 00][chan_cnt u16][load u16]
			// per-chan: [idx u16][name_len u16][name CP1258][00 00] (+[03 00] trừ kênh cuối)
			ServerClass serverClass = World.ServerList[分区id];
			int num = serverClass.ServerCount;
			// GIỚI HẠN CHẾT CỦA CLIENT (disasm 0xB45F30): mảng cố định mỗi phân khu
			// = 0x134 bytes (0xB465D6 add edi,0x134) = 0x1c header + 14 ô kênh × 0x14
			// → chan_cnt > 14 làm client ghi tràn mảng → 0xC0000374 heap corruption
			// (server gốc chỉ bao giờ gửi ≤2 kênh/packet nên không chạm giới hạn này)
			if (num > 14)
			{
				num = 14;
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
					// Đuôi 00 00 03 00 cho MỌI kênh — capture gốc: kênh CUỐI cũng có 03 00.
					// (Thiếu 2 byte này làm parser đọc vượt cuối packet → 0xC0000374 heap corruption)
					w.Write((ushort)3);
				}
				w.Flush();
				body = ms.ToArray();
			}
			byte[] pk = new byte[6 + body.Length];
			pk[0] = 0x17;
			pk[1] = 0x80;
			Buffer.BlockCopy(BitConverter.GetBytes((ushort)body.Length), 0, pk, 2, 2);
			// count field @+4: số phân khu trong packet này = 1 (capture gốc: 01 00)
			// — thiếu (00 00) => client hiểu 0 server => danh sách rỗng
			pk[4] = 1;
			pk[5] = 0;
			Buffer.BlockCopy(body, 0, pk, 6, body.Length);
			return pk;
		}

		public byte[] 得到分区包(int 分区id)
		{
			ServerClass serverClass = World.ServerList[分区id];
			int num = serverClass.ServerCount;
			if (num > 20)
			{
				num = 20;
			}
			byte[] bytes = Encoding.Default.GetBytes(serverClass.SERVER_NAME);
			int num2 = 0;
			List<byte[]> list = new List<byte[]>();
			for (int i = 0; i < num; i++)
			{
				byte[] array = 得到分线包(World.分区线路状态[i], serverClass.ServerList[i].ServerId, serverClass.ServerList[i].ServerZId, serverClass.ServerList[i].SERVER_NAME);
				num2 += array.Length;
				list.Add(array);
			}
			byte[] array2 = new byte[14 + bytes.Length];
			byte[] array3 = new byte[num2 + array2.Length];
			int num3 = 0;
			for (int j = 0; j < num; j++)
			{
				byte[] array4 = list[j];
				Buffer.BlockCopy(array4, 0, array3, array2.Length + num3, array4.Length);
				num3 += array4.Length;
			}
			byte[] bytes2 = BitConverter.GetBytes(分区id + 1);
			byte[] bytes3 = BitConverter.GetBytes(num);
			byte[] bytes4 = BitConverter.GetBytes(bytes.Length);
			array2[0] = bytes2[0];
			array2[array2.Length - 8] = 1;
			array2[2] = bytes4[0];
			array2[array2.Length - 4] = bytes3[0];
			array2[array2.Length - 6] = 1;
			Buffer.BlockCopy(bytes, 0, array2, 4, bytes.Length);
			Buffer.BlockCopy(array2, 0, array3, 0, array2.Length);
			return array3;
		}
	}
}
