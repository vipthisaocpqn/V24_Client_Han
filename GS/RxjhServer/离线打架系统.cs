using System;

namespace RxjhServer;

public class 离线打架系统
{
	public static void 离线打架(Players player)
	{
		try
		{
			if ((int)DateTime.Now.Subtract(player.ThoiGianTreoMayDanhQuai).TotalMilliseconds >= World.内挂打怪说话时间)
			{
				if (World.内挂打怪说话内容.Length != 0)
				{
					player.内挂喊话(player, World.内挂打怪说话内容);
				}
				player.ThoiGianTreoMayDanhQuai = DateTime.Now;
			}
			if (player.CheDoOfflinePvP != 1 && player.Id_BangHoi == player.Id_BangHoi)
			{
				return;
			}
			if (player.HP_NhanVat <= (int)((double)player.NhanVatToiDa_HP * 0.95) && (long)player.HP_NhanVat > 0L)
			{
				int sl = player.NhanVatToiDa_HP - player.HP_NhanVat;
				player.加血(sl);
				player.吃药效果(1000000102);
				player.更新HP_MP_SP();
			}
			if (player.NhanVat_MP <= (int)((double)player.NhanVatToiDa_MP * 0.95) && (long)player.NhanVat_MP > 0L)
			{
				player.加魔(20000);
				player.吃药效果(1000000104);
				player.更新HP_MP_SP();
			}
			long num = player.内挂获取自动拾取物品(player);
			if (num != 0L && World.ItmeTeM.ContainsKey(num))
			{
				int num2 = player.GetInventoryEmptySlot(player);
				if (player.CheDoOfflinePvP != 0 || num2 == -1)
				{
					player.内挂拾取物品包(player, num);
				}
			}
			float num3 = player.NhanVatToaDo_X - (float)player.ToaDoKhiTreoMayTuDong_X;
			float num4 = player.NhanVatToaDo_Y - (float)player.ToaDoKhiTreoMayTuDong_Y;
			double num5 = (int)Math.Sqrt((double)num3 * (double)num3 + (double)num4 * (double)num4);
			if ((int)num5 > World.离线挂机打怪范围)
			{
				player.离线打架攻击人物 = 0;
				player.内挂移动包(player, player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y, (float)num5);
			}
			else if ((long)player.HP_NhanVat <= 0L || player.PlayerDeath)
			{
				player.移动(player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y, player.NhanVatToaDo_Z, player.BanDoTreoMayTuDong);
				player.HP_NhanVat = player.NhanVatToiDa_HP;
				player.更新HP_MP_SP();
				player.PlayerDeath = false;
			}
			else if (player.CheDoOfflinePvP == 1)
			{
				player.内挂吃药(player);
				player.AutoChuyenNghe(player);
				打架地图读取(player);
				player.离线打架攻击人物 = 获取自动攻击NPC目标(player, player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y);
				if (player.离线打架攻击人物 < 10000)
				{
					player.内挂攻击包(player);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "离线打架出错:" + ex.Message);
		}
	}

	private static void 打架地图读取(Players player)
	{
		if (player.NhanVatToaDo_BanDo != 101)
		{
			int num = player.获取随机数1(350, 500);
			int num2 = player.获取随机数1(1100, 1250);
			player.ToaDoKhiTreoMayTuDong_X = num;
			player.ToaDoKhiTreoMayTuDong_Y = num2;
			player.BanDoTreoMayTuDong = 101;
			player.移动(num, num2, 15f, 101);
			player.获取复查范围玩家();
		}
	}

	public static int 获取自动攻击NPC目标(Players player, float float_0, float float_1)
	{
		int result = 0;
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (player.CheDoPKCuaNhanVat > 0 && value.HP_NhanVat > 0 && !value.PlayerDeath && !value.Client.挂机 && player.查找范围玩家(60, value) && player.ID_ToanServerCuaNhanVat != value.ID_ToanServerCuaNhanVat)
			{
				result = value.ID_ToanServerCuaNhanVat;
			}
		}
		return result;
	}
}
