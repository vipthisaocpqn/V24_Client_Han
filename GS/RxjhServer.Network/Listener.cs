using System;
using System.Collections;
using System.Net;
using HPSocket;
using HPSocket.Tcp;

namespace RxjhServer.Network;

public class Listener
{
	private AppState appState = AppState.Stoped;

	public TcpServer Server = new TcpServer();

	private bool m_Disposed;

	private void SetServerState()
	{
		Server.OnPrepareListen += OnPrepareListen;
		Server.OnAccept += OnAccept;
		Server.OnSend += OnSend;
		Server.OnReceive += OnReceive;
		Server.OnClose += OnClose;
		Server.OnShutdown += OnShutdown;
		Server.SocketBufferSize = 8192u;
		Server.FreeBufferObjPool = 1600u;
		Server.FreeBufferObjHold = 3u;
		SetAppState(AppState.Stoped);
	}

	public Listener(ushort port)
	{
		try
		{
			m_Disposed = false;
			SetServerState();
			Start(port);
		}
		catch (Exception ex)
		{
			SetAppState(AppState.Error);
			AddMsg(ex.Message, 1);
		}
	}

	private void Start(ushort port)
	{
		try
		{
			SetAppState(AppState.Starting);
			Server.Address = "0.0.0.0";
			Server.Port = port;
			Server.SendPolicy = ((World.MainServer == 1) ? SendPolicy.Safe : SendPolicy.Direct);
			if (Server.Start())
			{
				World.主Socket = true;
				World.游戏服务器端口2 = port;
				AddMsg(string.Format("Kết nối port {0}:{1}", "0.0.0.0", port), 1);
				World.conn.发送("更新服务器端口|" + World.IDMayChu + "|" + port);
				SetAppState(AppState.Started);
				return;
			}
			SetAppState(AppState.Stoped);
			throw new Exception(string.Format("监听端口失败 -> {0}({1})", Server.ErrorMessage, Server.ErrorCode, 1));
		}
		catch (Exception ex)
		{
			AddMsg(ex.Message, 1);
		}
	}

	public void Stop()
	{
		try
		{
			SetAppState(AppState.Stoping);
			World.主Socket = false;
			if (!m_Disposed)
			{
				if (Server.Stop())
				{
					SetAppState(AppState.Stoped);
					m_Disposed = true;
				}
				else
				{
					AddMsg("停止通信服务出错1", 1);
				}
			}
		}
		catch (Exception ex)
		{
			AddMsg("停止通信服务出错2 " + ex.Message, 1);
		}
	}

	public void Dispose()
	{
		try
		{
			Server.Stop();
			Server.Dispose();
		}
		catch (Exception ex)
		{
			AddMsg("终止通信服务出错3" + ex.Message, 1);
		}
	}

	private HandleResult OnShutdown(IServer sender)
	{
		AddMsg("停止通信组件服务4", 3);
		return HandleResult.Ok;
	}

	private void Disconnect(IntPtr connId)
	{
		try
		{
			if (!Server.Disconnect(connId))
			{
				throw new Exception("IP黑名单断开连接({connId}) 错误");
			}
			AddMsg($"$({connId}) 断开连接", 3);
		}
		catch (Exception ex)
		{
			AddMsg(ex.Message, 1);
		}
	}

	private HandleResult OnPrepareListen(IServer sender, IntPtr listen)
	{
		return HandleResult.Ok;
	}

	private static long IpToInt(string ip)
	{
		char[] separator = new char[1] { '.' };
		string[] array = ip.Split(separator);
		return (long.Parse(array[0]) << 24) | (long.Parse(array[1]) << 16) | (long.Parse(array[2]) << 8) | long.Parse(array[3]);
	}

