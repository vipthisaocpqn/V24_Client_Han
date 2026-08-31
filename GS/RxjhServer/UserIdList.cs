using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer;

public class UserIdList : Form
{
	private int _worldid;

	private PropertyGrid propertyGridNPC;

	private ListView listView1;

	private ColumnHeader columnHeader5;

	private ColumnHeader columnHeader1;

	public int worldid
	{
		get
		{
			return _worldid;
		}
		set
		{
			_worldid = value;
		}
	}

	public UserIdList()
	{
		InitializeComponent();
	}

	private void UserIdList_Load(object sender, EventArgs e)
	{
		try
		{
			if (!World.allConnectedChars.TryGetValue(worldid, out var value))
			{
				return;
			}
			additmes("帐号", value.Userid);
			additmes("名字", value.UserName);
			additmes("元宝", value.FLD_RXPIONT);
			additmes("钻石", value.FLD_RXPIONTX);
			additmes("人物职业", value.Player_Job);
			additmes("人物职业等级", value.Player_Job_leve);
			additmes("人物PK模式", value.CheDoPKCuaNhanVat);
			additmes("人物武勋", value.Player_WuXun);
			additmes("人物善恶", value.NhanVatChinhTa);
			additmes("人物等级", value.Player_Level);
			additmes("人物经验", value.KinhNghiemNhanVat);
			additmes("人物最大经验", value.KinhNghiemToiDaCuaNhanVat);
			additmes("人物钱数", value.Player_Money);
			additmes("人物历练", value.Player_ExpErience);
			additmes("升天历练", value.升天历练数);
			additmes("每日获得武勋", value.NhanCongTrangHangNgay);
			additmes("丢失武勋", value.MatVoCongTrang);
			additmes("PVP_Piont", value.FLD_PVP_Piont);
			additmes("防御--------------------------------", "-------------------");
			additmes("FLD_人物基本_防御", value.FLD_NhanVatCoBan_PhongThu);
			additmes("FLD_防御", value.FLD_PhongThu);
			additmes("FLD_装备_追加_防御", value.FLD_TrangBi_Them_PhongThu);
			additmes("FLD_人物_追加_防御", value.FLD_NhanVat_Them_PhongThu);
			additmes("FLD_人物_气功_防御", value.FLD_NhanVat_KhiCong_PhongThu);
			additmes("FLD_追加百分比_防御", value.FLD_ThemPhanTram_PhongThu);
			additmes("FLD_人物_武功防御力增加百分比", value.FLD_NhanVat_PhanTramPhongThuVoCong);
			additmes("FLD_人物_气功_武功防御力增加百分比", value.FLD_NhanVat_KhiCong_PhanTramPhongThuVoCong);
			additmes("FLD_装备_追加_降低百分比防御", value.FLD_TrangBi_Them_Giam_PhanTramPhongNgu);
			additmes("攻击--------------------------------", "-------------------");
			additmes("FLD_人物基本_攻击", value.FLD_NhanVatCoBan_TanCong);
			additmes("FLD_攻击", value.FLD_TanCong);
			additmes("FLD_装备_追加_攻击", value.FLD_TrangBi_Them_TanCong);
			additmes("FLD_装备_追加_攻击New", value.FLD_TrangBi_Them_TanCong);
			additmes("FLD_人物_追加_攻击", value.FLD_NhanVat_Them_TanCong);
			additmes("FLD_人物_气功_攻击", value.FLD_NhanVat_KhiCong_TanCong);
			additmes("FLD_追加百分比_攻击", value.FLD_ThemPhanTram_TanCong);
			additmes("FLD_人物_武功攻击力增加百分比", value.FLD_NhanVat_PhanTramSucTanCongVoCong);
			additmes("FLD_装备_武功攻击力增加百分比", value.FLD_TrangBi_PhanTramSucTanCongCuaVoCong);
			additmes("FLD_装备_武功攻击力石头百分比", value.FLD_TrangBi_PhanTramSucTanCongCuaVoCong_Ngoc);
			additmes("FLD_人物_气功_武功攻击力增加百分比", value.FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong);
			additmes("FLD_装备_追加_降低百分比攻击", value.FLD_TrangBi_Them_Giam_PhanTramSucTanCong);
			additmes("其他--------------------------------", "-------------------");
			additmes("FLD_人物_气功_命中", value.FLD_NhanVat_KhiCong_ChinhXac);
			additmes("FLD_人物_气功_回避", value.FLD_NhanVat_KhiCong_NeTranh);
			additmes("FLD_人物_追加_命中", value.FLD_NhanVat_Them_ChinhXac);
			additmes("FLD_人物_追加_回避", value.FLD_NhanVat_Them_NeTranh);
			additmes("FLD_人物基本_命中", value.FLD_NhanVatCoBan_ChinhXac);
			additmes("FLD_人物基本_回避", value.FLD_NhanVatCoBan_NeTranh);
			additmes("FLD_体", value.FLD_The);
			additmes("FLD_力", value.FLD_Khi);
			additmes("FLD_命中", value.FLD_ChinhXac);
			additmes("FLD_回避", value.FLD_NeTranh);
			additmes("FLD_心", value.FLD_Tam);
			additmes("FLD_身", value.FLD_Hon);
			additmes("FLD_装备_追加_HP", value.FLD_TrangBi_Them_HP);
			additmes("FLD_装备_追加_MP", value.FLD_TrangBi_Them_MP);
			additmes("FLD_装备_追加_命中", value.FLD_TrangBi_Them_ChinhXac);
			additmes("FLD_装备_追加_回避", value.FLD_TrangBi_Them_NeTranh);
			additmes("FLD_装备_追加_武器_强化", value.FLD_TrangBi_Them_VuKhi_CuongHoa);
			additmes("FLD_装备_追加_气功", value.FLD_TrangBi_Them_KhiCong);
			additmes("FLD_装备_追加_防具_强化", value.FLD_TrangBi_Them_Giap_CuongHoa);
			additmes("FLD_装备_追加_命中百分比", value.FLD_TrangBi_Them_ChinhXacTheoPhanTram);
			additmes("FLD_装备_追加_回避百分比", value.FLD_TrangBi_Them_PhanTramNeTranh);
			additmes("FLD_装备_追加_愤怒", value.FLD_TrangBi_Them_PhanNo);
			additmes("FLD_装备_追加_觉醒", value.FLD_TrangBi_Them_ThucTinh);
			additmes("FLD_装备_追加_初始化愤怒概率百分比", value.FLD_TrangBi_Them_KhoiTao_PhanTramPhanNo);
			additmes("FLD_装备_追加_中毒概率百分比", value.FLD_TrangBi_Them_PhanTramTrungDoc);
			additmes("FLD_装备_降低_伤害值", value.FLD_TrangBi_Giam_SatThuong);
			additmes("FLD_装备_追加_伤害值", value.FLD_TrangBi_Them_SatThuong);
			additmes("FLD_装备_追加_死亡损失经验减少", value.FLD_TrangBi_Them_Giam_KinhNghiemMatKhiChet);
			additmes("FLD_追加百分比_HP上限", value.FLD_ThemPhanTram_HP_Max);
			additmes("FLD_追加百分比_MP上限", value.FLD_ThemPhanTram_MP_Max);
			additmes("FLD_追加百分比_命中", value.FLD_ThemPhanTram_ChinhXac);
			additmes("FLD_追加百分比_回避", value.FLD_NhanVat_ThemPhanTram_NeTranh);
			additmes("人物_HP", value.HP_NhanVat);
			additmes("人物_MP", value.NhanVat_MP);
			additmes("人物_SP", value.NhanVat_SP);
			additmes("人物_气功_追加_HP", value.NhanVat_KhiCong_Them_HP);
			additmes("人物_气功_追加_MP", value.NhanVat_KhiCong_Them_MP);
			additmes("人物_追加_贩卖价格百分比", value.FLD_NhanVat_Them_PhanTramGiaBan);
			additmes("人物_追加_武勋获得量百分比", value.FLD_NhanVat_Them_PhanTramVoCong);
			additmes("人物_追加_吸魂几率百分比", value.FLD_NhanVat_Them_XacSuatHutHon);
			additmes("人物_追加_合成成功率百分比", value.FLD_NhanVat_Them_PhanTramTyLeHopThanh);
			additmes("人物_追加_获得游戏币百分比", value.FLD_NhanVat_Them_GoldTheoPhanTram);
			additmes("人物_追加_经验百分比", value.FLD_NhanVat_Them_KinhNghiemTheoPhanTram);
			additmes("宠物_追加_经验百分比", value.FLD_ThuCung_Them_KinhNghiemTheoPhanTram);
			additmes("人物_追加_物品掉落概率百分比", value.FLD_NhanVat_Them_PhanTramXacSuatRoiVatPham);
			additmes("人物_追加_历练百分比", value.FLD_NhanVat_Them_KyNangTheoPhanTram);
			additmes("所在位置----------------------------", "-------------------");
			additmes("地图ID", value.NhanVatToaDo_BanDo);
			additmes("X坐标", value.NhanVatToaDo_X);
			additmes("Y坐标", value.NhanVatToaDo_Y);
			additmes("帮派信息----------------------------", "-------------------");
			additmes("帮派名字", value.TenBangHoi);
			additmes("帮派Id", value.Id_BangHoi);
			additmes("帮派等级", value.LevelBangHoi);
			additmes("帮派人物等级", value.CapDo_NhanVat_TrongBangHoi);
			additmes("情侣信息----------------------------", "-------------------");
			additmes("情侣名字", value.FLD_DoiTuongTinhNhan);
			additmes("爱情度", value.FLD_TinhNhan_MucDoTinhYeu);
			additmes("爱情度等级", value.FLD_CapDoTinhYeu);
			additmes("夫妻辅助追加防具属性", value.FLD_HoTroVoChong_Them_Giap_ThuocTinh);
			additmes("夫妻辅助追加武器属性", value.FLD_HoTroVoChong_Them_VuKhi_ThuocTinh);
			additmes("夫妻武功攻击力", value.CongLucVoCong_VoChong);
			additmes("夫妻武功攻击力MP", value.CongLucVoCong_VoChong_MP);
			additmes("追加状态----------------------------", "-------------------");
			foreach (LoaiTrangThaiThem value4 in value.DanhSachTrangThaiThem.Values)
			{
				string text = string.Empty;
				if (World.Itme.TryGetValue(value4.FLD_PID, out var value2))
				{
					text = value2.ItmeNAME;
				}
				if (text.Length == 0 && World.TBL_KONGFU.TryGetValue(value4.FLD_PID, out var value3))
				{
					text = value3.FLD_NAME;
				}
				if (value4.FLD_PID == 700014)
				{
					text = "狂风万破";
				}
				if (text.Length == 0)
				{
					switch (value4.FLD_PID)
					{
					case 201:
						text = "异口同声";
						break;
					case 242:
						text = "结婚BUFF";
						break;
					case 700350:
						text = "狂意护体";
						break;
					case 700310:
						text = "遁出逆境";
						break;
					}
				}
				additmes(value4.FLD_PID + "[" + text + "]", value4.npcyd.Interval / 1000.0);
			}
			additmes("追加状态new-------------------------", "-------------------");
			foreach (LoaiTrangThaiThemMoi value5 in value.DanhSachTrangThaiThemMoi.Values)
			{
				string text2 = string.Empty;
				string text3 = string.Empty;
				switch (value5.FLD_PID)
				{
				case 1:
					text2 = "攻击力增加";
					break;
				case 2:
					text2 = "防御力增加";
					break;
				case 3:
					text2 = "生命值上限";
					break;
				case 4:
					text2 = "内功值上限";
					break;
				case 5:
					text2 = "命中率增加";
					break;
				case 6:
					text2 = "回避率增加";
					break;
				case 7:
					text2 = "武功攻击力增加";
					break;
				case 8:
					text2 = "武功防御力增加";
					break;
				case 9:
					text2 = "经验值获得增加";
					break;
				case 10:
					text2 = "强化合成成功率增加";
					break;
				case 11:
					text2 = "属性增加";
					break;
				case 12:
					text2 = "游戏币获得增加";
					break;
				case 13:
					text2 = "物品掉率增加";
					break;
				case 14:
					text2 = "所有气功增加";
					break;
				case 15:
					text2 = "历练值获得增加";
					break;
				}
				if (value5.数量类型 == 2)
				{
					text3 = "%";
				}
				additmes(value5.FLD_PID + "[" + text2 + "]", value5.数量 + text3 + "|" + value5.npcyd.Interval / 1000.0);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "人物列表出错1" + ex);
		}
	}

