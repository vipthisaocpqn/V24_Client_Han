using System;
using System.Timers;
using RxjhServer.DbClss;

namespace RxjhServer;

public class EvePVPClass : IDisposable
{
	private readonly System.Timers.Timer 时间1;

	private System.Timers.Timer 时间2;

	private System.Timers.Timer 时间3;

	private System.Timers.Timer 时间4;

	private System.Timers.Timer 时间5;

	private System.Timers.Timer 时间6;

	private readonly DateTime kssj;

	private DateTime kssjgj;

	private int kssjint;

	private Players PlayerA;

	private Players PlayerB;

	public EvePVPClass(Players 甲方, Players 乙方)
	{
		try
		{
			PlayerA = 甲方;
			PlayerA.PVPScore = 0;
			PlayerA.SoLanChayTronTrongPVP = 0;
			PlayerB = 乙方;
			PlayerB.PVPScore = 0;
			PlayerB.SoLanChayTronTrongPVP = 0;
			kssj = DateTime.Now.AddMinutes(2.0);
			World.Eve90进程 = 1;
			时间1 = new System.Timers.Timer(10000.0);
			时间1.Elapsed += 时间结束事件1;
			时间1.Enabled = true;
			时间1.AutoReset = true;
			时间结束事件1(null, null);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP EveClass 出错：" + ex);
		}
	}

