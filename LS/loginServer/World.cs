using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using System.Windows.Forms;
using loginServer.DbClss;

namespace loginServer
{
	public class World
	{
		public static ThreadSafeDictionary<int, NetState> ConnectLst = new ThreadSafeDictionary<int, NetState>();

		public static ThreadSafeDictionary<IntPtr, SockClient> ServerLst = new ThreadSafeDictionary<IntPtr, SockClient>();

		public static Dictionary<string, playerS> Players = new Dictionary<string, playerS>();

		public static Dictionary<string, playerS> PlayersTemp = new Dictionary<string, playerS>();

		public static Queue m_Disposed = Queue.Synchronized(new Queue());

		public static Queue Connect = Queue.Synchronized(new Queue());

		public static Queue 狮子吼List = Queue.Synchronized(new Queue());

		public static int 狮子吼ID = 0;

		public static int 狮子吼最大数 = 100;

		public static Dictionary<string, DbClass> Db = new Dictionary<string, DbClass>();

		public static List<ServerClass> ServerList = new List<ServerClass>();

		public static List<IPAddress> BipList = new List<IPAddress>();

		public static int ServerCount = 0;

		public static int ServerIDStart = 1;

		public static string SocketState = "Stoped";

		public static Dictionary<string, int> PVPList = new Dictionary<string, int>();

		public static Dictionary<string, KillClass> KillList = new Dictionary<string, KillClass>();

		public static Dictionary<string, RunMoreClass> RunMoreClass = new Dictionary<string, RunMoreClass>();

		public static int 转发器网关服务端口 = 50200;

		public static int 帐号验证服务器端口 = 55970;

		public static int AtPort = 55980;

		public static int 游戏登陆服务器端口 = 1300;

		public static int 游戏登陆服务器端口1 = 1300;

		public static int 游戏登陆端口最大连接数 = 100;

		public static int 游戏登陆端口最大连接时间数 = 1000;

		public static string 分区号 = "";

		public static int 封IP = 0;

		public static int ver = 1;

		public static int 新协议 = 1;

		public static int 真实线路切换 = 0;

		public static string 封地区 = "";

		public static string 封IP段 = "";

		public static string 注册网站地址 = "http://rxjh.xwwl.net";

		public static int[] 分区线路状态 = new int[20];

		public static string 解地区 = "";

		public static int 自动连接时间 = 10000;

		public static bool 主Socket = false;

		public static bool 断开连接 = true;

		public static bool 加入过滤列表 = true;

		public static bool 关闭连接 = true;

		public static int 自动查询多开 = 0;

		public static int 多开查询操作 = 0;

		public static int 允许多开数量 = 0;

		public static int 复查查询多开 = 0;

		public static int 复查查询操作 = 0;

		public static int 复查多开数量 = 0;

		public static int 开启节点 = 0;

		public static int 是否开启票红字 = 0;

		public static Dictionary<int, string> NodeServer = new Dictionary<int, string>();

		public static byte[] bNodeServer = null;

		public static string 游戏服务器IP = "127.0.0.1";

		public static int 缓冲区倍数 = 1000;

		public static int aaaaaa = 1;

		public static int 是否加密 = 1;

		// Local-only test switch.  Production/default remains disabled; when enabled
		// the login path may ignore an account status lock only for the exact account
		// configured below and a loopback client.  Password, IP-ban and syntax checks
		// are deliberately not bypassed.
		public static bool LocalTestBypassAccountStatus = false;

		public static string LocalTestAccountId = "";

		public static string 服务器名;

