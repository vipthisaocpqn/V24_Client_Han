using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using loginServer.DbClss;

namespace loginServer
{
	public class SockClient : IDisposable
	{
		private SevConnClass SevConn;

		private ServerInfo ServerInfo;

		private bool disposed;

		private string _ServerId;

		private int _最大在线;

		private bool m_Running;

		public ServerInfo _ServerInfo
		{
			get
			{
				return ServerInfo;
			}
			set
			{
				ServerInfo = value;
			}
		}

		public string ServerId
		{
			get
			{
				return _ServerId;
			}
			set
			{
				_ServerId = value;
			}
		}

		public int 最大在线
		{
			get
			{
				return _最大在线;
			}
			set
			{
				_最大在线 = value;
			}
		}

		public int 当前在线 => World.在线人数(ServerId);

		public bool Running => m_Running;

		public SockClient(ServerInfo SI)
		{
			disposed = false;
			m_Running = false;
			SI.Client = this;
			ServerInfo = SI;
			using (new Lock(World.ServerLst, "ServerlistLock"))
			{
				if (!InList(ServerInfo.ConnId))
				{
					World.ServerLst.Add(ServerInfo.ConnId, this);
				}
				else
				{
					Dispose();
				}
			}
		}

		private bool InList(IntPtr key)
		{
			SockClient value;
			return World.ServerLst.TryGetValue(key, out value);
		}

		public void Logout(IntPtr connId)
		{
			try
			{
				World.服务器断开(ServerId);
				World.ServerLst.Remove(connId);
				Form1.WriteLine(3, "服务器已断开      ID：" + ServerId);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "服务器断开Logout()出错" + ex.Message);
			}
		}

		public void Dispose()
		{
			if (!disposed)
			{
				disposed = true;
				try
				{
					ServerInfo.Server.Disconnect(ServerInfo.ConnId);
					ServerInfo.Client = null;
					ServerInfo = null;
				}
				catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[SockClient.Dispose] " + exLog.Message); }
			}
		}

