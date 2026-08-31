namespace RxjhServer;

public class LoaiThuocTheoThoiGian
{
	private int _药品ID;

	private uint _时间;

	public int IDThuoc
	{
		get
		{
			return _药品ID;
		}
		set
		{
			_药品ID = value;
		}
	}

	public uint ThoiGian
	{
		get
		{
			return _时间;
		}
		set
		{
			_时间 = value;
		}
	}
}