		public void SetConfig()
		{
			帐号验证服务器端口 = ((Config.IniReadValue("LoginServer", "帐号验证服务器端口") == "") ? 55970 : int.Parse(Config.IniReadValue("LoginServer", "帐号验证服务器端口")));
			转发器网关服务端口 = ((Config.IniReadValue("LoginServer", "转发器网关服务端口") == "") ? 50200 : int.Parse(Config.IniReadValue("LoginServer", "转发器网关服务端口")));
			游戏登陆服务器端口 = ((Config.IniReadValue("LoginServer", "游戏登陆服务器端口") == "") ? 1300 : int.Parse(Config.IniReadValue("LoginServer", "游戏登陆服务器端口")));
			狮子吼最大数 = ((Config.IniReadValue("LoginServer", "狮子吼最大数") == "") ? 100 : int.Parse(Config.IniReadValue("LoginServer", "狮子吼最大数")));
			游戏登陆端口最大连接数 = ((Config.IniReadValue("LoginServer", "游戏登陆端口最大连接数") == "") ? 10 : int.Parse(Config.IniReadValue("LoginServer", "游戏登陆端口最大连接数")));
			游戏登陆端口最大连接时间数 = ((Config.IniReadValue("LoginServer", "游戏登陆端口最大连接时间数") == "") ? 1000 : int.Parse(Config.IniReadValue("LoginServer", "游戏登陆端口最大连接时间数")));
			ver = ((Config.IniReadValue("LoginServer", "ver") == "") ? ver : int.Parse(Config.IniReadValue("LoginServer", "ver")));
			新协议 = ((Config.IniReadValue("LoginServer", "新协议") == "") ? 新协议 : int.Parse(Config.IniReadValue("LoginServer", "新协议")));
			自动连接时间 = ((Config.IniReadValue("LoginServer", "自动连接时间") == "") ? 自动连接时间 : int.Parse(Config.IniReadValue("LoginServer", "自动连接时间")));
			服务器名 = Config.IniReadValue("LoginServer", "服务器名").Trim();
			AtPort = ((Config.IniReadValue("LoginServer", "AtPort") == "") ? 55980 : int.Parse(Config.IniReadValue("LoginServer", "AtPort")));
			缓冲区倍数 = ((Config.IniReadValue("LoginServer", "缓冲区倍数") == "") ? 1000 : int.Parse(Config.IniReadValue("LoginServer", "缓冲区倍数")));
			分区号 = Config.IniReadValue("LoginServer", "分区号").Trim();
			注册网站地址 = ((Config.IniReadValue("LoginServer", "注册网站地址") == "") ? 注册网站地址 : Config.IniReadValue("LoginServer", "注册网站地址"));
			允许多开数量 = ((Config.IniReadValue("LoginServer", "允许多开数量") == "") ? 允许多开数量 : int.Parse(Config.IniReadValue("LoginServer", "允许多开数量")));
			自动查询多开 = ((Config.IniReadValue("LoginServer", "自动查询多开") == "") ? 自动查询多开 : int.Parse(Config.IniReadValue("LoginServer", "自动查询多开")));
			多开查询操作 = ((Config.IniReadValue("LoginServer", "多开查询操作") == "") ? 多开查询操作 : int.Parse(Config.IniReadValue("LoginServer", "多开查询操作")));
			开启节点 = ((Config.IniReadValue("LoginServer", "开启节点") == "") ? 开启节点 : int.Parse(Config.IniReadValue("LoginServer", "开启节点")));
			真实线路切换 = ((Config.IniReadValue("LoginServer", "真实线路切换") == "") ? 真实线路切换 : int.Parse(Config.IniReadValue("LoginServer", "真实线路切换")));
			复查多开数量 = ((Config.IniReadValue("LoginServer", "复查多开数量") == "") ? 复查多开数量 : int.Parse(Config.IniReadValue("LoginServer", "复查多开数量")));
			复查查询多开 = ((Config.IniReadValue("LoginServer", "复查查询多开") == "") ? 复查查询多开 : int.Parse(Config.IniReadValue("LoginServer", "复查查询多开")));
			复查查询操作 = ((Config.IniReadValue("LoginServer", "复查查询操作") == "") ? 复查查询操作 : int.Parse(Config.IniReadValue("LoginServer", "复查查询操作")));
			是否加密 = ((!(Config.IniReadValue("LoginServer", "是否加密") == "")) ? int.Parse(Config.IniReadValue("LoginServer", "是否加密")) : 0);
			string localTestBypass = Config.IniReadValue("LoginServer", "LocalTestBypassAccountStatus").Trim();
			if (localTestBypass.Length == 0)
			{
				localTestBypass = Environment.GetEnvironmentVariable("V25_LOCAL_TEST_BYPASS_ACCOUNT_STATUS") ?? "";
			}
			LocalTestBypassAccountStatus = string.Equals(localTestBypass, "1", StringComparison.OrdinalIgnoreCase) ||
				string.Equals(localTestBypass, "true", StringComparison.OrdinalIgnoreCase);
			LocalTestAccountId = Config.IniReadValue("LoginServer", "LocalTestAccountId").Trim();
			if (LocalTestAccountId.Length == 0)
			{
				LocalTestAccountId = (Environment.GetEnvironmentVariable("V25_LOCAL_TEST_ACCOUNT_ID") ?? "").Trim();
			}
			Form1.WriteLine(2, "LOCAL_TEST_ACCOUNT_STATUS_BYPASS|enabled=" +
				(LocalTestBypassAccountStatus ? "1" : "0") + "|account=" +
				(LocalTestAccountId.Length == 0 ? "<none>" : LocalTestAccountId) +
				"|loopbackOnly=1|passwordCheck=1");
			string[] array = Config.IniReadValue("LoginServer", "分区线路状态").Split(',');
			for (int i = 0; i < 20; i++)
			{
				分区线路状态[i] = int.Parse(array[i]);
			}
			Db.Clear();
			Config.Path = Application.StartupPath + "\\config.ini";
			Db.Add("rxjhaccount", new DbClass
			{
				ServerDb = "rxjhaccount",
				SqlConnect = "server=" + Config.IniReadValue("LoginServer", "Server").Trim() + ";uid=" + Config.IniReadValue("LoginServer", "UserName").Trim() + ";pwd=" + Config.IniReadValue("LoginServer", "PassWord").Trim() + ";database=" + Config.IniReadValue("LoginServer", "DataName").Trim()
			});
			NodeServer.Clear();
			int num = int.Parse(Config.IniReadValue("NodeServer", "ServerCount").Trim());
			for (int j = 0; j < num; j++)
			{
				NodeServer.Add(j, Config.IniReadValue("NodeServer", "ServerAddr" + (j + 1)).Trim());
			}
			ServerCount = int.Parse(Config.IniReadValue("LoginServer", "serverCount"));
			ServerList.Clear();
			for (int k = 0; k < ServerCount; k++)
			{
				ServerClass serverClass = new ServerClass();
				serverClass.SERVER_NAME = Config.IniReadValue("server" + k, "servername");
				serverClass.ServerCount = int.Parse(Config.IniReadValue("server" + k, "serverCount"));
				for (int l = 0; l < serverClass.ServerCount; l++)
				{
					ServerXlClass serverXlClass = new ServerXlClass();
					string[] array2 = Config.IniReadValue("server" + k, "server" + l).Split(',');
					serverXlClass.SERVER_NAME = array2[0];
					serverXlClass.ServerId = l;
					serverXlClass.ServerZId = int.Parse(array2[4]);
					serverXlClass.SERVER_IP = array2[2];
					serverXlClass.SERVER_PORT = array2[3];
					serverClass.ServerList.Add(serverXlClass);
				}
				ServerXlClass serverXlClass2 = new ServerXlClass();
				string[] array3 = Config.IniReadValue("server" + k, "serverX").Split(',');
				serverXlClass2.SERVER_NAME = array3[0];
				serverXlClass2.ServerId = 20;
				serverXlClass2.ServerZId = int.Parse(array3[4]);
				serverXlClass2.SERVER_IP = array3[2];
				serverXlClass2.SERVER_PORT = array3[3];
				serverClass.ServerList.Add(serverXlClass2);
				ServerList.Add(serverClass);
			}
			SetConfig3();
			SetConfig4();
			加载多开用户();
			Form1.WriteLine(2, "加载配置文件完成");
		}

