using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace RxjhServer.bbg;

public class SockClienT
{
	public Socket clientSocket;

	private byte[] byte_0;

	private bool bool_0;

	private MemoryStream memoryStream_0;

	private RemoveClientDelegateE removeClientDelegateE_0;

	[CompilerGenerated]
	private MessageeDelegaterE messageeDelegaterE_0;

	public bool Disposed => bool_0;

	public IPAddress IP
	{
		get
		{
			try
			{
				if (bool_0)
				{
					return null;
				}
				return ((IPEndPoint)clientSocket.RemoteEndPoint).Address;
			}
			catch
			{
				Dispose();
			}
			return null;
		}
	}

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

	public SockClienT(Socket from, RemoveClientDelegateE rftsl)
	{
		byte_0 = new byte[1500];
		bool_0 = false;
		memoryStream_0 = new MemoryStream();
		removeClientDelegateE_0 = rftsl;
		clientSocket = from;
	}

	public void Dispose()
	{
		if (bool_0)
		{
			return;
		}
		bool_0 = true;
		try
		{
			if (removeClientDelegateE_0 != null)
			{
				removeClientDelegateE_0(this);
			}
			clientSocket.Shutdown(SocketShutdown.Both);
		}
		catch
		{
		}
		if (clientSocket != null)
		{
			clientSocket.Close();
		}
		clientSocket = null;
	}

	public virtual void OnReceiveData(IAsyncResult ar)
	{
		try
		{
			if (!bool_0)
			{
				int num = clientSocket.EndReceive(ar);
				if (num <= 0)
				{
					Dispose();
					return;
				}
				ProcessDataReceived(byte_0, num);
				Dispose();
			}
		}
		catch (Exception)
		{
			Dispose();
		}
	}

	public void OnSended(IAsyncResult ar)
	{
		try
		{
			if (!bool_0)
			{
				clientSocket.EndSend(ar);
				clientSocket.BeginReceive((ar.AsyncState as SockClienT).byte_0, 0, (ar.AsyncState as SockClienT).byte_0.Length, SocketFlags.None, OnReceiveData, ar.AsyncState);
			}
		}
		catch
		{
			Dispose();
		}
	}

	public void OnSended2(IAsyncResult ar)
	{
		try
		{
			if (!bool_0)
			{
				clientSocket.EndSend(ar);
			}
		}
		catch (Exception)
		{
			Dispose();
		}
	}

	public virtual void ProcessDataReceived(byte[] data, int length)
	{
	}

	public virtual void Sendd(string str)
	{
		byte[] bytes = Encoding.Default.GetBytes(str);
		Send(bytes, bytes.Length);
	}

	public virtual void Send(byte[] toSendBuff, int len)
	{
		try
		{
			if (!bool_0)
			{
				byte[] array = new byte[len + 6];
				array[0] = 170;
				array[1] = 136;
				Buffer.BlockCopy(BitConverter.GetBytes(len), 0, array, 2, 4);
				Buffer.BlockCopy(toSendBuff, 0, array, 6, len);
				clientSocket.BeginSend(array, 0, array.Length, SocketFlags.None, OnSended2, this);
			}
		}
		catch (Exception)
		{
			Dispose();
		}
	}

	public virtual void Send(byte[] toSendBuff, int offset, int len)
	{
		try
		{
			if (!bool_0)
			{
				byte[] array = new byte[len];
				Buffer.BlockCopy(toSendBuff, offset, array, 0, len);
				if (!bool_0)
				{
					clientSocket.BeginSend(array, 0, len, SocketFlags.None, OnSended2, this);
				}
			}
		}
		catch (Exception)
		{
			Dispose();
		}
	}

	public void Start()
	{
		clientSocket.BeginReceive(byte_0, 0, byte_0.Length, SocketFlags.None, OnReceiveData, this);
	}

	public void RaiseMessageEvent(string Msg)
	{
		if (messageeDelegaterE_0 != null)
		{
			messageeDelegaterE_0(Msg, this);
		}
	}
}
