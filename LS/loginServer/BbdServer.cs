using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;

namespace loginServer
{
	public class BbdServer
	{
		public static ArrayList clients = new ArrayList();

		private IPAddress address;

		private AddressFamily addressFamily;

		private string ip;

		private Socket listenSocket;

		private int port;

		public BbdServer(string i, int pt)
		{
			ip = i;
			port = pt;
			IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Any, port);
			addressFamily = iPEndPoint.Address.AddressFamily;
			address = iPEndPoint.Address;
		}

		public void Dispose()
		{
			while (clients.Count > 0)
			{
				((SockClient)clients[0]).Dispose();
			}
			try
			{
				listenSocket.Shutdown(SocketShutdown.Both);
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[BbdServer.Dispose] " + exLog.Message); }
			if (listenSocket != null)
			{
				listenSocket.Close();
			}
		}

		public virtual void OnAccept(IAsyncResult ar)
		{
			try
			{
				Socket socket = listenSocket.EndAccept(ar);
				if (socket != null)
				{
					ATPlayerHandler aTPlayerHandler = new ATPlayerHandler(socket, RemoveClient);
					lock (clients.SyncRoot)
					{
						clients.Add(aTPlayerHandler);
					}
					aTPlayerHandler.Start();
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[BbdServer.OnAccept] " + exLog.Message); }
			try
			{
				listenSocket.BeginAccept(OnAccept, listenSocket);
			}
			catch
			{
				Dispose();
			}
		}

		public void RemoveClient(ATSockClient client)
		{
			lock (clients.SyncRoot)
			{
				clients.Remove(client);
			}
		}

		public bool Start()
		{
			try
			{
				listenSocket = new Socket(addressFamily, SocketType.Stream, ProtocolType.Tcp);
				listenSocket.UseOnlyOverlappedIO = true;
				listenSocket.LingerState.Enabled = false;
				listenSocket.ExclusiveAddressUse = false;
				listenSocket.Bind(new IPEndPoint(IPAddress.Any, port));
				Form1.WriteLine(3, "开始监听端口:" + port + " 地址:" + address.ToString());
				listenSocket.Listen(1000);
				listenSocket.BeginAccept(OnAccept, listenSocket);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Failled to list on port {0}\n{1}", port, ex.Message);
				listenSocket = null;
				return false;
			}
			return true;
		}
	}
}