	public void 时间结束事件1(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)kssj.Subtract(DateTime.Now).TotalSeconds;
			if (num <= 0)
			{
				World.Eve90进程 = 2;
				num = 0;
			}
			kssjint = num;
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (!value.Client.挂机)
				{
					if (value.NhanVatToaDo_BanDo == 2301)
					{
						value.发送其他活动开始倒计时(kssjint);
					}
					value.系统提示("<" + PlayerA.UserName + "> 和 [" + PlayerB.UserName + "]即将在高级竞技场较量,系统将在" + kssjint + "秒后计分。", 2, "PVP战报");
					value.系统提示("玩家可以输入指令<!押注 单>或者[!押注 双]下注.本次下注数量为" + World.SoLuongCuocMaNguoiChoiDuocPhep + "元宝", 13, "系统公告");
				}
			}
			if (kssjint <= 0)
			{
				if (PlayerA.检查玩家是否在对练区内(PlayerA))
				{
					PlayerA.移动(120f, 0f, 15f, 2301);
				}
				if (PlayerB.检查玩家是否在对练区内(PlayerB))
				{
					PlayerB.移动(120f, 0f, 15f, 2301);
				}
				PlayerA.系统提示("开始计分...", 6, "公告");
				PlayerB.系统提示("开始计分...", 6, "公告");
				时间1.Enabled = false;
				时间1.Close();
				时间1.Dispose();
				World.Eve90进程 = 3;
				kssjgj = DateTime.Now.AddMinutes(5.0);
				时间2 = new System.Timers.Timer(60000.0);
				时间2.Elapsed += 时间结束事件2;
				时间2.Enabled = true;
				时间2.AutoReset = true;
				时间6 = new System.Timers.Timer(1000.0);
				时间6.Elapsed += 时间结束事件6;
				时间6.Enabled = true;
				时间6.AutoReset = true;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件1 出错：" + ex);
		}
	}

	public void 时间结束事件2(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (World.Eve90时间 = (int)kssjgj.Subtract(DateTime.Now).TotalSeconds);
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 2301)
				{
					value.发送其他活动开始倒计时(num);
				}
				value.系统提示(PlayerA.UserName + "-><" + PlayerA.PVPScore + "> VS " + PlayerB.UserName + "->[" + PlayerB.PVPScore + "] 比赛结束倒计时" + World.Eve90时间 + "秒！", 13, "比赛实况");
			}
			if (num <= 0 || !PlayerA.Client.Running || !PlayerB.Client.Running)
			{
				时间2.Enabled = false;
				时间2.Close();
				时间2.Dispose();
				时间6.Enabled = false;
				时间6.Close();
				时间6.Dispose();
				World.Eve90进程 = 4;
				时间3 = new System.Timers.Timer(10000.0);
				时间3.Elapsed += 时间结束事件3;
				时间3.Enabled = true;
				时间3.AutoReset = false;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件2 出错：" + ex);
		}
	}

	public void 时间结束事件3(object source, ElapsedEventArgs e)
	{
		try
		{
			int num = (int)((double)(World.PhiToiThieuDeVaoTran * 2) * (1.0 - World.TyLeHoaHongCuaSan));
			if (!PlayerA.Client.Running && !PlayerB.Client.Running)
			{
				foreach (Players value in World.allConnectedChars.Values)
				{
					if (!value.Client.挂机)
					{
						value.系统提示("很遗憾！由于双方中场退出,比赛结束!", 7, "PVP战报");
					}
				}
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, 0, 0, "双方弃权", World.MaPhanKhu), "GameLog");
			}
			else if (!PlayerA.Client.Running)
			{
				PlayerB.检察元宝数据(num, 1, "个人赛");
				RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛P胜利", 1, num, World.MaPhanKhu);
				foreach (Players value2 in World.allConnectedChars.Values)
				{
					if (!value2.Client.挂机)
					{
						value2.系统提示("很遗憾！由于<" + PlayerA.UserName + ">中场退出,[" + PlayerB.UserName + "]获胜,高级竞技比赛结束!", 2, "PVP战报");
					}
				}
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, 0, num, PlayerA.UserName + " 退出比赛", World.MaPhanKhu), "GameLog");
				RxjhClass.Set个人荣誉数据(4, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TenBangHoi, string.Empty, PlayerB.PVPScore, PlayerB.ID_KhuVucNhanVat);
			}
			else if (!PlayerB.Client.Running)
			{
				PlayerA.检察元宝数据(num, 1, "个人赛");
				RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛胜利", 1, num, World.MaPhanKhu);
				foreach (Players value3 in World.allConnectedChars.Values)
				{
					if (!value3.Client.挂机)
					{
						value3.系统提示("很遗憾！由于<" + PlayerB.UserName + ">中场退出,[" + PlayerA.UserName + "]获胜,高级竞技比赛结束!", 2, "PVP战报");
					}
				}
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, num, 0, PlayerB.UserName + " 退出比赛", World.MaPhanKhu), "GameLog");
				RxjhClass.Set个人荣誉数据(4, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TenBangHoi, string.Empty, PlayerA.PVPScore, PlayerA.ID_KhuVucNhanVat);
			}
			else if (PlayerA.PVPScore > PlayerB.PVPScore)
			{
				PlayerA.检察元宝数据(num, 1, "个人赛");
				RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛胜利", 1, num, World.MaPhanKhu);
				foreach (Players value4 in World.allConnectedChars.Values)
				{
					if (!value4.Client.挂机)
					{
						value4.系统提示("高级竞技比赛结束,<" + PlayerA.UserName + ">[" + PlayerA.PVPScore + "] VS <" + PlayerB.UserName + ">[" + PlayerB.PVPScore + "] 获胜方获得" + num + "元宝。", 2, "PVP战报");
					}
				}
				PlayerA.FLD_PVP_Piont++;
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, num, 0, PlayerA.UserName + " 获胜", World.MaPhanKhu), "GameLog");
				RxjhClass.Set个人荣誉数据(4, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TenBangHoi, string.Empty, PlayerA.PVPScore, PlayerA.ID_KhuVucNhanVat);
			}
			else if (PlayerA.PVPScore == PlayerB.PVPScore)
			{
				if (PlayerA.SoLanChayTronTrongPVP > PlayerB.SoLanChayTronTrongPVP)
				{
					PlayerB.检察元宝数据(num, 1, "个人赛");
					RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛胜利", 1, num, World.MaPhanKhu);
					foreach (Players value5 in World.allConnectedChars.Values)
					{
						if (!value5.Client.挂机)
						{
							value5.系统提示("高级竞技比赛结束，双方分数相同。因" + PlayerA.UserName + "逃跑次数过多 系统判定" + PlayerB.UserName + "胜出,获得" + num + "元宝！", 2, "PVP战报");
						}
					}
					PlayerB.FLD_PVP_Piont++;
					DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, 0, num, "分数相同," + PlayerB.UserName + " 获胜", World.MaPhanKhu), "GameLog");
					RxjhClass.Set个人荣誉数据(4, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TenBangHoi, string.Empty, PlayerB.PVPScore, PlayerB.ID_KhuVucNhanVat);
				}
				else if (PlayerA.SoLanChayTronTrongPVP == PlayerB.SoLanChayTronTrongPVP)
				{
					PlayerA.检察元宝数据((int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), 1, "个人赛");
					RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛返还", 1, (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), World.MaPhanKhu);
					PlayerB.检察元宝数据((int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), 1, "个人赛");
					RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛返还", 1, (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), World.MaPhanKhu);
					foreach (Players value6 in World.allConnectedChars.Values)
					{
						if (!value6.Client.挂机)
						{
							value6.系统提示("高级竞技比赛结束，双方打成平局。下次再较量过吧！", 2, "PVP战报");
						}
					}
					DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), (int)((double)World.PhiToiThieuDeVaoTran * (1.0 - World.TyLeHoaHongCuaSan)), "平局", World.MaPhanKhu), "GameLog");
					RxjhClass.Set个人荣誉数据(4, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TenBangHoi, string.Empty, PlayerA.PVPScore, PlayerA.ID_KhuVucNhanVat);
					RxjhClass.Set个人荣誉数据(4, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TenBangHoi, string.Empty, PlayerB.PVPScore, PlayerB.ID_KhuVucNhanVat);
				}
				else
				{
					PlayerA.检察元宝数据(num, 1, "个人赛");
					RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛获得", 1, num, World.MaPhanKhu);
					foreach (Players value7 in World.allConnectedChars.Values)
					{
						if (!value7.Client.挂机)
						{
							value7.系统提示("高级竞技比赛结束，双方分数相同。因" + PlayerB.UserName + "逃跑次数过多 系统判定" + PlayerA.UserName + "胜出,获得" + num + "元宝！", 2, "PVP战报");
						}
					}
					PlayerA.FLD_PVP_Piont++;
					DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, num, 0, "分数相同," + PlayerA.UserName + " 获胜", World.MaPhanKhu), "GameLog");
					RxjhClass.Set个人荣誉数据(4, PlayerA.UserName, PlayerA.Player_Job, PlayerA.Player_Level, PlayerA.Player_Zx, PlayerA.TenBangHoi, string.Empty, PlayerA.PVPScore, PlayerA.ID_KhuVucNhanVat);
				}
			}
			else
			{
				PlayerB.检察元宝数据(num, 1, "个人赛");
				RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛获得", 1, num, World.MaPhanKhu);
				foreach (Players value8 in World.allConnectedChars.Values)
				{
					if (!value8.Client.挂机)
					{
						value8.系统提示("高级竞技比赛结束,<" + PlayerB.UserName + ">[" + PlayerB.PVPScore + "] VS <" + PlayerA.UserName + ">[" + PlayerA.PVPScore + "] 获胜方获得" + num + "元宝。", 2, "PVP战报");
					}
				}
				PlayerB.FLD_PVP_Piont++;
				DBA.ExeSqlCommand(string.Format("INSERT INTO 血战记录 (场地代号,A玩家,B玩家,A杀人数,B杀人数,A逃跑次数,B逃跑次数,A获得元宝,B获得元宝,比赛结果,分区)values({0},'{1}','{2}',{3},{4},{5},{6},{7},{8},'{9}','{10}')", 90, PlayerA.UserName, PlayerB.UserName, PlayerA.PVPScore, PlayerB.PVPScore, PlayerA.SoLanChayTronTrongPVP, PlayerB.SoLanChayTronTrongPVP, 0, num, PlayerB.UserName + " 获胜", World.MaPhanKhu), "GameLog");
				RxjhClass.Set个人荣誉数据(4, PlayerB.UserName, PlayerB.Player_Job, PlayerB.Player_Level, PlayerB.Player_Zx, PlayerB.TenBangHoi, string.Empty, PlayerB.PVPScore, PlayerB.ID_KhuVucNhanVat);
			}
			int num2 = World.计算玩家下注结果(PlayerA.PVPScore, PlayerB.PVPScore, 90);
			foreach (Players value9 in World.allConnectedChars.Values)
			{
				if (!value9.Client.挂机)
				{
					value9.系统提示("普通竞技比赛结束,本场比赛幸运数字为: " + num2 + string.Empty, 3, "单双数公布");
				}
			}
			World.Eve90进程 = 5;
			kssjgj = DateTime.Now.AddMinutes(1.0);
			时间3.Enabled = false;
			时间3.Close();
			时间3.Dispose();
			时间4 = new System.Timers.Timer(30000.0);
			时间4.Elapsed += 时间结束事件4;
			时间4.Enabled = true;
			时间4.AutoReset = true;
			时间5 = new System.Timers.Timer(30000.0);
			时间5.Elapsed += 时间结束事件5;
			时间5.Enabled = true;
			时间5.AutoReset = true;
			时间6.Enabled = false;
			时间6.Close();
			时间6.Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件3 出错：" + ex);
			Dispose();
		}
	}

	public void 时间结束事件4(object source, ElapsedEventArgs e)
	{
		try
		{
			if ((World.Eve90时间 = (int)kssjgj.Subtract(DateTime.Now).TotalSeconds) <= 0 || !PlayerA.Client.Running || !PlayerB.Client.Running)
			{
				时间4.Enabled = false;
				时间4.Close();
				时间4.Dispose();
				World.Eve90进程 = 6;
				Dispose();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件4 出错：" + ex);
		}
	}

	public void 时间结束事件5(object source, ElapsedEventArgs e)
	{
		try
		{
			时间5.Enabled = false;
			时间5.Close();
			时间5.Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件5 出错：" + ex);
		}
	}

	public void 时间结束事件6(object source, ElapsedEventArgs e)
	{
		try
		{
			if (PlayerA.Client == null || !PlayerA.Client.Running || PlayerB.Client == null || !PlayerB.Client.Running)
			{
				return;
			}
			if (PlayerA.检查玩家是否在对练区内(PlayerA))
			{
				if (PlayerA.CheDoPKCuaNhanVat != 2)
				{
					PlayerA.切换PK模式(2);
				}
			}
			else
			{
				if (PlayerA.SoLanChayTronTrongPVP > World.允许逃跑次数)
				{
					if (PlayerA.PVPScore > 0)
					{
						PlayerA.PVPScore--;
						PlayerA.系统提示("你已累计逃跑" + PlayerA.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除一分！", 13, "系统警告");
					}
					else if (PlayerA.PVPScore == 0)
					{
						if (PlayerA.FLD_RXPIONT >= World.SauKhiTruHetDiemSeTruCash)
						{
							PlayerA.检察元宝数据(World.SauKhiTruHetDiemSeTruCash, 0, "个人赛");
							RxjhClass.百宝记录(PlayerA.Userid, PlayerA.UserName, 0.0, "擂台赛逃跑扣除", 1, World.SauKhiTruHetDiemSeTruCash, World.MaPhanKhu);
							PlayerA.系统提示("你当前分数为零且已累计逃跑" + PlayerA.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruCash + "元宝！", 13, "系统警告");
						}
						else if (PlayerA.Player_Money >= World.SauKhiTruHetDiemSeTruTien)
						{
							PlayerA.Player_Money -= World.SauKhiTruHetDiemSeTruTien;
							PlayerA.UpdateMoneyAndWeight();
							PlayerA.系统提示("你当前分数为零且已累计逃跑" + PlayerA.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruTien + "金钱！", 13, "系统警告");
						}
					}
				}
				else if (PlayerA.SoLanChayTronTrongPVP >= 5)
				{
					PlayerA.系统提示("你已累计逃跑" + PlayerA.SoLanChayTronTrongPVP + "次,超过" + World.允许逃跑次数 + "次后每次逃跑将扣除一分。分数为零将扣除元宝或金钱！", 13, "系统警告");
				}
				PlayerA.SoLanChayTronTrongPVP++;
				PlayerA.移动(120f, 0f, 15f, 2301);
			}
			if (PlayerB.检查玩家是否在对练区内(PlayerB))
			{
				if (PlayerB.CheDoPKCuaNhanVat != 2)
				{
					PlayerB.切换PK模式(2);
				}
			}
			else
			{
				if (PlayerB.SoLanChayTronTrongPVP > World.允许逃跑次数)
				{
					if (PlayerB.PVPScore > 0)
					{
						PlayerB.PVPScore--;
						PlayerB.系统提示("你已累计逃跑" + PlayerB.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除一分！", 13, "警告");
					}
					else if (PlayerB.PVPScore == 0)
					{
						if (PlayerB.FLD_RXPIONT >= World.SauKhiTruHetDiemSeTruCash)
						{
							PlayerB.检察元宝数据(World.SauKhiTruHetDiemSeTruCash, 0, "个人赛");
							RxjhClass.百宝记录(PlayerB.Userid, PlayerB.UserName, 0.0, "擂台赛逃跑扣除", 1, World.SauKhiTruHetDiemSeTruCash, World.MaPhanKhu);
							PlayerB.系统提示("你当前分数为零且已累计逃跑" + PlayerB.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruCash + "元宝！", 13, "警告");
						}
						else if (PlayerB.Player_Money >= World.SauKhiTruHetDiemSeTruTien)
						{
							PlayerB.Player_Money -= World.SauKhiTruHetDiemSeTruTien;
							PlayerB.UpdateMoneyAndWeight();
							PlayerB.系统提示("你当前分数为零且已累计逃跑" + PlayerB.SoLanChayTronTrongPVP + "次,超过系统限制的" + World.允许逃跑次数 + "次,扣除" + World.SauKhiTruHetDiemSeTruTien + "金钱！", 13, "警告");
						}
					}
				}
				else if (PlayerB.SoLanChayTronTrongPVP >= 5)
				{
					PlayerB.系统提示("你已累计逃跑" + PlayerB.SoLanChayTronTrongPVP + "次,超过" + World.允许逃跑次数 + "次后每次逃跑将扣除一分。分数为零将扣除元宝或金钱！", 13, "警告");
				}
				PlayerB.SoLanChayTronTrongPVP++;
				PlayerB.移动(120f, 0f, 15f, 2301);
			}
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.NhanVatToaDo_BanDo == 2301 && value.ID_ToanServerCuaNhanVat != PlayerA.ID_ToanServerCuaNhanVat && value.ID_ToanServerCuaNhanVat != PlayerB.ID_ToanServerCuaNhanVat)
				{
					value.移动(-75f, 15f, 15f, 1201);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "PVP 时间结束事件6 出错：" + ex);
			Dispose();
		}
	}

	public void Dispose()
	{
		World.Eve90进程 = 0;
		World.Eve90时间 = 0;
		if (时间1 != null)
		{
			时间1.Enabled = false;
			时间1.Close();
			时间1.Dispose();
		}
		if (时间2 != null)
		{
			时间2.Enabled = false;
			时间2.Close();
			时间2.Dispose();
		}
		if (时间3 != null)
		{
			时间3.Enabled = false;
			时间3.Close();
			时间3.Dispose();
		}
		if (时间4 != null)
		{
			时间4.Enabled = false;
			时间4.Close();
			时间4.Dispose();
		}
		if (时间6 != null)
		{
			时间6.Enabled = false;
			时间6.Close();
			时间6.Dispose();
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.NhanVatToaDo_BanDo == 2301)
			{
				value.移动(-75f, 15f, 15f, 1201);
				value.切换PK模式(0);
			}
		}
		PlayerA = null;
		PlayerB = null;
		World.擂台赛甲方 = null;
		World.擂台赛乙方 = null;
		World.EVEPVP = null;
		Form1.WriteLine(22, "个人单挑战活动结束");
	}
}
