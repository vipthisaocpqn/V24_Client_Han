using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;

namespace RxjhServer.bbg;

public class AuthServer
{
	public static ArrayList clients;

	private string string_0;

	private Socket socket_0;

	private int int_0;

	public int totalReceive;

	public int totalSend;

	[CompilerGenerated]
	private MessageeDelegaterE messageeDelegaterE_0;

	public event MessageeDelegaterE OnSockMessage
	{
		[CompilerGenerated]
		add
		{
			MessageeDelegaterE messageeDelegaterE = messageeDelegaterE_0;
			MessageeDelegaterE messageeDelegaterE2;
			do
			{
				messageeDelegaterE2 = messageeDelegaterE;
				MessageeDelegaterE value2 = (MessageeDelegaterE)Delegate.Combine(messageeDelegaterE2, value);
				messageeDelegaterE = Interlocked.CompareExchange(ref messageeDelegaterE_0, value2, messageeDelegaterE2);
			}
			while ((object)messageeDelegaterE != messageeDelegaterE2);
		}
		[CompilerGenerated]
		remove
		{
			MessageeDelegaterE messageeDelegaterE = messageeDelegaterE_0;
			MessageeDelegaterE messageeDelegaterE2;
			do
			{
				messageeDelegaterE2 = messageeDelegaterE;
				MessageeDelegaterE value2 = (MessageeDelegaterE)Delegate.Remove(messageeDelegaterE2, value);
				messageeDelegaterE = Interlocked.CompareExchange(ref messageeDelegaterE_0, value2, messageeDelegaterE2);
			}
			while ((object)messageeDelegaterE != messageeDelegaterE2);
		}
	}

	public AuthServer(string i, int pt)
	{
		totalSend = 0;
		totalReceive = 0;
		string_0 = i;
		int_0 = pt;
		Start();
	}

	public void CloseServer()
	{
		socket_0.Close();
	}

	public void Dispose()
	{
		while (clients.Count > 0)
		{
			((SockClienT)clients[0]).Dispose();
		}
		try
		{
			socket_0.Shutdown(SocketShutdown.Both);
		}
		catch
		{
		}
		if (socket_0 != null)
		{
			socket_0.Close();
		}
	}

	public virtual void OnAccept(IAsyncResult ar)
	{
		try
		{
			Socket socket = socket_0.EndAccept(ar);
			if (socket != null)
			{
				ClientConnection clientConnection = new ClientConnection(socket, RemoveClient);
				clients.Add(clientConnection);
				clientConnection.OnSockMessage += method_0;
				clientConnection.Start();
			}
		}
		catch (Exception arg)
		{
			Console.WriteLine("{0}", arg);
		}
		try
		{
			socket_0.BeginAccept(OnAccept, socket_0);
		}
		catch
		{
			Dispose();
		}
	}

	public void RemoveClient(SockClienT client)
	{
		using (new Lock(clients, "RemoveClient"))
		{
			clients.Remove(client);
		}
	}

	public bool Start()
	{
		try
		{
			socket_0 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			socket_0.Bind(new IPEndPoint(IPAddress.Any, int_0));
			Form1.WriteLine(1, "Kết nối port Bách Bảo Các " + int_0 + " IP " + string_0.ToString());
			socket_0.Listen(10);
			socket_0.BeginAccept(OnAccept, socket_0);
		}
		catch (Exception ex)
		{
			Console.WriteLine("Failled to list on port {0}\n{1}", int_0, ex.Message);
			Form1.WriteLine(1, "监听百宝端口出错 " + int_0 + "   " + ex.Message);
			socket_0 = null;
			return false;
		}
		return true;
	}

	private void method_0(object object_0, SockClienT sockClienT_0)
	{
		method_1(object_0, sockClienT_0);
	}

	private void method_1(object object_0, SockClienT sockClienT_0)
	{
		if (messageeDelegaterE_0 != null)
		{
			messageeDelegaterE_0(object_0, sockClienT_0);
		}
	}

	static AuthServer()
	{
		clients = new ArrayList();
	}
}
