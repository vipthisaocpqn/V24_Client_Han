using System;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer;

public class 武林血战 : IDisposable
{
	private readonly System.Timers.Timer 准备记时器;

	private System.Timers.Timer 开始对战记时器1;

	private System.Timers.Timer 开始对战记时器2;

	private System.Timers.Timer 开始对战记时器3;

	private System.Timers.Timer 休息记时器1;

	private System.Timers.Timer 休息记时器2;

	private System.Timers.Timer 结束计时器;

	private readonly DateTime 准备时间;

	private DateTime 开始对战1;

	private DateTime 中间休息1;

	private DateTime 开始对战2;

	private DateTime 中间休息2;

	private DateTime 开始对战3;

	private DateTime 结束对战;

	public 武林血战()
	{
		try
		{
			World.武林血战人数 = 0;
			if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
			{
				if (World.IDMayChu == 28)
				{
					string text = "3分钟后将在银币广场,开启武林血战.请要参加的玩家前往银币广场找NPC雪中轩进入活动";
					World.conn.发送("全线公告|" + 3 + "|" + text + "|武林血战");
				}
				else
				{
					string text2 = "3分钟后将在" + World.IDMayChu + "线银币广场,开启武林血战.请要参加的玩家前往" + World.IDMayChu + "线银币广场找NPC雪中轩参加";
					World.conn.发送("全线公告|" + 3 + "|" + text2 + "|武林血战");
				}
			}
			准备时间 = DateTime.Now.AddMinutes(World.ThoiGianChuanBiVoLamHuyetChien);
			准备记时器 = new System.Timers.Timer(20000.0);
			准备记时器.Elapsed += 准备记时器结束事件;
			准备记时器.Enabled = true;
			准备记时器.AutoReset = true;
			准备记时器结束事件(null, null);
			World.武林血战进程 = 1;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 准备记时器结束事件 出错：" + ex);
		}
	}

