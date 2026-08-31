using System;

namespace RxjhServer;

public class 离线挂机系统
{
	public static void 离线挂机(Players player)
	{
		try
		{
			if ((int)DateTime.Now.Subtract(player.ThoiGianTuDongLuuVaoKho).TotalMilliseconds >= World.自动存取时间)
			{
				if (player.CoHayKhongNguoiGia != 0)
				{
					player.内挂出售(player);
				}
				player.ThoiGianTuDongLuuVaoKho = DateTime.Now;
				return;
			}
			if ((int)DateTime.Now.Subtract(player.ThoiGianTreoMayDanhQuai).TotalMilliseconds >= World.内挂打怪说话时间)
			{
				if (World.内挂打怪说话内容.Length != 0)
				{
					player.内挂喊话(player, World.内挂打怪说话内容);
				}
				player.ThoiGianTreoMayDanhQuai = DateTime.Now;
			}
			if (World.假人自动结婚 == 1 && (player.CheDoOfflineAutoDanhQuai == 1 || player.CheDoOfflineAutoDanhQuai == 3 || player.CheDoOfflinePvP == 1) && player.KetHonVoiNPCCoThanhCongKhong == 0 && player.FLD_DoiTuongTinhNhan == "")
			{
				player.假人自动结婚();
			}
			if (World.假人加入门派 == 1 && (player.CheDoOfflineAutoDanhQuai == 1 || player.CheDoOfflineAutoDanhQuai == 3 || player.CheDoOfflinePvP == 1))
			{
				player.假人自动加门派();
			}
			if (player.HP_NhanVat <= (int)((double)player.NhanVatToiDa_HP * 0.95))
			{
				int sl = player.NhanVatToiDa_HP - player.HP_NhanVat;
				player.加血(sl);
				player.吃药效果(1000000102);
				player.更新HP_MP_SP();
			}
			if (player.NhanVat_MP <= (int)((double)player.NhanVatToiDa_MP * 0.95))
			{
				player.加魔(20000);
				player.吃药效果(1000000104);
				player.更新HP_MP_SP();
			}
			long num = player.内挂获取自动拾取物品(player);
			if (num != 0L && World.ItmeTeM.ContainsKey(num))
			{
				int num2 = player.GetInventoryEmptySlot(player);
				if (player.CheDoOfflineAutoDanhQuai != 0 || num2 == -1)
				{
					player.内挂拾取物品包(player, num);
				}
				else
				{
					player.假人清理背包();
				}
			}
			float num3 = player.NhanVatToaDo_X - (float)player.ToaDoKhiTreoMayTuDong_X;
			float num4 = player.NhanVatToaDo_Y - (float)player.ToaDoKhiTreoMayTuDong_Y;
			double num5 = (int)Math.Sqrt((double)num3 * (double)num3 + (double)num4 * (double)num4);
			if ((int)num5 > World.离线挂机打怪范围)
			{
				player.离线挂机当前攻击怪物 = 0;
				player.内挂移动包(player, player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y, (float)num5);
				return;
			}
			if ((long)player.HP_NhanVat <= 0L || player.PlayerDeath)
			{
				player.移动(player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y, player.NhanVatToaDo_Z, player.BanDoTreoMayTuDong);
				player.HP_NhanVat = player.NhanVatToiDa_HP;
				player.更新HP_MP_SP();
				player.PlayerDeath = false;
				return;
			}
			if (player.CheDoOfflineAutoDanhQuai == 1)
			{
				player.内挂吃药(player);
				player.内挂移动(player);
				player.内挂加气动点(player);
			}
			if (player.组队id != 0 && player.Player_Job == 5)
			{
				int 武功ID = 501203;
				if (player.Player_Job_leve >= 6)
				{
					if (!player.DanhSachTrangThaiThem.ContainsKey(501501))
					{
						武功ID = 501501;
					}
					else if (!player.DanhSachTrangThaiThem.ContainsKey(501502))
					{
						武功ID = 501502;
					}
					else if (!player.DanhSachTrangThaiThem.ContainsKey(501601))
					{
						武功ID = 501601;
					}
					else if (!player.DanhSachTrangThaiThem.ContainsKey(501602))
					{
						武功ID = 501602;
					}
					else if (!player.DanhSachTrangThaiThem.ContainsKey(501603))
					{
						武功ID = 501603;
					}
				}
				else if (!player.DanhSachTrangThaiThem.ContainsKey(501301))
				{
					武功ID = 501301;
				}
				else if (!player.DanhSachTrangThaiThem.ContainsKey(501303))
				{
					武功ID = 501303;
				}
				else if (!player.DanhSachTrangThaiThem.ContainsKey(501401))
				{
					武功ID = 501401;
				}
				else if (!player.DanhSachTrangThaiThem.ContainsKey(501402))
				{
					武功ID = 501402;
				}
				else if (!player.DanhSachTrangThaiThem.ContainsKey(501403))
				{
					武功ID = 501403;
				}
				player.魔法攻击(武功ID, player.ID_ToanServerCuaNhanVat);
				return;
			}
			if (player.组队id != 0 && player.Player_Job == 4 && !player.DanhSachTrangThaiThem.ContainsKey(401303))
			{
				int 武功ID2 = 401303;
				if (!player.DanhSachTrangThaiThem.ContainsKey(401202))
				{
					武功ID2 = 401202;
				}
				else if (!player.DanhSachTrangThaiThem.ContainsKey(401203))
				{
					武功ID2 = 401203;
				}
				else if (!player.DanhSachTrangThaiThem.ContainsKey(401301))
				{
					武功ID2 = 401301;
				}
				else if (!player.DanhSachTrangThaiThem.ContainsKey(401302))
				{
					武功ID2 = 401302;
				}
				player.魔法攻击(武功ID2, player.ID_ToanServerCuaNhanVat);
				return;
			}
			player.离线挂机当前攻击怪物 = player.内挂自动攻击NPC目标(player, player.ToaDoKhiTreoMayTuDong_X, player.ToaDoKhiTreoMayTuDong_Y);
			if (player.离线挂机当前攻击怪物 > 10000)
			{
				NpcClass npc = MapClass.GetNpc(player.NhanVatToaDo_BanDo, player.离线挂机当前攻击怪物);
				if (npc != null && !npc.NPC死亡 && npc.Rxjh_HP > 0)
				{
					float num6 = player.NhanVatToaDo_X - npc.Rxjh_X;
					float num7 = player.NhanVatToaDo_Y - npc.Rxjh_Y;
					double num8 = (int)Math.Sqrt((double)num6 * (double)num6 + (double)num7 * (double)num7);
					if ((int)num8 <= 30)
					{
						player.内挂攻击包(player);
					}
					else
					{
						player.内挂移动包(player, npc.Rxjh_X, npc.Rxjh_Y, (float)num8);
					}
				}
			}
			else
			{
				player.内挂攻击包(player);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "离线自动打怪出错:" + ex.Message);
		}
	}
}
