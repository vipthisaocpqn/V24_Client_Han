using System;

namespace RxjhServer;

public class LoaiKhiCongPhanChe
{
	private byte[] byte_0;

	public byte[] 反制气功_byte
	{
		get
		{
			return byte_0;
		}
		set
		{
			byte_0 = value;
		}
	}

	public int 反制气功ID
	{
		get
		{
			return BitConverter.ToInt16(反制气功_byte, 0);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 反制气功_byte, 0, 2);
		}
	}

	public int 反制气功量
	{
		get
		{
			return BitConverter.ToInt16(反制气功_byte, 2);
		}
		set
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, 反制气功_byte, 2, 2);
		}
	}

	public LoaiKhiCongPhanChe()
	{
		反制气功_byte = new byte[4];
	}

	public LoaiKhiCongPhanChe(byte[] 反制气功_byte_)
	{
		反制气功_byte = 反制气功_byte_;
	}
}
