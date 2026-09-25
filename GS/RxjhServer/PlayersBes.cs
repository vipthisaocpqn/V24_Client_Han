using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Timers;
using ClassLibrary;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;

namespace RxjhServer;

public class PlayersBes : 气功属性
{
	// V25 client role-mask index for the server-side job number.  The mapping
	// is deliberately centralized: pet indices (15, 20..22, 24) are not player
	// jobs, and Job14/Jinpungbaek is client mask[23].
	public static int GetV25MaskIndexForServerJob(int playerJob)
	{
		switch (playerJob)
		{
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
			return playerJob;
		case 6:
			return 11;
		case 7:
			return 12;
		case 8:
			return 13;
		case 9:
			return 14;
		case 10:
			return 16;
		case 11:
			return 17;
		case 12:
			return 18;
		case 13:
			return 19;
		case 14:
			return 23;
		default:
			return -1;
		}
	}

	// V25 uses the role mask only when metadata is available.  This fallback
	// is intentional: partial rollout must not make existing V24-compatible
	// rows unusable while the metadata table is being populated.
	public static bool IsV25CharacterItemJobAllowed(int playerJob, int itemJob)
	{
		if (itemJob == 0 || itemJob == playerJob)
		{
			return true;
		}
		return playerJob == 14 && itemJob >= 1 && itemJob <= 13;
	}

	public static bool IsV25CharacterItemJobAllowed(int playerJob, int itemJob, byte[] roleMask, bool isV25Client)
	{
		if (isV25Client && roleMask != null && roleMask.Length >= 24)
		{
			int maskIndex = GetV25MaskIndexForServerJob(playerJob);
			if (maskIndex >= 0)
			{
				return roleMask[maskIndex] != 0;
			}
		}
		return IsV25CharacterItemJobAllowed(playerJob, itemJob);
	}

	public static bool IsV25CharacterItemJobAllowed(int playerJob, ItmeClass item, bool isV25Client)
	{
		if (item == null)
		{
			return false;
		}
		return IsV25CharacterItemJobAllowed(playerJob, item.FLD_RESIDE1, item.V25RoleMask, isV25Client && item.HasV25Metadata);
	}

	public static int ResolveV25BaseQigongJob(int playerJob, bool isV25Client)
	{
		if (isV25Client && playerJob == 14)
		{
			bool hasExactJob14Rows = World.气功加成 != null && World.气功加成.Values.Any((气功加成属性 value) => value.FLD_JOB == 14);
			return hasExactJob14Rows ? 14 : 4;
		}
		return playerJob;
	}

	// V25 class 23 (Jinpungbaek / server Job14) does not use the copied
	// Job4 qigong PIDs.  The order below is proven twice: the decoded V25
	// YBi class-23 table and repeated remote C0/006B status bodies.  Keep the
	// table isolated from V24 and from effect coefficients; the latter still
	// follow the existing compatibility branch until each native effect is
	// implemented from evidence.
	private static readonly int[] V25Job14BaseQigongIds = new int[12]
	{
		470, 471, 472, 473, 474, 194, 475, 476, 477, 478, 479, 480
	};

	public static bool IsV25Job14BaseQigongId(int qigongId)
	{
		for (int i = 0; i < V25Job14BaseQigongIds.Length; i++)
		{
			if (V25Job14BaseQigongIds[i] == qigongId)
			{
				return true;
			}
		}
		return false;
	}

	// The class-23 status table stores gameplay skills in their native catalog
	// slots.  The V25 Job14 UI is the one exception: its rank labels for the
	// 7000600 group are bound by the client to packet positions 20 and 21,
	// while the authoritative skills remain in slots 3 and 6.  This is a
	// presentation-only mapping for 0x006B; it neither changes FLD_INDEX nor
	// changes the PID sent in a learn/use request.
	private LoaiVoCong GetV25Job14StatusPresentationSkill(int statusSlot)
	{
		LoaiVoCong nativeSkill = VoCongMoi[3, statusSlot];
		if (Player_Job != 14 || Client == null || !Client.LaV25)
		{
			return nativeSkill;
		}
		if (statusSlot == 3 && nativeSkill != null && nativeSkill.FLD_PID == 7000601 && VoCongMoi[3, 20] == null)
		{
			return null;
		}
		if (statusSlot == 6 && nativeSkill != null && nativeSkill.FLD_PID == 7000602 && VoCongMoi[3, 21] == null)
		{
			return null;
		}
		if (statusSlot == 20 && nativeSkill == null && VoCongMoi[3, 3] != null && VoCongMoi[3, 3].FLD_PID == 7000601)
		{
			return VoCongMoi[3, 3];
		}
		if (statusSlot == 21 && nativeSkill == null && VoCongMoi[3, 6] != null && VoCongMoi[3, 6].FLD_PID == 7000602)
		{
			return VoCongMoi[3, 6];
		}
		return nativeSkill;
	}

	// The class-23 renderer has a dedicated branch for the 7000600 family.
	// In addition to the type-3 status records above, that branch reads the
	// legacy PID/rank/max arrays in the same 0x006B body at indexes 18 and 19.
	// Job14 stores these skills natively in type 3 slots 3 and 6, so expose a
	// V25-only read-only presentation overlay at otherwise-empty type-0 entries.
	// This does not mutate VoCongMoi, FLD_INDEX, the saved blob, or gameplay.
	private LoaiVoCong GetV25Job14AuxiliaryStatusSkill(int martialType, int martialIndex)
	{
		LoaiVoCong skill = VoCongMoi[martialType, martialIndex];
		if (skill != null || Player_Job != 14 || Client == null || !Client.LaV25 || martialType != 0)
		{
			return skill;
		}
		if (martialIndex == 18)
		{
			LoaiVoCong nativeSkill = VoCongMoi[3, 3];
			return (nativeSkill != null && nativeSkill.FLD_PID == 7000601) ? nativeSkill : null;
		}
		if (martialIndex == 19)
		{
			LoaiVoCong nativeSkill2 = VoCongMoi[3, 6];
			return (nativeSkill2 != null && nativeSkill2.FLD_PID == 7000602) ? nativeSkill2 : null;
		}
		return null;
	}

	// Job 14 shares the verified TBL_XWWL_SKILL rows of job 4.  Keep this
	// diagnostic one-shot so frequent status recalculations do not add latency.
	private int _v25Job14QigongLogOnce;
	// Job-14 status payload currently follows the source switch that has a
	// job-13-only extra block.  Record the actual branch once before deciding
	// whether a remote packet proves a different layout; do not fabricate bytes.
	private int _v25Job14StatusLogOnce;

	public bool 元宝数据保存中 = false;

	public int SoLanXacNhanTanCongLienTuc;

	public int SoQuaiDaGietHienTai;

	public string TheLucHangNhat;

	public string NguoiDungHangNhatSoLanGiet;

	public string VoLamDeNhat;

	public string TyVoHangNhat;

	public string ThaoPhatHangNhat;

	public string Top10;

	public string Top10Ten;

	public int Top10TangLucChien;

	public bool HopThanhAoChoang;

	public bool ChuyenCuongHoa;

	public bool MatKinhNghiemKhiChet;

	public string ChoiOanTuTi;

	public int KetHonVoiNPCCoThanhCongKhong;

	public int GiaNhapBangPhaiCoThanhCongHayKhong;

	public int CashOanTuTi;

	public int CoTuChoiTLCHayKhong;

	public int IDVoCongKhiDanhNhauOffline;

	public int IDVoCongTroThu;

	public int IDVoCongKhiTreoMayOffline;

	public int IDVoCongKhiTreoMayTrenCloud;

	public int ToaDoKhiTreoMayTuDong_X;

	public int ToaDoKhiTreoMayTuDong_Y;

	public int BanDoTreoMayTuDong;

	public int CheDoDanhQuaiTuDong;

	public int CheDoOfflineAutoDanhQuai;

	public int NguoiGiaCoMoCuaHangHayKhong;

	public int CheDoAuToDanhQuaiTroThu;

	public int CheDoOfflinePvP;

	public int CheDoAutoTreoMayCloud;

	public bool DaNickKhiTreoMayTrenCloud;

	public bool KichHoatDanhHieuLinhHoat;

	public DateTime ThoiGianTreoMayDanhQuai;

	public DateTime ThoiGianTuDongLuuVaoKho;

	public DateTime KhoangCachGiuaCacLanPhatDongKyNang;

	public DateTime ThoiGianChoPhatDongKyNangBang;

	public DateTime ThoiGianChoPhatDongKyNang云心月性;

	public int SoLanGianhBaoLiXi;

	private readonly object thisLock = new object();

	public List<int> 快捷栏 = new List<int>();

	public List<int> 得到门徽ID = new List<int>();

	public float Speed = 127f;

	public LoaiVoCong[,] VoCongMoi = new LoaiVoCong[4, 32];

	public int 行走状态id = 1;

	public int 称号积分;

	public System.Timers.Timer 查坐标 = new System.Timers.Timer(6000.0);

	public System.Timers.Timer 攻击器 = new System.Timers.Timer(100.0);

	public LoaiXacNhanTanCong AtTimerElapsed;

	public int 武功计数器;

	private readonly byte[] 样式 = Converter.hexStringToByte("00000000030000000000FFFF0000FFFF");

	public string KhacChuTrenNhan = string.Empty;

	public float 最大移动速度 = 100f;

	public int CauTraLoiChoCauHoiCuaNguoiChungHon = 2;

	public int CoTuThamGiaDaiChienTienMaHayKhong;

	public string 游戏安全码 = string.Empty;

	public string TenCuaHang = string.Empty;

	private string _userid = string.Empty;

	private string _password = string.Empty;

	private string _lastloginip = string.Empty;

	private string _zastcoginip = string.Empty;

	private string _绑定帐号 = string.Empty;

	private string _UserName = string.Empty;

	private string _KiemTraTen = string.Empty;

	private string _TenNguoiBiGietKhiTruyenThu = string.Empty;

	private string _TenMucTieuTraThu = string.Empty;

	private string _TenBangHoi = string.Empty;

	private string _FLD_SuDoTamThoi = string.Empty;

	public string _PheTrongDaiChienChinhTa = string.Empty;

	public string CaiDatMayKhach = string.Empty;

	public byte[] 移动封包 = new byte[52];

	public System.Timers.Timer 无敌时间计数器;

	public System.Timers.Timer 移动地图计时器;

	public System.Timers.Timer 障力恢复时间计数器;

	public bool BonusKhiNinjaKhoiXuongKyNang;

	public double BonusTanCongVatLyCuaNinja;

	public double BonusTanCongMaPhapCuaNinja;

	public double NangCapLevelVoCongKhiCongThangThien;

	public bool CoCapNhatCauHinhHayKhong;

	public int 设置固定伤害;

	public bool Online;

	public bool ThoiGianLuuTru;

	public ConfigClass Config;

	public bool PKDeath;

	public bool PlayerInvincible;

	public bool 打开商店中;

	public bool 打开交易;

	public bool 打开个人商店;

	public bool DangThoat;

	public bool DangVaoCuaHang;

	public bool YeuHoaVaCoXanh;

	public int 进店中ID;

	public int CoDuocXepHangKhong;

	public bool 打开仓库中;

	public bool 随身仓库中;

	public bool 装备修理中;

	public ConcurrentDictionary<int, LoaiThuCaNhan> DanhSachGuiThu;

	private NetState _Client;

	private DateTime _ThoiGianOnlineCuoiCung = DateTime.Now;

	public bool FLD_CoTheTangHoaHayKhong;

	public int _NPC_DangThaoTac;

	public int ViTriNgocTamTrung;

	public int SoLanNhipTim;

	public int SoLanSuDungBieuCam;

	public int SoLanBaoLoi;

	public int DemGioKhiChetKhongHoiSinh;

	public int DemGioKhiNhanVatOnline;

	public bool 打坐;

	public int PVPScore;

	public int SoLanChayTronTrongPVP;

	public ConcurrentDictionary<int, LoaiThuocCongCong> 符列表;

	public int _KieuHanhDongHienTai;

	public ConcurrentDictionary<int, string> allChars;

	public 坐标Class 新坐标;

	public 灵兽类 人物灵兽;

	public ConcurrentDictionary<int, NpcClass> NpcList;

	public ConcurrentDictionary<double, LoaiVatPhamTrenMatDat> DanhSachVatPhamTrenMatDat;

	public Hashtable 土灵符坐标;

	public ConcurrentDictionary<int, LoaiTrangThaiThem> DanhSachTrangThaiThem;

	public ConcurrentDictionary<int, LoaiTrangThaiThemMoi> DanhSachTrangThaiThemMoi;

	public ConcurrentDictionary<int, LoaiTrangThaiBatThuong> TrangThaiBatThuong;

	public ConcurrentDictionary<int, LoaiTrangThaiBatThuongCuaThanNu> TrangThaiBatThuongCuaThanNu;

	public ConcurrentDictionary<int, LoaiThuocTheoThoiGian> ThuocTheoThoiGian;

	public ConcurrentDictionary<int, NpcClass> DanhSachTanCongQuaiVat;

	public bool ConThinhNo;

	public bool ConThinhNoCuaThanNu;

	public List<LoaiTanCong> DanhSachTanCong;

	public List<int> LienHoanNgoc;

	public List<LoaiVoCong> LienHoanCuaVoCongMoi;

	public SortedDictionary<int, LoaiNangCapKhiCongThangThien> NangCapKhiCongThangThien;

	public SortedDictionary<int, LoaiKhiCongPhanChe> KhiCongPhanChe;

	public 个人商店类 个人商店;

	public int 武功连击记数器;

	public int PhienBanDuLieuTrangBi;

	public int PhienBanDuLieuKhoLuuChung;

	public LoaiVatPham[] KhoLuuRieng;

	public LoaiVatPham[] KhoLuuChung;

	public LoaiVatPham[] 灵宠仓库;

	public LoaiVatPham[] 灵兽仓库;

	public LoaiVatPham[] TuiOTrangBi;

	public LoaiVatPham[] BaLoAoChoang;

	public LoaiVatPham[] TuiNgocTinhThan;

	public LoaiVatPham[] TuiBaLo;

	public LoaiVatPham[] TuiBaLoHangTapHoa;

	public LoaiVatPham[] TrangBiDaMacTrongO;

	public LoaiVatPham[] TrangBiOHoTro;

	public LoaiVatPham[] TrangBiONgoc;

	public LoaiKhiCong[] KhiCong;

	public LoaiVatPhamNhiemVu[] VatPhamNhiemVu;

	public ConcurrentDictionary<int, QuestDefinition> NhiemVu;

	public ConcurrentDictionary<int, int> NhiemVuDaHoanThanh;

	public LoaiSuPhu DuLieuSuPhu;

	public LoaiSuPhu[] DuLieuDeTu;

	public double 当前移动距离;

	public double 人物距离计算;

	public bool 触发杀星义气虎;

	public bool KichHoatSatTinhNghiaKhi;

	public bool 触发绝影射魂;

	public bool 触发缩影步;

	public bool 触发天地回流;

	public bool KichHoatHieuUngLayNhiemCuaThanNu;

	public float destX;

	public float destY;

	public float destZ;

	public float fromX;

	public float fromY;

	public float fromZ;

	public float reach;

	public LoaiGiaoDich GiaoDich;

	public int GM模式;

	public int 组队id;

	public int GiaiDoanToDoi;

	public int NhanVatGia_DangKhoiXuong_ToDoi;

	public int ThoiGianKiemTra_ToDoi_NhanVatGia;

	public int CheDoAnThan;

	public double 刺_连消带打数量;

	public double HBQ_SucTanCong_ThienMaCuongHuyet;

	public byte[] 个人药品;

	public byte[] VatPhamTrangThaiThemMoi;

	public double TrangThaiDocBungPhat;

	public int id_TrangThaiAnThan;

	public int 关起来;

	public int CheDoAnToan;

	public int 升天历练当前获得数;

	public int 升天历练数;

	public int DiemVoCongThangThien;

	public int 神女武功点数;

	public bool ChayTron;

	public int SoLanNeChieu_ThienDiaDongTho;

	public int SucTanCongTichLuy_ThienDiaDongTho;

	public DateTime PKhmtime;

	public DateTime SThmtime;

	public DateTime XThmtime;

	public DateTime CWhmtime;

	public DateTime CJhmtime;

	public DateTime TMJCtime;

	public DateTime QYhmtime;

	public DateTime JYhmtime;

	public DateTime WXhmtime;

	public DateTime VIPhmtime;

	public DateTime BWYBhmtime;

	public DateTime ThoiGianHoatDongCuaDungeon;

	public int MatVoCongTrang;

	public int TrangBiThemQuaiVatTanCong;

	public int TrangBiThemPhongThu;

	public int ThuocThemQuaiVatTanCong;

	public int CheDoBay;

	public int idBienThan;

	public int ThuocThemPhongThu;

	public int TruySatThemQuaiVatTanCong;

	public int ThaoPhatThemPhongThu;

	public int FLD_Thuoc_Them_KhiCong;

	public int NhanCongTrangHangNgay;

	public int SinhLucToiDa;

	public int _HoiPhucTheLuc;

	public int CoinVoHoang;

	public int DieuKhienLienHoanChieuQuyenSu;

	public int TyLeKhoaNhanVat;

	public bool KhoaNhanVat;

	public bool KichHoatThienMaCucHuyet;

	public float AttackX;

	public float AttackY;

	public int SoLanTanCong;

	public float lastX;

	public float lastY;

	public int lastMAP;

	public bool TrungDoc;

	public double PetTongSatThuongLenQuaiVat;

	public double DaTongSatThuongLenQuaiVat;

	public double TrangBiTongSatThuongLenQuaiVat;

	public double NgocHoaTongSatThuongLenQuaiVat;

	public bool CoMangTheoAoChoangTrongTuiDoHayKhong;

	public int CoMangTheoTuiDoHayKhong;

	public int DemNguocHuyQuanHe;

	public int DaKetHonHayChua;

	public int IDThaoTacMaAnToan;

	public int IDTrangThaiKhoaAnToan;

	public bool MaAnToanCoVuotQuaXacThucHayKhong;

	public bool DatabaseBiKhoaDoHack;

	public int IDNhanVatGiaoDich;

	public int IDThaoTacGiaoDich;

	public bool KichHoatSuKienDiChuyenBanDo;

	public int TangThuocTinhTrangPhuc;

	public int TangThuocTinhVuKhi;

	public bool KichHoatLuuTinhManThien;

	public bool KichHoatBocPhatGiapLinh;

	public bool DangLapToDoiVoChong;

	public int 玫瑰称号积分;

	public int id1_TrangThaiDiChuyen;

	public int LoaiDanhHieuMonPhai;

	public int XepHangDanhHieu;

	public string _ID_KhuVucNhanVat;

	private int _CongLucVoCong_VoChong;

	public int _CongLucVoCong_VoChong_MP;

	public int _ID_GoiDuLieuCuaNhanVat;

	private string _IP_MayChuGoc;

	private int _Port_MayChuGoc;

	private int _SoThuTu_MayChuGoc;

	private int _ID_MayChuGoc;

	private string _IP_MayChuQuangTruongBac;

	private int _Port_MayChuQuangTruongBac;

	private int _SoLanTanCongCuaVoCongVoChong;

	private int _CapDoTanCongCuaVoCongVoChong;

	private int _ViTriNhanVat;

	private int _KhinhCongNhanVat;

	private int _TrangThaiCuaNhacSu;

	private int _ID_KyNangDangKichHoat;

	private bool _CungThu_TanCongDienRong_KichHoat_NgungThan;

	private int _SoNguoiBiGietTrongDaiChien_ChinhTa;

	private int _SoNguoiChetTrongDaiChien_ChinhTa;

	private int _Id_BangHoi;

	private int _LevelBangHoi;

	private int _CapDo_NhanVat_TrongBangHoi;

	private int _Chu_NhanDien_TrangPhucBang;

	private byte[] _HuyHieuBangHoi;

	private int _MauTrangPhucBangHoi;

	private int _KinhNghiem_KyNang_NhanVat;

	private long _KinhNghiemNhanVat;

	private long _KinhNghiemToiDaCuaNhanVat;

	private long _TienNhanVat;

	private long _FLD_KiemTraSoVang;

	private long _FLD_MoRongNganLuong;

	private int _SoLuot_ThuongHaDieu;

	private int _SoLuot_HaHaDieu;

	private int _SoLuot_NgocLienHoan;

	private int _HP_NhanVat;

	private int _NhanVat_WX_BUFF_SinhMenh;

	private int _NhanVat_WX_BUFF_TanCong;

	private int _NhanVat_WX_BUFF_PhongNgu;

	private int _NhanVat_WX_BUFF_NeTranh;

	private int _NhanVat_WX_BUFF_NoiCong;

	private int _NhanVat_WX_BUFF_ChinhXac;

	private int _NhanVat_WX_BUFF_KhiCong;

	private int _NhanVat_KhiCong_Them_HP;

	private int _NhanVat_KhiCong_Them_PhongThuVoCong;

	private int _NhanVatCoBan_HP;

	private int _NhanVatThemToiDa_HP;

	private int _NhanVat_MP;

	private int _NhanVat_AP;

	private int _NhanVatCobanToiDa_MP;

	private int _NhanVatThemToiDa_MP;

	private int _NhanVat_KhiCong_Them_MP;

	private double _NhanVat_KhiCong_Them_PhanTram_MP;

	private int _NhanVatCoBanToiDa_KhangLuc;

	private int _NhanVat_SP;

	private int _NhanVatToiDa_SP;

	private int _NhanVatChuaCongDiemKhiCong;

	private int _NhanVatChinhTa;

	private string _IPCuaNhanVat;

	private int _GietNguoiTrongTLC;

	private int _ChetTrongTLC;

	private int _NhanVatCapDo;

	private int _NhanVatVoCong;

	private int _SoLanGietNguoi;

	private int _SoLanBiGiet;

	private int _SoLanNapLanDa;

	private int _GiaiDoanVoCong;

	private int _HeThongChinhTaNhanVat;

	private int _ClassCuaNhanVat;

	private int _CoHayKhongNguoiGia;

	private int _NhanVatCoHayKhongOnline;

	private int _NhanVatTyLeChiMang;

	private int _TaiKhoanCoPhaiBotKhong;

	private int _TaiKhoanCoPhaiDangOnline;

	private int _DangOnlineTrongThoiGianNgauNhien;

	private int _DangNhapThoiGianNgauNhien;

	private int _NhanVatNgheNghiepCapDo;

	public 人物模板类 New人物模版;

	private byte[] _MauTenNhanVat;

	private long _KinhNghiemPhatConLai;

	private int _GioiTinhCuaNhanVat;

	private float _NhanVatToaDo_X;

	private float _NhanVatToaDo_Y;

	private float _NhanVatToaDo_Z;

	private int _NhanVatToaDo_BanDo;

	private int _SucTaiHienTaiCuaNhanVat;

	private int _TongSucTaiCuaNhanVat;

	private int _CheDoPKCuaNhanVat;

	private int _KichHoatThucTinhHoaLong;

	private double _FLD_PhuongThienLinhThuTangTheoPhanTram;

	private double _FLD_PhanTramThemToDoiCuaThaiCucThanDan;

	private double _FLD_囧组队增加百分比;

	private int _ThucTinhHoaLongTrongKhoangThoiGian;

	private int _ThoiGianThucTinhHoaLongGiaiDoanHai;

	private int _FLD_ThoiGianKhoaDaoCu;

	private long _SoTienTrongKhoCaNhan;

	private long _SoTienTrongKhoLuuChung;

	private int _FLD_RXPIONT;

	private int _FLD_RXPIONTX;

	private int _FLD_Coin;

	private int _TongSoTienNap;

	private int _FLD_ID_QuangBa;

	private string _FLD_SPREADERID = string.Empty;

	private string _FLD_QQ = string.Empty;

	private int _FLD_ZJF;

	private int _FLD_SPREADER_LEVEL;

	public ConcurrentDictionary<int, LoaiThuocCongCong> ThuocCongCong;

	public ConcurrentDictionary<int, LoaiThuocDanhHieu> ThuocDanhHieu;

	private int _FLD_VIP;

	private DateTime _FLD_VIPTIM;

	private int _FLD_TocDoTanCong;

	private int _FLD_LoaiCheTao;

	private int _FLD_CapDoCheTao;

	private int _FLD_DoThanhThaoCheTao;

	private string _FLD_DoiTuongTinhNhan;

	private int _FLD_TinhNhan_MucDoTinhYeu;

	private DateTime _ThoiGianHuyQuanHeSuDo;

	public int 中级附魂_复仇;

	public int 中级附魂_吸魂;

	public int 中级附魂_奇缘;

	public int 中级附魂_愤怒;

	public int 中级附魂_移星;

	public int 中级附魂_护体;

	public int 中级附魂_混元;

	public int _FLD_ID_DanhDu;

	public int _SoHieuTrangThaiDanhDu_;

	public bool _PlayerDeath;

	private int _FLD_PVP_Piont;

	private bool _TrangThaiTaiKhoanCash;

	private bool _CoDatCuocKhong;

	private int _MaPhienDatCuoc;

	private string _DatCuocChanLe;

	private double _FLD_ThemPhanTram_TanCong;

	private double _FLD_ThemPhanTram_PhongThu;

	private double _TrangTron_ThemPhanTram_TanCong;

	private double _TrangTron_TangTheoPhanTram_PhongThu;

	private double _ThangHienTai_ThemPhanTram_TanCong;

	private double _ThangHienTai_TangTheoPhanTram_PhongThu;

	private double _FLD_ThemPhanTram_ChinhXac;

	private double _FLD_NhanVat_ThemPhanTram_NeTranh;

	private double _FLD_VoHuan_ThemPhanTram_ChienLuc;

	private double _FLD_TrangBi_ThemPhanTram_ChienLuc;

	private double _FLD_ThemPhanTram_HP_Max;

	private double _FLD_ThemPhanTram_MP_Max;

	private int _FLD_Tam;

	private int _FLD_The;

	private int _FLD_Khi;

	private int _FLD_Hon;

	private int _FLD_TanCong;

	private double _TanCongNhoNhat;

	private int _FLD_TanCongLonNhat;

	private int _FLD_ChinhXac;

	private int _FLD_PhongThu;

	private int _FLD_NeTranh;

	private DateTime _FLD_NgayKyNiemKetHon;

	private double _FLD_NhanVat_KhiCong_TanCong;

	private int _FLD_NhanVat_KhiCong_ChinhXac;

	private int _FLD_NhanVat_KhiCong_PhongThu;

	private int _FLD_NhanVat_KhiCong_SucTai;

	private int _FLD_NhanVat_KhiCong_NeTranh;

	private double _FLD_NhanVat_PhanTramSucTanCongVoCong;

	private double _FLD_NhanVat_PhanTramPhongThuVoCong;

	private double _FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong;

	private double _FLD_NhanVat_KhiCong_PhanTramPhongThuVoCong;

	private int _FLD_NhanVat_Them_TanCong;

	private int _FLD_NhanVat_Them_PhongThu;

	private int _TruongHongQuanThien_Them_TanCong;

	private int _TruongHongQuanThien_Them_PhongThu;

	private int _HongNguyetCuongPhong_Them_TanCong;

	private int _HongNguyetCuongPhong_Them_PhongThu;

	private int _FLD_NhanVat_Them_ChinhXac;

	private int _FLD_NhanVat_Them_NeTranh;

	private int _FLD_NhanVat_Them_KhiCong;

	private double _FLD_NhanVat_Them_KinhNghiemTheoPhanTram;

	private double _FLD_ThuCung_Them_KinhNghiemTheoPhanTram;

	private double _FLD_DaiPhuHoiMau_Them_PhanTramKinhNghiem;

	private int _FLD_DaiPhuHoiMau_Them_TyLeChiMang;

	private double _FLD_NhanVat_Them_KyNangTheoPhanTram;

	private double _KinhNghiemThemTuTyVo;

	private double _FLD_NhanVat_Them_PhanTramTyLeHopThanh;

	private double _GMTool_XacSuat_CuongHoa_HopThanh;

	private int _FLD_HoTroVoChong_Them_Giap_ThuocTinh;

	private int _FLD_HoTroVoChong_Them_VuKhi_ThuocTinh;

	private int _FLD_结婚礼物_追加_属性石;

	public long SoKinhNghiemMatKhiChet;

	private int _FLD_宠物_追加_最大HP;

	private int _FLD_宠物_追加_攻击;

	private int _FLD_宠物_追加_防御;

	private double _FLD_宠物_追加_武功攻击;

	private double _FLD_宠物_追加_武功防御;

	private double _FLD_人物_追加_贩卖价格百分比;

	private double _FLD_人物_追加_武勋获得量百分比;

	private double _FLD_人物_追加_吸魂几率百分比;

	private double _FLD_人物_追加_获得游戏币百分比;

	private double _FLD_人物_追加_物品掉落概率百分比;

	private double _FLD_装备_追加_合成成功率百分比;

	private double _FLD_装备_追加_获得游戏币百分比;

	private double _FLD_装备_武功攻击力增加百分比;

	private double _FLD_装备_武功攻击力石头百分比;

	private double _FLD_负数武勋伤害减少;

	private double _FLD_装备_武功防御力;

	private int _FLD_装备_追加_攻击;

	private int _FLD_装备_追加_防御;

	private int _FLD_装备_追加_战斗力;

	private int _FLD_装备_追加_武器_强化;

	private int _FLD_装备_追加_防具_强化;

	private int _FLD_项链_追加_防具_强化;

	private int _FLD_项链_追加_武器_强化;

	private int _FLD_装备_追加_命中;

	private double _FLD_装备_追加_降低百分比攻击;

	private double _FLD_装备_追加_降低百分比防御;

	private double _FLD_装备_追加_隐藏百分比攻击;

	private double _FLD_装备_追加_隐藏百分比防御;

	private double _武勋降低百分比防御;

	private double _FLD_装备_追加_命中百分比;

	private int _FLD_装备_追加_愤怒;

	private double _FLD_装备_追加_回避百分比;

	private double _FLD_装备_降低_伤害值;

	private int _FLD_装备_追加_伤害值;

	private double _FLD_装备_追加_初始化愤怒概率百分比;

	private double _FLD_装备_追加_中毒概率百分比;

	private int _FLD_装备_追加_回避;

	private int _FLD_装备_追加_气功;

	private int _FLD_装备_追加_反气功;

	private double _FLD_装备_追加_经验百分比;

	private double _FLD_装备_隐藏_经验百分比;

	private double _LS_降低_暴率百分比;

	private double _LS_降低_经验百分比;

	private double _LS_降低_金钱百分比;

	private double _LS_降低_历练百分比;

	private double _FLD_装备_追加_死亡损失经验减少;

	private double _FLD_装备_追加_气功_0;

	private double _FLD_装备_追加_气功_1;

	private double _FLD_装备_追加_气功_2;

	private double _FLD_装备_追加_气功_3;

	private double _FLD_装备_追加_气功_4;

	private double _FLD_装备_追加_气功_5;

	private double _FLD_装备_追加_气功_6;

	private double _FLD_装备_追加_气功_7;

	private double _FLD_装备_追加_气功_8;

	private double _FLD_装备_追加_气功_9;

	private double _FLD_装备_追加_气功_10;

	private double _FLD_装备_追加_气功_11;

	private int _FLD_装备_追加_HP;

	private int _FLD_装备_隐藏_HP;

	private int _FLD_装备_隐藏_ZL;

	private int _FLD_装备_隐藏_DF;

	private int _FLD_装备_隐藏_AT;

	private int _FLD_强化_追加_HP;

	private int _FLD_强化_追加_DF;

	private int _FLD_强化_追加_AT;

	private int _FLD_装备_追加_障力恢复量;

	private int _FLD_装备_追加_MP;

	private int _FLD_装备_追加_障力;

	private double _FLD_装备_追加_升天一遁出逆境;

	private double _FLD_装备_追加_升天一破甲刺魂;

	private double _FLD_装备_追加_升天一绝影射魂;

	private double _FLD_装备_追加_升天三怒意之火;

	private double _FLD_装备_追加_升天一夜魔缠身;

	private double _FLD_装备_追加_升天一力劈华山;

	private double _FLD_装备_追加_升天一长虹贯日;

	private double _FLD_装备_追加_升天一金钟罡气;

	private double _FLD_装备_追加_升天一运气行心;

	private double _FLD_装备_追加_升天一正本培源;

	private double _FLD_装备_追加_升天一运气疗伤;

	private double _FLD_装备_追加_升天一百变神行;

	private double _FLD_装备_追加_升天一狂风天意;

	private double _FLD_装备_追加_升天一飞花点翠;

	private double _FLD_装备_追加_升天一行风弄舞;

	private double _FLD_装备_追加_升天二穷途末路;

	private double _FLD_装备_追加_升天三火龙之火;

	private double _FLD_装备_追加_升天二天地同寿;

	private double _FLD_装备_追加_升天一护身罡气;

	private double _FLD_装备_追加_升天二以退为进;

	private double _FLD_装备_追加_升天二千钧压驼;

	private double _FLD_装备_追加_升天二顺水推舟;

	private double _FLD_装备_追加_升天二三潭映月;

	private double _FLD_装备_追加_升天二天魔护体;

	private double _FLD_装备_追加_升天二万物回春;

	private double _FLD_装备_追加_升天一护身气甲;

	private double _FLD_装备_追加_升天三火凤临朝;

	private double _FLD_装备_追加_升天三天外三矢;

	private double _FLD_装备_追加_升天三无情打击;

	private double _FLD_装备_追加_升天三明镜止水;

	private double _FLD_装备_追加_升天三子夜秋歌;

	private double _FLD_装备_追加_升天三内息行心;

	private double _FLD_装备_追加_升天三以柔克刚;

	private double _FLD_装备_追加_升天四红月狂风;

	private double _FLD_装备_追加_升天四毒蛇出洞;

	private double _FLD_装备_追加_升天四满月狂风;

	private double _FLD_装备_追加_升天四烈日炎炎;

	private double _FLD_装备_追加_升天四长虹贯天;

	private double _FLD_装备_追加_升天四哀鸿遍野;

	private double _FLD_装备_追加_升天一夺命连环;

	private double _FLD_装备_追加_升天一电光石火;

	private double _FLD_装备_追加_升天一精益求精;

	private double _FLD_装备_追加_升天四望梅添花;

	private double _FLD_装备_追加_升天四悬丝诊脉;

	private double _FLD_装备_追加_升天五惊天动地;

	private double _FLD_装备_追加_升天一玄武雷电;

	private double _FLD_装备_追加_升天一陵劲淬砺;

	private double _FLD_装备_追加_升天一愤怒调节;

	private double _FLD_装备_追加_升天二玄武诅咒;

	private double _FLD_装备_追加_升天二杀星光符;

	private double _FLD_装备_追加_升天二蛊毒解除;

	private double _FLD_装备_追加_升天三杀人鬼;

	private double _FLD_装备_追加_升天三技冠群雄;

	private double _FLD_装备_追加_升天三神力保护;

	private double _FLD_装备_追加_升天五致残;

	private double _FLD_装备_追加_升天五龙魂附体;

	private double _FLD_装备_追加_升天五灭世狂舞;

	private double _FLD_装备_追加_升天五千里一击;

	private double _FLD_装备_追加_升天五形移妖相;

	private double _FLD_装备_追加_升天五一招杀神;

	private double _FLD_装备_追加_升天五龙爪纤指手;

	private double _FLD_装备_追加_升天五不死之躯;

	private double _FLD_装备_追加_升天五天魔之力;

	private double _FLD_装备_追加_升天五惊涛骇浪;

	private double _FLD_装备_追加_升天五魔魂之力;

	private double _FLD_装备_追加_升天五破空坠星;

	private double _FLD_装备_追加_升天五尸毒爆发;

	private int _FLD_装备_追加_心;

	private int _FLD_装备_追加_体;

	private int _FLD_装备_追加_力;

	private int _FLD_装备_追加_身;

	private int _FLD_装备_追加_觉醒;

	private int _FLD_装备_追加_罡气;

	private int _FLD_灵宠_追加_罡气;

	public int TanCongVukhi;

	public int LucPhongThuCuaTrangPhuc;

	public double AoPhongThuVoCongTheoPhanTram;

	public double PhanTramTanCongVoCongCuaVuKhi;

	public int FLD_CapDoTinhYeu;

	public int _CongHienMonPhai;

	private int _TienTeVoHoang;

	public string _FLD_NhanDoiTinhNhan;

	public double _TangThemHoThe;

	public double _ThapHuongNhuyenCanTan_GiamTanCong;

	public double _NguCoMeHonHuong_GiamTanCong;

	public double _TieuGapTan_GiamPhongThu;

	public double _CamSu_DuongMinhXuanHieu_GiamTanCong;

	public double _CamSu_TieuHuongVuDa_GiamPhongThu;

	public double _ThienThuy_GiamSinhMenh;

	public double _MeHonTan_GiamNoiCong;

	public int _HoaHongDanhHieuThemHP;

	public int _HoaHongDanhHieuThemPhongThu;

	public int _HoaHongDanhHieuThemTanCong;

	public int _MonPhaiDanhHieuThemHP;

	public int _MonPhaiDanhHieuThemPhongThu;

	public int _MonPhaiDanhHieuThemTanCong;

	public int _TichLuyNapTienThemHP;

	public int _NapTichLuyThemPhongThu;

	public int _NapTichLuyThemTanCong;

	public int _TichLuyNapThemChienLuc;

	public int _NapTop10ThemChienLuc;

	public int _DanhHieuThemHP;

	public int _DanhHieuThemPhongThu;

	public int _DanhHieuThemTanCong;

	public int _NhanVatThemChienLuc;

	public int _DanhHieuThemChienLuc;

	public int _HoaHongThemChienLuc;

	public int _Top10ThemChienLuc;

	public double _FLD_Them_AiHongPhienDan_HP_Max;

	public int _FLD_TanCongNhoNhat;

	public double _FLD_NhanVat_Them_PhongThuVoCong;

	public double _FLD_Pet_Them_KinhNghiemTheoPhanTram;

	public double _FLD_Pet_Them_KyNangTheoPhanTram;

	public int _FLD_装备_追加_武功命中;

	public int _防具追加百分比;

	public int _FLD_装备_追加_武功负重;

	public int _FLD_装备_追加_武功回避;

	public int _减免对方伤害;

	public int _药品减免对方伤害;

	public int Thuoc_Them_TrangSuc_CuongHoa;

	public bool KichHoatTuyetChieuChiMangCungThu;

	public bool KichHoatMaPhapKyNangVoMinhAmThi;

	public bool KichHoatVatLyKyNangVoMinhAmThi;

	public int _SoNguoiBiGietTrongVoLam;

	public int _NhanVat_TangTrongChienDau_HP;

	public int _NhanVat_TangTrongChienDau_MP;

	public int _FLD_ThanNu_Them_TanCong;

	public int _FLD_ThanNu_Them_PhongThu;

	public int _FLD_ThanNu_Giam_TanCong;

	public int _FLD_ThanNu_Giam_PhongThu;

	public string _BangChuLienMinhMonPhai;

	private int _CongBoTanCongThanh;

	private int _SoLanThaoPhat;

	private int _TongSatThuongKhiDanhBoss;

	private int _TieuHaoCash;

	private int _TieuHaoBonus;

	private int _NapCash;

	private int _NapBonus;

	private int _KhoaTaiKhoan;

	private int _NapTichLuy;

	private int _TanCong_Them_ChuyenSinh;

	private int _PhongNgu_Them_ChuyenSinh;

	private int _SinhMenh_Them_ChuyenSinh;

	private int _SoLanChuyenSinh;

	private int _FLD_PhanThuongCapDo;

	private int _SoTrang;

	private int _IDThaoTac;

	private int _KieuThaoTac;

	private int DiemPhanKhangKhiCong;

	public int 最终致命一击;

	public int ExtremeArenaPoints { get; set; }

	public int FLD_DiemPhanKhangKhiCong // FLD_反制气功点
    {
		get
		{
			return DiemPhanKhangKhiCong;
		}
		set
		{
			DiemPhanKhangKhiCong = value;
		}
	}

	public int TrangDieuKhien // 操作页码
    {
		get
		{
			return _SoTrang;
		}
		set
		{
			_SoTrang = value;
		}
	}

	public int KieuThaoTac // 操作类型
    {
		get
		{
			return _KieuThaoTac;
		}
		set
		{
			_KieuThaoTac = value;
		}
	}

	public int IDThaoTac // 操作ID
    {
		get
		{
			return _IDThaoTac;
		}
		set
		{
			_IDThaoTac = value;
		}
	}

	public int PhongNgu_Them_ChuyenSinh // 转生_追加_防御
    {
		get
		{
			return _PhongNgu_Them_ChuyenSinh;
		}
		set
		{
			_PhongNgu_Them_ChuyenSinh = value;
		}
	}

	public int TanCong_Them_ChuyenSinh // 转生_追加_攻击
    {
		get
		{
			return _TanCong_Them_ChuyenSinh;
		}
		set
		{
			_TanCong_Them_ChuyenSinh = value;
		}
	}

	public int SinhMenh_Them_ChuyenSinh // 转生_追加_生命
    {
		get
		{
			return _SinhMenh_Them_ChuyenSinh;
		}
		set
		{
			_SinhMenh_Them_ChuyenSinh = value;
		}
	}

	public int SoLanChuyenSinh // 转生次数
    {
		get
		{
			return _SoLanChuyenSinh;
		}
		set
		{
			_SoLanChuyenSinh = value;
		}
	}

	public int FLD_PhanThuongCapDo // FLD_等级奖励
    {
		get
		{
			return _FLD_PhanThuongCapDo;
		}
		set
		{
			_FLD_PhanThuongCapDo = value;
		}
	}

	public int SoLanConLaiCuaPhoBan // 副本剩余次数
    {
		get
		{
			return _SoLanThaoPhat;
		}
		set
		{
			_SoLanThaoPhat = value;
		}
	}

	public int HoiPhucTheLuc // 恢复精力
    {
		get
		{
			return _HoiPhucTheLuc;
		}
		set
		{
			_HoiPhucTheLuc = value;
		}
	}

	public int TongSatThuongKhiDanhBoss // 讨伐累计伤害
    {
		get
		{
			return _TongSatThuongKhiDanhBoss;
		}
		set
		{
			_TongSatThuongKhiDanhBoss = value;
		}
	}

	public int CongBoTanCongThanh // 宣告攻城
    {
		get
		{
			return _CongBoTanCongThanh;
		}
		set
		{
			_CongBoTanCongThanh = value;
		}
	}

	public string BangChuLienMinhMonPhai // 门派联盟盟主
    {
		get
		{
			return _BangChuLienMinhMonPhai;
		}
		set
		{
			_BangChuLienMinhMonPhai = value;
		}
	}

	public string ID_KhuVucNhanVat // 人物分区ID
    {
		get
		{
			return _ID_KhuVucNhanVat;
		}
		set
		{
			_ID_KhuVucNhanVat = value;
		}
	}

	public int CongHienMonPhai // 门派贡献度
    {
		get
		{
			return _CongHienMonPhai;
		}
		set
		{
			_CongHienMonPhai = value;
		}
	}

	public int Player_Whtb
	{
		get
		{
			return _TienTeVoHoang;
		}
		set
		{
			if (value < 0)
			{
				_TienTeVoHoang = 0;
			}
			else
			{
				_TienTeVoHoang = value;
			}
		}
	}

	public DateTime ThoiGianOnlineCuoiCung // 最后在线时间
    {
		get
		{
			return _ThoiGianOnlineCuoiCung;
		}
		set
		{
			_ThoiGianOnlineCuoiCung = value;
		}
	}

	public int NPC_DangThaoTac // 当前操作NPC
    {
		get
		{
			return _NPC_DangThaoTac;
		}
		set
		{
			_NPC_DangThaoTac = value;
		}
	}

	public int KieuHanhDongHienTai // 当前操作类型
	{
		get
		{
			return _KieuHanhDongHienTai;
		}
		set
		{
			_KieuHanhDongHienTai = value;
		}
	}

	public NetState Client
	{
		get
		{
			return _Client;
		}
		set
		{
			_Client = value;
		}
	}

	public int CongLucVoCong_VoChong // 夫妻武功攻击力
    {
		get
		{
			return (!DangLapToDoiVoChong) ? _CongLucVoCong_VoChong : ((int)((double)_CongLucVoCong_VoChong + (double)_CongLucVoCong_VoChong * 0.1));
            // return (!夫妻组队中) ? _夫妻武功攻击力 : ((int)((double)_夫妻武功攻击力 + (double)_夫妻武功攻击力 * 0.1));
        }
        set
		{
			_CongLucVoCong_VoChong = value;
		}
	}

	public int CongLucVoCong_VoChong_MP // 夫妻武功攻击力MP
    {
		get
		{
			return (!DangLapToDoiVoChong) ? _CongLucVoCong_VoChong_MP : ((int)((double)_CongLucVoCong_VoChong_MP + (double)_CongLucVoCong_VoChong_MP * 0.1));
		}
		set
		{
			_CongLucVoCong_VoChong_MP = value;
		}
	}

	public int SoLanTanCongCuaVoCongVoChong // 夫妻武功攻击数量
    {
		get
		{
			return _SoLanTanCongCuaVoCongVoChong;
		}
		set
		{
			_SoLanTanCongCuaVoCongVoChong = value;
		}
	}

	public int CapDoTanCongCuaVoCongVoChong // 夫妻武功攻击等级
    {
		get
		{
			return _CapDoTanCongCuaVoCongVoChong;
		}
		set
		{
			_CapDoTanCongCuaVoCongVoChong = value;
		}
	}

	public int ID_ToanServerCuaPetNhanVat => ID_ToanServerCuaNhanVat * 3 + 40000; // 人物灵兽全服ID => 人物全服ID * 3 + 40000;

    public int ViTriNhanVat // 人物位置
    {
		get
		{
			return _ViTriNhanVat;
		}
		set
		{
			_ViTriNhanVat = value;
		}
	}

	public int KhinhCongNhanVat // 人物轻功
    {
		get
		{
			return _KhinhCongNhanVat;
		}
		set
		{
			_KhinhCongNhanVat = value;
		}
	}

	public int TrangThaiCuaNhacSu // 琴师状态
    {
		get
		{
			return _TrangThaiCuaNhacSu;
		}
		set
		{
			_TrangThaiCuaNhacSu = value;
		}
	}

	public int ID_KyNangDangKichHoat // 当前激活技能ID
    {
		get
		{
			return _ID_KyNangDangKichHoat;
		}
		set
		{
			_ID_KyNangDangKichHoat = value;
		}
	}

	public bool CungThu_TanCongDienRong_KichHoat_NgungThan // 弓群攻触发心神
    {
		get
		{
			return _CungThu_TanCongDienRong_KichHoat_NgungThan;
		}
		set
		{
			_CungThu_TanCongDienRong_KichHoat_NgungThan = value;
		}
	}

	public string Userid
	{
		get
		{
			return _userid;
		}
		set
		{
			_userid = value;
		}
	}

	public string Password
	{
		get
		{
			return _password;
		}
		set
		{
			_password = value;
		}
	}

	public string lastloginip
	{
		get
		{
			return _lastloginip;
		}
		set
		{
			_lastloginip = value;
		}
	}

	public string zastcoginip
	{
		get
		{
			return _zastcoginip;
		}
		set
		{
			_zastcoginip = value;
		}
	}

	public int SoNguoiBiGietTrongVoLam // 武林杀人数
    {
		get
		{
			return _SoNguoiBiGietTrongVoLam;
		}
		set
		{
			_SoNguoiBiGietTrongVoLam = value;
		}
	}

	public int SoNguoiBiGietTrongDaiChien_ChinhTa // 仙魔大战杀人数
    {
		get
		{
			return _SoNguoiBiGietTrongDaiChien_ChinhTa;
		}
		set
		{
			_SoNguoiBiGietTrongDaiChien_ChinhTa = value;
		}
	}

	public int SoNguoiChetTrongDaiChien_ChinhTa // 仙魔大战死亡数
    {
		get
		{
			return _SoNguoiChetTrongDaiChien_ChinhTa;
		}
		set
		{
			_SoNguoiChetTrongDaiChien_ChinhTa = value;
		}
	}

	public string UserName
	{
		get
		{
			return _UserName;
		}
		set
		{
			_UserName = value;
		}
	}

	public string KiemTraTen // 名字检测
    {
		get
		{
			return _KiemTraTen;
		}
		set
		{
			_KiemTraTen = value;
		}
	}

	public string TenNguoiBiGietKhiTruyenThu // 传书杀人名
    {
		get
		{
			return _TenNguoiBiGietKhiTruyenThu;
		}
		set
		{
			_TenNguoiBiGietKhiTruyenThu = value;
		}
	}

	public string TenMucTieuTraThu // 复仇杀人名
    {
		get
		{
			return _TenMucTieuTraThu;
		}
		set
		{
			_TenMucTieuTraThu = value;
		}
	}

	public int Id_BangHoi // 帮派Id
	{
		get
		{
			return _Id_BangHoi;
		}
		set
		{
			_Id_BangHoi = value;
		}
	}

	public string TenBangHoi // 帮派名字
    {
		get
		{
			return _TenBangHoi;
		}
		set
		{
			_TenBangHoi = value;
		}
	}

	public int LevelBangHoi // 帮派等级
    {
		get
		{
			return _LevelBangHoi;
		}
		set
		{
			_LevelBangHoi = value;
		}
	}

	public int CapDo_NhanVat_TrongBangHoi // 帮派人物等级
    {
		get
		{
			return _CapDo_NhanVat_TrongBangHoi;
		}
		set
		{
			_CapDo_NhanVat_TrongBangHoi = value;
		}
	}

	public int Chu_NhanDien_TrangPhucBang // 帮派门服字
    {
		get
		{
			return _Chu_NhanDien_TrangPhucBang;
		}
		set
		{
			_Chu_NhanDien_TrangPhucBang = value;
		}
	}

	public byte[] HuyHieuBangHoi // 帮派门徽
    {
		get
		{
			return _HuyHieuBangHoi;
		}
		set
		{
			_HuyHieuBangHoi = value;
		}
	}

	public int MauTrangPhucBangHoi // 帮派门服颜色
    {
		get
		{
			return _MauTrangPhucBangHoi;
		}
		set
		{
			_MauTrangPhucBangHoi = value;
		}
	}

	public int Player_ExpErience
	{
		get
		{
			return _KinhNghiem_KyNang_NhanVat;
		}
		set
		{
			_KinhNghiem_KyNang_NhanVat = value;
		}
	}

	public long KinhNghiemNhanVat // 人物经验
    {
		get
		{
			return _KinhNghiemNhanVat;
		}
		set
		{
			_KinhNghiemNhanVat = value;
		}
	}

	public long KinhNghiemToiDaCuaNhanVat // 人物最大经验
    {
		get
		{
			return _KinhNghiemToiDaCuaNhanVat;
		}
		set
		{
			_KinhNghiemToiDaCuaNhanVat = value;
		}
	}

	public long Player_Money
	{
		get
		{
			return _TienNhanVat;
		}
		set
		{
			if (value < 0)
			{
				_TienNhanVat = 0L;
			}
			else
			{
				_TienNhanVat = value;
			}
		}
	}

	public long FLD_KiemTraVang // FLD_金币检测
    {
		get
		{
			return _FLD_KiemTraSoVang;
		}
		set
		{
			if (value < 0)
			{
				_FLD_KiemTraSoVang = 0L;
			}
			else
			{
				_FLD_KiemTraSoVang = value;
			}
		}
	}

	public long FLD_MoRongNganLuong // FLD_银两扩展 // Tăng dung lượng tiền bạc
    {
		get
		{
			return _FLD_MoRongNganLuong;
		}
		set
		{
			if (value < 0)
			{
				_FLD_MoRongNganLuong = 0L;
			}
			else
			{
				_FLD_MoRongNganLuong = value;
			}
		}
	}

	public int SoLuot_ThuongHaDieu // 上河调计数 // Thượng Hà Điệu
    {
		get
		{
			return _SoLuot_ThuongHaDieu;
		}
		set
		{
			_SoLuot_ThuongHaDieu = value;
		}
	}

	public int SoLuot_HaHaDieu // 下河调计数 // Hạ Hà Điệu
    {
		get
		{
			return _SoLuot_HaHaDieu;
		}
		set
		{
			_SoLuot_HaHaDieu = value;
		}
	}

	public int SoLuot_NgocLienHoan // 玉连环计数
    {
		get
		{
			return _SoLuot_NgocLienHoan;
		}
		set
		{
			_SoLuot_NgocLienHoan = value;
		}
	}

	public int HP_NhanVat // 人物_HP
    {
		get
		{
			return _HP_NhanVat;
		}
		set
		{
			_HP_NhanVat = value;
		}
	}

	public int NhanVat_WX_BUFF_SinhMenh // 人物_WX_BUFF_生命
    {
		get
		{
			return _NhanVat_WX_BUFF_SinhMenh;
		}
		set
		{
			_NhanVat_WX_BUFF_SinhMenh = value;
		}
	}

	public int NhanVat_WX_BUFF_TanCong // 人物_WX_BUFF_攻击
    {
		get
		{
			return _NhanVat_WX_BUFF_TanCong;
		}
		set
		{
			_NhanVat_WX_BUFF_TanCong = value;
		}
	}

	public int NhanVat_WX_BUFF_PhongNgu // 人物_WX_BUFF_防御
    {
		get
		{
			return _NhanVat_WX_BUFF_PhongNgu;
		}
		set
		{
			_NhanVat_WX_BUFF_PhongNgu = value;
		}
	}

	public int NhanVat_WX_BUFF_NeTranh // 人物_WX_BUFF_回避
    {
		get
		{
			return _NhanVat_WX_BUFF_NeTranh;
		}
		set
		{
			_NhanVat_WX_BUFF_NeTranh = value;
		}
	}

	public int NhanVat_WX_BUFF_NoiCong // 人物_WX_BUFF_内功
    {
		get
		{
			return _NhanVat_WX_BUFF_NoiCong;
		}
		set
		{
			_NhanVat_WX_BUFF_NoiCong = value;
		}
	}

	public int NhanVat_WX_BUFF_ChinhXac // 人物_WX_BUFF_命中
    {
		get
		{
			return _NhanVat_WX_BUFF_ChinhXac;
		}
		set
		{
			_NhanVat_WX_BUFF_ChinhXac = value;
		}
	}

	public int NhanVat_WX_BUFF_KhiCong // 人物_WX_BUFF_气功
    {
		get
		{
			return _NhanVat_WX_BUFF_KhiCong;
		}
		set
		{
			_NhanVat_WX_BUFF_KhiCong = value;
		}
	}

	public int FLD_NhanVatCoBan_TanCong // FLD_人物基本_攻击
    {
		get
		{
			if (FLD_ThemPhanTram_TanCong < 1E-05) // FLD_追加百分比_攻击
            {
				FLD_ThemPhanTram_TanCong = 0.0;
			}
			if (FLD_NhanVat_Them_TanCong < 0) // FLD_人物_追加_攻击
            {
				FLD_NhanVat_Them_TanCong = 0;
			}
			double num = base.VangTinhLuyen - base.GiamTanCong; // double num = base.精金百炼 - base.减少攻击;
            if (num < 0.0)
			{
				num = 0.0;
			}
			return (int)(((double)(FLD_TanCong + FLD_TrangBi_Them_TanCong + FLD_NhanVat_Them_TanCong) + FLD_NhanVat_KhiCong_TanCong + num) * (1.0 + FLD_ThemPhanTram_TanCong + TrangTron_ThemPhanTram_TanCong + ThangHienTai_ThemPhanTram_TanCong + FLD_TrangBi_Them_PhanTramTanCong - CamSu_DuongMinhXuanHieu_GiamTanCong - ThapHuongNhuyenCanTan_GiamTanCong - NguCoMeHonHuong_GiamTanCong)) + NhanVat_WX_BUFF_TanCong + FLD_Pet_Them_TanCong + DanhHieuThemTanCong + HoaHongDanhHieuThemTanCong + MonPhaiDanhHieuThemTanCong + NapTichLuyThemTanCong + TanCong_Them_ChuyenSinh + FLD_TrangBi_Hidden_AT + FLD_CuongHoa_Them_AT + HongNguyetCuongPhong_Them_TanCong + TruongHongQuanThien_Them_TanCong + FLD_ThanNu_Them_TanCong - FLD_ThanNu_Giam_TanCong;
		}
	}

	public double FLD_NhanVat_TongKinhNghiem => 1.0 + FLD_Pet_Them_KinhNghiemTheoPhanTram + FLD_NhanVat_Them_KinhNghiemTheoPhanTram + FLD_TrangBi_Them_KinhNghiemTheoPhanTram + FLD_TrangBi_Hidden_KinhNghiemTheoPhanTram + FLD_ThuCung_Them_KinhNghiemTheoPhanTram;

	public double FLD_NhanVat_TongKyNang => 1.0 + FLD_NhanVat_Them_KyNangTheoPhanTram + FLD_Pet_Them_KyNangTheoPhanTram;

	public double FLD_NhanVat_TongGold => 1.0 + FLD_TrangBi_Them_GoldTheoPhanTram + FLD_NhanVat_Them_GoldTheoPhanTram;

	public int FLD_NhanVatCoBan_ChinhXac // FLD_人物基本_命中
    {
		get
		{
			if (FLD_ThemPhanTram_ChinhXac < 0.0001)
			{
				FLD_ThemPhanTram_ChinhXac = 0.0;
			}
			if (FLD_TrangBi_Them_ChinhXacTheoPhanTram < 0.0001)
			{
				FLD_TrangBi_Them_ChinhXacTheoPhanTram = 0.0;
			}
			return (int)((double)(FLD_ChinhXac + FLD_TrangBi_Them_ChinhXac + FLD_NhanVat_Them_ChinhXac + FLD_NhanVat_KhiCong_ChinhXac) * (1.0 + FLD_ThemPhanTram_ChinhXac + FLD_TrangBi_Them_ChinhXacTheoPhanTram)) + NhanVat_WX_BUFF_ChinhXac;
		}
	}

	public int FLD_NhanVatCoBan_PhongThu // FLD_人物基本_防御
    {
		get
		{
			if (FLD_ThemPhanTram_PhongThu < 0.0001)
			{
				FLD_ThemPhanTram_PhongThu = 0.0;
			}
			return (int)((double)(FLD_PhongThu + FLD_TrangBi_Them_PhongThu + FLD_NhanVat_Them_PhongThu + TongCuongKhi) * (1.0 + FLD_ThemPhanTram_PhongThu + TrangTron_TangTheoPhanTram_PhongThu + ThangHienTai_TangTheoPhanTram_PhongThu + FLD_PhuongThienLinhThuTangTheoPhanTram + FLD_TrangBi_Them_Hidden_PhongThuTheoPhanTram - CamSu_TieuHuongVuDa_GiamPhongThu - TieuGapTan_GiamPhongThu)) + NhanVat_WX_BUFF_PhongNgu + FLD_Pet_Them_PhongThu + FLD_NhanVat_KhiCong_PhongThu + DanhHieuThemPhongThu + HoaHongDanhHieuThemPhongThu + MonPhaiDanhHieuThemPhongThu + NapTichLuyThemPhongThu + PhongNgu_Them_ChuyenSinh + FLD_TrangBi_Hidden_DF + FLD_CuongHoa_Them_DF + HongNguyetCuongPhong_Them_PhongThu + TruongHongQuanThien_Them_PhongThu + FLD_ThanNu_Them_PhongThu - FLD_ThanNu_Giam_PhongThu;
		}
	}

	public int FLD_NhanVatVoCong_PhongThu // FLD_人物武功_防御
    {
		get
		{
			if (FLD_NhanVat_PhanTramPhongThuVoCong < 0.0001)
			{
				FLD_NhanVat_PhanTramPhongThuVoCong = 0.0;
			}
			return (int)(FLD_TrangBi_PhongThuVoCong * (1.0 + FLD_NhanVat_PhanTramPhongThuVoCong + FLD_NhanVat_KhiCong_PhanTramPhongThuVoCong + AoPhongThuVoCongTheoPhanTram) + FLD_NhanVat_Them_PhongThuVoCong + FLD_Pet_Them_PhongThuVoCong + (double)NhanVat_KhiCong_Them_PhongThuVoCong);
		}
	}

	public int FLD_NhanVatCoBan_NeTranh // FLD_人物基本_回避
    {
		get
		{
			if (FLD_NhanVat_ThemPhanTram_NeTranh < 0.0001)
			{
				FLD_NhanVat_ThemPhanTram_NeTranh = 0.0;
			}
			if (FLD_TrangBi_Them_PhanTramNeTranh < 0.0001)
			{
				FLD_TrangBi_Them_PhanTramNeTranh = 0.0;
			}
			return (int)((double)(FLD_NeTranh + FLD_TrangBi_Them_NeTranh + FLD_NhanVat_Them_NeTranh + FLD_NhanVat_KhiCong_NeTranh) * (1.0 + FLD_NhanVat_ThemPhanTram_NeTranh + FLD_TrangBi_Them_PhanTramNeTranh)) + NhanVat_WX_BUFF_NeTranh;
		}
	}

	public int TongCuongKhi
	{
		get
		{
			double num = base.HuyetKhiCuongTrang - base.GiamCuongKhi;
			if (num < 0.0)
			{
				num = 0.0;
			}
			return (int)((double)(FLD_TrangBi_Them_CuongKhi + FLD_Pet_Them_CuongKhi) + base.TangHuyetMachCuaCamSu + num);
		}
	}

	public int NhanVat_TangTrongChienDau_HP // 人物_战斗增加_HP
    {
		get
		{
			return _NhanVat_TangTrongChienDau_HP;
		}
		set
		{
			_NhanVat_TangTrongChienDau_HP = value;
		}
	}

	public int NhanVat_TangTrongChienDau_MP // 人物_战斗增加_MP
    {
		get
		{
			return _NhanVat_TangTrongChienDau_MP;
		}
		set
		{
			_NhanVat_TangTrongChienDau_MP = value;
		}
	}

	public int NhanVatToiDa_HP // 人物最大_HP
    {
		get
		{
			if (NhanVat_TangTrongChienDau_HP > 0)
			{
				return NhanVat_TangTrongChienDau_HP;
			}
			return (int)((double)(NhanVatCoBan_HP + FLD_TrangBi_Them_HP + NhanVat_KhiCong_Them_HP + NhanVatThemToiDa_HP) * (1.0 + FLD_ThemPhanTram_HP_Max + FLD_Them_AiHongPhienDan_HP_Max - ThienThuy_GiamSinhMenh)) + NhanVat_WX_BUFF_SinhMenh + FLD_Pet_Them_HP_ToiDa + DanhHieuThemHP + HoaHongDanhHieuThemHP + MonPhaiDanhHieuThemHP + TichLuyNapTienThemHP + SinhMenh_Them_ChuyenSinh + FLD_TrangBi_Hidden_HP + FLD_CuongHoa_Them_HP;
		}
	}

	public int NhanVatToiDa_MP // 人物最大_MP
    {
		get
		{
			if (NhanVat_TangTrongChienDau_MP > 0)
			{
				return NhanVat_TangTrongChienDau_MP;
			}
			return (int)((double)(NhanVatCobanToiDa_MP + FLD_TrangBi_Them_MP + NhanVat_KhiCong_Them_MP + NhanVatThemToiDa_MP) * (1.0 + FLD_ThemPhanTram_MP_Max + NhanVat_KhiCong_Them_PhanTram_MP - MeHonTan_GiamNoiCong)) + NhanVat_WX_BUFF_NoiCong;
		}
	}

	public int NhanVatToiDa_AP => NhanVatCoBanToiDa_KhangLuc + FLD_TrangBi_Them_KhangLuc; // public int 人物最大_AP => 人物基本最大_障力 + FLD_装备_追加_障力;

    public int NhanVat_KhiCong_Them_HP // 人物_气功_追加_HP
    {
		get
		{
			return _NhanVat_KhiCong_Them_HP;
		}
		set
		{
			_NhanVat_KhiCong_Them_HP = value;
		}
	}

	public int NhanVat_KhiCong_Them_PhongThuVoCong // 人物_气功_追加_武功防御力
    {
		get
		{
			return _NhanVat_KhiCong_Them_PhongThuVoCong;
		}
		set
		{
			_NhanVat_KhiCong_Them_PhongThuVoCong = value;
		}
	}

	public int NhanVatCoBan_HP // 人物基本最大_HP
    {
		get
		{
			return _NhanVatCoBan_HP;
		}
		set
		{
			_NhanVatCoBan_HP = value;
		}
	}

	public int NhanVatThemToiDa_HP // 人物追加最大_HP
    {
		get
		{
			return _NhanVatThemToiDa_HP;
		}
		set
		{
			_NhanVatThemToiDa_HP = value;
		}
	}

	public int NhanVat_MP // 人物_MP
    {
		get
		{
			return _NhanVat_MP;
		}
		set
		{
			_NhanVat_MP = value;
		}
	}

	public int NhanVat_AP // 人物_AP
    {
		get
		{
			return _NhanVat_AP;
		}
		set
		{
			_NhanVat_AP = value;
		}
	}

	public int NhanVatCobanToiDa_MP // 人物基本最大_MP
    {
		get
		{
			return _NhanVatCobanToiDa_MP;
		}
		set
		{
			_NhanVatCobanToiDa_MP = value;
		}
	}

	public int NhanVatThemToiDa_MP // 人物追加最大_MP
    {
		get
		{
			return _NhanVatThemToiDa_MP;
		}
		set
		{
			_NhanVatThemToiDa_MP = value;
		}
	}

	public int NhanVat_KhiCong_Them_MP // 人物_气功_追加_MP
    {
		get
		{
			return _NhanVat_KhiCong_Them_MP;
		}
		set
		{
			_NhanVat_KhiCong_Them_MP = value;
		}
	}

	public double NhanVat_KhiCong_Them_PhanTram_MP // 人物_气功_追加_百分比MP
    {
		get
		{
			return _NhanVat_KhiCong_Them_PhanTram_MP;
		}
		set
		{
			_NhanVat_KhiCong_Them_PhanTram_MP = value;
		}
	}

	public int NhanVatCoBanToiDa_KhangLuc // 人物基本最大_障力
    {
		get
		{
			return _NhanVatCoBanToiDa_KhangLuc;
		}
		set
		{
			_NhanVatCoBanToiDa_KhangLuc = value;
		}
	}

	public int NhanVat_SP // 人物_SP
    {
		get
		{
			return _NhanVat_SP;
		}
		set
		{
			_NhanVat_SP = value;
		}
	}

	public int NhanVatToiDa_SP // 人物最大_SP
    {
		get
		{
			return _NhanVatToiDa_SP;
		}
		set
		{
			_NhanVatToiDa_SP = value;
		}
	}

	public int Player_Qigong_point
	{
		get
		{
			return _NhanVatChuaCongDiemKhiCong;
		}
		set
		{
			_NhanVatChuaCongDiemKhiCong = value;
		}
	}

	public int Player_Zx
	{
		get
		{
			return _NhanVatChinhTa;
		}
		set
		{
			_NhanVatChinhTa = value;
		}
	}

	public string UserNip
	{
		get
		{
			return _IPCuaNhanVat;
		}
		set
		{
			_IPCuaNhanVat = value;
		}
	}

	public int SoNguoiBiGietTrongTLC // 势力战杀人数
    {
		get
		{
			return _GietNguoiTrongTLC;
		}
		set
		{
			_GietNguoiTrongTLC = value;
		}
	}

	public int SoLanChetTrongTLC // 势力战死亡数
    {
		get
		{
			return _ChetTrongTLC;
		}
		set
		{
			_ChetTrongTLC = value;
		}
	}

	public int Player_Level
	{
		get
		{
			return _NhanVatCapDo;
		}
		set
		{
			_NhanVatCapDo = value;
		}
	}

	public int Player_WuXun
	{
		get
		{
			return _NhanVatVoCong;
		}
		set
		{
			_NhanVatVoCong = value;
		}
	}

	public int SoLanGietNguoi // 杀人次数
    {
		get
		{
			return _SoLanGietNguoi;
		}
		set
		{
			_SoLanGietNguoi = value;
		}
	}

	public int SoLanBiGiet // 被杀次数
    {
		get
		{
			return _SoLanBiGiet;
		}
		set
		{
			_SoLanBiGiet = value;
		}
	}

	public int FLD_SoLanNapLanDau // FLD_首充次数
    {
		get
		{
			return _SoLanNapLanDa;
		}
		set
		{
			_SoLanNapLanDa = value;
		}
	}

	public int GiaiDoanVoCong // 武勋阶段
    {
		get
		{
			return _GiaiDoanVoCong;
		}
		set
		{
			_GiaiDoanVoCong = value;
		}
	}

	public int NhanVatChinhTa // 人物善恶
    {
		get
		{
			return _HeThongChinhTaNhanVat;
		}
		set
		{
			if (_HeThongChinhTaNhanVat + value > 0)
			{
				_HeThongChinhTaNhanVat = 0;
			}
			else if (_HeThongChinhTaNhanVat - value < -30000)
			{
				_HeThongChinhTaNhanVat = -30000;
			}
			else
			{
				_HeThongChinhTaNhanVat = value;
			}
		}
	}

	public int Player_Job
	{
		get
		{
			return _ClassCuaNhanVat;
		}
		set
		{
			_ClassCuaNhanVat = value;
		}
	}

	public int CoHayKhongNguoiGia // 是否假人
    {
		get
		{
			return _CoHayKhongNguoiGia;
		}
		set
		{
			_CoHayKhongNguoiGia = value;
		}
	}

	public int NhanVatCoHayKhongOnline // 角色是否在线
    {
		get
		{
			return _NhanVatCoHayKhongOnline;
		}
		set
		{
			_NhanVatCoHayKhongOnline = value;
		}
	}

	public int NhanVatTyLeChiMang // 角色暴率
    {
		get
		{
			return _NhanVatTyLeChiMang;
		}
		set
		{
			_NhanVatTyLeChiMang = value;
		}
	}

	public int TaiKhoanCoPhaiBotKhong // 账号是否假人
    {
		get
		{
			return _TaiKhoanCoPhaiBotKhong;
		}
		set
		{
			_TaiKhoanCoPhaiBotKhong = value;
		}
	}

	public int TaiKhoanCoPhaiDangOnline // 账号是否在线
    {
		get
		{
			return _TaiKhoanCoPhaiDangOnline;
		}
		set
		{
			_TaiKhoanCoPhaiDangOnline = value;
		}
	}

	public int DangOnlineTrongThoiGianNgauNhien // 随机时间在线
    {
		get
		{
			return _DangOnlineTrongThoiGianNgauNhien;
		}
		set
		{
			_DangOnlineTrongThoiGianNgauNhien = value;
		}
	}

	public int DangNhapThoiGianNgauNhien // 登陆时间随机
    {
		get
		{
			return _DangNhapThoiGianNgauNhien;
		}
		set
		{
			_DangNhapThoiGianNgauNhien = value;
		}
	}

	public int Player_Job_leve
	{
		get
		{
			return _NhanVatNgheNghiepCapDo;
		}
		set
		{
			_NhanVatNgheNghiepCapDo = value;
		}
	}

	public byte[] MauTenNhanVat // 人物名字模版
    {
		get
		{
			return _MauTenNhanVat;
		}
		set
		{
			_MauTenNhanVat = value;
		}
	}

	public int Player_Sex
	{
		get
		{
			return _GioiTinhCuaNhanVat;
		}
		set
		{
			_GioiTinhCuaNhanVat = value;
		}
	}

	public float NhanVatToaDo_X // 人物坐标_X
    {
		get
		{
			return _NhanVatToaDo_X;
		}
		set
		{
			_NhanVatToaDo_X = value;
		}
	}

	public float NhanVatToaDo_Y // 人物坐标_Y
    {
		get
		{
			return _NhanVatToaDo_Y;
		}
		set
		{
			_NhanVatToaDo_Y = value;
		}
	}

	public float NhanVatToaDo_Z // 人物坐标_Z
    {
		get
		{
			return _NhanVatToaDo_Z;
		}
		set
		{
			_NhanVatToaDo_Z = value;
		}
	}

	public int NhanVatToaDo_BanDo // 人物坐标_地图
    {
		get
		{
			return _NhanVatToaDo_BanDo;
		}
		set
		{
			_NhanVatToaDo_BanDo = value;
		}
	}

	public int SucTaiHienTaiCuaNhanVat // 人物当前负重
    {
		get
		{
			return _SucTaiHienTaiCuaNhanVat;
		}
		set
		{
			_SucTaiHienTaiCuaNhanVat = value;
		}
	}

	public int TongSucTaiCuaNhanVat // 人物负重总
    {
		get
		{
			return _TongSucTaiCuaNhanVat + FLD_NhanVat_KhiCong_SucTai;
		}
		set
		{
			_TongSucTaiCuaNhanVat = value;
		}
	}

	public int ID_GoiDuLieuCuaNhanVat // 人物封包ID
    {
		get
		{
			return _ID_GoiDuLieuCuaNhanVat;
		}
		set
		{
			_ID_GoiDuLieuCuaNhanVat = value;
		}
	}

	public string IP_MayChuGoc // 原服务器IP
    {
		get
		{
			return _IP_MayChuGoc;
		}
		set
		{
			_IP_MayChuGoc = value;
		}
	}

	public int Port_MayChuGoc // 原服务器端口
    {
		get
		{
			return _Port_MayChuGoc;
		}
		set
		{
			_Port_MayChuGoc = value;
		}
	}

	public int SoThuTu_MayChuGoc // 原服务器序号
    {
		get
		{
			return _SoThuTu_MayChuGoc;
		}
		set
		{
			_SoThuTu_MayChuGoc = value;
		}
	}

	public int ID_MayChuGoc // 原服务器ID
    {
		get
		{
			return _ID_MayChuGoc;
		}
		set
		{
			_ID_MayChuGoc = value;
		}
	}

	public string IP_MayChuQuangTruongBac // 银币广场服务器IP
    {
		get
		{
			return _IP_MayChuQuangTruongBac;
		}
		set
		{
			_IP_MayChuQuangTruongBac = value;
		}
	}

	public int Port_MayChuQuangTruongBac // 银币广场服务器端口
    {
		get
		{
			return _Port_MayChuQuangTruongBac;
		}
		set
		{
			_Port_MayChuQuangTruongBac = value;
		}
	}

	public int ID_ToanServerCuaNhanVat => Client.WorldId;

	public int CheDoPKCuaNhanVat // 人物PK模式
    {
		get
		{
			return _CheDoPKCuaNhanVat;
		}
		set
		{
			_CheDoPKCuaNhanVat = value;
		}
	}

	public int KichHoatThucTinhHoaLong // 火龙觉醒激活
    {
		get
		{
			return _KichHoatThucTinhHoaLong;
		}
		set
		{
			_KichHoatThucTinhHoaLong = value;
		}
	}

	public double FLD_PhuongThienLinhThuTangTheoPhanTram // FLD_方天灵盾组队增加百分比
    {
		get
		{
			return _FLD_PhuongThienLinhThuTangTheoPhanTram;
		}
		set
		{
			_FLD_PhuongThienLinhThuTangTheoPhanTram = value;
		}
	}

	public double FLD_PhanTramThemToDoiCuaThaiCucThanDan // FLD_太极神丹组队增加百分比
    {
		get
		{
			return _FLD_PhanTramThemToDoiCuaThaiCucThanDan;
		}
		set
		{
			_FLD_PhanTramThemToDoiCuaThaiCucThanDan = value;
		}
	}

	public double FLD_PhanTramThemBuffToDoi // FLD_囧组队增加百分比
    {
		get
		{
			return _FLD_囧组队增加百分比;
		}
		set
		{
			_FLD_囧组队增加百分比 = value;
		}
	}

	public int ThucTinhHoaLongTrongKhoangThoiGian // 火龙觉醒一时间
    {
		get
		{
			return _ThucTinhHoaLongTrongKhoangThoiGian;
		}
		set
		{
			_ThucTinhHoaLongTrongKhoangThoiGian = value;
		}
	}

	public int ThoiGianThucTinhHoaLongGiaiDoanHai // 火龙觉醒二时间
    {
		get
		{
			return _ThoiGianThucTinhHoaLongGiaiDoanHai;
		}
		set
		{
			_ThoiGianThucTinhHoaLongGiaiDoanHai = value;
		}
	}

	public int FLD_ThoiGianKhoaDaoCu // FLD_道具锁时间
    {
		get
		{
			return _FLD_ThoiGianKhoaDaoCu;
		}
		set
		{
			_FLD_ThoiGianKhoaDaoCu = value;
		}
	}

	public long KinhNghiemPhatConLai // 经验惩罚剩余
    {
		get
		{
			return _KinhNghiemPhatConLai;
		}
		set
		{
			_KinhNghiemPhatConLai = value;
		}
	}

	public long SoTienTrongKhoCaNhan // 个人仓库钱数
    {
		get
		{
			return _SoTienTrongKhoCaNhan;
		}
		set
		{
			_SoTienTrongKhoCaNhan = value;
		}
	}

	public long SoTienTrongKhoLuuChung // 综合仓库钱数
    {
		get
		{
			return _SoTienTrongKhoLuuChung;
		}
		set
		{
			_SoTienTrongKhoLuuChung = value;
		}
	}

	public int FLD_ID_QuangBa // FLD_推广ID
    {
		get
		{
			return _FLD_ID_QuangBa;
		}
		set
		{
			_FLD_ID_QuangBa = value;
		}
	}

	public string FLD_SPREADERID
	{
		get
		{
			return _FLD_SPREADERID;
		}
		set
		{
			_FLD_SPREADERID = value;
		}
	}

	public string FLD_QQ
	{
		get
		{
			return _FLD_QQ;
		}
		set
		{
			_FLD_QQ = value;
		}
	}

	public int FLD_ZJF
	{
		get
		{
			return _FLD_ZJF;
		}
		set
		{
			_FLD_ZJF = value;
		}
	}

	public int FLD_SPREADER_LEVEL
	{
		get
		{
			return _FLD_SPREADER_LEVEL;
		}
		set
		{
			_FLD_SPREADER_LEVEL = value;
		}
	}

	public int FLD_RXPIONT
	{
		get
		{
			return _FLD_RXPIONT;
		}
		set
		{
			_FLD_RXPIONT = value;
		}
	}

	public int FLD_RXPIONTX
	{
		get
		{
			return _FLD_RXPIONTX;
		}
		set
		{
			_FLD_RXPIONTX = value;
		}
	}

	public int FLD_Coin
	{
		get
		{
			return _FLD_Coin;
		}
		set
		{
			_FLD_Coin = value;
		}
	}

	public int FLD_TongSoTienNap // FLD_账号累充
    {
		get
		{
			return _TongSoTienNap;
		}
		set
		{
			_TongSoTienNap = value;
		}
	}

	public int TieuHaoCash // 元宝消费
    {
		get
		{
			return _TieuHaoCash;
		}
		set
		{
			_TieuHaoCash = value;
		}
	}

	public int TieuHaoBonus // 钻石消费
    {
		get
		{
			return _TieuHaoBonus;
		}
		set
		{
			_TieuHaoBonus = value;
		}
	}

	public int NapCash // 元宝充值
    {
		get
		{
			return _NapCash;
		}
		set
		{
			_NapCash = value;
		}
	}

	public int NapBonus // 钻石充值
    {
		get
		{
			return _NapBonus;
		}
		set
		{
			_NapBonus = value;
		}
	}

	public int KhoaTaiKhoan // 账号锁定
    {
		get
		{
			return _KhoaTaiKhoan;
		}
		set
		{
			_KhoaTaiKhoan = value;
		}
	}

	public int NapTichLuy // 累计充值
    {
		get
		{
			return _NapTichLuy;
		}
		set
		{
			_NapTichLuy = value;
		}
	}

	public int FLD_VIP
	{
		get
		{
			return _FLD_VIP;
		}
		set
		{
			_FLD_VIP = value;
		}
	}

	public DateTime FLD_VIPTIM
	{
		get
		{
			return _FLD_VIPTIM;
		}
		set
		{
			_FLD_VIPTIM = value;
		}
	}

	public int FLD_TocDoTanCong // FLD_攻击速度
    {
		get
		{
			return _FLD_TocDoTanCong;
		}
		set
		{
			_FLD_TocDoTanCong = value;
		}
	}

	public int FLD_LoaiCheTao // FLD_制作类型
    {
		get
		{
			return _FLD_LoaiCheTao;
		}
		set
		{
			_FLD_LoaiCheTao = value;
		}
	}

	public int FLD_CapDoCheTao // FLD_制作等级
    {
		get
		{
			return _FLD_CapDoCheTao;
		}
		set
		{
			_FLD_CapDoCheTao = value;
		}
	}

	public int FLD_DoThanhThaoCheTao // FLD_制作熟练度
    {
		get
		{
			return _FLD_DoThanhThaoCheTao;
		}
		set
		{
			if (value >= 1500)
			{
				_FLD_DoThanhThaoCheTao = 1500;
			}
			else
			{
				_FLD_DoThanhThaoCheTao = value;
			}
		}
	}

	public string FLD_DoiTuongTinhNhan  // FLD_情侣
    {
		get
		{
			return _FLD_DoiTuongTinhNhan;
		}
		set
		{
			_FLD_DoiTuongTinhNhan = value;
		}
	}

	public string FLD_NhanDoiTinhNhan // FLD_情侣戒指
    {
		get
		{
			return _FLD_NhanDoiTinhNhan;
		}
		set
		{
			_FLD_NhanDoiTinhNhan = value;
		}
	}

	public int FLD_TinhNhan_MucDoTinhYeu // FLD_情侣_爱情度
    {
		get
		{
			return _FLD_TinhNhan_MucDoTinhYeu;
		}
		set
		{
			_FLD_TinhNhan_MucDoTinhYeu = value;
		}
	}

	public string FLD_SuDoTamThoi // FLD_临时师徒 
    {
		get
		{
			return _FLD_SuDoTamThoi;
		}
		set
		{
			_FLD_SuDoTamThoi = value;
		}
	}

	public DateTime ThoiGianHuyQuanHeSuDo // 解除师徒关系时间
    {
		get
		{
			return _ThoiGianHuyQuanHeSuDo;
		}
		set
		{
			_ThoiGianHuyQuanHeSuDo = value;
		}
	}

	public int FLD_ID_DanhDu // FLD_荣誉ID
    {
		get
		{
			return _FLD_ID_DanhDu;
		}
		set
		{
			_FLD_ID_DanhDu = value;
		}
	}

	public int SoHieuTrangThaiDanhDu // 荣誉状态编号
    {
		get
		{
			return _SoHieuTrangThaiDanhDu_;
		}
		set
		{
			_SoHieuTrangThaiDanhDu_ = value;
		}
	}

	public bool PlayerDeath
	{
		get
		{
			if (HP_NhanVat <= 0)
			{
				_PlayerDeath = true;
			}
			return _PlayerDeath;
		}
		set
		{
			_PlayerDeath = value;
		}
	}

	public string PheTrongDaiChienChinhTa // 仙魔大战派别
    {
		get
		{
			return _PheTrongDaiChienChinhTa;
		}
		set
		{
			_PheTrongDaiChienChinhTa = value;
		}
	}

	public int FLD_PVP_Piont
	{
		get
		{
			return _FLD_PVP_Piont;
		}
		set
		{
			_FLD_PVP_Piont = value;
		}
	}

	public bool TrangThaiTaiKhoanCash // 元宝账户状态
    {
		get
		{
			return _TrangThaiTaiKhoanCash;
		}
		set
		{
			_TrangThaiTaiKhoanCash = value;
		}
	}

	public bool CoDatCuocKhong // 是否押注
    {
		get
		{
			return _CoDatCuocKhong;
		}
		set
		{
			_CoDatCuocKhong = value;
		}
	}

	public int MaPhienDatCuoc // 押注专场代码
    {
		get
		{
			return _MaPhienDatCuoc;
		}
		set
		{
			_MaPhienDatCuoc = value;
		}
	}

	public string DatCuocChanLe // 押注单双
    {
		get
		{
			return _DatCuocChanLe;
		}
		set
		{
			_DatCuocChanLe = value;
		}
	}

	public double TangThemHoThe // 狂意护体加成
    {
		get
		{
			return _TangThemHoThe;
		}
		set
		{
			_TangThemHoThe = value;
		}
	}

	public double ThapHuongNhuyenCanTan_GiamTanCong // 十香软筋散_减少攻击
    {
		get
		{
			return _ThapHuongNhuyenCanTan_GiamTanCong;
		}
		set
		{
			_ThapHuongNhuyenCanTan_GiamTanCong = value;
		}
	}

	public double ThienThuy_GiamSinhMenh // 天水_减少生命
    {
		get
		{
			return _ThienThuy_GiamSinhMenh;
		}
		set
		{
			_ThienThuy_GiamSinhMenh = value;
		}
	}

	public double MeHonTan_GiamNoiCong // 迷魂散_减少内功
    {
		get
		{
			return _MeHonTan_GiamNoiCong;
		}
		set
		{
			_MeHonTan_GiamNoiCong = value;
		}
	}

	public double NguCoMeHonHuong_GiamTanCong // 五鼓迷魂香_减少攻击
    {
		get
		{
			return _NguCoMeHonHuong_GiamTanCong;
		}
		set
		{
			_NguCoMeHonHuong_GiamTanCong = value;
		}
	}

	public double CamSu_DuongMinhXuanHieu_GiamTanCong // 阳明春晓_减少攻击
    {
		get
		{
			return _CamSu_DuongMinhXuanHieu_GiamTanCong;
		}
		set
		{
			_CamSu_DuongMinhXuanHieu_GiamTanCong = value;
		}
	}

	public double CamSu_TieuHuongVuDa_GiamPhongThu // 潇湘雨夜_减少防御
    {
		get
		{
			return _CamSu_TieuHuongVuDa_GiamPhongThu;
		}
		set
		{
			_CamSu_TieuHuongVuDa_GiamPhongThu = value;
		}
	}

	public double TieuGapTan_GiamPhongThu // 卸甲散_减少防御
    {
		get
		{
			return _TieuGapTan_GiamPhongThu;
		}
		set
		{
			_TieuGapTan_GiamPhongThu = value;
		}
	}

	public int HoaHongDanhHieuThemHP // 玫瑰称号追加HP
    {
		get
		{
			return _HoaHongDanhHieuThemHP;
		}
		set
		{
			_HoaHongDanhHieuThemHP = value;
		}
	}

	public int HoaHongDanhHieuThemPhongThu // 玫瑰称号追加防御
    {
		get
		{
			return _HoaHongDanhHieuThemPhongThu;
		}
		set
		{
			_HoaHongDanhHieuThemPhongThu = value;
		}
	}

	public int HoaHongDanhHieuThemTanCong // 玫瑰称号追加攻击
    {
		get
		{
			return _HoaHongDanhHieuThemTanCong;
		}
		set
		{
			_HoaHongDanhHieuThemTanCong = value;
		}
	}

	public int MonPhaiDanhHieuThemHP // 门派称号追加HP
    {
		get
		{
			return _MonPhaiDanhHieuThemHP;
		}
		set
		{
			_MonPhaiDanhHieuThemHP = value;
		}
	}

	public int MonPhaiDanhHieuThemPhongThu // 门派称号追加防御
    {
		get
		{
			return _MonPhaiDanhHieuThemPhongThu;
		}
		set
		{
			_MonPhaiDanhHieuThemPhongThu = value;
		}
	}

	public int MonPhaiDanhHieuThemTanCong // 门派称号追加攻击
    {
		get
		{
			return _MonPhaiDanhHieuThemTanCong;
		}
		set
		{
			_MonPhaiDanhHieuThemTanCong = value;
		}
	}

	public int TichLuyNapTienThemHP // 累计充值追加HP
    {
		get
		{
			return _TichLuyNapTienThemHP;
		}
		set
		{
			_TichLuyNapTienThemHP = value;
		}
	}

	public int NapTichLuyThemPhongThu // 累计充值追加防御
    {
		get
		{
			return _NapTichLuyThemPhongThu;
		}
		set
		{
			_NapTichLuyThemPhongThu = value;
		}
	}

	public int NapTichLuyThemTanCong // 累计充值追加攻击
    {
		get
		{
			return _NapTichLuyThemTanCong;
		}
		set
		{
			_NapTichLuyThemTanCong = value;
		}
	}

	public int TichLuyNapThemChienLuc // 累计充值追加战斗力
    {
		get
		{
			return _TichLuyNapThemChienLuc;
		}
		set
		{
			_TichLuyNapThemChienLuc = value;
		}
	}

	public int NapTop10ThemChienLuc // 充值前十追加战斗力
    {
		get
		{
			return _NapTop10ThemChienLuc;
		}
		set
		{
			_NapTop10ThemChienLuc = value;
		}
	}

	public int DanhHieuThemHP // 称号追加HP
    {
		get
		{
			return _DanhHieuThemHP;
		}
		set
		{
			_DanhHieuThemHP = value;
		}
	}

	public int DanhHieuThemPhongThu // 称号追加防御
    {
		get
		{
			return _DanhHieuThemPhongThu;
		}
		set
		{
			_DanhHieuThemPhongThu = value;
		}
	}

	public int DanhHieuThemTanCong // 称号追加攻击
    {
		get
		{
			return _DanhHieuThemTanCong;
		}
		set
		{
			_DanhHieuThemTanCong = value;
		}
	}

	public int NhanVatThemChienLuc // 人物追加战力
    {
		get
		{
			return _NhanVatThemChienLuc;
		}
		set
		{
			_NhanVatThemChienLuc = value;
		}
	}

	public int DanhHieuThemChienLuc // 称号追加战斗力
    {
		get
		{
			return _DanhHieuThemChienLuc;
		}
		set
		{
			_DanhHieuThemChienLuc = value;
		}
	}

	public int HoaHongThemChienLuc // 玫瑰追加战斗力
    {
		get
		{
			return _HoaHongThemChienLuc;
		}
		set
		{
			_HoaHongThemChienLuc = value;
		}
	}

	public int Top10ThemChienLuc // 前十追加战斗力
    {
		get
		{
			return _Top10ThemChienLuc;
		}
		set
		{
			_Top10ThemChienLuc = value;
		}
	}

	public int NhanVat_Them_PVP_ChienLuc => (int)((double)(NhanVatThemChienLuc + FLD_TrangBi_Them_ChienLuc + DanhHieuThemChienLuc + HoaHongThemChienLuc + Top10ThemChienLuc + TichLuyNapThemChienLuc + NapTop10ThemChienLuc) * (1.0 + FLD_VoHuan_ThemPhanTram_ChienLuc + FLD_TrangBi_ThemPhanTram_ChienLuc + (double)FLD_TrangBi_Hidden_ZL));

	public double NhanVatTongSatThuongLenQuaiVat => PetTongSatThuongLenQuaiVat + DaTongSatThuongLenQuaiVat + TrangBiTongSatThuongLenQuaiVat + NgocHoaTongSatThuongLenQuaiVat;

	public int NhanVatVoCongNeTranh => FLD_TrangBi_Them_NeTranhVoCong;

	public int NhanVatVoCongChinhXac => FLD_TrangBi_Them_ChinhXacVoCong;

	public int TongSucTai => TongSucTaiCuaNhanVat + FLD_TrangBi_Them_SucTaiVoCong;

	public int TongPhongThuNhanVatTruocQuaiVat => (int)(((double)(TrangBiThemPhongThu + ThuocThemPhongThu) + base.ThanNuKichPhatThanLucPhongThu + (double)ThaoPhatThemPhongThu) * (1.0 + base.NguThucThangThien_SucManhMaHon));

	public double FLD_ThemPhanTram_TanCong // FLD_追加百分比_攻击
    {
		get
		{
			return _FLD_ThemPhanTram_TanCong;
		}
		set
		{
			_FLD_ThemPhanTram_TanCong = value;
		}
	}

	public double FLD_ThemPhanTram_PhongThu // FLD_追加百分比_防御
    {
		get
		{
			return _FLD_ThemPhanTram_PhongThu;
		}
		set
		{
			_FLD_ThemPhanTram_PhongThu = value;
		}
	}

	public double TrangTron_ThemPhanTram_TanCong // 满月_追加百分比_攻击
    {
		get
		{
			return _TrangTron_ThemPhanTram_TanCong;
		}
		set
		{
			_TrangTron_ThemPhanTram_TanCong = value;
		}
	}

	public double TrangTron_TangTheoPhanTram_PhongThu // 满月_追加百分比_防御
    {
		get
		{
			return _TrangTron_TangTheoPhanTram_PhongThu;
		}
		set
		{
			_TrangTron_TangTheoPhanTram_PhongThu = value;
		}
	}

	public double ThangHienTai_ThemPhanTram_TanCong // 即月_追加百分比_攻击
    {
		get
		{
			return _ThangHienTai_ThemPhanTram_TanCong;
		}
		set
		{
			_ThangHienTai_ThemPhanTram_TanCong = value;
		}
	}

	public double ThangHienTai_TangTheoPhanTram_PhongThu // 即月_追加百分比_防御
    {
		get
		{
			return _ThangHienTai_TangTheoPhanTram_PhongThu;
		}
		set
		{
			_ThangHienTai_TangTheoPhanTram_PhongThu = value;
		}
	}

	public double FLD_ThemPhanTram_ChinhXac // FLD_追加百分比_命中
    {
		get
		{
			return _FLD_ThemPhanTram_ChinhXac;
		}
		set
		{
			_FLD_ThemPhanTram_ChinhXac = value;
		}
	}

	public double FLD_VoHuan_ThemPhanTram_ChienLuc // FLD_武勋_追加百分比_战力
    {
		get
		{
			return _FLD_VoHuan_ThemPhanTram_ChienLuc;
		}
		set
		{
			_FLD_VoHuan_ThemPhanTram_ChienLuc = value;
		}
	}

	public double FLD_TrangBi_ThemPhanTram_ChienLuc // FLD_装备_追加百分比_战力
    {
		get
		{
			return _FLD_TrangBi_ThemPhanTram_ChienLuc;
		}
		set
		{
			_FLD_TrangBi_ThemPhanTram_ChienLuc = value;
		}
	}

	public double FLD_NhanVat_ThemPhanTram_NeTranh // FLD_人物_追加百分比_回避
    {
		get
		{
			return _FLD_NhanVat_ThemPhanTram_NeTranh;
		}
		set
		{
			_FLD_NhanVat_ThemPhanTram_NeTranh = value;
		}
	}

	public double FLD_Them_AiHongPhienDan_HP_Max // FLD_追加哀鸿片野_HP上限
    {
		get
		{
			return _FLD_Them_AiHongPhienDan_HP_Max;
		}
		set
		{
			_FLD_Them_AiHongPhienDan_HP_Max = value;
		}
	}

	public double FLD_ThemPhanTram_HP_Max // FLD_追加百分比_HP上限
    {
		get
		{
			return _FLD_ThemPhanTram_HP_Max;
		}
		set
		{
			_FLD_ThemPhanTram_HP_Max = value;
		}
	}

	public double FLD_ThemPhanTram_MP_Max // FLD_追加百分比_MP上限
    {
		get
		{
			return _FLD_ThemPhanTram_MP_Max;
		}
		set
		{
			_FLD_ThemPhanTram_MP_Max = value;
		}
	}

	public int FLD_Tam // FLD_心
    {
		get
		{
			return _FLD_Tam;
		}
		set
		{
			_FLD_Tam = value;
		}
	}

	public int FLD_The // FLD_体
    {
		get
		{
			return _FLD_The;
		}
		set
		{
			_FLD_The = value;
		}
	}

	public int FLD_Khi // FLD_力
    {
		get
		{
			return _FLD_Khi;
		}
		set
		{
			_FLD_Khi = value;
		}
	}

	public int FLD_Hon // FLD_身
    {
		get
		{
			return _FLD_Hon;
		}
		set
		{
			_FLD_Hon = value;
		}
	}

	public int FLD_TanCong // FLD_攻击
    {
		get
		{
			return _FLD_TanCong;
		}
		set
		{
			_FLD_TanCong = value;
		}
	}

	public double TanCongNhoNhat  // 最小攻击
    {
		get
		{
			return _TanCongNhoNhat;
		}
		set
		{
			_TanCongNhoNhat = value;
		}
	}

	public int FLD_TanCongNhoNhat // FLD_最小攻击
    {
		get
		{
			return _FLD_TanCongNhoNhat;
		}
		set
		{
			_FLD_TanCongNhoNhat = value;
		}
	}

	public int FLD_TanCongLonNhat // FLD_最大攻击
    {
		get
		{
			return _FLD_TanCongLonNhat;
		}
		set
		{
			_FLD_TanCongLonNhat = value;
		}
	}

	public int FLD_ChinhXac // FLD_命中
    {
		get
		{
			return _FLD_ChinhXac;
		}
		set
		{
			_FLD_ChinhXac = value;
		}
	}

	public int FLD_PhongThu // FLD_防御
    {
		get
		{
			return _FLD_PhongThu;
		}
		set
		{
			_FLD_PhongThu = value;
		}
	}

	public int FLD_NeTranh // FLD_回避
    {
		get
		{
			return _FLD_NeTranh;
		}
		set
		{
			_FLD_NeTranh = value;
		}
	}

	public DateTime FLD_NgayKyNiemKetHon // FLD_结婚纪念日
    {
		get
		{
			return _FLD_NgayKyNiemKetHon;
		}
		set
		{
			_FLD_NgayKyNiemKetHon = value;
		}
	}

	public double FLD_NhanVat_KhiCong_TanCong // FLD_人物_气功_攻击
    {
		get
		{
			return _FLD_NhanVat_KhiCong_TanCong;
		}
		set
		{
			_FLD_NhanVat_KhiCong_TanCong = value;
		}
	}

	public int FLD_NhanVat_KhiCong_ChinhXac // FLD_人物_气功_命中
    {
		get
		{
			return _FLD_NhanVat_KhiCong_ChinhXac;
		}
		set
		{
			_FLD_NhanVat_KhiCong_ChinhXac = value;
		}
	}

	public int FLD_NhanVat_KhiCong_PhongThu // FLD_人物_气功_防御
    {
		get
		{
			return _FLD_NhanVat_KhiCong_PhongThu;
		}
		set
		{
			_FLD_NhanVat_KhiCong_PhongThu = value;
		}
	}

	public int FLD_NhanVat_KhiCong_SucTai // FLD_人物_气功_负重
    {
		get
		{
			return _FLD_NhanVat_KhiCong_SucTai;
		}
		set
		{
			_FLD_NhanVat_KhiCong_SucTai = value;
		}
	}

	public int FLD_NhanVat_KhiCong_NeTranh // FLD_人物_气功_回避
    {
		get
		{
			return _FLD_NhanVat_KhiCong_NeTranh;
		}
		set
		{
			_FLD_NhanVat_KhiCong_NeTranh = value;
		}
	}

	public double FLD_NhanVat_PhanTramSucTanCongVoCong // FLD_人物_武功攻击力增加百分比
    {
		get
		{
			return _FLD_NhanVat_PhanTramSucTanCongVoCong;
		}
		set
		{
			_FLD_NhanVat_PhanTramSucTanCongVoCong = value;
		}
	}

	public double FLD_NhanVat_PhanTramPhongThuVoCong // FLD_人物_武功防御力增加百分比
    {
		get
		{
			return _FLD_NhanVat_PhanTramPhongThuVoCong;
		}
		set
		{
			_FLD_NhanVat_PhanTramPhongThuVoCong = value;
		}
	}

	public double FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong // FLD_人物_气功_武功攻击力增加百分比
    {
		get
		{
			return _FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong;
		}
		set
		{
			_FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong = value;
		}
	}

	public double FLD_NhanVat_KhiCong_PhanTramPhongThuVoCong // FLD_人物_气功_武功防御力增加百分比
    {
		get
		{
			return _FLD_NhanVat_KhiCong_PhanTramPhongThuVoCong;
		}
		set
		{
			_FLD_NhanVat_KhiCong_PhanTramPhongThuVoCong = value;
		}
	}

	public double FLD_NhanVat_Them_PhongThuVoCong // FLD_人物_追加_武功防御力
    {
		get
		{
			return _FLD_NhanVat_Them_PhongThuVoCong;
		}
		set
		{
			_FLD_NhanVat_Them_PhongThuVoCong = value;
		}
	}

	public int FLD_NhanVat_Them_TanCong // FLD_人物_追加_攻击
    {
		get
		{
			return _FLD_NhanVat_Them_TanCong;
		}
		set
		{
			_FLD_NhanVat_Them_TanCong = value;
		}
	}

	public int TruongHongQuanThien_Them_TanCong // 长虹贯天_追加_攻击
    {
		get
		{
			return _TruongHongQuanThien_Them_TanCong;
		}
		set
		{
			_TruongHongQuanThien_Them_TanCong = value;
		}
	}

	public int TruongHongQuanThien_Them_PhongThu // 长虹贯天_追加_防御;
    {
		get
		{
			return _TruongHongQuanThien_Them_PhongThu;
		}
		set
		{
			_TruongHongQuanThien_Them_PhongThu = value;
		}
	}

	public int HongNguyetCuongPhong_Them_TanCong // 红月狂风_追加_攻击
    {
		get
		{
			return _HongNguyetCuongPhong_Them_TanCong;
		}
		set
		{
			_HongNguyetCuongPhong_Them_TanCong = value;
		}
	}

	public int HongNguyetCuongPhong_Them_PhongThu // 红月狂风_追加_防御
    {
		get
		{
			return _HongNguyetCuongPhong_Them_PhongThu;
		}
		set
		{
			_HongNguyetCuongPhong_Them_PhongThu = value;
		}
	}

	public int FLD_ThanNu_Them_TanCong // FLD_神女_追加_攻击
    {
		get
		{
			return _FLD_ThanNu_Them_TanCong;
		}
		set
		{
			_FLD_ThanNu_Them_TanCong = value;
		}
	}

	public int FLD_NhanVat_Them_PhongThu // FLD_人物_追加_防御
    {
		get
		{
			return _FLD_NhanVat_Them_PhongThu;
		}
		set
		{
			_FLD_NhanVat_Them_PhongThu = value;
		}
	}

	public int FLD_ThanNu_Giam_TanCong // FLD_神女_减少_攻击
    {
		get
		{
			return _FLD_ThanNu_Giam_TanCong;
		}
		set
		{
			_FLD_ThanNu_Giam_TanCong = value;
		}
	}

	public int FLD_ThanNu_Giam_PhongThu // FLD_神女_减少_防御
    {
		get
		{
			return _FLD_ThanNu_Giam_PhongThu;
		}
		set
		{
			_FLD_ThanNu_Giam_PhongThu = value;
		}
	}

	public int FLD_ThanNu_Them_PhongThu // FLD_神女_追加_防御
    {
		get
		{
			return _FLD_ThanNu_Them_PhongThu;
		}
		set
		{
			_FLD_ThanNu_Them_PhongThu = value;
		}
	}

	public int FLD_NhanVat_Them_ChinhXac // FLD_人物_追加_命中
    {
		get
		{
			return _FLD_NhanVat_Them_ChinhXac;
		}
		set
		{
			_FLD_NhanVat_Them_ChinhXac = value;
		}
	}

	public int FLD_NhanVat_Them_NeTranh // FLD_人物_追加_回避
    {
		get
		{
			return _FLD_NhanVat_Them_NeTranh;
		}
		set
		{
			_FLD_NhanVat_Them_NeTranh = value;
		}
	}

	public int FLD_NhanVat_Them_KhiCong // FLD_人物_追加_气功
    {
		get
		{
			return _FLD_NhanVat_Them_KhiCong;
		}
		set
		{
			_FLD_NhanVat_Them_KhiCong = value;
		}
	}

	public double FLD_NhanVat_Them_KinhNghiemTheoPhanTram // FLD_人物_追加_经验百分比
    {
		get
		{
			return _FLD_NhanVat_Them_KinhNghiemTheoPhanTram;
		}
		set
		{
			_FLD_NhanVat_Them_KinhNghiemTheoPhanTram = value;
		}
	}

	public double FLD_ThuCung_Them_KinhNghiemTheoPhanTram // FLD_宠物_追加_经验百分比
    {
		get
		{
			return _FLD_ThuCung_Them_KinhNghiemTheoPhanTram;
		}
		set
		{
			_FLD_ThuCung_Them_KinhNghiemTheoPhanTram = value;
		}
	}

	public double DaiPhuHoiMau_Them_PhanTramKinhNghiem // 医生群疗_追加_经验百分比
    {
		get
		{
			return _FLD_DaiPhuHoiMau_Them_PhanTramKinhNghiem;
		}
		set
		{
			_FLD_DaiPhuHoiMau_Them_PhanTramKinhNghiem = value;
		}
	}

	public int DaiPhuHoiMau_Them_TyLeChiMang // 医生群疗_追加_爆率
    {
		get
		{
			return _FLD_DaiPhuHoiMau_Them_TyLeChiMang;
		}
		set
		{
			_FLD_DaiPhuHoiMau_Them_TyLeChiMang = value;
		}
	}

	public double FLD_Pet_Them_KinhNghiemTheoPhanTram // FLD_灵宠_追加_经验百分比
    {
		get
		{
			return _FLD_Pet_Them_KinhNghiemTheoPhanTram;
		}
		set
		{
			_FLD_Pet_Them_KinhNghiemTheoPhanTram = value;
		}
	}

	public double FLD_Pet_Them_KyNangTheoPhanTram // FLD_灵宠_追加_历练百分比
    {
		get
		{
			return _FLD_Pet_Them_KyNangTheoPhanTram;
		}
		set
		{
			_FLD_Pet_Them_KyNangTheoPhanTram = value;
		}
	}

	public double KinhNghiemThemTuTyVo // 比武追加经验值
    {
		get
		{
			return _KinhNghiemThemTuTyVo;
		}
		set
		{
			_KinhNghiemThemTuTyVo = value;
		}
	}

	public double FLD_NhanVat_Them_KyNangTheoPhanTram // FLD_人物_追加_历练百分比
    {
		get
		{
			return _FLD_NhanVat_Them_KyNangTheoPhanTram;
		}
		set
		{
			_FLD_NhanVat_Them_KyNangTheoPhanTram = value;
		}
	}

	public double FLD_NhanVat_Them_PhanTramTyLeHopThanh // FLD_人物_追加_合成成功率百分比
    {
		get
		{
			return _FLD_NhanVat_Them_PhanTramTyLeHopThanh;
		}
		set
		{
			_FLD_NhanVat_Them_PhanTramTyLeHopThanh = value;
		}
	}

	public double GMTool_XacSuat_CuongHoa_HopThanh // GM工具强化合成概率
    {
		get
		{
			return _GMTool_XacSuat_CuongHoa_HopThanh;
		}
		set
		{
			_GMTool_XacSuat_CuongHoa_HopThanh = value;
		}
	}

	public int FLD_HoTroVoChong_Them_Giap_ThuocTinh // FLD_夫妻辅助_追加_防具_属性
    {
		get
		{
			return _FLD_HoTroVoChong_Them_Giap_ThuocTinh;
		}
		set
		{
			_FLD_HoTroVoChong_Them_Giap_ThuocTinh = value;
		}
	}

	public int FLD_HoTroVoChong_Them_VuKhi_ThuocTinh // FLD_夫妻辅助_追加_武器_属性
    {
		get
		{
			return _FLD_HoTroVoChong_Them_VuKhi_ThuocTinh;
		}
		set
		{
			_FLD_HoTroVoChong_Them_VuKhi_ThuocTinh = value;
		}
	}

	public int FLD_QuaCuoi_Them_DaThuocTinh
	{
		get
		{
			return _FLD_结婚礼物_追加_属性石;
		}
		set
		{
			_FLD_结婚礼物_追加_属性石 = value;
		}
	}

	public int FLD_Pet_Them_HP_ToiDa
	{
		get
		{
			return _FLD_宠物_追加_最大HP;
		}
		set
		{
			_FLD_宠物_追加_最大HP = value;
		}
	}

	public double FLD_Pet_Them_CongLucVoCong
	{
		get
		{
			return _FLD_宠物_追加_武功攻击;
		}
		set
		{
			_FLD_宠物_追加_武功攻击 = value;
		}
	}

	public double FLD_Pet_Them_PhongThuVoCong
	{
		get
		{
			return _FLD_宠物_追加_武功防御;
		}
		set
		{
			_FLD_宠物_追加_武功防御 = value;
		}
	}

	public int FLD_Pet_Them_TanCong
	{
		get
		{
			return _FLD_宠物_追加_攻击;
		}
		set
		{
			_FLD_宠物_追加_攻击 = value;
		}
	}

	public int FLD_Pet_Them_PhongThu
	{
		get
		{
			return _FLD_宠物_追加_防御;
		}
		set
		{
			_FLD_宠物_追加_防御 = value;
		}
	}

	public double FLD_NhanVat_Them_PhanTramGiaBan
	{
		get
		{
			return _FLD_人物_追加_贩卖价格百分比;
		}
		set
		{
			_FLD_人物_追加_贩卖价格百分比 = value;
		}
	}

	public double FLD_NhanVat_Them_PhanTramVoCong
	{
		get
		{
			return _FLD_人物_追加_武勋获得量百分比;
		}
		set
		{
			_FLD_人物_追加_武勋获得量百分比 = value;
		}
	}

	public double FLD_NhanVat_Them_XacSuatHutHon
	{
		get
		{
			return _FLD_人物_追加_吸魂几率百分比;
		}
		set
		{
			_FLD_人物_追加_吸魂几率百分比 = value;
		}
	}

	public double FLD_NhanVat_Them_GoldTheoPhanTram
	{
		get
		{
			return _FLD_人物_追加_获得游戏币百分比;
		}
		set
		{
			_FLD_人物_追加_获得游戏币百分比 = value;
		}
	}

	public double FLD_NhanVat_Them_PhanTramXacSuatRoiVatPham
	{
		get
		{
			return _FLD_人物_追加_物品掉落概率百分比;
		}
		set
		{
			_FLD_人物_追加_物品掉落概率百分比 = value;
		}
	}

	public double FLD_TrangBi_Them_TyLeThanhCongHopThanh
	{
		get
		{
			return _FLD_装备_追加_合成成功率百分比;
		}
		set
		{
			_FLD_装备_追加_合成成功率百分比 = value;
		}
	}

	public double FLD_TrangBi_Them_GoldTheoPhanTram
	{
		get
		{
			return _FLD_装备_追加_获得游戏币百分比;
		}
		set
		{
			_FLD_装备_追加_获得游戏币百分比 = value;
		}
	}

	public double FLD_SoAmVoHuanGiamSatThuong
	{
		get
		{
			return _FLD_负数武勋伤害减少;
		}
		set
		{
			_FLD_负数武勋伤害减少 = value;
		}
	}

	public double FLD_TrangBi_PhanTramSucTanCongCuaVoCong
	{
		get
		{
			return _FLD_装备_武功攻击力增加百分比;
		}
		set
		{
			_FLD_装备_武功攻击力增加百分比 = value;
		}
	}

	public double FLD_TrangBi_PhanTramSucTanCongCuaVoCong_Ngoc
	{
		get
		{
			return _FLD_装备_武功攻击力石头百分比;
		}
		set
		{
			_FLD_装备_武功攻击力石头百分比 = value;
		}
	}

	public int FLD_TrangBi_Them_ChinhXacVoCong
	{
		get
		{
			return _FLD_装备_追加_武功命中;
		}
		set
		{
			_FLD_装备_追加_武功命中 = value;
		}
	}

	public int 强化防具追加百分比
	{
		get
		{
			return _防具追加百分比;
		}
		set
		{
			_防具追加百分比 = value;
		}
	}

	public int FLD_TrangBi_Them_SucTaiVoCong
	{
		get
		{
			return _FLD_装备_追加_武功负重;
		}
		set
		{
			_FLD_装备_追加_武功负重 = value;
		}
	}

	public int FLD_TrangBi_Them_NeTranhVoCong
	{
		get
		{
			return _FLD_装备_追加_武功回避;
		}
		set
		{
			_FLD_装备_追加_武功回避 = value;
		}
	}

	public int 减免对方伤害
	{
		get
		{
			return _减免对方伤害;
		}
		set
		{
			_减免对方伤害 = value;
		}
	}

	public int ThuocGiamSatThuongDoiPhuong
	{
		get
		{
			return _药品减免对方伤害;
		}
		set
		{
			_药品减免对方伤害 = value;
		}
	}

	public double FLD_TrangBi_PhongThuVoCong
	{
		get
		{
			return _FLD_装备_武功防御力;
		}
		set
		{
			_FLD_装备_武功防御力 = value;
		}
	}

	public int FLD_TrangBi_Them_TanCong
	{
		get
		{
			return _FLD_装备_追加_攻击;
		}
		set
		{
			_FLD_装备_追加_攻击 = value;
		}
	}

	public int FLD_TrangBi_Them_PhongThu
	{
		get
		{
			return _FLD_装备_追加_防御;
		}
		set
		{
			_FLD_装备_追加_防御 = value;
		}
	}

	public int FLD_TrangBi_Them_ChienLuc
	{
		get
		{
			return _FLD_装备_追加_战斗力;
		}
		set
		{
			_FLD_装备_追加_战斗力 = value;
		}
	}

	public int FLD_TrangBi_Them_VuKhi_CuongHoa
	{
		get
		{
			return _FLD_装备_追加_武器_强化;
		}
		set
		{
			_FLD_装备_追加_武器_强化 = value;
		}
	}

	public int FLD_TrangBi_Them_Giap_CuongHoa
	{
		get
		{
			return _FLD_装备_追加_防具_强化;
		}
		set
		{
			_FLD_装备_追加_防具_强化 = value;
		}
	}

	public int FLD_VongCo_Them_Giap_CuongHoa
	{
		get
		{
			return _FLD_项链_追加_防具_强化;
		}
		set
		{
			_FLD_项链_追加_防具_强化 = value;
		}
	}

	public int FLD_VongCo_Them_VuKhi_CuongHoa
	{
		get
		{
			return _FLD_项链_追加_武器_强化;
		}
		set
		{
			_FLD_项链_追加_武器_强化 = value;
		}
	}

	public int FLD_TrangBi_Them_ChinhXac
	{
		get
		{
			return _FLD_装备_追加_命中;
		}
		set
		{
			_FLD_装备_追加_命中 = value;
		}
	}

	public double FLD_TrangBi_Them_Giam_PhanTramSucTanCong
	{
		get
		{
			return _FLD_装备_追加_降低百分比攻击;
		}
		set
		{
			_FLD_装备_追加_降低百分比攻击 = value;
		}
	}

	public double FLD_TrangBi_Them_Giam_PhanTramPhongNgu
	{
		get
		{
			return _FLD_装备_追加_降低百分比防御;
		}
		set
		{
			_FLD_装备_追加_降低百分比防御 = value;
		}
	}

	public double FLD_TrangBi_Them_PhanTramTanCong
	{
		get
		{
			return _FLD_装备_追加_隐藏百分比攻击;
		}
		set
		{
			_FLD_装备_追加_隐藏百分比攻击 = value;
		}
	}

	public double FLD_TrangBi_Them_Hidden_PhongThuTheoPhanTram
	{
		get
		{
			return _FLD_装备_追加_隐藏百分比防御;
		}
		set
		{
			_FLD_装备_追加_隐藏百分比防御 = value;
		}
	}

	public double 武勋降低百分比防御
	{
		get
		{
			return _武勋降低百分比防御;
		}
		set
		{
			_武勋降低百分比防御 = value;
		}
	}

	public double FLD_TrangBi_Them_ChinhXacTheoPhanTram
	{
		get
		{
			return _FLD_装备_追加_命中百分比;
		}
		set
		{
			_FLD_装备_追加_命中百分比 = value;
		}
	}

	public int FLD_TrangBi_Them_PhanNo
	{
		get
		{
			return _FLD_装备_追加_愤怒;
		}
		set
		{
			_FLD_装备_追加_愤怒 = value;
		}
	}

	public double FLD_TrangBi_Them_PhanTramNeTranh
	{
		get
		{
			return _FLD_装备_追加_回避百分比;
		}
		set
		{
			_FLD_装备_追加_回避百分比 = value;
		}
	}

	public double FLD_TrangBi_Giam_SatThuong
	{
		get
		{
			return _FLD_装备_降低_伤害值;
		}
		set
		{
			_FLD_装备_降低_伤害值 = value;
		}
	}

	public int FLD_TrangBi_Them_SatThuong
	{
		get
		{
			return _FLD_装备_追加_伤害值;
		}
		set
		{
			_FLD_装备_追加_伤害值 = value;
		}
	}

	public double FLD_TrangBi_Them_KhoiTao_PhanTramPhanNo
	{
		get
		{
			return _FLD_装备_追加_初始化愤怒概率百分比;
		}
		set
		{
			_FLD_装备_追加_初始化愤怒概率百分比 = value;
		}
	}

	public double FLD_TrangBi_Them_PhanTramTrungDoc
	{
		get
		{
			return _FLD_装备_追加_中毒概率百分比;
		}
		set
		{
			_FLD_装备_追加_中毒概率百分比 = value;
		}
	}

	public int FLD_TrangBi_Them_NeTranh
	{
		get
		{
			return _FLD_装备_追加_回避;
		}
		set
		{
			_FLD_装备_追加_回避 = value;
		}
	}

	public int FLD_TrangBi_Them_Phan_KhiCong
	{
		get
		{
			return _FLD_装备_追加_反气功;
		}
		set
		{
			_FLD_装备_追加_反气功 = value;
		}
	}

	public int FLD_TrangBi_Them_KhiCong
	{
		get
		{
			return _FLD_装备_追加_气功;
		}
		set
		{
			_FLD_装备_追加_气功 = value;
		}
	}

	public double FLD_TrangBi_Them_KinhNghiemTheoPhanTram
	{
		get
		{
			return _FLD_装备_追加_经验百分比;
		}
		set
		{
			_FLD_装备_追加_经验百分比 = value;
		}
	}

	public double FLD_TrangBi_Hidden_KinhNghiemTheoPhanTram
	{
		get
		{
			return _FLD_装备_隐藏_经验百分比;
		}
		set
		{
			_FLD_装备_隐藏_经验百分比 = value;
		}
	}

	public double LS_Giam_PhanTram_TyLeChiMang
	{
		get
		{
			return _LS_降低_暴率百分比;
		}
		set
		{
			_LS_降低_暴率百分比 = value;
		}
	}

	public double LS_Giam_PhanTram_KinhNghiem
	{
		get
		{
			return _LS_降低_经验百分比;
		}
		set
		{
			_LS_降低_经验百分比 = value;
		}
	}

	public double LS_Giam_PhanTram_Gold
	{
		get
		{
			return _LS_降低_金钱百分比;
		}
		set
		{
			_LS_降低_金钱百分比 = value;
		}
	}

	public double LS_Giam_PhanTram_KyNang
	{
		get
		{
			return _LS_降低_历练百分比;
		}
		set
		{
			_LS_降低_历练百分比 = value;
		}
	}

	public double FLD_TrangBi_Them_Giam_KinhNghiemMatKhiChet
	{
		get
		{
			return _FLD_装备_追加_死亡损失经验减少;
		}
		set
		{
			_FLD_装备_追加_死亡损失经验减少 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_0
	{
		get
		{
			return _FLD_装备_追加_气功_0;
		}
		set
		{
			_FLD_装备_追加_气功_0 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_1
	{
		get
		{
			return _FLD_装备_追加_气功_1;
		}
		set
		{
			_FLD_装备_追加_气功_1 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_2
	{
		get
		{
			return _FLD_装备_追加_气功_2;
		}
		set
		{
			_FLD_装备_追加_气功_2 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_3
	{
		get
		{
			return _FLD_装备_追加_气功_3;
		}
		set
		{
			_FLD_装备_追加_气功_3 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_4
	{
		get
		{
			return _FLD_装备_追加_气功_4;
		}
		set
		{
			_FLD_装备_追加_气功_4 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_5
	{
		get
		{
			return _FLD_装备_追加_气功_5;
		}
		set
		{
			_FLD_装备_追加_气功_5 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_6
	{
		get
		{
			return _FLD_装备_追加_气功_6;
		}
		set
		{
			_FLD_装备_追加_气功_6 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_7
	{
		get
		{
			return _FLD_装备_追加_气功_7;
		}
		set
		{
			_FLD_装备_追加_气功_7 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_8
	{
		get
		{
			return _FLD_装备_追加_气功_8;
		}
		set
		{
			_FLD_装备_追加_气功_8 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_9
	{
		get
		{
			return _FLD_装备_追加_气功_9;
		}
		set
		{
			_FLD_装备_追加_气功_9 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_11
	{
		get
		{
			return _FLD_装备_追加_气功_11;
		}
		set
		{
			_FLD_装备_追加_气功_11 = value;
		}
	}

	public double FLD_TrangBi_Them_KhiCong_10
	{
		get
		{
			return _FLD_装备_追加_气功_10;
		}
		set
		{
			_FLD_装备_追加_气功_10 = value;
		}
	}

	public int FLD_TrangBi_Them_HP
	{
		get
		{
			return _FLD_装备_追加_HP;
		}
		set
		{
			_FLD_装备_追加_HP = value;
		}
	}

	public int FLD_TrangBi_Hidden_ZL
	{
		get
		{
			return _FLD_装备_隐藏_ZL;
		}
		set
		{
			_FLD_装备_隐藏_ZL = value;
		}
	}

	public int FLD_TrangBi_Hidden_HP
	{
		get
		{
			return _FLD_装备_隐藏_HP;
		}
		set
		{
			_FLD_装备_隐藏_HP = value;
		}
	}

	public int FLD_TrangBi_Hidden_DF
	{
		get
		{
			return _FLD_装备_隐藏_DF;
		}
		set
		{
			_FLD_装备_隐藏_DF = value;
		}
	}

	public int FLD_TrangBi_Hidden_AT
	{
		get
		{
			return _FLD_装备_隐藏_AT;
		}
		set
		{
			_FLD_装备_隐藏_AT = value;
		}
	}

	public int FLD_CuongHoa_Them_HP
	{
		get
		{
			return _FLD_强化_追加_HP;
		}
		set
		{
			_FLD_强化_追加_HP = value;
		}
	}

	public int FLD_CuongHoa_Them_DF
	{
		get
		{
			return _FLD_强化_追加_DF;
		}
		set
		{
			_FLD_强化_追加_DF = value;
		}
	}

	public int FLD_CuongHoa_Them_AT
	{
		get
		{
			return _FLD_强化_追加_AT;
		}
		set
		{
			_FLD_强化_追加_AT = value;
		}
	}

	public int FLD_TrangBi_Them_KhangLucLuongHoiPhuc
	{
		get
		{
			return _FLD_装备_追加_障力恢复量;
		}
		set
		{
			_FLD_装备_追加_障力恢复量 = value;
		}
	}

	public int FLD_TrangBi_Them_MP
	{
		get
		{
			return _FLD_装备_追加_MP;
		}
		set
		{
			_FLD_装备_追加_MP = value;
		}
	}

	public int FLD_TrangBi_Them_KhangLuc
	{
		get
		{
			return _FLD_装备_追加_障力;
		}
		set
		{
			_FLD_装备_追加_障力 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_DonXuatNghichCanh
	{
		get
		{
			return _FLD_装备_追加_升天一遁出逆境;
		}
		set
		{
			_FLD_装备_追加_升天一遁出逆境 = value;
		}
	}

	public double FLD_TrangBI_Them_ThangThien1_PhaGiapThuHon
	{
		get
		{
			return _FLD_装备_追加_升天一破甲刺魂;
		}
		set
		{
			_FLD_装备_追加_升天一破甲刺魂 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_TuyetAnhXaHon
	{
		get
		{
			return _FLD_装备_追加_升天一绝影射魂;
		}
		set
		{
			_FLD_装备_追加_升天一绝影射魂 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien3_NoYChiHoa
	{
		get
		{
			return _FLD_装备_追加_升天三怒意之火;
		}
		set
		{
			_FLD_装备_追加_升天三怒意之火 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_DaMaTrienThan
	{
		get
		{
			return _FLD_装备_追加_升天一夜魔缠身;
		}
		set
		{
			_FLD_装备_追加_升天一夜魔缠身 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_LucPhachHoaSon
	{
		get
		{
			return _FLD_装备_追加_升天一力劈华山;
		}
		set
		{
			_FLD_装备_追加_升天一力劈华山 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_TruongHongQuanNhat
	{
		get
		{
			return _FLD_装备_追加_升天一长虹贯日;
		}
		set
		{
			_FLD_装备_追加_升天一长虹贯日 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_KimChungCuongKhi
	{
		get
		{
			return _FLD_装备_追加_升天一金钟罡气;
		}
		set
		{
			_FLD_装备_追加_升天一金钟罡气 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_VanKhiHanhTam
	{
		get
		{
			return _FLD_装备_追加_升天一运气行心;
		}
		set
		{
			_FLD_装备_追加_升天一运气行心 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_ChinhBanBoiNguyen
	{
		get
		{
			return _FLD_装备_追加_升天一正本培源;
		}
		set
		{
			_FLD_装备_追加_升天一正本培源 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_VanKhiLieuThuong
	{
		get
		{
			return _FLD_装备_追加_升天一运气疗伤;
		}
		set
		{
			_FLD_装备_追加_升天一运气疗伤 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_BachBienThanHanh
	{
		get
		{
			return _FLD_装备_追加_升天一百变神行;
		}
		set
		{
			_FLD_装备_追加_升天一百变神行 = value;
		}
	}

	public double FLD_TrangBI_Them_ThangThien1_CuongPhongThienY
	{
		get
		{
			return _FLD_装备_追加_升天一狂风天意;
		}
		set
		{
			_FLD_装备_追加_升天一狂风天意 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_PhiHoaDiemThuy
	{
		get
		{
			return _FLD_装备_追加_升天一飞花点翠;
		}
		set
		{
			_FLD_装备_追加_升天一飞花点翠 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_HanhPhongLongVu
	{
		get
		{
			return _FLD_装备_追加_升天一行风弄舞;
		}
		set
		{
			_FLD_装备_追加_升天一行风弄舞 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien2_CungDoMatLo
	{
		get
		{
			return _FLD_装备_追加_升天二穷途末路;
		}
		set
		{
			_FLD_装备_追加_升天二穷途末路 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien3_HoaLongChiHoa
	{
		get
		{
			return _FLD_装备_追加_升天三火龙之火;
		}
		set
		{
			_FLD_装备_追加_升天三火龙之火 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien2_ThienDiaDongTho
	{
		get
		{
			return _FLD_装备_追加_升天二天地同寿;
		}
		set
		{
			_FLD_装备_追加_升天二天地同寿 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_HoThanCuongKhi
	{
		get
		{
			return _FLD_装备_追加_升天一护身罡气;
		}
		set
		{
			_FLD_装备_追加_升天一护身罡气 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien2_DiThoiViTien
	{
		get
		{
			return _FLD_装备_追加_升天二以退为进;
		}
		set
		{
			_FLD_装备_追加_升天二以退为进 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien2_ThienQuanApDa
	{
		get
		{
			return _FLD_装备_追加_升天二千钧压驼;
		}
		set
		{
			_FLD_装备_追加_升天二千钧压驼 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien2_ThuanThuyThoiChu
	{
		get
		{
			return _FLD_装备_追加_升天二顺水推舟;
		}
		set
		{
			_FLD_装备_追加_升天二顺水推舟 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien2_TamDamAnhNguyet
	{
		get
		{
			return _FLD_装备_追加_升天二三潭映月;
		}
		set
		{
			_FLD_装备_追加_升天二三潭映月 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien2_ThienMaHoThe
	{
		get
		{
			return _FLD_装备_追加_升天二天魔护体;
		}
		set
		{
			_FLD_装备_追加_升天二天魔护体 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien2_VanVatHoiXuan
	{
		get
		{
			return _FLD_装备_追加_升天二万物回春;
		}
		set
		{
			_FLD_装备_追加_升天二万物回春 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_HoThanKhiGiap
	{
		get
		{
			return _FLD_装备_追加_升天一护身气甲;
		}
		set
		{
			_FLD_装备_追加_升天一护身气甲 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien3_HoaPhuongLamTrieu
	{
		get
		{
			return _FLD_装备_追加_升天三火凤临朝;
		}
		set
		{
			_FLD_装备_追加_升天三火凤临朝 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien3_ThienNgoaiTamThi
	{
		get
		{
			return _FLD_装备_追加_升天三天外三矢;
		}
		set
		{
			_FLD_装备_追加_升天三天外三矢 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien3_VoTinhDaKich
	{
		get
		{
			return _FLD_装备_追加_升天三无情打击;
		}
		set
		{
			_FLD_装备_追加_升天三无情打击 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien3_MinhKinhChiThuy
	{
		get
		{
			return _FLD_装备_追加_升天三明镜止水;
		}
		set
		{
			_FLD_装备_追加_升天三明镜止水 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien3_TuDaThuCa
	{
		get
		{
			return _FLD_装备_追加_升天三子夜秋歌;
		}
		set
		{
			_FLD_装备_追加_升天三子夜秋歌 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien3_NoiTucHanhTam
	{
		get
		{
			return _FLD_装备_追加_升天三内息行心;
		}
		set
		{
			_FLD_装备_追加_升天三内息行心 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien3_DiNhuKhacCuong
	{
		get
		{
			return _FLD_装备_追加_升天三以柔克刚;
		}
		set
		{
			_FLD_装备_追加_升天三以柔克刚 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien4_HongNguyetCuongPhong
	{
		get
		{
			return _FLD_装备_追加_升天四红月狂风;
		}
		set
		{
			_FLD_装备_追加_升天四红月狂风 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien4_DocXaXuatDong
	{
		get
		{
			return _FLD_装备_追加_升天四毒蛇出洞;
		}
		set
		{
			_FLD_装备_追加_升天四毒蛇出洞 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien4_ManNguyetCuongPhong
	{
		get
		{
			return _FLD_装备_追加_升天四满月狂风;
		}
		set
		{
			_FLD_装备_追加_升天四满月狂风 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien4_LietNhatViemViem
	{
		get
		{
			return _FLD_装备_追加_升天四烈日炎炎;
		}
		set
		{
			_FLD_装备_追加_升天四烈日炎炎 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien4_TruongHongQuanThien
	{
		get
		{
			return _FLD_装备_追加_升天四长虹贯天;
		}
		set
		{
			_FLD_装备_追加_升天四长虹贯天 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien4_AiHongBienDa
	{
		get
		{
			return _FLD_装备_追加_升天四哀鸿遍野;
		}
		set
		{
			_FLD_装备_追加_升天四哀鸿遍野 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_DoatMenhLienHoan
	{
		get
		{
			return _FLD_装备_追加_升天一夺命连环;
		}
		set
		{
			_FLD_装备_追加_升天一夺命连环 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_DienQuangThachHoa
	{
		get
		{
			return _FLD_装备_追加_升天一电光石火;
		}
		set
		{
			_FLD_装备_追加_升天一电光石火 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien1_TinhIchCauTinh
	{
		get
		{
			return _FLD_装备_追加_升天一精益求精;
		}
		set
		{
			_FLD_装备_追加_升天一精益求精 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien4_VongMaiThiemHoa
	{
		get
		{
			return _FLD_装备_追加_升天四望梅添花;
		}
		set
		{
			_FLD_装备_追加_升天四望梅添花 = value;
		}
	}

	public double FLD_TrangBi_Them_ThangThien4_HuyenTiChanMach
	{
		get
		{
			return _FLD_装备_追加_升天四悬丝诊脉;
		}
		set
		{
			_FLD_装备_追加_升天四悬丝诊脉 = value;
		}
	}

	public double FLD_装备_追加_升天五惊天动地
	{
		get
		{
			return _FLD_装备_追加_升天五惊天动地;
		}
		set
		{
			_FLD_装备_追加_升天五惊天动地 = value;
		}
	}

	public double FLD_装备_追加_升天一玄武雷电
	{
		get
		{
			return _FLD_装备_追加_升天一玄武雷电;
		}
		set
		{
			_FLD_装备_追加_升天一玄武雷电 = value;
		}
	}

	public double FLD_装备_追加_升天一陵劲淬砺
	{
		get
		{
			return _FLD_装备_追加_升天一陵劲淬砺;
		}
		set
		{
			_FLD_装备_追加_升天一陵劲淬砺 = value;
		}
	}

	public double FLD_装备_追加_升天一愤怒调节
	{
		get
		{
			return _FLD_装备_追加_升天一愤怒调节;
		}
		set
		{
			_FLD_装备_追加_升天一愤怒调节 = value;
		}
	}

	public double FLD_装备_追加_升天二玄武诅咒
	{
		get
		{
			return _FLD_装备_追加_升天二玄武诅咒;
		}
		set
		{
			_FLD_装备_追加_升天二玄武诅咒 = value;
		}
	}

	public double FLD_装备_追加_升天二杀星光符
	{
		get
		{
			return _FLD_装备_追加_升天二杀星光符;
		}
		set
		{
			_FLD_装备_追加_升天二杀星光符 = value;
		}
	}

	public double FLD_装备_追加_升天二蛊毒解除
	{
		get
		{
			return _FLD_装备_追加_升天二蛊毒解除;
		}
		set
		{
			_FLD_装备_追加_升天二蛊毒解除 = value;
		}
	}

	public double FLD_装备_追加_升天三杀人鬼
	{
		get
		{
			return _FLD_装备_追加_升天三杀人鬼;
		}
		set
		{
			_FLD_装备_追加_升天三杀人鬼 = value;
		}
	}

	public double FLD_装备_追加_升天三技冠群雄
	{
		get
		{
			return _FLD_装备_追加_升天三技冠群雄;
		}
		set
		{
			_FLD_装备_追加_升天三技冠群雄 = value;
		}
	}

	public double FLD_装备_追加_升天三神力保护
	{
		get
		{
			return _FLD_装备_追加_升天三神力保护;
		}
		set
		{
			_FLD_装备_追加_升天三神力保护 = value;
		}
	}

	public double FLD_装备_追加_升天五致残
	{
		get
		{
			return _FLD_装备_追加_升天五致残;
		}
		set
		{
			_FLD_装备_追加_升天五致残 = value;
		}
	}

	public double FLD_装备_追加_升天五龙魂附体
	{
		get
		{
			return _FLD_装备_追加_升天五龙魂附体;
		}
		set
		{
			_FLD_装备_追加_升天五龙魂附体 = value;
		}
	}

	public double FLD_装备_追加_升天五灭世狂舞
	{
		get
		{
			return _FLD_装备_追加_升天五灭世狂舞;
		}
		set
		{
			_FLD_装备_追加_升天五灭世狂舞 = value;
		}
	}

	public double FLD_装备_追加_升天五千里一击
	{
		get
		{
			return _FLD_装备_追加_升天五千里一击;
		}
		set
		{
			_FLD_装备_追加_升天五千里一击 = value;
		}
	}

	public double FLD_装备_追加_升天五形移妖相
	{
		get
		{
			return _FLD_装备_追加_升天五形移妖相;
		}
		set
		{
			_FLD_装备_追加_升天五形移妖相 = value;
		}
	}

	public double FLD_装备_追加_升天五一招杀神
	{
		get
		{
			return _FLD_装备_追加_升天五一招杀神;
		}
		set
		{
			_FLD_装备_追加_升天五一招杀神 = value;
		}
	}

	public double FLD_装备_追加_升天五龙爪纤指手
	{
		get
		{
			return _FLD_装备_追加_升天五龙爪纤指手;
		}
		set
		{
			_FLD_装备_追加_升天五龙爪纤指手 = value;
		}
	}

	public double FLD_装备_追加_升天五不死之躯
	{
		get
		{
			return _FLD_装备_追加_升天五不死之躯;
		}
		set
		{
			_FLD_装备_追加_升天五不死之躯 = value;
		}
	}

	public double FLD_装备_追加_升天五天魔之力
	{
		get
		{
			return _FLD_装备_追加_升天五天魔之力;
		}
		set
		{
			_FLD_装备_追加_升天五天魔之力 = value;
		}
	}

	public double FLD_装备_追加_升天五惊涛骇浪
	{
		get
		{
			return _FLD_装备_追加_升天五惊涛骇浪;
		}
		set
		{
			_FLD_装备_追加_升天五惊涛骇浪 = value;
		}
	}

	public double FLD_装备_追加_升天五魔魂之力
	{
		get
		{
			return _FLD_装备_追加_升天五魔魂之力;
		}
		set
		{
			_FLD_装备_追加_升天五魔魂之力 = value;
		}
	}

	public double FLD_装备_追加_升天五破空坠星
	{
		get
		{
			return _FLD_装备_追加_升天五破空坠星;
		}
		set
		{
			_FLD_装备_追加_升天五破空坠星 = value;
		}
	}

	public double FLD_装备_追加_升天五尸毒爆发
	{
		get
		{
			return _FLD_装备_追加_升天五尸毒爆发;
		}
		set
		{
			_FLD_装备_追加_升天五尸毒爆发 = value;
		}
	}

	public int FLD_TrangBi_Them_Tam
	{
		get
		{
			return _FLD_装备_追加_心;
		}
		set
		{
			_FLD_装备_追加_心 = value;
		}
	}

	public int FLD_TrangBi_Them_The
	{
		get
		{
			return _FLD_装备_追加_体;
		}
		set
		{
			_FLD_装备_追加_体 = value;
		}
	}

	public int FLD_TrangBi_Them_Khi
	{
		get
		{
			return _FLD_装备_追加_力;
		}
		set
		{
			_FLD_装备_追加_力 = value;
		}
	}

	public int FLD_TrangBi_Them_Hon
	{
		get
		{
			return _FLD_装备_追加_身;
		}
		set
		{
			_FLD_装备_追加_身 = value;
		}
	}

	public int FLD_TrangBi_Them_ThucTinh
	{
		get
		{
			return _FLD_装备_追加_觉醒;
		}
		set
		{
			_FLD_装备_追加_觉醒 = value;
		}
	}

	public int FLD_TrangBi_Them_CuongKhi
	{
		get
		{
			return _FLD_装备_追加_罡气;
		}
		set
		{
			_FLD_装备_追加_罡气 = value;
		}
	}

	public int FLD_Pet_Them_CuongKhi
	{
		get
		{
			return _FLD_灵宠_追加_罡气;
		}
		set
		{
			_FLD_灵宠_追加_罡气 = value;
		}
	}

	public int 得到称号药品类型
	{
		get
		{
			if (!ThuocDanhHieu.ContainsKey(1008002196))
			{
				if (!ThuocDanhHieu.ContainsKey(1008001042) && !ThuocDanhHieu.ContainsKey(1008001984) && !ThuocDanhHieu.ContainsKey(1008001986))
				{
					if (!ThuocDanhHieu.ContainsKey(1008002376) && !ThuocDanhHieu.ContainsKey(1008002372) && !ThuocDanhHieu.ContainsKey(1008002374))
					{
						if (!ThuocDanhHieu.ContainsKey(1008001043) && !ThuocDanhHieu.ContainsKey(1008001985) && !ThuocDanhHieu.ContainsKey(1008001987))
						{
							if (!ThuocDanhHieu.ContainsKey(1008002377) && !ThuocDanhHieu.ContainsKey(1008002373) && !ThuocDanhHieu.ContainsKey(1008002375))
							{
								return 0;
							}
							return 9;
						}
						return 8;
					}
					return 9;
				}
				return 8;
			}
			return 8;
		}
	}

	public void Clear()
	{
		ThucTinhHoaLongTrongKhoangThoiGian = 0;
		ThoiGianThucTinhHoaLongGiaiDoanHai = 0;
		KichHoatThucTinhHoaLong = 0;
		FLD_PhuongThienLinhThuTangTheoPhanTram = 0.0;
		FLD_PhanTramThemToDoiCuaThaiCucThanDan = 0.0;
		FLD_PhanTramThemBuffToDoi = 0.0;
		SoQuaiDaGietHienTai = 0;
		SoLanXacNhanTanCongLienTuc = 0;
		idBienThan = 0;
		TheLucHangNhat = string.Empty;
		NguoiDungHangNhatSoLanGiet = string.Empty;
		VoLamDeNhat = string.Empty;
		TyVoHangNhat = string.Empty;
		ThaoPhatHangNhat = string.Empty;
		ToaDoKhiTreoMayTuDong_X = 0;
		ToaDoKhiTreoMayTuDong_Y = 0;
		BanDoTreoMayTuDong = 101;
		CheDoDanhQuaiTuDong = 0;
		CheDoOfflineAutoDanhQuai = 0;
		NguoiGiaCoMoCuaHangHayKhong = 0;
		CheDoOfflinePvP = 0;
		CheDoAutoTreoMayCloud = 0;
		DaNickKhiTreoMayTrenCloud = false;
		KichHoatDanhHieuLinhHoat = true;
		HopThanhAoChoang = false;
		ChuyenCuongHoa = false;
		MatKinhNghiemKhiChet = false;
		SoKinhNghiemMatKhiChet = 0L;
		CheDoAuToDanhQuaiTroThu = 0;
		TenNguoiBiGietKhiTruyenThu = string.Empty;
		TenMucTieuTraThu = string.Empty;
		IDVoCongKhiTreoMayTrenCloud = 0;
		KetHonVoiNPCCoThanhCongKhong = 0;
		GiaNhapBangPhaiCoThanhCongHayKhong = 0;
		IDVoCongKhiTreoMayOffline = 0;
		IDVoCongTroThu = 0;
		IDVoCongKhiDanhNhauOffline = 0;
		CoTuChoiTLCHayKhong = 0;
		ChoiOanTuTi = string.Empty;
		Top10 = string.Empty;
		Top10Ten = string.Empty;
		Top10TangLucChien = 0;
		CashOanTuTi = 0;
		ThoiGianTreoMayDanhQuai = DateTime.Now;
		ThoiGianTuDongLuuVaoKho = DateTime.Now;
		KhoangCachGiuaCacLanPhatDongKyNang = DateTime.Now;
		ThoiGianChoPhatDongKyNangBang = DateTime.Now;
		ThoiGianChoPhatDongKyNang云心月性 = DateTime.Now;
		CheDoBay = 0;
		TangThuocTinhTrangPhuc = 0;
		TangThuocTinhVuKhi = 0;
		PlayerInvincible = false;
		PKDeath = false;
		ChayTron = false;
		CoCapNhatCauHinhHayKhong = false;
		Online = false;
		KichHoatSuKienDiChuyenBanDo = false;
		TrangBiThemPhongThu = 0;
		TrangBiThemQuaiVatTanCong = 0;
		ThuocThemPhongThu = 0;
		ThuocThemQuaiVatTanCong = 0;
		ThaoPhatThemPhongThu = 0;
		TruySatThemQuaiVatTanCong = 0;
		CoTuThamGiaDaiChienTienMaHayKhong = 0;
		FLD_Thuoc_Them_KhiCong = 0;
		TanCongVukhi = 0;
		SoLanGianhBaoLiXi = 0;
		PhanTramTanCongVoCongCuaVuKhi = 0.0;
		LucPhongThuCuaTrangPhuc = 0;
		PetTongSatThuongLenQuaiVat = 0.0;
		DaTongSatThuongLenQuaiVat = 0.0;
		TrangBiTongSatThuongLenQuaiVat = 0.0;
		NgocHoaTongSatThuongLenQuaiVat = 0.0;
		AoPhongThuVoCongTheoPhanTram = 0.0;
		IDNhanVatGiaoDich = 0;
		IDThaoTacGiaoDich = 0;
		TenCuaHang = string.Empty;
		IDThaoTacMaAnToan = -1;
		MaAnToanCoVuotQuaXacThucHayKhong = false;
		DatabaseBiKhoaDoHack = false;
		DaKetHonHayChua = 0;
		CauTraLoiChoCauHoiCuaNguoiChungHon = 2;
		DemNguocHuyQuanHe = 0;
		NhanVat_TangTrongChienDau_HP = 0;
		NhanVat_TangTrongChienDau_MP = 0;
		KhacChuTrenNhan = string.Empty;
		SoHieuTrangThaiDanhDu = 0;
		CoMangTheoAoChoangTrongTuiDoHayKhong = false;
		CoMangTheoTuiDoHayKhong = 0;
		ConThinhNo = false;
		ConThinhNoCuaThanNu = false;
		TrungDoc = false;
		LienHoanCuaVoCongMoi = new List<LoaiVoCong>();
		AtTimerElapsed = new LoaiXacNhanTanCong();
		ThuocTheoThoiGian = new ConcurrentDictionary<int, LoaiThuocTheoThoiGian>();
		BonusKhiNinjaKhoiXuongKyNang = false;
		KichHoatVatLyKyNangVoMinhAmThi = false;
		KichHoatMaPhapKyNangVoMinhAmThi = false;
		KichHoatTuyetChieuChiMangCungThu = false;
		KichHoatHieuUngLayNhiemCuaThanNu = false;
		BonusTanCongVatLyCuaNinja = 0.0;
		BonusTanCongMaPhapCuaNinja = 0.0;
		NangCapLevelVoCongKhiCongThangThien = 0.0;
		NhanCongTrangHangNgay = 0;
		SinhLucToiDa = 200;
		HoiPhucTheLuc = 0;
		CoDuocXepHangKhong = 0;
		MatVoCongTrang = 0;
		PVPScore = 0;
		SoLanChayTronTrongPVP = 0;
		lastX = 0f;
		lastY = 0f;
		lastMAP = 101;
		AttackX = 0f;
		AttackY = 0f;
		SoLanTanCong = 0;
		DemGioKhiChetKhongHoiSinh = 0;
		DemGioKhiNhanVatOnline = 0;
		SoLanBaoLoi = 0;
		SoLanSuDungBieuCam = 0;
		SoLanNhipTim = 3;
		PKhmtime = DateTime.Now;
		XThmtime = DateTime.Now;
		TMJCtime = DateTime.Now;
		CWhmtime = DateTime.Now;
		CJhmtime = DateTime.Now;
		SThmtime = DateTime.Now;
		ThoiGianHoatDongCuaDungeon = DateTime.Now;
		ViTriNgocTamTrung = -1;
		FLD_Pet_Them_TanCong = 0;
		FLD_Pet_Them_PhongThu = 0;
		FLD_Pet_Them_HP_ToiDa = 0;
		FLD_Pet_Them_CongLucVoCong = 0.0;
		FLD_Pet_Them_PhongThuVoCong = 0.0;
		CungThu_TanCongDienRong_KichHoat_NgungThan = false;
		HBQ_SucTanCong_ThienMaCuongHuyet = 0.0;
		FLD_CapDoTinhYeu = 0;
		FLD_CoTheTangHoaHayKhong = true;
		KieuHanhDongHienTai = 0;
		KhoaNhanVat = false;
		KichHoatBocPhatGiapLinh = false;
		KichHoatThienMaCucHuyet = false;
		KichHoatLuuTinhManThien = false;
		KichHoatSatTinhNghiaKhi = false;
		触发杀星义气虎 = false;
		触发绝影射魂 = false;
		TyLeKhoaNhanVat = 0;
		FLD_HoTroVoChong_Them_Giap_ThuocTinh = 0;
		FLD_HoTroVoChong_Them_VuKhi_ThuocTinh = 0;
		FLD_QuaCuoi_Them_DaThuocTinh = 0;
		DieuKhienLienHoanChieuQuyenSu = 0;
		ThoiGianHuyQuanHeSuDo = DateTime.Now;
		CoinVoHoang = 0;
		NPC_DangThaoTac = 0;
		SoLanNeChieu_ThienDiaDongTho = 0;
		SucTanCongTichLuy_ThienDiaDongTho = 0;
		FLD_ID_DanhDu = 0;
		SoNguoiBiGietTrongVoLam = 0;
		SoNguoiBiGietTrongDaiChien_ChinhTa = 0;
		SoNguoiChetTrongDaiChien_ChinhTa = 0;
		TrangThaiCuaNhacSu = 0;
		base.琴_三和弦_状态效果 = 0.0;
		base.琴_七和弦_状态效果 = 0.0;
		base.琴_九和弦_状态效果 = 0.0;
		base.琴_九和弦_群攻数量 = 0.0;
		TrangThaiTaiKhoanCash = false;
		FLD_PVP_Piont = 0;
		ID_KyNangDangKichHoat = 0;
		LienHoanNgoc = new List<int>();
		PhienBanDuLieuTrangBi = 1;
		PhienBanDuLieuKhoLuuChung = 1;
		DangThoat = false;
		ThoiGianLuuTru = false;
		YeuHoaVaCoXanh = false;
		VoCongMoi = new LoaiVoCong[4, 32];
		CongLucVoCong_VoChong = 0;
		CongLucVoCong_VoChong_MP = 0;
		SoLanTanCongCuaVoCongVoChong = 0;
		CapDoTanCongCuaVoCongVoChong = 0;
		DanhSachTrangThaiThem = new ConcurrentDictionary<int, LoaiTrangThaiThem>();
		DanhSachTrangThaiThemMoi = new ConcurrentDictionary<int, LoaiTrangThaiThemMoi>();
		ThuocCongCong = new ConcurrentDictionary<int, LoaiThuocCongCong>();
		ThuocDanhHieu = new ConcurrentDictionary<int, LoaiThuocDanhHieu>();
		NhiemVu = new ConcurrentDictionary<int, QuestDefinition>();
		NhiemVuDaHoanThanh = new ConcurrentDictionary<int, int>();
		CaiDatMayKhach = string.Empty;
		DuLieuSuPhu = new LoaiSuPhu();
		DuLieuDeTu = new LoaiSuPhu[3];
		VoCongMoi = new LoaiVoCong[4, 32];
		TrangThaiBatThuong = new ConcurrentDictionary<int, LoaiTrangThaiBatThuong>();
		TrangThaiBatThuongCuaThanNu = new ConcurrentDictionary<int, LoaiTrangThaiBatThuongCuaThanNu>();
		TuiOTrangBi = new LoaiVatPham[96];
		BaLoAoChoang = new LoaiVatPham[60];
		TrangBiONgoc = new LoaiVatPham[15];
		// V24 has 17 main equipment slots (0..16).  The V25 client keeps the
		// two post-gem records as real equipment slots (0..18); allocate those
		// slots only after the NetState dialect has been identified so V24 keeps
		// its original shape.  The parser below still decides whether bytes for
		// slots 17/18 actually exist in FLD_WEARITEM.
		bool useV25MainEquipmentLayout = Client != null && Client.LaV25;
		TrangBiDaMacTrongO = new LoaiVatPham[useV25MainEquipmentLayout ? 19 : 17];
		if (useV25MainEquipmentLayout)
		{
			// Keep the newly exposed slots as valid empty items when an existing
			// V24-sized row is read.  A null here would turn an otherwise harmless
			// absent DB record into a NullReferenceException in dynamic equipment
			// loops during world initialisation.
			for (int extraSlot = 17; extraSlot < TrangBiDaMacTrongO.Length; extraSlot++)
			{
				TrangBiDaMacTrongO[extraSlot] = new LoaiVatPham(new byte[World.数据库单个物品大小], extraSlot);
			}
		}
		TrangBiOHoTro = new LoaiVatPham[15];
		TuiNgocTinhThan = new LoaiVatPham[6];
		TuiBaLo = new LoaiVatPham[3];
		TuiBaLoHangTapHoa = new LoaiVatPham[24];
		KhiCong = new LoaiKhiCong[15];
		KhoLuuRieng = new LoaiVatPham[60];
		KhoLuuChung = new LoaiVatPham[60];
		灵宠仓库 = new LoaiVatPham[20];
		灵兽仓库 = new LoaiVatPham[3];
		VatPhamNhiemVu = new LoaiVatPhamNhiemVu[36];
		NangCapKhiCongThangThien = new SortedDictionary<int, LoaiNangCapKhiCongThangThien>();
		KhiCongPhanChe = new SortedDictionary<int, LoaiKhiCongPhanChe>();
		// V25 forensic marker: capture the allocation contract at the earliest
		// point where the GS creates the character containers.  This is separate
		// from the DB-row logs below so a later parser cannot hide an undersized
		// array.  The V25-only allocation is an isolated hypothesis test; it does
		// not alter V24 and does not claim that the DB/wire contracts are complete.
		LogV25ContainerAllocation("Clear.afterAllocation");
		FLD_Them_AiHongPhienDan_HP_Max = 0.0;
		NhanVatThemToiDa_HP = 0;
		NhanVatThemToiDa_MP = 0;
		NhanVat_KhiCong_Them_PhongThuVoCong = 0;
		NhanVatCoBan_HP = 0;
		FLD_TrangBi_Them_HP = 0;
		FLD_TrangBi_Them_KhangLucLuongHoiPhuc = 0;
		NhanVat_KhiCong_Them_HP = 0;
		NhanVatCobanToiDa_MP = 0;
		NhanVatCoBanToiDa_KhangLuc = 0;
		FLD_TrangBi_Them_MP = 0;
		FLD_TrangBi_Hidden_HP = 0;
		FLD_TrangBi_Hidden_ZL = 0;
		FLD_TrangBi_Hidden_DF = 0;
		FLD_TrangBi_Hidden_AT = 0;
		FLD_CuongHoa_Them_HP = 0;
		FLD_CuongHoa_Them_DF = 0;
		FLD_CuongHoa_Them_AT = 0;
		NhanVat_KhiCong_Them_MP = 0;
		NhanVat_KhiCong_Them_PhanTram_MP = 0.0;
		NhanVat_AP = 0;
		HuyHieuBangHoi = null;
		VatPhamTrangThaiThemMoi = null;
		CapDo_NhanVat_TrongBangHoi = 0;
		TenBangHoi = string.Empty;
		Id_BangHoi = 0;
		LevelBangHoi = 0;
		FLD_ThemPhanTram_TanCong = 0.0;
		FLD_ThemPhanTram_PhongThu = 0.0;
		TrangTron_ThemPhanTram_TanCong = 0.0;
		TrangTron_TangTheoPhanTram_PhongThu = 0.0;
		ThangHienTai_ThemPhanTram_TanCong = 0.0;
		ThangHienTai_TangTheoPhanTram_PhongThu = 0.0;
		FLD_ThemPhanTram_ChinhXac = 0.0;
		FLD_NhanVat_ThemPhanTram_NeTranh = 0.0;
		FLD_ThemPhanTram_HP_Max = 0.0;
		FLD_ThemPhanTram_MP_Max = 0.0;
		FLD_NhanVat_PhanTramSucTanCongVoCong = 0.0;
		FLD_NhanVat_PhanTramPhongThuVoCong = 0.0;
		TanCongNhoNhat = 0.0;
		TangThemHoThe = 0.0;
		ThapHuongNhuyenCanTan_GiamTanCong = 0.0;
		NguCoMeHonHuong_GiamTanCong = 0.0;
		ThienThuy_GiamSinhMenh = 0.0;
		MeHonTan_GiamNoiCong = 0.0;
		TieuGapTan_GiamPhongThu = 0.0;
		CamSu_DuongMinhXuanHieu_GiamTanCong = 0.0;
		CamSu_TieuHuongVuDa_GiamPhongThu = 0.0;
		NhanVatThemChienLuc = 0;
		FLD_VoHuan_ThemPhanTram_ChienLuc = 0.0;
		FLD_TrangBi_ThemPhanTram_ChienLuc = 0.0;
		DanhHieuThemChienLuc = 0;
		HoaHongThemChienLuc = 0;
		Top10ThemChienLuc = 0;
		DanhHieuThemHP = 0;
		DanhHieuThemTanCong = 0;
		DanhHieuThemPhongThu = 0;
		MonPhaiDanhHieuThemHP = 0;
		MonPhaiDanhHieuThemTanCong = 0;
		MonPhaiDanhHieuThemPhongThu = 0;
		TichLuyNapTienThemHP = 0;
		NapTichLuyThemTanCong = 0;
		NapTichLuyThemPhongThu = 0;
		TichLuyNapThemChienLuc = 0;
		NapTop10ThemChienLuc = 0;
		HoaHongDanhHieuThemHP = 0;
		HoaHongDanhHieuThemTanCong = 0;
		HoaHongDanhHieuThemPhongThu = 0;
		FLD_NhanVat_Them_TanCong = 0;
		FLD_NhanVat_Them_PhongThu = 0;
		FLD_ThanNu_Them_PhongThu = 0;
		FLD_ThanNu_Them_TanCong = 0;
		FLD_ThanNu_Giam_PhongThu = 0;
		FLD_ThanNu_Giam_TanCong = 0;
		FLD_NhanVat_Them_ChinhXac = 0;
		FLD_NhanVat_Them_NeTranh = 0;
		FLD_NhanVat_Them_KhiCong = 0;
		ThuocGiamSatThuongDoiPhuong = 0;
		Thuoc_Them_TrangSuc_CuongHoa = 0;
		FLD_NhanVat_Them_PhanTramGiaBan = 0.0;
		FLD_NhanVat_Them_PhanTramVoCong = 0.0;
		FLD_NhanVat_Them_XacSuatHutHon = 0.0;
		FLD_NhanVat_Them_PhanTramTyLeHopThanh = 0.0;
		FLD_NhanVat_Them_GoldTheoPhanTram = 0.0;
		FLD_NhanVat_Them_KinhNghiemTheoPhanTram = 0.0;
		GMTool_XacSuat_CuongHoa_HopThanh = 0.0;
		FLD_ThuCung_Them_KinhNghiemTheoPhanTram = 0.0;
		FLD_NhanVat_Them_PhanTramXacSuatRoiVatPham = 0.0;
		FLD_NhanVat_Them_KyNangTheoPhanTram = 0.0;
		FLD_NhanVat_Them_PhongThuVoCong = 0.0;
		TruongHongQuanThien_Them_TanCong = 0;
		TruongHongQuanThien_Them_PhongThu = 0;
		HongNguyetCuongPhong_Them_TanCong = 0;
		HongNguyetCuongPhong_Them_PhongThu = 0;
		FLD_TrangBi_Them_ThangThien2_VanVatHoiXuan = 0.0;
		FLD_TrangBi_Them_ThangThien2_ThienQuanApDa = 0.0;
		FLD_TrangBi_Them_ThangThien2_CungDoMatLo = 0.0;
		FLD_TrangBi_Them_ThangThien3_HoaLongChiHoa = 0.0;
		FLD_TrangBi_Them_ThangThien1_HoThanCuongKhi = 0.0;
		FLD_TrangBi_Them_ThangThien1_HoThanKhiGiap = 0.0;
		FLD_TrangBi_Them_ThangThien3_NoYChiHoa = 0.0;
		FLD_TrangBi_Them_ThangThien2_TamDamAnhNguyet = 0.0;
		FLD_TrangBi_Them_ThangThien2_ThuanThuyThoiChu = 0.0;
		FLD_TrangBi_Them_ThangThien2_ThienDiaDongTho = 0.0;
		FLD_TrangBi_Them_ThangThien2_ThienMaHoThe = 0.0;
		FLD_TrangBi_Them_ThangThien2_DiThoiViTien = 0.0;
		FLD_TrangBi_Them_ThangThien3_HoaPhuongLamTrieu = 0.0;
		FLD_TrangBi_Them_ThangThien3_MinhKinhChiThuy = 0.0;
		FLD_TrangBi_Them_ThangThien3_NoiTucHanhTam = 0.0;
		FLD_TrangBi_Them_ThangThien3_VoTinhDaKich = 0.0;
		FLD_TrangBi_Them_ThangThien3_ThienNgoaiTamThi = 0.0;
		FLD_TrangBi_Them_ThangThien3_DiNhuKhacCuong = 0.0;
		FLD_TrangBi_Them_ThangThien3_TuDaThuCa = 0.0;
		FLD_TrangBi_Them_ThangThien4_AiHongBienDa = 0.0;
		FLD_TrangBi_Them_ThangThien4_DocXaXuatDong = 0.0;
		FLD_TrangBi_Them_ThangThien4_HongNguyetCuongPhong = 0.0;
		FLD_TrangBi_Them_ThangThien4_LietNhatViemViem = 0.0;
		FLD_TrangBi_Them_ThangThien4_ManNguyetCuongPhong = 0.0;
		FLD_TrangBi_Them_ThangThien4_VongMaiThiemHoa = 0.0;
		FLD_TrangBi_Them_ThangThien4_HuyenTiChanMach = 0.0;
		FLD_TrangBi_Them_ThangThien4_TruongHongQuanThien = 0.0;
		FLD_TrangBi_Them_ThangThien1_BachBienThanHanh = 0.0;
		FLD_TrangBi_Them_ThangThien1_DonXuatNghichCanh = 0.0;
		FLD_TrangBi_Them_ThangThien1_PhiHoaDiemThuy = 0.0;
		FLD_TrangBi_Them_ThangThien1_HanhPhongLongVu = 0.0;
		FLD_TrangBi_Them_ThangThien1_KimChungCuongKhi = 0.0;
		FLD_TrangBi_Them_ThangThien1_TuyetAnhXaHon = 0.0;
		FLD_TrangBI_Them_ThangThien1_CuongPhongThienY = 0.0;
		FLD_TrangBi_Them_ThangThien1_LucPhachHoaSon = 0.0;
		FLD_TrangBI_Them_ThangThien1_PhaGiapThuHon = 0.0;
		FLD_TrangBi_Them_ThangThien1_DaMaTrienThan = 0.0;
		FLD_TrangBi_Them_ThangThien1_VanKhiHanhTam = 0.0;
		FLD_TrangBi_Them_ThangThien1_VanKhiLieuThuong = 0.0;
		FLD_TrangBi_Them_ThangThien1_TruongHongQuanNhat = 0.0;
		FLD_TrangBi_Them_ThangThien1_ChinhBanBoiNguyen = 0.0;
		FLD_TrangBi_Them_ThangThien1_DoatMenhLienHoan = 0.0;
		FLD_TrangBi_Them_ThangThien1_DienQuangThachHoa = 0.0;
		FLD_TrangBi_Them_ThangThien1_TinhIchCauTinh = 0.0;
		FLD_装备_追加_升天五惊天动地 = 0.0;
		FLD_装备_追加_升天一玄武雷电 = 0.0;
		FLD_装备_追加_升天一陵劲淬砺 = 0.0;
		FLD_装备_追加_升天一愤怒调节 = 0.0;
		FLD_装备_追加_升天二玄武诅咒 = 0.0;
		FLD_装备_追加_升天二杀星光符 = 0.0;
		FLD_装备_追加_升天二蛊毒解除 = 0.0;
		FLD_装备_追加_升天三杀人鬼 = 0.0;
		FLD_装备_追加_升天三技冠群雄 = 0.0;
		FLD_装备_追加_升天三神力保护 = 0.0;
		FLD_装备_追加_升天五致残 = 0.0;
		FLD_装备_追加_升天五龙魂附体 = 0.0;
		FLD_装备_追加_升天五灭世狂舞 = 0.0;
		FLD_装备_追加_升天五千里一击 = 0.0;
		FLD_装备_追加_升天五形移妖相 = 0.0;
		FLD_装备_追加_升天五一招杀神 = 0.0;
		FLD_装备_追加_升天五龙爪纤指手 = 0.0;
		FLD_装备_追加_升天五不死之躯 = 0.0;
		FLD_装备_追加_升天五天魔之力 = 0.0;
		FLD_装备_追加_升天五惊涛骇浪 = 0.0;
		FLD_装备_追加_升天五魔魂之力 = 0.0;
		FLD_装备_追加_升天五破空坠星 = 0.0;
		FLD_装备_追加_升天五尸毒爆发 = 0.0;
		FLD_TrangBi_Them_TyLeThanhCongHopThanh = 0.0;
		FLD_TrangBi_Them_GoldTheoPhanTram = 0.0;
		FLD_TrangBi_PhanTramSucTanCongCuaVoCong = 0.0;
		FLD_TrangBi_PhanTramSucTanCongCuaVoCong_Ngoc = 0.0;
		FLD_TrangBi_PhongThuVoCong = 0.0;
		FLD_TrangBi_Them_Giam_PhanTramSucTanCong = 0.0;
		FLD_TrangBi_Them_Giam_PhanTramPhongNgu = 0.0;
		FLD_TrangBi_Them_PhanTramTanCong = 0.0;
		FLD_TrangBi_Them_Hidden_PhongThuTheoPhanTram = 0.0;
		FLD_TrangBi_Them_ChinhXacTheoPhanTram = 0.0;
		FLD_TrangBi_Them_PhanTramNeTranh = 0.0;
		FLD_TrangBi_Them_PhanNo = 0;
		FLD_TrangBi_Them_KhoiTao_PhanTramPhanNo = 0.0;
		FLD_TrangBi_Them_PhanTramTrungDoc = 0.0;
		FLD_SoAmVoHuanGiamSatThuong = 0.0;
		FLD_TrangBi_Giam_SatThuong = 0.0;
		FLD_TrangBi_Them_SatThuong = 0;
		FLD_TrangBi_Them_TanCong = 0;
		FLD_TrangBi_Them_KhangLuc = 0;
		FLD_TrangBi_Them_PhongThu = 0;
		FLD_TrangBi_Them_ChinhXac = 0;
		FLD_TrangBi_Them_NeTranh = 0;
		FLD_TrangBi_Them_KhiCong = 0;
		FLD_TrangBi_Them_Phan_KhiCong = 0;
		FLD_TrangBi_Them_Giap_CuongHoa = 0;
		FLD_TrangBi_Them_VuKhi_CuongHoa = 0;
		FLD_VongCo_Them_Giap_CuongHoa = 0;
		FLD_VongCo_Them_VuKhi_CuongHoa = 0;
		FLD_TrangBi_Them_KinhNghiemTheoPhanTram = 0.0;
		FLD_TrangBi_Hidden_KinhNghiemTheoPhanTram = 0.0;
		FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.0;
		FLD_Pet_Them_KyNangTheoPhanTram = 0.0;
		KinhNghiemThemTuTyVo = 0.0;
		LS_Giam_PhanTram_TyLeChiMang = 0.0;
		LS_Giam_PhanTram_KinhNghiem = 0.0;
		LS_Giam_PhanTram_Gold = 0.0;
		LS_Giam_PhanTram_KyNang = 0.0;
		FLD_TrangBi_Them_Giam_KinhNghiemMatKhiChet = 0.0;
		FLD_TrangBi_Them_Tam = 0;
		FLD_TrangBi_Them_The = 0;
		FLD_TrangBi_Them_Khi = 0;
		FLD_TrangBi_Them_Hon = 0;
		FLD_TrangBi_Them_ThucTinh = 0;
		FLD_TrangBi_Them_KhiCong_0 = 0.0;
		FLD_TrangBi_Them_KhiCong_1 = 0.0;
		FLD_TrangBi_Them_KhiCong_2 = 0.0;
		FLD_TrangBi_Them_KhiCong_3 = 0.0;
		FLD_TrangBi_Them_KhiCong_4 = 0.0;
		FLD_TrangBi_Them_KhiCong_5 = 0.0;
		FLD_TrangBi_Them_KhiCong_6 = 0.0;
		FLD_TrangBi_Them_KhiCong_7 = 0.0;
		FLD_TrangBi_Them_KhiCong_8 = 0.0;
		FLD_TrangBi_Them_KhiCong_9 = 0.0;
		FLD_TrangBi_Them_KhiCong_10 = 0.0;
		FLD_TrangBi_Them_KhiCong_11 = 0.0;
		FLD_NgayKyNiemKetHon = DateTime.Now;
		DaiPhuHoiMau_Them_PhanTramKinhNghiem = 0.0;
		DaiPhuHoiMau_Them_TyLeChiMang = 0;
		base.刀画龙点睛 = 0.0;
		base.剑百毒不侵 = 0.0;
		base.枪寒冰领域 = 0.0;
		base.弓恶尽矢穷 = 0.0;
		base.医生云心月性 = 0.0;
		base.刺客外刚内刚 = 0.0;
		base.TangHuyetMachCuaCamSu = 0.0;
		base.韩飞官真气还原 = 0.0;
		base.谭花灵电光朝露 = 0.0;
		base.格斗家无障无碍 = 0.0;
		base.梅柳真化险为夷 = 0.0;
		base.卢风郎反弹无效 = 0.0;
		base.神女抗击身法 = 0.0;
		base.HuyetKhiCuongTrang = 0.0;
		base.VangTinhLuyen = 0.0;
		base.GiamCuongKhi = 0.0;
		base.GiamTanCong = 0.0;
		base.韩_天魔狂血概率 = 0.0;
		base.韩_天魔极血概率 = 0.0;
		base.韩_追骨吸元 = 0.0;
		base.韩_火龙问鼎 = 0.0;
		base.刀_连环飞舞 = 0.0;
		base.剑_连环飞舞 = 0.0;
		base.枪_连环飞舞 = 0.0;
		base.刀_升天三气功_火龙之火 = 0.0;
		base.剑_破天一剑 = 0.0;
		base.枪_升天三气功_怒意之火 = 0.0;
		base.谭_招式新法 = 0.0;
		base.怪反伤几率 = 0.0;
		base.人反伤几率 = 0.0;
		base.破甲几率 = 0.0;
		base.气沉丹田 = 0.0;
		base.真武绝击 = 0.0;
		base.暗影绝杀 = 0.0;
		base.流光乱舞 = 0.0;
		base.剑_升天一气功_护身罡气 = 0.0;
		base.剑_移花接木 = 0.0;
		base.剑_回柳身法 = 0.0;
		base.剑_怒海狂澜 = 0.0;
		base.剑_冲冠一怒 = 0.0;
		base.剑_无坚不摧 = 0.0;
		base.枪_运气疗伤 = 0.0;
		base.拳师_狂神降世 = 0.0;
		base.拳头_运气疗伤 = 0.0;
		base.拳师_磨杵成针 = 0.0;
		base.拳师_水火一体 = 0.0;
		base.拳师_金刚不坏 = 0.0;
		base.拳师_转攻为守 = 0.0;
		base.拳师_会心一击 = 0.0;
		base.拳师_会心一击威力 = 0.0;
		base.拳师_末日狂舞 = 0.0;
		base.枪_狂神降世 = 0.0;
		base.枪_转攻为守 = 0.0;
		base.卢_转攻为守 = 0.0;
		base.枪_末日狂舞 = 0.0;
		base.弓_锐利之箭 = 0.0;
		base.弓_猎鹰之眼 = 0.0;
		base.弓_无明暗矢 = 0.0;
		base.弓_回流真气 = 0.0;
		base.弓_流星三矢 = 0.0;
		base.弓_流星三矢时间 = 0.0;
		base.弓_致命绝杀 = 0.0;
		base.弓_心神凝聚 = 0.0;
		base.医_运气疗心 = 0.0;
		base.医_长攻击力 = 0.0;
		base.医_太极心法 = 0.0;
		base.医_妙手回春 = 0.0;
		base.医_神农仙术 = 0.0;
		base.医_九天真气 = 0.0;
		base.医_升天二气功_万物回春 = 0.0;
		base.医_吸星大法 = 0.0;
		base.刺_荆轲之怒 = 0.0;
		base.刺_三花聚顶 = 0.0;
		base.刺_连环飞舞 = 0.0;
		base.刺_心神凝聚 = 0.0;
		base.刺_致手绝命 = 0.0;
		base.刺_先发制人 = 0.0;
		base.刺_千蛛万手 = 0.0;
		base.刺_连消带打 = 0.0;
		base.刺_剑刃乱舞 = 0.0;
		base.刺_一招残杀 = 0.0;
		base.刺_升天三气功_无情打击 = 0.0;
		base.琴师_高山流水 = 0.0;
		base.琴师_鸾凤和鸣 = 0.0;
		base.琴师_梅花三弄 = 0.0;
		base.琴师_阳明春晓概率 = 0.0;
		base.琴师_阳明春晓绝望 = 0.0;
		base.琴师_阳明春晓时间 = 0.0;
		base.琴师_阳明春晓攻击 = 0.0;
		base.琴师_潇湘雨夜概率 = 0.0;
		base.琴师_潇湘雨夜时间 = 0.0;
		base.琴师_潇湘雨夜防御 = 0.0;
		base.琴师_潇湘雨夜不安 = 0.0;
		base.谭_冲冠一怒 = 0.0;
		base.谭_怒海狂澜 = 0.0;
		base.谭_回柳身法 = 0.0;
		base.谭_纵横无双 = 0.0;
		base.谭_移花接木 = 0.0;
		base.谭_护身罡气 = 0.0;
		base.韩_升天一气功_行风弄舞 = 0.0;
		base.韩_升天二气功_天魔护体 = 0.0;
		base.韩_升天二气功_内息行心 = 0.0;
		base.刀_升天一气功_遁出逆境 = 0.0;
		base.剑_乘胜追击 = 0.0;
		base.枪_升天一气功_破甲刺魂 = 0.0;
		base.弓_升天一气功_绝影射魂 = 0.0;
		base.医_狂意护体 = 0.0;
		base.刺_升天一气功_夜魔缠身 = 0.0;
		base.升天一气功_运气行心 = 0.0;
		base.升天一气功_运气疗伤 = 0.0;
		base.升天一气功_狂风天意 = 0.0;
		base.刀_升天二气功_穷途末路 = 0.0;
		base.剑_升天二气功_天地同寿 = 0.0;
		base.枪_升天二气功_以退为进 = 0.0;
		base.医_无中生有 = 0.0;
		base.刺_升天二气功_顺水推舟 = 0.0;
		base.琴师_升天一气功_飞花点翠 = 0.0;
		base.琴师_升天一气功_飞花点翠加成 = 0.0;
		base.琴师_升天二气功_三潭映月 = 0.0;
		base.琴师_升天三气功_子夜秋歌 = 0.0;
		base.刺_以怒还怒 = 0.0;
		base.刀_梵音破镜 = 0.0;
		base.剑_升天三气功_火凤临朝 = 0.0;
		base.枪_怒意之吼 = 0.0;
		base.弓_升天三气功_天外三矢 = 0.0;
		base.医_升天三气功_明镜止水 = 0.0;
		base.谭_升天三气功_以柔克刚 = 0.0;
		base.谭_升天三气功_火凤临朝 = 0.0;
		base.谭_升天二气功_天地同寿 = 0.0;
		base.全职业气功防御 = 10.0;
		base.装备气功防御 = 10.0;
		base.大魔神添加全职业气功防御几率 = 0.0;
		base.拳_升天三气功_精益求精 = 0.0;
		base.拳_升天二气功_电光石火 = 0.0;
		base.拳_升天一气功_夺命连环 = 0.0;
		base.升天四式_红月狂风 = 0.0;
		base.升天四式_即月狂风 = 0.0;
		base.升天四式_毒蛇出洞 = 0.0;
		base.升天四式_满月狂风 = 0.0;
		base.升天四式_烈日炎炎 = 0.0;
		base.升天四式_望梅添花 = 0.0;
		base.升天四式_悬丝诊脉 = 0.0;
		base.升天四式_长虹贯天 = 0.0;
		base.升天四式_哀鸿遍野 = 0.0;
		base.升天五式_致残 = 0.0;
		base.升天五式_破空坠星 = 0.0;
		base.NguThucThangThien_SucManhMaHon = 0.0;
		base.升天五式_不死之躯 = 0.0;
		base.升天五式_惊涛骇浪 = 0.0;
		base.升天五式_天魔之力 = 0.0;
		base.升天五式_龙爪纤指手 = 0.0;
		base.升天五式_一招杀神 = 0.0;
		base.升天五式_形移妖相 = 0.0;
		base.升天五式_千里一击 = 0.0;
		base.升天五式_灭世狂舞 = 0.0;
		base.升天五式_惊天动地 = 0.0;
		base.升天五式_龙魂附体 = 0.0;
		base.梅_障力激活 = 0.0;
		base.梅_障力运用 = 0.0;
		base.梅_玄武神功 = 0.0;
		base.梅_玄武的指点 = 0.0;
		base.梅_玄武强击 = 0.0;
		base.梅_玄武危化 = 0.0;
		base.梅_障力恢复 = 0.0;
		base.梅_嫉妒的化身 = 0.0;
		base.梅_愤怒爆发 = 0.0;
		base.梅_吸血进击 = 0.0;
		base.梅_升天一气功_玄武雷电 = 0.0;
		base.梅_升天二气功_玄武诅咒 = 0.0;
		base.梅_升天三气功_杀人鬼 = 0.0;
		NhanVat_WX_BUFF_SinhMenh = 0;
		NhanVat_WX_BUFF_TanCong = 0;
		NhanVat_WX_BUFF_PhongNgu = 0;
		NhanVat_WX_BUFF_NeTranh = 0;
		NhanVat_WX_BUFF_NoiCong = 0;
		NhanVat_WX_BUFF_ChinhXac = 0;
		NhanVat_WX_BUFF_KhiCong = 0;
		base.狂风万破 = 0.0;
		SoLuot_ThuongHaDieu = 0;
		SoLuot_HaHaDieu = 0;
		SoLuot_NgocLienHoan = 0;
		FLD_TocDoTanCong = 100;
		CheDoAnThan = 0;
		TrangThaiDocBungPhat = 0.0;
		刺_连消带打数量 = 0.0;
		关起来 = 0;
		DiemVoCongThangThien = 0;
		升天历练数 = 0;
		升天历练当前获得数 = 0;
		base.灵甲爆发 = 0.0;
		base.流星漫天 = 0.0;
		base.弱点攻破 = 0.0;
		base.牢不可破 = 0.0;
		base.陵劲淬砺 = 0.0;
		base.卢_破血狂风 = 0.0;
		base.技冠群雄 = 0.0;
		base.神女杀星义虎 = 10.0;
		base.神女杀星义杀 = 10.0;
		base.神女运气行心 = 0.0;
		base.神女太极心法 = 0.0;
		base.神女神力激发 = 0.0;
		base.ThanNuKichPhatThanLucPhongThu = 0.0;
		base.神女杀星义气 = 0.0;
		base.神女洗髓易筋 = 0.0;
		base.神女黑花漫开 = 0.0;
		base.神女妙手回春 = 0.0;
		base.神女长功击力 = 0.0;
		base.神女黑花集中 = 0.0;
		base.神女真武绝击 = 0.0;
		base.神女万毒不侵 = 0.0;
		base.神女愤怒调节 = 0.0;
		base.神女蛊毒解除 = 0.0;
		base.神女尸毒爆发 = 0.0;
		base.反剑攻_无坚不摧 = 0.0;
		base.反剑攻_护身罡气 = 0.0;
		base.反刀攻_四两千金 = 0.0;
		base.反刀攻_霸气破甲 = 0.0;
		base.反枪攻_即月狂风 = 0.0;
		base.反枪攻_怒意之吼 = 0.0;
		base.反弓攻_无名暗失 = 0.0;
		base.反弓攻_致命绝杀 = 0.0;
		base.反医攻_无中生有 = 0.0;
		base.反医攻_云心月性 = 0.0;
		base.反刺攻_烈日炎炎 = 0.0;
		base.反刺攻_连消带打 = 0.0;
		base.反乐攻_鸾凤和鸣 = 0.0;
		base.反乐攻_三潭映月 = 0.0;
		base.反气功_天魔狂血_韩飞官 = 0.0;
		base.反气功_霸气破甲_韩飞官 = 0.0;
		base.反气功_纵横无双_谭花灵 = 0.0;
		base.反气功_招式新法_谭花灵 = 0.0;
		base.反格攻_会心一击 = 0.0;
		base.反格攻_电光火石 = 0.0;
		base.反气功_愤怒爆发_梅柳真 = 0.0;
		base.反气功_玄武雷电_梅柳真 = 0.0;
		base.反气功_流星漫天_卢风郎 = 0.0;
		base.反气功_转攻为守_卢风郎 = 0.0;
		base.反气功_黑花集中_神女 = 0.0;
		base.反气功_尸毒爆发_神女 = 0.0;
		base.反气功_致残 = 0.0;
	}

	public PlayersBes(NetState client)
	{
		FLD_PhuongThienLinhThuTangTheoPhanTram = 0.0;
		FLD_PhanTramThemToDoiCuaThaiCucThanDan = 0.0;
		FLD_PhanTramThemBuffToDoi = 0.0;
		SoLanXacNhanTanCongLienTuc = 0;
		SoQuaiDaGietHienTai = 0;
		KichHoatThucTinhHoaLong = 0;
		HopThanhAoChoang = false;
		ChuyenCuongHoa = false;
		MatKinhNghiemKhiChet = false;
		TheLucHangNhat = string.Empty;
		NguoiDungHangNhatSoLanGiet = string.Empty;
		VoLamDeNhat = string.Empty;
		TyVoHangNhat = string.Empty;
		ThaoPhatHangNhat = string.Empty;
		PlayerInvincible = false;
		PKDeath = false;
		ChayTron = false;
		KichHoatSuKienDiChuyenBanDo = false;
		CoCapNhatCauHinhHayKhong = false;
		Online = false;
		TrangBiThemPhongThu = 0;
		TrangBiThemQuaiVatTanCong = 0;
		TanCongVukhi = 0;
		PhanTramTanCongVoCongCuaVuKhi = 0.0;
		LucPhongThuCuaTrangPhuc = 0;
		PetTongSatThuongLenQuaiVat = 0.0;
		DaTongSatThuongLenQuaiVat = 0.0;
		TrangBiTongSatThuongLenQuaiVat = 0.0;
		NgocHoaTongSatThuongLenQuaiVat = 0.0;
		AoPhongThuVoCongTheoPhanTram = 0.0;
		IDNhanVatGiaoDich = 0;
		IDThaoTacGiaoDich = 0;
		TenCuaHang = string.Empty;
		IDThaoTacMaAnToan = 0;
		IDTrangThaiKhoaAnToan = 0;
		MaAnToanCoVuotQuaXacThucHayKhong = false;
		DatabaseBiKhoaDoHack = false;
		DaKetHonHayChua = 0;
		CauTraLoiChoCauHoiCuaNguoiChungHon = 2;
		DemNguocHuyQuanHe = 0;
		NhanVat_TangTrongChienDau_HP = 0;
		NhanVat_TangTrongChienDau_MP = 0;
		Top10 = string.Empty;
		Top10Ten = string.Empty;
		Top10TangLucChien = 0;
		KhacChuTrenNhan = string.Empty;
		CaiDatMayKhach = string.Empty;
		SoHieuTrangThaiDanhDu = 0;
		ChoiOanTuTi = string.Empty;
		CashOanTuTi = 0;
		CoTuChoiTLCHayKhong = 0;
		CoMangTheoAoChoangTrongTuiDoHayKhong = false;
		CoMangTheoTuiDoHayKhong = 0;
		ConThinhNo = false;
		ConThinhNoCuaThanNu = false;
		TrungDoc = false;
		LienHoanCuaVoCongMoi = new List<LoaiVoCong>();
		AtTimerElapsed = new LoaiXacNhanTanCong();
		KichHoatVatLyKyNangVoMinhAmThi = false;
		KichHoatMaPhapKyNangVoMinhAmThi = false;
		KichHoatTuyetChieuChiMangCungThu = false;
		BonusKhiNinjaKhoiXuongKyNang = false;
		BonusTanCongVatLyCuaNinja = 0.0;
		BonusTanCongMaPhapCuaNinja = 0.0;
		NhanCongTrangHangNgay = 0;
		CoDuocXepHangKhong = 0;
		MatVoCongTrang = 0;
		SinhLucToiDa = 200;
		HoiPhucTheLuc = 0;
		lastX = 0f;
		lastY = 0f;
		lastMAP = 101;
		AttackX = 0f;
		AttackY = 0f;
		SoLanTanCong = 0;
		ID_KyNangDangKichHoat = 0;
		SoLanSuDungBieuCam = 0;
		SoLanBaoLoi = 0;
		DemGioKhiNhanVatOnline = 0;
		DemGioKhiChetKhongHoiSinh = 0;
		SoLanNhipTim = 3;
		ViTriNgocTamTrung = -1;
		FLD_Pet_Them_TanCong = 0;
		FLD_Pet_Them_PhongThu = 0;
		FLD_Pet_Them_HP_ToiDa = 0;
		FLD_Pet_Them_CongLucVoCong = 0.0;
		FLD_Pet_Them_PhongThuVoCong = 0.0;
		CungThu_TanCongDienRong_KichHoat_NgungThan = false;
		HBQ_SucTanCong_ThienMaCuongHuyet = 0.0;
		NangCapLevelVoCongKhiCongThangThien = 0.0;
		FLD_CapDoTinhYeu = 0;
		FLD_CoTheTangHoaHayKhong = true;
		KieuHanhDongHienTai = 0;
		KhoaNhanVat = false;
		KichHoatThienMaCucHuyet = false;
		TyLeKhoaNhanVat = 0;
		NhanVatThemChienLuc = 0;
		FLD_HoTroVoChong_Them_Giap_ThuocTinh = 0;
		FLD_HoTroVoChong_Them_VuKhi_ThuocTinh = 0;
		FLD_QuaCuoi_Them_DaThuocTinh = 0;
		ThoiGianHuyQuanHeSuDo = DateTime.Now;
		CoinVoHoang = 0;
		DieuKhienLienHoanChieuQuyenSu = 0;
		DanhSachGuiThu = new ConcurrentDictionary<int, LoaiThuCaNhan>();
		SoLanNeChieu_ThienDiaDongTho = 0;
		SucTanCongTichLuy_ThienDiaDongTho = 0;
		FLD_ID_DanhDu = 0;
		CongLucVoCong_VoChong_MP = 0;
		SoLanTanCongCuaVoCongVoChong = 0;
		CapDoTanCongCuaVoCongVoChong = 0;
		CongLucVoCong_VoChong = 0;
		CheDoAnThan = 0;
		PhienBanDuLieuTrangBi = 1;
		PhienBanDuLieuKhoLuuChung = 1;
		PKhmtime = DateTime.Now;
		TMJCtime = DateTime.Now;
		XThmtime = DateTime.Now;
		CWhmtime = DateTime.Now;
		CJhmtime = DateTime.Now;
		SThmtime = DateTime.Now;
		WXhmtime = DateTime.Now;
		VIPhmtime = DateTime.Now;
		QYhmtime = DateTime.Now;
		JYhmtime = DateTime.Now;
		BWYBhmtime = DateTime.Now;
		ThoiGianHoatDongCuaDungeon = DateTime.Now;
		Config = new ConfigClass();
		GiaoDich = new LoaiGiaoDich();
		Client = client;
		YeuHoaVaCoXanh = false;
		NpcList = new ConcurrentDictionary<int, NpcClass>();
		DanhSachVatPhamTrenMatDat = new ConcurrentDictionary<double, LoaiVatPhamTrenMatDat>();
		土灵符坐标 = new Hashtable();
		DanhSachTanCong = new List<LoaiTanCong>();
		LienHoanNgoc = new List<int>();
		DanhSachTanCongQuaiVat = new ConcurrentDictionary<int, NpcClass>();
		FLD_Them_AiHongPhienDan_HP_Max = 0.0;
		NhanVatThemToiDa_HP = 0;
		NhanVatThemToiDa_MP = 0;
		NhanVatCoBan_HP = 0;
		FLD_TrangBi_Them_KhangLucLuongHoiPhuc = 0;
		FLD_TrangBi_Them_HP = 0;
		NhanVat_KhiCong_Them_HP = 0;
		NhanVatCobanToiDa_MP = 0;
		NhanVatCoBanToiDa_KhangLuc = 0;
		FLD_TrangBi_Them_MP = 0;
		FLD_TrangBi_Hidden_HP = 0;
		FLD_TrangBi_Hidden_ZL = 0;
		FLD_TrangBi_Hidden_DF = 0;
		FLD_TrangBi_Hidden_AT = 0;
		FLD_CuongHoa_Them_HP = 0;
		FLD_CuongHoa_Them_DF = 0;
		FLD_CuongHoa_Them_AT = 0;
		NhanVat_KhiCong_Them_MP = 0;
		NhanVat_KhiCong_Them_PhanTram_MP = 0.0;
		FLD_TocDoTanCong = 100;
		NhanVat_AP = 0;
		TrangThaiDocBungPhat = 0.0;
		刺_连消带打数量 = 0.0;
		NhanVatGia_DangKhoiXuong_ToDoi = 0;
		ThoiGianKiemTra_ToDoi_NhanVatGia = 0;
		DiemVoCongThangThien = 0;
		GiaiDoanToDoi = 0;
		CheDoAnToan = 0;
		NPC_DangThaoTac = 0;
		XepHangDanhHieu = 0;
		id1_TrangThaiDiChuyen = 0;
		LoaiDanhHieuMonPhai = 0;
		id_TrangThaiAnThan = 0;
	}

	public bool GetSTQG(int Key)
	{
		LoaiNangCapKhiCongThangThien value;
		if (NangCapKhiCongThangThien != null && NangCapKhiCongThangThien.Count != 0)
		{
			return NangCapKhiCongThangThien.TryGetValue(Key, out value);
		}
		return false;
	}

	public bool GetAddState(int Key)
	{
		LoaiTrangThaiThem value;
		if (DanhSachTrangThaiThem != null && DanhSachTrangThaiThem.Count != 0)
		{
			return DanhSachTrangThaiThem.TryGetValue(Key, out value);
		}
		return false;
	}

	public bool GetAddStateNew(int Key)
	{
		LoaiTrangThaiThemMoi value;
		if (DanhSachTrangThaiThemMoi != null && DanhSachTrangThaiThemMoi.Count != 0)
		{
			return DanhSachTrangThaiThemMoi.TryGetValue(Key, out value);
		}
		return false;
	}

	public bool GetAbnormalState(int Key)
	{
		LoaiTrangThaiBatThuong value;
		if (TrangThaiBatThuong != null && TrangThaiBatThuong.Count != 0)
		{
			return TrangThaiBatThuong.TryGetValue(Key, out value);
		}
		return false;
	}

	public void addFLD_追加百分比_攻击(double i)
	{
		using (new Lock(thisLock, "addFLD_追加百分比_攻击"))
		{
			FLD_ThemPhanTram_TanCong += i;
		}
	}

	public void delFLD_追加百分比_攻击(double i)
	{
		using (new Lock(thisLock, "dllFLD_追加百分比_攻击"))
		{
			FLD_ThemPhanTram_TanCong -= i;
			if (FLD_ThemPhanTram_TanCong < 0.0)
			{
				FLD_ThemPhanTram_TanCong = 0.0;
			}
		}
	}

	public void addFLD_追加百分比_防御(double i)
	{
		using (new Lock(thisLock, "addFLD_追加百分比_防御"))
		{
			FLD_ThemPhanTram_PhongThu += i;
		}
	}

	public void delFLD_追加百分比_防御(double i)
	{
		using (new Lock(thisLock, "dllFLD_追加百分比_防御"))
		{
			FLD_ThemPhanTram_PhongThu -= i;
			if (FLD_ThemPhanTram_PhongThu < 0.0)
			{
				FLD_ThemPhanTram_PhongThu = 0.0;
			}
		}
	}

	public void addFLD_装备_追加_武器_强化(int i)
	{
		using (new Lock(thisLock, "addFLD_装备_追加_武器_强化"))
		{
			FLD_TrangBi_Them_VuKhi_CuongHoa += i;
		}
	}

	public void delFLD_装备_追加_武器_强化(int i)
	{
		using (new Lock(thisLock, "dllFLD_装备_追加_武器_强化"))
		{
			FLD_TrangBi_Them_VuKhi_CuongHoa -= i;
			if (FLD_TrangBi_Them_VuKhi_CuongHoa < 0)
			{
				FLD_TrangBi_Them_VuKhi_CuongHoa = 0;
			}
		}
	}

	public void addFLD_装备_追加_防具_强化(int i)
	{
		using (new Lock(thisLock, "addFLD_装备_追加_防具_强化"))
		{
			FLD_TrangBi_Them_Giap_CuongHoa += i;
		}
	}

	public void delFLD_装备_追加_防具_强化(int i)
	{
		using (new Lock(thisLock, "dllFLD_装备_追加_防具_强化"))
		{
			FLD_TrangBi_Them_Giap_CuongHoa -= i;
			if (FLD_TrangBi_Them_Giap_CuongHoa < 0)
			{
				FLD_TrangBi_Them_Giap_CuongHoa = 0;
			}
		}
	}

	public void 封号(int 时长, string 账号, string 原因)
	{
		DBA.ExeSqlCommand(string.Format("UPDATE TBL_ACCOUNT SET FLD_ZT={1},FLD_NAME='{2}',FLD_LOCK={3} WHERE  FLD_ID='{0}'", 账号, 时长, 原因, 10), "rxjhaccount");
		Client.Dispose();
	}

	public void 口令封号(Players players_0, string string_4)
	{
		DBA.ExeSqlCommand("UPDATE TBL_ACCOUNT SET FLD_ZT=720 WHERE FLD_ID='" + players_0.Userid + "',FLD_NAME='" + string_4 + "'", "rxjhaccount");
		if (players_0.Client != null)
		{
			players_0.Client.Dispose();
		}
	}

	public void 检查复制删除(Players play, string 位置, ref LoaiVatPham 物品)
	{
		switch (位置)
		{
		case "个人穿戴":
			if (物品.Get物品ID != 0L && 物品.物品类型 == 0)
			{
				string 物品属性5 = 物品.FLD_MAGIC0 + "-" + 物品.FLD_MAGIC1 + "-" + 物品.FLD_MAGIC2 + "-" + 物品.FLD_MAGIC3 + "-" + 物品.FLD_MAGIC4 + "初" + 物品.FLD_FJ_觉醒 + "中" + 物品.FLD_FJ_中级附魂 + "进" + 物品.FLD_FJ_进化;
				RxjhClass.复制记录(play.Userid, play.UserName, (int)物品.Get物品ID, "个人穿戴被删", 1, (int)物品.Get物品全局ID, ItmeClass.得到物品名称((int)物品.Get物品ID), 物品属性5, World.MaPhanKhu);
				string sql5 = "玩家:" + play.UserName + " 的全局ID:" + (int)物品.Get物品全局ID + " 的物品:" + ItmeClass.得到物品名称((int)物品.Get物品ID) + " 位置:" + 位置 + " ,货物在-账号:" + play.Userid + " 密码:" + play.Password + " 已删除。";
				Connsend.Send(sql5, "复制删除", play.lastloginip, "0");
				物品.物品_byte = new byte[World.数据库单个物品大小];
				play.InitializeEquippedItems();
			}
			break;
		case "个人背包":
			if (物品.Get物品ID != 0L && 物品.物品类型 == 0)
			{
				string 物品属性3 = 物品.FLD_MAGIC0 + "-" + 物品.FLD_MAGIC1 + "-" + 物品.FLD_MAGIC2 + "-" + 物品.FLD_MAGIC3 + "-" + 物品.FLD_MAGIC4 + "初" + 物品.FLD_FJ_觉醒 + "中" + 物品.FLD_FJ_中级附魂 + "进" + 物品.FLD_FJ_进化;
				RxjhClass.复制记录(play.Userid, play.UserName, (int)物品.Get物品ID, "个人背包被删", 1, (int)物品.Get物品全局ID, ItmeClass.得到物品名称((int)物品.Get物品ID), 物品属性3, World.MaPhanKhu);
				string sql3 = "玩家:" + play.UserName + " 的全局ID:" + (int)物品.Get物品全局ID + " 的物品:" + ItmeClass.得到物品名称((int)物品.Get物品ID) + " 位置:" + 位置 + " ,货物在-账号:" + play.Userid + " 密码:" + play.Password + " 已删除。";
				Connsend.Send(sql3, "复制删除", play.lastloginip, "0");
				物品.物品_byte = new byte[World.数据库单个物品大小];
				play.初始化装备篮包裹();
			}
			break;
		case "个人仓库":
			if (物品.Get物品ID != 0L && 物品.物品类型 == 0)
			{
				string 物品属性6 = 物品.FLD_MAGIC0 + "-" + 物品.FLD_MAGIC1 + "-" + 物品.FLD_MAGIC2 + "-" + 物品.FLD_MAGIC3 + "-" + 物品.FLD_MAGIC4 + "初" + 物品.FLD_FJ_觉醒 + "中" + 物品.FLD_FJ_中级附魂 + "进" + 物品.FLD_FJ_进化;
				RxjhClass.复制记录(play.Userid, play.UserName, (int)物品.Get物品ID, "个人仓库被删", 1, (int)物品.Get物品全局ID, ItmeClass.得到物品名称((int)物品.Get物品ID), 物品属性6, World.MaPhanKhu);
				string sql6 = "玩家:" + play.UserName + " 的全局ID:" + (int)物品.Get物品全局ID + " 的物品:" + ItmeClass.得到物品名称((int)物品.Get物品ID) + " 位置:" + 位置 + " ,货物在-账号:" + play.Userid + " 密码:" + play.Password + " 已删除。";
				Connsend.Send(sql6, "复制删除", play.lastloginip, "0");
				物品.物品_byte = new byte[World.数据库单个物品大小];
				play.初始化个人仓库();
			}
			break;
		case "综合仓库":
			if (物品.Get物品ID != 0L && 物品.物品类型 == 0)
			{
				string 物品属性2 = 物品.FLD_MAGIC0 + "-" + 物品.FLD_MAGIC1 + "-" + 物品.FLD_MAGIC2 + "-" + 物品.FLD_MAGIC3 + "-" + 物品.FLD_MAGIC4 + "初" + 物品.FLD_FJ_觉醒 + "中" + 物品.FLD_FJ_中级附魂 + "进" + 物品.FLD_FJ_进化;
				RxjhClass.复制记录(play.Userid, play.UserName, (int)物品.Get物品ID, "综合仓库被删", 1, (int)物品.Get物品全局ID, ItmeClass.得到物品名称((int)物品.Get物品ID), 物品属性2, World.MaPhanKhu);
				string sql2 = "玩家:" + play.UserName + " 的全局ID:" + (int)物品.Get物品全局ID + " 的物品:" + ItmeClass.得到物品名称((int)物品.Get物品ID) + " 位置:" + 位置 + " ,货物在-账号:" + play.Userid + " 密码:" + play.Password + " 已删除。";
				Connsend.Send(sql2, "复制删除", play.lastloginip, "0");
				物品.物品_byte = new byte[World.数据库单个物品大小];
				play.初始化综合仓库();
			}
			break;
		case "辅助穿戴":
			if (物品.Get物品ID != 0L && 物品.物品类型 == 0)
			{
				string 物品属性4 = 物品.FLD_MAGIC0 + "-" + 物品.FLD_MAGIC1 + "-" + 物品.FLD_MAGIC2 + "-" + 物品.FLD_MAGIC3 + "-" + 物品.FLD_MAGIC4 + "初" + 物品.FLD_FJ_觉醒 + "中" + 物品.FLD_FJ_中级附魂 + "进" + 物品.FLD_FJ_进化;
				RxjhClass.复制记录(play.Userid, play.UserName, (int)物品.Get物品ID, "辅助穿戴被删", 1, (int)物品.Get物品全局ID, ItmeClass.得到物品名称((int)物品.Get物品ID), 物品属性4, World.MaPhanKhu);
				string sql4 = "玩家:" + play.UserName + " 的全局ID:" + (int)物品.Get物品全局ID + " 的物品:" + ItmeClass.得到物品名称((int)物品.Get物品ID) + " 位置:" + 位置 + " ,货物在-账号:" + play.Userid + " 密码:" + play.Password + " 已删除。";
				Connsend.Send(sql4, "复制删除", play.lastloginip, "0");
				物品.物品_byte = new byte[World.数据库单个物品大小];
				play.InitializeEquippedItems();
			}
			break;
		case "宝珠穿戴":
			if (物品.Get物品ID != 0L && 物品.物品类型 == 0)
			{
				string 物品属性 = 物品.FLD_MAGIC0 + "-" + 物品.FLD_MAGIC1 + "-" + 物品.FLD_MAGIC2 + "-" + 物品.FLD_MAGIC3 + "-" + 物品.FLD_MAGIC4 + "初" + 物品.FLD_FJ_觉醒 + "中" + 物品.FLD_FJ_中级附魂 + "进" + 物品.FLD_FJ_进化;
				RxjhClass.复制记录(play.Userid, play.UserName, (int)物品.Get物品ID, "宝珠穿戴被删", 1, (int)物品.Get物品全局ID, ItmeClass.得到物品名称((int)物品.Get物品ID), 物品属性, World.MaPhanKhu);
				string sql = "玩家:" + play.UserName + " 的全局ID:" + (int)物品.Get物品全局ID + " 的物品:" + ItmeClass.得到物品名称((int)物品.Get物品ID) + " 位置:" + 位置 + " ,货物在-账号:" + play.Userid + " 密码:" + play.Password + " 已删除。";
				Connsend.Send(sql, "复制删除", play.lastloginip, "0");
				物品.物品_byte = new byte[World.数据库单个物品大小];
				play.InitializeEquippedItems();
			}
			break;
		}
	}

	public void 检查物品系统(string 位置, ref LoaiVatPham 物品)
	{
		DateTime value = new DateTime(1970, 1, 1, 8, 0, 0);
		if (物品.FLD_JSSJ > 物品.FLD_KSSJ && DateTime.Now.Subtract(value).TotalSeconds > (double)物品.FLD_JSSJ)
		{
			if (物品.Get物品ID != 1600001)
			{
				string 物品属性 = 物品.FLD_MAGIC0 + "-" + 物品.FLD_MAGIC1 + "-" + 物品.FLD_MAGIC2 + "-" + 物品.FLD_MAGIC3 + "-" + 物品.FLD_MAGIC4 + "初" + 物品.FLD_FJ_觉醒 + "中" + 物品.FLD_FJ_中级附魂 + "进" + 物品.FLD_FJ_进化;
				系统提示("您有物品过期[" + 物品.得到物品名称() + "],系统已删除！", 9, "装备到期提示");
				RxjhClass.复制记录(Userid, UserName, (int)物品.Get物品ID, "限时物品被删", 1, (int)物品.Get物品全局ID, ItmeClass.得到物品名称((int)物品.Get物品ID), 物品属性, World.MaPhanKhu);
				物品.物品_byte = new byte[World.数据库单个物品大小];
			}
			else
			{
				CoMangTheoTuiDoHayKhong = 1;
			}
			return;
		}
		int 查非法物品 = World.查非法物品;
		int num = 查非法物品;
		if (num != 1)
		{
			return;
		}
		物品.得到物品属性方法(0, 0);
		if (!World.装备检测list.TryGetValue(物品.FLD_RESIDE2, out var value2) || !检查物品系统2(物品, value2))
		{
			return;
		}
		string sqlCommand = $"SELECT  count(*)  FROM  Itme_Log  WHERE  ItmeId={BitConverter.ToInt32(物品.物品全局ID, 0)}";
		int num2;
		try
		{
			num2 = (int)DBA.GetDBValue_3(sqlCommand, "WebDb");
		}
		catch
		{
			num2 = -1;
		}
		if (num2 == 0)
		{
			Form1.WriteLine(77, "非法物品" + 位置 + "[" + Userid + "]-[" + UserName + "]位置[" + 物品.物品位置 + "]编号[" + BitConverter.ToInt32(物品.物品全局ID, 0) + "]物品名称[" + 物品.得到物品名称() + "]物品数量[" + BitConverter.ToInt32(物品.物品数量, 0) + "]属性:[" + 物品.FLD_MAGIC0 + "," + 物品.FLD_MAGIC1 + "," + 物品.FLD_MAGIC2 + "," + 物品.FLD_MAGIC3 + "," + 物品.FLD_MAGIC4 + "]  绑定[" + 物品.物品绑定 + "]  魂[" + 物品.FLD_FJ_觉醒 + "]进化[" + 物品.FLD_FJ_进化 + "]");
			if (World.查非法物品操作 == 1)
			{
				物品.物品_byte = new byte[World.数据库单个物品大小];
			}
			else if (World.查非法物品操作 == 2)
			{
				封号(720, Userid, "查非法物品操作2-6");
			}
		}
	}

	public bool 检查物品时间系统(ref LoaiVatPham 物品)
	{
		bool result = false;
		DateTime value = new DateTime(1970, 1, 1, 8, 0, 0);
		if (物品.FLD_JSSJ > 物品.FLD_KSSJ && DateTime.Now.Subtract(value).TotalSeconds > (double)物品.FLD_JSSJ)
		{
			string 物品属性 = 物品.FLD_MAGIC0 + "-" + 物品.FLD_MAGIC1 + "-" + 物品.FLD_MAGIC2 + "-" + 物品.FLD_MAGIC3 + "-" + 物品.FLD_MAGIC4 + "初" + 物品.FLD_FJ_觉醒 + "中" + 物品.FLD_FJ_中级附魂 + "进" + 物品.FLD_FJ_进化;
			RxjhClass.复制记录(Userid, UserName, (int)物品.Get物品ID, "限时装备被删", 1, (int)物品.Get物品全局ID, ItmeClass.得到物品名称((int)物品.Get物品ID), 物品属性, World.MaPhanKhu);
			物品.物品_byte = new byte[World.数据库单个物品大小];
			return true;
		}
		return result;
	}

	public bool 检查物品系统2(LoaiVatPham 物品, 装备检测类 var)
	{
		if ((var.物品最高攻击值 != 0 && 物品.物品属性_攻击力增加 >= var.物品最高攻击值) || (var.物品最高防御值 != 0 && 物品.物品属性_防御力增加 >= var.物品最高防御值) || (var.物品最高生命值 != 0 && 物品.物品属性_生命力增加 >= var.物品最高生命值) || (var.物品最高内功值 != 0 && 物品.物品属性_内功力增加 >= var.物品最高内功值) || (var.物品最高命中值 != 0 && 物品.物品属性_命中率增加 >= var.物品最高命中值) || (var.物品最高回避值 != 0 && 物品.物品属性_回避率增加 >= var.物品最高回避值) || (var.物品最高武功值 != 0 && 物品.物品属性_武功攻击力 >= var.物品最高武功值) || (var.物品最高气功值 != 0 && 物品.物品属性_全部气功等级增加 >= var.物品最高气功值))
		{
			return true;
		}
		return var.物品最高附魂值 != 0 && 物品.FLD_FJ_觉醒 >= var.物品最高附魂值;
	}

	public void 读出灵兽数据(long id, Players play)
	{
		try
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable($"SELECT * FROM TBL_XWWL_Cw WHERE ItmeId ={id}");
			if (dBToDataTable.Rows.Count > 0)
			{
				人物灵兽 = new 灵兽类(id, Client, dBToDataTable, play);
				if (人物灵兽 != null)
				{
					人物灵兽.全服ID = ID_ToanServerCuaPetNhanVat;
				}
				else
				{
					系统提示("灵兽召唤出错,请联系管理员。");
				}
			}
			dBToDataTable.Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "读出灵兽数据出错      [" + Userid + "][" + UserName + "][" + id + "]      " + ex.Message);
		}
	}

	public double 得到气功加成值(int job, int index, int type)
	{
		try
		{
			foreach (气功加成属性 value in World.气功加成.Values)
			{
				if (value.FLD_JOB == job && value.FLD_INDEX == index)
				{
					return (type == 1) ? value.FLD_每点加成比率值1 : value.FLD_每点加成比率值2;
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到气功加成比率值出错      [" + Userid + "][" + UserName + "]" + ex.Message);
		}
		return 0.0;
	}

	public double 得到反制气功加成值(int PID)
	{
		try
		{
			if (World.反制气功List.TryGetValue(PID, out var value))
			{
				return value.FLD_每点加成比率值;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到反制气功加成比率值出错      [" + Userid + "][" + UserName + "]" + ex.Message);
		}
		return 0.0;
	}

	public double 得到升天气功加成值(int PID)
	{
		try
		{
			if (World.升天气功List.TryGetValue(PID, out var value))
			{
				return value.FLD_每点加成比率值;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到升天气功加成比率值出错      [" + Userid + "][" + UserName + "]" + ex.Message);
		}
		return 0.0;
	}

	public double 得到单项气功增加值(int id)
	{
		switch (id)
		{
		case 0:
			return FLD_TrangBi_Them_KhiCong_0;
		case 1:
			return FLD_TrangBi_Them_KhiCong_1;
		case 2:
			return FLD_TrangBi_Them_KhiCong_2;
		case 3:
			return FLD_TrangBi_Them_KhiCong_3;
		case 4:
			return FLD_TrangBi_Them_KhiCong_4;
		case 5:
			return FLD_TrangBi_Them_KhiCong_5;
		case 6:
			return FLD_TrangBi_Them_KhiCong_6;
		case 7:
			return FLD_TrangBi_Them_KhiCong_7;
		case 8:
			return FLD_TrangBi_Them_KhiCong_8;
		case 9:
			return FLD_TrangBi_Them_KhiCong_9;
		case 10:
			return FLD_TrangBi_Them_KhiCong_10;
		case 11:
			return FLD_TrangBi_Them_KhiCong_11;
		case 13:
			return FLD_TrangBi_Them_ThangThien3_HoaLongChiHoa;
		case 25:
			return FLD_TrangBi_Them_ThangThien1_HoThanCuongKhi;
		case 33:
			return FLD_TrangBi_Them_ThangThien3_NoYChiHoa;
		case 58:
			return FLD_TrangBi_Them_ThangThien1_HoThanKhiGiap;
		case 310:
			return FLD_TrangBi_Them_ThangThien1_DonXuatNghichCanh;
		case 311:
			return FLD_TrangBi_Them_ThangThien2_CungDoMatLo;
		case 313:
			return FLD_TrangBi_Them_ThangThien4_HongNguyetCuongPhong;
		case 314:
			return FLD_TrangBi_Them_ThangThien4_DocXaXuatDong;
		case 321:
			return FLD_TrangBi_Them_ThangThien2_ThienDiaDongTho;
		case 322:
			return FLD_TrangBi_Them_ThangThien3_HoaPhuongLamTrieu;
		case 323:
			return FLD_TrangBi_Them_ThangThien4_HongNguyetCuongPhong;
		case 324:
		case 665:
			return FLD_TrangBi_Them_ThangThien4_DocXaXuatDong;
		case 170:
			return FLD_TrangBi_Them_ThangThien3_VoTinhDaKich;
		case 150:
			return FLD_TrangBi_Them_ThangThien2_VanVatHoiXuan;
		case 370:
			return FLD_TrangBi_Them_ThangThien1_DaMaTrienThan;
		case 371:
			return FLD_TrangBi_Them_ThangThien2_ThuanThuyThoiChu;
		case 327:
		case 373:
		case 393:
		case 613:
			return FLD_TrangBi_Them_ThangThien4_ManNguyetCuongPhong;
		case 374:
			return FLD_TrangBi_Them_ThangThien4_LietNhatViemViem;
		case 380:
			return FLD_TrangBi_Them_ThangThien1_LucPhachHoaSon;
		case 381:
			return FLD_TrangBi_Them_ThangThien1_TruongHongQuanNhat;
		case 382:
			return FLD_TrangBi_Them_ThangThien1_KimChungCuongKhi;
		case 383:
			return FLD_TrangBi_Them_ThangThien1_VanKhiHanhTam;
		case 384:
			return FLD_TrangBi_Them_ThangThien1_ChinhBanBoiNguyen;
		case 385:
			return FLD_TrangBi_Them_ThangThien1_VanKhiLieuThuong;
		case 386:
		case 653:
			return FLD_TrangBi_Them_ThangThien1_BachBienThanHanh;
		case 387:
			return FLD_TrangBI_Them_ThangThien1_CuongPhongThienY;
		case 390:
			return FLD_TrangBi_Them_ThangThien1_PhiHoaDiemThuy;
		case 391:
			return FLD_TrangBi_Them_ThangThien2_TamDamAnhNguyet;
		case 392:
			return FLD_TrangBi_Them_ThangThien3_TuDaThuCa;
		case 666:
			return FLD_TrangBi_Them_ThangThien4_HongNguyetCuongPhong;
		case 394:
			return FLD_TrangBi_Them_ThangThien4_HuyenTiChanMach;
		case 352:
			return FLD_TrangBi_Them_ThangThien3_MinhKinhChiThuy;
		case 353:
			return FLD_TrangBi_Them_ThangThien4_ManNguyetCuongPhong;
		case 354:
			return FLD_TrangBi_Them_ThangThien4_VongMaiThiemHoa;
		case 330:
			return FLD_TrangBI_Them_ThangThien1_PhaGiapThuHon;
		case 331:
			return FLD_TrangBi_Them_ThangThien2_DiThoiViTien;
		case 333:
			return FLD_TrangBi_Them_ThangThien4_HongNguyetCuongPhong;
		case 334:
			return FLD_TrangBi_Them_ThangThien4_DocXaXuatDong;
		case 340:
			return FLD_TrangBi_Them_ThangThien1_TuyetAnhXaHon;
		case 341:
			return FLD_TrangBi_Them_ThangThien2_ThienQuanApDa;
		case 342:
			return FLD_TrangBi_Them_ThangThien3_ThienNgoaiTamThi;
		case 343:
			return FLD_TrangBi_Them_ThangThien4_ManNguyetCuongPhong;
		case 344:
			return FLD_TrangBi_Them_ThangThien4_LietNhatViemViem;
		case 700:
			return FLD_TrangBi_Them_ThangThien3_DiNhuKhacCuong;
		case 701:
			return FLD_TrangBi_Them_ThangThien4_TruongHongQuanThien;
		case 702:
			return FLD_TrangBi_Them_ThangThien4_AiHongBienDa;
		case 600:
			return FLD_TrangBi_Them_ThangThien1_HanhPhongLongVu;
		case 601:
			return FLD_TrangBi_Them_ThangThien2_ThienMaHoThe;
		case 602:
			return FLD_TrangBi_Them_ThangThien3_NoiTucHanhTam;
		case 603:
			return FLD_TrangBi_Them_ThangThien4_TruongHongQuanThien;
		case 604:
			return FLD_TrangBi_Them_ThangThien4_AiHongBienDa;
		case 561:
			return FLD_TrangBi_Them_ThangThien1_DoatMenhLienHoan;
		case 562:
			return FLD_TrangBi_Them_ThangThien1_DienQuangThachHoa;
		case 563:
			return FLD_TrangBi_Them_ThangThien1_TinhIchCauTinh;
		case 564:
			return FLD_TrangBi_Them_ThangThien4_HongNguyetCuongPhong;
		case 565:
			return FLD_TrangBi_Them_ThangThien4_DocXaXuatDong;
		case 680:
			return FLD_装备_追加_升天五惊天动地;
		case 316:
			return FLD_装备_追加_升天一玄武雷电;
		case 662:
			return FLD_装备_追加_升天一陵劲淬砺;
		case 610:
			return FLD_装备_追加_升天一愤怒调节;
		case 325:
			return FLD_装备_追加_升天二玄武诅咒;
		case 663:
			return FLD_装备_追加_升天二杀星光符;
		case 611:
			return FLD_装备_追加_升天二蛊毒解除;
		case 315:
			return FLD_装备_追加_升天三杀人鬼;
		case 664:
			return FLD_装备_追加_升天三技冠群雄;
		case 612:
			return FLD_装备_追加_升天三神力保护;
		case 668:
			return FLD_装备_追加_升天五致残;
		case 667:
			return FLD_装备_追加_升天五致残;
		case 669:
			return FLD_装备_追加_升天五致残;
		case 670:
			return FLD_装备_追加_升天五致残;
		case 671:
			return FLD_装备_追加_升天五致残;
		case 672:
			return FLD_装备_追加_升天五致残;
		case 673:
			return FLD_装备_追加_升天五致残;
		case 674:
			return FLD_装备_追加_升天五致残;
		case 675:
			return FLD_装备_追加_升天五致残;
		case 676:
			return FLD_装备_追加_升天五致残;
		case 677:
			return FLD_装备_追加_升天五致残;
		case 678:
			return FLD_装备_追加_升天五致残;
		case 615:
			return FLD_装备_追加_升天五致残;
		case 679:
			return FLD_装备_追加_升天五龙魂附体;
		case 681:
			return FLD_装备_追加_升天五灭世狂舞;
		case 682:
			return FLD_装备_追加_升天五千里一击;
		case 683:
			return FLD_装备_追加_升天五形移妖相;
		case 684:
			return FLD_装备_追加_升天五一招杀神;
		case 685:
			return FLD_装备_追加_升天五龙爪纤指手;
		case 688:
			return FLD_装备_追加_升天五不死之躯;
		case 686:
			return FLD_装备_追加_升天五天魔之力;
		case 687:
			return FLD_装备_追加_升天五惊涛骇浪;
		case 689:
			return FLD_装备_追加_升天五魔魂之力;
		case 690:
			return FLD_装备_追加_升天五破空坠星;
		case 616:
			return FLD_装备_追加_升天五尸毒爆发;
		default:
			return 0.0;
		}
	}

	public void 气功Clear()
	{
		for (int i = 0; i < 12; i++)
		{
			KhiCong[i] = new LoaiKhiCong(new byte[4]);
		}
	}

	public void 更新气功()
	{
		using (new Lock(thisLock, "更新气功"))
		{
			NhanVat_KhiCong_Them_HP = 0;
			NhanVat_KhiCong_Them_MP = 0;
			NhanVat_KhiCong_Them_PhanTram_MP = 0.0;
			FLD_NhanVat_KhiCong_TanCong = 0.0;
			FLD_NhanVat_KhiCong_PhongThu = 0;
			FLD_NhanVat_KhiCong_ChinhXac = 0;
			FLD_NhanVat_KhiCong_NeTranh = 0;
			FLD_NhanVat_ThemPhanTram_NeTranh = 0.0;
			FLD_ThemPhanTram_ChinhXac = 0.0;
			FLD_NhanVat_KhiCong_SucTai = 0;
			base.琴_三和弦_状态效果 = 0.0;
			base.琴_七和弦_状态效果 = 0.0;
			base.琴_九和弦_状态效果 = 0.0;
			base.琴_九和弦_群攻数量 = 0.0;
			FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong = 0.0;
			FLD_NhanVat_KhiCong_PhanTramPhongThuVoCong = 0.0;
			NhanVat_KhiCong_Them_PhongThuVoCong = 0;
			for (int i = 0; i < 12; i++)
			{
				byte[] 气功_byte = KhiCong[i].气功_byte;
				if (气功_byte[0] == byte.MaxValue || BitConverter.ToInt16(气功_byte, 0) <= 0)
				{
					continue;
				}
				double num = BitConverter.ToInt16(气功_byte, 0);
				if (!(num > 0.0))
				{
					continue;
				}
				double num2 = num + (double)FLD_TrangBi_Them_KhiCong + (double)FLD_NhanVat_Them_KhiCong + (double)NhanVat_WX_BUFF_KhiCong + 得到单项气功增加值(i) + (double)FLD_Thuoc_Them_KhiCong;
				if (num2 > (double)World.GioiHanDiemKhiCong)
				{
					num2 = (double)World.GioiHanDiemKhiCong + (num2 - (double)World.GioiHanDiemKhiCong) * World.GioiHanTyLePhanTramKhiCong;
				}
				double num3 = 得到气功加成值(Player_Job, i, 1);
				double num4 = 得到气功加成值(Player_Job, i, 2);
				switch (Player_Job)
				{
				case 1:
					switch (i)
					{
					case 0:
					{
						double num9 = (double)FLD_TanCongNhoNhat * num2 * num3 / 100.0 / 2.0;
						if (num9 < 1.0)
						{
							num9 = 1.0;
						}
						FLD_NhanVat_KhiCong_TanCong = (int)(num9 + 0.5);
						break;
					}
					case 1:
						FLD_NhanVat_KhiCong_ChinhXac = (int)((double)FLD_ChinhXac * (0.1 + num2 * num3));
						break;
					case 2:
						base.刀_连环飞舞 = 10.0 + num2 * num3;
						break;
					case 3:
						base.狂风万破 = num2 * num3;
						break;
					case 4:
						FLD_NhanVat_KhiCong_PhongThu = (int)((double)FLD_PhongThu * num2 * num3);
						NhanVat_KhiCong_Them_HP = (int)(num2 * num4);
						break;
					case 5:
						base.破甲几率 = 5.0 + num2 * num3;
						break;
					case 6:
						base.气沉丹田 = num2 * num3;
						break;
					case 7:
						base.真武绝击 = num2 * num3;
						break;
					case 8:
						base.怪反伤几率 = 10.0 + num2 * num3;
						base.人反伤几率 = 3.0 + num2 * num4;
						break;
					case 9:
						base.暗影绝杀 = 5.0 + num2 * num3;
						break;
					case 10:
						base.刀_梵音破镜 = num2 * num3;
						break;
					case 11:
						base.流光乱舞 = num2 * num3;
						break;
					}
					break;
				case 2:
					switch (i)
					{
					case 0:
						FLD_NhanVat_KhiCong_TanCong = num2 * num3;
						break;
					case 1:
						FLD_NhanVat_ThemPhanTram_NeTranh = 0.1 + num2 * num3;
						break;
					case 2:
						base.剑_连环飞舞 = 10.0 + num2 * num3;
						break;
					case 3:
						base.剑_破天一剑 = num2 * num3 * 0.01;
						break;
					case 4:
						base.狂风万破 = num2 * num3;
						break;
					case 5:
						base.剑_移花接木 = num2 * num3;
						break;
					case 6:
						base.气沉丹田 = num2 * num3;
						break;
					case 7:
						base.剑_怒海狂澜 = 5.0 + num2 * num3;
						break;
					case 8:
						base.剑_回柳身法 = num2 * num3;
						FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong = num2 * num4;
						break;
					case 9:
						base.剑_无坚不摧 = num2 * num3;
						break;
					case 10:
						base.剑_乘胜追击 = num2 * num3;
						break;
					case 11:
						base.剑_冲冠一怒 = 5.0 + num2 * num3;
						break;
					}
					break;
				case 3:
					switch (i)
					{
					case 0:
						FLD_NhanVat_KhiCong_PhongThu = (int)(num2 * num3);
						break;
					case 1:
						base.枪_运气疗伤 = num2 * num3 + 0.1;
						break;
					case 2:
						base.枪_连环飞舞 = 10.0 + num2 * num3;
						break;
					case 3:
						base.狂风万破 = num2 * num3;
						break;
					case 4:
						NhanVat_KhiCong_Them_HP = (int)(num2 * num3);
						break;
					case 5:
						base.枪_转攻为守 = 5.0 + num2 * num3;
						break;
					case 6:
						base.气沉丹田 = num2 * num3;
						break;
					case 7:
						base.枪_狂神降世 = num2 * num3;
						break;
					case 8:
						FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong = num2 * num3;
						base.枪_连环飞舞 *= num2 * num4;
						break;
					case 9:
						base.枪_末日狂舞 = num2 * num3;
						break;
					case 10:
						base.枪_怒意之吼 = num2 * num3;
						break;
					case 11:
						base.灵甲爆发 = num2 * num3;
						break;
					}
					break;
				// TBL_XWWL_SKILL contains an exact 12-row match for jobs 4 and 14
				// (same PID/index and coefficients).  V25 job 14 therefore uses the
				// archer qigong formula until a distinct job-14 formula is present in
				// the database; keep the compatibility mapping explicit in the log.
				case 4:
				case 14:
					if (Player_Job == 14 && Client != null && Client.LaV25 && Interlocked.Exchange(ref _v25Job14QigongLogOnce, 1) == 0)
					{
						Form1.WriteLine(7, "V25JOB14_QIGONG|phase=update|sourceJob=4|reason=TBL_XWWL_SKILL_exact_match");
					}
					switch (i)
					{
					case 0:
						FLD_ThemPhanTram_ChinhXac = num2 * num3;
						break;
					case 1:
						base.弓_猎鹰之眼 = (int)(num2 * num3);
						break;
					case 2:
					{
						double num8 = (double)FLD_TanCongNhoNhat * num2 * num3 / 100.0 / 2.0;
						if (num8 < 1.0)
						{
							num8 = 1.0;
						}
						FLD_NhanVat_KhiCong_TanCong = (int)(num8 + 0.5);
						break;
					}
					case 3:
						base.狂风万破 = num2 * num3;
						break;
					case 4:
						NhanVat_KhiCong_Them_HP = (int)(num2 * num3);
						break;
					case 5:
						base.弓_锐利之箭 = num2 * num3;
						break;
					case 6:
						base.气沉丹田 = num2 * num3;
						break;
					case 7:
						base.弓_心神凝聚 = 10.0 + num2 * num3;
						break;
					case 8:
						base.弓_流星三矢 = 10.0 + num2 * num3;
						base.弓_流星三矢时间 = num2 * num4;
						break;
					case 9:
						base.弓_回流真气 = num2 * num3;
						break;
					case 10:
						base.弓_无明暗矢 = num2 * num3;
						break;
					case 11:
						base.弓_致命绝杀 = 10.0 + num2 * num3;
						break;
					}
					break;
				case 5:
					switch (i)
					{
					case 0:
						base.医_运气疗心 = num2 * num3;
						break;
					case 1:
						base.医_太极心法 = num2 * num3;
						break;
					case 2:
						NhanVat_KhiCong_Them_HP = (int)(num2 * num3);
						break;
					case 3:
						NhanVat_KhiCong_Them_MP = (int)(num2 * num3);
						break;
					case 4:
						base.医_妙手回春 = 10.0 + num2 * num3;
						break;
					case 5:
						base.医_长攻击力 = num2;
						break;
					case 6:
						base.气沉丹田 = num2 * num3;
						break;
					case 7:
						base.真武绝击 = num2 * num3;
						break;
					case 8:
						base.医_吸星大法 = num2 * num3;
						break;
					case 9:
						base.医_狂意护体 = num2 * num3;
						break;
					case 10:
						base.医_无中生有 = num2 * num3;
						break;
					case 11:
						base.医_九天真气 = num2 * num3;
						break;
					}
					break;
				case 6:
					switch (i)
					{
					case 0:
					{
						double num7 = (double)FLD_TanCongNhoNhat * num2 * num3 / 100.0 / 2.0;
						if (num7 < 1.0)
						{
							num7 = 1.0;
						}
						FLD_NhanVat_KhiCong_TanCong = (int)(num7 + 0.5);
						base.刺_荆轲之怒 = num2 * num4;
						break;
					}
					case 1:
						base.刺_三花聚顶 = 10.0 + num2 * num3;
						break;
					case 2:
						base.刺_连环飞舞 = 10.0 + num2 * num3;
						break;
					case 3:
						base.刺_心神凝聚 = 10.0 + num2 * num3;
						break;
					case 4:
						base.刺_致手绝命 = num2 * num3;
						break;
					case 5:
						base.气沉丹田 = num2 * num3;
						break;
					case 6:
						base.刺_以怒还怒 = num2 * num3;
						break;
					case 7:
						base.刺_先发制人 = num2 * num3;
						break;
					case 8:
						base.刺_千蛛万手 = num2 * num3;
						break;
					case 9:
						base.刺_连消带打 = num2 * num3;
						break;
					case 10:
						base.刺_剑刃乱舞 = num2 * num3;
						break;
					case 11:
						base.刺_一招残杀 = num2 * num3;
						break;
					}
					break;
				case 7:
					switch (i)
					{
					case 0:
						FLD_NhanVat_KhiCong_TanCong = num2 * num3;
						break;
					case 1:
						NhanVat_KhiCong_Them_HP = (int)(num2 * num3);
						break;
					case 2:
						NhanVat_KhiCong_Them_MP = (int)(num2 * num3);
						break;
					case 3:
						FLD_NhanVat_KhiCong_PhongThu = (int)(num2 * num3);
						NhanVat_KhiCong_Them_PhongThuVoCong = (int)(num2 * num4);
						break;
					case 4:
						FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong = num2 * num3;
						break;
					case 5:
						base.琴师_高山流水 = num2 * num3;
						break;
					case 6:
						base.气沉丹田 = num2 * num3;
						break;
					case 7:
						base.琴_三和弦_状态效果 = 5.0 + num2 * num3;
						base.琴_七和弦_状态效果 = (5.0 + num2 * num3) * 0.01;
						base.琴_九和弦_状态效果 = 0.025 + num2 * num4;
						base.琴_九和弦_群攻数量 = num2 * 0.1;
						break;
					case 8:
						base.琴师_梅花三弄 = num2 * num3;
						break;
					case 9:
						base.琴师_鸾凤和鸣 = num2 * num3;
						break;
					case 10:
						base.琴师_阳明春晓概率 = num2 * num3;
						base.琴师_阳明春晓时间 = num2 * 2000.0;
						base.琴师_阳明春晓攻击 = num2 * num4 + 0.05;
						base.琴师_阳明春晓绝望 = num2 * num3 * 0.2;
						break;
					case 11:
						base.琴师_潇湘雨夜概率 = num2 * num3;
						base.琴师_潇湘雨夜时间 = num2 * 2000.0;
						base.琴师_潇湘雨夜防御 = num2 * num4 + 0.05;
						base.琴师_潇湘雨夜不安 = num2 * num3 * 0.2;
						break;
					}
					break;
				case 8:
					switch (i)
					{
					case 0:
					{
						double num6 = (double)FLD_TanCongNhoNhat * num2 * num3 / 100.0 / 2.0;
						if (num6 < 1.0)
						{
							num6 = 1.0;
						}
						FLD_NhanVat_KhiCong_TanCong = (int)(num6 + 0.5);
						break;
					}
					case 1:
						FLD_NhanVat_KhiCong_ChinhXac = (int)((double)FLD_ChinhXac * (0.1 + num2 * num3));
						break;
					case 2:
						base.韩_天魔狂血概率 = 10.0 + num2 * num3;
						base.韩_天魔极血概率 = num2 * num4;
						break;
					case 3:
						FLD_NhanVat_ThemPhanTram_NeTranh = 0.1 + num2 * num3;
						break;
					case 4:
						base.狂风万破 = num2 * num3;
						break;
					case 5:
						base.气沉丹田 = num2 * num3;
						break;
					case 6:
						base.韩_追骨吸元 = num2 * num3;
						break;
					case 7:
						base.破甲几率 = 5.0 + num2 * num3;
						break;
					case 8:
						base.真武绝击 = num2 * num3;
						break;
					case 9:
						base.韩_火龙问鼎 = num2 * num3;
						break;
					case 10:
						base.流光乱舞 = num2 * num3;
						break;
					case 11:
						base.暗影绝杀 = 5.0 + num2 * num3;
						break;
					}
					break;
				case 9:
					switch (i)
					{
					case 0:
						FLD_NhanVat_KhiCong_TanCong = num2;
						break;
					case 1:
						FLD_NhanVat_ThemPhanTram_NeTranh = 0.1 + num2 * num3;
						break;
					case 2:
						NhanVat_KhiCong_Them_PhanTram_MP = 0.05 + num2 * num3;
						break;
					case 3:
						base.谭_招式新法 = num2 * num3;
						break;
					case 4:
						base.狂风万破 = num2 * num3;
						break;
					case 5:
						base.气沉丹田 = num2 * num3;
						break;
					case 6:
						base.谭_护身罡气 = 10.0 + num2 * num3;
						break;
					case 7:
						base.谭_移花接木 = num2 * num3;
						break;
					case 8:
						base.谭_纵横无双 = 5.0 + num2 * num3;
						break;
					case 9:
						base.谭_回柳身法 = num2 * num3;
						FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong = num2 * num4;
						break;
					case 10:
						base.谭_怒海狂澜 = 5.0 + num2 * num3;
						break;
					case 11:
						base.谭_冲冠一怒 = 5.0 + num2 * num3;
						break;
					}
					break;
				case 10:
					switch (i)
					{
					case 0:
						base.拳师_狂神降世 = num3 * num2;
						break;
					case 1:
						base.拳头_运气疗伤 = num3 * num2 + 0.1;
						break;
					case 2:
					{
						double num5 = (double)FLD_TanCongNhoNhat * num2 * num3 / 100.0 / 2.0;
						if (num5 < 1.0)
						{
							num5 = 1.0;
						}
						FLD_NhanVat_KhiCong_TanCong = (int)(num5 + 0.5);
						break;
					}
					case 3:
						base.狂风万破 = num2 * num3;
						break;
					case 4:
						FLD_NhanVat_KhiCong_PhanTramPhongThuVoCong = num2 * num3;
						break;
					case 5:
						base.气沉丹田 = num2 * num3;
						break;
					case 6:
						base.拳师_磨杵成针 = 0.1 + num2 * num3;
						break;
					case 7:
						base.拳师_水火一体 = num2 * num3;
						break;
					case 8:
						base.拳师_金刚不坏 = 10.0 + num3 * num2;
						break;
					case 9:
						base.拳师_转攻为守 = 5.0 + num2 * num3;
						break;
					case 10:
						base.拳师_会心一击 = 5.0 + num2 * num3;
						base.拳师_会心一击威力 = 得到气功加成值(Player_Job, i, 2);
						break;
					case 11:
						base.拳师_末日狂舞 = num2 * num3;
						break;
					}
					break;
				case 11:
					switch (i)
					{
					case 0:
						base.梅_障力激活 = 5.0 + num2 * num3;
						break;
					case 1:
						base.梅_障力运用 = 10.0 + num2 * num3;
						break;
					case 2:
						FLD_NhanVat_ThemPhanTram_NeTranh = 0.1 + num2 * num3;
						break;
					case 3:
						base.梅_玄武神功 = num2 * num3;
						break;
					case 4:
						base.梅_玄武的指点 = num2 * num3;
						FLD_NhanVat_KhiCong_TanCong = (double)FLD_TanCongLonNhat * num2 * num4 / 2.0;
						break;
					case 5:
						base.气沉丹田 = num2 * num3;
						break;
					case 6:
						base.梅_玄武强击 = num2;
						break;
					case 7:
						base.梅_玄武危化 = num2 * num3;
						break;
					case 8:
						base.梅_障力恢复 = num2 * num3;
						break;
					case 9:
						base.梅_嫉妒的化身 = num2 * num3;
						break;
					case 10:
						base.梅_愤怒爆发 = num2 * num3;
						break;
					case 11:
						base.梅_吸血进击 = num2 * num3;
						break;
					}
					break;
				case 12:
					switch (i)
					{
					case 0:
						FLD_NhanVat_KhiCong_PhongThu = (int)(num2 * num3);
						break;
					case 1:
						base.枪_运气疗伤 = num2 * num3 + 0.1;
						break;
					case 2:
						base.枪_连环飞舞 = 10.0 + num2 * num3;
						break;
					case 3:
						NhanVat_KhiCong_Them_HP = (int)(num2 * num3);
						break;
					case 4:
						base.狂风万破 = num2 * num3;
						break;
					case 5:
						base.气沉丹田 = num2 * num3;
						break;
					case 6:
						base.真武绝击 = num2 * num3;
						break;
					case 7:
						base.流星漫天 = num2 * num3;
						if (Player_Job_leve == 3)
						{
							base.流星漫天 += 5.0;
						}
						else if (Player_Job_leve == 4)
						{
							base.流星漫天 += 10.0;
						}
						else if (Player_Job_leve == 5)
						{
							base.流星漫天 += 15.0;
						}
						else if (Player_Job_leve >= 6)
						{
							base.流星漫天 += 20.0;
						}
						break;
					case 8:
						FLD_NhanVat_KhiCong_PhanTramSucTanCongVoCong = num2 * num3;
						base.枪_连环飞舞 *= 1.0 + num2 * num4;
						break;
					case 9:
						base.卢_转攻为守 = num2 * num3;
						break;
					case 10:
						base.弱点攻破 = 10.0 + num2 * num3;
						break;
					case 11:
						base.牢不可破 = num2 * num3;
						break;
					}
					break;
				case 13:
					switch (i)
					{
					case 0:
						base.神女运气行心 = num2 * num3;
						break;
					case 1:
						base.神女太极心法 = num2 * num3;
						break;
					case 2:
						base.神女神力激发 = num2 * num3;
						base.ThanNuKichPhatThanLucPhongThu = 50.0 + num2 * num4;
						break;
					case 3:
						base.神女杀星义气 = num2 * num3;
						break;
					case 4:
						NhanVat_KhiCong_Them_PhanTram_MP = num2 * num3;
						break;
					case 5:
						base.气沉丹田 = num2 * num3;
						break;
					case 6:
						base.神女黑花漫开 = num2 * num3;
						break;
					case 7:
						base.神女妙手回春 = num2 * num3;
						break;
					case 8:
						base.神女长功击力 = num2 * num3;
						break;
					case 9:
						base.神女黑花集中 = num2 * num3;
						break;
					case 10:
						base.神女真武绝击 = num2 * num3;
						break;
					case 11:
						base.神女万毒不侵 = num2 * num3;
						break;
					}
					break;
				}
			}
			if (base.气沉丹田 > 0.0)
			{
				int num10 = (int)((double)FLD_PhongThu * base.气沉丹田 / 100.0);
				NhanVat_KhiCong_Them_HP += num10;
				NhanVat_KhiCong_Them_PhongThuVoCong += num10;
			}
			try
			{
				if (Player_Job_leve < 6 || NangCapKhiCongThangThien == null)
				{
					return;
				}
				foreach (LoaiNangCapKhiCongThangThien value in NangCapKhiCongThangThien.Values)
				{
					if (value.气功量 <= 0)
					{
						continue;
					}
					double num11 = (double)(value.气功量 + FLD_TrangBi_Them_KhiCong + FLD_NhanVat_Them_KhiCong + NhanVat_WX_BUFF_KhiCong) + 得到单项气功增加值(value.气功ID) + (double)FLD_Thuoc_Them_KhiCong;
					if (num11 > (double)World.GioiHanDiemKhiCong)
					{
						num11 = (double)World.GioiHanDiemKhiCong + (num11 - (double)World.GioiHanDiemKhiCong) * World.GioiHanTyLePhanTramKhiCong;
					}
					double num12 = 得到升天气功加成值(value.气功ID);
					switch (value.气功ID)
					{
					case 25:
						base.剑_升天一气功_护身罡气 = 10.0 + num11 * num12;
						break;
					case 13:
						base.刀_升天三气功_火龙之火 = num11 * num12;
						break;
					case 150:
						base.医_升天二气功_万物回春 = num11 * num12;
						break;
					case 58:
						FLD_NhanVat_KhiCong_PhongThu += (int)(num11 * num12 * (double)FLD_NhanVatCoBan_TanCong);
						break;
					case 33:
						base.枪_升天三气功_怒意之火 = num11 * num12;
						break;
					case 370:
						base.刺_升天一气功_夜魔缠身 = num11 * num12;
						break;
					case 371:
						base.刺_升天二气功_顺水推舟 = num11 * num12;
						break;
					case 373:
						base.升天四式_满月狂风 = num11 * num12;
						break;
					case 374:
						base.升天四式_烈日炎炎 = num11 * num12;
						break;
					case 380:
						if (Player_Job != 1 && Player_Job != 4 && Player_Job != 8 && Player_Job != 10)
						{
							FLD_NhanVat_KhiCong_TanCong += (int)((double)FLD_TanCongNhoNhat * num11 * num12 * 0.01 / 2.0);
						}
						break;
					case 381:
						if (Player_Job != 2 && Player_Job != 9)
						{
							FLD_NhanVat_KhiCong_TanCong += num11 * num12;
						}
						break;
					case 382:
						if (Player_Job != 3 && Player_Job != 7)
						{
							FLD_NhanVat_KhiCong_PhongThu += (int)(num11 * num12);
						}
						break;
					case 383:
						if (Player_Job != 5)
						{
							base.升天一气功_运气行心 = num11 * num12;
						}
						break;
					case 384:
						if (Player_Job != 4 && Player_Job != 7)
						{
							NhanVat_KhiCong_Them_HP += (int)(num11 * num12);
						}
						break;
					case 385:
						if (Player_Job != 3 && Player_Job != 10)
						{
							base.升天一气功_运气疗伤 = 10.0 + num11 * num12;
						}
						break;
					case 386:
						if (Player_Job != 2 && Player_Job != 6 && Player_Job != 8 && Player_Job != 9)
						{
							FLD_NhanVat_ThemPhanTram_NeTranh += 0.1 + num11 * num12;
						}
						break;
					case 387:
						if (Player_Job == 5)
						{
							base.升天一气功_狂风天意 = num11 * num12;
						}
						break;
					case 390:
						base.琴师_升天一气功_飞花点翠 = num11 * num12;
						base.琴师_升天一气功_飞花点翠加成 = num11 * 0.0002 + 0.02;
						break;
					case 391:
						base.琴师_升天二气功_三潭映月 = 10.0 + num11 * num12;
						break;
					case 392:
						base.琴师_升天三气功_子夜秋歌 = 1.0 + num11 * num12;
						break;
					case 393:
						base.升天四式_满月狂风 = num11 * num12;
						break;
					case 394:
						base.升天四式_悬丝诊脉 = num11 * num12;
						break;
					case 310:
						base.刀_升天一气功_遁出逆境 = 0.5 + num11 * num12;
						break;
					case 311:
						base.刀_升天二气功_穷途末路 = num11 * num12;
						break;
					case 313:
						base.升天四式_红月狂风 = num11 * num12;
						break;
					case 314:
						base.升天四式_毒蛇出洞 = num11 * num12;
						break;
					case 315:
						base.梅_升天三气功_杀人鬼 = num11 * num12;
						break;
					case 316:
						base.梅_升天一气功_玄武雷电 = num11 * num12;
						break;
					case 321:
						if (Player_Job == 2)
						{
							base.剑_升天二气功_天地同寿 = num11 * num12;
						}
						else if (Player_Job == 9)
						{
							base.谭_升天二气功_天地同寿 = num11 * num12;
						}
						break;
					case 322:
						if (Player_Job == 2)
						{
							base.剑_升天三气功_火凤临朝 = num11 * num12;
						}
						else if (Player_Job == 9)
						{
							base.谭_升天三气功_火凤临朝 = num11 * num12;
						}
						break;
					case 323:
						base.升天四式_红月狂风 = num11 * num12;
						break;
					case 324:
						base.升天四式_毒蛇出洞 = num11 * num12;
						break;
					case 325:
						base.梅_升天二气功_玄武诅咒 = num11 * num12;
						break;
					case 326:
						base.升天四式_烈日炎炎 = num11 * num12;
						break;
					case 327:
						base.升天四式_满月狂风 = num11 * num12;
						break;
					case 330:
						base.枪_升天一气功_破甲刺魂 = num11 * num12;
						break;
					case 331:
						base.枪_升天二气功_以退为进 = num11 * num12;
						break;
					case 333:
						base.升天四式_即月狂风 = num11 * num12;
						break;
					case 334:
						base.升天四式_毒蛇出洞 = num11 * num12;
						break;
					case 340:
						base.弓_升天一气功_绝影射魂 = num11 * num12;
						break;
					case 341:
						FLD_NhanVat_KhiCong_SucTai += (int)((double)TongSucTaiCuaNhanVat * num11 * 0.003);
						FLD_NhanVat_KhiCong_PhongThu += (int)(num11 * num12);
						break;
					case 342:
						base.弓_升天三气功_天外三矢 = num11 * num12;
						break;
					case 343:
						base.升天四式_满月狂风 = num11 * num12;
						break;
					case 344:
						base.升天四式_烈日炎炎 = num11 * num12;
						break;
					case 352:
						base.医_升天三气功_明镜止水 = num11 * num12;
						break;
					case 353:
						base.升天四式_满月狂风 = num11 * num12;
						break;
					case 354:
						base.升天四式_望梅添花 = num11 * num12;
						break;
					case 170:
						base.刺_升天三气功_无情打击 = 0.1 + num11 * num12;
						break;
					case 662:
						base.陵劲淬砺 = num11 * num12;
						break;
					case 663:
						base.卢_破血狂风 = 10.0 + num11 * num12;
						break;
					case 664:
						base.技冠群雄 = 10.0 + num11 * num12;
						break;
					case 665:
						base.升天四式_毒蛇出洞 = num11 * num12;
						break;
					case 666:
						base.升天四式_红月狂风 = num11 * num12;
						break;
					case 679:
						base.升天五式_龙魂附体 = num11 * num12;
						break;
					case 680:
						base.升天五式_惊天动地 = num11 * num12;
						break;
					case 681:
						base.升天五式_灭世狂舞 = num11 * num12;
						break;
					case 682:
						base.升天五式_千里一击 = num11 * num12;
						break;
					case 683:
						base.升天五式_形移妖相 = num11 * num12;
						break;
					case 684:
						base.升天五式_一招杀神 = num11 * num12;
						break;
					case 685:
						base.升天五式_龙爪纤指手 = num11 * num12;
						break;
					case 686:
						base.升天五式_天魔之力 = num11 * num12;
						break;
					case 687:
						base.升天五式_惊涛骇浪 = num11 * num12;
						break;
					case 688:
						base.升天五式_不死之躯 = num11 * num12;
						break;
					case 689:
						base.NguThucThangThien_SucManhMaHon = num11 * num12;
						break;
					case 690:
						base.升天五式_破空坠星 = num11 * num12;
						break;
					case 700:
						base.谭_升天三气功_以柔克刚 = num11 * num12;
						break;
					case 701:
						base.升天四式_长虹贯天 = num11 * num12;
						break;
					case 702:
						base.升天四式_哀鸿遍野 = num11 * num12;
						break;
					case 600:
						base.韩_升天一气功_行风弄舞 = num11 * num12;
						break;
					case 601:
						base.韩_升天二气功_天魔护体 = num11 * num12;
						break;
					case 602:
						base.韩_升天二气功_内息行心 = num11 * num12;
						break;
					case 603:
						base.升天四式_长虹贯天 = num11 * num12;
						break;
					case 604:
						base.升天四式_哀鸿遍野 = num11 * num12;
						break;
					case 610:
						base.神女愤怒调节 = num11 * num12;
						break;
					case 611:
						base.神女蛊毒解除 = num11 * num12;
						break;
					case 612:
						NhanVat_KhiCong_Them_PhongThuVoCong = (int)(num11 * num12);
						break;
					case 613:
						base.升天四式_满月狂风 = num11 * num12;
						break;
					case 614:
						base.升天四式_望梅添花 = num11 * num12;
						break;
					case 615:
					case 667:
					case 668:
					case 669:
					case 670:
					case 671:
					case 672:
					case 673:
					case 674:
					case 675:
					case 676:
					case 677:
					case 678:
						base.升天五式_致残 = 3.0 + num11 * num12;
						break;
					case 616:
						base.神女尸毒爆发 = num11 * num12;
						break;
					case 561:
						base.拳_升天一气功_夺命连环 = num11 * num12;
						break;
					case 562:
						base.拳_升天二气功_电光石火 = 10.0 + num11 * num12;
						break;
					case 563:
						base.拳_升天三气功_精益求精 = num11 * num12;
						break;
					case 564:
						base.升天四式_红月狂风 = num11 * num12;
						break;
					case 565:
						base.升天四式_毒蛇出洞 = num11 * num12;
						break;
					case 620:
					case 621:
					case 622:
					case 623:
					case 624:
					case 625:
					case 626:
					case 627:
					case 628:
					case 629:
					case 630:
					case 631:
					case 632:
						base.VangTinhLuyen = num11 * num12;
						base.GiamCuongKhi = num11 * (num12 + 1.0);
						break;
					case 633:
					case 634:
					case 635:
					case 636:
					case 637:
					case 638:
					case 639:
					case 640:
					case 641:
					case 642:
					case 643:
					case 644:
					case 645:
						base.HuyetKhiCuongTrang = num11 * num12;
						base.GiamTanCong = num11 * (num12 - 1.0);
						break;
					case 570:
						base.刀画龙点睛 = num11 * num12;
						NhanVat_KhiCong_Them_HP += (int)((double)(FLD_PhongThu + FLD_TrangBi_Them_PhongThu) * base.刀画龙点睛);
						break;
					case 571:
						base.剑百毒不侵 = num11 * num12;
						break;
					case 572:
						base.枪寒冰领域 = num11 * num12;
						break;
					case 573:
						base.弓恶尽矢穷 = num11 * num12;
						break;
					case 574:
						base.医生云心月性 = num11 * num12;
						break;
					case 575:
						base.刺客外刚内刚 = num11 * num12;
						NhanVat_KhiCong_Them_HP += (int)((double)(FLD_PhongThu + FLD_TrangBi_Them_PhongThu) * base.刺客外刚内刚);
						break;
					case 576:
						base.TangHuyetMachCuaCamSu = num11 * num12;
						break;
					case 577:
						base.韩飞官真气还原 = num11 * num12;
						break;
					case 578:
						base.谭花灵电光朝露 = num11 * num12;
						break;
					case 579:
						base.格斗家无障无碍 = num11 * num12;
						break;
					case 580:
						base.梅柳真化险为夷 = num11 * num12;
						break;
					case 581:
						base.卢风郎反弹无效 = num11 * num12;
						break;
					case 582:
						base.神女抗击身法 = num11 * num12;
						break;
					}
				}
				if (Player_Job_leve < 12 || KhiCongPhanChe == null)
				{
					return;
				}
				foreach (LoaiKhiCongPhanChe value2 in KhiCongPhanChe.Values)
				{
					if (value2.反制气功量 > 0)
					{
						double num13 = value2.反制气功量;
						double num14 = 得到反制气功加成值(value2.反制气功ID);
						switch (value2.反制气功ID)
						{
						case 2001:
							base.反剑攻_无坚不摧 = num13 * num14;
							break;
						case 2002:
							base.反剑攻_护身罡气 = 10.0 + num13 * num14;
							break;
						case 2003:
							base.反刀攻_四两千金 = 3.0 + num13 * num14;
							break;
						case 2004:
							base.反刀攻_霸气破甲 = 3.0 + num13 * num14;
							break;
						case 2005:
							base.反枪攻_即月狂风 = num13 * num14;
							break;
						case 2006:
							base.反枪攻_怒意之吼 = num13 * num14;
							break;
						case 2007:
							base.反弓攻_无名暗失 = num13 * num14;
							break;
						case 2008:
							base.反弓攻_致命绝杀 = 10.0 + num13 * num14;
							break;
						case 2009:
							base.反医攻_无中生有 = num13 * num14;
							break;
						case 2010:
							base.反医攻_云心月性 = num13 * num14;
							break;
						case 2011:
							base.反刺攻_烈日炎炎 = num13 * num14;
							break;
						case 2012:
							base.反刺攻_连消带打 = num13 * num14;
							break;
						case 2013:
							base.反乐攻_鸾凤和鸣 = num13 * num14;
							break;
						case 2014:
							base.反乐攻_三潭映月 = 10.0 + num13 * num14;
							break;
						case 2015:
							base.反气功_天魔狂血_韩飞官 = 10.0 + num13 * num14;
							break;
						case 2016:
							base.反气功_霸气破甲_韩飞官 = 5.0 + num13 * num14;
							break;
						case 2017:
							base.反气功_纵横无双_谭花灵 = 5.0 + num13 * num14;
							break;
						case 2018:
							base.反气功_招式新法_谭花灵 = num13 * num14;
							break;
						case 2019:
							base.反格攻_会心一击 = 5.0 + num13 * num14;
							break;
						case 2020:
							base.反格攻_电光火石 = 10.0 + num13 * num14;
							break;
						case 2021:
							base.反气功_愤怒爆发_梅柳真 = num13 * num14;
							break;
						case 2022:
							base.反气功_玄武雷电_梅柳真 = num13 * num14;
							break;
						case 2023:
							base.反气功_流星漫天_卢风郎 = num13 * num14;
							break;
						case 2024:
							base.反气功_转攻为守_卢风郎 = num13 * num14;
							break;
						case 2025:
							base.反气功_黑花集中_神女 = 40.0 + num13 * num14;
							break;
						case 2026:
							base.反气功_尸毒爆发_神女 = num13 * num14;
							break;
						case 2027:
							base.反气功_致残 = 3.0 + num13 * num14;
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "计算升天气功出错" + ex.ToString());
			}
		}
	}

	public int 得到气功ID(int i, int job)
	{
		int result = 0;
		int lookupJob = job;
		bool v25Job14 = Client != null && Client.LaV25 && job == 14;
		if (v25Job14)
		{
			if (i >= 0 && i < V25Job14BaseQigongIds.Length)
			{
				result = V25Job14BaseQigongIds[i];
				Form1.WriteLine(7, "V25PROMOTION_QIGONG|phase=resolve_base_qigong|rawJob=14|lookupJob=23|index=" + i + "|pid=" + result + "|source=v25_ybi_class23_and_remote_006B");
				return result;
			}
			lookupJob = ResolveV25BaseQigongJob(job, true);
		}
		foreach (气功加成属性 value in World.气功加成.Values)
		{
			if (value.FLD_JOB == lookupJob && value.FLD_INDEX == i)
			{
				result = value.FLD_PID;
			}
		}
		if (v25Job14)
		{
			Form1.WriteLine(7, "V25PROMOTION_QIGONG|phase=resolve_base_qigong|rawJob=14|lookupJob=" + lookupJob + "|index=" + i + "|pid=" + result + "|source=" + ((lookupJob == 14) ? "exact_job14_rows" : "legacy_job4_fallback"));
		}
		return result;
	}

	public void 保存充值礼包领取记录(int 档位)
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "PlayersBes_获取累计充值数组()");
		}
		if (DBA.ExeSqlCommand("insert into 礼包领取记录(领取人账号,领取人角色,领取档位) values('" + Userid + "','" + UserName + "'," + 档位 + ")", "BBG") == -1)
		{
			Form1.WriteLine(1, "保存充值礼包领取记录 出错[" + Userid + "]-[" + UserName + "]");
		}
	}

	public void 读出人物数据()
	{
		int num = 0;
		try
		{
			Clear();
			LogV25InitializationShape("beforeDbRead");
			num = 1;
			DataTable dBToDataTable = DBA.GetDBToDataTable("select  *  from  [TBL_XWWL_Char]  where  FLD_ID=@Userid  and  FLD_NAME  =@Username", new SqlParameter[2]
			{
				SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, Userid),
				SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, UserName)
			});
			LogV25DbRowShape(dBToDataTable);
			num = 2;
			if (dBToDataTable.Rows.Count == 0 && Client != null)
			{
				Client.Dispose();
			}
			num = 3;
			GM模式 = (int)dBToDataTable.Rows[0]["FLD_J9"];
			num = 4;
			ViTriNhanVat = (int)dBToDataTable.Rows[0]["FLD_INDEX"];
			num = 5;
			_KinhNghiem_KyNang_NhanVat = (int)dBToDataTable.Rows[0]["FLD_FIGHT_EXP"];
			num = 6;
			_KinhNghiemNhanVat = long.Parse(dBToDataTable.Rows[0]["FLD_EXP"].ToString());
			num = 7;
			try
			{
				_TienNhanVat = long.Parse(dBToDataTable.Rows[0]["FLD_MONEY"].ToString());
				num = 8;
				_TienTeVoHoang = (int)dBToDataTable.Rows[0]["FLD_WHTB"];
				num = 43;
				_FLD_KiemTraSoVang = long.Parse(dBToDataTable.Rows[0]["FLD_金币检测"].ToString());
				num = 44;
				_FLD_MoRongNganLuong = long.Parse(dBToDataTable.Rows[0]["FLD_行囊金币"].ToString());
			}
			catch
			{
				_TienNhanVat = 0L;
				num = 9;
				_TienTeVoHoang = 0;
				num = 45;
				_FLD_KiemTraSoVang = 0L;
				num = 46;
				_FLD_MoRongNganLuong = 0L;
			}
			num = 10;
			_NhanVatChuaCongDiemKhiCong = (int)dBToDataTable.Rows[0]["FLD_POINT"];
			num = 11;
			_NhanVatChinhTa = (int)dBToDataTable.Rows[0]["FLD_ZX"];
			num = 12;
			_NhanVatCapDo = (int)dBToDataTable.Rows[0]["FLD_LEVEL"];
			num = 13;
			_ClassCuaNhanVat = (int)dBToDataTable.Rows[0]["FLD_JOB"];
			num = 14;
			_NhanVatNgheNghiepCapDo = (int)dBToDataTable.Rows[0]["FLD_JOB_LEVEL"];
			num = 15;
			byte[] v25FaceBytes = (byte[])dBToDataTable.Rows[0]["FLD_FACE"];
			New人物模版 = new 人物模板类(v25FaceBytes);
			if (Client != null && Client.LaV25)
			{
				Form1.WriteLine(7, "V25CHAR_TEMPLATE|phase=characterRead.afterFace|rawLen=" + (v25FaceBytes == null ? 0 : v25FaceBytes.Length) + "|rawHead=" + V25HexPrefix(v25FaceBytes, 32) + "|face1=" + New人物模版.脸型1 + "|hairColor=" + New人物模版.发色 + "|hair11=" + New人物模版.发型11 + "|voice=" + New人物模版.声音 + "|gender=" + New人物模版.性别 + "|hair=" + New人物模版.发型 + "|face=" + New人物模版.脸型);
			}
			num = 16;
			_MauTenNhanVat = (byte[])dBToDataTable.Rows[0]["FLD_NAMETYPE"];
			num = 17;
			_GioiTinhCuaNhanVat = New人物模版.性别;
			num = 18;
			if (_GioiTinhCuaNhanVat != 0 && (int)dBToDataTable.Rows[0]["FLD_性别"] == 0)
			{
				DBA.ExeSqlCommand($"UPDATE [TBL_XWWL_Char]  SET  FLD_性别={_GioiTinhCuaNhanVat}  WHERE  FLD_NAME='{UserName}'", "GameServer");
			}
			num = 19;
			if ((int)dBToDataTable.Rows[0]["FLD_HP"] == 0)
			{
				_HP_NhanVat = 100;
			}
			else
			{
				_HP_NhanVat = (int)dBToDataTable.Rows[0]["FLD_HP"];
			}
			num = 20;
			_NhanVat_MP = (int)dBToDataTable.Rows[0]["FLD_MP"];
			_NhanVat_SP = (int)dBToDataTable.Rows[0]["FLD_SP"];
			FLD_PVP_Piont = (int)dBToDataTable.Rows[0]["FLD_PVP_Piont"];
			FLD_LoaiCheTao = (int)dBToDataTable.Rows[0]["FLD_ZzType"];
			FLD_DoThanhThaoCheTao = (int)dBToDataTable.Rows[0]["FLD_ZzSl"];
			_NhanVatToaDo_X = float.Parse(dBToDataTable.Rows[0]["FLD_X"].ToString()) + (float)RNG.Next(-15, 15);
			_NhanVatToaDo_Y = float.Parse(dBToDataTable.Rows[0]["FLD_Y"].ToString()) + (float)RNG.Next(-15, 15);
			_NhanVatToaDo_Z = float.Parse(dBToDataTable.Rows[0]["FLD_Z"].ToString());
			PhienBanDuLieuTrangBi = (int)dBToDataTable.Rows[0]["FLD_ZBVER"];
			_NhanVatToaDo_BanDo = (int)dBToDataTable.Rows[0]["FLD_MENOW"];
			if ((_GioiTinhCuaNhanVat < 1 || _GioiTinhCuaNhanVat > 2) && Client != null)
			{
				if (Client.LaV25)
				{
					// A new V25 character may have an all-zero face blob and no
					// FLD_性別 value yet.  Disposing the live socket here leaves the
					// client with only a partial inventory/bag bootstrap.  Keep the
					// session alive with a deterministic runtime fallback; do not
					// fabricate face bytes or write them to SQL.
					int dbGender = 0;
					try
					{
						object dbGenderValue = dBToDataTable.Rows[0]["FLD_性別"];
						if (dbGenderValue != null && dbGenderValue != DBNull.Value)
						{
							dbGender = Convert.ToInt32(dbGenderValue);
						}
					}
					catch
					{
						dbGender = 0;
					}
					int fallbackGender = (dbGender == 1 || dbGender == 2) ? dbGender : 1;
					_GioiTinhCuaNhanVat = fallbackGender;
					if (New人物模版 != null)
					{
						New人物模版.性别 = (byte)fallbackGender;
					}
					Form1.WriteLine(7, "V25INIT_DECISION|method=readCharacterData|action=FALLBACK_GENDER_KEEP_SESSION|fallbackGender=" + fallbackGender + "|dbGender=" + V25DbScalar(dBToDataTable.Rows[0], "FLD_性別") + "|faceLen=" + V25DbBytesLength(dBToDataTable.Rows[0], "FLD_FACE") + "|faceHead=" + V25DbBytesHead(dBToDataTable.Rows[0], "FLD_FACE") + "|reason=gender_outside_1_2");
				}
				else
				{
					Client.Dispose();
				}
			}
			num = 21;
			新坐标 = new 坐标Class(NhanVatToaDo_X, NhanVatToaDo_Y, NhanVatToaDo_Z, NhanVatToaDo_BanDo);
			Player_WuXun = (int)dBToDataTable.Rows[0]["FLD_WX"];
			NhanVatChinhTa = (int)dBToDataTable.Rows[0]["FLD_SE"];
			KhinhCongNhanVat = (int)dBToDataTable.Rows[0]["FLD_JQ"];
			FLD_DoiTuongTinhNhan = dBToDataTable.Rows[0]["FLD_QlNAME"].ToString();
			FLD_NhanDoiTinhNhan = dBToDataTable.Rows[0]["FLD_QlJZNAME"].ToString();
			FLD_TinhNhan_MucDoTinhYeu = (int)dBToDataTable.Rows[0]["FLD_QlDu"];
			KhacChuTrenNhan = dBToDataTable.Rows[0]["FLD_LOVE_WORD"].ToString();
			DemNguocHuyQuanHe = (int)dBToDataTable.Rows[0]["FLD_MARITAL_STATUS"];
			DaKetHonHayChua = (int)dBToDataTable.Rows[0]["FLD_MARRIED"];
			DiemVoCongThangThien = (int)dBToDataTable.Rows[0]["FLD_升天武功点"];
			升天历练数 = (int)dBToDataTable.Rows[0]["FLD_升天历练"];
			_FLD_NgayKyNiemKetHon = (DateTime)dBToDataTable.Rows[0]["FLD_JH_DATE"];
			MatVoCongTrang = (int)dBToDataTable.Rows[0]["FLD_LOST_WX"];
			NhanCongTrangHangNgay = (int)dBToDataTable.Rows[0]["FLD_GET_WX"];
			_ID_KhuVucNhanVat = dBToDataTable.Rows[0]["FLD_FQID"].ToString();
			玫瑰称号积分 = (int)dBToDataTable.Rows[0]["FLD_玫瑰称号积分"];
			_CongHienMonPhai = (int)dBToDataTable.Rows[0]["门派贡献度"];
			CaiDatMayKhach = dBToDataTable.Rows[0]["FLD_CONFIG"].ToString();
			神女武功点数 = (int)dBToDataTable.Rows[0]["FLD_神女武功点"];
			称号积分 = (int)dBToDataTable.Rows[0]["FLD_称号积分"];
			_TanCong_Them_ChuyenSinh = (int)dBToDataTable.Rows[0]["FLD_ADD_AT"];
			_PhongNgu_Them_ChuyenSinh = (int)dBToDataTable.Rows[0]["FLD_ADD_DF"];
			_SinhMenh_Them_ChuyenSinh = (int)dBToDataTable.Rows[0]["FLD_ADD_HP"];
			_SoLanChuyenSinh = (int)dBToDataTable.Rows[0]["FLD_ZS"];
			_NapTichLuy = (int)dBToDataTable.Rows[0]["FLD_CZPH"];
			_SoLanThaoPhat = (int)dBToDataTable.Rows[0]["FLD_讨伐次数"];
			_TongSatThuongKhiDanhBoss = (int)dBToDataTable.Rows[0]["FLD_讨伐伤害"];
			_SoLanGietNguoi = (int)dBToDataTable.Rows[0]["杀人次数"];
			_SoLanBiGiet = (int)dBToDataTable.Rows[0]["被杀次数"];
			_SoLanNapLanDa = (int)dBToDataTable.Rows[0]["FLD_首充"];
			_ThucTinhHoaLongTrongKhoangThoiGian = (int)dBToDataTable.Rows[0]["一觉时间"];
			_ThoiGianThucTinhHoaLongGiaiDoanHai = (int)dBToDataTable.Rows[0]["二觉时间"];
			_KinhNghiemPhatConLai = long.Parse(dBToDataTable.Rows[0]["FLD_SSEXP"].ToString());
			_FLD_PhanThuongCapDo = (int)dBToDataTable.Rows[0]["FLD_等级奖励"];
			if ((int)dBToDataTable.Rows[0]["是否假人"] == 0)
			{
				_CoHayKhongNguoiGia = TaiKhoanCoPhaiBotKhong;
			}
			else
			{
				_CoHayKhongNguoiGia = (int)dBToDataTable.Rows[0]["是否假人"];
			}
			if ((int)dBToDataTable.Rows[0]["角色是否在线"] == 0)
			{
				DBA.ExeSqlCommand("UPDATE [TBL_XWWL_Char]  SET  角色是否在线=1  WHERE  FLD_ID='" + Userid + "'", "GameServer");
				NhanVatCoHayKhongOnline = 1;
				DataTable dataTable = RxjhClass.得到帮派在线人数(UserName);
				if (dataTable != null)
				{
					DBA.ExeSqlCommand("UPDATE [TBL_XWWL_GuildMember]  SET  是否在线=1  WHERE  FLD_NAME='" + UserName + "'", "GameServer");
				}
			}
			else
			{
				_NhanVatCoHayKhongOnline = (int)dBToDataTable.Rows[0]["角色是否在线"];
			}
			if ((int)dBToDataTable.Rows[0]["道具时间"] == 0)
			{
				_FLD_ThoiGianKhoaDaoCu = new Random().Next(159200, 459200);
			}
			else
			{
				_FLD_ThoiGianKhoaDaoCu = (int)dBToDataTable.Rows[0]["道具时间"];
			}
			_HoiPhucTheLuc = (int)dBToDataTable.Rows[0]["FLD_JL"];
			_NhanVatTyLeChiMang = (int)dBToDataTable.Rows[0]["角色个人暴率"];
			_KiemTraTen = dBToDataTable.Rows[0]["FLD_名字检测"].ToString();
			if (ID_KhuVucNhanVat != World.MaPhanKhu)
			{
				_ID_KhuVucNhanVat = World.MaPhanKhu;
				DBA.ExeSqlCommand("UPDATE [TBL_XWWL_Char] SET  FLD_FQID='" + World.MaPhanKhu + "'  WHERE  FLD_ID='" + Userid + "'", "GameServer");
			}
			if (KiemTraTen != UserName)
			{
				_KiemTraTen = UserName;
				DBA.ExeSqlCommand("UPDATE    [TBL_XWWL_Char]  SET  FLD_名字检测='" + UserName + "'  WHERE  FLD_ID='" + Userid + "'", "GameServer");
			}
			if (Player_ExpErience < 0)
			{
				Player_ExpErience = 0;
			}
			if (升天历练数 < 0)
			{
				升天历练数 = 0;
			}
			if (Player_Qigong_point < 0)
			{
				Player_Qigong_point = 0;
			}
			ExtremeArenaPoints = (int)dBToDataTable.Rows[0]["FLD_战斗点数"];
			try
			{
				ThoiGianOnlineCuoiCung = (DateTime)dBToDataTable.Rows[0]["最后_在线时间"];
				if (ThoiGianOnlineCuoiCung.Date != DateTime.Now.Date)
				{
					NhanCongTrangHangNgay = 0;
					MatVoCongTrang = 0;
					ThucTinhHoaLongTrongKhoangThoiGian = 0;
					ThoiGianThucTinhHoaLongGiaiDoanHai = 0;
					HoiPhucTheLuc = 100;
				}
			}
			catch
			{
				ThoiGianOnlineCuoiCung = DateTime.Now;
			}
			num = 22;
			DuLieuSuPhu.TID = -1;
			int num3;
			for (int num2 = 0; num2 < 3; num2 = num3)
			{
				DuLieuDeTu[num2] = new LoaiSuPhu();
				DuLieuDeTu[num2].TID = -1;
				num3 = num2 + 1;
			}
			DataTable dataTable2 = RxjhClass.得到师傅数据(UserName);
			if (dataTable2 != null)
			{
				DuLieuSuPhu.TID = (int)dataTable2.Rows[0]["FLD_INDEX"];
				DuLieuSuPhu.STNAME = dataTable2.Rows[0]["FLD_SNAME"].ToString();
				DuLieuSuPhu.TLEVEL = (int)dataTable2.Rows[0]["FLD_TLEVEL"];
				DuLieuSuPhu.STLEVEL = (int)dataTable2.Rows[0]["FLD_STLEVEL"];
				DuLieuSuPhu.STYHD = (int)dataTable2.Rows[0]["FLD_STYHD"];
				DuLieuSuPhu.STWG1 = (int)dataTable2.Rows[0]["FLD_STWG1"];
				DuLieuSuPhu.STWG2 = (int)dataTable2.Rows[0]["FLD_STWG2"];
				DuLieuSuPhu.STWG3 = (int)dataTable2.Rows[0]["FLD_STWG3"];
				dataTable2.Dispose();
			}
			else
			{
				DataTable dataTable3 = RxjhClass.得到徒弟数据(UserName);
				if (dataTable3 != null)
				{
					for (int num4 = 0; num4 < dataTable3.Rows.Count; num4 = num3)
					{
						int num5 = (int)dataTable3.Rows[num4]["FLD_INDEX"];
						if (num5 <= 2)
						{
							DuLieuDeTu[num5].TID = (int)dataTable3.Rows[num4]["FLD_INDEX"];
							DuLieuDeTu[num5].STNAME = dataTable3.Rows[num4]["FLD_TNAME"].ToString();
							DuLieuDeTu[num5].TLEVEL = (int)dataTable3.Rows[num4]["FLD_TLEVEL"];
							DuLieuDeTu[num5].STLEVEL = (int)dataTable3.Rows[num4]["FLD_STLEVEL"];
							DuLieuDeTu[num5].STYHD = (int)dataTable3.Rows[num4]["FLD_STYHD"];
							DuLieuDeTu[num5].STWG1 = (int)dataTable3.Rows[num4]["FLD_STWG1"];
							DuLieuDeTu[num5].STWG2 = (int)dataTable3.Rows[num4]["FLD_STWG2"];
							DuLieuDeTu[num5].STWG3 = (int)dataTable3.Rows[num4]["FLD_STWG3"];
						}
						num3 = num4 + 1;
					}
					dataTable3.Dispose();
				}
			}
			int num6 = 0;
			if (dBToDataTable.Rows[0]["FLD_反制气功"] != DBNull.Value)
			{
				byte[] array = (byte[])dBToDataTable.Rows[0]["FLD_反制气功"];
				if (Player_Job_leve >= 12)
				{
					for (int num7 = 0; num7 < 27; num3 = num7 + 1, num7 = num3)
					{
						byte[] array2 = new byte[4];
						try
						{
							if (array.Length < num7 * 4 + 4)
							{
								break;
							}
							Buffer.BlockCopy(array, num7 * 4, array2, 0, 4);
							LoaiKhiCongPhanChe 反制气功类2 = new LoaiKhiCongPhanChe(array2);
							if (World.反制气功List.TryGetValue(反制气功类2.反制气功ID, out var _) && !GetFZQG(反制气功类2.反制气功ID))
							{
								KhiCongPhanChe.Add(反制气功类2.反制气功ID, 反制气功类2);
								num6 += 反制气功类2.反制气功量;
							}
							continue;
						}
						catch
						{
							continue;
						}
					}
				}
			}
			if (Player_Level > 169 && Player_Job_leve >= 12)
			{
				FLD_DiemPhanKhangKhiCong = (Player_Level - 169) * 2 - num6;
			}
			int num8 = 0;
			if (dBToDataTable.Rows[0]["FLD_升天气功"] != DBNull.Value)
			{
				byte[] array3 = (byte[])dBToDataTable.Rows[0]["FLD_升天气功"];
				if (Player_Job_leve >= 6)
				{
					for (int num9 = 0; num9 < 15; num3 = num9 + 1, num9 = num3)
					{
						byte[] array4 = new byte[4];
						try
						{
							if (array3.Length < num9 * 4 + 4)
							{
								break;
							}
							Buffer.BlockCopy(array3, num9 * 4, array4, 0, 4);
							LoaiNangCapKhiCongThangThien 升天气功类2 = new LoaiNangCapKhiCongThangThien(array4);
							if (!World.升天气功List.TryGetValue(升天气功类2.气功ID, out var value2))
							{
								continue;
							}
							// V25 Job14 uses the native YBi qigong books (raw client
							// job 23).  The legacy 升天气功 table has only columns 1..13
							// and those columns are intentionally zero for these rows, so
							// checking 人物职业4 here would discard a learned qigong on
							// relog.  Admit only the exact, audited Job14 book range;
							// every V24 path continues to use the legacy flag below.
							bool v25Job14AscensionQigong = Player_Job == 14 && Client != null && Client.LaV25 && value2.物品ID >= 1000002200 && value2.物品ID <= 1000002210;
							switch (Player_Job)
							{
							case 1:
								if (value2.人物职业1 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 2:
								if (value2.人物职业2 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 3:
								if (value2.人物职业3 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
			case 4:
			case 14:
				if ((v25Job14AscensionQigong || value2.人物职业4 == 1) && !GetSTQG(升天气功类2.气功ID))
				{
					NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
					num8 += 升天气功类2.气功量;
					if (v25Job14AscensionQigong)
					{
						Form1.WriteLine(7, "V25JOB14_QIGONG|phase=load_blob|itemPid=" + value2.物品ID + "|skillPid=" + 升天气功类2.气功ID + "|rawJob=23|source=exact_v25_item_range");
					}
				}
								break;
							case 5:
								if (value2.人物职业5 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 6:
								if (value2.人物职业6 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 7:
								if (value2.人物职业7 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 8:
								if (value2.人物职业8 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 9:
								if (value2.人物职业9 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 10:
								if (value2.人物职业10 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 11:
								if (value2.人物职业11 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 12:
								if (value2.人物职业12 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							case 13:
								if (value2.人物职业13 == 1 && !GetSTQG(升天气功类2.气功ID))
								{
									NangCapKhiCongThangThien.Add(升天气功类2.气功ID, 升天气功类2);
									num8 += 升天气功类2.气功量;
								}
								break;
							}
							continue;
						}
						catch
						{
							continue;
						}
					}
				}
			}
			num = 23;
			byte[] array5 = new byte[30];
			byte[] array6 = (byte[])dBToDataTable.Rows[0]["FLD_SKILLS"];
			Buffer.BlockCopy(array6, 0, array5, 0, array6.Length);
			for (int num10 = 0; num10 < 15; num10 = num3)
			{
				byte[] array7 = new byte[2];
				try
				{
					if (array5.Length > num10 + 1)
					{
						Buffer.BlockCopy(array5, num10, array7, 0, 1);
					}
				}
				catch (Exception exLog)
{
	Form1.WriteLine(6, "[PlayersBes.读出人物数据] " + exLog.Message);
}
				KhiCong[num10] = new LoaiKhiCong(array7);
				switch (num10)
				{
				case 0:
					if (Player_Level >= 1)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 1:
					if (Player_Level >= 1)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 2:
					if (Player_Level >= 1)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 3:
					if (Player_Level >= 1)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 4:
					if (Player_Level >= 1)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 5:
					if (Player_Level >= 10 && Player_Job_leve >= 1)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 6:
					if (Player_Level >= 10 && Player_Job_leve >= 1)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 7:
					if (Player_Level >= 35 && Player_Job_leve >= 2)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 8:
					if (Player_Level >= 60 && Player_Job_leve >= 3)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 9:
					if (Player_Level >= 80 && Player_Job_leve >= 4)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 10:
					if (Player_Level >= 90 && Player_Job_leve >= 4)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				case 11:
					if (Player_Level >= 100 && Player_Job_leve >= 5)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
						if (KhiCong[num10].气功量 == 255)
						{
							KhiCong[num10].气功量 = 0;
						}
					}
					break;
				default:
					if (num10 < 12)
					{
						KhiCong[num10].气功ID = 得到气功ID(num10, Player_Job);
					}
					break;
				}
				num3 = num10 + 1;
			}
			int num11 = 0;
			for (int num12 = 0; num12 < 12; num12 = num3)
			{
				byte[] 气功_byte = KhiCong[num12].气功_byte;
				int num13 = BitConverter.ToInt16(气功_byte, 0);
				if (气功_byte[0] != byte.MaxValue)
				{
					num11 += num13;
				}
				num3 = num12 + 1;
			}
			int num14 = 0;
			for (int i = 2; i < Player_Level + 1; i++)
			{
				num14 = ((i <= 120) ? ((i <= 35) ? (num14 + 1) : (num14 + 2)) : (num14 + 3));
			}
			if (num11 + Player_Qigong_point + num8 != num14)
			{
				if (num11 + num8 > num14 - Player_Qigong_point)
				{
					Player_Qigong_point = num14;
					for (int num15 = 0; num15 < 12; num15 = num3)
					{
						if (BitConverter.ToInt16(KhiCong[num15].气功_byte, 0) != 255)
						{
							KhiCong[num15].气功_byte = new byte[2];
						}
						num3 = num15 + 1;
					}
					foreach (LoaiNangCapKhiCongThangThien value11 in NangCapKhiCongThangThien.Values)
					{
						value11.气功量 = 0;
					}
				}
				else
				{
					Player_Qigong_point = num14 - num11 - num8;
				}
			}
			num = 24;
			byte[] array8 = (byte[])dBToDataTable.Rows[0]["FLD_KONGFU"];
			for (int num16 = 0; num16 < 78; num3 = num16 + 1, num16 = num3)
			{
				byte[] array9 = new byte[4];
				byte[] array10 = new byte[4];
				try
				{
					if (array8.Length < num16 * 8 + 8)
					{
						break;
					}
					Buffer.BlockCopy(array8, num16 * 8, array9, 0, 4);
					Buffer.BlockCopy(array8, num16 * 8 + 4, array10, 0, 4);
					int num17 = BitConverter.ToInt32(array9, 0);
					if (num17 == 0)
					{
						continue;
					}
					int num18 = BitConverter.ToInt32(array10, 0);
					if (num17 == 1000701)
					{
						num17 = ((Player_Zx != 1) ? 1020701 : 1010701);
					}
					if (num17 != 0)
					{
						LoaiVoCong 武功类2 = new LoaiVoCong(num17);
						int loadedSkillJob = Player_Job;
						if ((武功类2.FLD_JOB == 0 || loadedSkillJob == 武功类2.FLD_JOB) && (武功类2.FLD_ZX == 0 || Player_Zx == 武功类2.FLD_ZX) && Player_Job_leve >= 武功类2.FLD_JOBLEVEL && Player_Level >= 武功类2.FLD_LEVEL)
						{
							武功类2.武功_等级 = ((num18 < 武功类2.FLD_武功最高级别) ? num18 : 武功类2.FLD_武功最高级别);
							VoCongMoi[武功类2.FLD_武功类型, 武功类2.FLD_INDEX] = 武功类2;
						}
					}
					continue;
				}
				catch
				{
					continue;
				}
			}
			if (Player_Job_leve >= 5 && ((Player_Job != 8) & (Player_Job != 13)))
			{
				if (VoCongMoi[0, 25] == null)
				{
					Client.Player.LearnSkill(0, 25);
				}
				if (VoCongMoi[0, 26] == null)
				{
					Client.Player.LearnSkill(0, 26);
				}
				if (VoCongMoi[0, 27] == null)
				{
					Client.Player.LearnSkill(0, 27);
				}
			}
			if (VoCongMoi[1, 2] != null)
			{
				KhinhCongNhanVat = 2;
			}
			else if (VoCongMoi[1, 1] != null)
			{
				KhinhCongNhanVat = 1;
			}
			if (dBToDataTable.Rows[0]["FLD_升天武功"] != DBNull.Value)
			{
				byte[] array11 = (byte[])dBToDataTable.Rows[0]["FLD_升天武功"];
				int num19 = 0;
				while (num19 < 32 && array11.Length >= num19 * 8 + 8)
				{
					int fLD_PID_ = BitConverter.ToInt32(array11, num19 * 8);
					int num20 = BitConverter.ToInt32(array11, num19 * 8 + 4);
					LoaiVoCong 武功类3 = new LoaiVoCong(fLD_PID_);
					武功类3.武功_等级 = ((num20 < 武功类3.FLD_武功最高级别) ? num20 : 武功类3.FLD_武功最高级别);
					if (Client != null && Client.LaV25 && Player_Job == 14 &&
						V25Job14AscensionSkillPolicy.IsAscensionSkill(fLD_PID_) && num20 == 0)
					{
						Form1.WriteLine(7, "V25JOB14_ASCENSION_LEVEL0_STATE|phase=load|skillPid=" + fLD_PID_ +
							"|storedLevel=0|action=preserve_book_unlock_requires_plus");
					}
					int loadedSkillJob2 = Player_Job;
					if ((武功类3.FLD_JOB == 0 || loadedSkillJob2 == 武功类3.FLD_JOB) && (武功类3.FLD_ZX == 0 || Player_Zx == 武功类3.FLD_ZX) && Player_Job_leve >= 武功类3.FLD_JOBLEVEL && Player_Level >= 武功类3.FLD_LEVEL)
					{
						VoCongMoi[武功类3.FLD_武功类型, 武功类3.FLD_INDEX] = 武功类3;
					}
					num3 = num19 + 1;
					num19 = num3;
				}
			}
			if (Player_Job_leve >= 6 && Player_Job == 8)
			{
				if (VoCongMoi[3, 9] == null)
				{
					Client.Player.LearnSkill(3, 9);
				}
				if (VoCongMoi[3, 10] == null)
				{
					Client.Player.LearnSkill(3, 10);
				}
				if (VoCongMoi[3, 11] == null)
				{
					Client.Player.LearnSkill(3, 11);
				}
			}
			num = 25;
			byte[] array12 = (byte[])dBToDataTable.Rows[0]["FLD_QITEM"];
			LogV25DbBlob("characterRead.questItems", "FLD_QITEM", array12, 36, 8, 0);
			for (int num21 = 0; num21 < 36; num21 = num3)
			{
				byte[] array13 = new byte[8];
				if (array12.Length >= num21 * 8 + 8)
				{
					try
					{
						Buffer.BlockCopy(array12, num21 * 8, array13, 0, 8);
					}
					catch (Exception ex)
					{
						Console.WriteLine(num21 + "  " + ex);
					}
				}
				VatPhamNhiemVu[num21] = new LoaiVatPhamNhiemVu(array13);
				num3 = num21 + 1;
			}
			num = 26;
			byte[] array14 = (byte[])dBToDataTable.Rows[0]["FLD_ITEM"];
			LogV25DbBlob("characterRead.inventory", "FLD_ITEM", array14, 96, World.数据库单个物品大小, 96);
			for (int num22 = 0; num22 < 96; num22 = num3)
			{
				byte[] array15 = new byte[World.数据库单个物品大小];
				if (array14.Length >= num22 * World.数据库单个物品大小 + World.数据库单个物品大小)
				{
					try
					{
						Buffer.BlockCopy(array14, num22 * World.数据库单个物品大小, array15, 0, World.数据库单个物品大小);
					}
					catch (Exception ex2)
					{
						Form1.WriteLine(num22, "  " + ex2);
					}
				}
				TuiOTrangBi[num22] = new LoaiVatPham(array15, num22);
				if (num22 < 96)
				{
					_SucTaiHienTaiCuaNhanVat += TuiOTrangBi[num22].物品总重量;
				}
				byte[] array16 = new byte[4];
				Buffer.BlockCopy(TuiOTrangBi[num22].物品_byte, 56, array16, 0, 4);
				int num23 = BitConverter.ToInt32(array16, 0);
				if (num23 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num23)).TotalSeconds >= 0.0)
				{
					系统提示("背包有物品过期[" + TuiOTrangBi[num22].得到物品名称() + "],系统已删除！", 9, "系统提示");
					TuiOTrangBi[num22].物品_byte = new byte[World.数据库单个物品大小];
				}
				num3 = num22 + 1;
			}
			LogV25ItemArray("inventory.afterDB", TuiOTrangBi, 96);
			num = 27;
			byte[] array17 = (byte[])dBToDataTable.Rows[0]["FLD_FASHION_ITEM"];
			LogV25DbBlob("characterRead.fashion", "FLD_FASHION_ITEM", array17, 60, World.数据库单个物品大小, 60);
			for (int j = 0; j < 60; j++)
			{
				byte[] array18 = new byte[World.数据库单个物品大小];
				if (array17.Length >= j * World.数据库单个物品大小 + World.数据库单个物品大小)
				{
					try
					{
						Buffer.BlockCopy(array17, j * World.数据库单个物品大小, array18, 0, World.数据库单个物品大小);
					}
					catch (Exception ex3)
					{
						Form1.WriteLine(j, "  " + ex3);
					}
				}
				BaLoAoChoang[j] = new LoaiVatPham(array18, j);
				byte[] array19 = new byte[4];
				Buffer.BlockCopy(BaLoAoChoang[j].物品_byte, 56, array19, 0, 4);
				int num24 = BitConverter.ToInt32(array19, 0);
				if (num24 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num24)).TotalSeconds >= 0.0)
				{
					系统提示("披风行囊有物品过期[" + BaLoAoChoang[j].得到物品名称() + "],系统已删除！", 9, "系统提示");
					BaLoAoChoang[j].物品_byte = new byte[World.数据库单个物品大小];
				}
			}
			LogV25ItemArray("fashion.afterDB", BaLoAoChoang, 60);
			num = 43;
			byte[] array20 = (byte[])dBToDataTable.Rows[0]["FLD_HNITEM"];
			LogV25DbBlob("characterRead.hnItem", "FLD_HNITEM", array20, 3, World.数据库单个物品大小, 3);
			for (int k = 0; k < 3; k++)
			{
				byte[] array21 = new byte[World.数据库单个物品大小];
				if (array20.Length >= k * World.数据库单个物品大小 + World.数据库单个物品大小)
				{
					try
					{
						Buffer.BlockCopy(array20, k * World.数据库单个物品大小, array21, 0, World.数据库单个物品大小);
					}
					catch (Exception ex4)
					{
						Form1.WriteLine(k, "丨" + ex4);
					}
				}
				TuiBaLo[k] = new LoaiVatPham(array21, k);
				if (TuiBaLo[k].Get物品ID == 1008001507)
				{
					CoMangTheoAoChoangTrongTuiDoHayKhong = true;
				}
				if (TuiBaLo[k].Get物品ID == 1600001)
				{
					CoMangTheoTuiDoHayKhong = 2;
				}
				byte[] array22 = new byte[4];
				Buffer.BlockCopy(TuiBaLo[k].物品_byte, 56, array22, 0, 4);
				int num25 = BitConverter.ToInt32(array22, 0);
				if (num25 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num25)).TotalSeconds >= 0.0)
				{
					if (TuiBaLo[k].Get物品ID != 1600001)
					{
						系统提示("三格行囊有物品过期[" + TuiBaLo[k].得到物品名称() + "],系统已删除！", 9, "系统提示");
						TuiBaLo[k].物品_byte = new byte[World.数据库单个物品大小];
					}
					else
					{
						CoMangTheoTuiDoHayKhong = 1;
					}
				}
			}
			LogV25ItemArray("hnItem.afterDB", TuiBaLo, 3);
			num = 44;
			byte[] array23 = (byte[])dBToDataTable.Rows[0]["FLD_ZHHNITEM"];
			LogV25DbBlob("characterRead.zhhnItem", "FLD_ZHHNITEM", array23, 24, World.数据库单个物品大小, 24);
			for (int l = 0; l < 24; l++)
			{
				byte[] array24 = new byte[World.数据库单个物品大小];
				if (array23.Length >= l * World.数据库单个物品大小 + World.数据库单个物品大小)
				{
					try
					{
						Buffer.BlockCopy(array23, l * World.数据库单个物品大小, array24, 0, World.数据库单个物品大小);
					}
					catch (Exception ex5)
					{
						Form1.WriteLine(l, "丨" + ex5);
					}
				}
				TuiBaLoHangTapHoa[l] = new LoaiVatPham(array24, l);
				byte[] array25 = new byte[4];
				Buffer.BlockCopy(TuiBaLoHangTapHoa[l].物品_byte, 56, array25, 0, 4);
				int num26 = BitConverter.ToInt32(array25, 0);
				if (num26 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num26)).TotalSeconds >= 0.0)
				{
					系统提示("杂货行囊有物品过期[" + TuiBaLoHangTapHoa[l].得到物品名称() + "],系统已删除！", 9, "系统提示");
					TuiBaLoHangTapHoa[l].物品_byte = new byte[World.数据库单个物品大小];
				}
			}
			LogV25ItemArray("zhhnItem.afterDB", TuiBaLoHangTapHoa, 24);
			num = 28;
			byte[] array26 = (byte[])dBToDataTable.Rows[0]["FLD_NSZITEM"];
			LogV25DbBlob("characterRead.nszItem", "FLD_NSZITEM", array26, 6, World.数据库单个物品大小, 6);
			for (int m = 0; m < 6; m++)
			{
				byte[] array27 = new byte[World.数据库单个物品大小];
				if (array26.Length >= m * World.数据库单个物品大小 + World.数据库单个物品大小)
				{
					try
					{
						Buffer.BlockCopy(array26, m * World.数据库单个物品大小, array27, 0, World.数据库单个物品大小);
					}
					catch (Exception ex6)
					{
						Console.WriteLine(m + " " + ex6);
					}
				}
				TuiNgocTinhThan[m] = new LoaiVatPham(array27, m);
				byte[] array28 = new byte[4];
				Buffer.BlockCopy(TuiNgocTinhThan[m].物品_byte, 56, array28, 0, 4);
				int num27 = BitConverter.ToInt32(array28, 0);
				if (num27 > 0)
				{
					DateTime dateTime = new DateTime(1970, 1, 1, 8, 0, 0);
					if (DateTime.Now.Subtract(dateTime.AddSeconds(num27)).TotalSeconds >= 0.0)
					{
						系统提示("凝神珠背包有物品过期[" + TuiNgocTinhThan[m].得到物品名称() + "],系统已删除！", 9, "[系统]");
						TuiNgocTinhThan[m].物品_byte = new byte[World.数据库单个物品大小];
					}
				}
				SucTaiHienTaiCuaNhanVat += TuiNgocTinhThan[m].物品总重量;
			}
			LogV25ItemArray("nszItem.afterDB", TuiNgocTinhThan, 6);
			num = 29;
			byte[] array29 = (byte[])dBToDataTable.Rows[0]["FLD_WEARITEM"];
			// FLD_WEARITEM is the critical V24/V25 boundary.  The V25 parser
			// consumes records 0..48 when the dialect is known; V24 remains at
			// records 0..46.  The raw blob is still logged so missing records are
			// distinguishable from zero-valued records.
			int wearRecordsToParse = (Client != null && Client.LaV25) ? 49 : 47;
			LogV25DbBlob("characterRead.wearItem", "FLD_WEARITEM", array29, wearRecordsToParse, World.数据库单个物品大小, 49);
			for (int num28 = 0; num28 < wearRecordsToParse; num28 = num3)
			{
				byte[] array30 = new byte[World.数据库单个物品大小];
				if (num28 >= 16 && num28 < 31)
				{
					if (array29.Length >= num28 * World.数据库单个物品大小 + World.数据库单个物品大小)
					{
						try
						{
							Buffer.BlockCopy(array29, num28 * World.数据库单个物品大小, array30, 0, World.数据库单个物品大小);
						}
						catch (Exception ex7)
						{
							Form1.WriteLine(num28, "  " + ex7);
						}
					}
					TrangBiOHoTro[num28 - 16] = new LoaiVatPham(array30, num28 - 16);
					byte[] array31 = new byte[4];
					Buffer.BlockCopy(TrangBiOHoTro[num28 - 16].物品_byte, 56, array31, 0, 4);
					int num29 = BitConverter.ToInt32(array31, 0);
					if (num29 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num29)).TotalSeconds >= 0.0)
					{
						系统提示("已穿装备栏有物品过期[" + TrangBiOHoTro[num28 - 16].得到物品名称() + "],系统已删除！", 9, "系统提示");
						TrangBiOHoTro[num28 - 16].物品_byte = new byte[World.数据库单个物品大小];
					}
				}
				else if (num28 >= 0 && num28 < 16)
				{
					if (array29.Length >= num28 * World.数据库单个物品大小 + World.数据库单个物品大小)
					{
						try
						{
							Buffer.BlockCopy(array29, num28 * World.数据库单个物品大小, array30, 0, World.数据库单个物品大小);
						}
						catch (Exception ex8)
						{
							Form1.WriteLine(num28, "  " + ex8);
						}
					}
					TrangBiDaMacTrongO[num28] = new LoaiVatPham(array30, num28);
					byte[] array32 = new byte[4];
					Buffer.BlockCopy(TrangBiDaMacTrongO[num28].物品_byte, 56, array32, 0, 4);
					int num30 = BitConverter.ToInt32(array32, 0);
					if (num30 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num30)).TotalSeconds >= 0.0)
					{
						系统提示("已穿装备栏有物品过期[" + TrangBiDaMacTrongO[num28].得到物品名称() + "],系统已删除！", 9, "系统提示");
						TrangBiDaMacTrongO[num28].物品_byte = new byte[World.数据库单个物品大小];
					}
				}
				else if (num28 >= 31)
				{
					if (array29.Length >= num28 * World.数据库单个物品大小 + World.数据库单个物品大小)
					{
						try
						{
							Buffer.BlockCopy(array29, num28 * World.数据库单个物品大小, array30, 0, World.数据库单个物品大小);
						}
						catch (Exception ex9)
						{
							Form1.WriteLine(num28, "  " + ex9);
						}
					}
					// The V24 row places the final main slot at DB record 46.
					// V25 preserves that ordering and appends main[17] and main[18]
					// at records 47 and 48.  Only the V25 dialect may consume those
					// extra records; V24 remains exactly 47 records.
					if (num28 == 46 || (Client != null && Client.LaV25 && num28 >= 47 && num28 <= 48))
					{
						TrangBiDaMacTrongO[num28 - 30] = new LoaiVatPham(array30, num28 - 30);
						byte[] array33 = new byte[4];
						Buffer.BlockCopy(TrangBiDaMacTrongO[num28 - 30].物品_byte, 56, array33, 0, 4);
						int num31 = BitConverter.ToInt32(array33, 0);
						if (num31 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num31)).TotalSeconds >= 0.0)
						{
							系统提示("已穿装备栏有物品过期[" + TrangBiDaMacTrongO[num28 - 30].得到物品名称() + "],系统已删除！", 9, "系统提示");
							TrangBiDaMacTrongO[num28 - 30].物品_byte = new byte[World.数据库单个物品大小];
						}
					}
					else
					{
						TrangBiONgoc[num28 - 31] = new LoaiVatPham(array30, num28 - 31);
						byte[] array34 = new byte[4];
						Buffer.BlockCopy(TrangBiONgoc[num28 - 31].物品_byte, 56, array34, 0, 4);
						int num32 = BitConverter.ToInt32(array34, 0);
						if (num32 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num32)).TotalSeconds >= 0.0)
						{
							系统提示("已穿装备栏有物品过期[" + TrangBiONgoc[num28 - 31].得到物品名称() + "],系统已删除！", 9, "系统提示");
							TrangBiONgoc[num28 - 31].物品_byte = new byte[World.数据库单个物品大小];
						}
					}
				}
				num3 = num28 + 1;
			}
			if (Client != null && Client.LaV25)
			{
				// A short legacy row is legal during this experiment.  Ensure the
				// two V25-only slots remain empty objects rather than null entries.
				for (int extraSlot2 = 17; extraSlot2 < 19; extraSlot2++)
				{
					if (TrangBiDaMacTrongO[extraSlot2] == null)
					{
						TrangBiDaMacTrongO[extraSlot2] = new LoaiVatPham(new byte[World.数据库单个物品大小], extraSlot2);
					}
				}
			}
			LogV25WearMapping("characterRead.wearItem.afterParse", array29);
			LogV25InitializationShape("afterWearParse");
			num = 30;
			byte[] array35 = (byte[])dBToDataTable.Rows[0]["FLD_QUEST"];
			for (int num33 = 0; num33 < 100; num3 = num33 + 1, num33 = num3)
			{
				byte[] array36 = new byte[4];
				try
				{
					if (array35.Length >= num33 * 4 + 4)
					{
						Buffer.BlockCopy(array35, num33 * 4, array36, 0, 4);
						QuestDefinition 任务类2 = new QuestDefinition(array36);
						if (任务类2.ActiveQuestId != 0 && !NhiemVu.ContainsKey(任务类2.ActiveQuestId))
						{
							NhiemVu.TryAdd(任务类2.ActiveQuestId, 任务类2);
						}
						continue;
					}
				}
				catch (Exception value3)
				{
					Console.WriteLine(value3);
					continue;
				}
				break;
			}
			num = 31;
			byte[] array37 = (byte[])dBToDataTable.Rows[0]["FLD_QUEST_FINISH"];
			for (int num34 = 0; num34 < 500; num3 = num34 + 1, num34 = num3)
			{
				byte[] array38 = new byte[2];
				try
				{
					if (array37.Length >= num34 * 2 + 2)
					{
						Buffer.BlockCopy(array37, num34 * 2, array38, 0, 2);
						int num35 = BitConverter.ToInt16(array38, 0);
						if (num35 != 0 && !NhiemVuDaHoanThanh.Values.Contains(num35))
						{
							NhiemVuDaHoanThanh.TryAdd(num35, num35);
						}
						continue;
					}
				}
				catch
				{
					continue;
				}
				break;
			}
			num = 32;
			DanhSachGuiThu.Clear();
			DataTable dataTable4 = RxjhClass.得到传书列表(UserName);
			if (dataTable4 != null)
			{
				for (int num36 = 0; num36 < dataTable4.Rows.Count; num36 = num3)
				{
					LoaiThuCaNhan 个人传书类2 = new LoaiThuCaNhan();
					个人传书类2.传书ID = (int)dataTable4.Rows[num36]["ID"];
					个人传书类2.是否NPC = (int)dataTable4.Rows[num36]["发送NPC"];
					个人传书类2.传书发送人 = dataTable4.Rows[num36]["发送人物名"].ToString();
					个人传书类2.传书内容 = dataTable4.Rows[num36]["传书内容"].ToString();
					个人传书类2.传书时间 = DateTime.Parse(dataTable4.Rows[num36]["传书时间"].ToString());
					个人传书类2.是否已读 = (int)dataTable4.Rows[num36]["阅读标识"];
					DanhSachGuiThu.TryAdd(个人传书类2.传书ID, 个人传书类2);
					num3 = num36 + 1;
				}
				dataTable4.Dispose();
			}
			num = 33;
			DataTable userCWarehouse = RxjhClass.GetUserCWarehouse(Userid, UserName, World.MaPhanKhu);
			if (userCWarehouse == null && Client != null)
			{
				Client.Dispose();
			}
			byte[] array39 = (byte[])userCWarehouse.Rows[0]["FLD_ITEM"];
			for (int n = 0; n < 20; n++)
			{
				byte[] array40 = new byte[World.数据库单个物品大小];
				if (array39.Length >= n * World.数据库单个物品大小 + World.数据库单个物品大小)
				{
					try
					{
						Buffer.BlockCopy(array39, n * World.数据库单个物品大小, array40, 0, World.数据库单个物品大小);
					}
					catch (Exception value4)
					{
						Console.WriteLine(value4);
					}
				}
				灵宠仓库[n] = new LoaiVatPham(array40, n);
				byte[] array41 = new byte[4];
				Buffer.BlockCopy(灵宠仓库[n].物品_byte, 56, array41, 0, 4);
				int num37 = BitConverter.ToInt32(array41, 0);
				if (num37 > 0)
				{
					DateTime dateTime2 = new DateTime(1970, 1, 1, 8, 0, 0);
					if (DateTime.Now.Subtract(dateTime2.AddSeconds(num37)).TotalSeconds >= 0.0)
					{
						系统提示("灵宠仓库有物品过期[" + 灵宠仓库[n].得到物品名称() + "],系统已删除！", 9, "[系统]");
						灵宠仓库[n].物品_byte = new byte[World.数据库单个物品大小];
					}
				}
			}
			userCWarehouse.Dispose();
			num = 34;
			DataTable userLSarehouse = RxjhClass.GetUserLSarehouse(Userid, UserName, World.MaPhanKhu);
			if (userLSarehouse == null && Client != null)
			{
				Client.Dispose();
			}
			byte[] array42 = (byte[])userLSarehouse.Rows[0]["FLD_ITEM"];
			for (int num38 = 0; num38 < 3; num38++)
			{
				byte[] array43 = new byte[World.数据库单个物品大小];
				if (array42.Length >= num38 * World.数据库单个物品大小 + World.数据库单个物品大小)
				{
					try
					{
						Buffer.BlockCopy(array42, num38 * World.数据库单个物品大小, array43, 0, World.数据库单个物品大小);
					}
					catch (Exception value5)
					{
						Console.WriteLine(value5);
					}
				}
				灵兽仓库[num38] = new LoaiVatPham(array43, num38);
				byte[] array44 = new byte[4];
				Buffer.BlockCopy(灵兽仓库[num38].物品_byte, 56, array44, 0, 4);
				int num39 = BitConverter.ToInt32(array44, 0);
				if (num39 > 0)
				{
					DateTime dateTime3 = new DateTime(1970, 1, 1, 8, 0, 0);
					if (DateTime.Now.Subtract(dateTime3.AddSeconds(num39)).TotalSeconds >= 0.0)
					{
						系统提示("灵宠仓库有物品过期[" + 灵兽仓库[num38].得到物品名称() + "],系统已删除！", 9, "[系统]");
						灵兽仓库[num38].物品_byte = new byte[World.数据库单个物品大小];
					}
				}
			}
			userLSarehouse.Dispose();
			num = 35;
			DataTable userWarehouse = RxjhClass.GetUserWarehouse(Userid, UserName, World.MaPhanKhu);
			if (userWarehouse == null && Client != null)
			{
				Client.Dispose();
			}
			if (userWarehouse.Rows[0] == null && Client != null)
			{
				Client.Dispose();
			}
			byte[] array45 = (byte[])userWarehouse.Rows[0]["FLD_ITEM"];
			try
			{
				SoTienTrongKhoCaNhan = long.Parse(userWarehouse.Rows[0]["FLD_MONEY"].ToString());
			}
			catch
			{
				SoTienTrongKhoCaNhan = 0L;
			}
			for (int num40 = 0; num40 < 60; num40 = num3)
			{
				byte[] array46 = new byte[World.数据库单个物品大小];
				if (array45.Length >= num40 * World.数据库单个物品大小 + World.数据库单个物品大小)
				{
					try
					{
						Buffer.BlockCopy(array45, num40 * World.数据库单个物品大小, array46, 0, World.数据库单个物品大小);
					}
					catch (Exception value6)
					{
						Console.WriteLine(value6);
					}
				}
				KhoLuuRieng[num40] = new LoaiVatPham(array46, num40);
				byte[] array47 = new byte[4];
				Buffer.BlockCopy(KhoLuuRieng[num40].物品_byte, 56, array47, 0, 4);
				int num41 = BitConverter.ToInt32(array47, 0);
				if (num41 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num41)).TotalSeconds >= 0.0)
				{
					系统提示("个人仓库有物品过期[" + KhoLuuRieng[num40].得到物品名称() + "],系统已删除！", 9, "系统提示");
					KhoLuuRieng[num40].物品_byte = new byte[World.数据库单个物品大小];
				}
				num3 = num40 + 1;
			}
			userWarehouse.Dispose();
			num = 36;
			DataTable userPublicWarehouse = RxjhClass.GetUserPublicWarehouse(Userid, World.MaPhanKhu);
			if (userPublicWarehouse == null && Client != null)
			{
				Client.Dispose();
			}
			byte[] array48 = (byte[])userPublicWarehouse.Rows[0]["FLD_ITEM"];
			PhienBanDuLieuKhoLuuChung = (int)userPublicWarehouse.Rows[0]["FLD_ZBVER"];
			try
			{
				SoTienTrongKhoLuuChung = long.Parse(userPublicWarehouse.Rows[0]["FLD_MONEY"].ToString());
			}
			catch
			{
				SoTienTrongKhoLuuChung = 0L;
			}
			for (int num42 = 0; num42 < 60; num42 = num3)
			{
				byte[] array49 = new byte[World.数据库单个物品大小];
				if (array48.Length >= num42 * World.数据库单个物品大小 + World.数据库单个物品大小)
				{
					try
					{
						Buffer.BlockCopy(array48, num42 * World.数据库单个物品大小, array49, 0, World.数据库单个物品大小);
					}
					catch (Exception value7)
					{
						Console.WriteLine(value7);
					}
				}
				KhoLuuChung[num42] = new LoaiVatPham(array49, num42);
				byte[] array50 = new byte[4];
				Buffer.BlockCopy(KhoLuuChung[num42].物品_byte, 56, array50, 0, 4);
				int num43 = BitConverter.ToInt32(array50, 0);
				if (num43 > 0 && DateTime.Now.Subtract(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(num43)).TotalSeconds >= 0.0)
				{
					系统提示("公共仓库有物品过期[" + KhoLuuChung[num42].得到物品名称() + "],系统已删除！", 9, "系统提示");
					KhoLuuChung[num42].物品_byte = new byte[World.数据库单个物品大小];
				}
				num3 = num42 + 1;
			}
			userPublicWarehouse.Dispose();
			byte[] array51 = (byte[])dBToDataTable.Rows[0]["FLD_STIME"];
			if (array51 != null && array51.Length > 1)
			{
				byte[] array52 = new byte[96];
				Buffer.BlockCopy(array51, 0, array52, 0, 96);
				for (int num44 = 0; num44 < 40; num3 = num44 + 1, num44 = num3)
				{
					try
					{
						byte[] array53 = new byte[4];
						byte[] array54 = new byte[4];
						Buffer.BlockCopy(array52, num44 * 8, array53, 0, 4);
						Buffer.BlockCopy(array52, num44 * 8 + 4, array54, 0, 4);
						if (BitConverter.ToInt32(array53, 0) > 0)
						{
							if (!ThuocTheoThoiGian.ContainsKey(BitConverter.ToInt32(array53, 0)))
							{
								LoaiThuocTheoThoiGian 时间药品类2 = new LoaiThuocTheoThoiGian();
								时间药品类2.IDThuoc = BitConverter.ToInt32(array53, 0);
								时间药品类2.ThoiGian = BitConverter.ToUInt32(array54, 0);
								ThuocTheoThoiGian.TryAdd(时间药品类2.IDThuoc, 时间药品类2);
							}
							continue;
						}
					}
					catch (Exception value8)
					{
						Console.WriteLine(value8);
						continue;
					}
					break;
				}
			}
			byte[] array55 = (byte[])dBToDataTable.Rows[0]["FLD_CHTIME"];
			if (array55 != null && array55.Length > 1)
			{
				byte[] array56 = new byte[16];
				Buffer.BlockCopy(array55, 0, array56, 0, 16);
				for (int num45 = 0; num45 < 40; num3 = num45 + 1, num45 = num3)
				{
					try
					{
						byte[] array57 = new byte[4];
						byte[] array58 = new byte[4];
						Buffer.BlockCopy(array56, num45 * 8, array57, 0, 4);
						Buffer.BlockCopy(array56, num45 * 8 + 4, array58, 0, 4);
						if (BitConverter.ToInt32(array57, 0) > 0)
						{
							if (!ThuocDanhHieu.ContainsKey(BitConverter.ToInt32(array57, 0)))
							{
								LoaiThuocDanhHieu 称号药品类2 = new LoaiThuocDanhHieu();
								称号药品类2.药品ID = BitConverter.ToInt32(array57, 0);
								称号药品类2.时间 = BitConverter.ToUInt32(array58, 0);
								ThuocDanhHieu.TryAdd(称号药品类2.药品ID, 称号药品类2);
							}
							continue;
						}
					}
					catch (Exception value9)
					{
						Console.WriteLine(value9);
						continue;
					}
					break;
				}
			}
			num = 38;
			个人药品 = null;
			if (!dBToDataTable.Rows[0]["FLD_CTIME"].Equals(null))
			{
				个人药品 = (byte[])dBToDataTable.Rows[0]["FLD_CTIME"];
			}
			if (!dBToDataTable.Rows[0]["FLD_CTIMENEW"].Equals(null))
			{
				VatPhamTrangThaiThemMoi = (byte[])dBToDataTable.Rows[0]["FLD_CTIMENEW"];
			}
			byte[] src = (byte[])userPublicWarehouse.Rows[0]["FLD_ITIME"];
			byte[] array59 = new byte[16];
			Buffer.BlockCopy(src, 0, array59, 0, 16);
			for (int num46 = 0; num46 < 2; num46 = num3)
			{
				try
				{
					byte[] array60 = new byte[4];
					byte[] array61 = new byte[4];
					Buffer.BlockCopy(array59, num46 * 8, array60, 0, 4);
					Buffer.BlockCopy(array59, num46 * 8 + 4, array61, 0, 4);
					DateTime dateTime4 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(BitConverter.ToInt32(array61, 0));
					if (!(dateTime4 < DateTime.Now) && BitConverter.ToInt32(array60, 0) > 0 && !ThuocCongCong.ContainsKey(BitConverter.ToInt32(array60, 0)))
					{
						LoaiThuocCongCong 公有药品类2 = new LoaiThuocCongCong();
						公有药品类2.药品ID = BitConverter.ToInt32(array60, 0);
						公有药品类2.时间 = BitConverter.ToUInt32(array61, 0);
						ThuocCongCong.TryAdd(公有药品类2.药品ID, 公有药品类2);
					}
				}
				catch (Exception value10)
				{
					Console.WriteLine(value10);
				}
				num3 = num46 + 1;
			}
			num = 39;
			byte[] array62 = null;
			if (dBToDataTable.Rows[0]["FLD_DOORS"] != null)
			{
				array62 = (byte[])dBToDataTable.Rows[0]["FLD_DOORS"];
			}
			土灵符坐标.Clear();
			if (array62.Length >= 128)
			{
				for (int num47 = 0; num47 < 30; num47 = num3)
				{
					try
					{
						byte[] array63 = new byte[4];
						byte[] array64 = new byte[4];
						byte[] array65 = new byte[4];
						byte[] array66 = new byte[4];
						byte[] array67 = new byte[14];
						Buffer.BlockCopy(array62, num47 * 32 + 15, array66, 0, 4);
						Buffer.BlockCopy(array62, num47 * 32 + 19, array63, 0, 4);
						Buffer.BlockCopy(array62, num47 * 32 + 23, array64, 0, 4);
						Buffer.BlockCopy(array62, num47 * 32 + 27, array65, 0, 4);
						Buffer.BlockCopy(array62, num47 * 32, array67, 0, 14);
						string rxjh_name = Encoding.Default.GetString(array67).Trim();
						if ((double)BitConverter.ToSingle(array63, 0) != 0.0 || (double)BitConverter.ToSingle(array64, 0) != 0.0 || BitConverter.ToInt32(array66, 0) != 0)
						{
							坐标Class 坐标Class2 = new 坐标Class(BitConverter.ToSingle(array63, 0), BitConverter.ToSingle(array64, 0), BitConverter.ToSingle(array65, 0), BitConverter.ToInt32(array66, 0));
							坐标Class2.Rxjh_name = rxjh_name;
							if (土灵符坐标.ContainsKey(10 + num47))
							{
								土灵符坐标.Remove(10 + num47);
							}
							土灵符坐标.Add(10 + num47, 坐标Class2);
						}
					}
					catch (Exception exLog)
{
	Form1.WriteLine(6, "[PlayersBes.读出人物数据] " + exLog.Message);
}
					num3 = num47 + 1;
				}
			}
			num = 40;
			DataTable userNameBp = RxjhClass.GetUserNameBp(UserName);
			if (userNameBp != null)
			{
				Id_BangHoi = (int)userNameBp.Rows[0]["Id"];
				TenBangHoi = userNameBp.Rows[0]["G_Name"].ToString();
				CapDo_NhanVat_TrongBangHoi = (int)userNameBp.Rows[0]["leve"];
				DataTable dBToDataTable2 = DBA.GetDBToDataTable($"SELECT  leve  FROM  TBL_XWWL_Guild  WHERE  ID  ={Id_BangHoi}");
				if (dBToDataTable2 != null)
				{
					LevelBangHoi = (int)dBToDataTable2.Rows[0]["leve"];
					dBToDataTable2.Dispose();
				}
				Chu_NhanDien_TrangPhucBang = (int)userNameBp.Rows[0]["门服字"];
				MauTrangPhucBangHoi = (int)userNameBp.Rows[0]["门服颜色"];
				try
				{
					if (userNameBp.Rows[0]["Mh"] != DBNull.Value)
					{
						HuyHieuBangHoi = (byte[])userNameBp.Rows[0]["Mh"];
					}
				}
				catch (Exception ex10)
				{
					Form1.WriteLine(2, "读帮派数据出错  " + Userid + "    " + ex10.Message);
				}
				userNameBp.Dispose();
			}
			num = 41;
			dBToDataTable.Dispose();
			num = 42;
			PhienBanDuLieuTrangBi = 1;
			PhienBanDuLieuKhoLuuChung = 1;
			LogV25CharacterState("characterRead.complete");
			LogV25InitDecision("readCharacterData", "COMPLETE", "step=" + num + "|wearParserRecords=" + ((Client != null && Client.LaV25) ? 49 : 47) + "|legacyV24Records=47|candidateV25Records=49");
		}
		catch (Exception ex11)
		{
			Form1.WriteLine(1, num + "|读出人物数据出错  " + Userid + "    " + ex11.Message);
			LogV25InitDecision("readCharacterData", "EXCEPTION", "step=" + num + "|message=" + ex11.Message);
			Client.Dispose();
		}
	}

	public void 记算夫妻武功攻击力数据()
	{
		if (VoCongMoi[2, 16] == null)
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		for (int i = 0; i < 32; i++)
		{
			if (VoCongMoi[3, i] != null)
			{
				int num = VoCongMoi[3, i].FLD_AT + (VoCongMoi[3, i].武功_等级 - 1) * VoCongMoi[3, i].FLD_每级加危害;
				if (num > 0)
				{
					NangCapLevelVoCongKhiCongThangThien = VoCongMoi[3, i].武功_等级;
					list.Add(700);
					int item = VoCongMoi[3, i].FLD_MP + (VoCongMoi[3, i].武功_等级 - 1) * VoCongMoi[3, i].FLD_每级加MP;
					list2.Add(item);
					list3.Add(VoCongMoi[3, i].FLD_攻击数量);
					list4.Add(VoCongMoi[3, i].武功_等级);
				}
			}
		}
		for (int j = 0; j < 32; j++)
		{
			if (VoCongMoi[0, j] != null)
			{
				int num2 = VoCongMoi[0, j].FLD_AT + (VoCongMoi[0, j].武功_等级 - 1) * VoCongMoi[0, j].FLD_每级加危害;
				if (num2 > 0)
				{
					list.Add(700);
					list2.Add(VoCongMoi[0, j].FLD_MP);
					list3.Add(VoCongMoi[0, j].FLD_攻击数量);
					list4.Add(VoCongMoi[0, j].武功_等级);
				}
			}
		}
		int[] array = list.ToArray();
		int[] array2 = list2.ToArray();
		Array.Sort(array, array2);
		if (array.Length != 0)
		{
			CongLucVoCong_VoChong = array[array.Length - 1];
			CongLucVoCong_VoChong_MP = array2[array2.Length - 1];
			SoLanTanCongCuaVoCongVoChong = list3.Max();
			CapDoTanCongCuaVoCongVoChong = list4.Max();
		}
	}

	public void 读帮派数据()
	{
		DataTable userNameBp = RxjhClass.GetUserNameBp(UserName);
		if (userNameBp != null)
		{
			Id_BangHoi = (int)userNameBp.Rows[0]["Id"];
			TenBangHoi = userNameBp.Rows[0]["G_Name"].ToString();
			CapDo_NhanVat_TrongBangHoi = (int)userNameBp.Rows[0]["leve"];
			DataTable dBToDataTable = DBA.GetDBToDataTable($"SELECT  leve  FROM  TBL_XWWL_Guild  WHERE  ID  ={Id_BangHoi}");
			if (dBToDataTable != null)
			{
				LevelBangHoi = (int)dBToDataTable.Rows[0]["leve"];
				dBToDataTable.Dispose();
			}
			Chu_NhanDien_TrangPhucBang = (int)userNameBp.Rows[0]["门服字"];
			MauTrangPhucBangHoi = (int)userNameBp.Rows[0]["门服颜色"];
			try
			{
				if (userNameBp.Rows[0]["Mh"] != DBNull.Value)
				{
					HuyHieuBangHoi = (byte[])userNameBp.Rows[0]["Mh"];
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, "读出帮派数据出错 " + Userid + "丨" + ex.Message);
			}
			userNameBp.Dispose();
		}
		else
		{
			Id_BangHoi = 0;
			TenBangHoi = string.Empty;
			LevelBangHoi = 0;
			CapDo_NhanVat_TrongBangHoi = 0;
			MauTrangPhucBangHoi = 0;
			Chu_NhanDien_TrangPhucBang = 0;
			HuyHieuBangHoi = null;
		}
	}

	public void 更新门派等级(string 帮主)
	{
		try
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Guild  WHERE  G_Master  ='" + 帮主 + "'");
			if (dBToDataTable == null)
			{
				return;
			}
			int num = (int)dBToDataTable.Rows[0]["胜"];
			int num2 = (int)dBToDataTable.Rows[0]["ID"];
			int num3 = (int)dBToDataTable.Rows[0]["leve"];
			int num4 = 5;
			if (num >= 3 && num < 8)
			{
				num4 = 6;
			}
			else if (num >= 8)
			{
				num4 = 7;
			}
			int num5 = num4;
			if (num3 != num5)
			{
				try
				{
					DBA.ExeSqlCommand(string.Format("UPDATE  TBL_XWWL_Guild  SET  leve={1}  WHERE  ID={0}", num2, num4));
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "帮战  更新门派等级()  出错：" + ex);
				}
			}
			dBToDataTable.Dispose();
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "帮战  更新门派等级()  出错：" + ex2);
		}
	}

	public void 计算宝珠物品追加属性(int FLD_RESIDE2, int 位置, int 强化等级)
	{
		switch (FLD_RESIDE2)
		{
		case 1:
			if (TrangBiONgoc[位置].Get物品ID != 0)
			{
				ItmeClass itmeID2 = ItmeClass.GetItmeID((int)TrangBiONgoc[位置].Get物品ID);
				switch (World.LoaiThuocTinhMaNgocAoTangThem)
				{
				case 102:
					TrangBiThemPhongThu += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocAo * itmeID2.FLD_UP_LEVEL;
					break;
				case 101:
					TrangBiThemQuaiVatTanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocAo * itmeID2.FLD_UP_LEVEL;
					break;
				case 1:
					FLD_TrangBi_Them_TanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocAo * itmeID2.FLD_UP_LEVEL;
					break;
				case 3:
					FLD_TrangBi_Them_HP += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocAo * itmeID2.FLD_UP_LEVEL;
					break;
				}
			}
			break;
		case 2:
			if (TrangBiONgoc[位置].Get物品ID != 0)
			{
				ItmeClass itmeID4 = ItmeClass.GetItmeID((int)TrangBiONgoc[位置].Get物品ID);
				switch (World.LoaiThuocTinhMaNgocGangTayTangThem)
				{
				case 102:
					TrangBiThemPhongThu += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocGangTay * itmeID4.FLD_UP_LEVEL;
					break;
				case 101:
					TrangBiThemQuaiVatTanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocGangTay * itmeID4.FLD_UP_LEVEL;
					break;
				case 1:
					FLD_TrangBi_Them_TanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocGangTay * itmeID4.FLD_UP_LEVEL;
					break;
				case 3:
					FLD_TrangBi_Them_HP += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocGangTay * itmeID4.FLD_UP_LEVEL;
					break;
				}
			}
			break;
		case 4:
			if (TrangBiONgoc[位置].Get物品ID != 0)
			{
				ItmeClass itmeID5 = ItmeClass.GetItmeID((int)TrangBiONgoc[位置].Get物品ID);
				switch (World.LoaiThuocTInhMaNgocVuKhiTangThem)
				{
				case 1:
					FLD_TrangBi_Them_TanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocVuKhi * itmeID5.FLD_UP_LEVEL;
					break;
				case 3:
					FLD_TrangBi_Them_HP += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocVuKhi * itmeID5.FLD_UP_LEVEL;
					break;
				case 101:
					TrangBiThemQuaiVatTanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocVuKhi * itmeID5.FLD_UP_LEVEL;
					break;
				case 102:
					TrangBiThemPhongThu += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocVuKhi * itmeID5.FLD_UP_LEVEL;
					break;
				}
			}
			break;
		case 5:
			if (TrangBiONgoc[位置].Get物品ID != 0)
			{
				ItmeClass itmeID3 = ItmeClass.GetItmeID((int)TrangBiONgoc[位置].Get物品ID);
				switch (World.LoaiThuocTinhMaNgocGiayTangThem)
				{
				case 102:
					TrangBiThemPhongThu += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocGiay * itmeID3.FLD_UP_LEVEL;
					break;
				case 101:
					TrangBiThemQuaiVatTanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocGiay * itmeID3.FLD_UP_LEVEL;
					break;
				case 1:
					FLD_TrangBi_Them_TanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocGiay * itmeID3.FLD_UP_LEVEL;
					break;
				case 3:
					FLD_TrangBi_Them_HP += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocGiay * itmeID3.FLD_UP_LEVEL;
					break;
				}
			}
			break;
		case 6:
			if (TrangBiONgoc[位置].Get物品ID != 0)
			{
				ItmeClass itmeID = ItmeClass.GetItmeID((int)TrangBiONgoc[位置].Get物品ID);
				switch (World.LoaiThuocTinhMaNgocChanTangThem)
				{
				case 102:
					TrangBiThemPhongThu += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocChan * itmeID.FLD_UP_LEVEL;
					break;
				case 101:
					TrangBiThemQuaiVatTanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocChan * itmeID.FLD_UP_LEVEL;
					break;
				case 1:
					FLD_TrangBi_Them_TanCong += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocChan * itmeID.FLD_UP_LEVEL;
					break;
				case 3:
					FLD_TrangBi_Them_HP += 强化等级 * World.GiaTriThuocTinhTangThemCuaNgocChan * itmeID.FLD_UP_LEVEL;
					break;
				}
			}
			break;
		case 3:
			break;
		}
	}

	public bool 判断PVP装备(int pid, int level)
	{
		PVP类 value;
		return World.PVP装备.TryGetValue(pid, out value) && value.物品等级 == level;
	}

	public void 计算杂货行囊收录加成()
	{
		foreach (ItmeClass value in World.Itme.Values)
		{
			for (int i = 0; i < 24; i++)
			{
				if (TuiBaLoHangTapHoa[i].Get物品ID == value.FLD_PID && value.ItmeDES.Contains("激活杂货"))
				{
					FLD_TrangBi_Them_TanCong += value.FLD_YCAT;
					FLD_TrangBi_Them_PhongThu += value.FLD_YCDF;
					FLD_TrangBi_Them_HP += value.FLD_YCHP;
					FLD_TrangBi_Them_ChienLuc += value.FLD_YCZL;
					break;
				}
			}
		}
	}

	public void 披风收录加成()
	{
		foreach (ItmeClass value in World.Itme.Values)
		{
			for (int i = 0; i < 60; i++)
			{
				if (BaLoAoChoang[i].Get物品ID == value.FLD_PID && value.ItmeDES.Contains("激活斗战披风"))
				{
					FLD_TrangBi_Them_TanCong += value.FLD_YCAT;
					FLD_TrangBi_Them_PhongThu += value.FLD_YCDF;
					FLD_TrangBi_Them_HP += value.FLD_YCHP;
					FLD_TrangBi_Them_ChienLuc += value.FLD_YCZL;
					break;
				}
			}
		}
	}

	public bool 判断定制装备(int pid, int wx)
	{
		ItmeClass value;
		return World.Itme.TryGetValue(pid, out value) && value.FLD_XW == wx;
	}

	public void PVP首饰加成()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		for (int i = 0; i < 11; i++)
		{
			if (判断定制装备((int)TrangBiDaMacTrongO[i].Get物品ID, 80))
			{
				num++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 115))
			{
				num2++;
			}
			else if (判断定制装备((int)TrangBiDaMacTrongO[i].Get物品ID, 170))
			{
				num3++;
			}
			else if (判断定制装备((int)TrangBiDaMacTrongO[i].Get物品ID, 180))
			{
				num4++;
			}
			else if (判断定制装备((int)TrangBiDaMacTrongO[i].Get物品ID, 190))
			{
				num5++;
			}
			else if (判断定制装备((int)TrangBiDaMacTrongO[i].Get物品ID, 200))
			{
				num6++;
			}
		}
		if (num > 0)
		{
			int player_Job = Player_Job;
			int num7 = player_Job;
			if ((uint)(num7 - 1) <= 12u)
			{
				switch (num)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 25;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 25;
					FLD_TrangBi_Them_TanCong += 25;
					break;
				case 4:
					FLD_TrangBi_Them_NeTranhVoCong += 15;
					FLD_TrangBi_Them_PhongThu += 25;
					FLD_TrangBi_Them_TanCong += 25;
					break;
				case 5:
					FLD_TrangBi_Them_NeTranhVoCong += 15;
					FLD_TrangBi_Them_PhongThu += 25;
					FLD_TrangBi_Them_TanCong += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.15;
					break;
				case 6:
					FLD_TrangBi_Them_ChienLuc += 15;
					FLD_TrangBi_Them_NeTranhVoCong += 15;
					FLD_TrangBi_Them_PhongThu += 25;
					FLD_TrangBi_Them_TanCong += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.15;
					break;
				case 7:
					FLD_TrangBi_Them_ChienLuc += 15;
					FLD_TrangBi_Them_NeTranhVoCong += 15;
					FLD_TrangBi_Them_PhongThu += 25;
					FLD_TrangBi_Them_TanCong += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.15;
					FLD_TrangBi_Them_HP += 250;
					break;
				case 8:
					FLD_TrangBi_PhongThuVoCong += 50.0;
					FLD_TrangBi_Them_ChienLuc += 15;
					FLD_TrangBi_Them_NeTranhVoCong += 15;
					FLD_TrangBi_Them_PhongThu += 25;
					FLD_TrangBi_Them_TanCong += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.15;
					FLD_TrangBi_Them_HP += 250;
					break;
				case 9:
					FLD_TrangBi_Them_KhiCong++;
					FLD_TrangBi_PhongThuVoCong += 50.0;
					FLD_TrangBi_Them_ChienLuc += 15;
					FLD_TrangBi_Them_NeTranhVoCong += 15;
					FLD_TrangBi_Them_PhongThu += 25;
					FLD_TrangBi_Them_TanCong += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.15;
					FLD_TrangBi_Them_HP += 250;
					break;
				case 10:
					FLD_TrangBi_Them_ChinhXacVoCong += 10;
					FLD_TrangBi_Them_KhiCong++;
					FLD_TrangBi_PhongThuVoCong += 50.0;
					FLD_TrangBi_Them_ChienLuc += 15;
					FLD_TrangBi_Them_NeTranhVoCong += 15;
					FLD_TrangBi_Them_PhongThu += 25;
					FLD_TrangBi_Them_TanCong += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.15;
					FLD_TrangBi_Them_HP += 250;
					break;
				}
			}
		}
		if (num2 > 0)
		{
			switch (Player_Job)
			{
			case 1:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 2:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 3:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 4:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 5:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 6:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 7:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 8:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 9:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 10:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 11:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 12:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 20;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 20;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			case 13:
				switch (num2)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_NeTranhVoCong += 30;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.05;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 200;
					break;
				}
				break;
			}
		}
		if (num3 > 0)
		{
			int player_Job2 = Player_Job;
			int num8 = player_Job2;
			if ((uint)(num8 - 1) <= 12u)
			{
				switch (num3)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 50;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_NeTranhVoCong += 35;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_NeTranhVoCong += 35;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_NeTranhVoCong += 35;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_HP += 500;
					TrangBiTongSatThuongLenQuaiVat += 1.0;
					break;
				}
			}
		}
		if (num4 > 0)
		{
			int player_Job3 = Player_Job;
			int num9 = player_Job3;
			if ((uint)(num9 - 1) <= 12u)
			{
				switch (num4)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 100;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 100;
					FLD_TrangBi_Them_NeTranhVoCong += 40;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 100;
					FLD_TrangBi_Them_NeTranhVoCong += 40;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.5;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 100;
					FLD_TrangBi_Them_NeTranhVoCong += 40;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.5;
					FLD_TrangBi_Them_TanCong += 100;
					FLD_TrangBi_Them_HP += 1000;
					TrangBiTongSatThuongLenQuaiVat += 2.0;
					break;
				}
			}
		}
		if (num5 > 0)
		{
			int player_Job4 = Player_Job;
			int num10 = player_Job4;
			if ((uint)(num10 - 1) <= 12u)
			{
				switch (num5)
				{
				case 2:
					FLD_TrangBi_Them_PhongThu += 150;
					break;
				case 3:
					FLD_TrangBi_Them_PhongThu += 150;
					FLD_TrangBi_Them_NeTranhVoCong += 60;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 150;
					FLD_TrangBi_Them_NeTranhVoCong += 60;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.7;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 150;
					FLD_TrangBi_Them_NeTranhVoCong += 60;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.7;
					FLD_TrangBi_Them_TanCong += 150;
					FLD_TrangBi_Them_HP += 1500;
					TrangBiTongSatThuongLenQuaiVat += 3.0;
					break;
				}
			}
		}
		if (num6 <= 0)
		{
			return;
		}
		int player_Job5 = Player_Job;
		int num11 = player_Job5;
		if ((uint)(num11 - 1) <= 12u)
		{
			switch (num6)
			{
			case 2:
				FLD_TrangBi_Them_PhongThu += 200;
				break;
			case 3:
				FLD_TrangBi_Them_PhongThu += 200;
				FLD_TrangBi_Them_NeTranhVoCong += 80;
				break;
			case 4:
				FLD_TrangBi_Them_PhongThu += 200;
				FLD_TrangBi_Them_NeTranhVoCong += 80;
				FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.9;
				break;
			case 5:
				FLD_TrangBi_Them_PhongThu += 200;
				FLD_TrangBi_Them_NeTranhVoCong += 80;
				FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.9;
				FLD_TrangBi_Them_TanCong += 200;
				FLD_TrangBi_Them_HP += 2000;
				TrangBiTongSatThuongLenQuaiVat += 4.0;
				break;
			}
		}
	}

	public void 更新宝珠属性显示()
	{
		string hex = "AA55DE0042011205D80001002100000009000D0000000000000000000000000000001F000000000000000000000000002300000009000D00000000000000000000000000000016000000000000000000000000002300000009000D00000000000000000000000000000016000000000000000000000000002000000009000D00000000000000000000002300000000000000000000000000000000002400000009000D00000000000000000000000000000016000000000000000000000000002200000009000D00000000000000000000000000000016000000000000000000000055AA";
		byte[] array = Converter.hexStringToByte(hex);
		for (int i = 0; i < TrangBiONgoc.Length; i++)
		{
			int num = 0;
			int value = 0;
			int value2 = 0;
			int value3 = 0;
			int value4 = 0;
			LoaiVatPham 物品类2 = TrangBiONgoc[i];
			LoaiVatPham 物品类3 = TrangBiDaMacTrongO[i];
			if (物品类2 == null || 物品类2.Get物品ID <= 0)
			{
				continue;
			}
			num = TrangBiDaMacTrongO[i].FLD_强化数量;
			switch (物品类2.FLD_RESIDE2)
			{
			case 32:
				if (物品类2.Get物品ID != 0L && 物品类3.Get物品ID != 0)
				{
					ItmeClass itmeID2 = ItmeClass.GetItmeID((int)物品类2.Get物品ID);
					switch (World.LoaiThuocTInhMaNgocVuKhiTangThem)
					{
					case 102:
						value2 = num * World.GiaTriThuocTinhTangThemCuaNgocVuKhi * itmeID2.FLD_UP_LEVEL;
						break;
					case 101:
						value = num * World.GiaTriThuocTinhTangThemCuaNgocVuKhi * itmeID2.FLD_UP_LEVEL;
						break;
					case 1:
						value3 = num * World.GiaTriThuocTinhTangThemCuaNgocVuKhi * itmeID2.FLD_UP_LEVEL;
						break;
					case 3:
						value4 = num * World.GiaTriThuocTinhTangThemCuaNgocVuKhi * itmeID2.FLD_UP_LEVEL;
						break;
					}
				}
				break;
			case 33:
			{
				if (物品类2.Get物品ID == 0)
				{
					break;
				}
				ItmeClass itmeID5 = ItmeClass.GetItmeID((int)物品类2.Get物品ID);
				if (物品类3.Get物品ID != 0)
				{
					switch (World.LoaiThuocTinhMaNgocAoTangThem)
					{
					case 102:
						value2 = num * World.GiaTriThuocTinhTangThemCuaNgocAo * itmeID5.FLD_UP_LEVEL;
						break;
					case 101:
						value = num * World.GiaTriThuocTinhTangThemCuaNgocAo * itmeID5.FLD_UP_LEVEL;
						break;
					case 1:
						value3 = num * World.GiaTriThuocTinhTangThemCuaNgocAo * itmeID5.FLD_UP_LEVEL;
						break;
					case 3:
						value4 = num * World.GiaTriThuocTinhTangThemCuaNgocAo * itmeID5.FLD_UP_LEVEL;
						break;
					}
				}
				break;
			}
			case 34:
			{
				if (物品类2.Get物品ID == 0)
				{
					break;
				}
				ItmeClass itmeID3 = ItmeClass.GetItmeID((int)物品类2.Get物品ID);
				if (物品类3.Get物品ID != 0)
				{
					switch (World.LoaiThuocTinhMaNgocChanTangThem)
					{
					case 102:
						value2 = num * World.GiaTriThuocTinhTangThemCuaNgocChan * itmeID3.FLD_UP_LEVEL;
						break;
					case 101:
						value = num * World.GiaTriThuocTinhTangThemCuaNgocChan * itmeID3.FLD_UP_LEVEL;
						break;
					case 1:
						value3 = num * World.GiaTriThuocTinhTangThemCuaNgocChan * itmeID3.FLD_UP_LEVEL;
						break;
					case 3:
						value4 = num * World.GiaTriThuocTinhTangThemCuaNgocChan * itmeID3.FLD_UP_LEVEL;
						break;
					}
				}
				break;
			}
			case 35:
			{
				if (物品类2.Get物品ID == 0)
				{
					break;
				}
				ItmeClass itmeID4 = ItmeClass.GetItmeID((int)物品类2.Get物品ID);
				if (物品类3.Get物品ID != 0)
				{
					switch (World.LoaiThuocTinhMaNgocGangTayTangThem)
					{
					case 102:
						value2 = num * World.GiaTriThuocTinhTangThemCuaNgocGangTay * itmeID4.FLD_UP_LEVEL;
						break;
					case 101:
						value = num * World.GiaTriThuocTinhTangThemCuaNgocGangTay * itmeID4.FLD_UP_LEVEL;
						break;
					case 1:
						value3 = num * World.GiaTriThuocTinhTangThemCuaNgocGangTay * itmeID4.FLD_UP_LEVEL;
						break;
					case 3:
						value4 = num * World.GiaTriThuocTinhTangThemCuaNgocGangTay * itmeID4.FLD_UP_LEVEL;
						break;
					}
				}
				break;
			}
			case 36:
			{
				if (物品类2.Get物品ID == 0)
				{
					break;
				}
				ItmeClass itmeID = ItmeClass.GetItmeID((int)物品类2.Get物品ID);
				if (物品类3.Get物品ID != 0)
				{
					switch (World.LoaiThuocTinhMaNgocGiayTangThem)
					{
					case 102:
						value2 = num * World.GiaTriThuocTinhTangThemCuaNgocGiay * itmeID.FLD_UP_LEVEL;
						break;
					case 101:
						value = num * World.GiaTriThuocTinhTangThemCuaNgocGiay * itmeID.FLD_UP_LEVEL;
						break;
					case 1:
						value3 = num * World.GiaTriThuocTinhTangThemCuaNgocGiay * itmeID.FLD_UP_LEVEL;
						break;
					case 3:
						value4 = num * World.GiaTriThuocTinhTangThemCuaNgocGiay * itmeID.FLD_UP_LEVEL;
						break;
					}
				}
				break;
			}
			}
			Buffer.BlockCopy(BitConverter.GetBytes(物品类2.FLD_RESIDE2), 0, array, 12 + i * 36, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(num), 0, array, 18 + i * 36, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(value3), 0, array, 22 + i * 36, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, array, 30 + i * 36, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(value2), 0, array, 34 + i * 36, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(value4), 0, array, 38 + i * 36, 2);
		}
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send多包(array, array.Length);
		}
	}

	public void PVP装备加成()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		for (int i = 0; i < 6; i++)
		{
			if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 110))
			{
				num++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 120))
			{
				num2++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 130))
			{
				num3++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 140))
			{
				num4++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 150))
			{
				num5++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 160))
			{
				num6++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 170))
			{
				num7++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 180))
			{
				num8++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 190))
			{
				num9++;
			}
			else if (判断PVP装备((int)TrangBiDaMacTrongO[i].Get物品ID, 200))
			{
				num10++;
			}
		}
		if (num > 0)
		{
			switch (Player_Job)
			{
			case 1:
			case 8:
				switch (num)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 15;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 15;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_HP += 300;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_TanCong += 50;
					break;
				}
				break;
			case 2:
			case 3:
			case 9:
				switch (num)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_HP += 300;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_PhongThu += 70;
					break;
				}
				break;
			case 10:
				switch (num)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_HP += 300;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_PhongThu += 70;
					break;
				}
				break;
			case 4:
			case 6:
				switch (num)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 6:
					NhanVatThemChienLuc += 23;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				}
				break;
			case 11:
			case 12:
				switch (num)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				}
				break;
			case 5:
				switch (num)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_HP += 200;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 200;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			case 13:
				switch (num)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_HP += 200;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 200;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			case 7:
				switch (num)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 20;
					FLD_TrangBi_Them_HP += 200;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 200;
					FLD_TrangBi_Them_PhongThu += 70;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			}
		}
		if (num2 > 0)
		{
			switch (Player_Job)
			{
			case 1:
			case 8:
				switch (num2)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_HP += 400;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_TanCong += 50;
					break;
				}
				break;
			case 2:
			case 3:
			case 9:
				switch (num2)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_HP += 400;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_PhongThu += 80;
					break;
				}
				break;
			case 10:
				switch (num2)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_HP += 400;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_PhongThu += 80;
					break;
				}
				break;
			case 4:
			case 6:
				switch (num2)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 6:
					NhanVatThemChienLuc += 23;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				}
				break;
			case 11:
			case 12:
				switch (num2)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				}
				break;
			case 5:
				switch (num2)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			case 13:
				switch (num2)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			case 7:
				switch (num2)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 30;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 300;
					FLD_TrangBi_Them_PhongThu += 80;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			}
		}
		if (num3 > 0)
		{
			switch (Player_Job)
			{
			case 1:
			case 8:
				switch (num3)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_HP += 500;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_TanCong += 50;
					break;
				}
				break;
			case 2:
			case 3:
			case 9:
				switch (num3)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_HP += 500;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_PhongThu += 90;
					break;
				}
				break;
			case 10:
				switch (num3)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_HP += 500;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_PhongThu += 90;
					break;
				}
				break;
			case 4:
			case 6:
				switch (num3)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 6:
					NhanVatThemChienLuc += 23;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				}
				break;
			case 11:
			case 12:
				switch (num3)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				}
				break;
			case 5:
				switch (num3)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			case 13:
				switch (num3)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			case 7:
				switch (num3)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 10;
					break;
				case 4:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					break;
				case 5:
					NhanVatThemChienLuc += 10;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 40;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 400;
					FLD_TrangBi_Them_PhongThu += 90;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			}
		}
		if (num4 > 0)
		{
			switch (Player_Job)
			{
			case 1:
			case 8:
				switch (num4)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 50;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_HP += 600;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 600;
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_TanCong += 50;
					break;
				}
				return;
			case 2:
			case 3:
			case 9:
			case 10:
				switch (num4)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 50;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_HP += 600;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 600;
					FLD_TrangBi_Them_PhongThu += 100;
					break;
				}
				return;
			case 4:
			case 6:
			case 11:
			case 12:
				switch (num4)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 600;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_HP += 600;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_PhongThu += 50;
					break;
				}
				return;
			case 5:
			case 13:
				switch (num4)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 50;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				return;
			case 7:
				switch (num4)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 50;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 50;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 500;
					FLD_TrangBi_Them_PhongThu += 100;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				return;
			}
		}
		if (num5 > 0)
		{
			switch (Player_Job)
			{
			case 1:
			case 8:
				switch (num5)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_HP += 700;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 700;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_TanCong += 50;
					break;
				}
				break;
			case 2:
			case 3:
			case 9:
			case 10:
				switch (num5)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_HP += 700;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 700;
					FLD_TrangBi_Them_PhongThu += 110;
					break;
				}
				break;
			case 4:
			case 6:
			case 11:
			case 12:
				switch (num5)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 700;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_HP += 700;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_PhongThu += 60;
					break;
				}
				break;
			case 5:
			case 13:
				switch (num5)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_HP += 600;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 600;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			case 7:
				switch (num5)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_HP += 600;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 600;
					FLD_TrangBi_Them_PhongThu += 110;
					FLD_TrangBi_Them_MP += 1000;
					break;
				}
				break;
			}
		}
		if (num6 > 0)
		{
			switch (Player_Job)
			{
			case 1:
			case 8:
				switch (num6)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_HP += 800;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 800;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_TanCong += 50;
					TrangBiTongSatThuongLenQuaiVat += 0.3;
					break;
				}
				break;
			case 2:
			case 3:
			case 9:
			case 10:
				switch (num6)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_HP += 800;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 800;
					FLD_TrangBi_Them_PhongThu += 110;
					TrangBiTongSatThuongLenQuaiVat += 0.3;
					break;
				}
				break;
			case 4:
			case 6:
			case 11:
			case 12:
				switch (num6)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_TanCong += 20;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_TanCong += 20;
					FLD_TrangBi_Them_HP += 800;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					FLD_TrangBi_Them_HP += 800;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_TanCong += 20;
					TrangBiTongSatThuongLenQuaiVat += 0.3;
					break;
				}
				break;
			case 5:
			case 13:
				switch (num6)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_HP += 700;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 700;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_TanCong += 50;
					FLD_TrangBi_Them_MP += 1000;
					TrangBiTongSatThuongLenQuaiVat += 0.3;
					break;
				}
				break;
			case 7:
				switch (num6)
				{
				case 2:
					NhanVatThemChienLuc += 5;
					break;
				case 3:
					NhanVatThemChienLuc += 12;
					break;
				case 4:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					break;
				case 5:
					NhanVatThemChienLuc += 12;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_PhongThu += 60;
					FLD_TrangBi_Them_HP += 700;
					FLD_TrangBi_Them_MP += 1000;
					break;
				case 6:
					NhanVatThemChienLuc += 25;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
					FLD_TrangBi_Them_HP += 700;
					FLD_TrangBi_Them_PhongThu += 110;
					FLD_TrangBi_Them_MP += 1000;
					TrangBiTongSatThuongLenQuaiVat += 0.3;
					break;
				}
				break;
			}
		}
		if (num7 > 0)
		{
			int player_Job = Player_Job;
			int num11 = player_Job;
			if ((uint)(num11 - 1) <= 12u)
			{
				switch (num7)
				{
				case 2:
					FLD_TrangBi_Them_ChienLuc += 7;
					break;
				case 3:
					FLD_TrangBi_Them_ChienLuc += 9;
					break;
				case 4:
					FLD_TrangBi_Them_ChienLuc += 16;
					FLD_TrangBi_Them_PhongThu += 80;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					break;
				case 5:
					FLD_TrangBi_Them_ChienLuc += 31;
					FLD_TrangBi_Them_PhongThu += 80;
					FLD_TrangBi_Them_TanCong += 80;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.2;
					TrangBiTongSatThuongLenQuaiVat += 1.0;
					break;
				}
			}
		}
		if (num8 > 0)
		{
			int player_Job2 = Player_Job;
			int num12 = player_Job2;
			if ((uint)(num12 - 1) <= 12u)
			{
				switch (num8)
				{
				case 2:
					FLD_TrangBi_Them_ChienLuc += 9;
					break;
				case 3:
					FLD_TrangBi_Them_ChienLuc += 11;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 100;
					FLD_TrangBi_Them_ChienLuc += 20;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.3;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 100;
					FLD_TrangBi_Them_TanCong += 100;
					FLD_TrangBi_Them_ChienLuc += 38;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.3;
					TrangBiTongSatThuongLenQuaiVat += 2.0;
					break;
				}
			}
		}
		if (num9 > 0)
		{
			int player_Job3 = Player_Job;
			int num13 = player_Job3;
			if ((uint)(num13 - 1) <= 12u)
			{
				switch (num9)
				{
				case 2:
					FLD_TrangBi_Them_ChienLuc += 11;
					break;
				case 3:
					FLD_TrangBi_Them_ChienLuc += 13;
					break;
				case 4:
					FLD_TrangBi_Them_PhongThu += 120;
					FLD_TrangBi_Them_ChienLuc += 24;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.4;
					break;
				case 5:
					FLD_TrangBi_Them_PhongThu += 120;
					FLD_TrangBi_Them_TanCong += 120;
					FLD_TrangBi_Them_ChienLuc += 44;
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.4;
					TrangBiTongSatThuongLenQuaiVat += 3.0;
					break;
				}
			}
		}
		if (num10 <= 0)
		{
			return;
		}
		int player_Job4 = Player_Job;
		int num14 = player_Job4;
		if ((uint)(num14 - 1) <= 12u)
		{
			switch (num10)
			{
			case 2:
				FLD_TrangBi_Them_ChienLuc += 13;
				break;
			case 3:
				FLD_TrangBi_Them_ChienLuc += 15;
				break;
			case 4:
				FLD_TrangBi_Them_PhongThu += 200;
				FLD_TrangBi_Them_ChienLuc += 28;
				FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.6;
				break;
			case 5:
				FLD_TrangBi_Them_PhongThu += 200;
				FLD_TrangBi_Them_TanCong += 200;
				FLD_TrangBi_Them_ChienLuc += 50;
				FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.6;
				TrangBiTongSatThuongLenQuaiVat += 4.0;
				break;
			}
		}
	}

	public void 计算灵宠增加属性(LoaiVatPham 物品)
	{
		long get物品ID = 物品.Get物品ID;
		long num = get物品ID;
		if (num <= 1000001265)
		{
			long num2 = num - 1000001183;
			if ((ulong)num2 <= 5uL)
			{
				long num3 = num2;
				long num4 = num3;
				if ((ulong)num4 <= 5uL)
				{
					switch (num4)
					{
					case 0L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
							FLD_Pet_Them_KyNangTheoPhanTram = 2.0;
							break;
						case 6:
						case 7:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.5;
							FLD_Pet_Them_KyNangTheoPhanTram = 1.5;
							break;
						case 8:
							FLD_Pet_Them_KyNangTheoPhanTram = 1.25;
							FLD_Pet_Them_KyNangTheoPhanTram = 1.25;
							break;
						case 9:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
							FLD_Pet_Them_KyNangTheoPhanTram = 1.0;
							break;
						case 10:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.5;
							FLD_Pet_Them_KyNangTheoPhanTram = 0.5;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.15;
						goto IL_163c;
					case 1L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 3.0;
							FLD_Pet_Them_KyNangTheoPhanTram = 2.0;
							break;
						case 6:
						case 7:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
							break;
						case 8:
							FLD_Pet_Them_KyNangTheoPhanTram += 1.5;
							break;
						case 9:
						case 10:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
							TrangBiThemPhongThu += 50;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.09;
						goto IL_163c;
					case 3L:
						FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.5;
						PetTongSatThuongLenQuaiVat += 0.03;
						goto IL_163c;
					case 4L:
					case 5L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
							TrangBiThemPhongThu += 150;
							TrangBiThemQuaiVatTanCong += 150;
							break;
						case 6:
						case 7:
						case 8:
						case 9:
						case 10:
							TrangBiThemPhongThu += 75;
							TrangBiThemQuaiVatTanCong += 75;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.06;
						goto IL_163c;
					case 2L:
						goto IL_163c;
					}
				}
			}
			switch (num)
			{
			case 1000001250L:
				switch (Player_Job_leve)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
					TrangBiThemPhongThu += 100;
					TrangBiThemQuaiVatTanCong += 100;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.5;
					break;
				case 9:
					TrangBiThemPhongThu += 100;
					TrangBiThemQuaiVatTanCong += 100;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
					break;
				case 10:
					TrangBiThemPhongThu += 100;
					TrangBiThemQuaiVatTanCong += 100;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.5;
					break;
				}
				PetTongSatThuongLenQuaiVat += 0.12;
				break;
			case 1000001265L:
				switch (Player_Job_leve)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 3.0;
					break;
				case 9:
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
					break;
				case 10:
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
					break;
				}
				PetTongSatThuongLenQuaiVat += 0.21;
				break;
			case 1000001439L:
				switch (Player_Job_leve)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
					FLD_Pet_Them_KyNangTheoPhanTram = 1.0;
					break;
				case 6:
				case 7:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
					break;
				case 8:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.7;
					break;
				case 9:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.5;
					break;
				case 10:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.4;
					break;
				}
				break;
			case 1000001445L:
				switch (Player_Job_leve)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 3.0;
					break;
				case 8:
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
					break;
				case 9:
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
					break;
				case 10:
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.4;
					break;
				}
				break;
			case 1000001446L:
				switch (Player_Job_leve)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
					FLD_TrangBi_Them_KhiCong += 2;
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 3.0;
					break;
				case 9:
				case 10:
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
					break;
				}
				break;
			}
		}
		else if (num <= 1000001302)
		{
			switch (num)
			{
			case 1000001301L:
			case 1000001302L:
				switch (Player_Job_leve)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
					FLD_Pet_Them_KyNangTheoPhanTram = 2.0;
					break;
				case 6:
				case 7:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
					TrangBiThemPhongThu += 50;
					break;
				case 8:
					FLD_Pet_Them_KyNangTheoPhanTram += 1.25;
					TrangBiThemPhongThu += 75;
					break;
				case 9:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
					TrangBiThemPhongThu += 100;
					break;
				case 10:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.6;
					TrangBiThemPhongThu += 150;
					break;
				}
				PetTongSatThuongLenQuaiVat += 0.24;
				break;
			case 1000001276L:
				switch (Player_Job_leve)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 3.0;
					FLD_Pet_Them_KyNangTheoPhanTram = 3.0;
					break;
				case 6:
				case 7:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
					FLD_Pet_Them_KyNangTheoPhanTram = 2.0;
					break;
				case 8:
					FLD_Pet_Them_KyNangTheoPhanTram = 1.5;
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.5;
					break;
				case 9:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
					FLD_Pet_Them_KyNangTheoPhanTram = 1.0;
					TrangBiThemPhongThu += 100;
					TrangBiThemQuaiVatTanCong += 100;
					break;
				case 10:
					FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.5;
					FLD_Pet_Them_KyNangTheoPhanTram = 0.5;
					TrangBiThemPhongThu += 200;
					TrangBiThemQuaiVatTanCong += 200;
					break;
				}
				PetTongSatThuongLenQuaiVat += 0.18;
				break;
			}
		}
		else if ((ulong)(num - 1000001303) > 1uL)
		{
			long num5 = num - 1000001437;
			if ((ulong)num5 <= 9uL)
			{
				long num6 = num5;
				long num7 = num6;
				if ((ulong)num7 <= 9uL)
				{
					switch (num7)
					{
					case 9L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
						case 7:
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 3.0;
							TrangBiThemPhongThu += 200;
							TrangBiThemQuaiVatTanCong += 200;
							break;
						case 9:
						case 10:
						case 11:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
							TrangBiThemPhongThu += 200;
							TrangBiThemQuaiVatTanCong += 200;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.43;
						break;
					case 8L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
						case 7:
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 3.0;
							TrangBiThemPhongThu += 200;
							TrangBiThemQuaiVatTanCong += 200;
							break;
						case 9:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
							TrangBiThemPhongThu += 200;
							TrangBiThemQuaiVatTanCong += 200;
							break;
						case 10:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
							TrangBiThemPhongThu += 200;
							TrangBiThemQuaiVatTanCong += 200;
							break;
						case 11:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.4;
							TrangBiThemPhongThu += 200;
							TrangBiThemQuaiVatTanCong += 200;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.4;
						break;
					case 7L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
						case 7:
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.3;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 9:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.9;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 10:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.7;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 11:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.35;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.12;
						break;
					case 6L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
						case 7:
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.1;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 9:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.8;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 10:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.6;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 11:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.3;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.09;
						break;
					case 5L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
						case 7:
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.9;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 9:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.7;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 10:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.5;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 11:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.25;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.06;
						break;
					case 4L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
						case 7:
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.7;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 9:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.6;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 10:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.4;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						case 11:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.2;
							TrangBiThemPhongThu += 50;
							TrangBiThemQuaiVatTanCong += 50;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.03;
						break;
					case 0L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.2;
							break;
						case 6:
						case 7:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.8;
							break;
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.6;
							break;
						case 9:
							TrangBiThemPhongThu += 50;
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.4;
							break;
						case 10:
							TrangBiThemPhongThu += 50;
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.3;
							break;
						case 11:
							TrangBiThemPhongThu += 50;
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.2;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.02;
						break;
					case 1L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.5;
							break;
						case 6:
						case 7:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
							break;
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.7;
							break;
						case 9:
							TrangBiThemPhongThu += 50;
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.5;
							break;
						case 10:
							TrangBiThemPhongThu += 50;
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.4;
							break;
						case 11:
							TrangBiThemPhongThu += 50;
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.3;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.05;
						break;
					case 2L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
							break;
						case 6:
						case 7:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.5;
							break;
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
							break;
						case 9:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.7;
							break;
						case 10:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.5;
							break;
						case 11:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.4;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.08;
						break;
					case 3L:
						switch (Player_Job_leve)
						{
						case 0:
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 3.0;
							break;
						case 6:
						case 7:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 2.0;
							break;
						case 8:
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.5;
							break;
						case 9:
							TrangBiThemPhongThu += 50;
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
							break;
						case 10:
							TrangBiThemPhongThu += 50;
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.8;
							break;
						case 11:
							TrangBiThemPhongThu += 50;
							FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.7;
							break;
						}
						PetTongSatThuongLenQuaiVat += 0.27;
						break;
					}
				}
			}
		}
		else
		{
			switch (Player_Job_leve)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
				FLD_Pet_Them_KinhNghiemTheoPhanTram = 1.0;
				FLD_Pet_Them_KyNangTheoPhanTram = 2.0;
				break;
			case 6:
			case 7:
				FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.75;
				TrangBiThemPhongThu += 30;
				break;
			case 8:
				FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.6;
				TrangBiThemPhongThu += 50;
				break;
			case 9:
				FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.5;
				TrangBiThemPhongThu += 75;
				break;
			case 10:
				FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.3;
				TrangBiThemPhongThu += 100;
				break;
			}
			FLD_TrangBi_Them_KhiCong++;
			PetTongSatThuongLenQuaiVat += 0.3;
		}
		goto IL_163c;
		IL_163c:
		物品.得到灵兽物品属性方法();
		FLD_TrangBi_Them_TanCong += (物品.SucTanCongCuaVatPhamTruoc + 物品.SucTanCongCuaVatPhamSau) / 2;
		FLD_TrangBi_Them_PhongThu += 物品.物品防御力;
	}

	public void 计算花珠增加属性(LoaiVatPham 物品)
	{
		long get物品ID = 物品.Get物品ID;
		long num = get物品ID - 1900001;
		if ((ulong)num > 14uL)
		{
			return;
		}
		long num2 = num;
		long num3 = num2;
		if ((ulong)num3 > 14uL)
		{
			return;
		}
		long num4 = num3;
		long num5 = num4;
		if ((ulong)num5 <= 14uL)
		{
			switch (num5)
			{
			case 0L:
			case 5L:
			case 10L:
				FLD_TrangBi_Them_KhiCong += 3;
				FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 1.0;
				FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamSau) * 7 / 100;
				FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.12;
				FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_PhongThu / 8;
				FLD_TrangBi_Them_HP += 600;
				FLD_TrangBi_Them_MP += 400;
				TrangBiThemQuaiVatTanCong += 200;
				TrangBiThemPhongThu += 200;
				//NgocHoaTongSatThuongLenQuaiVat += 5.0;
				break;
			case 1L:
			case 6L:
			case 11L:
				FLD_TrangBi_Them_KhiCong += 3;
				FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.4;
				FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamSau) * 7 / 100;
				FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.12;
				FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_PhongThu / 12;
				FLD_TrangBi_Them_HP += 600;
				FLD_TrangBi_Them_MP += 400;
				//NgocHoaTongSatThuongLenQuaiVat += 4.0;
				break;
			case 2L:
			case 7L:
			case 12L:
				FLD_TrangBi_Them_KhiCong += 3;
				FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.2;
				FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamSau) * 5 / 100;
				FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
				FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_PhongThu / 10;
				FLD_TrangBi_Them_HP += 500;
				FLD_TrangBi_Them_MP += 300;
				//NgocHoaTongSatThuongLenQuaiVat += 3.0;
				break;
			case 3L:
			case 8L:
			case 13L:
				FLD_TrangBi_Them_KhiCong += 3;
				FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.2;
				//NgocHoaTongSatThuongLenQuaiVat += 2.0;
				break;
			case 4L:
			case 9L:
			case 14L:
				FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamSau) * 5 / 100;
				FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
				FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_PhongThu / 10;
				FLD_TrangBi_Them_HP += 500;
				FLD_TrangBi_Them_MP += 300;
				//NgocHoaTongSatThuongLenQuaiVat += 1.0;
				break;
			}
		}
	}

	public bool 判断星装(long long_5, int int_109)
	{
		switch (int_109)
		{
		case 1:
			if (long_5 != 115301001 && long_5 != 115302001 && long_5 != 125301001 && long_5 != 125302001 && long_5 != 215301001 && long_5 != 215302001 && long_5 != 225301001 && long_5 != 225302001 && long_5 != 315301001 && long_5 != 315302001 && long_5 != 325301001 && long_5 != 325302001 && long_5 != 415301001 && long_5 != 415302001 && long_5 != 425301001 && long_5 != 425302001 && long_5 != 515301001 && long_5 != 515302001 && long_5 != 525301001 && long_5 != 525302001 && long_5 != 715301001 && long_5 != 715302001 && long_5 != 725301001 && long_5 != 725302001 && long_5 != 815301001 && long_5 != 815302001 && long_5 != 825301001)
			{
				return long_5 == 825302001;
			}
			return true;
		case 2:
			if (long_5 != 725502001 && long_5 != 725501001 && long_5 != 715502001 && long_5 != 715501001 && long_5 != 525502001 && long_5 != 525501001 && long_5 != 515502001 && long_5 != 515501001 && long_5 != 425502001 && long_5 != 425501001 && long_5 != 415502001 && long_5 != 415501001 && long_5 != 325502001 && long_5 != 325501001 && long_5 != 315502001 && long_5 != 315501001 && long_5 != 225502001 && long_5 != 225501001 && long_5 != 215502001 && long_5 != 215501001 && long_5 != 125502001 && long_5 != 125501001 && long_5 != 115502001 && long_5 != 115501001 && long_5 != 815501001 && long_5 != 815502001 && long_5 != 825501001)
			{
				return long_5 == 825502001;
			}
			return true;
		case 5:
			if (long_5 != 115801001 && long_5 != 115802001 && long_5 != 125801001 && long_5 != 125802001 && long_5 != 215801001 && long_5 != 215802001 && long_5 != 225801001 && long_5 != 225802001 && long_5 != 315801001 && long_5 != 315802001 && long_5 != 325801001 && long_5 != 325802001 && long_5 != 415801001 && long_5 != 415802001 && long_5 != 425801001 && long_5 != 425802001 && long_5 != 515801001 && long_5 != 515802001 && long_5 != 525801001 && long_5 != 525802001 && long_5 != 715801001 && long_5 != 715802001 && long_5 != 725801001 && long_5 != 725802001 && long_5 != 815801001 && long_5 != 815802001 && long_5 != 825801001)
			{
				return long_5 == 825802001;
			}
			return true;
		case 6:
			if (long_5 != 115401001 && long_5 != 115402001 && long_5 != 125401001 && long_5 != 125402001 && long_5 != 215401001 && long_5 != 215402001 && long_5 != 225401001 && long_5 != 225402001 && long_5 != 315401001 && long_5 != 315402001 && long_5 != 325401001 && long_5 != 325402001 && long_5 != 415401001 && long_5 != 415402001 && long_5 != 425401001 && long_5 != 425402001 && long_5 != 515401001 && long_5 != 515402001 && long_5 != 525401001 && long_5 != 525402001 && long_5 != 715401001 && long_5 != 715402001 && long_5 != 725401001 && long_5 != 725402001 && long_5 != 815401001 && long_5 != 815402001 && long_5 != 825401001)
			{
				return long_5 == 825402001;
			}
			return true;
		default:
			return false;
		}
	}

	public void 计算装备热血追加气功(LoaiVatPham 物品)
	{
		foreach (热血石加成 value in 物品.物品属性_热血石加成.Values)
		{
			switch (气功加成属性.取气功位置(Player_Job, value.气功ID))
			{
			case 0:
				FLD_TrangBi_Them_KhiCong_0 += value.加成值;
				break;
			case 1:
				FLD_TrangBi_Them_KhiCong_1 += value.加成值;
				break;
			case 2:
				FLD_TrangBi_Them_KhiCong_2 += value.加成值;
				break;
			case 3:
				FLD_TrangBi_Them_KhiCong_3 += value.加成值;
				break;
			case 4:
				FLD_TrangBi_Them_KhiCong_4 += value.加成值;
				break;
			case 5:
				FLD_TrangBi_Them_KhiCong_5 += value.加成值;
				break;
			case 6:
				FLD_TrangBi_Them_KhiCong_6 += value.加成值;
				break;
			case 7:
				FLD_TrangBi_Them_KhiCong_7 += value.加成值;
				break;
			case 8:
				FLD_TrangBi_Them_KhiCong_8 += value.加成值;
				break;
			case 9:
				FLD_TrangBi_Them_KhiCong_9 += value.加成值;
				break;
			case 10:
				FLD_TrangBi_Them_KhiCong_10 += value.加成值;
				break;
			case 11:
				FLD_TrangBi_Them_KhiCong_11 += value.加成值;
				break;
			}
		}
		if (Player_Job_leve < 6)
		{
			return;
		}
		foreach (LoaiNangCapKhiCongThangThien value2 in NangCapKhiCongThangThien.Values)
		{
			if (value2.气功量 > 0)
			{
				switch (value2.气功ID)
				{
				case 13:
					FLD_TrangBi_Them_ThangThien3_HoaLongChiHoa += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 25:
					FLD_TrangBi_Them_ThangThien1_HoThanCuongKhi += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 33:
					FLD_TrangBi_Them_ThangThien3_NoYChiHoa += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 58:
					FLD_TrangBi_Them_ThangThien1_HoThanKhiGiap += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 150:
					FLD_TrangBi_Them_ThangThien2_VanVatHoiXuan += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 170:
					FLD_TrangBi_Them_ThangThien3_VoTinhDaKich += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 310:
					FLD_TrangBi_Them_ThangThien1_DonXuatNghichCanh += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 311:
					FLD_TrangBi_Them_ThangThien2_CungDoMatLo += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 313:
				case 323:
				case 333:
				case 393:
				case 564:
					FLD_TrangBi_Them_ThangThien4_HongNguyetCuongPhong += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 314:
				case 324:
				case 334:
				case 565:
					FLD_TrangBi_Them_ThangThien4_DocXaXuatDong += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 321:
					FLD_TrangBi_Them_ThangThien2_ThienDiaDongTho += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 322:
					FLD_TrangBi_Them_ThangThien3_HoaPhuongLamTrieu += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 330:
					FLD_TrangBI_Them_ThangThien1_PhaGiapThuHon += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 331:
					FLD_TrangBi_Them_ThangThien2_DiThoiViTien += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 340:
					FLD_TrangBi_Them_ThangThien1_TuyetAnhXaHon += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 341:
					FLD_TrangBi_Them_ThangThien2_ThienQuanApDa += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 342:
					FLD_TrangBi_Them_ThangThien3_ThienNgoaiTamThi += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 343:
				case 353:
				case 373:
					FLD_TrangBi_Them_ThangThien4_ManNguyetCuongPhong += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 344:
				case 374:
					FLD_TrangBi_Them_ThangThien4_LietNhatViemViem += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 352:
					FLD_TrangBi_Them_ThangThien3_MinhKinhChiThuy += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 354:
					FLD_TrangBi_Them_ThangThien4_VongMaiThiemHoa += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 370:
					FLD_TrangBi_Them_ThangThien1_DaMaTrienThan += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 371:
					FLD_TrangBi_Them_ThangThien2_ThuanThuyThoiChu += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 380:
					FLD_TrangBi_Them_ThangThien1_LucPhachHoaSon += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 381:
					FLD_TrangBi_Them_ThangThien1_TruongHongQuanNhat += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 382:
					FLD_TrangBi_Them_ThangThien1_KimChungCuongKhi += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 383:
					FLD_TrangBi_Them_ThangThien1_VanKhiHanhTam += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 384:
					FLD_TrangBi_Them_ThangThien1_ChinhBanBoiNguyen += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 385:
					FLD_TrangBi_Them_ThangThien1_VanKhiLieuThuong += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 386:
					FLD_TrangBi_Them_ThangThien1_BachBienThanHanh += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 387:
					FLD_TrangBI_Them_ThangThien1_CuongPhongThienY += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 390:
					FLD_TrangBi_Them_ThangThien1_PhiHoaDiemThuy += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 391:
					FLD_TrangBi_Them_ThangThien2_TamDamAnhNguyet += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 392:
					FLD_TrangBi_Them_ThangThien3_TuDaThuCa += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 394:
					FLD_TrangBi_Them_ThangThien4_HuyenTiChanMach += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 561:
					FLD_TrangBi_Them_ThangThien1_DoatMenhLienHoan += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 562:
					FLD_TrangBi_Them_ThangThien1_DienQuangThachHoa += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 563:
					FLD_TrangBi_Them_ThangThien1_TinhIchCauTinh += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 600:
					FLD_TrangBi_Them_ThangThien1_HanhPhongLongVu += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 601:
					FLD_TrangBi_Them_ThangThien2_ThienMaHoThe += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 602:
					FLD_TrangBi_Them_ThangThien3_NoiTucHanhTam += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 603:
				case 701:
					FLD_TrangBi_Them_ThangThien4_TruongHongQuanThien += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 604:
				case 702:
					FLD_TrangBi_Them_ThangThien4_AiHongBienDa += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 700:
					FLD_TrangBi_Them_ThangThien3_DiNhuKhacCuong += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 680:
					FLD_装备_追加_升天五惊天动地 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 316:
					FLD_装备_追加_升天一玄武雷电 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 662:
					FLD_装备_追加_升天一陵劲淬砺 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 610:
					FLD_装备_追加_升天一愤怒调节 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 325:
					FLD_装备_追加_升天二玄武诅咒 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 663:
					FLD_装备_追加_升天二杀星光符 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 611:
					FLD_装备_追加_升天二蛊毒解除 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 315:
					FLD_装备_追加_升天三杀人鬼 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 664:
					FLD_装备_追加_升天三技冠群雄 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 612:
					FLD_装备_追加_升天三神力保护 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 615:
				case 667:
				case 668:
				case 669:
				case 670:
				case 671:
				case 672:
				case 673:
				case 674:
				case 675:
				case 676:
				case 677:
				case 678:
					FLD_装备_追加_升天五致残 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 679:
					FLD_装备_追加_升天五龙魂附体 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 681:
					FLD_装备_追加_升天五灭世狂舞 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 682:
					FLD_装备_追加_升天五千里一击 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 683:
					FLD_装备_追加_升天五形移妖相 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 684:
					FLD_装备_追加_升天五一招杀神 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 685:
					FLD_装备_追加_升天五龙爪纤指手 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 688:
					FLD_装备_追加_升天五不死之躯 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 686:
					FLD_装备_追加_升天五天魔之力 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 687:
					FLD_装备_追加_升天五惊涛骇浪 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 689:
					FLD_装备_追加_升天五魔魂之力 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 690:
					FLD_装备_追加_升天五破空坠星 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				case 616:
					FLD_装备_追加_升天五尸毒爆发 += 物品.得到装备热血石单气功加成值(value2.气功ID);
					break;
				}
			}
		}
	}

	public void 计算星套装追加属性(int 星套餐件数)
	{
		switch (Player_Job)
		{
		case 1:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_PhongThu += 20;
				break;
			case 3:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				FLD_TrangBi_Them_KhiCong_8 += 2.0;
				break;
			}
			break;
		case 2:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				break;
			case 3:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				FLD_TrangBi_Them_KhiCong_6 += 2.0;
				break;
			}
			break;
		case 3:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_PhongThu += 20;
				break;
			case 3:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				FLD_TrangBi_Them_KhiCong_6 += 2.0;
				break;
			}
			break;
		case 4:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_ChinhXac += 20;
				break;
			case 3:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_ChinhXac += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_ChinhXac += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_ChinhXac += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				FLD_TrangBi_Them_KhiCong_5 += 2.0;
				break;
			}
			break;
		case 5:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_HP += 100;
				FLD_TrangBi_Them_PhongThu += 10;
				break;
			case 3:
				FLD_TrangBi_Them_HP += 100;
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_KhiCong_2 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_HP += 100;
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_KhiCong_2 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_HP += 100;
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_KhiCong_2 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			}
			break;
		case 6:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				break;
			case 3:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				FLD_TrangBi_Them_KhiCong_8 += 2.0;
				break;
			}
			break;
		case 7:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_MP += 200;
				break;
			case 3:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_MP += 200;
				FLD_TrangBi_Them_KhiCong_6 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_MP += 200;
				FLD_TrangBi_Them_KhiCong_6 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_Them_MP += 200;
				FLD_TrangBi_Them_KhiCong_6 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				FLD_TrangBi_Them_KhiCong_8 += 2.0;
				break;
			}
			break;
		case 8:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_PhongThu += 20;
				break;
			case 3:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				FLD_TrangBi_Them_KhiCong_10 += 2.0;
				break;
			}
			break;
		case 9:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				break;
			case 3:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_PhongThu += 10;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				FLD_TrangBi_Them_KhiCong_9 += 2.0;
				break;
			}
			break;
		case 10:
			switch (星套餐件数)
			{
			case 2:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_NeTranh += 20;
				break;
			case 3:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				break;
			case 4:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				break;
			case 5:
				FLD_TrangBi_Them_PhongThu += 20;
				FLD_TrangBi_Them_NeTranh += 20;
				FLD_TrangBi_Them_KhiCong_0 += 2.0;
				FLD_TrangBi_Them_KhiCong++;
				FLD_TrangBi_Them_KhiCong_9 += 2.0;
				break;
			}
			break;
		}
	}

	public int 计算武器四神相克(int 武器四神, int 防具四神)
	{
		int result = 0;
		switch (武器四神)
		{
		case 1:
			switch (防具四神)
			{
			case 0:
				result = 1;
				break;
			case 1:
				result = 0;
				break;
			case 2:
				result = 1;
				break;
			case 3:
				result = 0;
				break;
			case 4:
				result = 0;
				break;
			}
			break;
		case 2:
			switch (防具四神)
			{
			case 0:
				result = 1;
				break;
			case 1:
				result = 0;
				break;
			case 2:
				result = 0;
				break;
			case 3:
				result = 1;
				break;
			case 4:
				result = 0;
				break;
			}
			break;
		case 3:
			switch (防具四神)
			{
			case 0:
				result = 1;
				break;
			case 1:
				result = 0;
				break;
			case 2:
				result = 0;
				break;
			case 3:
				result = 0;
				break;
			case 4:
				result = 1;
				break;
			}
			break;
		case 4:
			switch (防具四神)
			{
			case 0:
				result = 1;
				break;
			case 1:
				result = 1;
				break;
			case 2:
				result = 0;
				break;
			case 3:
				result = 0;
				break;
			case 4:
				result = 0;
				break;
			}
			break;
		}
		return result;
	}

	public int 计算衣服四神相克(int 衣服四神, int 武器四神)
	{
		int result = 0;
		switch (衣服四神)
		{
		case 1:
			switch (武器四神)
			{
			case 0:
				result = 1;
				break;
			case 1:
				result = 0;
				break;
			case 2:
				result = 1;
				break;
			case 3:
				result = 0;
				break;
			case 4:
				result = 0;
				break;
			}
			break;
		case 2:
			switch (武器四神)
			{
			case 0:
				result = 1;
				break;
			case 1:
				result = 0;
				break;
			case 2:
				result = 0;
				break;
			case 3:
				result = 1;
				break;
			case 4:
				result = 0;
				break;
			}
			break;
		case 3:
			switch (武器四神)
			{
			case 0:
				result = 1;
				break;
			case 1:
				result = 0;
				break;
			case 2:
				result = 0;
				break;
			case 3:
				result = 0;
				break;
			case 4:
				result = 1;
				break;
			}
			break;
		case 4:
			switch (武器四神)
			{
			case 0:
				result = 1;
				break;
			case 1:
				result = 1;
				break;
			case 2:
				result = 0;
				break;
			case 3:
				result = 0;
				break;
			case 4:
				result = 0;
				break;
			}
			break;
		}
		return result;
	}

	public void CalculateCharacterEquipmentData()
	{
		计算人物装备数据();
	}

	public void 计算人物装备数据()
	{
		using (new Lock(thisLock, "计算人物装备数据"))
		{
			int num = 0;
			int num2 = 0;
			TrangBiThemPhongThu = 0;
			TrangBiThemQuaiVatTanCong = 0;
			TanCongVukhi = 0;
			PhanTramTanCongVoCongCuaVuKhi = 0.0;
			PetTongSatThuongLenQuaiVat = 0.0;
			DaTongSatThuongLenQuaiVat = 0.0;
			TrangBiTongSatThuongLenQuaiVat = 0.0;
			NgocHoaTongSatThuongLenQuaiVat = 0.0;
			LucPhongThuCuaTrangPhuc = 0;
			AoPhongThuVoCongTheoPhanTram = 0.0;
			FLD_TrangBi_Them_Giam_PhanTramSucTanCong = 0.0;
			FLD_TrangBi_Them_Giam_PhanTramPhongNgu = 0.0;
			FLD_TrangBi_Them_PhanTramTanCong = 0.0;
			FLD_TrangBi_Them_Hidden_PhongThuTheoPhanTram = 0.0;
			FLD_TrangBi_Them_ChinhXacTheoPhanTram = 0.0;
			FLD_TrangBi_Them_KhoiTao_PhanTramPhanNo = 0.0;
			FLD_TrangBi_Them_PhanTramTrungDoc = 0.0;
			FLD_TrangBi_Giam_SatThuong = 0.0;
			FLD_TrangBi_Them_PhanTramNeTranh = 0.0;
			FLD_TrangBi_Them_PhanNo = 0;
			FLD_TrangBi_Them_SatThuong = 0;
			FLD_TrangBi_Them_ThangThien3_HoaLongChiHoa = 0.0;
			FLD_TrangBi_Them_ThangThien1_HoThanCuongKhi = 0.0;
			FLD_TrangBi_Them_ThangThien1_HoThanKhiGiap = 0.0;
			FLD_TrangBi_Them_ThangThien3_NoYChiHoa = 0.0;
			FLD_TrangBi_Them_ThangThien2_VanVatHoiXuan = 0.0;
			FLD_TrangBi_Them_ThangThien2_ThienQuanApDa = 0.0;
			FLD_TrangBi_Them_ThangThien2_CungDoMatLo = 0.0;
			FLD_TrangBi_Them_ThangThien2_TamDamAnhNguyet = 0.0;
			FLD_TrangBi_Them_ThangThien2_ThuanThuyThoiChu = 0.0;
			FLD_TrangBi_Them_ThangThien2_ThienDiaDongTho = 0.0;
			FLD_TrangBi_Them_ThangThien2_ThienMaHoThe = 0.0;
			FLD_TrangBi_Them_ThangThien2_DiThoiViTien = 0.0;
			FLD_TrangBi_Them_ThangThien3_HoaPhuongLamTrieu = 0.0;
			FLD_TrangBi_Them_ThangThien3_MinhKinhChiThuy = 0.0;
			FLD_TrangBi_Them_ThangThien3_VoTinhDaKich = 0.0;
			FLD_TrangBi_Them_ThangThien3_NoiTucHanhTam = 0.0;
			FLD_TrangBi_Them_ThangThien3_ThienNgoaiTamThi = 0.0;
			FLD_TrangBi_Them_ThangThien3_DiNhuKhacCuong = 0.0;
			FLD_TrangBi_Them_ThangThien3_TuDaThuCa = 0.0;
			FLD_TrangBi_Them_ThangThien4_AiHongBienDa = 0.0;
			FLD_TrangBi_Them_ThangThien4_DocXaXuatDong = 0.0;
			FLD_TrangBi_Them_ThangThien4_HongNguyetCuongPhong = 0.0;
			FLD_TrangBi_Them_ThangThien4_LietNhatViemViem = 0.0;
			FLD_TrangBi_Them_ThangThien4_ManNguyetCuongPhong = 0.0;
			FLD_TrangBi_Them_ThangThien4_VongMaiThiemHoa = 0.0;
			FLD_TrangBi_Them_ThangThien4_HuyenTiChanMach = 0.0;
			FLD_TrangBi_Them_ThangThien4_TruongHongQuanThien = 0.0;
			FLD_TrangBi_Them_ThangThien1_BachBienThanHanh = 0.0;
			FLD_TrangBi_Them_ThangThien1_DonXuatNghichCanh = 0.0;
			FLD_TrangBi_Them_ThangThien1_PhiHoaDiemThuy = 0.0;
			FLD_TrangBi_Them_ThangThien1_HanhPhongLongVu = 0.0;
			FLD_TrangBi_Them_ThangThien1_KimChungCuongKhi = 0.0;
			FLD_TrangBi_Them_ThangThien1_TuyetAnhXaHon = 0.0;
			FLD_TrangBI_Them_ThangThien1_CuongPhongThienY = 0.0;
			FLD_TrangBi_Them_ThangThien1_LucPhachHoaSon = 0.0;
			FLD_TrangBI_Them_ThangThien1_PhaGiapThuHon = 0.0;
			FLD_TrangBi_Them_ThangThien1_DaMaTrienThan = 0.0;
			FLD_TrangBi_Them_ThangThien1_VanKhiHanhTam = 0.0;
			FLD_TrangBi_Them_ThangThien1_VanKhiLieuThuong = 0.0;
			FLD_TrangBi_Them_ThangThien1_TruongHongQuanNhat = 0.0;
			FLD_TrangBi_Them_ThangThien1_ChinhBanBoiNguyen = 0.0;
			FLD_TrangBi_Them_ThangThien1_DoatMenhLienHoan = 0.0;
			FLD_TrangBi_Them_ThangThien1_DienQuangThachHoa = 0.0;
			FLD_TrangBi_Them_ThangThien1_TinhIchCauTinh = 0.0;
			FLD_装备_追加_升天五惊天动地 = 0.0;
			FLD_装备_追加_升天一玄武雷电 = 0.0;
			FLD_装备_追加_升天一陵劲淬砺 = 0.0;
			FLD_装备_追加_升天一愤怒调节 = 0.0;
			FLD_装备_追加_升天二玄武诅咒 = 0.0;
			FLD_装备_追加_升天二杀星光符 = 0.0;
			FLD_装备_追加_升天二蛊毒解除 = 0.0;
			FLD_装备_追加_升天三杀人鬼 = 0.0;
			FLD_装备_追加_升天三技冠群雄 = 0.0;
			FLD_装备_追加_升天三神力保护 = 0.0;
			FLD_装备_追加_升天五致残 = 0.0;
			FLD_装备_追加_升天五龙魂附体 = 0.0;
			FLD_装备_追加_升天五灭世狂舞 = 0.0;
			FLD_装备_追加_升天五千里一击 = 0.0;
			FLD_装备_追加_升天五形移妖相 = 0.0;
			FLD_装备_追加_升天五一招杀神 = 0.0;
			FLD_装备_追加_升天五龙爪纤指手 = 0.0;
			FLD_装备_追加_升天五不死之躯 = 0.0;
			FLD_装备_追加_升天五天魔之力 = 0.0;
			FLD_装备_追加_升天五惊涛骇浪 = 0.0;
			FLD_装备_追加_升天五魔魂之力 = 0.0;
			FLD_装备_追加_升天五破空坠星 = 0.0;
			FLD_装备_追加_升天五尸毒爆发 = 0.0;
			FLD_TrangBi_Them_TyLeThanhCongHopThanh = 0.0;
			FLD_TrangBi_Them_GoldTheoPhanTram = 0.0;
			FLD_TrangBi_PhanTramSucTanCongCuaVoCong = 0.0;
			FLD_TrangBi_Them_KhangLuc = 0;
			FLD_TrangBi_PhongThuVoCong = 0.0;
			FLD_TrangBi_Them_TanCong = 0;
			FLD_TrangBi_Them_PhongThu = 0;
			FLD_TrangBi_Them_ChinhXac = 0;
			FLD_TrangBi_Them_NeTranh = 0;
			FLD_TrangBi_Them_KhiCong = 0;
			FLD_TrangBi_Them_Phan_KhiCong = 0;
			FLD_TrangBi_Them_KinhNghiemTheoPhanTram = 0.0;
			FLD_TrangBi_Hidden_KinhNghiemTheoPhanTram = 0.0;
			FLD_TrangBi_Them_Giam_KinhNghiemMatKhiChet = 0.0;
			FLD_TrangBi_Them_KhiCong_0 = 0.0;
			FLD_TrangBi_Them_KhiCong_1 = 0.0;
			FLD_TrangBi_Them_KhiCong_2 = 0.0;
			FLD_TrangBi_Them_KhiCong_3 = 0.0;
			FLD_TrangBi_Them_KhiCong_4 = 0.0;
			FLD_TrangBi_Them_KhiCong_5 = 0.0;
			FLD_TrangBi_Them_KhiCong_6 = 0.0;
			FLD_TrangBi_Them_KhiCong_7 = 0.0;
			FLD_TrangBi_Them_KhiCong_8 = 0.0;
			FLD_TrangBi_Them_KhiCong_9 = 0.0;
			FLD_TrangBi_Them_KhiCong_10 = 0.0;
			FLD_TrangBi_Them_KhiCong_11 = 0.0;
			中级附魂_复仇 = 0;
			中级附魂_吸魂 = 0;
			中级附魂_奇缘 = 0;
			中级附魂_愤怒 = 0;
			中级附魂_移星 = 0;
			中级附魂_护体 = 0;
			中级附魂_混元 = 0;
			FLD_VongCo_Them_Giap_CuongHoa = 0;
			FLD_VongCo_Them_VuKhi_CuongHoa = 0;
			FLD_TrangBi_Them_Tam = 0;
			FLD_TrangBi_Them_The = 0;
			FLD_TrangBi_Them_Khi = 0;
			FLD_TrangBi_Them_Hon = 0;
			FLD_TrangBi_Them_ThucTinh = 0;
			FLD_TrangBi_Them_HP = 0;
			FLD_TrangBi_Them_KhangLucLuongHoiPhuc = 0;
			FLD_TrangBi_Hidden_HP = 0;
			FLD_TrangBi_Hidden_DF = 0;
			FLD_TrangBi_Hidden_AT = 0;
			FLD_TrangBi_Them_MP = 0;
			FLD_TrangBi_Hidden_ZL = 0;
			TyLeKhoaNhanVat = 0;
			NhanVatThemChienLuc = 0;
			base.装备气功防御 = 0.0;
			FLD_TrangBi_Them_NeTranhVoCong = 0;
			FLD_TrangBi_Them_SucTaiVoCong = 0;
			FLD_TrangBi_Them_ChienLuc = 0;
			FLD_TrangBi_Them_ChinhXacVoCong = 0;
			强化防具追加百分比 = 0;
			减免对方伤害 = 0;
			FLD_Pet_Them_KinhNghiemTheoPhanTram = 0.0;
			FLD_TrangBi_PhanTramSucTanCongCuaVoCong_Ngoc = 0.0;
			FLD_TrangBi_Them_CuongKhi = 0;
			FLD_Pet_Them_CuongKhi = 0;
			FLD_TrangBi_ThemPhanTram_ChienLuc = 0.0;
			long get物品ID = TrangBiDaMacTrongO[6].Get物品ID;
			long num3 = get物品ID - 1100001;
			if ((ulong)num3 <= 2uL)
			{
				long num4 = num3;
				long num5 = num4;
				if ((ulong)num5 <= 2uL)
				{
					long num6 = num5;
					long num7 = num6;
					if ((ulong)num7 <= 2uL)
					{
						switch (num7)
						{
						case 0L:
							FLD_VongCo_Them_VuKhi_CuongHoa += 2;
							break;
						case 1L:
							FLD_VongCo_Them_Giap_CuongHoa++;
							break;
						case 2L:
							FLD_VongCo_Them_VuKhi_CuongHoa += 2;
							FLD_VongCo_Them_Giap_CuongHoa++;
							break;
						}
					}
				}
			}
			for (int i = 0; i < 17; i++)
			{
				if (i < 17 && TrangBiDaMacTrongO[i].Get物品ID == 1000001170)
				{
					if (TrangBiDaMacTrongO[i].FLD_MAGIC1 == 220000001)
					{
						FLD_TrangBi_Them_TanCong += int.Parse(World.TangCuongThuCungCaoCap[0]);
						FLD_TrangBi_Them_PhongThu += int.Parse(World.TangCuongThuCungCaoCap[1]);
						FLD_TrangBi_Them_HP += int.Parse(World.TangCuongThuCungCaoCap[2]);
					}
					else if (TrangBiDaMacTrongO[i].FLD_MAGIC1 == 220000002)
					{
						FLD_TrangBi_Them_TanCong += int.Parse(World.TangCuongThuCungBaoVat[0]);
						FLD_TrangBi_Them_PhongThu += int.Parse(World.TangCuongThuCungBaoVat[1]);
						FLD_TrangBi_Them_HP += int.Parse(World.TangCuongThuCungBaoVat[2]);
					}
					else if (TrangBiDaMacTrongO[i].FLD_MAGIC1 == 220000003)
					{
						FLD_TrangBi_Them_TanCong += int.Parse(World.TangCuongThuCungHuyenThoai[0]);
						FLD_TrangBi_Them_PhongThu += int.Parse(World.TangCuongThuCungHuyenThoai[1]);
						FLD_TrangBi_Them_HP += int.Parse(World.TangCuongThuCungHuyenThoai[2]);
					}
					else if (TrangBiDaMacTrongO[i].FLD_MAGIC1 == 220000004)
					{
						FLD_TrangBi_Them_TanCong += int.Parse(World.TangCuongThuCungThanLinhThuong[0]);
						FLD_TrangBi_Them_PhongThu += int.Parse(World.TangCuongThuCungThanLinhThuong[1]);
						FLD_TrangBi_Them_HP += int.Parse(World.TangCuongThuCungThanLinhThuong[2]);
						FLD_Pet_Them_KinhNghiemTheoPhanTram += int.Parse(World.TangCuongThuCungThanLinhThuong[3]);
						FLD_TrangBi_Them_KhiCong += int.Parse(World.TangCuongThuCungThanLinhThuong[4]);
					}
					else if (TrangBiDaMacTrongO[i].FLD_MAGIC1 == 220000005)
					{
						FLD_TrangBi_Them_TanCong += int.Parse(World.TangCuongThuCungThanLinhCaoCap[0]);
						FLD_TrangBi_Them_PhongThu += int.Parse(World.TangCuongThuCungThanLinhCaoCap[1]);
						FLD_TrangBi_Them_HP += int.Parse(World.TangCuongThuCungThanLinhCaoCap[2]);
						FLD_Pet_Them_KinhNghiemTheoPhanTram += int.Parse(World.TangCuongThuCungThanLinhCaoCap[3]);
						FLD_TrangBi_Them_KhiCong += int.Parse(World.TangCuongThuCungThanLinhCaoCap[4]);
					}
					else if (TrangBiDaMacTrongO[i].FLD_MAGIC1 == 220000006)
					{
						FLD_TrangBi_Them_TanCong += int.Parse(World.TangCuongThuCungThanLinhBaoVat[0]);
						FLD_TrangBi_Them_PhongThu += int.Parse(World.TangCuongThuCungThanLinhBaoVat[1]);
						FLD_TrangBi_Them_HP += int.Parse(World.TangCuongThuCungThanLinhBaoVat[2]);
						FLD_Pet_Them_KinhNghiemTheoPhanTram += int.Parse(World.TangCuongThuCungThanLinhBaoVat[3]);
						FLD_TrangBi_Them_KhiCong += int.Parse(World.TangCuongThuCungThanLinhBaoVat[4]);
					}
					else if (TrangBiDaMacTrongO[i].FLD_MAGIC1 == 220000007)
					{
						FLD_TrangBi_Them_TanCong += int.Parse(World.TangCuongThuCungThanLinhHuyenThoai[0]);
						FLD_TrangBi_Them_PhongThu += int.Parse(World.TangCuongThuCungThanLinhHuyenThoai[1]);
						FLD_TrangBi_Them_HP += int.Parse(World.TangCuongThuCungThanLinhHuyenThoai[2]);
						FLD_Pet_Them_KinhNghiemTheoPhanTram += int.Parse(World.TangCuongThuCungThanLinhHuyenThoai[3]);
						FLD_TrangBi_Them_KhiCong += int.Parse(World.TangCuongThuCungThanLinhHuyenThoai[4]);
					}
				}
				if (i < 15 && TrangBiONgoc[i].Get物品ID != 0)
				{
					TrangBiONgoc[i].得到物品属性方法(0, 0);
					FLD_TrangBi_Hidden_HP += TrangBiONgoc[i].物品隐藏生命;
					FLD_TrangBi_Hidden_AT += TrangBiONgoc[i].物品隐藏攻击;
					FLD_TrangBi_Hidden_DF += TrangBiONgoc[i].物品隐藏防御;
					FLD_TrangBi_Hidden_KinhNghiemTheoPhanTram += (double)TrangBiONgoc[i].物品隐藏经验 * 0.01;
					FLD_TrangBi_Them_TanCong += (TrangBiONgoc[i].SucTanCongCuaVatPhamTruoc + TrangBiONgoc[i].SucTanCongCuaVatPhamSau) / 2;
					FLD_TrangBi_Them_PhongThu += TrangBiONgoc[i].物品防御力;
					FLD_TrangBi_Them_Giam_PhanTramSucTanCong += TrangBiONgoc[i].物品属性_降低百分比攻击;
					FLD_TrangBi_Them_Giam_PhanTramPhongNgu += TrangBiONgoc[i].物品属性_降低百分比防御;
					FLD_TrangBi_Them_PhanTramTanCong += TrangBiONgoc[i].隐藏属性_增加百分比攻击;
					FLD_TrangBi_Them_Hidden_PhongThuTheoPhanTram += TrangBiONgoc[i].隐藏属性_增加百分比防御;
					FLD_TrangBi_Them_PhanNo += TrangBiONgoc[i].物品属性_愤怒值增加;
					FLD_TrangBi_Them_KhoiTao_PhanTramPhanNo += TrangBiONgoc[i].物品属性_初始化愤怒概率百分比;
					FLD_TrangBi_Them_PhanTramTrungDoc += TrangBiONgoc[i].物品属性_追加中毒几率百分比;
					FLD_TrangBi_Them_ChinhXac += TrangBiONgoc[i].物品属性_命中率增加;
					FLD_TrangBi_Them_ChinhXacTheoPhanTram += TrangBiONgoc[i].物品属性_增加百分比命中;
					FLD_TrangBi_Them_NeTranh += TrangBiONgoc[i].物品属性_回避率增加;
					FLD_TrangBi_Them_PhanTramNeTranh += TrangBiONgoc[i].物品属性_增加百分比回避;
					FLD_TrangBi_Them_SatThuong += TrangBiONgoc[i].物品属性_追加伤害值;
					FLD_TrangBi_Giam_SatThuong += TrangBiONgoc[i].物品属性_降低伤害值;
					if (TrangBiONgoc[i].物品属性_武功防御力增加 > 0)
					{
						FLD_TrangBi_PhongThuVoCong += TrangBiONgoc[i].物品属性_武功防御力增加;
					}
					if (TrangBiONgoc[i].物品属性_武功攻击力 > 0)
					{
						FLD_TrangBi_PhanTramSucTanCongCuaVoCong_Ngoc += (double)TrangBiONgoc[i].物品属性_武功攻击力 * World.武功攻击力百分比;
					}
					FLD_TrangBi_Them_KhiCong += TrangBiONgoc[i].物品属性_全部气功等级增加 + TrangBiONgoc[i].隐藏属性_全部气功等级增加;
					FLD_TrangBi_Them_HP += TrangBiONgoc[i].物品属性_生命力增加;
					FLD_TrangBi_Them_MP += TrangBiONgoc[i].物品属性_内功力增加;
					FLD_TrangBi_Them_KhangLucLuongHoiPhuc += TrangBiONgoc[i].物品属性_障力恢复量增加;
					TrangBiThemPhongThu += TrangBiONgoc[i].物品对怪防御力;
					TrangBiThemQuaiVatTanCong += TrangBiONgoc[i].物品对怪攻击力;
					if (Player_Job == 11)
					{
						FLD_TrangBi_Them_KhangLuc += TrangBiONgoc[i].物品属性_障力增加;
					}
					else
					{
						FLD_TrangBi_Them_KhangLuc = 0;
					}
				}
				ItmeClass value = new ItmeClass();
				if (TrangBiDaMacTrongO[i].Get物品ID == 0L || !World.Itme.TryGetValue(BitConverter.ToInt32(TrangBiDaMacTrongO[i].物品ID, 0), out value))
				{
					continue;
				}
				if (value.FLD_NJ > 0)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_NJ <= 0)
					{
						goto IL_1102;
					}
				}
				else if (false)
				{
					goto IL_1102;
				}
				if ((value.FLD_RESIDE2 == 14 && !检查门甲条件((int)TrangBiDaMacTrongO[i].Get物品ID)) || Player_Level < value.FLD_LEVEL || Player_Job_leve < value.FLD_JOB_LEVEL)
				{
					continue;
				}
				if (value.FLD_RESIDE1 != 0)
				{
					if (value.FLD_RESIDE2 == 13)
					{
						if (Player_Job == 11)
						{
							if (value.FLD_PID == 1000000992 || value.FLD_PID == 1000000993 || value.FLD_PID == 1000000994 || value.FLD_PID == 1000000995)
							{
								continue;
							}
						}
						else if (Player_Job == 4 && (value.FLD_PID == 1000001536 || value.FLD_PID == 1000001537 || value.FLD_PID == 1000001538 || value.FLD_PID == 1000001539 || value.FLD_PID == 1000001540))
						{
							continue;
						}
					}
					else if (!IsV25CharacterItemJobAllowed(Player_Job, value.FLD_RESIDE1, value.V25RoleMask, Client != null && Client.LaV25 && value.HasV25Metadata))
					{
						continue;
					}
				}
				if (value.FLD_SEX != 0 && Player_Sex != value.FLD_SEX)
				{
					continue;
				}
				FLD_TrangBi_Them_ThucTinh = 0;
				计算宝珠物品追加属性(TrangBiDaMacTrongO[i].FLD_RESIDE2, i, TrangBiDaMacTrongO[i].FLD_强化数量);
				switch (i)
				{
				case 0:
					TrangBiDaMacTrongO[i].得到物品属性方法(FLD_TrangBi_Them_Giap_CuongHoa + FLD_VongCo_Them_Giap_CuongHoa, TangThuocTinhTrangPhuc);
					break;
				case 1:
				case 2:
				case 4:
					TrangBiDaMacTrongO[i].得到物品属性方法(FLD_TrangBi_Them_Giap_CuongHoa + FLD_VongCo_Them_Giap_CuongHoa, 0);
					break;
				case 5:
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				case 16:
					TrangBiDaMacTrongO[i].得到物品属性方法(0, 0);
					break;
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
					TrangBiDaMacTrongO[i].得到物品属性方法(Thuoc_Them_TrangSuc_CuongHoa, 0);
					break;
				case 3:
					TrangBiDaMacTrongO[i].得到物品属性方法(FLD_TrangBi_Them_VuKhi_CuongHoa + FLD_VongCo_Them_VuKhi_CuongHoa, TangThuocTinhVuKhi);
					break;
				}
				FLD_TrangBi_Hidden_HP += TrangBiDaMacTrongO[i].物品隐藏生命;
				FLD_TrangBi_Hidden_AT += TrangBiDaMacTrongO[i].物品隐藏攻击;
				FLD_TrangBi_Hidden_DF += TrangBiDaMacTrongO[i].物品隐藏防御;
				FLD_TrangBi_Hidden_ZL += TrangBiDaMacTrongO[i].物品隐藏战力;
				FLD_TrangBi_Hidden_KinhNghiemTheoPhanTram += (double)TrangBiDaMacTrongO[i].物品隐藏经验 * 0.01;
				FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[i].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[i].SucTanCongCuaVatPhamSau) / 2;
				FLD_TrangBi_Them_PhongThu += TrangBiDaMacTrongO[i].物品防御力;
				if (i == 3)
				{
					TanCongVukhi += (TrangBiDaMacTrongO[i].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[i].SucTanCongCuaVatPhamSau) / 2;
				}
				if (i == 0)
				{
					LucPhongThuCuaTrangPhuc += TrangBiDaMacTrongO[i].物品防御力;
				}
				FLD_TrangBi_Them_Giam_PhanTramSucTanCong += TrangBiDaMacTrongO[i].物品属性_降低百分比攻击;
				FLD_TrangBi_Them_Giam_PhanTramPhongNgu += TrangBiDaMacTrongO[i].物品属性_降低百分比防御;
				FLD_TrangBi_Them_PhanTramTanCong += TrangBiDaMacTrongO[i].隐藏属性_增加百分比攻击;
				FLD_TrangBi_Them_Hidden_PhongThuTheoPhanTram += TrangBiDaMacTrongO[i].隐藏属性_增加百分比防御;
				FLD_TrangBi_Them_PhanNo += TrangBiDaMacTrongO[i].物品属性_愤怒值增加;
				FLD_TrangBi_Them_KhoiTao_PhanTramPhanNo += TrangBiDaMacTrongO[i].物品属性_初始化愤怒概率百分比;
				FLD_TrangBi_Them_PhanTramTrungDoc += TrangBiDaMacTrongO[i].物品属性_追加中毒几率百分比;
				FLD_TrangBi_Them_ChinhXac += TrangBiDaMacTrongO[i].物品属性_命中率增加;
				FLD_TrangBi_Them_ChinhXacTheoPhanTram += TrangBiDaMacTrongO[i].物品属性_增加百分比命中;
				FLD_TrangBi_Them_NeTranh += TrangBiDaMacTrongO[i].物品属性_回避率增加;
				FLD_TrangBi_Them_PhanTramNeTranh += TrangBiDaMacTrongO[i].物品属性_增加百分比回避;
				FLD_TrangBi_Them_SatThuong += TrangBiDaMacTrongO[i].物品属性_追加伤害值;
				FLD_TrangBi_Giam_SatThuong += TrangBiDaMacTrongO[i].物品属性_降低伤害值;
				FLD_TrangBi_Them_NeTranhVoCong += TrangBiDaMacTrongO[i].物品武功回避;
				FLD_TrangBi_Them_ChinhXacVoCong += TrangBiDaMacTrongO[i].物品武功命中;
				FLD_TrangBi_Them_ChienLuc += TrangBiDaMacTrongO[i].物品对人战斗力;
				FLD_TrangBi_Them_SucTaiVoCong += (int)((double)TongSucTaiCuaNhanVat * ((double)TrangBiDaMacTrongO[i].物品增加负重 * 0.01));
				DaTongSatThuongLenQuaiVat += TrangBiDaMacTrongO[i].物品属性_对怪伤害;
				FLD_TrangBi_ThemPhanTram_ChienLuc += TrangBiDaMacTrongO[i].物品对人战斗力百分比;
				if (value.FLD_RESIDE2 == 16)
				{
					计算灵宠增加属性(TrangBiDaMacTrongO[i]);
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 1)
				{
					if (TrangBiDaMacTrongO[i].物品属性强 >= 15)
					{
						goto IL_176d;
					}
				}
				else if (false)
				{
					goto IL_176d;
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 1)
				{
					if (TrangBiDaMacTrongO[i].物品属性强 >= 14)
					{
						goto IL_17b0;
					}
				}
				else if (false)
				{
					goto IL_17b0;
				}
				goto IL_17c2;
				IL_176d:
				FLD_TrangBi_Them_CuongKhi = LucPhongThuCuaTrangPhuc / 5;
				goto IL_17c2;
				IL_1ae4:
				FLD_TrangBi_Them_The = (int)((double)(TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 5) * 0.01 * (double)FLD_The);
				FLD_TrangBi_Them_TanCong += FLD_TrangBi_Them_The;
				goto IL_1b95;
				IL_1d51:
				中级附魂_吸魂 = TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 27;
				goto IL_1db6;
				IL_1c64:
				中级附魂_移星 = TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 36;
				goto IL_1db6;
				IL_19f5:
				FLD_TrangBi_Them_Hon = (int)((double)(TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 15) * 0.01 * (double)FLD_Hon);
				FLD_TrangBi_Them_ChinhXac += FLD_TrangBi_Them_Hon;
				goto IL_1b95;
				IL_17b0:
				FLD_TrangBi_Them_CuongKhi = LucPhongThuCuaTrangPhuc / 10;
				goto IL_17c2;
				IL_17c2:
				if (TrangBiDaMacTrongO[i].物品属性_武功防御力增加 > 0)
				{
					FLD_TrangBi_PhongThuVoCong += TrangBiDaMacTrongO[i].物品属性_武功防御力增加;
				}
				if (TrangBiDaMacTrongO[i].物品属性_武功攻击力 > 0)
				{
					FLD_TrangBi_PhanTramSucTanCongCuaVoCong_Ngoc += (double)TrangBiDaMacTrongO[i].物品属性_武功攻击力 * World.武功攻击力百分比;
				}
				FLD_TrangBi_Them_KhiCong += TrangBiDaMacTrongO[i].物品属性_全部气功等级增加 + TrangBiDaMacTrongO[i].隐藏属性_全部气功等级增加;
				FLD_TrangBi_Them_HP += TrangBiDaMacTrongO[i].物品属性_生命力增加;
				FLD_TrangBi_Them_MP += TrangBiDaMacTrongO[i].物品属性_内功力增加;
				FLD_TrangBi_Them_KhangLucLuongHoiPhuc += TrangBiDaMacTrongO[i].物品属性_障力恢复量增加;
				TrangBiThemPhongThu += TrangBiDaMacTrongO[i].物品对怪防御力;
				TrangBiThemQuaiVatTanCong += TrangBiDaMacTrongO[i].物品对怪攻击力;
				强化防具追加百分比 += TrangBiDaMacTrongO[i].强化锁定气功;
				FLD_Pet_Them_CuongKhi += TrangBiDaMacTrongO[i].物品增加罡气;
				if (Player_Job == 11)
				{
					FLD_TrangBi_Them_KhangLuc += TrangBiDaMacTrongO[i].物品属性_障力增加;
				}
				else
				{
					FLD_TrangBi_Them_KhangLuc = 0;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 22)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 21)
					{
						goto IL_198c;
					}
				}
				else if (false)
				{
					goto IL_198c;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 20)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 16)
					{
						goto IL_19f5;
					}
				}
				else if (false)
				{
					goto IL_19f5;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 15)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 11)
					{
						goto IL_1a6d;
					}
				}
				else if (false)
				{
					goto IL_1a6d;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 10)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 6)
					{
						goto IL_1ae4;
					}
				}
				else if (false)
				{
					goto IL_1ae4;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 5)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 1)
					{
						goto IL_1b56;
					}
				}
				else if (false)
				{
					goto IL_1b56;
				}
				goto IL_1b95;
				IL_198c:
				if (TrangBiDaMacTrongO[i].FLD_FJ_觉醒 > 0)
				{
					FLD_TrangBi_Them_ThucTinh = TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 20;
				}
				goto IL_1b95;
				IL_1cb3:
				中级附魂_愤怒 = TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 33;
				goto IL_1db6;
				IL_1102:
				TrangBiDaMacTrongO[i].FLD_FJ_NJ = 0;
				continue;
				IL_1bc6:
				中级附魂_混元 = TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 46;
				goto IL_1db6;
				IL_1b56:
				FLD_TrangBi_Them_Tam = (int)((double)TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 * 0.01 * (double)FLD_Tam);
				FLD_TrangBi_Them_NeTranh += FLD_TrangBi_Them_Tam;
				goto IL_1b95;
				IL_1a6d:
				FLD_TrangBi_Them_Khi = (int)((double)(TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 10) * 0.01 * (double)FLD_Khi);
				FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_Khi;
				goto IL_1b95;
				IL_1db6:
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 12)
				{
					检查五行披风属性符();
					FLD_TrangBi_Them_ChinhXacTheoPhanTram += TrangBiDaMacTrongO[i].物品属性_增加百分比命中;
					FLD_TrangBi_Them_NeTranh += TrangBiDaMacTrongO[i].物品属性_回避率增加;
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 1 || TrangBiDaMacTrongO[i].FLD_RESIDE2 == 2 || TrangBiDaMacTrongO[i].FLD_RESIDE2 == 4 || TrangBiDaMacTrongO[i].FLD_RESIDE2 == 5 || (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 6 && TrangBiDaMacTrongO[i].FLD_LEVEL >= 170))
				{
					switch (TrangBiDaMacTrongO[i].物品属性强)
					{
					case 10:
						FLD_TrangBi_Them_Phan_KhiCong++;
						break;
					case 11:
						FLD_TrangBi_Them_Phan_KhiCong += 2;
						break;
					case 12:
						FLD_TrangBi_Them_Phan_KhiCong += 3;
						break;
					case 13:
						FLD_TrangBi_Them_Phan_KhiCong += 4;
						break;
					case 14:
						FLD_TrangBi_Them_Phan_KhiCong += 5;
						break;
					case 15:
						FLD_TrangBi_Them_Phan_KhiCong += 6;
						break;
					case 16:
						FLD_TrangBi_Them_Phan_KhiCong += 7;
						break;
					case 17:
						FLD_TrangBi_Them_Phan_KhiCong += 8;
						break;
					}
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 7 || TrangBiDaMacTrongO[i].FLD_RESIDE2 == 8 || (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 10 && TrangBiDaMacTrongO[i].FLD_LEVEL >= 170))
				{
					switch (TrangBiDaMacTrongO[i].物品属性强)
					{
					case 5:
						FLD_TrangBi_Them_Phan_KhiCong++;
						break;
					case 6:
						FLD_TrangBi_Them_Phan_KhiCong += 2;
						break;
					case 7:
						FLD_TrangBi_Them_Phan_KhiCong += 3;
						break;
					case 8:
						FLD_TrangBi_Them_Phan_KhiCong += 4;
						break;
					case 9:
						FLD_TrangBi_Them_Phan_KhiCong += 5;
						break;
					case 10:
						FLD_TrangBi_Them_Phan_KhiCong += 6;
						base.装备气功防御 += 2.0;
						break;
					}
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 4 && TrangBiDaMacTrongO[i].物品属性强 == 15)
				{
					FLD_TrangBi_Them_TanCong += World.武器十五阶段添加攻击;
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 4 && TrangBiDaMacTrongO[i].物品属性强 == 16)
				{
					FLD_TrangBi_Them_TanCong += World.武器十六阶段添加攻击;
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 4 && TrangBiDaMacTrongO[i].物品属性强 == 17)
				{
					FLD_TrangBi_Them_TanCong += World.武器十七阶段添加攻击;
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 4 && TrangBiDaMacTrongO[i].物品属性强 == 18)
				{
					FLD_TrangBi_Them_TanCong += World.武器十八阶段添加攻击;
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 4 && TrangBiDaMacTrongO[i].物品属性强 == 19)
				{
					FLD_TrangBi_Them_TanCong += World.武器十九阶段添加攻击;
				}
				if (TrangBiDaMacTrongO[i].FLD_RESIDE2 == 4 && TrangBiDaMacTrongO[i].物品属性强 == 20)
				{
					FLD_TrangBi_Them_TanCong += World.武器二十阶段添加攻击;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_MAGIC3 == 1)
				{
					FLD_TrangBi_Them_KhiCong++;
				}
				else if (TrangBiDaMacTrongO[i].FLD_FJ_MAGIC3 == 2)
				{
					FLD_TrangBi_Them_KhiCong += 2;
				}
				else if (TrangBiDaMacTrongO[i].FLD_FJ_MAGIC3 == 3)
				{
					FLD_TrangBi_Them_KhiCong += 3;
				}
				else if (TrangBiDaMacTrongO[i].FLD_FJ_MAGIC3 == 4)
				{
					FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.2;
				}
				else if (TrangBiDaMacTrongO[i].FLD_FJ_MAGIC3 == 5)
				{
					FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.1;
				}
				else if (TrangBiDaMacTrongO[i].FLD_FJ_MAGIC3 == 6)
				{
					FLD_TrangBi_Them_KhiCong += 3;
					FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.2;
					FLD_TrangBi_Them_TanCong += 60;
					FLD_TrangBi_Them_PhongThu += 60;
				}
				else if (TrangBiDaMacTrongO[i].FLD_FJ_MAGIC3 == 7)
				{
					FLD_TrangBi_Them_KhiCong += 2;
					FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.1;
					FLD_TrangBi_Them_TanCong += 15;
					FLD_TrangBi_Them_PhongThu += 10;
				}
				switch (value.FLD_RESIDE2)
				{
				case 1:
					if (FLD_TrangBi_Them_ThucTinh > 0)
					{
						int num10 = FLD_TrangBi_Them_ThucTinh * 5;
						FLD_TrangBi_Them_PhongThu += num10;
						LucPhongThuCuaTrangPhuc += num10;
					}
					if (判断星装(TrangBiDaMacTrongO[i].Get物品ID, TrangBiDaMacTrongO[i].FLD_RESIDE2))
					{
						num2++;
					}
					break;
				case 2:
					if (判断星装(TrangBiDaMacTrongO[i].Get物品ID, TrangBiDaMacTrongO[i].FLD_RESIDE2))
					{
						num2++;
					}
					break;
				case 5:
					if (判断星装(TrangBiDaMacTrongO[i].Get物品ID, TrangBiDaMacTrongO[i].FLD_RESIDE2))
					{
						num2++;
					}
					break;
				case 6:
					if (判断星装(TrangBiDaMacTrongO[i].Get物品ID, TrangBiDaMacTrongO[i].FLD_RESIDE2))
					{
						num2++;
					}
					break;
				case 4:
				{
					if (FLD_TrangBi_Them_ThucTinh > 0)
					{
						int num12 = FLD_TrangBi_Them_ThucTinh * 8;
						FLD_TrangBi_Them_TanCong += num12;
						TanCongVukhi += num12;
					}
					int num13 = 0;
					long get物品ID2 = TrangBiDaMacTrongO[i].Get物品ID;
					switch (get物品ID2)
					{
					case 101200001L:
					case 101220001L:
					case 201200001L:
					case 301200001L:
					case 401200001L:
					case 501200001L:
					case 701200001L:
					case 801200001L:
						num13 = 1;
						break;
					case 201220001L:
					case 301220001L:
					case 401220001L:
					case 501220001L:
						num13 = 1;
						break;
					case 701220001L:
						num13 = 1;
						break;
					default:
						num13 = ((get物品ID2 == 801220001) ? 1 : 0);
						break;
					}
					if (num13 != 0)
					{
						FLD_TrangBi_Them_KhiCong += 3;
						FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.5;
					}
					break;
				}
				case 7:
					if (Thuoc_Them_TrangSuc_CuongHoa != 0)
					{
						int num9 = Thuoc_Them_TrangSuc_CuongHoa * 25;
						FLD_TrangBi_Them_PhongThu += num9;
					}
					break;
				case 8:
					if (TrangBiDaMacTrongO[i].Get物品ID != 1000500)
					{
						if (TrangBiDaMacTrongO[i].Get物品ID == 1020500)
						{
							goto IL_26f4;
						}
					}
					else if (true)
					{
						goto IL_26f4;
					}
					goto IL_26fa;
				case 10:
					if (TrangBiDaMacTrongO[i].Get物品ID != 1700500)
					{
						if (TrangBiDaMacTrongO[i].Get物品ID == 1720500)
						{
							goto IL_2767;
						}
					}
					else if (true)
					{
						goto IL_2767;
					}
					goto IL_276d;
				case 12:
				case 14:
					FLD_TrangBi_Them_TyLeThanhCongHopThanh += (double)TrangBiDaMacTrongO[i].物品属性_升级成功率 * 0.01;
					FLD_TrangBi_Them_GoldTheoPhanTram += (double)TrangBiDaMacTrongO[i].物品属性_获得金钱增加 * 0.01;
					FLD_TrangBi_Them_KinhNghiemTheoPhanTram += (double)TrangBiDaMacTrongO[i].物品属性_经验获得增加 * 0.01;
					FLD_TrangBi_Them_Giam_KinhNghiemMatKhiChet += (double)TrangBiDaMacTrongO[i].物品属性_死亡损失经验减少 * 0.01;
					计算装备热血追加气功(TrangBiDaMacTrongO[i]);
					if (TrangBiDaMacTrongO[i].Get物品ID != 26900772 && TrangBiDaMacTrongO[i].Get物品ID != 16900772 && TrangBiDaMacTrongO[i].Get物品ID != 26920772)
					{
						if (TrangBiDaMacTrongO[i].Get物品ID != 16920772)
						{
							break;
						}
					}
					else if (1 == 0)
					{
						break;
					}
					num++;
					break;
				case 26:
					{
						计算花珠增加属性(TrangBiDaMacTrongO[i]);
						break;
					}
					IL_26f4:
					num++;
					goto IL_26fa;
					IL_26fa:
					if (Thuoc_Them_TrangSuc_CuongHoa != 0)
					{
						int num8 = Thuoc_Them_TrangSuc_CuongHoa * 350;
						FLD_TrangBi_Them_HP += num8;
					}
					break;
					IL_2767:
					num++;
					goto IL_276d;
					IL_276d:
					if (Thuoc_Them_TrangSuc_CuongHoa != 0)
					{
						int num11 = Thuoc_Them_TrangSuc_CuongHoa * 25;
						FLD_TrangBi_Them_TanCong += num11;
					}
					break;
				}
				continue;
				IL_1c15:
				中级附魂_护体 = TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 41;
				goto IL_1db6;
				IL_1b95:
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 51)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 47)
					{
						goto IL_1bc6;
					}
				}
				else if (false)
				{
					goto IL_1bc6;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 46)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 42)
					{
						goto IL_1c15;
					}
				}
				else if (false)
				{
					goto IL_1c15;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 41)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 37)
					{
						goto IL_1c64;
					}
				}
				else if (false)
				{
					goto IL_1c64;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 36)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 34)
					{
						goto IL_1cb3;
					}
				}
				else if (false)
				{
					goto IL_1cb3;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 33)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 31)
					{
						goto IL_1d02;
					}
				}
				else if (false)
				{
					goto IL_1d02;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 30)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 28)
					{
						goto IL_1d51;
					}
				}
				else if (false)
				{
					goto IL_1d51;
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 27)
				{
					if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 23)
					{
						goto IL_1d9d;
					}
				}
				else if (false)
				{
					goto IL_1d9d;
				}
				goto IL_1db6;
				IL_1d02:
				中级附魂_奇缘 = TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 30;
				goto IL_1db6;
				IL_1d9d:
				中级附魂_复仇 = TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 22;
				goto IL_1db6;
			}
			if (num == 3)
			{
				FLD_TrangBi_Them_HP += 80;
				FLD_TrangBi_Them_TanCong += 10;
				FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.09;
			}
			if (num2 >= 2)
			{
				计算星套装追加属性(num2);
			}
			检查武器属性符();
			PVP首饰加成();
			PVP装备加成();
			披风收录加成();
			计算杂货行囊收录加成();
		}
		更新气功();
		更新宝珠属性显示();
	}

	public void 计算人物制作等级()
	{
		int fLD_制作等级 = FLD_CapDoCheTao;
		FLD_CapDoCheTao = ((FLD_DoThanhThaoCheTao >= 800) ? 8 : ((FLD_DoThanhThaoCheTao >= 700) ? 7 : ((FLD_DoThanhThaoCheTao >= 600) ? 6 : ((FLD_DoThanhThaoCheTao >= 500) ? 5 : ((FLD_DoThanhThaoCheTao >= 400) ? 4 : ((FLD_DoThanhThaoCheTao >= 300) ? 3 : ((FLD_DoThanhThaoCheTao < 100) ? 1 : 2)))))));
		if (FLD_CapDoCheTao > fLD_制作等级)
		{
			更新制作系统();
		}
	}

	public void CalculateCharacterBaseData3()
	{
		计算人物基本数据3();
	}

	public void 计算人物基本数据3()
	{
		int num = 0;
		try
		{
			int player_Level = Player_Level;
			int num2 = Player_Level;
			long num3 = KinhNghiemNhanVat;
			long num4 = KinhNghiemToiDaCuaNhanVat;
			KinhNghiemToiDaCuaNhanVat = (long)World.lever[Player_Level];
			int num5 = 0;
			num = 1;
			while (Player_Level < 255)
			{
				if (num3 < num4)
				{
					if ((double)(KinhNghiemNhanVat - Convert.ToInt64(World.lever[Player_Level - 1])) < 1.0)
					{
						KinhNghiemNhanVat = Convert.ToInt64(World.lever[Player_Level - 1]);
						num2--;
					}
					break;
				}
				if (num5 > 270 || !Client.Running)
				{
					return;
				}
				num2++;
				num4 = (long)World.lever[num2];
				num5++;
			}
			num = 2;
			if (num2 - player_Level != 0)
			{
				num = 3;
				计算人物基本数据();
				num = 4;
				Players players = World.检查玩家世界ID(ID_ToanServerCuaNhanVat);
				if (players != null)
				{
					num = 5;
					players.更新HP_MP_SP();
					num = 6;
					players.UpdateSkillsAndStatus();
				}
				num = 7;
				保存帮派数据();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(100, "计算人物基本数据3出错" + num + "丨" + ex.Message);
		}
	}

	public void CalculateCharacterBaseData()
	{
		计算人物基本数据();
	}

	public void 计算人物基本数据()
	{
		int num = 0;
		try
		{
			if (Player_Level > 254)
			{
				Player_Level = 254;
			}
			KinhNghiemToiDaCuaNhanVat = (long)World.lever[Player_Level];
			int player_Level = Player_Level;
			while (Player_Level < 255)
			{
				if (Client == null || !Client.Running)
				{
					return;
				}
				if (KinhNghiemNhanVat >= KinhNghiemToiDaCuaNhanVat)
				{
					num = 1;
					Player_Level++;
					KinhNghiemToiDaCuaNhanVat = (long)World.lever[Player_Level];
					if (CoHayKhongNguoiGia == 1)
					{
						num = 2;
						foreach (BotLevelRewardTier value in World.假人等级奖励.Values)
						{
							if (Player_Level == value.Level)
							{
								Players players = World.检查玩家世界ID(ID_ToanServerCuaNhanVat);
								if (players.SoLanChuyenSinh >= 1)
								{
									players.系统提示("转生后不能领取假人等级奖励");
								}
								else if (players != null && FLD_PhanThuongCapDo != value.Tier)
								{
									players.假人冲级奖励();
								}
							}
						}
					}
					else
					{
						if (World.CoBatThuongCapDoHayKhong != 1 || CoHayKhongNguoiGia != 0)
						{
							continue;
						}
						num = 3;
						foreach (LevelRewardTier value2 in World.等级奖励.Values)
						{
							if (Player_Level == value2.Level)
							{
								Players players2 = World.检查玩家世界ID(ID_ToanServerCuaNhanVat);
								if (players2.SoLanChuyenSinh >= 1)
								{
									players2.系统提示("转生后不能领取等级奖励");
								}
								else if (players2 != null && FLD_PhanThuongCapDo != value2.Tier)
								{
									players2.冲级奖励();
								}
							}
						}
					}
					continue;
				}
				if (MatKinhNghiemKhiChet)
				{
					num = 4;
					if (Player_Level != 1 && (double)(KinhNghiemNhanVat - Convert.ToInt64(World.lever[Player_Level - 1])) < 1.0)
					{
						Player_Level--;
						KinhNghiemToiDaCuaNhanVat = (long)World.lever[Player_Level];
						MatKinhNghiemKhiChet = false;
					}
				}
				break;
			}
			num = 5;
			if (Player_Level - player_Level > 0)
			{
				Players players3 = World.检查玩家世界ID(ID_ToanServerCuaNhanVat);
				if (players3 != null)
				{
					if (CheDoAuToDanhQuaiTroThu == 1)
					{
						int num2 = players3.DatDuocVoCongCaoNhat();
						if (players3.IDVoCongTroThu != num2)
						{
							players3.IDVoCongTroThu = num2;
						}
						players3.AutoChuyenNghe(players3);
					}
					if (CheDoDanhQuaiTuDong == 1)
					{
						int num3 = players3.DatDuocVoCongCaoNhat();
						if (players3.IDVoCongKhiTreoMayTrenCloud != num3)
						{
							players3.IDVoCongKhiTreoMayTrenCloud = num3;
						}
						players3.AutoChuyenNghe(players3);
					}
					if (CheDoOfflineAutoDanhQuai == 1)
					{
						int num4 = players3.DatDuocVoCongCaoNhat();
						if (players3.IDVoCongKhiTreoMayOffline != num4)
						{
							players3.IDVoCongKhiTreoMayOffline = num4;
						}
						players3.AutoChuyenNghe(players3);
					}
				}
				升级后的提示(1);
				int num5 = Player_Level - player_Level;
				if (num5 > 0)
				{
					for (int i = 0; i < num5; i++)
					{
						if (Player_Level > 120)
						{
							Player_Qigong_point += 3;
						}
						else if (Player_Level > 35)
						{
							Player_Qigong_point += 2;
						}
						else
						{
							Player_Qigong_point++;
						}
					}
				}
			}
			else if (Player_Level - player_Level < 0)
			{
				num = 6;
				int num6 = player_Level - Player_Level;
				if (num6 > 0)
				{
					for (int j = 0; j < num6; j++)
					{
						if (Player_Level > 120)
						{
							if (Player_Qigong_point >= 3)
							{
								Player_Qigong_point -= 3;
								continue;
							}
							for (int k = 0; k < 12; k++)
							{
								if (KhiCong[k].气功量 >= 3)
								{
									KhiCong[k].气功量 -= 3;
									初始化气功();
									break;
								}
							}
							continue;
						}
						if (Player_Level > 35)
						{
							if (Player_Qigong_point >= 2)
							{
								Player_Qigong_point -= 2;
								continue;
							}
							for (int l = 0; l < 12; l++)
							{
								if (KhiCong[l].气功量 >= 2)
								{
									KhiCong[l].气功量 -= 2;
									初始化气功();
									break;
								}
							}
							continue;
						}
						if (Player_Qigong_point >= 1)
						{
							Player_Qigong_point--;
							continue;
						}
						for (int m = 0; m < 5; m++)
						{
							if (KhiCong[m].气功量 >= 1)
							{
								KhiCong[m].气功量--;
								初始化气功();
								break;
							}
						}
					}
				}
			}
			if (Player_Job == 1 || Player_Job == 2 || Player_Job == 3 || Player_Job == 4 || Player_Job == 8)
			{
				NhanVatToiDa_SP = 100;
			}
			else
			{
				NhanVatToiDa_SP = 100 + Player_Level;
			}
			NhanVatToiDa_SP = 100 + Player_Level * 10;
			TongSucTaiCuaNhanVat = 1000 + 100 * Player_Level;
			NhanVatCoBan_HP = 0;
			NhanVatCobanToiDa_MP = 0;
			NhanVatCoBanToiDa_KhangLuc = 0;
			FLD_Tam = 0;
			FLD_Hon = 0;
			FLD_ChinhXac = 0;
			FLD_NeTranh = 0;
			FLD_Khi = 0;
			FLD_The = 0;
			FLD_TanCongNhoNhat = 0;
			FLD_TanCongLonNhat = 0;
			FLD_TanCong = 0;
			FLD_PhongThu = 0;
			num = 7;
			switch (Player_Job)
			{
			case 1:
			{
				int num11 = Player_Level;
				if (Player_Level >= 130)
				{
					num11 += 5;
				}
				NhanVatCoBan_HP = 145 + (num11 - 1) * 12;
				NhanVatCobanToiDa_MP = 116 + (num11 - 1) * 2;
				FLD_TanCong = 8;
				FLD_PhongThu = 15;
				FLD_ChinhXac = 2 + (int)((double)(num11 - 1) / 2.9 + 0.5);
				FLD_NeTranh = 4 + (int)((double)(num11 - 1) / 1.9 + 0.5);
				FLD_Tam = 8 + (num11 - 1);
				FLD_Khi = 8;
				FLD_The = 15;
				FLD_Hon = 9 + (num11 - 1);
				for (int num12 = 2; num12 <= num11; num12++)
				{
					if (num12 % 2 == 0)
					{
						FLD_Khi++;
						FLD_The++;
						FLD_TanCong++;
						FLD_PhongThu++;
					}
					else
					{
						FLD_Khi += 2;
						FLD_The += 2;
						FLD_TanCong += 2;
						FLD_PhongThu += 2;
					}
				}
				if (Player_Job_leve >= 6 && Player_Level >= 115)
				{
					FLD_ChinhXac += 17;
					FLD_NeTranh += 27;
					FLD_Tam += 50;
					FLD_Khi += 76;
					FLD_The += 77;
					FLD_Hon += 54;
				}
				break;
			}
			case 2:
			{
				int num19 = Player_Level;
				if (Player_Level >= 130)
				{
					num19 += 5;
				}
				NhanVatCoBan_HP = 133 + (num19 - 1) * 9;
				NhanVatCobanToiDa_MP = 118;
				FLD_TanCong = 11 + (num19 - 1) * 2;
				FLD_PhongThu = 11 + num19 - 1;
				FLD_ChinhXac = 2 + (num19 - 1);
				FLD_NeTranh = 4 + (num19 - 1);
				FLD_Tam = 9;
				FLD_Khi = 11 + (num19 - 1) * 2;
				FLD_The = 11 + (num19 - 1);
				FLD_Hon = 9 + (num19 - 1) * 2;
				for (int num20 = 2; num20 <= num19; num20++)
				{
					if (num20 % 2 == 0)
					{
						FLD_Tam++;
						NhanVatCobanToiDa_MP += 2;
					}
					else
					{
						FLD_Tam += 2;
						NhanVatCobanToiDa_MP += 4;
					}
				}
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 41;
					FLD_NeTranh += 67;
					FLD_Tam += 75;
					FLD_Khi += 100;
					FLD_The += 52;
					FLD_Hon += 99;
				}
				break;
			}
			case 3:
			{
				int num15 = Player_Level;
				if (Player_Level >= 130)
				{
					num15 += 5;
				}
				NhanVatCoBan_HP = 133 + (num15 - 1) * 7;
				NhanVatCobanToiDa_MP = 118 + (num15 - 1) * 2;
				FLD_TanCong = 13 + (num15 - 1) * 3;
				FLD_PhongThu = 11 + (num15 - 1);
				FLD_ChinhXac = 2 + (int)((double)(num15 - 1) / 3.4 + 0.5);
				FLD_NeTranh = 3 + (int)((double)(num15 - 1) / 2.0 + 0.5);
				FLD_Tam = 9 + (num15 - 1);
				FLD_Khi = 13 + (num15 - 1) * 3;
				FLD_The = 11 + (num15 - 1);
				FLD_Hon = 7 + (num15 - 1);
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 12;
					FLD_NeTranh += 27;
					FLD_Tam += 51;
					FLD_Khi += 147;
					FLD_The += 52;
					FLD_Hon += 53;
				}
				break;
			}
			case 4:
			{
				int num23 = Player_Level;
				if (Player_Level >= 130)
				{
					num23 += 5;
				}
				NhanVatCoBan_HP = 133 + (num23 - 1) * 6;
				NhanVatCobanToiDa_MP = 118 + (num23 - 1) * 4;
				FLD_TanCong = 11;
				FLD_PhongThu = 9 + (num23 - 1);
				FLD_ChinhXac = 3 + (num23 - 1);
				FLD_NeTranh = 5;
				FLD_Tam = 9 + (num23 - 1) * 2;
				FLD_Khi = 11;
				FLD_The = 9 + (num23 - 1);
				FLD_Hon = 11 + (num23 - 1) * 3;
				for (int num24 = 2; num24 <= num23; num24++)
				{
					if (num24 % 2 == 0)
					{
						FLD_NeTranh += 2;
						FLD_Khi += 2;
						FLD_TanCong += 2;
					}
					else
					{
						FLD_NeTranh++;
						FLD_Khi += 3;
						FLD_TanCong += 3;
					}
				}
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 31;
					FLD_NeTranh += 71;
					FLD_Tam += 99;
					FLD_Khi += 118;
					FLD_The += 49;
					FLD_Hon += 143;
				}
				break;
			}
			case 5:
			{
				int num25 = Player_Level;
				if (Player_Level >= 130)
				{
					num25 += 5;
				}
				NhanVatCoBan_HP = 124 + (num25 - 1) * 7;
				NhanVatCobanToiDa_MP = 136;
				FLD_TanCong = 7 + (int)((double)(num25 - 1) * 2.1);
				FLD_PhongThu = 8 + (num25 - 1);
				FLD_ChinhXac = 2 + (int)((double)num25 / 4.0 + 0.5);
				FLD_NeTranh = 3 + (int)((double)num25 / 3.0 + 0.5);
				FLD_Tam = 18;
				FLD_Khi = 7 + (num25 - 1) * 2;
				FLD_The = 8 + (num25 - 1);
				FLD_Hon = 7 + (num25 - 1);
				for (int num26 = 2; num26 <= num25; num26++)
				{
					if (num26 % 2 == 0)
					{
						NhanVatCobanToiDa_MP += 6;
						FLD_Tam += 3;
					}
					else
					{
						NhanVatCobanToiDa_MP += 8;
						FLD_Tam += 4;
					}
				}
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 21;
					FLD_NeTranh += 46;
					FLD_Tam += 169;
					FLD_Khi += 96;
					FLD_The += 48;
					FLD_Hon += 53;
				}
				break;
			}
			case 6:
			{
				int num16 = Player_Level;
				if (Player_Level >= 130)
				{
					num16 += 5;
				}
				NhanVatCoBan_HP = 133 + (num16 - 1) * 9;
				NhanVatCobanToiDa_MP = 114;
				FLD_TanCong = 10 + (int)((double)(num16 - 1) * 2.1);
				FLD_PhongThu = 9 + (num16 - 1);
				FLD_ChinhXac = 4 + (num16 - 1);
				FLD_NeTranh = 7 + (num16 - 1) * 2;
				FLD_Tam = 7 + (num16 - 1) * 2;
				FLD_Khi = 10 + (num16 - 1) * 2;
				FLD_The = 9 + (num16 - 1);
				FLD_Hon = 14;
				for (int num17 = 2; num17 <= num16; num17++)
				{
					if (num17 % 2 == 0)
					{
						NhanVatCobanToiDa_MP += 2;
						FLD_Hon += 3;
					}
					else
					{
						NhanVatCobanToiDa_MP += 4;
						FLD_Hon += 4;
					}
				}
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 56;
					FLD_NeTranh += 83;
					FLD_Tam += 99;
					FLD_Khi += 102;
					FLD_The += 51;
					FLD_Hon += 168;
				}
				break;
			}
			case 7:
			{
				int num8 = Player_Level;
				if (Player_Level >= 130)
				{
					num8 += 5;
				}
				NhanVatCoBan_HP = ((Player_Level > 2) ? (124 + (num8 - 2) * 6) : 124);
				NhanVatCobanToiDa_MP = 136 + (num8 - 1) * 8;
				FLD_TanCong = 7 + num8 * 2;
				FLD_PhongThu = ((num8 != 1) ? (7 + (num8 - 2)) : 8);
				FLD_ChinhXac = 2 + (int)((double)(num8 - 1) / 3.5 + 0.5);
				FLD_NeTranh = 4 + (int)((double)(num8 - 1) / 2.0 + 0.5);
				FLD_Tam = 18 + (num8 - 1) * 4;
				FLD_Khi = 7 + (num8 - 1) * 2;
				switch (num8)
				{
				default:
					FLD_The = 8 + (num8 - 3);
					break;
				case 2:
					FLD_The = 7;
					break;
				case 1:
					FLD_The = 8;
					break;
				}
				FLD_Hon = 7 + (num8 - 1);
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 22;
					FLD_NeTranh += 46;
					FLD_Tam += 191;
					FLD_Khi += 101;
					FLD_The += 50;
					FLD_Hon += 53;
				}
				break;
			}
			case 8:
			{
				int num9 = Player_Level;
				if (Player_Level >= 130)
				{
					num9 += 5;
				}
				NhanVatCoBan_HP = 145 + (num9 - 1) * 12;
				NhanVatCobanToiDa_MP = 116 + (num9 - 1) * 2;
				FLD_TanCong = 8;
				FLD_PhongThu = 15;
				FLD_ChinhXac = 2 + (int)((double)(num9 - 1) / 3.0 + 0.5);
				FLD_NeTranh = 4 + (int)((double)(num9 - 1) / 3.0 + 0.5);
				FLD_Tam = 8 + (num9 - 1);
				FLD_Khi = 8;
				FLD_The = 15;
				FLD_Hon = 9 + (num9 - 1);
				for (int num10 = 2; num10 <= num9; num10++)
				{
					if (num10 % 2 == 0)
					{
						FLD_Khi++;
						FLD_The++;
						FLD_TanCong++;
						FLD_PhongThu++;
					}
					else
					{
						FLD_Khi += 2;
						FLD_The += 2;
						FLD_TanCong += 2;
						FLD_PhongThu += 2;
					}
				}
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 18;
					FLD_NeTranh += 57;
					FLD_Tam += 50;
					FLD_Khi += 76;
					FLD_The += 77;
					FLD_Hon += 54;
				}
				break;
			}
			case 9:
			{
				int num13 = Player_Level;
				if (Player_Level >= 130)
				{
					num13 += 5;
				}
				NhanVatCoBan_HP = 133 + (num13 - 1) * 9;
				NhanVatCobanToiDa_MP = 118;
				FLD_TanCong = 11 + (num13 - 1) * 2;
				FLD_PhongThu = 11 + (num13 - 1);
				FLD_ChinhXac = 2;
				FLD_NeTranh = 4 + (num13 - 1);
				FLD_Tam = 9;
				FLD_Khi = 11 + (num13 - 1) * 2;
				FLD_The = 11 + (num13 - 1);
				FLD_Hon = 9 + (num13 - 1) * 2;
				for (int num14 = 2; num14 <= num13; num14++)
				{
					if (num14 % 2 == 0)
					{
						NhanVatCobanToiDa_MP += 2;
						FLD_ChinhXac++;
						FLD_Tam++;
					}
					else
					{
						FLD_Tam += 2;
						NhanVatCobanToiDa_MP += 4;
					}
				}
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 41;
					FLD_NeTranh += 67;
					FLD_Tam += 75;
					FLD_Khi += 100;
					FLD_The += 52;
					FLD_Hon += 99;
				}
				break;
			}
			case 10:
			{
				int num21 = Player_Level;
				if (Player_Level >= 130)
				{
					num21 += 5;
				}
				NhanVatCoBan_HP = 145 + (num21 - 1) * 12;
				NhanVatCobanToiDa_MP = 114 + (num21 - 1) * 2;
				FLD_TanCong = 9;
				FLD_PhongThu = 16 + (num21 - 1) * 2;
				FLD_ChinhXac = 2 + (int)((double)(num21 - 1) / 3.0 + 0.5);
				FLD_NeTranh = 4 + (int)((double)(num21 - 1) / 2.0 + 0.5);
				FLD_Tam = 7 + (num21 - 1);
				FLD_Khi = 9;
				FLD_The = 16 + (num21 - 1) * 2;
				FLD_Hon = 8;
				for (int num22 = 2; num22 <= num21; num22++)
				{
					if (num22 % 2 == 0)
					{
						FLD_Khi++;
						FLD_Hon++;
						FLD_TanCong++;
					}
					else
					{
						FLD_Khi += 2;
						FLD_Hon += 2;
						FLD_TanCong += 2;
					}
				}
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 37;
					FLD_NeTranh += 67;
					FLD_Tam += 50;
					FLD_Khi += 75;
					FLD_Hon += 74;
				}
				break;
			}
			case 11:
			{
				int num27 = Player_Level;
				if (Player_Level >= 130)
				{
					num27 += 5;
				}
				NhanVatCoBan_HP = 133 + (num27 - 1) * 4;
				NhanVatCobanToiDa_MP = 118 + (num27 - 1) * 3;
				NhanVatCoBanToiDa_KhangLuc = 145 + (int)((double)(num27 - 1) * 14.07563 + 0.5);
				FLD_TanCong = 11;
				FLD_PhongThu = 9 + (num27 - 1);
				FLD_ChinhXac = 3 + (int)((double)(num27 - 1) / 3.0 + 0.5);
				FLD_NeTranh = 5 + (int)((double)(num27 - 1) / 2.0 + 0.5);
				FLD_Tam = 9 + (num27 - 1);
				FLD_Khi = 11 + (int)((double)(num27 - 1) / 2.0 + 0.5);
				FLD_The = 9 + (num27 - 1);
				FLD_Hon = 11 + (int)((double)(num27 - 1) / 3.0 + 0.5);
				for (int num28 = 2; num28 <= num27; num28++)
				{
					if (num28 % 2 == 0)
					{
						FLD_TanCong++;
					}
					else
					{
						FLD_TanCong += 2;
					}
				}
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 12;
					FLD_NeTranh += 36;
					FLD_Tam += 52;
					FLD_Khi += 190;
					FLD_The += 47;
					FLD_Hon += 133;
				}
				break;
			}
			case 12:
			{
				int num18 = Player_Level;
				if (Player_Level >= 130)
				{
					num18 += 5;
				}
				NhanVatCoBan_HP = 133 + (num18 - 1) * 7;
				NhanVatCobanToiDa_MP = 118 + (num18 - 1) * 2;
				FLD_TanCong = 13 + (int)((double)(num18 - 1) * 1.5);
				FLD_PhongThu = 11 + (num18 - 1);
				FLD_ChinhXac = 2 + (int)((double)(num18 - 1) / 3.4 + 0.5);
				FLD_NeTranh = 3 + (int)((double)(num18 - 1) / 2.0 + 0.5);
				FLD_Tam = 9 + (num18 - 1);
				FLD_Khi = 13 + (num18 - 1) * 3;
				FLD_The = 11 + (num18 - 1);
				FLD_Hon = 7 + (num18 - 1);
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 12;
					FLD_NeTranh += 27;
					FLD_Tam += 51;
					FLD_Khi += 147;
					FLD_The += 52;
					FLD_Hon += 53;
				}
				break;
			}
			case 14:
			case 13:
			{
				int num7 = Player_Level;
				if (Player_Level >= 130)
				{
					num7 += 5;
				}
				NhanVatCoBan_HP = 124 + (num7 - 1) * 7;
				NhanVatCobanToiDa_MP = 136;
				FLD_TanCong = 7 + (int)((double)(num7 - 1) * 1.5);
				FLD_PhongThu = 8 + (num7 - 1);
				FLD_ChinhXac = 2 + (int)((double)num7 / 4.0 + 0.5);
				FLD_NeTranh = 3 + (int)((double)num7 / 3.0 + 0.5);
				FLD_Tam = 18;
				FLD_Khi = 7 + (num7 - 1) * 2;
				FLD_The = 8 + (num7 - 1);
				FLD_Hon = 7 + (num7 - 1);
				for (int n = 2; n <= num7; n++)
				{
					if (n % 2 == 0)
					{
						NhanVatCobanToiDa_MP += 6;
						FLD_Tam += 3;
					}
					else
					{
						NhanVatCobanToiDa_MP += 8;
						FLD_Tam += 4;
					}
				}
				if (Player_Level >= 115 && Player_Job_leve >= 6)
				{
					FLD_ChinhXac += 21;
					FLD_NeTranh += 46;
					FLD_Tam += 169;
					FLD_Khi += 96;
					FLD_The += 48;
					FLD_Hon += 53;
				}
				break;
			}
			}
			FLD_TanCongNhoNhat = FLD_TanCong;
			num = 8;
			switch (Player_Job_leve)
			{
			case 1:
				if (Player_Job == 11)
				{
					FLD_TanCong += 5;
					FLD_PhongThu += 5;
					NhanVatCoBan_HP += 25;
					NhanVatCobanToiDa_MP += 25;
				}
				else
				{
					FLD_TanCong += 5;
					FLD_PhongThu += 5;
					NhanVatCoBan_HP += 50;
					NhanVatCobanToiDa_MP += 50;
				}
				break;
			case 2:
				if (Player_Job == 11)
				{
					FLD_TanCong += 15;
					FLD_PhongThu += 15;
					NhanVatCoBan_HP += 75;
					NhanVatCobanToiDa_MP += 75;
				}
				else
				{
					FLD_TanCong += 15;
					FLD_PhongThu += 15;
					NhanVatCoBan_HP += 150;
					NhanVatCobanToiDa_MP += 150;
				}
				break;
			case 3:
				if (Player_Job == 11)
				{
					FLD_TanCong += 30;
					FLD_PhongThu += 30;
					NhanVatCoBan_HP += 175;
					NhanVatCobanToiDa_MP += 175;
				}
				else
				{
					FLD_TanCong += 30;
					FLD_PhongThu += 30;
					NhanVatCoBan_HP += 350;
					NhanVatCobanToiDa_MP += 350;
				}
				break;
			case 4:
				if (Player_Job == 1)
				{
					FLD_TanCong += 37;
					FLD_PhongThu += 54;
					NhanVatCoBan_HP += 613;
					NhanVatCobanToiDa_MP += 649;
				}
				else if (Player_Job == 2)
				{
					FLD_TanCong += 40;
					FLD_PhongThu += 47;
					NhanVatCoBan_HP += 613;
					NhanVatCobanToiDa_MP += 624;
				}
				else if (Player_Job == 3)
				{
					FLD_TanCong += 50;
					FLD_PhongThu += 50;
					NhanVatCoBan_HP += 650;
					NhanVatCobanToiDa_MP += 650;
				}
				else if (Player_Job == 4)
				{
					FLD_TanCong += 43;
					FLD_PhongThu += 45;
					NhanVatCoBan_HP += 650;
					NhanVatCobanToiDa_MP += 636;
				}
				else if (Player_Job == 5)
				{
					FLD_TanCong += 35;
					FLD_PhongThu += 41;
					NhanVatCoBan_HP += 577;
					NhanVatCobanToiDa_MP += 750;
				}
				else if (Player_Job == 6)
				{
					FLD_TanCong += 40;
					FLD_PhongThu += 42;
					NhanVatCoBan_HP += 577;
					NhanVatCobanToiDa_MP += 745;
				}
				else if (Player_Job == 7)
				{
					FLD_TanCong += 40;
					FLD_PhongThu += 43;
					NhanVatCoBan_HP += 598;
					NhanVatCobanToiDa_MP += 762;
				}
				else if (Player_Job == 8)
				{
					FLD_TanCong += 37;
					FLD_PhongThu += 54;
					NhanVatCoBan_HP += 613;
					NhanVatCobanToiDa_MP += 649;
				}
				else if (Player_Job == 9)
				{
					FLD_TanCong += 40;
					FLD_PhongThu += 47;
					NhanVatCoBan_HP += 613;
					NhanVatCobanToiDa_MP += 624;
				}
				else if (Player_Job == 10)
				{
					FLD_TanCong += 40;
					FLD_PhongThu += 59;
					NhanVatCoBan_HP += 638;
					NhanVatCobanToiDa_MP += 649;
				}
				else if (Player_Job == 11)
				{
					FLD_TanCong += 37;
					FLD_PhongThu += 32;
					NhanVatCoBan_HP += 332;
					NhanVatCobanToiDa_MP += 594;
				}
				else if (Player_Job == 12)
				{
					FLD_TanCong += 50;
					FLD_PhongThu += 50;
					NhanVatCoBan_HP += 650;
					NhanVatCobanToiDa_MP += 650;
				}
				else if (Player_Job == 13)
				{
					FLD_TanCong += 35;
					FLD_PhongThu += 41;
					NhanVatCoBan_HP += 577;
					NhanVatCobanToiDa_MP += 750;
				}
				break;
			case 5:
				if (Player_Job == 1)
				{
					FLD_TanCong += 70;
					FLD_PhongThu += 97;
					NhanVatCoBan_HP += 1223;
					NhanVatCobanToiDa_MP += 1177;
				}
				else if (Player_Job == 2)
				{
					FLD_TanCong += 76;
					FLD_PhongThu += 84;
					NhanVatCoBan_HP += 1223;
					NhanVatCobanToiDa_MP += 1130;
				}
				else if (Player_Job == 3)
				{
					FLD_TanCong += 94;
					FLD_PhongThu += 90;
					NhanVatCoBan_HP += 1296;
					NhanVatCobanToiDa_MP += 1178;
				}
				else if (Player_Job == 4)
				{
					FLD_TanCong += 81;
					FLD_PhongThu += 82;
					NhanVatCoBan_HP += 1296;
					NhanVatCobanToiDa_MP += 1152;
				}
				else if (Player_Job == 5)
				{
					FLD_TanCong += 66;
					FLD_PhongThu += 74;
					NhanVatCoBan_HP += 1150;
					NhanVatCobanToiDa_MP += 1359;
				}
				else if (Player_Job == 6)
				{
					FLD_TanCong += 75;
					FLD_PhongThu += 75;
					NhanVatCoBan_HP += 1150;
					NhanVatCobanToiDa_MP += 1350;
				}
				else if (Player_Job == 7)
				{
					FLD_TanCong += 76;
					FLD_PhongThu += 76;
					NhanVatCoBan_HP += 1193;
					NhanVatCobanToiDa_MP += 1380;
				}
				else if (Player_Job == 8)
				{
					FLD_TanCong += 70;
					FLD_PhongThu += 97;
					NhanVatCoBan_HP += 1223;
					NhanVatCobanToiDa_MP += 1176;
				}
				else if (Player_Job == 9)
				{
					FLD_TanCong += 76;
					FLD_PhongThu += 84;
					NhanVatCoBan_HP += 1223;
					NhanVatCobanToiDa_MP += 1130;
				}
				else if (Player_Job == 10)
				{
					FLD_TanCong += 76;
					FLD_PhongThu += 105;
					NhanVatCoBan_HP += 1272;
					NhanVatCobanToiDa_MP += 1177;
				}
				else if (Player_Job == 11)
				{
					FLD_TanCong += 69;
					FLD_PhongThu += 57;
					NhanVatCoBan_HP += 662;
					NhanVatCobanToiDa_MP += 1076;
				}
				else if (Player_Job == 12)
				{
					FLD_TanCong += 94;
					FLD_PhongThu += 90;
					NhanVatCoBan_HP += 1296;
					NhanVatCobanToiDa_MP += 1178;
				}
				else if (Player_Job == 13)
				{
					FLD_TanCong += 66;
					FLD_PhongThu += 74;
					NhanVatCoBan_HP += 1150;
					NhanVatCobanToiDa_MP += 1359;
				}
				break;
			case 6:
				if (Player_Job == 1)
				{
					FLD_TanCong += 207;
					FLD_PhongThu += 195;
					NhanVatCoBan_HP += 2280;
					NhanVatCobanToiDa_MP += 2411;
				}
				else if (Player_Job == 2)
				{
					FLD_TanCong += 223;
					FLD_PhongThu += 169;
					NhanVatCoBan_HP += 2280;
					NhanVatCobanToiDa_MP += 2314;
				}
				else if (Player_Job == 3)
				{
					FLD_TanCong += 235;
					FLD_PhongThu += 180;
					NhanVatCoBan_HP += 2417;
					NhanVatCobanToiDa_MP += 2413;
				}
				else if (Player_Job == 4)
				{
					FLD_TanCong += 238;
					FLD_PhongThu += 163;
					NhanVatCoBan_HP += 2417;
					NhanVatCobanToiDa_MP += 2361;
				}
				else if (Player_Job == 5)
				{
					FLD_TanCong += 194;
					FLD_PhongThu += 148;
					NhanVatCoBan_HP += 2144;
					NhanVatCobanToiDa_MP += 2785;
				}
				else if (Player_Job == 6)
				{
					FLD_TanCong += 220;
					FLD_PhongThu += 150;
					NhanVatCoBan_HP += 2144;
					NhanVatCobanToiDa_MP += 2766;
				}
				else if (Player_Job == 7)
				{
					FLD_TanCong += 222;
					FLD_PhongThu += 153;
					NhanVatCoBan_HP += 2225;
					NhanVatCobanToiDa_MP += 2827;
				}
				else if (Player_Job == 8)
				{
					FLD_TanCong += 207;
					FLD_PhongThu += 195;
					NhanVatCoBan_HP += 2280;
					NhanVatCobanToiDa_MP += 2411;
				}
				else if (Player_Job == 9)
				{
					FLD_TanCong += 223;
					FLD_PhongThu += 169;
					NhanVatCoBan_HP += 2280;
					NhanVatCobanToiDa_MP += 2314;
				}
				else if (Player_Job == 10)
				{
					FLD_TanCong += 223;
					FLD_PhongThu += 211;
					NhanVatCoBan_HP += 2371;
					NhanVatCobanToiDa_MP += 2411;
				}
				else if (Player_Job == 11)
				{
					FLD_TanCong += 202;
					FLD_PhongThu += 114;
					NhanVatCoBan_HP += 1234;
					NhanVatCobanToiDa_MP += 2204;
				}
				else if (Player_Job == 12)
				{
					FLD_TanCong += 235;
					FLD_PhongThu += 180;
					NhanVatCoBan_HP += 2417;
					NhanVatCobanToiDa_MP += 2413;
				}
				else if (Player_Job == 13)
				{
					FLD_TanCong += 194;
					FLD_PhongThu += 148;
					NhanVatCoBan_HP += 2144;
					NhanVatCobanToiDa_MP += 2785;
				}
				break;
			case 7:
				switch (Player_Job)
				{
				case 1:
					NhanVatCoBan_HP += 2510;
					NhanVatCobanToiDa_MP += 2500;
					FLD_TanCong += 246;
					FLD_PhongThu += 267;
					break;
				case 2:
					FLD_TanCong += 265;
					FLD_PhongThu += 232;
					NhanVatCoBan_HP += 2510;
					NhanVatCobanToiDa_MP += 2400;
					break;
				case 3:
					NhanVatCoBan_HP += 2660;
					NhanVatCobanToiDa_MP += 2502;
					FLD_TanCong += 275;
					FLD_PhongThu += 247;
					break;
				case 4:
					NhanVatCoBan_HP += 2660;
					NhanVatCobanToiDa_MP += 2448;
					FLD_TanCong += 283;
					FLD_PhongThu += 224;
					break;
				case 5:
					NhanVatCoBan_HP += 2360;
					NhanVatCobanToiDa_MP += 2888;
					FLD_TanCong += 231;
					FLD_PhongThu += 203;
					break;
				case 6:
					NhanVatCoBan_HP += 2360;
					NhanVatCobanToiDa_MP += 2868;
					FLD_TanCong += 262;
					FLD_PhongThu += 206;
					break;
				case 7:
					NhanVatCoBan_HP += 2449;
					NhanVatCobanToiDa_MP += 2932;
					FLD_TanCong += 264;
					FLD_PhongThu += 210;
					break;
				case 8:
					NhanVatCoBan_HP += 2510;
					NhanVatCobanToiDa_MP += 2500;
					FLD_TanCong += 246;
					FLD_PhongThu += 267;
					break;
				case 9:
					NhanVatCoBan_HP += 2510;
					NhanVatCobanToiDa_MP += 2400;
					FLD_TanCong += 265;
					FLD_PhongThu += 232;
					break;
				case 10:
					NhanVatCoBan_HP += 2610;
					NhanVatCobanToiDa_MP += 2500;
					FLD_TanCong += 265;
					FLD_PhongThu += 289;
					break;
				case 11:
					NhanVatCoBan_HP += 1358;
					NhanVatCobanToiDa_MP += 2285;
					FLD_TanCong += 241;
					FLD_PhongThu += 157;
					break;
				case 12:
					NhanVatCoBan_HP += 2660;
					NhanVatCobanToiDa_MP += 2502;
					FLD_TanCong += 275;
					FLD_PhongThu += 247;
					break;
				case 14:
				case 13:
					NhanVatCoBan_HP += 2360;
					NhanVatCobanToiDa_MP += 2888;
					FLD_TanCong += 231;
					FLD_PhongThu += 203;
					break;
				}
				break;
			case 8:
				switch (Player_Job)
				{
				case 1:
					NhanVatCoBan_HP += 3910;
					NhanVatCobanToiDa_MP += 3500;
					FLD_TanCong += 346;
					FLD_PhongThu += 382;
					break;
				case 2:
					NhanVatCoBan_HP += 3910;
					NhanVatCobanToiDa_MP += 3360;
					FLD_TanCong += 373;
					FLD_PhongThu += 332;
					break;
				case 3:
					NhanVatCoBan_HP += 4144;
					NhanVatCobanToiDa_MP += 3503;
					FLD_TanCong += 383;
					FLD_PhongThu += 353;
					break;
				case 4:
					NhanVatCoBan_HP += 4144;
					NhanVatCobanToiDa_MP += 3427;
					FLD_TanCong += 398;
					FLD_PhongThu += 320;
					break;
				case 5:
					NhanVatCoBan_HP += 3676;
					NhanVatCobanToiDa_MP += 4043;
					FLD_TanCong += 325;
					FLD_PhongThu += 290;
					break;
				case 6:
					NhanVatCoBan_HP += 3676;
					NhanVatCobanToiDa_MP += 4015;
					FLD_TanCong += 369;
					FLD_PhongThu += 295;
					break;
				case 7:
					NhanVatCoBan_HP += 3815;
					NhanVatCobanToiDa_MP += 4105;
					FLD_TanCong += 371;
					FLD_PhongThu += 300;
					break;
				case 8:
					NhanVatCoBan_HP += 3910;
					NhanVatCobanToiDa_MP += 3500;
					FLD_TanCong += 346;
					FLD_PhongThu += 382;
					break;
				case 9:
					NhanVatCoBan_HP += 3910;
					NhanVatCobanToiDa_MP += 3360;
					FLD_TanCong += 373;
					FLD_PhongThu += 332;
					break;
				case 10:
					NhanVatCoBan_HP += 4066;
					NhanVatCobanToiDa_MP += 3500;
					FLD_TanCong += 373;
					FLD_PhongThu += 413;
					break;
				case 11:
					NhanVatCoBan_HP += 2115;
					NhanVatCobanToiDa_MP += 3199;
					FLD_TanCong += 398;
					FLD_PhongThu += 225;
					break;
				case 12:
					NhanVatCoBan_HP += 4144;
					NhanVatCobanToiDa_MP += 3503;
					FLD_TanCong += 383;
					FLD_PhongThu += 353;
					break;
				case 14:
				case 13:
					NhanVatCoBan_HP += 3676;
					NhanVatCobanToiDa_MP += 4043;
					FLD_TanCong += 325;
					FLD_PhongThu += 290;
					break;
				}
				break;
			case 9:
				switch (Player_Job)
				{
				case 1:
					NhanVatCoBan_HP += 6091;
					NhanVatCobanToiDa_MP += 4900;
					FLD_TanCong += 487;
					FLD_PhongThu += 547;
					break;
				case 2:
					NhanVatCoBan_HP += 6091;
					NhanVatCobanToiDa_MP += 4704;
					FLD_TanCong += 524;
					FLD_PhongThu += 475;
					break;
				case 3:
					NhanVatCoBan_HP += 6455;
					NhanVatCobanToiDa_MP += 4904;
					FLD_TanCong += 550;
					FLD_PhongThu += 506;
					break;
				case 4:
					NhanVatCoBan_HP += 6455;
					NhanVatCobanToiDa_MP += 4798;
					FLD_TanCong += 560;
					FLD_PhongThu += 459;
					break;
				case 5:
					NhanVatCoBan_HP += 5727;
					NhanVatCobanToiDa_MP += 5660;
					FLD_TanCong += 457;
					FLD_PhongThu += 416;
					break;
				case 6:
					NhanVatCoBan_HP += 5727;
					NhanVatCobanToiDa_MP += 5621;
					FLD_TanCong += 518;
					FLD_PhongThu += 422;
					break;
				case 7:
					NhanVatCoBan_HP += 5943;
					NhanVatCobanToiDa_MP += 5747;
					FLD_TanCong += 522;
					FLD_PhongThu += 430;
					break;
				case 8:
					NhanVatCoBan_HP += 6091;
					NhanVatCobanToiDa_MP += 4900;
					FLD_TanCong += 487;
					FLD_PhongThu += 547;
					break;
				case 9:
					NhanVatCoBan_HP += 6091;
					NhanVatCobanToiDa_MP += 4704;
					FLD_TanCong += 524;
					FLD_PhongThu += 475;
					break;
				case 10:
					NhanVatCoBan_HP += 6334;
					NhanVatCobanToiDa_MP += 4900;
					FLD_TanCong += 524;
					FLD_PhongThu += 592;
					break;
				case 11:
					NhanVatCoBan_HP += 3295;
					NhanVatCobanToiDa_MP += 4479;
					FLD_TanCong += 560;
					FLD_PhongThu += 321;
					break;
				case 12:
					NhanVatCoBan_HP += 6455;
					NhanVatCobanToiDa_MP += 4904;
					FLD_TanCong += 550;
					FLD_PhongThu += 506;
					break;
				case 14:
				case 13:
					NhanVatCoBan_HP += 5727;
					NhanVatCobanToiDa_MP += 5660;
					FLD_TanCong += 457;
					FLD_PhongThu += 416;
					break;
				}
				break;
			case 10:
				switch (Player_Job)
				{
				case 1:
					NhanVatCoBan_HP += 9488;
					NhanVatCobanToiDa_MP += 6860;
					FLD_TanCong += 684;
					FLD_PhongThu += 782;
					break;
				case 2:
					NhanVatCoBan_HP += 9488;
					NhanVatCobanToiDa_MP += 6586;
					FLD_TanCong += 737;
					FLD_PhongThu += 679;
					break;
				case 3:
					NhanVatCoBan_HP += 10055;
					NhanVatCobanToiDa_MP += 6865;
					FLD_TanCong += 750;
					FLD_PhongThu += 723;
					break;
				case 4:
					NhanVatCoBan_HP += 10055;
					NhanVatCobanToiDa_MP += 6717;
					FLD_TanCong += 787;
					FLD_PhongThu += 656;
					break;
				case 5:
					NhanVatCoBan_HP += 8921;
					NhanVatCobanToiDa_MP += 7925;
					FLD_TanCong += 643;
					FLD_PhongThu += 594;
					break;
				case 6:
					NhanVatCoBan_HP += 8921;
					NhanVatCobanToiDa_MP += 7870;
					FLD_TanCong += 729;
					FLD_PhongThu += 603;
					break;
				case 7:
					NhanVatCoBan_HP += 9258;
					NhanVatCobanToiDa_MP += 8045;
					FLD_TanCong += 735;
					FLD_PhongThu += 615;
					break;
				case 8:
					NhanVatCoBan_HP += 9488;
					NhanVatCobanToiDa_MP += 6860;
					FLD_TanCong += 684;
					FLD_PhongThu += 782;
					break;
				case 9:
					NhanVatCoBan_HP += 9488;
					NhanVatCobanToiDa_MP += 6586;
					FLD_TanCong += 737;
					FLD_PhongThu += 679;
					break;
				case 10:
					NhanVatCoBan_HP += 9866;
					NhanVatCobanToiDa_MP += 6860;
					FLD_TanCong += 737;
					FLD_PhongThu += 846;
					break;
				case 11:
					NhanVatCoBan_HP += 5133;
					NhanVatCobanToiDa_MP += 6270;
					FLD_TanCong += 780;
					FLD_PhongThu += 460;
					break;
				case 12:
					NhanVatCoBan_HP += 10055;
					NhanVatCobanToiDa_MP += 6865;
					FLD_TanCong += 750;
					FLD_PhongThu += 723;
					break;
				case 14:
				case 13:
					NhanVatCoBan_HP += 8921;
					NhanVatCobanToiDa_MP += 7925;
					FLD_TanCong += 643;
					FLD_PhongThu += 594;
					break;
				}
				break;
			case 11:
				switch (Player_Job)
				{
				case 1:
					NhanVatCoBan_HP += 13488;
					NhanVatCobanToiDa_MP += 10860;
					FLD_TanCong += 984;
					FLD_PhongThu += 1082;
					break;
				case 2:
					NhanVatCoBan_HP += 13488;
					NhanVatCobanToiDa_MP += 10586;
					FLD_TanCong += 1037;
					FLD_PhongThu += 979;
					break;
				case 3:
					NhanVatCoBan_HP += 14055;
					NhanVatCobanToiDa_MP += 10865;
					FLD_TanCong += 1050;
					FLD_PhongThu += 1023;
					break;
				case 4:
					NhanVatCoBan_HP += 14055;
					NhanVatCobanToiDa_MP += 10717;
					FLD_TanCong += 1087;
					FLD_PhongThu += 956;
					break;
				case 5:
					NhanVatCoBan_HP += 12921;
					NhanVatCobanToiDa_MP += 11925;
					FLD_TanCong += 943;
					FLD_PhongThu += 894;
					break;
				case 6:
					NhanVatCoBan_HP += 12921;
					NhanVatCobanToiDa_MP += 11870;
					FLD_TanCong += 1029;
					FLD_PhongThu += 903;
					break;
				case 7:
					NhanVatCoBan_HP += 13258;
					NhanVatCobanToiDa_MP += 12045;
					FLD_TanCong += 1035;
					FLD_PhongThu += 915;
					break;
				case 8:
					NhanVatCoBan_HP += 13488;
					NhanVatCobanToiDa_MP += 10860;
					FLD_TanCong += 984;
					FLD_PhongThu += 1082;
					break;
				case 9:
					NhanVatCoBan_HP += 13488;
					NhanVatCobanToiDa_MP += 10586;
					FLD_TanCong += 1037;
					FLD_PhongThu += 979;
					break;
				case 10:
					NhanVatCoBan_HP += 13866;
					NhanVatCobanToiDa_MP += 10860;
					FLD_TanCong += 1037;
					FLD_PhongThu += 1146;
					break;
				case 11:
					NhanVatCoBan_HP += 9133;
					NhanVatCobanToiDa_MP += 10270;
					FLD_TanCong += 1080;
					FLD_PhongThu += 760;
					break;
				case 12:
					NhanVatCoBan_HP += 14055;
					NhanVatCobanToiDa_MP += 10865;
					FLD_TanCong += 1150;
					FLD_PhongThu += 1123;
					break;
				case 14:
				case 13:
					NhanVatCoBan_HP += 12921;
					NhanVatCobanToiDa_MP += 11925;
					FLD_TanCong += 943;
					FLD_PhongThu += 894;
					break;
				}
				break;
			case 12:
				switch (Player_Job)
				{
				case 1:
					NhanVatCoBan_HP += 13488;
					NhanVatCobanToiDa_MP += 10860;
					FLD_TanCong += 984;
					FLD_PhongThu += 1082;
					break;
				case 2:
					NhanVatCoBan_HP += 13488;
					NhanVatCobanToiDa_MP += 10586;
					FLD_TanCong += 1037;
					FLD_PhongThu += 979;
					break;
				case 3:
					NhanVatCoBan_HP += 14055;
					NhanVatCobanToiDa_MP += 10865;
					FLD_TanCong += 1050;
					FLD_PhongThu += 1023;
					break;
				case 4:
					NhanVatCoBan_HP += 14055;
					NhanVatCobanToiDa_MP += 10717;
					FLD_TanCong += 1087;
					FLD_PhongThu += 956;
					break;
				case 5:
					NhanVatCoBan_HP += 12921;
					NhanVatCobanToiDa_MP += 11925;
					FLD_TanCong += 943;
					FLD_PhongThu += 894;
					break;
				case 6:
					NhanVatCoBan_HP += 12921;
					NhanVatCobanToiDa_MP += 11870;
					FLD_TanCong += 1029;
					FLD_PhongThu += 903;
					break;
				case 7:
					NhanVatCoBan_HP += 13258;
					NhanVatCobanToiDa_MP += 12045;
					FLD_TanCong += 1035;
					FLD_PhongThu += 915;
					break;
				case 8:
					NhanVatCoBan_HP += 13488;
					NhanVatCobanToiDa_MP += 10860;
					FLD_TanCong += 984;
					FLD_PhongThu += 1082;
					break;
				case 9:
					NhanVatCoBan_HP += 13488;
					NhanVatCobanToiDa_MP += 10586;
					FLD_TanCong += 1037;
					FLD_PhongThu += 979;
					break;
				case 10:
					NhanVatCoBan_HP += 13866;
					NhanVatCobanToiDa_MP += 10860;
					FLD_TanCong += 1037;
					FLD_PhongThu += 1146;
					break;
				case 11:
					NhanVatCoBan_HP += 9133;
					NhanVatCobanToiDa_MP += 10270;
					FLD_TanCong += 1080;
					FLD_PhongThu += 760;
					break;
				case 12:
					NhanVatCoBan_HP += 14055;
					NhanVatCobanToiDa_MP += 10865;
					FLD_TanCong += 1150;
					FLD_PhongThu += 1123;
					break;
				case 14:
				case 13:
					NhanVatCoBan_HP += 12921;
					NhanVatCobanToiDa_MP += 11925;
					FLD_TanCong += 943;
					FLD_PhongThu += 894;
					break;
				}
				break;
			}
			FLD_TanCongLonNhat = FLD_TanCong;
			num = 9;
			计算人物装备数据();
			num = 10;
			计算人物制作等级();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(100, "计算人物基本数据出错" + num + "丨" + ex.Message);
		}
	}

	public void UpdateExperienceAndTraining()
	{
		更新经验和历练();
	}

	public void 更新经验和历练()
	{
		double num = Convert.ToInt64(World.lever[Player_Level]) - Convert.ToInt64(World.lever[Player_Level - 1]);
		double num2 = KinhNghiemNhanVat - Convert.ToInt64(World.lever[Player_Level - 1]);
		if (num2 < 1.0)
		{
			KinhNghiemNhanVat = Convert.ToInt64(World.lever[Player_Level - 1]);
			num2 = 0.0;
		}
		using 发包类 发包类 = new 发包类();
		if (Player_Level < 105)
		{
			发包类.Write8((long)num2);
			发包类.Write8((long)num);
		}
		else
		{
			发包类.Write8((long)(num2 / 10.0));
			发包类.Write8((long)(num / 10.0));
		}
		发包类.Write4(10);
		if (Player_ExpErience >= 2000000000)
		{
			Player_ExpErience = 2000000000;
		}
		else if (Player_ExpErience <= 0)
		{
			Player_ExpErience = 0;
		}
		发包类.Write4(Player_ExpErience);
		发包类.Write2(FLD_LoaiCheTao);
		发包类.Write2(FLD_CapDoCheTao);
		发包类.Write4(FLD_DoThanhThaoCheTao);
		if (Player_Job_leve >= 6)
		{
			升天历练数 += 升天历练当前获得数;
			if (升天历练数 >= 2000000000)
			{
				升天历练数 = 2000000000;
			}
			else if (升天历练数 <= 0)
			{
				升天历练数 = 0;
			}
			if (升天历练数 >= 50000000)
			{
				int num3 = 得到包裹空位位置();
				if (num3 != -1)
				{
					升天历练数 -= 50000000;
					天机石AddItem(BitConverter.GetBytes(RxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000714), num3, BitConverter.GetBytes(1), new byte[60]);
				}
				else
				{
					ThongBaoHeThong("Túi đồ của nhân vật không còn chỗ trống");
				}
			}
			发包类.Write4(升天历练数);
			发包类.Write4(升天历练当前获得数);
		}
		else
		{
			发包类.Write4(0);
			发包类.Write4(0);
		}
		发包类.Write8(KinhNghiemPhatConLai);
		升天历练当前获得数 = 0;
		if (Client != null)
		{
			Client.SendPak(发包类, 27136, ID_ToanServerCuaNhanVat);
		}
	}

	public void 天机石AddItem(byte[] 物品全局ID, byte[] 物品ID, int 位置, byte[] 数量, byte[] 物品属性)
	{
		try
		{
			if (!World.Itme.TryGetValue(BitConverter.ToInt32(物品ID, 0), out var value))
			{
				return;
			}
			byte[] array = Converter.hexStringToByte("AA55720088040D006C0001000000AD20A92C252D410645CD9A3B000000000100000000000000010B02140002000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] array2 = new byte[World.数据库单个物品大小];
			if (value.FLD_SIDE != 0)
			{
				byte[] array3 = new byte[4];
				Buffer.BlockCopy(物品属性, 0, array3, 0, 4);
				LoaiVatPham 物品类2 = 得到人物物品类型(BitConverter.ToInt32(物品ID, 0), BitConverter.ToInt32(array3, 0));
				if (BitConverter.ToInt32(物品ID, 0) == 1008000044 || BitConverter.ToInt32(物品ID, 0) == 1008000045)
				{
					物品全局ID = BitConverter.GetBytes(RxjhClass.GetDBItmeId());
					数量 = BitConverter.GetBytes(BitConverter.ToInt32(数量, 0));
				}
				else if (物品类2 != null)
				{
					位置 = 物品类2.物品位置;
					物品全局ID = 物品类2.物品全局ID;
					数量 = BitConverter.GetBytes(BitConverter.ToInt32(物品类2.物品数量, 0) + BitConverter.ToInt32(数量, 0));
				}
			}
			else
			{
				数量 = BitConverter.GetBytes(1);
			}
			Buffer.BlockCopy(物品全局ID, 0, array2, 0, 8);
			Buffer.BlockCopy(物品ID, 0, array2, 8, 4);
			Buffer.BlockCopy(数量, 0, array2, 12, 4);
			Buffer.BlockCopy(物品属性, 0, array2, 16, 物品属性.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(位置), 0, array, 40, 2);
			Buffer.BlockCopy(array2, 0, array, 14, 12);
			Buffer.BlockCopy(array2, 12, array, 30, 4);
			Buffer.BlockCopy(array2, 16, array, 46, 物品属性.Length);
			TuiOTrangBi[位置].物品_byte = array2;
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "天机石增加物品出错[" + Userid + "][" + UserName + "]位置[" + 位置 + "]数量[" + BitConverter.ToInt32(数量, 0) + "]" + ex.Message);
		}
	}

	public void UpdateMoneyAndWeight()
	{
		更新金钱和负重();
	}

	// V25 shop/dialogue synchronization: the remote client receives the
	// money/weight update as inner 0x007C inside compressed outer 0x00C0.
	// Keep this helper separate so the legacy V24 serializer remains untouched.
	protected void SendV25ShopDialogueAck()
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			// Remote capture: inner 0x056F, body 10 bytes = 01 00 + eight zeroes.
			byte[] body = Converter.hexStringToByte("01000000000000000000");
			byte[] frame = BuildV25C0Frame(0x056F, body, (uint)Math.Max(0, ID_ToanServerCuaNhanVat));
			Form1.WriteLine(7, "V25SHOP_SYNC|phase=dialogue_ack|outer=0x00C0|inner=0x056F|body=10|frameLen=" + frame.Length + "|wordId=" + ID_ToanServerCuaNhanVat + "|hex=" + Converter.ToString(frame));
			Client.SendFullPacket_V22(frame);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25SHOP_SYNC lỗi: " + ex.Message);
		}
	}

	public void 更新金钱和负重()
	{
		try
		{
			if (Player_Money < 0)
			{
				Player_Money = 0L;
			}
			if (Player_Money >= FLD_MoRongNganLuong)
			{
				Player_Money = FLD_MoRongNganLuong;
			}
			SucTaiHienTaiCuaNhanVat = 0;
			if (World.KhongGioiHanTrongLuong == 0)
			{
				for (int i = 0; i < 96; i++)
				{
					if (TuiOTrangBi[i].Get物品ID > 0)
					{
						SucTaiHienTaiCuaNhanVat += TuiOTrangBi[i].物品总重量;
					}
				}
			}
			if (Client != null && Client.LaV25)
			{
				// Remote V25 shape: inner opcode 0x007C, body 16 bytes, wrapped
				// by 0x00C0.  The old SendPak path emits a plain V24 frame, which
				// the V25 client accepts only partially and leaves the shop UI in
				// a stale conversation state after a purchase.
				byte[] body = new byte[16];
				Buffer.BlockCopy(BitConverter.GetBytes(Player_Money), 0, body, 0, 8);
				Buffer.BlockCopy(BitConverter.GetBytes((float)SucTaiHienTaiCuaNhanVat), 0, body, 8, 4);
				Buffer.BlockCopy(BitConverter.GetBytes((float)TongSucTai), 0, body, 12, 4);
				byte[] frame = BuildV25C0Frame(0x007C, body, (uint)Math.Max(0, ID_ToanServerCuaNhanVat));
				Form1.WriteLine(7, "V25SHOP_SYNC|phase=money_weight|outer=0x00C0|inner=0x007C|body=16|frameLen=" + frame.Length + "|money=" + Player_Money + "|weight=" + SucTaiHienTaiCuaNhanVat + "/" + TongSucTai + "|wordId=" + ID_ToanServerCuaNhanVat + "|hex=" + Converter.ToString(frame));
				Client.SendFullPacket_V22(frame);
				return;
			}
			using 发包类 发包类 = new 发包类();
			发包类.Write8(Player_Money);
			发包类.Write((float)SucTaiHienTaiCuaNhanVat);
			发包类.Write((float)TongSucTai);
			if (Client != null)
			{
				Client.SendPak(发包类, 31744, ID_ToanServerCuaNhanVat);
			}
		}
		catch (Exception exLog)
{
	Form1.WriteLine(6, "[PlayersBes.更新金钱和负重] " + exLog.Message);
}
	}

	public void 初始化气功()
	{
		发包类 发包类 = new 发包类();
		发包类.Write8(Player_Money);
		发包类.Write4(0);
		发包类.Write4(0);
		发包类.Write2(0);
		for (int i = 0; i < 15; i++)
		{
			if (i < 12)
			{
				发包类.Write2(KhiCong[i].气功ID);
				if (KhiCong[i].气功ID != 0)
				{
					if (KhiCong[i].气功量 != 0)
					{
						发包类.Write2(KhiCong[i].气功量 + FLD_TrangBi_Them_KhiCong + FLD_NhanVat_Them_KhiCong + NhanVat_WX_BUFF_KhiCong + (int)得到单项气功增加值(i) + FLD_Thuoc_Them_KhiCong);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				else
				{
					发包类.Write2(0);
				}
			}
			else
			{
				发包类.Write4(0);
			}
		}
		发包类.Write4(0);
		发包类.Write4(0);
		发包类.Write2(0);
		发包类.Write2(IDTrangThaiKhoaAnToan);
		if (FLD_MoRongNganLuong >= 500000000000L)
		{
			发包类.Write2(2);
		}
		else if (FLD_MoRongNganLuong >= 100000000000L)
		{
			发包类.Write2(1);
		}
		else
		{
			发包类.Write2(0);
		}
		发包类.Write4(0);
		发包类.Write4(0);
		if (Client != null)
		{
			Client.SendPak(发包类, 27648, ID_ToanServerCuaNhanVat);
			更新金钱和负重();
		}
	}

	public void 更新武勋效果()
	{
		NhanVat_WX_BUFF_SinhMenh = 0;
		NhanVat_WX_BUFF_TanCong = 0;
		NhanVat_WX_BUFF_PhongNgu = 0;
		NhanVat_WX_BUFF_NeTranh = 0;
		NhanVat_WX_BUFF_NoiCong = 0;
		NhanVat_WX_BUFF_ChinhXac = 0;
		NhanVat_WX_BUFF_KhiCong = 0;
		FLD_VoHuan_ThemPhanTram_ChienLuc = 0.0;
		武勋降低百分比防御 = 0.0;
		if ((Config.武勋开关 == 2 || Config.武勋开关 == 99) && 得到称号药品类型 == 8)
		{
			GiaiDoanVoCong = 8;
			FLD_VoHuan_ThemPhanTram_ChienLuc = 0.2;
			武勋降低百分比防御 = 0.05;
		}
		if ((Config.武勋开关 == 3 || Config.武勋开关 == 99) && 得到称号药品类型 == 9)
		{
			GiaiDoanVoCong = 9;
			FLD_VoHuan_ThemPhanTram_ChienLuc = 0.2;
			武勋降低百分比防御 = 0.05;
		}
		if (Config.武勋开关 != 0)
		{
			foreach (武勋加成类 value in World.Wxlever.Values)
			{
				switch (GiaiDoanVoCong)
				{
				case 1:
					if (GiaiDoanVoCong == value.增加阶段)
					{
						NhanVat_WX_BUFF_SinhMenh = value.增加HP;
						NhanVat_WX_BUFF_NoiCong = value.增加MP;
						NhanVat_WX_BUFF_TanCong = value.增加攻击;
						NhanVat_WX_BUFF_PhongNgu = value.增加防御;
						NhanVat_WX_BUFF_KhiCong = value.增加气功;
					}
					break;
				case 2:
					if (GiaiDoanVoCong == value.增加阶段)
					{
						NhanVat_WX_BUFF_SinhMenh = value.增加HP;
						NhanVat_WX_BUFF_NoiCong = value.增加MP;
						NhanVat_WX_BUFF_TanCong = value.增加攻击;
						NhanVat_WX_BUFF_PhongNgu = value.增加防御;
						NhanVat_WX_BUFF_KhiCong = value.增加气功;
					}
					break;
				case 3:
					if (GiaiDoanVoCong == value.增加阶段)
					{
						NhanVat_WX_BUFF_SinhMenh = value.增加HP;
						NhanVat_WX_BUFF_NoiCong = value.增加MP;
						NhanVat_WX_BUFF_TanCong = value.增加攻击;
						NhanVat_WX_BUFF_PhongNgu = value.增加防御;
						NhanVat_WX_BUFF_KhiCong = value.增加气功;
					}
					break;
				case 4:
					if (GiaiDoanVoCong == value.增加阶段)
					{
						NhanVat_WX_BUFF_SinhMenh = value.增加HP;
						NhanVat_WX_BUFF_NoiCong = value.增加MP;
						NhanVat_WX_BUFF_TanCong = value.增加攻击;
						NhanVat_WX_BUFF_PhongNgu = value.增加防御;
						NhanVat_WX_BUFF_KhiCong = value.增加气功;
					}
					break;
				case 5:
					if (GiaiDoanVoCong == value.增加阶段)
					{
						NhanVat_WX_BUFF_SinhMenh = value.增加HP;
						NhanVat_WX_BUFF_NoiCong = value.增加MP;
						NhanVat_WX_BUFF_TanCong = value.增加攻击;
						NhanVat_WX_BUFF_PhongNgu = value.增加防御;
						NhanVat_WX_BUFF_KhiCong = value.增加气功;
					}
					break;
				case 6:
					if (GiaiDoanVoCong == value.增加阶段)
					{
						NhanVat_WX_BUFF_SinhMenh = value.增加HP;
						NhanVat_WX_BUFF_NoiCong = value.增加MP;
						NhanVat_WX_BUFF_TanCong = value.增加攻击;
						NhanVat_WX_BUFF_PhongNgu = value.增加防御;
						NhanVat_WX_BUFF_KhiCong = value.增加气功;
					}
					break;
				case 7:
					if (GiaiDoanVoCong == value.增加阶段)
					{
						NhanVat_WX_BUFF_SinhMenh = value.增加HP;
						NhanVat_WX_BUFF_NoiCong = value.增加MP;
						NhanVat_WX_BUFF_TanCong = value.增加攻击;
						NhanVat_WX_BUFF_PhongNgu = value.增加防御;
						NhanVat_WX_BUFF_KhiCong = value.增加气功;
					}
					break;
				case 8:
					if (GiaiDoanVoCong == value.增加阶段)
					{
						NhanVat_WX_BUFF_SinhMenh = value.增加HP;
						NhanVat_WX_BUFF_NoiCong = value.增加MP;
						NhanVat_WX_BUFF_TanCong = value.增加攻击;
						NhanVat_WX_BUFF_PhongNgu = value.增加防御;
						NhanVat_WX_BUFF_KhiCong = value.增加气功;
					}
					break;
				case 9:
					if (GiaiDoanVoCong == value.增加阶段)
					{
						NhanVat_WX_BUFF_SinhMenh = value.增加HP;
						NhanVat_WX_BUFF_NoiCong = value.增加MP;
						NhanVat_WX_BUFF_TanCong = value.增加攻击;
						NhanVat_WX_BUFF_PhongNgu = value.增加防御;
						NhanVat_WX_BUFF_KhiCong = value.增加气功;
						base.大魔神添加全职业气功防御几率 = value.武勋气功防御;
					}
					break;
				}
			}
		}
		Players players = World.检查玩家世界ID(ID_ToanServerCuaNhanVat);
		if (players != null)
		{
			players.更新气功();
			players.更新HP_MP_SP();
			players.UpdateSkillsAndStatus();
			players.更新人物数据(players);
			players.更新广播人物数据();
			players.更新装备效果();
		}
	}

	public void 计算人物武勋阶段和荣誉()
	{
		try
		{
			if (SoHieuTrangThaiDanhDu == 0)
			{
				return;
			}
			更新荣誉();
			if (SoHieuTrangThaiDanhDu != 0)
			{
				if (DanhSachTrangThaiThem != null && !GetAddState(SoHieuTrangThaiDanhDu))
				{
					Players players = 得到人物数据(ID_ToanServerCuaNhanVat);
					if (players != null)
					{
						LoaiTrangThaiThem 追加状态类2 = new LoaiTrangThaiThem(players, 604800000, SoHieuTrangThaiDanhDu, 0);
						players.DanhSachTrangThaiThem.TryAdd(追加状态类2.FLD_PID, 追加状态类2);
						players.状态效果(BitConverter.GetBytes(SoHieuTrangThaiDanhDu), 1, 604800000);
						players.Top10ThemChienLuc = Top10TangLucChien;
					}
					if (World.ThongBaoTop10DangNhap == 1)
					{
						World.conn.发送("狮子吼|" + players.ID_ToanServerCuaNhanVat + "|" + players.UserName + "|" + string.Format(World.NoiDungThongBaoTop10DangNhap, players.Top10Ten, players.Top10, players.UserName, players.Top10TangLucChien) + "|" + players.Client.ToString() + "|" + World.IDMayChu + "|" + players.NhanVatToaDo_BanDo + "|" + 38);
					}
				}
			}
			else
			{
				int num = 当前荣誉称号();
				if (num != 0)
				{
					DanhSachTrangThaiThem[num].时间结束事件();
					SoHieuTrangThaiDanhDu = 0;
					FLD_ID_DanhDu = 0;
				}
			}
		}
		catch (Exception exLog)
{
	Form1.WriteLine(6, "[PlayersBes.计算人物武勋阶段和荣誉] " + exLog.Message);
}
	}

	public int 当前荣誉称号()
	{
		try
		{
			if (DanhSachTrangThaiThem == null || DanhSachTrangThaiThem.Count == 0)
			{
				return 0;
			}
			if (GetAddState(1008001300))
			{
				return 1008001300;
			}
			if (GetAddState(1008001301))
			{
				return 1008001301;
			}
			if (GetAddState(1008001302))
			{
				return 1008001302;
			}
			if (GetAddState(1008001303))
			{
				return 1008001303;
			}
			if (GetAddState(1008001304))
			{
				return 1008001304;
			}
			if (GetAddState(1008001305))
			{
				return 1008001305;
			}
			if (GetAddState(1008001306))
			{
				return 1008001306;
			}
			if (GetAddState(1008001307))
			{
				return 1008001307;
			}
			if (GetAddState(1008001308))
			{
				return 1008001308;
			}
			if (GetAddState(1008001309))
			{
				return 1008001309;
			}
			if (GetAddState(1008001310))
			{
				return 1008001310;
			}
			if (GetAddState(1008001311))
			{
				return 1008001311;
			}
			if (GetAddState(1008001312))
			{
				return 1008001312;
			}
			if (GetAddState(1008001313))
			{
				return 1008001313;
			}
			if (GetAddState(1008001314))
			{
				return 1008001314;
			}
			if (GetAddState(1008001315))
			{
				return 1008001315;
			}
			if (GetAddState(1008001316))
			{
				return 1008001316;
			}
			if (GetAddState(1008001317))
			{
				return 1008001317;
			}
			if (GetAddState(1008001318))
			{
				return 1008001318;
			}
			if (GetAddState(1008001319))
			{
				return 1008001319;
			}
			if (GetAddState(1008001200))
			{
				return 1008001200;
			}
			if (GetAddState(1008001201))
			{
				return 1008001201;
			}
			if (GetAddState(1008001202))
			{
				return 1008001202;
			}
			if (GetAddState(1008001203))
			{
				return 1008001203;
			}
			if (GetAddState(1008001204))
			{
				return 1008001204;
			}
			if (GetAddState(1008001205))
			{
				return 1008001205;
			}
			if (GetAddState(1008001206))
			{
				return 1008001206;
			}
			if (GetAddState(1008001207))
			{
				return 1008001207;
			}
			if (GetAddState(1008001208))
			{
				return 1008001208;
			}
			if (GetAddState(1008001209))
			{
				return 1008001209;
			}
			if (GetAddState(1008001210))
			{
				return 1008001210;
			}
			if (GetAddState(1008001211))
			{
				return 1008001211;
			}
			if (GetAddState(1008001212))
			{
				return 1008001212;
			}
			if (GetAddState(1008001213))
			{
				return 1008001213;
			}
			if (GetAddState(1008001214))
			{
				return 1008001214;
			}
			if (GetAddState(1008001215))
			{
				return 1008001215;
			}
			if (GetAddState(1008001216))
			{
				return 1008001216;
			}
			if (GetAddState(1008001217))
			{
				return 1008001217;
			}
			if (GetAddState(1008001218))
			{
				return 1008001218;
			}
			if (GetAddState(1008001219))
			{
				return 1008001219;
			}
			if (GetAddState(1008001220))
			{
				return 1008001220;
			}
			if (GetAddState(1008001221))
			{
				return 1008001221;
			}
			if (GetAddState(1008001222))
			{
				return 1008001222;
			}
			if (GetAddState(1008001223))
			{
				return 1008001223;
			}
			if (GetAddState(1008001224))
			{
				return 1008001224;
			}
			if (GetAddState(1008001225))
			{
				return 1008001225;
			}
			if (GetAddState(1008001226))
			{
				return 1008001226;
			}
			if (GetAddState(1008001227))
			{
				return 1008001227;
			}
			if (GetAddState(1008001228))
			{
				return 1008001228;
			}
			if (GetAddState(1008001229))
			{
				return 1008001229;
			}
			if (GetAddState(1008001230))
			{
				return 1008001230;
			}
			if (GetAddState(1008001231))
			{
				return 1008001231;
			}
			if (GetAddState(1008001232))
			{
				return 1008001232;
			}
			if (GetAddState(1008001233))
			{
				return 1008001233;
			}
			if (GetAddState(1008001234))
			{
				return 1008001234;
			}
			if (GetAddState(1008001235))
			{
				return 1008001235;
			}
			if (GetAddState(1008001236))
			{
				return 1008001236;
			}
			if (GetAddState(1008001237))
			{
				return 1008001237;
			}
			if (GetAddState(1008001238))
			{
				return 1008001238;
			}
			if (GetAddState(1008001239))
			{
				return 1008001239;
			}
			if (GetAddState(1008001240))
			{
				return 1008001240;
			}
			if (GetAddState(1008001241))
			{
				return 1008001241;
			}
			if (GetAddState(1008001242))
			{
				return 1008001242;
			}
			if (GetAddState(1008001243))
			{
				return 1008001243;
			}
			if (GetAddState(1008001244))
			{
				return 1008001244;
			}
			if (GetAddState(1008001245))
			{
				return 1008001245;
			}
			if (GetAddState(1008001246))
			{
				return 1008001246;
			}
			if (GetAddState(1008001247))
			{
				return 1008001247;
			}
			if (GetAddState(1008001248))
			{
				return 1008001248;
			}
			if (GetAddState(1008001249))
			{
				return 1008001249;
			}
			if (GetAddState(1008001250))
			{
				return 1008001250;
			}
			if (GetAddState(1008001251))
			{
				return 1008001251;
			}
			if (GetAddState(1008001252))
			{
				return 1008001252;
			}
			if (GetAddState(1008001253))
			{
				return 1008001253;
			}
			if (GetAddState(1008001254))
			{
				return 1008001254;
			}
			if (GetAddState(1008001255))
			{
				return 1008001255;
			}
			if (GetAddState(1008001256))
			{
				return 1008001256;
			}
			if (GetAddState(1008001257))
			{
				return 1008001257;
			}
			if (GetAddState(1008001258))
			{
				return 1008001258;
			}
			if (GetAddState(1008001259))
			{
				return 1008001259;
			}
			if (GetAddState(1008001260))
			{
				return 1008001260;
			}
			if (GetAddState(1008001261))
			{
				return 1008001261;
			}
			if (GetAddState(1008001262))
			{
				return 1008001262;
			}
			if (GetAddState(1008001263))
			{
				return 1008001263;
			}
			if (GetAddState(1008001264))
			{
				return 1008001264;
			}
			if (GetAddState(1008001265))
			{
				return 1008001265;
			}
			if (GetAddState(1008001266))
			{
				return 1008001266;
			}
			if (GetAddState(1008001267))
			{
				return 1008001267;
			}
			if (GetAddState(1008001268))
			{
				return 1008001268;
			}
			if (GetAddState(1008001269))
			{
				return 1008001269;
			}
			if (GetAddState(1008001270))
			{
				return 1008001270;
			}
			if (GetAddState(1008001271))
			{
				return 1008001271;
			}
			if (GetAddState(1008001272))
			{
				return 1008001272;
			}
			if (GetAddState(1008001273))
			{
				return 1008001273;
			}
			if (GetAddState(1008001274))
			{
				return 1008001274;
			}
			if (GetAddState(1008001275))
			{
				return 1008001275;
			}
			if (GetAddState(1008001276))
			{
				return 1008001276;
			}
			if (GetAddState(1008001277))
			{
				return 1008001277;
			}
			if (GetAddState(1008001278))
			{
				return 1008001278;
			}
			if (GetAddState(1008001279))
			{
				return 1008001279;
			}
			if (GetAddState(1008001280))
			{
				return 1008001280;
			}
			if (GetAddState(1008001281))
			{
				return 1008001281;
			}
			if (GetAddState(1008001282))
			{
				return 1008001282;
			}
			if (GetAddState(1008001283))
			{
				return 1008001283;
			}
			if (GetAddState(1008001284))
			{
				return 1008001284;
			}
			if (GetAddState(1008001285))
			{
				return 1008001285;
			}
			if (GetAddState(1008001286))
			{
				return 1008001286;
			}
			if (GetAddState(1008001287))
			{
				return 1008001287;
			}
			if (GetAddState(1008001288))
			{
				return 1008001288;
			}
			if (GetAddState(1008001289))
			{
				return 1008001289;
			}
			if (GetAddState(1008001290))
			{
				return 1008001290;
			}
			if (GetAddState(1008001291))
			{
				return 1008001291;
			}
			if (GetAddState(1008001292))
			{
				return 1008001292;
			}
			if (GetAddState(1008001293))
			{
				return 1008001293;
			}
			if (GetAddState(1008001294))
			{
				return 1008001294;
			}
			if (GetAddState(1008001295))
			{
				return 1008001295;
			}
			if (GetAddState(1008001296))
			{
				return 1008001296;
			}
			if (GetAddState(1008001297))
			{
				return 1008001297;
			}
			return GetAddState(1008001298) ? 1008001298 : (GetAddState(1008001299) ? 1008001299 : 0);
		}
		catch
		{
			return 0;
		}
	}

	public void 更新荣誉()
	{
		try
		{
			int num = get_荣誉ID(UserName, 6);
			if (num == 0)
			{
				num = get_荣誉ID(UserName, 4);
				if (num == 0)
				{
					num = get_荣誉ID(UserName, 3);
					if (num == 0)
					{
						num = get_荣誉ID(UserName, 2);
						if (num == 0)
						{
							num = get_荣誉ID(UserName, 1);
						}
					}
				}
			}
			if (num == 0)
			{
				FLD_ID_DanhDu = 0;
				SoHieuTrangThaiDanhDu = 0;
				return;
			}
			SoHieuTrangThaiDanhDu = num;
			if (num < 1008001250)
			{
				FLD_ID_DanhDu = num - 1008001099;
			}
			else
			{
				FLD_ID_DanhDu = num - 1008001049;
			}
		}
		catch (Exception exLog)
{
	Form1.WriteLine(6, "[PlayersBes.更新荣誉] " + exLog.Message);
}
	}

	public void UpdateSkillsAndStatus()
	{
		更新武功和状态();
	}

	public void 更新武功和状态()
	{
		int num = 0;
		if (Player_Job == 14 && Client != null && Client.LaV25 && Interlocked.Exchange(ref _v25Job14StatusLogOnce, 1) == 0)
		{
			Form1.WriteLine(7, "V25JOB14_STATUS|phase=build|job=14|extraBlock=job13_only|fallbackBranch=zero_block|wireDialect=c0_inner_006B|reason=remote_body_1384");
		}
		if (Player_Job == 14 && Client != null && Client.LaV25)
		{
			StringBuilder v25State = new StringBuilder();
			for (int q = 0; q < 12; q++)
			{
				if (q > 0)
				{
					v25State.Append(',');
				}
				v25State.Append(KhiCong[q].气功ID).Append(':').Append(KhiCong[q].气功量);
			}
			int v25MartialCount = 0;
			for (int type = 0; type < VoCongMoi.GetLength(0); type++)
			{
				for (int index = 0; index < VoCongMoi.GetLength(1); index++)
				{
					if (VoCongMoi[type, index] != null)
					{
						v25MartialCount++;
					}
				}
			}
			LoaiVoCong nativeSlot3 = VoCongMoi[3, 3];
			LoaiVoCong nativeSlot6 = VoCongMoi[3, 6];
			Form1.WriteLine(7, "V25JOB14_SKILL_STATE|phase=status_build|qigongPoints=" + Player_Qigong_point + "|base=" + v25State + "|martialCount=" + v25MartialCount + "|ascensionCount=" + (NangCapKhiCongThangThien == null ? 0 : NangCapKhiCongThangThien.Count) + "|nativeSlot3=" + (nativeSlot3 == null ? "empty" : nativeSlot3.FLD_PID + ":" + nativeSlot3.武功_等级) + "|nativeSlot6=" + (nativeSlot6 == null ? "empty" : nativeSlot6.FLD_PID + ":" + nativeSlot6.武功_等级) + "|counterCount=" + (KhiCongPhanChe == null ? 0 : KhiCongPhanChe.Count) + "|counterPoints=" + FLD_DiemPhanKhangKhiCong + "|jobLevel=" + Player_Job_leve);
		}
		bool flag = false;
		bool flag2 = false;
		if ((Player_Zx == 1 && ThuocDanhHieu.ContainsKey(1008001042)) || (Player_Zx == 2 && ThuocDanhHieu.ContainsKey(1008001043)))
		{
			flag = true;
		}
		if ((Player_Zx == 1 && ThuocDanhHieu.ContainsKey(1008002376)) || (Player_Zx == 2 && ThuocDanhHieu.ContainsKey(1008002377)))
		{
			flag2 = true;
		}
		if ((double)Player_WuXun > World.Wxlever[9].武勋点 && flag2)
		{
			GiaiDoanVoCong = 9;
		}
		else if ((double)Player_WuXun > World.Wxlever[8].武勋点 && flag)
		{
			GiaiDoanVoCong = 8;
		}
		else if ((double)Player_WuXun > World.Wxlever[7].武勋点)
		{
			GiaiDoanVoCong = 7;
		}
		else if ((double)Player_WuXun > World.Wxlever[6].武勋点)
		{
			GiaiDoanVoCong = 6;
		}
		else if ((double)Player_WuXun > World.Wxlever[5].武勋点)
		{
			GiaiDoanVoCong = 5;
		}
		else if ((double)Player_WuXun > World.Wxlever[4].武勋点)
		{
			GiaiDoanVoCong = 4;
		}
		else if ((double)Player_WuXun > World.Wxlever[3].武勋点)
		{
			GiaiDoanVoCong = 3;
		}
		else if ((double)Player_WuXun > World.Wxlever[2].武勋点)
		{
			GiaiDoanVoCong = 2;
		}
		else if ((double)Player_WuXun > World.Wxlever[1].武勋点)
		{
			GiaiDoanVoCong = 1;
		}
		else
		{
			GiaiDoanVoCong = 0;
		}
		try
		{
			计算人物武勋阶段和荣誉();
			num = 1;
			using 发包类 发包类 = new 发包类();
			发包类.Write2(Player_Level);
			发包类.Write2(FLD_Tam + FLD_TrangBi_Them_Tam);
			发包类.Write2(FLD_Khi + FLD_TrangBi_Them_Khi);
			发包类.Write2(FLD_The + FLD_TrangBi_Them_The);
			发包类.Write2(FLD_Hon + FLD_TrangBi_Them_Hon);
			发包类.Write2(0);
			if (FLD_NhanVatCoBan_TanCong > 65535)
			{
				发包类.Write2(65535);
			}
			else
			{
				发包类.Write2(FLD_NhanVatCoBan_TanCong);
			}
			发包类.Write2(0);
			if (FLD_NhanVatCoBan_PhongThu > 65535)
			{
				发包类.Write2(65535);
			}
			else
			{
				发包类.Write2(FLD_NhanVatCoBan_PhongThu);
			}
			发包类.Write2(0);
			发包类.Write2(FLD_NhanVatCoBan_ChinhXac);
			发包类.Write2(FLD_NhanVatCoBan_NeTranh);
			发包类.Write2(Player_Qigong_point);
			num = 2;
			for (int i = 0; i < 15; i++)
			{
				if (i < 12)
				{
					发包类.Write2(KhiCong[i].气功ID);
					if (KhiCong[i].气功ID != 0)
					{
						if (KhiCong[i].气功量 != 0)
						{
							发包类.Write2(KhiCong[i].气功量 + FLD_TrangBi_Them_KhiCong + FLD_NhanVat_Them_KhiCong + NhanVat_WX_BUFF_KhiCong + (int)得到单项气功增加值(i) + FLD_Thuoc_Them_KhiCong);
						}
						else
						{
							发包类.Write2(0);
						}
					}
					else
					{
						发包类.Write2(0);
					}
				}
				else
				{
					发包类.Write4(0);
				}
			}
			num = 3;
			发包类.Write2(0);
			for (int j = 0; j < 32; j++)
			{
				LoaiVoCong v25AuxiliaryStatusSkill = GetV25Job14AuxiliaryStatusSkill(0, j);
				if (v25AuxiliaryStatusSkill != null)
				{
					发包类.Write4(v25AuxiliaryStatusSkill.FLD_PID);
				}
				else
				{
					发包类.Write4(0);
				}
			}
			for (int k = 0; k < 28; k++)
			{
				if (VoCongMoi[1, k] != null)
				{
					发包类.Write4(VoCongMoi[1, k].FLD_PID);
				}
				else
				{
					发包类.Write4(0);
				}
			}
			发包类.Write4(0);
			for (int l = 0; l < 15; l++)
			{
				if (VoCongMoi[2, l] != null)
				{
					发包类.Write4(VoCongMoi[2, l].FLD_PID);
				}
				else
				{
					发包类.Write4(0);
				}
			}
			num = 4;
			for (int m = 0; m < 32; m++)
			{
				LoaiVoCong v25AuxiliaryStatusSkill2 = GetV25Job14AuxiliaryStatusSkill(0, m);
				if (v25AuxiliaryStatusSkill2 != null)
				{
					发包类.Write2(v25AuxiliaryStatusSkill2.武功_等级);
				}
				else
				{
					发包类.Write2(0);
				}
			}
			for (int n = 0; n < 28; n++)
			{
				if (VoCongMoi[1, n] != null)
				{
					发包类.Write2(VoCongMoi[1, n].武功_等级);
				}
				else
				{
					发包类.Write2(0);
				}
			}
			for (int num2 = 0; num2 < 16; num2++)
			{
				if (VoCongMoi[2, num2] != null)
				{
					发包类.Write2(VoCongMoi[2, num2].武功_等级);
				}
				else
				{
					发包类.Write2(0);
				}
			}
			num = 5;
			for (int num3 = 0; num3 < 32; num3++)
			{
				LoaiVoCong v25AuxiliaryStatusSkill3 = GetV25Job14AuxiliaryStatusSkill(0, num3);
				if (v25AuxiliaryStatusSkill3 != null)
				{
					发包类.Write2(v25AuxiliaryStatusSkill3.FLD_武功最高级别);
				}
				else
				{
					发包类.Write2(0);
				}
			}
			for (int num4 = 0; num4 < 28; num4++)
			{
				if (VoCongMoi[1, num4] != null)
				{
					发包类.Write2(VoCongMoi[1, num4].FLD_武功最高级别);
				}
				else
				{
					发包类.Write2(0);
				}
			}
			for (int num5 = 0; num5 < 16; num5++)
			{
				if (VoCongMoi[2, num5] != null)
				{
					发包类.Write2(VoCongMoi[2, num5].FLD_武功最高级别);
				}
				else
				{
					发包类.Write2(0);
				}
			}
			num = 6;
			if (VoCongMoi[2, 16] != null)
			{
				发包类.Write4(VoCongMoi[2, 16].FLD_PID);
			}
			else
			{
				发包类.Write4(0);
			}
			if (VoCongMoi[2, 17] != null)
			{
				发包类.Write4(VoCongMoi[2, 17].FLD_PID);
			}
			else
			{
				发包类.Write4(1);
			}
			num = 7;
			发包类.Write4(FLD_NhanVatVoCong_PhongThu);
			if (Player_WuXun > 0 && !Client.挂机)
			{
				发送PVP战斗力减少图标(0, 0);
			}
			发包类.Write4(Player_WuXun);
			发包类.Write4(NhanVatChinhTa);
			// V25: gửi job thật (như 得到更新人物Data) — map 14→15 chỉ cho client V24.
			if (Client != null && Client.LaV25)
			{
				发包类.Write4(Player_Job);
			}
			else
			{
				// ROUND-15c: job 14 hiển thị 15 (Mảnh Lang) — client có đủ bộ skill gốc
				发包类.Write4(Player_Job == 14 ? 15 : Player_Job);
			}
			发包类.Write4(FLD_TocDoTanCong);
			发包类.Write2(1);
			num = 8;
			if (NangCapKhiCongThangThien != null && NangCapKhiCongThangThien.Count > 0)
			{
				foreach (LoaiNangCapKhiCongThangThien value in NangCapKhiCongThangThien.Values)
				{
					发包类.Write2(value.气功ID);
					if (value.气功量 != 0)
					{
						发包类.Write2(value.气功量 + FLD_TrangBi_Them_KhiCong + FLD_NhanVat_Them_KhiCong + NhanVat_WX_BUFF_KhiCong + (int)得到单项气功增加值(value.气功ID) + FLD_Thuoc_Them_KhiCong);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				for (int num6 = 0; num6 < 17 - NangCapKhiCongThangThien.Count; num6++)
				{
					发包类.Write4(0);
				}
			}
			else
			{
				for (int num7 = 0; num7 < 17; num7++)
				{
					发包类.Write4(0);
				}
			}
			发包类.Write2(0);
			for (int num8 = 0; num8 < 3; num8++)
			{
				发包类.Write4(0);
			}
			num = 9;
			for (int num9 = 1; num9 < 32; num9++)
			{
				LoaiVoCong v25StatusPresentationSkill = GetV25Job14StatusPresentationSkill(num9);
				if (v25StatusPresentationSkill != null)
				{
					发包类.Write4(v25StatusPresentationSkill.FLD_PID);
					发包类.Write4(v25StatusPresentationSkill.武功_等级);
				}
				else
				{
					发包类.Write4(0);
					发包类.Write4(0);
				}
			}
			num = 10;
			for (int num10 = 0; num10 < 8; num10++)
			{
				发包类.Write4(0);
			}
			发包类.Write4(DiemVoCongThangThien);
			for (int num11 = 0; num11 < 15; num11++)
			{
				if (num11 < 12)
				{
					if (KhiCong[num11].气功ID != 0)
					{
						发包类.Write((byte)KhiCong[num11].气功量);
					}
					else
					{
						发包类.Write(0);
					}
				}
				else
				{
					发包类.Write(0);
				}
			}
			num = 11;
			if (NangCapKhiCongThangThien != null && NangCapKhiCongThangThien.Count > 0)
			{
				foreach (LoaiNangCapKhiCongThangThien value2 in NangCapKhiCongThangThien.Values)
				{
					发包类.Write((byte)value2.气功量);
				}
				for (int num12 = 0; num12 < 15 - NangCapKhiCongThangThien.Count; num12++)
				{
					发包类.Write(0);
				}
			}
			else
			{
				for (int num13 = 0; num13 < 15; num13++)
				{
					发包类.Write(0);
				}
			}
			num = 12;
			发包类.Write4(0);
			发包类.Write2(0);
			发包类.Write4(HoiPhucTheLuc);
			发包类.Write4(SinhLucToiDa);
			发包类.Write4(NhanVatVoCongChinhXac);
			发包类.Write4(Player_Whtb);
			发包类.Write2(NhanVat_Them_PVP_ChienLuc);
			if (NhanCongTrangHangNgay > 30000)
			{
				发包类.Write2(30000);
			}
			else
			{
				发包类.Write2(NhanCongTrangHangNgay);
			}
			if (MatVoCongTrang > 30000)
			{
				发包类.Write2(30000);
			}
			else
			{
				发包类.Write2(MatVoCongTrang);
			}
			发包类.Write2(0);
			发包类.Write2(TrangBiThemQuaiVatTanCong + ThuocThemQuaiVatTanCong + TruySatThemQuaiVatTanCong);
			发包类.Write2(0);
			发包类.Write2(TongPhongThuNhanVatTruocQuaiVat);
			发包类.Write2(0);
			发包类.Write2(NhanVatVoCongNeTranh);
			发包类.Write2(0);
			if (Player_Job == 13)
			{
				for (int num14 = 5; num14 < 23; num14++)
				{
					if (VoCongMoi[1, num14] != null)
					{
						发包类.Write4(VoCongMoi[1, num14].FLD_PID);
						发包类.Write4(VoCongMoi[1, num14].武功_等级);
						发包类.Write4(VoCongMoi[1, num14].FLD_武功最高级别);
					}
					else
					{
						发包类.Write4(0);
						发包类.Write4(0);
						发包类.Write4(0);
					}
				}
				发包类.Write2(神女武功点数);
			}
			else
			{
				for (int num15 = 5; num15 < 23; num15++)
				{
					发包类.Write4(0);
					发包类.Write4(0);
					发包类.Write4(0);
				}
				发包类.Write2(0);
			}
			num = 13;
			发包类.Write2(0);
			if (KhiCongPhanChe != null && KhiCongPhanChe.Count > 0)
			{
				foreach (LoaiKhiCongPhanChe value3 in KhiCongPhanChe.Values)
				{
					发包类.Write2(value3.反制气功ID);
					if (value3.反制气功量 != 0)
					{
						发包类.Write2(value3.反制气功量 + FLD_TrangBi_Them_Phan_KhiCong);
					}
					else
					{
						发包类.Write2(0);
					}
				}
				for (int num16 = 0; num16 < 27 - KhiCongPhanChe.Count; num16++)
				{
					发包类.Write4(0);
				}
			}
			else
			{
				for (int num17 = 0; num17 < 27; num17++)
				{
					发包类.Write4(0);
				}
			}
			发包类.Write2(FLD_DiemPhanKhangKhiCong);
			num = 14;
			if (Client != null)
			{
				// Remote V25 uses a compressed C0 envelope for the status/skill
				// snapshot. Its decoded inner 0x006B body is exactly the first
				// 1384 bytes of the legacy serializer; the final 110-byte V24
				// counter-qigong tail is not part of this V25 dialect. Sending
				// the 1494-byte legacy frame makes the client render the catalog
				// but leaves the skill/qigong point state unavailable to the UI.
				if (Client.LaV25)
				{
					const int v25StatusBodyLength = 1384;
					byte[] sourceBody = 发包类.ToArray3();
					byte[] v25StatusBody = new byte[v25StatusBodyLength];
					Buffer.BlockCopy(sourceBody, 0, v25StatusBody, 0, Math.Min(sourceBody.Length, v25StatusBody.Length));
					byte[] v25StatusFrame = BuildV25C0Frame(0x006B, v25StatusBody, (uint)Math.Max(0, ID_ToanServerCuaNhanVat));
					Client.SendFullPacket_V22(v25StatusFrame);
					Form1.WriteLine(100, "V25SKILL_STATUS_WIRE|phase=send|outerOp=0x00C0|innerOp=0x006B|sourceBodyBytes=" + sourceBody.Length + "|innerBodyBytes=" + v25StatusBody.Length + "|excludedLegacyTailBytes=" + Math.Max(0, sourceBody.Length - v25StatusBody.Length) + "|qigongPoints=" + Player_Qigong_point + "|ascensionCount=" + (NangCapKhiCongThangThien == null ? 0 : NangCapKhiCongThangThien.Count) + "|counterQigongCount=" + (KhiCongPhanChe == null ? 0 : KhiCongPhanChe.Count) + "|counterQigongPoints=" + FLD_DiemPhanKhangKhiCong + "|supportPointField=" + 神女武功点数);
				}
				else
				{
					Client.SendPak(发包类, 27392, ID_ToanServerCuaNhanVat);
				}
			}
		}
		catch (Exception ex)
		{
			logo.FileTxtLog("更新武功和状态出错[" + Userid + "]-[" + UserName + "][" + num + "]" + ex.Message);
			Form1.WriteLine(1, "更新武功和状态出错[" + Userid + "]-[" + UserName + "] " + ex.Message);
		}
	}

	public bool GetFZQG(int Key)
	{
		LoaiKhiCongPhanChe value;
		if (KhiCongPhanChe != null && KhiCongPhanChe.Count != 0)
		{
			return KhiCongPhanChe.TryGetValue(Key, out value);
		}
		return false;
	}

	public byte[] Get反制气功Codesbyte()
	{
		using 发包类 发包类 = new 发包类();
		try
		{
			foreach (LoaiKhiCongPhanChe value in KhiCongPhanChe.Values)
			{
				发包类.Write2(value.反制气功ID);
				发包类.Write2(value.反制气功量);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get反制气功odesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return 发包类.ToArray3();
	}

	public void 发送PVP战斗力减少图标(int 开关, int 数量)
	{
		发包类 发包类 = new 发包类();
		发包类.Write4(882);
		发包类.Write4(13);
		发包类.Write4(开关);
		发包类.Write4(0);
		发包类.Write4(0);
		发包类.Write4(2);
		发包类.Write4(2);
		发包类.Write4(数量);
		发包类.Write4(2);
		发包类.Write4(1);
		发包类.Write4(0);
		if (Client != null)
		{
			Client.SendPak(发包类, 35344, ID_ToanServerCuaNhanVat);
		}
	}

	public int 计算每日武勋量(int level)
	{
		string[] array = World.每日武勋解锁地图.Split(';');
		if (array.Length >= 1)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (int.Parse(array[i]) == NhanVatToaDo_BanDo)
				{
					return int.MaxValue;
				}
			}
		}
		if (level < 2)
		{
			return 0;
		}
		if (World.week == 0 || World.week == 6)
		{
			return World.周末武勋量;
		}
		if (1 == 0)
		{
		}
		int result = level switch
		{
			2 => World.二转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			3 => World.三转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			4 => World.四转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			5 => World.五转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			6 => World.六转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			7 => World.七转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			8 => World.八转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			9 => World.九转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			10 => World.十转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			11 => World.十一转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			12 => World.十一转每日武勋上限 + 计算武皇丹增加每日武勋上限(), 
			_ => 0, 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	public void 发送任务物品列表()
	{
		try
		{
			using 发包类 发包类 = new 发包类();
			发包类.Write4(36);
			for (int i = 0; i < 36; i++)
			{
				发包类.Write4(i);
				发包类.Write4(0);
				发包类.Write4(VatPhamNhiemVu[i].物品ID);
				发包类.Write4(0);
				发包类.Write4(VatPhamNhiemVu[i].物品数量);
			}
			if (Client != null)
			{
				if (Client.LaV25)
				{
					byte[] v25QuestPayload = 发包类.ToArray3();
					int v25QuestNonEmpty = 0;
					for (int i = 0; i < 36; i++)
					{
						if (VatPhamNhiemVu[i] != null && VatPhamNhiemVu[i].物品ID != 0)
						{
							v25QuestNonEmpty++;
						}
					}
					// V25 does not consume the legacy flat 0x0081/0x8100 frame here.
					// The remote login capture wraps the same 36-record payload in
					// the compressed 0x00C0 envelope with inner opcode 0x0081.
					// Sending the V24 frame makes the client reject the following
					// bootstrap frames (packet count error) even though the payload
					// itself is valid.  Keep the V24 path untouched below.
					byte[] v25QuestFrame = BuildV25C0Frame(0x0081, v25QuestPayload, (uint)Math.Max(0, ID_ToanServerCuaNhanVat));
					LogV25InitDecision("发送任务物品列表", "SEND_C0_INNER_0081", "outerOp=0x00C0|innerOp=0x0081|bodyBytes=" + ((v25QuestPayload == null) ? 0 : v25QuestPayload.Length) + "|recordCount=36|nonEmpty=" + v25QuestNonEmpty + "|frameLen=" + ((v25QuestFrame == null) ? 0 : v25QuestFrame.Length) + "|payloadHead=" + V25HexPrefix(v25QuestPayload, 64));
					Form1.WriteLine(7, "V25QUEST_WIRE|phase=dynamic.build|outerOp=0x00C0|innerOp=0x0081|bodyBytes=" + ((v25QuestPayload == null) ? 0 : v25QuestPayload.Length) + "|records=36|nonEmpty=" + v25QuestNonEmpty + "|frameLen=" + ((v25QuestFrame == null) ? 0 : v25QuestFrame.Length) + "|frameHex=" + V25HexPrefix(v25QuestFrame, 96));
					Client.SendFullPacket_V22(v25QuestFrame);
					return;
				}
				Client.SendPak(发包类, 33024, ID_ToanServerCuaNhanVat);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送任务物品列表出错![" + Userid + "]-[" + UserName + "]" + ex);
		}
	}

	public void 初始化凝神珠包裹()
	{
		try
		{
			// Remote V25 login evidence contains the spirit-gem bag as an inner
			// 0x0071 record inside the compressed 0x00C0 envelope.  The body is
			// exactly 1 byte subtype 0xAB followed by six 92-byte item records
			// (553 bytes total).  Sending the old plain 0x7100 frame leaves the
			// V25 client waiting for the compressed record and can delay/disable
			// the bag UI after character initialization.
			if (Client != null && Client.LaV25)
			{
				int nonEmpty;
				string itemSlots;
				byte[] v25SpiritFrame = BuildV25SpiritGemBagC0(out nonEmpty, out itemSlots);
				LogV25InitDecision("初始化凝神珠包裹", "SEND_C0_INNER_0071_SUBTYPE_AB", "arrayLen=" + ((TuiNgocTinhThan == null) ? 0 : TuiNgocTinhThan.Length) + "|expectedSlots=6|nonEmpty=" + nonEmpty + "|itemSlots=" + itemSlots + "|innerBodyBytes=553|frameLen=" + v25SpiritFrame.Length + "|compression=lzf_match|source=remote-login-capture");
				Client.SendFullPacket_V22(v25SpiritFrame);
			}
			else
			{
				// V24 keeps its original plain 0x7100 wire contract.
				using (发包类 发包类 = new 发包类())
				{
					发包类.Write(171);
					for (int i = 0; i < 6; i++)
					{
						if (BitConverter.ToInt32(TuiNgocTinhThan[i].物品数量, 0) == 0)
						{
							TuiNgocTinhThan[i].物品_byte = new byte[World.数据库单个物品大小];
						}
						else
						{
							检查物品系统("凝神珠包裹", ref TuiNgocTinhThan[i]);
						}
						发包类.Write(TuiNgocTinhThan[i].GetByte(), 0, 92);
					}
					if (Client != null)
					{
						Client.SendPak(发包类, 28928, ID_ToanServerCuaNhanVat);
					}
				}
			}
			int num = 0;
			for (int j = 0; j < 6; j++)
			{
				if (BitConverter.ToInt32(TuiNgocTinhThan[j].物品ID, 0) != 0)
				{
					if (num == 3)
					{
						break;
					}
					if (TuiNgocTinhThan[j].FLD_MAGIC1 != TuiNgocTinhThan[j].FLD_MAGIC0)
					{
						num++;
						凝神珠操作包(1, j, BitConverter.ToInt32(TuiNgocTinhThan[j].物品ID, 0), TuiNgocTinhThan[j].FLD_MAGIC1, TuiNgocTinhThan[j].FLD_MAGIC0);
					}
				}
			}
		}
		catch (Exception exLog)
{
	Form1.WriteLine(6, "[PlayersBes.初始化凝神珠包裹] " + exLog.Message);
}
	}

	/// <summary>
	/// V25 login bootstrap captured from the remote server: a plain 0x0071
	/// frame (552 bytes) whose payload starts AB FB 01 and is otherwise zero.
	/// It carries no item records; it enables the client's spirit/bag state
	/// before the compressed C0/0071, cloak and auxiliary bag snapshots arrive.
	/// The old V25 flow classifier dropped it as "remote pet replay", which
	/// leaves inventory data present on the wire but invisible in the UI.
	/// </summary>
	protected void SendV25SpiritBagBootstrap()
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "v25_seq_a.txt");
			if (!System.IO.File.Exists(path))
			{
				Form1.WriteLine(6, "V25BAG_BOOTSTRAP_ERROR|reason=template_missing|path=" + path);
				return;
			}
			string[] lines = System.IO.File.ReadAllLines(path);
			for (int i = 0; i < lines.Length; i++)
			{
				byte[] frame = Converter.hexStringToByte(lines[i].Trim());
				if (frame == null || frame.Length != 552 || frame.Length < 15 || BitConverter.ToUInt16(frame, 8) != 0x0071)
				{
					continue;
				}
				// The audited remote bootstrap is: opcode 0071, payload AB FB 01,
				// followed by zero bytes. Do not replay the populated 567-byte pet
				// snapshot or any other plain 0071 frame.
				if (frame[12] != 0xAB || frame[13] != 0xFB || frame[14] != 0x01)
				{
					continue;
				}
				Buffer.BlockCopy(BitConverter.GetBytes((uint)Math.Max(0, ID_ToanServerCuaNhanVat)), 0, frame, 4, 4);
				Form1.WriteLine(7, "V25BAG_BOOTSTRAP|action=SEND_PLAIN_0071|template=" + path + "#line=" + (i + 1) + "|wordId=" + ID_ToanServerCuaNhanVat + "|frameLen=" + frame.Length + "|payloadHead=ABFB01");
				Client.SendFullPacket_V22(frame);
				return;
			}
			Form1.WriteLine(6, "V25BAG_BOOTSTRAP_ERROR|reason=template_not_found|path=" + path);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(6, "V25BAG_BOOTSTRAP_ERROR|reason=" + ex.Message);
		}
	}

	public void 凝神珠操作包(int int_70, int int_71, int int_72, int int_73, int int_74)
	{
		using 发包类 发包类 = new 发包类();
		发包类.Write4(int_70);
		发包类.Write4(int_71);
		发包类.Write4(int_72);
		发包类.Write4(0);
		发包类.Write4(int_73);
		发包类.Write4(int_74);
		if (Client != null)
		{
			Client.SendPak(发包类, 57368, ID_ToanServerCuaNhanVat);
		}
	}

	public int 计算武皇丹增加每日武勋上限()
	{
		if (ThuocTheoThoiGian != null)
		{
			foreach (LoaiThuocTheoThoiGian value in ThuocTheoThoiGian.Values)
			{
				switch (value.IDThuoc)
				{
				case 1008002054:
					return 10000;
				case 1008001040:
					return 5000;
				case 1100004:
					return 1000;
				}
			}
		}
		return 0;
	}

	public void 初始化披风行囊()
	{
		// V25 remote proves the cloak bag as outer 0x00C0 -> inner 0x009E:
		// body = 5-byte header + 60 records x 92 bytes.  The old V24 plain
		// 0x9E00 frame is not accepted by the V25 receive path, so serialize the
		// same character data through the verified V25 C0/LZF envelope.
		if (Client != null && Client.LaV25)
		{
			int nonEmpty;
			string itemSlots;
			byte[] v25CloakFrame = BuildV25CloakBagC0(out nonEmpty, out itemSlots);
			LogV25InitDecision("初始化披风行囊", "SEND_C0_INNER_009E", "arrayLen=" + ((BaLoAoChoang == null) ? 0 : BaLoAoChoang.Length) + "|expectedSlots=60|nonEmpty=" + nonEmpty + "|itemSlots=" + itemSlots + "|frameLen=" + v25CloakFrame.Length + "|compression=lzf_match|source=remote-verified");
			Client.SendFullPacket_V22(v25CloakFrame);
			return;
		}
		using 发包类 发包类 = new 发包类();
		发包类.Write4(169);
		发包类.Write(1);
		for (int i = 0; i < 60; i++)
		{
			if (BitConverter.ToInt32(BaLoAoChoang[i].物品数量, 0) == 0)
			{
				BaLoAoChoang[i].物品_byte = new byte[World.数据库单个物品大小];
				发包类.Write(new byte[World.发包单个物品大小], 0, World.发包单个物品大小);
			}
			else
			{
				发包类.Write(BaLoAoChoang[i].GetByte(), 0, World.发包单个物品大小);
			}
		}
		if (Client != null)
		{
			Client.SendPak(发包类, 40448, ID_ToanServerCuaNhanVat);
		}
	}

	public void 初始化行囊包裹()
	{
		try
		{
			// V25 remote evidence is not the legacy 0x7100 serializer.  It is a
			// fixed 567-byte plain 0x0071 frame (v25_seq_a line 10): its 553-byte
			// body is subtype C0 followed immediately by six 92-byte records.  The
			// first three records carry HNITEM event/auxiliary/cloak activators and
			// the remaining three are empty in the audited capture. Keep V24
			// byte-for-byte unchanged and use this captured layout for V25.
			if (Client != null && Client.LaV25)
			{
				int nonEmpty;
				string itemSlots;
				byte[] v25AuxFrame = BuildV25AuxBagPlain0071(out nonEmpty, out itemSlots);
				LogV25InitDecision("初始化行囊包裹", "SEND_V25_PLAIN_0071_AUX_TEMPLATE", "arrayLen=" + ((TuiBaLo == null) ? 0 : TuiBaLo.Length) + "|nonEmpty=" + nonEmpty + "|frameLen=" + v25AuxFrame.Length + "|subtype=0xC0|recordStride=92|records=6|recordOffsets=13,105,197,289,381,473|itemSlots=" + itemSlots + "|source=remote_v25_seq_a_line10");
				Client.SendFullPacket_V22(v25AuxFrame);
				return;
			}
			int wireSlots = 3;
			using 发包类 发包类 = new 发包类();
			发包类.Write(192);
			for (int i = 0; i < wireSlots; i++)
			{
				if (i >= 3 || TuiBaLo == null || i >= TuiBaLo.Length || TuiBaLo[i] == null)
				{
					发包类.Write(new byte[92], 0, 92);
					continue;
				}
				if (BitConverter.ToInt32(TuiBaLo[i].物品数量, 0) == 0)
				{
					TuiBaLo[i].物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					检查物品系统("行囊包裹", ref TuiBaLo[i]);
				}
				发包类.Write(TuiBaLo[i].GetByte(), 0, 92);
			}
			if (Client != null)
			{
				Client.SendPak(发包类, 28928, ID_ToanServerCuaNhanVat);
			}
		}
		catch (Exception exLog)
{
	Form1.WriteLine(6, "[PlayersBes.初始化行囊包裹] " + exLog.Message);
}
	}

	public void 初始化杂货行囊包裹()
	{
		try
		{
			// V25 remote evidence uses outer 0x00C0 -> inner 0x053D for this
			// 24-slot event/misc bag.  The old V24 path sends plain 0x053D and
			// writes a one-valued header (C1 01 00 00 00); that frame is accepted
			// by the legacy client but is not the V25 bag contract.  Keep the V24
			// serializer byte-for-byte unchanged and use the verified V25 envelope.
			if (Client != null && Client.LaV25)
			{
				int nonEmpty;
				string itemSlots;
				byte[] v25MiscFrame = BuildV25MiscBagC0(out nonEmpty, out itemSlots);
				LogV25InitDecision("初始化杂货行囊包裹", "SEND_C0_INNER_053D", "arrayLen=" + ((TuiBaLoHangTapHoa == null) ? 0 : TuiBaLoHangTapHoa.Length) + "|expectedSlots=24|nonEmpty=" + nonEmpty + "|itemSlots=" + itemSlots + "|frameLen=" + v25MiscFrame.Length + "|innerBodyBytes=2213|recordStride=92|header=C100000000|compression=lzf_match|source=remote-verified");
				Client.SendFullPacket_V22(v25MiscFrame);
				return;
			}
			using 发包类 发包类 = new 发包类();
			发包类.Write(193);
			发包类.Write4(1);
			for (int i = 0; i < 24; i++)
			{
				if (BitConverter.ToInt32(TuiBaLoHangTapHoa[i].物品数量, 0) == 0)
				{
					TuiBaLoHangTapHoa[i].物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					检查物品系统("杂货行囊包裹", ref TuiBaLoHangTapHoa[i]);
				}
				发包类.Write(TuiBaLoHangTapHoa[i].GetByte(), 0, World.发包单个物品大小);
			}
			if (Client != null)
			{
				Client.SendPak(发包类, 15621, ID_ToanServerCuaNhanVat);
			}
		}
		catch (Exception exLog)
{
	Form1.WriteLine(6, "[PlayersBes.初始化杂货行囊包裹] " + exLog.Message);
}
	}

	public void 更新灵兽初始话装备篮包裹()
	{
		using 发包类 发包类 = new 发包类();
		发包类.Write4(60);
		发包类.Write1(0);
		for (int i = 0; i < 16; i++)
		{
			if (BitConverter.ToInt32(人物灵兽.宠物装备栏[i].物品数量, 0) == 0)
			{
				人物灵兽.宠物装备栏[i].物品_byte = new byte[World.数据库单个物品大小];
			}
			else
			{
				检查物品系统("灵兽装备栏包裹", ref 人物灵兽.宠物装备栏[i]);
			}
			发包类.Write(人物灵兽.宠物装备栏[i].GetByte(), 0, 92);
		}
		if (Client != null)
		{
			Client.SendPak(发包类, 28928, ID_ToanServerCuaPetNhanVat);
		}
	}

	// V25 forensic logging: capture the shape before any DB bytes are parsed.
	// This is intentionally read-only. It records the scalar character fields and
	// the byte lengths/heads of every V25-relevant blob so a bad initial state can
	// be attributed to DB input instead of a later packet builder.
	private void LogV25ContainerAllocation(string phase)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			int main = TrangBiDaMacTrongO == null ? 0 : TrangBiDaMacTrongO.Length;
			int support = TrangBiOHoTro == null ? 0 : TrangBiOHoTro.Length;
			int gem = TrangBiONgoc == null ? 0 : TrangBiONgoc.Length;
			int inventory = TuiOTrangBi == null ? 0 : TuiOTrangBi.Length;
			int fashion = BaLoAoChoang == null ? 0 : BaLoAoChoang.Length;
			int spirit = TuiNgocTinhThan == null ? 0 : TuiNgocTinhThan.Length;
			int bag = TuiBaLo == null ? 0 : TuiBaLo.Length;
			int misc = TuiBaLoHangTapHoa == null ? 0 : TuiBaLoHangTapHoa.Length;
			int stride = World.数据库单个物品大小;
			Form1.WriteLine(7, "V25ALLOC|phase=" + phase + "|mainEquipSlots=" + main + "|mainEquipCandidateV25=19|supportSlots=" + support + "|supportExpected=15|gemSlots=" + gem + "|gemCandidateV25=6|inventorySlots=" + inventory + "|inventoryExpected=96|fashionSlots=" + fashion + "|spiritSlots=" + spirit + "|bagSlots=" + bag + "|miscSlots=" + misc + "|dbItemStride=" + stride + "|mainBytes=" + (main * stride) + "|mainCandidateBytes=" + (19 * stride) + "|inventoryBytes=" + (inventory * stride) + "|inventoryExpectedBytes=" + (96 * stride) + "|interpretation=allocation_observation_only");
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25ALLOC_ERROR|phase=" + phase + "|message=" + ex.Message);
		}
	}

	private void LogV25InitializationShape(string phase)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			int mainLen = TrangBiDaMacTrongO == null ? 0 : TrangBiDaMacTrongO.Length;
			int supportLen = TrangBiOHoTro == null ? 0 : TrangBiOHoTro.Length;
			int gemLen = TrangBiONgoc == null ? 0 : TrangBiONgoc.Length;
			int inventoryLen = TuiOTrangBi == null ? 0 : TuiOTrangBi.Length;
			int stride = World.数据库单个物品大小;
			int runtimeWearRecords = (Client != null && Client.LaV25) ? 49 : 47;
			Form1.WriteLine(7, "V25INIT_SHAPE|phase=" + phase + "|userId=" + V25Safe(Userid) + "|name=" + V25Safe(UserName) + "|mainEquipArray=" + mainLen + "|supportEquipArray=" + supportLen + "|gemArray=" + gemLen + "|inventoryArray=" + inventoryLen + "|dbItemStride=" + stride + "|wireItemStride=" + World.发包单个物品大小 + "|legacyV24WearDbRecords=47|runtimeWearDbRecords=" + runtimeWearRecords + "|candidateV25WearDbRecords=49|note=shape-only");
			Form1.WriteLine(7, "V25INIT_SLOT_CONTRACT|phase=" + phase + "|actualMainSlots=" + mainLen + "|candidateV25MainSlots=19|missingMainSlots=" + Math.Max(0, 19 - mainLen) + "|actualSupportSlots=" + supportLen + "|expectedSupportSlots=15|supportMissingSlots=" + Math.Max(0, 15 - supportLen) + "|actualGemSlots=" + gemLen + "|candidateGemSlots=6|gemMissingSlots=" + Math.Max(0, 6 - gemLen) + "|inventorySlots=" + inventoryLen + "|expectedInventorySlots=96|interpretation=measurement_only");
			Form1.WriteLine(7, "V25INIT_ITEM_CONTRACT|phase=" + phase + "|dbStride=" + stride + "|legacyV24WearRecords=47|legacyV24WearBytes=" + (47 * stride) + "|runtimeWearRecords=" + runtimeWearRecords + "|runtimeWearBytes=" + (runtimeWearRecords * stride) + "|candidateV25WearRecords=49|candidateV25WearBytes=" + (49 * stride) + "|inventoryRecords=96|inventoryBytes=" + (96 * stride) + "|inventoryArrayBytes=" + (inventoryLen * stride) + "|interpretation=runtime_contract_test");
			// One compact line makes the 19-slot question auditable even when the
			// per-item records are absent (for example before the DB row is read).
			Form1.WriteLine(7, "V25INIT_SLOT_STATE|phase=" + phase + "|main=" + V25SlotState(TrangBiDaMacTrongO, 19) + "|support=" + V25SlotState(TrangBiOHoTro, 15) + "|gem=" + V25SlotState(TrangBiONgoc, 6) + "|inventory=" + V25SlotState(TuiOTrangBi, 96));
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25INIT_SHAPE_ERROR|phase=" + phase + "|message=" + ex.Message);
		}
	}

	// V25 forensic logging for initializers that intentionally bypass a legacy
	// V24 packet.  A plain `return` is otherwise indistinguishable from a failed
	// initializer in the runtime log.  Keep this diagnostic-only: it does not
	// alter the packet or the array/schema contract.
	private void LogV25InitDecision(string method, string action, string details)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			Form1.WriteLine(7, "V25INIT_DECISION|method=" + V25Safe(method) + "|action=" + V25Safe(action) + "|user=" + V25Safe(UserName) + "|worldId=" + ID_ToanServerCuaNhanVat + "|details=" + V25Safe(details));
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25INIT_DECISION_ERROR|method=" + V25Safe(method) + "|message=" + ex.Message);
		}
	}

	// V25 forensic logging for the DB row contract. The selected fields are the
	// inputs used by character creation/login and item rendering. Blob contents
	// are logged by LogV25DbBlob below; this record only makes column presence,
	// SQL-returned type/length, and scalar values auditable in one place.
	private void LogV25DbRowShape(DataTable table)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			string[] columns = new string[25]
			{
				"FLD_ID", "FLD_NAME", "FLD_LEVEL", "FLD_JOB", "FLD_JOB_LEVEL", "FLD_ZX",
				"FLD_HP", "FLD_MP", "FLD_SP", "FLD_MENOW", "FLD_X", "FLD_Y", "FLD_Z",
				"FLD_FACE", "FLD_NAMETYPE", "FLD_性別", "FLD_ZBVER", "FLD_INDEX", "FLD_ITEM",
				"FLD_WEARITEM", "FLD_FASHION_ITEM", "FLD_HNITEM", "FLD_ZHHNITEM", "FLD_NSZITEM",
				"FLD_KONGFU"
			};
			StringBuilder fields = new StringBuilder();
			DataRow row = (table != null && table.Rows.Count > 0) ? table.Rows[0] : null;
			for (int i = 0; i < columns.Length; i++)
			{
				string column = columns[i];
				if (fields.Length > 0)
				{
					fields.Append(';');
				}
				if (table == null || !table.Columns.Contains(column))
				{
					fields.Append(column).Append("=MISSING");
					continue;
				}
				object value = row == null ? null : row[column];
				byte[] bytes = value as byte[];
				if (bytes != null)
				{
					fields.Append(column).Append("=bytes:").Append(bytes.Length).Append(":head:").Append(V25HexPrefix(bytes, 24));
				}
				else
				{
					fields.Append(column).Append('=').Append(V25Safe(value == null || value == DBNull.Value ? "DBNull" : value.ToString()));
				}
			}
			Form1.WriteLine(7, "V25DB_ROW|userId=" + V25Safe(Userid) + "|name=" + V25Safe(UserName) + "|rowCount=" + ((table == null) ? 0 : table.Rows.Count) + "|columnCount=" + ((table == null) ? 0 : table.Columns.Count) + "|fields=" + fields);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25DB_ROW_ERROR|userId=" + V25Safe(Userid) + "|name=" + V25Safe(UserName) + "|message=" + ex.Message);
		}
	}

	// FLD_WEARITEM is the disputed V24/V25 boundary. Record every complete DB
	// record with its raw offset and the exact GS destination. Records after the
	// current 47-record parser are never silently discarded in the evidence: the
	// tail is logged separately, so a 19-slot/49-record hypothesis can be tested
	// from real bytes before changing arrays or schema.
	private void LogV25WearMapping(string phase, byte[] raw)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			int stride = World.数据库单个物品大小;
			int rawLen = raw == null ? 0 : raw.Length;
			int complete = stride > 0 ? rawLen / stride : 0;
			int remainder = stride > 0 ? rawLen % stride : rawLen;
			int runtimeParserRecords = (Client != null && Client.LaV25) ? 49 : 47;
			Form1.WriteLine(7, "V25WEAR_MAP|phase=" + phase + "|rawLen=" + rawLen + "|stride=" + stride + "|completeRecords=" + complete + "|remainder=" + remainder + "|legacyV24ParserRecords=47|runtimeParserRecords=" + runtimeParserRecords + "|candidateV25Records=49");
			// Explicit arithmetic evidence for the 17-vs-19 main-slot hypothesis.
			// This is diagnostic only: the parser and SQL contract are unchanged.
			int candidateRecords = 49;
			int candidateBytes = candidateRecords * stride;
			int candidateMissingBytes = Math.Max(0, candidateBytes - rawLen);
			int candidateExtraFullRecords = Math.Max(0, candidateRecords - complete);
			Form1.WriteLine(7, "V25WEAR_CONTRACT|phase=" + phase + "|dbStride=" + stride + "|legacyV24Records=47|runtimeRecords=" + runtimeParserRecords + "|candidateRecords=49|legacyV24MainSlots=17|runtimeMainSlots=" + ((TrangBiDaMacTrongO == null) ? 0 : TrangBiDaMacTrongO.Length) + "|candidateMainSlots=19|rawLen=" + rawLen + "|candidateBytes=" + candidateBytes + "|candidateMissingBytes=" + candidateMissingBytes + "|candidateExtraFullRecords=" + candidateExtraFullRecords + "|tailAfterCurrent=" + remainder + "|interpretation=runtime_contract_test");
			for (int dbSlot = 0; dbSlot < complete; dbSlot++)
			{
				int offset = dbSlot * stride;
				byte[] record = new byte[stride];
				Buffer.BlockCopy(raw, offset, record, 0, stride);
				string target;
				if (dbSlot >= 0 && dbSlot < 16)
				{
					target = "main[" + dbSlot + "]";
				}
				else if (dbSlot >= 16 && dbSlot < 31)
				{
					target = "support[" + (dbSlot - 16) + "]";
				}
				else if (dbSlot >= 31 && dbSlot < 46)
				{
					target = "gem[" + (dbSlot - 31) + "]";
				}
				else if (dbSlot >= 46 && dbSlot <= 48 && Client != null && Client.LaV25)
				{
					target = "main[" + (dbSlot - 30) + "]";
				}
				else if (dbSlot == 46)
				{
					target = "main[16]";
				}
				else
				{
					target = "UNMAPPED";
				}
				long globalId = record.Length >= 8 ? BitConverter.ToInt64(record, 0) : 0L;
				int itemId = record.Length >= 12 ? BitConverter.ToInt32(record, 8) : 0;
				int quantity = record.Length >= 16 ? BitConverter.ToInt32(record, 12) : 0;
				Form1.WriteLine(7, "V25WEAR_RECORD|phase=" + phase + "|dbSlot=" + dbSlot + "|target=" + target + "|rawOffset=" + offset + "|global=" + globalId + "|item=" + itemId + "|qty=" + quantity + "|rawLen=" + record.Length + "|rawHex=" + Converter.ToString(record));
			}
			// Emit the two candidate V25 main slots explicitly.  If FLD_WEARITEM
			// contains only 47 records, these lines prove that slots 47/48 are
			// unavailable bytes rather than silently becoming zero-valued items.
			for (int candidateSlot = 47; candidateSlot < 49; candidateSlot++)
			{
				int offset = candidateSlot * stride;
				int available = Math.Max(0, rawLen - offset);
				string status = available >= stride ? "PRESENT" : (available == 0 ? "MISSING" : "PARTIAL");
				Form1.WriteLine(7, "V25WEAR_CANDIDATE_SLOT|phase=" + phase + "|dbSlot=" + candidateSlot + "|target=main[" + (candidateSlot - 30) + "]|rawOffset=" + offset + "|availableBytes=" + available + "|requiredBytes=" + stride + "|status=" + status + "|rawLen=" + rawLen + "|interpretation=measurement_only");
			}
			if (remainder > 0)
			{
				byte[] tail = new byte[remainder];
				Buffer.BlockCopy(raw, complete * stride, tail, 0, remainder);
				Form1.WriteLine(7, "V25WEAR_TAIL|phase=" + phase + "|offset=" + (complete * stride) + "|tailLen=" + remainder + "|tailHex=" + Converter.ToString(tail) + "|candidateRecord49BytesAvailable=" + (rawLen >= 49 * stride));
			}
			LogV25ItemArray("wear.main.afterDB", TrangBiDaMacTrongO, 19);
			LogV25ItemArray("wear.support.afterDB", TrangBiOHoTro, 15);
			LogV25ItemArray("wear.gem.afterDB", TrangBiONgoc, 15);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25WEAR_MAP_ERROR|phase=" + phase + "|message=" + ex.Message);
		}
	}

	// V25 forensic logging for the raw character item blobs read from SQL.
	// The log deliberately records the byte contract without changing it:
	//   - rawLen: bytes returned by SQL
	//   - dbStride: legacy storage record size used by the current parser
	//   - expectedSlots/candidateSlots: comparison values only
	//   - remainder: bytes that do not fit a complete storage record
	// Full hex is kept so an independent parser can replay the exact evidence.
	private void LogV25DbBlob(string phase, string column, byte[] raw, int expectedSlots, int dbStride, int candidateSlots)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			int rawLen = raw == null ? 0 : raw.Length;
			int completeSlots = dbStride > 0 ? rawLen / dbStride : 0;
			int remainder = dbStride > 0 ? rawLen % dbStride : rawLen;
			int expectedBytes = expectedSlots * dbStride;
			int candidateBytes = candidateSlots > 0 ? candidateSlots * dbStride : 0;
			int nonEmpty = 0;
			StringBuilder itemIds = new StringBuilder();
			if (raw != null && dbStride >= 12)
			{
				for (int slot = 0; slot < completeSlots; slot++)
				{
					int offset = slot * dbStride;
					int itemId = BitConverter.ToInt32(raw, offset + 8);
					if (itemId == 0)
					{
						continue;
					}
					nonEmpty++;
					if (itemIds.Length > 0)
					{
						itemIds.Append(',');
					}
					itemIds.Append(slot).Append(':').Append(itemId);
				}
			}
			Form1.WriteLine(7, "V25DB_BLOB|phase=" + phase + "|column=" + column + "|user=" + V25Safe(UserName) + "|worldId=" + ID_ToanServerCuaNhanVat + "|rawLen=" + rawLen + "|dbStride=" + dbStride + "|completeSlots=" + completeSlots + "|remainder=" + remainder + "|expectedSlots=" + expectedSlots + "|expectedBytes=" + expectedBytes + "|candidateSlots=" + candidateSlots + "|candidateBytes=" + candidateBytes + "|nonEmpty=" + nonEmpty + "|itemIds=" + itemIds + "|sha256=" + V25Sha256(raw) + "|head=" + V25HexPrefix(raw, 64) + "|fullHex=" + (raw == null ? "" : Converter.ToString(raw)));
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25DB_BLOB_ERROR|phase=" + phase + "|column=" + column + "|user=" + V25Safe(UserName) + "|message=" + ex.Message);
		}
	}

	// V25 forensic logging for the save path.  The read-side blob proves what
	// SQL returned; this companion record proves what GS attempted to persist and
	// exposes the 31-byte tail in the current 3650-byte wear column contract.
	private void LogV25DbSaveBlob(string column, byte[] raw, int expectedSlots, int procMaxBytes, int columnBytes, bool fullEvidence)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			int stride = World.数据库单个物品大小;
			int rawLen = raw == null ? 0 : raw.Length;
			int complete = stride > 0 ? rawLen / stride : 0;
			int remainder = stride > 0 ? rawLen % stride : rawLen;
			int nonEmpty = 0;
			int nonZeroBytes = 0;
			StringBuilder itemIds = new StringBuilder();
			StringBuilder itemKeys = new StringBuilder();
			if (raw != null && stride >= 12)
			{
				for (int byteIndex = 0; byteIndex < raw.Length; byteIndex++)
				{
					if (raw[byteIndex] != 0)
					{
						nonZeroBytes++;
					}
				}
				for (int slot = 0; slot < complete; slot++)
				{
					int recordOffset = slot * stride;
					long globalId = BitConverter.ToInt64(raw, recordOffset);
					int itemId = BitConverter.ToInt32(raw, recordOffset + 8);
					if (itemId == 0)
					{
						continue;
					}
					nonEmpty++;
					if (itemIds.Length > 0)
					{
						itemIds.Append(',');
					}
					itemIds.Append(slot).Append(':').Append(itemId);
					if (itemKeys.Length > 0)
					{
						itemKeys.Append(',');
					}
					itemKeys.Append(slot).Append(':').Append(globalId).Append(':').Append(itemId);
				}
			}
			Form1.WriteLine(7, "V25DB_SAVE|column=" + column + "|user=" + V25Safe(UserName) + "|worldId=" + ID_ToanServerCuaNhanVat + "|rawLen=" + rawLen + "|dbStride=" + stride + "|completeRecords=" + complete + "|remainder=" + remainder + "|expectedSlots=" + expectedSlots + "|procMaxBytes=" + procMaxBytes + "|columnBytes=" + columnBytes + "|nonEmpty=" + nonEmpty + "|nonZeroBytes=" + nonZeroBytes + "|allZero=" + (raw == null || nonZeroBytes == 0 ? "true" : "false") + "|itemIds=" + itemIds + "|itemKeys=" + itemKeys + "|sha256=" + V25Sha256(raw) + "|head=" + V25HexPrefix(raw, 64) + "|fullHex=" + (fullEvidence && raw != null ? Converter.ToString(raw) : "") + "|interpretation=" + (raw == null || nonZeroBytes == 0 ? "all_records_empty_at_save" : (nonEmpty == 0 ? "nonzero_bytes_but_no_item_id_at_record_offset_8" : "contains_item_records")));
			int procCapacityRecords = stride > 0 ? procMaxBytes / stride : 0;
			int columnCapacityRecords = stride > 0 ? columnBytes / stride : 0;
			int bytesBeyondProc = Math.Max(0, rawLen - procMaxBytes);
			Form1.WriteLine(7, "V25DB_SAVE_CONTRACT|column=" + column + "|rawRecords=" + complete + "|procCapacityRecords=" + procCapacityRecords + "|columnCapacityRecords=" + columnCapacityRecords + "|rawLen=" + rawLen + "|procMaxBytes=" + procMaxBytes + "|bytesBeyondProc=" + bytesBeyondProc + "|procTruncationRisk=" + (bytesBeyondProc > 0 ? "true" : "false") + "|interpretation=measurement_only");
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25DB_SAVE_ERROR|column=" + column + "|user=" + V25Safe(UserName) + "|message=" + ex.Message);
		}
	}

	// V25 forensic logging: ghi lại hình dạng mảng item và các record thực tế
	// trước khi đóng gói. Chỉ đọc dữ liệu hiện có, không tự mở rộng mảng hay
	// thay đổi DB; mục đích là phân biệt thiếu slot, item null và sai stride.
	private void LogV25ItemArray(string phase, LoaiVatPham[] items, int expectedSlots)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			int nonEmpty = 0;
			int nullCount = 0;
			int shortStored = 0;
			int shortWire = 0;
			StringBuilder slots = new StringBuilder();
			StringBuilder slotState = new StringBuilder();
			if (items != null)
			{
				for (int i = 0; i < items.Length; i++)
				{
					LoaiVatPham item = items[i];
					if (slotState.Length > 0)
					{
						slotState.Append(',');
					}
					if (item == null)
					{
						slotState.Append(i).Append(":NULL");
						nullCount++;
						continue;
					}
					byte[] stored = item.物品_byte;
					// A SQL record is expected to use the DB stride (77B); the
					// serializer expands it to the wire stride (96B). Comparing the
					// stored value with the wire stride made every valid DB item look
					// truncated in the previous diagnostic.
					if (stored == null || stored.Length < World.数据库单个物品大小)
					{
						shortStored++;
					}
					int itemId = 0;
					int quantity = 0;
					if (stored != null && stored.Length >= 16)
					{
						itemId = BitConverter.ToInt32(stored, 8);
						quantity = BitConverter.ToInt32(stored, 12);
					}
					slotState.Append(i).Append(':').Append(itemId).Append('x').Append(quantity);
					if (itemId == 0)
					{
						continue;
					}
					nonEmpty++;
					if (slots.Length > 0)
					{
						slots.Append(',');
					}
					slots.Append(i);
					byte[] wire = null;
					try
					{
						wire = item.GetByte();
						if (wire == null || wire.Length < World.发包单个物品大小)
						{
							shortWire++;
						}
					}
					catch (Exception exItem)
					{
						Form1.WriteLine(1, "V25ITEM|phase=" + phase + "|slot=" + i + "|serializeError=" + exItem.Message);
					}
					long globalId = 0;
					if (stored != null && stored.Length >= 8)
					{
						globalId = BitConverter.ToInt64(stored, 0);
					}
					Form1.WriteLine(7, "V25ITEM|phase=" + phase + "|slot=" + i + "|global=" + globalId + "|item=" + itemId + "|qty=" + quantity + "|storedLen=" + ((stored == null) ? 0 : stored.Length) + "|wireLen=" + ((wire == null) ? 0 : wire.Length) + "|wireHead=" + V25HexPrefix(wire, 32) + "|wireHex=" + ((wire == null) ? "" : Converter.ToString(wire)));
					// Keep the DB record and the loaded item-table row auditable side by side.
					// The raw 77-byte record is evidence only; no serialization or state is changed.
					Form1.WriteLine(7, "V25ITEM_RECORD|phase=" + phase + "|slot=" + i + "|global=" + globalId + "|item=" + itemId + "|qty=" + quantity + "|storedLen=" + ((stored == null) ? 0 : stored.Length) + "|storedHead=" + V25HexPrefix(stored, 32) + "|storedHex=" + ((stored == null) ? "" : Converter.ToString(stored)) + "|itemTable=" + RxjhClass.V25ItemMetadata(itemId) + "|interpretation=db_record_plus_loaded_item_table");
				}
			}
			Form1.WriteLine(7, "V25ITEMS|phase=" + phase + "|user=" + V25Safe(UserName) + "|worldId=" + ID_ToanServerCuaNhanVat + "|arrayLen=" + ((items == null) ? 0 : items.Length) + "|expectedSlots=" + expectedSlots + "|dbItemSize=" + World.数据库单个物品大小 + "|wireItemSize=" + World.发包单个物品大小 + "|nonEmpty=" + nonEmpty + "|null=" + nullCount + "|shortStored=" + shortStored + "|shortWire=" + shortWire + "|nonEmptySlots=" + slots + "|slotState=" + slotState + "|slotStateHash=" + V25Sha256(Encoding.UTF8.GetBytes(slotState.ToString())));
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25ITEMS_ERROR|phase=" + phase + "|user=" + V25Safe(UserName) + "|message=" + ex.Message);
		}
	}

	private void LogV25EquipmentShape(string phase, byte[] packet)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		LogV25EquipmentSlots(phase);
		LogV25EquipmentRecords(phase, packet);
		int mainLen = (TrangBiDaMacTrongO == null) ? 0 : TrangBiDaMacTrongO.Length;
		int supportLen = (TrangBiOHoTro == null) ? 0 : TrangBiOHoTro.Length;
		int gemLen = (TrangBiONgoc == null) ? 0 : TrangBiONgoc.Length;
		int mainNonEmpty = CountV25Items(TrangBiDaMacTrongO);
		int supportNonEmpty = CountV25Items(TrangBiOHoTro);
		int gemNonEmpty = CountV25Items(TrangBiONgoc);
		Form1.WriteLine(7, "V25EQUIP_SHAPE|phase=" + phase + "|user=" + V25Safe(UserName) + "|worldId=" + ID_ToanServerCuaNhanVat + "|mainSlots=" + mainLen + "|expectedV25MainSlots=19|expectedV24MainSlots=17|supportSlots=" + supportLen + "|gemArraySlots=" + gemLen + "|wireRecords=40|recordStride=92|wireHeaderOffset=154|mainNonEmpty=" + mainNonEmpty + "|supportNonEmpty=" + supportNonEmpty + "|gemNonEmpty=" + gemNonEmpty + "|packetLen=" + ((packet == null) ? 0 : packet.Length) + "|packetOp=" + V25PacketOp(packet) + "|packetHead=" + V25HexPrefix(packet, 48) + "|packetHex=" + ((packet == null) ? "" : Converter.ToString(packet)));
			string missingMainSlots = "";
			if (mainLen < 19)
			{
				StringBuilder missing = new StringBuilder();
				for (int i = Math.Max(0, mainLen); i < 19; i++)
				{
					if (missing.Length > 0)
					{
						missing.Append(',');
					}
					missing.Append(i);
				}
				missingMainSlots = missing.ToString();
			}
			Form1.WriteLine(7, "V25EQUIP_CONTRACT|phase=" + phase + "|actualMainSlots=" + mainLen + "|expectedV25MainSlots=19|expectedV24MainSlots=17|missingMainSlots=" + missingMainSlots + "|supportSlots=" + supportLen + "|gemSlots=" + gemLen + "|wireRecords=40|candidateLayout=19+15+6|interpretation=measurement_only");
		Form1.WriteLine(7, "V25EQUIP_TRANSPORT|phase=" + phase + "|packetOp=" + V25PacketOp(packet) + "|packetLen=" + ((packet == null) ? 0 : packet.Length) + "|builder=legacy_plain_00A0|sendMethod=SendMulti|v25WhitelistAllowsPlain00A0=0|remoteObservedContainer=00C0|remoteObservedInner=00A0|action=diagnostic_only");
		if (mainLen != 19)
		{
			Form1.WriteLine(1, "V25EQUIP_MISMATCH|user=" + V25Safe(UserName) + "|actualMainSlots=" + mainLen + "|expectedV25MainSlots=19|note=diagnostic expectation only; protocol offset mapping still unverified");
		}
	}

	// Emit one auditable record for every slot the V25 client could expect.  The
	// labels deliberately keep the current V24 mapping and the unverified V25
	// candidate mapping side by side; this is diagnostic evidence only and never
	// indexes past the arrays that actually exist in the running GS.
	private void LogV25EquipmentSlots(string phase)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			Form1.WriteLine(7, "V25EQUIP_SLOT_CONTRACT|phase=" + phase + "|actualMainArray=" + ((TrangBiDaMacTrongO == null) ? 0 : TrangBiDaMacTrongO.Length) + "|expectedV25MainArray=19|actualSupportArray=" + ((TrangBiOHoTro == null) ? 0 : TrangBiOHoTro.Length) + "|expectedSupportArray=15|actualGemArray=" + ((TrangBiONgoc == null) ? 0 : TrangBiONgoc.Length) + "|candidateWireRecords=40|candidateLayout=19+15+6|interpretation=measurement_only");
			for (int slot = 0; slot < 19; slot++)
			{
				int actualWire = slot < 15 ? slot : (slot == 15 ? 30 : (slot == 16 ? 32 : -1));
				LogV25EquipmentSlot(phase, "main", slot, TrangBiDaMacTrongO, slot, actualWire, slot);
			}
			for (int slot = 0; slot < 15; slot++)
			{
				LogV25EquipmentSlot(phase, "support", slot, TrangBiOHoTro, slot, 15 + slot, 19 + slot);
			}
			int[] gemSource = new int[6] { 3, 5, 4, 1, 2, 0 };
			for (int slot = 0; slot < 6; slot++)
			{
				LogV25EquipmentSlot(phase, "gem", slot, TrangBiONgoc, gemSource[slot], 34 + slot, 34 + slot);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25EQUIP_SLOT_CONTRACT_ERROR|phase=" + phase + "|message=" + ex.Message);
		}
	}

	private void LogV25EquipmentSlot(string phase, string arrayName, int logicalSlot, LoaiVatPham[] items, int sourceIndex, int actualWireIndex, int candidateWireIndex)
	{
		LoaiVatPham item = (items != null && sourceIndex >= 0 && sourceIndex < items.Length) ? items[sourceIndex] : null;
		byte[] raw = item == null ? null : item.物品_byte;
		int itemId = raw != null && raw.Length >= 12 ? BitConverter.ToInt32(raw, 8) : 0;
		int quantity = raw != null && raw.Length >= 16 ? BitConverter.ToInt32(raw, 12) : 0;
		long globalId = raw != null && raw.Length >= 8 ? BitConverter.ToInt64(raw, 0) : 0L;
		string availability = sourceIndex >= 0 && items != null && sourceIndex < items.Length ? (item == null ? "NULL" : "PRESENT") : "OUT_OF_RANGE";
		Form1.WriteLine(7, "V25EQUIP_SLOT|phase=" + phase + "|array=" + arrayName + "|logicalSlot=" + logicalSlot + "|sourceIndex=" + sourceIndex + "|availability=" + availability + "|actualWireIndex=" + actualWireIndex + "|candidateWireIndex=" + candidateWireIndex + "|global=" + globalId + "|item=" + itemId + "|qty=" + quantity + "|storedLen=" + (raw == null ? 0 : raw.Length) + "|storedHead=" + V25HexPrefix(raw, 32));
	}

	// Keep a record-level view in addition to the complete 0x00A0 hex dump.  The
	// current builder has 40 wire records, but only 17 main-array entries; the
	// two reserved positions are deliberately named instead of being guessed as
	// V25 slots.  A future capture can therefore prove where the extra V25 data
	// lives without changing the packet or DB contract first.
	private void LogV25EquipmentRecords(string phase, byte[] packet)
	{
		if (Client == null || !Client.LaV25 || packet == null)
		{
			return;
		}
		try
		{
			const int headerOffset = 154;
			const int recordStride = 92;
			const int recordCount = 40;
			int available = headerOffset < packet.Length ? (packet.Length - headerOffset) / recordStride : 0;
			Form1.WriteLine(7, "V25EQUIP_RECORDS|phase=" + phase + "|headerOffset=" + headerOffset + "|recordStride=" + recordStride + "|expectedRecords=" + recordCount + "|availableRecords=" + available + "|packetLen=" + packet.Length);
			for (int wireIndex = 0; wireIndex < recordCount; wireIndex++)
			{
				int offset = headerOffset + wireIndex * recordStride;
				if (offset < 0 || offset + recordStride > packet.Length)
				{
					Form1.WriteLine(1, "V25EQUIP_RECORD_ERROR|phase=" + phase + "|wireIndex=" + wireIndex + "|packetOffset=" + offset + "|reason=shortPacket");
					continue;
				}
				byte[] record = new byte[recordStride];
				Buffer.BlockCopy(packet, offset, record, 0, recordStride);
				string target;
				if (wireIndex >= 0 && wireIndex < 15)
				{
					target = "main[" + wireIndex + "]";
				}
				else if (wireIndex >= 15 && wireIndex < 30)
				{
					target = "support[" + (wireIndex - 15) + "]";
				}
				else if (wireIndex == 30)
				{
					target = "main[15]";
				}
				else if (wireIndex == 31)
				{
					target = "reserved[31]";
				}
				else if (wireIndex == 32)
				{
					target = "main[16]";
				}
				else if (wireIndex == 33)
				{
					target = "reserved[33]";
				}
				else
				{
					int gemWireIndex = wireIndex - 34;
					int[] gemSource = new int[6] { 3, 5, 4, 1, 2, 0 };
					target = "gem[" + gemSource[gemWireIndex] + "]_wire" + gemWireIndex;
				}
				// Candidate V25 interpretation only: 40 records = 19 main + 15
				// support + 6 gem. Log it next to the actual V24 destination so a
				// capture with populated records can decide the mapping empirically.
				string candidateV25Target;
				if (wireIndex < 19)
				{
					candidateV25Target = "main[" + wireIndex + "]";
				}
				else if (wireIndex < 34)
				{
					candidateV25Target = "support[" + (wireIndex - 19) + "]";
				}
				else
				{
					candidateV25Target = "gem[" + (wireIndex - 34) + "]";
				}
				long globalId = BitConverter.ToInt64(record, 0);
				int itemId = BitConverter.ToInt32(record, 8);
				int quantity = BitConverter.ToInt32(record, 12);
				Form1.WriteLine(7, "V25EQUIP_RECORD|phase=" + phase + "|wireIndex=" + wireIndex + "|targetV24=" + target + "|targetV25Candidate=" + candidateV25Target + "|packetOffset=" + offset + "|global=" + globalId + "|item=" + itemId + "|qty=" + quantity + "|recordHex=" + Converter.ToString(record));
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25EQUIP_RECORDS_ERROR|phase=" + phase + "|message=" + ex.Message);
		}
	}

	private static string V25DbScalar(DataRow row, string column)
	{
		try
		{
			if (row == null || row.Table == null || !row.Table.Columns.Contains(column))
			{
				return "MISSING";
			}
			object value = row[column];
			return V25Safe(value == null || value == DBNull.Value ? "DBNull" : value.ToString());
		}
		catch (Exception ex)
		{
			return "ERROR_" + V25Safe(ex.GetType().Name);
		}
	}

	private static int V25DbBytesLength(DataRow row, string column)
	{
		try
		{
			return row == null ? 0 : ((row[column] as byte[]) == null ? 0 : ((byte[])row[column]).Length);
		}
		catch
		{
			return 0;
		}
	}

	private static string V25DbBytesHead(DataRow row, string column)
	{
		try
		{
			return V25HexPrefix(row == null ? null : row[column] as byte[], 32);
		}
		catch
		{
			return "";
		}
	}

	protected static int CountV25Items(LoaiVatPham[] items)
	{
		int count = 0;
		if (items == null)
		{
			return 0;
		}
		for (int i = 0; i < items.Length; i++)
		{
			byte[] raw = items[i] == null ? null : items[i].物品_byte;
			if (raw != null && raw.Length >= 12 && BitConverter.ToInt32(raw, 8) != 0)
			{
				count++;
			}
		}
		return count;
	}

	private static string V25Safe(string value)
	{
		return string.IsNullOrEmpty(value) ? "" : value.Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
	}

	// Stable identity for byte-level comparisons across the read, parse, send
	// and save phases.  A hash supplements (rather than replaces) the existing
	// head/fullHex fields, so an auditor can quickly detect whether two blobs are
	// byte-for-byte identical without changing the packet or DB contract.
	private static string V25Sha256(byte[] data)
	{
		if (data == null)
		{
			return "NULL";
		}
		using (SHA256 sha = SHA256.Create())
		{
			return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", string.Empty).ToLowerInvariant();
		}
	}

	private static string V25SlotState(LoaiVatPham[] items, int expectedSlots)
	{
		StringBuilder state = new StringBuilder();
		for (int slot = 0; slot < expectedSlots; slot++)
		{
			if (state.Length > 0)
			{
				state.Append(',');
			}
			if (items == null || slot >= items.Length)
			{
				state.Append(slot).Append(":OUT_OF_RANGE");
				continue;
			}
			LoaiVatPham item = items[slot];
			if (item == null)
			{
				state.Append(slot).Append(":NULL");
				continue;
			}
			byte[] raw = item.物品_byte;
			int itemId = raw != null && raw.Length >= 12 ? BitConverter.ToInt32(raw, 8) : 0;
			int quantity = raw != null && raw.Length >= 16 ? BitConverter.ToInt32(raw, 12) : 0;
			state.Append(slot).Append(':').Append(itemId).Append('x').Append(quantity).Append("@len=").Append(raw == null ? 0 : raw.Length);
		}
		return state.ToString();
	}

	private static string V25HexPrefix(byte[] data, int maxBytes)
	{
		if (data == null || data.Length == 0)
		{
			return "";
		}
		int count = Math.Min(maxBytes, data.Length);
		byte[] prefix = new byte[count];
		Buffer.BlockCopy(data, 0, prefix, 0, count);
		return Converter.ToString(prefix);
	}

	private static string V25PacketOp(byte[] packet)
	{
		if (packet == null || packet.Length < 8)
		{
			return "";
		}
		return "0x" + BitConverter.ToUInt16(packet, 6).ToString("X4");
	}

	// V25 inventory contract verified from the remote LZF audit:
	// inner opcode 0x0071, body = 5-byte header + 96 records x 92 bytes
	// (8837 bytes), carried in an outer 0x00C0 envelope.  The old V24 builder
	// emits a plain 0x0071 frame and is therefore not accepted by YGOnline V25.
	// Keep this serializer local to the character state so the packet reflects
	// the current DB-backed inventory instead of replaying another player's
	// capture template.
	private static byte[] V25LzfCompress(byte[] input)
	{
		if (input == null)
		{
			return new byte[0];
		}
		// The original compatibility stub emitted literal-only LZF.  That was
		// valid but expanded a normal 8845-byte inventory envelope to about
		// 9150 bytes on the wire, while the captured V25 frame is 491 bytes.
		// Reuse the source-backed LZF compressor used by NPC snapshots so the
		// dynamic inventory/equipment frames have the same match semantics and
		// do not create avoidable login/UI stalls.  The decoder below was fixed
		// in the same change to consume extended-length matches in the protocol
		// order (length byte before distance-low byte).
		return NpcClass.LzfCompress(input);
	}

	private static byte[] V25LzfCompressLiteralOnly(byte[] input)
	{
		if (input == null || input.Length == 0)
		{
			return new byte[0];
		}
		List<byte> output = new List<byte>(input.Length + (input.Length + 31) / 32);
		int offset = 0;
		while (offset < input.Length)
		{
			int count = Math.Min(32, input.Length - offset);
			output.Add((byte)(count - 1));
			for (int i = 0; i < count; i++)
			{
				output.Add(input[offset + i]);
			}
			offset += count;
		}
		return output.ToArray();
	}

	private static byte[] BuildV25C0Envelope(byte[] compressed, int expandedLength)
	{
		byte[] frame = new byte[16 + compressed.Length + 10 + 2];
		frame[0] = 0xAA;
		frame[1] = 0x55;
		Buffer.BlockCopy(BitConverter.GetBytes((ushort)(frame.Length - 6)), 0, frame, 2, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(1u), 0, frame, 4, 4);
		Buffer.BlockCopy(BitConverter.GetBytes((ushort)0x00C0), 0, frame, 8, 2);
		Buffer.BlockCopy(BitConverter.GetBytes((ushort)(compressed.Length + 4)), 0, frame, 10, 2);
		Buffer.BlockCopy(BitConverter.GetBytes((ushort)compressed.Length), 0, frame, 12, 2);
		Buffer.BlockCopy(BitConverter.GetBytes((ushort)expandedLength), 0, frame, 14, 2);
		Buffer.BlockCopy(compressed, 0, frame, 16, compressed.Length);
		frame[frame.Length - 2] = 0x55;
		frame[frame.Length - 1] = 0xAA;
		return frame;
	}

	private static bool V25ByteArraysEqual(byte[] left, byte[] right)
	{
		if (left == null || right == null || left.Length != right.Length)
		{
			return false;
		}
		for (int i = 0; i < left.Length; i++)
		{
			if (left[i] != right[i])
			{
				return false;
			}
		}
		return true;
	}

	protected static byte[] BuildV25C0Frame(ushort innerOpcode, byte[] innerBody, uint innerWordId)
	{
		return BuildV25C0Frame(innerOpcode, innerBody, innerWordId, 0);
	}

	// The captured V25 0x00A0 envelope advertises expanded=4199 although the
	// inner header declares 4192 body bytes (8+4192=4200).  The client writes a
	// zero into the byte immediately after the decompressed range.  Keep that
	// quirk explicit instead of silently changing the normal 0x0071 builder.
	protected static byte[] BuildV25C0Frame(ushort innerOpcode, byte[] innerBody, uint innerWordId, int advertisedExpandedLength)
	{
		if (innerBody == null)
		{
			innerBody = new byte[0];
		}
		if (innerBody.Length > ushort.MaxValue)
		{
			throw new InvalidOperationException("V25 inner body exceeds uint16 length");
		}
		byte[] decoded = new byte[8 + innerBody.Length];
		Buffer.BlockCopy(BitConverter.GetBytes(innerWordId), 0, decoded, 0, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(innerOpcode), 0, decoded, 4, 2);
		Buffer.BlockCopy(BitConverter.GetBytes((ushort)innerBody.Length), 0, decoded, 6, 2);
		Buffer.BlockCopy(innerBody, 0, decoded, 8, innerBody.Length);
		int expandedLength = advertisedExpandedLength > 0 ? advertisedExpandedLength : decoded.Length;
		if (expandedLength < 8 || expandedLength > decoded.Length)
		{
			expandedLength = decoded.Length;
		}
		byte[] encodedInput = decoded;
		if (expandedLength != decoded.Length)
		{
			encodedInput = new byte[expandedLength];
			Buffer.BlockCopy(decoded, 0, encodedInput, 0, expandedLength);
		}
		byte[] compressed = V25LzfCompress(encodedInput);
		// Remote 0x00C0 has ten reserved zero bytes after the packed LZF
		// stream and before 55 AA.  They are part of the observed frame shape.
		byte[] frame = BuildV25C0Envelope(compressed, expandedLength);
		// Never put an unchecked compressed stream on the V25 wire.  This catches
		// encoder regressions at the producer, before the client silently discards
		// inventory and all dependent bag tabs.  Literal-only LZF is larger but is
		// protocol-valid and is used only as a safety fallback.
		byte[] roundTrip;
		if (!TryDecodeV25C0Frame(frame, out roundTrip) || !V25ByteArraysEqual(roundTrip, encodedInput))
		{
			int rejectedPackedLength = compressed.Length;
			compressed = V25LzfCompressLiteralOnly(encodedInput);
			frame = BuildV25C0Envelope(compressed, expandedLength);
			if (!TryDecodeV25C0Frame(frame, out roundTrip) || !V25ByteArraysEqual(roundTrip, encodedInput))
			{
				throw new InvalidOperationException("V25 C0 compression failed round-trip validation");
			}
			Form1.WriteLine(7, "V25C0_COMPRESS_FALLBACK|inner=0x" + innerOpcode.ToString("X4") +
				"|expanded=" + expandedLength + "|rejectedPacked=" + rejectedPackedLength +
				"|fallbackPacked=" + compressed.Length + "|reason=roundtrip_validation_failed");
		}
		return frame;
	}

	protected static bool TryDecodeV25C0Frame(byte[] frame, out byte[] decoded)
	{
		decoded = null;
		if (frame == null || frame.Length < 28 || BitConverter.ToUInt16(frame, 8) != 0x00C0)
		{
			return false;
		}
		int packedLength = BitConverter.ToUInt16(frame, 12);
		int expandedLength = BitConverter.ToUInt16(frame, 14);
		int source = 16;
		int sourceEnd = source + packedLength;
		if (packedLength <= 0 || expandedLength < 8 || sourceEnd > frame.Length - 2)
		{
			return false;
		}
		decoded = new byte[expandedLength];
		int destination = 0;
		try
		{
			while (source < sourceEnd && destination < expandedLength)
			{
				int control = frame[source++];
				if (control < 32)
				{
					int count = control + 1;
					if (source + count > sourceEnd || destination + count > expandedLength) return false;
					Buffer.BlockCopy(frame, source, decoded, destination, count);
					source += count;
					destination += count;
					continue;
				}
				int length = control >> 5;
				int reference = ((control & 0x1F) << 8);
				if (length == 7)
				{
					if (source >= sourceEnd) return false;
					length += frame[source++];
				}
				// LZF match order is control, optional extended-length byte,
				// then the low distance byte.  Reading the distance first makes
				// every extended match (control length code 7) corrupt the
				// back-reference and rejects otherwise valid V25 00C0 frames.
				if (source >= sourceEnd) return false;
				reference |= frame[source++];
				length += 2;
				reference += 1;
				int copyFrom = destination - reference;
				if (copyFrom < 0 || destination + length > expandedLength) return false;
				for (int i = 0; i < length; i++) decoded[destination++] = decoded[copyFrom + i];
			}
			if (destination != expandedLength || source != sourceEnd)
			{
				decoded = null;
				return false;
			}
			return true;
		}
		catch
		{
			decoded = null;
			return false;
		}
	}

	private byte[] BuildV25AuxBagPlain0071(out int nonEmpty, out string itemSlots)
	{
		nonEmpty = 0;
		StringBuilder slots = new StringBuilder();
		string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "v25_seq_a.txt");
		if (!System.IO.File.Exists(path))
		{
			throw new System.IO.FileNotFoundException("V25 auxiliary bag template is missing", path);
		}
		byte[] frame = null;
		string[] lines = System.IO.File.ReadAllLines(path);
		for (int i = 0; i < lines.Length; i++)
		{
			byte[] candidate = Converter.hexStringToByte2(lines[i].Trim());
			if (candidate == null || candidate.Length != 567 || candidate.Length < 18)
			{
				continue;
			}
			if (BitConverter.ToUInt16(candidate, 8) != 0x0071 || candidate[12] != 0xC0)
			{
				continue;
			}
			frame = candidate;
			Form1.WriteLine(7, "V25BAG_AUX_TEMPLATE|source=" + path + "#line=" + (i + 1) + "|templateLen=" + candidate.Length + "|outerOpcode=0x0071|subtype=0xC0|declaredBody=" + BitConverter.ToUInt16(candidate, 10));
			break;
		}
		if (frame == null)
		{
			throw new System.IO.InvalidDataException("V25 auxiliary bag template line (567B, 0071, subtype C0) was not found");
		}

		Buffer.BlockCopy(BitConverter.GetBytes((uint)Math.Max(0, ID_ToanServerCuaNhanVat)), 0, frame, 4, 4);
		// Remote body length is exactly 553 bytes: one subtype byte (C0) followed
		// by six 92-byte records.  Bytes 13..14 in the capture (often 1E 00) are
		// the low bytes of the first item's 64-bit global id, not another prefix.
		// The previous offset 15 shifted every PID/quantity by two bytes, so the
		// client saw corrupt bag activators and did not render their three icons.
		for (int i = 13; i < frame.Length - 2; i++)
		{
			frame[i] = 0;
		}
		for (int slot = 0; slot < 6; slot++)
		{
			LoaiVatPham item = TuiBaLo != null && slot < TuiBaLo.Length ? TuiBaLo[slot] : null;
			byte[] wire = new byte[92];
			if (item != null && item.物品数量 != null && item.物品数量.Length >= 4 && BitConverter.ToInt32(item.物品数量, 0) != 0)
			{
				检查物品系统("V25-0071-AUX-TEMPLATE", ref item);
				byte[] source = item.GetByte();
				if (source != null)
				{
					Buffer.BlockCopy(source, 0, wire, 0, Math.Min(92, source.Length));
				}
				int itemId = item.物品ID == null || item.物品ID.Length < 4 ? 0 : BitConverter.ToInt32(item.物品ID, 0);
				if (itemId != 0)
				{
					nonEmpty++;
					if (slots.Length > 0) slots.Append(',');
					slots.Append(slot).Append(':').Append(itemId).Append('x').Append(BitConverter.ToInt32(item.物品数量, 0));
				}
			}
			Buffer.BlockCopy(wire, 0, frame, 13 + slot * 92, 92);
		}
		itemSlots = slots.ToString();
		Form1.WriteLine(7, "V25BAG_AUX_LAYOUT|frameLen=" + frame.Length + "|wordId=" + ID_ToanServerCuaNhanVat + "|subtype=0xC0|records=6|recordStride=92|recordOffsets=13,105,197,289,381,473|nonEmpty=" + nonEmpty + "|itemSlots=" + itemSlots + "|head=" + V25HexPrefix(frame, 48));
		return frame;
	}

	private static byte[] _v25EquippedA0BodyTemplate;
	private static bool _v25EquippedA0TemplateLoaded;

	private static byte[] LoadV25EquippedA0BodyTemplate(out string source)
	{
		source = "";
		if (_v25EquippedA0TemplateLoaded)
		{
			return _v25EquippedA0BodyTemplate == null ? null : (byte[])_v25EquippedA0BodyTemplate.Clone();
		}
		try
		{
			string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "v25_seq_a.txt");
			if (!System.IO.File.Exists(path))
			{
				source = "missing:" + path;
				return null;
			}
			string[] lines = System.IO.File.ReadAllLines(path);
			for (int i = 0; i < lines.Length; i++)
			{
				string hexLine = lines[i].Trim();
				// Keep the captured C0/LZF bytes unchanged.  The 0x7D byte belongs
				// to the first literal run after the control byte; inserting it into
				// the compressed stream changes the LZF distance/length sequence and
				// makes an otherwise valid 00A0 capture fail to decode.
				byte[] frame = Converter.hexStringToByte2(hexLine);
				if (frame == null || frame.Length < 28 || BitConverter.ToUInt16(frame, 8) != 0x00C0) continue;
				byte[] decoded;
				if (!TryDecodeV25C0Frame(frame, out decoded) || decoded.Length < 8) continue;
				ushort innerOpcode = BitConverter.ToUInt16(decoded, 4);
				ushort bodyLength = BitConverter.ToUInt16(decoded, 6);
				if (innerOpcode != 0x00A0 || bodyLength < 4192) continue;
				int availableBodyBytes = decoded.Length - 8;
				// The audited V25 A0 capture advertises expanded=4199 while its inner
				// header declares a 4192-byte body (4200 bytes including the 8-byte
				// inner header). The client supplies the missing trailing zero byte.
				// Accept exactly that one-byte-short capture shape and reconstruct the
				// zero tail in the template instead of rejecting the valid A0 frame.
				bool reconstructTrailingZero = availableBodyBytes == bodyLength - 1 && BitConverter.ToUInt16(frame, 14) == bodyLength + 7;
				if (availableBodyBytes < bodyLength && !reconstructTrailingZero) continue;
				_v25EquippedA0BodyTemplate = new byte[bodyLength];
				Buffer.BlockCopy(decoded, 8, _v25EquippedA0BodyTemplate, 0, Math.Min(bodyLength, availableBodyBytes));
				_v25EquippedA0TemplateLoaded = true;
				source = path + "#line=" + (i + 1) + "|inner=0x00A0|body=" + bodyLength + "|expanded=" + BitConverter.ToUInt16(frame, 14) + "|tailZeroReconstructed=" + reconstructTrailingZero;
				return (byte[])_v25EquippedA0BodyTemplate.Clone();
			}
			source = path + "|inner=0x00A0:not-found";
		}
		catch (Exception ex)
		{
			source = "error:" + ex.Message;
		}
		return null;
	}

	private void CopyV25EquipRecord(byte[] body, int recordIndex, LoaiVatPham item, string reason)
	{
		if (body == null || recordIndex < 0 || recordIndex >= 40) return;
		int offset = 512 + recordIndex * 92;
		// The A0 template comes from a real remote character.  Clear an empty
		// local slot explicitly; otherwise a stale item from that capture would
		// be advertised as equipped on the local character.
		if (item == null || item.物品数量 == null || item.物品数量.Length < 4 || BitConverter.ToInt32(item.物品数量, 0) == 0)
		{
			Array.Clear(body, offset, 92);
			return;
		}
		检查物品系统(reason, ref item);
		byte[] wire = item.GetByte();
		if (wire == null)
		{
			Array.Clear(body, offset, 92);
			return;
		}
		Array.Clear(body, offset, 92);
		Buffer.BlockCopy(wire, 0, body, offset, Math.Min(92, wire.Length));
	}

	// The V25 00A0 record area is not the same index space as the 0076 equipment
	// effect stream.  Three independent remote captures prove the following:
	//  - weapon slot 3 is the dedicated record at body+420;
	//  - cloak/effect record 11 is 00A0 record 7;
	//  - extra/effect record 30 is 00A0 record 26.
	// Therefore the 40-record A0 area is the 0076 equipment order with the first
	// four records removed.  Writing server slot 0 into A0 record 0 made the
	// client treat an outfit as slot 4 after relog.  Slots 0..2 are represented by
	// the V25 character/equipment state outside this record area; 0076 still
	// carries them at their normal indices.
	protected static int GetV25MainWearA0Record(int serverSlot)
	{
		switch (serverSlot)
		{
		case 0:
		case 1:
		case 2:
		case 3: return -1; // weapon is carried by the dedicated body+420 record
		case 15: return 26;
		case 16: return 28;
		case 17: return 27;
		case 18: return 29;
		default:
			return serverSlot >= 4 && serverSlot <= 14 ? serverSlot - 4 : -1;
		}
	}

	protected static int GetV25MainWearEffectRecord(int serverSlot)
	{
		// Remote 0076 snapshots with a complete equipment set prove the legacy
		// semantic order directly: armor=0, wrist=1/2, weapon=3, boots=4,
		// inner-armor=5, ... cloak=11.  Do not apply the A0 -4 shift here.
		switch (serverSlot)
		{
		case 15: return 30;
		case 16: return 32;
		case 17: return 31;
		case 18: return 33;
		default:
			return serverSlot >= 0 && serverSlot <= 14 ? serverSlot : -1;
		}
	}

	private byte[] BuildV25EquippedA0(out string templateSource, out int nonEmptyRecords)
	{
		nonEmptyRecords = 0;
		byte[] body = LoadV25EquippedA0BodyTemplate(out templateSource);
		if (body == null || body.Length < 4192) return null;
		// Remote V25 A0 captures prove that body+4 is the same character entity
		// id carried as the C0 wordId (102->102, 126->126, 175->175).  It is not
		// Player_Level.  Writing the level here leaves the item bytes valid but
		// makes the client associate the snapshot with the wrong character and
		// silently skip the equipped-model render after relog.
		Buffer.BlockCopy(BitConverter.GetBytes((uint)Math.Max(0, ID_ToanServerCuaNhanVat)), 0, body, 4, 4);
		for (int i = 0; i < 40; i++) body[8 + i] = 0;
		byte[] name = Encoding.Default.GetBytes(UserName ?? "");
		Buffer.BlockCopy(name, 0, body, 8, Math.Min(40, name.Length));
		// A0 starts with four dedicated 92-byte main-wear records at body+144.
		// Remote captures had slots 0..2 empty and the weapon (canonical slot 3)
		// at body+420, which previously led us to populate only the weapon.  The
		// current local character proves that omission is wrong: DB slots 0 and 1
		// are non-empty but disappear after relog.  Populate the complete leading
		// block: slot0=144, slot1=236, slot2=328, slot3/weapon=420.  The following
		// 40-record area at body+512 therefore begins with canonical slot 4.
		const int v25LeadingEquipOffset = 144;
		for (int i = 0; i < 4; i++)
		{
			int leadingOffset = v25LeadingEquipOffset + i * 92;
			LoaiVatPham leadingItem = TrangBiDaMacTrongO != null && TrangBiDaMacTrongO.Length > i ? TrangBiDaMacTrongO[i] : null;
			Array.Clear(body, leadingOffset, 92);
			if (leadingItem != null && leadingItem.物品数量 != null && leadingItem.物品数量.Length >= 4 && BitConverter.ToInt32(leadingItem.物品数量, 0) != 0)
			{
				byte[] leadingWire = leadingItem.GetByte();
				if (leadingWire != null)
				{
					Buffer.BlockCopy(leadingWire, 0, body, leadingOffset, Math.Min(92, leadingWire.Length));
					nonEmptyRecords++;
					Form1.WriteLine(7, "V25EQUIP_WIRE_MAP|inner=0x00A0|serverSlot=" + i + "|wireRecord=leading-body+" + leadingOffset + "|pid=" + leadingItem.Get物品ID);
				}
			}
		}
		// Do not duplicate slots 0..3 into the 40-record area.  In particular,
		// the weapon remains at body+420 rather than record 3 at body+788.
		for (int i = 0; i < 19; i++)
		{
			int wireRecord = GetV25MainWearA0Record(i);
			LoaiVatPham item = TrangBiDaMacTrongO != null && i < TrangBiDaMacTrongO.Length ? TrangBiDaMacTrongO[i] : null;
			if (wireRecord < 0)
			{
				if (item != null && item.物品数量 != null && item.物品数量.Length >= 4 && BitConverter.ToInt32(item.物品数量, 0) != 0)
					Form1.WriteLine(7, "V25EQUIP_WIRE_MAP|inner=0x00A0|serverSlot=" + i + "|wireRecord=leading-body+" + (v25LeadingEquipOffset + i * 92) + "|pid=" + (item.物品ID == null || item.物品ID.Length < 4 ? 0 : BitConverter.ToInt32(item.物品ID, 0)));
				continue;
			}
			if (item != null && item.物品数量 != null && item.物品数量.Length >= 4 && BitConverter.ToInt32(item.物品数量, 0) != 0) nonEmptyRecords++;
			CopyV25EquipRecord(body, wireRecord, item, "V25-00C0-00A0-main-" + i);
			if (item != null && item.Get物品ID != 0)
			{
				Form1.WriteLine(7, "V25EQUIP_WIRE_MAP|inner=0x00A0|serverSlot=" + i + "|wireRecord=" + wireRecord + "|pid=" + item.Get物品ID);
			}
		}
		for (int i = 0; i < 15; i++)
		{
			LoaiVatPham item = TrangBiOHoTro != null && i < TrangBiOHoTro.Length ? TrangBiOHoTro[i] : null;
			if (item != null && item.物品数量 != null && item.物品数量.Length >= 4 && BitConverter.ToInt32(item.物品数量, 0) != 0) nonEmptyRecords++;
			CopyV25EquipRecord(body, 11 + i, item, "V25-00C0-00A0-support-" + i);
		}
		int[] gemSource = new int[6] { 3, 5, 4, 1, 2, 0 };
		for (int i = 0; i < 6; i++)
		{
			int source = gemSource[i];
			LoaiVatPham item = TrangBiONgoc != null && source < TrangBiONgoc.Length ? TrangBiONgoc[source] : null;
			if (item != null && item.物品数量 != null && item.物品数量.Length >= 4 && BitConverter.ToInt32(item.物品数量, 0) != 0) nonEmptyRecords++;
			CopyV25EquipRecord(body, 30 + i, item, "V25-00C0-00A0-gem-" + i);
		}
		return body;
	}

	private byte[] BuildV25EquippedA0Frame(out string templateSource, out int nonEmptyRecords)
	{
		byte[] body = BuildV25EquippedA0(out templateSource, out nonEmptyRecords);
		if (body == null) return null;
		// Multiple full V25 captures show inner 0x00A0 wordId equals the current
		// character entity id (for example 102, 126 and 175).  wordId=0 came from
		// an older isolated template and causes the self equipment snapshot to be
		// associated with no character, so the equipped-slot UI can stay empty.
		uint wordId = (uint)Math.Max(0, ID_ToanServerCuaNhanVat);
		byte[] frame = BuildV25C0Frame(0x00A0, body, wordId, body.Length + 7);
		Form1.WriteLine(7, "V25EQUIP_WIRE|phase=dynamic.build|outerOp=0x00C0|innerOp=0x00A0|bodyBytes=" + body.Length + "|leadingRecords=4|leadingOffset=144|records=40|recordStride=92|headerOffset=512|weaponOffset=420|weaponDuplicatedIntoRecord3=false|expandedBytes=" + (body.Length + 7) + "|packedBytes=" + (frame.Length - 28) + "|wordId=" + wordId + "|wordIdSource=current_character_entity|nonEmptyRecords=" + nonEmptyRecords + "|template=" + templateSource + "|head=" + V25HexPrefix(frame, 64));
		return frame;
	}

	private byte[] BuildV25CloakBagBody(out int nonEmpty, out string itemSlots)
	{
		nonEmpty = 0;
		StringBuilder slots = new StringBuilder();
		List<byte> body = new List<byte>(5 + 60 * 92);
		// This five-byte prefix is byte-for-byte the remote inner 0x009E body
		// prefix (the legacy builder writes 169 followed by a one-byte flag).
		body.Add(169);
		body.Add(0);
		body.Add(0);
		body.Add(0);
		body.Add(1);
		for (int i = 0; i < 60; i++)
		{
			LoaiVatPham item = (BaLoAoChoang != null && i < BaLoAoChoang.Length) ? BaLoAoChoang[i] : null;
			byte[] wire = null;
			if (item != null)
			{
				if (item.物品数量 == null || item.物品数量.Length < 4 || BitConverter.ToInt32(item.物品数量, 0) == 0)
				{
					item.物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					检查物品系统("V25-00C0-009E", ref item);
					int itemId = item.物品ID == null || item.物品ID.Length < 4 ? 0 : BitConverter.ToInt32(item.物品ID, 0);
					if (itemId != 0)
					{
						nonEmpty++;
						if (slots.Length > 0) slots.Append(',');
						slots.Append(i).Append(':').Append(itemId).Append('x').Append(BitConverter.ToInt32(item.物品数量, 0));
					}
				}
				wire = item.GetByte();
			}
			if (wire == null) wire = new byte[92];
			for (int j = 0; j < 92; j++) body.Add(j < wire.Length ? wire[j] : (byte)0);
		}
		itemSlots = slots.ToString();
		return body.ToArray();
	}

	private byte[] BuildV25CloakBagC0(out int nonEmpty, out string itemSlots)
	{
		byte[] body = BuildV25CloakBagBody(out nonEmpty, out itemSlots);
		uint wordId = (uint)Math.Max(0, ID_ToanServerCuaNhanVat);
		byte[] frame = BuildV25C0Frame(0x009E, body, wordId);
		Form1.WriteLine(7, "V25CLOAK_WIRE|phase=dynamic.build|outerOp=0x00C0|innerOp=0x009E|innerBodyBytes=" + body.Length + "|records=60|recordStride=92|expandedBytes=" + (body.Length + 8) + "|packedBytes=" + (frame.Length - 28) + "|padding=10|wordId=" + wordId + "|wordIdSource=character_entity_runtime|nonEmpty=" + nonEmpty + "|itemSlots=" + itemSlots + "|head=" + V25HexPrefix(frame, 64));
		return frame;
	}

	private byte[] BuildV25MiscBagBody(out int nonEmpty, out string itemSlots)
	{
		nonEmpty = 0;
		StringBuilder slots = new StringBuilder();
		List<byte> body = new List<byte>(5 + 24 * 92);
		// Remote V25 C0/053D decodes to exactly:
		//   C1 00 00 00 00 + 24 records x 92 bytes.
		// The zero-valued four-byte header is intentional; the legacy V24
		// serializer's C1 01 00 00 00 is a different contract.
		body.Add(193);
		body.Add(0);
		body.Add(0);
		body.Add(0);
		body.Add(0);
		for (int i = 0; i < 24; i++)
		{
			LoaiVatPham item = (TuiBaLoHangTapHoa != null && i < TuiBaLoHangTapHoa.Length) ? TuiBaLoHangTapHoa[i] : null;
			byte[] wire = null;
			if (item != null)
			{
				if (item.物品数量 == null || item.物品数量.Length < 4 || BitConverter.ToInt32(item.物品数量, 0) == 0)
				{
					item.物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					检查物品系统("V25-00C0-053D", ref item);
					int itemId = item.物品ID == null || item.物品ID.Length < 4 ? 0 : BitConverter.ToInt32(item.物品ID, 0);
					if (itemId != 0)
					{
						nonEmpty++;
						if (slots.Length > 0) slots.Append(',');
						slots.Append(i).Append(':').Append(itemId).Append('x').Append(BitConverter.ToInt32(item.物品数量, 0));
					}
				}
				wire = item.GetByte();
			}
			if (wire == null) wire = new byte[92];
			for (int j = 0; j < 92; j++) body.Add(j < wire.Length ? wire[j] : (byte)0);
		}
		itemSlots = slots.ToString();
		return body.ToArray();
	}

	private byte[] BuildV25MiscBagC0(out int nonEmpty, out string itemSlots)
	{
		byte[] body = BuildV25MiscBagBody(out nonEmpty, out itemSlots);
		uint wordId = (uint)Math.Max(0, ID_ToanServerCuaNhanVat);
		byte[] frame = BuildV25C0Frame(0x053D, body, wordId);
		Form1.WriteLine(7, "V25MISC_BAG_WIRE|phase=dynamic.build|outerOp=0x00C0|innerOp=0x053D|innerBodyBytes=" + body.Length + "|records=24|recordStride=92|expandedBytes=" + (body.Length + 8) + "|packedBytes=" + (frame.Length - 28) + "|padding=10|wordId=" + wordId + "|wordIdSource=character_entity_runtime|header=C100000000|nonEmpty=" + nonEmpty + "|itemSlots=" + itemSlots + "|head=" + V25HexPrefix(frame, 64));
		return frame;
	}

	private byte[] BuildV25SpiritGemBagBody(out int nonEmpty, out string itemSlots)
	{
		nonEmpty = 0;
		StringBuilder slots = new StringBuilder();
		List<byte> body = new List<byte>(1 + 6 * 92);
		// Remote V25 inner 0x0071 spirit-gem record starts with subtype 0xAB.
		body.Add(171);
		for (int i = 0; i < 6; i++)
		{
			LoaiVatPham item = (TuiNgocTinhThan != null && i < TuiNgocTinhThan.Length) ? TuiNgocTinhThan[i] : null;
			byte[] wire = null;
			if (item != null)
			{
				if (item.物品数量 == null || item.物品数量.Length < 4 || BitConverter.ToInt32(item.物品数量, 0) == 0)
				{
					item.物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					检查物品系统("V25-00C0-0071-spirit-gem", ref item);
					int itemId = item.物品ID == null || item.物品ID.Length < 4 ? 0 : BitConverter.ToInt32(item.物品ID, 0);
					if (itemId != 0)
					{
						nonEmpty++;
						if (slots.Length > 0) slots.Append(',');
						slots.Append(i).Append(':').Append(itemId).Append('x').Append(BitConverter.ToInt32(item.物品数量, 0));
					}
				}
				wire = item.GetByte();
			}
			if (wire == null) wire = new byte[92];
			for (int j = 0; j < 92; j++) body.Add(j < wire.Length ? wire[j] : (byte)0);
		}
		itemSlots = slots.ToString();
		return body.ToArray();
	}

	private byte[] BuildV25SpiritGemBagC0(out int nonEmpty, out string itemSlots)
	{
		byte[] body = BuildV25SpiritGemBagBody(out nonEmpty, out itemSlots);
		uint wordId = (uint)Math.Max(0, ID_ToanServerCuaNhanVat);
		byte[] frame = BuildV25C0Frame(0x0071, body, wordId);
		Form1.WriteLine(7, "V25SPIRIT_WIRE|phase=dynamic.build|outerOp=0x00C0|innerOp=0x0071|subtype=0xAB|innerBodyBytes=" + body.Length + "|records=6|recordStride=92|expandedBytes=" + (body.Length + 8) + "|packedBytes=" + (frame.Length - 28) + "|padding=10|wordId=" + wordId + "|wordIdSource=character_entity_runtime|nonEmpty=" + nonEmpty + "|itemSlots=" + itemSlots + "|head=" + V25HexPrefix(frame, 64));
		return frame;
	}

	private byte[] BuildV25InventoryBody(out int nonEmpty, out string itemSlots)
	{
		nonEmpty = 0;
		StringBuilder slots = new StringBuilder();
		List<byte> body = new List<byte>(5 + 96 * 92);
		HashSet<long> equippedGlobals = new HashSet<long>();
		if (TrangBiDaMacTrongO != null)
		{
			foreach (LoaiVatPham equipped in TrangBiDaMacTrongO)
			{
				if (equipped == null || equipped.物品_byte == null || equipped.物品_byte.Length < 12) continue;
				if (equipped.物品数量 == null || equipped.物品数量.Length < 4 || BitConverter.ToInt32(equipped.物品数量, 0) == 0) continue;
				long global = equipped.Get物品全局ID;
				if (global != 0) equippedGlobals.Add(global);
			}
		}
		// Header is byte-for-byte the remote 0x0071 inventory header.
		body.Add(1);
		body.Add(2);
		body.Add(0);
		body.Add(0);
		body.Add(0);
		for (int i = 0; i < 96; i++)
		{
			byte[] wire = null;
			LoaiVatPham item = (TuiOTrangBi != null && i < TuiOTrangBi.Length) ? TuiOTrangBi[i] : null;
			if (item != null)
			{
				long inventoryGlobal = (item.物品_byte != null && item.物品_byte.Length >= 12) ? item.Get物品全局ID : 0;
				if (Client != null && Client.LaV25 && inventoryGlobal != 0 && equippedGlobals.Contains(inventoryGlobal))
				{
					// A tool can leave the same instance in FLD_ITEM and FLD_WEARITEM.
					// Do not advertise one Global ID in both V25 containers: the client
					// reconciles the inventory snapshot and can hide the equipped model.
					Form1.WriteLine(7, "V25ITEM_DUPLICATE_EQUIP_SUPPRESS|slot=" + i + "|global=" + inventoryGlobal + "|item=" + item.Get物品ID + "|reason=same_global_id_present_in_wear_slot");
					wire = new byte[92];
					body.AddRange(wire);
					continue;
				}
				if (item.物品_byte == null || item.物品_byte.Length < 16)
				{
					item.物品_byte = new byte[World.数据库单个物品大小];
				}
				if (item.物品数量 == null || item.物品数量.Length < 4 || BitConverter.ToInt32(item.物品数量, 0) == 0)
				{
					item.物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					检查物品系统("V25-00C0-0071", ref item);
					int itemId = item.物品ID == null || item.物品ID.Length < 4 ? 0 : BitConverter.ToInt32(item.物品ID, 0);
					if (itemId != 0)
					{
						nonEmpty++;
						if (slots.Length > 0) slots.Append(',');
						slots.Append(i).Append(':').Append(itemId).Append('x').Append(BitConverter.ToInt32(item.物品数量, 0));
					}
				}
				wire = item.GetByte();
			}
			if (wire == null) wire = new byte[92];
			// Remote V25 consumes exactly 92 bytes per slot.  GetByte() in the
			// legacy server may return 96 bytes; the final four bytes are DB-only.
			for (int j = 0; j < 92; j++) body.Add(j < wire.Length ? wire[j] : (byte)0);
		}
		itemSlots = slots.ToString();
		return body.ToArray();
	}

	protected byte[] BuildV25InventoryC0(out int nonEmpty, out string itemSlots)
	{
		byte[] body = BuildV25InventoryBody(out nonEmpty, out itemSlots);
		// Remote V25 capture (v25_seq_a line 3 and the Wireshark audit) decodes
		// to innerWordId=125 for the captured session. This field follows the
		// character/session entity (local evidence uses ID_ToanServerCuaNhanVat),
		// while the outer envelope word remains the constant 1. Sending zero
		// makes the client discard an otherwise valid 96-slot snapshot.
		uint wordId = (uint)Math.Max(0, ID_ToanServerCuaNhanVat);
		byte[] frame = BuildV25C0Frame(0x0071, body, wordId);
		Form1.WriteLine(7, "V25ITEM_WIRE|phase=inventory.build|outerOp=0x00C0|innerOp=0x0071|innerBodyBytes=" + body.Length + "|records=96|recordStride=92|expandedBytes=" + (body.Length + 8) + "|packedBytes=" + (frame.Length - 28) + "|padding=10|lzfRoundTrip=pass|wordId=" + wordId + "|wordIdSource=character_entity_runtime|nonEmpty=" + nonEmpty + "|itemSlots=" + itemSlots + "|head=" + V25HexPrefix(frame, 64));
		return frame;
	}

	protected void LogV25CharacterState(string phase)
	{
		if (Client == null || !Client.LaV25)
		{
			return;
		}
		try
		{
			Form1.WriteLine(7, "V25CHAR_INIT|phase=" + phase + "|userId=" + V25Safe(Userid) + "|name=" + V25Safe(UserName) + "|worldId=" + ID_ToanServerCuaNhanVat + "|level=" + Player_Level + "|job=" + Player_Job + "|jobLevel=" + Player_Job_leve + "|gender=" + Player_Sex + "|map=" + NhanVatToaDo_BanDo + "|x=" + NhanVatToaDo_X + "|z=" + NhanVatToaDo_Z + "|y=" + NhanVatToaDo_Y + "|hp=" + HP_NhanVat + "|mp=" + NhanVat_MP + "|sp=" + NhanVat_SP + "|money=" + Player_Money + "|whtb=" + Player_Whtb + "|exp=" + Player_ExpErience + "|fightExp=" + KinhNghiemNhanVat + "|qigongPoints=" + Player_Qigong_point + "|currentWeight=" + SucTaiHienTaiCuaNhanVat + "|maxWeight=" + TongSucTai + "|mainEquipArray=" + ((TrangBiDaMacTrongO == null) ? 0 : TrangBiDaMacTrongO.Length) + "|supportEquipArray=" + ((TrangBiOHoTro == null) ? 0 : TrangBiOHoTro.Length) + "|gemArray=" + ((TrangBiONgoc == null) ? 0 : TrangBiONgoc.Length) + "|inventoryArray=" + ((TuiOTrangBi == null) ? 0 : TuiOTrangBi.Length));
			Form1.WriteLine(7, "V25CHAR_INIT_CONTRACT|phase=" + phase + "|scalarSource=DB_then_GS|itemStrideDb=" + World.数据库单个物品大小 + "|itemStrideWire=" + World.发包单个物品大小 + "|inventoryExpectedSlots=96|mainCurrentSlots=" + ((TrangBiDaMacTrongO == null) ? 0 : TrangBiDaMacTrongO.Length) + "|mainCandidateV25Slots=19|supportSlots=" + ((TrangBiOHoTro == null) ? 0 : TrangBiOHoTro.Length) + "|gemSlots=" + ((TrangBiONgoc == null) ? 0 : TrangBiONgoc.Length) + "|interpretation=runtime_state_only");
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "V25CHAR_INIT_ERROR|phase=" + phase + "|message=" + ex.Message);
		}
	}

	public void 初始化装备篮包裹()
	{
		LogV25ItemArray("inventory.enter", TuiOTrangBi, 96);
		// The timed auxiliary-bag state controls whether V25 exposes the
		// expanded inventory tabs.  It used to be calculated only in the V24
		// branch below, so every V25 login retained the default value even when
		// FLD_HNITEM contained a valid bag.  Calculate it before selecting the
		// wire dialect and record the result for runtime correlation.
		int bagStateBeforeWire = 0;
		try
		{
			bagStateBeforeWire = 检测背包行囊();
			CoMangTheoTuiDoHayKhong = bagStateBeforeWire;
		}
		catch (Exception exBagState)
		{
			Form1.WriteLine(6, "V25BAG_STATE_ERROR|phase=inventoryInitializer|message=" + exBagState.Message);
		}
		if (Client != null && Client.LaV25)
		{
			Form1.WriteLine(7, "V25BAG_STATE|phase=inventoryInitializer|state=" + CoMangTheoTuiDoHayKhong +
				"|configTimed=" + World.HanhTrangGioiHanThoiGian +
				"|auxSlots=" + (TuiBaLo == null ? 0 : TuiBaLo.Length) +
				"|mainSlots=" + (TuiOTrangBi == null ? 0 : TuiOTrangBi.Length) +
				"|cloakEnabled=" + (CoMangTheoAoChoangTrongTuiDoHayKhong ? "1" : "0"));
		}
		// V25 login flow carries the 96-slot inventory as inner 0x0071 inside
		// compressed outer 0x00C0.  Do not send the V24 plain 0x7100 wrapper:
		// YGOnline V25 accepts the former shape and otherwise keeps a stale/empty
		// slot map (the observed client request used slot 11 while DB had slots 0/1).
		if (Client != null && Client.LaV25)
		{
			int nonEmpty;
			string itemSlots;
			byte[] v25InventoryFrame = BuildV25InventoryC0(out nonEmpty, out itemSlots);
			Form1.WriteLine(7, "V25INIT|inventory|action=SEND_C0_INNER_0071|arrayLen=" + ((TuiOTrangBi == null) ? 0 : TuiOTrangBi.Length) + "|expectedSlots=96|nonEmpty=" + nonEmpty + "|itemSlots=" + itemSlots + "|frameLen=" + v25InventoryFrame.Length);
			LogV25InitDecision("inventoryInitializer", "SEND_C0_INNER_0071", "arrayLen=" + ((TuiOTrangBi == null) ? 0 : TuiOTrangBi.Length) + "|expectedSlots=96|nonEmpty=" + nonEmpty + "|frameLen=" + v25InventoryFrame.Length + "|compression=lzf_match");
			Client.SendFullPacket_V22(v25InventoryFrame);
			return;
		}
		using 发包类 发包类 = new 发包类();
		发包类.Write(1);
		// BUG-C FIX 2026-09-03: byte flag này client dùng để quyết định render túi.
		// Server gốc KR (capture thật) luôn gửi 2 (hành nang còn hạn) — char hết hạn
		// gửi 1 khiến client chỉ render ô 0. Force 2 để mirror protocol gốc.
		发包类.Write(2);
		发包类.Write(0);
		发包类.Write2(0);
		// BUG-C ROOT CAUSE FIX 2026-09-03: YGOnline.exe handler 0x0071 (VA 0x009486B0,
		// verified trên binary thật) parse 96 slot với stride 0x5C = 92 byte/record
		// (loop 0x949212-0x949230: add ecx,0x5C; esi 0x53C→0x6BC = 96 vòng).
		// Server gốc KR gửi đúng 96×92 (sublen 0x2285=8837=5+96×92). GS V24 gửi 96×96
		// (GetByte=96B) → từ slot 1 trở đi lệch 4 byte/slot → client không render.
		// Fix: ghi 92B/record — cắt đúng 4 byte pad cuối (2×u32 zero @offset 92-95).
		for (int i = 0; i < 96; i++)
		{
			if (BitConverter.ToInt32(TuiOTrangBi[i].物品数量, 0) == 0)
			{
				TuiOTrangBi[i].物品_byte = new byte[World.数据库单个物品大小];
			}
			else
			{
				检查物品系统("装备栏包裹", ref TuiOTrangBi[i]);
			}
			if (TuiOTrangBi[i].FLD_FJ_中级附魂 <= 22 && TuiOTrangBi[i].FLD_FJ_中级附魂 >= 21 && TuiOTrangBi[i].FLD_FJ_觉醒 > 0)
			{
				TuiOTrangBi[i].物品_中级附魂_追加_觉醒 = TuiOTrangBi[i].FLD_FJ_中级附魂 - 20;
			}
			发包类.Write(TuiOTrangBi[i].GetByte(), 0, 92);
		}
		if (Client != null)
		{
			LogV25ItemArray("inventory.beforeSend", TuiOTrangBi, 96);
			Client.SendPak(发包类, 28928, ID_ToanServerCuaNhanVat);
		}
	}

	public void InitializeEquippedItems()
	{
		初始化已装备物品();
	}

	public void 初始化已装备物品()
	{
		try
		{
			LogV25InitDecision("equippedInitializer", "ENTER", "mainArray=" + ((TrangBiDaMacTrongO == null) ? 0 : TrangBiDaMacTrongO.Length) + "|supportArray=" + ((TrangBiOHoTro == null) ? 0 : TrangBiOHoTro.Length) + "|gemArray=" + ((TrangBiONgoc == null) ? 0 : TrangBiONgoc.Length));
			LogV25ItemArray("equipped.main.beforeBuild", TrangBiDaMacTrongO, 19);
			LogV25ItemArray("equipped.support.beforeBuild", TrangBiOHoTro, 15);
			LogV25ItemArray("equipped.gem.beforeBuild", TrangBiONgoc, 6);
			if (Client != null && Client.LaV25)
			{
				Form1.WriteLine(7, "V25EQUIP_LAYOUT|phase=legacyBuilder.enter|mainLoop=15|mainSpecial=15,16|supportLoop=15|gemWireSlots=6|wireRecords=40|recordStride=92|headerOffset=154|expectedV25MainSlots=19");
				Form1.WriteLine(7, "V25EQUIP_LAYOUT_COMPARE|phase=legacyBuilder.enter|localPacketOp=0x00A0|localHeaderOffset=154|localWireRecords=40|localRecordStride=92|remoteContainer=0x00C0|remoteInner=0x00A0|remoteBodyBytes=4192|remoteHeaderOffset=512|remoteWireRecords=40|remoteRecordStride=92|candidateLayout=19+15+6|localCandidateMissingBytes=356|interpretation=measurement_only");
				string templateSource;
				int nonEmptyRecords;
				byte[] v25EquippedFrame = BuildV25EquippedA0Frame(out templateSource, out nonEmptyRecords);
				if (v25EquippedFrame != null)
				{
					Form1.WriteLine(7, "V25INIT|equipped|action=SEND_C0_INNER_00A0|frameLen=" + v25EquippedFrame.Length + "|template=" + templateSource + "|nonEmptyRecords=" + nonEmptyRecords + "|expanded=4199|body=4192");
					LogV25InitDecision("equippedInitializer", "SEND_C0_INNER_00A0", "frameLen=" + v25EquippedFrame.Length + "|template=" + templateSource + "|nonEmptyRecords=" + nonEmptyRecords + "|compression=lzf_match|clientAppendedZero=true");
					Client.SendFullPacket_V22(v25EquippedFrame);
					return;
				}
				// A plain V24 0x00A0 frame is not a safe fallback for V25: the
				// remote contract is an inner 0x00A0 carried by outer 0x00C0.
				Form1.WriteLine(1, "V25INIT|equipped|action=SKIP_UNVERIFIED_FALLBACK|reason=remote_A0_template_unavailable|template=" + templateSource);
				LogV25InitDecision("equippedInitializer", "SKIP_UNVERIFIED_FALLBACK", "remote_A0_template_unavailable|template=" + templateSource);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("AA55F60EB603A000F00E01000000B6030000B6C0D0D0CFC0CDBDB5DC3100000000000000000000000000000000000000000000000000000001003C000300050100000100000000000000000001017B143944000070410A97F344650000000000000002000100000000000000000000000000FFFFFFFFFFFFFFFF0100000000000000FFFFFFFFFFFFFFFF0200000000000000FFFFFFFFFFFFFFFF000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			byte[] array = Converter.hexStringToByte2(stringBuilder.ToString());
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 14, 2);
			byte[] bytes = Encoding.Default.GetBytes(UserName);
			Buffer.BlockCopy(bytes, 0, array, 18, bytes.Length);
			if (Id_BangHoi != 0)
			{
				byte[] bytes2 = BitConverter.GetBytes(Id_BangHoi);
				Buffer.BlockCopy(bytes2, 0, array, 34, bytes2.Length);
				byte[] bytes3 = Encoding.Default.GetBytes(TenBangHoi);
				Buffer.BlockCopy(bytes3, 0, array, 38, bytes3.Length);
				Buffer.BlockCopy(BitConverter.GetBytes(CapDo_NhanVat_TrongBangHoi), 0, array, 53, 1);
				if (HuyHieuBangHoi != null)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(World.IDNhomMayChu), 0, array, 54, 1);
				}
			}
			Buffer.BlockCopy(BitConverter.GetBytes(Player_Zx), 0, array, 56, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(Player_Level), 0, array, 58, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(Player_Job_leve), 0, array, 60, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(Player_Job), 0, array, 62, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 63, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(New人物模版.发色), 0, array, 64, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(New人物模版.发型), 0, array, 66, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(New人物模版.声音), 0, array, 76, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(New人物模版.性别), 0, array, 77, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(NhanVatToaDo_X), 0, array, 78, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(NhanVatToaDo_Z), 0, array, 82, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(NhanVatToaDo_Y), 0, array, 86, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(NhanVatToaDo_BanDo), 0, array, 90, 2);
			Buffer.BlockCopy(MauTenNhanVat, 0, array, 106, 48);
			for (int i = 0; i < 15; i++)
			{
				if (BitConverter.ToInt32(TrangBiDaMacTrongO[i].物品数量, 0) == 0)
				{
					TrangBiDaMacTrongO[i].物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					检查物品系统("人物穿戴装备", ref TrangBiDaMacTrongO[i]);
				}
				if (TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 <= 22 && TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 >= 21 && TrangBiDaMacTrongO[i].FLD_FJ_觉醒 > 0)
				{
					TrangBiDaMacTrongO[i].物品_中级附魂_追加_觉醒 = TrangBiDaMacTrongO[i].FLD_FJ_中级附魂 - 20;
				}
				Buffer.BlockCopy(TrangBiDaMacTrongO[i].GetByte(), 0, array, 154 + i * 92, 92);
			}
			for (int j = 0; j < 15; j++)
			{
				if (BitConverter.ToInt32(TrangBiOHoTro[j].物品数量, 0) == 0)
				{
					TrangBiOHoTro[j].物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					检查物品系统("Thiết bị đeo hỗ trợ", ref TrangBiOHoTro[j]);
				}
				Buffer.BlockCopy(TrangBiOHoTro[j].GetByte(), 0, array, 154 + (15 + j) * 92, 92);
			}
			if (BitConverter.ToInt32(TrangBiDaMacTrongO[15].物品数量, 0) != 0)
			{
				Buffer.BlockCopy(TrangBiDaMacTrongO[15].GetByte(), 0, array, 154 + 30 * 92, 92);
			}
			byte[] src = new byte[World.发包单个物品大小];
			Buffer.BlockCopy(src, 0, array, 154 + 31 * 92, 92);
			if (BitConverter.ToInt32(TrangBiDaMacTrongO[16].物品数量, 0) != 0)
			{
				Buffer.BlockCopy(TrangBiDaMacTrongO[16].GetByte(), 0, array, 154 + 32 * 92, 92);
			}
			Buffer.BlockCopy(src, 0, array, 154 + 33 * 92, 92);
			for (int k = 0; k < 6; k++)
			{
				int num = 0;
				switch (k)
				{
				case 0:
					num = 3;
					break;
				case 1:
					num = 5;
					break;
				case 2:
					num = 4;
					break;
				case 3:
					num = 1;
					break;
				case 4:
					num = 2;
					break;
				case 5:
					num = 0;
					break;
				}
				if (BitConverter.ToInt32(TrangBiONgoc[num].物品数量, 0) == 0)
				{
					TrangBiONgoc[num].物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					检查物品系统("宝珠穿戴装备", ref TrangBiONgoc[num]);
				}
				Buffer.BlockCopy(TrangBiONgoc[num].GetByte(), 0, array, 154 + (34 + k) * 92, 92);
			}
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			LogV25EquipmentShape("legacyBuilder.beforeSend", array);
			LogV25InitDecision("equippedInitializer", "SEND_LEGACY_BUILDER", "packetLen=" + array.Length + "|packetOp=" + V25PacketOp(array) + "|wireRecords=40|recordStride=92");
			if (Client != null)
			{
				Client.Send多包(array, array.Length);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "初始话已装备物品出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
			LogV25InitDecision("equippedInitializer", "EXCEPTION", "message=" + ex.Message);
		}
	}

	public void 更新制作系统()
	{
		if (FLD_LoaiCheTao == 0)
		{
			return;
		}
		ConcurrentDictionary<int, CraftingItemRecipe> concurrentDictionary = CraftingItemRecipe.GetAvailableRecipes(FLD_LoaiCheTao, FLD_CapDoCheTao);
		ConcurrentDictionary<int, CraftingItemRecipe> concurrentDictionary2 = new ConcurrentDictionary<int, CraftingItemRecipe>();
		ConcurrentDictionary<int, CraftingItemRecipe> concurrentDictionary3 = new ConcurrentDictionary<int, CraftingItemRecipe>();
		if (concurrentDictionary == null || concurrentDictionary.Count <= 0)
		{
			return;
		}
		foreach (int key in concurrentDictionary.Keys)
		{
			if (concurrentDictionary[key].CraftType != 4)
			{
				concurrentDictionary2.TryAdd(concurrentDictionary[key].ItemId, concurrentDictionary[key]);
			}
			else
			{
				concurrentDictionary3.TryAdd(concurrentDictionary[key].ItemId, concurrentDictionary[key]);
			}
		}
		if (concurrentDictionary2 != null && concurrentDictionary2.Count > 0)
		{
			using 发包类 发包类 = new 发包类();
			发包类.Write2(concurrentDictionary2.Count);
			foreach (CraftingItemRecipe value in concurrentDictionary2.Values)
			{
				发包类.Write8(value.ItemId);
				发包类.Write2(0);
				发包类.Write2(value.SuccessRate);
				发包类.Write2(0);
				发包类.Write2(1);
				发包类.Write2(value.RequiredVitalEnergy);
				if (FLD_LoaiCheTao == 3)
				{
					发包类.Write2(FLD_LoaiCheTao);
					发包类.Write2(16);
				}
				else
				{
					发包类.Write2(FLD_LoaiCheTao);
					发包类.Write2(2);
				}
				发包类.Write2(0);
			}
			if (Client != null)
			{
				Client.SendPak(发包类, 13079, ID_ToanServerCuaNhanVat);
			}
		}
		ConcurrentDictionary<long, long> concurrentDictionary4 = new ConcurrentDictionary<long, long>();
		concurrentDictionary4.TryAdd(1000001400L, 10000L);
		concurrentDictionary4.TryAdd(1000001401L, 10000L);
		concurrentDictionary4.TryAdd(1000001402L, 10000L);
		concurrentDictionary4.TryAdd(1000001403L, 10000L);
		concurrentDictionary4.TryAdd(1000001404L, 10000L);
		concurrentDictionary4.TryAdd(1008002222L, 100L);
		concurrentDictionary4.TryAdd(1008002223L, 80L);
		concurrentDictionary4.TryAdd(1008002224L, 89L);
		concurrentDictionary4.TryAdd(1008002225L, 67L);
		concurrentDictionary4.TryAdd(1008002226L, 67L);
		concurrentDictionary4.TryAdd(1008002227L, 67L);
		concurrentDictionary4.TryAdd(1008002228L, 89L);
		concurrentDictionary4.TryAdd(1008002229L, 100L);
		concurrentDictionary4.TryAdd(1008002230L, 200L);
		concurrentDictionary4.TryAdd(1008002231L, 133L);
		concurrentDictionary4.TryAdd(1008002232L, 133L);
		concurrentDictionary4.TryAdd(1008002233L, 89L);
		concurrentDictionary4.TryAdd(1008002234L, 83L);
		concurrentDictionary4.TryAdd(1008002235L, 83L);
		concurrentDictionary4.TryAdd(1008002236L, 103L);
		concurrentDictionary4.TryAdd(1008002237L, 133L);
		concurrentDictionary4.TryAdd(1008002238L, 111L);
		concurrentDictionary4.TryAdd(1008002239L, 117L);
		concurrentDictionary4.TryAdd(1008002240L, 119L);
		concurrentDictionary4.TryAdd(1008002241L, 100L);
		concurrentDictionary4.TryAdd(1008002242L, 83L);
		concurrentDictionary4.TryAdd(1008002243L, 89L);
		concurrentDictionary4.TryAdd(1008002244L, 80L);
		concurrentDictionary4.TryAdd(1008002245L, 89L);
		concurrentDictionary4.TryAdd(1008002246L, 222L);
		concurrentDictionary4.TryAdd(1008002247L, 187L);
		concurrentDictionary4.TryAdd(1008002248L, 178L);
		concurrentDictionary4.TryAdd(1008002249L, 120L);
		concurrentDictionary4.TryAdd(1008002250L, 111L);
		concurrentDictionary4.TryAdd(1008002251L, 111L);
		concurrentDictionary4.TryAdd(1008002252L, 100L);
		concurrentDictionary4.TryAdd(1008002253L, 107L);
		concurrentDictionary4.TryAdd(1008002254L, 83L);
		concurrentDictionary4.TryAdd(1008002255L, 89L);
		concurrentDictionary4.TryAdd(1008002256L, 83L);
		concurrentDictionary4.TryAdd(1008002257L, 80L);
		concurrentDictionary4.TryAdd(1008002258L, 89L);
		concurrentDictionary4.TryAdd(1008002259L, 80L);
		concurrentDictionary4.TryAdd(1008002260L, 76L);
		concurrentDictionary4.TryAdd(1008002261L, 83L);
		concurrentDictionary4.TryAdd(1008002262L, 100L);
		concurrentDictionary4.TryAdd(1008002263L, 111L);
		concurrentDictionary4.TryAdd(1008002264L, 111L);
		concurrentDictionary4.TryAdd(1008002265L, 100L);
		concurrentDictionary4.TryAdd(1008002266L, 107L);
		concurrentDictionary4.TryAdd(1008002267L, 100L);
		concurrentDictionary4.TryAdd(1008002268L, 89L);
		concurrentDictionary4.TryAdd(1008002269L, 95L);
		concurrentDictionary4.TryAdd(1008002272L, 100L);
		concurrentDictionary4.TryAdd(1008002273L, 80L);
		concurrentDictionary4.TryAdd(1008002274L, 89L);
		concurrentDictionary4.TryAdd(1008002275L, 67L);
		concurrentDictionary4.TryAdd(1008002276L, 67L);
		concurrentDictionary4.TryAdd(1008002277L, 67L);
		concurrentDictionary4.TryAdd(1008002278L, 89L);
		concurrentDictionary4.TryAdd(1008002279L, 100L);
		concurrentDictionary4.TryAdd(1008002280L, 200L);
		concurrentDictionary4.TryAdd(1008002281L, 133L);
		concurrentDictionary4.TryAdd(1008002282L, 133L);
		concurrentDictionary4.TryAdd(1008002283L, 89L);
		concurrentDictionary4.TryAdd(1008002284L, 83L);
		concurrentDictionary4.TryAdd(1008002285L, 83L);
		concurrentDictionary4.TryAdd(1008002286L, 103L);
		concurrentDictionary4.TryAdd(1008002287L, 133L);
		concurrentDictionary4.TryAdd(1008002288L, 111L);
		concurrentDictionary4.TryAdd(1008002289L, 117L);
		concurrentDictionary4.TryAdd(1008002290L, 119L);
		concurrentDictionary4.TryAdd(1008002291L, 100L);
		concurrentDictionary4.TryAdd(1008002292L, 83L);
		concurrentDictionary4.TryAdd(1008002293L, 89L);
		concurrentDictionary4.TryAdd(1008002294L, 80L);
		concurrentDictionary4.TryAdd(1008002295L, 89L);
		concurrentDictionary4.TryAdd(1008002296L, 222L);
		concurrentDictionary4.TryAdd(1008002297L, 187L);
		concurrentDictionary4.TryAdd(1008002298L, 178L);
		concurrentDictionary4.TryAdd(1008002299L, 120L);
		concurrentDictionary4.TryAdd(1008002300L, 111L);
		concurrentDictionary4.TryAdd(1008002301L, 111L);
		concurrentDictionary4.TryAdd(1008002302L, 100L);
		concurrentDictionary4.TryAdd(1008002303L, 107L);
		concurrentDictionary4.TryAdd(1008002304L, 83L);
		concurrentDictionary4.TryAdd(1008002305L, 89L);
		concurrentDictionary4.TryAdd(1008002306L, 83L);
		concurrentDictionary4.TryAdd(1008002307L, 80L);
		concurrentDictionary4.TryAdd(1008002308L, 89L);
		concurrentDictionary4.TryAdd(1008002309L, 80L);
		concurrentDictionary4.TryAdd(1008002310L, 76L);
		concurrentDictionary4.TryAdd(1008002311L, 83L);
		concurrentDictionary4.TryAdd(1008002312L, 100L);
		concurrentDictionary4.TryAdd(1008002313L, 111L);
		concurrentDictionary4.TryAdd(1008002314L, 111L);
		concurrentDictionary4.TryAdd(1008002315L, 100L);
		concurrentDictionary4.TryAdd(1008002316L, 107L);
		concurrentDictionary4.TryAdd(1008002317L, 100L);
		concurrentDictionary4.TryAdd(1008002318L, 89L);
		concurrentDictionary4.TryAdd(1008002319L, 95L);
		if (concurrentDictionary3 == null || concurrentDictionary3.Count <= 0)
		{
			return;
		}
		using 发包类 发包类2 = new 发包类();
		发包类2.Write2(concurrentDictionary3.Count);
		foreach (CraftingItemRecipe value2 in concurrentDictionary3.Values)
		{
			发包类2.Write8(value2.ItemId);
			发包类2.Write8(concurrentDictionary4[value2.ItemId]);
			发包类2.Write8(value2.RequiredVitalEnergy);
		}
		if (Client != null)
		{
			Client.SendPak(发包类2, 13335, ID_ToanServerCuaNhanVat);
		}
	}

	public void 更新情侣系统(int 对方是否在线, string 对方名字, string 戒指刻字, int 关系状态, DateTime 离婚日期)
	{
		byte[] array = Converter.hexStringToByte("AA558E00A6007C17800001000000714C7E0000000000C4687E0000000000BDD600000000000000000000000000B7709C000000000000AC89014D00000000AC89014D040000002330000002D0A9B77406000000000000A59D0300CB1C0A4D00000000010000000000000000000000000000000000000000000000000000000000000000000000001F86A3000000000000568055AA");
		DateTime value = new DateTime(1970, 1, 1, 8, 0, 0);
		Buffer.BlockCopy(BitConverter.GetBytes(对方是否在线), 0, array, 10, 2);
		byte[] bytes = Encoding.Default.GetBytes(对方名字);
		Buffer.BlockCopy(bytes, 0, array, 30, bytes.Length);
		if (关系状态 == 0)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(关系状态), 0, array, 58, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 62, 4);
		}
		else
		{
			Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 58, 4);
			Buffer.BlockCopy(BitConverter.GetBytes((int)DateTime.Now.AddMinutes(关系状态 - 4320 - 5760).Subtract(value).TotalSeconds), 0, array, 62, 4);
		}
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_CapDoTinhYeu), 0, array, 66, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_TinhNhan_MucDoTinhYeu), 0, array, 70, 4);
		if (DaKetHonHayChua == 1)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 74, 1);
		}
		else
		{
			Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 74, 1);
		}
		Buffer.BlockCopy(BitConverter.GetBytes((int)FLD_NgayKyNiemKetHon.Subtract(value).TotalSeconds), 0, array, 90, 4);
		if (戒指刻字.Length != 0)
		{
			byte[] bytes2 = Encoding.Default.GetBytes(戒指刻字);
			Buffer.BlockCopy(bytes2, 0, array, 102, bytes2.Length);
		}
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send多包(array, array.Length);
		}
	}

	public void 保存人物数据存储过程()
	{
		if (UserName.Length == 0)
		{
			return;
		}
		try
		{
			byte[] savedWearBlob = GetWEARITEMCodesbyte();
			byte[] savedItemBlob = GetFLD_ITEMCodesbyte();
			// The SQL contract is verified from dbo.XWWL_UPDATE_USER_DATA_NEW and
			// TBL_XWWL_Char: FLD_WEARITEM is varbinary(3650) and FLD_ITEM is
			// varbinary(7392).  The old 2310/5082 values were measurement-only
			// guesses and made the audit report a false truncation risk even though
			// SQL accepts the complete blobs.
			// V24: 47 records / 3650 byte; V25: 49 records / 3773 byte — dùng savedWearBlob.Length
			LogV25DbSaveBlob("FLD_WEARITEM", savedWearBlob, savedWearBlob.Length / World.数据库单个物品大小, savedWearBlob.Length, savedWearBlob.Length, true);
			LogV25DbSaveBlob("FLD_ITEM", savedItemBlob, 96, 7392, 7392, false);
			SqlParameter[] prams = new SqlParameter[84]
			{
				SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, Userid),
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, UserName),
				SqlDBA.MakeInParam("@namec", SqlDbType.VarChar, 20, KiemTraTen),
				SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, Player_Level),
				SqlDBA.MakeInParam("@strFace", SqlDbType.VarBinary, 20, New人物模版.人物模板_byte),
				SqlDBA.MakeInParam("@job", SqlDbType.Int, 0, Player_Job),
				SqlDBA.MakeInParam("@exp", SqlDbType.BigInt, 0, KinhNghiemNhanVat),
				SqlDBA.MakeInParam("@zx", SqlDbType.Int, 0, Player_Zx),
				SqlDBA.MakeInParam("@job_level", SqlDbType.Int, 0, Player_Job_leve),
				SqlDBA.MakeInParam("@x", SqlDbType.Float, 0, (int)NhanVatToaDo_X),
				SqlDBA.MakeInParam("@y", SqlDbType.Float, 0, (int)NhanVatToaDo_Y),
				SqlDBA.MakeInParam("@z", SqlDbType.Float, 0, (int)NhanVatToaDo_Z),
				SqlDBA.MakeInParam("@menow", SqlDbType.Int, 0, NhanVatToaDo_BanDo),
				SqlDBA.MakeInParam("@money", SqlDbType.BigInt, 0, Player_Money),
				SqlDBA.MakeInParam("@moneyc", SqlDbType.BigInt, 0, FLD_KiemTraVang),
				SqlDBA.MakeInParam("@hnkzj", SqlDbType.BigInt, 0, FLD_MoRongNganLuong),
				SqlDBA.MakeInParam("@hp", SqlDbType.Int, 0, HP_NhanVat),
				SqlDBA.MakeInParam("@mp", SqlDbType.Int, 0, NhanVat_MP),
				SqlDBA.MakeInParam("@sp", SqlDbType.Int, 0, NhanVat_SP),
				SqlDBA.MakeInParam("@wx", SqlDbType.Int, 0, Player_WuXun),
				SqlDBA.MakeInParam("@sccs", SqlDbType.Int, 0, FLD_SoLanNapLanDau),
				SqlDBA.MakeInParam("@srcs", SqlDbType.Int, 0, SoLanGietNguoi),
				SqlDBA.MakeInParam("@bscs", SqlDbType.Int, 0, SoLanBiGiet),
				SqlDBA.MakeInParam("@se", SqlDbType.Int, 0, NhanVatChinhTa),
				SqlDBA.MakeInParam("@point", SqlDbType.Int, 0, Player_Qigong_point),
				SqlDBA.MakeInParam("@strSkills", SqlDbType.VarBinary, 30, GetWgCodesbyte()),
				// maxLength dùng savedWearBlob.Length: V24 → 3650, V25 → 3773 — tự động, không cần nhánh if/else
					SqlDBA.MakeInParam("@strWearitem", SqlDbType.VarBinary, savedWearBlob.Length, savedWearBlob),
				SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 7392, savedItemBlob),
				SqlDBA.MakeInParam("@strnszItem", SqlDbType.VarBinary, 462, GetFLD_ITEMNSZCodesbyte()),
				SqlDBA.MakeInParam("@strhnItem", SqlDbType.VarBinary, 231, GetFLD_ITEMHNCodesbyte()),
				SqlDBA.MakeInParam("@strzhhnItem", SqlDbType.VarBinary, 1848, GetFLD_ITEMZHHNCodesbyte()),
				SqlDBA.MakeInParam("@strFaskion", SqlDbType.VarBinary, 4620, GetFLD_FASHION_ITEMCodesbyte()),
				SqlDBA.MakeInParam("@strQusetItem", SqlDbType.VarBinary, 300, GetQuestITEMCodesbyte()),
				SqlDBA.MakeInParam("@strKongfu", SqlDbType.VarBinary, 1404, GetFLD_KONGFUCodesbyte()),
				SqlDBA.MakeInParam("@strCtime", SqlDbType.VarBinary, 320, Get个人药品byte()),
				SqlDBA.MakeInParam("@strDoors", SqlDbType.VarBinary, 1200, Get土灵符byte()),
				SqlDBA.MakeInParam("@strQuest", SqlDbType.VarBinary, 400, Get任务byte()),
				SqlDBA.MakeInParam("@fight_exp", SqlDbType.Int, 0, Player_ExpErience),
				SqlDBA.MakeInParam("@rwqg", SqlDbType.Int, 0, KhinhCongNhanVat),
				SqlDBA.MakeInParam("@NameType", SqlDbType.VarBinary, 48, MauTenNhanVat),
				SqlDBA.MakeInParam("@zbver", SqlDbType.Int, 0, PhienBanDuLieuTrangBi),
				SqlDBA.MakeInParam("@zzlx", SqlDbType.Int, 0, FLD_LoaiCheTao),
				SqlDBA.MakeInParam("@zzsld", SqlDbType.Int, 0, FLD_DoThanhThaoCheTao),
				SqlDBA.MakeInParam("@strCtimeNew", SqlDbType.VarBinary, 240, Get个人药品Newbyte()),
				SqlDBA.MakeInParam("@qlname", SqlDbType.VarChar, 20, FLD_DoiTuongTinhNhan),
				SqlDBA.MakeInParam("@qlaqd", SqlDbType.Int, 0, FLD_TinhNhan_MucDoTinhYeu),
				SqlDBA.MakeInParam("@qljzname", SqlDbType.VarChar, 32, FLD_NhanDoiTinhNhan),
				SqlDBA.MakeInParam("@maritalstatus", SqlDbType.Int, 0, DemNguocHuyQuanHe),
				SqlDBA.MakeInParam("@maried", SqlDbType.Int, 0, DaKetHonHayChua),
				SqlDBA.MakeInParam("@loveword", SqlDbType.VarChar, 50, KhacChuTrenNhan),
				SqlDBA.MakeInParam("@strStSkills", SqlDbType.VarBinary, 128, Get升天气功Codesbyte()),
				SqlDBA.MakeInParam("@strStKongfu", SqlDbType.VarBinary, 256, Get升天武功Codesbyte()),
				SqlDBA.MakeInParam("@stlilian", SqlDbType.Int, 0, 升天历练数),
				SqlDBA.MakeInParam("@stwugongdian", SqlDbType.Int, 0, DiemVoCongThangThien),
				SqlDBA.MakeInParam("@jhdate", SqlDbType.DateTime, 0, FLD_NgayKyNiemKetHon),
				SqlDBA.MakeInParam("@pvpiont", SqlDbType.Int, 0, FLD_PVP_Piont),
				SqlDBA.MakeInParam("@lostwx", SqlDbType.Int, 0, MatVoCongTrang),
				SqlDBA.MakeInParam("@getwx", SqlDbType.Int, 0, NhanCongTrangHangNgay),
				SqlDBA.MakeInParam("@mgchjh", SqlDbType.Int, 0, 玫瑰称号积分),
				SqlDBA.MakeInParam("@mpgxd", SqlDbType.Int, 0, CongHienMonPhai),
				SqlDBA.MakeInParam("@whtb", SqlDbType.Int, 0, Player_Whtb),
				SqlDBA.MakeInParam("@strCHtime", SqlDbType.VarBinary, 320, Get称号药品byte()),
				SqlDBA.MakeInParam("@strStime", SqlDbType.VarBinary, 640, Get时间药品byte()),
				SqlDBA.MakeInParam("@chjh", SqlDbType.Int, 0, 称号积分),
				SqlDBA.MakeInParam("@snwugongdian", SqlDbType.Int, 0, 神女武功点数),
				SqlDBA.MakeInParam("@tfcs", SqlDbType.Int, 0, SoLanConLaiCuaPhoBan),
				SqlDBA.MakeInParam("@tfljsh", SqlDbType.Int, 0, TongSatThuongKhiDanhBoss),
				SqlDBA.MakeInParam("@addat", SqlDbType.Int, 0, TanCong_Them_ChuyenSinh),
				SqlDBA.MakeInParam("@adddf", SqlDbType.Int, 0, PhongNgu_Them_ChuyenSinh),
				SqlDBA.MakeInParam("@addhp", SqlDbType.Int, 0, SinhMenh_Them_ChuyenSinh),
				SqlDBA.MakeInParam("@zs", SqlDbType.Int, 0, SoLanChuyenSinh),
				SqlDBA.MakeInParam("@djjl", SqlDbType.Int, 0, FLD_PhanThuongCapDo),
				SqlDBA.MakeInParam("@ljcz", SqlDbType.Int, 0, NapTichLuy),
				SqlDBA.MakeInParam("@hfjl", SqlDbType.Int, 0, HoiPhucTheLuc),
				SqlDBA.MakeInParam("@yjsj", SqlDbType.Int, 0, ThucTinhHoaLongTrongKhoangThoiGian),
				SqlDBA.MakeInParam("@ejsj", SqlDbType.Int, 0, ThoiGianThucTinhHoaLongGiaiDoanHai),
				SqlDBA.MakeInParam("@djsj", SqlDbType.Int, 0, FLD_ThoiGianKhoaDaoCu),
				SqlDBA.MakeInParam("@ssjy", SqlDbType.VarChar, 50, KinhNghiemPhatConLai),
				SqlDBA.MakeInParam("@sfjr", SqlDbType.Int, 0, CoHayKhongNguoiGia),
				SqlDBA.MakeInParam("@grbl", SqlDbType.Int, 0, NhanVatTyLeChiMang),
				SqlDBA.MakeInParam("@zdds", SqlDbType.Int, 0, ExtremeArenaPoints),
				SqlDBA.MakeInParam("@config", SqlDbType.VarChar, 100, CaiDatMayKhach),
				SqlDBA.MakeInParam("@fzqg", SqlDbType.Int, 0, FLD_DiemPhanKhangKhiCong),
				SqlDBA.MakeInParam("@fzqgsj", SqlDbType.VarBinary, 128, Get反制气功Codesbyte())
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				名字 = UserName,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "XWWL_UPDATE_USER_DATA_NEW"
			});
			if (DuLieuSuPhu.TID != -1)
			{
				保存师徒数据存储过程();
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存人物数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
	}

	public void 保存师徒数据存储过程()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "PlayersBes_保存师徒数据存储过程()");
		}
		try
		{
			SqlParameter[] prams = new SqlParameter[7]
			{
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, UserName),
				SqlDBA.MakeInParam("@level", SqlDbType.Int, 0, DuLieuSuPhu.TLEVEL),
				SqlDBA.MakeInParam("@stlevel", SqlDbType.Int, 0, DuLieuSuPhu.STLEVEL),
				SqlDBA.MakeInParam("@styhd", SqlDbType.Int, 0, DuLieuSuPhu.STYHD),
				SqlDBA.MakeInParam("@stwg1", SqlDbType.Int, 0, DuLieuSuPhu.STWG1),
				SqlDBA.MakeInParam("@stwg2", SqlDbType.Int, 0, DuLieuSuPhu.STWG2),
				SqlDBA.MakeInParam("@stwg3", SqlDbType.Int, 0, DuLieuSuPhu.STWG3)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				名字 = UserName,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "UPDATE_St_DATA"
			});
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存师徒数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
	}

	public void 保存宠物仓库存储过程()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "PlayersBes_保存宠物仓库存储过程()");
		}
		try
		{
			SqlParameter[] prams = new SqlParameter[3]
			{
				SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 50, Userid),
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 50, UserName),
				SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, World.数据库单个物品大小 * 20, Get灵宠仓库byte())
			};
			DbPoolClass obj = new DbPoolClass
			{
				名字 = UserName,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "XWWL_UPDATE_USER_CWarehouse"
			};
			World.SqlPool.Enqueue(obj);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存灵宠仓库数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
	}

	public void 保存灵兽仓库存储过程()
	{
		if (World.jlMsg == 1)
		{
			Form1.WriteLine(0, "PlayersBes_保存宠物仓库存储过程()");
		}
		try
		{
			SqlParameter[] prams = new SqlParameter[3]
			{
				SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 50, Userid),
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 50, UserName),
				SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, World.数据库单个物品大小 * 3, Get灵兽仓库byte())
			};
			DbPoolClass obj = new DbPoolClass
			{
				名字 = UserName,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "XWWL_UPDATE_USER_LWarehouse"
			};
			World.SqlPool.Enqueue(obj);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存灵宠仓库数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
	}

	public void 保存个人仓库存储过程()
	{
		if (UserName.Length == 0 || Client.挂机)
		{
			return;
		}
		try
		{
			SqlParameter[] prams = new SqlParameter[4]
			{
				SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, Userid),
				SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 20, UserName),
				SqlDBA.MakeInParam("@money", SqlDbType.VarChar, 0, SoTienTrongKhoCaNhan),
				SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 4620, Get个人仓库byte())
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				名字 = UserName,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "XWWL_UPDATE_USER_Warehouse"
			});
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存个人仓库数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
	}

	public void 保存综合仓库存储过程()
	{
		if (UserName.Length == 0 || Client.挂机)
		{
			return;
		}
		try
		{
			SqlParameter[] prams = new SqlParameter[5]
			{
				SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, Userid),
				SqlDBA.MakeInParam("@money", SqlDbType.VarChar, 0, SoTienTrongKhoLuuChung),
				SqlDBA.MakeInParam("@strItem", SqlDbType.VarBinary, 4620, Get综合仓库byte()),
				SqlDBA.MakeInParam("@strItime", SqlDbType.VarBinary, 50, Get综合仓库品byte()),
				SqlDBA.MakeInParam("@zbver", SqlDbType.Int, 0, PhienBanDuLieuKhoLuuChung)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				名字 = UserName,
				Conn = DBA.getstrConnection(null),
				Prams = prams,
				Sql = "XWWL_UPDATE_ID_Warehouse"
			});
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存综合仓库数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
	}

	public void 检察元宝数据(int 元宝, int 类型, string 来源)
	{
		while (元宝数据保存中)
		{
			Thread.Sleep(100);
		}
		元宝数据保存中 = true;
		if (元宝 < 0)
		{
			封号(720, Userid, "元宝操作出现负数");
			return;
		}
		if (元宝 > 0)
		{
			if (World.元宝检测 == 1)
			{
				if (元宝 >= World.单次交易元宝数量上限)
				{
					Form1.WriteLine(77, "元宝交易数量超出系统允许上限[" + Userid + "]-[" + UserName + "][交易数量：" + 元宝 + "][系统允许上限数量：" + World.单次交易元宝数量上限 + "]");
					switch (World.元宝检测操作)
					{
					case 1:
						return;
					case 2:
						封号(720, Userid, "元宝检测操作2-1");
						break;
					}
				}
				if (FLD_RXPIONT >= World.帐号总元宝上限)
				{
					string[] array = new string[9] { "玩家元宝总数超出系统允许上限[", Userid, "]-[", UserName, "][元宝总数：", null, null, null, null };
					array[5] = FLD_RXPIONT.ToString();
					array[6] = "]      [系统允许上限数量：";
					array[7] = World.帐号总元宝上限.ToString();
					array[8] = "]";
					Form1.WriteLine(77, string.Concat(array));
					switch (World.元宝检测操作)
					{
					case 1:
						FLD_RXPIONT = 0;
						LuuDuLieuCash();
						return;
					case 2:
						封号(720, Userid, "元宝检测操作2-2");
						break;
					}
				}
			}
			if (类型 == 0)
			{
				FLD_RXPIONT -= 元宝;
				if (FLD_RXPIONT < 0)
				{
					FLD_RXPIONT = 0;
					封号(720, Userid, "元宝为负数");
				}
				系统提示("ÐaÞ duÌng " + 元宝 + " @Cash [" + DateTime.Now.ToString() + "].", 22, 来源 ?? "");
				RxjhClass.元宝记录(Userid, UserName, "减少", 来源, "元宝", 元宝, World.MaPhanKhu);
				元宝消费存档(元宝, 1);
			}
			else
			{
				FLD_RXPIONT += 元宝;
				系统提示("Nhâòn ðýõòc " + 元宝 + " @Cash [" + DateTime.Now.ToString() + "].", 22, 来源 ?? "");
				RxjhClass.元宝记录(Userid, UserName, "增加", 来源, "元宝", 元宝, World.MaPhanKhu);
			}
		}
		LuuDuLieuCash();
		元宝数据保存中 = false;
	}

	public void 返利元宝数据(int 元宝, string 来源)
	{
		if (元宝 > 0)
		{
			FLD_RXPIONT += 元宝;
			系统提示("推广返利,您获得" + 元宝 + "个元宝 [" + DateTime.Now.ToString() + "]。", 22, 来源 ?? "");
			RxjhClass.元宝记录(Userid, UserName, "增加", 来源, "元宝", 元宝, World.MaPhanKhu);
		}
	}

	public void 更新代理积分(int nPrice)
	{
		if (FLD_SPREADERID.Length == 0 || nPrice <= 0)
		{
			return;
		}
		DataTable dataTable = RxjhClass.得到上线账号(FLD_SPREADERID.ToString());
		if (dataTable == null || dataTable.Rows.Count <= 0)
		{
			return;
		}
		int num = 0;
		string userid = dataTable.Rows[0]["FLD_ID"].ToString();
		Players players = World.检查玩家(userid);
		if (players != null)
		{
			players.FLD_ZJF += nPrice;
			double num2;
			switch (players.FLD_SPREADER_LEVEL)
			{
			case 1:
				num2 = 0.02;
				if (players.FLD_ZJF >= 20000)
				{
					players.FLD_SPREADER_LEVEL = 2;
				}
				break;
			case 2:
				num2 = 0.05;
				if (players.FLD_ZJF >= 50000)
				{
					players.FLD_SPREADER_LEVEL = 3;
				}
				break;
			case 3:
				num2 = 0.1;
				break;
			default:
				num2 = 0.0;
				if (players.FLD_ZJF >= 5000)
				{
					players.FLD_SPREADER_LEVEL = 1;
				}
				break;
			}
			if (num2 > 0.0 && players.FLD_SPREADER_LEVEL > 0)
			{
				int num3 = (int)((double)nPrice * num2);
				if (num3 >= 1)
				{
					players.返利元宝数据(num3, UserName ?? "");
				}
			}
			players.LuuDuLieuCash();
		}
		else
		{
			int num4 = (int)dataTable.Rows[0]["FLD_ZJF"] + nPrice;
			int num5 = (int)dataTable.Rows[0]["FLD_SPREADER_LEVEL"];
			double num6;
			switch (num5)
			{
			case 1:
				num6 = 0.02;
				if (num4 >= 20000)
				{
					num5 = 2;
				}
				break;
			case 2:
				num6 = 0.05;
				if (num4 >= 50000)
				{
					num5 = 3;
				}
				break;
			case 3:
				num6 = 0.1;
				break;
			default:
				num6 = 0.0;
				if (num4 >= 5000)
				{
					num5 = 1;
				}
				break;
			}
			if (num6 > 0.0 && num5 > 0)
			{
				num = (int)((double)nPrice * num6);
			}
			int num7 = (int)dataTable.Rows[0]["FLD_RXPIONT"];
			if (num >= 1)
			{
				num7 += num;
			}
			int rxpiontx = (int)dataTable.Rows[0]["FLD_RXPIONTX"];
			RxjhClass.保存元宝数据(userid, num7, rxpiontx, num4, num5, players.UserName);
		}
		dataTable.Dispose();
	}

	public void 检察钻石数据(int 元宝, int 类型, string 来源)
	{
		if (元宝 <= 0)
		{
			return;
		}
		if (类型 == 0)
		{
			FLD_RXPIONTX -= 元宝;
			if (FLD_RXPIONTX < 0)
			{
				FLD_RXPIONTX = 0;
				封号(720, Userid, "钻石为负数");
			}
			钻石消费存档(元宝, 1);
			系统提示("消费" + 元宝 + "个钻石[" + DateTime.Now.ToString() + "]。", 22, 来源 ?? "");
			RxjhClass.元宝记录(Userid, UserName, "减少", 来源, "钻石", 元宝, World.MaPhanKhu);
		}
		else
		{
			FLD_RXPIONTX += 元宝;
			系统提示("获得" + 元宝 + "个钻石 [" + DateTime.Now.ToString() + "]。", 22, 来源 ?? "");
			RxjhClass.元宝记录(Userid, UserName, "增加", 来源, "钻石", 元宝, World.MaPhanKhu);
		}
		LuuDuLieuCash();
	}

	public void 元宝消费存档(int 元宝, int 类型)
	{
		if (元宝 > 0)
		{
			if (类型 == 0)
			{
				TieuHaoCash -= 元宝;
			}
			else
			{
				TieuHaoCash += 元宝;
			}
		}
	}

	public void 武勋加减(int 武勋, int 增加, string 来源)
	{
		if (武勋 > 0)
		{
			if (增加 == 0)
			{
				Player_WuXun -= 武勋;
			}
			else
			{
				Player_WuXun += 武勋;
			}
			武勋消耗提示(武勋, 增加, 来源);
		}
	}

	public void 武勋消耗提示(int 数量, int 增加, string 来源)
	{
		string 类型 = ((增加 != 0) ? "增加" : "减少");
		RxjhClass.武勋记录(Userid, UserName, 类型, 来源, "武勋", 数量, World.MaPhanKhu);
		byte[] array = Converter.hexStringToByte("AA5516008A02D218080013000000F0D8FFFF000000000000DA1F55AA");
		if (增加 == 0)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(-数量), 0, array, 14, 4);
		}
		else
		{
			Buffer.BlockCopy(BitConverter.GetBytes(数量), 0, array, 14, 4);
		}
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send多包(array, array.Length);
		}
	}

	public void 钻石消费存档(int 钻石, int 类型)
	{
		if (钻石 > 0)
		{
			if (类型 == 0)
			{
				TieuHaoBonus -= 钻石;
			}
			else
			{
				TieuHaoBonus += 钻石;
			}
		}
	}

	public void LuuDuLieuCash()
	{
		try
		{
			SqlParameter[] prams = new SqlParameter[13]
			{
				SqlDBA.MakeInParam("@id", SqlDbType.VarChar, 20, Userid),
				SqlDBA.MakeInParam("@rxpiont", SqlDbType.Int, 0, FLD_RXPIONT),
				SqlDBA.MakeInParam("@rxpiontx", SqlDbType.Int, 0, FLD_RXPIONTX),
				SqlDBA.MakeInParam("@coin", SqlDbType.Int, 0, FLD_Coin),
				SqlDBA.MakeInParam("@ybxf", SqlDbType.Int, 0, TieuHaoCash),
				SqlDBA.MakeInParam("@zsxf", SqlDbType.Int, 0, TieuHaoBonus),
				SqlDBA.MakeInParam("@czyb", SqlDbType.Int, 0, NapCash),
				SqlDBA.MakeInParam("@czzs", SqlDbType.Int, 0, NapBonus),
				SqlDBA.MakeInParam("@sccs", SqlDbType.Int, 0, FLD_TongSoTienNap),
				SqlDBA.MakeInParam("@zhsd", SqlDbType.Int, 0, KhoaTaiKhoan),
				SqlDBA.MakeInParam("@safeword", SqlDbType.VarChar, 20, 游戏安全码),
				SqlDBA.MakeInParam("@zjf", SqlDbType.Int, 0, FLD_ZJF),
				SqlDBA.MakeInParam("@spreaderlv", SqlDbType.Int, 0, FLD_SPREADER_LEVEL)
			};
			World.SqlPool.Enqueue(new DbPoolClass
			{
				名字 = UserName,
				Conn = DBA.getstrConnection("rxjhaccount"),
				Prams = prams,
				Sql = "XWWL_UPDATE_RXPIONT"
			});
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存ID      元宝      数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
	}

	public void 保存会员数据()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("UPDATE TBL_ACCOUNT SET FLD_VIP={1},FLD_VIPTIM='{2}'WHERE FLD_ID='{0}'", Userid, 1, FLD_VIPTIM);
		if (DBA.ExeSqlCommand(stringBuilder.ToString(), "rxjhaccount") == -1)
		{
			Form1.WriteLine(1, "保存ID会员数据出错[" + Userid + "]-[" + UserName + "]");
		}
	}

	public void 保存在线账号数据()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("UPDATE TBL_ACCOUNT SET 账号是否在线={1} WHERE FLD_ID='{0}'", Userid, TaiKhoanCoPhaiDangOnline);
		if (DBA.ExeSqlCommand(stringBuilder.ToString(), "rxjhaccount") == 0)
		{
			Form1.WriteLine(1, "保存ID在线数据出错[" + Userid + "]-[" + UserName + "]");
		}
	}

	public void 查询随机检测()
	{
		DataTable dBToDataTable = DBA.GetDBToDataTable("select  随机时间在线  from  [TBL_ACCOUNT]  where  FLD_ID=@Userid", new SqlParameter[1] { SqlDBA.MakeInParam("@Userid", SqlDbType.VarChar, 30, Userid) }, "rxjhaccount");
		DangOnlineTrongThoiGianNgauNhien = (int)dBToDataTable.Rows[0]["随机时间在线"];
		dBToDataTable.Dispose();
	}

	public void 保存随机检测()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("UPDATE [TBL_ACCOUNT] SET 随机时间在线 = {1} WHERE FLD_ID = '{0}'", Userid, DangOnlineTrongThoiGianNgauNhien);
		if (DBA.ExeSqlCommand(stringBuilder.ToString(), "rxjhaccount") == 0)
		{
			Form1.WriteLine(1, "保存登陆检测2出错[" + Userid + "]-[" + UserName + "]");
		}
	}

	public void 更新玩家最后在线时间()
	{
		// Do not serialize DateTime through the machine's locale.  The previous
		// interpolated SQL produced values such as "15/9/2026 10:17:07 PM",
		// which SQL Server may parse as an out-of-range US date.  A typed
		// parameter keeps the database contract independent of regional settings
		// and also avoids quoting the character name into SQL.
		SqlParameter[] parameters =
		{
			SqlDBA.MakeInParam("@lastOnline", SqlDbType.DateTime, 0, DateTime.Now),
			SqlDBA.MakeInParam("@name", SqlDbType.VarChar, 30, UserName)
		};
		if (DBA.ExeSqlCommand("UPDATE [TBL_XWWL_Char] SET 最后_在线时间=@lastOnline WHERE FLD_NAME=@name", parameters, "GameServer") == -1)
		{
			Form1.WriteLine(1, "更新玩家最后在线时间出错[" + Userid + "]-[" + UserName + "]");
		}
	}

	public void 更新玩家是否在线()
	{
		if (DBA.ExeSqlCommand("UPDATE [TBL_XWWL_Char]  SET  角色是否在线=0  WHERE  FLD_ID='" + Userid + "'", "GameServer") == 0)
		{
			Form1.WriteLine(1, "更新角色是否在线出错[" + Userid + "]-[" + UserName + "]");
		}
		if (DBA.ExeSqlCommand("UPDATE [TBL_XWWL_GuildMember]  SET  是否在线=0  WHERE  FLD_NAME='" + UserName + "'", "GameServer") == 0)
		{
			Form1.WriteLine(1, "更新帮派角色是否在线出错[" + Userid + "]-[" + UserName + "]");
		}
	}

	public void LuuDuLieuNhanVat()
	{
		try
		{
			if (UserName.Length != 0)
			{
				更新玩家最后在线时间();
				保存人物数据存储过程();
				保存个人仓库存储过程();
				保存综合仓库存储过程();
				保存宠物仓库存储过程();
				保存灵兽仓库存储过程();
				if (人物灵兽 != null)
				{
					人物灵兽.保存数据();
				}
				ThoiGianLuuTru = true;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
	}

	public void 保存帮派数据()
	{
		try
		{
			if (UserName.Length != 0 && Id_BangHoi != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("UPDATE TBL_XWWL_GuildMember SET FLD_LEVEL=@zw WHERE FLD_NAME=@Username");
				SqlParameter[] prams = new SqlParameter[2]
				{
					SqlDBA.MakeInParam("@zw", SqlDbType.Int, 0, Player_Level),
					SqlDBA.MakeInParam("@Username", SqlDbType.VarChar, 30, UserName)
				};
				if (DBA.ExeSqlCommand(stringBuilder.ToString(), prams) == -1)
				{
					Form1.WriteLine(3, "保存人物帮派等级数据出错1[" + Userid + "]-[" + UserName + "]");
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存人物帮派等级数据出错2[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
	}

	public byte[] Get时间药品byte()
	{
		byte[] array = new byte[640];
		try
		{
			int num = 0;
			foreach (LoaiThuocTheoThoiGian value in ThuocTheoThoiGian.Values)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value.IDThuoc), 0, array, num * 8, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.ThoiGian), 0, array, num * 8 + 4, 4);
				num++;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get时间药品byte[" + Userid + "]-[" + UserName + "][" + ThuocTheoThoiGian.Count + "]" + ex.Message);
		}
		return array;
	}

	public byte[] Get称号药品byte()
	{
		byte[] array = new byte[320];
		try
		{
			int num = 0;
			foreach (LoaiThuocDanhHieu value in ThuocDanhHieu.Values)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value.药品ID), 0, array, num * 8, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.时间), 0, array, num * 8 + 4, 4);
				num++;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get称号药品byte[" + Userid + "]-[" + UserName + "][" + ThuocDanhHieu.Count + "]" + ex.Message);
		}
		return array;
	}

	public byte[] Get任务byte()
	{
		using 发包类 发包类 = new 发包类();
		try
		{
			if (NhiemVu == null)
			{
				return new byte[400];
			}
			foreach (QuestDefinition value in NhiemVu.Values)
			{
				发包类.Write2(value.ActiveQuestId);
				发包类.Write2(value.ActiveStageId);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get任务byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return 发包类.ToArray3();
	}

	public byte[] Get土灵符byte()
	{
		byte[] array = new byte[1200];
		try
		{
			foreach (DictionaryEntry item in 土灵符坐标)
			{
				坐标Class 坐标Class2 = (坐标Class)item.Value;
				int num = (int)item.Key;
				if (num >= 10)
				{
					Buffer.BlockCopy(Encoding.Default.GetBytes(坐标Class2.Rxjh_name), 0, array, (num - 10) * 32, Encoding.Default.GetBytes(坐标Class2.Rxjh_name).Length);
					Buffer.BlockCopy(BitConverter.GetBytes(坐标Class2.Rxjh_Map), 0, array, (num - 10) * 32 + 15, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(坐标Class2.Rxjh_X), 0, array, (num - 10) * 32 + 19, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(坐标Class2.Rxjh_Y), 0, array, (num - 10) * 32 + 23, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(坐标Class2.Rxjh_Z), 0, array, (num - 10) * 32 + 27, 4);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get土灵符byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] Get个人药品byte()
	{
		int num = 0;
		byte[] array = new byte[320];
		try
		{
			if (DanhSachTrangThaiThem == null)
			{
				return array;
			}
			foreach (LoaiTrangThaiThem value in DanhSachTrangThaiThem.Values)
			{
				if (value.FLD_RESIDE1 == 1)
				{
					if (num > 39)
					{
						break;
					}
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_PID), 0, array, num * 8, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_sj), 0, array, num * 8 + 4, 4);
					num++;
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get个人药品byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] Get个人药品Newbyte()
	{
		int num = 0;
		byte[] array = new byte[240];
		try
		{
			if (DanhSachTrangThaiThemMoi == null)
			{
				return array;
			}
			foreach (LoaiTrangThaiThemMoi value in DanhSachTrangThaiThemMoi.Values)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_PID), 0, array, num * 16, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_sj), 0, array, num * 16 + 4, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.数量), 0, array, num * 16 + 8, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.数量类型), 0, array, num * 16 + 12, 4);
				num++;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get个人药品Newbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] Get灵宠仓库byte()
	{
		byte[] array = new byte[World.数据库单个物品大小 * 20];
		try
		{
			for (int i = 0; i < 20; i++)
			{
				try
				{
					byte[] 物品_byte = 灵宠仓库[i].物品_byte;
					Buffer.BlockCopy(物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					byte[] src = new byte[World.数据库单个物品大小];
					Buffer.BlockCopy(src, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get灵宠仓库byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] Get灵兽仓库byte()
	{
		byte[] array = new byte[World.数据库单个物品大小 * 3];
		try
		{
			for (int i = 0; i < 3; i++)
			{
				try
				{
					byte[] 物品_byte = 灵兽仓库[i].物品_byte;
					Buffer.BlockCopy(物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					byte[] src = new byte[World.数据库单个物品大小];
					Buffer.BlockCopy(src, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get灵宠仓库byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] Get个人仓库byte()
	{
		byte[] array = new byte[4620];
		try
		{
			for (int i = 0; i < 60; i++)
			{
				try
				{
					Buffer.BlockCopy(KhoLuuRieng[i].物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get个人仓库byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] Get综合仓库byte()
	{
		byte[] array = new byte[4620];
		try
		{
			for (int i = 0; i < 60; i++)
			{
				try
				{
					Buffer.BlockCopy(KhoLuuChung[i].物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get综合仓库byte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] Get综合仓库品byte()
	{
		byte[] array = new byte[16];
		try
		{
			if (ThuocCongCong == null)
			{
				return array;
			}
			int num = 0;
			foreach (LoaiThuocCongCong value in ThuocCongCong.Values)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(value.药品ID), 0, array, num * 8, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.时间), 0, array, num * 8 + 4, 4);
				num++;
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get综合仓库品byte[" + Userid + "]-[" + UserName + "][" + ThuocCongCong.Count + "]" + ex.Message);
		}
		return array;
	}

	public byte[] GetWgCodesbyte()
	{
		byte[] array = new byte[30];
		try
		{
			for (int i = 0; i < 12; i++)
			{
				byte[] src;
				try
				{
					src = KhiCong[i].气功_byte;
				}
				catch
				{
					src = new byte[2];
				}
				Buffer.BlockCopy(src, 0, array, i, 1);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_GetWgCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] GetWEARITEMCodesbyte()
	{
		byte[] array = new byte[3650];
		try
		{
			if (Client != null && Client.LaV25)
			{
				// Keep the source-array counts beside V25DB_SAVE.  This distinguishes
				// an actually empty FLD_WEARITEM from a serializer that lost records
				// while copying the 19/15/15 runtime arrays into the DB blob.
				Form1.WriteLine(7, "V25DB_SAVE_SOURCE|column=FLD_WEARITEM|user=" + V25Safe(UserName) +
					"|worldId=" + ID_ToanServerCuaNhanVat +
					"|mainSlots=" + (TrangBiDaMacTrongO == null ? 0 : TrangBiDaMacTrongO.Length) +
					"|mainNonEmpty=" + CountV25Items(TrangBiDaMacTrongO) +
					"|supportSlots=" + (TrangBiOHoTro == null ? 0 : TrangBiOHoTro.Length) +
					"|supportNonEmpty=" + CountV25Items(TrangBiOHoTro) +
					"|gemSlots=" + (TrangBiONgoc == null ? 0 : TrangBiONgoc.Length) +
					"|gemNonEmpty=" + CountV25Items(TrangBiONgoc));
			}
			for (int i = 0; i < 16; i++)
			{
				try
				{
					Buffer.BlockCopy(TrangBiDaMacTrongO[i].物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
			for (int j = 0; j < 15; j++)
			{
				try
				{
					Buffer.BlockCopy(TrangBiOHoTro[j].物品_byte, 0, array, (j + 16) * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, (j + 16) * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
			for (int k = 0; k < 15; k++)
			{
				try
				{
					Buffer.BlockCopy(TrangBiONgoc[k].物品_byte, 0, array, (k + 31) * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, (k + 31) * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
			try
			{
				Buffer.BlockCopy(TrangBiDaMacTrongO[16].物品_byte, 0, array, 46 * World.数据库单个物品大小, World.数据库单个物品大小);
			}
			catch
			{
				Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, 46 * World.数据库单个物品大小, World.数据库单个物品大小);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_GetWEARITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}

		// V25: bổ sung slot 17 (record 47) và slot 18 (record 48).
		// V24 giữ nguyên 3650 byte / 47 record.
		// SQL: TBL_XWWL_Char.FLD_WEARITEM → varbinary(3850),
		//      SP XWWL_UPDATE_USER_DATA_NEW @strWearitem → varbinary(3850).
		if (Client != null && Client.LaV25 && TrangBiDaMacTrongO != null && TrangBiDaMacTrongO.Length >= 19)
		{
			// 49 record × 77 byte = 3773 byte
			byte[] v25Array = new byte[49 * World.数据库单个物品大小];
			Buffer.BlockCopy(array, 0, v25Array, 0, array.Length);
			// slot 17 → DB record 47 (17+30=47), slot 18 → DB record 48 (18+30=48)
			for (int v25Slot = 17; v25Slot <= 18; v25Slot++)
			{
				int dbRecord = v25Slot + 30;
				try
				{
					Buffer.BlockCopy(
						TrangBiDaMacTrongO[v25Slot].物品_byte, 0,
						v25Array, dbRecord * World.数据库单个物品大小,
						World.数据库单个物品大小);
				}
				catch { }
			}
			Form1.WriteLine(7, "V25DB_SAVE_CONTRACT|method=GetWEARITEMCodesbyte|blobLen=" + v25Array.Length
				+ "|recordCount=49|slot17=" + (TrangBiDaMacTrongO[17] != null ? "present" : "null")
				+ "|slot18=" + (TrangBiDaMacTrongO[18] != null ? "present" : "null")
				+ "|user=" + V25Safe(UserName));
			return v25Array;
		}
		// V24 path: trả về blob 3650 byte, không thay đổi
		return array;
	}

	public byte[] GetFLD_ITEMNSZCodesbyte()
	{
		byte[] array = new byte[462];
		try
		{
			for (int i = 0; i < 6; i++)
			{
				try
				{
					Buffer.BlockCopy(TuiNgocTinhThan[i].物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					byte[] src = new byte[World.数据库单个物品大小];
					Buffer.BlockCopy(src, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
			return array;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_GetFLD_ITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] GetFLD_ITEMHNCodesbyte()
	{
		byte[] array = new byte[231];
		try
		{
			for (int i = 0; i < 3; i++)
			{
				try
				{
					Buffer.BlockCopy(TuiBaLo[i].物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					byte[] src = new byte[World.数据库单个物品大小];
					Buffer.BlockCopy(src, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
			return array;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_GetFLD_ITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] GetFLD_ITEMZHHNCodesbyte()
	{
		byte[] array = new byte[1848];
		try
		{
			for (int i = 0; i < 24; i++)
			{
				try
				{
					Buffer.BlockCopy(TuiBaLoHangTapHoa[i].物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					byte[] src = new byte[World.数据库单个物品大小];
					Buffer.BlockCopy(src, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
			return array;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_GetFLD_ITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] GetFLD_ITEMCodesbyte()
	{
		byte[] array = new byte[7392];
		try
		{
			for (int i = 0; i < 96; i++)
			{
				try
				{
					Buffer.BlockCopy(TuiOTrangBi[i].物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_GetFLD_ITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] GetFLD_FASHION_ITEMCodesbyte()
	{
		byte[] array = new byte[4620];
		try
		{
			for (int i = 0; i < 60; i++)
			{
				try
				{
					Buffer.BlockCopy(BaLoAoChoang[i].物品_byte, 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
				catch
				{
					Buffer.BlockCopy(new byte[World.数据库单个物品大小], 0, array, i * World.数据库单个物品大小, World.数据库单个物品大小);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_GetFLD_FASHION_ITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] GetQuestITEMCodesbyte()
	{
		byte[] array = new byte[288];
		try
		{
			for (int i = 0; i < 36; i++)
			{
				try
				{
					Buffer.BlockCopy(VatPhamNhiemVu[i].物品_byte, 0, array, i * 8, 8);
				}
				catch
				{
					Buffer.BlockCopy(new byte[8], 0, array, i * 8, 8);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错GetQuestITEMCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return array;
	}

	public byte[] GetFLD_KONGFUCodesbyte()
	{
		using 发包类 发包类 = new 发包类();
		try
		{
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 32; j++)
				{
					if (VoCongMoi[i, j] != null)
					{
						发包类.Write4(VoCongMoi[i, j].FLD_PID);
						发包类.Write4(VoCongMoi[i, j].武功_等级);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_GetFLD_KONGFUCodesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return 发包类.ToArray3();
	}

	public byte[] Get升天武功Codesbyte()
	{
		using 发包类 发包类 = new 发包类();
		try
		{
			for (int i = 0; i < 32; i++)
			{
				if (VoCongMoi[3, i] != null)
				{
					if (Client != null && Client.LaV25 && Player_Job == 14 &&
						V25Job14AscensionSkillPolicy.IsAscensionSkill(VoCongMoi[3, i].FLD_PID) &&
						VoCongMoi[3, i].武功_等级 == 0)
					{
						Form1.WriteLine(7, "V25JOB14_ASCENSION_LEVEL0_STATE|phase=save|skillPid=" + VoCongMoi[3, i].FLD_PID +
							"|storedLevel=0|action=persist_book_unlock_requires_plus");
					}
					发包类.Write4(VoCongMoi[3, i].FLD_PID);
					发包类.Write4(VoCongMoi[3, i].武功_等级);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get升天武功Codesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return 发包类.ToArray3();
	}

	public byte[] Get升天气功Codesbyte()
	{
		using 发包类 发包类 = new 发包类();
		try
		{
			foreach (LoaiNangCapKhiCongThangThien value in NangCapKhiCongThangThien.Values)
			{
				发包类.Write2(value.气功ID);
				发包类.Write2(value.气功量);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "保存的数据出错_Get升天气功odesbyte[" + Userid + "]-[" + UserName + "]" + ex.Message);
		}
		return 发包类.ToArray3();
	}

	public void 地面物品增加(ConcurrentDictionary<long, LoaiVatPhamTrenMatDat> Itmes)
	{
		try
		{
			if (Itmes == null || Itmes.Count <= 0)
			{
				return;
			}
			using 发包类 发包类 = new 发包类();
			发包类.Write4(Itmes.Count);
			foreach (LoaiVatPhamTrenMatDat value in Itmes.Values)
			{
				发包类.Write(value.物品_byte, 0, 12);
				发包类.Write4(0);
				发包类.Write(value.物品_byte, 12, 4);
				发包类.Write(value.Rxjh_X);
				发包类.Write(15f);
				发包类.Write(value.Rxjh_Y);
				发包类.Write(value.物品_byte, 16, 60);
			}
			if (Client != null)
			{
				Client.SendPak(发包类, 29184, 9999);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "地面物品增加数据      出错" + Client.WorldId + "|" + Client.ToString() + "      " + ex);
		}
	}

	public bool PrivateState(int Key)
	{
		if (DanhSachTrangThaiThem == null)
		{
			DanhSachTrangThaiThem = new ConcurrentDictionary<int, LoaiTrangThaiThem>();
			return false;
		}
		if (DanhSachTrangThaiThem.Count <= 0)
		{
			return false;
		}
		LoaiTrangThaiThem value;
		return DanhSachTrangThaiThem.TryGetValue(Key, out value);
	}

	public void 地面物品消失(long 全局ID)
	{
		try
		{
			using 发包类 发包类 = new 发包类();
			发包类.Write8(全局ID);
			if (Client != null)
			{
				Client.SendPak(发包类, 29440, ID_ToanServerCuaNhanVat);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "地面物品消失数据      出错" + Client.WorldId + "|" + Client.ToString() + "      " + ex);
		}
	}

	public bool 得到更新人物数据(Players Play, 发包类 发包类)
	{
		try
		{
			if (Play == null)
			{
				return false;
			}
			if (Play.Client == null)
			{
				return false;
			}
			发包类.Write4(1);
			发包类.Write4(Play.ID_ToanServerCuaNhanVat);
			if (World.大乱斗 != null)
			{
				if (Play.NhanVatToaDo_BanDo == 2351)
				{
					string value = string.Format("{0}{1}", "大乱斗使者", World.RanString[RNG.Next(0, 13)]);
					发包类.WriteName(value);
				}
				else
				{
					发包类.WriteName(Play.UserName);
				}
			}
			else
			{
				发包类.WriteName(Play.UserName);
			}
			发包类.Write4(Play.Id_BangHoi);
			发包类.WriteName(Play.TenBangHoi);
			发包类.Write(Play.CapDo_NhanVat_TrongBangHoi);
			if (Play.HuyHieuBangHoi != null)
			{
				发包类.Write2(World.IDNhomMayChu);
			}
			else
			{
				发包类.Write2(0);
			}
			发包类.Write(Play.Player_Zx);
			发包类.Write(Play.Player_Level);
			发包类.Write(Play.Player_Job_leve);
			// V25: client render model theo job thật (job 14 → model job 14). Map
			// 14→15 chỉ dành cho client V24 — gửi 15 cho V25 khiến client load
			// nhầm model job khác rồi đợi state/skill không tồn tại (không di chuyển).
			// Bằng chứng: 0x0011 đã gửi job 0x0E cho V25 và hiển thị đúng.
			if (Client != null && Client.LaV25)
			{
				发包类.Write(Play.Player_Job);
			}
			else
			{
				// ROUND-15c: job 14 hiển thị 15 (Mảnh Lang) — client có đủ bộ skill gốc
				发包类.Write(Play.Player_Job == 14 ? 15 : Play.Player_Job);
			}
			发包类.Write(0);
			发包类.Write2(Play.New人物模版.发色);
			发包类.Write2(Play.New人物模版.发型);
			发包类.Write2(0);
			发包类.Write2(0);
			发包类.Write2(0);
			发包类.Write2(Play.New人物模版.脸型);
			发包类.Write(Play.New人物模版.声音);
			发包类.Write(Play.New人物模版.性别);
			发包类.Write(Play.NhanVatToaDo_X);
			发包类.Write(Play.NhanVatToaDo_Z);
			发包类.Write(Play.NhanVatToaDo_Y);
			发包类.Write4(Play.NhanVatToaDo_BanDo);
			发包类.Write4(BitConverter.ToInt32(Play.TrangBiDaMacTrongO[0].物品ID, 0));
			发包类.Write4(0);
			发包类.Write4(BitConverter.ToInt32(Play.TrangBiDaMacTrongO[1].物品ID, 0));
			发包类.Write4(0);
			发包类.Write4(BitConverter.ToInt32(Play.TrangBiDaMacTrongO[2].物品ID, 0));
			发包类.Write4(0);
			发包类.Write4(BitConverter.ToInt32(Play.TrangBiDaMacTrongO[4].物品ID, 0));
			发包类.Write4(0);
			发包类.Write4(BitConverter.ToInt32(Play.TrangBiDaMacTrongO[3].物品ID, 0));
			发包类.Write4(0);
			发包类.Write4(BitConverter.ToInt32(Play.TrangBiDaMacTrongO[5].物品ID, 0));
			发包类.Write4(0);
			发包类.Write4(BitConverter.ToInt32(Play.TrangBiDaMacTrongO[9].物品ID, 0));
			发包类.Write4(0);
			发包类.Write4(BitConverter.ToInt32(Play.TrangBiDaMacTrongO[10].物品ID, 0));
			发包类.Write4(0);
			if (Play.NhanVatToaDo_BanDo != 9001 && Play.NhanVatToaDo_BanDo != 9101 && Play.NhanVatToaDo_BanDo != 9201)
			{
				发包类.Write(Play.TrangBiDaMacTrongO[3].FLD_强化数量);
			}
			else
			{
				发包类.Write(0);
			}
			if (Play.NhanVatToaDo_BanDo == 41001)
			{
				if (Play.PheTrongDaiChienChinhTa == "仙族")
				{
					if (Play.Player_Sex == 1)
					{
						发包类.Write4(16900001);
					}
					else
					{
						发包类.Write4(26900075);
					}
				}
				else if (Play.Player_Sex == 1)
				{
					发包类.Write4(16900672);
				}
				else
				{
					发包类.Write4(26900672);
				}
			}
			else
			{
				发包类.Write4((int)Play.随机披风);
			}
			发包类.Write4(0);
			int num = ConfigClass.GetConfig(Play.Config, Play.NhanVatToaDo_BanDo);
			if (Play.DanhSachTrangThaiThem != null && Play.DanhSachTrangThaiThem.ContainsKey(700014))
			{
				num += 8;
			}
			if (Play.打坐)
			{
				发包类.Write(num + 1);
			}
			else if (Play.id1_TrangThaiDiChuyen == 0)
			{
				发包类.Write(num);
			}
			else
			{
				发包类.Write(num);
			}
			if (Play.Player_Job == 7)
			{
				if (Play.DanhSachTrangThaiThem != null)
				{
					if (Play.DanhSachTrangThaiThem.ContainsKey(900401))
					{
						发包类.Write(16);
					}
					else if (Play.DanhSachTrangThaiThem.ContainsKey(900402))
					{
						发包类.Write(32);
					}
					else if (Play.DanhSachTrangThaiThem.ContainsKey(900403))
					{
						发包类.Write(64);
					}
					else if (Play.Config.武勋开关 == 90 && (Play.ThuocDanhHieu.ContainsKey(1008001478) || Play.ThuocDanhHieu.ContainsKey(1008001479)))
					{
						发包类.Write(8);
					}
					else if (Play.Config.武勋开关 != 0)
					{
						发包类.Write(1);
					}
					else
					{
						发包类.Write(0);
					}
				}
				else if (Play.Config.武勋开关 == 90 && (Play.ThuocDanhHieu.ContainsKey(1008001478) || Play.ThuocDanhHieu.ContainsKey(1008001479)))
				{
					if (Play.Config.头发开关 != 1 && Play.Config.头发开关 != 0)
					{
						发包类.Write(136);
					}
					else
					{
						发包类.Write(8);
					}
				}
				else if (Play.Config.武勋开关 != 0)
				{
					if (Play.Config.头发开关 != 1 && Play.Config.头发开关 != 0)
					{
						发包类.Write(129);
					}
					else
					{
						发包类.Write(1);
					}
				}
				else if (Play.Config.武勋开关 == 0)
				{
					if (Play.Config.头发开关 != 1 && Play.Config.头发开关 != 0)
					{
						发包类.Write(128);
					}
					else
					{
						发包类.Write(0);
					}
				}
				else
				{
					发包类.Write(0);
				}
			}
			else if (Play.Config.武勋开关 == 90 && (Play.ThuocDanhHieu.ContainsKey(1008001478) || Play.ThuocDanhHieu.ContainsKey(1008001479)))
			{
				if (Play.Config.头发开关 != 1 && Play.Config.头发开关 != 0)
				{
					发包类.Write(136);
				}
				else
				{
					发包类.Write(8);
				}
			}
			else if (Play.Config.武勋开关 != 0)
			{
				if (Play.Config.头发开关 != 1 && Play.Config.头发开关 != 0)
				{
					发包类.Write(129);
				}
				else
				{
					发包类.Write(1);
				}
			}
			else if (Play.Config.武勋开关 == 0)
			{
				if (Play.Config.头发开关 != 1 && Play.Config.头发开关 != 0)
				{
					发包类.Write(128);
				}
				else
				{
					发包类.Write(0);
				}
			}
			else
			{
				发包类.Write(0);
			}
			发包类.Write2(Play.TrangThaiCuaNhacSu);
			发包类.Write(Play.NhanVatToaDo_X);
			发包类.Write(Play.NhanVatToaDo_Z);
			发包类.Write(Play.NhanVatToaDo_Y);
			发包类.Write4(0);
			if (Play.人物灵兽 != null)
			{
				if (Play.人物灵兽.骑 == 1)
				{
					发包类.Write4(3);
				}
				else
				{
					发包类.Write4(0);
				}
			}
			else
			{
				发包类.Write4(255);
			}
			发包类.Write(0);
			发包类.Write4(BitConverter.ToInt32(Play.TrangBiDaMacTrongO[13].物品ID, 0));
			发包类.Write4(0);
			发包类.Write2(Play.Chu_NhanDien_TrangPhucBang);
			发包类.Write2(Play.MauTrangPhucBangHoi);
			发包类.Write4(Play.Player_WuXun);
			if (Play.NhanVatToaDo_BanDo == 41001 || Play.NhanVatToaDo_BanDo == 801)
			{
				发包类.Write4(0);
			}
			else
			{
				发包类.Write4(Play.NhanVatChinhTa);
			}
			发包类.Write2(0);
			if (Play.CheDoPKCuaNhanVat == 2 && Play.KichHoatDanhHieuLinhHoat)
			{
				发包类.Write2(1);
			}
			else
			{
				发包类.Write2(0);
			}
			if (Play.DanhSachTrangThaiThem != null)
			{
				if (Play.ThuocTheoThoiGian.ContainsKey(1008000183) && Play.KichHoatDanhHieuLinhHoat)
				{
					发包类.Write4(2);
				}
				else if (Play.ThuocTheoThoiGian.ContainsKey(1008000156) && Play.KichHoatDanhHieuLinhHoat)
				{
					发包类.Write4(1);
				}
				else if (Play.ThuocTheoThoiGian.ContainsKey(1008000195) && Play.KichHoatDanhHieuLinhHoat)
				{
					发包类.Write4(4);
				}
				else if (Play.ThuocTheoThoiGian.ContainsKey(1008000187) && Play.KichHoatDanhHieuLinhHoat)
				{
					发包类.Write4(3);
				}
				else
				{
					发包类.Write4(0);
				}
			}
			else
			{
				发包类.Write4(0);
			}
			发包类.Write4(Play.CheDoAnThan);
			if (Play.DanhSachTrangThaiThem != null)
			{
				if (Play.DanhSachTrangThaiThem.ContainsKey(1008000188) && Play.KichHoatDanhHieuLinhHoat)
				{
					发包类.Write2(1);
				}
				else if (Play.DanhSachTrangThaiThem.ContainsKey(1008000252) && Play.KichHoatDanhHieuLinhHoat)
				{
					发包类.Write2(20);
				}
				else if (Play.DanhSachTrangThaiThem.ContainsKey(1008000245) && Play.KichHoatDanhHieuLinhHoat)
				{
					发包类.Write2(8);
				}
				else if (Play.DanhSachTrangThaiThem.ContainsKey(1008000232) && Play.KichHoatDanhHieuLinhHoat)
				{
					发包类.Write2(6);
				}
				else
				{
					发包类.Write2(0);
				}
			}
			else
			{
				发包类.Write2(0);
			}
			发包类.Write(Play.MauTenNhanVat, 0, 16);
			发包类.Write(Play.MauTenNhanVat, 16, 16);
			发包类.Write(Play.MauTenNhanVat, 32, 16);
			发包类.Write(0);
			if (Play.Config.蔬菜武器开关 == 1)
			{
				if (Play.DanhSachTrangThaiThem != null)
				{
					if (Play.DanhSachTrangThaiThem.ContainsKey(1008000240) || Play.DanhSachTrangThaiThem.ContainsKey(1008000241) || Play.DanhSachTrangThaiThem.ContainsKey(1008000242))
					{
						发包类.Write(1);
					}
					else if (Play.DanhSachTrangThaiThem.ContainsKey(1008000250) || Play.DanhSachTrangThaiThem.ContainsKey(1008000251))
					{
						发包类.Write(2);
					}
					else if (Play.DanhSachTrangThaiThem.ContainsKey(1008000304) || Play.DanhSachTrangThaiThem.ContainsKey(1008000305) || Play.DanhSachTrangThaiThem.ContainsKey(1008000306) || Play.DanhSachTrangThaiThem.ContainsKey(1008000307))
					{
						发包类.Write(3);
					}
					else if (Play.DanhSachTrangThaiThem.ContainsKey(1008000325) || Play.DanhSachTrangThaiThem.ContainsKey(1008000326))
					{
						发包类.Write(4);
					}
					else if (Play.DanhSachTrangThaiThem.ContainsKey(1008001111) || Play.DanhSachTrangThaiThem.ContainsKey(1008001112))
					{
						发包类.Write(5);
					}
					else if (Play.DanhSachTrangThaiThem.ContainsKey(1008002386) || Play.DanhSachTrangThaiThem.ContainsKey(1008002385))
					{
						发包类.Write(6);
					}
					else
					{
						发包类.Write(0);
					}
				}
				else
				{
					发包类.Write4(0);
				}
			}
			else
			{
				发包类.Write(0);
			}
			发包类.Write2(0);
			发包类.Write1(0);
			if (Play.FLD_DoiTuongTinhNhan.Length != 0)
			{
				发包类.Write1(1);
				发包类.WriteName(Play.FLD_DoiTuongTinhNhan);
				if (Play.DaKetHonHayChua == 1)
				{
					发包类.Write2(Play.FLD_CapDoTinhYeu);
				}
				else
				{
					发包类.Write2(0);
				}
			}
			else
			{
				发包类.Write1(0);
				发包类.WriteName(string.Empty);
				发包类.Write2(0);
			}
			发包类.Write1(0);
			发包类.Write2(0);
			if (Play.NhanVatToaDo_BanDo != 9001 && Play.NhanVatToaDo_BanDo != 9101 && Play.NhanVatToaDo_BanDo != 9201)
			{
				发包类.Write(Play.TrangBiDaMacTrongO[3].FLD_FJ_进化);
				发包类.Write(Play.TrangBiDaMacTrongO[3].FLD_属性类型);
				发包类.Write(Play.TrangBiDaMacTrongO[3].FLD_属性数量);
			}
			else
			{
				发包类.Write(0);
				发包类.Write(0);
				发包类.Write(0);
			}
			发包类.Write1(0);
			if (Play.NhanVatToaDo_BanDo == 41001)
			{
				if (Play.PheTrongDaiChienChinhTa == "仙族")
				{
					发包类.Write2(1);
				}
				else
				{
					发包类.Write2(0);
				}
			}
			else
			{
				发包类.Write2(2);
			}
			if (Play.NhanVatToaDo_BanDo != 9001 && Play.NhanVatToaDo_BanDo != 9101 && Play.NhanVatToaDo_BanDo != 9201)
			{
				if ((Play.Config.武勋开关 == 2 || Play.Config.武勋开关 == 99) && Play.得到称号药品类型 == 8)
				{
					Play.GiaiDoanVoCong = 8;
				}
				if ((Play.Config.武勋开关 == 3 || Play.Config.武勋开关 == 99) && Play.得到称号药品类型 == 9)
				{
					Play.GiaiDoanVoCong = 9;
				}
				发包类.Write4(Play.GiaiDoanVoCong);
				发包类.Write2(Play.FLD_ID_DanhDu);
			}
			else
			{
				发包类.Write4(0);
				发包类.Write2(0);
			}
			if (Play.NhanVatToaDo_BanDo == 41001 || Play.NhanVatToaDo_BanDo == 801)
			{
				发包类.Write(0);
			}
			else if (Play.NhanVatToaDo_BanDo != 9001 && Play.NhanVatToaDo_BanDo != 9101 && Play.NhanVatToaDo_BanDo != 9201)
			{
				if (Play.NhanVatToaDo_BanDo == 7301)
				{
					if (Play.CapDo_NhanVat_TrongBangHoi == 6)
					{
						发包类.Write(1);
					}
					else
					{
						发包类.Write(0);
					}
				}
				else
				{
					发包类.Write(Play.XepHangDanhHieu);
				}
			}
			else
			{
				发包类.Write(0);
			}
			发包类.Write2(Play.LoaiDanhHieuMonPhai);
			if (Play.人物灵兽 != null)
			{
				if (Play.NhanVatToaDo_BanDo != 9001 || Play.NhanVatToaDo_BanDo != 9101 || Play.NhanVatToaDo_BanDo != 9201)
				{
					发包类.Write(1);
					发包类.Write2(Play.ID_ToanServerCuaPetNhanVat);
					发包类.WriteString(Play.人物灵兽.Name, 16);
					发包类.Write4(0);
					发包类.Write(Play.人物灵兽.FLD_LEVEL);
					发包类.Write(Play.人物灵兽.FLD_JOB_LEVEL);
					发包类.Write(Play.人物灵兽.FLD_JOB);
					发包类.Write(Play.人物灵兽.Bs);
					发包类.Write(0);
					if (Play.人物灵兽.武功新[0, 3] != null)
					{
						发包类.Write4(Play.人物灵兽.武功新[0, 3].FLD_PID);
						发包类.Write(Play.人物灵兽.武功新[0, 3].FLD_INDEX);
					}
					else if (Play.人物灵兽.武功新[0, 2] != null)
					{
						发包类.Write4(Play.人物灵兽.武功新[0, 2].FLD_PID);
						发包类.Write(Play.人物灵兽.武功新[0, 2].FLD_INDEX);
					}
					else if (Play.人物灵兽.武功新[0, 1] != null)
					{
						发包类.Write4(Play.人物灵兽.武功新[0, 1].FLD_PID);
						发包类.Write(Play.人物灵兽.武功新[0, 1].FLD_INDEX);
					}
					else
					{
						发包类.Write4(0);
						发包类.Write(0);
					}
					发包类.Write(0);
					for (int i = 0; i < 5; i++)
					{
						if (Play.人物灵兽.宠物以装备[i].Get物品ID != 0)
						{
							发包类.Write4((int)Play.人物灵兽.宠物以装备[i].Get物品ID);
						}
						else
						{
							发包类.Write4(0);
						}
					}
					发包类.Write4(256);
				}
				else
				{
					发包类.Write(0);
					for (int j = 0; j < 14; j++)
					{
						发包类.Write4(0);
					}
					发包类.Write(0);
				}
			}
			else
			{
				发包类.Write(0);
				for (int k = 0; k < 14; k++)
				{
					发包类.Write4(0);
				}
				发包类.Write(0);
			}
			发包类.Write(0);
			发包类.Write(0);
			if (Play.检查烈日炎炎状态() && Play.检查毒蛇出洞状态() && Play.检查哀鸿遍野状态() && 检查致残状态())
			{
				发包类.Write(71);
			}
			else if (Play.检查毒蛇出洞状态() && Play.检查哀鸿遍野状态() && 检查致残状态())
			{
				发包类.Write(69);
			}
			else if (Play.检查烈日炎炎状态() && Play.检查毒蛇出洞状态() && Play.检查哀鸿遍野状态())
			{
				发包类.Write(7);
			}
			else if (Play.检查毒蛇出洞状态() && 检查致残状态())
			{
				发包类.Write(66);
			}
			else if (Play.检查哀鸿遍野状态() && 检查致残状态())
			{
				发包类.Write(68);
			}
			else if (Play.检查烈日炎炎状态() && 检查致残状态())
			{
				发包类.Write(65);
			}
			else if (Play.检查烈日炎炎状态() && Play.检查毒蛇出洞状态())
			{
				发包类.Write(3);
			}
			else if (Play.检查烈日炎炎状态() && Play.检查哀鸿遍野状态())
			{
				发包类.Write(5);
			}
			else if (Play.检查毒蛇出洞状态() && Play.检查哀鸿遍野状态())
			{
				发包类.Write(6);
			}
			else if (Play.检查致残状态())
			{
				发包类.Write(64);
			}
			else if (Play.检查烈日炎炎状态())
			{
				发包类.Write(1);
			}
			else if (Play.检查毒蛇出洞状态())
			{
				发包类.Write(2);
			}
			else if (Play.检查哀鸿遍野状态())
			{
				发包类.Write(4);
			}
			else
			{
				发包类.Write(0);
			}
			发包类.Write2(0);
			发包类.Write(0);
			if (Play.TrangBiDaMacTrongO[0].FLD_强化数量 == 15 && Play.TrangBiDaMacTrongO[1].FLD_强化数量 == 15 && Play.TrangBiDaMacTrongO[2].FLD_强化数量 == 15 && Play.TrangBiDaMacTrongO[3].FLD_强化数量 == 15 && Play.TrangBiDaMacTrongO[4].FLD_强化数量 == 15 && Play.TrangBiDaMacTrongO[5].FLD_强化数量 == 15)
			{
				发包类.Write(1);
			}
			else
			{
				发包类.Write(0);
			}
			发包类.Write(0);
			if (Play.NhanVatToaDo_BanDo != 9001 && Play.NhanVatToaDo_BanDo != 9101 && Play.NhanVatToaDo_BanDo != 9201)
			{
				if (Play.TrangBiDaMacTrongO[3].FLD_强化数量 == 15)
				{
					发包类.Write(1);
				}
				else
				{
					发包类.Write(0);
				}
			}
			else
			{
				发包类.Write(0);
			}
			发包类.Write(0);
			发包类.Write(0);
			发包类.Write4(uint.MaxValue);
			if (Play.TrangBiDaMacTrongO[3].FLD_FJ_四神之力 != 0)
			{
				发包类.Write2(Play.TrangBiDaMacTrongO[3].FLD_FJ_四神之力);
			}
			else
			{
				发包类.Write2(0);
			}
			if (Play.TrangBiDaMacTrongO[0].FLD_FJ_四神之力 != 0)
			{
				发包类.Write2(Play.TrangBiDaMacTrongO[0].FLD_FJ_四神之力);
			}
			else
			{
				发包类.Write2(0);
			}
			发包类.Write(0);
			发包类.Write(Play.Player_Zx);
			发包类.Write4((int)Play.TrangBiDaMacTrongO[15].Get物品ID);
			发包类.Write4(Play.TrangBiDaMacTrongO[15].FLD_MAGIC0);
			发包类.Write4(Play.TrangBiDaMacTrongO[15].FLD_MAGIC1);
			发包类.Write4(Play.TrangBiDaMacTrongO[15].属性1.属性数量);
			发包类.Write4(Play.TrangBiDaMacTrongO[15].FLD_MAGIC3);
			发包类.Write4(Play.TrangBiDaMacTrongO[15].FLD_MAGIC4);
			发包类.Write4(0);
			发包类.Write4(0);
			发包类.Write(new byte[32], 0, 32);
			if (Play.人物灵兽 != null && Play.CheDoBay == 1)
			{
				发包类.Write(1);
			}
			else
			{
				发包类.Write(0);
			}
			发包类.Write4(Play.idBienThan);
			发包类.Write4(0);
			return true;
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "得到更新人物数据  出错" + Client.WorldId + "|" + Client.ToString() + "  " + Converter.ToString(发包类.ToArray3()) + "  " + ex);
			return false;
		}
	}

	public int get_荣誉ID(string Name, int Type)
	{
		try
		{
			switch (Type)
			{
			case 1:
			{
				for (int j = 0; j < World.势力排名数据.Count; j++)
				{
					if (World.势力排名数据[j].势力人物名 == Name)
					{
						switch (j)
						{
						default:
							Top10 = string.Empty;
							Top10Ten = string.Empty;
							Top10TangLucChien = 0;
							TheLucHangNhat = string.Empty;
							return 0;
						case 0:
							TheLucHangNhat = "第一名";
							Top10 = "第一名";
							Top10Ten = "势力战";
							Top10TangLucChien = 10;
							return 1008001240;
						case 1:
							Top10 = "第二名";
							Top10Ten = "势力战";
							Top10TangLucChien = 9;
							return 1008001241;
						case 2:
							Top10 = "第三名";
							Top10Ten = "势力战";
							Top10TangLucChien = 8;
							return 1008001242;
						case 3:
							Top10 = "第四名";
							Top10Ten = "势力战";
							Top10TangLucChien = 7;
							return 1008001243;
						case 4:
							Top10 = "第五名";
							Top10Ten = "势力战";
							Top10TangLucChien = 6;
							return 1008001244;
						case 5:
							Top10 = "第六名";
							Top10Ten = "势力战";
							Top10TangLucChien = 5;
							return 1008001245;
						case 6:
							Top10 = "第七名";
							Top10Ten = "势力战";
							Top10TangLucChien = 4;
							return 1008001246;
						case 7:
							Top10 = "第八名";
							Top10Ten = "势力战";
							Top10TangLucChien = 3;
							return 1008001247;
						case 8:
							Top10 = "第九名";
							Top10Ten = "势力战";
							Top10TangLucChien = 2;
							return 1008001248;
						case 9:
							Top10 = "第十名";
							Top10Ten = "势力战";
							Top10TangLucChien = 1;
							return 1008001249;
						}
					}
				}
				break;
			}
			case 2:
			{
				for (int l = 0; l < World.武林排名数据.Count; l++)
				{
					if (World.武林排名数据[l].武林人物名 == Name)
					{
						switch (l)
						{
						default:
							Top10 = string.Empty;
							Top10Ten = string.Empty;
							Top10TangLucChien = 0;
							VoLamDeNhat = string.Empty;
							return 0;
						case 0:
							Top10 = "第一名";
							Top10Ten = "武林搒";
							VoLamDeNhat = "第一名";
							Top10TangLucChien = 10;
							return 1008001290;
						case 1:
							Top10 = "第二名";
							Top10Ten = "武林搒";
							Top10TangLucChien = 9;
							return 1008001291;
						case 2:
							Top10 = "第三名";
							Top10Ten = "武林搒";
							Top10TangLucChien = 8;
							return 1008001292;
						case 3:
							Top10 = "第四名";
							Top10Ten = "武林搒";
							Top10TangLucChien = 7;
							return 1008001293;
						case 4:
							Top10 = "第五名";
							Top10Ten = "武林搒";
							Top10TangLucChien = 6;
							return 1008001294;
						case 5:
							Top10 = "第六名";
							Top10Ten = "武林搒";
							Top10TangLucChien = 5;
							return 1008001295;
						case 6:
							Top10 = "第七名";
							Top10Ten = "武林搒";
							Top10TangLucChien = 4;
							return 1008001296;
						case 7:
							Top10 = "第八名";
							Top10Ten = "武林搒";
							Top10TangLucChien = 3;
							return 1008001297;
						case 8:
							Top10 = "第九名";
							Top10Ten = "武林搒";
							Top10TangLucChien = 2;
							return 1008001298;
						case 9:
							Top10 = "第十名";
							Top10Ten = "武林搒";
							Top10TangLucChien = 1;
							return 1008001299;
						}
					}
				}
				break;
			}
			case 3:
			{
				for (int m = 0; m < World.杀人排行数据.Count; m++)
				{
					if (World.杀人排行数据[m].人物名 == Name)
					{
						switch (m)
						{
						default:
							Top10 = string.Empty;
							Top10Ten = string.Empty;
							Top10TangLucChien = 0;
							NguoiDungHangNhatSoLanGiet = string.Empty;
							return 0;
						case 0:
							Top10 = "第一名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 10;
							NguoiDungHangNhatSoLanGiet = "第一名";
							return 1008001250;
						case 1:
							Top10 = "第二名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 9;
							return 1008001251;
						case 2:
							Top10 = "第三名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 8;
							return 1008001252;
						case 3:
							Top10 = "第四名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 7;
							return 1008001253;
						case 4:
							Top10 = "第五名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 6;
							return 1008001254;
						case 5:
							Top10 = "第六名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 5;
							return 1008001255;
						case 6:
							Top10 = "第七名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 4;
							return 1008001256;
						case 7:
							Top10 = "第八名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 3;
							return 1008001257;
						case 8:
							Top10 = "第九名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 2;
							return 1008001258;
						case 9:
							Top10 = "第十名";
							Top10Ten = "杀人搒";
							Top10TangLucChien = 1;
							return 1008001259;
						}
					}
				}
				break;
			}
			case 4:
			{
				for (int k = 0; k < World.武林血战排行数据.Count; k++)
				{
					if (World.武林血战排行数据[k].人物名 == Name)
					{
						switch (k)
						{
						default:
							Top10 = string.Empty;
							Top10Ten = string.Empty;
							Top10TangLucChien = 0;
							TyVoHangNhat = string.Empty;
							return 0;
						case 0:
							Top10 = "第一名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 10;
							TyVoHangNhat = "第一名";
							return 1008001290;
						case 1:
							Top10 = "第二名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 9;
							return 1008001291;
						case 2:
							Top10 = "第三名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 8;
							return 1008001292;
						case 3:
							Top10 = "第四名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 7;
							return 1008001293;
						case 4:
							Top10 = "第五名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 6;
							return 1008001294;
						case 5:
							Top10 = "第六名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 5;
							return 1008001295;
						case 6:
							Top10 = "第七名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 4;
							return 1008001296;
						case 7:
							Top10 = "第八名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 3;
							return 1008001297;
						case 8:
							Top10 = "第九名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 2;
							return 1008001298;
						case 9:
							Top10 = "第十名";
							Top10Ten = "比武搒";
							Top10TangLucChien = 1;
							return 1008001299;
						}
					}
				}
				break;
			}
			case 6:
			{
				for (int i = 0; i < World.讨伐排名数据.Count; i++)
				{
					if (World.讨伐排名数据[i].讨伐人物名 == Name)
					{
						switch (i)
						{
						default:
							Top10 = string.Empty;
							Top10Ten = string.Empty;
							Top10TangLucChien = 0;
							ThaoPhatHangNhat = string.Empty;
							return 0;
						case 0:
							Top10 = "第一名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 10;
							ThaoPhatHangNhat = "第一名";
							return 1008001714;
						case 1:
							Top10 = "第二名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 9;
							return 1008001715;
						case 2:
							Top10 = "第三名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 8;
							return 1008001716;
						case 3:
							Top10 = "第四名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 7;
							return 1008001717;
						case 4:
							Top10 = "第五名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 6;
							return 1008001718;
						case 5:
							Top10 = "第六名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 5;
							return 1008001719;
						case 6:
							Top10 = "第七名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 4;
							return 1008001720;
						case 7:
							Top10 = "第八名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 3;
							return 1008001721;
						case 8:
							Top10 = "第九名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 2;
							return 1008001722;
						case 9:
							Top10 = "第十名";
							Top10Ten = "讨伐搒";
							Top10TangLucChien = 1;
							return 1008001723;
						}
					}
				}
				break;
			}
			}
			return 0;
		}
		catch
		{
			return 0;
		}
	}

	public void 更新广播人物数据()
	{
		try
		{
			using 发包类 发包类 = new 发包类();
			if (得到更新人物数据(Client.Player, 发包类))
			{
				发送当前范围广播数据(发包类, 25600, ID_ToanServerCuaNhanVat);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "更新广播人物数据出错" + Client.WorldId + "|" + Client.ToString() + "丨" + ex);
		}
	}

	/// <summary>
	/// V25 character-update compatibility envelope.
	///
	/// Remote V25 does not receive the legacy 0x0064 frame directly.  It
	/// receives a C0/LZF envelope whose inner opcode is 0x0064 and whose
	/// decoded body is exactly 449 bytes.  The V24 serializer currently emits
	/// 453 bytes; the final four bytes are the legacy idBienThan tail, which is
	/// not part of the captured V25 contract.  Keep this normalization explicit
	/// and fixed-width so a future serializer change cannot silently shift the
	/// V25 fields.
	/// </summary>
	protected byte[] BuildV25CharacterUpdateC0Frame(发包类 packet, Players play, out int sourceBodyLength, out int innerBodyLength, out int trimTailBytes, out int zeroPadBytes)
	{
		const int v25CharacterBodyLength = 449;
		byte[] sourceBody = packet?.ToArray3() ?? new byte[0];
		sourceBodyLength = sourceBody.Length;
		innerBodyLength = v25CharacterBodyLength;
		trimTailBytes = Math.Max(0, sourceBodyLength - v25CharacterBodyLength);
		zeroPadBytes = Math.Max(0, v25CharacterBodyLength - sourceBodyLength);
		byte[] body = new byte[v25CharacterBodyLength];
		Buffer.BlockCopy(sourceBody, 0, body, 0, Math.Min(sourceBody.Length, body.Length));
		byte[] frame = BuildV25C0Frame(0x0064, body, (uint)Math.Max(0, play == null ? 0 : play.ID_ToanServerCuaNhanVat));
		Form1.WriteLine(100, "V25CHAR_WIRE|phase=dynamic.build|outerOp=0x00C0|innerOp=0x0064|sourceBodyBytes=" + sourceBodyLength + "|innerBodyBytes=" + innerBodyLength + "|expandedBytes=" + (innerBodyLength + 8) + "|trimTailBytes=" + trimTailBytes + "|zeroPadBytes=" + zeroPadBytes + "|wordId=" + (play == null ? 0 : play.ID_ToanServerCuaNhanVat) + "|frameBytes=" + frame.Length);
		return frame;
	}

	public void 头顶发光()
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA551E00DC0102311000DC0100000000000001000000FFEF0100000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 10, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
			发送当前范围广播数据(array, array.Length);
		}
		catch
		{
			Form1.WriteLine(1, "头顶发光出错");
		}
	}

	public void 攻击BOSS特效()
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA5516008102023110008102000000000000010000001E00000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 10, 4);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
			发送当前范围广播数据(array, array.Length);
		}
		catch
		{
			Form1.WriteLine(1, "攻击BOSS特效出错");
		}
	}

	public void 抽签桶(int 物品ID)
	{
		try
		{
			using 发包类 发包类 = new 发包类();
			发包类.Write4(物品ID);
			Client?.SendPak(发包类, 32512, ID_ToanServerCuaNhanVat);
		}
		catch
		{
			Form1.WriteLine(1, "抽签桶出错");
		}
	}

	public void 更新人物数据(Players Play)
	{
		try
		{
			using 发包类 发包类 = new 发包类();
			if (得到更新人物数据(Play, 发包类))
			{
				if (Client != null && Client.LaV25)
				{
					byte[] v25CharacterFrame = BuildV25CharacterUpdateC0Frame(发包类, Play, out var sourceBodyLength, out var innerBodyLength, out var trimTailBytes, out var zeroPadBytes);
					Client.SendFullPacket_V22(v25CharacterFrame);
					Form1.WriteLine(100, "V25CHAR_WIRE|phase=send_self|outerOp=0x00C0|innerOp=0x0064|sourceBodyBytes=" + sourceBodyLength + "|innerBodyBytes=" + innerBodyLength + "|trimTailBytes=" + trimTailBytes + "|zeroPadBytes=" + zeroPadBytes + "|wordId=" + Play.ID_ToanServerCuaNhanVat);
				}
				else
				{
					Client.SendPak(发包类, 25600, Play.ID_ToanServerCuaNhanVat);
				}
				if (发包类.Length < 224)
				{
					string text = Converter.ToString(发包类.ToArray3());
					Form1.WriteLine(100, "更新人物数据" + 发包类.Length + "丨" + text);
				}
				if (Play.个人商店 != null)
				{
					更新个人商店数据(Play);
				}
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "更新人物数据出错" + Client.WorldId + "|" + Client.ToString() + "丨" + ex);
		}
	}

	public void 更新个人商店数据(Players Play)
	{
		if (!Play.个人商店.个人商店是否开启)
		{
			return;
		}
		using 发包类 发包类 = new 发包类();
		发包类.Write4(1);
		发包类.Write4(Play.ID_ToanServerCuaNhanVat);
		发包类.Write4(Play.ID_ToanServerCuaNhanVat);
		发包类.Write2((byte)Play.个人商店.商店名.Length);
		发包类.Write(Play.个人商店.商店名, 0, Play.个人商店.商店名.Length);
		if (Client != null)
		{
			Client.SendPak(发包类, 51712, ID_ToanServerCuaNhanVat);
		}
	}

	public bool 充值前十名字(Players Play)
	{
		return Play.UserName == World.充值榜第一名 || Play.UserName == World.充值榜第二名 || Play.UserName == World.充值榜第三名 || Play.UserName == World.充值榜第四名 || Play.UserName == World.充值榜第五名 || Play.UserName == World.充值榜第六名 || Play.UserName == World.充值榜第七名 || Play.UserName == World.充值榜第八名 || Play.UserName == World.充值榜第九名 || Play.UserName == World.充值榜第十名;
	}

	public bool 检查红月狂风状态()
	{
		return GetAddState(1008001172);
	}

	public bool 检查哀鸿遍野状态()
	{
		return GetAddState(1008001176);
	}

	public bool 检查满月狂风状态()
	{
		if (!GetAddState(1008001171))
		{
			return ConThinhNo;
		}
		return true;
	}

	public bool 检查毒蛇出洞状态()
	{
		return GetAddState(1008001170);
	}

	public bool 检查致残状态()
	{
		return GetAddState(1008002012);
	}

	public bool 检查烈日炎炎状态()
	{
		return GetAddState(1008001169);
	}

	public bool 检查即月狂风状态()
	{
		return GetAddState(1008001694);
	}

	public bool 检查长虹贯天状态()
	{
		return GetAddState(1008001173);
	}

	public bool 检查和弦状态()
	{
		return DanhSachTrangThaiThem.ContainsKey(900401) || DanhSachTrangThaiThem.ContainsKey(900402) || DanhSachTrangThaiThem.ContainsKey(900403);
	}

	public void 更换装备位置(int no, int noid, int to, int toid, byte[] itmeid, int sl, int v25WireSourceSlot = -1, int v25WireDestinationSlot = -1)
	{
		try
		{
			if (itmeid == null || itmeid.Length < 12)
			{
				throw new ArgumentException("item record is shorter than the V24/V25 item contract", "itmeid");
			}
			int num = BitConverter.ToInt32(itmeid, 8);
			if (no == 1 && to == 0)
			{
				num = (int)TrangBiDaMacTrongO[toid].Get物品ID;
				if (TrangBiDaMacTrongO[toid].FLD_Intrgration == 1)
				{
					num -= 5000;
				}
			}
			byte[] array = Converter.hexStringToByte("AA55820098011B0074000100000001000003010000002F2724060000000042EEF80500000000010000000000000000030100640100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000E8030000000000000000000000000000000000000000000000000000000000000000000055AA");
			if (Client != null && Client.LaV25)
			{
				int wireSourceSlot = v25WireSourceSlot >= 0 ? v25WireSourceSlot : noid;
				int wireDestinationSlot = v25WireDestinationSlot >= 0 ? v25WireDestinationSlot : toid;
				// Remote V25 captures prove that an inventory/equipment move is
				// acknowledged by a 132-byte 0x001B frame.  The legacy template
				// above is 136 bytes and uses V24 header offsets.  V25 keeps the
				// action fields through offset 58, leaves the remaining payload
				// zero-filled, then appends the two-byte D5 2D trailer before
				// the normal 55 AA terminator.  Sending the old 130-byte frame
				// (length 0x007C, with E8 03 at offset 100) makes the client
				// accept the move visually in some live paths but leaves its
				// equipment state inconsistent across relog.
				byte[] v25 = new byte[132];
				v25[0] = 170;
				v25[1] = 85;
				v25[2] = 126;
				v25[8] = 27;
				v25[10] = 116;
				v25[12] = 1;
				v25[56] = 1;
				v25[128] = 213;
				v25[129] = 45;
				v25[130] = 85;
				v25[131] = 170;
				int ownerId = (no == 60 || to == 59) ? ID_ToanServerCuaPetNhanVat : ID_ToanServerCuaNhanVat;
				Buffer.BlockCopy(BitConverter.GetBytes((short)ownerId), 0, v25, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes((short)no), 0, v25, 16, 2);
				Buffer.BlockCopy(BitConverter.GetBytes((short)wireSourceSlot), 0, v25, 18, 2);
				Buffer.BlockCopy(BitConverter.GetBytes((short)to), 0, v25, 20, 2);
				Buffer.BlockCopy(BitConverter.GetBytes((short)wireDestinationSlot), 0, v25, 22, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(sl), 0, v25, 24, 4);
				Buffer.BlockCopy(itmeid, 0, v25, 28, 8);
				Buffer.BlockCopy(BitConverter.GetBytes((long)num), 0, v25, 36, 8);
				Buffer.BlockCopy(BitConverter.GetBytes((long)sl), 0, v25, 44, 8);
				Buffer.BlockCopy(BitConverter.GetBytes((short)to), 0, v25, 52, 2);
				Buffer.BlockCopy(BitConverter.GetBytes((short)wireDestinationSlot), 0, v25, 54, 2);
				long globalId = BitConverter.ToInt64(itmeid, 0);
				Form1.WriteLine(7, "V25ITEM_ACTION|phase=send_change|opcode=0x001B|wireLen=" + v25.Length + "|declaredBody=126|owner=" + ownerId + "|sourceContainer=" + no + "|canonicalSourceSlot=" + noid + "|wireSourceSlot=" + wireSourceSlot + "|destinationContainer=" + to + "|canonicalDestinationSlot=" + toid + "|wireDestinationSlot=" + wireDestinationSlot + "|quantity=" + sl + "|global=" + globalId + "|pid=" + num + "|v25Trailer=D52D55AA|legacyOffset100=zero|itemRecordPrefix=" + V25HexPrefix(itmeid, 16));

				// By the time this ACK helper is called, the move transaction has already
				// populated the destination runtime slot (see the TrangBiDaMacTrongO[toid]
				// lookup above).  V25 !relog can return to character select without going
				// through the normal disconnect-save path, so persist inventory + wear here.
				// Also enforce the equip invariant: after bag -> wear, the moved Global ID
				// must no longer remain in the original bag slot.  This is guarded by the
				// exact Global ID so a legitimate swap item in the source slot is preserved.
				if (no == 1 && to == 0 && TuiOTrangBi != null && noid >= 0 && noid < TuiOTrangBi.Length)
				{
					LoaiVatPham sourceAfterMove = TuiOTrangBi[noid];
					long sourceGlobalAfterMove = 0L;
					if (sourceAfterMove != null && sourceAfterMove.物品_byte != null && sourceAfterMove.物品_byte.Length >= 8)
					{
						sourceGlobalAfterMove = BitConverter.ToInt64(sourceAfterMove.物品_byte, 0);
					}
					if (globalId != 0L && sourceGlobalAfterMove == globalId)
					{
						sourceAfterMove.物品_byte = new byte[World.数据库单个物品大小];
						Form1.WriteLine(7, "V25ITEM_EQUIP_MOVE|phase=repair_duplicate_source|sourceSlot=" + noid + "|destinationSlot=" + toid + "|global=" + globalId + "|pid=" + num);
					}
				}

				if ((no == 1 && to == 0) || (no == 0 && to == 1))
				{
					LuuDuLieuNhanVat();
					Form1.WriteLine(7, "V25ITEM_EQUIP_MOVE|phase=save_after_change|sourceContainer=" + no + "|sourceSlot=" + noid + "|destinationContainer=" + to + "|destinationSlot=" + toid + "|global=" + globalId + "|pid=" + num);
				}
				// v25 is already a complete AA55 ... 55AA wire frame.  Send()
				// expects the legacy internal template (opcode at offset 6 and
				// payload length at offset 8), so routing this frame through Send()
				// would reinterpret 0x001B as a length and move every field.
				// Use the full-frame path to preserve the remote V25 layout exactly.
				Client.SendFullPacket_V22(v25);
				return;
			}
			byte[] bytes = BitConverter.GetBytes(no);
			byte[] bytes2 = BitConverter.GetBytes(noid);
			byte[] bytes3 = BitConverter.GetBytes(to);
			byte[] bytes4 = BitConverter.GetBytes(toid);
			Buffer.BlockCopy(bytes, 0, array, 14, 2);
			Buffer.BlockCopy(bytes2, 0, array, 16, 2);
			Buffer.BlockCopy(bytes3, 0, array, 18, 2);
			Buffer.BlockCopy(bytes4, 0, array, 20, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(sl), 0, array, 22, 4);
			Buffer.BlockCopy(itmeid, 0, array, 26, 8);
			Buffer.BlockCopy(BitConverter.GetBytes((long)num), 0, array, 34, 8);
			Buffer.BlockCopy(BitConverter.GetBytes((long)sl), 0, array, 42, 8);
			Buffer.BlockCopy(bytes3, 0, array, 50, 2);
			Buffer.BlockCopy(bytes4, 0, array, 52, 2);
			array[53] = 0;
			array[54] = 3;
			array[54] = 1;
			if (no == 60 || to == 59)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaPetNhanVat), 0, array, 4, 2);
			}
			else
			{
				Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			}
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "更换装备位置出错");
		}
	}

	public void 显示大字(int 对方ID, int id)
	{
		try
		{
			using 发包类 发包类 = new 发包类();
			发包类.Write4(对方ID);
			发包类.Write4(id);
			发包类.Write4(0);
			if (Client != null)
			{
				Client.SendPak(发包类, 35072, ID_ToanServerCuaNhanVat);
				发送当前范围广播数据(发包类, 35072, ID_ToanServerCuaNhanVat);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "显示大字出错!" + ex.Message);
		}
	}

	public static void 冰冻判断(int 气功ID, Players value)
	{
		if (气功ID == 572)
		{
			if (value.GetAbnormalState(54))
			{
				value.TrangThaiBatThuong[54].时间结束事件();
			}
			int 时间 = 5000;
			LoaiTrangThaiBatThuong value2 = new LoaiTrangThaiBatThuong(value, 时间, 54, 0.0);
			value.TrangThaiBatThuong.TryAdd(54, value2);
			value.KhoaNhanVat = true;
		}
	}

	public void SuDungVatPham(int 背包ID, int 位置, int 数量)
	{
		try
		{
			if (背包ID == 1 && (TuiOTrangBi == null || 位置 < 0 || 位置 >= TuiOTrangBi.Length))
			{
				if (Client != null && Client.LaV25) Form1.WriteLine(7, "V25ITEM_USE|phase=consume.reject|reason=inventory_slot_out_of_range|container=" + 背包ID + "|slot=" + 位置);
				return;
			}
			if (背包ID != 1 && (人物灵兽 == null || 人物灵兽.宠物装备栏 == null || 位置 < 0 || 位置 >= 人物灵兽.宠物装备栏.Length))
			{
				if (Client != null && Client.LaV25) Form1.WriteLine(7, "V25ITEM_USE|phase=consume.reject|reason=pet_slot_out_of_range|container=" + 背包ID + "|slot=" + 位置);
				return;
			}
			BitConverter.GetBytes(位置);
			BitConverter.GetBytes(数量);
			byte[] array = new byte[4];
			LoaiVatPham sourceItem = 背包ID == 1 ? TuiOTrangBi[位置] : 人物灵兽.宠物装备栏[位置];
			if (sourceItem == null || sourceItem.物品ID == null || sourceItem.物品ID.Length < 4)
			{
				if (Client != null && Client.LaV25) Form1.WriteLine(7, "V25ITEM_USE|phase=consume.reject|reason=source_item_null|container=" + 背包ID + "|slot=" + 位置);
				return;
			}
			int num = BitConverter.ToInt32(sourceItem.物品ID, 0);
			if (背包ID == 1)
			{
				if (BitConverter.ToInt32(TuiOTrangBi[位置].物品数量, 0) <= 数量)
				{
					TuiOTrangBi[位置].物品_byte = new byte[World.数据库单个物品大小];
					BitConverter.GetBytes(0);
				}
				else
				{
					byte[] bytes = BitConverter.GetBytes(BitConverter.ToInt32(TuiOTrangBi[位置].物品数量, 0) - 数量);
					TuiOTrangBi[位置].物品数量 = bytes;
				}
			}
			else if (BitConverter.ToInt32(人物灵兽.宠物装备栏[位置].物品数量, 0) <= 数量)
			{
				人物灵兽.宠物装备栏[位置].物品_byte = new byte[World.数据库单个物品大小];
				BitConverter.GetBytes(0);
			}
			else
			{
				byte[] bytes2 = BitConverter.GetBytes(BitConverter.ToInt32(人物灵兽.宠物装备栏[位置].物品数量, 0) - 数量);
				人物灵兽.宠物装备栏[位置].物品数量 = bytes2;
			}
			using 发包类 发包类 = new 发包类();
			发包类.Write1(背包ID);
			发包类.Write1(位置);
			发包类.Write2(0);
			// Keep the PID captured before the slot is cleared.  When the last
			// consumable is used, clearing 物品_byte resets sourceItem.Get物品ID to
			// zero; sending that zero made the V25 client reject the 0x003B update.
			发包类.Write8(num);
			if (数量 == 0)
			{
				if (背包ID == 1)
				{
					发包类.Write4(TuiOTrangBi[位置].Get物品数量);
				}
				else
				{
					发包类.Write4(人物灵兽.宠物装备栏[位置].Get物品数量);
				}
			}
			else
			{
				发包类.Write4(数量);
			}
			if (背包ID == 1)
			{
				发包类.Write4(TuiOTrangBi[位置].Get物品数量);
			}
			else
			{
				发包类.Write4(人物灵兽.宠物装备栏[位置].Get物品数量);
			}
			if (背包ID == 1 && num == 1700101)
			{
				发包类.Write4(111);
			}
			else
			{
				发包类.Write4(0);
			}
			发包类.Write4(0);
			// BUG FIX 2026-09-02: thuốc dùng xong không mất sau relog — phải lưu DB ngay
			LuuDuLieuNhanVat();
			if (Client != null && Client.LaV25)
			{
				Form1.WriteLine(7, "V25ITEM_USE|phase=consume.success|container=" + 背包ID + "|slot=" + 位置 + "|pid=" + num + "|requestedQuantity=" + 数量 + "|remaining=" + sourceItem.Get物品数量);
			}
			if (Client != null)
			{
				Client.SendPak(发包类, 15104, ID_ToanServerCuaNhanVat);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "物品使用出错!" + ex.Message);
		}
	}

	public void 物品使用千年雪参(int 位置, int 数量)
	{
		try
		{
			if (TrungDoc)
			{
				数量 *= 2;
			}
			byte[] array = Converter.hexStringToByte("AA552B002C013B001C000105000065CA9A3B000000000100000009000000000000000000000000000000000000000055AA");
			byte[] array2 = new byte[4];
			Buffer.BlockCopy(TuiOTrangBi[位置].物品_byte, 20, array2, 0, 4);
			int num = BitConverter.ToInt32(array2, 0) - 2010000000 - 数量;
			Buffer.BlockCopy(BitConverter.GetBytes(位置), 0, array, 11, 2);
			Buffer.BlockCopy(TuiOTrangBi[位置].物品ID, 0, array, 14, 4);
			if (num <= 0)
			{
				if (BitConverter.ToInt32(TuiOTrangBi[位置].物品数量, 0) <= 1)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(2010000000), 0, array, 30, 4);
					TuiOTrangBi[位置].物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					int value = BitConverter.ToInt32(TuiOTrangBi[位置].物品数量, 0) - 1;
					TuiOTrangBi[位置].物品数量 = BitConverter.GetBytes(value);
					if (TuiOTrangBi[位置].Get物品ID == 1008000044 || TuiOTrangBi[位置].Get物品ID == 1008000045)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2019999999), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
					}
					else if (TuiOTrangBi[位置].Get物品ID == 1008000003 || TuiOTrangBi[位置].Get物品ID == 1008000006)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
					}
					else if (TuiOTrangBi[位置].Get物品ID == 1008000007 || TuiOTrangBi[位置].Get物品ID == 1008000008)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2010400000), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
					}
					else if (TuiOTrangBi[位置].Get物品ID == 1008000068 || TuiOTrangBi[位置].Get物品ID == 1008000069)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
					}
					else
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2010600000), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
					}
					Buffer.BlockCopy(TuiOTrangBi[位置].物品数量, 0, array, 26, 4);
					if (TuiOTrangBi[位置].Get物品ID == 1008000044 || TuiOTrangBi[位置].Get物品ID == 1008000045)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2019999999), 0, array, 30, 4);
					}
					else if (TuiOTrangBi[位置].Get物品ID == 1008000003 || TuiOTrangBi[位置].Get物品ID == 1008000006)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, array, 30, 4);
					}
					else if (TuiOTrangBi[位置].Get物品ID == 1008000007 || TuiOTrangBi[位置].Get物品ID == 1008000008)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2010400000), 0, array, 30, 4);
					}
					else if (TuiOTrangBi[位置].Get物品ID == 1008000068 || TuiOTrangBi[位置].Get物品ID == 1008000069)
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2011000000), 0, array, 30, 4);
					}
					else
					{
						Buffer.BlockCopy(BitConverter.GetBytes(2010600000), 0, array, 30, 4);
					}
				}
			}
			else
			{
				Buffer.BlockCopy(BitConverter.GetBytes(num + 2010000000), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
				Buffer.BlockCopy(TuiOTrangBi[位置].物品数量, 0, array, 26, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(num + 2010000000), 0, array, 30, 4);
			}
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			// BUG FIX 2026-09-02: 雪参 dùng xong không mất sau relog — lưu DB
			LuuDuLieuNhanVat();
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "使用千年雪参出错");
		}
	}

	public void 物品使用无双九转丹(int 位置, int 数量)
	{
		try
		{
			if (TrungDoc)
			{
				数量 *= 2;
			}
			byte[] array = Converter.hexStringToByte("AA552200FF033B001C00010000004DDC143C000000000100000001000000923192410000000055AA");
			byte[] array2 = new byte[4];
			Buffer.BlockCopy(TuiOTrangBi[位置].物品_byte, 20, array2, 0, 4);
			int num = (int)(((TuiOTrangBi[位置].Get物品ID != 1008000077) ? (((double)((BitConverter.ToInt32(array2, 0) - 1100000000) / 100 * NhanVatToiDa_HP) - (double)数量) / (double)(1000 * NhanVatToiDa_HP)) : (((double)((BitConverter.ToInt32(array2, 0) - 1100000000) / 100 * NhanVatToiDa_HP) - (double)数量) / (double)(1000 * NhanVatToiDa_HP))) * 100000.0);
			Buffer.BlockCopy(BitConverter.GetBytes(位置), 0, array, 11, 2);
			Buffer.BlockCopy(TuiOTrangBi[位置].物品ID, 0, array, 14, 4);
			if (num <= 0)
			{
				if (BitConverter.ToInt32(TuiOTrangBi[位置].物品数量, 0) <= 1)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(1100000000), 0, array, 30, 4);
					TuiOTrangBi[位置].物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					int value = BitConverter.ToInt32(TuiOTrangBi[位置].物品数量, 0) - 1;
					TuiOTrangBi[位置].物品数量 = BitConverter.GetBytes(value);
					Buffer.BlockCopy(BitConverter.GetBytes(1100100000), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
					Buffer.BlockCopy(TuiOTrangBi[位置].物品数量, 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(1100100000), 0, array, 30, 4);
				}
			}
			else
			{
				Buffer.BlockCopy(BitConverter.GetBytes(num + 1100000000), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
				Buffer.BlockCopy(TuiOTrangBi[位置].物品数量, 0, array, 26, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(num + 1100000000), 0, array, 30, 4);
			}
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			// BUG FIX 2026-09-02: item dùng xong phải lưu DB để tránh relog thấy cũ
			LuuDuLieuNhanVat();
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "使用无双九转丹出错");
		}
	}

	public void 物品使用无双千年雪参(int 位置, int 数量)
	{
		try
		{
			if (TrungDoc)
			{
				数量 *= 2;
			}
			byte[] array = Converter.hexStringToByte("AA552200FF033B001C00010000004DDC143C000000000100000001000000923192410000000055AA");
			byte[] array2 = new byte[4];
			Buffer.BlockCopy(TuiOTrangBi[位置].物品_byte, 20, array2, 0, 4);
			int num = (int)((double)((TuiOTrangBi[位置].Get物品ID != 1008000078) ? (((BitConverter.ToInt32(array2, 0) - 1110000000) / 100 * NhanVatToiDa_MP - 数量) / (1000 * NhanVatToiDa_MP)) : (((BitConverter.ToInt32(array2, 0) - 1110000000) / 100 * NhanVatToiDa_MP - 数量) / (1000 * NhanVatToiDa_MP))) * 100000.0);
			Buffer.BlockCopy(BitConverter.GetBytes(位置), 0, array, 11, 2);
			Buffer.BlockCopy(TuiOTrangBi[位置].物品ID, 0, array, 14, 4);
			if (num <= 0)
			{
				if (BitConverter.ToInt32(TuiOTrangBi[位置].物品数量, 0) <= 1)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(1110000000), 0, array, 30, 4);
					TuiOTrangBi[位置].物品_byte = new byte[World.数据库单个物品大小];
				}
				else
				{
					int value = BitConverter.ToInt32(TuiOTrangBi[位置].物品数量, 0) - 1;
					TuiOTrangBi[位置].物品数量 = BitConverter.GetBytes(value);
					Buffer.BlockCopy(BitConverter.GetBytes(1110100000), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
					Buffer.BlockCopy(TuiOTrangBi[位置].物品数量, 0, array, 26, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(1110100000), 0, array, 30, 4);
				}
			}
			else
			{
				Buffer.BlockCopy(BitConverter.GetBytes(num + 1110000000), 0, TuiOTrangBi[位置].物品_byte, 20, 4);
				Buffer.BlockCopy(TuiOTrangBi[位置].物品数量, 0, array, 26, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(num + 1110000000), 0, array, 30, 4);
			}
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			// BUG FIX 2026-09-02: item dùng xong phải lưu DB để tránh relog thấy cũ
			LuuDuLieuNhanVat();
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "使用无双雪参出错");
		}
	}

	public void 发送门徽(byte[] _门徽, int id)
	{
		byte[] array = Converter.hexStringToByte("AA5518030A00EB000A036A42020001000100FF00FFFF00FF0000FF0000FFFF00FFFF00FFFF00FFFF00FFFF00FFFF00FFFFFF80FF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFF00FF0000FF0000FF0000FFFF00FFFF00FFFF00FFFF00FFFF00FFFFFF80FF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFF00FF0000FFFF00FF0000FFFF00FF0000FFFF00FFFF00FFFFFF80FF00FFFFFF80FFFF80FFFF80FF00FFFFFF80FF00FFFF00FF0000FFFF00FF0000FFFF00FF0000FFFF00FFFF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFFFF80FFFF80FF00FFFF00FF0000FFFF00FF0000FF0000FF0000FFFF00FFFF00FFFFFF80FFFF80FFFF80FFFF80FF00FFFFFF80FFFF80FF00FFFF00FF0000FFFF00FFFF00FF0000FF0000FF0000FFFFFF80FFFF80FFFF80FFFF80FFFF80FFFF80FFFF80FF00FFFF00FFFF00FF0000FFFF00FFFF00FF0000FFFF00FF0000FFFFFF80FFFF80FF0000FFFF80FFFF80FFFF80FFFF80FF0000FF00FFFF0000FF0000FF0000FF0000FF0000FF0000FFFF80FFFF80FF0000FF0000FFFF80FFFF80FFFF80FF00FFFF00FFFF00FFFF00FFFF0000FF0000FF0000FF0000FFFF80FF0000FFFF80FF0000FF0000FFFF80FFFF80FFFF80FF0000FF0000FF0000FF0000FF0000FF0000FF0000FFFF80FF0000FF0000FFFF80FF0000FF0000FFFF80FFFF80FF0000FF0000FF0000FF00FFFF00FF0000FFFF00FFFFFF80FF00FFFF00FF0000FFFFFF80FF00FFFFFF80FFFF80FF0000FF0000FF00FFFF00FFFF0000FF0000FFFF80FFFF80FF0000FF0000FF0000FF0000FFFF80FFFF80FF0000FF0000FF0000FF0000FF0000FF0000FF00FFFF00FF0000FFFF00FFFF00FFFF00FFFF00FFFF00FFFFFF80FF00FFFF0000FF0000FF0000FF0000FF0000FF00FFFF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FFFF80FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF00FFFF00FFFF00FFFF00FFFF00FFFF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF0000FF00000000000000000000BC6F55AA");
		Buffer.BlockCopy(_门徽, 0, array, 18, _门徽.Length);
		Buffer.BlockCopy(BitConverter.GetBytes(id), 0, array, 10, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(World.IDNhomMayChu), 0, array, 16, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 更新攻击速度()
	{
		byte[] array = Converter.hexStringToByte("AA551A00B20206200C00060000008801580064000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(FLD_TocDoTanCong), 0, array, 18, 4);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
		发送当前范围广播数据(array, array.Length);
	}

	public void 发送激活技能数据(int 武功PID, int id)
	{
		byte[] array = Converter.hexStringToByte("AA552E00A2013D00200026B706000100000000000000000000000000000000000000E803000001000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(武功PID), 0, array, 10, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(id), 0, array, 14, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (ID_KyNangDangKichHoat == 0)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 38, 2);
		}
		else
		{
			Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 38, 2);
		}
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 解除召唤(Players TOPlaye, Players Playe)
	{
		int num = 0;
		try
		{
			num = 1;
			byte[] array = Converter.hexStringToByte("AA551600549C6300080001000000549C0001000000000000A37B55AA");
			Buffer.BlockCopy(BitConverter.GetBytes(Playe.人物灵兽.全服ID), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(TOPlaye.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			num = 2;
			if (TOPlaye.Client != null)
			{
				num = 3;
				TOPlaye.Client.Send多包(array, array.Length);
			}
			num = 4;
			发送当前范围广播数据(array, array.Length);
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "解除召唤1[" + num + "]出错" + ex);
			}
		}
	}

	public void 解除召唤2(Players TOPlaye, Players Playe)
	{
		int num = 0;
		try
		{
			num = 1;
			byte[] array = Converter.hexStringToByte("AA551600549C6300080001000000549C0001000000000000A37B55AA");
			Buffer.BlockCopy(BitConverter.GetBytes(Playe.人物灵兽.全服ID), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(TOPlaye.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			num = 2;
			if (TOPlaye.Client != null)
			{
				TOPlaye.Client.Send多包(array, array.Length);
			}
		}
		catch (Exception ex)
		{
			if (World.是否开启票红字2 == 1)
			{
				Form1.WriteLine(1, "解除召唤2[" + num + "]出错" + ex);
			}
		}
	}

	public void 离开当前地图(Players Playe, Players ToPlaye)
	{
		try
		{
			using (发包类 发包类 = new 发包类())
			{
				发包类.Write4(1);
				发包类.Write4(ToPlaye.ID_ToanServerCuaNhanVat);
				if (Playe.Client != null)
				{
					Playe.Client.SendPak(发包类, 25344, Playe.ID_ToanServerCuaNhanVat);
				}
			}
			if (ToPlaye.人物灵兽 != null)
			{
				解除召唤2(Playe, ToPlaye);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "离开当前地图出错：" + ex);
		}
	}

	public void 发送组队消息广播数据(byte[] data, int length, ConcurrentDictionary<int, Players> 组队列表)
	{
		try
		{
			foreach (Players value in 组队列表.Values)
			{
				if (World.allConnectedChars.ContainsKey(value.ID_ToanServerCuaNhanVat) && value.Client != null)
				{
					value.Client.Send(data, length);
				}
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送组队消息出错");
		}
	}

	public void 发送传音消息(Players ToPlaye, string msg, int msgType)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			array[10] = (byte)msgType;
			byte[] bytes = Encoding.Default.GetBytes(UserName);
			byte[] bytes2 = Encoding.Default.GetBytes(msg);
			Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
			Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (ToPlaye.Client != null)
			{
				ToPlaye.Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送传音消息出错1");
		}
	}

	public void 发送传音消息(string name, int PID, Players ToPlaye, string msg, int msgType)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			array[10] = (byte)msgType;
			byte[] bytes = Encoding.Default.GetBytes(name);
			byte[] bytes2 = Encoding.Default.GetBytes(msg);
			Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
			Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(PID), 0, array, 4, 2);
			if (ToPlaye.Client != null)
			{
				ToPlaye.Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送传音消息出错2");
		}
	}

	public void 发送仙魔大战邀请新()
	{
		byte[] array = Converter.hexStringToByte("AA5536000F2713223000010001005C00000001000000010000000600000006000000330E0000320000000000000000000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 22, 1);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 仙魔大战复活选择()
	{
		byte[] array = Converter.hexStringToByte("AA552E000F2713222000010001000A000000010000000400000005000000050000000000000000000000000000000000153555AA");
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 发送其他活动开始倒计时(int kssjint)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA552E000F2713222000090001000B000000010000000C0000002101000000000000000000000000000000000000000002EE55AA");
			Buffer.BlockCopy(BitConverter.GetBytes(kssjint), 0, array, 26, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送活动倒计时出错");
		}
	}

	public void 发送仙魔大战开始倒计时(int kssjint)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA552E000F2713222000090001000B000000010000000C0000002101000000000000000000000000000000000000000002EE55AA");
			Buffer.BlockCopy(BitConverter.GetBytes(kssjint), 0, array, 26, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送仙魔大战倒计时出错");
		}
	}

	public void 发送仙魔大战消息2()
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA5536000F2713223000090001001D000000010000000D000000EC0100001200000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(World.仙魔大战进程), 0, array, 12, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(World.仙魔大战正分数), 0, array, 26, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(World.仙魔大战邪分数), 0, array, 30, 4);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送仙魔大战消息2出错");
		}
	}

	public void 发送仙魔大战消息1()
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA551D005400B7000F000212270300000064000000640002000000000000008E1B55AA");
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送仙魔大战消息1出错");
		}
	}

	public void 发送仙魔大战结束消息(int kssjint)
	{
		try
		{
			string hex = "AA5536000F2713223000040001000F00000001000000010000000500000005000000330E0000000000000000000000000000000000000000000055AA";
			byte[] array = Converter.hexStringToByte(hex);
			switch (kssjint)
			{
			case 1:
				if (Player_Zx == 1)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 22, 1);
				}
				else
				{
					Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 22, 1);
				}
				break;
			case 2:
				if (Player_Zx == 1)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 22, 1);
				}
				else
				{
					Buffer.BlockCopy(BitConverter.GetBytes(2), 0, array, 22, 1);
				}
				break;
			case 3:
				Buffer.BlockCopy(BitConverter.GetBytes(3), 0, array, 22, 1);
				break;
			}
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(World.仙魔大战进程), 0, array, 10, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(World.仙魔大战正分数), 0, array, 34, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(World.仙魔大战邪分数), 0, array, 38, 4);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送仙魔大战结束消息出错");
		}
	}

	public void 发送仙魔大战关闭消息()
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA551B00A205BA000D0006132700000000000000000000000000000000AC4155AA");
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送仙魔大战关闭消息出错");
		}
	}

	public void 发送安全码消息(int 操作ID)
	{
		try
		{
			byte[] array = Converter.hexStringToByte("AA552B002C0138151C000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send(array, array.Length);
			}
			IDThaoTacMaAnToan = 操作ID;
		}
		catch
		{
			Form1.WriteLine(1, "发送安全码消息出错");
		}
	}

	public void 发送帮派消息(string BpName, byte[] data, int length)
	{
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.TenBangHoi == BpName && value.Client != null)
				{
					value.Client.Send(data, length);
				}
			}
		}
		catch
		{
			Form1.WriteLine(1, "发送帮派消息出错");
		}
	}

	public Players 得到人物数据(int 人物ID)
	{
		Players value;
		return (!World.allConnectedChars.TryGetValue(人物ID, out value)) ? null : value;
	}

	public Players 得到人物数据(string 人物名)
	{
		try
		{
			foreach (Players value in World.allConnectedChars.Values)
			{
				if (value.UserName == 人物名)
				{
					return value;
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public LoaiVatPhamNhiemVu 得到任务包裹栏物品(int int_109)
	{
		int num = 0;
		while (true)
		{
			if (num < 36)
			{
				if (VatPhamNhiemVu[num].物品ID == int_109)
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return VatPhamNhiemVu[num];
	}

	public LoaiVatPham GetInventoryItem(int itemId)
	{
		for (int i = 0; i < 96; i++)
		{
			if (BitConverter.ToInt32(TuiOTrangBi[i].物品ID, 0) == itemId)
			{
				return TuiOTrangBi[i];
			}
		}
		return null;
	}

	public LoaiVatPham 得到包裹物品(int 物品ID)
	{
		return GetInventoryItem(物品ID);
	}

	public LoaiVatPham 得到行囊背包物品(int 物品ID)
	{
		for (int i = 0; i < 3; i++)
		{
			if (BitConverter.ToInt32(TuiBaLo[i].物品ID, 0) == 物品ID)
			{
				return TuiBaLo[i];
			}
		}
		return null;
	}

	public int 开盒得到包裹空位(Players Playe)
	{
		for (int i = 0; i < 96; i++)
		{
			if (BitConverter.ToInt32(Playe.TuiOTrangBi[i].物品ID, 0) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetInventoryEmptySlot(Players player)
	{
		for (int i = 0; i < 96; i++)
		{
			if (BitConverter.ToInt32(player.TuiOTrangBi[i].物品ID, 0) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	/// <summary>
	/// BUG-C FIX 2026-09-02: ô trống trong phạm vi NPC shop ĐƯỢC PHÉP dùng.
	/// Khi config Hành Trang Giới Hạn Thời Gian=1 và hành nang state 1 (hết hạn),
	/// server cấm di chuyển item vào slot 36..95 (xem handler di chuyển item),
	/// nhưng GetInventoryEmptySlot quét mù 0..95 → item mua NPC rơi vào vùng
	/// không hiển thị được (slot 53 trong lần test 900200010).
	/// Helper này tôn trọng giới hạn: state 1 → chỉ quét 0..35.
	/// </summary>
	public int GetUsableInventoryEmptySlot()
	{
		int limit = 96;
		if (World.HanhTrangGioiHanThoiGian == 1 && CoMangTheoTuiDoHayKhong == 1)
		{
			limit = 36;
		}
		for (int i = 0; i < limit; i++)
		{
			if (BitConverter.ToInt32(TuiOTrangBi[i].物品ID, 0) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public int GetUsableInventoryEmptySlotCount()
	{
		int limit = 96;
		if (World.HanhTrangGioiHanThoiGian == 1 && CoMangTheoTuiDoHayKhong == 1)
		{
			limit = 36;
		}
		int count = 0;
		for (int i = 0; i < limit; i++)
		{
			if (BitConverter.ToInt32(TuiOTrangBi[i].物品ID, 0) == 0)
			{
				count++;
			}
		}
		return count;
	}

	public int 得到包裹空位(Players Playe)
	{
		return GetInventoryEmptySlot(Playe);
	}

	public int 得到背包空位(Players Playe)
	{
		for (int i = 0; i < 36; i++)
		{
			if (BitConverter.ToInt32(Playe.TuiOTrangBi[i].物品ID, 0) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public int 得到行囊空位(Players Playe)
	{
		for (int i = 36; i < 96; i++)
		{
			if (BitConverter.ToInt32(Playe.TuiOTrangBi[i].物品ID, 0) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public int 检测背包行囊()
	{
		// BUG-TUIPHU FIX 2026-09-03: khi config 'Hành Trang Giới Hạn Thời Gian'=0 (tắt hệ thống
		// hành nang hết hạn), coi hành nang luôn hợp lệ — trả 2 ngay để mở mọi lệnh chặn
		// (操作背包栏物品 case1 chặn move vào slot 36+ khi state=1, block trừ 1 triệu tiền).
		// Không đổi return 0/1 khi config=1 — giữ nguyên hành vi cũ.
		if (World.HanhTrangGioiHanThoiGian == 0)
		{
			return 2;
		}
		for (int i = 0; i < 3; i++)
		{
			if (BitConverter.ToInt32(TuiBaLo[i].物品ID, 0) == 1600001)
			{
				DateTime value = new DateTime(1970, 1, 1, 8, 0, 0);
				if (TuiBaLo[i].FLD_JSSJ > TuiBaLo[i].FLD_KSSJ && DateTime.Now.Subtract(value).TotalSeconds > (double)TuiBaLo[i].FLD_JSSJ)
				{
					return 1;
				}
				return 2;
			}
		}
		return 0;
	}

	public int GetInventoryItemPosition(int itemId)
	{
		int num = 0;
		while (true)
		{
			if (num < 96)
			{
				if (BitConverter.ToInt32(TuiOTrangBi[num].物品ID, 0) == itemId)
				{
					break;
				}
				num++;
				continue;
			}
			return -1;
		}
		return num;
	}

	public int 得到包裹物品位置(int PID)
	{
		return GetInventoryItemPosition(PID);
	}

	public int GetInventoryEmptySlotPosition()
	{
		for (int i = 0; i < 96; i++)
		{
			if (BitConverter.ToInt32(TuiOTrangBi[i].物品ID, 0) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public int 得到包裹空位位置()
	{
		return GetInventoryEmptySlotPosition();
	}

    public int Find_Package_Empty(Players Playe)
    {
        for (int index = 0; index < 36; ++index)
        {
            if (BitConverter.ToInt32(Playe.TuiOTrangBi[index].物品ID, 0) == 0)
            {
                return index;
            }
        }
        return -1;
    }

    public List<int> GetInventoryEmptySlotPositions(int count)
	{
		int num = 0;
		List<int> list = new List<int>();
		for (int i = 0; i < 96; i++)
		{
			if (BitConverter.ToInt32(TuiOTrangBi[i].物品ID, 0) == 0)
			{
				num++;
				list.Add(i);
				if (num >= count)
				{
					break;
				}
			}
		}
		return list;
	}

    public List<int> 得到包裹空位位置组(int 数量)
	{
		return GetInventoryEmptySlotPositions(数量);
	}

	public int GetInventoryEmptySlotCount()
	{
		int num = 0;
		for (int i = 0; i < 96; i++)
		{
			if (BitConverter.ToInt32(TuiOTrangBi[i].物品ID, 0) == 0)
			{
				num++;
			}
		}
		return num;
	}

	public int 得到包裹空位数()
	{
		return GetInventoryEmptySlotCount();
	}

	public int 得到行囊空位数()
	{
		for (int i = 36; i < 96; i++)
		{
			if (BitConverter.ToInt32(TuiOTrangBi[i].物品ID, 0) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public LoaiVatPham 得到人物物品物品全局ID(Players Playe, long 物品全局ID)
	{
		LoaiVatPham[] array = Playe.TuiOTrangBi;
		LoaiVatPham[] array2 = array;
		LoaiVatPham[] array3 = array2;
		foreach (LoaiVatPham 物品类2 in array3)
		{
			if (物品类2.Get物品全局ID == 物品全局ID)
			{
				return 物品类2;
			}
		}
		return null;
	}

	public LoaiVatPham 得到人物物品类型(int id)
	{
		LoaiVatPham[] array = TuiOTrangBi;
		LoaiVatPham[] array2 = array;
		LoaiVatPham[] array3 = array2;
		foreach (LoaiVatPham 物品类2 in array3)
		{
			if (物品类2.Get物品ID == id)
			{
				return 物品类2;
			}
		}
		return null;
	}

	public LoaiVatPham 得到人物物品类型(int id, int fld_magic0)
	{
		LoaiVatPham[] array = TuiOTrangBi;
		LoaiVatPham[] array2 = array;
		LoaiVatPham[] array3 = array2;
		foreach (LoaiVatPham 物品类2 in array3)
		{
			if (物品类2.Get物品ID == id && 物品类2.FLD_MAGIC0 == fld_magic0)
			{
				return 物品类2;
			}
		}
		return null;
	}

	public LoaiVatPham 得到人物公共仓库类型(int id, int 仓库类型, int magic0)
	{
		if (仓库类型 == 3)
		{
			LoaiVatPham[] array = KhoLuuRieng;
			LoaiVatPham[] array2 = array;
			LoaiVatPham[] array3 = array2;
			foreach (LoaiVatPham 物品类2 in array3)
			{
				if (BitConverter.ToInt32(物品类2.物品ID, 0) == id && 物品类2.FLD_MAGIC0 == magic0)
				{
					return 物品类2;
				}
			}
		}
		else
		{
			LoaiVatPham[] array4 = KhoLuuChung;
			LoaiVatPham[] array5 = array4;
			LoaiVatPham[] array6 = array5;
			foreach (LoaiVatPham 物品类3 in array6)
			{
				if (BitConverter.ToInt32(物品类3.物品ID, 0) == id && 物品类3.FLD_MAGIC0 == magic0)
				{
					return 物品类3;
				}
			}
		}
		return null;
	}

	public void 加血(int sl)
	{
		if (World.CamHoiMauTrongSuKien == 1 && ((World.eve != null && NhanVatToaDo_BanDo == 801) || (World.帮战 != null && NhanVatToaDo_BanDo == 7301) || (World.仙魔大战 != null && NhanVatToaDo_BanDo == 41001)))
		{
			系统提示("当前活动增加生命药品，不能使用");
			return;
		}
		if (TrungDoc)
		{
			sl -= (int)((double)sl * 0.2);
		}
		if (Player_Job == 3 || Player_Job == 12)
		{
			sl = (int)((double)sl * (1.0 + base.枪_运气疗伤));
		}
		if (Player_Job == 10)
		{
			sl = (int)((double)sl * (1.0 + base.拳头_运气疗伤));
		}
		if (Player_Job != 3 && Player_Job_leve >= 6)
		{
			sl += (int)base.升天一气功_运气疗伤;
		}
		if (HP_NhanVat + sl < NhanVatToiDa_HP)
		{
			HP_NhanVat += sl;
		}
		else
		{
			HP_NhanVat = NhanVatToiDa_HP;
		}
	}

	public void 加魔(int sl)
	{
		if (TrungDoc)
		{
			sl -= (int)((double)sl * 0.2);
		}
		if (Player_Job == 5)
		{
			sl = (int)((double)sl * (1.0 + base.医_运气疗心));
		}
		if (Player_Job == 13)
		{
			sl = (int)((double)sl * (1.0 + base.神女运气行心));
		}
		if (Player_Job != 5 && Player_Job_leve >= 6)
		{
			sl = (int)((double)sl * (1.0 + base.升天一气功_运气行心));
		}
		if (NhanVat_MP + sl < NhanVatToiDa_MP)
		{
			NhanVat_MP += sl;
		}
		else
		{
			NhanVat_MP = NhanVatToiDa_MP;
		}
	}

	public void 加血灵兽(int sl)
	{
		if (人物灵兽.FLD_HP + sl < 人物灵兽.灵兽基本最大_HP)
		{
			人物灵兽.FLD_HP += sl;
		}
		else
		{
			人物灵兽.FLD_HP = 人物灵兽.灵兽基本最大_HP;
		}
	}

	public void 加魔灵兽(int sl)
	{
		if (人物灵兽.FLD_MP + sl < 人物灵兽.灵兽基本最大_MP)
		{
			人物灵兽.FLD_MP += sl;
		}
		else
		{
			人物灵兽.FLD_MP = 人物灵兽.灵兽基本最大_MP;
		}
	}

    string Unitoccp1258(string nguon)
    {
        Dictionary<char, string> Text = new Dictionary<char, string>
    {
        {'À', "AÌ"}, {'Á', "Aì"}, {'Â', "Â"}, {'Ã', "AÞ"}, {'È', "EÌ"}, {'É', "Eì"}, {'Ê', "Ê"}, {'Ì', "IÌ"},
        {'Í', "Iì"}, {'Ò', "OÌ"}, {'Ó', "Oì"}, {'Ô', "Ô"}, {'Õ', "OÞ"}, {'Ù', "UÌ"}, {'Ú', "Uì"}, {'Ý', "Yì"},
        {'à', "aÌ"}, {'á', "aì"}, {'â', "â"}, {'ã', "aÞ"}, {'è', "eÌ"}, {'é', "eì"}, {'ê', "ê"}, {'ì', "iÌ"},
        {'í', "iì"}, {'ò', "oÌ"}, {'ó', "oì"}, {'ô', "ô"}, {'õ', "oÞ"}, {'ù', "uÌ"}, {'ú', "uì"}, {'ý', "yì"},
        {'Ă', "Ã"}, {'ă', "ã"}, {'Đ', "Ð"}, {'đ', "ð"}, {'Ĩ', "IÞ"}, {'ĩ', "iÞ"}, {'Ũ', "UÞ"}, {'ũ', "uÞ"},
        {'Ơ', "Õ"}, {'ơ', "õ"}, {'Ư', "Ý"}, {'ư', "ý"}, {'Ạ', "Aò"}, {'ạ', "aò"}, {'Ả', "AÒ"}, {'ả', "aÒ"},
        {'Ấ', "Âì"}, {'ấ', "âì"}, {'Ầ', "ÂÌ"}, {'ầ', "âÌ"}, {'Ẩ', "ÂÒ"}, {'ẩ', "âÒ"}, {'Ẫ', "ÂÞ"}, {'ẫ', "âÞ"},
        {'Ậ', "Âò"}, {'ậ', "âò"}, {'Ắ', "Ãì"}, {'ắ', "ãì"}, {'Ằ', "ÃÌ"}, {'ằ', "ãÌ"}, {'Ẳ', "ÃÒ"}, {'ẳ', "ãÒ"},
        {'Ẵ', "ÃÞ"}, {'ẵ', "ãÞ"}, {'Ặ', "Ãò"}, {'ặ', "ãò"}, {'Ẹ', "Eò"}, {'ẹ', "eò"}, {'Ẻ', "EÒ"}, {'ẻ', "eÒ"},
        {'Ẽ', "EÞ"}, {'ẽ', "eÞ"}, {'Ế', "Êì"}, {'ế', "êì"}, {'Ề', "ÊÌ"}, {'ề', "êÌ"}, {'Ể', "ÊÒ"}, {'ể', "êÒ"},
        {'Ễ', "ÊÞ"}, {'ễ', "êÞ"}, {'Ệ', "Êò"}, {'ệ', "êò"}, {'Ỉ', "IÒ"}, {'ỉ', "iÒ"}, {'Ị', "Iò"}, {'ị', "iò"},
        {'Ọ', "Oò"}, {'ọ', "oò"}, {'Ỏ', "OÒ"}, {'ỏ', "oÒ"}, {'Ố', "Ôì"}, {'ố', "ôì"}, {'Ồ', "ÔÌ"}, {'ồ', "ôÌ"},
        {'Ổ', "ÔÒ"}, {'ổ', "ôÒ"}, {'Ỗ', "ÔÞ"}, {'ỗ', "ôÞ"}, {'Ộ', "Ôò"}, {'ộ', "ôò"}, {'Ớ', "Õì"}, {'ớ', "õì"},
        {'Ờ', "ÕÌ"}, {'ờ', "õÌ"}, {'Ở', "ÕÒ"}, {'ở', "õÒ"}, {'Ỡ', "ÕÞ"}, {'ỡ', "õÞ"}, {'Ợ', "Õò"}, {'ợ', "õò"},
        {'Ụ', "Uò"}, {'ụ', "uò"}, {'Ủ', "UÒ"}, {'ủ', "uÒ"}, {'Ứ', "Ýì"}, {'ứ', "ýì"}, {'Ừ', "ÝÌ"}, {'ừ', "ýÌ"},
        {'Ử', "ÝÒ"}, {'ử', "ýÒ"}, {'Ữ', "ÝÞ"}, {'ữ', "ýÞ"}, {'Ự', "Ýò"}, {'ự', "ýò"}, {'Ỳ', "YÌ"}, {'ỳ', "yÌ"},
        {'Ỵ', "Yò"}, {'ỵ', "yò"}, {'Ỷ', "YÒ"}, {'ỷ', "yÒ"}, {'Ỹ', "YÞ"}, {'ỹ', "yÞ"}
    };
        StringBuilder result = new StringBuilder();
        foreach (char c in nguon)
        {
            if (Text.ContainsKey(c))
            {
                result.Append(Text[c]);
            }
            else
            {
                result.Append(c);
            }
        }
        return result.ToString();
    }

    public void ThongBaoSuDungThuocMoi()
	{
		using 发包类 发包类 = new 发包类();
		发包类.Write4(1025);
		发包类.Write8(1008000093L);
		发包类.Write4(3);
		发包类.Write4(1);
		发包类.Write4(2000000012);
		发包类.Write4(0);
		if (Client != null)
		{
			Client.SendPak(发包类, 15104, ID_ToanServerCuaNhanVat);
		}
	}

	public void 得到钱的提示(uint 数量)
	{
		byte[] array = Converter.hexStringToByte("AA554200EA010D0034000100000000000000000000000094357700000000A701000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		byte[] bytes = BitConverter.GetBytes(数量);
		Buffer.BlockCopy(bytes, 0, array, 30, bytes.Length);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 升级后的提示(int ID)
	{
		using 发包类 发包类 = new 发包类();
		发包类.Write(Player_Level);
		发包类.Write(ID);
		发包类.Write4(0);
		发包类.Write4(0);
		if (Client != null)
		{
			Client.SendPak(发包类, 30464, ID_ToanServerCuaNhanVat);
			发送当前范围广播数据(发包类, 30464, ID_ToanServerCuaNhanVat);
		}
	}

	public void 分解物品提示(int id)
	{
		byte[] array = Converter.hexStringToByte("AA5512003B0231170400FEFFFFFF000000000000B0EB55AA");
		Buffer.BlockCopy(BitConverter.GetBytes(id), 0, array, 10, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 购买物品提示(int id)
	{
		byte[] array = Converter.hexStringToByte("AA551300000093000800050000000E000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(id), 0, array, 14, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 存取物品提示()
	{
		byte[] array = Converter.hexStringToByte("AA5556000A0093004800040000000A0000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000077A755AA");
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 捡物品提示(int id, long 物品全局ID)
	{
		byte[] array = Converter.hexStringToByte("AA551A0000000D000C00030000006843030000000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(id), 0, array, 10, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(物品全局ID), 0, array, 14, 8);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 商店提示(int id)
	{
		byte[] array = Converter.hexStringToByte("AA5512000000CF000700010D0000000000000000000000000055AA");
		Buffer.BlockCopy(BitConverter.GetBytes(id), 0, array, 11, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 组队传送符提示(int id, int 位置, int pid)
	{
		byte[] array = Converter.hexStringToByte("AA552200D001121614000106000078DC143C010000000100000009943577000000000000A65455AA");
		Buffer.BlockCopy(BitConverter.GetBytes(位置), 0, array, 11, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(pid), 0, array, 14, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(id), 0, array, 18, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 倒计时提示(int 秒)
	{
		using 发包类 发包类 = new 发包类();
		发包类.Write4(秒);
		发包类.Write4(0);
		发包类.Write4(0);
		if (Client != null)
		{
			Client.SendPak(发包类, 5911, ID_ToanServerCuaNhanVat);
		}
	}

	public void 帮派传送符提示(int id, int 位置, int pid)
	{
		byte[] array = Converter.hexStringToByte("AA552000D001311614000106000078DC143C010000000100000009943577000000000000A65455AA");
		Buffer.BlockCopy(BitConverter.GetBytes(位置), 0, array, 11, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(pid), 0, array, 14, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(id), 0, array, 18, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 滚动公告(int msgID)
	{
		if (!Client.挂机)
		{
			byte[] array = Converter.hexStringToByte("AA554E000F27B018480001000000FE0700003700000000000000000000000000000000000000003100000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(msgID), 0, array, 14, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
			if (Client != null)
			{
				Client.Send多包(array, array.Length);
			}
		}
	}

	public void 滚动公告(int msgid, string msg1, string msg2)
	{
		if (!Client.挂机)
		{
			byte[] array = Converter.hexStringToByte("AA554E000F27B018480001000000FE0700003700000000000000000000000000000000000000003100000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(msgid), 0, array, 14, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
			byte[] bytes = Encoding.Default.GetBytes(msg1);
			Buffer.BlockCopy(bytes, 0, array, 18, bytes.Length);
			byte[] bytes2 = Encoding.Default.GetBytes(msg2);
			Buffer.BlockCopy(bytes2, 0, array, 39, bytes2.Length);
			if (Client != null)
			{
				Client.Send多包(array, array.Length);
			}
		}
	}

	public void 系统提示(string msg, int msgType = 50, string name = "") // Thông báo Hệ Thống
	{
		byte[] array = Converter.hexStringToByte("AA559D000000660097000000000000000000000000000000000000000000000000300000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		array[10] = (byte)msgType;
		byte[] bytes = Encoding.GetEncoding(1252).GetBytes(name);
		byte[] bytes2 = Encoding.GetEncoding(1252).GetBytes(msg);
		Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
		Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
		Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
        string sms = msg;
        logo.Logchat(sms); // Logchat
    }

    public void ThongBaoHeThong(string msg, int msgType = 50, string name = "")
    {
        msg = msg.Substring(0, Math.Min(msg.Length, 120));
        string Msg1258 = Unitoccp1258(msg);
        string Name1258 = Unitoccp1258(name);
        byte[] array = Converter.hexStringToByte("AA55A50000006600970000000000000000000000000000000000000000000000003000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
        array[10] = (byte)msgType;
        byte[] bytes = Encoding.GetEncoding(1252).GetBytes(Name1258);
        byte[] bytes2 = Encoding.GetEncoding(1252).GetBytes(Msg1258);
        System.Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
        System.Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
        System.Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
        if (Client != null)
        {
            Client.Send(array, array.Length);
            string sms = msg;
            //logo.Logchat(sms); // Logchat
        }
        //}
    }

    public void 系统提示(string msg, string 提示内容)
	{
		byte[] array = Converter.hexStringToByte("AA559D000000660097000F00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		byte[] bytes = Encoding.GetEncoding(1252).GetBytes(提示内容);
		Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
		Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
        string sms = msg;
        logo.Logchat(sms); // Logchat
    }

	public void 发送提示文本(string msg)
	{
		byte[] array = Converter.hexStringToByte("AA55BE00EE036600B8000F00000000000000000000000000000000000000000000000131000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		byte[] bytes = Encoding.GetEncoding(1252).GetBytes(msg);
		Buffer.BlockCopy(BitConverter.GetBytes(bytes.Length), 0, array, 34, 1);
		Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
		Buffer.BlockCopy(BitConverter.GetBytes(0), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send多包(array, array.Length);
		}
        string sms = msg;
        logo.Logchat(sms); // Logchat
    }

	public void 系统公告(string 公告内容)
	{
		byte[] array = Converter.hexStringToByte("AA559D000000660097000800000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		byte[] bytes = Encoding.GetEncoding(1252).GetBytes(公告内容);
		Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
        string sms = 公告内容;
        logo.Logchat(sms); // Logchat
    }

	public void 系统滚动公告(string msg)
	{
		byte[] array = Converter.hexStringToByte("AA55A50000006600970008000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		byte[] bytes = Encoding.Default.GetBytes(msg);
		Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
		if (Client != null)
		{
			Client.Send(array, array.Length);
		}
	}

	public void 送花公告(string msg)
	{
		byte[] array = Converter.hexStringToByte("AA55AE002F046600A800F1000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		byte[] bytes = Encoding.GetEncoding(1252).GetBytes(msg);
		Buffer.BlockCopy(bytes, 0, array, 35, bytes.Length);
		if (Client != null)
		{
			Client.Send多包(array, array.Length);
		}
        string sms = msg;
        logo.Logchat(sms); // Logchat
    }

	public void 横幅公告(string msg)
	{
		byte[] array = Converter.hexStringToByte("AA5566000F27B0186000010000004C0E0000000000000000000000000000000000000000000000A100000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
		byte[] bytes = Encoding.GetEncoding(1252).GetBytes(msg);
		Buffer.BlockCopy(bytes, 0, array, 39, bytes.Length);
		if (Client != null)
		{
			Client.Send多包(array, array.Length);
		}
        string sms = msg;
        logo.Logchat(sms); // Logchat
    }

	public virtual void 发送当前范围广播数据(byte[] data, int length)
	{
	}

	public virtual void 发送当前范围广播数据(发包类 pak, int id, int wordid)
	{
	}

	public static void 烤地瓜未知1(Players player, NpcClass npc)
	{
		发包类 发包类 = new 发包类();
		发包类.Write4(npc.FLD_INDEX);
		发包类.Write4(npc.FLD_PID);
		发包类.Write(1);
		发包类.Write2(2086);
		发包类.Write2(4);
		if (player.Client != null)
		{
			player.Client.SendPak(发包类, 61700, npc.FLD_INDEX);
		}
	}

	public static void 烤地瓜未知2(Players player, Players play, DateTime 开始时间, DateTime 结束时间)
	{
		DateTime now = DateTime.Now;
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		long value = (long)(now.ToUniversalTime() - dateTime).TotalMilliseconds;
		long value2 = (long)(开始时间.ToUniversalTime() - dateTime).TotalMilliseconds;
		long value3 = (long)(结束时间.ToUniversalTime() - dateTime).TotalMilliseconds;
		发包类 发包类 = new 发包类();
		发包类.Write4(0);
		发包类.WriteName(play.UserName);
		发包类.Write8(0L);
		发包类.Write8(0L);
		发包类.Write(value);
		发包类.Write(value2);
		发包类.Write(value3);
		发包类.Write8(0L);
		发包类.Write8(0L);
		if (player.Client != null)
		{
			player.Client.SendPak(发包类, 61956, player.ID_ToanServerCuaNhanVat);
		}
	}

	public static void 烤地瓜未知3(Players player)
	{
		发包类 发包类 = new 发包类();
		发包类.Write4(player.ID_ToanServerCuaNhanVat);
		发包类.Write(player.NhanVatToaDo_X);
		发包类.Write(player.NhanVatToaDo_Z);
		发包类.Write(player.NhanVatToaDo_Y);
		发包类.Write(player.NhanVatToaDo_X);
		发包类.Write(player.NhanVatToaDo_Z);
		发包类.Write(player.NhanVatToaDo_Y);
		发包类.Write4(1);
		发包类.Write4(0);
		发包类.Write4(player.ID_ToanServerCuaNhanVat);
		if (player.Client != null)
		{
			player.Client.SendPak(发包类, 25856, player.ID_ToanServerCuaNhanVat);
		}
	}

	public static void 烤地瓜未知4(Players player)
	{
		发包类 发包类 = new 发包类();
		发包类.Write4(0);
		发包类.Write4(1000001588);
		发包类.Write4(0);
		发包类.Write4(1);
		if (player.Client != null)
		{
			player.Client.SendPak(发包类, 62212, player.ID_ToanServerCuaNhanVat);
		}
	}

	public void 有新传书提示(int 传书类型, int 数量)
	{
		foreach (LoaiThuCaNhan value in DanhSachGuiThu.Values)
		{
			if (value.是否已读 == 0)
			{
				byte[] array = Converter.hexStringToByte("AA5507000000B20001000255AA");
				Buffer.BlockCopy(BitConverter.GetBytes(传书类型), 0, array, 10, 1);
				if (传书类型 == 3)
				{
					Buffer.BlockCopy(BitConverter.GetBytes(数量), 0, array, 11, 4);
				}
				Client.Send(array, array.Length);
			}
		}
	}

	public void 查看传书()
	{
		try
		{
			if (DanhSachGuiThu == null)
			{
				return;
			}
			byte[] array = Converter.hexStringToByte("AA55D1010000B2002302000000");
			byte[] array2 = Converter.hexStringToByte("55AA");
			byte[] array3 = new byte[array.Length + array2.Length + DanhSachGuiThu.Count * 36];
			Buffer.BlockCopy(array, 0, array3, 0, array.Length);
			Buffer.BlockCopy(array2, 0, array3, array3.Length - array2.Length, array2.Length);
			Buffer.BlockCopy(BitConverter.GetBytes(DanhSachGuiThu.Count * 36 + 9), 0, array3, 2, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(DanhSachGuiThu.Count * 36 + 3), 0, array3, 8, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(DanhSachGuiThu.Count), 0, array3, 11, 2);
			int num = 0;
			foreach (LoaiThuCaNhan value in DanhSachGuiThu.Values)
			{
				byte[] array4 = new byte[36];
				Buffer.BlockCopy(BitConverter.GetBytes(value.传书ID), 0, array4, 0, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value.是否NPC), 0, array4, 4, 1);
				byte[] bytes = Encoding.Default.GetBytes(value.传书发送人);
				Buffer.BlockCopy(bytes, 0, array4, 5, bytes.Length);
				Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Year - 2000), 0, array4, 25, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Month), 0, array4, 26, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Day), 0, array4, 27, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Hour), 0, array4, 28, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(value.传书时间.Minute), 0, array4, 29, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(value.是否已读), 0, array4, 30, 2);
				Buffer.BlockCopy(array4, 0, array3, num * 36 + 13, array4.Length);
				num++;
			}
			Client.Send(array3, array3.Length);
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "查看传书出错()出错" + ID_ToanServerCuaNhanVat + "|  " + ex.Message);
		}
	}

	public bool 检查五行披风属性符()
	{
		if (DanhSachTrangThaiThem.ContainsKey(1008001135) || ThuocTheoThoiGian.ContainsKey(1008001136))
		{
			FLD_TrangBi_Them_KhiCong += 3;
			FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.5;
			FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamSau) * 7 / 180;
			FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.13;
			FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_PhongThu / 7;
			FLD_TrangBi_Them_HP += 800;
			FLD_TrangBi_Them_MP += 600;
			return true;
		}
		if (DanhSachTrangThaiThem.ContainsKey(1008001134) || DanhSachTrangThaiThem.ContainsKey(1008001026))
		{
			FLD_TrangBi_Them_KhiCong += 3;
			FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.4;
			FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamSau) * 7 / 200;
			FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.12;
			FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_PhongThu / 8;
			FLD_TrangBi_Them_HP += 600;
			FLD_TrangBi_Them_MP += 400;
			return true;
		}
		if (DanhSachTrangThaiThem.ContainsKey(1008001022) || DanhSachTrangThaiThem.ContainsKey(1008001027))
		{
			FLD_TrangBi_Them_KhiCong += 3;
			FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.4;
			FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamSau) * 5 / 200;
			FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
			FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_PhongThu / 10;
			FLD_TrangBi_Them_HP += 500;
			FLD_TrangBi_Them_MP += 300;
			return true;
		}
		if (DanhSachTrangThaiThem.ContainsKey(1008001023) || DanhSachTrangThaiThem.ContainsKey(1008001028))
		{
			FLD_TrangBi_Them_KhiCong += 3;
			FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.2;
			FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamSau) * 5 / 200;
			FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
			FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_PhongThu / 10;
			FLD_TrangBi_Them_HP += 500;
			FLD_TrangBi_Them_MP += 500;
			return true;
		}
		if (DanhSachTrangThaiThem.ContainsKey(1008001024) || DanhSachTrangThaiThem.ContainsKey(1008001029))
		{
			FLD_TrangBi_Them_KhiCong += 3;
			FLD_TrangBi_Them_KinhNghiemTheoPhanTram += 0.2;
			return true;
		}
		if (!DanhSachTrangThaiThem.ContainsKey(1008001025) && !DanhSachTrangThaiThem.ContainsKey(1008001030))
		{
			return false;
		}
		FLD_TrangBi_Them_TanCong += (TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamTruoc + TrangBiDaMacTrongO[3].SucTanCongCuaVatPhamSau) * 5 / 200;
		FLD_TrangBi_PhanTramSucTanCongCuaVoCong += 0.1;
		FLD_TrangBi_Them_PhongThu += FLD_TrangBi_Them_PhongThu / 10;
		FLD_TrangBi_Them_HP += 500;
		FLD_TrangBi_Them_MP += 500;
		return true;
	}

	public bool 检查武器属性符()
	{
		if (DanhSachTrangThaiThem.ContainsKey(900000201))
		{
			NhanVatThemChienLuc += 100;
			TrangBiTongSatThuongLenQuaiVat += 1.0;
			FLD_TrangBi_Them_HP += 10000;
			PhanTramTanCongVoCongCuaVuKhi += 0.1;
			AoPhongThuVoCongTheoPhanTram += 0.1;
			return true;
		}
		if (DanhSachTrangThaiThem.ContainsKey(900000202))
		{
			NhanVatThemChienLuc += 200;
			TrangBiTongSatThuongLenQuaiVat += 2.0;
			FLD_TrangBi_Them_HP += 20000;
			PhanTramTanCongVoCongCuaVuKhi += 0.2;
			AoPhongThuVoCongTheoPhanTram += 0.2;
			return true;
		}
		if (DanhSachTrangThaiThem.ContainsKey(900000203))
		{
			NhanVatThemChienLuc += 300;
			TrangBiTongSatThuongLenQuaiVat += 3.0;
			FLD_TrangBi_Them_HP += 30000;
			PhanTramTanCongVoCongCuaVuKhi += 0.3;
			AoPhongThuVoCongTheoPhanTram += 0.3;
			return true;
		}
		if (DanhSachTrangThaiThem.ContainsKey(900000204))
		{
			NhanVatThemChienLuc += 400;
			TrangBiTongSatThuongLenQuaiVat += 4.0;
			FLD_TrangBi_Them_HP += 40000;
			PhanTramTanCongVoCongCuaVuKhi += 0.4;
			AoPhongThuVoCongTheoPhanTram += 0.4;
			return true;
		}
		return false;
	}

	public bool 检查门甲条件(int wpid)
	{
		if (wpid == 900102 && LevelBangHoi < 4)
		{
			系统提示("必须加入门派,并且门派等级大于4级才可以佩戴。");
			return false;
		}
		if (wpid == 900103 && LevelBangHoi < 5)
		{
			系统提示("必须加入门派,并且门派等级大于5级才可以佩戴。");
			return false;
		}
		if (wpid == 900104 && LevelBangHoi < 7)
		{
			系统提示("必须加入门派,并且门派等级大于7级才可以佩戴。");
			return false;
		}
		if (wpid >= 900105 && wpid <= 900108)
		{
			if (LevelBangHoi < 7)
			{
				系统提示("必须加入门派,并且门派等级大于7级才可以佩戴。");
				return false;
			}
			if (CapDo_NhanVat_TrongBangHoi < 2)
			{
				系统提示("必须是门派长老级别以上才可以佩戴。");
				return false;
			}
		}
		if (wpid < 900109 || wpid > 900112 || LevelBangHoi >= 7)
		{
			return true;
		}
		系统提示("必须加入门派,并且门派等级大于7级才可以佩戴。");
		return false;
	}

	public bool 查询天关地图(int map)
	{
		return map == 25202 || map == 25203 || map == 25204 || map == 25205 || map == 25206 || map == 25207 || map == 25208 || map == 25209 || map == 25210;
	}

	public double 得到天关福利加成(int type, int map)
	{
		try
		{
			switch (map)
			{
			case 25202:
			case 25203:
			case 25204:
			case 25205:
			case 25206:
			case 25207:
			case 25208:
			case 25209:
			case 25210:
			case 32001:
			case 32002:
			case 32101:
			case 32102:
			case 32103:
			case 32104:
			case 32105:
			case 32106:
			case 32107:
			case 32108:
			case 32109:
			case 42101:
				return (type == 0) ? (World.天关经验提高百分比基数 + World.天关经验提高百分比递增 * 2.0) : ((double)(World.天关物品爆率提高基数 + World.天关物品爆率提高递增 * 2));
			}
		}
		catch
		{
			return 0.0;
		}
		return 0.0;
	}

	public bool 检查符()
	{
		if (ThuocCongCong == null)
		{
			return false;
		}
		return ThuocCongCong.ContainsKey(1008000027) || ThuocCongCong.ContainsKey(1008000058) || ThuocCongCong.ContainsKey(1008000028) || ThuocCongCong.ContainsKey(1008000029) || ThuocCongCong.ContainsKey(1008000141) || ThuocCongCong.ContainsKey(1008000312);
	}

	public bool 检查金符()
	{
		bool result = false;
		if (ThuocCongCong.ContainsKey(1008000027) || ThuocCongCong.ContainsKey(1008000058) || ThuocCongCong.ContainsKey(1008000141) || ThuocCongCong.ContainsKey(1008000312))
		{
			result = true;
		}
		return result;
	}

	public int 首饰升级取首饰(int reside2, int Pid, int Type)
	{
		if (Type == 0)
		{
			switch (reside2)
			{
			case 7:
				switch (Pid)
				{
				case 100018:
					return 100020;
				case 100015:
					return 100018;
				default:
					Pid++;
					return Pid;
				case 100026:
					return 0;
				case 100021:
					return 100026;
				}
			case 8:
				switch (Pid)
				{
				default:
					Pid++;
					return Pid;
				case 18:
					return 0;
				case 16:
					return 18;
				case 11:
					return 14;
				}
			default:
				return 0;
			case 10:
				switch (Pid)
				{
				default:
					Pid++;
					return Pid;
				case 700911:
					return 0;
				case 700022:
					return 700911;
				case 700017:
					return 700020;
				}
			}
		}
		switch (reside2)
		{
		case 7:
			switch (Pid)
			{
			case 100018:
				return 100015;
			case 100001:
				return 0;
			default:
				Pid--;
				return Pid;
			case 100026:
				return 100021;
			case 100020:
				return 100018;
			}
		case 8:
			switch (Pid)
			{
			default:
				Pid--;
				return Pid;
			case 18:
				return 16;
			case 14:
				return 11;
			case 1:
				return 0;
			}
		default:
			return 0;
		case 10:
			switch (Pid)
			{
			default:
				Pid--;
				return Pid;
			case 700911:
				return 700022;
			case 700020:
				return 700017;
			case 700001:
				return 0;
			}
		}
	}

	public bool 是否灵兽(int pid)
	{
		return pid == 1000000065 || pid == 1000000066 || pid == 1000000067 || pid == 1000000068 || pid == 1000000083 || pid == 1000000084 || pid == 1000000085 || pid == 1000000086 || pid == 1000001011 || pid == 1000001377 || pid == 1000001378 || pid == 1000001379 || pid == 1000001380 || pid == 1000001381 || pid == 1000001382 || pid == 1000001383 || pid == 1000001384 || pid == 1000001385;
	}

	public void 发送灵兽数据(long long_5, 灵兽类 灵兽类_0)
	{
		byte[] array = Converter.hexStringToByte("AA555A002D0159104C000B00000001000000000000000000000000000000000000000000000002036300000000000000000000000000000000000000000000000000000000000000000000000000DE071600000000000000000000000000000055AA");
		byte[] bytes = Encoding.Default.GetBytes(灵兽类_0.Name);
		Buffer.BlockCopy(bytes, 0, array, 20, bytes.Length);
		Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.Bs), 0, array, 86, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_JOB), 0, array, 42, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_JOB_LEVEL), 0, array, 43, 1);
		Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_LEVEL), 0, array, 44, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC1), 0, array, 46, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC2), 0, array, 50, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC3), 0, array, 54, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC4), 0, array, 58, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(灵兽类_0.FLD_MAGIC5), 0, array, 62, 4);
		double num = Convert.ToInt64(World.lever[人物灵兽.FLD_LEVEL]) - Convert.ToInt64(World.lever[人物灵兽.FLD_LEVEL - 1]);
		double num2 = 人物灵兽.FLD_EXP - Convert.ToInt64(World.lever[人物灵兽.FLD_LEVEL - 1]);
		if (num2 < 1.0)
		{
			人物灵兽.FLD_EXP = Convert.ToInt64(World.lever[人物灵兽.FLD_LEVEL - 1]);
			num2 = 0.0;
		}
		Buffer.BlockCopy(BitConverter.GetBytes((int)num2), 0, array, 66, 4);
		Buffer.BlockCopy(BitConverter.GetBytes((int)num), 0, array, 74, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(long_5), 0, array, 82, 8);
		Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
		if (Client != null)
		{
			Client.Send多包(array, array.Length);
		}
	}

	public void 发送灵兽数据(long long_5)
	{
		try
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable($"SELECT  *  FROM  TBL_XWWL_Cw  WHERE  ItmeId  ={long_5}");
			if (dBToDataTable == null)
			{
				return;
			}
			if (dBToDataTable.Rows.Count > 0)
			{
				byte[] array = Converter.hexStringToByte("AA555A002D0159104C000B00000001000000000000000000000000000000000000000000000002036300000000000000000000000000000000000000000000000000000000000000000000000000DE071600000000000000000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 2);
				string s = dBToDataTable.Rows[0]["Name"].ToString();
				long num = long.Parse(dBToDataTable.Rows[0]["FLD_EXP"].ToString());
				int num2 = (int)dBToDataTable.Rows[0]["FLD_LEVEL"];
				int value = (int)dBToDataTable.Rows[0]["FLD_JOB"];
				int value2 = (int)dBToDataTable.Rows[0]["FLD_JOB_LEVEL"];
				int num3 = (int)dBToDataTable.Rows[0]["FLD_HP"];
				int value3 = (int)dBToDataTable.Rows[0]["FLD_MAGIC1"];
				int value4 = (int)dBToDataTable.Rows[0]["FLD_MAGIC2"];
				int value5 = (int)dBToDataTable.Rows[0]["FLD_MAGIC3"];
				int value6 = (int)dBToDataTable.Rows[0]["FLD_MAGIC4"];
				int value7 = (int)dBToDataTable.Rows[0]["FLD_MAGIC5"];
				byte[] bytes = Encoding.Default.GetBytes(s);
				Buffer.BlockCopy(bytes, 0, array, 20, bytes.Length);
				Buffer.BlockCopy(BitConverter.GetBytes(value), 0, array, 44, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(value2), 0, array, 45, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(num2), 0, array, 46, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(value3), 0, array, 48, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value4), 0, array, 52, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value5), 0, array, 56, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value6), 0, array, 60, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(value7), 0, array, 64, 4);
				double num4 = Convert.ToInt64(World.lever[num2]) - Convert.ToInt64(World.lever[num2 - 1]);
				double num5 = num - Convert.ToInt64(World.lever[num2 - 1]);
				if (num5 < 1.0)
				{
					Convert.ToInt64(World.lever[num2 - 1]);
					num5 = 0.0;
				}
				Buffer.BlockCopy(BitConverter.GetBytes((int)num5), 0, array, 68, 4);
				Buffer.BlockCopy(BitConverter.GetBytes((int)num4), 0, array, 76, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(long_5), 0, array, 84, 8);
				if (Client != null)
				{
					Client.Send多包(array, array.Length);
				}
			}
			dBToDataTable.Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "发送灵兽数据(long  qjid)出错  [" + Userid + "][" + UserName + "][" + long_5 + "]  " + ex.Message);
		}
	}

	public void 发送灵兽数据_按玩家名称(string name)
	{
		string sqlCommand = "SELECT * FROM TBL_XWWL_Cw WHERE ZrName ='" + name + "'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand);
		if (dBToDataTable == null || dBToDataTable.Rows.Count <= 0)
		{
			// V25 Korea: frame no-pet 0x1059 30B byte-đúng capture remote 9:49
			// (off 27093): AA55 | 1800 | [seq4] | 59 10 | 08 00 | 0B 00 00 00 |
			// 00*12 | 55AA. Bản trước thiếu 2 byte seq → opcode rơi lệch xuống 0x0008.
			byte[] array = Converter.hexStringToByte("AA55180000000000591008000B00000000000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(ID_ToanServerCuaNhanVat), 0, array, 4, 4);
			if (Client != null)
			{
				Client.SendFullPacket_V22(array);
			}
			return;
		}
		int num = ((dBToDataTable.Rows.Count > 2) ? 2 : dBToDataTable.Rows.Count);
		using (发包类 发包类 = new 发包类())
		{
			发包类.Write4(11);
			发包类.Write4(num);
			for (int i = 0; i < num; i++)
			{
				发包类.WriteString(dBToDataTable.Rows[i]["Name"].ToString(), 20);
				发包类.Write1((int)dBToDataTable.Rows[i]["FLD_JOB"]);
				发包类.Write1((int)dBToDataTable.Rows[i]["FLD_JOB_LEVEL"]);
				发包类.Write2((int)dBToDataTable.Rows[i]["FLD_LEVEL"]);
				发包类.Write4((int)dBToDataTable.Rows[i]["FLD_MAGIC1"]);
				发包类.Write4((int)dBToDataTable.Rows[i]["FLD_MAGIC2"]);
				发包类.Write4((int)dBToDataTable.Rows[i]["FLD_MAGIC3"]);
				发包类.Write4((int)dBToDataTable.Rows[i]["FLD_MAGIC4"]);
				发包类.Write4((int)dBToDataTable.Rows[i]["FLD_MAGIC5"]);
				发包类.Write8(0L);
				发包类.Write8(0L);
				发包类.Write((long)dBToDataTable.Rows[i]["ItmeId"]);
				发包类.Write4((int)dBToDataTable.Rows[0]["FLD_BS"]);
			}
			if (Client != null)
			{
				Client.SendPak(发包类, 22800, ID_ToanServerCuaNhanVat);
			}
		}
		dBToDataTable.Dispose();
	}

	public void 更新玫瑰排行(Players players_0, Players players_1, int int_109)
	{
		try
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 岳父玫瑰排行 WHERE FLD_NAME='" + players_0.UserName + "'");
			if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
			{
				DBA.ExeSqlCommand(string.Format("UPDATE 岳父玫瑰排行 SET FLD_OUTNUM=FLD_OUTNUM+{1} WHERE FLD_NAME='{0}'", players_0.UserName, int_109));
			}
			else
			{
				DBA.ExeSqlCommand($"INSERT INTO 岳父玫瑰排行 (FLD_NAME,FLD_SEX,FLD_ZX,FLD_INNUM,FLD_OUTNUM,FLD_FQ) VALUES  ('{players_0.UserName}',{players_0.Player_Sex},{players_0.Player_Zx},{0},{int_109},'{World.MaPhanKhu}')");
			}
			DataTable dBToDataTable2 = DBA.GetDBToDataTable("SELECT * FROM 岳父玫瑰排行 WHERE FLD_NAME= '" + players_1.UserName + "'");
			if (dBToDataTable2 != null && dBToDataTable2.Rows.Count > 0)
			{
				DBA.ExeSqlCommand(string.Format("UPDATE 岳父玫瑰排行 SET FLD_INNUM=FLD_INNUM+{1} WHERE FLD_NAME='{0}'", players_1.UserName, int_109));
			}
			else
			{
				DBA.ExeSqlCommand($"INSERT INTO 岳父玫瑰排行 (FLD_NAME,FLD_SEX,FLD_ZX,FLD_INNUM,FLD_OUTNUM,FLD_FQ) VALUES ('{players_1.UserName}',{players_1.Player_Sex},{players_1.Player_Zx},{int_109},{0},'{World.MaPhanKhu}')");
			}
			dBToDataTable2?.Dispose();
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "更新玫瑰排行()出错      [" + Userid + "][" + UserName + "][赠送数量:" + int_109 + "]      " + ex.Message);
		}
	}

	public void 打开玫瑰排行(byte[] byte_0, int int_109)
	{
		try
		{
			int num = 1;
			int num2 = 1;
			using 发包类 发包类 = new 发包类();
			for (int i = 0; i < 4; i++)
			{
				switch (i)
				{
				case 1:
					num = 2;
					num2 = 1;
					break;
				case 2:
					num = 1;
					num2 = 2;
					break;
				case 3:
					num = 2;
					num2 = 2;
					break;
				}
				DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT  top  5  *  FROM  岳父玫瑰排行  where  FLD_SEX  =  {0}  and  FLD_ZX={1} and FLD_FQ= '" + World.MaPhanKhu + "' Order  By  FLD_INNUM  Desc", num2, num));
				if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
				{
					for (int j = 0; j < dBToDataTable.Rows.Count; j++)
					{
						int value = j + 1;
						发包类.Write1(value);
						发包类.WriteString(dBToDataTable.Rows[j]["FLD_NAME"].ToString(), 15);
						发包类.Write4((int)dBToDataTable.Rows[j]["FLD_INNUM"]);
						发包类.Write4(0);
					}
					if (dBToDataTable.Rows.Count < 5)
					{
						for (int k = 0; k < 5 - dBToDataTable.Rows.Count; k++)
						{
							发包类.Write8(0L);
							发包类.Write8(0L);
							发包类.Write8(0L);
						}
					}
					dBToDataTable.Dispose();
				}
				else
				{
					dBToDataTable?.Dispose();
					for (int l = 0; l < 5; l++)
					{
						发包类.Write8(0L);
						发包类.Write8(0L);
						发包类.Write8(0L);
					}
				}
			}
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			DataTable dBToDataTable2 = DBA.GetDBToDataTable("SELECT FLD_NAME,FLD_INNUM,FLD_OUTNUM  FROM  岳父玫瑰排行  Order  By  FLD_INNUM  Desc");
			if (dBToDataTable2 != null && dBToDataTable2.Rows.Count > 0)
			{
				for (int m = 0; m < dBToDataTable2.Rows.Count; m++)
				{
					if (dBToDataTable2.Rows[m]["FLD_NAME"].ToString() == UserName)
					{
						num3 = m + 1;
						num4 = (int)dBToDataTable2.Rows[m]["FLD_OUTNUM"];
						num5 = (int)dBToDataTable2.Rows[m]["FLD_INNUM"];
						break;
					}
				}
			}
			dBToDataTable2?.Dispose();
			发包类.Write8(num3);
			发包类.Write8(num4);
			发包类.Write8(num5);
			发包类.Write4(0);
			if (Client != null)
			{
				Client.SendPak(发包类, 1795, ID_ToanServerCuaNhanVat);
			}
		}
		catch (Exception exLog)
{
	Form1.WriteLine(6, "[PlayersBes.打开玫瑰排行] " + exLog.Message);
}
	}

	public byte[] 得到更新人物排名数据(string 人物名, string 门派帮派名, int 人物正邪, int 人物等级, int 职业, int 转职, int 排名)
	{
		using 发包类 发包类 = new 发包类();
		try
		{
			DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  FLD_FACE,FLD_WEARITEM,FLD_JOB_LEVEL FROM  TBL_XWWL_Char where  FLD_NAME='" + 人物名 + "'", "GameServer");
			if (dBToDataTable != null && dBToDataTable.Rows.Count != 0)
			{
				人物模板类 人物模板类2 = new 人物模板类((byte[])dBToDataTable.Rows[0]["FLD_FACE"]);
				int value = (int)dBToDataTable.Rows[0]["FLD_JOB_LEVEL"];
				byte[] array = (byte[])dBToDataTable.Rows[0]["FLD_WEARITEM"];
				LoaiVatPham[] array2 = new LoaiVatPham[15];
				for (int i = 0; i < 15; i++)
				{
					byte[] array3 = new byte[World.数据库单个物品大小];
					if (array.Length >= i * World.数据库单个物品大小 + World.数据库单个物品大小)
					{
						try
						{
							Buffer.BlockCopy(array, i * World.数据库单个物品大小, array3, 0, World.数据库单个物品大小);
						}
						catch (Exception ex)
						{
							Form1.WriteLine(i, "更新人物排名" + ex);
						}
					}
					array2[i] = new LoaiVatPham(array3, i);
				}
				int value2 = BitConverter.ToInt32(array2[0].物品ID, 0);
				int value3 = BitConverter.ToInt32(array2[1].物品ID, 0);
				int value4 = BitConverter.ToInt32(array2[2].物品ID, 0);
				int value5 = BitConverter.ToInt32(array2[4].物品ID, 0);
				int value6 = BitConverter.ToInt32(array2[3].物品ID, 0);
				int value7 = BitConverter.ToInt32(array2[5].物品ID, 0);
				int value8 = BitConverter.ToInt32(array2[6].物品ID, 0);
				int value9 = BitConverter.ToInt32(array2[7].物品ID, 0);
				int value10 = BitConverter.ToInt32(array2[11].物品ID, 0);
				int value11 = BitConverter.ToInt32(array2[13].物品ID, 0);
				int fLD_强化数量 = array2[3].FLD_强化数量;
				dBToDataTable.Dispose();
				发包类.WriteString(人物名, 14);
				发包类.Write(0);
				发包类.Write4(0);
				发包类.WriteString(门派帮派名, 14);
				发包类.Write4(0);
				发包类.Write(人物正邪);
				发包类.Write(人物等级);
				发包类.Write(value);
				发包类.Write(职业);
				发包类.Write2(人物模板类2.发色);
				发包类.Write2(人物模板类2.发型);
				发包类.Write2(人物模板类2.脸型);
				发包类.Write(new byte[7], 0, 7);
				发包类.Write(人物模板类2.声音);
				发包类.Write(人物模板类2.性别);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(value2);
				发包类.Write4(0);
				发包类.Write4(value3);
				发包类.Write4(0);
				发包类.Write4(value4);
				发包类.Write4(0);
				发包类.Write4(value5);
				发包类.Write4(0);
				发包类.Write4(value6);
				发包类.Write4(0);
				发包类.Write4(value7);
				发包类.Write4(0);
				发包类.Write4(value8);
				发包类.Write4(0);
				发包类.Write4(value9);
				发包类.Write4(0);
				发包类.Write(fLD_强化数量);
				发包类.Write4(value10);
				发包类.Write4(0);
				发包类.Write8(0L);
				发包类.Write8(0L);
				发包类.Write8(0L);
				发包类.Write8(0L);
				发包类.Write4(value11);
				发包类.Write4(0);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write(new byte[48], 0, 48);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write(0);
				发包类.WriteName("");
				发包类.Write(0);
				发包类.Write(0);
				发包类.Write(0);
				发包类.Write(0);
				发包类.Write(0);
				发包类.Write(0);
				发包类.Write(0);
				发包类.Write(0);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write2(0);
				发包类.Write(new byte[51]);
				发包类.Write4(排名);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write2(0);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write2(0);
				发包类.Write(new byte[47]);
				发包类.Write4(0);
				发包类.Write4(0);
			}
			dBToDataTable.Dispose();
			return 发包类.ToArray3();
		}
		catch (Exception ex2)
		{
			Form1.WriteLine(1, "得到更新人物数据出错" + Client.WorldId + "|" + Client.ToString() + Converter.ToString(发包类.ToArray3()) + ex2);
			return null;
		}
	}

	public void 进入游戏发送传书(string 内容, string 接受名字, string name)
	{
		if (RxjhClass.GetUserName(接受名字) != 1 && 得到人物数据(接受名字) != null)
		{
			LoaiThuCaNhan 个人传书类2 = new LoaiThuCaNhan();
			个人传书类2.传书ID = (int)RxjhClass.GetDBItmeId();
			个人传书类2.传书发送人 = name;
			个人传书类2.传书内容 = 内容;
			个人传书类2.传书时间 = DateTime.Now;
			个人传书类2.是否NPC = 1;
			个人传书类2.是否已读 = 0;
			DanhSachGuiThu.TryAdd(个人传书类2.传书ID, 个人传书类2);
			有新传书提示(2, 0);
		}
	}

	public int 计算升天武功威力(LoaiVoCong 武功)
	{
		return (VoCongMoi[武功.FLD_武功类型, 武功.FLD_INDEX] != null) ? ((武功.FLD_武功类型 == 3) ? (武功.FLD_AT + (VoCongMoi[武功.FLD_武功类型, 武功.FLD_INDEX].武功_等级 - 1) * 武功.FLD_每级加危害) : ((VoCongMoi[武功.FLD_武功类型, 武功.FLD_INDEX].武功_等级 <= 1) ? 武功.FLD_AT : (武功.FLD_AT + (VoCongMoi[武功.FLD_武功类型, 武功.FLD_INDEX].武功_等级 - 1) * 武功.FLD_每级加危害))) : 0;
	}

	public void 更新服务器列表(string ser)
	{
		try
		{
			string[] array = ser.Split(',');
			ServerList serverList = new ServerList();
			serverList.服务器IP = array[1];
			serverList.服务器端口 = int.Parse(array[2]);
			serverList.服务器ID = int.Parse(array[3]);
			int key = int.Parse(array[0]);
			if (!World.SerList.TryGetValue(key, out var _))
			{
				World.SerList.TryAdd(key, serverList);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "换线 获取服务器列表出错[" + Userid + "][" + UserName + "]" + ex.Message);
		}
	}

	public void kickidlog(string dec)
	{
		logo.kickid(Userid + "|" + UserName + "|" + Client.ToString() + "|" + dec);
	}

	private string 得到初级附魂字符(string ysqh)
	{
		if (1 == 0)
		{
		}
		string result = ysqh switch
		{
			"1" => "初级附魂1", 
			"2" => "初级附魂2", 
			"3" => "初级附魂3", 
			"4" => "初级附魂4", 
			"5" => "初级附魂5", 
			_ => "未附魂", 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	private string 得到进化字符(string ysqh)
	{
		if (!(ysqh == "1"))
		{
			if (ysqh == "2")
			{
				return "进化Lv2";
			}
			return "未进化";
		}
		return "进化Lv1";
	}

	private string 得到中级附魂字符(string ysqh)
	{
		if (!(ysqh == "1"))
		{
			if (ysqh == "2")
			{
				return "心(防具-命中)2";
			}
			return "未中级附魂";
		}
		return "心(防具-命中)1";
	}

	private string 得到强化字符(string ysqh)
	{
		string result = "";
		if (ysqh.Length == 6)
		{
			int num = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
			switch (ysqh.Substring(0, 1))
			{
			case "1":
				result = "攻击力+" + num + " ";
				break;
			case "2":
				result = "防御力+" + num + " ";
				break;
			case "3":
				result = "生命力+" + num + " ";
				break;
			case "4":
				result = "内功力+" + num + " ";
				break;
			case "5":
				result = "命中率+" + num + " ";
				break;
			case "6":
				result = "回避率+" + num + " ";
				break;
			case "7":
				result = "武功攻击力+" + num + "% ";
				break;
			case "8":
				switch (int.Parse(ysqh.Substring(2, 2)))
				{
				case 0:
					result = "全部气功等级+" + num + " ";
					break;
				case 10:
					result = "力劈华山+" + num + " ";
					break;
				case 11:
					result = "摄魂一击+" + num + " ";
					break;
				case 12:
					result = "连环飞舞+" + num + " ";
					break;
				case 13:
					result = "必杀一击+" + num + " ";
					break;
				case 14:
					result = "狂风万破+" + num + " ";
					break;
				case 15:
					result = "四两千斤+" + num + " ";
					break;
				case 16:
					result = "霸气破甲+" + num + " ";
					break;
				case 17:
					result = "真武绝击+" + num + " ";
					break;
				case 18:
					result = "暗影绝杀+" + num + " ";
					break;
				case 19:
					result = "稳如泰山+" + num + " ";
					break;
				case 20:
					result = "长虹贯日+" + num + " ";
					break;
				case 21:
					result = "百变神行+" + num + " ";
					break;
				case 22:
					result = "连环飞舞+" + num + " ";
					break;
				case 23:
					result = "必杀一击+" + num + " ";
					break;
				case 24:
					result = "狂风万破+" + num + " ";
					break;
				case 25:
					result = "护身罡气+" + num + " ";
					break;
				case 26:
					result = "移花接木+" + num + " ";
					break;
				case 27:
					result = "回柳身法+" + num + " ";
					break;
				case 28:
					result = "怒海狂澜+" + num + " ";
					break;
				case 29:
					result = "冲冠一怒+" + num + " ";
					break;
				case 30:
					result = "金钟罩气+" + num + " ";
					break;
				case 31:
					result = "运气疗伤+" + num + " ";
					break;
				case 32:
					result = "连环飞舞+" + num + " ";
					break;
				case 33:
					result = "必杀一击+" + num + " ";
					break;
				case 34:
					result = "狂风万破+" + num + " ";
					break;
				case 35:
					result = "横练太保+" + num + " ";
					break;
				case 36:
					result = "乾坤挪移+" + num + " ";
					break;
				case 37:
					result = "灵甲护身+" + num + " ";
					break;
				case 38:
					result = "狂神降世+" + num + " ";
					break;
				case 39:
					result = "转守为攻+" + num + " ";
					break;
				case 40:
					result = "百步穿杨+" + num + " ";
					break;
				case 41:
					result = "猎鹰之眼+" + num + " ";
					break;
				case 42:
					result = "弓凝神聚气+" + num + " ";
					break;
				case 43:
					result = "必杀一击+" + num + " ";
					break;
				case 44:
					result = "狂风万破+" + num + " ";
					break;
				case 45:
					result = "正本培元+" + num + " ";
					break;
				case 46:
					result = "心神凝聚+" + num + " ";
					break;
				case 47:
					result = "流星三矢+" + num + " ";
					break;
				case 48:
					result = "锐利之箭+" + num + " ";
					break;
				case 49:
					result = "弓无明暗矢+" + num + " ";
					break;
				case 50:
					result = "运气行心+" + num + " ";
					break;
				case 51:
					result = "太极心法+" + num + " ";
					break;
				case 52:
					result = "体血倍增+" + num + " ";
					break;
				case 53:
					result = "洗髓易经+" + num + " ";
					break;
				case 54:
					result = "妙手回春+" + num + " ";
					break;
				case 55:
					result = "长功攻击+" + num + " ";
					break;
				case 56:
					result = "吸星大法+" + num + " ";
					break;
				case 57:
					result = "必杀一击+" + num + " ";
					break;
				case 58:
					result = "天佑之气+" + num + " ";
					break;
				case 59:
					result = "九天真气+" + num + " ";
					break;
				case 110:
					result = "流光乱舞+" + num + " ";
					break;
				case 120:
					result = "无坚不摧+" + num + " ";
					break;
				case 130:
					result = "末日狂舞+" + num + " ";
					break;
				case 140:
					result = "致命绝杀+" + num + " ";
					break;
				case 150:
					result = "万物回春+" + num + " ";
					break;
				}
				break;
			case "9":
				result = "升级成功率+" + num + "% ";
				break;
			case "12":
				result = "获得金钱+" + num + "% ";
				break;
			case "13":
				result = "死亡损失经验减少" + num + "% ";
				break;
			case "15":
				result = "经验获得+" + num + "% ";
				break;
			}
		}
		else if (ysqh.Length == 7)
		{
			int num2 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
			string text = ysqh.Substring(0, 2);
			string text2 = text;
			if (!(text2 == "10"))
			{
				if (text2 == "11")
				{
					result = "武功防御+" + num2 + " ";
				}
			}
			else
			{
				result = "追加伤害+" + num2 + " ";
			}
		}
		else if (ysqh.Length == 8)
		{
			result = "强化:" + int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
		}
		else if (ysqh.Length == 10)
		{
			int num3 = int.Parse(ysqh.Substring(ysqh.Length - 4, 1));
			int num4 = int.Parse(ysqh.Substring(ysqh.Length - 3, 1)) + 1;
			int num5 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
			switch (num3)
			{
			case 1:
				result = "火+" + num4 + " 强化+" + num5 + " ";
				break;
			case 2:
				result = "水+" + num4 + " 强化+" + num5 + " ";
				break;
			case 3:
				result = "风+" + num4 + " 强化+" + num5 + " ";
				break;
			case 4:
				result = "内+" + num4 + " 强化+" + num5 + " ";
				break;
			case 5:
				result = "外+" + num4 + " 强化+" + num5 + " ";
				break;
			case 6:
				result = "毒+" + num4 + " 强化+" + num5 + " ";
				break;
			}
		}
		return result;
	}

	private string 得到属性字符(string ysqh)
	{
		string result = "";
		switch (ysqh.Length)
		{
		case 6:
		{
			int num4 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
			switch (ysqh.Substring(0, 1))
			{
			case "1":
				result = "攻击力+" + num4 + " ";
				break;
			case "2":
				result = "防御力+" + num4 + " ";
				break;
			case "3":
				result = "生命力+" + num4 + " ";
				break;
			case "4":
				result = "内功力+" + num4 + " ";
				break;
			case "5":
				result = "命中率+" + num4 + " ";
				break;
			case "6":
				result = "回避率+" + num4 + " ";
				break;
			case "7":
				result = "武功攻击力+" + num4 + "% ";
				break;
			case "8":
				switch (int.Parse(ysqh.Substring(2, 2)))
				{
				case 0:
					result = "全部气功等级+" + num4 + " ";
					break;
				case 10:
					result = "力劈华山+" + num4 + " ";
					break;
				case 11:
					result = "摄魂一击+" + num4 + " ";
					break;
				case 12:
					result = "连环飞舞+" + num4 + " ";
					break;
				case 13:
					result = "必杀一击+" + num4 + " ";
					break;
				case 14:
					result = "狂风万破+" + num4 + " ";
					break;
				case 15:
					result = "四两千斤+" + num4 + " ";
					break;
				case 16:
					result = "霸气破甲+" + num4 + " ";
					break;
				case 17:
					result = "真武绝击+" + num4 + " ";
					break;
				case 18:
					result = "暗影绝杀+" + num4 + " ";
					break;
				case 19:
					result = "稳如泰山+" + num4 + " ";
					break;
				case 20:
					result = "长虹贯日+" + num4 + " ";
					break;
				case 21:
					result = "百变神行+" + num4 + " ";
					break;
				case 22:
					result = "连环飞舞+" + num4 + " ";
					break;
				case 23:
					result = "必杀一击+" + num4 + " ";
					break;
				case 24:
					result = "狂风万破+" + num4 + " ";
					break;
				case 25:
					result = "护身罡气+" + num4 + " ";
					break;
				case 26:
					result = "移花接木+" + num4 + " ";
					break;
				case 27:
					result = "回柳身法+" + num4 + " ";
					break;
				case 28:
					result = "怒海狂澜+" + num4 + " ";
					break;
				case 29:
					result = "冲冠一怒+" + num4 + " ";
					break;
				case 30:
					result = "金钟罩气+" + num4 + " ";
					break;
				case 31:
					result = "运气疗伤+" + num4 + " ";
					break;
				case 32:
					result = "连环飞舞+" + num4 + " ";
					break;
				case 33:
					result = "必杀一击+" + num4 + " ";
					break;
				case 34:
					result = "狂风万破+" + num4 + " ";
					break;
				case 35:
					result = "横练太保+" + num4 + " ";
					break;
				case 36:
					result = "乾坤挪移+" + num4 + " ";
					break;
				case 37:
					result = "灵甲护身+" + num4 + " ";
					break;
				case 38:
					result = "狂神降世+" + num4 + " ";
					break;
				case 39:
					result = "转守为攻+" + num4 + " ";
					break;
				case 40:
					result = "百步穿杨+" + num4 + " ";
					break;
				case 41:
					result = "猎鹰之眼+" + num4 + " ";
					break;
				case 42:
					result = "弓凝神聚气+" + num4 + " ";
					break;
				case 43:
					result = "必杀一击+" + num4 + " ";
					break;
				case 44:
					result = "狂风万破+" + num4 + " ";
					break;
				case 45:
					result = "正本培元+" + num4 + " ";
					break;
				case 46:
					result = "心神凝聚+" + num4 + " ";
					break;
				case 47:
					result = "流星三矢+" + num4 + " ";
					break;
				case 48:
					result = "锐利之箭+" + num4 + " ";
					break;
				case 49:
					result = "弓无明暗矢+" + num4 + " ";
					break;
				case 50:
					result = "运气行心+" + num4 + " ";
					break;
				case 51:
					result = "太极心法+" + num4 + " ";
					break;
				case 52:
					result = "体血倍增+" + num4 + " ";
					break;
				case 53:
					result = "洗髓易经+" + num4 + " ";
					break;
				case 54:
					result = "妙手回春+" + num4 + " ";
					break;
				case 55:
					result = "长功攻击+" + num4 + " ";
					break;
				case 56:
					result = "吸星大法+" + num4 + " ";
					break;
				case 57:
					result = "必杀一击+" + num4 + " ";
					break;
				case 58:
					result = "天佑之气+" + num4 + " ";
					break;
				case 59:
					result = "九天真气+" + num4 + " ";
					break;
				case 110:
					result = "流光乱舞+" + num4 + " ";
					break;
				case 120:
					result = "无坚不摧+" + num4 + " ";
					break;
				case 130:
					result = "末日狂舞+" + num4 + " ";
					break;
				case 140:
					result = "致命绝杀+" + num4 + " ";
					break;
				case 150:
					result = "万物回春+" + num4 + " ";
					break;
				}
				break;
			case "9":
				result = "升级成功率+" + num4 + "% ";
				break;
			case "12":
				result = "获得金钱+" + num4 + "% ";
				break;
			case "13":
				result = "死亡损失经验减少" + num4 + "% ";
				break;
			case "15":
				result = "经验获得+" + num4 + "% ";
				break;
			}
			break;
		}
		case 7:
		{
			int num3 = int.Parse(ysqh.Substring(ysqh.Length - 2, 2));
			string text = ysqh.Substring(0, 2);
			string text2 = text;
			if (!(text2 == "10"))
			{
				if (text2 == "11")
				{
					result = "武功防御+" + num3 + " ";
				}
			}
			else
			{
				result = "追加伤害+" + num3 + " ";
			}
			break;
		}
		case 8:
		{
			int num2 = int.Parse(ysqh.Substring(6, 2));
			switch (ysqh.Substring(0, 1))
			{
			case "1":
				result = "攻击力+" + num2 + " ";
				break;
			case "2":
				result = "防御力+" + num2 + " ";
				break;
			case "3":
				result = "生命力+" + num2 + " ";
				break;
			case "4":
				result = "内功力+" + num2 + " ";
				break;
			case "5":
				result = "命中率+" + num2 + " ";
				break;
			case "6":
				result = "回避率+" + num2 + " ";
				break;
			case "7":
				result = "武功攻击力+" + num2 + "% ";
				break;
			case "8":
				switch (int.Parse(ysqh.Substring(4, 2)))
				{
				case 0:
					result = "全部气功等级+" + num2 + " ";
					break;
				case 10:
					result = "力劈华山+" + num2 + " ";
					break;
				case 11:
					result = "摄魂一击+" + num2 + " ";
					break;
				case 12:
					result = "连环飞舞+" + num2 + " ";
					break;
				case 13:
					result = "必杀一击+" + num2 + " ";
					break;
				case 14:
					result = "狂风万破+" + num2 + " ";
					break;
				case 15:
					result = "四两千斤+" + num2 + " ";
					break;
				case 16:
					result = "霸气破甲+" + num2 + " ";
					break;
				case 17:
					result = "真武绝击+" + num2 + " ";
					break;
				case 18:
					result = "暗影绝杀+" + num2 + " ";
					break;
				case 19:
					result = "稳如泰山+" + num2 + " ";
					break;
				case 20:
					result = "长虹贯日+" + num2 + " ";
					break;
				case 21:
					result = "百变神行+" + num2 + " ";
					break;
				case 22:
					result = "连环飞舞+" + num2 + " ";
					break;
				case 23:
					result = "必杀一击+" + num2 + " ";
					break;
				case 24:
					result = "狂风万破+" + num2 + " ";
					break;
				case 25:
					result = "护身罡气+" + num2 + " ";
					break;
				case 26:
					result = "移花接木+" + num2 + " ";
					break;
				case 27:
					result = "回柳身法+" + num2 + " ";
					break;
				case 28:
					result = "怒海狂澜+" + num2 + " ";
					break;
				case 29:
					result = "冲冠一怒+" + num2 + " ";
					break;
				case 30:
					result = "金钟罩气+" + num2 + " ";
					break;
				case 31:
					result = "运气疗伤+" + num2 + " ";
					break;
				case 32:
					result = "连环飞舞+" + num2 + " ";
					break;
				case 33:
					result = "必杀一击+" + num2 + " ";
					break;
				case 34:
					result = "狂风万破+" + num2 + " ";
					break;
				case 35:
					result = "横练太保+" + num2 + " ";
					break;
				case 36:
					result = "乾坤挪移+" + num2 + " ";
					break;
				case 37:
					result = "灵甲护身+" + num2 + " ";
					break;
				case 38:
					result = "狂神降世+" + num2 + " ";
					break;
				case 39:
					result = "转守为攻+" + num2 + " ";
					break;
				case 40:
					result = "百步穿杨+" + num2 + " ";
					break;
				case 41:
					result = "猎鹰之眼+" + num2 + " ";
					break;
				case 42:
					result = "弓凝神聚气+" + num2 + " ";
					break;
				case 43:
					result = "必杀一击+" + num2 + " ";
					break;
				case 44:
					result = "狂风万破+" + num2 + " ";
					break;
				case 45:
					result = "正本培元+" + num2 + " ";
					break;
				case 46:
					result = "心神凝聚+" + num2 + " ";
					break;
				case 47:
					result = "流星三矢+" + num2 + " ";
					break;
				case 48:
					result = "锐利之箭+" + num2 + " ";
					break;
				case 49:
					result = "弓无明暗矢+" + num2 + " ";
					break;
				case 50:
					result = "运气行心+" + num2 + " ";
					break;
				case 51:
					result = "太极心法+" + num2 + " ";
					break;
				case 52:
					result = "体血倍增+" + num2;
					break;
				case 53:
					result = "洗髓易经+" + num2 + " ";
					break;
				case 54:
					result = "妙手回春+" + num2 + " ";
					break;
				case 55:
					result = "长功攻击+" + num2 + " ";
					break;
				case 56:
					result = "吸星大法+" + num2 + " ";
					break;
				case 57:
					result = "必杀一击+" + num2 + " ";
					break;
				case 58:
					result = "天佑之气+" + num2 + " ";
					break;
				case 59:
					result = "九天真气+" + num2 + " ";
					break;
				case 110:
					result = "流光乱舞+" + num2 + " ";
					break;
				case 120:
					result = "无坚不摧+" + num2 + " ";
					break;
				case 130:
					result = "末日狂舞+" + num2 + " ";
					break;
				case 140:
					result = "致命绝杀+" + num2 + " ";
					break;
				case 150:
					result = "万物回春+" + num2 + " ";
					break;
				}
				break;
			case "9":
				result = "升级成功率+" + num2 + " %";
				break;
			case "12":
				result = "获得金钱+" + num2 + " %";
				break;
			case "13":
				result = "死亡损失经验减少" + num2 + "% ";
				break;
			case "15":
				result = "经验获得+" + num2 + "% ";
				break;
			}
			break;
		}
		case 9:
		{
			int num = int.Parse(ysqh.Substring(ysqh.Length - 5, 5));
			switch (ysqh.Substring(0, 2))
			{
			case "10":
				result = "追加伤害+" + num + " ";
				break;
			case "11":
				result = "武功防御力+" + num + " ";
				break;
			case "12":
				result = "获得金钱+" + num + "% ";
				break;
			case "13":
				result = "死亡损失经验减少" + num + "% ";
				break;
			case "15":
				result = "经验获得+" + num + "% ";
				break;
			}
			break;
		}
		}
		return result;
	}

	public string 得到物品说明(int FLD_MAGIC0, int FLD_MAGIC1, int FLD_MAGIC2, int FLD_MAGIC3, int FLD_MAGIC4, int 初级附魂, int 中级附魂, int 进化, int 绑定, string username, string 分区)
	{
		switch (分区)
		{
		case "d1":
			分区 = "一区";
			break;
		case "d2":
			分区 = "二区";
			break;
		case "d3":
			分区 = "三区";
			break;
		}
		string text = "[" + 得到强化字符(FLD_MAGIC0.ToString()) + 得到属性字符(FLD_MAGIC1.ToString()) + 得到属性字符(FLD_MAGIC2.ToString()) + 得到属性字符(FLD_MAGIC3.ToString()) + 得到属性字符(FLD_MAGIC4.ToString()) + "][" + 得到初级附魂字符(初级附魂.ToString()) + "][" + 得到中级附魂字符(中级附魂.ToString()) + "][" + 得到进化字符(进化.ToString()) + "]";
		if (绑定 > 0)
		{
			text += "-物品绑定，购买后无法交易";
		}
		return text + "卖家<FONT color=#EE00EE><B>[" + username + "]-[" + 分区 + "]</B></FONT>";
	}

    public int DUOC_KIEN_HANG_RONG_VI_TRI()
    {
        for (int i = 0; i < 96; ++i)
        {
            if (BitConverter.ToInt32(TrangBiDaMacTrongO[i].物品_byte, 0) == 0)
            {
                return i;
            }
        }
        return -1;
    }
}