		public void SetConfig3()
		{
			封IP = ((!(Config.IniReadValue("LoginServer", "封IP") == "")) ? int.Parse(Config.IniReadValue("LoginServer", "封IP")) : 0);
			封地区 = Config.IniReadValue("LoginServer", "封地区");
			解地区 = Config.IniReadValue("LoginServer", "解地区");
			封IP段 = Config.IniReadValue("LoginServer", "封IP段");
			Form1.WriteLine(2, "加载封IP完成");
		}

		public static int GetRandomSeed()
		{
			byte[] array = new byte[4];
			new RNGCryptoServiceProvider().GetBytes(array);
			return BitConverter.ToInt32(array, 0);
		}

		public void 加载多开用户()
		{
			RunMoreClass.Clear();
			DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT    *    FROM    限制IP多开表", "rxjhaccount");
			if (dBToDataTable == null)
			{
				return;
			}
			if (dBToDataTable.Rows.Count == 0)
			{
				Form1.WriteLine(2, "加载多开用户完成----没有数据");
			}
			else
			{
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					RunMoreClass runMoreClass = new RunMoreClass();
					runMoreClass.PID = dBToDataTable.Rows[i]["FLD_PID"].ToString();
					runMoreClass.Time = (DateTime)dBToDataTable.Rows[i]["FLD_TIME"];
					runMoreClass.Number = (int)dBToDataTable.Rows[i]["FLD_NUMBER"];
					if (!RunMoreClass.ContainsKey(runMoreClass.PID))
					{
						RunMoreClass.Add(runMoreClass.PID, runMoreClass);
					}
				}
				Form1.WriteLine(2, "加载多开用户完成    数量:" + dBToDataTable.Rows.Count);
			}
			dBToDataTable.Dispose();
		}