	private HandleResult OnAccept(IServer sender, IntPtr connId, IntPtr pClient)
	{
		try
		{
			if (Server.GetRemoteAddress(connId, out var ip, out var port))
			{
				if (World.BatKetNoiNhanh && !ConnInfo.Check(ip, port))
				{
					ConnInfo.Add(new ConnInfo
					{
						Ip = ip,
						Port = port,
						Time = DateTime.Now,
						Kill = true
					});
					Form1.WriteLine(1, $"限制连接ip={ip} port={port}");
					return HandleResult.Error;
				}
				if (World.ChanIP)
				{
					IPAddress iPAddress = new IPAddress((uint)IPAddress.HostToNetworkOrder((int)IpToInt(ip)));
					if (World.BipList.Contains(iPAddress) && World.NgatKetNoi)
					{
						Disconnect(connId);
					}
					DateTime value = DateTime.Now;
					int num = 0;
					foreach (NetState value2 in World.list.Values)
					{
						if (value2.ToString() == iPAddress.ToString())
						{
							value = value2.Ljtime;
							num++;
						}
					}
					if (num >= World.SoKetNoiToiDaCuaCongDangNhapGame)
					{
						if ((int)DateTime.Now.Subtract(value).TotalMilliseconds < World.ThoiGianKetNoiToiDaCuaCongDangNhapGame)
						{
							Form1.WriteLine(1, "2到达IP最大连接数" + iPAddress.ToString());
							if (World.ThemVaoDanhSachLoc && !World.BipList.Contains(iPAddress))
							{
								World.BipList.Add(iPAddress);
							}
							Disconnect(connId);
							try
							{
								Queue queue = Queue.Synchronized(new Queue());
								foreach (NetState value3 in World.list.Values)
								{
									if (value3.ToString() == iPAddress.ToString())
									{
										queue.Enqueue(value3);
									}
								}
								while (queue.Count > 0)
								{
									((NetState)queue.Dequeue()).Dispose();
								}
							}
							catch
							{
								Form1.WriteLine(1, "2到达IP最大连接数" + iPAddress.ToString());
							}
						}
					}
					else
					{
						ClientInfo clientInfo = SetClientData(connId, ip, port);
						if (Server.SetExtra(connId, clientInfo))
						{
							new NetState(clientInfo).Start();
						}
						else
						{
							AddMsg($" > [{connId},OnAccept] -> SetConnectionExtra(connId, ci) Error", 1);
						}
					}
				}
				else
				{
					ClientInfo clientInfo2 = SetClientData(connId, ip, port);
					if (Server.SetExtra(connId, clientInfo2))
					{
						new NetState(clientInfo2).Start();
					}
					else
					{
						AddMsg($" > [{connId},OnAccept] -> SetConnectionExtra(connId, ci) Error", 1);
					}
				}
				ConnInfo.Add(new ConnInfo
				{
					Ip = ip,
					Port = port,
					Time = DateTime.Now,
					Kill = false
				});
			}
			else
			{
				AddMsg($" > [{connId},OnAccept] -> GetRemoteAddress(connId, ref ip, ref port) Error", 1);
			}
		}
		catch (Exception)
		{
			AddMsg($" > [{connId},OnAccept] -> OnAccept Error", 1);
		}
		return HandleResult.Ok;
	}

	public NetState 生成一个假人连接()
	{
		NetState netState = null;
		IntPtr connId = new IntPtr(CreateIdService.GetUserConnId());
		int num = RNG.Next(45000, 65000);
		ClientInfo ci = SetClientData(connId, "127.0.0.1", (ushort)num);
		netState = new NetState(ci);
		netState.版本验证 = true;
		netState.Start();
		return netState;
	}

	private ClientInfo SetClientData(IntPtr connId, string ip, ushort port)
	{
		try
		{
			return new ClientInfo
			{
				ConnId = connId,
				IpAddress = ip,
				Port = port,
				Server = Server,
				WorldId = addWorldIdd()
			};
		}
		catch
		{
		}
		return null;
	}

	private int addWorldIdd()
	{
		for (int i = 300; i < 10000; i++)
		{
			if (!World.list.TryGetValue(i, out var _))
			{
				return i;
			}
		}
		return 0;
	}

