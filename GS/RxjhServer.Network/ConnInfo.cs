using System;
using System.Collections.Generic;
using System.Linq;

namespace RxjhServer.Network;

public class ConnInfo
{
	public static List<ConnInfo> ConnInfos = new List<ConnInfo>();

	private static object _lock = new object();

	public string Ip { get; set; }

	public int Port { get; set; }

	public DateTime Time { get; set; }

	public bool Kill { get; set; }

	public static void Add(ConnInfo info)
	{
		lock (_lock)
		{
			ConnInfos.Add(info);
		}
	}

	public static bool Check(string ip, int port)
	{
		lock (_lock)
		{
			List<ConnInfo> list = ConnInfos.Where((ConnInfo i) => i.Ip == ip).ToList();
			if (list.Count < World.SoLanGioiHanKetNoiNhanh)
			{
				return true;
			}
			if (list.FirstOrDefault((ConnInfo i) => i.Kill) != null)
			{
				return false;
			}
			IEnumerable<ConnInfo> source = list.OrderByDescending((ConnInfo i) => i.Time).Take(World.SoLanGioiHanKetNoiNhanh);
			DateTime dateTime = source.Min((ConnInfo i) => i.Time);
			if ((DateTime.Now - dateTime).TotalSeconds < (double)World.ThoiGianGioiHanKetNoiNhanh)
			{
				return false;
			}
			return true;
		}
	}
}