		private bool IsFromGameServer(string ipaddress)
		{
			try
			{
				string[] array = ipaddress.Split(':');
				if (RxjhClass.IsEquals(array[0], "127.0.0.1") || array[0].Contains("192.168."))
				{
					return true;
				}
				foreach (ServerClass server in World.ServerList)
				{
					foreach (ServerXlClass server2 in server.ServerList)
					{
						if (RxjhClass.IsEquals(server2.SERVER_IP, array[0]))
						{
							return true;
						}
					}
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[SockClient.IsFromGameServer] " + exLog.Message); }
			return false;
		}

		public byte[] ProcessDataReceived(byte[] data, int length)
		{
			try
			{
				int num = 0;
				if (204 == data[0] && 153 == data[1])
				{
					byte[] array = new byte[4];
					Buffer.BlockCopy(data, 2, array, 0, 4);
					int num2 = BitConverter.ToInt32(array, 0);
					if (length < num2 + 6)
					{
						return null;
					}
					while (true)
					{
						byte[] array2 = new byte[num2];
						Buffer.BlockCopy(data, num + 6, array2, 0, num2);
						num += num2 + 6;
						DataReceived(array2, num2);
						if (num >= length || data[num] != 204 || data[num + 1] != 153)
						{
							break;
						}
						Buffer.BlockCopy(data, num + 2, array, 0, 4);
						num2 = BitConverter.ToInt16(array, 0);
					}
				}
				else if (World.是否开启票红字 == 1)
				{
					string @string = Encoding.Default.GetString(data);
					Form1.WriteLine(1, "帐号验证服务器错包：" + data[0] + "      " + data[1] + "|" + @string);
				}
				return null;
			}
			catch (Exception ex)
			{
				if (World.是否开启票红字 == 1)
				{
					Form1.WriteLine(1, "帐号验证服务器出错      ProcessDataReceived：" + ex.Message);
				}
				return null;
			}
		}

		public byte[] DataReceived(byte[] data, int length)
		{
			int num = 0;
			try
			{
				string @string = Encoding.Default.GetString(data);
				string text = new Class21().Decrypt(@string);
				string[] array = text.Split('|');
				switch (array[0])
				{
				case "KILLID":
					World.KillList.Add(array[1], new KillClass
					{
						UserId = array[1],
						conn = 5,
						time = DateTime.Now.AddMinutes(5.0)
					});
					break;
				case "PVP":
				{
					for (int l = 1; l < array.Length; l++)
					{
						try
						{
							string[] array8 = array[l].Split(';');
							int value4 = 0;
							if (World.PVPList.TryGetValue(array8[0], out value4))
							{
								World.PVPList.Remove(array8[0]);
							}
							World.PVPList.Add(array8[0], int.Parse(array8[1]));
						}
						catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[SockClient.DataReceived] " + exLog.Message); }
					}
					if (World.PVPList.Count <= 0)
					{
						break;
					}
					int num2 = 0;
					string text5 = string.Empty;
					foreach (KeyValuePair<string, int> item in World.PVPList.OrderByDescending((KeyValuePair<string, int> pair) => pair.Value))
					{
						if (num2 < 20)
						{
							text5 = text5 + "|" + item.Key;
							num2++;
							continue;
						}
						break;
					}
					foreach (SockClient value5 in World.ServerLst.Values)
					{
						value5.Sendd("PVP" + text5);
					}
					break;
				}
				case "仙魔大战掉线":
					num = 1;
					foreach (SockClient value6 in World.ServerLst.Values)
					{
						value6.Sendd("仙魔大战掉线|" + array[1] + "|" + array[2]);
					}
					break;
				case "移除仙魔大战掉线":
					num = 2;
					foreach (SockClient value7 in World.ServerLst.Values)
					{
						value7.Sendd("移除仙魔大战掉线|" + array[1] + "|" + array[2]);
					}
					break;
				case "仙魔大战进程":
					num = 3;
					foreach (SockClient value8 in World.ServerLst.Values)
					{
						value8.Sendd("仙魔大战进程|" + array[1]);
					}
					break;
				case "仙魔大战人数":
					num = 4;
					foreach (SockClient value9 in World.ServerLst.Values)
					{
						value9.Sendd("仙魔大战人数|" + array[1] + "|" + array[2]);
					}
					break;
				case "发送公告":
					num = 5;
					foreach (SockClient value10 in World.ServerLst.Values)
					{
						value10.Sendd("发送公告|" + array[1] + "|" + array[2]);
					}
					break;
				case "狮吼功":
					num = 6;
					foreach (SockClient value11 in World.ServerLst.Values)
					{
						value11.Sendd("狮吼功|" + array[1] + "|" + array[2] + "|" + array[3]);
					}
					break;
				case "刷怪掉宝":
					num = 7;
					foreach (SockClient value12 in World.ServerLst.Values)
					{
						value12.Sendd("刷怪掉宝|" + array[1] + "|" + array[2] + "|" + array[3]);
					}
					break;
				case "全线提示":
					num = 8;
					foreach (SockClient value13 in World.ServerLst.Values)
					{
						value13.Sendd("全线提示|" + array[1] + "|" + array[2] + "|" + array[3]);
					}
					break;
				case "情侣提示":
					num = 9;
					foreach (SockClient value14 in World.ServerLst.Values)
					{
						value14.Sendd("情侣提示|" + array[1] + "|" + array[2]);
					}
					break;
				case "PK提示":
					num = 10;
					foreach (SockClient value15 in World.ServerLst.Values)
					{
						value15.Sendd("PK提示|" + array[1] + "|" + array[2]);
					}
					break;
				case "开启宝盒":
					num = 11;
					foreach (SockClient value16 in World.ServerLst.Values)
					{
						value16.Sendd("开启宝盒|" + array[1] + "|" + array[2] + "|" + array[3]);
					}
					break;
				case "百宝抽奖":
					num = 12;
					foreach (SockClient value17 in World.ServerLst.Values)
					{
						value17.Sendd("百宝抽奖|" + array[1] + "|" + array[2] + "|" + array[3]);
					}
					break;
				case "更新原服务器":
				{
					num = 13;
					playerS playerS11 = World.查询玩家(array[1]);
					if (playerS11 != null)
					{
						playerS11.原服务器序号 = int.Parse(array[2]);
						playerS11.原服务器IP = array[3];
						playerS11.原服务器端口 = array[4];
						playerS11.原服务器ID = int.Parse(array[5]);
					}
					break;
				}
				case "获取服务器列表":
				{
					num = 14;
					_ = array[2];
					string str = array[3];
					_ = array[4];
					_ = array[5];
					bool flag = false;
					ServerClass serverClass = new ServerClass();
					foreach (ServerClass server in World.ServerList)
					{
						foreach (ServerXlClass server2 in server.ServerList)
						{
							if (RxjhClass.IsEquals(server2.SERVER_IP, str))
							{
								serverClass = server;
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
					if (serverClass == null)
					{
						break;
					}
					playerS playerS9 = World.查询玩家(array[1]);
					if (playerS9 != null)
					{
						string text4 = "获取服务器列表|" + playerS9.UserId + "|";
						for (int k = 0; k < serverClass.ServerList.Count; k++)
						{
							text4 = text4 + serverClass.ServerList[k].ServerId + "," + serverClass.ServerList[k].SERVER_IP + "," + serverClass.ServerList[k].SERVER_PORT + "," + serverClass.ServerList[k].ServerZId + "|";
						}
						Sendd(text4.TrimEnd('|'));
					}
					break;
				}
				case "复查用户登陆":
				{
					num = 15;
					Dictionary<string, playerS> dictionary = new Dictionary<string, playerS>();
					string[] array6 = array[1].Split(',');
					if (array6.Length <= 1)
					{
						break;
					}
					for (int j = 0; j < array6.Length; j++)
					{
						try
						{
							string[] array7 = array6[j].Split('-');
							playerS playerS7 = new playerS();
							playerS7.UserId = array7[0];
							if (array7.Length >= 2)
							{
								playerS7.UserIp = playerS7.UserIp;
							}
							playerS7.ServerID = ServerId;
							playerS7.conn = 0;
							playerS7.绑定账号 = array7[2];
							playerS7.离线挂机 = array7[3];
							playerS7.UserNmae = array7[4];
							playerS7.原服务器序号 = int.Parse(array7[5]);
							playerS7.原服务器IP = array7[6];
							playerS7.原服务器端口 = array7[7];
							playerS7.原服务器ID = int.Parse(array7[8]);
							playerS7.银币广场服务器IP = array7[9];
							playerS7.银币广场服务器端口 = array7[10];
							playerS7.WorldID = array7[11];
							playerS7.UserIp = array7[1];
							if (World.Players.TryGetValue(playerS7.UserId, out var value2))
							{
								value2.UserIp = array7[1];
								value2.绑定账号 = array7[2];
								value2.离线挂机 = array7[3];
								value2.UserNmae = array7[4];
								value2.原服务器序号 = int.Parse(array7[5]);
								value2.原服务器IP = array7[6];
								value2.原服务器端口 = array7[7];
								value2.原服务器ID = int.Parse(array7[8]);
								value2.银币广场服务器IP = array7[9];
								value2.银币广场服务器端口 = array7[10];
								value2.WorldID = array7[11];
								value2.金符 = array7[12];
								value2.职业 = array7[13];
							}
							playerS playerS8 = World.查询账号总表(array7[0]);
							if (playerS8 != null)
							{
								playerS8.UserIp = array7[1];
								playerS8.绑定账号 = array7[2];
								playerS8.离线挂机 = array7[3];
								playerS8.UserNmae = array7[4];
								playerS8.原服务器序号 = int.Parse(array7[5]);
								playerS8.原服务器IP = array7[6];
								playerS8.原服务器端口 = array7[7];
								playerS8.原服务器ID = int.Parse(array7[8]);
								playerS8.银币广场服务器IP = array7[9];
								playerS8.银币广场服务器端口 = array7[10];
								playerS8.WorldID = array7[11];
								playerS8.金符 = array7[12];
								playerS8.职业 = array7[13];
							}
							dictionary.Add(array7[0], playerS7);
						}
						catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[SockClient.DataReceived] " + exLog.Message); }
					}
					World.复查用户登陆(ServerId, dictionary);
					Form1.WriteLine(3, "帐号验证收到：复查用户登陆");
					break;
				}
				case "踢出玩家用户":
					try
					{
						num = 16;
						if (World.查询踢出玩家(array[1]))
						{
							Sendd("踢出玩家成功   ID：   " + array[1]);
						}
						else
						{
							Sendd("踢出玩家失败   ID：   " + array[1] + "   不在线");
						}
						Form1.WriteLine(3, "帐号验证收到：" + text);
					}
					catch
					{
						Form1.WriteLine(3, "踢出玩家用户   出错：" + text);
					}
					break;
				case "踢出玩家ID":
					try
					{
						num = 17;
						if (World.查询踢出玩家(array[2]))
						{
							Sendd("踢出玩家成功   ID：   " + array[1]);
						}
						else
						{
							Sendd("踢出玩家失败   ID：   " + array[1]);
						}
						Form1.WriteLine(3, "帐号验证收到：" + text);
					}
					catch
					{
						Form1.WriteLine(3, "踢出玩家ID   出错：" + text);
					}
					break;
				case "用户换线通知":
				{
					num = 18;
					if (array[2] != "1")
					{
						World.查询踢出玩家(array[1]);
						break;
					}
					playerS playerS3 = World.查询玩家(array[1]);
					if (playerS3 != null)
					{
						playerS3.封包换线 = int.Parse(array[2]);
					}
					if (World.玩家换线通知(array[1]) == 0)
					{
						Sendd("用户踢出|" + array[1]);
						World.查询踢出玩家(array[1]);
					}
					break;
				}
				case "用户换线登陆":
				{
					num = 20;
					playerS playerS4 = World.查询玩家(array[1]);
					if (playerS4 != null)
					{
						if (playerS4.离线挂机 == "1")
						{
							Sendd("OpClient|" + array[4] + "|1");
							return null;
						}
						if (playerS4.conn == 0)
						{
							if (playerS4.绑定账号 != "NULL")
							{
								Sendd("用户换线登陆|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + playerS4.绑定账号 + "|" + playerS4.原服务器IP + "|" + playerS4.原服务器端口 + "|" + playerS4.银币广场服务器IP + "|" + playerS4.银币广场服务器端口 + "|" + playerS4.原服务器序号 + "|" + playerS4.原服务器ID + "|" + playerS4.封包换线);
							}
							else
							{
								Sendd("用户换线登陆|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + playerS4.绑定账号 + "|" + array[5] + "|13000|" + array[5] + "|13000|" + playerS4.原服务器序号 + "|" + playerS4.原服务器ID + "|" + playerS4.封包换线);
							}
							return null;
						}
					}
					else
					{
						playerS playerS5 = World.查询账号总表(array[1]);
						if (playerS5 == null)
						{
							Sendd("用户换线登陆|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|NULL|" + array[5] + "|13000|127.0.0.1|13000|0|" + array[6] + "|" + playerS4.封包换线);
							playerS playerS6 = new playerS();
							playerS6.UserId = array[1];
							playerS6.ServerID = array[6];
							playerS6.WorldID = array[4];
							playerS6.绑定账号 = "NULL";
							playerS6.离线挂机 = "0";
							playerS6.UserNmae = "NULL";
							playerS6.UserIp = array[5];
							bool lockTaken = false;
							Dictionary<string, playerS> obj = new Dictionary<string, playerS>();
							try
							{
								Monitor.Enter(obj = World.Players, ref lockTaken);
								if (World.查询玩家(array[1]) == null)
								{
									World.Players.Add(array[1], playerS6);
								}
							}
							finally
							{
								if (lockTaken)
								{
									Monitor.Exit(obj);
								}
							}
							bool lockTaken2 = false;
							try
							{
								Monitor.Enter(obj = World.PlayersTemp, ref lockTaken2);
								if (World.查询账号总表(array[1]) == null)
								{
									World.PlayersTemp.Add(array[1], playerS6);
								}
							}
							finally
							{
								if (lockTaken2)
								{
									Monitor.Exit(obj);
								}
							}
							return null;
						}
						if (playerS5.离线挂机 == "0")
						{
							Sendd("用户换线登陆|" + array[1] + "|" + array[2] + "|" + array[3] + "|" + array[4] + "|" + array[5] + "|" + array[6] + "|" + playerS5.绑定账号 + "|" + playerS5.原服务器IP + "|" + playerS5.原服务器端口 + "|" + playerS5.银币广场服务器IP + "|" + playerS5.银币广场服务器端口 + "|" + playerS5.原服务器序号 + "|" + playerS5.原服务器ID + "|" + playerS4.封包换线);
							lock (World.Players)
							{
								playerS5.UserIp = array[5];
								World.Players.Add(array[1], playerS5);
							}
							return null;
						}
					}
					Sendd("用户踢出|" + array[4]);
					World.查询踢出玩家(array[1]);
					break;
				}
				case "换线登陆":
				{
					num = 21;
					playerS playerS12 = World.查询账号总表(array[1]);
					if (playerS12 != null)
					{
						playerS12.UserId = array[1];
						playerS12.绑定账号 = array[5];
						playerS12.离线挂机 = array[6];
						playerS12.UserIp = array[2];
						playerS12.ServerID = array[3];
						playerS12.WorldID = array[4];
					}
					playerS playerS13 = World.查询玩家(array[1]);
					if (playerS13 != null)
					{
						playerS13.UserId = array[1];
						playerS13.ServerID = array[3];
						playerS13.WorldID = array[4];
						playerS13.绑定账号 = array[5];
						playerS13.离线挂机 = array[6];
						playerS13.换线完成();
						if (array[7].Length > 12)
						{
							Sendd("更新配置|" + playerS13.UserId + "|" + array[7]);
						}
					}
					else
					{
						Sendd("用户踢出|" + array[4]);
						World.查询踢出玩家(array[1]);
					}
					break;
				}
				case "用户登陆":
					num = 22;
					if (array.Length == 8)
					{
						SevConn = new SevConnClass();
						SevConn.Server = this;
						SevConn.UserId = array[1];
						SevConn.ServerID = array[3];
						SevConn.WorldID = array[4];
						SevConn.绑定帐号 = array[5];
						SevConn.离线挂机 = array[6];
						if (World.Players.TryGetValue(array[1], out var value3))
						{
							value3.绑定账号 = array[5];
							value3.离线挂机 = array[6];
							value3.UserNmae = array[7];
							SevConn.UserIp = value3.UserIp;
						}
						else
						{
							SevConn.UserIp = array[2];
						}
						playerS playerS10 = World.查询账号总表(array[1]);
						if (playerS10 != null)
						{
							playerS10.绑定账号 = array[5];
							playerS10.离线挂机 = array[6];
							playerS10.UserNmae = array[7];
							playerS10.UserIp = array[2];
							playerS10.ServerID = array[3];
							playerS10.WorldID = array[4];
						}
						World.Connect.Enqueue(SevConn);
					}
					Form1.WriteLine(3, "帐号验证收到：" + text);
					break;
				case "用户登出":
					num = 23;
					World.登出玩家(array[1]);
					Form1.WriteLine(3, "帐号验证收到：" + text);
					break;
				case "更新服务器配置":
					num = 24;
					最大在线 = int.Parse(array[2]);
					Form1.WriteLine(3, "帐号验证收到：" + text);
					break;
				case "服务器连接登陆":
					num = 25;
					Form1.WriteLine(3, "帐号验证收到：" + text);
					num = 26;
					ServerId = array[1];
					num = 27;
					最大在线 = int.Parse(array[2]);
					num = 28;
					World.服务器断开(ServerId);
					num = 29;
					Form1.WriteLine(3, "服务器连接成功   ID：" + array[1]);
					break;
				case "狮子吼":
					num = 30;
					if (World.狮子吼List.Count < World.狮子吼最大数)
					{
						World.狮子吼List.Enqueue(new 狮子吼Class
						{
							FLD_INDEX = int.Parse(array[1]),
							UserName = array[2],
							TxtId = World.狮子吼ID,
							Txt = array[3],
							UserClientIP = array[4],
							线Id = int.Parse(array[5]),
							Map = int.Parse(array[6]),
							样式 = int.Parse(array[7])
						});
						if (World.狮子吼ID >= 127)
						{
							World.狮子吼ID = 0;
						}
						else
						{
							World.狮子吼ID++;
						}
					}
					else
					{
						Sendd("狮子吼|NO|" + array[1]);
					}
					break;
				case "传音消息":
					num = 31;
					World.发送传音消息(array[1], array[2], array[3], array[4], int.Parse(array[5]), array[6]);
					break;
				case "帮派消息":
					num = 32;
					World.发送帮派消息(array[1], array[3]);
					break;
				case "同盟聊天":
					num = 33;
					World.发送同盟消息(array[1], array[2], array[3], array[4]);
					break;
				case "全线公告":
					num = 34;
					foreach (SockClient value18 in World.ServerLst.Values)
					{
						value18.Sendd("全线公告|" + array[1] + "|" + array[2] + "|" + array[3]);
					}
					break;
				case "离线挂机":
				{
					num = 35;
					if (World.Players.TryGetValue(array[1], out var value))
					{
						value.离线挂机 = "1";
					}
					value = World.查询账号总表(array[1]);
					if (value != null)
					{
						value.离线挂机 = "1";
					}
					break;
				}
				case "查人物":
				{
					num = 36;
					num = 37;
					string[] array2 = array[2].Split(';');
					string text2 = string.Empty;
					num = 38;
					string[] array3 = array2;
					string[] array4 = array3;
					string[] array5 = array4;
					foreach (string text3 in array5)
					{
						num = 39;
						if (text3.Length <= 0)
						{
							continue;
						}
						num = 40;
						foreach (playerS item2 in (IEnumerable<playerS>)World.Players.Values)
						{
							num = 41;
							if (string.Compare(text3, item2.UserNmae) == 0)
							{
								num = 42;
								text2 = text2 + item2.UserNmae + ";";
							}
						}
					}
					num = 43;
					if (text2.Length > 0)
					{
						num = 44;
						Sendd("查人物|" + array[1] + "|" + text2);
					}
					break;
				}
				case "更新服务器端口":
				{
					num = 45;
					string s = array[1];
					string sERVER_PORT = array[2];
					foreach (ServerClass server3 in World.ServerList)
					{
						foreach (ServerXlClass server4 in server3.ServerList)
						{
							if (server4.ServerZId == int.Parse(s))
							{
								server4.SERVER_PORT = sERVER_PORT;
							}
						}
					}
					Form1.WriteLine(3, "更新服务器端口ID：" + array[1] + array[2]);
					break;
				}
				case "StartTV":
				{
					num = 46;
					playerS playerS2 = World.查询玩家(array[1]);
					if (playerS2 != null)
					{
						World.OpClient(playerS2.ServerID, playerS2.WorldID, "6");
						Sendd("OK");
					}
					else
					{
						Sendd("账号" + array[1] + "不在线");
					}
					Dispose();
					break;
				}
				}
				return null;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "帐号验证服务器DataReceived：" + ex.Message + "|" + num);
				return null;
			}
		}

		public void Sendd(string str)
		{
			byte[] bytes = Encoding.Default.GetBytes(str);
			发送(bytes, bytes.Length);
		}

		public unsafe void 发送(byte[] toSendBuff, int len)
		{
			try
			{
				byte[] array = new byte[len + 6];
				array[0] = 204;
				array[1] = 153;
				Buffer.BlockCopy(BitConverter.GetBytes(len), 0, array, 2, 4);
				Buffer.BlockCopy(toSendBuff, 0, array, 6, len);
				fixed (byte* ptr = array)
				{
					ServerInfo.Server.Send(ServerInfo.ConnId, (IntPtr)ptr, array.Length);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "帐号验证服务器      发送出错：" + ex.Message);
			}
		}

		public void Start()
		{
			m_Running = true;
		}
	}
}
