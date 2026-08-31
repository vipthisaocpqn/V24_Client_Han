using System;
using System.Collections.Concurrent;

namespace RxjhServer;

public class LoaiGiaoDich : IDisposable
{
	public ConcurrentDictionary<long, 交易物品类> 交易物品1;

	public bool DangGiaoDich;

	public long 交易钱;

	private bool _交易接受;

	private Players _交易人;

	public bool 交易接受
	{
		get
		{
			return _交易接受;
		}
		set
		{
			_交易接受 = value;
		}
	}

	public Players 交易人
	{
		get
		{
			return _交易人;
		}
		set
		{
			_交易人 = value;
		}
	}

	public LoaiGiaoDich()
	{
	}

	public void Dispose()
	{
		try
		{
			DangGiaoDich = false;
			if (交易人 != null)
			{
				交易人.打开仓库中 = false;
				交易人.GiaoDich.交易人.打开仓库中 = false;
				交易人.GiaoDich.DangGiaoDich = false;
				交易人.GiaoDich.交易人 = null;
				交易人 = null;
			}
		}
		catch (Exception exLog) { Form1.WriteLine(6, "[LoaiGiaoDich.Dispose] " + exLog.Message); }
	}

	public LoaiGiaoDich(Players 交易人_)
	{
		交易人 = 交易人_;
		交易接受 = false;
		交易钱 = 0L;
		交易物品1 = new ConcurrentDictionary<long, 交易物品类>();
	}

	public void 关闭交易()
	{
		Dispose();
	}
}
