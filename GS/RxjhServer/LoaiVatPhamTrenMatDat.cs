using System;
using System.Collections.Concurrent;
using System.Timers;

namespace RxjhServer;

public class LoaiVatPhamTrenMatDat : IDisposable
{
	private System.Timers.Timer npcyd;

	public ConcurrentDictionary<int, Players> PlayList;

	public long id;

	private DateTime _time;

	private LoaiVatPham _物品;

	private byte[] _物品_byte;

	private float _Rxjh_X;

	private float _Rxjh_Y;

	private float _Rxjh_Z;

	private int _Rxjh_Map;

	private Players _物品优先权;

	private int _物品来源;

	private int int_1;

	private int _是否BOSS;

	private int int_2;

	private string int_3;

	private string int_4;

	public DateTime time
	{
		get
		{
			return _time;
		}
		set
		{
			_time = value;
		}
	}

	public LoaiVatPham 物品
	{
		get
		{
			return _物品;
		}
		set
		{
			_物品 = value;
		}
	}

	public byte[] 物品_byte
	{
		get
		{
			return _物品_byte;
		}
		set
		{
			_物品_byte = value;
		}
	}

	public float Rxjh_X
	{
		get
		{
			return _Rxjh_X;
		}
		set
		{
			_Rxjh_X = value;
		}
	}

	public float Rxjh_Y
	{
		get
		{
			return _Rxjh_Y;
		}
		set
		{
			_Rxjh_Y = value;
		}
	}

	public float Rxjh_Z
	{
		get
		{
			return _Rxjh_Z;
		}
		set
		{
			_Rxjh_Z = value;
		}
	}

	public int Rxjh_Map
	{
		get
		{
			return _Rxjh_Map;
		}
		set
		{
			_Rxjh_Map = value;
		}
	}

	public Players 物品优先权
	{
		get
		{
			return _物品优先权;
		}
		set
		{
			_物品优先权 = value;
		}
	}

	public int 物品来源
	{
		get
		{
			return _物品来源;
		}
		set
		{
			_物品来源 = value;
		}
	}

	public int 怪物PID
	{
		get
		{
			return int_1;
		}
		set
		{
			int_1 = value;
		}
	}

	public int 是否BOSS
	{
		get
		{
			return _是否BOSS;
		}
		set
		{
			_是否BOSS = value;
		}
	}

	public int 开启公告
	{
		get
		{
			return int_2;
		}
		set
		{
			int_2 = value;
		}
	}

	public string 怪物名字
	{
		get
		{
			return int_3;
		}
		set
		{
			int_3 = value;
		}
	}

	public string 物品名字
	{
		get
		{
			return int_4;
		}
		set
		{
			int_4 = value;
		}
	}

	public void Dispose()
	{
		try
		{
			if (npcyd != null)
			{
				npcyd.Enabled = false;
				npcyd.Close();
				npcyd.Dispose();
				npcyd = null;
			}
			if (PlayList != null)
			{
				PlayList.Clear();
			}
			PlayList = null;
			物品 = null;
			物品优先权 = null;
		}
		catch (Exception exLog) { Form1.WriteLine(6, "[LoaiVatPhamTrenMatDat.Dispose] " + exLog.Message); }
	}

	public LoaiVatPhamTrenMatDat(byte[] 物品_byte_, float x, float y, float z, int map, Players name, int 来源)
	{
		PlayList = new ConcurrentDictionary<int, Players>();
		物品优先权 = name;
		time = DateTime.Now;
		物品 = new LoaiVatPham(物品_byte_);
		物品_byte = 物品_byte_;
		id = BitConverter.ToInt64(物品.得到全局ID(), 0);
		Rxjh_X = x;
		Rxjh_Y = y;
		Rxjh_Z = z;
		Rxjh_Map = map;
		物品来源 = 来源;
		npcyd = new System.Timers.Timer(20000.0);
		npcyd.Elapsed += npcydtheout2;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
	}

	public LoaiVatPhamTrenMatDat(byte[] 物品_byte_, float x, float y, float z, int map, Players name, int 来源, int PID, int 是否开启公告, string 怪名, string 物名, int boos)
	{
		PlayList = new ConcurrentDictionary<int, Players>();
		物品优先权 = name;
		time = DateTime.Now;
		物品 = new LoaiVatPham(物品_byte_);
		物品_byte = 物品_byte_;
		id = BitConverter.ToInt64(物品.得到全局ID(), 0);
		Rxjh_X = x;
		Rxjh_Y = y;
		Rxjh_Z = z;
		Rxjh_Map = map;
		物品来源 = 来源;
		怪物PID = PID;
		开启公告 = 是否开启公告;
		怪物名字 = 怪名;
		物品名字 = 物名;
		是否BOSS = boos;
		npcyd = new System.Timers.Timer(20000.0);
		npcyd.Elapsed += npcydtheout2;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
	}

	public void npcydtheout()
	{
		LoaiVatPhamTrenMatDat value;
		try
		{
			if (npcyd != null)
			{
				npcyd.Enabled = false;
				npcyd.Close();
				npcyd.Dispose();
				npcyd = null;
			}
			World.ItmeTeM.TryRemove(id, out value);
			获取范围玩家发送地面消失物品数据包();
		}
		catch (Exception exLog) { Form1.WriteLine(6, "[LoaiVatPhamTrenMatDat.npcydtheout] " + exLog.Message); }
		finally
		{
			World.ItmeTeM.TryRemove(id, out value);
			Dispose();
		}
	}

	public void npcydtheout2(object source, ElapsedEventArgs e)
	{
		LoaiVatPhamTrenMatDat value;
		try
		{
			if (npcyd != null)
			{
				npcyd.Enabled = false;
				npcyd.Close();
				npcyd.Dispose();
				npcyd = null;
			}
			World.ItmeTeM.TryRemove(id, out value);
			获取范围玩家发送地面消失物品数据包();
		}
		catch (Exception exLog) { Form1.WriteLine(6, "[LoaiVatPhamTrenMatDat.npcydtheout2] " + exLog.Message); }
		finally
		{
			World.ItmeTeM.TryRemove(id, out value);
			Dispose();
		}
	}

	public void 获取范围玩家发送地面消失物品数据包()
	{
		try
		{
			if (PlayList == null)
			{
				return;
			}
			try
			{
				foreach (Players value in PlayList.Values)
				{
					value.获取复查范围地面物品();
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "获取范围玩家发送地面消失物品数据包1 出错：" + ex);
			}
			if (PlayList != null)
			{
				PlayList.Clear();
			}
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "获取范围玩家发送地面消失物品数据包3 出错：" + ex2);
		}
	}

	public void 获取范围玩家发送地面增加物品数据包()
	{
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (查找范围玩家(400, value))
				{
					value.获取复查范围地面物品();
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "获取范围玩家发送地面增加物品数据包 出错：" + ex);
		}
	}

	public bool 查找范围玩家(int far_, Players Playe)
	{
		if (Playe.NhanVatToaDo_BanDo != Rxjh_Map)
		{
			return false;
		}
		float num = Playe.NhanVatToaDo_X - Rxjh_X;
		float num2 = Playe.NhanVatToaDo_Y - Rxjh_Y;
		return (int)Math.Sqrt((double)num * (double)num + (double)num2 * (double)num2) <= far_;
	}

	public static LoaiVatPhamTrenMatDat GetItme(long id)
	{
		LoaiVatPhamTrenMatDat value;
		return (!World.ItmeTeM.TryGetValue(id, out value)) ? null : value;
	}
}
