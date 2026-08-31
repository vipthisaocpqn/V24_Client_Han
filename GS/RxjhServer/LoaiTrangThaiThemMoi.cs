using System;
using System.Timers;

namespace RxjhServer;

public class LoaiTrangThaiThemMoi : IDisposable
{
	public System.Timers.Timer npcyd;

	public DateTime time;

	public Players Play;

	private int _FLD_PID;

	private int _数量;

	private int _数量类型;

	public int FLD_PID
	{
		get
		{
			return _FLD_PID;
		}
		set
		{
			_FLD_PID = value;
		}
	}

	public int 数量
	{
		get
		{
			return _数量;
		}
		set
		{
			_数量 = value;
		}
	}

	public int 数量类型
	{
		get
		{
			return _数量类型;
		}
		set
		{
			_数量类型 = value;
		}
	}

	public int FLD_sj => getsj();

	public int getsj()
	{
		return (int)time.Subtract(DateTime.Now).TotalMilliseconds;
	}

	public void Dispose()
	{
		if (npcyd != null)
		{
			npcyd.Enabled = false;
			npcyd.Close();
			npcyd.Dispose();
			npcyd = null;
		}
		Play = null;
	}

	public LoaiTrangThaiThemMoi(Players Play_, int 物品ID, int 时间, int 数量, int 数量类型)
	{
		FLD_PID = 物品ID;
		this.数量 = 数量;
		this.数量类型 = 数量类型;
		time = DateTime.Now;
		time = time.AddMilliseconds(时间);
		Play = Play_;
		npcyd = new System.Timers.Timer(时间);
		npcyd.Elapsed += 时间结束事件2;
		npcyd.Enabled = true;
		npcyd.AutoReset = false;
	}

	public void 时间结束事件2(object source, ElapsedEventArgs e)
	{
		时间结束事件();
	}