	public void additmes(string a, object b)
	{
		string[] array = new string[2];
		try
		{
			array[0] = a;
			array[1] = b.ToString();
			listView1.Items.Insert(listView1.Items.Count, new ListViewItem(array));
		}
		catch (Exception exLog) { Form1.WriteLine(6, "[UserIdList.additmes] " + exLog.Message); }
	}

	private void InitializeComponent()
	{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserIdList));
            this.propertyGridNPC = new System.Windows.Forms.PropertyGrid();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SuspendLayout();
            // 
            // propertyGridNPC
            // 
            this.propertyGridNPC.Location = new System.Drawing.Point(313, 127);
            this.propertyGridNPC.Margin = new System.Windows.Forms.Padding(2);
            this.propertyGridNPC.Name = "propertyGridNPC";
            this.propertyGridNPC.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGridNPC.Size = new System.Drawing.Size(174, 59);
            this.propertyGridNPC.TabIndex = 7;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader1});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(0, 0);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(378, 627);
            this.listView1.TabIndex = 8;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "名称";
            this.columnHeader5.Width = 228;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "数据";
            this.columnHeader1.Width = 127;
            // 
            // UserIdList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(378, 627);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.propertyGridNPC);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "UserIdList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UserIdList";
            this.Load += new System.EventHandler(this.UserIdList_Load);
            this.ResumeLayout(false);

	}
}