	private HandleResult OnSend(IServer sender, IntPtr connId, byte[] bytes)
	{
		World.发送速度 += bytes.Length;
		// V25 socket-level evidence.  OnSend is the last callback before the
		// buffer leaves HPSocket, so record both the frame header's declared size
		// and the buffer length received by this callback.  This is deliberately
		// separate from GS2C: a 8192-byte callback can be a transport chunk (or a
		// genuinely truncated frame), and the old log could not distinguish them.
		LogV25SocketSend(connId, bytes);
		// Wire trace — packet THỰC đi xuống socket (sau mọi serializer) — debug vào game
		if (World.LogPak == 1 && bytes != null && bytes.Length >= 10 && bytes[0] == 0xAA && bytes[1] == 0x55)
		{
			try
			{
				ushort cmd = BitConverter.ToUInt16(bytes, 8);
				if (World.V25HighFrequencyTrace == 1 || !IsV25HighFrequencyOpcode(cmd))
				{
					Form1.WriteLine(7, "GS2C|CONN=" + connId.ToInt32() + "|CMD=0x" + cmd.ToString("X4") + "|LEN=" + bytes.Length + "|" + RxjhServer.HelperTools.Converter.ToString(bytes));
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "[GS2C TRACE ERROR] " + ex2.Message);
			}
		}
		return HandleResult.Ok;
	}

	private static string V25SocketHexPrefix(byte[] data, int maxBytes)
	{
		if (data == null || data.Length == 0)
		{
			return "";
		}
		int count = Math.Min(maxBytes, data.Length);
		byte[] prefix = new byte[count];
		Buffer.BlockCopy(data, 0, prefix, 0, count);
		return RxjhServer.HelperTools.Converter.ToString(prefix);
	}

	private static bool IsV25HighFrequencyOpcode(int op)
	{
		return op == 0x000A || op == 0x000C || op == 0x0069 || op == 0x0074 || op == 0x00C0;
	}

	private void LogV25SocketSend(IntPtr connId, byte[] bytes)
	{
		if (World.LogPak != 1 || bytes == null || bytes.Length < 2 || bytes[0] != 0xAA || bytes[1] != 0x55)
		{
			return;
		}
		try
		{
			// There are two confirmed envelope writers in the V25 compatibility
			// path.  The native/raw writer stores the body length as BE at [2..3]
			// (for example 00 08 for the valid 14-byte 0x00E0 frame), while the
			// legacy builder stores it as LE (20 00 for a 38-byte 0x0091 frame).
			// Reading only with BitConverter (LE on Windows) made valid BE frames
			// appear as 2048/sizeMatch=0 and sent the investigation in the wrong
			// direction.  Record both interpretations and select the one matching
			// the actual envelope size.
			int declaredBE = bytes.Length >= 4 ? ((bytes[2] << 8) | bytes[3]) : -1;
			int declaredLE = bytes.Length >= 4 ? BitConverter.ToUInt16(bytes, 2) : -1;
			bool sizeMatchBE = declaredBE >= 0 && declaredBE + 6 == bytes.Length;
			bool sizeMatchLE = declaredLE >= 0 && declaredLE + 6 == bytes.Length;
			string lengthEncoding = sizeMatchBE ? "BE" : (sizeMatchLE ? "LE" : "UNKNOWN");
			int declaredBody = sizeMatchBE ? declaredBE : (sizeMatchLE ? declaredLE : declaredBE);
			int declaredTotal = declaredBody >= 0 ? declaredBody + 6 : -1;
			int op = bytes.Length >= 10 ? BitConverter.ToUInt16(bytes, 8) : -1;
			if (World.V25HighFrequencyTrace != 1 && IsV25HighFrequencyOpcode(op))
			{
				return;
			}
			bool tail55aa = bytes.Length >= 2 && bytes[bytes.Length - 2] == 0x55 && bytes[bytes.Length - 1] == 0xAA;
			bool sizeMatch = sizeMatchBE || sizeMatchLE;
			// Keep complete evidence for the two initialization frames most likely
			// to exceed the socket buffer; other frames retain a bounded tail dump.
			bool fullEvidence = op == 0x0212 || op == 0x00A0 || op == 0x0071;
			string tail = V25SocketHexPrefix(bytes.Length > 64 ?
				SubArray(bytes, Math.Max(0, bytes.Length - 64), Math.Min(64, bytes.Length)) : bytes, 64);
			Form1.WriteLine(7, "V25SOCKET|conn=" + connId.ToInt32() + "|op=0x" + (op >= 0 ? op.ToString("X4") : "????") +
				"|bytesLen=" + bytes.Length + "|declaredBody=" + declaredBody + "|declaredTotal=" + declaredTotal +
				"|declaredBE=" + declaredBE + "|declaredLE=" + declaredLE + "|lengthEncoding=" + lengthEncoding +
				"|sizeMatchBE=" + (sizeMatchBE ? "1" : "0") + "|sizeMatchLE=" + (sizeMatchLE ? "1" : "0") +
				"|tail55AA=" + (tail55aa ? "1" : "0") + "|sizeMatch=" + (sizeMatch ? "1" : "0") +
				"|head=" + V25SocketHexPrefix(bytes, 64) + "|tail=" + tail +
				"|fullHex=" + (fullEvidence && bytes.Length <= 65536 ? RxjhServer.HelperTools.Converter.ToString(bytes) : ""));
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25SOCKET_ERROR|conn=" + connId.ToInt32() + "|message=" + ex.Message);
		}
	}