	public void 准备记时器结束事件(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "准备记时器结束事件");
		}
		try
		{
			int num = (int)准备时间.Subtract(DateTime.Now).TotalSeconds;
			if (World.PhatThongBaoTheLucChienSangMayChuKhac == 1)
			{
				if (World.IDMayChu == 28)
				{
					string text = num + "秒后将在银币广场,开启武林血战.请要参加的玩家前往银币广场找NPC雪中轩进入活动";
					World.conn.发送("全线提示|" + int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[3]) + "|" + text + "|" + World.IDMayChu);
				}
				else
				{
					string text2 = num + "秒后将在" + World.IDMayChu + "线银币广场,开启武林血战.请要参加的玩家前往" + World.IDMayChu + "线银币广场找NPC雪中轩参加";
					World.conn.发送("全线提示|" + int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[3]) + "|" + text2 + "|" + World.IDMayChu);
				}
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					value.SoNguoiBiGietTrongVoLam = 0;
					value.发送其他活动开始倒计时(num);
				}
				else if (value.Player_Job_leve >= 3)
				{
					value.SoNguoiBiGietTrongVoLam = 0;
				}
			}
			if (num > 0)
			{
				return;
			}
			准备记时器.Enabled = false;
			准备记时器.Close();
			准备记时器.Dispose();
			int num2 = 0;
			string[] array = World.PhanThuongThamGiaVoLamHuyetChien.Split(',');
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo != 8001)
				{
					continue;
				}
				num2++;
				if (array.Length >= 2)
				{
					if (int.Parse(array[0]) > 0)
					{
						value2.系统提示("您参与武林血战系统奖励" + array[0] + "点的元宝", 10, "奖励提示");
					}
					if (int.Parse(array[1]) > 0)
					{
						value2.系统提示("您参与武林血战系统奖励" + array[1] + "点的武勋", 10, "奖励提示");
					}
					value2.增加属性(int.Parse(array[0]), int.Parse(array[1]));
					value2.UpdateSkillsAndStatus();
				}
			}
			if (num2 >= World.NhanVatVong1VoLamHuyetChien)
			{
				foreach (Players value3 in World.allConnectedChars.Values)
				{
					if (value3.NhanVatToaDo_BanDo == 8001)
					{
						value3.系统提示("第一回合开始", 22, "武林血战");
						value3.切换PK模式(2);
					}
				}
				World.武林血战进程 = 2;
				World.武林血战人数 = num2;
				开始对战1 = DateTime.Now.AddMinutes(World.ThoiGianVong1VoLamHuyetChien);
				开始对战记时器1 = new System.Timers.Timer(1000.0);
				开始对战记时器1.Elapsed += 开始对战记时器结束事件1;
				开始对战记时器1.Enabled = true;
				开始对战记时器1.AutoReset = true;
			}
			else
			{
				World.全局提示("武林提示", 10, "武林血战参加人数少于" + World.NhanVatVong1VoLamHuyetChien + "人，自动结束活动。传送至银币广场");
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 准备记时器结束事件 出错：" + ex);
		}
	}

	public void 开始对战记时器结束事件1(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			int num = (int)开始对战1.Subtract(DateTime.Now).TotalSeconds;
			int num2 = 0;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					num2++;
				}
			}
			if (num2 < World.NhanVatVong1VoLamHuyetChien)
			{
				World.武林血战进程 = 3;
				开始对战记时器1.Enabled = false;
				开始对战记时器1.Close();
				开始对战记时器1.Dispose();
				中间休息1 = DateTime.Now.AddMinutes(1.0);
				休息记时器1 = new System.Timers.Timer(1000.0);
				休息记时器1.Elapsed += 对战休息记时器结束事件1;
				休息记时器1.Enabled = true;
				休息记时器1.AutoReset = true;
				string[] array = World.PhanThuongVong1VoLamHuyetChien.Split(',');
				{
					foreach (Players value2 in World.allConnectedChars.Values)
					{
						if (value2.NhanVatToaDo_BanDo != 8001)
						{
							continue;
						}
						value2.HP_NhanVat = value2.NhanVatToiDa_HP;
						value2.NhanVat_MP = value2.NhanVatToiDa_MP;
						value2.更新HP_MP_SP();
						value2.移动(value2.NhanVatToaDo_X, value2.NhanVatToaDo_Y, value2.NhanVatToaDo_Z, 8001);
						value2.系统提示("第一回合结束,中间休息1分钟,一分钟后开始第二回合", 22, "武林血战");
						if (array.Length >= 2)
						{
							if (int.Parse(array[0]) > 0)
							{
								value2.系统提示("第一回合胜出系统奖励您" + array[0] + "点的元宝", 10, "奖励提示");
							}
							if (int.Parse(array[1]) > 0)
							{
								value2.系统提示("第一回合胜出系统奖励您" + array[1] + "点的武勋", 10, "奖励提示");
							}
							value2.增加属性(int.Parse(array[0]), int.Parse(array[1]));
							value2.UpdateSkillsAndStatus();
						}
					}
					return;
				}
			}
			if (num <= 0)
			{
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	public void 对战休息记时器结束事件1(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			if ((int)中间休息1.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			World.武林血战进程 = 2;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					value.系统提示("第二回合开始", 22, "武林血战");
					value.切换PK模式(2);
				}
			}
			休息记时器1.Enabled = false;
			休息记时器1.Close();
			休息记时器1.Dispose();
			开始对战2 = DateTime.Now.AddMinutes(World.ThoiGianVong2VoLamHuyetChien);
			开始对战记时器2 = new System.Timers.Timer(1000.0);
			开始对战记时器2.Elapsed += 开始对战记时器结束事件2;
			开始对战记时器2.Enabled = true;
			开始对战记时器2.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	public void 开始对战记时器结束事件2(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			int num = (int)开始对战2.Subtract(DateTime.Now).TotalSeconds;
			int num2 = 0;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					num2++;
				}
			}
			if (num2 < World.NhanVatVong2VoLamHuyetChien)
			{
				World.武林血战进程 = 3;
				开始对战记时器2.Enabled = false;
				开始对战记时器2.Close();
				开始对战记时器2.Dispose();
				中间休息2 = DateTime.Now.AddMinutes(1.0);
				休息记时器2 = new System.Timers.Timer(1000.0);
				休息记时器2.Elapsed += 对战休息记时器结束事件2;
				休息记时器2.Enabled = true;
				休息记时器2.AutoReset = true;
				string[] array = World.PhanThuongVong2VoLamHuyetChien.Split(',');
				{
					foreach (Players value2 in World.allConnectedChars.Values)
					{
						if (value2.NhanVatToaDo_BanDo != 8001)
						{
							continue;
						}
						value2.HP_NhanVat = value2.NhanVatToiDa_HP;
						value2.NhanVat_MP = value2.NhanVatToiDa_MP;
						value2.更新HP_MP_SP();
						value2.移动(value2.NhanVatToaDo_X, value2.NhanVatToaDo_Y, value2.NhanVatToaDo_Z, 8001);
						value2.系统提示("第二回合结束,中间休息1分钟,一分钟后开始第三回合", 22, "武林血战");
						if (array.Length >= 2)
						{
							if (int.Parse(array[0]) > 0)
							{
								value2.系统提示("第二回合胜出系统奖励您" + array[0] + "点的元宝", 10, "奖励提示");
							}
							if (int.Parse(array[1]) > 0)
							{
								value2.系统提示("第二回合胜出系统奖励您" + array[1] + "点的武勋", 10, "奖励提示");
							}
							value2.增加属性(int.Parse(array[0]), int.Parse(array[1]));
							value2.UpdateSkillsAndStatus();
						}
					}
					return;
				}
			}
			if (num <= 0)
			{
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	public void 对战休息记时器结束事件2(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			if ((int)中间休息2.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			World.武林血战进程 = 2;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					value.系统提示("第三回合开始", 22, "武林血战");
				}
			}
			休息记时器2.Enabled = false;
			休息记时器2.Close();
			休息记时器2.Dispose();
			开始对战3 = DateTime.Now.AddMinutes(World.ThoiGianVong3VoLamHuyetChien);
			开始对战记时器3 = new System.Timers.Timer(1000.0);
			开始对战记时器3.Elapsed += 开始对战记时器结束事件3;
			开始对战记时器3.Enabled = true;
			开始对战记时器3.AutoReset = true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	public void 开始对战记时器结束事件3(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "开始对战记时器结束事件");
		}
		try
		{
			if ((int)开始对战3.Subtract(DateTime.Now).TotalSeconds <= 0)
			{
				Dispose();
			}
			int num = 0;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					num++;
				}
			}
			if (num != World.NhanVatVong3VoLamHuyetChien)
			{
				return;
			}
			World.武林血战进程 = 2;
			开始对战记时器3.Enabled = false;
			开始对战记时器3.Close();
			开始对战记时器3.Dispose();
			结束对战 = DateTime.Now.AddMinutes(World.ThoiGianVong3VoLamHuyetChien);
			结束计时器 = new System.Timers.Timer(1000.0);
			结束计时器.Elapsed += 结束对战记时器结束事件;
			结束计时器.Enabled = true;
			结束计时器.AutoReset = true;
			string[] array = World.PhanThuongVong3VoLamHuyetChien.Split(',');
			foreach (Players value2 in World.allConnectedChars.Values)
			{
				if (value2.NhanVatToaDo_BanDo != 8001)
				{
					continue;
				}
				value2.NhanVat_MP = value2.NhanVatToiDa_MP;
				value2.HP_NhanVat = value2.NhanVatToiDa_HP;
				value2.更新HP_MP_SP();
				value2.移动(value2.NhanVatToaDo_X, value2.NhanVatToaDo_Y, value2.NhanVatToaDo_Z, 8001);
				if (array.Length >= 2)
				{
					if (int.Parse(array[0]) > 0)
					{
						value2.系统提示("第三回合胜出系统奖励您" + array[0] + "点的元宝", 10, "奖励提示");
					}
					if (int.Parse(array[1]) > 0)
					{
						value2.系统提示("第三回合胜出系统奖励您" + array[1] + "点的武勋", 10, "奖励提示");
					}
					value2.增加属性(int.Parse(array[0]), int.Parse(array[1]));
					value2.UpdateSkillsAndStatus();
				}
				int num2 = value2.GetInventoryEmptySlot(value2);
				if (num2 != -1)
				{
					value2.AddItem(BitConverter.GetBytes(RxjhClass.GetDBItmeId()), BitConverter.GetBytes(World.GoiPhanThuongVoLamHuyetChien), num2, BitConverter.GetBytes(1), new byte[60]);
					value2.系统提示("武林血战第一名奖励礼包。");
				}
				else
				{
					value2.系统提示("背包没空位了。");
				}
				value2.系统提示("全部回合结束", 22, "武林血战");
				if (value2.NhanVat_TangTrongChienDau_HP > 0)
				{
					value2.NhanVat_TangTrongChienDau_HP = 0;
				}
				value2.HP_NhanVat = value2.NhanVatToiDa_HP;
				if (value2.NhanVat_TangTrongChienDau_MP > 0)
				{
					value2.NhanVat_TangTrongChienDau_MP = 0;
				}
				value2.NhanVat_MP = value2.NhanVatToiDa_MP;
				value2.更新HP_MP_SP();
				value2.移动(-75f, 15f, 15f, 1201);
				World.全局提示("武林血战", 10, "恭喜玩家[" + value2.UserName + "]取得武林血战的最后胜利");
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 开始对战记时器结束事件 出错：" + ex);
		}
	}

	public void 结束对战记时器结束事件(object source, ElapsedEventArgs e)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "结束对战记时器结束事件");
		}
		try
		{
			if ((int)结束对战.Subtract(DateTime.Now).TotalSeconds > 0)
			{
				return;
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					value.系统提示("全部回合结束", 22, "武林血战");
					if (value.NhanVat_TangTrongChienDau_HP > 0)
					{
						value.NhanVat_TangTrongChienDau_HP = 0;
					}
					value.HP_NhanVat = value.NhanVatToiDa_HP;
					if (value.NhanVat_TangTrongChienDau_MP > 0)
					{
						value.NhanVat_TangTrongChienDau_MP = 0;
					}
					value.HP_NhanVat = value.NhanVatToiDa_MP;
					value.更新HP_MP_SP();
					value.移动(-75f, 15f, 15f, 1201);
					value.切换PK模式(0);
				}
			}
			结束计时器.Enabled = false;
			结束计时器.Close();
			结束计时器.Dispose();
			Dispose();
		}
		catch (Exception ex)
		{
			Dispose();
			Form1.WriteLine(1, "武林血战 结束对战记时器结束事件 出错：" + ex);
		}
	}

	public void Dispose()
	{
		try
		{
			World.武林血战进程 = 0;
			if (准备记时器 != null)
			{
				准备记时器.Enabled = false;
				准备记时器.Close();
				准备记时器.Dispose();
			}
			if (开始对战记时器1 != null)
			{
				开始对战记时器1.Enabled = false;
				开始对战记时器1.Close();
				开始对战记时器1.Dispose();
			}
			if (开始对战记时器2 != null)
			{
				开始对战记时器2.Enabled = false;
				开始对战记时器2.Close();
				开始对战记时器2.Dispose();
			}
			if (开始对战记时器3 != null)
			{
				开始对战记时器3.Enabled = false;
				开始对战记时器3.Close();
				开始对战记时器3.Dispose();
			}
			if (结束计时器 != null)
			{
				结束计时器.Enabled = false;
				结束计时器.Close();
				结束计时器.Dispose();
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 8001)
				{
					if (value.NhanVat_TangTrongChienDau_HP > 0)
					{
						value.NhanVat_TangTrongChienDau_HP = 0;
					}
					value.HP_NhanVat = value.NhanVatToiDa_HP;
					if (value.NhanVat_TangTrongChienDau_MP > 0)
					{
						value.NhanVat_TangTrongChienDau_MP = 0;
					}
					value.HP_NhanVat = value.NhanVatToiDa_MP;
					value.更新HP_MP_SP();
					value.移动(-75f, 15f, 15f, 1201);
					value.SoNguoiBiGietTrongVoLam = 0;
					value.切换PK模式(0);
				}
			}
			World.个人血战 = null;
			Form1.WriteLine(22, "武林血战活动结束");
			string text = "武林血战活动已经结束";
			World.conn.发送("全线公告|" + 1 + "|" + text + "|武林血战");
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "武林血战 Dispose() 出错：" + ex);
		}
	}
}