	public void 时间结束事件()
	{
		if (npcyd != null)
		{
			npcyd.Enabled = false;
			npcyd.Close();
			npcyd.Dispose();
			npcyd = null;
		}
		if (Play == null)
		{
			Dispose();
			return;
		}
		if (!Play.DangThoat && Play.Client.Running)
		{
			try
			{
				switch (FLD_PID)
				{
				case 1:
					if (数量类型 == 2)
					{
						Play.delFLD_追加百分比_攻击(0.01 * (double)数量);
						if (Play.FLD_ThemPhanTram_TanCong < 0.0)
						{
							Play.FLD_ThemPhanTram_TanCong = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						Play.FLD_NhanVat_Them_TanCong -= 数量;
						if (Play.FLD_NhanVat_Them_TanCong < 0)
						{
							Play.FLD_NhanVat_Them_TanCong = 0;
						}
					}
					Play.UpdateSkillsAndStatus();
					break;
				case 2:
					if (数量类型 == 2)
					{
						Play.delFLD_追加百分比_防御(0.01 * (double)数量);
						if (Play.FLD_ThemPhanTram_PhongThu < 0.0)
						{
							Play.FLD_ThemPhanTram_PhongThu = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						Play.FLD_NhanVat_Them_PhongThu -= 数量;
						if (Play.FLD_NhanVat_Them_PhongThu < 0)
						{
							Play.FLD_NhanVat_Them_PhongThu = 0;
						}
					}
					Play.UpdateSkillsAndStatus();
					break;
				case 3:
					if (数量类型 == 2)
					{
						Play.FLD_ThemPhanTram_HP_Max -= 0.01 * (double)数量;
						if (Play.FLD_ThemPhanTram_HP_Max < 0.0)
						{
							Play.FLD_ThemPhanTram_HP_Max = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						Play.NhanVatThemToiDa_HP -= 数量;
						if (Play.NhanVatThemToiDa_HP < 0)
						{
							Play.NhanVatThemToiDa_HP = 0;
						}
					}
					if (Play.HP_NhanVat > Play.NhanVatToiDa_HP)
					{
						Play.HP_NhanVat = Play.NhanVatToiDa_HP;
					}
					Play.更新HP_MP_SP();
					break;
				case 4:
					if (数量类型 == 2)
					{
						Play.FLD_ThemPhanTram_MP_Max -= 0.01 * (double)数量;
						if (Play.FLD_ThemPhanTram_MP_Max < 0.0)
						{
							Play.FLD_ThemPhanTram_MP_Max = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						Play.NhanVatThemToiDa_MP -= 数量;
						if (Play.NhanVatThemToiDa_MP < 0)
						{
							Play.NhanVatThemToiDa_MP = 0;
						}
					}
					if (Play.NhanVat_MP > Play.NhanVatToiDa_MP)
					{
						Play.NhanVat_MP = Play.NhanVatToiDa_MP;
					}
					Play.更新HP_MP_SP();
					break;
				case 5:
					if (数量类型 == 2)
					{
						Play.FLD_ThemPhanTram_ChinhXac -= 0.01 * (double)数量;
						if (Play.FLD_ThemPhanTram_ChinhXac < 0.0)
						{
							Play.FLD_ThemPhanTram_ChinhXac = 0.0;
						}
						Play.UpdateSkillsAndStatus();
					}
					else if (数量类型 == 1)
					{
						Play.FLD_NhanVat_Them_ChinhXac -= 数量;
						if (Play.FLD_NhanVat_Them_ChinhXac < 0)
						{
							Play.FLD_NhanVat_Them_ChinhXac = 0;
						}
						Play.UpdateSkillsAndStatus();
					}
					break;
				case 6:
					if (数量类型 == 2)
					{
						Play.FLD_NhanVat_ThemPhanTram_NeTranh -= 0.01 * (double)数量;
						if (Play.FLD_NhanVat_ThemPhanTram_NeTranh < 0.0)
						{
							Play.FLD_NhanVat_ThemPhanTram_NeTranh = 0.0;
						}
						Play.UpdateSkillsAndStatus();
					}
					else if (数量类型 == 1)
					{
						Play.FLD_NhanVat_Them_NeTranh -= 数量;
						if (Play.FLD_NhanVat_Them_NeTranh < 0)
						{
							Play.FLD_NhanVat_Them_NeTranh = 0;
						}
						Play.UpdateSkillsAndStatus();
					}
					break;
				case 7:
					if (数量类型 == 2)
					{
						Play.FLD_NhanVat_PhanTramSucTanCongVoCong -= 0.01 * (double)数量;
						if (Play.FLD_NhanVat_PhanTramSucTanCongVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
						}
					}
					Play.UpdateSkillsAndStatus();
					break;
				case 8:
					if (数量类型 == 2)
					{
						Play.FLD_NhanVat_PhanTramPhongThuVoCong -= 0.01 * (double)数量;
						if (Play.FLD_NhanVat_PhanTramPhongThuVoCong < 0.0)
						{
							Play.FLD_NhanVat_PhanTramPhongThuVoCong = 0.0;
						}
					}
					else if (数量类型 == 1)
					{
						Play.FLD_NhanVat_Them_NeTranh -= 数量;
						if (Play.FLD_NhanVat_Them_NeTranh < 0)
						{
							Play.FLD_NhanVat_Them_NeTranh = 0;
						}
						Play.UpdateSkillsAndStatus();
					}
					Play.UpdateSkillsAndStatus();
					break;
				case 9:
					if (数量类型 == 2)
					{
						Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram -= 0.01 * (double)数量;
						if (Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
						}
					}
					break;
				case 10:
					if (数量类型 == 2)
					{
						Play.FLD_NhanVat_Them_PhanTramTyLeHopThanh -= 0.01 * (double)数量;
					}
					break;
				case 12:
					if (数量类型 == 2)
					{
						Play.FLD_NhanVat_Them_GoldTheoPhanTram -= 0.01 * (double)数量;
					}
					break;
				case 13:
					if (数量类型 == 2)
					{
						Play.FLD_NhanVat_Them_PhanTramXacSuatRoiVatPham -= 0.01 * (double)数量;
					}
					break;
				case 14:
					Play.FLD_NhanVat_Them_KhiCong -= 数量;
					Play.更新气功();
					Play.UpdateSkillsAndStatus();
					break;
				case 15:
					if (数量类型 == 2)
					{
						Play.FLD_NhanVat_Them_KyNangTheoPhanTram -= 0.01 * (double)数量;
						if (Play.FLD_NhanVat_Them_KyNangTheoPhanTram < 0.0)
						{
							Play.FLD_NhanVat_Them_KyNangTheoPhanTram = 0.0;
						}
					}
					break;
				}
				if (Play.DanhSachTrangThaiThemMoi != null)
				{
					Play.DanhSachTrangThaiThemMoi.TryRemove(FLD_PID, out var _);
				}
				Play.状态效果New(FLD_PID, 0, FLD_sj, 数量, 数量类型);
				Dispose();
				return;
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "追加状态New类 时间结束事件 出错：[" + FLD_PID + "]" + ex);
				return;
			}
			finally
			{
				Dispose();
			}
		}
		if (Play.DanhSachTrangThaiThemMoi != null)
		{
			Play.DanhSachTrangThaiThemMoi.Clear();
		}
		Dispose();
	}
}
