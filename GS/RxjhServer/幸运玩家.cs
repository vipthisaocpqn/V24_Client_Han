using System;
using System.Collections.Generic;
using System.Timers;

namespace RxjhServer;

public class 幸运玩家 : IDisposable
{
	private DateTime dateTime_0;

	private System.Timers.Timer timer_0;

	private System.Timers.Timer timer_1;

	private System.Timers.Timer timer_2;

	public 幸运玩家()
	{
		dateTime_0 = DateTime.Now.AddMinutes(2.0);
		timer_0 = new System.Timers.Timer(10000.0);
		timer_0.Elapsed += 发送幸运奖开始时间公告;
		timer_0.Enabled = true;
		timer_0.AutoReset = true;
		发送幸运奖开始时间公告(null, null);
		timer_1 = new System.Timers.Timer(90000.0);
		timer_1.Elapsed += 幸运奖开始;
		timer_1.Enabled = true;
	}

	public void Dispose()
	{
		if (timer_0 != null)
		{
			timer_0.Enabled = false;
			timer_0.Close();
			timer_0.Dispose();
		}
		if (timer_1 != null)
		{
			timer_1.Enabled = false;
			timer_1.Close();
			timer_1.Dispose();
		}
		if (timer_2 != null)
		{
			timer_2.Enabled = false;
			timer_2.Close();
			timer_2.Dispose();
		}
		World.开启幸运玩家 = null;
		Form1.WriteLine(22, "Kết thúc sự kiện Người Chơi May Mắn");
	}

	public void 发送幸运奖开始时间公告(object sender, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)dateTime_0.Subtract(DateTime.Now).TotalSeconds;
			if (num == 0)
			{
				return;
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.发送其他活动开始倒计时(num);
				value.ThongBaoHeThong("Còn lại đến khi mở thưởng may mắn: " + num + " Giây. Xin chú ý!!", 10, "Hệ Thống");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "Sự kiện kết thúc thời gian thưởng may mắn 1 gặp lỗi: " + ex);
		}
	}

	public void 幸运奖开始(object sender, ElapsedEventArgs e)
	{
		timer_0.Enabled = false;
		timer_0.Close();
		timer_0.Dispose();
		timer_1.Enabled = false;
		timer_1.Close();
		timer_1.Dispose();
		timer_2 = new System.Timers.Timer(30000.0);
		timer_2.Elapsed += 幸运奖战结束;
		timer_2.Enabled = true;
		List<MonSterClss> list = new List<MonSterClss>();
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				value.ThongBaoHeThong("Thưởng may mắn bắt đầu sau 30 giây, xem bạn có phải là Người Chơi May Mắn không?", 3, "Hệ Thống");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "Sự kiện kết thúc thời gian thưởng may mắn 1 lỗi:" + ex);
		}
	}

	public void 幸运奖战结束(object sender, ElapsedEventArgs e)
	{
		timer_2.Enabled = false;
		timer_2.Close();
		timer_2.Dispose();
		try
		{
			List<Players> list = new List<Players>();
			foreach (Players value in World.allConnectedChars.Values)
			{
				list.Add(value);
			}
			Players players = list[new Random().Next(0, World.allConnectedChars.Count)];
			string[] array = World.幸运奖奖励.Split(';');
			string[] array2 = World.幸运奖奖励单件物品.Split(';');
			int num = players.GetInventoryEmptySlot(players);
			players.检察元宝数据(int.Parse(array[0]), 1, "Lucky");
			if (num != -1)
			{
				players.AddItemWithAttributes(int.Parse(array2[0]), num, int.Parse(array2[1]), int.Parse(array2[2]), int.Parse(array2[3]), int.Parse(array2[4]), int.Parse(array2[5]), int.Parse(array2[6]), int.Parse(array2[7]), int.Parse(array2[8]), int.Parse(array2[9]), int.Parse(array2[10]), int.Parse(array2[11]));
			}
			else
			{
				players.ThongBaoHeThong("Bạn đã được hệ thống chọn ngẫu nhiên, trở thành Người Chơi May Mắn hôm nay!", 22, "May Mắn");
				players.ThongBaoHeThong("Hệ thống tặng bạn Cash:" + Convert.ToInt32(array[0]), 22, "May Mắn");
				players.ThongBaoHeThong("Hệ thống tặng bạn Võ Huân:" + Convert.ToInt32(array[1]), 22, "May Mắn");
			}
			players.LuuDuLieuNhanVat();
			Dispose();
			World.GuiThongBaoDacBiet(string.Concat("Chúc mừng người chơi: [", players.UserName, "] Trở thành", DateTime.Now, " Người chơi may mắn."), 6, "Thông Báo");
		}
		catch (Exception exLog) { Form1.WriteLine(6, "[幸运玩家.幸运奖战结束] " + exLog.Message); }
	}
}