	private static byte[] SubArray(byte[] source, int offset, int count)
	{
		if (source == null || count <= 0 || offset < 0 || offset >= source.Length)
		{
			return Array.Empty<byte>();
		}
		count = Math.Min(count, source.Length - offset);
		byte[] result = new byte[count];
		Buffer.BlockCopy(source, offset, result, 0, count);
		return result;
	}

	private HandleResult OnReceive(IServer sender, IntPtr connId, byte[] bytes)
	{
		try
		{
			ClientInfo extra = Server.GetExtra<ClientInfo>(connId);
			if (extra != null)
			{
				int num = bytes.Length;
				if (num <= 0)
				{
					return HandleResult.Error;
				}
				World.接收速度 += num;
				using (new Lock(extra.Client.m_Buffer, "this.m_Buffer"))
				{
					extra.Client.m_Buffer.Enqueue(bytes, 0, num);
				}
				extra.Client.HandleReceive(extra.Client);
			}
			return HandleResult.Ok;
		}
		catch (Exception)
		{
			return HandleResult.Error;
		}
	}

	private HandleResult OnClose(IServer sender, IntPtr connId, SocketOperation enOperation, int errorCode)
	{
		int num = 0;
		try
		{
			ClientInfo extra = Server.GetExtra<ClientInfo>(connId);
			if (extra != null)
			{
				num = 1;
				extra.Client.logout(enOperation, errorCode);
				num = 2;
			}
			if (errorCode == 0)
			{
				AddMsg($"[断开 连接ID:{connId} ExceStep:{num}]", 1);
			}
			else
			{
				AddMsg($"[断开 连接ID:{connId} ExceStep:{num}] -> OP:{enOperation},CODE:{errorCode}", 3);
			}
			num = 3;
			if (!Server.SetExtra(connId, null))
			{
				num = 4;
				AddMsg($"[断开错误:SetConnectionExtra({connId}, null) fail ExceStep:{num}] -> OP:{enOperation},CODE:{errorCode}", 3);
			}
		}
		catch (Exception ex)
		{
			AddMsg("断开错误 连接ID:" + connId + " OP:" + enOperation.ToString() + " CODE:" + errorCode + " ExceStep:" + num + " ExceptionMsg:" + ex.Message, 3);
		}
		return HandleResult.Ok;
	}

	private void SetAppState(AppState state)
	{
		appState = state;
		World.SocketState = appState.ToString();
	}

	private void AddMsg(string msg, int type)
	{
		Form1.WriteLine(type, msg);
	}
}
