using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Timers;
using loginServer.HelperTools;

namespace loginServer
{
	public class AtServerConnect
	{
		private int Atport;

		private Socket listenSocket;

		private System.Timers.Timer 自动连接;

		public byte[] g_cur_key = new byte[8] { 54, 50, 51, 203, 80, 71, 40, 233 };

		public AtServerConnect(int port)
		{
			Atport = port;
			自动连接 = new System.Timers.Timer(5000.0);
			自动连接.Elapsed += 自动连接事件;
			自动连接.AutoReset = true;
			自动连接.Enabled = true;
		}

		private void Decrypta(ref byte[] buff)
		{
			byte b = 0;
			for (int i = 0; i < buff.Length - 7; i++)
			{
				buff[5 + i] = (byte)(buff[5 + i] ^ g_cur_key[i % 8] ^ b);
				b = buff[5 + i];
			}
		}

		private void ConnectCallback(IAsyncResult ar)
		{
			try
			{
				((Socket)ar.AsyncState).EndConnect(ar);
				try
				{
					Form1.WriteLine(2, "攻击伺服器连接成功 IP " + World.游戏服务器IP.ToString() + " 端口 " + Atport);
					Thread.Sleep(10);
					byte[] buff = Converter.hexStringToByte("AA551A002C0114200C00CF070000A102000024010000000000000000000055AA");
					if (World.是否加密 == 1)
					{
						Decrypta(ref buff);
					}
					Send(buff, buff.Length);
					Thread.Sleep(10);
					byte[] bytes = Encoding.Default.GetBytes("ATport" + new Random(World.GetRandomSeed()).Next(13000, 65535));
					byte[] buff2 = Converter.hexStringToByte("AA557200000001006400000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000005D1201003139322E3136382E302E32353400000035304535343945414142464400000000000000000000000055AA");
					Buffer.BlockCopy(bytes, 0, buff2, 10, bytes.Length);
					if (World.是否加密 == 1)
					{
						Decrypta(ref buff2);
					}
					Send(buff2, buff2.Length);
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "攻击伺服器ConnectCallback出错：" + ex.Message);
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "攻击伺服器连接出错：" + ex2.Message);
			}
		}

		public void OnSended2(IAsyncResult ar)
		{
			try
			{
				listenSocket.EndSend(ar);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "攻击伺服器发送出错2：" + ex.Message);
			}
		}

		public virtual void Send(byte[] toSendBuff, int len)
		{
			try
			{
				listenSocket.BeginSend(toSendBuff, 0, len, SocketFlags.None, OnSended2, this);
			}
			catch (SocketException ex)
			{
				Form1.WriteLine(1, "攻击伺服器发送出错SocketException：" + ex.Message);
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "攻击伺服器发送出错Exception：" + ex2.Message);
			}
		}

		public void Sestup(int Port)
		{
			try
			{
				IPEndPoint remoteEP = new IPEndPoint(IPAddress.Parse(World.游戏服务器IP), Port);
				listenSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				listenSocket.UseOnlyOverlappedIO = true;
				listenSocket.LingerState.Enabled = false;
				listenSocket.ExclusiveAddressUse = false;
				listenSocket.BeginConnect(remoteEP, ConnectCallback, listenSocket);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "连接攻击伺服器出错    IP  " + World.游戏服务器IP.ToString() + "  " + ex.Message);
			}
		}

		private void 自动连接事件(object sender, ElapsedEventArgs e)
		{
			if (listenSocket != null && !listenSocket.Connected)
			{
				Sestup(Atport);
			}
		}
	}
}