		public static long IpToInt(string ip)
		{
			char[] separator = new char[1] { '.' };
			string[] array = ip.Split(separator);
			return (long.Parse(array[0]) << 24) | (long.Parse(array[1]) << 16) | (long.Parse(array[2]) << 8) | long.Parse(array[3]);
		}

		public void SetConfig4()
		{
			try
			{
				int num = 0;
				if (开启节点 != 1)
				{
					return;
				}
				bNodeServer = new byte[(NodeServer.Count + 1) * 4 + 2];
				bNodeServer[0] = (byte)开启节点;
				foreach (string value in NodeServer.Values)
				{
					long num2;
					try
					{
						num2 = IpToInt(value);
					}
					catch
					{
						try
						{
							num2 = IpToInt(Dns.GetHostEntry(value).AddressList[0].ToString());
							goto end_IL_0068;
						}
						catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[World.SetConfig4] " + exLog.Message); }
						continue;
						end_IL_0068:;
					}
					if (num2 > 0)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(num2), 0, bNodeServer, 2 + num * 4, 4);
						num++;
					}
				}
				Form1.WriteLine(2, "加载节点服务器完成    节点数量:" + NodeServer.Count);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Form1.WriteLine(2, "加载节点服务器出错:" + ex2.Message);
			}
		}

		public static void OpClient(string ServerID, string WorldID, string OpCode)
		{
			if (WorldID == null || WorldID == "" || ServerID == null)
			{
				return;
			}
			foreach (SockClient value in ServerLst.Values)
			{
				if (RxjhClass.IsEquals(value.ServerId, ServerID))
				{
					value.Sendd("OpClient|" + WorldID + "|" + OpCode);
					break;
				}
			}
		}

		public static NetState 得到帐号数据(int wid)
		{
			if (!ConnectLst.TryGetValue(wid, out var value))
			{
				return null;
			}
			return value;
		}

		public static void ProcessSerQueue()
		{
			try
			{
				int num = 0;
				while (num < 200 && Connect.Count > 0)
				{
					num++;
					SevConnClass sevConnClass = (SevConnClass)Connect.Dequeue();
					try
					{
						if (sevConnClass.UserId.IndexOf(' ', sevConnClass.UserId.Length - 1) != -1)
						{
							Form1.WriteLine(1, "用户非法登陆[" + sevConnClass.UserId + "]" + sevConnClass.UserIp);
						}
						else
						{
							if (!查询踢出玩家(sevConnClass.UserId))
							{
								playerS playerS2 = 查询玩家(sevConnClass.UserId);
								if (playerS2 == null)
								{
									continue;
								}
								string smsg = string.Empty;
								int num2 = 查询多开数量(sevConnClass.绑定帐号, out smsg);
								Form1.WriteLine(100, "IP[" + sevConnClass.UserIp + "]  目前多开为：" + num2 + "  允许多开：" + 允许多开数量);
								if (num2 > 允许多开数量)
								{
									bool flag = false;
									if (RunMoreClass.TryGetValue(sevConnClass.绑定帐号, out var value) && DateTime.Now < value.Time && num2 <= value.Number)
									{
										flag = true;
									}
									if (!flag)
									{
										Form1.WriteLine(6, "用户非法多开[" + sevConnClass.UserId + "]" + sevConnClass.绑定帐号 + "其他多开账号：" + smsg);
										switch (多开查询操作)
										{
										case 1:
											RxjhClass.SetUserIdONLINE(playerS2.UserId);
											服务器踢出ID(sevConnClass.ServerID, sevConnClass.WorldID);
											lock (Players)
											{
												Players.Remove(playerS2.UserId);
											}
											playerS2.npcyd.Dispose();
											return;
										case 2:
											lock (Players)
											{
												foreach (playerS item in (IEnumerable<playerS>)Players.Values)
												{
													if (RxjhClass.IsEquals(item.绑定账号, sevConnClass.绑定帐号) && int.Parse(item.离线挂机) == 0)
													{
														RxjhClass.SetUserIdONLINE(playerS2.UserId);
														服务器踢出ID(sevConnClass.ServerID, sevConnClass.WorldID);
														lock (Players)
														{
															Players.Remove(item.UserId);
														}
														item.npcyd.Dispose();
														break;
													}
												}
											}
											playerS2.conn = 0;
											playerS2.ServerID = sevConnClass.ServerID;
											playerS2.WorldID = sevConnClass.WorldID;
											playerS2.绑定账号 = sevConnClass.绑定帐号;
											sevConnClass.Server.Sendd("用户登陆|" + sevConnClass.UserId + "|" + sevConnClass.WorldID + "|不在线|" + playerS2.原服务器IP + "|" + playerS2.原服务器端口 + "|" + playerS2.银币广场服务器IP + "|" + playerS2.银币广场服务器端口 + "|" + playerS2.原服务器序号 + "|" + playerS2.原服务器ID);
											break;
										}
									}
									else
									{
										Form1.WriteLine(6, "白名单用户多开[" + sevConnClass.UserId + "]" + sevConnClass.绑定帐号 + "其他多开账号：" + smsg);
										playerS2.conn = 0;
										playerS2.ServerID = sevConnClass.ServerID;
										playerS2.WorldID = sevConnClass.WorldID;
										playerS2.绑定账号 = sevConnClass.绑定帐号;
										sevConnClass.Server.Sendd("用户登陆|" + sevConnClass.UserId + "|" + sevConnClass.WorldID + "|不在线|" + playerS2.原服务器IP + "|" + playerS2.原服务器端口 + "|" + playerS2.银币广场服务器IP + "|" + playerS2.银币广场服务器端口 + "|" + playerS2.原服务器序号 + "|" + playerS2.原服务器ID);
									}
								}
								else
								{
									playerS2.conn = 0;
									playerS2.ServerID = sevConnClass.ServerID;
									playerS2.WorldID = sevConnClass.WorldID;
									playerS2.绑定账号 = sevConnClass.绑定帐号;
									sevConnClass.Server.Sendd("用户登陆|" + sevConnClass.UserId + "|" + sevConnClass.WorldID + "|不在线|" + playerS2.原服务器IP + "|" + playerS2.原服务器端口 + "|" + playerS2.银币广场服务器IP + "|" + playerS2.银币广场服务器端口 + "|" + playerS2.原服务器序号 + "|" + playerS2.原服务器ID);
								}
								continue;
							}
							lock (Players)
							{
								Players.Remove(sevConnClass.UserId);
							}
							服务器踢出ID(sevConnClass.ServerID, sevConnClass.WorldID);
						}
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "ProcessSerQueue()出错    " + ex.Message);
					}
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[World.ProcessSerQueue] " + exLog.Message); }
		}

		public static int 查询多开数量(string UserNip, out string smsg)
		{
			smsg = "";
			if (自动查询多开 == 0)
			{
				return 0;
			}
			int num = 0;
			foreach (playerS item in (IEnumerable<playerS>)Players.Values)
			{
				if (item != null && RxjhClass.IsEquals(item.绑定账号, UserNip) && item.离线挂机 == "0")
				{
					smsg += item.UserId;
					smsg += "        ";
					num++;
				}
			}
			smsg += UserNip;
			return num;
		}

		public static void Process狮子吼Queue()
		{
			if (狮子吼List.Count <= 0)
			{
				return;
			}
			狮子吼Class 狮子吼Class2 = (狮子吼Class)狮子吼List.Dequeue();
			foreach (SockClient value in ServerLst.Values)
			{
				value.Sendd("狮子吼|OK|" + 狮子吼Class2.FLD_INDEX + "|" + 狮子吼Class2.UserName + "|" + 狮子吼Class2.TxtId + "|" + 狮子吼Class2.Txt + "|" + 狮子吼Class2.线Id + "|" + 狮子吼Class2.Map + "|" + 狮子吼Class2.样式);
			}
		}

		public static void 发送传音消息(string 人物全服ID, string name, string toname, string msg, int msgType, string stringHex)
		{
			foreach (SockClient value in ServerLst.Values)
			{
				value.Sendd("传音消息|" + 人物全服ID + "|" + name + "|" + toname + "|" + msg + "|" + msgType + "|" + stringHex);
			}
		}

		public static void 发送帮派消息(string 帮派名字, string stringHex)
		{
			foreach (SockClient value in ServerLst.Values)
			{
				value.Sendd("帮派消息|" + 帮派名字 + "|" + stringHex);
			}
		}

		public static void 发送同盟消息(string 帮派名字, string username, string msg, string 服务器组)
		{
			foreach (SockClient value in ServerLst.Values)
			{
				value.Sendd("同盟聊天|OK|" + 帮派名字 + "|" + username + "|" + msg + "|" + int.Parse(服务器组));
			}
		}

		public static void 发送活动消息(string 帮派名字, string username, string msg, string 服务器组)
		{
			foreach (SockClient value in ServerLst.Values)
			{
				value.Sendd("活动开启|势力战|" + 帮派名字 + "|" + username + "|" + msg + "|" + int.Parse(服务器组));
			}
		}

		public static void 端口更换通知()
		{
			if (WGServer.clients == null)
			{
				return;
			}
			foreach (WGSockClient client in WGServer.clients)
			{
				client.Sendd("更新服务器端口|" + 游戏登陆服务器端口1);
			}
		}

		public static void 端口更换通知(string serverid)
		{
			if (WGServer.clients == null)
			{
				return;
			}
			foreach (WGHandler client in WGServer.clients)
			{
				if (RxjhClass.IsEquals(client.ServerId, serverid))
				{
					client.Sendd("更新服务器端口|" + 游戏登陆服务器端口1);
				}
			}
		}

		public static int 玩家换线通知(string Userid)
		{
			int result = 0;
			lock (Players)
			{
				foreach (playerS item in (IEnumerable<playerS>)Players.Values)
				{
					if (RxjhClass.IsEquals(item.UserId, Userid) && item.conn == 0)
					{
						item.换线();
						return int.Parse(item.WorldID);
					}
				}
				return result;
			}
		}

		public static int 玩家换线完成(string Userid)
		{
			int result = 0;
			lock (Players)
			{
				foreach (playerS item in (IEnumerable<playerS>)Players.Values)
				{
					if (RxjhClass.IsEquals(item.UserId, Userid) && item.conn == 0)
					{
						item.换线中 = 0;
						return int.Parse(item.WorldID);
					}
				}
				return result;
			}
		}

		public static void ProcessDisposedQueue()
		{
			try
			{
				int num = 0;
				while (num < 200 && m_Disposed.Count > 0)
				{
					num++;
					NetState netState = (NetState)m_Disposed.Dequeue();
					try
					{
						netState.delWorldIdd();
					}
					catch (Exception ex)
					{
						Form1.WriteLine(1, "ProcessDisposedQueue()出错    " + ex.Message);
					}
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[World.ProcessDisposedQueue] " + exLog.Message); }
		}

		public static bool 登录玩家(string Userid)
		{
			try
			{
				if (查询玩家(Userid) == null)
				{
					playerS playerS2 = new playerS();
					playerS2.UserId = Userid;
					playerS2.conn = 1;
					lock (Players)
					{
						Players.Add(Userid, playerS2);
					}
				}
				if (查询账号总表(Userid) == null)
				{
					playerS playerS3 = new playerS();
					playerS3.UserId = Userid;
					playerS3.conn = 1;
					lock (PlayersTemp)
					{
						PlayersTemp.Add(Userid, playerS3);
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "World.登录玩家(id)    错误" + ex.Message);
				return false;
			}
		}

		public static void 查询封号()
		{
			RxjhClass.SetUserIdZT();
		}

		public static void 登出玩家(string Userid)
		{
			if (查询玩家(Userid) != null)
			{
				RxjhClass.SetUserIdONLINE(Userid);
				lock (Players)
				{
					Players.Remove(Userid);
				}
			}
		}

		public static playerS 查询玩家(string Userid)
		{
			lock (Players)
			{
				if (Players.TryGetValue(Userid, out var value))
				{
					return value;
				}
			}
			return null;
		}

		public static playerS 查询账号总表(string Userid)
		{
			lock (PlayersTemp)
			{
				if (PlayersTemp.TryGetValue(Userid, out var value))
				{
					return value;
				}
			}
			return null;
		}

		public static bool 查询踢出玩家(string Userid)
		{
			lock (Players)
			{
				foreach (playerS item in (IEnumerable<playerS>)Players.Values)
				{
					if (RxjhClass.IsEquals(item.UserId, Userid) && item.conn == 0)
					{
						服务器踢出ID(item.ServerID, item.WorldID);
						if (string.Empty != Userid)
						{
							Players.Remove(Userid);
						}
						return true;
					}
				}
			}
			return false;
		}

		public static bool LOGIN踢出玩家(string Userid)
		{
			foreach (playerS item in (IEnumerable<playerS>)Players.Values)
			{
				if (RxjhClass.IsEquals(item.UserId, Userid))
				{
					item.LoginOut = true;
					return true;
				}
			}
			return false;
		}

		public static int 在线人数(string serverid)
		{
			int num = 0;
			foreach (playerS value in Players.Values)
			{
				if (value.ServerID == serverid)
				{
					num++;
				}
			}
			return num;
		}

		public static void 服务器断开(string ServerID)
		{
			try
			{
				if (Players == null)
				{
					return;
				}
				ArrayList arrayList = new ArrayList();
				foreach (playerS item in (IEnumerable<playerS>)Players.Values)
				{
					if (RxjhClass.IsEquals(item.ServerID, ServerID))
					{
						arrayList.Add(item);
					}
				}
				foreach (playerS item2 in arrayList)
				{
					RxjhClass.SetUserIdONLINE(item2.UserId);
					if (item2.npcyd != null)
					{
						item2.npcyd.Dispose();
					}
					Players.Remove(item2.UserId);
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[World.服务器断开] " + exLog.Message); }
		}

		public static SockClient 查询服务器(string serverid)
		{
			foreach (SockClient value in ServerLst.Values)
			{
				if (RxjhClass.IsEquals(value.ServerId, serverid))
				{
					return value;
				}
			}
			return null;
		}

		public static void 踢出非本线ID(string uid)
		{
			try
			{
				foreach (SockClient value in ServerLst.Values)
				{
					value.Sendd("用户踢出ID|" + uid);
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[World.踢出非本线ID] " + exLog.Message); }
		}

		public static void 服务器踢出ID(string serverid, string userid)
		{
			try
			{
				if (userid == null || userid == "" || serverid == null)
				{
					return;
				}
				foreach (SockClient value in ServerLst.Values)
				{
					if (RxjhClass.IsEquals(value.ServerId, serverid))
					{
						value.Sendd("用户踢出|" + userid);
						break;
					}
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[World.服务器踢出ID] " + exLog.Message); }
		}

		public static void 加入限制用户(string serverid, string worldid, int type, int value)
		{
			try
			{
				if (worldid == null || worldid == "" || !(serverid != string.Empty))
				{
					return;
				}
				foreach (SockClient value2 in ServerLst.Values)
				{
					if (RxjhClass.IsEquals(value2.ServerId, serverid))
					{
						value2.Sendd("限制用户|" + worldid + "|" + type + "|" + value);
						break;
					}
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[World.加入限制用户] " + exLog.Message); }
		}

		public static void 复查用户登陆(string ServerID, Dictionary<string, playerS> Players)
		{
			try
			{
				new Dictionary<string, playerS>();
				Dictionary<string, playerS> dictionary = new Dictionary<string, playerS>();
				new Dictionary<string, playerS>();
				List<playerS> list = new List<playerS>();
				foreach (playerS value2 in Players.Values)
				{
					string sqlCommand = "UPDATE   TBL_ACCOUNT   SET   FLD_ONLINE=1   where   FLD_ID='" + value2.UserId + "'";
					DBA.ExeSqlCommand(sqlCommand);
					playerS value;
					if (!World.Players.ContainsKey(value2.UserId))
					{
						lock (World.Players)
						{
							World.Players.Add(value2.UserId, value2);
						}
					}
					else if (World.Players.TryGetValue(value2.UserId, out value) && !(value.UserIp == "127.0.0.1") && !(value2.UserIp == "127.0.0.1") && !(value.UserIp == Hasher.GetIP()) && !(value2.UserIp == Hasher.GetIP()) && !(value.UserId == "") && !(value2.UserId == "") && value.ServerID != value2.ServerID)
					{
						if (value.UserId != "")
						{
							list.Add(value);
						}
						if (value2.UserId != "")
						{
							list.Add(value2);
						}
						Form1.WriteLine(6, "同进在线  ID：[" + value.UserId + "]  IP:[" + value.UserIp + "]  ServerID:[" + value.ServerID + "]  和  [" + value2.UserId + "]  IP:[" + value2.UserIp + "]  ServerID:[" + value2.ServerID + "]");
					}
				}
				lock (World.Players)
				{
					foreach (playerS value3 in World.Players.Values)
					{
						if (value3.ServerID == ServerID && !Players.ContainsKey(value3.UserId) && value3.conn == 0)
						{
							dictionary.Add(value3.UserId, value3);
						}
					}
				}
				foreach (playerS value4 in dictionary.Values)
				{
					lock (World.Players)
					{
						World.Players.Remove(value4.UserId);
					}
				}
				foreach (playerS item in list)
				{
					服务器踢出ID(item.ServerID, item.WorldID);
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[World.复查用户登陆] " + exLog.Message); }
		}
	}
}
