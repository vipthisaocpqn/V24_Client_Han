using Newtonsoft.Json;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;
using RxjhVer23;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using System.Xml.Linq;

namespace RxjhServer;

public class World
{
	public static string GetLocalizedText(string sourceDatabase, string sourceTable, object sourceKey, string sourceField, string originalText)
	{
		return GameTextLocalization.Get(sourceDatabase, sourceTable, sourceKey, sourceField, originalText);
	}

	// === ParseIniSafe (batch W-all, 31/8): INI sai so khong lam crash server - fail => fallback + log BugLog ===
	public static int ParseIniSafe(string value, string keyName, int fallback)
	{
		if (int.TryParse((value ?? string.Empty).Trim(), out var result)) return result;
		Form1.WriteLine(6, "[World.ParseIniSafe] Key INI " + keyName + " khong phai so hop le (gia tri: " + value + ") - giu gia tri: " + fallback);
		return fallback;
	}

    public class CompetitionWorld : ICompetitionWorld
    {
        List<ICompetitionPlayer> ICompetitionWorld.GetOnlinePlayerList()
        {
            List<ICompetitionPlayer> list = new List<ICompetitionPlayer>();
            foreach (Players value in allConnectedChars.Values)
            {
                list.Add(value);
            }
            return list;
        }
    }

    public static int KichThuoc_Cua1VatPham_TrongDatabase;

    public static int Language_Charset;

    public static ConcurrentDictionary<int, 讨伐战队伍类> 讨伐队伍;

    public static 双倍扣武勋 开启双倍扣武勋;

    public static int 讨伐副本最少人数;

    public static int 讨伐副本最多人数;

    public static int 讨伐副本时长;

    public static 讨伐战系统 讨伐战副本;

    public static string 讨伐队伍名;

    public static int PhamViHoTroNhomHoacDoi;

    public static int CongTacCongKinhNghiemCuaNhomDaiPhu;

    public static int NhomDaiPhuTangTyLeRoiDo;

    public static double TangKinhNghiemKhiChuaBenhNhomCuaDaiPhu;

    public static int 自动存取时间;

    public static int 内挂打怪说话时间;

    public static int HeSoTruVoHuanGapDoi;

    public static string NoiDungThongBaoTruVoHuanGapDoi;

    public static int ThoiGianKetThucTruVoHuanGapDoi;

    public static int SoLuongCashTruDiTrongHeThongVoHuanGapDoi;

    public static string 内挂打怪说话内容;

    public static int 离线挂机打怪范围;

    public static int CongTacKhoaVatPham;

    public static int CoBatChucNangXemTrangBihayKhong;

    public static DateTime 膜拜大神时间间隔;

    public static DateTime 发红包当前时间;

    public static DateTime 天魔神宫更新时间;

    public static int ThoiGianChiemGiuThangLoiTrongCongThanhChien;

    public static string[] 移动速度;

    public static string[] TyLeXepHangNapThe;

    public static int 限制连环飞舞确认时间;

    public static int MainServer;

    public static bool Droplog;

    public static bool Dung_may_chu;

    public static int 离线数量;

    public static int 假人数量;

    public static int SoLuongTreoMayTrenDamMay;

    public static int 假人开商店;

    public static int 假人关商店;

    public static string Key1;

    public static string Key2;

    public static int cdkVatPhamID;

    public static int 初始占领日期;

    public static string 天魔神宫占领者;

    public static string 门战占领者;

    public static List<门派联盟申请状态> 门派联盟申请状态;

    public static List<Players> 参加红包列表;

    public static ConcurrentDictionary<string, Players> 申请仙魔大战人物列表;

    public static ConcurrentDictionary<int, Players> Iplist;

    public static ConcurrentDictionary<string, Players> privateTeams;

    public static 全服经验 开启全服经验;

    public static 异口同声 开启异口同声;

    public static 幸运玩家 开启幸运玩家;

    public static 伏魔洞副本 伏魔洞副本;

    public static 冰宫内城副本 冰宫内城副本;

    public static 野外BOSS 野外boss;

    public static Dictionary<int, ItemCombinationRule> 所有可组合道具;

    public static List<假人出售物品> 假人出售物品列表;

    public static int 野外BOSS开关;

    public static int 野外BOSS倒计时;

    public static int 野外BOSS总时间;

    public static string 野外BOSS时间;

    public static string 野外BOSS配置;

    public static boss攻城 boss攻城;

    public static int BOSS攻城倒计时;

    public static int BOSS攻城时间;

    public static int BOSS攻城是否开启;

    public static int BOSS攻城开启小时;

    public static int BOSS攻城开启分;

    public static int BOSS攻城开启秒;

    public static int BOSS攻城地图编号;

    public static 世界BOSS 世界boss;

    public static int 世界BOSS攻城倒计时;

    public static int 世界BOSS攻城时间;

    public static int 世界BOSS攻城是否开启;

    public static int 世界BOSS攻城开启小时;

    public static int 世界BOSS攻城开启分;

    public static int 世界BOSS攻城开启秒;

    public static int 世界BOSS怪物ID;

    public static int 世界BOSS出现地图;

    public static int 世界BOSS坐标X;

    public static int 世界BOSS坐标Y;

    public static 发红包 红包系统;

    public static string 幸运奖奖励;

    public static string 幸运奖奖励单件物品;

    public static int 幸运奖开启分;

    public static int 幸运奖开启秒;

    public static int 幸运奖开启小时;

    public static int 幸运奖是否开启;

    public static bool 自动换端口同步变量;

    public static int AllItmelog;

    public static int 开启死亡无敌;

    public static int 开启人物删除;

    public static int 禁止PK;

    public static int 禁止开店;

    public static int 禁止交易;

    public static int CoMoThiTruongTienBacDungChungKhong;

    public static int HienTaiCoPhaiKenhTienTeKhong;

    public static int GioiHanCapDoGiaoDich;

    public static int GioiHanCapDoVaoCuaHang;

    public static int GioiHanCapDoKhiVutVatPham;

    public static int MaRuongDamBaoKhiMo;

    public static int SoLanMoRuongDamBao;

    public static string MaVatPhamDamBaoKhiMoRuong;

    public static int ThoiGianGiuVatPhamTrongGiaoDich;

    public static int ThoiGianMuaDoTaiCuaHang;

    public static int ThoiGianMuaDoTaiBachBaoCac;

    public static int ThoiGianCanDeLayHoacDuaVaoKho;

    public static int 活动开启中;

    public static int BatDoiKenh1;

    public static int BatDoiKenh2;

    public static int BatDoiKenh3;

    public static int BatDoiKenh4;

    public static int BatDoiKenh5;

    public static int BatDoiKenh6;

    public static int BatDoiKenh7;

    public static int BatDoiKenh8;

    public static int BatDoiKenh9;

    public static int BatDoiKenh10;

    public static int BatDoiKenh11;

    public static int BatDoiKenh12;

    public static int BatDoiKenh13;

    public static int BatDoiKenh14;

    public static int BatDoiKenh15;

    public static int BatDoiKenh16;

    public static int BatDoiKenh17;

    public static int BatDoiKenh18;

    public static int BatDoiKenh19;

    public static int BatDoiKenh20;

    public static int HeThongKyGuiCoDuocBatHayKhong;

    public static int CoKyGuiTrangBiKhoaHayKhong;

    public static string KhoaVatPhamKyGui;

    public static double TyLeNhanInComeKhiKyGui;

    public static string LenhChuyenNghe;

    public static int ChucNangChuyenNgheCoDuocBatHayKhong;

    public static int CoLuongCashCanDeChuyenNghe;

    public static string LenhDoiGioiTinh;

    public static int ChucNangDoiGioiTinhCoDuocBatHayKhong;

    public static int SoLuongCashCanDeDoiGioiTinh;

    public static string LenhChuyenChinhTa;

    public static int ChucNangChuyenChinhHoacTaCoDuocBatHayKhong;

    public static int SoLuongCashCanDeChuyenChinhHoacTa;

    public static string LenhDoiSangBonus;

    public static int CoBatChucNangDoiBonusHayKhong;

    public static int TyLeCashDoiBonus;

    public static int GioiHanDiemKhiCong;

    public static double GioiHanTyLePhanTramKhiCong;

    public static int LoaiThuocTInhMaNgocVuKhiTangThem;

    public static int GiaTriThuocTinhTangThemCuaNgocVuKhi;

    public static int LoaiThuocTinhMaNgocAoTangThem;

    public static int GiaTriThuocTinhTangThemCuaNgocAo;

    public static int LoaiThuocTinhMaNgocGangTayTangThem;

    public static int GiaTriThuocTinhTangThemCuaNgocGangTay;

    public static int LoaiThuocTinhMaNgocGiayTangThem;

    public static int GiaTriThuocTinhTangThemCuaNgocGiay;

    public static int LoaiThuocTinhMaNgocChanTangThem;

    public static int GiaTriThuocTinhTangThemCuaNgocChan;

    public static int ChoPhepTuDanhAFK;

    public static int SoLanBiDaDoLoi;

    public static int ThoiGianDaTaiKhoanKhiChetKhongHoiSinh;

    public static int 连续快速攻击次数;

    public static int 连续攻击有效时间;

    public static int 非法攻击外挂操作;

    public static bool AlWorldlog;

    public static bool Process;

    public static object lockLogin;

    public static object AsyncLocksw;

    public static ConcurrentDictionary<int, 装备检测类> 装备检测list;

    public static ConcurrentDictionary<int, NetState> list;

    public static List<int> 普通气功ID;

    public static ConcurrentDictionary<string, 仙魔大战top> 仙魔Top;

    public static ConcurrentDictionary<int, Players> allConnectedChars;

    public static 武林血战 个人血战;

    public static ConcurrentDictionary<string, string> 禁言列表;

    public static ConcurrentDictionary<int, 升天气功总类> 升天气功List;

    public static ConcurrentDictionary<int, 反制气功总类> 反制气功List;

    public static ConcurrentDictionary<int, QuestDefinition> 任务list;

    public static ConcurrentDictionary<string, DbClass> Db;

    public static ConcurrentDictionary<int, ServerList> SerList;

    public static Queue m_Disposed;

    public static Queue SqlPool;

    public static ConcurrentDictionary<int, MapClass> Map;

    public static ConcurrentDictionary<int, 帮战Class> 帮战list;

    public static ConcurrentDictionary<int, 帮战Class> 帮战Namelist;

    public static ConcurrentDictionary<int, string> Maplist;

    public static ConcurrentDictionary<int, NpcClass> NpcList;

    public static ConcurrentDictionary<int, Wedding> 婚礼list;

    public static ConcurrentDictionary<int, 门派成员> 门派成员list;

    public static ConcurrentDictionary<int, 百宝阁类> 百宝阁属性物品类list;

    public static SqlConnectInfo 百宝阁数据库连接信息;

    public static INewWebShopService 百宝阁服务;

    public static ConcurrentDictionary<int, PVP类> PVP装备;

    public static List<NpcClass> 一转地图;

    public static List<NpcClass> 二转地图;

    public static List<NpcClass> 三转地图;

    public static List<NpcClass> 四转地图;

    public static List<NpcClass> 五转地图;

    public static List<NpcClass> 六转地图;

    public static List<NpcClass> 七转地图;

    public static List<NpcClass> 八转地图;

    public static List<NpcClass> 九转地图;

    public static List<NpcClass> 十转地图;

    public static List<NpcClass> 十一转地图;

    public static int ThoiGianKhoaVatPhamSauKhiGiaoDich;

    public static string 临时GM命令;

    public static string 临时管理员;

    public static int 新门战进程;

    public static int 攻击时间间隔;

    public static bool 龙赡殿是否在使用中;

    public static bool 华婚殿是否在使用中;

    public static bool 圣礼殿是否在使用中;

    public static int 最大速度超出次数操作;

    public static int 三十秒内允许超出次数;

    public static int 周末武勋量;

    public static string LenhTruySat;

    public static int SoLuongCashCanDeTruySat;

    public static string LenhNangCapTrangBi;

    public static string LenhDangNhap;

    public static int SoLuongCashThuongKhiDangNhap;

    public static int SoLuongVoHuanThuongKhiDangNhap;

    public static string 福利命令;

    public static string 路费命令;

    public static string LenhChuyenSinh;

    public static int GioiHanSoLanChuyenSinh;

    public static int CapDoCanDeChuyenSinh;

    public static int CanBaoNhieuLanChuyenSinhTruocDo;

    public static int CapDoGiamSauKhiChuyenSInh;

    public static string IDVatPhamCanDeChuyenSinh;

    public static int SoCashTruDiChoMoiCapChuyenSinh;

    public static int LoaiThuongChuyenSinh;

    public static int SoLuongThuongChuyenSinh;

    public static string ThuocTinhNhanDuocSauKhiChuyenSinh;

    public static int CongTacHeThongThoiTiet;

    public static int KhongGioiHanTrongLuong;

    public static int HanhTrangGioiHanThoiGian;

    public static int PK掉装备;

    public static int PK掉装备几率;

    public static int PK掉装备善恶;

    public static int 开启下雪场景;

    public static int BatHoacTatThongBaoVIPBaySac;

    public static string NoiDungThongBaoVIPBaySacMauDo;

    public static string NoiDungThongBaoVIPBaySacMauDoTham;

    public static string NoiDungThongBaoVIPBaySacMauCam;

    public static string NoiDungThongBaoVIPBaySacMauXanhLaCay;

    public static string NoiDungThongBaoVIPBaySacMauXanhLam;

    public static string NoiDungThongBaoVIPBaySacMauXanhDuongDam;

    public static string NoiDungThongBaoVIPBaySacMauTim;

    public static string NoiDungThongBaoVIPBaySacMauNhat;

    public static int 二转每日武勋上限;

    public static int 三转每日武勋上限;

    public static int 四转每日武勋上限;

    public static int 五转每日武勋上限;

    public static int 六转每日武勋上限;

    public static int 七转每日武勋上限;

    public static int 八转每日武勋上限;

    public static int 九转每日武勋上限;

    public static int 十转每日武勋上限;

    public static int 十一转每日武勋上限;

    public static int BatTatBuffKhiDangNhap;

    public static int 是否开启任务领取;

    public static int 补偿的任务物品ID;

    public static int CapDoNoiChuyenCuaTanThuKhiDangNhap;

    public static int CoBatNguoiChoiMayManHayKhong;

    public static int 异口同声开启中;

    public static int ThoiGianBatDauNguoiChoiMayMan;

    public static int PhutBatDauNguoiChoiMayMan;

    public static int GiayBatDauNguoiChoiMayMan;

    public static int ThoiGianKetThucNguoiChoiMayMan;

    public static string NoiDungNguoiChoiMayMan;

    public static int CoBatThuongGapDoiHayKhong;

    public static int GioBatDauThuongGapDoi;

    public static int PhutBatDauThuongGapDoi;

    public static int GiayBatDauThuongGapDoi;

    public static double HeSoKinhNghiemKhiThuongGapDoi;

    public static int HeSoTiLeRotVatPhamKhiThuongGapDoi;

    public static int HeSoVoHuanKhiThuongGapDoi;

    public static int ThoiGianKetThucThuongGapDoi;

    public static string NoiDungThongBaoThuongGapDoi;

    public static double HeSoKinhNghiemChoCapDuoi35;

    public static double HeSoKinhNghiemChoCapDuoi60;

    public static double HeSoKinhNghiemChoCapDuoi80;

    public static double HeSoKinhNghiemChoCapDuoi100;

    public static double HeSoKinhNghiemChoCapDuoi101;

    public static double HeSoKinhNghiemChoCapDuoi102;

    public static double HeSoKinhNghiemChoCapDuoi103;

    public static double HeSoKinhNghiemChoCapDuoi104;

    public static double HeSoKinhNghiemChoCapDuoi105;

    public static double HeSoKinhNghiemChoCapDuoi106;

    public static int CapKinhNghiemTuyChinh;

    public static double HeSoKinhNghiemTheoCapTuyChinh;

    public static List<int> 限制PK地图列表;

    public static List<int> 限时PK地图列表;

    public static int ThoiGianMoPKTrenBanDoGioiHan;

    public static int ThoiGianTatPKTrenBanDoGioiHan;

    public static int 限时地图是否开启;

    public static int 周末全天PK是否开启;

    public static List<int> 周末全天PK地图列表;

    public static int 工作日限时地图开PK时间;

    public static int 工作日限时地图关PK时间;

    public static int 工作日限时地图是否开启;

    public static int ThoiGianChuanBiChoTranChienMonPhai;

    public static int TongThoiGianTranChienMonPhai;

    public static int VoLamHuyetChienCoDuocMoKhong;

    public static int GioMoVoLamHuyetChien;

    public static int PhutMoVoLamHuyetCHien;

    public static int GiayMoVoLamHuyetChien;

    public static int 武林血战参战等级;

    public static int ThoiGianChuanBiVoLamHuyetChien;

    public static string PhanThuongThamGiaVoLamHuyetChien;

    public static int NhanVatVong1VoLamHuyetChien;

    public static int ThoiGianVong1VoLamHuyetChien;

    public static string PhanThuongVong1VoLamHuyetChien;

    public static int NhanVatVong2VoLamHuyetChien;

    public static int ThoiGianVong2VoLamHuyetChien;

    public static string PhanThuongVong2VoLamHuyetChien;

    public static int NhanVatVong3VoLamHuyetChien;

    public static int ThoiGianVong3VoLamHuyetChien;

    public static string PhanThuongVong3VoLamHuyetChien;

    public static int 武林血战进程;

    public static int 武林血战人数;

    public static ConcurrentDictionary<string, string> 仙魔大战掉线玩家;

    public static ConcurrentDictionary<int, 荣誉Class> 武林血战排行数据;

    public static ConcurrentDictionary<int, 荣誉Class> 杀人排行数据;

    public static List<门派排名> 门派排名数据;

    public static List<势力排名> 势力排名数据;

    public static List<武林排名> 武林排名数据;

    public static List<讨伐排名> 讨伐排名数据;

    public static int KhoangThoiGianXuLyGiuaCacGoiDuLieuCungLoai;

    public static List<int> LocLoaiGoiDuLieu;

    public static int BatGioiHanGoiDuLieu;

    public static int BatKyNangKhoa;

    public static int SoLanDungKyNangKhoa;

    public static int 坐标刷新时间;

    public static int 攻击时间控制;

    public static int SoLuongCashDongGop;

    public static int DiemDanhDuTuDongGopCash;

    public static int ChuyenNgheCanVuKhi;

    public static int GioiHanCapDoToiDa;

    public static int 发包单个物品大小;

    public static int 数据库单个物品大小;

    public static int 物品属性大小;

    public static int 外挂PK时间;

    public static double locklist2;

    public static int 每次狮吼功消耗元宝;

    public static string IPKetNoiTinCay;

    public static int 是否开启推广返利;

    public static int CongThemThuocTinhTheoNapTichLuy;

    public static int ThongBaoThuocTinhNapTichLuy;

    public static int 是否开启票红字;

    public static int 是否开启票红字2;

    public static int CoBatMaAnToanHayKhong;

    // Chỉ dùng cho môi trường local: cho phép tài khoản test đăng nhập từ
    // loopback dù FLD_REGIP là IP cũ. Mặc định 0 để giữ nguyên bảo mật.
    public static int ChoPhepIpLocalKhiTest;

    public static int CoBatXungDotThuocHayKhong;

    public static int 是否开启门战系统;

    public static int BatHeThongTranChienMonPhai;

    public static int KichHoatHeThongCongThanhChien;

    public static int ThoiLuongCongThanhChien;

    public static int ThoiGianChuanBiCongThanhChien;

    public static int GioMoCongThanhChien;

    public static int PhutMoCongThanhChien;

    public static int GiayMoCongThanhChien;

    public static int DangKyTranChienMonPhaiCanCash;

    public static int KhiHeThongTranChienMonPhaiDuocBat;

    public static int DiemKhiHeThongTranChienMonPhaiDuocBat;

    public static int ThoiGianGiayKichHoatHeThongChienMonPhai;

    public static int 胜利帮派ID;

    public static int SoLuongCashTieuHaoMoiLanPhanGiai;

    public static int SoKetNoiToiDaCuaCongDangNhapGame;

    public static int ThoiGianKetNoiToiDaCuaCongDangNhapGame;

    public static int 查非法物品;

    public static int 查非法物品操作;

    public static int 心跳检测开关;

    public static int CoBatThuongCapDoHayKhong;

    public static int 心跳检测时间阀值;

    public static int 心跳检测时长;

    public static int 安全模式消耗元宝;

    public static int 是否开启安全模式;

    public static string[] 安全模式时间;

    public static int 地下密路副本是否开启;

    public static string[] 地下密路副本时间;

    public static int CoBatThietLapTanThuKhiDangNhapHayKhong;

    public static int 登录器模式;

    public static int CapDoKhiDangNhap;

    public static int TangSachKhiCong;

    public static int CapDoChuyenChucKhiDangNhap;

    public static int SoLuongVangKhiDangNhap;

    public static int SoLuongKyNangKhiDangNhap;

    public static int ThietLapVoHuanKhiDangNhap;

    public static int DiemKhiCongThangThienKhiDangNhap;

    public static int TuDongPhanChiaChinhTa;

    public static int 银票兑换元宝;

    public static int 是否开启银票兑换元宝;

    public static int CoBatGoiQuaKhiDangNhapHayKhong;

    public static int CoBatTangKimTonPhuKhiDangNhapHayKhong;

    public static int CoBatTangSamVaMauKhiDangNhapHayKhong;

    public static int GoiQuaTangKhiChuyenChuc;

    public static int GoiTrangBiTangKhiDangNhap;

    public static int ChenhLechPhanThuongKhiNhanVatVuotCapQuai;

    public static int ChenhLechPhanThuongKhiQuaiVuotCapNhanVat;

    public static int ChenhLechKinhNghiemKhiNhanVatVuotCapQuai;

    public static int ChenhLechKinhNghiemKhiQuaiVuotCapNhanVat;

    public static int ChenhLechCapKhiTieuDietBoss;

    public static int 使用武勋丹上限;

    public static int 随机武勋丹最小;

    public static int 随机武勋丹最大;

    public static int CapDoToiDaKhiSuDungNgocKinhNghiem;

    public static List<int> CamTaoNhanVat;

    public static int 移动间隔时间;

    public static int 是否开启装备加解锁功能;

    public static int 装备加锁消耗元宝;

    public static int 装备解锁消耗元宝;

    public static int CoBatThuongKhiTuDanhAFKHayKhong;

    public static int ChuKyThoiGianThuongKhiTuDanhAFK;

    public static int CashThuongAFKThongThuong;

    public static int CashThuongAFKDanhChoHoiVien;

    public static int BonusThuongAFKThongThuong;

    public static int BonusThuongAFKDanhChoHoiVien;

    public static int VoHuanThuongAFKDanhChoHoiVien;

    public static int VangThuongAFKDanhChoHoiVien;

    public static int VangThuongAFKThongThuong;

    public static int VoHuanThuongAFKThongThuong;

    public static int GiamDoTrungThanhCuaThuCungKhiAFK;

    public static int CapDoYeuCauDeNhanThuongKhiTuDanhAFK;

    public static string KhoangThoiGianThuongAFKNhanDoi;

    public static int 购买武勋装备消耗武勋;

    public static int BOSS掉落物品数量下限;

    public static int BOSS掉落物品数量上限;

    public static int BOSS掉落元宝几率;

    public static int BOSS掉落元宝数量下限;

    public static int BOSS掉落元宝数量上限;

    public static int BOSS掉落钻石几率;

    public static int BOSS掉落钻石数量下限;

    public static int BOSS掉落钻石数量上限;

    public static int BOSS掉落金币几率;

    public static int BOSS掉落金币数量下限;

    public static int BOSS掉落金币数量上限;

    public static int BOSS掉落武勋几率;

    public static int BOSS掉落武勋数量下限;

    public static int BOSS掉落武勋数量上限;

    public static int BOSS掉落物品几率;

    public static int 是否开启公告掉落提示;

    public static int 是否支持扩展物品属性位数;

    public static int 安全挂机时间;

    public static double TyLeTienHoaCaoCapCuaLinhThu;

    public static double TyLeTienHoaBaoVatCuaLinhThu;

    public static double TyLeTienHoaTruyenThuyetCuaLinhThu;

    public static double TyLeTienHoaBinhThuongThanLinhCuaLinhThu;

    public static double TyLeTienHoaCaoCapThanLinhCuaLinhThu;

    public static double TyLeTienHoaBaoVatThanLinhCuaLinhThu;

    public static double TyLeTienHoaTruyenThuyetThanLinhCuaLinhThu;

    public static double TyLeTienHoaCaoCapCuaBiLoBaoChau;

    public static double TyLeTienHoaHiemCuaBiLoBaoChau;

    public static double TyLeTienHoaTruyenThuyetCuaBiLoBaoChau;

    public static double TyLeTienHoaCaoCapCuaHoaLongBaoChau;

    public static double TyLeTienHoaHiemCuaHoaLongBaoChau;

    public static double TyLeTienHoaTruyenThuyetCuaHoaLongBaoChau;

    public static string[] 增幅宠物ID;

    public static string[] TangCuongThuCungCaoCap;

    public static string[] TangCuongThuCungBaoVat;

    public static string[] TangCuongThuCungHuyenThoai;

    public static string[] TangCuongThuCungThanLinhThuong;

    public static string[] TangCuongThuCungThanLinhCaoCap;

    public static string[] TangCuongThuCungThanLinhBaoVat;

    public static string[] TangCuongThuCungThanLinhHuyenThoai;

    public static int PK掉耐久度;

    public static int 打怪掉耐久度;

    public static string 修炼药品;

    public static string 遗忘药品;

    public static string 皮皮岛药品;

    public static string 世外药品;

    public static int 单次交易元宝数量上限;

    public static int 帐号总元宝上限;

    public static int 元宝检测操作;

    public static int 是否开启武勋系统;

    public static int PK等级差;

    public static int 武勋保护等级;

    public static int 武勋保护数量;

    public static string 死亡减少武勋数量;

    public static string 死亡回收武勋数量;

    public static string 限制地图武勋掉落倍数;

    public static int LichSuKhoa;

    public static int LichSuVatPham;

    public static int LichSuDangNhap;

    public static int LichSuRoiDo;

    public static int LanDauTieuDiet;

    public static int LichSuMoHop;

    public static int LichSuCuaHang;

    public static int LichSuKho;

    public static int LichSuDungThuoc;

    public static int LichSuHopThanh;

    public static int LichSuTienHoa;

    public static int LichSuTruyenThu;

    public static int LichSuThe;

    public static int LichSuBachBaoCac;

    public static int LichSuCash;

    public static int LichSuVoCong;

    public static int ThoiGianLuuTruLichSu;

    public static int ThoiGianLuuTruThu;

    public static bool ChanIP;

    public static List<IPAddress> BipList;

    public static int 版本验证时间;

    public static bool 主Socket;

    public static string SocketState;

    public static bool NgatKetNoi;

    public static bool ThemVaoDanhSachLoc;

    public static int 世界时间;

    public static int W组队Id;

    public static int jlMsg;

    public static int week;

    public static int CoChoPhepTanCongNhanhKhong;

    public static int CoBatThongBaoHoanThanhKetHonKhong;

    public static int CoBatHoanThanhNhiemVuKhiNhanSuPhuKhong;

    public static int CapDoCanThietDeNhanSuPhu;

    public static int LoaiYeuCauDeNhanSuPhu;

    public static int SoLuongYeuCauDeNhanSuPhu;

    public static int ThoiGianNhiemVuNhanSuPhu;

    public static int SoLuongDongGopSuDo;

    public static int GioiHanNgheNghiep1;

    public static int GioiHanNgheNghiep2;

    public static int CapDoGioiHanNgheNghiep1;

    public static int CapDoGioiHanNgheNghiep2;

    public static int SoLuongGioiHanChoNgheNghiep1;

    public static int SoLuongGioiHanChoNgheNghiep2;

    public static double PhanTramGiamChoNgheNghiep1;

    public static double PhanTramGiamChoNgheNghiep2;

    public static int BatTatRuongKhoBauDatabase;

    public static int HocKyNangCheTaoVaDoThanhThao;

    public static int GiaTriDiemThanMatCuaCapDoi;

    public static int CoBatYeuCauVatPhamKhiToTinhKhong;

    public static int MaVatPhamCanDeToTinh;

    public static int MaVatPhamTangKhiKetHon;

    public static int 仙魔大战进程;

    public static int 仙魔大战时间;

    public static int 仙魔大战正分数;

    public static int 仙魔大战邪分数;

    public static int 仙魔大战正人数;

    public static int 仙魔大战邪人数;

    public static int TranChienTienMaCoMoKhong;

    public static int GioMoTranChienTienMa;

    public static int PhutMoTranChienTienMa;

    public static int GiayMoTranChienTienMa;

    public static int ThoiLuongTranChienTienMa;

    public static int ThoiGianChuanBiTranChienTienMa;

    public static int CoBatTangXacSuatHopThanhCuongHoaKhong;

    public static string NgayTrongTuanBatDauTinhNangHopThanhCuongHoa;

    public static int GioMoTinhNangTangXacSuatHopThanhCuongHoa;

    public static int GioKetThucTinhNangTangXacSuatHopThanhCuongHoa;

    public static int PhutTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa;

    public static int GiayTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa;

    public static double HeSoNhanXacSuatHopThanhCuongHoa;

    public static int 是否开启强化合成概率周;

    public static int GoiPhanThuongVoLamHuyetChien;

    public static int GoiPhanThuongHangNhat;

    public static int BatTatTinhNangCaCuocCashTrongDauTap;

    public static int SoLuongCuocMaNguoiChoiDuocPhep;

    public static float PhamViHieuLucCuaSan;

    public static int PhiToiThieuDeVaoTran;

    public static double TyLeHoaHongCuaSan;

    public static int 允许逃跑次数;

    public static int SauKhiTruHetDiemSeTruCash;

    public static int SauKhiTruHetDiemSeTruTien;

    public static int Eve90进程;

    public static int Eve90时间;

    public static int HopThanhCash;

    public static int 死亡恢复全部经验元宝数;

    public static int 死亡恢复固定经验元宝数;

    public static double 发送速度;

    public static string xiaoliu;

    public static double 接收速度;

    public static double CoSoPhatBaoLiXi;

    public static double HeSoNhanKinhNghiem;

    public static int TyLeThanhCongHapThuLinhHon;

    public static double HeSoNhanTien;

    public static int HeSoNhanKyNang;

    public static int TyLeThayTheThanhCongThuocTinh1;

    public static int TyLeThayTheThanhCongThuocTinh2;

    public static int TyLeThayTheThanhCongThuocTinh3;

    public static int TyLeThayTheThanhCongThuocTinh4;

    public static int TyLeRoiDo;

    public static int CoBatPhuHonKhong;

    public static int SoLuongPhuHonToiDa;

    public static int PhuHonTangSucChienDau;

    public static int PhuHonTangTanCong;

    public static int PhuHonTangPhongThu;

    public static double TyLeThanhCongLinhHonDau;

    public static double TyLeThanhCongLinhHonTrung;

    public static double TyLeThanhCongTuThan;

    public static double TyLeThanhCongCuonTuThan;

    public static double TyLeThanhCongPhuChuyenCuongHoa;

    public static double TyLeTienHoa2VuKhiVaGiap;

    public static int CuongHoaTangThemLucChien;

    public static double 首饰加工一成功率;

    public static double 首饰加工二成功率;

    public static double 首饰加工三成功率;

    public static double 首饰加工四成功率;

    public static double 首饰加工五成功率;

    public static double 首饰加工六成功率;

    public static double 首饰加工七成功率;

    public static double 首饰加工八成功率;

    public static double 首饰加工九成功率;

    public static double 首饰加工十成功率;

    public static double TyLeThanhCongRutTinh;

    public static int CongTacBachBaoCac;

    public static string DiaChiBachBaoCacCu;

    public static string 老百宝阁服务器IP;

    public static int CongMayChuBachBaoCacCu;

    public static string DiaChiBachBaoCacMoi;

    public static string 新百宝阁服务器IP;

    public static int CongMayChuBachBaoCacMoi;

    public static string IPMayChuXacThucTaiKhoan;

    public static int PortMayChuXacThucTaiKhoan;

    public static int CongMayChuTroChoi;

    public static int 游戏服务器端口2;

    public static int KenhVIP;

    public static int SoNguoiOnlineToiDa;

    public static int IDNhomMayChu;

    public static int IDMayChu;

    public static string TenMayChu;

    public static int 狮子吼ID;

    public static Queue 狮子吼List;

    public static ConcurrentDictionary<int, 门战数据> 门战数据list;

    public static ConcurrentDictionary<int, 门派战绩> 门派战绩list;

    public static int 吸怪数量;

    public static int 吸怪距离;

    public static int 引怪距离;

    public static int 怪物打人距离;

    public static int 群攻打怪距离;

    public static int 组队范围距离;

    public static int 移动坐标异常后反弹;

    public static int 开启实时坐标检测;

    public static int 是否开启实时坐标显示;

    public static int 实时检测距离;

    public static float 普通走;

    public static float 轻功一;

    public static float 轻功二;

    public static float 轻功三;

    public static int 实时移动时间;

    public static float 宠物普通走;

    public static float 韩轻功一;

    public static float 韩轻功二;

    public static float 韩轻功三;

    public static float 韩轻功四;

    public static int 伏魔洞副怪是否死亡;

    public static int 冰宫内城副怪是否死亡;

    public static int 天魔神宫大门是否死亡;

    public static int 天魔神宫东门是否死亡;

    public static int 攻城战进程;

    public static int 城门强化等级;

    public static int 攻城时间;

    public static int 狮子吼最大数;

    public static int BatTatTinhNangDoiCashSangDiem;

    public static int BatTatBangXepHangTieuDungBachBaoCac;

    public static string 充值榜第一名;

    public static string 充值榜第二名;

    public static string 充值榜第三名;

    public static string 充值榜第四名;

    public static string 充值榜第五名;

    public static string 充值榜第六名;

    public static string 充值榜第七名;

    public static string 充值榜第八名;

    public static string 充值榜第九名;

    public static string 充值榜第十名;

    public static int KhoaGioiVaTaiKhoan;

    public static int GioiHanCapKhiToDoi;

    public static int 特效道具ID;

    public static int ThongBaoDaiGiaDangNhap;

    public static int ThongBaoTop10DangNhap;

    public static int ThongBaoVIPDangNhap;

    public static string NoiDungThongBaiVIPKhiDangNhap;

    public static string NoiDungThongBaoDaiGiaKhiDangNhap;

    public static string NoiDungThongBaoTop10DangNhap;

    public static string BanDoVIP;

    public static string KhoaBanDo;

    public static string 每日武勋解锁地图;

    public static string BanDoChoPhepMoCuaHang;

    public static string SqlJl;

    public static int 元宝检测;

    public static int 装备最大数;

    public static int TuDongLuu;

    public static double 灵宠强化一阶段概率;

    public static double 灵宠强化二阶段概率;

    public static double 灵宠强化三阶段概率;

    public static double 灵宠强化四阶段概率;

    public static double 灵宠强化五阶段概率;

    public static double 灵宠强化六阶段概率;

    public static double 灵宠强化七阶段概率;

    public static double 灵宠强化八阶段概率;

    public static double 灵宠强化九阶段概率;

    public static double 灵宠强化十阶段概率;

    public static double 灵宠强化十一阶段概率;

    public static double 灵宠强化十二阶段概率;

    public static double 灵宠强化十三阶段概率;

    public static double 灵宠强化十四阶段概率;

    public static double 灵宠强化十五阶段概率;

    public static double 披风强化一阶段概率;

    public static double 披风强化二阶段概率;

    public static double 披风强化三阶段概率;

    public static double 披风强化四阶段概率;

    public static double 披风强化五阶段概率;

    public static double 披风强化六阶段概率;

    public static double 披风强化七阶段概率;

    public static double 披风强化八阶段概率;

    public static double 披风强化九阶段概率;

    public static double 披风强化十阶段概率;

    public static double 披风强化十一阶段概率;

    public static double 披风强化十二阶段概率;

    public static double 披风强化十三阶段概率;

    public static double 披风强化十四阶段概率;

    public static double 披风强化十五阶段概率;

    public static long 王龙的金币;

    public static int CoBatVuongLongKhong;

    public static double TyLeVangCuuTuyen;

    public static int 王龙地图ID;

    public static string 文件MD5;

    public static string 再造金刚石攻击;

    public static string 再造金刚石追伤;

    public static string 再造金刚石武功;

    public static string 再造金刚石命中;

    public static string 再造金刚石生命;

    public static string 再造寒玉石防御;

    public static string 再造寒玉石回避;

    public static string 再造寒玉石生命;

    public static string 再造寒玉石内功;

    public static string 再造寒玉石武防;

    public static double 武功防增加百分比;

    public static double 武功防降低百分比;

    public static double 武功攻击力百分比;

    public static double 攻减防加乘;

    public static double 武功减武防加乘;

    public static int BatTatMatKinhNghiemKhiChet;

    public static double TangTiLeKhiToDoi2Nguoi;

    public static double TangTiLeKhiToDoi3Nguoi;

    public static double TangTiLeKhiToDoi4Nguoi;

    public static double TangTiLeKhiToDoi5Nguoi;

    public static double TangTiLeKhiToDoi6Nguoi;

    public static double TangTiLeKhiToDoi7Nguoi;

    public static double TangTiLeKhiToDoi8Nguoi;

    public static double PhanTramTyLeRoiDoKhiNhom2Nguoi;

    public static double PhanTramTyLeRoiDoKhiNhom3Nguoi;

    public static double PhanTramTyLeRoiDoKhiNhom4Nguoi;

    public static double PhanTramTyLeRoiDoKhiNhom5Nguoi;

    public static double PhanTramTyLeRoiDoKhiNhom6Nguoi;

    public static double PhanTramTyLeRoiDoKhiNhom7Nguoi;

    public static double PhanTramTyLeRoiDoKhiNhom8Nguoi;

    public static double TangTiLeKhiBangPhaiCap4;

    public static double TangTiLeKhiBangPhaiCap5;

    public static double TangTiLeKhiBangPhaiCap6;

    public static double TangTiLeKhiBangPhaiCap7;

    public static double TangPhanTramKinhNghiemTuPhanThuongToDoi;

    public static double TangPhanTramTienTuPhanThuongToDoi;

    public static double TangPhanTramKinhNghiemTuCap1GioiThieu;

    public static double TangPhanTramKinhNghiemTuCap2GioiThieu;

    public static double TangPhanTramKinhNghiemTuCap3GioiThieu;

    public static double PhanTramTangKinhNghiemDanhChoVIP;

    public static double PhanTramTangKyNangDanhChoVIP;

    public static double PhanTramTangVangDanhChoVIP;

    public static double PhanTramTangTiLeHopThanhDanhChoVIP;

    public static double 医生PK距离;

    public static double 弓箭手PK距离;

    public static double 神女PK距离;

    public static double 梅柳真PK距离;

    public static double 其他职业PK距离;

    public static double 医生打怪距离;

    public static double 弓箭手打怪距离;

    public static double 神女打怪距离;

    public static double 梅柳真打怪距离;

    public static double 其他职业打怪距离;

    public static int TangTiLeRoiDoDanhChoVIP;

    public static int CuongHoaAoChoangCoTieuHaoCashHayKhong;

    public static int ToiDaCuongHoaGiap;

    public static int SoLuongCuongHoaToiDaCuaAoChoang;

    public static int SoLuongCashTieuHaoKhiCuongHoaAoChoang;

    public static int CuongHoaLinhThuCoTieuHaoHayKhong;

    public static int SoLuongCuongHoaToiDaCuaLinhThu;

    public static int SoLuongVuHoangBaoTieuHaoKhiCuongHoaLinhThu;

    public static int SoLuongBangPhachThuyNgocTieuHaoKhiCuongHoaLinhThu;

    public static double 天关经验提高百分比基数;

    public static double 天关经验提高百分比递增;

    public static int 天关物品爆率提高基数;

    public static int 天关物品爆率提高递增;

    public static int 装备提真消耗;

    public static int 装备提真数量;

    public static string 世界BOSS奖励物品;

    public static string VatPhamThuongKhiThamGiaTranChienMonPhai;

    public static string 随机BOSS出现时间表;

    public static int CoBatTinhNangXemBoiKhong;

    public static int CoBatTinhNangXemBoiNPCKhong;

    public static int PhiXemBoiBangCash;

    public static int PhiXemBoiBangVang;

    public static ConcurrentDictionary<int, CraftingItemRecipe> 制作物品列表;

    public static ConcurrentDictionary<int, AlchemyItemRecipe> 制药物品列表;

    public static string[] RanString;

    public static string LenhDongGopCash;

    public static string[] PhanThuongDanhHieu1MonPhai;

    public static string[] PhanThuongDanhHieu2MonPhai;

    public static string[] PhanThuongDanhHieu3MonPhai;

    public static string[] PhanThuongHoaHongHangNhat;

    public static string[] PhanThuongHoaHongHangNhi;

    public static string[] PhanThuongHoaHongHangBa;

    public static string[] PhanThuongHoaHongHangTu;

    public static string[] PhanThuongHoaHongHangNam;

    public static string[] GioiHanCapDoBanDo;

    public static string[] SoLuongCuongHoaLonHonSeGuiThongBaoNhanh;

    public static string MaPhanKhu;

    public static 攻城战 攻城;

    public static object 地面物品Lock;

    public static object 开箱Lock;

    public static ConcurrentDictionary<int, double> lever;

    public static ConcurrentDictionary<int, 武勋加成类> Wxlever;

    public static ConcurrentDictionary<int, 公告类> 公告;

    public static ConcurrentDictionary<int, LevelRewardTier> 等级奖励;

    public static ConcurrentDictionary<int, BotLevelRewardTier> 假人等级奖励;

    public static ConcurrentDictionary<int, ArenaPointRewardTier> 比武泡点奖励;

    public static ConcurrentDictionary<int, BattleRoyaleRewardTier> 大乱斗奖励;

    public static ConcurrentDictionary<int, 石头属性调整类> 石头属性调整;

    public static ConcurrentDictionary<int, 气功加成属性> 气功加成;

    public static ConcurrentDictionary<int, 物品兑换类> 物品兑换;

    public static ConcurrentDictionary<int, 神器兑换类> 神器兑换;

    public static ConcurrentDictionary<int, 职业系数类> 职业系数数据;

    public static ConcurrentDictionary<long, LoaiVatPhamTrenMatDat> ItmeTeM;

    public static ConcurrentDictionary<int, MonSterClss> MonSter;

    public static ConcurrentDictionary<int, ItmeClass> Itme;

    public static ConcurrentDictionary<int, LoaiVoCong> TBL_KONGFU;

    public static ConcurrentDictionary<int, 组队Class> W组队;

    public static ConcurrentDictionary<int, 物品回收类> 物品回收数据;

    public static ConcurrentDictionary<int, EquipmentAttributeRerollRule> 装备洗髓系统;

    public static ConcurrentDictionary<int, FirstDropRewardRecord> 装备首爆;

    public static ConcurrentDictionary<int, HeroClassWeaponRule> 英雄职业武器系统;

    public static ConcurrentDictionary<int, CumulativeRechargeRewardTier> 累计充值称号;

    public static ConcurrentDictionary<string, 冲关地图类> 冲关地图list;

    public static 帮派战_血战 血战;

    public static 帮派战_门战 帮战;

    public static List<ShopClass> Shop;

    public static List<ItemCombinationRule> Daoj;

    public static List<检查物品类> 物品检查;

    public static List<KillClass> Kill;

    public static List<DropClass> Drop;

    public static List<DropClass> Drop_GS;

    public static List<DropClass> BossDrop;

    public static List<OpenClass> Open;

    public static List<MoveClass> Mover;

    public static List<坐标Class> 移动;

    public static ConcurrentDictionary<int, 兑换码Class> 兑换码;

    public static List<攻城怪物> 攻城怪物列表;

    public static List<伏魔洞怪物> 伏魔洞怪物列表;

    public static List<冰宫内城怪物> 冰宫内城怪物列表;

    public static List<活动副本怪物> 活动副本怪物列表;

    public static List<ItemSellClass> 套装数据;

    public static 仙魔大战Class 仙魔大战;

    public static string VatPhamThuongKhiThangTLC;

    public static string VatPhamThuongKhiThamGiaTLC;

    public static string VatPhamThuongKhiThangTranChienTienMa;

    public static string VatPhamThuongKhiThuaTranChienTienMa;

    public static string VatPhamThuongKhiHoaTranChienTienMa;

    public static string VatPhamThuongThangLoiThienMa;

    public static string VatPhamThuongThatBaiThienMa;

    public static string VatPhamCanDeHopThanhVuKhi;

    public static string VatPhamCanDeHopThanhTrangBi;

    public static List<ChouJiangClass> ChouJiang;

    public static List<累充系统> 累充数据;

    public static ConcurrentDictionary<int, 安全区Class> 地图安全区;

    public static List<坐标Class> 对练区;

    public static List<坐标Class> 仙魔大战区域;

    public static List<坐标Class> 攻城战区域;

    public static List<坐标Class> 势力战区域;

    public static List<坐标Class> 帮战区;

    public static EvePVPClass EVEPVP;

    public static Players 擂台赛甲方;

    public static Players 擂台赛乙方;

    public static List<int> BOSSListTime;

    private static System.Timers.Timer BOSS时间计时器;

    public static bool BOSSTIME;

    public static int Log;

    // Bật transport logging nền cho các packet client↔GS cần đối chiếu.
    public static int LogPak = 1;

    // Trace sâu các packet tần suất cao (combat/status/movement).  Mặc định
    // tắt để Form1.WriteLine không làm nghẽn luồng xử lý sau khi nhân vật
    // hồi sinh; bật = 1 cho một phiên bắt packet có chủ đích.
    public static int V25HighFrequencyTrace = 0;

    // Pak-log (Form1.WriteLine type 7 → logs\封包_*.txt) phải chạy ngay từ khi GS start,
    // không phụ thuộc menu chuột phải (jllog mặc định 0 làm mọi trace RAWRX/TXFULL tắt).
    public static int jllog = 1;

    public static int 验证服务器log;

    public static ScriptClass 脚本;

    public static Connect conn;

    public static int AutGC;

    public static string 冲关地图;

    public static int 每次消耗的数量;

    public static int 每次再造消耗设置;

    public static int 平砍间隔时间;

    public static double 强化一合成率;

    public static double 强化二合成率;

    public static double 强化三合成率;

    public static double 强化四合成率;

    public static double 强化五合成率;

    public static double 强化六合成率;

    public static double 强化七合成率;

    public static double 强化八合成率;

    public static double 强化九合成率;

    public static double 强化十合成率;

    public static double 强化十一合成率;

    public static double 强化十二合成率;

    public static double 强化十三合成率;

    public static double 强化十四合成率;

    public static double 强化十五合成率;

    public static double 水晶取玉符强1;

    public static double 水晶取玉符强2;

    public static double 水晶取玉符强3;

    public static double 水晶取玉符强4;

    public static double 水晶取玉符强5;

    public static double 水晶取玉符强6;

    public static double 水晶取玉符强7;

    public static double 水晶取玉符强8;

    public static double 水晶取玉符强9;

    public static double 水晶取玉符强10;

    public static double 至尊取玉符强11;

    public static double 至尊取玉符强12;

    public static double 至尊取玉符强13;

    public static double 至尊取玉符强14;

    public static double 至尊取玉符强15;

    public static int CoBatCoCheLuuKinhNghiemLenDatabaseHayKhong;

    public static double CoSoBangKinhNghiemNangCap;

    public static string[] PhanThuongDanhHieuToiCaoVoThuong;

    public static string[] PhanThuongDanhHieuVoSongTrenTheGioi;

    public static string[] PhanThuongDanhHieuXungBaThienHa;

    public static string[] PhanThuongDanhHieuAnhHungCoDoc;

    public static string[] PhanThuongDanhHieuAnhHungHaoKiet;

    public static string[] 全套强12增加属性;

    public static string[] 全套强13增加属性;

    public static string[] 全套强14增加属性;

    public static string[] 全套强15增加属性;

    public static double 刺客攻击倍数;

    public static double 弓手攻击倍数;

    public static int 武器十五阶段添加攻击;

    public static int 武器十六阶段添加攻击;

    public static int 武器十七阶段添加攻击;

    public static int 武器十八阶段添加攻击;

    public static int 武器十九阶段添加攻击;

    public static int 武器二十阶段添加攻击;

    public static string 清理绑定背包命令;

    public static int 讨伐伤害排行1;

    public static int 讨伐伤害排行2;

    public static int 讨伐伤害排行3;

    public static string 讨伐账号排行1;

    public static string 讨伐账号排行2;

    public static string 讨伐账号排行3;

    public static int 是否开启打坐打怪;

    public static double TyLePhongThuCuaQuai;

    public static double TyLeTanCongCuaQuai;

    public static string 换线命令;

    public static string 发红包命令;

    public static string 发红包公告;

    public static string 抢红包命令;

    public static bool 是否有人发红包;

    public static int 红包检测时间;

    public static int 冲关地图模式切换;

    public static int 坐牢系统是否开启;

    public static string 监狱地图;

    public static int 坐牢善恶;

    public static int 坐牢善恶恢复间隔;

    public static int 坐牢恢复善恶值;

    public static string 坐牢回城坐标;

    public static string 坐牢杀人公告;

    public static string 刑满释放公告;

    public static int 斗神称号激活方式;

    public static int 斗神称号需要数量;

    public static int PhatThongBaoTheLucChienSangMayChuKhac;

    public static int ChienTranhPheCungIPKhongTinhDiem;

    public static int 势力战进程;

    public static int 势力战正分数;

    public static int 势力战邪分数;

    public static int 势力战正派参战人数;

    public static int 势力战邪派参战人数;

    public static int TheLucChienCoDuocMoHayKhong;

    public static int DiemKhoiDauTheLucChien;

    public static int DemNguocMoTLCGiay;

    public static string CaiDatTheLucChien;

    public static int TuDongDaNguoiKhiMoTLC;

    public static string CaiDatDaNguoiTLC;

    public static int DiemNhanDuocKhiTieuDietQuaiLonTrongTLC;

    public static int DiemNhanDuocKhiTieuDietQuaiNhoTrongTLC;

    public static List<KeyValuePair<int, int>> 势力战踢人方案;

    public static ConcurrentDictionary<int, 势力战场次> 所有势力战场次;

    public static int 势力战参加最低转职;

    public static int 势力战参加最高转职;

    public static int 势力战类型;

    public static int ThoiGianChienDauTheLucChien;

    public static int ThoiGianChuanBiTheLucChien;

    public static EventClass eve;

    public static ConcurrentDictionary<string, Players> 申请势力人物列表;

    public static int 势力战正派申请人数;

    public static int 势力战邪派申请人数;

    public static string 势力怪暴热血石;

    public static ConcurrentDictionary<string, EventTopClass> EventTop;

    public static ConcurrentDictionary<string, 比武泡点TopClass> 比武泡点Top;

    public static ConcurrentDictionary<string, 大乱斗TopClass> 大乱斗Top;

    public static int CoBatHoatDongOanTuTiKhong;

    public static string 回收命令;

    public static string LenhOanTuTi;

    public static int 石头总元宝数;

    public static int 剪刀总元宝数;

    public static int 布总元宝数;

    public static int TyLeHoanTraCuaOanTuTi;

    public static int HeSoNhanCashCuaOanTuTi;

    public static int 剪刀石头布元开奖;

    public static int DemNguocOanTuTi;

    public static int MucCuocToiDaCuaOanTuTi;

    public static int MucCuocToiThieuCuaOanTuTi;

    public static 猜拳系统 猜拳;

    public static double TyLeHopThanhThuocTinh1;

    public static double TyLeHopThanhThuocTinh2;

    public static double TyLeHopThanhThuocTinh3;

    public static double TyLeHopThanhThuocTinh4;

    public static int CoBatHeThongMoiVaoBietThuKhong;

    public static string IDVatPhamMoiVaoBietThu;

    public static string LenhMoiVaoBietThu;

    public static int GioiHanIPKhiMoiVaoBietThu;

    public static int SoNguoiDuocMoiVaoBietThu;

    public static string[] CongTacThongBaoRoiDoMoHopGietNguoi;

    public static string[] NoiDungThongBaoRoiDoMoHopGietNguoi;

    public static string[] MauThongBaoRoiDoMoHopVaGietNguoi;

    public static string NgayTrongTuanBatDauCongThanhChien;

    public static string NgayTrongTuanMoTLC;

    public static string NgayTrongTuanMoTranChienTienMa;

    public static double 属性阶段一合成率;

    public static double 属性阶段二合成率;

    public static double 属性阶段三合成率;

    public static double 属性阶段四合成率;

    public static double 属性阶段五合成率;

    public static double 属性阶段六合成率;

    public static double 属性阶段七合成率;

    public static double 属性阶段八合成率;

    public static double 属性阶段九合成率;

    public static double 属性阶段十合成率;

    public static double 水晶属性阶段一合成率;

    public static double 水晶属性阶段二合成率;

    public static double 水晶属性阶段三合成率;

    public static double 水晶属性阶段四合成率;

    public static double 水晶属性阶段五合成率;

    public static double 水晶属性阶段六合成率;

    public static double 水晶属性阶段七合成率;

    public static double 水晶属性阶段八合成率;

    public static double 水晶属性阶段九合成率;

    public static double 水晶属性阶段十合成率;

    public static int TienNangCapBangCap2;

    public static int TienNangCapBangCap3;

    public static int TienNangCapBangCap4;

    public static int TienNangCapBangCap5;

    public static int TienNangCapBangCap6;

    public static int TienNangCapBangCap7;

    public static int 武勋掉落限制;

    public static int 武勋掉落数量;

    public static int CoChuyenDoiKieuDangCanhHayKhong;

    public static int CoBatCanhSauLungHayKhong;

    public static int 比武泡点进程;

    public static int DemNguocCamDiemTrongDauVo;

    public static int TongThoiGianCamDiemTrongDauVo;

    public static int CoBatCamDiemTrongDauVoKhong;

    public static double CoSoEXPTrongDauVo;

    public static int CoSoCashChoCamDiemDauVo;

    public static int ThoiGianCamDiemDauVoBangCash;

    public static int CoSoVoHocChoCamDiemDauVo;

    public static int CoSoVangChoCamDiemDauVo;

    public static int GioMoCamDiemTrongDauVo;

    public static int PhutMoCamDiemTrongDauVo;

    public static int GiayMoCamDiemTrongDauVo;

    public static int CamHoiMauTrongSuKien;

    public static string NgayTrongTuanMoCamDiemDauVo;

    public static 比武泡点系统 比武泡点;

    public static int CoBatDauVoCucHanKhong;

    public static int GioMoDauVoCucHan;

    public static int PhutMoDauVoCucHan;

    public static int GiayMoDauVoCucHan;

    public static int SoNguoiToiDaTrongDauVoCucHan;

    public static string NgayTrongTuanMoDauVoCucHan;

    public static string VatPhamThuongKhiThangDauVoCucHan;

    public static string VatPhamThuongKhiThamGiaDauVoCucHan;

    public static string sql;

    public static 红包雨系统 红包雨;

    public static string ThuTrongTuanMoMuaLiXi;

    public static string VatPhamThuongMuaLiXi;

    public static int MuaBaoLiXiDaDuocMoChua;

    public static int GioBatDauMuaBaoLiXi;

    public static int PhutBatDauMuaLiXi;

    public static int GiayBatDauMuaLiXi;

    public static int DemNguocMuaLiXi;

    public static int TongThoiGianMuaLiXi;

    public static int CashKichHoatMuaLiXi;

    public static int SoCashNhoNhatTrongMuaLiXi;

    public static int SoCashLonNhatTrongMuaLiXi;

    public static int VoHuanKichHoatMuaLiXi;

    public static int VoHuanNhoNhatTrongMuaLiXi;

    public static int VoHuanLonNhatTrongMuaLiXi;

    public static int RoiVatPhamKhiMoMuaLiXi;

    public static int 红包雨进程;

    public static bool BatKetNoiNhanh;

    public static int SoLanGioiHanKetNoiNhanh;

    public static int ThoiGianGioiHanKetNoiNhanh;

    public static BossClass 南林钟离;

    public static int 南林钟离开关;

    public static string 南林钟离时间;

    public static int 南林钟离总时间;

    public static string 南林钟离一参数;

    public static int ThoiGianLamMoiThongBao;

    public static int ThoiGianLamMoiBangXepHang;

    public static 大乱斗系统 大乱斗;

    public static string ThuTrongTuanBatDauDaiLoanDau;

    public static int 大乱斗进程;

    public static int DemNguocDaiLoanDau;

    public static int TongThoiGianDaiLoanDau;

    public static int DaiLoanDauCoDuocMoChua;

    public static int GioBatDauCuaDaiLoanDau;

    public static int PhutBatDauCuaDaiLoanDau;

    public static int GiayBatDauCuaDaiLoanDau;

    public static int MuocThamGiaDauLoanDau;

    public static string VatPhamThuongKhiThamGiaDaiLoanDau;

    public static int CoBatVuNoDienRongCuaYamaHayKhong;

    public static int KhoangCachVuNoCuaYama;

    public static int TyLeGiamSatThuongCuaYama;

    public static ICompetitionServeice 极限比武台服务;

    public static int 假人加入门派;

    public static int 假人自动结婚;

    public static string[] 假人帮派数据一;

    public static string[] 假人帮派数据二;

    public static string[] 假人帮派数据三;

    public static string[] 假人帮派数据四;

    public static string[] 假人帮派数据五;

    public static void 讨伐发奖励()
    {
        try
        {
            讨伐伤害排行1 = 0;
            讨伐伤害排行2 = 0;
            讨伐伤害排行3 = 0;
            讨伐账号排行1 = "";
            讨伐账号排行2 = "";
            讨伐账号排行3 = "";
            int num = 0;
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.TongSatThuongKhiDanhBoss >= 1)
                {
                    num++;
                }
            }
            foreach (Players value2 in allConnectedChars.Values)
            {
                value2.CoDuocXepHangKhong = 0;
            }
            if (num >= 1)
            {
                全局提示("系统提示", 20, "本届副本战参加人数:" + num + "人");
                int num2 = 0;
                for (num2 = 0; num2 < 31; num2++)
                {
                    if (num2 == 1)
                    {
                        foreach (Players value3 in allConnectedChars.Values)
                        {
                            if (value3.TongSatThuongKhiDanhBoss >= 讨伐伤害排行1 && value3.TongSatThuongKhiDanhBoss > 0 && value3.CoDuocXepHangKhong == 0)
                            {
                                讨伐伤害排行1 = value3.TongSatThuongKhiDanhBoss;
                                讨伐账号排行1 = value3.Userid;
                            }
                        }
                        foreach (Players value4 in allConnectedChars.Values)
                        {
                            if (讨伐账号排行1 == value4.Userid)
                            {
                                value4.CoDuocXepHangKhong = 1;
                            }
                        }
                    }
                    if (num2 == 2)
                    {
                        foreach (Players value5 in allConnectedChars.Values)
                        {
                            if (value5.TongSatThuongKhiDanhBoss >= 讨伐伤害排行2 && value5.TongSatThuongKhiDanhBoss > 0 && value5.CoDuocXepHangKhong == 0)
                            {
                                讨伐伤害排行2 = value5.TongSatThuongKhiDanhBoss;
                                讨伐账号排行2 = value5.Userid;
                            }
                        }
                        foreach (Players value6 in allConnectedChars.Values)
                        {
                            if (讨伐账号排行2 == value6.Userid)
                            {
                                value6.CoDuocXepHangKhong = 1;
                            }
                        }
                    }
                    if (num2 != 3)
                    {
                        continue;
                    }
                    foreach (Players value7 in allConnectedChars.Values)
                    {
                        if (value7.TongSatThuongKhiDanhBoss >= 讨伐伤害排行3 && value7.TongSatThuongKhiDanhBoss > 0 && value7.CoDuocXepHangKhong == 0)
                        {
                            讨伐伤害排行3 = value7.TongSatThuongKhiDanhBoss;
                            讨伐账号排行3 = value7.Userid;
                        }
                    }
                    foreach (Players value8 in allConnectedChars.Values)
                    {
                        if (讨伐账号排行3 == value8.Userid)
                        {
                            value8.CoDuocXepHangKhong = 1;
                        }
                    }
                }
            }
            if (讨伐账号排行1.Length >= 1)
            {
                Players players = 检查玩家(讨伐账号排行1);
                if (players != null)
                {
                    int num3 = players.GetInventoryEmptySlotPosition();
                    if (num3 >= 0)
                    {
                        全局提示("系统提示", 20, "恭喜玩家[" + players.UserName + "]赢得本局副本之战第一名");
                        players.AddItemWithAttributes(1000001595, num3, 15, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
                    }
                    else
                    {
                        players.系统提示("没有空位，本次没有获得奖励！", 10, "提示");
                    }
                }
            }
            if (讨伐账号排行2.Length >= 1)
            {
                Players players2 = 检查玩家(讨伐账号排行2);
                if (players2 != null)
                {
                    int num4 = players2.GetInventoryEmptySlotPosition();
                    if (num4 >= 0)
                    {
                        players2.AddItemWithAttributes(1000001595, num4, 13, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
                        全局提示("系统提示", 20, "恭喜玩家[" + players2.UserName + "]赢得本局副本之战第二名");
                    }
                    else
                    {
                        players2.系统提示("没有空位，本次没有获得奖励！", 10, "提示");
                    }
                }
            }
            if (讨伐账号排行3.Length < 1)
            {
                return;
            }
            Players players3 = 检查玩家(讨伐账号排行3);
            if (players3 != null)
            {
                int num5 = players3.GetInventoryEmptySlotPosition();
                if (num5 >= 0)
                {
                    全局提示("系统提示", 20, "恭喜玩家[" + players3.UserName + "]赢得本局副本之战第三名");
                    players3.AddItemWithAttributes(1000001595, num5, 10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
                }
                else
                {
                    players3.系统提示("没有空位，本次没有获得奖励！", 10, "提示");
                }
            }
        }
        catch
        {
            Form1.WriteLine(1, "发奖励错误 ");
        }
    }

    public static void 更新所有排行数据()
    {
        try
        {
            武林血战排行数据.Clear();
            DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  top  10  *  FROM  荣誉系统排行  where  FLD_类型  =  4 and FLD_FQ='" + MaPhanKhu + "' Order  By  FLD_分数  Desc");
            if (dBToDataTable != null && dBToDataTable.Rows.Count != 0)
            {
                for (int i = 0; i < dBToDataTable.Rows.Count; i++)
                {
                    武林血战排行数据.TryAdd(i, new 荣誉Class
                    {
                        人物名 = dBToDataTable.Rows[i]["FLD_人物名"].ToString(),
                        帮派 = dBToDataTable.Rows[i]["FLD_帮派"].ToString(),
                        职业 = (int)dBToDataTable.Rows[i]["FLD_职业"],
                        势力 = (int)dBToDataTable.Rows[i]["FLD_势力"],
                        等级 = (int)dBToDataTable.Rows[i]["FLD_等级"],
                        分数 = (int)dBToDataTable.Rows[i]["FLD_分数"],
                        类型 = 4
                    });
                }
            }
            dBToDataTable.Dispose();
            杀人排行数据.Clear();
            DataTable dBToDataTable2 = DBA.GetDBToDataTable("SELECT  top  10  *  FROM  荣誉系统排行  where  FLD_类型  =  6  and FLD_FQ='" + MaPhanKhu + "' Order  By  FLD_分数  Desc");
            if (dBToDataTable2 != null && dBToDataTable2.Rows.Count != 0)
            {
                for (int j = 0; j < dBToDataTable2.Rows.Count; j++)
                {
                    杀人排行数据.TryAdd(j, new 荣誉Class
                    {
                        人物名 = dBToDataTable2.Rows[j]["FLD_人物名"].ToString(),
                        帮派 = dBToDataTable2.Rows[j]["FLD_帮派"].ToString(),
                        职业 = (int)dBToDataTable2.Rows[j]["FLD_职业"],
                        势力 = (int)dBToDataTable2.Rows[j]["FLD_势力"],
                        等级 = (int)dBToDataTable2.Rows[j]["FLD_等级"],
                        分数 = (int)dBToDataTable2.Rows[j]["FLD_分数"],
                        类型 = 6
                    });
                }
            }
            dBToDataTable2.Dispose();
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "更新所有排行数据错误" + ex.Message);
        }
    }

    public static void 发送全服大武圣称号获得消息(string name, int zx)
    {
        try
        {
            byte[] array = Converter.hexStringToByte("AA55BA0060000051B400010000000A000000BC17000000000000000000000000000000000000000000000000000033300000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
            byte[] bytes = Encoding.Default.GetBytes(name);
            Buffer.BlockCopy(bytes, 0, array, 46, bytes.Length);
            if (zx == 2)
            {
                Buffer.BlockCopy(BitConverter.GetBytes(6077), 0, array, 18, 2);
            }
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.Client != null)
                {
                    Buffer.BlockCopy(BitConverter.GetBytes(value.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
                    value.Client.Send(array, array.Length);
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "World发送全服武勋称号获得消息数据出错![" + name + "]" + ex.Message);
        }
    }

    public static void 发送全服武勋称号获得消息(string name, int zx)
    {
        try
        {
            byte[] array = Converter.hexStringToByte("AA55C200E8040051B400010000000A00000064110000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
            byte[] bytes = Encoding.Default.GetBytes(name);
            Buffer.BlockCopy(bytes, 0, array, 46, bytes.Length);
            if (zx == 1)
            {
                Buffer.BlockCopy(BitConverter.GetBytes(4451), 0, array, 18, 2);
            }
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.Client != null)
                {
                    Buffer.BlockCopy(BitConverter.GetBytes(value.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
                    value.Client.Send(array, array.Length);
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "World发送全服武勋称号获得消息数据出错![" + name + "]" + ex.Message);
        }
    }

    public static int 计算玩家下注结果(int 分数1, int 分数2, int 专场代码)
    {
        int num = RNG.Next(0, 9) + 分数1 + 分数2;
        try
        {
            int num2 = 0;
            int num3 = 0;
            foreach (Players value in allConnectedChars.Values)
            {
                if (!value.Client.挂机 && value.CoDatCuocKhong && value.MaPhienDatCuoc == 专场代码)
                {
                    if (value.DatCuocChanLe == "单")
                    {
                        num2++;
                    }
                    else
                    {
                        num3++;
                    }
                }
            }
            if (num % 2 == 0)
            {
                if (num3 != 0 && num2 != 0)
                {
                    int num4 = (int)((double)(num2 * SoLuongCuocMaNguoiChoiDuocPhep) * (1.0 - TyLeHoaHongCuaSan) / (double)num3);
                    foreach (Players value2 in allConnectedChars.Values)
                    {
                        if (!value2.Client.挂机 && value2.CoDatCuocKhong && value2.MaPhienDatCuoc == 专场代码)
                        {
                            if (value2.DatCuocChanLe == "双")
                            {
                                value2.检察元宝数据(num4, 1, "下注");
                                value2.系统提示("恭喜你，这回出的是【双】数。", 13, "系统提示");
                                RxjhClass.百宝记录(value2.Userid, value2.UserName, 0.0, "押注赢", 1, num4, MaPhanKhu);
                            }
                            else
                            {
                                value2.检察元宝数据(SoLuongCuocMaNguoiChoiDuocPhep, 0, "下注");
                                value2.系统提示("手气真差，这回出的是【双】数。", 13, "系统提示");
                                RxjhClass.百宝记录(value2.Userid, value2.UserName, 0.0, "押注输", 1, SoLuongCuocMaNguoiChoiDuocPhep, MaPhanKhu);
                            }
                            value2.DatCuocChanLe = string.Empty;
                            value2.MaPhienDatCuoc = 0;
                            value2.CoDatCuocKhong = false;
                            value2.TrangThaiTaiKhoanCash = false;
                        }
                    }
                }
                else if (num2 == 0)
                {
                    foreach (Players value3 in allConnectedChars.Values)
                    {
                        if (!value3.Client.挂机 && value3.CoDatCuocKhong && value3.MaPhienDatCuoc == 专场代码)
                        {
                            if (value3.DatCuocChanLe == "双")
                            {
                                value3.检察元宝数据((int)((double)SoLuongCuocMaNguoiChoiDuocPhep * TyLeHoaHongCuaSan), 0, "下注");
                                value3.系统提示("由于本场无人压【单】数,系统将扣除压【双】数玩家手续费" + (int)((double)SoLuongCuocMaNguoiChoiDuocPhep * TyLeHoaHongCuaSan) + "元宝！", 13, "系统提示");
                                RxjhClass.百宝记录(value3.Userid, value3.UserName, 0.0, "押注手续费", 1, (int)((double)SoLuongCuocMaNguoiChoiDuocPhep * TyLeHoaHongCuaSan), MaPhanKhu);
                            }
                            value3.DatCuocChanLe = string.Empty;
                            value3.MaPhienDatCuoc = 0;
                            value3.CoDatCuocKhong = false;
                            value3.TrangThaiTaiKhoanCash = false;
                        }
                    }
                }
                else if (num3 == 0)
                {
                    foreach (Players value4 in allConnectedChars.Values)
                    {
                        if (!value4.Client.挂机 && value4.CoDatCuocKhong && value4.MaPhienDatCuoc == 专场代码)
                        {
                            if (value4.DatCuocChanLe == "单")
                            {
                                value4.检察元宝数据(SoLuongCuocMaNguoiChoiDuocPhep, 0, "下注");
                                value4.系统提示("手气真差,这回出的是【双】数。", 13, "系统提示");
                                RxjhClass.百宝记录(value4.Userid, value4.UserName, 0.0, "押注输", 1, SoLuongCuocMaNguoiChoiDuocPhep, MaPhanKhu);
                            }
                            value4.DatCuocChanLe = string.Empty;
                            value4.MaPhienDatCuoc = 0;
                            value4.CoDatCuocKhong = false;
                            value4.TrangThaiTaiKhoanCash = false;
                        }
                    }
                }
            }
            else if (num2 != 0 && num3 != 0)
            {
                int num5 = (int)((double)(num3 * SoLuongCuocMaNguoiChoiDuocPhep) * (1.0 - TyLeHoaHongCuaSan) / (double)num2);
                foreach (Players value5 in allConnectedChars.Values)
                {
                    if (!value5.Client.挂机 && value5.CoDatCuocKhong && value5.MaPhienDatCuoc == 专场代码)
                    {
                        if (value5.DatCuocChanLe == "单")
                        {
                            value5.检察元宝数据(num5, 1, "下注");
                            value5.系统提示("恭喜你，这回出的是【单】数。", 13, "系统提示");
                            RxjhClass.百宝记录(value5.Userid, value5.UserName, 0.0, "押注赢", 1, num5, MaPhanKhu);
                        }
                        else
                        {
                            value5.检察元宝数据(SoLuongCuocMaNguoiChoiDuocPhep, 0, "下注");
                            value5.系统提示("手气真差，这回出的是【单】数。", 13, "系统提示");
                            RxjhClass.百宝记录(value5.Userid, value5.UserName, 0.0, "押注输", 1, SoLuongCuocMaNguoiChoiDuocPhep, MaPhanKhu);
                        }
                        value5.DatCuocChanLe = string.Empty;
                        value5.MaPhienDatCuoc = 0;
                        value5.CoDatCuocKhong = false;
                        value5.TrangThaiTaiKhoanCash = false;
                    }
                }
            }
            else if (num3 == 0)
            {
                foreach (Players value6 in allConnectedChars.Values)
                {
                    if (!value6.Client.挂机 && value6.CoDatCuocKhong && value6.MaPhienDatCuoc == 专场代码)
                    {
                        if (value6.DatCuocChanLe == "单")
                        {
                            value6.检察元宝数据((int)((double)SoLuongCuocMaNguoiChoiDuocPhep * TyLeHoaHongCuaSan), 0, "下注");
                            value6.系统提示("由于本场无人压【双】数,系统将扣除压【单】数玩家手续费" + (int)((double)SoLuongCuocMaNguoiChoiDuocPhep * TyLeHoaHongCuaSan) + "元宝。", 13, "系统提示");
                            RxjhClass.百宝记录(value6.Userid, value6.UserName, 0.0, "押注手续费", 1, (int)((double)SoLuongCuocMaNguoiChoiDuocPhep * TyLeHoaHongCuaSan), MaPhanKhu);
                        }
                        value6.DatCuocChanLe = string.Empty;
                        value6.MaPhienDatCuoc = 0;
                        value6.CoDatCuocKhong = false;
                        value6.TrangThaiTaiKhoanCash = false;
                    }
                }
            }
            else if (num2 == 0)
            {
                foreach (Players value7 in allConnectedChars.Values)
                {
                    if (!value7.Client.挂机 && value7.CoDatCuocKhong && value7.MaPhienDatCuoc == 专场代码)
                    {
                        if (value7.DatCuocChanLe == "双")
                        {
                            value7.检察元宝数据(SoLuongCuocMaNguoiChoiDuocPhep, 0, "下注");
                            value7.系统提示("手气真差，这回出的是【单】数。", 13, "系统提示");
                            RxjhClass.百宝记录(value7.Userid, value7.UserName, 0.0, "押注输", 1, SoLuongCuocMaNguoiChoiDuocPhep, MaPhanKhu);
                        }
                        value7.DatCuocChanLe = string.Empty;
                        value7.MaPhienDatCuoc = 0;
                        value7.CoDatCuocKhong = false;
                        value7.TrangThaiTaiKhoanCash = false;
                    }
                }
            }
            return num;
        }
        catch
        {
            return num;
        }
    }

    public static Players 检查玩家(string Userid)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            if (value.Userid == Userid)
            {
                return value;
            }
        }
        return null;
    }

    public static Players 检查玩家世界ID(int ID)
    {
        Players value;
        return (!allConnectedChars.TryGetValue(ID, out value)) ? null : value;
    }

    public static Players 检查玩家name(string Username)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            if (value.UserName == Username)
            {
                return value;
            }
        }
        return null;
    }

    public static void 发送特殊公告(string 内容, int 颜色, string 提示)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            if (!value.Client.挂机)
            {
                value.系统提示(内容, 颜色, 提示);
            }
        }
    }

    public static void GuiThongBaoDacBiet(string 内容, int 颜色, string 提示)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            if (!value.Client.挂机)
            {
                value.ThongBaoHeThong(内容, 颜色, 提示);
            }
        }
    }

    public static void 发送玫瑰公告(string msg)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            if (!value.Client.挂机)
            {
                value.送花公告(msg);
            }
        }
    }

    public static void Process狮子吼Queue()
    {
        if (狮子吼List.Count > 0)
        {
            狮子吼Class 狮子吼Class2 = (狮子吼Class)狮子吼List.Dequeue();
            发送狮子吼消息广播数据(狮子吼Class2.FLD_INDEX, 狮子吼Class2.UserName, 狮子吼Class2.TxtId, 狮子吼Class2.Txt);
        }
    }

    private int 得到气功ID(int i, int Player_Job)
    {
        int result = 0;
        foreach (气功加成属性 value in 气功加成.Values)
        {
            if (value.FLD_JOB == Player_Job && value.FLD_INDEX == i)
            {
                result = value.FLD_PID;
            }
        }
        return result;
    }

    public static void 发送狮子吼消息广播数据(int 人物全服ID, string name, int msgid, string msg)
    {
        try
        {
            byte[] array = Converter.hexStringToByte("AA55B6002D016600A800CC00000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
            array[10] = 35;
            byte[] bytes = Encoding.Default.GetBytes(name);
            byte[] bytes2 = Encoding.Default.GetBytes(msg);
            Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
            Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
            Buffer.BlockCopy(BitConverter.GetBytes(人物全服ID), 0, array, 4, 2);
            array[34] = (byte)msgid;
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.Client != null && !value.Client.挂机)
                {
                    value.Client.Send(array, array.Length);
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "World发送狮子吼消息广播数据出错![" + 人物全服ID + "]-[" + name + "]-[" + msg + "]" + ex.Message);
        }
    }

    public static string 得到职业文本(int player_job)
    {
        if (1 == 0)
        {
        }
        string result = player_job switch
        {
            1 => "刀客",
            2 => "剑客",
            3 => "枪客",
            4 => "弓箭手",
            5 => "医生",
            6 => "刺客",
            7 => "琴师",
            8 => "韩飞官",
            9 => "谭花灵",
            10 => "格斗家",
            11 => "梅柳真",
            12 => "卢风郎",
            13 => "东陵神女",
            _ => string.Empty,
        };
        if (1 == 0)
        {
        }
        return result;
    }

    public static void 发送全服狮子吼消息广播数据(int 人物全服ID, string name, int msgid, string msg, int 线, int map, int 样式)
    {
        try
        {
            string hex = "AA55B600E5026600A800260000000000000000000000000000000000000000000000560000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000065000000000000000000000055AA";
            byte[] array = Converter.hexStringToByte(hex);
            array[10] = (byte)样式;
            Buffer.BlockCopy(BitConverter.GetBytes(线), 0, array, 169, 2);
            Buffer.BlockCopy(BitConverter.GetBytes(map), 0, array, 174, 4);
            byte[] bytes = Encoding.Default.GetBytes(name);
            byte[] bytes2 = Encoding.Default.GetBytes(msg);
            Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
            Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
            Buffer.BlockCopy(BitConverter.GetBytes(人物全服ID), 0, array, 4, 2);
            array[34] = (byte)msgid;
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.Client != null && !value.Client.挂机)
                {
                    value.Client.Send(array, array.Length);
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "World发送狮子吼消息广播数据出错![" + 人物全服ID + "]-[" + name + "]-[" + msg + "]" + ex.Message);
        }
    }

    public static void 发送传音消息(int 人物全服ID, string name, string ToName, string msg, int msgType, string StringHex)
    {
        try
        {
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.UserName == ToName)
                {
                    if (value.Config.传音 == 0)
                    {
                        value.系统提示("您有传音消息,请打开传音开关。", 50, "系统提示");
                    }
                    else
                    {
                        value.发送传音消息(name, 人物全服ID, value, msg, msgType);
                    }
                    break;
                }
            }
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[World.发送传音消息] " + exLog.Message); }
    }

    public static void 发送同盟聊天(string bpname, string username, string msg, int 服务器组)
    {
        try
        {
            string text = RxjhClass.取得门派联盟盟主(bpname);
            if (text == "")
            {
                return;
            }
            string hex = "AA55BE000F276600B8002001B60000000000000000000000000000000000000000000C30000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA";
            byte[] array = Converter.hexStringToByte(hex);
            array[10] = 32;
            array[33] = 1;
            byte[] bytes = Encoding.Default.GetBytes(username);
            byte[] bytes2 = Encoding.Default.GetBytes(msg);
            array[34] = (byte)bytes2.Length;
            Buffer.BlockCopy(bytes2, 0, array, 35, bytes2.Length);
            Buffer.BlockCopy(bytes, 0, array, 12, bytes.Length);
            byte[] bytes3 = Encoding.Default.GetBytes(bpname);
            Buffer.BlockCopy(bytes3, 0, array, 178, bytes3.Length);
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.BangChuLienMinhMonPhai == text && value.Client != null)
                {
                    value.Client.Send多包(array, array.Length);
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "发送同盟消息出错![" + username + "]-[" + bpname + "]" + ex.Message);
        }
    }

    public static void 发送帮派消息(string BpName, byte[] data, int length)
    {
        try
        {
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.TenBangHoi == BpName && value.Client != null)
                {
                    value.Client.Send(data, length);
                }
            }
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[World.发送帮派消息] " + exLog.Message); }
    }

    public static int Add组队(组队Class 队)
    {
        W组队Id++;
        W组队.TryAdd(W组队Id, 队);
        return W组队Id;
    }

    static World()
    {
        Language_Charset = 1252;
        讨伐副本最少人数 = 10;
        讨伐副本最多人数 = 30;
        讨伐副本时长 = 60;
        天魔神宫占领者 = string.Empty;
        门战占领者 = string.Empty;
        门派联盟申请状态 = new List<门派联盟申请状态>();
        参加红包列表 = new List<Players>();
        所有可组合道具 = new Dictionary<int, ItemCombinationRule>();
        申请仙魔大战人物列表 = new ConcurrentDictionary<string, Players>();
        Iplist = new ConcurrentDictionary<int, Players>();
        privateTeams = new ConcurrentDictionary<string, Players>();
        红包系统 = new 发红包();
        IPKetNoiTinCay = "";
        修炼药品 = "1008001190;1008001327;1008001502;1008001503;1008001504";
        遗忘药品 = "1008001182;1008001183;1008001184;1008001328";
        皮皮岛药品 = "1008001513";
        世外药品 = "1008002585;1008002586;1008002587";
        xiaoliu = "";
        物品回收数据 = new ConcurrentDictionary<int, 物品回收类>();
        装备洗髓系统 = new ConcurrentDictionary<int, EquipmentAttributeRerollRule>();
        装备首爆 = new ConcurrentDictionary<int, FirstDropRewardRecord>();
        英雄职业武器系统 = new ConcurrentDictionary<int, HeroClassWeaponRule>();
        累计充值称号 = new ConcurrentDictionary<int, CumulativeRechargeRewardTier>();
        冲关地图list = new ConcurrentDictionary<string, 冲关地图类>();
        地图安全区 = new ConcurrentDictionary<int, 安全区Class>();
        冲关地图 = "";
        是否有人发红包 = false;
        红包检测时间 = 10;
        坐牢杀人公告 = "{0}杀人啦！";
        刑满释放公告 = "{0}刑满释放了！";
        极限比武台服务 = CompetitionServeice.Create(new CompetitionWorld(), SoNguoiToiDaTrongDauVoCucHan);
        假人自动结婚 = 0;
        假人加入门派 = 0;
        KhoangCachVuNoCuaYama = 15;
        TyLeGiamSatThuongCuaYama = 100;
        CoBatVuNoDienRongCuaYamaHayKhong = 0;
        CoBatChucNangXemTrangBihayKhong = 1;
        MuocThamGiaDauLoanDau = 0;
        GioBatDauCuaDaiLoanDau = 0;
        PhutBatDauCuaDaiLoanDau = 0;
        GiayBatDauCuaDaiLoanDau = 0;
        大乱斗进程 = 0;
        DemNguocDaiLoanDau = 3;
        TongThoiGianDaiLoanDau = 30;
        DaiLoanDauCoDuocMoChua = 0;
        SoLanGioiHanKetNoiNhanh = 5;
        ThoiGianGioiHanKetNoiNhanh = 1;
        MuaBaoLiXiDaDuocMoChua = 0;
        GioBatDauMuaBaoLiXi = 0;
        PhutBatDauMuaLiXi = 0;
        GiayBatDauMuaLiXi = 0;
        DemNguocMuaLiXi = 0;
        TongThoiGianMuaLiXi = 0;
        SoCashNhoNhatTrongMuaLiXi = 0;
        SoCashLonNhatTrongMuaLiXi = 0;
        VoHuanNhoNhatTrongMuaLiXi = 0;
        VoHuanLonNhatTrongMuaLiXi = 0;
        红包雨进程 = 0;
        CashKichHoatMuaLiXi = 0;
        VoHuanKichHoatMuaLiXi = 0;
        RoiVatPhamKhiMoMuaLiXi = 0;
        BatGioiHanGoiDuLieu = 0;
        KhoangThoiGianXuLyGiuaCacGoiDuLieuCungLoai = 100;
        GioMoCamDiemTrongDauVo = 0;
        PhutMoCamDiemTrongDauVo = 0;
        GiayMoCamDiemTrongDauVo = 0;
        比武泡点进程 = 0;
        DemNguocCamDiemTrongDauVo = 3;
        TongThoiGianCamDiemTrongDauVo = 30;
        CoBatCamDiemTrongDauVoKhong = 0;
        CamHoiMauTrongSuKien = 0;
        CoBatDauVoCucHanKhong = 0;
        GioMoDauVoCucHan = 0;
        PhutMoDauVoCucHan = 0;
        GiayMoDauVoCucHan = 0;
        SoNguoiToiDaTrongDauVoCucHan = 100;
        GioiHanNgheNghiep1 = 0;
        CapDoGioiHanNgheNghiep1 = 55;
        SoLuongGioiHanChoNgheNghiep1 = 3;
        PhanTramGiamChoNgheNghiep1 = 0.0;
        GioiHanNgheNghiep2 = 0;
        CapDoGioiHanNgheNghiep2 = 55;
        SoLuongGioiHanChoNgheNghiep2 = 3;
        PhanTramGiamChoNgheNghiep2 = 0.0;
        CoBatTangXacSuatHopThanhCuongHoaKhong = 0;
        GioMoTinhNangTangXacSuatHopThanhCuongHoa = 18;
        GioKetThucTinhNangTangXacSuatHopThanhCuongHoa = 24;
        PhutTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa = 0;
        GiayTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa = 0;
        HeSoNhanXacSuatHopThanhCuongHoa = 0.2;
        是否开启强化合成概率周 = 0;
        LenhDangNhap = "!签到";
        SoLuongCashThuongKhiDangNhap = 200;
        SoLuongVoHuanThuongKhiDangNhap = 1000;
        HeThongKyGuiCoDuocBatHayKhong = 1;
        CoKyGuiTrangBiKhoaHayKhong = 0;
        KhoaVatPhamKyGui = "";
        TyLeNhanInComeKhiKyGui = 0.0;
        LenhChuyenChinhTa = "!转换正邪";
        ChucNangChuyenChinhHoacTaCoDuocBatHayKhong = 0;
        SoLuongCashCanDeChuyenChinhHoacTa = 2000;
        LenhDoiGioiTinh = "!转换性别";
        ChucNangDoiGioiTinhCoDuocBatHayKhong = 0;
        SoLuongCashCanDeDoiGioiTinh = 2000;
        路费命令 = "!领取路费";
        LenhTruySat = "!追杀";
        SoLuongCashCanDeTruySat = 1000;
        GioiHanDiemKhiCong = 60;
        GioiHanTyLePhanTramKhiCong = 0.3;
        LenhChuyenNghe = "!转换职业";
        ChucNangChuyenNgheCoDuocBatHayKhong = 0;
        CoLuongCashCanDeChuyenNghe = 2000;
        LenhDoiSangBonus = "!元宝兑换钻石";
        CoBatChucNangDoiBonusHayKhong = 0;
        TyLeCashDoiBonus = 2000;
        CoChuyenDoiKieuDangCanhHayKhong = 0;
        CoBatCanhSauLungHayKhong = 0;
        武勋掉落限制 = 1500000;
        武勋掉落数量 = 5;
        TienNangCapBangCap2 = 1;
        TienNangCapBangCap3 = 2;
        TienNangCapBangCap4 = 3;
        TienNangCapBangCap5 = 5;
        TienNangCapBangCap6 = 8;
        TienNangCapBangCap7 = 15;
        属性阶段一合成率 = 100.0;
        属性阶段二合成率 = 95.0;
        属性阶段三合成率 = 90.0;
        属性阶段四合成率 = 60.0;
        属性阶段五合成率 = 40.0;
        属性阶段六合成率 = 25.0;
        属性阶段七合成率 = 15.0;
        属性阶段八合成率 = 5.0;
        属性阶段九合成率 = 5.0;
        属性阶段十合成率 = 5.0;
        水晶属性阶段一合成率 = 100.0;
        水晶属性阶段二合成率 = 95.0;
        水晶属性阶段三合成率 = 90.0;
        水晶属性阶段四合成率 = 60.0;
        水晶属性阶段五合成率 = 40.0;
        水晶属性阶段六合成率 = 25.0;
        水晶属性阶段七合成率 = 15.0;
        水晶属性阶段八合成率 = 5.0;
        水晶属性阶段九合成率 = 5.0;
        水晶属性阶段十合成率 = 5.0;
        NgayTrongTuanBatDauCongThanhChien = "";
        NgayTrongTuanMoTLC = "";
        NgayTrongTuanMoTranChienTienMa = "";
        SoNguoiDuocMoiVaoBietThu = 10;
        GioiHanIPKhiMoiVaoBietThu = 1;
        CoBatHeThongMoiVaoBietThuKhong = 0;
        IDVatPhamMoiVaoBietThu = "";
        LenhMoiVaoBietThu = "!邀请";
        TyLeHopThanhThuocTinh1 = 100.0;
        TyLeHopThanhThuocTinh2 = 100.0;
        TyLeHopThanhThuocTinh3 = 100.0;
        TyLeHopThanhThuocTinh4 = 100.0;
        CoBatHoatDongOanTuTiKhong = 0;
        LenhOanTuTi = "!猜拳";
        回收命令 = "!回收物品";
        石头总元宝数 = 0;
        剪刀总元宝数 = 0;
        布总元宝数 = 0;
        TyLeHoanTraCuaOanTuTi = 200;
        剪刀石头布元开奖 = 0;
        HeSoNhanCashCuaOanTuTi = 3;
        DemNguocOanTuTi = 3;
        MucCuocToiDaCuaOanTuTi = 50000;
        MucCuocToiThieuCuaOanTuTi = 500;
        内挂打怪说话内容 = "我爱热血江湖";
        离线挂机打怪范围 = 0;
        膜拜大神时间间隔 = DateTime.Now;
        CongTacKhoaVatPham = 0;
        天魔神宫更新时间 = DateTime.Now;
        ThoiGianChiemGiuThangLoiTrongCongThanhChien = 2;
        内挂打怪说话时间 = 0;
        自动存取时间 = 0;
        PhamViHoTroNhomHoacDoi = 400;
        讨伐队伍 = new ConcurrentDictionary<int, 讨伐战队伍类>();
        讨伐副本时长 = 60;
        充值榜第一名 = string.Empty;
        充值榜第二名 = string.Empty;
        充值榜第三名 = string.Empty;
        充值榜第四名 = string.Empty;
        充值榜第五名 = string.Empty;
        充值榜第六名 = string.Empty;
        充值榜第七名 = string.Empty;
        充值榜第八名 = string.Empty;
        充值榜第九名 = string.Empty;
        充值榜第十名 = string.Empty;
        讨伐队伍名 = string.Empty;
        移动速度 = new string[5];
        限制连环飞舞确认时间 = 25;
        MainServer = 1;
        Droplog = false;
        Dung_may_chu = false;
        离线数量 = 0;
        假人数量 = 0;
        SoLuongTreoMayTrenDamMay = 0;
        假人开商店 = 0;
        假人关商店 = 0;
        Key1 = "192.168.0.4";
        Key2 = "192.168.0.4";
        自动换端口同步变量 = false;
        AllItmelog = 1;
        AutGC = 1;
        开启死亡无敌 = 0;
        开启人物删除 = 0;
        禁止PK = 0;
        CoMoThiTruongTienBacDungChungKhong = 0;
        HienTaiCoPhaiKenhTienTeKhong = 0;
        GioiHanCapDoGiaoDich = 1;
        GioiHanCapDoVaoCuaHang = 1;
        GioiHanCapDoKhiVutVatPham = 1;
        MaRuongDamBaoKhiMo = 0;
        SoLanMoRuongDamBao = 0;
        活动开启中 = 1;
        BatDoiKenh1 = 0;
        BatDoiKenh2 = 0;
        BatDoiKenh3 = 0;
        BatDoiKenh4 = 0;
        BatDoiKenh5 = 0;
        BatDoiKenh6 = 0;
        BatDoiKenh7 = 0;
        BatDoiKenh8 = 0;
        BatDoiKenh9 = 0;
        BatDoiKenh10 = 0;
        BatDoiKenh11 = 0;
        BatDoiKenh12 = 0;
        BatDoiKenh13 = 0;
        BatDoiKenh14 = 0;
        BatDoiKenh15 = 0;
        BatDoiKenh16 = 0;
        BatDoiKenh17 = 0;
        BatDoiKenh18 = 0;
        BatDoiKenh19 = 0;
        BatDoiKenh20 = 0;
        LoaiThuocTInhMaNgocVuKhiTangThem = 1;
        GiaTriThuocTinhTangThemCuaNgocVuKhi = 5;
        LoaiThuocTinhMaNgocAoTangThem = 1;
        GiaTriThuocTinhTangThemCuaNgocAo = 5;
        LoaiThuocTinhMaNgocGangTayTangThem = 1;
        GiaTriThuocTinhTangThemCuaNgocGangTay = 5;
        LoaiThuocTinhMaNgocGiayTangThem = 1;
        GiaTriThuocTinhTangThemCuaNgocGiay = 5;
        LoaiThuocTinhMaNgocChanTangThem = 1;
        GiaTriThuocTinhTangThemCuaNgocChan = 5;
        ChoPhepTuDanhAFK = 0;
        SoLanBiDaDoLoi = 0;
        ThoiGianDaTaiKhoanKhiChetKhongHoiSinh = 3600;
        野外BOSS开关 = 0;
        ThoiGianMuaDoTaiCuaHang = 1;
        ThoiGianGiuVatPhamTrongGiaoDich = 1;
        ThoiGianMuaDoTaiBachBaoCac = 1;
        ThoiGianCanDeLayHoacDuaVaoKho = 1;
        野外BOSS时间 = "";
        野外BOSS配置 = "";
        BOSS攻城倒计时 = 3;
        BOSS攻城时间 = 15;
        BOSS攻城是否开启 = 0;
        BOSS攻城开启小时 = 20;
        BOSS攻城开启分 = 0;
        BOSS攻城开启秒 = 0;
        BOSS攻城地图编号 = 101;
        世界BOSS攻城是否开启 = 0;
        世界BOSS攻城开启小时 = 19;
        世界BOSS攻城开启分 = 0;
        世界BOSS攻城开启秒 = 0;
        世界BOSS攻城倒计时 = 0;
        世界BOSS攻城时间 = 0;
        世界BOSS怪物ID = 16404;
        世界BOSS出现地图 = 101;
        世界BOSS坐标X = 0;
        世界BOSS坐标Y = 0;
        连续快速攻击次数 = 1;
        连续攻击有效时间 = 1000;
        非法攻击外挂操作 = 0;
        AlWorldlog = true;
        Process = false;
        lockLogin = new object();
        AsyncLocksw = new object();
        装备检测list = new ConcurrentDictionary<int, 装备检测类>();
        list = new ConcurrentDictionary<int, NetState>();
        普通气功ID = new List<int>();
        仙魔Top = new ConcurrentDictionary<string, 仙魔大战top>();
        allConnectedChars = new ConcurrentDictionary<int, Players>();
        禁言列表 = new ConcurrentDictionary<string, string>();
        升天气功List = new ConcurrentDictionary<int, 升天气功总类>();
        反制气功List = new ConcurrentDictionary<int, 反制气功总类>();
        任务list = new ConcurrentDictionary<int, QuestDefinition>();
        Db = new ConcurrentDictionary<string, DbClass>();
        m_Disposed = Queue.Synchronized(new Queue());
        SqlPool = Queue.Synchronized(new Queue());
        Map = new ConcurrentDictionary<int, MapClass>();
        帮战list = new ConcurrentDictionary<int, 帮战Class>();
        帮战Namelist = new ConcurrentDictionary<int, 帮战Class>();
        Maplist = new ConcurrentDictionary<int, string>();
        NpcList = new ConcurrentDictionary<int, NpcClass>();
        婚礼list = new ConcurrentDictionary<int, Wedding>();
        门派成员list = new ConcurrentDictionary<int, 门派成员>();
        百宝阁属性物品类list = new ConcurrentDictionary<int, 百宝阁类>();
        ChouJiang = new List<ChouJiangClass>();
        累充数据 = new List<累充系统>();
        PVP装备 = new ConcurrentDictionary<int, PVP类>();
        LocLoaiGoiDuLieu = new List<int>();
        一转地图 = new List<NpcClass>();
        二转地图 = new List<NpcClass>();
        三转地图 = new List<NpcClass>();
        四转地图 = new List<NpcClass>();
        五转地图 = new List<NpcClass>();
        六转地图 = new List<NpcClass>();
        七转地图 = new List<NpcClass>();
        八转地图 = new List<NpcClass>();
        九转地图 = new List<NpcClass>();
        十转地图 = new List<NpcClass>();
        十一转地图 = new List<NpcClass>();
        假人出售物品列表 = new List<假人出售物品>();
        EventTop = new ConcurrentDictionary<string, EventTopClass>();
        比武泡点Top = new ConcurrentDictionary<string, 比武泡点TopClass>();
        大乱斗Top = new ConcurrentDictionary<string, 大乱斗TopClass>();
        SerList = new ConcurrentDictionary<int, ServerList>(1, 20);
        新门战进程 = 0;
        ThoiGianKhoaVatPhamSauKhiGiaoDich = 10;
        攻击时间间隔 = 1000;
        龙赡殿是否在使用中 = false;
        华婚殿是否在使用中 = false;
        圣礼殿是否在使用中 = false;
        最大速度超出次数操作 = 0;
        三十秒内允许超出次数 = 0;
        周末武勋量 = 100000;
        二转每日武勋上限 = 0;
        三转每日武勋上限 = 0;
        四转每日武勋上限 = 0;
        五转每日武勋上限 = 0;
        六转每日武勋上限 = 0;
        七转每日武勋上限 = 0;
        八转每日武勋上限 = 0;
        九转每日武勋上限 = 0;
        十转每日武勋上限 = 0;
        十一转每日武勋上限 = 0;
        BatTatBuffKhiDangNhap = 0;
        是否开启任务领取 = 0;
        补偿的任务物品ID = 1000000290;
        CapDoNoiChuyenCuaTanThuKhiDangNhap = 20;
        CoBatNguoiChoiMayManHayKhong = 0;
        异口同声开启中 = 0;
        ThoiGianBatDauNguoiChoiMayMan = 0;
        PhutBatDauNguoiChoiMayMan = 0;
        GiayBatDauNguoiChoiMayMan = 0;
        NoiDungNguoiChoiMayMan = "";
        ThoiGianKetThucNguoiChoiMayMan = 0;
        HeSoKinhNghiemChoCapDuoi35 = 10.0;
        HeSoKinhNghiemChoCapDuoi60 = 9.0;
        HeSoKinhNghiemChoCapDuoi80 = 8.0;
        HeSoKinhNghiemChoCapDuoi100 = 7.5;
        HeSoKinhNghiemChoCapDuoi101 = 6.5;
        HeSoKinhNghiemChoCapDuoi102 = 5.5;
        HeSoKinhNghiemChoCapDuoi103 = 4.5;
        HeSoKinhNghiemChoCapDuoi104 = 3.5;
        HeSoKinhNghiemChoCapDuoi105 = 2.5;
        HeSoKinhNghiemChoCapDuoi106 = 1.5;
        CapKinhNghiemTuyChinh = 15;
        HeSoKinhNghiemTheoCapTuyChinh = 2.0;
        限制PK地图列表 = new List<int>();
        限时PK地图列表 = new List<int>();
        ThoiGianMoPKTrenBanDoGioiHan = 19;
        ThoiGianTatPKTrenBanDoGioiHan = 23;
        限时地图是否开启 = 0;
        周末全天PK是否开启 = 0;
        周末全天PK地图列表 = new List<int>();
        工作日限时地图开PK时间 = 5;
        工作日限时地图关PK时间 = 23;
        工作日限时地图是否开启 = 1;
        ThoiGianChuanBiChoTranChienMonPhai = 10;
        TongThoiGianTranChienMonPhai = 30;
        VoLamHuyetChienCoDuocMoKhong = 0;
        GioMoVoLamHuyetChien = 0;
        PhutMoVoLamHuyetCHien = 0;
        GiayMoVoLamHuyetChien = 0;
        ThoiGianChuanBiVoLamHuyetChien = 3;
        武林血战参战等级 = 60;
        PhanThuongThamGiaVoLamHuyetChien = "";
        NhanVatVong1VoLamHuyetChien = 10;
        ThoiGianVong1VoLamHuyetChien = 10;
        PhanThuongVong1VoLamHuyetChien = "";
        NhanVatVong2VoLamHuyetChien = 5;
        ThoiGianVong2VoLamHuyetChien = 5;
        PhanThuongVong2VoLamHuyetChien = "";
        NhanVatVong3VoLamHuyetChien = 1;
        ThoiGianVong3VoLamHuyetChien = 3;
        PhanThuongVong3VoLamHuyetChien = "";
        武林血战进程 = 0;
        武林血战人数 = 0;
        仙魔大战掉线玩家 = new ConcurrentDictionary<string, string>();
        武林血战排行数据 = new ConcurrentDictionary<int, 荣誉Class>();
        杀人排行数据 = new ConcurrentDictionary<int, 荣誉Class>();
        门派排名数据 = new List<门派排名>();
        武林排名数据 = new List<武林排名>();
        讨伐排名数据 = new List<讨伐排名>();
        势力排名数据 = new List<势力排名>();
        BatKyNangKhoa = 1;
        SoLanDungKyNangKhoa = 5;
        坐标刷新时间 = 3000;
        攻击时间控制 = 600;
        SoLuongCashDongGop = 0;
        DiemDanhDuTuDongGopCash = 0;
        冲关地图模式切换 = 1;
        坐牢系统是否开启 = 1;
        坐牢善恶 = -100000;
        坐牢善恶恢复间隔 = 1;
        坐牢恢复善恶值 = 10000;
        GioiHanCapDoToiDa = 180;
        发包单个物品大小 = 96;
        数据库单个物品大小 = 77;
        物品属性大小 = 60;
        外挂PK时间 = 0;
        locklist2 = 0.0;
        每次狮吼功消耗元宝 = 20;
        是否开启门战系统 = 0;
        BatHeThongTranChienMonPhai = 0;
        KichHoatHeThongCongThanhChien = 0;
        ThoiLuongCongThanhChien = 60;
        ThoiGianChuanBiCongThanhChien = 3;
        GioMoCongThanhChien = 0;
        PhutMoCongThanhChien = 0;
        GiayMoCongThanhChien = 0;
        DangKyTranChienMonPhaiCanCash = 0;
        KhiHeThongTranChienMonPhaiDuocBat = 0;
        DiemKhiHeThongTranChienMonPhaiDuocBat = 0;
        ThoiGianGiayKichHoatHeThongChienMonPhai = 0;
        胜利帮派ID = 0;
        SoLuongCashTieuHaoMoiLanPhanGiai = 10;
        SoKetNoiToiDaCuaCongDangNhapGame = 20;
        ThoiGianKetNoiToiDaCuaCongDangNhapGame = 1000;
        查非法物品 = 0;
        查非法物品操作 = 3;
        心跳检测开关 = 0;
        CoBatThuongCapDoHayKhong = 0;
        心跳检测时间阀值 = 10000;
        心跳检测时长 = 0;
        安全模式消耗元宝 = 0;
        是否开启安全模式 = 1;
        CoBatThietLapTanThuKhiDangNhapHayKhong = 0;
        CapDoKhiDangNhap = 0;
        TangSachKhiCong = 0;
        CapDoChuyenChucKhiDangNhap = 0;
        SoLuongVangKhiDangNhap = 0;
        SoLuongKyNangKhiDangNhap = 0;
        ThietLapVoHuanKhiDangNhap = 0;
        DiemKhiCongThangThienKhiDangNhap = 0;
        TuDongPhanChiaChinhTa = 0;
        银票兑换元宝 = 0;
        是否开启银票兑换元宝 = 0;
        GoiQuaTangKhiChuyenChuc = 1;
        CoBatGoiQuaKhiDangNhapHayKhong = 1;
        CoBatTangKimTonPhuKhiDangNhapHayKhong = 0;
        CoBatTangSamVaMauKhiDangNhapHayKhong = 0;
        GoiTrangBiTangKhiDangNhap = 0;
        CapDoToiDaKhiSuDungNgocKinhNghiem = 80;
        使用武勋丹上限 = 150000;
        随机武勋丹最小 = 50000;
        随机武勋丹最大 = 200000;
        ChenhLechPhanThuongKhiNhanVatVuotCapQuai = 15;
        ChenhLechPhanThuongKhiQuaiVuotCapNhanVat = 15;
        ChenhLechKinhNghiemKhiNhanVatVuotCapQuai = 15;
        ChenhLechKinhNghiemKhiQuaiVuotCapNhanVat = 15;
        ChenhLechCapKhiTieuDietBoss = 15;
        移动间隔时间 = 600;
        是否开启装备加解锁功能 = 0;
        装备加锁消耗元宝 = 0;
        装备解锁消耗元宝 = 0;
        CoBatThuongKhiTuDanhAFKHayKhong = 0;
        ChuKyThoiGianThuongKhiTuDanhAFK = 0;
        CashThuongAFKThongThuong = 0;
        BonusThuongAFKThongThuong = 0;
        BonusThuongAFKDanhChoHoiVien = 0;
        VoHuanThuongAFKDanhChoHoiVien = 100;
        VoHuanThuongAFKThongThuong = 50;
        VangThuongAFKThongThuong = 0;
        VangThuongAFKDanhChoHoiVien = 0;
        GiamDoTrungThanhCuaThuCungKhiAFK = 0;
        CapDoYeuCauDeNhanThuongKhiTuDanhAFK = 0;
        BOSSTIME = false;
        KhoangThoiGianThuongAFKNhanDoi = "20;22";
        购买武勋装备消耗武勋 = 1000;
        是否支持扩展物品属性位数 = 0;
        是否开启公告掉落提示 = 0;
        BOSS掉落物品数量下限 = 10;
        BOSS掉落物品数量上限 = 30;
        BOSS掉落元宝几率 = 10;
        BOSS掉落元宝数量下限 = 1;
        BOSS掉落元宝数量上限 = 30;
        BOSS掉落钻石几率 = 10;
        BOSS掉落钻石数量下限 = 1;
        BOSS掉落钻石数量上限 = 30;
        BOSS掉落金币几率 = 10;
        BOSS掉落金币数量下限 = 1;
        BOSS掉落金币数量上限 = 30;
        BOSS掉落武勋几率 = 10;
        BOSS掉落武勋数量下限 = 1;
        BOSS掉落武勋数量上限 = 30;
        BOSS掉落物品几率 = 10;
        安全挂机时间 = 0;
        CashThuongAFKDanhChoHoiVien = 0;
        TyLeTienHoaCaoCapCuaLinhThu = 100.0;
        TyLeTienHoaBaoVatCuaLinhThu = 80.0;
        TyLeTienHoaTruyenThuyetCuaLinhThu = 60.0;
        TyLeTienHoaBinhThuongThanLinhCuaLinhThu = 20.0;
        TyLeTienHoaCaoCapThanLinhCuaLinhThu = 20.0;
        TyLeTienHoaBaoVatThanLinhCuaLinhThu = 10.0;
        TyLeTienHoaTruyenThuyetThanLinhCuaLinhThu = 5.0;
        TyLeTienHoaCaoCapCuaBiLoBaoChau = 80.0;
        TyLeTienHoaHiemCuaBiLoBaoChau = 60.0;
        TyLeTienHoaTruyenThuyetCuaBiLoBaoChau = 40.0;
        TyLeTienHoaCaoCapCuaHoaLongBaoChau = 10.0;
        TyLeTienHoaHiemCuaHoaLongBaoChau = 0.0;
        TyLeTienHoaTruyenThuyetCuaHoaLongBaoChau = -10.0;
        PK掉耐久度 = 0;
        打怪掉耐久度 = 0;
        单次交易元宝数量上限 = 0;
        帐号总元宝上限 = 0;
        元宝检测操作 = 0;
        是否开启武勋系统 = 0;
        PK等级差 = 20;
        武勋保护等级 = 80;
        武勋保护数量 = 80;
        死亡减少武勋数量 = "0;0;0;0;0;0";
        死亡回收武勋数量 = "0;0;0;0;0;0";
        限制地图武勋掉落倍数 = "1301;2";
        LichSuKhoa = 0;
        LichSuVatPham = 0;
        LichSuDangNhap = 0;
        LichSuRoiDo = 0;
        LanDauTieuDiet = 0;
        LichSuMoHop = 0;
        LichSuCuaHang = 0;
        LichSuKho = 0;
        LichSuDungThuoc = 0;
        LichSuTienHoa = 0;
        LichSuThe = 0;
        LichSuHopThanh = 0;
        LichSuTruyenThu = 0;
        LichSuVoCong = 0;
        LichSuBachBaoCac = 0;
        LichSuCash = 0;
        ThoiGianLuuTruLichSu = 5;
        ThoiGianLuuTruThu = 1;
        南林钟离开关 = 0;
        南林钟离总时间 = 60;
        ThoiGianLamMoiThongBao = 180;
        ThoiGianLamMoiBangXepHang = 3600;
        ChanIP = true;
        BatKetNoiNhanh = true;
        BipList = new List<IPAddress>();
        版本验证时间 = 10000;
        主Socket = false;
        SocketState = "Stoped";
        NgatKetNoi = true;
        ThemVaoDanhSachLoc = true;
        世界时间 = 0;
        W组队Id = 1;
        jlMsg = 0;
        CamTaoNhanVat = new List<int>();
        week = (int)DateTime.Now.DayOfWeek;
        CoChoPhepTanCongNhanhKhong = 1;
        CoBatThongBaoHoanThanhKetHonKhong = 0;
        CoBatHoanThanhNhiemVuKhiNhanSuPhuKhong = 0;
        CapDoCanThietDeNhanSuPhu = 10;
        LoaiYeuCauDeNhanSuPhu = 0;
        SoLuongYeuCauDeNhanSuPhu = 10;
        ThoiGianNhiemVuNhanSuPhu = 3;
        SoLuongDongGopSuDo = 2000;
        BatTatRuongKhoBauDatabase = 0;
        HocKyNangCheTaoVaDoThanhThao = 0;
        GiaTriDiemThanMatCuaCapDoi = 35000;
        MaVatPhamTangKhiKetHon = 1008000562;
        CoBatYeuCauVatPhamKhiToTinhKhong = 1;
        MaVatPhamCanDeToTinh = 1000000416;
        仙魔大战进程 = 0;
        仙魔大战时间 = 0;
        仙魔大战正分数 = 0;
        仙魔大战邪分数 = 0;
        仙魔大战正人数 = 0;
        仙魔大战邪人数 = 0;
        TranChienTienMaCoMoKhong = 0;
        GioMoTranChienTienMa = 0;
        PhutMoTranChienTienMa = 0;
        GiayMoTranChienTienMa = 0;
        ThoiLuongTranChienTienMa = 30;
        ThoiGianChuanBiTranChienTienMa = 5;
        GoiPhanThuongVoLamHuyetChien = 0;
        GoiPhanThuongHangNhat = 0;
        BatTatTinhNangCaCuocCashTrongDauTap = 0;
        SoLuongCuocMaNguoiChoiDuocPhep = 100;
        PhamViHieuLucCuaSan = 60f;
        CoSoEXPTrongDauVo = 0.0;
        ThoiGianCamDiemDauVoBangCash = 0;
        CoSoCashChoCamDiemDauVo = 0;
        CoSoVoHocChoCamDiemDauVo = 0;
        CoSoVangChoCamDiemDauVo = 0;
        PhiToiThieuDeVaoTran = 100;
        TyLeHoaHongCuaSan = 0.2;
        允许逃跑次数 = 10;
        SauKhiTruHetDiemSeTruCash = 10;
        SauKhiTruHetDiemSeTruTien = 10000;
        Eve90进程 = 0;
        Eve90时间 = 0;
        HopThanhCash = 5;
        死亡恢复全部经验元宝数 = 20;
        死亡恢复固定经验元宝数 = 5;
        发送速度 = 0.0;
        接收速度 = 0.0;
        HeSoNhanKinhNghiem = 100.0;
        CoSoPhatBaoLiXi = 1.0;
        TyLeThanhCongHapThuLinhHon = 70;
        HeSoNhanTien = 1.0;
        HeSoNhanKyNang = 1;
        TyLeThayTheThanhCongThuocTinh1 = 10;
        TyLeThayTheThanhCongThuocTinh2 = 10;
        TyLeThayTheThanhCongThuocTinh3 = 10;
        TyLeThayTheThanhCongThuocTinh4 = 10;
        TyLeRoiDo = 800;
        CoBatPhuHonKhong = 0;
        SoLuongPhuHonToiDa = 5;
        PhuHonTangSucChienDau = 5;
        CuongHoaTangThemLucChien = 10;
        PhuHonTangTanCong = 5;
        PhuHonTangPhongThu = 5;
        TyLeThanhCongLinhHonDau = 0.0;
        TyLeThanhCongLinhHonTrung = 0.0;
        TyLeThanhCongTuThan = 0.0;
        TyLeThanhCongCuonTuThan = 0.0;
        TyLeTienHoa2VuKhiVaGiap = 0.0;
        TyLeThanhCongPhuChuyenCuongHoa = 0.0;
        首饰加工一成功率 = 100.0;
        首饰加工二成功率 = 100.0;
        首饰加工三成功率 = 100.0;
        首饰加工四成功率 = 100.0;
        首饰加工五成功率 = 100.0;
        首饰加工六成功率 = 100.0;
        首饰加工七成功率 = 100.0;
        首饰加工八成功率 = 100.0;
        首饰加工九成功率 = 100.0;
        首饰加工十成功率 = 100.0;
        TyLeThanhCongRutTinh = 0.0;
        CongTacBachBaoCac = 1;
        DiaChiBachBaoCacCu = "http://bbg.xwwl.net/login.aspx?server=1";
        老百宝阁服务器IP = "127.0.0.1";
        CongMayChuBachBaoCacCu = 9001;
        DiaChiBachBaoCacMoi = "http://bbg.xwwl.net/login.aspx?server=1";
        新百宝阁服务器IP = "127.0.0.1";
        CongMayChuBachBaoCacMoi = 9001;
        IPMayChuXacThucTaiKhoan = "127.0.0.1";
        PortMayChuXacThucTaiKhoan = 55970;
        CongMayChuTroChoi = 13001;
        游戏服务器端口2 = 13001;
        KenhVIP = 0;
        SoNguoiOnlineToiDa = 100;
        IDNhomMayChu = 1;
        IDMayChu = 0;
        TenMayChu = "热血江湖";
        BatHoacTatThongBaoVIPBaySac = 1;
        NoiDungThongBaoVIPBaySacMauDo = "《{0}》驭龙而来，你就是最亮的一颗小星星; 八彩提示";
        NoiDungThongBaoVIPBaySacMauDoTham = "《{0}》驭龙而来，你就是最亮的一颗小星星; 八彩提示";
        NoiDungThongBaoVIPBaySacMauCam = "《{0}》驭龙而来，你就是最亮的一颗小星星; 八彩提示";
        NoiDungThongBaoVIPBaySacMauXanhLaCay = "《{0}》驭龙而来，你就是最亮的一颗小星星; 八彩提示";
        NoiDungThongBaoVIPBaySacMauXanhLam = "《{0}》驭龙而来，你就是最亮的一颗小星星; 八彩提示";
        NoiDungThongBaoVIPBaySacMauXanhDuongDam = "《{0}》驭龙而来，你就是最亮的一颗小星星; 八彩提示";
        NoiDungThongBaoVIPBaySacMauTim = "《{0}》驭龙而来，你就是最亮的一颗小星星; 八彩提示";
        NoiDungThongBaoVIPBaySacMauNhat = "《{0}》驭龙而来，你就是最亮的一颗小星星; 八彩提示";
        狮子吼ID = 0;
        狮子吼List = Queue.Synchronized(new Queue());
        门战数据list = new ConcurrentDictionary<int, 门战数据>();
        门派战绩list = new ConcurrentDictionary<int, 门派战绩>();
        冰宫内城副怪是否死亡 = 0;
        伏魔洞副怪是否死亡 = 0;
        天魔神宫大门是否死亡 = 0;
        天魔神宫东门是否死亡 = 0;
        城门强化等级 = 0;
        攻城战进程 = 0;
        攻城时间 = 30;
        狮子吼最大数 = 100;
        BatTatTinhNangDoiCashSangDiem = 1;
        KhoaGioiVaTaiKhoan = 0;
        GioiHanCapKhiToDoi = 10;
        ThongBaoVIPDangNhap = 0;
        ThongBaoDaiGiaDangNhap = 0;
        ThongBaoTop10DangNhap = 0;
        NoiDungThongBaiVIPKhiDangNhap = "尊贵的VIP玩家{0}上线了！大家欢迎！";
        NoiDungThongBaoDaiGiaKhiDangNhap = "尊贵的VIP玩家{0}上线了！大家欢迎！";
        BanDoVIP = string.Empty;
        KhoaBanDo = string.Empty;
        每日武勋解锁地图 = string.Empty;
        BanDoChoPhepMoCuaHang = string.Empty;
        SqlJl = string.Empty;
        移动坐标异常后反弹 = 0;
        开启实时坐标检测 = 0;
        普通走 = 3.15f;
        轻功一 = 4.15f;
        轻功二 = 5.15f;
        轻功三 = 6.15f;
        吸怪数量 = 10;
        吸怪距离 = 100;
        引怪距离 = 100;
        怪物打人距离 = 100;
        实时移动时间 = 100;
        群攻打怪距离 = 40;
        组队范围距离 = 700;
        宠物普通走 = 3.15f;
        韩轻功一 = 3.15f;
        韩轻功二 = 3.15f;
        韩轻功三 = 3.15f;
        韩轻功四 = 3.15f;
        元宝检测 = 0;
        装备最大数 = 36;
        TuDongLuu = 1;
        灵宠强化一阶段概率 = 100.0;
        灵宠强化二阶段概率 = 100.0;
        灵宠强化三阶段概率 = 100.0;
        灵宠强化四阶段概率 = 100.0;
        灵宠强化五阶段概率 = 100.0;
        灵宠强化六阶段概率 = 50.0;
        灵宠强化七阶段概率 = 30.0;
        灵宠强化八阶段概率 = 20.0;
        灵宠强化九阶段概率 = 10.0;
        灵宠强化十阶段概率 = 0.0;
        灵宠强化十一阶段概率 = -10.0;
        灵宠强化十二阶段概率 = -10.0;
        灵宠强化十三阶段概率 = -10.0;
        灵宠强化十四阶段概率 = -10.0;
        灵宠强化十五阶段概率 = -10.0;
        披风强化一阶段概率 = 100.0;
        披风强化二阶段概率 = 100.0;
        披风强化三阶段概率 = 100.0;
        披风强化四阶段概率 = 100.0;
        披风强化五阶段概率 = 100.0;
        披风强化六阶段概率 = 50.0;
        披风强化七阶段概率 = 30.0;
        披风强化八阶段概率 = 20.0;
        披风强化九阶段概率 = 10.0;
        披风强化十阶段概率 = 0.0;
        披风强化十一阶段概率 = -10.0;
        披风强化十二阶段概率 = -10.0;
        披风强化十三阶段概率 = -10.0;
        披风强化十四阶段概率 = -10.0;
        披风强化十五阶段概率 = -10.0;
        王龙的金币 = 5000000L;
        CoBatVuongLongKhong = 1;
        TyLeVangCuuTuyen = 0.8;
        王龙地图ID = 0;
        文件MD5 = string.Empty;
        再造金刚石攻击 = string.Empty;
        再造金刚石追伤 = string.Empty;
        再造金刚石武功 = string.Empty;
        再造金刚石命中 = string.Empty;
        再造金刚石生命 = string.Empty;
        再造寒玉石防御 = string.Empty;
        再造寒玉石回避 = string.Empty;
        再造寒玉石生命 = string.Empty;
        再造寒玉石内功 = string.Empty;
        再造寒玉石武防 = string.Empty;
        武功防降低百分比 = 0.925;
        武功防增加百分比 = 0.925;
        武功攻击力百分比 = 0.01;
        攻减防加乘 = 1.5;
        武功减武防加乘 = 1.3;
        BatTatMatKinhNghiemKhiChet = 0;
        TangTiLeKhiToDoi2Nguoi = 0.05;
        TangTiLeKhiToDoi3Nguoi = 0.1;
        TangTiLeKhiToDoi4Nguoi = 0.15;
        TangTiLeKhiToDoi5Nguoi = 0.2;
        TangTiLeKhiToDoi6Nguoi = 0.25;
        TangTiLeKhiToDoi7Nguoi = 0.3;
        TangTiLeKhiToDoi8Nguoi = 0.35;
        PhanTramTyLeRoiDoKhiNhom2Nguoi = 0.05;
        PhanTramTyLeRoiDoKhiNhom3Nguoi = 0.1;
        PhanTramTyLeRoiDoKhiNhom4Nguoi = 0.15;
        PhanTramTyLeRoiDoKhiNhom5Nguoi = 0.2;
        PhanTramTyLeRoiDoKhiNhom6Nguoi = 0.25;
        PhanTramTyLeRoiDoKhiNhom7Nguoi = 0.3;
        PhanTramTyLeRoiDoKhiNhom8Nguoi = 0.35;
        TangTiLeKhiBangPhaiCap4 = 0.02;
        TangTiLeKhiBangPhaiCap5 = 0.03;
        TangTiLeKhiBangPhaiCap6 = 0.05;
        TangTiLeKhiBangPhaiCap7 = 0.08;
        TangPhanTramKinhNghiemTuCap1GioiThieu = 1.1;
        TangPhanTramKinhNghiemTuCap1GioiThieu = 1.2;
        TangPhanTramKinhNghiemTuCap1GioiThieu = 1.3;
        TangPhanTramKinhNghiemTuPhanThuongToDoi = 0.2;
        TangPhanTramTienTuPhanThuongToDoi = 0.2;
        PhanTramTangKinhNghiemDanhChoVIP = 0.0;
        PhanTramTangKyNangDanhChoVIP = 0.0;
        PhanTramTangVangDanhChoVIP = 0.0;
        PhanTramTangTiLeHopThanhDanhChoVIP = 0.0;
        医生PK距离 = 50.0;
        弓箭手PK距离 = 60.0;
        神女PK距离 = 50.0;
        梅柳真PK距离 = 60.0;
        其他职业PK距离 = 40.0;
        医生打怪距离 = 50.0;
        弓箭手打怪距离 = 60.0;
        神女打怪距离 = 50.0;
        梅柳真打怪距离 = 60.0;
        其他职业打怪距离 = 40.0;
        TangTiLeRoiDoDanhChoVIP = 0;
        CoBatThuongGapDoiHayKhong = 0;
        GioBatDauThuongGapDoi = 21;
        PhutBatDauThuongGapDoi = 0;
        GiayBatDauThuongGapDoi = 0;
        ThoiGianKetThucThuongGapDoi = 120;
        HeSoKinhNghiemKhiThuongGapDoi = 2.0;
        HeSoTiLeRotVatPhamKhiThuongGapDoi = 2;
        HeSoVoHuanKhiThuongGapDoi = 2;
        CuongHoaAoChoangCoTieuHaoCashHayKhong = 0;
        SoLuongCuongHoaToiDaCuaLinhThu = 100;
        SoLuongCuongHoaToiDaCuaAoChoang = 100;
        ToiDaCuongHoaGiap = 15;
        SoLuongCashTieuHaoKhiCuongHoaAoChoang = 1;
        CuongHoaLinhThuCoTieuHaoHayKhong = 0;
        SoLuongVuHoangBaoTieuHaoKhiCuongHoaLinhThu = 1;
        SoLuongBangPhachThuyNgocTieuHaoKhiCuongHoaLinhThu = 1;
        天关经验提高百分比基数 = 0.0;
        天关物品爆率提高基数 = 0;
        天关经验提高百分比递增 = 0.0;
        天关物品爆率提高递增 = 0;
        PhatThongBaoTheLucChienSangMayChuKhac = 1;
        ChienTranhPheCungIPKhongTinhDiem = 0;
        DiemNhanDuocKhiTieuDietQuaiLonTrongTLC = 100;
        DiemNhanDuocKhiTieuDietQuaiNhoTrongTLC = 500;
        势力战踢人方案 = new List<KeyValuePair<int, int>>();
        所有势力战场次 = new ConcurrentDictionary<int, 势力战场次>();
        势力战参加最低转职 = 2;
        势力战参加最高转职 = 11;
        申请势力人物列表 = new ConcurrentDictionary<string, Players>();
        势力怪暴热血石 = "";
        势力战类型 = 0;
        势力战进程 = 0;
        势力战正分数 = 0;
        势力战邪分数 = 0;
        势力战正派参战人数 = 0;
        势力战邪派参战人数 = 0;
        TheLucChienCoDuocMoHayKhong = 0;
        DiemKhoiDauTheLucChien = 0;
        DemNguocMoTLCGiay = 0;
        CaiDatTheLucChien = "";
        TuDongDaNguoiKhiMoTLC = 0;
        ThoiGianChienDauTheLucChien = 30;
        ThoiGianChuanBiTheLucChien = 5;
        装备提真消耗 = 0;
        装备提真数量 = 0;
        随机BOSS出现时间表 = string.Empty;
        CoBatTinhNangXemBoiKhong = 1;
        CoBatTinhNangXemBoiNPCKhong = 1;
        PhiXemBoiBangVang = 2000000;
        PhiXemBoiBangCash = 200;
        制作物品列表 = new ConcurrentDictionary<int, CraftingItemRecipe>();
        制药物品列表 = new ConcurrentDictionary<int, AlchemyItemRecipe>();
        RanString = new string[14]
        {
            "~", "/", "@", "#", "$", "%", "^", "&", "*", "|",
            "<", ">", ":", "`"
        };
        平砍间隔时间 = 1000;
        强化一合成率 = 100.0;
        强化二合成率 = 90.0;
        强化三合成率 = 80.0;
        强化四合成率 = 70.0;
        强化五合成率 = 60.0;
        强化六合成率 = 50.0;
        强化七合成率 = 40.0;
        强化八合成率 = 30.0;
        强化九合成率 = 20.0;
        强化十合成率 = 10.0;
        强化十一合成率 = 5.0;
        强化十二合成率 = 5.0;
        强化十三合成率 = 5.0;
        强化十四合成率 = 5.0;
        强化十五合成率 = 5.0;
        KhongGioiHanTrongLuong = 0;
        HanhTrangGioiHanThoiGian = 0;
        开启下雪场景 = 0;
        CoBatMaAnToanHayKhong = 0;
        ChoPhepIpLocalKhiTest = 0;
        是否开启推广返利 = 0;
        CongThemThuocTinhTheoNapTichLuy = 0;
        ThongBaoThuocTinhNapTichLuy = 0;
        是否开启票红字 = 0;
        是否开启票红字2 = 0;
        CoBatXungDotThuocHayKhong = 0;
        水晶取玉符强1 = 0.0;
        水晶取玉符强2 = 0.0;
        水晶取玉符强3 = 0.0;
        水晶取玉符强4 = 0.0;
        水晶取玉符强5 = 0.0;
        水晶取玉符强6 = 0.0;
        水晶取玉符强7 = 0.0;
        水晶取玉符强8 = 0.0;
        水晶取玉符强9 = 0.0;
        水晶取玉符强10 = 0.0;
        至尊取玉符强11 = 0.0;
        至尊取玉符强12 = 0.0;
        至尊取玉符强13 = 0.0;
        至尊取玉符强14 = 0.0;
        至尊取玉符强15 = 0.0;
        CoSoBangKinhNghiemNangCap = 100.0;
        CoBatCoCheLuuKinhNghiemLenDatabaseHayKhong = 0;
        刺客攻击倍数 = 1.4;
        弓手攻击倍数 = 1.5;
        武器十五阶段添加攻击 = 0;
        武器十六阶段添加攻击 = 0;
        武器十七阶段添加攻击 = 0;
        武器十八阶段添加攻击 = 0;
        武器十九阶段添加攻击 = 0;
        武器二十阶段添加攻击 = 0;
        斗神称号激活方式 = 0;
        斗神称号需要数量 = 0;
        try
        {
            Kill = new List<KillClass>();
            帮战Namelist = new ConcurrentDictionary<int, 帮战Class>();
            W组队 = new ConcurrentDictionary<int, 组队Class>();
            公告 = new ConcurrentDictionary<int, 公告类>();
            等级奖励 = new ConcurrentDictionary<int, LevelRewardTier>();
            假人等级奖励 = new ConcurrentDictionary<int, BotLevelRewardTier>();
            比武泡点奖励 = new ConcurrentDictionary<int, ArenaPointRewardTier>();
            大乱斗奖励 = new ConcurrentDictionary<int, BattleRoyaleRewardTier>();
            石头属性调整 = new ConcurrentDictionary<int, 石头属性调整类>();
            气功加成 = new ConcurrentDictionary<int, 气功加成属性>();
            物品兑换 = new ConcurrentDictionary<int, 物品兑换类>();
            职业系数数据 = new ConcurrentDictionary<int, 职业系数类>();
            神器兑换 = new ConcurrentDictionary<int, 神器兑换类>();
            lever = new ConcurrentDictionary<int, double>();
            Wxlever = new ConcurrentDictionary<int, 武勋加成类>();
            Itme = new ConcurrentDictionary<int, ItmeClass>();
            ItmeTeM = new ConcurrentDictionary<long, LoaiVatPhamTrenMatDat>();
            TBL_KONGFU = new ConcurrentDictionary<int, LoaiVoCong>();
            MonSter = new ConcurrentDictionary<int, MonSterClss>();
            物品检查 = new List<检查物品类>();
            BossDrop = new List<DropClass>();
            Drop = new List<DropClass>();
            Drop_GS = new List<DropClass>();
            Open = new List<OpenClass>();
            套装数据 = new List<ItemSellClass>();
            Shop = new List<ShopClass>();
            Daoj = new List<ItemCombinationRule>();
            Mover = new List<MoveClass>();
            移动 = new List<坐标Class>();
            兑换码 = new ConcurrentDictionary<int, 兑换码Class>();
            对练区 = new List<坐标Class>();
            BOSSListTime = new List<int>();
            仙魔大战区域 = new List<坐标Class>();
            攻城战区域 = new List<坐标Class>();
            势力战区域 = new List<坐标Class>();
            帮战区 = new List<坐标Class>();
            开箱Lock = new object();
            地面物品Lock = new object();
            攻城怪物列表 = new List<攻城怪物>();
            伏魔洞怪物列表 = new List<伏魔洞怪物>();
            冰宫内城怪物列表 = new List<冰宫内城怪物>();
            活动副本怪物列表 = new List<活动副本怪物>();
        }
        catch (Exception ex)
        {
            Form1.WriteLine(100, "系统错误:World" + ex);
            Environment.Exit(0);
        }
    }

    public static void 发送地图PK公告2(int msg)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            foreach (int item in 限时PK地图列表)
            {
                if (value.NhanVatToaDo_BanDo == item)
                {
                    if (msg == 1)
                    {
                        value.系统提示("本地图现在开始开放PK", 6, "公告");
                    }
                    else
                    {
                        value.系统提示("时间太晚了,为了广大玩家身心健康,本地图现在开始禁止PK", 6, "公告");
                    }
                }
            }
        }
    }

    public static void 发送地图PK公告(int msg)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            foreach (int item in 限时PK地图列表)
            {
                if (value.NhanVatToaDo_BanDo == item)
                {
                    if (msg == 1)
                    {
                        value.系统提示("本地图现在开始开放PK", 6, "公告");
                    }
                    else
                    {
                        value.系统提示("本地图现在开始禁止PK", 6, "公告");
                    }
                }
            }
        }
    }

    private void 世界时间事件()
    {
        try
        {
            if ((int)DateTime.Now.Subtract(膜拜大神时间间隔).TotalMilliseconds >= 4000 && 充值榜第一名 != string.Empty)
            {
                foreach (Players value in allConnectedChars.Values)
                {
                    if (value.UserName == 充值榜第一名)
                    {
                        value.膜拜特效(特效道具ID, value.ID_ToanServerCuaNhanVat);
                    }
                }
                膜拜大神时间间隔 = DateTime.Now;
            }
            if (是否有人发红包 && (int)DateTime.Now.Subtract(发红包当前时间).TotalMilliseconds >= 红包检测时间)
            {
                是否有人发红包 = false;
                参加红包列表.Clear();
                红包系统 = new 发红包();
                发送特殊公告("由于剩余红包有没抢完系统自动回收！可以新一轮的发红包了！！", 6, "公告");
            }
            foreach (Players value2 in allConnectedChars.Values)
            {
                value2.称号物品结束();
                value2.时间物品结束();
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "膜拜/发红包/称号药品出错" + ex.Message);
        }
        try
        {
            foreach (Players value3 in allConnectedChars.Values)
            {
                if (value3.TrangThaiBatThuongCuaThanNu != null && value3.TrangThaiBatThuongCuaThanNu.ContainsKey(48))
                {
                    value3.HP_NhanVat -= (int)((double)value3.NhanVatToiDa_HP * 0.03);
                    if (value3.HP_NhanVat <= 0)
                    {
                        value3.HP_NhanVat = 1;
                    }
                    value3.更新HP_MP_SP();
                }
                if (value3.TrangThaiBatThuongCuaThanNu != null && value3.TrangThaiBatThuongCuaThanNu.ContainsKey(49))
                {
                    value3.HP_NhanVat -= (int)((double)value3.NhanVatToiDa_HP * 0.05);
                    if (value3.HP_NhanVat <= 0)
                    {
                        value3.HP_NhanVat = 1;
                    }
                    value3.更新HP_MP_SP();
                }
            }
        }
        catch (Exception ex2)
        {
            Form1.WriteLine(1, "神女异常错误/48/49" + ex2.Message);
        }
        try
        {
            if (CoBatNguoiChoiMayManHayKhong == 1 && DateTime.Now.Hour == ThoiGianBatDauNguoiChoiMayMan && DateTime.Now.Minute == PhutBatDauNguoiChoiMayMan && DateTime.Now.Second >= GiayBatDauNguoiChoiMayMan && 开启异口同声 == null)
            {
                开启异口同声 = new 异口同声();
                Form1.WriteLine(66, "自动开启异口同声成功");
            }
            if (幸运奖是否开启 == 1 && DateTime.Now.Hour == 幸运奖开启小时 && DateTime.Now.Minute == 幸运奖开启分 && DateTime.Now.Second >= 幸运奖开启秒 && 开启幸运玩家 == null)
            {
                if (IDMayChu == 1)
                {
                    开启幸运玩家 = new 幸运玩家();
                }
                else
                {
                    发送特殊公告("世界BOSS活动开启,请玩家到1线参加....", 6, "系统提示");
                }
                Form1.WriteLine(66, "自动开启幸运奖系统成功");
            }
            if (BOSS攻城是否开启 == 1 && DateTime.Now.Hour == BOSS攻城开启小时 && DateTime.Now.Minute == BOSS攻城开启分 && DateTime.Now.Second >= BOSS攻城开启秒 && boss攻城 == null)
            {
                boss攻城 = new boss攻城();
                Form1.WriteLine(66, "自动开启boss攻城成功");
            }
            if (世界BOSS攻城是否开启 == 1 && DateTime.Now.Hour == 世界BOSS攻城开启小时 && DateTime.Now.Minute == 世界BOSS攻城开启分 && DateTime.Now.Second >= 世界BOSS攻城开启秒 && 世界boss == null)
            {
                if (IDMayChu == 1)
                {
                    世界boss = new 世界BOSS();
                }
                else
                {
                    发送特殊公告("世界BOSS活动开启,请玩家到1线参加....", 6, "系统提示");
                }
                Form1.WriteLine(66, "自动开启世界boss成功");
            }
            if (CoBatThuongGapDoiHayKhong == 1 && DateTime.Now.Hour == GioBatDauThuongGapDoi && DateTime.Now.Minute == PhutBatDauThuongGapDoi && DateTime.Now.Second >= GiayBatDauThuongGapDoi && 开启全服经验 == null)
            {
                开启全服经验 = new 全服经验();
                Form1.WriteLine(66, "自动开启双倍经验成功");
            }
        }
        catch (Exception ex3)
        {
            Form1.WriteLine(1, "开启异口同声/幸运抽奖/BOSS攻城/世界BOSS/双倍/出错" + ex3.Message);
        }
        try
        {
            if (DateTime.Now.Hour == ThoiGianMoPKTrenBanDoGioiHan)
            {
                if (限时地图是否开启 == 0)
                {
                    限时地图是否开启 = 1;
                    发送地图PK公告(1);
                    Form1.WriteLine(66, "自动开启限时PK成功");
                }
            }
            else if (DateTime.Now.Hour == ThoiGianTatPKTrenBanDoGioiHan && 限时地图是否开启 == 1)
            {
                限时地图是否开启 = 0;
                发送地图PK公告(0);
                Form1.WriteLine(66, "自动关闭限时PK成功");
            }
            if (Convert.ToInt32(DateTime.Today.DayOfWeek) < 5 && 周末全天PK是否开启 == 1)
            {
                if (DateTime.Now.Hour == 工作日限时地图开PK时间)
                {
                    if (工作日限时地图是否开启 == 0)
                    {
                        工作日限时地图是否开启 = 1;
                        发送地图PK公告2(1);
                        Form1.WriteLine(66, "自动开启工作日限时PK成功");
                    }
                }
                else if (DateTime.Now.Hour == 工作日限时地图关PK时间 && 工作日限时地图是否开启 == 1)
                {
                    工作日限时地图是否开启 = 0;
                    发送地图PK公告2(0);
                    Form1.WriteLine(66, "自动关闭工作日限时PK成功");
                }
            }
        }
        catch (Exception ex4)
        {
            Form1.WriteLine(1, "限制PK出错" + ex4.Message);
        }
        try
        {
            if (Convert.ToInt32(DateTime.Today.DayOfWeek) == 1 && DateTime.Now.Hour == 0 && DateTime.Now.Minute == 1 && DateTime.Now.Second == 30)
            {
                DBA.ExeSqlCommand("UPDATE TBL_XWWL_Char SET FLD_讨伐次数=5 WHERE FLD_讨伐次数<5", "GameServer");
                DBA.ExeSqlCommand("DELETE FROM 荣誉讨伐排行");
                Form1.WriteLine(55, "活动删除讨伐排行榜");
                foreach (Players value4 in allConnectedChars.Values)
                {
                    if (value4.Client.在线)
                    {
                        value4.SoLanConLaiCuaPhoBan = 5;
                        value4.LuuDuLieuNhanVat();
                    }
                }
                发送特殊公告("每周讨伐已重置,每周一凌晨准时自动重置....", 6, "系统提示");
                Form1.WriteLine(66, "自动周一重置讨伐成功");
            }
            if (DateTime.Now.Hour == 0 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 20)
            {
                foreach (Players value5 in allConnectedChars.Values)
                {
                    value5.NhanCongTrangHangNgay = 0;
                    value5.MatVoCongTrang = 0;
                    value5.HoiPhucTheLuc = 100;
                    value5.ThucTinhHoaLongTrongKhoangThoiGian = 0;
                    value5.ThoiGianThucTinhHoaLongGiaiDoanHai = 0;
                    value5.UpdateSkillsAndStatus();
                }
                发送特殊公告("精力恢复100点,每日武勋,觉醒时间,每天凌晨准时自动重置....", 6, "系统提示");
                Form1.WriteLine(66, "自动每日觉醒时间恢复精力每日武勋任务成功");
            }
            if (DateTime.Now.Hour == 0 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 30)
            {
                DBA.ExeSqlCommand("UPDATE  TBL_XWWL_DROP  SET  当前数量=0 WHERE 最大数量>0", "PublicDb");
                SetDrop();
                发送特殊公告("每日凌晨准时自动重置掉落限制....", 6, "系统提示");
                Form1.WriteLine(66, "自动重置掉落成功");
            }
            if (是否开启安全模式 == 1 && DateTime.Now.Hour == int.Parse(安全模式时间[1]) && DateTime.Now.Minute == 0 && DateTime.Now.Second == 30)
            {
                foreach (Players value6 in allConnectedChars.Values)
                {
                    if (value6.DanhSachTrangThaiThem != null && value6.GetAddState(900000619))
                    {
                        value6.DanhSachTrangThaiThem[900000619].时间结束事件();
                    }
                    value6.CheDoAnToan = 0;
                }
                发送特殊公告("每天[" + int.Parse(安全模式时间[1]) + "]点,安全模式自动解除....", 6, "系统提示");
                Form1.WriteLine(66, "自动每日清理安全模式成功");
            }
        }
        catch (Exception ex5)
        {
            Form1.WriteLine(1, "安全/每日武勋/讨伐清零/出错" + ex5.Message);
        }
        try
        {
            if (CoBatVuongLongKhong == 1)
            {
                开启九泉王龙();
            }
            if (野外BOSS开关 == 1)
            {
                野外BOSS开启();
            }
            if (BOSSListTime.Count > 1)
            {
                随机BOSS开启();
            }
            if (CoBatTangXacSuatHopThanhCuongHoaKhong == 1)
            {
                概率周活动();
            }
            if (CoBatCamDiemTrongDauVoKhong == 1)
            {
                开启比武泡点();
            }
            if (CoBatDauVoCucHanKhong == 1)
            {
                开启极限比武();
            }
            if (MuaBaoLiXiDaDuocMoChua == 1)
            {
                开启红包雨();
            }
            if (南林钟离开关 == 1)
            {
                南林钟离开启();
            }
            if (DaiLoanDauCoDuocMoChua == 1)
            {
                开启大乱斗();
            }
            if (TheLucChienCoDuocMoHayKhong == 1)
            {
                开启势力战();
            }
            if (TranChienTienMaCoMoKhong == 1)
            {
                开启仙魔大战();
            }
            if (KichHoatHeThongCongThanhChien == 1)
            {
                开启攻城战();
            }
            if (BatHeThongTranChienMonPhai == 1)
            {
                帮战开启();
            }
            if (VoLamHuyetChienCoDuocMoKhong == 1)
            {
                武林血战开启();
            }
            if (BatTatTinhNangCaCuocCashTrongDauTap == 1)
            {
                PVP单挑开启();
            }
        }
        catch (Exception ex6)
        {
            Form1.WriteLine(1, "九泉/野外/随机/概率周/比武/红包雨/钟离/大乱斗/势力战/仙魔战/攻城战/出错" + ex6.Message);
        }
    }

    public static void 势力战开启公告(int 最低转职, int 最高转职)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            value.滚动公告(2046, "5", 最低转职 + "~" + 最高转职);
        }
    }

    public static int 取星期几()
    {
        int result = 0;
        switch (DateTime.Today.DayOfWeek.ToString())
        {
            case "Thursday":
                result = 4;
                break;
            case "Monday":
                result = 1;
                break;
            case "Saturday":
                result = 6;
                break;
            case "Sunday":
                result = 7;
                break;
            case "Friday":
                result = 5;
                break;
            case "Tuesday":
                result = 2;
                break;
            case "Wednesday":
                result = 3;
                break;
        }
        return result;
    }

    public World()
    {
        Timer.DelayCall(TimeSpan.FromMilliseconds(1000.0), TimeSpan.FromMilliseconds(1000.0), 世界时间事件);
        Timer.DelayCall(TimeSpan.FromMilliseconds(1000.0), TimeSpan.FromMilliseconds(1000.0), 卡黑屏核查);
        Timer.DelayCall(TimeSpan.FromMilliseconds(1500.0), TimeSpan.FromMilliseconds(1500.0), 内挂打怪);
        Timer.DelayCall(TimeSpan.FromMilliseconds(1500.0), TimeSpan.FromMilliseconds(1500.0), 内挂云挂机);
        Timer.DelayCall(TimeSpan.FromMilliseconds(1500.0), TimeSpan.FromMilliseconds(1500.0), 内挂小助手);
        Timer.DelayCall(TimeSpan.FromMilliseconds(1500.0), TimeSpan.FromMilliseconds(1500.0), 内挂打架);
        Timer.DelayCall(TimeSpan.FromMilliseconds(1500.0), TimeSpan.FromMilliseconds(1500.0), 接受组队核查);
        Timer.DelayCall(TimeSpan.FromMilliseconds(1500.0), TimeSpan.FromMilliseconds(1500.0), 发送组队核查);
        Timer.DelayCall(TimeSpan.FromMilliseconds(60000.0), TimeSpan.FromMilliseconds(1500.0), new TimerCallback(this.WorldEventTimer1minute));
    }

    public void 野外BOSS开启()
    {
        try
        {
            string[] array = 野外BOSS时间.Split('/');
            string[] array2 = array;
            foreach (string text in array2)
            {
                if (text.Length > 0 && DateTime.Now.Hour == Convert.ToInt32(text) && DateTime.Now.Minute == 0 && DateTime.Now.Second >= 0 && 野外boss == null)
                {
                    野外boss = new 野外BOSS();
                    Form1.WriteLine(66, "自动开启野外BOSS成功");
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "野外BOSS触发出错" + ex.Message);
        }
    }

    public void 南林钟离开启()
    {
        try
        {
            string[] array = 南林钟离时间.Split('/');
            string[] array2 = array;
            foreach (string text in array2)
            {
                if (text.Length > 0 && DateTime.Now.Hour == Convert.ToInt32(text) && DateTime.Now.Minute == 0 && DateTime.Now.Second >= 0 && 南林钟离 == null)
                {
                    南林钟离 = new BossClass();
                    Form1.WriteLine(66, "自动开启南林钟离成功");
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "南林钟离触发出错" + ex.Message);
        }
    }

    public void 帮战开启()
    {
        try
        {
            if (DateTime.Now.Hour == KhiHeThongTranChienMonPhaiDuocBat && DateTime.Now.Minute == DiemKhiHeThongTranChienMonPhaiDuocBat && DateTime.Now.Second >= ThoiGianGiayKichHoatHeThongChienMonPhai && 帮战 == null && CoMoThiTruongTienBacDungChungKhong == 0)
            {
                是否开启门战系统 = 1;
                胜利帮派ID = 0;
                帮战 = new 帮派战_门战();
                Form1.WriteLine(66, "自动开启帮战成功");
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "开启门战系统错误 " + ex.Message);
        }
    }

    public void 武林血战开启()
    {
        try
        {
            if (DateTime.Now.Hour == GioMoVoLamHuyetChien && DateTime.Now.Minute == PhutMoVoLamHuyetCHien && DateTime.Now.Second >= GiayMoVoLamHuyetChien && 个人血战 == null && CoMoThiTruongTienBacDungChungKhong == 0)
            {
                if (个人血战 != null)
                {
                    个人血战.Dispose();
                    个人血战 = null;
                }
                个人血战 = new 武林血战();
                Form1.WriteLine(66, "自动开启个人血战成功");
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "开启武林血战错误 " + ex.Message);
        }
    }

    public void PVP单挑开启()
    {
        try
        {
            if (EVEPVP == null && 擂台赛甲方 != null && 擂台赛乙方 != null)
            {
                EVEPVP = new EvePVPClass(擂台赛甲方, 擂台赛乙方);
                Form1.WriteLine(66, "自动开启个人战成功");
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "个人战/循环开启出错" + ex.Message);
        }
    }

    public void 随机BOSS开启()
    {
        try
        {
            for (int i = 0; i < BOSSListTime.Count; i++)
            {
                if (DateTime.Now.Hour == BOSSListTime[0] && DateTime.Now.Minute == BOSSListTime[1] && (DateTime.Now.Second == 0 || DateTime.Now.Second == 1 || DateTime.Now.Second == 2))
                {
                    if (!BOSSTIME)
                    {
                        BOSSTIME = true;
                        随机BOSS系统();
                        Form1.WriteLine(66, "自动开启随机BOSS成功");
                    }
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "泫勃派随机BOSS触发出错" + ex.Message);
        }
    }

    public void 开启极限比武()
    {
        try
        {
            string[] array = NgayTrongTuanMoDauVoCucHan.Split(':');
            for (int i = 0; i < array.Length; i++)
            {
                if (int.Parse(array[i]) == 取星期几() && DateTime.Now.Hour == GioMoDauVoCucHan && DateTime.Now.Minute == PhutMoDauVoCucHan && DateTime.Now.Second >= GiayMoDauVoCucHan && !极限比武台服务.IsCompetitionStarted() && CoMoThiTruongTienBacDungChungKhong == 0)
                {
                    极限比武台服务.StartCompetition();
                    Form1.WriteLine(66, "自动开启极限比武");
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "开启比武泡点触发出错" + ex.Message);
        }
    }

    public void 开启比武泡点()
    {
        try
        {
            string[] array = NgayTrongTuanMoCamDiemDauVo.Split(':');
            for (int i = 0; i < array.Length; i++)
            {
                if (int.Parse(array[i]) == 取星期几() && DateTime.Now.Hour == GioMoCamDiemTrongDauVo && DateTime.Now.Minute == PhutMoCamDiemTrongDauVo && DateTime.Now.Second >= GiayMoCamDiemTrongDauVo && 比武泡点 == null)
                {
                    DBA.ExeSqlCommand("DELETE FROM 荣誉比武排行 where 分区信息='" + MaPhanKhu + "'", "GameServer");
                    比武泡点 = new 比武泡点系统();
                    Form1.WriteLine(66, "自动开启比武泡点");
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "开启比武泡点触发出错" + ex.Message);
        }
    }

    public void 开启大乱斗()
    {
        try
        {
            string[] array = ThuTrongTuanBatDauDaiLoanDau.Split(':');
            for (int i = 0; i < array.Length; i++)
            {
                if (int.Parse(array[i]) == 取星期几() && DateTime.Now.Hour == GioBatDauCuaDaiLoanDau && DateTime.Now.Minute == PhutBatDauCuaDaiLoanDau && DateTime.Now.Second >= GiayBatDauCuaDaiLoanDau && 大乱斗 == null)
                {
                    DBA.ExeSqlCommand("DELETE FROM 荣誉乱斗排行 where 分区信息='" + MaPhanKhu + "'", "GameServer");
                    大乱斗 = new 大乱斗系统();
                    Form1.WriteLine(66, "自动开启大乱斗");
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "开启大乱斗触发出错" + ex.Message);
        }
    }

    public void 开启势力战()
    {
        try
        {
            string[] array = NgayTrongTuanMoTLC.Split(':');
            for (int i = 0; i < array.Length; i++)
            {
                if (int.Parse(array[i]) == 取星期几() && 所有势力战场次.TryGetValue(DateTime.Now.Hour, out var value) && DateTime.Now.Minute == DiemKhoiDauTheLucChien && DateTime.Now.Second == DemNguocMoTLCGiay && eve == null && CoMoThiTruongTienBacDungChungKhong == 0)
                {
                    势力战类型 = value.势力战类型;
                    势力战参加最低转职 = value.最小转职;
                    势力战参加最高转职 = value.最大转职;
                    eve = new EventClass();
                    势力战开启公告(value.最小转职, value.最大转职);
                    Form1.WriteLine(66, "自动开启势力战成功");
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "开启势力战触发出错" + ex.Message);
        }
    }

    public void 开启仙魔大战()
    {
        try
        {
            string[] array = NgayTrongTuanMoTranChienTienMa.Split(':');
            for (int i = 0; i < array.Length; i++)
            {
                if (int.Parse(array[i]) == 取星期几() && DateTime.Now.Hour == GioMoTranChienTienMa && DateTime.Now.Minute == PhutMoTranChienTienMa && DateTime.Now.Second == GiayMoTranChienTienMa && 仙魔大战 == null && CoMoThiTruongTienBacDungChungKhong == 0)
                {
                    DBA.ExeSqlCommand("DELETE FROM 荣誉仙魔排行 where 分区信息='" + MaPhanKhu + "'", "GameServer");
                    Form1.WriteLine(55, "活动删除荣誉仙魔排行");
                    仙魔大战 = new 仙魔大战Class();
                    Form1.WriteLine(66, "单线仙魔大战开启成功");
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "开启仙魔大战触发出错" + ex.Message);
        }
    }

    public void 开启攻城战()
    {
        try
        {
            string[] array = NgayTrongTuanBatDauCongThanhChien.Split(':');
            for (int i = 0; i < array.Length; i++)
            {
                if (int.Parse(array[i]) == 取星期几() && DateTime.Now.Hour == GioMoCongThanhChien && DateTime.Now.Minute == PhutMoCongThanhChien && DateTime.Now.Second == GiayMoCongThanhChien && 攻城 == null && CoMoThiTruongTienBacDungChungKhong == 0)
                {
                    攻城 = new 攻城战();
                    Form1.WriteLine(66, "单线攻城战开启成功");
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "开启攻城战触发出错" + ex.Message);
        }
    }

    public void 开启红包雨()
    {
        try
        {
            string[] array = ThuTrongTuanMoMuaLiXi.Split(':');
            for (int i = 0; i < array.Length; i++)
            {
                if (int.Parse(array[i]) == 取星期几() && DateTime.Now.Hour == GioBatDauMuaBaoLiXi && DateTime.Now.Minute == PhutBatDauMuaLiXi && DateTime.Now.Second >= GiayBatDauMuaLiXi && 红包雨 == null)
                {
                    红包雨 = new 红包雨系统();
                    Form1.WriteLine(66, "自动开启红包雨");
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "开启红包雨触发出错" + ex.Message);
        }
    }

    public void 概率周活动()
    {
        try
        {
            string[] array = NgayTrongTuanBatDauTinhNangHopThanhCuongHoa.Split(':');
            for (int i = 0; i < array.Length; i++)
            {
                if (int.Parse(array[i]) == 取星期几())
                {
                    if (DateTime.Now.Hour == GioMoTinhNangTangXacSuatHopThanhCuongHoa && DateTime.Now.Minute == PhutTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa && DateTime.Now.Second == GiayTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa && 是否开启强化合成概率周 == 0)
                    {
                        是否开启强化合成概率周 = 1;
                        发送特殊公告("强化合成概率提升:" + HeSoNhanXacSuatHopThanhCuongHoa * 100.0 + "%,活动开始", 6, "公告");
                        Form1.WriteLine(66, "自动开启强化合成概率成功");
                    }
                    if (DateTime.Now.Hour == GioKetThucTinhNangTangXacSuatHopThanhCuongHoa && DateTime.Now.Minute == PhutTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa && DateTime.Now.Second == GiayTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa && 是否开启强化合成概率周 == 1)
                    {
                        是否开启强化合成概率周 = 0;
                        发送特殊公告("强化合成概率提升:" + HeSoNhanXacSuatHopThanhCuongHoa * 100.0 + " %,活动结束", 6, "公告");
                        Form1.WriteLine(22, "自动关闭强化合成概率成功");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "强化合成概率周触发出错" + ex.Message);
        }
    }

    public void 开启九泉王龙()
    {
        try
        {
            bool flag = false;
            if (DateTime.Now.Hour == 0 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0)
            {
                delNpc(王龙地图ID, 15261);
                int mapp = RNG.Next(23002, 24000);
                AddNpc(15261, 0f, 0f, mapp);
                王龙地图ID = mapp;
                flag = true;
            }
            if (DateTime.Now.Hour == 4 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0)
            {
                delNpc(王龙地图ID, 15261);
                int mapp2 = RNG.Next(23002, 24000);
                AddNpc(15261, 0f, 0f, mapp2);
                王龙地图ID = mapp2;
                flag = true;
            }
            if (DateTime.Now.Hour == 8 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0)
            {
                delNpc(王龙地图ID, 15261);
                int mapp3 = RNG.Next(23002, 24000);
                AddNpc(15261, 0f, 0f, mapp3);
                王龙地图ID = mapp3;
                flag = true;
            }
            if (DateTime.Now.Hour == 12 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0)
            {
                delNpc(王龙地图ID, 15261);
                int mapp4 = RNG.Next(23002, 24000);
                AddNpc(15261, 0f, 0f, mapp4);
                王龙地图ID = mapp4;
                flag = true;
            }
            if (DateTime.Now.Hour == 16 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0)
            {
                delNpc(王龙地图ID, 15261);
                int mapp5 = RNG.Next(23002, 24000);
                AddNpc(15261, 0f, 0f, mapp5);
                王龙地图ID = mapp5;
                flag = true;
            }
            if (DateTime.Now.Hour == 20 && DateTime.Now.Minute == 0 && DateTime.Now.Second == 0)
            {
                delNpc(王龙地图ID, 15261);
                int mapp6 = RNG.Next(23002, 24000);
                AddNpc(15261, 0f, 0f, mapp6);
                王龙地图ID = mapp6;
                flag = true;
            }
            if (flag)
            {
                发送特殊公告("[BOSS王龙]现身九泉[" + (王龙地图ID - 23000) + "]层,当前九泉累积金币数为" + 王龙的金币 / 10000 + "万,泫勃派南门码头:殷黎亭", 6, "公告");
                Form1.WriteLine(66, "自动开启九泉王龙成功");
            }
        }
        catch
        {
            Form1.WriteLine(1, "九泉BOSS王龙错误");
        }
    }

    private void 接受组队核查()
    {
        try
        {
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.CheDoOfflineAutoDanhQuai == 1)
                {
                    value.假人自动接受组队();
                }
            }
        }
        catch
        {
            Form1.WriteLine(1, "接受组队核查报错踢号循环出错");
        }
    }

    private void 发送组队核查()
    {
        try
        {
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.CheDoOfflineAutoDanhQuai == 1)
                {
                    value.假人检查组队();
                }
            }
        }
        catch
        {
            Form1.WriteLine(1, "发送组队核查报错踢号循环出错");
        }
    }

    private void 内挂打怪()
    {
        try
        {
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.Client != null && !value.PlayerDeath && (long)value.HP_NhanVat > 0L && value.CheDoOfflineAutoDanhQuai == 1)
                {
                    value.假人开始挂机();
                }
            }
        }
        catch
        {
            Form1.WriteLine(1, "离线挂机打怪 循环出现错误");
        }
    }

    private void 内挂小助手()
    {
        try
        {
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.Client != null && !value.PlayerDeath && (long)value.HP_NhanVat > 0L && value.CheDoAuToDanhQuaiTroThu == 1)
                {
                    江湖小助手系统.江湖小助手(value);
                }
            }
        }
        catch
        {
            Form1.WriteLine(1, "小助手 循环出现错误");
        }
    }

    private void 内挂云挂机()
    {
        try
        {
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.Client != null && !value.PlayerDeath && (long)value.HP_NhanVat > 0L && value.CheDoDanhQuaiTuDong == 1)
                {
                    云挂机系统.离线云挂机(value);
                }
            }
        }
        catch
        {
            Form1.WriteLine(1, "云挂机 循环出现错误");
        }
    }

    private void 内挂打架()
    {
        try
        {
            foreach (Players value in allConnectedChars.Values)
            {
                if (value.Client != null && !value.PlayerDeath && (long)value.HP_NhanVat > 0L && value.CheDoOfflinePvP == 1)
                {
                    离线打架系统.离线打架(value);
                }
            }
        }
        catch
        {
            Form1.WriteLine(1, "离线打架 循环出现错误");
        }
    }

    private void 卡黑屏核查()
    {
        try
        {
            foreach (Players value in allConnectedChars.Values)
            {
                if (!value.Client.挂机 && !value.Client.假人 && !value.Client.云挂机 && value.SoLanBaoLoi >= SoLanBiDaDoLoi)
                {
                    RxjhClass.卡号记录(value.Userid, value.UserName, "报错次数", value.Player_Job, MaPhanKhu);
                    value.系统提示("你被系统踢出,检测到错误次数超过" + value.SoLanBaoLoi + "次。请重新上线即可", 50, "系统提示");
                    value.Client.Dispose();
                }
                if ((!value.Client.挂机 && !value.Client.假人 && !value.Client.云挂机 && value.PlayerDeath) || value.HP_NhanVat < 0)
                {
                    if (!value.触发新手安全区(value))
                    {
                        value.DemGioKhiChetKhongHoiSinh++;
                    }
                    if (value.DemGioKhiChetKhongHoiSinh > ThoiGianDaTaiKhoanKhiChetKhongHoiSinh)
                    {
                        RxjhClass.卡号记录(value.Userid, value.UserName, "死亡1小时", value.Player_Job, MaPhanKhu);
                        value.系统提示("死亡延迟复活超过1小时被系统踢出。请重新上线即可", 50, "系统提示");
                        value.Client.Dispose();
                    }
                }
                if (value.TaiKhoanCoPhaiDangOnline > 1)
                {
                }
                if (!value.Client.挂机 && !value.Client.假人 && !value.Client.云挂机)
                {
                    value.DemGioKhiNhanVatOnline++;
                    if (value.DemGioKhiNhanVatOnline <= 30)
                    {
                        value.查询随机检测();
                    }
                    if (value.DemGioKhiNhanVatOnline == value.DangNhapThoiGianNgauNhien)
                    {
                        value.DangOnlineTrongThoiGianNgauNhien++;
                        value.保存随机检测();
                    }
                    if (value.DemGioKhiNhanVatOnline == 3600 && value.DatabaseBiKhoaDoHack)
                    {
                        value.DatabaseBiKhoaDoHack = false;
                        value.系统提示("异常IP登陆已解除.");
                    }
                }
                if (value.DangOnlineTrongThoiGianNgauNhien <= 1)
                {
                }
            }
        }
        catch
        {
            Form1.WriteLine(1, "同进/报错/踢号/循环出错");
        }
    }

    public static void 随机BOSS系统()
    {
        try
        {
            string text = string.Empty;
            int num = 0;
            int num2 = 0;
            ConcurrentDictionary<int, NpcClass> concurrentDictionary = new ConcurrentDictionary<int, NpcClass>();
            int num3 = 1;
            foreach (NpcClass value2 in MapClass.GetnpcTemplate(101).Values)
            {
                if (value2.IsNpc != 1)
                {
                    concurrentDictionary.TryAdd(num3, value2);
                    num3++;
                }
            }
            int key = RNG.Next(1, concurrentDictionary.Count - 1);
            if (!concurrentDictionary.TryGetValue(key, out var value))
            {
                return;
            }
            int num4 = 0;
            foreach (MonSterClss value3 in MonSter.Values)
            {
                if (value3.FLD_BOSS == 1 && value3.FLD_PID == 15259)
                {
                    float num5 = value.Rxjh_X + (float)num4;
                    float num6 = value.Rxjh_Y - (float)num4;
                    AddNpc(value3.FLD_PID, (int)num5, (int)num6, 101);
                    num = (int)value.Rxjh_X;
                    num2 = (int)value.Rxjh_Y;
                    text = value3.Name;
                    num4 += 10;
                }
            }
            foreach (Players value4 in allConnectedChars.Values)
            {
                if (!value4.Client.挂机)
                {
                    value4.发送传音消息(value4, text.Replace("\r", string.Empty) + "携带大量宝物出现在泫勃派" + num + "," + num2 + "。", 4);
                }
            }
            if (BOSS时间计时器 != null)
            {
                BOSS时间计时器.Enabled = false;
                BOSS时间计时器.Close();
                BOSS时间计时器.Dispose();
                BOSS时间计时器 = null;
            }
            BOSS时间计时器 = new System.Timers.Timer(3600000.0);
            BOSS时间计时器.Elapsed += BOSS时间结束事件;
            BOSS时间计时器.Enabled = true;
            BOSS时间计时器.AutoReset = false;
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "随机BOSS系统加载NPC数据  出错：" + ex);
        }
    }

    private static void BOSS时间结束事件(object source, ElapsedEventArgs e)
    {
        try
        {
            BOSSTIME = false;
            if (BOSS时间计时器 != null)
            {
                BOSS时间计时器.Enabled = false;
                BOSS时间计时器.Close();
                BOSS时间计时器.Dispose();
                BOSS时间计时器 = null;
            }
        }
        catch (Exception ex)
        {
            if (BOSS时间计时器 != null)
            {
                BOSS时间计时器.Enabled = false;
                BOSS时间计时器.Close();
                BOSS时间计时器.Dispose();
                BOSS时间计时器 = null;
            }
            Form1.WriteLine(1, "随机BOSS时间结束事件出错：" + ex);
        }
    }

    public void SetScript()
    {
        脚本 = new ScriptClass();
    }

    public static void 全局提示(string name, int type, string msg)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            if (!value.Client.挂机)
            {
                value.系统提示(msg, type, name);
            }
        }
    }

    public static void PK全局提示(string name, int type, string msg)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            if (!value.Client.挂机 && value.PK提示 == 1)
            {
                value.系统提示(msg, type, name);
            }
        }
    }

    public static void 掉落全局提示(string name, int type, string msg)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            if (!value.Client.挂机 && value.掉落提示 == 1)
            {
                value.系统提示(msg, type, name);
            }
        }
    }

    public static void 开箱全局提示(string name, int type, string msg)
    {
        foreach (Players value in allConnectedChars.Values)
        {
            if (!value.Client.挂机 && value.开箱提示 == 1)
            {
                value.系统提示(msg, type, name);
            }
        }
    }

    public static int ReadIntFromConfig(string section, string key, int defaultValue)
    {
        string val = Config.IniReadValue(section, key).Trim();
        return int.TryParse(val, out int result) ? result : defaultValue;
    }

    public void SetConfig()
    {
        string text = "获取配置文件路径";
        try
        {
            Language_Charset = Config.IniReadValue("GameServer", "Language_Charset").Trim() == "" ? 1252 : ParseIniSafe(Config.IniReadValue("GameServer", "Language_Charset"), "Language_Charset", 1252);
            Config.Path = Application.StartupPath + "\\config\\config.ini";
            text = "1";
            MainServer = ((Config.IniReadValue("GameServer", "主服务器").Trim().Length == 0) ? MainServer : ParseIniSafe(Config.IniReadValue("GameServer", "主服务器"), "主服务器", MainServer));
            SoKetNoiToiDaCuaCongDangNhapGame = ((Config.IniReadValue("GameServer", "Số Kết Nối Tối Đa Của Cổng Đăng Nhập Game").Trim().Length == 0) ? SoKetNoiToiDaCuaCongDangNhapGame : ParseIniSafe(Config.IniReadValue("GameServer", "Số Kết Nối Tối Đa Của Cổng Đăng Nhập Game"), "Số Kết Nối Tối Đa Của Cổng Đăng Nhập Game", SoKetNoiToiDaCuaCongDangNhapGame));
            ThoiGianKetNoiToiDaCuaCongDangNhapGame = ((Config.IniReadValue("GameServer", "Thời Gian Kết Nối Tối Đa Của Cổng Đăng Nhập Game").Trim().Length == 0) ? ThoiGianKetNoiToiDaCuaCongDangNhapGame : ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Kết Nối Tối Đa Của Cổng Đăng Nhập Game"), "Thời Gian Kết Nối Tối Đa Của Cổng Đăng Nhập Game", ThoiGianKetNoiToiDaCuaCongDangNhapGame));
            ChanIP = Config.IniReadValue("GameServer", "Chặn IP").Trim().ToLower() == "true";
            NgatKetNoi = Config.IniReadValue("GameServer", "Ngắt Kết Nối").Trim().ToLower() == "true";
            ThemVaoDanhSachLoc = Config.IniReadValue("GameServer", "Thêm Vào Danh Sách Lọc").Trim().ToLower() == "true";
            Key1 = Config.IniReadValue("GameServer", "Key1").Trim();
            Key2 = Config.IniReadValue("GameServer", "Key2").Trim();
            CoSoPhatBaoLiXi = ((Config.IniReadValue("GameServer", "Cơ Số Phát Bao Lì Xì").Trim().Length == 0) ? CoSoPhatBaoLiXi : double.Parse(Config.IniReadValue("GameServer", "Cơ Số Phát Bao Lì Xì").Trim()));
            HeSoNhanKinhNghiem = ((Config.IniReadValue("GameServer", "Hệ Số Nhân Kinh Nghiệm").Trim().Length == 0) ? HeSoNhanKinhNghiem : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Nhân Kinh Nghiệm").Trim()));
            HeSoNhanTien = ((Config.IniReadValue("GameServer", "Hệ Số Nhân Tiền").Trim().Length == 0) ? HeSoNhanTien : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Nhân Tiền").Trim()));
            TyLeThanhCongHapThuLinhHon = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Hấp Thụ Linh Hồn").Trim().Length == 0) ? TyLeThanhCongHapThuLinhHon : ParseIniSafe(Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Hấp Thụ Linh Hồn"), "Tỷ Lệ Thành Công Hấp Thụ Linh Hồn", TyLeThanhCongHapThuLinhHon));
            HeSoNhanKyNang = ((Config.IniReadValue("GameServer", "Hệ Số Nhân Kỹ Năng").Trim().Length == 0) ? HeSoNhanKyNang : ParseIniSafe(Config.IniReadValue("GameServer", "Hệ Số Nhân Kỹ Năng"), "Hệ Số Nhân Kỹ Năng", HeSoNhanKyNang));
            TyLeThayTheThanhCongThuocTinh1 = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 1").Trim().Length == 0) ? TyLeThayTheThanhCongThuocTinh1 : ParseIniSafe(Config.IniReadValue("GameServer", "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 1"), "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 1", TyLeThayTheThanhCongThuocTinh1));
            text = "20";
            TyLeRoiDo = ((Config.IniReadValue("GameServer", "Tỷ Lệ Rơi Đồ").Trim().Length == 0) ? TyLeRoiDo : ParseIniSafe(Config.IniReadValue("GameServer", "Tỷ Lệ Rơi Đồ"), "Tỷ Lệ Rơi Đồ", TyLeRoiDo));
            SoNguoiOnlineToiDa = ((Config.IniReadValue("GameServer", "Số Người Online Tối Đa").Trim().Length == 0) ? SoNguoiOnlineToiDa : ParseIniSafe(Config.IniReadValue("GameServer", "Số Người Online Tối Đa"), "Số Người Online Tối Đa", SoNguoiOnlineToiDa));
            IDNhomMayChu = ((Config.IniReadValue("GameServer", "ID Nhóm Máy Chủ").Trim().Length == 0) ? IDNhomMayChu : ParseIniSafe(Config.IniReadValue("GameServer", "ID Nhóm Máy Chủ"), "ID Nhóm Máy Chủ", IDNhomMayChu));
            IDMayChu = ((Config.IniReadValue("GameServer", "ID Máy Chủ").Trim().Length == 0) ? IDMayChu : ParseIniSafe(Config.IniReadValue("GameServer", "ID Máy Chủ"), "ID Máy Chủ", IDMayChu));
            CongMayChuTroChoi = ((Config.IniReadValue("GameServer", "Cổng Máy Chủ Trò Chơi").Trim().Length == 0) ? CongMayChuTroChoi : ParseIniSafe(Config.IniReadValue("GameServer", "Cổng Máy Chủ Trò Chơi"), "Cổng Máy Chủ Trò Chơi", CongMayChuTroChoi));
            // Đồng bộ port quảng cáo lên LS (游戏服务器端口2) với port nghe thật ngay khi đọc ini:
            // Connect.ConnectCallback đăng ký "更新服务器端口" trước khi Listener.Start() gán port,
            // nên nếu giữ mặc định 13001 thì LS quảng cáo 13001 trong 0x8064 → client nối hư không.
            游戏服务器端口2 = CongMayChuTroChoi;
            PortMayChuXacThucTaiKhoan = ((Config.IniReadValue("GameServer", "Port Máy Chủ Xác Thực Tài Khoản").Trim().Length == 0) ? PortMayChuXacThucTaiKhoan : ParseIniSafe(Config.IniReadValue("GameServer", "Port Máy Chủ Xác Thực Tài Khoản"), "Port Máy Chủ Xác Thực Tài Khoản", PortMayChuXacThucTaiKhoan));
            IPMayChuXacThucTaiKhoan = Config.IniReadValue("GameServer", "IP Máy Chủ Xác Thực Tài Khoản").Trim();
            TenMayChu = Config.IniReadValue("GameServer", "Tên Máy Chủ").Trim();
            CongMayChuBachBaoCacMoi = ((Config.IniReadValue("GameServer", "Cổng Máy Chủ Bách Bảo Các Mới").Trim().Length == 0) ? CongMayChuBachBaoCacMoi : ParseIniSafe(Config.IniReadValue("GameServer", "Cổng Máy Chủ Bách Bảo Các Mới"), "Cổng Máy Chủ Bách Bảo Các Mới", CongMayChuBachBaoCacMoi));
            DiaChiBachBaoCacMoi = Config.IniReadValue("GameServer", "Địa Chỉ Bách Bảo Các Mới").Trim();
            CongMayChuBachBaoCacCu = ((Config.IniReadValue("GameServer", "Cổng Máy Chủ Bách Bảo Các Cũ").Trim().Length == 0) ? CongMayChuBachBaoCacCu : ParseIniSafe(Config.IniReadValue("GameServer", "Cổng Máy Chủ Bách Bảo Các Cũ"), "Cổng Máy Chủ Bách Bảo Các Cũ", CongMayChuBachBaoCacCu));
            DiaChiBachBaoCacCu = Config.IniReadValue("GameServer", "Địa Chỉ Bách Bảo Các Cũ").Trim();
            CongTacBachBaoCac = ParseIniSafe(Config.IniReadValue("GameServer", "Công Tắc Bách Bảo Các"), "Công Tắc Bách Bảo Các", CongTacBachBaoCac);
            KenhVIP = ParseIniSafe(Config.IniReadValue("GameServer", "Kênh VIP"), "Kênh VIP", 0);
            CoBatPhuHonKhong = ((Config.IniReadValue("GameServer", "Có Bật Phụ Hồn Không").Trim().Length == 0) ? CoBatPhuHonKhong : ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Phụ Hồn Không"), "Có Bật Phụ Hồn Không", CoBatPhuHonKhong));
            SoLuongPhuHonToiDa = ((Config.IniReadValue("GameServer", "Số Lượng Phụ Hồn Tối Đa").Trim().Length == 0) ? SoLuongPhuHonToiDa : ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Phụ Hồn Tối Đa"), "Số Lượng Phụ Hồn Tối Đa", SoLuongPhuHonToiDa));
            PhuHonTangSucChienDau = ((Config.IniReadValue("GameServer", "Phụ Hồn Tăng Sức Chiến Đấu").Trim().Length == 0) ? PhuHonTangSucChienDau : ParseIniSafe(Config.IniReadValue("GameServer", "Phụ Hồn Tăng Sức Chiến Đấu"), "Phụ Hồn Tăng Sức Chiến Đấu", PhuHonTangSucChienDau));
            CuongHoaTangThemLucChien = ((Config.IniReadValue("GameServer", "Cường Hóa Tăng Thêm Lực Chiến").Trim().Length == 0) ? CuongHoaTangThemLucChien : ParseIniSafe(Config.IniReadValue("GameServer", "Cường Hóa Tăng Thêm Lực Chiến"), "Cường Hóa Tăng Thêm Lực Chiến", CuongHoaTangThemLucChien));
            PhuHonTangTanCong = ((Config.IniReadValue("GameServer", "Phụ Hồn Tăng Tấn Công").Trim().Length == 0) ? PhuHonTangTanCong : ParseIniSafe(Config.IniReadValue("GameServer", "Phụ Hồn Tăng Tấn Công"), "Phụ Hồn Tăng Tấn Công", PhuHonTangTanCong));
            PhuHonTangPhongThu = ((Config.IniReadValue("GameServer", "Phụ Hồn Tăng Phòng Thủ").Trim().Length == 0) ? PhuHonTangPhongThu : ParseIniSafe(Config.IniReadValue("GameServer", "Phụ Hồn Tăng Phòng Thủ"), "Phụ Hồn Tăng Phòng Thủ", PhuHonTangPhongThu));
            TranChienTienMaCoMoKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Trận Chiến Tiên Ma Có Mở Không"), "Trận Chiến Tiên Ma Có Mở Không", TranChienTienMaCoMoKhong);
            GioMoTranChienTienMa = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Mở Trận Chiến Tiên Ma"), "Giờ Mở Trận Chiến Tiên Ma", GioMoTranChienTienMa);
            text = "40";
            PhutMoTranChienTienMa = ParseIniSafe(Config.IniReadValue("GameServer", "Phút Mở Trận Chiến Tiên Ma"), "Phút Mở Trận Chiến Tiên Ma", PhutMoTranChienTienMa);
            GiayMoTranChienTienMa = ParseIniSafe(Config.IniReadValue("GameServer", "Giây Mở Trận Chiến Tiên Ma"), "Giây Mở Trận Chiến Tiên Ma", GiayMoTranChienTienMa);
            ThoiLuongTranChienTienMa = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Lượng Trận Chiến Tiên Ma"), "Thời Lượng Trận Chiến Tiên Ma", ThoiLuongTranChienTienMa);
            ThoiGianChuanBiTranChienTienMa = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Chuẩn Bị Trận Chiến Tiên Ma"), "Thời Gian Chuẩn Bị Trận Chiến Tiên Ma", ThoiGianChuanBiTranChienTienMa);
            CoBatTangXacSuatHopThanhCuongHoaKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Tăng Xác Suất Hợp Thành Cường Hóa Không"), "Có Bật Tăng Xác Suất Hợp Thành Cường Hóa Không", CoBatTangXacSuatHopThanhCuongHoaKhong);
            GioMoTinhNangTangXacSuatHopThanhCuongHoa = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Mở Tính Năng Tăng Xác Suất Hợp Thành Cường Hóa"), "Giờ Mở Tính Năng Tăng Xác Suất Hợp Thành Cường Hóa", GioMoTinhNangTangXacSuatHopThanhCuongHoa);
            GioKetThucTinhNangTangXacSuatHopThanhCuongHoa = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Kết Thúc Tính Năng Tăng Xác Suất Hợp Thành Cường Hóa"), "Giờ Kết Thúc Tính Năng Tăng Xác Suất Hợp Thành Cường Hóa", GioKetThucTinhNangTangXacSuatHopThanhCuongHoa);
            PhutTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa = ParseIniSafe(Config.IniReadValue("GameServer", "Phút Trong Giờ Của Tính Năng Tăng Xác Suất Hợp Thành Cường Hóa"), "Phút Trong Giờ Của Tính Năng Tăng Xác Suất Hợp Thành Cường Hóa", PhutTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa);
            GiayTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa = ParseIniSafe(Config.IniReadValue("GameServer", "Giây Trong Giờ Của Tính Năng Tăng Xác Suất Hợp Thành Cường Hóa"), "Giây Trong Giờ Của Tính Năng Tăng Xác Suất Hợp Thành Cường Hóa", GiayTrongGioCuaTInhNangTangXacSuatHopThanhCuongHoa);
            HeSoNhanXacSuatHopThanhCuongHoa = ((Config.IniReadValue("GameServer", "Hệ Số Nhân Xác Suất Hợp Thành Cường Hóa").Length == 0) ? HeSoNhanXacSuatHopThanhCuongHoa : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Nhân Xác Suất Hợp Thành Cường Hóa")));
            NgayTrongTuanBatDauTinhNangHopThanhCuongHoa = Config.IniReadValue("GameServer", "Ngày Trong Tuần Bắt Đầu Tính Năng Tăng Xác Suất Hợp Thành Cường Hóa").Trim();
            KhoaGioiVaTaiKhoan = ParseIniSafe(Config.IniReadValue("GameServer", "Khóa Gói Và Tài Khoản"), "Khóa Gói Và Tài Khoản", 0);
            狮子吼最大数 = ((Config.IniReadValue("GameServer", "狮子吼最大数").Trim().Length == 0) ? 50 : ParseIniSafe(Config.IniReadValue("GameServer", "狮子吼最大数"), "狮子吼最大数", 50));
            TyLeThanhCongLinhHonDau = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Linh Hồn Đầu").Length == 0) ? TyLeThanhCongLinhHonDau : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Linh Hồn Đầu")));
            TyLeThanhCongLinhHonTrung = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Linh Hồn Trung").Length == 0) ? TyLeThanhCongLinhHonTrung : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Linh Hồn Trung")));
            TyLeThanhCongTuThan = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Tứ Thần").Length == 0) ? TyLeThanhCongTuThan : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Tứ Thần")));
            TyLeThanhCongCuonTuThan = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Cuộn Tứ Thần").Length == 0) ? TyLeThanhCongCuonTuThan : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Cuộn Tứ Thần")));
            TyLeThanhCongPhuChuyenCuongHoa = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Phù Chuyển Cường Hóa").Length == 0) ? TyLeThanhCongPhuChuyenCuongHoa : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Phù Chuyển Cường Hóa")));
            text = "60";
            TyLeThanhCongRutTinh = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Rút Tinh").Length == 0) ? TyLeThanhCongRutTinh : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Thành Công Rút Tinh")));
            HopThanhCash = ((Config.IniReadValue("GameServer", "Hợp Thành Cash").Trim().Length == 0) ? HopThanhCash : ParseIniSafe(Config.IniReadValue("GameServer", "Hợp Thành Cash"), "Hợp Thành Cash", HopThanhCash));
            BatTatTinhNangDoiCashSangDiem = ((Config.IniReadValue("GameServer", "Bật Hoặc Tắt Tính Năng Đổi Cash Sang Điểm").Trim().Length == 0) ? BatTatTinhNangDoiCashSangDiem : ParseIniSafe(Config.IniReadValue("GameServer", "Bật Hoặc Tắt Tính Năng Đổi Cash Sang Điểm"), "Bật Hoặc Tắt Tính Năng Đổi Cash Sang Điểm", BatTatTinhNangDoiCashSangDiem));
            BatTatBangXepHangTieuDungBachBaoCac = ((Config.IniReadValue("GameServer", "Bật Hoặc Tắt Bảng Xếp Hạng Tiêu Dùng Bách Bảo Các").Trim().Length == 0) ? BatTatBangXepHangTieuDungBachBaoCac : ParseIniSafe(Config.IniReadValue("GameServer", "Bật Hoặc Tắt Bảng Xếp Hạng Tiêu Dùng Bách Bảo Các"), "Bật Hoặc Tắt Bảng Xếp Hạng Tiêu Dùng Bách Bảo Các", BatTatBangXepHangTieuDungBachBaoCac));
            版本验证时间 = ((Config.IniReadValue("GameServer", "版本验证时间").Trim().Length == 0) ? 版本验证时间 : ParseIniSafe(Config.IniReadValue("GameServer", "版本验证时间"), "版本验证时间", 版本验证时间));
            ThongBaoDaiGiaDangNhap = ((Config.IniReadValue("GameServer", "Thông Báo Đại Gia Đăng Nhập").Trim().Length == 0) ? ThongBaoDaiGiaDangNhap : ParseIniSafe(Config.IniReadValue("GameServer", "Thông Báo Đại Gia Đăng Nhập"), "Thông Báo Đại Gia Đăng Nhập", ThongBaoDaiGiaDangNhap));
            ThongBaoTop10DangNhap = ((Config.IniReadValue("GameServer", "Thông Báo Top 10 Đăng Nhập").Trim().Length == 0) ? ThongBaoTop10DangNhap : ParseIniSafe(Config.IniReadValue("GameServer", "Thông Báo Top 10 Đăng Nhập"), "Thông Báo Top 10 Đăng Nhập", ThongBaoTop10DangNhap));
            ThongBaoVIPDangNhap = ((Config.IniReadValue("GameServer", "Thông báo VIP Đăng Nhập").Trim().Length == 0) ? ThongBaoVIPDangNhap : ParseIniSafe(Config.IniReadValue("GameServer", "Thông báo VIP Đăng Nhập"), "Thông báo VIP Đăng Nhập", ThongBaoVIPDangNhap));
            NoiDungThongBaiVIPKhiDangNhap = ((Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Khi Đăng Nhập").Trim().Length == 0) ? NoiDungThongBaiVIPKhiDangNhap : Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Khi Đăng Nhập").Trim());
            BanDoVIP = Config.IniReadValue("GameServer", "Bản Đồ VIP").Trim();
            NoiDungThongBaoTop10DangNhap = ((Config.IniReadValue("GameServer", "Nội Dung Thông Báo Top 10 Đăng Nhập").Trim().Length == 0) ? NoiDungThongBaoTop10DangNhap : Config.IniReadValue("GameServer", "Nội Dung Thông Báo Top 10 Đăng Nhập").Trim());
            NoiDungThongBaoDaiGiaKhiDangNhap = ((Config.IniReadValue("GameServer", "Nội Dung Thông Báo Đại Gia Khi Đăng Nhập").Trim().Length == 0) ? NoiDungThongBaoDaiGiaKhiDangNhap : Config.IniReadValue("GameServer", "Nội Dung Thông Báo Đại Gia Khi Đăng Nhập").Trim());
            查非法物品 = ((Config.IniReadValue("GameServer", "查非法物品").Trim().Length == 0) ? 查非法物品 : ParseIniSafe(Config.IniReadValue("GameServer", "查非法物品"), "查非法物品", 查非法物品));
            查非法物品操作 = ((Config.IniReadValue("GameServer", "查非法物品操作").Trim().Length == 0) ? 查非法物品操作 : ParseIniSafe(Config.IniReadValue("GameServer", "查非法物品操作"), "查非法物品操作", 查非法物品操作));
            text = "80";
            VatPhamThuongKhiThangTranChienTienMa = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Khi Thắng Trận Chiến Tiên Ma").Trim();
            VatPhamThuongKhiThuaTranChienTienMa = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Khi Thua Trận Chiến Tiên Ma").Trim();
            VatPhamThuongKhiHoaTranChienTienMa = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Khi Hòa Trận Chiến Tiên Ma").Trim();
            VatPhamThuongKhiThangTLC = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Khi Thắng Thế Lực Chiến").Trim();
            VatPhamThuongKhiThamGiaTLC = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Khi Tham Gia Thế Lức Chiến").Trim();
            VatPhamThuongThangLoiThienMa = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Thắng Lợi Thiên Ma").Trim();
            VatPhamThuongThatBaiThienMa = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Thất Bại Thiên Ma").Trim();
            VatPhamThuongKhiThamGiaTranChienMonPhai = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Khi Tham Gia Trận Chiến Môn Phái").Trim();
            世界BOSS奖励物品 = Config.IniReadValue("GameServer", "世界BOSS奖励物品").Trim();
            VatPhamCanDeHopThanhVuKhi = Config.IniReadValue("GameServer", "Vật Phẩm Cần Để Hợp Thành Vũ Khí").Trim();
            VatPhamCanDeHopThanhTrangBi = Config.IniReadValue("GameServer", "Vật Phẩm Cần Để Hợp Thành Trang Bị").Trim();
            是否开启打坐打怪 = ParseIniSafe(Config.IniReadValue("GameServer", "是否开启打坐打怪"), "是否开启打坐打怪", 是否开启打坐打怪);
            text = "90";
            TangCuongThuCungCaoCap = Config.IniReadValue("GameServer", "Tăng Cường Thú Cưng Cao Cấp").Trim().Split(';');
            TangCuongThuCungBaoVat = Config.IniReadValue("GameServer", "Tăng Cường Thú Cưng Bảo Vật").Trim().Split(';');
            TangCuongThuCungHuyenThoai = Config.IniReadValue("GameServer", "Tăng Cường Thú Cưng Huyền Thoại").Trim().Split(';');
            TangCuongThuCungThanLinhThuong = Config.IniReadValue("GameServer", "Tăng Cường Thú Cưng Thần Linh Thường").Trim().Split(';');
            TangCuongThuCungThanLinhCaoCap = Config.IniReadValue("GameServer", "Tăng Cường Thú Cưng Thần Linh Cao Cấp").Trim().Split(';');
            TangCuongThuCungThanLinhBaoVat = Config.IniReadValue("GameServer", "Tăng Cường Thú Cưng Thần Linh Bảo Vật").Trim().Split(';');
            TangCuongThuCungThanLinhHuyenThoai = Config.IniReadValue("GameServer", "Tăng Cường Thú Cưng Thần Linh Huyền Thoại").Trim().Split(';');
            text = "100";
            SqlJl = ((Config.IniReadValue("GameServer", "SqlJl").Trim().Length == 0) ? SqlJl : Config.IniReadValue("GameServer", "SqlJl").Trim());
            TuDongLuu = ((Config.IniReadValue("GameServer", "Tự Động Lưu").Trim().Length == 0) ? TuDongLuu : ParseIniSafe(Config.IniReadValue("GameServer", "Tự Động Lưu"), "Tự Động Lưu", TuDongLuu));
            LichSuVatPham = ((Config.IniReadValue("GameServer", "Lịch Sử Vật Phẩm").Trim().Length == 0) ? LichSuVatPham : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Vật Phẩm"), "Lịch Sử Vật Phẩm", LichSuVatPham));
            LichSuDangNhap = ((Config.IniReadValue("GameServer", "Lịch Sử Đăng Nhập").Trim().Length == 0) ? LichSuDangNhap : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Đăng Nhập"), "Lịch Sử Đăng Nhập", LichSuDangNhap));
            LichSuRoiDo = ((Config.IniReadValue("GameServer", "Lịch Sử Rơi Đồ").Trim().Length == 0) ? LichSuRoiDo : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Rơi Đồ"), "Lịch Sử Rơi Đồ", LichSuRoiDo));
            LichSuDungThuoc = ((Config.IniReadValue("GameServer", "Lịch Sử Dùng Thuốc").Trim().Length == 0) ? LichSuDungThuoc : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Dùng Thuốc"), "Lịch Sử Dùng Thuốc", LichSuDungThuoc));
            LichSuHopThanh = ((Config.IniReadValue("GameServer", "Lịch Sử Hợp Thành").Trim().Length == 0) ? LichSuHopThanh : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Hợp Thành"), "Lịch Sử Hợp Thành", LichSuHopThanh));
            LichSuKho = ((Config.IniReadValue("GameServer", "Lịch Sử Kho").Trim().Length == 0) ? LichSuKho : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Kho"), "Lịch Sử Kho", LichSuKho));
            LichSuCuaHang = ((Config.IniReadValue("GameServer", "Lịch Sử Cửa Hàng").Trim().Length == 0) ? LichSuCuaHang : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Cửa Hàng"), "Lịch Sử Cửa Hàng", LichSuCuaHang));
            LichSuTruyenThu = ((Config.IniReadValue("GameServer", "Lịch Sử Truyền Thư").Trim().Length == 0) ? LichSuTruyenThu : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Truyền Thư"), "Lịch Sử Truyền Thư", LichSuTruyenThu));
            LichSuMoHop = ((Config.IniReadValue("GameServer", "Lịch Sử Mở Hộp").Trim().Length == 0) ? LichSuMoHop : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Mở Hộp"), "Lịch Sử Mở Hộp", LichSuMoHop));
            LichSuTienHoa = ((Config.IniReadValue("GameServer", "Lịch Sử Tiến Hóa").Trim().Length == 0) ? LichSuTienHoa : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Tiến Hóa"), "Lịch Sử Tiến Hóa", LichSuTienHoa));
            LichSuThe = ((Config.IniReadValue("GameServer", "Lịch Sử Thẻ").Trim().Length == 0) ? LichSuThe : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Thẻ"), "Lịch Sử Thẻ", LichSuThe));
            LichSuCash = ((Config.IniReadValue("GameServer", "Lịch Sử Cash").Trim().Length == 0) ? LichSuCash : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Cash"), "Lịch Sử Cash", LichSuCash));
            LichSuBachBaoCac = ((Config.IniReadValue("GameServer", "Lịch Sử Bách Bảo Các").Trim().Length == 0) ? LichSuBachBaoCac : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Bách Bảo Các"), "Lịch Sử Bách Bảo Các", LichSuBachBaoCac));
            LichSuKhoa = ((Config.IniReadValue("GameServer", "Lịch Sử Khóa").Trim().Length == 0) ? LichSuKhoa : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Khóa"), "Lịch Sử Khóa", LichSuKhoa));
            ThoiGianLuuTruLichSu = ((Config.IniReadValue("GameServer", "Thời Gian Lưu Trữ Lịch Sử").Trim().Length == 0) ? ThoiGianLuuTruLichSu : ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Lưu Trữ Lịch Sử"), "Thời Gian Lưu Trữ Lịch Sử", ThoiGianLuuTruLichSu));
            ThoiGianLuuTruThu = ((Config.IniReadValue("GameServer", "Thời Gian Lưu Trữ Thư").Trim().Length == 0) ? ThoiGianLuuTruThu : ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Lưu Trữ Thư"), "Thời Gian Lưu Trữ Thư", ThoiGianLuuTruThu));
            元宝检测 = ((Config.IniReadValue("GameServer", "元宝检测").Trim().Length == 0) ? 元宝检测 : ParseIniSafe(Config.IniReadValue("GameServer", "元宝检测"), "元宝检测", 元宝检测));
            外挂PK时间 = ((Config.IniReadValue("GameServer", "外挂PK时间").Trim().Length == 0) ? 外挂PK时间 : ParseIniSafe(Config.IniReadValue("GameServer", "外挂PK时间"), "外挂PK时间", 外挂PK时间));
            text = "120";
            是否开启安全模式 = ParseIniSafe(Config.IniReadValue("GameServer", "是否开启安全模式"), "是否开启安全模式", 0);
            CoBatThietLapTanThuKhiDangNhapHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Thiết Lập Tân Thủ Khi Đăng Nhập hay Không"), "Có Bật Thiết Lập Tân Thủ Khi Đăng Nhập hay Không", 0);
            登录器模式 = ParseIniSafe(Config.IniReadValue("GameServer", "登录器模式"), "登录器模式", 0);
            CapDoKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Khi Đăng Nhập"), "Cấp Độ Khi Đăng Nhập", 0);
            CapDoChuyenChucKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Chuyển Chức Khi Đăng Nhập"), "Cấp Độ Chuyển Chức Khi Đăng Nhập", 0);
            SoLuongVangKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Vàng Khi Đăng Nhập"), "Số Lượng Vàng Khi Đăng Nhập", 0);
            SoLuongKyNangKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Kỹ Năng Khi Đăng Nhập"), "Số Lượng Kỹ Năng Khi Đăng Nhập", 0);
            ThietLapVoHuanKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Thiết Lập Võ Huân Khi Đăng Nhập"), "Thiết Lập Võ Huân Khi Đăng Nhập", 0);
            TuDongPhanChiaChinhTa = ParseIniSafe(Config.IniReadValue("GameServer", "Tự Động Phân Chia Chính Tà"), "Tự Động Phân Chia Chính Tà", 0);
            DiemKhiCongThangThienKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Điểm Khí Công Thăng Thiên Khi Đăng Nhập"), "Điểm Khí Công Thăng Thiên Khi Đăng Nhập", 0);
            TangSachKhiCong = ParseIniSafe(Config.IniReadValue("GameServer", "Tặng Sách Khí Công"), "Tặng Sách Khí Công", 0);
            GoiQuaTangKhiChuyenChuc = ParseIniSafe(Config.IniReadValue("GameServer", "Gói Quà Tăng Khi Chuyển Chức"), "Gói Quà Tăng Khi Chuyển Chức", GoiQuaTangKhiChuyenChuc);
            CoBatGoiQuaKhiDangNhapHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Gói Quà Khi Đăng Nhập Hay Không"), "Có Bật Gói Quà Khi Đăng Nhập Hay Không", CoBatGoiQuaKhiDangNhapHayKhong);
            CoBatTangKimTonPhuKhiDangNhapHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Tặng Kim Tôn Phù Khi Đăng Nhập Hay Không"), "Có Bật Tặng Kim Tôn Phù Khi Đăng Nhập Hay Không", CoBatTangKimTonPhuKhiDangNhapHayKhong);
            GoiTrangBiTangKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Gói Trang Bị Tặng Khi Đăng Nhập"), "Gói Trang Bị Tặng Khi Đăng Nhập", 0);
            是否开启银票兑换元宝 = ParseIniSafe(Config.IniReadValue("GameServer", "是否开启银票兑换元宝"), "是否开启银票兑换元宝", 0);
            银票兑换元宝 = ParseIniSafe(Config.IniReadValue("GameServer", "银票兑换元宝"), "银票兑换元宝", 0);
            CoBatThuongKhiTuDanhAFKHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Thưởng Khi Tự Đánh AFK Hay Không"), "Có Bật Thưởng Khi Tự Đánh AFK Hay Không", 0);
            ChuKyThoiGianThuongKhiTuDanhAFK = ParseIniSafe(Config.IniReadValue("GameServer", "Chu Kỳ Thời Gian Thưởng Khi Tự Đánh AFK"), "Chu Kỳ Thời Gian Thưởng Khi Tự Đánh AFK", 0);
            text = "140";
            CapDoYeuCauDeNhanThuongKhiTuDanhAFK = ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Yêu Cầu Để Nhận Thưởng Khi Tự Đánh AFK"), "Cấp Độ Yêu Cầu Để Nhận Thưởng Khi Tự Đánh AFK", 0);
            CashThuongAFKThongThuong = ParseIniSafe(Config.IniReadValue("GameServer", "Cash Thưởng AFK Thông Thường"), "Cash Thưởng AFK Thông Thường", 0);
            CashThuongAFKDanhChoHoiVien = ParseIniSafe(Config.IniReadValue("GameServer", "Cash Thưởng AFK Dành Cho Hội Viên"), "Cash Thưởng AFK Dành Cho Hội Viên", 0);
            VoHuanThuongAFKThongThuong = ParseIniSafe(Config.IniReadValue("GameServer", "Võ Huân Thưởng AFK Thông Thường"), "Võ Huân Thưởng AFK Thông Thường", 0);
            VoHuanThuongAFKDanhChoHoiVien = ParseIniSafe(Config.IniReadValue("GameServer", "Võ Huân Thưởng AFK Dành Cho Hội Viên"), "Võ Huân Thưởng AFK Dành Cho Hội Viên", 0);
            BonusThuongAFKThongThuong = ParseIniSafe(Config.IniReadValue("GameServer", "Bonus Thưởng AFK Thông Thường"), "Bonus Thưởng AFK Thông Thường", 0);
            BonusThuongAFKDanhChoHoiVien = ParseIniSafe(Config.IniReadValue("GameServer", "Bonus Thưởng AFK Dành Cho Hội Viên"), "Bonus Thưởng AFK Dành Cho Hội Viên", 0);
            VangThuongAFKDanhChoHoiVien = ParseIniSafe(Config.IniReadValue("GameServer", "Vàng Thưởng AFK Dành Cho Hội Viên"), "Vàng Thưởng AFK Dành Cho Hội Viên", 0);
            VangThuongAFKThongThuong = ParseIniSafe(Config.IniReadValue("GameServer", "Vàng Thưởng AFK Thông Thường"), "Vàng Thưởng AFK Thông Thường", 0);
            KhoangThoiGianThuongAFKNhanDoi = Config.IniReadValue("GameServer", "Khoảng Thời Gian Thưởng AFK Nhân Đôi").Trim();
            ToiDaCuongHoaGiap = ParseIniSafe(Config.IniReadValue("GameServer", "Tối Đa Cường Hóa Giáp"), "Tối Đa Cường Hóa Giáp", 0);
            SoLuongCuongHoaToiDaCuaLinhThu = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cường Hóa Tối Đa Của Linh Thú"), "Số Lượng Cường Hóa Tối Đa Của Linh Thú", 0);
            SoLuongCuongHoaToiDaCuaAoChoang = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cường Hóa Tối Đa Của Áo Choàng"), "Số Lượng Cường Hóa Tối Đa Của Áo Choàng", 0);
            CuongHoaLinhThuCoTieuHaoHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Cường Hóa Linh Thú Có Tiêu Hao Hay Không"), "Cường Hóa Linh Thú Có Tiêu Hao Hay Không", 0);
            CuongHoaAoChoangCoTieuHaoCashHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Cường Hóa Áo Choàng Có Tiêu Hao Cash Hay Không"), "Cường Hóa Áo Choàng Có Tiêu Hao Cash Hay Không", 0);
            CapDoNoiChuyenCuaTanThuKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Nói Chuyện Của Tân Thủ Khi Đăng Nhập"), "Cấp Độ Nói Chuyện Của Tân Thủ Khi Đăng Nhập", 0);
            CoBatNguoiChoiMayManHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Người Chơi May Mắn Hay Không"), "Có Bật Người Chơi May Mắn Hay Không", 0);
            ThoiGianBatDauNguoiChoiMayMan = ((Config.IniReadValue("GameServer", "Thời Gian Bắt Đầu Người Chơi May Mắn").Trim().Length == 0) ? ThoiGianBatDauNguoiChoiMayMan : ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Bắt Đầu Người Chơi May Mắn"), "Thời Gian Bắt Đầu Người Chơi May Mắn", ThoiGianBatDauNguoiChoiMayMan));
            PhutBatDauNguoiChoiMayMan = ((Config.IniReadValue("GameServer", "Phút Bắt Đầu Người Chơi May Mắn").Trim().Length == 0) ? PhutBatDauNguoiChoiMayMan : ParseIniSafe(Config.IniReadValue("GameServer", "Phút Bắt Đầu Người Chơi May Mắn"), "Phút Bắt Đầu Người Chơi May Mắn", PhutBatDauNguoiChoiMayMan));
            text = "160";
            GiayBatDauNguoiChoiMayMan = ((Config.IniReadValue("GameServer", "Giây Bắt Đầu Người Chơi May Mắn").Trim().Length == 0) ? GiayBatDauNguoiChoiMayMan : ParseIniSafe(Config.IniReadValue("GameServer", "Giây Bắt Đầu Người Chơi May Mắn"), "Giây Bắt Đầu Người Chơi May Mắn", GiayBatDauNguoiChoiMayMan));
            ThoiGianKetThucNguoiChoiMayMan = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Kết Thúc Người Chơi May Mắn"), "Thời Gian Kết Thúc Người Chơi May Mắn", ThoiGianKetThucNguoiChoiMayMan);
            NoiDungNguoiChoiMayMan = Config.IniReadValue("GameServer", "Nội Dung Người Chơi May Mắn").Trim();
            幸运奖是否开启 = ParseIniSafe(Config.IniReadValue("GameServer", "幸运奖是否开启"), "幸运奖是否开启", 幸运奖是否开启);
            幸运奖开启小时 = ParseIniSafe(Config.IniReadValue("GameServer", "幸运奖开启小时"), "幸运奖开启小时", 幸运奖开启小时);
            幸运奖开启分 = ParseIniSafe(Config.IniReadValue("GameServer", "幸运奖开启分"), "幸运奖开启分", 幸运奖开启分);
            幸运奖开启秒 = ParseIniSafe(Config.IniReadValue("GameServer", "幸运奖开启秒"), "幸运奖开启秒", 幸运奖开启秒);
            幸运奖奖励 = Config.IniReadValue("GameServer", "幸运奖奖励").Trim();
            幸运奖奖励单件物品 = Config.IniReadValue("GameServer", "幸运奖奖励单件物品").Trim();
            BOSS攻城是否开启 = ParseIniSafe(Config.IniReadValue("GameServer", "BOSS攻城是否开启"), "BOSS攻城是否开启", BOSS攻城是否开启);
            BOSS攻城开启小时 = ParseIniSafe(Config.IniReadValue("GameServer", "BOSS攻城开启小时"), "BOSS攻城开启小时", BOSS攻城开启小时);
            BOSS攻城开启分 = ParseIniSafe(Config.IniReadValue("GameServer", "BOSS攻城开启分"), "BOSS攻城开启分", BOSS攻城开启分);
            BOSS攻城开启秒 = ParseIniSafe(Config.IniReadValue("GameServer", "BOSS攻城开启秒"), "BOSS攻城开启秒", BOSS攻城开启秒);
            BOSS攻城倒计时 = ParseIniSafe(Config.IniReadValue("GameServer", "BOSS攻城倒计时"), "BOSS攻城倒计时", BOSS攻城倒计时);
            BOSS攻城时间 = ParseIniSafe(Config.IniReadValue("GameServer", "BOSS攻城时间"), "BOSS攻城时间", BOSS攻城时间);
            世界BOSS攻城是否开启 = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS攻城是否开启"), "世界BOSS攻城是否开启", 世界BOSS攻城是否开启);
            世界BOSS攻城开启小时 = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS攻城开启小时"), "世界BOSS攻城开启小时", 世界BOSS攻城开启小时);
            世界BOSS攻城开启分 = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS攻城开启分"), "世界BOSS攻城开启分", 世界BOSS攻城开启分);
            世界BOSS攻城开启秒 = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS攻城开启秒"), "世界BOSS攻城开启秒", 世界BOSS攻城开启秒);
            世界BOSS攻城倒计时 = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS攻城倒计时"), "世界BOSS攻城倒计时", 世界BOSS攻城倒计时);
            世界BOSS攻城时间 = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS攻城时间"), "世界BOSS攻城时间", 世界BOSS攻城时间);
            text = "180";
            世界BOSS怪物ID = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS怪物ID"), "世界BOSS怪物ID", 世界BOSS怪物ID);
            世界BOSS出现地图 = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS出现地图"), "世界BOSS出现地图", 世界BOSS出现地图);
            世界BOSS坐标X = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS坐标X"), "世界BOSS坐标X", 世界BOSS坐标X);
            世界BOSS坐标Y = ParseIniSafe(Config.IniReadValue("GameServer", "世界BOSS坐标Y"), "世界BOSS坐标Y", 世界BOSS坐标Y);
            SoLuongCashTieuHaoKhiCuongHoaAoChoang = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cash Tiêu Hao Khi Cường Hóa Áo Choàng"), "Số Lượng Cash Tiêu Hao Khi Cường Hóa Áo Choàng", 0);
            SoLuongVuHoangBaoTieuHaoKhiCuongHoaLinhThu = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Vũ Hoàng Bảo Tiêu Hao Khi Cường Hóa Linh Thú"), "Số Lượng Vũ Hoàng Bảo Tiêu Hao Khi Cường Hóa Linh Thú", 0);
            SoLuongBangPhachThuyNgocTieuHaoKhiCuongHoaLinhThu = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Băng Thủy Ngọc Tiêu Hao Khi Cường Hóa Linh Thú"), "Số Lượng Băng Thủy Ngọc Tiêu Hao Khi Cường Hóa Linh Thú", 0);
            GiamDoTrungThanhCuaThuCungKhiAFK = ParseIniSafe(Config.IniReadValue("GameServer", "Giảm Độ Trung Thành Của Thú Cưng Khi AFK"), "Giảm Độ Trung Thành Của Thú Cưng Khi AFK", 0);
            CapDoToiDaKhiSuDungNgocKinhNghiem = ((Config.IniReadValue("GameServer", "Cấp Độ Tối Đa Khi Sử Dụng Ngọc Kinh Nghiệm").Trim().Length == 0) ? 15 : ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Tối Đa Khi Sử Dụng Ngọc Kinh Nghiệm"), "Cấp Độ Tối Đa Khi Sử Dụng Ngọc Kinh Nghiệm", 15));
            使用武勋丹上限 = ((Config.IniReadValue("GameServer", "使用武勋丹上限").Trim().Length == 0) ? 15 : ParseIniSafe(Config.IniReadValue("GameServer", "使用武勋丹上限"), "使用武勋丹上限", 15));
            ChenhLechPhanThuongKhiNhanVatVuotCapQuai = ((Config.IniReadValue("GameServer", "Chênh Lệch Phần Thưởng Khi Nhân Vật Vượt Cấp Quái").Trim().Length == 0) ? 15 : ParseIniSafe(Config.IniReadValue("GameServer", "Chênh Lệch Phần Thưởng Khi Nhân Vật Vượt Cấp Quái"), "Chênh Lệch Phần Thưởng Khi Nhân Vật Vượt Cấp Quái", 15));
            ChenhLechPhanThuongKhiQuaiVuotCapNhanVat = ((Config.IniReadValue("GameServer", "Chênh Lệch Phần Thưởng Khi Quái Vượt Cấp Nhân Vật").Trim().Length == 0) ? 15 : ParseIniSafe(Config.IniReadValue("GameServer", "Chênh Lệch Phần Thưởng Khi Quái Vượt Cấp Nhân Vật"), "Chênh Lệch Phần Thưởng Khi Quái Vượt Cấp Nhân Vật", 15));
            是否开启装备加解锁功能 = ParseIniSafe(Config.IniReadValue("GameServer", "是否开启装备加解锁功能"), "是否开启装备加解锁功能", 0);
            装备加锁消耗元宝 = ParseIniSafe(Config.IniReadValue("GameServer", "装备加锁消耗元宝"), "装备加锁消耗元宝", 0);
            装备解锁消耗元宝 = ParseIniSafe(Config.IniReadValue("GameServer", "装备解锁消耗元宝"), "装备解锁消耗元宝", 0);
            单次交易元宝数量上限 = ((Config.IniReadValue("GameServer", "单次交易元宝数量上限").Trim().Length == 0) ? 单次交易元宝数量上限 : ParseIniSafe(Config.IniReadValue("GameServer", "单次交易元宝数量上限"), "单次交易元宝数量上限", 单次交易元宝数量上限));
            帐号总元宝上限 = ((Config.IniReadValue("GameServer", "帐号总元宝上限").Trim().Length == 0) ? 帐号总元宝上限 : ParseIniSafe(Config.IniReadValue("GameServer", "帐号总元宝上限"), "帐号总元宝上限", 帐号总元宝上限));
            元宝检测操作 = ((Config.IniReadValue("GameServer", "元宝检测操作").Trim().Length == 0) ? 元宝检测操作 : ParseIniSafe(Config.IniReadValue("GameServer", "元宝检测操作"), "元宝检测操作", 元宝检测操作));
            text = "200";
            是否开启武勋系统 = ((Config.IniReadValue("GameServer", "是否开启武勋系统").Trim().Length == 0) ? 是否开启武勋系统 : ParseIniSafe(Config.IniReadValue("GameServer", "是否开启武勋系统"), "是否开启武勋系统", 是否开启武勋系统));
            PK等级差 = ((Config.IniReadValue("GameServer", "PK等级差").Trim().Length == 0) ? PK等级差 : ParseIniSafe(Config.IniReadValue("GameServer", "PK等级差"), "PK等级差", PK等级差));
            武勋保护等级 = ParseIniSafe(Config.IniReadValue("GameServer", "武勋保护等级"), "武勋保护等级", 0);
            武勋保护数量 = ParseIniSafe(Config.IniReadValue("GameServer", "武勋保护数量"), "武勋保护数量", 0);
            死亡减少武勋数量 = Config.IniReadValue("GameServer", "死亡减少武勋数量").Trim();
            死亡回收武勋数量 = Config.IniReadValue("GameServer", "死亡回收武勋数量").Trim();
            限制地图武勋掉落倍数 = Config.IniReadValue("GameServer", "限制地图武勋掉落倍数").Trim();
            再造金刚石攻击 = Config.IniReadValue("GameServer", "再造金刚石攻击").Trim();
            再造金刚石追伤 = Config.IniReadValue("GameServer", "再造金刚石追伤").Trim();
            再造金刚石武功 = Config.IniReadValue("GameServer", "再造金刚石武功").Trim();
            再造金刚石命中 = Config.IniReadValue("GameServer", "再造金刚石命中").Trim();
            再造金刚石生命 = Config.IniReadValue("GameServer", "再造金刚石生命").Trim();
            再造寒玉石防御 = Config.IniReadValue("GameServer", "再造寒玉石防御").Trim();
            再造寒玉石回避 = Config.IniReadValue("GameServer", "再造寒玉石回避").Trim();
            再造寒玉石生命 = Config.IniReadValue("GameServer", "再造寒玉石生命").Trim();
            再造寒玉石内功 = Config.IniReadValue("GameServer", "再造寒玉石内功").Trim();
            再造寒玉石武防 = Config.IniReadValue("GameServer", "再造寒玉石武防").Trim();
            text = "220";
            CoSoBangKinhNghiemNangCap = ((Config.IniReadValue("GameServer", "Cơ Số Bảng Kinh Nghiệm Nâng Cấp") == "") ? CoSoBangKinhNghiemNangCap : double.Parse(Config.IniReadValue("GameServer", "Cơ Số Bảng Kinh Nghiệm Nâng Cấp")));
            CongThemThuocTinhTheoNapTichLuy = ParseIniSafe(Config.IniReadValue("GameServer", "Cộng Thêm Thuộc Tính Theo Nạp Tích Lũy"), "Cộng Thêm Thuộc Tính Theo Nạp Tích Lũy", CongThemThuocTinhTheoNapTichLuy);
            CongTacHeThongThoiTiet = ParseIniSafe(Config.IniReadValue("GameServer", "Công Tắc Hệ Thống Thời Tiết"), "Công Tắc Hệ Thống Thời Tiết", CongTacHeThongThoiTiet);
            KhongGioiHanTrongLuong = ParseIniSafe(Config.IniReadValue("GameServer", "Không Giới Hạn Trọng Lượng"), "Không Giới Hạn Trọng Lượng", KhongGioiHanTrongLuong);
            PK掉装备 = ParseIniSafe(Config.IniReadValue("GameServer", "PK掉装备"), "PK掉装备", PK掉装备);
            PK掉装备善恶 = ParseIniSafe(Config.IniReadValue("GameServer", "PK掉装备善恶"), "PK掉装备善恶", PK掉装备善恶);
            PK掉装备几率 = ParseIniSafe(Config.IniReadValue("GameServer", "PK掉装备几率"), "PK掉装备几率", PK掉装备几率);
            PhanThuongDanhHieuToiCaoVoThuong = Config.IniReadValue("GameServer", "Phần Thưởng Danh Hiệu Tối Cao Vô Thượng").Trim().Split(';');
            PhanThuongDanhHieuVoSongTrenTheGioi = Config.IniReadValue("GameServer", "Phần Thưởng Danh Hiệu Vô Song Trên Thế Giới").Trim().Split(';');
            PhanThuongDanhHieuXungBaThienHa = Config.IniReadValue("GameServer", "Phần Thưởng Danh Hiệu Xưng Bá Thiên Hạ").Trim().Split(';');
            PhanThuongDanhHieuAnhHungCoDoc = Config.IniReadValue("GameServer", "Phần Thưởng Danh Hiệu Anh Hùng Cô Độc").Trim().Split(';');
            PhanThuongDanhHieuAnhHungHaoKiet = Config.IniReadValue("GameServer", "Phần Thưởng Danh Hiệu Anh Hùng Hào Kiệt").Trim().Split(';');
            text = "240";
            全套强12增加属性 = Config.IniReadValue("GameServer", "全套强12增加属性").Trim().Split(';');
            全套强13增加属性 = Config.IniReadValue("GameServer", "全套强13增加属性").Trim().Split(';');
            全套强14增加属性 = Config.IniReadValue("GameServer", "全套强14增加属性").Trim().Split(';');
            全套强15增加属性 = Config.IniReadValue("GameServer", "全套强15增加属性").Trim().Split(';');
            福利命令 = Config.IniReadValue("GameServer", "福利命令").Trim();
            LenhNangCapTrangBi = Config.IniReadValue("GameServer", "Lệnh Nâng Cấp Trang Bị").Trim();
            LenhTruySat = Config.IniReadValue("GameServer", "Lệnh Truy Sát").Trim();
            LenhChuyenSinh = Config.IniReadValue("GameServer", "Lệnh Chuyển Sinh").Trim();
            CapDoCanDeChuyenSinh = ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Cần Để Chuyển Sinh"), "Cấp Độ Cần Để Chuyển Sinh", CapDoCanDeChuyenSinh);
            SoCashTruDiChoMoiCapChuyenSinh = ParseIniSafe(Config.IniReadValue("GameServer", "Số Cash Trừ Đi Cho Mỗi Cấp Chuyển Sinh"), "Số Cash Trừ Đi Cho Mỗi Cấp Chuyển Sinh", SoCashTruDiChoMoiCapChuyenSinh);
            GioiHanSoLanChuyenSinh = ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn Số Lần Chuyển Sinh"), "Giới Hạn Số Lần Chuyển Sinh", GioiHanSoLanChuyenSinh);
            CanBaoNhieuLanChuyenSinhTruocDo = ParseIniSafe(Config.IniReadValue("GameServer", "Cần Bao Nhiêu Lần Chuyển Sinh Trước Đó"), "Cần Bao Nhiêu Lần Chuyển Sinh Trước Đó", CanBaoNhieuLanChuyenSinhTruocDo);
            LoaiThuongChuyenSinh = ParseIniSafe(Config.IniReadValue("GameServer", "Loại Thưởng Chuyển Sinh"), "Loại Thưởng Chuyển Sinh", LoaiThuongChuyenSinh);
            SoLuongThuongChuyenSinh = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Thưởng Chuyển Sinh"), "Số Lượng Thưởng Chuyển Sinh", SoLuongThuongChuyenSinh);
            CapDoGiamSauKhiChuyenSInh = ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Giảm Sau Khi Chuyển Sinh"), "Cấp Độ Giảm Sau Khi Chuyển Sinh", CapDoGiamSauKhiChuyenSInh);
            ThuocTinhNhanDuocSauKhiChuyenSinh = Config.IniReadValue("GameServer", "Thuộc Tính Nhận Được Sau Khi Chuyển Sinh").Trim();
            IDVatPhamCanDeChuyenSinh = Config.IniReadValue("GameServer", "ID Vật Phẩm Cần Để Chuyển Sinh").Trim();
            text = "280";
            武器十五阶段添加攻击 = ParseIniSafe(Config.IniReadValue("GameServer", "武器十五阶段添加攻击"), "武器十五阶段添加攻击", 0);
            武器十六阶段添加攻击 = ParseIniSafe(Config.IniReadValue("GameServer", "武器十六阶段添加攻击"), "武器十六阶段添加攻击", 0);
            武器十七阶段添加攻击 = ParseIniSafe(Config.IniReadValue("GameServer", "武器十七阶段添加攻击"), "武器十七阶段添加攻击", 0);
            武器十八阶段添加攻击 = ParseIniSafe(Config.IniReadValue("GameServer", "武器十八阶段添加攻击"), "武器十八阶段添加攻击", 0);
            武器十九阶段添加攻击 = ParseIniSafe(Config.IniReadValue("GameServer", "武器十九阶段添加攻击"), "武器十九阶段添加攻击", 0);
            武器二十阶段添加攻击 = ParseIniSafe(Config.IniReadValue("GameServer", "武器二十阶段添加攻击"), "武器二十阶段添加攻击", 0);
            BatHoacTatThongBaoVIPBaySac = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Hoặc Tắt Thông Báo VIP Bảy Sắc"), "Bật Hoặc Tắt Thông Báo VIP Bảy Sắc", BatHoacTatThongBaoVIPBaySac);
            NoiDungThongBaoVIPBaySacMauDo = Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Bảy Sắc Màu Đỏ").Trim();
            NoiDungThongBaoVIPBaySacMauDoTham = Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Bảy Sắc Màu Đỏ Thẫm").Trim();
            NoiDungThongBaoVIPBaySacMauCam = Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Bảy Sắc Màu Cam").Trim();
            NoiDungThongBaoVIPBaySacMauXanhLaCay = Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Bảy Sắc Màu Xanh Lá Cây").Trim();
            NoiDungThongBaoVIPBaySacMauXanhLam = Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Bảy Sắc Màu Xanh Lam").Trim();
            text = "300";
            NoiDungThongBaoVIPBaySacMauXanhDuongDam = Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Bảy Sắc Màu Xanh Dương Đậm").Trim();
            NoiDungThongBaoVIPBaySacMauTim = Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Bảy Sắc Màu Tím").Trim();
            NoiDungThongBaoVIPBaySacMauNhat = Config.IniReadValue("GameServer", "Nội Dung Thông Báo VIP Bảy Sắc Màu Nhạt").Trim();
            TyLePhongThuCuaQuai = ((Config.IniReadValue("GameServer", "Tỷ Lệ Phòng Thủ Của Quái").Trim().Length == 0) ? TyLePhongThuCuaQuai : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Phòng Thủ Của Quái").Trim()));
            TyLeTanCongCuaQuai = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tấn Công Của Quái").Trim().Length == 0) ? TyLeTanCongCuaQuai : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tấn Công Của Quái").Trim()));
            每次再造消耗设置 = ParseIniSafe(Config.IniReadValue("GameServer", "每次再造消耗设置"), "每次再造消耗设置", 0);
            每次消耗的数量 = ParseIniSafe(Config.IniReadValue("GameServer", "每次消耗的数量"), "每次消耗的数量", 0);
            double num = ((Config.IniReadValue("GameServer", "武功防降低百分比").Trim().Length == 0) ? 武功防降低百分比 : double.Parse(Config.IniReadValue("GameServer", "武功防降低百分比").Trim()));
            武功攻击力百分比 = ((Config.IniReadValue("GameServer", "武功攻击力百分比").Trim().Length == 0) ? 武功攻击力百分比 : double.Parse(Config.IniReadValue("GameServer", "武功攻击力百分比").Trim()));
            攻减防加乘 = ((Config.IniReadValue("GameServer", "攻减防加乘").Trim().Length == 0) ? 攻减防加乘 : double.Parse(Config.IniReadValue("GameServer", "攻减防加乘").Trim()));
            武功减武防加乘 = ((Config.IniReadValue("GameServer", "武功减武防加乘").Trim().Length == 0) ? 武功减武防加乘 : double.Parse(Config.IniReadValue("GameServer", "武功减武防加乘").Trim()));
            换线命令 = Config.IniReadValue("GameServer", "换线命令").Trim();
            发红包命令 = Config.IniReadValue("GameServer", "发红包命令").Trim();
            抢红包命令 = Config.IniReadValue("GameServer", "抢红包命令").Trim();
            红包检测时间 = ParseIniSafe(Config.IniReadValue("GameServer", "红包检测时间"), "红包检测时间", 红包检测时间);
            发红包公告 = Config.IniReadValue("GameServer", "发红包公告").Trim();
            CoBatVuongLongKhong = ((Config.IniReadValue("GameServer", "Có Bật Vương Long Không").Trim().Length == 0) ? CoBatVuongLongKhong : ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Vương Long Không"), "Có Bật Vương Long Không", CoBatVuongLongKhong));
            TyLeVangCuuTuyen = ((Config.IniReadValue("GameServer", "Tỷ Lệ Vàng Cửu Tuyền") == "") ? TyLeVangCuuTuyen : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Vàng Cửu Tuyền")));
            text = "320";
            武功防增加百分比 = ((Config.IniReadValue("GameServer", "武功防增加百分比").Trim().Length == 0) ? 武功防增加百分比 : double.Parse(Config.IniReadValue("GameServer", "武功防增加百分比").Trim()));
            if (武功防降低百分比 != num)
            {
                武功防降低百分比 = num;
                foreach (Players value in allConnectedChars.Values)
                {
                    value.CalculateCharacterEquipmentData();
                }
            }
            心跳检测开关 = ParseIniSafe(Config.IniReadValue("GameServer", "心跳检测开关"), "心跳检测开关", 0);
            心跳检测时间阀值 = ParseIniSafe(Config.IniReadValue("GameServer", "心跳检测时间阀值"), "心跳检测时间阀值", 0);
            心跳检测时长 = ParseIniSafe(Config.IniReadValue("GameServer", "心跳检测时长"), "心跳检测时长", 0);
            安全模式时间 = Config.IniReadValue("GameServer", "安全模式时间").Trim().Split('-');
            安全模式消耗元宝 = ParseIniSafe(Config.IniReadValue("GameServer", "安全模式消耗元宝"), "安全模式消耗元宝", 0);
            每次狮吼功消耗元宝 = ((Config.IniReadValue("GameServer", "每次狮吼功消耗元宝").Trim().Length == 0) ? 每次狮吼功消耗元宝 : ParseIniSafe(Config.IniReadValue("GameServer", "每次狮吼功消耗元宝"), "每次狮吼功消耗元宝", 每次狮吼功消耗元宝));
            IPKetNoiTinCay = Config.IniReadValue("GameServer", "IP Kết Nối Tin Cậy").Trim();
            SoLuongCashTieuHaoMoiLanPhanGiai = ((Config.IniReadValue("GameServer", "Số Lượng Cash Tiêu Hao Mỗi Lần Phân Giải").Trim().Length == 0) ? SoLuongCashTieuHaoMoiLanPhanGiai : ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cash Tiêu Hao Mỗi Lần Phân Giải"), "Số Lượng Cash Tiêu Hao Mỗi Lần Phân Giải", SoLuongCashTieuHaoMoiLanPhanGiai));
            BatTatTinhNangCaCuocCashTrongDauTap = ((Config.IniReadValue("GameServer", "Bật Hoặc Tắt Tính Năng Cá Cược Cash Trong Đấu Tập").Trim().Length == 0) ? BatTatTinhNangCaCuocCashTrongDauTap : ParseIniSafe(Config.IniReadValue("GameServer", "Bật Hoặc Tắt Tính Năng Cá Cược Cash Trong Đấu Tập"), "Bật Hoặc Tắt Tính Năng Cá Cược Cash Trong Đấu Tập", BatTatTinhNangCaCuocCashTrongDauTap));
            PhiToiThieuDeVaoTran = ((Config.IniReadValue("GameServer", "Phí Tối Thiểu Để Vào Trận").Trim().Length == 0) ? PhiToiThieuDeVaoTran : ParseIniSafe(Config.IniReadValue("GameServer", "Phí Tối Thiểu Để Vào Trận"), "Phí Tối Thiểu Để Vào Trận", PhiToiThieuDeVaoTran));
            TyLeHoaHongCuaSan = ((Config.IniReadValue("GameServer", "Tỷ Lệ Hoa Hồng Của Sân").Trim().Length == 0) ? TyLeHoaHongCuaSan : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Hoa Hồng Của Sân").Trim()));
            PhamViHieuLucCuaSan = ((Config.IniReadValue("GameServer", "Phạm Vi Hiệu Lực Của Sân").Trim().Length == 0) ? PhamViHieuLucCuaSan : float.Parse(Config.IniReadValue("GameServer", "Phạm Vi Hiệu Lực Của Sân").Trim()));
            SauKhiTruHetDiemSeTruCash = ((Config.IniReadValue("GameServer", "Sau Khi Trừ Hết Điểm Sẽ Trừ Cash").Trim().Length == 0) ? SauKhiTruHetDiemSeTruCash : ParseIniSafe(Config.IniReadValue("GameServer", "Sau Khi Trừ Hết Điểm Sẽ Trừ Cash"), "Sau Khi Trừ Hết Điểm Sẽ Trừ Cash", SauKhiTruHetDiemSeTruCash));
            SauKhiTruHetDiemSeTruTien = ((Config.IniReadValue("GameServer", "Sau Khi Trừ Hết Điểm Sẽ Trừ Tiền").Trim().Length == 0) ? SauKhiTruHetDiemSeTruTien : ParseIniSafe(Config.IniReadValue("GameServer", "Sau Khi Trừ Hết Điểm Sẽ Trừ Tiền"), "Sau Khi Trừ Hết Điểm Sẽ Trừ Tiền", SauKhiTruHetDiemSeTruTien));
            SoLuongCuocMaNguoiChoiDuocPhep = ((Config.IniReadValue("GameServer", "Số Lượng Cược Mà Người Chơi Được Phép").Trim().Length == 0) ? SoLuongCuocMaNguoiChoiDuocPhep : ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cược Mà Người Chơi Được Phép"), "Số Lượng Cược Mà Người Chơi Được Phép", SoLuongCuocMaNguoiChoiDuocPhep));
            text = "340";
            KhoaBanDo = Config.IniReadValue("GameServer", "Khóa Bản Đồ").Trim();
            每日武勋解锁地图 = Config.IniReadValue("GameServer", "每日武勋解锁地图").Trim();
            BanDoChoPhepMoCuaHang = Config.IniReadValue("GameServer", "Bản Đồ Cho Phép Mở Cửa Hàng").Trim();
            GioiHanCapKhiToDoi = ((Config.IniReadValue("GameServer", "Giới Hạn Cấp Khi Tổ Đội").Trim().Length == 0) ? GioiHanCapKhiToDoi : ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn Cấp Khi Tổ Đội"), "Giới Hạn Cấp Khi Tổ Đội", GioiHanCapKhiToDoi));
            BatTatMatKinhNghiemKhiChet = ((Config.IniReadValue("GameServer", "Bật Hoặc Tắt Mất Kinh Nghiệm Khi Chết").Trim().Length == 0) ? BatTatMatKinhNghiemKhiChet : ParseIniSafe(Config.IniReadValue("GameServer", "Bật Hoặc Tắt Mất Kinh Nghiệm Khi Chết"), "Bật Hoặc Tắt Mất Kinh Nghiệm Khi Chết", BatTatMatKinhNghiemKhiChet));
            PhanTramTangKinhNghiemDanhChoVIP = ((Config.IniReadValue("GameServer", "Phần Trăm Tăng Kinh Nghiệm Dành Cho VIP").Trim().Length == 0) ? PhanTramTangKinhNghiemDanhChoVIP : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tăng Kinh Nghiệm Dành Cho VIP").Trim()));
            PhanTramTangKyNangDanhChoVIP = ((Config.IniReadValue("GameServer", "Phần Trăm Tăng Kỹ Năng Dành Cho VIP").Trim().Length == 0) ? PhanTramTangKyNangDanhChoVIP : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tăng Kỹ Năng Dành Cho VIP").Trim()));
            PhanTramTangVangDanhChoVIP = ((Config.IniReadValue("GameServer", "Phần Trăm Tăng Vàng Dành Cho VIP").Trim().Length == 0) ? PhanTramTangVangDanhChoVIP : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tăng Vàng Dành Cho VIP").Trim()));
            医生PK距离 = ((Config.IniReadValue("GameServer", "医生PK距离").Trim().Length == 0) ? 医生PK距离 : double.Parse(Config.IniReadValue("GameServer", "医生PK距离").Trim()));
            弓箭手PK距离 = ((Config.IniReadValue("GameServer", "弓箭手PK距离").Trim().Length == 0) ? 弓箭手PK距离 : double.Parse(Config.IniReadValue("GameServer", "弓箭手PK距离").Trim()));
            其他职业PK距离 = ((Config.IniReadValue("GameServer", "其他职业PK距离").Trim().Length == 0) ? 其他职业PK距离 : double.Parse(Config.IniReadValue("GameServer", "其他职业PK距离").Trim()));
            医生打怪距离 = ((Config.IniReadValue("GameServer", "医生打怪距离").Trim().Length == 0) ? 医生打怪距离 : double.Parse(Config.IniReadValue("GameServer", "医生打怪距离").Trim()));
            弓箭手打怪距离 = ((Config.IniReadValue("GameServer", "弓箭手打怪距离").Trim().Length == 0) ? 弓箭手打怪距离 : double.Parse(Config.IniReadValue("GameServer", "弓箭手打怪距离").Trim()));
            其他职业打怪距离 = ((Config.IniReadValue("GameServer", "其他职业打怪距离").Trim().Length == 0) ? 其他职业打怪距离 : double.Parse(Config.IniReadValue("GameServer", "其他职业打怪距离").Trim()));
            神女PK距离 = ((Config.IniReadValue("GameServer", "神女PK距离").Trim().Length == 0) ? 神女PK距离 : double.Parse(Config.IniReadValue("GameServer", "神女PK距离").Trim()));
            梅柳真PK距离 = ((Config.IniReadValue("GameServer", "梅柳真PK距离").Trim().Length == 0) ? 梅柳真PK距离 : double.Parse(Config.IniReadValue("GameServer", "梅柳真PK距离").Trim()));
            神女打怪距离 = ((Config.IniReadValue("GameServer", "神女打怪距离").Trim().Length == 0) ? 神女打怪距离 : double.Parse(Config.IniReadValue("GameServer", "神女打怪距离").Trim()));
            梅柳真打怪距离 = ((Config.IniReadValue("GameServer", "梅柳真打怪距离").Trim().Length == 0) ? 梅柳真打怪距离 : double.Parse(Config.IniReadValue("GameServer", "梅柳真打怪距离").Trim()));
            GoiPhanThuongHangNhat = ((Config.IniReadValue("GameServer", "Gói Phần Thưởng Hạng Nhất").Trim().Length == 0) ? 500 : ParseIniSafe(Config.IniReadValue("GameServer", "Gói Phần Thưởng Hạng Nhất"), "Gói Phần Thưởng Hạng Nhất", 500));
            GoiPhanThuongVoLamHuyetChien = ((Config.IniReadValue("GameServer", "Gói Phần Thưởng Võ Lâm Huyết Chiến").Trim().Length == 0) ? 500 : ParseIniSafe(Config.IniReadValue("GameServer", "Gói Phần Thưởng Võ Lâm Huyết Chiến"), "Gói Phần Thưởng Võ Lâm Huyết Chiến", 500));
            CoBatThuongGapDoiHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Thưởng Gấp Đôi Hay Không"), "Có Bật Thưởng Gấp Đôi Hay Không", CoBatThuongGapDoiHayKhong);
            text = "360";
            GioBatDauThuongGapDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Bắt Đầu Thưởng Gấp Đôi"), "Giờ Bắt Đầu Thưởng Gấp Đôi", GioBatDauThuongGapDoi);
            PhutBatDauThuongGapDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Phút Bắt Đầu Thưởng Gấp Đôi"), "Phút Bắt Đầu Thưởng Gấp Đôi", PhutBatDauThuongGapDoi);
            GiayBatDauThuongGapDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Giây Bắt Đầu Thưởng Gấp Đôi"), "Giây Bắt Đầu Thưởng Gấp Đôi", GiayBatDauThuongGapDoi);
            ThoiGianKetThucThuongGapDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Kết Thúc Thưởng Gấp Đôi"), "Thời Gian Kết Thúc Thưởng Gấp Đôi", ThoiGianKetThucThuongGapDoi);
            HeSoTiLeRotVatPhamKhiThuongGapDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Hệ Số Tỉ Lệ Vật Phẩm Khi Thưởng Gấp Đôi"), "Hệ Số Tỉ Lệ Vật Phẩm Khi Thưởng Gấp Đôi", HeSoTiLeRotVatPhamKhiThuongGapDoi);
            HeSoVoHuanKhiThuongGapDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Hệ Số Võ Huân Khi Thưởng Gấp Đôi"), "Hệ Số Võ Huân Khi Thưởng Gấp Đôi", HeSoVoHuanKhiThuongGapDoi);
            NoiDungThongBaoThuongGapDoi = Config.IniReadValue("GameServer", "Nội Dung Thông Báo Thưởng Gấp Đôi").Trim();
            HeSoKinhNghiemKhiThuongGapDoi = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Khi Thưởng Gấp Đôi").Trim().Length == 0) ? HeSoKinhNghiemKhiThuongGapDoi : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Khi Thưởng Gấp Đôi").Trim()));
            移动间隔时间 = ((Config.IniReadValue("GameServer", "移动间隔时间").Trim().Length == 0) ? 移动间隔时间 : ParseIniSafe(Config.IniReadValue("GameServer", "移动间隔时间"), "移动间隔时间", 移动间隔时间));
            PhanTramTangKinhNghiemDanhChoVIP = ((Config.IniReadValue("GameServer", "VIP经验增加百分比").Trim().Length == 0) ? PhanTramTangKinhNghiemDanhChoVIP : double.Parse(Config.IniReadValue("GameServer", "VIP经验增加百分比").Trim()));
            PhanTramTangKyNangDanhChoVIP = ((Config.IniReadValue("GameServer", "VIP历练增加百分比").Trim().Length == 0) ? PhanTramTangKyNangDanhChoVIP : double.Parse(Config.IniReadValue("GameServer", "VIP历练增加百分比").Trim()));
            PhanTramTangVangDanhChoVIP = ((Config.IniReadValue("GameServer", "VIP金钱增加百分比").Trim().Length == 0) ? PhanTramTangVangDanhChoVIP : double.Parse(Config.IniReadValue("GameServer", "VIP金钱增加百分比").Trim()));
            PhanTramTangTiLeHopThanhDanhChoVIP = ((Config.IniReadValue("GameServer", "Phần Trăm Tăng Tỉ Lệ Hợp Thành Dành Cho VIP").Trim().Length == 0) ? PhanTramTangTiLeHopThanhDanhChoVIP : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tăng Tỉ Lệ Hợp Thành Dành Cho VIP").Trim()));
            TangPhanTramKinhNghiemTuCap1GioiThieu = ((Config.IniReadValue("GameServer", "Tăng Phần Trăm Kinh Nghiệm Từ Cấp 1 Giới Thiệu").Trim().Length == 0) ? TangPhanTramKinhNghiemTuCap1GioiThieu : double.Parse(Config.IniReadValue("GameServer", "Tăng Phần Trăm Kinh Nghiệm Từ Cấp 1 Giới Thiệu").Trim()));
            TangPhanTramKinhNghiemTuCap2GioiThieu = ((Config.IniReadValue("GameServer", "Tăng Phần Trăm Kinh Nghiệm Từ Cấp 2 Giới Thiệu").Trim().Length == 0) ? TangPhanTramKinhNghiemTuCap2GioiThieu : double.Parse(Config.IniReadValue("GameServer", "Tăng Phần Trăm Kinh Nghiệm Từ Cấp 2 Giới Thiệu").Trim()));
            TangPhanTramKinhNghiemTuCap3GioiThieu = ((Config.IniReadValue("GameServer", "Tăng Phần Trăm Kinh Nghiệm Từ Cấp 3 Giới Thiệu").Trim().Length == 0) ? TangPhanTramKinhNghiemTuCap3GioiThieu : double.Parse(Config.IniReadValue("GameServer", "Tăng Phần Trăm Kinh Nghiệm Từ Cấp 3 Giới Thiệu").Trim()));
            TangPhanTramKinhNghiemTuPhanThuongToDoi = ((Config.IniReadValue("GameServer", "Tăng Phần Trăm Kinh Nghiệm Từ Phần Thưởng Tổ Đội").Trim().Length == 0) ? TangPhanTramKinhNghiemTuPhanThuongToDoi : double.Parse(Config.IniReadValue("GameServer", "Tăng Phần Trăm Kinh Nghiệm Từ Phần Thưởng Tổ Đội").Trim()));
            TangPhanTramTienTuPhanThuongToDoi = ((Config.IniReadValue("GameServer", "Tăng Phần Trăm Tiền Từ Phần Thưởng Tổ Đội").Trim().Length == 0) ? TangPhanTramTienTuPhanThuongToDoi : double.Parse(Config.IniReadValue("GameServer", "Tăng Phần Trăm Tiền Từ Phần Thưởng Tổ Đội").Trim()));
            text = "380";
            TangTiLeKhiBangPhaiCap4 = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Bang Phái Cấp 4").Trim().Length == 0) ? TangTiLeKhiBangPhaiCap4 : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Bang Phái Cấp 4").Trim()));
            TangTiLeKhiBangPhaiCap5 = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Bang Phái Cấp 5").Trim().Length == 0) ? TangTiLeKhiBangPhaiCap5 : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Bang Phái Cấp 5").Trim()));
            TangTiLeKhiBangPhaiCap6 = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Bang Phái Cấp 6").Trim().Length == 0) ? TangTiLeKhiBangPhaiCap6 : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Bang Phái Cấp 6").Trim()));
            TangTiLeKhiBangPhaiCap7 = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Bang Phái Cấp 7").Trim().Length == 0) ? TangTiLeKhiBangPhaiCap7 : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Bang Phái Cấp 7").Trim()));
            TangTiLeKhiToDoi2Nguoi = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 2 Người").Trim().Length == 0) ? TangTiLeKhiToDoi2Nguoi : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 2 Người").Trim()));
            TangTiLeKhiToDoi3Nguoi = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 3 Người").Trim().Length == 0) ? TangTiLeKhiToDoi3Nguoi : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 3 Người").Trim()));
            TangTiLeKhiToDoi4Nguoi = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 4 Người").Trim().Length == 0) ? TangTiLeKhiToDoi4Nguoi : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 4 Người").Trim()));
            TangTiLeKhiToDoi5Nguoi = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 5 Người").Trim().Length == 0) ? TangTiLeKhiToDoi5Nguoi : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 5 Người").Trim()));
            TangTiLeKhiToDoi6Nguoi = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 6 Người").Trim().Length == 0) ? TangTiLeKhiToDoi6Nguoi : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 6 Người").Trim()));
            TangTiLeKhiToDoi7Nguoi = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 7 Người").Trim().Length == 0) ? TangTiLeKhiToDoi7Nguoi : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 7 Người").Trim()));
            TangTiLeKhiToDoi8Nguoi = ((Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 8 Người").Trim().Length == 0) ? TangTiLeKhiToDoi8Nguoi : double.Parse(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Khi Tổ Đội 8 Người").Trim()));
            BatHeThongTranChienMonPhai = ((Config.IniReadValue("GameServer", "Bật Hệ Thống Trận Chiến Môn Phái").Trim().Length == 0) ? BatHeThongTranChienMonPhai : ParseIniSafe(Config.IniReadValue("GameServer", "Bật Hệ Thống Trận Chiến Môn Phái"), "Bật Hệ Thống Trận Chiến Môn Phái", BatHeThongTranChienMonPhai));
            KhiHeThongTranChienMonPhaiDuocBat = ((Config.IniReadValue("GameServer", "Khi Hệ Thống Trận Chiến Môn Phái Được Bật").Trim().Length == 0) ? KhiHeThongTranChienMonPhaiDuocBat : ParseIniSafe(Config.IniReadValue("GameServer", "Khi Hệ Thống Trận Chiến Môn Phái Được Bật"), "Khi Hệ Thống Trận Chiến Môn Phái Được Bật", KhiHeThongTranChienMonPhaiDuocBat));
            DiemKhiHeThongTranChienMonPhaiDuocBat = ((Config.IniReadValue("GameServer", "Điểm Khi Hệ Thống Trận Chiến Môn Phái Được Bật").Trim().Length == 0) ? DiemKhiHeThongTranChienMonPhaiDuocBat : ParseIniSafe(Config.IniReadValue("GameServer", "Điểm Khi Hệ Thống Trận Chiến Môn Phái Được Bật"), "Điểm Khi Hệ Thống Trận Chiến Môn Phái Được Bật", DiemKhiHeThongTranChienMonPhaiDuocBat));
            ThoiGianGiayKichHoatHeThongChienMonPhai = ((Config.IniReadValue("GameServer", "Thời Gian Giây Kích Hoạt Hệ Thống Chiến Môn Phái").Trim().Length == 0) ? ThoiGianGiayKichHoatHeThongChienMonPhai : ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Giây Kích Hoạt Hệ Thống Chiến Môn Phái"), "Thời Gian Giây Kích Hoạt Hệ Thống Chiến Môn Phái", ThoiGianGiayKichHoatHeThongChienMonPhai));
            DangKyTranChienMonPhaiCanCash = ((Config.IniReadValue("GameServer", "Đăng Ký Trận Chiến Môn Phái Cần Cash").Trim().Length == 0) ? DangKyTranChienMonPhaiCanCash : ParseIniSafe(Config.IniReadValue("GameServer", "Đăng Ký Trận Chiến Môn Phái Cần Cash"), "Đăng Ký Trận Chiến Môn Phái Cần Cash", DangKyTranChienMonPhaiCanCash));
            ChuyenNgheCanVuKhi = ((Config.IniReadValue("GameServer", "Chuyển Nghề Cần Vũ Khí").Trim().Length == 0) ? ChuyenNgheCanVuKhi : ParseIniSafe(Config.IniReadValue("GameServer", "Chuyển Nghề Cần Vũ Khí"), "Chuyển Nghề Cần Vũ Khí", ChuyenNgheCanVuKhi));
            GioiHanCapDoToiDa = ((Config.IniReadValue("GameServer", "Giới Hạn Cấp Độ Tối Đa").Trim().Length == 0) ? GioiHanCapDoToiDa : ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn Cấp Độ Tối Đa"), "Giới Hạn Cấp Độ Tối Đa", GioiHanCapDoToiDa));
            天关经验提高百分比基数 = ((Config.IniReadValue("GameServer", "天关经验提高百分比基数").Trim().Length == 0) ? 天关经验提高百分比基数 : double.Parse(Config.IniReadValue("GameServer", "天关经验提高百分比基数").Trim()));
            天关物品爆率提高基数 = ((Config.IniReadValue("GameServer", "天关物品爆率提高基数").Trim().Length == 0) ? 天关物品爆率提高基数 : ParseIniSafe(Config.IniReadValue("GameServer", "天关物品爆率提高基数"), "天关物品爆率提高基数", 天关物品爆率提高基数));
            text = "400";
            天关经验提高百分比递增 = ((Config.IniReadValue("GameServer", "天关经验提高百分比递增").Trim().Length == 0) ? 天关经验提高百分比递增 : double.Parse(Config.IniReadValue("GameServer", "天关经验提高百分比递增").Trim()));
            天关物品爆率提高递增 = ((Config.IniReadValue("GameServer", "天关物品爆率提高递增").Trim().Length == 0) ? 天关物品爆率提高递增 : ParseIniSafe(Config.IniReadValue("GameServer", "天关物品爆率提高递增"), "天关物品爆率提高递增", 天关物品爆率提高递增));
            装备提真消耗 = ((Config.IniReadValue("GameServer", "装备提真消耗").Trim().Length == 0) ? 装备提真消耗 : ParseIniSafe(Config.IniReadValue("GameServer", "装备提真消耗"), "装备提真消耗", 装备提真消耗));
            装备提真数量 = ((Config.IniReadValue("GameServer", "装备提真数量").Trim().Length == 0) ? 装备提真数量 : ParseIniSafe(Config.IniReadValue("GameServer", "装备提真数量"), "装备提真数量", 装备提真数量));
            随机BOSS出现时间表 = Config.IniReadValue("GameServer", "随机BOSS出现时间表").Trim();
            PhanThuongDanhHieu1MonPhai = Config.IniReadValue("GameServer", "Phần Thưởng Danh Hiệu Nhất Môn Phái").Trim().Split(';');
            PhanThuongDanhHieu2MonPhai = Config.IniReadValue("GameServer", "Phần Thưởng Danh Hiệu Nhì Môn Phái").Trim().Split(';');
            PhanThuongDanhHieu3MonPhai = Config.IniReadValue("GameServer", "Phần Thưởng Danh Hiệu Ba Môn Phái").Trim().Split(';');
            HienTaiCoPhaiKenhTienTeKhong = ((Config.IniReadValue("GameServer", "Hiện Tại Có Phải Kênh Tiền Tệ Không").Trim().Length == 0) ? HienTaiCoPhaiKenhTienTeKhong : ParseIniSafe(Config.IniReadValue("GameServer", "Hiện Tại Có Phải Kênh Tiền Tệ Không"), "Hiện Tại Có Phải Kênh Tiền Tệ Không", HienTaiCoPhaiKenhTienTeKhong));
            CoMoThiTruongTienBacDungChungKhong = ((Config.IniReadValue("GameServer", "Có Mở Thị Trường Tiền Bạc Dùng Chung Không").Trim().Length == 0) ? CoMoThiTruongTienBacDungChungKhong : ParseIniSafe(Config.IniReadValue("GameServer", "Có Mở Thị Trường Tiền Bạc Dùng Chung Không"), "Có Mở Thị Trường Tiền Bạc Dùng Chung Không", CoMoThiTruongTienBacDungChungKhong));
            BatDoiKenh1 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 1"), "Bật Đổi Kênh 1", BatDoiKenh1);
            BatDoiKenh2 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 2"), "Bật Đổi Kênh 2", BatDoiKenh2);
            BatDoiKenh3 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 3"), "Bật Đổi Kênh 3", BatDoiKenh3);
            BatDoiKenh4 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 4"), "Bật Đổi Kênh 4", BatDoiKenh4);
            BatDoiKenh5 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 5"), "Bật Đổi Kênh 5", BatDoiKenh5);
            BatDoiKenh6 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 6"), "Bật Đổi Kênh 6", BatDoiKenh6);
            BatDoiKenh7 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 7"), "Bật Đổi Kênh 7", BatDoiKenh7);
            BatDoiKenh8 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 8"), "Bật Đổi Kênh 8", BatDoiKenh8);
            BatDoiKenh9 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 9"), "Bật Đổi Kênh 9", BatDoiKenh9);
            text = "420";
            BatDoiKenh10 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 10"), "Bật Đổi Kênh 10", BatDoiKenh10);
            BatDoiKenh11 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 11"), "Bật Đổi Kênh 11", BatDoiKenh11);
            BatDoiKenh12 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 12"), "Bật Đổi Kênh 12", BatDoiKenh12);
            BatDoiKenh13 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 13"), "Bật Đổi Kênh 13", BatDoiKenh13);
            BatDoiKenh14 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 14"), "Bật Đổi Kênh 14", BatDoiKenh14);
            BatDoiKenh15 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 15"), "Bật Đổi Kênh 15", BatDoiKenh15);
            BatDoiKenh16 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 16"), "Bật Đổi Kênh 16", BatDoiKenh16);
            BatDoiKenh17 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 17"), "Bật Đổi Kênh 17", BatDoiKenh17);
            BatDoiKenh18 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 18"), "Bật Đổi Kênh 18", BatDoiKenh18);
            BatDoiKenh19 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 19"), "Bật Đổi Kênh 19", BatDoiKenh19);
            BatDoiKenh20 = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Đổi Kênh 20"), "Bật Đổi Kênh 20", BatDoiKenh20);
            LoaiThuocTInhMaNgocVuKhiTangThem = ParseIniSafe(Config.IniReadValue("GameServer", "Loại Thuộc Tính Mà Ngọc Vũ Khí Tăng Thêm"), "Loại Thuộc Tính Mà Ngọc Vũ Khí Tăng Thêm", LoaiThuocTInhMaNgocVuKhiTangThem);
            GiaTriThuocTinhTangThemCuaNgocVuKhi = ParseIniSafe(Config.IniReadValue("GameServer", "Giá Trị Thuộc Tính Tăng Thêm Của Ngọc Vũ Khí"), "Giá Trị Thuộc Tính Tăng Thêm Của Ngọc Vũ Khí", GiaTriThuocTinhTangThemCuaNgocVuKhi);
            LoaiThuocTinhMaNgocAoTangThem = ParseIniSafe(Config.IniReadValue("GameServer", "Loại Thuộc Tính Mà Ngọc Áo Tăng Thêm"), "Loại Thuộc Tính Mà Ngọc Áo Tăng Thêm", LoaiThuocTinhMaNgocAoTangThem);
            GiaTriThuocTinhTangThemCuaNgocAo = ParseIniSafe(Config.IniReadValue("GameServer", "Giá Trị Thuộc Tính Tăng Thêm Của Ngọc Áo"), "Giá Trị Thuộc Tính Tăng Thêm Của Ngọc Áo", GiaTriThuocTinhTangThemCuaNgocAo);
            LoaiThuocTinhMaNgocGangTayTangThem = ParseIniSafe(Config.IniReadValue("GameServer", "Loại Thuộc Tính Mà Ngọc Găng Tay Tăng Thêm"), "Loại Thuộc Tính Mà Ngọc Găng Tay Tăng Thêm", LoaiThuocTinhMaNgocGangTayTangThem);
            GiaTriThuocTinhTangThemCuaNgocGangTay = ParseIniSafe(Config.IniReadValue("GameServer", "Giá Trị Thuộc Tính Tăng Thêm Của Ngọc Găng Tay"), "Giá Trị Thuộc Tính Tăng Thêm Của Ngọc Găng Tay", GiaTriThuocTinhTangThemCuaNgocGangTay);
            LoaiThuocTinhMaNgocGiayTangThem = ParseIniSafe(Config.IniReadValue("GameServer", "Loại Thuộc Tính Mà Ngọc Giày Tăng Thêm"), "Loại Thuộc Tính Mà Ngọc Giày Tăng Thêm", LoaiThuocTinhMaNgocGiayTangThem);
            GiaTriThuocTinhTangThemCuaNgocGiay = ParseIniSafe(Config.IniReadValue("GameServer", "Giá Trị Thuộc Tính Tăng Thêm Của Ngọc Giày"), "Giá Trị Thuộc Tính Tăng Thêm Của Ngọc Giày", GiaTriThuocTinhTangThemCuaNgocGiay);
            LoaiThuocTinhMaNgocChanTangThem = ParseIniSafe(Config.IniReadValue("GameServer", "Loại Thuộc Tính Mà Ngọc Chân Tăng Thêm"), "Loại Thuộc Tính Mà Ngọc Chân Tăng Thêm", LoaiThuocTinhMaNgocChanTangThem);
            GiaTriThuocTinhTangThemCuaNgocChan = ParseIniSafe(Config.IniReadValue("GameServer", "Giá Trị Thuộc Tính Tăng Thêm Của Chân"), "Giá Trị Thuộc Tính Tăng Thêm Của Chân", GiaTriThuocTinhTangThemCuaNgocChan);
            冲关地图 = Config.IniReadValue("GameServer", "冲关地图").Trim();
            LenhDongGopCash = Config.IniReadValue("GameServer", "Lệnh Đóng Cash").Trim();
            SoLuongCashDongGop = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cash Đóng Góp"), "Số Lượng Cash Đóng Góp", SoLuongCashDongGop);
            DiemDanhDuTuDongGopCash = ParseIniSafe(Config.IniReadValue("GameServer", "Điểm Danh Dự Từ Đóng Góp Cash"), "Điểm Danh Dự Từ Đóng Góp Cash", DiemDanhDuTuDongGopCash);
            特效道具ID = ParseIniSafe(Config.IniReadValue("GameServer", "特效道具ID"), "特效道具ID", 特效道具ID);
            PhanThuongHoaHongHangNhat = Config.IniReadValue("GameServer", "Phần Thưởng Hoa Hồng Hạng Nhất").Trim().Split(';');
            PhanThuongHoaHongHangNhi = Config.IniReadValue("GameServer", "Phần Thưởng Hoa Hồng Hạng Nhì").Trim().Split(';');
            cdkVatPhamID = ParseIniSafe(Config.IniReadValue("GameServer", "cdkVatPhamID"), "cdkVatPhamID", cdkVatPhamID);
            text = "440";
            PhanThuongHoaHongHangBa = Config.IniReadValue("GameServer", "Phần Thưởng Hoa Hồng Hạng Ba").Trim().Split(';');
            PhanThuongHoaHongHangTu = Config.IniReadValue("GameServer", "Phần Thưởng Hoa Hồng Hạng Tư").Trim().Split(';');
            PhanThuongHoaHongHangNam = Config.IniReadValue("GameServer", "Phần Thưởng Hoa Hồng Hạng Năm").Trim().Split(';');
            GioiHanCapDoBanDo = Config.IniReadValue("GameServer", "Giới Hạn Cấp Độ Bản Đồ").Trim().Split(';');
            SoLuongCuongHoaLonHonSeGuiThongBaoNhanh = Config.IniReadValue("GameServer", "Số Lượng Cường Hóa Lớn Hơn Sẽ Gửi Thông Báo Nhanh").Trim().Split(';');
            ThoiGianChuanBiChoTranChienMonPhai = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Chuẩn Bị Cho Trận Chiến Môn Phái"), "Thời Gian Chuẩn Bị Cho Trận Chiến Môn Phái", ThoiGianChuanBiChoTranChienMonPhai);
            TongThoiGianTranChienMonPhai = ParseIniSafe(Config.IniReadValue("GameServer", "Tổng Thời Gian Trận Chiến Môn Phái"), "Tổng Thời Gian Trận Chiến Môn Phái", TongThoiGianTranChienMonPhai);
            VoLamHuyetChienCoDuocMoKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Võ Lâm Huyết Chiến Có Được Mở Hay Không"), "Võ Lâm Huyết Chiến Có Được Mở Hay Không", VoLamHuyetChienCoDuocMoKhong);
            GioMoVoLamHuyetChien = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Mở Võ Lâm Huyết Chiến"), "Giờ Mở Võ Lâm Huyết Chiến", GioMoVoLamHuyetChien);
            PhutMoVoLamHuyetCHien = ParseIniSafe(Config.IniReadValue("GameServer", "Phút Mở Võ Lâm Huyết Chiến"), "Phút Mở Võ Lâm Huyết Chiến", PhutMoVoLamHuyetCHien);
            GiayMoVoLamHuyetChien = ParseIniSafe(Config.IniReadValue("GameServer", "Giây Mở Võ Lâm Huyết Chiến"), "Giây Mở Võ Lâm Huyết Chiến", GiayMoVoLamHuyetChien);
            PhanThuongThamGiaVoLamHuyetChien = Config.IniReadValue("GameServer", "Phần Thưởng Tham Gia Võ Lâm Huyết Chiến").Trim();
            PhanThuongVong1VoLamHuyetChien = Config.IniReadValue("GameServer", "Phần Thưởng Vòng 1 Võ Lâm Huyết Chiến").Trim();
            PhanThuongVong2VoLamHuyetChien = Config.IniReadValue("GameServer", "Phần Thưởng Vòng 2 Võ Lâm Huyết Chiến").Trim();
            PhanThuongVong3VoLamHuyetChien = Config.IniReadValue("GameServer", "Phần Thưởng Vòng 3 Võ Lâm Huyết Chiến").Trim();
            武林血战参战等级 = ParseIniSafe(Config.IniReadValue("GameServer", "武林血战参战等级"), "武林血战参战等级", 武林血战参战等级);
            MaPhanKhu = Config.IniReadValue("GameServer", "Mã Phân Khu").Trim();
            最大速度超出次数操作 = ((Config.IniReadValue("GameServer", "最大速度超出次数操作").Trim().Length == 0) ? 最大速度超出次数操作 : ParseIniSafe(Config.IniReadValue("GameServer", "最大速度超出次数操作"), "最大速度超出次数操作", 最大速度超出次数操作));
            三十秒内允许超出次数 = ((Config.IniReadValue("GameServer", "三十秒内允许超出次数").Trim().Length == 0) ? 三十秒内允许超出次数 : ParseIniSafe(Config.IniReadValue("GameServer", "三十秒内允许超出次数"), "三十秒内允许超出次数", 三十秒内允许超出次数));
            text = "460";
            周末武勋量 = ((Config.IniReadValue("GameServer", "周末武勋量").Trim().Length == 0) ? 周末武勋量 : ParseIniSafe(Config.IniReadValue("GameServer", "周末武勋量"), "周末武勋量", 周末武勋量));
            二转每日武勋上限 = ((Config.IniReadValue("GameServer", "二转每日武勋上限").Trim().Length == 0) ? 二转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "二转每日武勋上限"), "二转每日武勋上限", 二转每日武勋上限));
            三转每日武勋上限 = ((Config.IniReadValue("GameServer", "三转每日武勋上限").Trim().Length == 0) ? 三转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "三转每日武勋上限"), "三转每日武勋上限", 三转每日武勋上限));
            四转每日武勋上限 = ((Config.IniReadValue("GameServer", "四转每日武勋上限").Trim().Length == 0) ? 四转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "四转每日武勋上限"), "四转每日武勋上限", 四转每日武勋上限));
            五转每日武勋上限 = ((Config.IniReadValue("GameServer", "五转每日武勋上限").Trim().Length == 0) ? 五转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "五转每日武勋上限"), "五转每日武勋上限", 五转每日武勋上限));
            六转每日武勋上限 = ((Config.IniReadValue("GameServer", "六转每日武勋上限").Trim().Length == 0) ? 六转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "六转每日武勋上限"), "六转每日武勋上限", 六转每日武勋上限));
            七转每日武勋上限 = ((Config.IniReadValue("GameServer", "七转每日武勋上限").Trim().Length == 0) ? 七转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "七转每日武勋上限"), "七转每日武勋上限", 七转每日武勋上限));
            八转每日武勋上限 = ((Config.IniReadValue("GameServer", "八转每日武勋上限").Trim().Length == 0) ? 八转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "八转每日武勋上限"), "八转每日武勋上限", 八转每日武勋上限));
            九转每日武勋上限 = ((Config.IniReadValue("GameServer", "九转每日武勋上限").Trim().Length == 0) ? 九转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "九转每日武勋上限"), "九转每日武勋上限", 九转每日武勋上限));
            十转每日武勋上限 = ((Config.IniReadValue("GameServer", "十转每日武勋上限").Trim().Length == 0) ? 十转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "十转每日武勋上限"), "十转每日武勋上限", 十转每日武勋上限));
            HeSoKinhNghiemChoCapDuoi35 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 35").Trim() == "") ? HeSoKinhNghiemChoCapDuoi35 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 35").Trim()));
            HeSoKinhNghiemChoCapDuoi60 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 60").Trim() == "") ? HeSoKinhNghiemChoCapDuoi60 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 60").Trim()));
            HeSoKinhNghiemChoCapDuoi80 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 80").Trim() == "") ? HeSoKinhNghiemChoCapDuoi80 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 80").Trim()));
            HeSoKinhNghiemChoCapDuoi100 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 100").Trim() == "") ? HeSoKinhNghiemChoCapDuoi100 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 100").Trim()));
            HeSoKinhNghiemChoCapDuoi101 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 101").Trim() == "") ? HeSoKinhNghiemChoCapDuoi101 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 101").Trim()));
            HeSoKinhNghiemChoCapDuoi102 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 102").Trim() == "") ? HeSoKinhNghiemChoCapDuoi102 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 102").Trim()));
            HeSoKinhNghiemChoCapDuoi103 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 103").Trim() == "") ? HeSoKinhNghiemChoCapDuoi103 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 103").Trim()));
            HeSoKinhNghiemChoCapDuoi104 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 104").Trim() == "") ? HeSoKinhNghiemChoCapDuoi104 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 104").Trim()));
            HeSoKinhNghiemChoCapDuoi105 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 105").Trim() == "") ? HeSoKinhNghiemChoCapDuoi105 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 105").Trim()));
            HeSoKinhNghiemChoCapDuoi106 = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 106").Trim() == "") ? HeSoKinhNghiemChoCapDuoi106 : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Cho Cấp Dưới 106").Trim()));
            CapKinhNghiemTuyChinh = ((Config.IniReadValue("GameServer", "Cấp Kinh Nghiệm Tùy Chỉnh").Trim().Length == 0) ? CapKinhNghiemTuyChinh : ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Kinh Nghiệm Tùy Chỉnh"), "Cấp Kinh Nghiệm Tùy Chỉnh", CapKinhNghiemTuyChinh));
            text = "480";
            HeSoKinhNghiemTheoCapTuyChinh = ((Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Theo Cấp Tùy Chỉnh").Trim() == "") ? HeSoKinhNghiemTheoCapTuyChinh : double.Parse(Config.IniReadValue("GameServer", "Hệ Số Kinh Nghiệm Theo Cấp Tùy Chỉnh").Trim()));
            ChoPhepTuDanhAFK = ((Config.IniReadValue("GameServer", "Cho Phép Tự Đánh AFK").Trim().Length == 0) ? ChoPhepTuDanhAFK : ParseIniSafe(Config.IniReadValue("GameServer", "Cho Phép Tự Đánh AFK"), "Cho Phép Tự Đánh AFK", ChoPhepTuDanhAFK));
            SoLanBiDaDoLoi = ((Config.IniReadValue("GameServer", "Số Lần Bị Đá Do Lỗi").Trim().Length == 0) ? SoLanBiDaDoLoi : ParseIniSafe(Config.IniReadValue("GameServer", "Số Lần Bị Đá Do Lỗi"), "Số Lần Bị Đá Do Lỗi", SoLanBiDaDoLoi));
            ThoiGianDaTaiKhoanKhiChetKhongHoiSinh = ((Config.IniReadValue("GameServer", "Thời Gian Đá Tài Khoản Khi Chết Không Hồi Sinh").Trim().Length == 0) ? ThoiGianDaTaiKhoanKhiChetKhongHoiSinh : ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Đá Tài Khoản Khi Chết Không Hồi Sinh"), "Thời Gian Đá Tài Khoản Khi Chết Không Hồi Sinh", ThoiGianDaTaiKhoanKhiChetKhongHoiSinh));
            是否开启任务领取 = ParseIniSafe(Config.IniReadValue("GameServer", "是否开启任务领取"), "是否开启任务领取", 是否开启任务领取);
            补偿的任务物品ID = ParseIniSafe(Config.IniReadValue("GameServer", "补偿的任务物品ID"), "补偿的任务物品ID", 补偿的任务物品ID);
            BatTatBuffKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Hoặc Tắt Buff Khi Đăng Nhập"), "Bật Hoặc Tắt Buff Khi Đăng Nhập", BatTatBuffKhiDangNhap);
            移动速度 = Config.IniReadValue("GameServer", "最大移动速度").Trim().Split(';');
            TyLeXepHangNapThe = Config.IniReadValue("GameServer", "Tỷ Lệ Xếp Hạng Nạp Thẻ").Trim().Split(';');
            CoChoPhepTanCongNhanhKhong = ((Config.IniReadValue("GameServer", "Có Cho Phép Tấn Công Nhanh Không").Trim().Length == 0) ? CoChoPhepTanCongNhanhKhong : ParseIniSafe(Config.IniReadValue("GameServer", "Có Cho Phép Tấn Công Nhanh Không"), "Có Cho Phép Tấn Công Nhanh Không", CoChoPhepTanCongNhanhKhong));
            CoBatHoanThanhNhiemVuKhiNhanSuPhuKhong = ((Config.IniReadValue("GameServer", "Có Bật Hoàn Thành Nhiệm Vụ Khi Nhận Sư Phụ Không").Trim().Length == 0) ? CoBatHoanThanhNhiemVuKhiNhanSuPhuKhong : ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Hoàn Thành Nhiệm Vụ Khi Nhận Sư Phụ Không"), "Có Bật Hoàn Thành Nhiệm Vụ Khi Nhận Sư Phụ Không", CoBatHoanThanhNhiemVuKhiNhanSuPhuKhong));
            CapDoCanThietDeNhanSuPhu = ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Cần Thiết Để Nhận Sư Phụ"), "Cấp Độ Cần Thiết Để Nhận Sư Phụ", CapDoCanThietDeNhanSuPhu);
            LoaiYeuCauDeNhanSuPhu = ParseIniSafe(Config.IniReadValue("GameServer", "Loại Yêu Cầu Để Nhận Sư Phụ"), "Loại Yêu Cầu Để Nhận Sư Phụ", LoaiYeuCauDeNhanSuPhu);
            SoLuongYeuCauDeNhanSuPhu = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Yêu Cầu Để Nhận Sư Phụ"), "Số Lượng Yêu Cầu Để Nhận Sư Phụ", SoLuongYeuCauDeNhanSuPhu);
            ThoiGianNhiemVuNhanSuPhu = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Nhiệm Vụ Nhận Sư Phụ"), "Thời Gian Nhiệm Vụ Nhận Sư Phụ", ThoiGianNhiemVuNhanSuPhu);
            SoLuongDongGopSuDo = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Đóng Góp Sư Đồ"), "Số Lượng Đóng Góp Sư Đồ", SoLuongDongGopSuDo);
            GioiHanNgheNghiep1 = ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn Nghề Nghiệp 1"), "Giới Hạn Nghề Nghiệp 1", GioiHanNgheNghiep1);
            CapDoGioiHanNgheNghiep1 = ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Giới Hạn Nghề Nghiệp 1"), "Cấp Độ Giới Hạn Nghề Nghiệp 1", CapDoGioiHanNgheNghiep1);
            GioiHanNgheNghiep2 = ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn Nghề Nghiệp 2"), "Giới Hạn Nghề Nghiệp 2", GioiHanNgheNghiep2);
            text = "500";
            CapDoGioiHanNgheNghiep2 = ParseIniSafe(Config.IniReadValue("GameServer", "Cấp Độ Giới Hạn Nghề Nghiệp 2"), "Cấp Độ Giới Hạn Nghề Nghiệp 2", CapDoGioiHanNgheNghiep2);
            SoLuongGioiHanChoNgheNghiep1 = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Giới Hạn Cho Nghề Nghiệp 1"), "Số Lượng Giới Hạn Cho Nghề Nghiệp 1", SoLuongGioiHanChoNgheNghiep1);
            SoLuongGioiHanChoNgheNghiep2 = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Giới Hạn Cho Nghề Nghiệp 2"), "Số Lượng Giới Hạn Cho Nghề Nghiệp 2", SoLuongGioiHanChoNgheNghiep2);
            PhanTramGiamChoNgheNghiep1 = ((Config.IniReadValue("GameServer", "Phần Trăm Giảm Cho Nghề Nghiệp 1").Length == 0) ? PhanTramGiamChoNgheNghiep1 : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Giảm Cho Nghề Nghiệp 1")));
            PhanTramGiamChoNgheNghiep2 = ((Config.IniReadValue("GameServer", "Phần Trăm Giảm Cho Nghề Nghiệp 2").Length == 0) ? PhanTramGiamChoNgheNghiep2 : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Giảm Cho Nghề Nghiệp 2")));
            BatTatRuongKhoBauDatabase = ((Config.IniReadValue("GameServer", "Bật Hoặc Tắt Rương Kho Báu Database").Trim().Length == 0) ? BatTatRuongKhoBauDatabase : ParseIniSafe(Config.IniReadValue("GameServer", "Bật Hoặc Tắt Rương Kho Báu Database"), "Bật Hoặc Tắt Rương Kho Báu Database", BatTatRuongKhoBauDatabase));
            CoBatThongBaoHoanThanhKetHonKhong = ((Config.IniReadValue("GameServer", "Có Bật Thông Báo Hoàn Thành Kết Hôn Không").Trim().Length == 0) ? CoBatThongBaoHoanThanhKetHonKhong : ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Thông Báo Hoàn Thành Kết Hôn Không"), "Có Bật Thông Báo Hoàn Thành Kết Hôn Không", CoBatThongBaoHoanThanhKetHonKhong));
            CoBatYeuCauVatPhamKhiToTinhKhong = ((Config.IniReadValue("GameServer", "Có Bật Yêu Cầu Vật Phẩm Khi Tỏ Tình Không").Trim().Length == 0) ? CoBatYeuCauVatPhamKhiToTinhKhong : ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Yêu Cầu Vật Phẩm Khi Tỏ Tình Không"), "Có Bật Yêu Cầu Vật Phẩm Khi Tỏ Tình Không", CoBatYeuCauVatPhamKhiToTinhKhong));
            HocKyNangCheTaoVaDoThanhThao = ((Config.IniReadValue("GameServer", "Học Kỹ Năng Chế Tạo Và Độ Thành Thạo").Trim().Length == 0) ? HocKyNangCheTaoVaDoThanhThao : ParseIniSafe(Config.IniReadValue("GameServer", "Học Kỹ Năng Chế Tạo Và Độ Thành Thạo"), "Học Kỹ Năng Chế Tạo Và Độ Thành Thạo", HocKyNangCheTaoVaDoThanhThao));
            GiaTriDiemThanMatCuaCapDoi = ((Config.IniReadValue("GameServer", "Giá Trị Điểm Thân Mật Của Cặp Đôi").Trim().Length == 0) ? GiaTriDiemThanMatCuaCapDoi : ParseIniSafe(Config.IniReadValue("GameServer", "Giá Trị Điểm Thân Mật Của Cặp Đôi"), "Giá Trị Điểm Thân Mật Của Cặp Đôi", GiaTriDiemThanMatCuaCapDoi));
            MaVatPhamTangKhiKetHon = ((Config.IniReadValue("GameServer", "Mã Vật Phẩm Tặng Khi Kết Hôn").Trim().Length == 0) ? MaVatPhamTangKhiKetHon : ParseIniSafe(Config.IniReadValue("GameServer", "Mã Vật Phẩm Tặng Khi Kết Hôn"), "Mã Vật Phẩm Tặng Khi Kết Hôn", MaVatPhamTangKhiKetHon));
            MaVatPhamCanDeToTinh = ((Config.IniReadValue("GameServer", "Mã Vật Phẩm Cần Để Tỏ Tình").Trim().Length == 0) ? MaVatPhamCanDeToTinh : ParseIniSafe(Config.IniReadValue("GameServer", "Mã Vật Phẩm Cần Để Tỏ Tình"), "Mã Vật Phẩm Cần Để Tỏ Tình", MaVatPhamCanDeToTinh));
            BOSS掉落物品数量下限 = ((Config.IniReadValue("GameServer", "BOSS掉落物品数量下限").Trim().Length == 0) ? BOSS掉落物品数量下限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落物品数量下限"), "BOSS掉落物品数量下限", BOSS掉落物品数量下限));
            BOSS掉落物品数量上限 = ((Config.IniReadValue("GameServer", "BOSS掉落物品数量上限").Trim().Length == 0) ? BOSS掉落物品数量上限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落物品数量上限"), "BOSS掉落物品数量上限", BOSS掉落物品数量上限));
            BOSS掉落元宝几率 = ((Config.IniReadValue("GameServer", "BOSS掉落元宝几率").Trim().Length == 0) ? BOSS掉落元宝几率 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落元宝几率"), "BOSS掉落元宝几率", BOSS掉落元宝几率));
            BOSS掉落元宝数量下限 = ((Config.IniReadValue("GameServer", "BOSS掉落元宝数量下限").Trim().Length == 0) ? BOSS掉落元宝数量下限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落元宝数量下限"), "BOSS掉落元宝数量下限", BOSS掉落元宝数量下限));
            BOSS掉落元宝数量上限 = ((Config.IniReadValue("GameServer", "BOSS掉落元宝数量上限").Trim().Length == 0) ? BOSS掉落元宝数量上限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落元宝数量上限"), "BOSS掉落元宝数量上限", BOSS掉落元宝数量上限));
            BOSS掉落钻石几率 = ((Config.IniReadValue("GameServer", "BOSS掉落钻石几率").Trim().Length == 0) ? BOSS掉落钻石几率 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落钻石几率"), "BOSS掉落钻石几率", BOSS掉落钻石几率));
            BOSS掉落钻石数量下限 = ((Config.IniReadValue("GameServer", "BOSS掉落钻石数量下限").Trim().Length == 0) ? BOSS掉落钻石数量下限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落钻石数量下限"), "BOSS掉落钻石数量下限", BOSS掉落钻石数量下限));
            BOSS掉落钻石数量上限 = ((Config.IniReadValue("GameServer", "BOSS掉落钻石数量上限").Trim().Length == 0) ? BOSS掉落钻石数量上限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落钻石数量上限"), "BOSS掉落钻石数量上限", BOSS掉落钻石数量上限));
            text = "520";
            BOSS掉落金币几率 = ((Config.IniReadValue("GameServer", "BOSS掉落金币几率").Trim().Length == 0) ? BOSS掉落金币几率 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落金币几率"), "BOSS掉落金币几率", BOSS掉落金币几率));
            BOSS掉落金币数量下限 = ((Config.IniReadValue("GameServer", "BOSS掉落金币数量下限").Trim().Length == 0) ? BOSS掉落金币数量下限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落金币数量下限"), "BOSS掉落金币数量下限", BOSS掉落金币数量下限));
            BOSS掉落金币数量上限 = ((Config.IniReadValue("GameServer", "BOSS掉落金币数量上限").Trim().Length == 0) ? BOSS掉落金币数量上限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落金币数量上限"), "BOSS掉落金币数量上限", BOSS掉落金币数量上限));
            BOSS掉落武勋几率 = ((Config.IniReadValue("GameServer", "BOSS掉落武勋几率").Trim().Length == 0) ? BOSS掉落武勋几率 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落武勋几率"), "BOSS掉落武勋几率", BOSS掉落武勋几率));
            BOSS掉落武勋数量下限 = ((Config.IniReadValue("GameServer", "BOSS掉落武勋数量下限").Trim().Length == 0) ? BOSS掉落武勋数量下限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落武勋数量下限"), "BOSS掉落武勋数量下限", BOSS掉落武勋数量下限));
            BOSS掉落武勋数量上限 = ((Config.IniReadValue("GameServer", "BOSS掉落武勋数量上限").Trim().Length == 0) ? BOSS掉落武勋数量上限 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落武勋数量上限"), "BOSS掉落武勋数量上限", BOSS掉落武勋数量上限));
            BOSS掉落物品几率 = ((Config.IniReadValue("GameServer", "BOSS掉落物品几率").Trim().Length == 0) ? BOSS掉落物品几率 : ParseIniSafe(Config.IniReadValue("GameServer", "BOSS掉落物品几率"), "BOSS掉落物品几率", BOSS掉落物品几率));
            是否支持扩展物品属性位数 = ((Config.IniReadValue("GameServer", "是否支持扩展物品属性位数").Trim().Length == 0) ? 是否支持扩展物品属性位数 : ParseIniSafe(Config.IniReadValue("GameServer", "是否支持扩展物品属性位数"), "是否支持扩展物品属性位数", 是否支持扩展物品属性位数));
            PK掉耐久度 = ((Config.IniReadValue("GameServer", "PK掉耐久度").Trim().Length == 0) ? PK掉耐久度 : ParseIniSafe(Config.IniReadValue("GameServer", "PK掉耐久度"), "PK掉耐久度", PK掉耐久度));
            打怪掉耐久度 = ((Config.IniReadValue("GameServer", "打怪掉耐久度").Trim().Length == 0) ? 打怪掉耐久度 : ParseIniSafe(Config.IniReadValue("GameServer", "打怪掉耐久度"), "打怪掉耐久度", 打怪掉耐久度));
            安全挂机时间 = ((Config.IniReadValue("GameServer", "安全挂机时间").Trim().Length == 0) ? 安全挂机时间 : ParseIniSafe(Config.IniReadValue("GameServer", "安全挂机时间"), "安全挂机时间", 安全挂机时间));
            TyLeTienHoaCaoCapCuaLinhThu = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Cao Cấp Của Linh Thú").Trim().Length == 0) ? TyLeTienHoaCaoCapCuaLinhThu : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Cao Cấp Của Linh Thú").Trim()));
            TyLeTienHoaBaoVatCuaLinhThu = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Bảo Vật Của Linh Thú").Trim().Length == 0) ? TyLeTienHoaBaoVatCuaLinhThu : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Bảo Vật Của Linh Thú").Trim()));
            TyLeTienHoaTruyenThuyetCuaLinhThu = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Truyền Thuyết Của Linh Thú").Trim().Length == 0) ? TyLeTienHoaTruyenThuyetCuaLinhThu : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Truyền Thuyết Của Linh Thú").Trim()));
            TyLeTienHoaCaoCapCuaBiLoBaoChau = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Cao Cấp Của Bí Lộ Bảo Châu").Trim().Length == 0) ? TyLeTienHoaCaoCapCuaBiLoBaoChau : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Cao Cấp Của Bí Lộ Bảo Châu").Trim()));
            TyLeTienHoaHiemCuaBiLoBaoChau = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Hiếm Của Bí Lộ Bảo Châu").Trim().Length == 0) ? TyLeTienHoaHiemCuaBiLoBaoChau : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Hiếm Của Bí Lộ Bảo Châu").Trim()));
            TyLeTienHoaTruyenThuyetCuaBiLoBaoChau = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Truyền Thuyết Của Bí Lộ Bảo Châu").Trim().Length == 0) ? TyLeTienHoaTruyenThuyetCuaBiLoBaoChau : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Truyền Thuyết Của Bí Lộ Bảo Châu").Trim()));
            TyLeTienHoaCaoCapCuaHoaLongBaoChau = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Cao Cấp Của Hỏa Long Bảo Châu").Trim().Length == 0) ? TyLeTienHoaCaoCapCuaHoaLongBaoChau : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Cao Cấp Của Hỏa Long Bảo Châu").Trim()));
            TyLeTienHoaHiemCuaHoaLongBaoChau = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Hiếm Của Hỏa Long Bảo Châu").Trim().Length == 0) ? TyLeTienHoaHiemCuaHoaLongBaoChau : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Hiếm Của Hỏa Long Bảo Châu").Trim()));
            TyLeTienHoaTruyenThuyetCuaHoaLongBaoChau = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Truyền Thuyết Của Hỏa Long Bảo Châu").Trim().Length == 0) ? TyLeTienHoaTruyenThuyetCuaHoaLongBaoChau : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Truyền Thuyết Của Hỏa Long Bảo Châu").Trim()));
            text = "540";
            购买武勋装备消耗武勋 = ((Config.IniReadValue("GameServer", "购买武勋装备消耗武勋").Trim().Length == 0) ? 购买武勋装备消耗武勋 : ParseIniSafe(Config.IniReadValue("GameServer", "购买武勋装备消耗武勋"), "购买武勋装备消耗武勋", 购买武勋装备消耗武勋));
            NoiDungThongBaoTruVoHuanGapDoi = Config.IniReadValue("GameServer", "Nội Dung Thông Báo Trừ Võ Huân Gấp Đôi").Trim();
            ThoiGianKetThucTruVoHuanGapDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Kết Thúc Trừ Võ Huân Gấp Đôi"), "Thời Gian Kết Thúc Trừ Võ Huân Gấp Đôi", ThoiGianKetThucTruVoHuanGapDoi);
            SoLuongCashTruDiTrongHeThongVoHuanGapDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cash Trừ Đi Trong Hệ Thống Võ Huân Gấp Đôi"), "Số Lượng Cash Trừ Đi Trong Hệ Thống Võ Huân Gấp Đôi", SoLuongCashTruDiTrongHeThongVoHuanGapDoi);
            HeSoTruVoHuanGapDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Hệ Số Trừ Võ Huân Gấp Đôi"), "Hệ Số Trừ Võ Huân Gấp Đôi", HeSoTruVoHuanGapDoi);
            内挂打怪说话时间 = ParseIniSafe(Config.IniReadValue("GameServer", "内挂打怪说话时间"), "内挂打怪说话时间", 内挂打怪说话时间);
            自动存取时间 = ParseIniSafe(Config.IniReadValue("GameServer", "自动存取时间"), "自动存取时间", 自动存取时间);
            内挂打怪说话内容 = Config.IniReadValue("GameServer", "内挂打怪说话内容").Trim();
            离线挂机打怪范围 = ParseIniSafe(Config.IniReadValue("GameServer", "离线挂机打怪范围"), "离线挂机打怪范围", 离线挂机打怪范围);
            CongTacKhoaVatPham = ParseIniSafe(Config.IniReadValue("GameServer", "Công Tắc Khóa Vật Phẩm"), "Công Tắc Khóa Vật Phẩm", CongTacKhoaVatPham);
            讨伐副本时长 = ParseIniSafe(Config.IniReadValue("GameServer", "讨伐副本时长"), "讨伐副本时长", 讨伐副本时长);
            讨伐副本最少人数 = ParseIniSafe(Config.IniReadValue("GameServer", "讨伐副本最少人数"), "讨伐副本最少人数", 讨伐副本最少人数);
            讨伐副本最多人数 = ParseIniSafe(Config.IniReadValue("GameServer", "讨伐副本最多人数"), "讨伐副本最多人数", 讨伐副本最多人数);
            PhamViHoTroNhomHoacDoi = ParseIniSafe(Config.IniReadValue("GameServer", "Phạm Vi Hỗ Trợ Nhóm Hoặc Đội"), "Phạm Vi Hỗ Trợ Nhóm Hoặc Đội", PhamViHoTroNhomHoacDoi);
            CongTacCongKinhNghiemCuaNhomDaiPhu = ParseIniSafe(Config.IniReadValue("GameServer", "Công Tắc Cộng Kinh Nghiệm Của Nhóm Đại Phu"), "Công Tắc Cộng Kinh Nghiệm Của Nhóm Đại Phu", CongTacCongKinhNghiemCuaNhomDaiPhu);
            text = "560";
            NhomDaiPhuTangTyLeRoiDo = ParseIniSafe(Config.IniReadValue("GameServer", "Nhóm Đại Phu Tăng Tỷ Lệ Rơi Đồ"), "Nhóm Đại Phu Tăng Tỷ Lệ Rơi Đồ", NhomDaiPhuTangTyLeRoiDo);
            TangKinhNghiemKhiChuaBenhNhomCuaDaiPhu = ((Config.IniReadValue("GameServer", "Tăng Kinh Nghiệm Khi Chữa Bệnh Nhóm Của Đại Phu").Trim().Length == 0) ? TangKinhNghiemKhiChuaBenhNhomCuaDaiPhu : double.Parse(Config.IniReadValue("GameServer", "Tăng Kinh Nghiệm Khi Chữa Bệnh Nhóm Của Đại Phu").Trim()));
            TangTiLeRoiDoDanhChoVIP = ParseIniSafe(Config.IniReadValue("GameServer", "Tăng Tỉ Lệ Rơi Đồ Dành Cho VIP"), "Tăng Tỉ Lệ Rơi Đồ Dành Cho VIP", TangTiLeRoiDoDanhChoVIP);
            BatKyNangKhoa = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Kỹ Năng Khóa"), "Bật Kỹ Năng Khóa", BatKyNangKhoa);
            SoLanDungKyNangKhoa = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lần Dùng Kỹ Năng Khóa"), "Số Lần Dùng Kỹ Năng Khóa", SoLanDungKyNangKhoa);
            冲关地图模式切换 = ParseIniSafe(Config.IniReadValue("GameServer", "冲关地图模式切换"), "冲关地图模式切换", 冲关地图模式切换);
            坐牢系统是否开启 = ParseIniSafe(Config.IniReadValue("GameServer", "坐牢系统是否开启"), "坐牢系统是否开启", 坐牢系统是否开启);
            坐牢回城坐标 = Config.IniReadValue("GameServer", "坐牢回城坐标").Trim();
            监狱地图 = Config.IniReadValue("GameServer", "监狱地图").Trim();
            坐牢善恶 = ParseIniSafe(Config.IniReadValue("GameServer", "坐牢善恶"), "坐牢善恶", 坐牢善恶);
            坐牢善恶恢复间隔 = ParseIniSafe(Config.IniReadValue("GameServer", "坐牢善恶恢复间隔"), "坐牢善恶恢复间隔", 坐牢善恶恢复间隔);
            坐牢恢复善恶值 = ParseIniSafe(Config.IniReadValue("GameServer", "坐牢恢复善恶值"), "坐牢恢复善恶值", 坐牢恢复善恶值);
            刑满释放公告 = ((Config.IniReadValue("GameServer", "刑满释放公告").Trim() == "") ? 刑满释放公告 : Config.IniReadValue("GameServer", "刑满释放公告").Trim());
            坐牢杀人公告 = ((Config.IniReadValue("GameServer", "坐牢杀人公告").Trim() == "") ? 坐牢杀人公告 : Config.IniReadValue("GameServer", "坐牢杀人公告").Trim());
            CoBatThuongCapDoHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Thưởng Cấp Độ Hay Không"), "Có Bật Thưởng Cấp Độ Hay Không", CoBatThuongCapDoHayKhong);
            CoBatXungDotThuocHayKhong = ((Config.IniReadValue("GameServer", "Có Bật Xung Đột Thuốc Hay Không").Trim().Length == 0) ? CoBatXungDotThuocHayKhong : ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Xung Đột Thuốc Hay Không"), "Có Bật Xung Đột Thuốc Hay Không", CoBatXungDotThuocHayKhong));
            KichHoatHeThongCongThanhChien = ((Config.IniReadValue("GameServer", "Kích Hoạt Hệ Thống Công Thành Chiến").Trim().Length == 0) ? KichHoatHeThongCongThanhChien : ParseIniSafe(Config.IniReadValue("GameServer", "Kích Hoạt Hệ Thống Công Thành Chiến"), "Kích Hoạt Hệ Thống Công Thành Chiến", KichHoatHeThongCongThanhChien));
            ThoiLuongCongThanhChien = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Lượng Công Thành Chiến"), "Thời Lượng Công Thành Chiến", ThoiLuongCongThanhChien);
            ThoiGianChuanBiCongThanhChien = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Chuẩn Bị Công Thành Chiến"), "Thời Gian Chuẩn Bị Công Thành Chiến", ThoiGianChuanBiCongThanhChien);
            GioMoCongThanhChien = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Mở Công Thành Chiến"), "Giờ Mở Công Thành Chiến", GioMoCongThanhChien);
            text = "580";
            PhutMoCongThanhChien = ParseIniSafe(Config.IniReadValue("GameServer", "Phút Mở Công Thành Chiến"), "Phút Mở Công Thành Chiến", PhutMoCongThanhChien);
            GiayMoCongThanhChien = ParseIniSafe(Config.IniReadValue("GameServer", "Giây Mở Công Thành Chiến"), "Giây Mở Công Thành Chiến", GiayMoCongThanhChien);
            斗神称号激活方式 = ParseIniSafe(Config.IniReadValue("GameServer", "斗神称号激活方式"), "斗神称号激活方式", 斗神称号激活方式);
            斗神称号需要数量 = ParseIniSafe(Config.IniReadValue("GameServer", "斗神称号需要数量"), "斗神称号需要数量", 斗神称号需要数量);
            吸怪数量 = ((Config.IniReadValue("GameServer", "吸怪数量").Trim().Length == 0) ? 吸怪数量 : ParseIniSafe(Config.IniReadValue("GameServer", "吸怪数量"), "吸怪数量", 吸怪数量));
            吸怪距离 = ((Config.IniReadValue("GameServer", "吸怪距离").Trim().Length == 0) ? 吸怪距离 : ParseIniSafe(Config.IniReadValue("GameServer", "吸怪距离"), "吸怪距离", 吸怪距离));
            引怪距离 = ((Config.IniReadValue("GameServer", "引怪距离").Trim().Length == 0) ? 引怪距离 : ParseIniSafe(Config.IniReadValue("GameServer", "引怪距离"), "引怪距离", 引怪距离));
            怪物打人距离 = ((Config.IniReadValue("GameServer", "怪物打人距离").Trim().Length == 0) ? 怪物打人距离 : ParseIniSafe(Config.IniReadValue("GameServer", "怪物打人距离"), "怪物打人距离", 怪物打人距离));
            群攻打怪距离 = ((Config.IniReadValue("GameServer", "群攻打怪距离").Trim().Length == 0) ? 群攻打怪距离 : ParseIniSafe(Config.IniReadValue("GameServer", "群攻打怪距离"), "群攻打怪距离", 群攻打怪距离));
            组队范围距离 = ((Config.IniReadValue("GameServer", "组队范围距离").Trim().Length == 0) ? 组队范围距离 : ParseIniSafe(Config.IniReadValue("GameServer", "组队范围距离"), "组队范围距离", 组队范围距离));
            移动坐标异常后反弹 = ParseIniSafe(Config.IniReadValue("GameServer", "移动坐标异常后反弹"), "移动坐标异常后反弹", 移动坐标异常后反弹);
            开启实时坐标检测 = ParseIniSafe(Config.IniReadValue("GameServer", "开启实时坐标检测"), "开启实时坐标检测", 开启实时坐标检测);
            是否开启实时坐标显示 = ParseIniSafe(Config.IniReadValue("GameServer", "是否开启实时坐标显示"), "是否开启实时坐标显示", 是否开启实时坐标显示);
            实时检测距离 = ParseIniSafe(Config.IniReadValue("GameServer", "实时检测距离"), "实时检测距离", 实时检测距离);
            轻功三 = ((Config.IniReadValue("GameServer", "轻功三") == "") ? 轻功三 : float.Parse(Config.IniReadValue("GameServer", "轻功三")));
            实时移动时间 = ParseIniSafe(Config.IniReadValue("GameServer", "实时移动时间"), "实时移动时间", 实时移动时间);
            普通走 = ((Config.IniReadValue("GameServer", "普通走") == "") ? 普通走 : float.Parse(Config.IniReadValue("GameServer", "普通走")));
            轻功一 = ((Config.IniReadValue("GameServer", "轻功一") == "") ? 轻功一 : float.Parse(Config.IniReadValue("GameServer", "轻功一")));
            轻功二 = ((Config.IniReadValue("GameServer", "轻功二") == "") ? 轻功二 : float.Parse(Config.IniReadValue("GameServer", "轻功二")));
            宠物普通走 = ((Config.IniReadValue("GameServer", "宠物普通走") == "") ? 宠物普通走 : float.Parse(Config.IniReadValue("GameServer", "宠物普通走")));
            text = "600";
            韩轻功一 = ((Config.IniReadValue("GameServer", "韩轻功一") == "") ? 韩轻功一 : float.Parse(Config.IniReadValue("GameServer", "韩轻功一")));
            韩轻功二 = ((Config.IniReadValue("GameServer", "韩轻功二") == "") ? 韩轻功二 : float.Parse(Config.IniReadValue("GameServer", "韩轻功二")));
            韩轻功三 = ((Config.IniReadValue("GameServer", "韩轻功三") == "") ? 韩轻功三 : float.Parse(Config.IniReadValue("GameServer", "韩轻功三")));
            韩轻功四 = ((Config.IniReadValue("GameServer", "韩轻功四") == "") ? 韩轻功四 : float.Parse(Config.IniReadValue("GameServer", "韩轻功四")));
            ChienTranhPheCungIPKhongTinhDiem = ParseIniSafe(Config.IniReadValue("GameServer", "Chiến Tranh Phe Cùng IP Không Tính Điểm"), "Chiến Tranh Phe Cùng IP Không Tính Điểm", ChienTranhPheCungIPKhongTinhDiem);
            TheLucChienCoDuocMoHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Thế Lực Chiến Có Được Mở Hay Không"), "Thế Lực Chiến Có Được Mở Hay Không", TheLucChienCoDuocMoHayKhong);
            DiemKhoiDauTheLucChien = ParseIniSafe(Config.IniReadValue("GameServer", "Điểm Khởi Đầu Thế Lực Chiến"), "Điểm Khởi Đầu Thế Lực Chiến", DiemKhoiDauTheLucChien);
            DemNguocMoTLCGiay = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Đếm Ngược Mở Thế Lực Chiến"), "Thời Gian Đếm Ngược Mở Thế Lực Chiến", DemNguocMoTLCGiay);
            CaiDatTheLucChien = Config.IniReadValue("GameServer", "Cài Đặt Thế Lực Chiến").Trim();
            TuDongDaNguoiKhiMoTLC = ParseIniSafe(Config.IniReadValue("GameServer", "Tự Động Đá Người Khi Mở Thế Lực Chiến"), "Tự Động Đá Người Khi Mở Thế Lực Chiến", TuDongDaNguoiKhiMoTLC);
            CaiDatDaNguoiTLC = Config.IniReadValue("GameServer", "Cài Đặt Đá Người Thế Lực Chiến").Trim();
            DiemNhanDuocKhiTieuDietQuaiLonTrongTLC = ParseIniSafe(Config.IniReadValue("GameServer", "Điểm Nhận Được Khi Tiêu Diệt Quái Lớn Trong Thế Lực Chiến"), "Điểm Nhận Được Khi Tiêu Diệt Quái Lớn Trong Thế Lực Chiến", DiemNhanDuocKhiTieuDietQuaiLonTrongTLC);
            DiemNhanDuocKhiTieuDietQuaiNhoTrongTLC = ParseIniSafe(Config.IniReadValue("GameServer", "Điểm Nhận Được Khi Tiêu Diệt Quái Nhỏ Trong Thế Lực Chiến"), "Điểm Nhận Được Khi Tiêu Diệt Quái Nhỏ Trong Thế Lực Chiến", DiemNhanDuocKhiTieuDietQuaiNhoTrongTLC);
            ThoiGianChuanBiTheLucChien = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Chuẩn Bị Thế Lực Chiến"), "Thời Gian Chuẩn Bị Thế Lực Chiến", ThoiGianChuanBiTheLucChien);
            ThoiGianChienDauTheLucChien = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Chiến Đấu Thế Lực Chiến"), "Thời Gian Chiến Đấu Thế Lực Chiến", ThoiGianChienDauTheLucChien);
            PhatThongBaoTheLucChienSangMayChuKhac = ParseIniSafe(Config.IniReadValue("GameServer", "Phát Thông Báo Thế Lực Chiến Sang Máy Chủ Khác"), "Phát Thông Báo Thế Lực Chiến Sang Máy Chủ Khác", PhatThongBaoTheLucChienSangMayChuKhac);
            加载势力战场次();
            加载势力战踢人设置();
            野外BOSS开关 = ParseIniSafe(Config.IniReadValue("GameServer", "野外BOSS开关"), "野外BOSS开关", 野外BOSS开关);
            text = "620";
            野外BOSS时间 = Config.IniReadValue("GameServer", "野外BOSS时间").Trim();
            野外BOSS配置 = Config.IniReadValue("GameServer", "野外BOSS配置").Trim();
            野外BOSS倒计时 = ParseIniSafe(Config.IniReadValue("GameServer", "野外BOSS倒计时"), "野外BOSS倒计时", 野外BOSS倒计时);
            野外BOSS总时间 = ParseIniSafe(Config.IniReadValue("GameServer", "野外BOSS总时间"), "野外BOSS总时间", 野外BOSS总时间);
            BOSS攻城地图编号 = ParseIniSafe(Config.IniReadValue("GameServer", "BOSS攻城地图编号"), "BOSS攻城地图编号", BOSS攻城地图编号);
            CoBatHoatDongOanTuTiKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Hoạt Động Oẳn Tù Tì Không"), "Có Bật Hoạt Động Oẳn Tù Tì Không", CoBatHoatDongOanTuTiKhong);
            回收命令 = Config.IniReadValue("GameServer", "回收命令").Trim();
            LenhOanTuTi = Config.IniReadValue("GameServer", "Lệnh Oẳn Tù Tì").Trim();
            DemNguocOanTuTi = ParseIniSafe(Config.IniReadValue("GameServer", "Đếm Ngược Oẳn Tù Tì"), "Đếm Ngược Oẳn Tù Tì", DemNguocOanTuTi);
            MucCuocToiDaCuaOanTuTi = ParseIniSafe(Config.IniReadValue("GameServer", "Mức Cược Tối Đa Của Oẳn Tù Tì"), "Mức Cược Tối Đa Của Oẳn Tù Tì", MucCuocToiDaCuaOanTuTi);
            MucCuocToiThieuCuaOanTuTi = ParseIniSafe(Config.IniReadValue("GameServer", "Mức Cược Tối Thiểu Của Oẳn Tù Tì"), "Mức Cược Tối Thiểu Của Oẳn Tù Tì", MucCuocToiThieuCuaOanTuTi);
            HeSoNhanCashCuaOanTuTi = ParseIniSafe(Config.IniReadValue("GameServer", "Hệ Số Nhân Cash Của Oẳn Tù Tì"), "Hệ Số Nhân Cash Của Oẳn Tù Tì", HeSoNhanCashCuaOanTuTi);
            TyLeHoanTraCuaOanTuTi = ParseIniSafe(Config.IniReadValue("GameServer", "Tỷ Lệ Hoàn Trả Cua Oẳn Tù Tì"), "Tỷ Lệ Hoàn Trả Cua Oẳn Tù Tì", TyLeHoanTraCuaOanTuTi);
            TyLeHopThanhThuocTinh1 = ((Config.IniReadValue("GameServer", "Tỷ Lệ Hợp Thành Thuộc Tính 1") == "") ? TyLeHopThanhThuocTinh1 : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Hợp Thành Thuộc Tính 1")));
            TyLeHopThanhThuocTinh2 = ((Config.IniReadValue("GameServer", "Tỷ Lệ Hợp Thành Thuộc Tính 2") == "") ? TyLeHopThanhThuocTinh2 : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Hợp Thành Thuộc Tính 2")));
            TyLeHopThanhThuocTinh3 = ((Config.IniReadValue("GameServer", "Tỷ Lệ Hợp Thành Thuộc Tính 3") == "") ? TyLeHopThanhThuocTinh3 : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Hợp Thành Thuộc Tính 3")));
            text = "640";
            TyLeHopThanhThuocTinh4 = ((Config.IniReadValue("GameServer", "Tỷ Lệ Hợp Thành Thuộc Tính 4") == "") ? TyLeHopThanhThuocTinh4 : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Hợp Thành Thuộc Tính 4")));
            CoBatHeThongMoiVaoBietThuKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Hệ Thống Mời Vào Biệt Thự Không"), "Có Bật Hệ Thống Mời Vào Biệt Thự Không", CoBatHeThongMoiVaoBietThuKhong);
            IDVatPhamMoiVaoBietThu = Config.IniReadValue("GameServer", "ID Vật Phẩm Mời Vào Biệt Thự").Trim();
            LenhMoiVaoBietThu = Config.IniReadValue("GameServer", "Lệnh Mời Vào Biệt Thự").Trim();
            SoNguoiDuocMoiVaoBietThu = ParseIniSafe(Config.IniReadValue("GameServer", "Số Người Được Mời Vào Biệt Thự"), "Số Người Được Mời Vào Biệt Thự", SoNguoiDuocMoiVaoBietThu);
            GioiHanIPKhiMoiVaoBietThu = ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn IP Khi Mời Vào Biệt Thự"), "Giới Hạn IP Khi Mời Vào Biệt Thự", GioiHanIPKhiMoiVaoBietThu);
            CongTacThongBaoRoiDoMoHopGietNguoi = Config.IniReadValue("GameServer", "Công Tắc Thông Báo Rơi Đồ Mở Hộp Và Giết Người").Trim().Split(';');
            NoiDungThongBaoRoiDoMoHopGietNguoi = Config.IniReadValue("GameServer", "Nội Dung Thông Báo Rơi Đồ Mở Hộp Và Giết NGười").Trim().Split(';');
            MauThongBaoRoiDoMoHopVaGietNguoi = Config.IniReadValue("GameServer", "Màu Thông Báo Rơi Đồ Mở Hộp Và Giết Người").Trim().Split(';');
            NgayTrongTuanBatDauCongThanhChien = Config.IniReadValue("GameServer", "Ngày Trong Tuần Bắt Đầu Công Thành Chiến").Trim();
            NgayTrongTuanMoTLC = Config.IniReadValue("GameServer", "Ngày Trong Tuần Mở Thế Lực Chiến").Trim();
            NgayTrongTuanMoTranChienTienMa = Config.IniReadValue("GameServer", "Ngày Trong Tuần Mở Trận Chiến Tiên Ma").Trim();
            TienNangCapBangCap2 = ParseIniSafe(Config.IniReadValue("GameServer", "Tiền Nâng Cấp Bang Cấp 2"), "Tiền Nâng Cấp Bang Cấp 2", TienNangCapBangCap2);
            TienNangCapBangCap3 = ParseIniSafe(Config.IniReadValue("GameServer", "Tiền Nâng Cấp Bang Cấp 3"), "Tiền Nâng Cấp Bang Cấp 3", TienNangCapBangCap3);
            TienNangCapBangCap4 = ParseIniSafe(Config.IniReadValue("GameServer", "Tiền Nâng Cấp Bang Cấp 4"), "Tiền Nâng Cấp Bang Cấp 4", TienNangCapBangCap4);
            TienNangCapBangCap5 = ParseIniSafe(Config.IniReadValue("GameServer", "Tiền Nâng Cấp Bang Cấp 5"), "Tiền Nâng Cấp Bang Cấp 5", TienNangCapBangCap5);
            TienNangCapBangCap6 = ParseIniSafe(Config.IniReadValue("GameServer", "Tiền Nâng Cấp Bang Cấp 6"), "Tiền Nâng Cấp Bang Cấp 6", TienNangCapBangCap6);
            TienNangCapBangCap7 = ParseIniSafe(Config.IniReadValue("GameServer", "Tiền Nâng Cấp Bang Cấp 7"), "Tiền Nâng Cấp Bang Cấp 7", TienNangCapBangCap7);
            text = "660";
            武勋掉落限制 = ParseIniSafe(Config.IniReadValue("GameServer", "武勋掉落限制"), "武勋掉落限制", 武勋掉落限制);
            武勋掉落数量 = ParseIniSafe(Config.IniReadValue("GameServer", "武勋掉落数量"), "武勋掉落数量", 武勋掉落数量);
            CoBatCanhSauLungHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Cánh Sau Lưng Hay Không"), "Có Bật Cánh Sau Lưng Hay Không", CoBatCanhSauLungHayKhong);
            CoChuyenDoiKieuDangCanhHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Chuyển Đổi Kiểu Dáng Cánh Hay Không"), "Có Chuyển Đổi Kiểu Dáng Cánh Hay Không", CoChuyenDoiKieuDangCanhHayKhong);
            LenhChuyenNghe = Config.IniReadValue("GameServer", "Lệnh Chuyển Nghề").Trim();
            ChucNangChuyenNgheCoDuocBatHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Chức Năng Chuyển Nghề Có Được Bật Hay Không"), "Chức Năng Chuyển Nghề Có Được Bật Hay Không", ChucNangChuyenNgheCoDuocBatHayKhong);
            CoLuongCashCanDeChuyenNghe = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cash Cần Để Chuyển Nghề"), "Số Lượng Cash Cần Để Chuyển Nghề", CoLuongCashCanDeChuyenNghe);
            GioiHanDiemKhiCong = ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn Điểm Khí Công"), "Giới Hạn Điểm Khí Công", GioiHanDiemKhiCong);
            SoLuongCashCanDeTruySat = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cash Cần Để Truy Sát"), "Số Lượng Cash Cần Để Truy Sát", SoLuongCashCanDeTruySat);
            路费命令 = Config.IniReadValue("GameServer", "路费命令").Trim();
            GioiHanTyLePhanTramKhiCong = ((Config.IniReadValue("GameServer", "Giới Hạn Tỷ Lệ Phần Trăm Khí Công") == "") ? GioiHanTyLePhanTramKhiCong : double.Parse(Config.IniReadValue("GameServer", "Giới Hạn Tỷ Lệ Phần Trăm Khí Công")));
            LenhDoiSangBonus = Config.IniReadValue("GameServer", "Lệnh Đổi Sang Bonus").Trim();
            CoBatChucNangDoiBonusHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Chức Năng Đổi Bonus Hay Không"), "Có Bật Chức Năng Đổi Bonus Hay Không", CoBatChucNangDoiBonusHayKhong);
            TyLeCashDoiBonus = ParseIniSafe(Config.IniReadValue("GameServer", "Tỷ Lệ Cash Đổi Bonus"), "Tỷ Lệ Cash Đổi Bonus", TyLeCashDoiBonus);
            LenhDoiGioiTinh = Config.IniReadValue("GameServer", "Lệnh Đổi Giới Tính").Trim();
            ChucNangDoiGioiTinhCoDuocBatHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Chức Năng Đổi Giới Tính Có Được Bật Hay Không"), "Chức Năng Đổi Giới Tính Có Được Bật Hay Không", ChucNangDoiGioiTinhCoDuocBatHayKhong);
            SoLuongCashCanDeDoiGioiTinh = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cash Cần Để Đổi Giới Tính"), "Số Lượng Cash Cần Để Đổi Giới Tính", SoLuongCashCanDeDoiGioiTinh);
            LenhChuyenChinhTa = Config.IniReadValue("GameServer", "Lệnh Chuyển Chính Hoặc Tà").Trim();
            text = "680";
            ChucNangChuyenChinhHoacTaCoDuocBatHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Chức Năng Chuyển Chính Hoặc Tà Có Được Bật Hay Không"), "Chức Năng Chuyển Chính Hoặc Tà Có Được Bật Hay Không", ChucNangChuyenChinhHoacTaCoDuocBatHayKhong);
            SoLuongCashCanDeChuyenChinhHoacTa = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cash Cần Để Chuyển Chính Hoặc Tà"), "Số Lượng Cash Cần Để Chuyển Chính Hoặc Tà", SoLuongCashCanDeChuyenChinhHoacTa);
            KhoaVatPhamKyGui = Config.IniReadValue("GameServer", "Khóa Vật Phẩm Ký Gửi").Trim();
            HeThongKyGuiCoDuocBatHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Hệ Thống Ký Gửi Có Được Bật Hay Không"), "Hệ Thống Ký Gửi Có Được Bật Hay Không", HeThongKyGuiCoDuocBatHayKhong);
            CoKyGuiTrangBiKhoaHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Ký Gửi Trang Bị Khóa Hay Không"), "Có Ký Gửi Trang Bị Khóa Hay Không", CoKyGuiTrangBiKhoaHayKhong);
            TyLeNhanInComeKhiKyGui = ((Config.IniReadValue("GameServer", "Tỷ Lệ Nhận Kim Cương Khi Ký Gửi").Trim() == "") ? TyLeNhanInComeKhiKyGui : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Nhận Kim Cương Khi Ký Gửi").Trim()));
            CoBatTinhNangXemBoiKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Tính Năng Xem Bói Không"), "Có Bật Tính Năng Xem Bói Không", CoBatTinhNangXemBoiKhong);
            CoBatTinhNangXemBoiNPCKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Tính Năng Xem Bói NPC Không"), "Có Bật Tính Năng Xem Bói NPC Không", CoBatTinhNangXemBoiNPCKhong);
            PhiXemBoiBangVang = ParseIniSafe(Config.IniReadValue("GameServer", "Phí Xem Bói Bằng Vàng"), "Phí Xem Bói Bằng Vàng", PhiXemBoiBangVang);
            PhiXemBoiBangCash = ParseIniSafe(Config.IniReadValue("GameServer", "Phí Xem Bói Bằng Cash"), "Phí Xem Bói Bằng Cash", PhiXemBoiBangCash);
            LenhDangNhap = Config.IniReadValue("GameServer", "Lệnh Đăng Nhập").Trim();
            SoLuongCashThuongKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Cash Thưởng Khi Đăng Nhập"), "Số Lượng Cash Thưởng Khi Đăng Nhập", SoLuongCashThuongKhiDangNhap);
            SoLuongVoHuanThuongKhiDangNhap = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lượng Võ Huân Thưởng Khi Đăng Nhập"), "Số Lượng Võ Huân Thưởng Khi Đăng Nhập", SoLuongVoHuanThuongKhiDangNhap);
            CoSoEXPTrongDauVo = ((Config.IniReadValue("GameServer", "Cơ Sở EXP Trong Đấu Võ").Trim().Length == 0) ? CoSoEXPTrongDauVo : double.Parse(Config.IniReadValue("GameServer", "Cơ Sở EXP Trong Đấu Võ").Trim()));
            CoBatCamDiemTrongDauVoKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Cắm Điểm Trong Đấu Võ Không"), "Có Bật Cắm Điểm Trong Đấu Võ Không", CoBatCamDiemTrongDauVoKhong);
            GioMoCamDiemTrongDauVo = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Mở Cắm Điểm Trong Đấu Võ"), "Giờ Mở Cắm Điểm Trong Đấu Võ", GioMoCamDiemTrongDauVo);
            PhutMoCamDiemTrongDauVo = ParseIniSafe(Config.IniReadValue("GameServer", "Phút Mở Cắm Điểm Trong Đấu Võ"), "Phút Mở Cắm Điểm Trong Đấu Võ", PhutMoCamDiemTrongDauVo);
            GiayMoCamDiemTrongDauVo = ParseIniSafe(Config.IniReadValue("GameServer", "Giây Mở Cắm Điểm Trong Đấu Võ"), "Giây Mở Cắm Điểm Trong Đấu Võ", GiayMoCamDiemTrongDauVo);
            DemNguocCamDiemTrongDauVo = ParseIniSafe(Config.IniReadValue("GameServer", "Đếm Ngược Cắm Điểm Trong Đấu Võ"), "Đếm Ngược Cắm Điểm Trong Đấu Võ", DemNguocCamDiemTrongDauVo);
            TongThoiGianCamDiemTrongDauVo = ParseIniSafe(Config.IniReadValue("GameServer", "Tổng Thời Gian Cắm Điểm Trong Đấu Võ"), "Tổng Thời Gian Cắm Điểm Trong Đấu Võ", TongThoiGianCamDiemTrongDauVo);
            KhoangThoiGianXuLyGiuaCacGoiDuLieuCungLoai = ParseIniSafe(Config.IniReadValue("GameServer", "Khoảng Thời Gian Xử Lý Giữa Các Gói Dữ Liệu Cùng Loại"), "Khoảng Thời Gian Xử Lý Giữa Các Gói Dữ Liệu Cùng Loại", KhoangThoiGianXuLyGiuaCacGoiDuLieuCungLoai);
            text = "700";
            CoBatMaAnToanHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Mã An Toàn Hay Không"), "Có Bật Mã An Toàn Hay Không", CoBatMaAnToanHayKhong);
            ChoPhepIpLocalKhiTest = ParseIniSafe(Config.IniReadValue("GameServer", "Cho Phép IP Local Khi Test"), "Cho Phép IP Local Khi Test", ChoPhepIpLocalKhiTest);
            CoSoCashChoCamDiemDauVo = ParseIniSafe(Config.IniReadValue("GameServer", "Cơ Sở Cash Cho Cắm Điểm Đấu Võ"), "Cơ Sở Cash Cho Cắm Điểm Đấu Võ", CoSoCashChoCamDiemDauVo);
            CoSoVangChoCamDiemDauVo = ParseIniSafe(Config.IniReadValue("GameServer", "Cơ Sở Vàng Cho Cắm Điểm Đấu Võ"), "Cơ Sở Vàng Cho Cắm Điểm Đấu Võ", CoSoVangChoCamDiemDauVo);
            CoSoVoHocChoCamDiemDauVo = ParseIniSafe(Config.IniReadValue("GameServer", "Cơ Sở Võ Học Cho Cắm Điểm Đấu Võ"), "Cơ Sở Võ Học Cho Cắm Điểm Đấu Võ", CoSoVoHocChoCamDiemDauVo);
            CamHoiMauTrongSuKien = ParseIniSafe(Config.IniReadValue("GameServer", "Cấm Hồi Máu Trong Sự Kiện"), "Cấm Hồi Máu Trong Sự Kiện", CamHoiMauTrongSuKien);
            CoBatCoCheLuuKinhNghiemLenDatabaseHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Cơ Chế Lưu Kinh Nghiệm Lên Database Hay Không"), "Có Bật Cơ Chế Lưu Kinh Nghiệm Lên Database Hay Không", CoBatCoCheLuuKinhNghiemLenDatabaseHayKhong);
            随机武勋丹最小 = ParseIniSafe(Config.IniReadValue("GameServer", "随机武勋丹最小"), "随机武勋丹最小", 随机武勋丹最小);
            随机武勋丹最大 = ParseIniSafe(Config.IniReadValue("GameServer", "随机武勋丹最大"), "随机武勋丹最大", 随机武勋丹最大);
            GioiHanCapDoGiaoDich = ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn Cấp Độ Giao Dịch"), "Giới Hạn Cấp Độ Giao Dịch", GioiHanCapDoGiaoDich);
            ThoiGianCamDiemDauVoBangCash = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Cắm Điểm Đấu Võ Bằng Cash"), "Thời Gian Cắm Điểm Đấu Võ Bằng Cash", ThoiGianCamDiemDauVoBangCash);
            NgayTrongTuanMoCamDiemDauVo = Config.IniReadValue("GameServer", "Ngày Trong Tuần Mở Cắm Điểm Đấu Võ").Trim();
            CoBatTangSamVaMauKhiDangNhapHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Tặng Sâm Và Máu Khi Đăng Nhập Hay Không"), "Có Bật Tặng Sâm Và Máu Khi Đăng Nhập Hay Không", CoBatTangSamVaMauKhiDangNhapHayKhong);
            text = "750";
            ChenhLechCapKhiTieuDietBoss = ((Config.IniReadValue("GameServer", "Chênh Lệch Cấp Khi Tiêu Diệt BOSS").Trim().Length == 0) ? 15 : ParseIniSafe(Config.IniReadValue("GameServer", "Chênh Lệch Cấp Khi Tiêu Diệt BOSS"), "Chênh Lệch Cấp Khi Tiêu Diệt BOSS", 15));
            ThongBaoThuocTinhNapTichLuy = ParseIniSafe(Config.IniReadValue("GameServer", "Thông Báo Thuộc Tính Nạp Tích Lũy"), "Thông Báo Thuộc Tính Nạp Tích Lũy", ThongBaoThuocTinhNapTichLuy);
            十一转每日武勋上限 = ((Config.IniReadValue("GameServer", "十一转每日武勋上限").Trim().Length == 0) ? 十一转每日武勋上限 : ParseIniSafe(Config.IniReadValue("GameServer", "十一转每日武勋上限"), "十一转每日武勋上限", 十一转每日武勋上限));
            GioiHanCapDoVaoCuaHang = ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn Cấp Độ Vào Cửa Hàng"), "Giới Hạn Cấp Độ Vào Cửa Hàng", GioiHanCapDoVaoCuaHang);
            GioiHanCapDoKhiVutVatPham = ParseIniSafe(Config.IniReadValue("GameServer", "Giới Hạn Cấp Độ Khi Vứt Vật Phẩm"), "Giới Hạn Cấp Độ Khi Vứt Vật Phẩm", GioiHanCapDoKhiVutVatPham);
            MaRuongDamBaoKhiMo = ParseIniSafe(Config.IniReadValue("GameServer", "Mã Rương Đảm Bảo Khi Mở"), "Mã Rương Đảm Bảo Khi Mở", MaRuongDamBaoKhiMo);
            SoLanMoRuongDamBao = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lần Mở Rương Đảm Bảo"), "Số Lần Mở Rương Đảm Bảo", SoLanMoRuongDamBao);
            MaVatPhamDamBaoKhiMoRuong = Config.IniReadValue("GameServer", "Mã Vật Phẩm Đảm Bảo Khi Mở Rương").Trim();
            TyLeTienHoa2VuKhiVaGiap = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa 2 Vũ Khí Và Giáp").Length == 0) ? TyLeTienHoa2VuKhiVaGiap : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa 2 Vũ Khí Và Giáp")));
            ThoiGianMuaDoTaiCuaHang = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Mua Đồ Tại Cửa Hàng"), "Thời Gian Mua Đồ Tại Cửa Hàng", ThoiGianMuaDoTaiCuaHang);
            ThoiGianMuaDoTaiBachBaoCac = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Mua Đồ Tại Bách Bảo Các"), "Thời Gian Mua Đồ Tại Bách Bảo Các", ThoiGianMuaDoTaiBachBaoCac);
            MuaBaoLiXiDaDuocMoChua = ParseIniSafe(Config.IniReadValue("GameServer", "Mưa Bao Lì Xì Đã Được Mở Chưa"), "Mưa Bao Lì Xì Đã Được Mở Chưa", 0);
            DemNguocMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Đếm Ngược Mưa Lì Xì"), "Đếm Ngược Mưa Lì Xì", DemNguocMuaLiXi);
            TongThoiGianMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Tổng Thời Gian Mưa Lì Xì"), "Tổng Thời Gian Mưa Lì Xì", TongThoiGianMuaLiXi);
            text = "800";
            ThuTrongTuanMoMuaLiXi = Config.IniReadValue("GameServer", "Thứ Trong Tuần Mở Mưa Lì Xì").Trim();
            SoCashNhoNhatTrongMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Số Cash Nhỏ Nhất Trong Mưa Lì Xì"), "Số Cash Nhỏ Nhất Trong Mưa Lì Xì", SoCashNhoNhatTrongMuaLiXi);
            SoCashLonNhatTrongMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Số Cash Lớn Nhất Trong Mưa Lì Xì"), "Số Cash Lớn Nhất Trong Mưa Lì Xì", SoCashLonNhatTrongMuaLiXi);
            VoHuanNhoNhatTrongMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Võ Huân Nhỏ Nhất Trong Mưa Lì Xì"), "Võ Huân Nhỏ Nhất Trong Mưa Lì Xì", VoHuanNhoNhatTrongMuaLiXi);
            VoHuanLonNhatTrongMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Võ Huân Lớn Nhất Trong Mưa Lì Xì"), "Võ Huân Lớn Nhất Trong Mưa Lì Xì", VoHuanLonNhatTrongMuaLiXi);
            GioBatDauMuaBaoLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Bắt Đầu Mưa Bao Lì Xì"), "Giờ Bắt Đầu Mưa Bao Lì Xì", GioBatDauMuaBaoLiXi);
            PhutBatDauMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Phút Bắt Đầu Mưa Lì Xì"), "Phút Bắt Đầu Mưa Lì Xì", PhutBatDauMuaLiXi);
            GiayBatDauMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Giây Bắt Đầu Mưa Lì Xì"), "Giây Bắt Đầu Mưa Lì Xì", GiayBatDauMuaLiXi);
            CashKichHoatMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Cash Kích Hoạt Mưa Lì Xì"), "Cash Kích Hoạt Mưa Lì Xì", CashKichHoatMuaLiXi);
            VoHuanKichHoatMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Võ Huân Kích Hoạt Mưa Lì Xì"), "Võ Huân Kích Hoạt Mưa Lì Xì", VoHuanKichHoatMuaLiXi);
            RoiVatPhamKhiMoMuaLiXi = ParseIniSafe(Config.IniReadValue("GameServer", "Rơi Vật Phẩm Khi Mở Mưa Lì Xì"), "Rơi Vật Phẩm Khi Mở Mưa Lì Xì", RoiVatPhamKhiMoMuaLiXi);
            VatPhamThuongMuaLiXi = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Mưa Lì Xì").Trim();
            SoLanGioiHanKetNoiNhanh = ParseIniSafe(Config.IniReadValue("GameServer", "Số Lần Giới Hạn Kết Nối Nhanh"), "Số Lần Giới Hạn Kết Nối Nhanh", SoLanGioiHanKetNoiNhanh);
            ThoiGianGioiHanKetNoiNhanh = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Giới Hạn Kết Nối Nhanh"), "Thời Gian Giới Hạn Kết Nối Nhanh", ThoiGianGioiHanKetNoiNhanh);
            BatKetNoiNhanh = Config.IniReadValue("GameServer", "Bật Kết Nối Nhanh").Trim().ToLower() == "true";
            PhanTramTyLeRoiDoKhiNhom2Nguoi = ((Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 2 Người").Trim().Length == 0) ? PhanTramTyLeRoiDoKhiNhom2Nguoi : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 2 Người").Trim()));
            PhanTramTyLeRoiDoKhiNhom3Nguoi = ((Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 3 Người").Trim().Length == 0) ? PhanTramTyLeRoiDoKhiNhom3Nguoi : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 3 Người").Trim()));
            PhanTramTyLeRoiDoKhiNhom4Nguoi = ((Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 4 Người").Trim().Length == 0) ? PhanTramTyLeRoiDoKhiNhom4Nguoi : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 4 Người").Trim()));
            PhanTramTyLeRoiDoKhiNhom5Nguoi = ((Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 5 Người").Trim().Length == 0) ? PhanTramTyLeRoiDoKhiNhom5Nguoi : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 5 Người").Trim()));
            PhanTramTyLeRoiDoKhiNhom6Nguoi = ((Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 6 Người").Trim().Length == 0) ? PhanTramTyLeRoiDoKhiNhom6Nguoi : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 6 Người").Trim()));
            PhanTramTyLeRoiDoKhiNhom7Nguoi = ((Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 7 Người").Trim().Length == 0) ? PhanTramTyLeRoiDoKhiNhom7Nguoi : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 7 Người").Trim()));
            text = "850";
            PhanTramTyLeRoiDoKhiNhom8Nguoi = ((Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 8 Người").Trim().Length == 0) ? PhanTramTyLeRoiDoKhiNhom8Nguoi : double.Parse(Config.IniReadValue("GameServer", "Phần Trăm Tỷ Lệ Rơi Đồ Khi Nhóm 8 Người").Trim()));
            南林钟离开关 = ParseIniSafe(Config.IniReadValue("GameServer", "南林钟离开关"), "南林钟离开关", 南林钟离开关);
            南林钟离总时间 = ParseIniSafe(Config.IniReadValue("GameServer", "南林钟离总时间"), "南林钟离总时间", 南林钟离总时间);
            南林钟离时间 = Config.IniReadValue("GameServer", "南林钟离时间").Trim();
            南林钟离一参数 = Config.IniReadValue("GameServer", "南林钟离一参数").Trim();
            ThoiGianChiemGiuThangLoiTrongCongThanhChien = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Chiếm Giữ Thắng Lợi Trong Công Thành Chiến"), "Thời Gian Chiếm Giữ Thắng Lợi Trong Công Thành Chiến", ThoiGianChiemGiuThangLoiTrongCongThanhChien);
            ThoiGianLamMoiThongBao = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Làm Mới Thông Báo"), "Thời Gian Làm Mới Thông Báo", ThoiGianLamMoiThongBao);
            ThoiGianLamMoiBangXepHang = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Làm Mới Bảng Xếp Hạng"), "Thời Gian Làm Mới Bảng Xếp Hạng", ThoiGianLamMoiBangXepHang);
            TyLeThayTheThanhCongThuocTinh2 = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 2").Trim().Length == 0) ? TyLeThayTheThanhCongThuocTinh2 : ParseIniSafe(Config.IniReadValue("GameServer", "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 2"), "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 2", TyLeThayTheThanhCongThuocTinh2));
            TyLeThayTheThanhCongThuocTinh3 = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 3").Trim().Length == 0) ? TyLeThayTheThanhCongThuocTinh3 : ParseIniSafe(Config.IniReadValue("GameServer", "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 3"), "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 3", TyLeThayTheThanhCongThuocTinh3));
            TyLeThayTheThanhCongThuocTinh4 = ((Config.IniReadValue("GameServer", "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 4").Trim().Length == 0) ? TyLeThayTheThanhCongThuocTinh4 : ParseIniSafe(Config.IniReadValue("GameServer", "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 4"), "Tỷ Lệ Thay Thế Thành Công Thuộc Tính 4", TyLeThayTheThanhCongThuocTinh4));
            地下密路副本时间 = Config.IniReadValue("GameServer", "地下密路副本时间").Trim().Split('-');
            地下密路副本是否开启 = ParseIniSafe(Config.IniReadValue("GameServer", "地下密路副本是否开启"), "地下密路副本是否开启", 0);
            DaiLoanDauCoDuocMoChua = ParseIniSafe(Config.IniReadValue("GameServer", "Đại Loạn Đấu Có Được Mở Chưa"), "Đại Loạn Đấu Có Được Mở Chưa", DaiLoanDauCoDuocMoChua);
            GioBatDauCuaDaiLoanDau = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Bắt Đầu Của Đại Loạn Đấu"), "Giờ Bắt Đầu Của Đại Loạn Đấu", GioBatDauCuaDaiLoanDau);
            PhutBatDauCuaDaiLoanDau = ParseIniSafe(Config.IniReadValue("GameServer", "Phút Bắt Đầu Của Đại Loạn Đấu"), "Phút Bắt Đầu Của Đại Loạn Đấu", PhutBatDauCuaDaiLoanDau);
            GiayBatDauCuaDaiLoanDau = ParseIniSafe(Config.IniReadValue("GameServer", "Giây Bắt Đầu Của Đại Loạn Đấu"), "Giây Bắt Đầu Của Đại Loạn Đấu", GiayBatDauCuaDaiLoanDau);
            DemNguocDaiLoanDau = ParseIniSafe(Config.IniReadValue("GameServer", "Đếm Ngược Đại Loạn Đấu"), "Đếm Ngược Đại Loạn Đấu", DemNguocDaiLoanDau);
            TongThoiGianDaiLoanDau = ParseIniSafe(Config.IniReadValue("GameServer", "Tổng Thời Gian Đại Loạn Đấu"), "Tổng Thời Gian Đại Loạn Đấu", TongThoiGianDaiLoanDau);
            MuocThamGiaDauLoanDau = ParseIniSafe(Config.IniReadValue("GameServer", "Muốn Tham Gia Đại Loạn Đấu"), "Muốn Tham Gia Đại Loạn Đấu", MuocThamGiaDauLoanDau);
            text = "900";
            ThuTrongTuanBatDauDaiLoanDau = Config.IniReadValue("GameServer", "Thứ Trong Tuần Bắt Đầu Đại Loạn Đấu").Trim();
            VatPhamThuongKhiThamGiaDaiLoanDau = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Khi Tham Gia Đại Loạn Đấu").Trim();
            HanhTrangGioiHanThoiGian = ParseIniSafe(Config.IniReadValue("GameServer", "Hành Trang Giới Hạn Thời Gian"), "Hành Trang Giới Hạn Thời Gian", HanhTrangGioiHanThoiGian);
            ThoiGianGiuVatPhamTrongGiaoDich = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Giữ Vật Phẩm Trong Giao Dịch"), "Thời Gian Giữ Vật Phẩm Trong Giao Dịch", ThoiGianGiuVatPhamTrongGiaoDich);
            CoBatVuNoDienRongCuaYamaHayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Vụ Nổ Diện Rộng Của Yama Hay Không"), "Có Bật Vụ Nổ Diện Rộng Của Yama Hay Không", CoBatVuNoDienRongCuaYamaHayKhong);
            KhoangCachVuNoCuaYama = ParseIniSafe(Config.IniReadValue("GameServer", "Khoảng Cách Vụ Nộ Của Yama"), "Khoảng Cách Vụ Nộ Của Yama", KhoangCachVuNoCuaYama);
            TyLeGiamSatThuongCuaYama = ParseIniSafe(Config.IniReadValue("GameServer", "Tỷ Lệ Giảm Sát Thương Của Yama"), "Tỷ Lệ Giảm Sát Thương Của Yama", TyLeGiamSatThuongCuaYama);
            CoBatChucNangXemTrangBihayKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Chức Năng Xem Trang Bị Hay Không"), "Có Bật Chức Năng Xem Trang Bị Hay Không", CoBatChucNangXemTrangBihayKhong);
            LanDauTieuDiet = ((Config.IniReadValue("GameServer", "Lần Đầu Tiêu Diệt").Trim().Length == 0) ? LanDauTieuDiet : ParseIniSafe(Config.IniReadValue("GameServer", "Lần Đầu Tiêu Diệt"), "Lần Đầu Tiêu Diệt", LanDauTieuDiet));
            ThoiGianKhoaVatPhamSauKhiGiaoDich = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Khóa Vật Phẩm Sau Khi Giao Dịch"), "Thời Gian Khóa Vật Phẩm Sau Khi Giao Dịch", ThoiGianKhoaVatPhamSauKhiGiaoDich);
            ThoiGianCanDeLayHoacDuaVaoKho = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Cần Để Lấy Hoặc Đưa Vào Kho"), "Thời Gian Cần Để Lấy Hoặc Đưa Vào Kho", ThoiGianCanDeLayHoacDuaVaoKho);
            ChenhLechKinhNghiemKhiNhanVatVuotCapQuai = ((Config.IniReadValue("GameServer", "Chênh Lệch Kinh Nghiệm Khi Nhân Vật Vượt Cấp Quái").Trim().Length == 0) ? 20 : ParseIniSafe(Config.IniReadValue("GameServer", "Chênh Lệch Kinh Nghiệm Khi Nhân Vật Vượt Cấp Quái"), "Chênh Lệch Kinh Nghiệm Khi Nhân Vật Vượt Cấp Quái", 20));
            ChenhLechKinhNghiemKhiQuaiVuotCapNhanVat = ((Config.IniReadValue("GameServer", "Chênh Lệch Kinh Nghiệm Khi Quái Vượt Cấp Nhân Vật").Trim().Length == 0) ? 20 : ParseIniSafe(Config.IniReadValue("GameServer", "Chênh Lệch Kinh Nghiệm Khi Quái Vượt Cấp Nhân Vật"), "Chênh Lệch Kinh Nghiệm Khi Quái Vượt Cấp Nhân Vật", 20));
            TyLeTienHoaBinhThuongThanLinhCuaLinhThu = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Bình Thường Thần Linh Của Linh Thú").Trim().Length == 0) ? TyLeTienHoaBinhThuongThanLinhCuaLinhThu : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Bình Thường Thần Linh Của Linh Thú").Trim()));
            TyLeTienHoaCaoCapThanLinhCuaLinhThu = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Cao Cấp Thần Linh Của Linh Thú").Trim().Length == 0) ? TyLeTienHoaCaoCapThanLinhCuaLinhThu : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Cao Cấp Thần Linh Của Linh Thú").Trim()));
            TyLeTienHoaBaoVatThanLinhCuaLinhThu = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Bảo Vật Thần Linh Của Linh Thú").Trim().Length == 0) ? TyLeTienHoaBaoVatThanLinhCuaLinhThu : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Bảo Vật Thần Linh Của Linh Thú").Trim()));
            TyLeTienHoaTruyenThuyetThanLinhCuaLinhThu = ((Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Truyền Thuyết Thần Linh Của Linh Thú").Trim().Length == 0) ? TyLeTienHoaTruyenThuyetThanLinhCuaLinhThu : double.Parse(Config.IniReadValue("GameServer", "Tỷ Lệ Tiến Hóa Truyền Thuyết Thần Linh Của Linh Thú").Trim()));
            text = "950";
            LichSuVoCong = ((Config.IniReadValue("GameServer", "Lịch Sử Võ Công").Trim().Length == 0) ? LichSuVoCong : ParseIniSafe(Config.IniReadValue("GameServer", "Lịch Sử Võ Công"), "Lịch Sử Võ Công", LichSuVoCong));
            CoBatDauVoCucHanKhong = ParseIniSafe(Config.IniReadValue("GameServer", "Có Bật Đấu Võ Cực Hạn Không"), "Có Bật Đấu Võ Cực Hạn Không", CoBatDauVoCucHanKhong);
            GioMoDauVoCucHan = ParseIniSafe(Config.IniReadValue("GameServer", "Giờ Mở Đấu Võ Cực Hạn"), "Giờ Mở Đấu Võ Cực Hạn", GioMoDauVoCucHan);
            PhutMoDauVoCucHan = ParseIniSafe(Config.IniReadValue("GameServer", "Phút Mở Đấu Võ Cực Hạn"), "Phút Mở Đấu Võ Cực Hạn", PhutMoDauVoCucHan);
            GiayMoDauVoCucHan = ParseIniSafe(Config.IniReadValue("GameServer", "Giây Mở Đấu Võ Cực Hạn"), "Giây Mở Đấu Võ Cực Hạn", GiayMoDauVoCucHan);
            SoNguoiToiDaTrongDauVoCucHan = ParseIniSafe(Config.IniReadValue("GameServer", "Số Người Tối Đa Trong Đấu Võ Cực Hạn"), "Số Người Tối Đa Trong Đấu Võ Cực Hạn", SoNguoiToiDaTrongDauVoCucHan);
            NgayTrongTuanMoDauVoCucHan = Config.IniReadValue("GameServer", "Ngày Trong Tuần Mở Đấu Võ Cực Hạn").Trim();
            VatPhamThuongKhiThangDauVoCucHan = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Khi Thắng Đấu Võ Cực Hạn").Trim();
            VatPhamThuongKhiThamGiaDauVoCucHan = Config.IniReadValue("GameServer", "Vật Phẩm Thưởng Khi Tham Gia Đấu Võ Cực Hạn").Trim();
            BatGioiHanGoiDuLieu = ParseIniSafe(Config.IniReadValue("GameServer", "Bật Giới Hạn Gói Dữ Liệu"), "Bật Giới Hạn Gói Dữ Liệu", BatGioiHanGoiDuLieu);
            假人帮派数据一 = Config.IniReadValue("GameServer", "假人帮派数据一").Trim().Split(';');
            假人帮派数据二 = Config.IniReadValue("GameServer", "假人帮派数据二").Trim().Split(';');
            假人帮派数据三 = Config.IniReadValue("GameServer", "假人帮派数据三").Trim().Split(';');
            假人帮派数据四 = Config.IniReadValue("GameServer", "假人帮派数据四").Trim().Split(';');
            假人帮派数据五 = Config.IniReadValue("GameServer", "假人帮派数据五").Trim().Split(';');
            ThoiGianChuanBiVoLamHuyetChien = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Chuẩn Bị Võ Lâm Huyết Chiến"), "Thời Gian Chuẩn Bị Võ Lâm Huyết Chiến", ThoiGianChuanBiVoLamHuyetChien);
            NhanVatVong1VoLamHuyetChien = ParseIniSafe(Config.IniReadValue("GameServer", "Nhân Vật Vòng 1 Võ Lâm Huyết Chiến"), "Nhân Vật Vòng 1 Võ Lâm Huyết Chiến", NhanVatVong1VoLamHuyetChien);
            ThoiGianVong1VoLamHuyetChien = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Vòng 1 Võ Lâm Huyết Chiến"), "Thời Gian Vòng 1 Võ Lâm Huyết Chiến", ThoiGianVong1VoLamHuyetChien);
            NhanVatVong2VoLamHuyetChien = ParseIniSafe(Config.IniReadValue("GameServer", "Nhân Vật Vòng 2 Võ Lâm Huyết Chiến"), "Nhân Vật Vòng 2 Võ Lâm Huyết Chiến", NhanVatVong2VoLamHuyetChien);
            text = "1000";
            ThoiGianVong2VoLamHuyetChien = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Vòng 2 Võ Lâm Huyết Chiến"), "Thời Gian Vòng 2 Võ Lâm Huyết Chiến", ThoiGianVong2VoLamHuyetChien);
            NhanVatVong3VoLamHuyetChien = ParseIniSafe(Config.IniReadValue("GameServer", "Nhân Vật Vòng 3 Võ Lâm Huyết Chiến"), "Nhân Vật Vòng 3 Võ Lâm Huyết Chiến", NhanVatVong3VoLamHuyetChien);
            ThoiGianVong3VoLamHuyetChien = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Vòng 3 Võ Lâm Huyết Chiến"), "Thời Gian Vòng 3 Võ Lâm Huyết Chiến", ThoiGianVong3VoLamHuyetChien);
            try
            {
                CamTaoNhanVat.Clear();
                string text2 = Config.IniReadValue("GameServer", "Cấm Tạo Nhân Vật").Trim();
                if (text2.Length > 0)
                {
                    string[] array = text2.Split(',');
                    for (int i = 0; i < array.Length; i++)
                    {
                        if (array[i].Length > 0 && !CamTaoNhanVat.Contains(int.Parse(array[i])))
                        {
                            CamTaoNhanVat.Add(int.Parse(array[i]));
                        }
                    }
                }
                LocLoaiGoiDuLieu.Clear();
                string text3 = Config.IniReadValue("GameServer", "Lọc Loại Gói Dữ Liệu").Trim();
                if (text3.Length > 0)
                {
                    string[] array2 = text3.Split(';');
                    for (int j = 0; j < array2.Length; j++)
                    {
                        if (array2[j].Length > 0)
                        {
                            int item = int.Parse(array2[j]);
                            if (!LocLoaiGoiDuLieu.Contains(item))
                            {
                                LocLoaiGoiDuLieu.Add(item);
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "禁止创建角色/封包过滤出错");
            }
            if (随机BOSS出现时间表.Length != 0)
            {
                BOSSListTime.Clear();
                string text4 = 随机BOSS出现时间表;
                char[] separator = new char[1] { ';' };
                string[] array3 = text4.Split(separator);
                string[] array4 = array3;
                string[] array5 = array4;
                foreach (string s in array5)
                {
                    int item2 = int.Parse(s);
                    BOSSListTime.Add(item2);
                }
            }
            else
            {
                BOSSListTime.Clear();
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(100, "配置文件config.ini配置错误:" + ex.Message);
            Form1.WriteLine(100, "在设置项:" + text);
        }
        try
        {
            string text5 = ((Config.IniReadValue("GameServer", "Bản Đồ PK Bị Giới Hạn").Trim() == string.Empty) ? string.Empty : Config.IniReadValue("GameServer", "Bản Đồ PK Bị Giới Hạn").Trim());
            限制PK地图列表.Clear();
            if (text5 != string.Empty)
            {
                string text6 = text5;
                char[] separator2 = new char[1] { ';' };
                string[] array6 = text6.Split(separator2);
                string[] array7 = array6;
                string[] array8 = array7;
                foreach (string s2 in array8)
                {
                    if (!限制PK地图列表.Contains(int.Parse(s2)))
                    {
                        限制PK地图列表.Add(int.Parse(s2));
                    }
                }
            }
            string text7 = ((Config.IniReadValue("GameServer", "Bản Đồ PK Theo Thời Gian Giới Hạn").Trim() == string.Empty) ? string.Empty : Config.IniReadValue("GameServer", "Bản Đồ PK Theo Thời Gian Giới Hạn").Trim());
            限时PK地图列表.Clear();
            if (text7 != string.Empty)
            {
                string text8 = text7;
                char[] separator3 = new char[1] { ';' };
                string[] array9 = text8.Split(separator3);
                string[] array10 = array9;
                string[] array11 = array10;
                foreach (string s3 in array11)
                {
                    if (!限时PK地图列表.Contains(int.Parse(s3)))
                    {
                        限时PK地图列表.Add(int.Parse(s3));
                    }
                }
            }
            ThoiGianMoPKTrenBanDoGioiHan = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Mở PK Trên Bản Đồ Giới Hạn"), "Thời Gian Mở PK Trên Bản Đồ Giới Hạn", ThoiGianMoPKTrenBanDoGioiHan);
            工作日限时地图开PK时间 = ParseIniSafe(Config.IniReadValue("GameServer", "工作日限时地图开PK时间"), "工作日限时地图开PK时间", 工作日限时地图开PK时间);
            ThoiGianTatPKTrenBanDoGioiHan = ParseIniSafe(Config.IniReadValue("GameServer", "Thời Gian Tắt PK Trên Bản Đồ Giới Hạn"), "Thời Gian Tắt PK Trên Bản Đồ Giới Hạn", ThoiGianTatPKTrenBanDoGioiHan);
            工作日限时地图关PK时间 = ParseIniSafe(Config.IniReadValue("GameServer", "工作日限时地图关PK时间"), "工作日限时地图关PK时间", 工作日限时地图关PK时间);
            周末全天PK是否开启 = ParseIniSafe(Config.IniReadValue("GameServer", "周末全天PK是否开启"), "周末全天PK是否开启", 周末全天PK是否开启);
            string text9 = ((Config.IniReadValue("GameServer", "全天PK地图").Trim() == string.Empty) ? "1301;2001;5001" : Config.IniReadValue("GameServer", "全天PK地图").Trim());
            周末全天PK地图列表.Clear();
            if (!(text9 != string.Empty))
            {
                return;
            }
            string text10 = text9;
            char[] separator4 = new char[1] { ';' };
            string[] array12 = text10.Split(separator4);
            string[] array13 = array12;
            string[] array14 = array13;
            foreach (string s4 in array14)
            {
                if (!周末全天PK地图列表.Contains(int.Parse(s4)))
                {
                    周末全天PK地图列表.Add(int.Parse(s4));
                }
            }
        }
        catch (Exception ex2)
        {
            Form1.WriteLine(100, " 配置文件加载挂机地图表错误:" + ex2.Message);
        }
    }

    public static void 加载势力战场次()
    {
        string[] array = CaiDatTheLucChien.Split('/');
        所有势力战场次.Clear();
        string[] array2 = array;
        string[] array3 = array2;
        string[] array4 = array3;
        foreach (string text in array4)
        {
            if (text.Length > 0)
            {
                string[] array5 = text.Split(':');
                if (array5.Length > 3)
                {
                    势力战场次 势力战场次2 = new 势力战场次
                    {
                        开启时间 = int.Parse(array5[0]),
                        最小转职 = int.Parse(array5[1]),
                        最大转职 = int.Parse(array5[2]),
                        势力战类型 = int.Parse(array5[3])
                    };
                    所有势力战场次.TryAdd(势力战场次2.开启时间, 势力战场次2);
                }
            }
        }
    }

    public static void 加载势力战踢人设置()
    {
        string[] array = CaiDatDaNguoiTLC.Split('/');
        势力战踢人方案.Clear();
        string[] array2 = array;
        string[] array3 = array2;
        string[] array4 = array3;
        foreach (string text in array4)
        {
            if (text.Length > 0)
            {
                string[] array5 = text.Split(':');
                if (array5.Length > 1)
                {
                    KeyValuePair<int, int> item = new KeyValuePair<int, int>(int.Parse(array5[0]), int.Parse(array5[1]));
                    势力战踢人方案.Add(item);
                }
            }
        }
    }

    public static bool 检查数据库配置()
    {
        using (SqlConnection sqlConnection = new SqlConnection(DBA.getstrConnection("rxjhaccount")))
        {
            try
            {
                sqlConnection.Open();
            }
            catch
            {
                Form1.WriteLine(1, "数据库账号库配置错误，无法连接");
                return false;
            }
            finally
            {
                sqlConnection.Close();
            }
        }
        using (SqlConnection sqlConnection2 = new SqlConnection(DBA.getstrConnection("GameServer")))
        {
            try
            {
                sqlConnection2.Open();
            }
            catch
            {
                Form1.WriteLine(1, "数据库角色库配置错误，无法连接");
                return false;
            }
            finally
            {
                sqlConnection2.Close();
            }
        }
        using (SqlConnection sqlConnection3 = new SqlConnection(DBA.getstrConnection("PublicDb")))
        {
            try
            {
                sqlConnection3.Open();
            }
            catch
            {
                Form1.WriteLine(1, "数据库设置库配置错误，无法连接");
                return false;
            }
            finally
            {
                sqlConnection3.Close();
            }
        }
        using (SqlConnection sqlConnection4 = new SqlConnection(DBA.getstrConnection("WebDb")))
        {
            try
            {
                sqlConnection4.Open();
            }
            catch
            {
                Form1.WriteLine(1, "数据库网站库配置错误，无法连接");
                return false;
            }
            finally
            {
                sqlConnection4.Close();
            }
        }
        using (SqlConnection sqlConnection5 = new SqlConnection(DBA.getstrConnection("BBG")))
        {
            try
            {
                sqlConnection5.Open();
            }
            catch
            {
                Form1.WriteLine(1, "数据库百宝阁配置错误，无法连接");
                return false;
            }
            finally
            {
                sqlConnection5.Close();
            }
        }
        using (SqlConnection sqlConnection6 = new SqlConnection(DBA.getstrConnection("GameLog")))
        {
            try
            {
                sqlConnection6.Open();
            }
            catch
            {
                Form1.WriteLine(1, "数据库Gamelog配置错误，无法连接");
                return false;
            }
            finally
            {
                sqlConnection6.Close();
            }
        }
        return true;
    }

    public void SetConfig2()
    {
        Db.TryAdd("rxjhaccount", new DbClass
        {
            ServerDb = "rxjhaccount",
            SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("rxjhaccount", "Server").Trim(), Config.IniReadValue("rxjhaccount", "UserName").Trim(), Config.IniReadValue("rxjhaccount", "PassWord").Trim(), Config.IniReadValue("rxjhaccount", "DataName").Trim())
        });
        Db.TryAdd("GameServer", new DbClass
        {
            ServerDb = "GameServer",
            SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("GameServer", "Server").Trim(), Config.IniReadValue("GameServer", "UserName").Trim(), Config.IniReadValue("GameServer", "PassWord").Trim(), Config.IniReadValue("GameServer", "DataName").Trim())
        });
        Db.TryAdd("PublicDb", new DbClass
        {
            ServerDb = "PublicDb",
            SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("PublicDb", "Server").Trim(), Config.IniReadValue("PublicDb", "UserName").Trim(), Config.IniReadValue("PublicDb", "PassWord").Trim(), Config.IniReadValue("PublicDb", "DataName").Trim())
        });
        Db.TryAdd("WebDb", new DbClass
        {
            ServerDb = "WebDb",
            SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("WebDb", "Server").Trim(), Config.IniReadValue("WebDb", "UserName").Trim(), Config.IniReadValue("WebDb", "PassWord").Trim(), Config.IniReadValue("WebDb", "DataName").Trim())
        });
        Db.TryAdd("BBG", new DbClass
        {
            ServerDb = "BBG",
            SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("BBG", "Server").Trim(), Config.IniReadValue("BBG", "UserName").Trim(), Config.IniReadValue("BBG", "PassWord").Trim(), Config.IniReadValue("BBG", "DataName").Trim())
        });
        Db.TryAdd("GameLog", new DbClass
        {
            ServerDb = "GameLog",
            SqlConnect = string.Format("Data Source={0};uid={1};pwd={2};database={3};Packet Size=4096;Pooling=true;Max Pool Size=512;Min Pool Size=1", Config.IniReadValue("GameLog", "Server").Trim(), Config.IniReadValue("GameLog", "UserName").Trim(), Config.IniReadValue("GameLog", "PassWord").Trim(), Config.IniReadValue("GameLog", "DataName").Trim())
        });
        百宝阁数据库连接信息 = new SqlConnectInfo
        {
            ServerAddress = Config.IniReadValue("BBG", "Server").Trim(),
            UserId = Config.IniReadValue("BBG", "UserName").Trim(),
            PassWord = Config.IniReadValue("BBG", "PassWord").Trim(),
            DatabaseName = Config.IniReadValue("BBG", "DataName").Trim()
        };
    }

    public void SetWxLever()
    {
        string sqlCommand = "SELECT * FROM TBL_武勋加成";
        DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
        if (dBToDataTable != null)
        {
            if (dBToDataTable.Rows.Count == 0)
            {
                Form1.WriteLine(2, "加载武勋列表出错----没有武勋数据");
            }
            else
            {
                Wxlever.Clear();
                for (int i = 0; i < dBToDataTable.Rows.Count; i++)
                {
                    武勋加成类 value = new 武勋加成类
                    {
                        武勋气功防御 = double.Parse(dBToDataTable.Rows[i]["FLD_武勋气功防御"].ToString()),
                        武勋点 = double.Parse(dBToDataTable.Rows[i]["FLD_武勋点数"].ToString()),
                        增加攻击 = (int)dBToDataTable.Rows[i]["FLD_攻击"],
                        增加防御 = (int)dBToDataTable.Rows[i]["FLD_防御"],
                        增加HP = (int)dBToDataTable.Rows[i]["FLD_血量"],
                        增加MP = (int)dBToDataTable.Rows[i]["FLD_蓝量"],
                        增加气功 = (int)dBToDataTable.Rows[i]["FLD_所有气功增加"],
                        增加阶段 = (int)dBToDataTable.Rows[i]["FLD_武勋阶段"]
                    };
                    Wxlever.TryAdd((int)dBToDataTable.Rows[i]["ID"], value);
                }
            }
            dBToDataTable.Dispose();
        }
        Form1.WriteLine(2, "加载武勋阶段表完成");
    }

    public void Set安全区()
    {
        对练区.Add(new 坐标Class
        {
            Rxjh_name = "对练区",
            Rxjh_Map = 2301,
            Rxjh_X = 120f,
            Rxjh_Y = 0f,
            Rxjh_Z = 15f
        });
        势力战区域.Add(new 坐标Class
        {
            Rxjh_name = "势力战区域",
            Rxjh_Map = 801,
            Rxjh_X = 0f,
            Rxjh_Y = 0f,
            Rxjh_Z = 15f
        });
        仙魔大战区域.Add(new 坐标Class
        {
            Rxjh_name = "仙魔大战区域",
            Rxjh_Map = 41001,
            Rxjh_X = 0f,
            Rxjh_Y = 0f,
            Rxjh_Z = 15f
        });
        攻城战区域.Add(new 坐标Class
        {
            Rxjh_name = "攻城战区域",
            Rxjh_Map = 42001,
            Rxjh_X = 0f,
            Rxjh_Y = 0f,
            Rxjh_Z = 15f
        });
        帮战区.Add(new 坐标Class
        {
            Rxjh_name = "帮战区",
            Rxjh_Map = 7301,
            Rxjh_X = 0f,
            Rxjh_Y = 0f,
            Rxjh_Z = 15f
        });
    }

    public void SetJianc()
    {
        if (查非法物品 != 2)
        {
            return;
        }
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 装备检测", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count != 0)
        {
            装备检测list.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                装备检测list.TryAdd((int)dBToDataTable.Rows[i]["物品类型"], new 装备检测类
                {
                    物品最高攻击值 = (int)dBToDataTable.Rows[i]["物品最高攻击值"],
                    物品最高防御值 = (int)dBToDataTable.Rows[i]["物品最高防御值"],
                    物品最高生命值 = (int)dBToDataTable.Rows[i]["物品最高生命值"],
                    物品最高内功值 = (int)dBToDataTable.Rows[i]["物品最高内功值"],
                    物品最高命中值 = (int)dBToDataTable.Rows[i]["物品最高命中值"],
                    物品最高回避值 = (int)dBToDataTable.Rows[i]["物品最高回避值"],
                    物品最高武功值 = (int)dBToDataTable.Rows[i]["物品最高武功值"],
                    物品最高气功值 = (int)dBToDataTable.Rows[i]["物品最高气功值"],
                    物品最高附魂值 = (int)dBToDataTable.Rows[i]["物品最高附魂值"]
                });
            }
            Form1.WriteLine(2, "加载装备检测数据完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void 安全地图区域()
    {
        string sqlCommand = "SELECT * FROM TBL_安全区";
        DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载安全区出错----没有数据");
        }
        else
        {
            地图安全区.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                安全区Class 安全区Class2 = new 安全区Class
                {
                    地图编号 = (int)dBToDataTable.Rows[i]["地图编号"],
                    FLD_X = float.Parse(dBToDataTable.Rows[i]["FLD_X"].ToString()),
                    FLD_Y = float.Parse(dBToDataTable.Rows[i]["FLD_Y"].ToString()),
                    坐标_X = float.Parse(dBToDataTable.Rows[i]["坐标_X"].ToString()),
                    坐标_Y = float.Parse(dBToDataTable.Rows[i]["坐标_Y"].ToString())
                };
                地图安全区.TryAdd(安全区Class2.地图编号, 安全区Class2);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_安全区 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void 加载物品回收()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 物品回收", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(1, "加载物品回收出错----没有物品回收数据");
        }
        else
        {
            物品回收数据.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                物品回收类 value = new 物品回收类
                {
                    需要物品 = dBToDataTable.Rows[i]["需要物品"].ToString(),
                    元宝 = (int)dBToDataTable.Rows[i]["元宝"],
                    钻石 = (int)dBToDataTable.Rows[i]["钻石"],
                    累充 = (int)dBToDataTable.Rows[i]["累充"]
                };
                物品回收数据.TryAdd(i, value);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ 物品回收 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public static void 删除指定地图指定类型怪物(int 参数地图ID, int 参数怪物系统编号)
    {
        try
        {
            List<NpcClass> list = new List<NpcClass>();
            foreach (NpcClass value in MapClass.GetnpcTemplate(参数地图ID).Values)
            {
                if (value.FLD_PID == 参数怪物系统编号 || value.FLD_BOSS == 1)
                {
                    list.Add(value);
                }
            }
            if (list == null)
            {
                return;
            }
            foreach (NpcClass item in list)
            {
                item.发送怪物一次性死亡数据();
            }
            list.Clear();
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "删除怪 [" + 参数怪物系统编号 + "]出错：" + ex);
        }
    }

    public void 加载装备洗髓()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM TBL_装备洗髓", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(1, "加载装备洗髓出错----没有装备洗髓数据");
        }
        else
        {
            装备洗髓系统.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                EquipmentAttributeRerollRule value = new EquipmentAttributeRerollRule
                {
                    EquipmentId = (int)dBToDataTable.Rows[i]["装备ID"],
                    Type = (int)dBToDataTable.Rows[i]["类型"],
                    Attribute1Min = (int)dBToDataTable.Rows[i]["属性一最小"],
                    Attribute1Max = (int)dBToDataTable.Rows[i]["属性一最大"],
                    Attribute2Min = (int)dBToDataTable.Rows[i]["属性二最小"],
                    Attribute2Max = (int)dBToDataTable.Rows[i]["属性二最大"],
                    Attribute3Min = (int)dBToDataTable.Rows[i]["属性三最小"],
                    Attribute3Max = (int)dBToDataTable.Rows[i]["属性三最大"],
                    Attribute4Min = (int)dBToDataTable.Rows[i]["属性四最小"],
                    Attribute4Max = (int)dBToDataTable.Rows[i]["属性四最大"],
                    Mode = (int)dBToDataTable.Rows[i]["模式"]
                };
                装备洗髓系统.TryAdd(i, value);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_装备洗髓 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void 加载装备首爆()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 装备首爆", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(1, "加载装备首爆出错----没有装备首爆数据");
        }
        else
        {
            装备首爆.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                FirstDropRewardRecord value = new FirstDropRewardRecord
                {
                    ItemId = (int)dBToDataTable.Rows[i]["物品ID"],
                    ItemAttribute = (int)dBToDataTable.Rows[i]["物品属性"],
                    Reward1 = (int)dBToDataTable.Rows[i]["奖励一"],
                    Reward2 = (int)dBToDataTable.Rows[i]["奖励二"],
                    Reward3 = (int)dBToDataTable.Rows[i]["奖励三"],
                    Reward4 = (int)dBToDataTable.Rows[i]["奖励四"],
                    Reward5 = (int)dBToDataTable.Rows[i]["奖励五"]
                };
                装备首爆.TryAdd(i, value);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ 装备首爆 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void 加载英雄职业武器()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM TBL_英雄职业武器", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(1, "加载英雄职业武器出错----没有英雄职业武器");
        }
        else
        {
            英雄职业武器系统.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                HeroClassWeaponRule value = new HeroClassWeaponRule
                {
                    EquipmentId = (int)dBToDataTable.Rows[i]["装备ID"],
                    Job = (int)dBToDataTable.Rows[i]["职业"],
                    JobStage = (int)dBToDataTable.Rows[i]["几转"]
                };
                英雄职业武器系统.TryAdd(i, value);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_英雄职业武器 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void SetLjcz()
    {
        string sqlCommand = "SELECT * FROM 累充系统";
        DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "BBG");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载累充系统完成----没有数据");
        }
        else
        {
            累充数据.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                累充系统 item = new 累充系统
                {
                    FLD_累充金额 = (int)dBToDataTable.Rows[i]["FLD_累充金额"],
                    FLD_PID = (int)dBToDataTable.Rows[i]["FLD_PID"],
						FLD_NAME = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                    FLD_NUMBER = (int)dBToDataTable.Rows[i]["FLD_NUMBER"],
                    FLD_MAGIC0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"],
                    FLD_MAGIC1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"],
                    FLD_MAGIC2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"],
                    FLD_MAGIC3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"],
                    FLD_MAGIC4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"],
                    是否绑定 = (int)dBToDataTable.Rows[i]["是否绑定"],
                    是否披风 = (int)dBToDataTable.Rows[i]["是否披风"],
                    FLD_DES = dBToDataTable.Rows[i]["FLD_DES"].ToString(),
                    使用天数 = (int)dBToDataTable.Rows[i]["使用天数"]
                };
                累充数据.Add(item);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ 累充系统 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void 加载累计充值称号()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 累计充值称号", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(1, "加载累计充值称号出错----没有累计充值礼包");
        }
        else
        {
            累计充值称号.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                CumulativeRechargeRewardTier value = new CumulativeRechargeRewardTier
                {
                    MinimumRecharge = (int)dBToDataTable.Rows[i]["累计最小"],
                    MaximumRecharge = (int)dBToDataTable.Rows[i]["累计最大"],
                    RewardPackageId = (int)dBToDataTable.Rows[i]["礼包编号"],
                    Tier = (int)dBToDataTable.Rows[i]["档次"],
                    Attack = (int)dBToDataTable.Rows[i]["攻击"],
                    Defense = (int)dBToDataTable.Rows[i]["防御"],
                    Health = (int)dBToDataTable.Rows[i]["血量"],
                    LoginMessage = dBToDataTable.Rows[i]["上线提示"].ToString(),
                    MessageColor = (int)dBToDataTable.Rows[i]["上线提示颜色"],
                    CustomPrefix = dBToDataTable.Rows[i]["自定开头内容"].ToString(),
                    CombatPower = (int)dBToDataTable.Rows[i]["对人战斗力"]
                };
                累计充值称号.TryAdd(i, value);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ 累计充值称号 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set冲关地图()
    {
        try
        {
            冲关地图list.Clear();
            string[] array = 冲关地图.Split(';');
            if (array.Length > 1)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    string[] array2 = array[i].Split(',');
                    if (array2.Length > 1 && !冲关地图list.ContainsKey(array2[0]))
                    {
                        冲关地图类 冲关地图类2 = new 冲关地图类
                        {
                            地图名 = array2[0],
                            ItmeID = int.Parse(array2[1])
                        };
                        冲关地图list.TryAdd(冲关地图类2.地图名, 冲关地图类2);
                    }
                }
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ Vượt Ải ] hoàn tất : ");
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "加载冲关地图出错---" + ex.Message);
        }
    }

    public void SetQG()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_SKILL", "PublicDb");
        if (dBToDataTable != null)
        {
            if (dBToDataTable.Rows.Count != 0)
            {
                气功加成.Clear();
                for (int i = 0; i < dBToDataTable.Rows.Count; i++)
                {
                    气功加成.TryAdd(i, new 气功加成属性
                    {
                        FLD_PID = (int)dBToDataTable.Rows[i]["FLD_PID"],
                        FLD_INDEX = (int)dBToDataTable.Rows[i]["FLD_INDEX"],
                        FLD_JOB = (int)dBToDataTable.Rows[i]["FLD_JOB"],
					FLD_NAME = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
					FLD_DISPLAY_NAME = GetLocalizedText("PublicDB", "TBL_XWWL_SKILL", dBToDataTable.Rows[i]["FLD_PID"].ToString() + ":" + dBToDataTable.Rows[i]["FLD_INDEX"].ToString() + ":" + dBToDataTable.Rows[i]["FLD_JOB"].ToString(), "FLD_NAME", dBToDataTable.Rows[i]["FLD_NAME"].ToString()),
                        FLD_每点加成比率值1 = (double)dBToDataTable.Rows[i]["FLD_每点加成比率值1"],
                        FLD_每点加成比率值2 = (double)dBToDataTable.Rows[i]["FLD_每点加成比率值2"]
                    });
                }
                Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_SKILL ] hoàn tất : " + dBToDataTable.Rows.Count);
            }
            dBToDataTable.Dispose();
        }
        普通气功ID.Clear();
        for (int j = 0; j < 12; j++)
        {
            for (int k = 1; k < 14; k++)
            {
                普通气功ID.Add(得到气功ID(j, k));
            }
			// V25 job 14 has real TBL_XWWL_SKILL rows (PID/index 0..11).
			// The legacy loop stopped at job 13, so global qigong validation could
			// reject a valid job-14 skill even though it was loaded from the DB.
			普通气功ID.Add(得到气功ID(j, 14));
        }
        普通气功ID.Sort();
    }

    public void SetKill()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  XWWL_kill", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载过滤出错----没有过滤数据");
        }
        else
        {
            Kill.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                Kill.Add(new KillClass
                {
                    Txt = dBToDataTable.Rows[i]["txt"].ToString(),
                    Sffh = (int)dBToDataTable.Rows[i]["sffh"]
                });
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ XWWL_kill ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set等级奖励()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  等级奖励", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载等级奖励出错----没有等级奖励数据");
        }
        else
        {
            等级奖励.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                等级奖励.TryAdd(i, new LevelRewardTier
                {
                    Level = (int)dBToDataTable.Rows[i]["级别"],
                    MartialHonor = (int)dBToDataTable.Rows[i]["武勋"],
                    Ingot = (int)dBToDataTable.Rows[i]["元宝"],
                    EquipmentSetId = (int)dBToDataTable.Rows[i]["套装ID"],
                    Money = dBToDataTable.Rows[i]["金钱"].ToString(),
                    SingleItem = dBToDataTable.Rows[i]["单件物品"].ToString(),
                    Tier = (int)dBToDataTable.Rows[i]["档次"]
                });
            }
            Form1.WriteLine(2, "加载等级奖励数据完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set假人等级奖励()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  假人等级奖励", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载假人等级奖励出错----没有假人等级奖励数据");
        }
        else
        {
            假人等级奖励.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                假人等级奖励.TryAdd(i, new BotLevelRewardTier
                {
                    Level = (int)dBToDataTable.Rows[i]["级别"],
                    MartialHonor = (int)dBToDataTable.Rows[i]["武勋"],
                    Ingot = (int)dBToDataTable.Rows[i]["元宝"],
                    EquipmentSetId = (int)dBToDataTable.Rows[i]["套装ID"],
                    Money = dBToDataTable.Rows[i]["金钱"].ToString(),
                    SingleItem = dBToDataTable.Rows[i]["单件物品"].ToString(),
                    Tier = (int)dBToDataTable.Rows[i]["档次"]
                });
            }
            Form1.WriteLine(2, "加载假人等级奖励数据完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set比武泡点奖励()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  比武泡点奖励", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载比武泡点奖励出错----没有比武泡点奖励数据");
        }
        else
        {
            比武泡点奖励.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                比武泡点奖励.TryAdd(i, new ArenaPointRewardTier
                {
                    Ranking = (int)dBToDataTable.Rows[i]["排名"],
                    Placement = (int)dBToDataTable.Rows[i]["名次"],
                    MartialHonor = (int)dBToDataTable.Rows[i]["武勋"],
                    Ingot = (int)dBToDataTable.Rows[i]["元宝"],
                    Diamond = (int)dBToDataTable.Rows[i]["钻石"],
                    EquipmentSetId = (int)dBToDataTable.Rows[i]["套装ID"],
                    Money = dBToDataTable.Rows[i]["金钱"].ToString(),
                    SingleItem = dBToDataTable.Rows[i]["单件物品"].ToString()
                });
            }
            Form1.WriteLine(2, "加载比武泡点奖励数据完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set大乱斗奖励()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  大乱斗奖励", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载大乱斗奖励出错----没有大乱斗奖励数据");
        }
        else
        {
            大乱斗奖励.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                大乱斗奖励.TryAdd(i, new BattleRoyaleRewardTier
                {
                    Ranking = (int)dBToDataTable.Rows[i]["排名"],
                    Placement = (int)dBToDataTable.Rows[i]["名次"],
                    MartialHonor = (int)dBToDataTable.Rows[i]["武勋"],
                    Ingot = (int)dBToDataTable.Rows[i]["元宝"],
                    Diamond = (int)dBToDataTable.Rows[i]["钻石"],
                    EquipmentSetId = (int)dBToDataTable.Rows[i]["套装ID"],
                    Money = dBToDataTable.Rows[i]["金钱"].ToString(),
                    SingleItem = dBToDataTable.Rows[i]["单件物品"].ToString()
                });
            }
            Form1.WriteLine(2, "加载大乱斗奖励数据完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set石头属性()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_STONE", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载石头属性出错----没有石头数据");
        }
        else
        {
            石头属性调整.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                石头属性调整类 石头属性调整类2 = new 石头属性调整类();
                石头属性调整类2.类型 = (int)dBToDataTable.Rows[i]["FLD_TYPE"];
                石头属性调整类2.数量 = (int)dBToDataTable.Rows[i]["FLD_VALUE"];
                石头属性调整类2.加减 = (int)dBToDataTable.Rows[i]["FLD_增减"];
                石头属性调整.TryAdd(i, 石头属性调整类2);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_STONE ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void 加载职业系数()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM TBL_XWWL_职业参数", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(1, "加载职业系数出错----没有职业系数数据");
        }
        else
        {
            职业系数数据.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                职业系数类 value = new 职业系数类
                {
                    ID = (int)dBToDataTable.Rows[i]["id"],
                    FLD_职业 = (int)dBToDataTable.Rows[i]["FLD_职业"],
                    FLD_几转 = (int)dBToDataTable.Rows[i]["FLD_几转"],
                    物理对怪伤害 = (double)dBToDataTable.Rows[i]["物理对怪伤害"],
                    物理对人伤害 = (double)dBToDataTable.Rows[i]["物理对人伤害"],
                    技能对怪伤害 = (double)dBToDataTable.Rows[i]["技能对怪伤害"],
                    技能对人伤害 = (double)dBToDataTable.Rows[i]["技能对人伤害"]
                };
                职业系数数据.TryAdd(i, value);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_职业参数 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set道具组合()
    {
        try
        {
            DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 道具组合 ORDER BY 物品ID", "PublicDb");
            if (dBToDataTable == null)
            {
                return;
            }
            if (dBToDataTable.Rows.Count == 0)
            {
                Form1.WriteLine(1, "加载道具组合完成----没有道具组合数据");
                return;
            }
            所有可组合道具.Clear();
            Daoj.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                int nPCID = int.Parse(dBToDataTable.Rows[i]["FLD_NID"].ToString());
                int num = (int)dBToDataTable.Rows[i]["物品ID"];
                string text = dBToDataTable.Rows[i]["物品名"].ToString();
                string wp = dBToDataTable.Rows[i]["需要物品"].ToString();
                if (!所有可组合道具.ContainsKey(num))
                {
                    ItemCombinationRule itemCombinationRule = new ItemCombinationRule(nPCID, num, wp);
                    所有可组合道具.Add(itemCombinationRule.ItemId, itemCombinationRule);
                }
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ 道具组合 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "加载道具组合出错:" + ex.ToString());
        }
    }

    public void 强化概率参数()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_强化参数", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载强化参数出错----没有数据");
        }
        else
        {
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                强化概率((int)dBToDataTable.Rows[i]["FLD_强化数"], (double)dBToDataTable.Rows[i]["FLD_首饰加工"], (double)dBToDataTable.Rows[i]["FLD_属性阶段"], (double)dBToDataTable.Rows[i]["FLD_水晶属性阶段"], (double)dBToDataTable.Rows[i]["FLD_NPC强化"], (double)dBToDataTable.Rows[i]["FLD_至尊符强化"], (double)dBToDataTable.Rows[i]["FLD_灵宠强化"], (double)dBToDataTable.Rows[i]["FLD_披风强化"]);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_强化参数 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void 强化概率(int 强化数, double 首饰加工, double 属性阶段, double 水晶属性阶段, double NPC强化, double 至尊符强化, double 灵宠强化, double 披风强化)
    {
        try
        {
            switch (强化数)
            {
                case 1:
                    首饰加工一成功率 = 首饰加工;
                    属性阶段一合成率 = 属性阶段;
                    水晶属性阶段一合成率 = 水晶属性阶段;
                    强化一合成率 = NPC强化;
                    水晶取玉符强1 = 至尊符强化;
                    灵宠强化一阶段概率 = 灵宠强化;
                    披风强化一阶段概率 = 披风强化;
                    break;
                case 2:
                    首饰加工二成功率 = 首饰加工;
                    属性阶段二合成率 = 属性阶段;
                    水晶属性阶段二合成率 = 水晶属性阶段;
                    强化二合成率 = NPC强化;
                    水晶取玉符强2 = 至尊符强化;
                    灵宠强化二阶段概率 = 灵宠强化;
                    披风强化二阶段概率 = 披风强化;
                    break;
                case 3:
                    首饰加工三成功率 = 首饰加工;
                    属性阶段三合成率 = 属性阶段;
                    水晶属性阶段三合成率 = 水晶属性阶段;
                    强化三合成率 = NPC强化;
                    水晶取玉符强3 = 至尊符强化;
                    灵宠强化三阶段概率 = 灵宠强化;
                    披风强化三阶段概率 = 披风强化;
                    break;
                case 4:
                    首饰加工四成功率 = 首饰加工;
                    属性阶段四合成率 = 属性阶段;
                    水晶属性阶段四合成率 = 水晶属性阶段;
                    强化四合成率 = NPC强化;
                    水晶取玉符强4 = 至尊符强化;
                    灵宠强化四阶段概率 = 灵宠强化;
                    披风强化四阶段概率 = 披风强化;
                    break;
                case 5:
                    首饰加工五成功率 = 首饰加工;
                    属性阶段五合成率 = 属性阶段;
                    水晶属性阶段五合成率 = 水晶属性阶段;
                    强化五合成率 = NPC强化;
                    水晶取玉符强5 = 至尊符强化;
                    灵宠强化五阶段概率 = 灵宠强化;
                    披风强化五阶段概率 = 披风强化;
                    break;
                case 6:
                    首饰加工六成功率 = 首饰加工;
                    属性阶段六合成率 = 属性阶段;
                    水晶属性阶段六合成率 = 水晶属性阶段;
                    强化六合成率 = NPC强化;
                    水晶取玉符强6 = 至尊符强化;
                    灵宠强化六阶段概率 = 灵宠强化;
                    披风强化六阶段概率 = 披风强化;
                    break;
                case 7:
                    首饰加工七成功率 = 首饰加工;
                    属性阶段七合成率 = 属性阶段;
                    水晶属性阶段七合成率 = 水晶属性阶段;
                    强化七合成率 = NPC强化;
                    水晶取玉符强7 = 至尊符强化;
                    灵宠强化七阶段概率 = 灵宠强化;
                    披风强化七阶段概率 = 披风强化;
                    break;
                case 8:
                    首饰加工八成功率 = 首饰加工;
                    属性阶段八合成率 = 属性阶段;
                    水晶属性阶段八合成率 = 水晶属性阶段;
                    强化八合成率 = NPC强化;
                    水晶取玉符强8 = 至尊符强化;
                    灵宠强化八阶段概率 = 灵宠强化;
                    披风强化八阶段概率 = 披风强化;
                    break;
                case 9:
                    首饰加工九成功率 = 首饰加工;
                    属性阶段九合成率 = 属性阶段;
                    水晶属性阶段九合成率 = 水晶属性阶段;
                    强化九合成率 = NPC强化;
                    水晶取玉符强9 = 至尊符强化;
                    灵宠强化九阶段概率 = 灵宠强化;
                    披风强化九阶段概率 = 披风强化;
                    break;
                case 10:
                    首饰加工十成功率 = 首饰加工;
                    属性阶段十合成率 = 属性阶段;
                    水晶属性阶段十合成率 = 水晶属性阶段;
                    强化十合成率 = NPC强化;
                    水晶取玉符强10 = 至尊符强化;
                    灵宠强化十阶段概率 = 灵宠强化;
                    披风强化十阶段概率 = 披风强化;
                    break;
                case 11:
                    强化十一合成率 = NPC强化;
                    至尊取玉符强11 = 至尊符强化;
                    灵宠强化十一阶段概率 = 灵宠强化;
                    披风强化十一阶段概率 = 披风强化;
                    break;
                case 12:
                    强化十二合成率 = NPC强化;
                    至尊取玉符强12 = 至尊符强化;
                    灵宠强化十二阶段概率 = 灵宠强化;
                    披风强化十二阶段概率 = 披风强化;
                    break;
                case 13:
                    强化十三合成率 = NPC强化;
                    至尊取玉符强13 = 至尊符强化;
                    灵宠强化十三阶段概率 = 灵宠强化;
                    披风强化十三阶段概率 = 披风强化;
                    break;
                case 14:
                    强化十四合成率 = NPC强化;
                    至尊取玉符强14 = 至尊符强化;
                    灵宠强化十四阶段概率 = 灵宠强化;
                    披风强化十四阶段概率 = 披风强化;
                    break;
                case 15:
                    强化十五合成率 = NPC强化;
                    至尊取玉符强15 = 至尊符强化;
                    灵宠强化十五阶段概率 = 灵宠强化;
                    披风强化十五阶段概率 = 披风强化;
                    break;
            }
        }
        catch
        {
            Form1.WriteLine(2, "设置强化参数出错");
        }
    }

    public static bool 检查物品是否被锁定(int int_0)
    {
        string[] array = KhoaVatPhamKyGui.Split(',');
        int num = 0;
        while (true)
        {
            if (num < array.Length)
            {
                if (array[num] == int_0.ToString())
                {
                    break;
                }
                num++;
                continue;
            }
            return false;
        }
        return true;
    }

    public void Set物品兑换()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  物品兑换", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载物品兑换出错----没有物品兑换数据");
        }
        else
        {
            物品兑换.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                物品兑换.TryAdd(i, new 物品兑换类
                {
                    需要物品 = dBToDataTable.Rows[i]["需要物品"].ToString(),
                    武勋 = (int)dBToDataTable.Rows[i]["武勋"],
                    元宝 = (int)dBToDataTable.Rows[i]["元宝"],
                    积分 = (int)dBToDataTable.Rows[i]["积分"],
                    套装 = (int)dBToDataTable.Rows[i]["套装ID"],
                    金钱 = dBToDataTable.Rows[i]["金钱"].ToString(),
                    命令 = dBToDataTable.Rows[i]["命令"].ToString(),
                    增加 = (int)dBToDataTable.Rows[i]["增加"],
                    颜色 = (int)dBToDataTable.Rows[i]["颜色"],
                    单件物品 = dBToDataTable.Rows[i]["单件物品"].ToString(),
                    系统公告 = dBToDataTable.Rows[i]["系统公告"].ToString()
                });
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ 物品兑换 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set神器兑换()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  神器兑换", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载神器兑换出错----没有神器兑换数据");
        }
        else
        {
            神器兑换.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                神器兑换.TryAdd(i, new 神器兑换类
                {
                    ID = (int)dBToDataTable.Rows[i]["ID"],
                    需要物品 = dBToDataTable.Rows[i]["需要物品"].ToString(),
                    需要武勋 = (int)dBToDataTable.Rows[i]["需要武勋"],
                    需要元宝 = (int)dBToDataTable.Rows[i]["需要元宝"],
                    需要钻石 = (int)dBToDataTable.Rows[i]["需要钻石"],
                    需要武皇币 = (int)dBToDataTable.Rows[i]["需要武皇币"],
                    获得物品 = dBToDataTable.Rows[i]["获得物品"].ToString(),
                    是否开启 = (int)dBToDataTable.Rows[i]["是否开启"],
                    系统公告 = dBToDataTable.Rows[i]["系统公告"].ToString(),
                    颜色 = (int)dBToDataTable.Rows[i]["颜色"],
                    需要充值点 = (int)dBToDataTable.Rows[i]["需要充值点"]
                });
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ 神器兑换 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set公告()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_Gg", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载公告出错----没有公告数据");
        }
        else
        {
            公告.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                公告.TryAdd(i, new 公告类
                {
                    msg = dBToDataTable.Rows[i]["txt"].ToString(),
                    type = (int)dBToDataTable.Rows[i]["type"]
                });
            }
            Form1.WriteLine(2, "加载公告数据完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set任务数据新()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM TBL_XWWL_MISSION WHERE FLD_ON = 1", "PublicDb");
        int rwpid = 0;
        try
        {
            if (dBToDataTable == null)
            {
                return;
            }
            if (dBToDataTable.Rows.Count == 0)
            {
                Form1.WriteLine(2, "加载任务数据新出错----没有任务传书数据");
            }
            else
            {
                任务list.Clear();
                for (int i = 0; i < dBToDataTable.Rows.Count; i++)
                {
                    QuestDefinition 任务类2 = new QuestDefinition();
                    任务类2.QuestId = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    rwpid = 任务类2.QuestId;
                    任务类2.QuestName = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                    任务类2.RequiredLevel = (int)dBToDataTable.Rows[i]["FLD_LEVEL"];
                    任务类2.AlignmentRequirement = (int)dBToDataTable.Rows[i]["FLD_ZX"];
                    任务类2.JobId = (int)dBToDataTable.Rows[i]["FLD_JOB"];
                    任务类2.NpcId = (int)dBToDataTable.Rows[i]["FLD_NPCID"];
                    任务类2.NpcName = dBToDataTable.Rows[i]["FLD_NPCNAME"].ToString();
                    任务类2.NpcCoordinates.地图ID = (int)dBToDataTable.Rows[i]["FLD_MAP"];
                    任务类2.NpcCoordinates.坐标X = (int)dBToDataTable.Rows[i]["FLD_X"];
                    任务类2.NpcCoordinates.坐标Y = (int)dBToDataTable.Rows[i]["FLD_Y"];
                    任务类2.QuestSwitch = (int)dBToDataTable.Rows[i]["FLD_ON"];
                    任务类2.QuestType = (int)dBToDataTable.Rows[i]["FLD_TYPE"];
                    int num = (int)dBToDataTable.Rows[i]["FLD_ZHMR"];
                    任务类2.IsAccountDaily = ((num != 0) ? true : false);
                    任务类2.RequiredStatusItemId = (int)dBToDataTable.Rows[i]["FLD_ZJPID"];
                    任务类2.RequiredItemId = (int)dBToDataTable.Rows[i]["FLD_WPPID"];
                    任务类2.RequiredItemQuantity = (int)dBToDataTable.Rows[i]["FLD_WPSL"];
                    int num2 = (int)dBToDataTable.Rows[i]["FLD_ZDHD"];
                    任务类2.IsPartyRewardEnabled = ((num2 != 0) ? true : false);
                    DataTable dataTable = RxjhClass.得到自定义任务阶段(rwpid);
                    if (dataTable != null)
                    {
                        for (int j = 0; j < dataTable.Rows.Count; j++)
                        {
                            QuestStage questStage = new QuestStage();
                            questStage.StageId = (int)dataTable.Rows[j]["任务阶段ID"];
                            questStage.NpcId = (int)dataTable.Rows[j]["NpcID"];
                            string text = dataTable.Rows[j]["FLD_NEED_ITEM"].ToString();
                            if (text.Length > 0)
                            {
                                string[] array = text.Split(';');
                                string[] array2 = array;
                                string[] array3 = array2;
                                string[] array4 = array3;
                                string[] array5 = array4;
                                foreach (string text2 in array5)
                                {
                                    QuestRequiredItem questRequiredItem = new QuestRequiredItem();
                                    string[] array6 = text2.Split(',');
                                    questRequiredItem.ItemId = int.Parse(array6[0]);
                                    questRequiredItem.ItemQuantity = int.Parse(array6[1]);
                                    questRequiredItem.NpcPid = int.Parse(array6[2]);
                                    questRequiredItem.Difficulty = int.Parse(array6[3]);
                                    questStage.RequiredItems.Add(questRequiredItem);
                                }
                            }
                            string text3 = dataTable.Rows[j]["FLD_GET_ITEM"].ToString();
                            if (text3.Length > 0)
                            {
                                string[] array7 = text3.Split(';');
                                string[] array8 = array7;
                                string[] array9 = array8;
                                string[] array10 = array9;
                                string[] array11 = array10;
                                foreach (string text4 in array11)
                                {
                                    QuestRewardItem questRewardItem = new QuestRewardItem();
                                    string[] array12 = text4.Split(',');
                                    questRewardItem.ItemId = int.Parse(array12[0]);
                                    questRewardItem.ItemQuantity = int.Parse(array12[1]);
                                    questRewardItem.IsBound = int.Parse(array12[2]);
                                    questRewardItem.RewardType = int.Parse(array12[3]);
                                    questRewardItem.Duration = int.Parse(array12[4]);
                                    questStage.RewardItems.Add(questRewardItem);
                                }
                            }
                            任务类2.Stages.Add(questStage);
                        }
                    }
                    任务类2.StageCount = 任务类2.Stages.Count;
                    任务list.TryAdd(任务类2.QuestId, 任务类2);
                }
                Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_MISSION ] hoàn tất : " + dBToDataTable.Rows.Count);
            }
            dBToDataTable.Dispose();
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "加载任务数据新出错,任务ID-" + rwpid + "|" + ex.ToString());
        }
    }

    public void Set制药物品()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 制药物品列表 ORDER BY 物品ID", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(1, "加载制作物品完成----没有制作物品数据");
            return;
        }
        制药物品列表.Clear();
        for (int i = 0; i < dBToDataTable.Rows.Count; i++)
        {
            AlchemyItemRecipe alchemyItemRecipe = new AlchemyItemRecipe();
            try
            {
                alchemyItemRecipe.ItemId = (int)dBToDataTable.Rows[i]["物品ID"];
                alchemyItemRecipe.ItemName = dBToDataTable.Rows[i]["物品名"].ToString();
                alchemyItemRecipe.ItemQuantity = (int)dBToDataTable.Rows[i]["物品数量"];
                string value = dBToDataTable.Rows[i]["需要物品"].ToString();
                alchemyItemRecipe.RequiredItems = JsonConvert.DeserializeObject<List<AlchemyRequiredItem>>(value);
                if (!制药物品列表.ContainsKey(alchemyItemRecipe.ItemId))
                {
                    制药物品列表.TryAdd(alchemyItemRecipe.ItemId, alchemyItemRecipe);
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "加载制药物品 错误" + alchemyItemRecipe.ItemId + "  " + ex.Message);
            }
        }
        Form1.WriteLine(2, "Reload cơ sở dữ liệu [ 制药物品列表 ] hoàn tất : " + dBToDataTable.Rows.Count);
    }

    public void Set移动()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_MAP  WHERE  (X  IS  NOT  NULL)", "PublicDb");
        if (dBToDataTable != null)
        {
            if (dBToDataTable.Rows.Count == 0)
            {
                Form1.WriteLine(2, "加载自定义移动出错----没有移动数据");
            }
            else
            {
                移动.Clear();
                for (int i = 0; i < dBToDataTable.Rows.Count; i++)
                {
                    移动.Add(new 坐标Class
                    {
                        ID = (int)dBToDataTable.Rows[i]["ID"],
                        Rxjh_name = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                        Rxjh_Map = (int)dBToDataTable.Rows[i]["FLD_MID"],
                        Rxjh_X = float.Parse(dBToDataTable.Rows[i]["X"].ToString()),
                        Rxjh_Y = float.Parse(dBToDataTable.Rows[i]["Y"].ToString()),
                        Rxjh_Z = 15f,
                        别墅名字 = dBToDataTable.Rows[i]["别墅名字"].ToString(),
                        是否别墅 = (int)dBToDataTable.Rows[i]["是否别墅"],
                        暴率 = (int)dBToDataTable.Rows[i]["暴率"]
                    });
                }
                Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_MAP ] hoàn tất : " + dBToDataTable.Rows.Count);
            }
            dBToDataTable.Dispose();
        }
        DataTable dBToDataTable2 = DBA.GetDBToDataTable("SELECT  FLD_MID,FLD_NAME  FROM  TBL_XWWL_MAP", "PublicDb");
        if (dBToDataTable2 == null)
        {
            return;
        }
        if (dBToDataTable2.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载自定义移动出错----没有移动数据");
        }
        else
        {
            Maplist.Clear();
            for (int j = 0; j < dBToDataTable2.Rows.Count; j++)
            {
                int key = (int)dBToDataTable2.Rows[j]["FLD_MID"];
                if (!Maplist.ContainsKey(key))
                {
                    Maplist.TryAdd(key, dBToDataTable2.Rows[j]["FLD_NAME"].ToString());
                }
            }
        }
        dBToDataTable2.Dispose();
		MapAliasResolver.Load(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MapAliases.ini"));
    }

    public static void Set别墅移动()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_MAP  WHERE  (X  IS  NOT  NULL)", "PublicDb");
        if (dBToDataTable != null)
        {
            if (dBToDataTable.Rows.Count == 0)
            {
                Form1.WriteLine(2, "加载别墅移动出错----没有移动数据");
            }
            else
            {
                移动.Clear();
                for (int i = 0; i < dBToDataTable.Rows.Count; i++)
                {
                    移动.Add(new 坐标Class
                    {
                        ID = (int)dBToDataTable.Rows[i]["ID"],
                        Rxjh_name = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                        Rxjh_Map = (int)dBToDataTable.Rows[i]["FLD_MID"],
                        Rxjh_X = float.Parse(dBToDataTable.Rows[i]["X"].ToString()),
                        Rxjh_Y = float.Parse(dBToDataTable.Rows[i]["Y"].ToString()),
                        Rxjh_Z = 15f,
                        别墅名字 = dBToDataTable.Rows[i]["别墅名字"].ToString(),
                        是否别墅 = (int)dBToDataTable.Rows[i]["是否别墅"],
                        暴率 = (int)dBToDataTable.Rows[i]["暴率"]
                    });
                }
                Form1.WriteLine(2, "加载别墅移动数据完成" + dBToDataTable.Rows.Count);
            }
            dBToDataTable.Dispose();
        }
        DataTable dBToDataTable2 = DBA.GetDBToDataTable("SELECT  FLD_MID,FLD_NAME  FROM  TBL_XWWL_MAP", "PublicDb");
        if (dBToDataTable2 == null)
        {
            return;
        }
        if (dBToDataTable2.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载别墅移动出错----没有移动数据");
        }
        else
        {
            Maplist.Clear();
            for (int j = 0; j < dBToDataTable2.Rows.Count; j++)
            {
                int key = (int)dBToDataTable2.Rows[j]["FLD_MID"];
                if (!Maplist.ContainsKey(key))
                {
                    Maplist.TryAdd(key, dBToDataTable2.Rows[j]["FLD_NAME"].ToString());
                }
            }
        }
        dBToDataTable2.Dispose();
		MapAliasResolver.Load(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MapAliases.ini"));
    }

    public static void Set兑换码()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  兑换记录 ", "GameLog");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "Tải mã đổi quà CDK ---- Không có dữ liệu di động");
        }
        else
        {
            兑换码.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                兑换码Class 兑换码Class2 = new 兑换码Class
                {
                    ID = (int)dBToDataTable.Rows[i]["ID"],
                    FLD_CDK = dBToDataTable.Rows[i]["FLD_CDK"].ToString(),
                    玩家名字 = dBToDataTable.Rows[i]["玩家名字"].ToString(),
                    称号 = (int)dBToDataTable.Rows[i]["称号"],
                    物品编号 = (int)dBToDataTable.Rows[i]["物品编号"],
                    元宝 = (int)dBToDataTable.Rows[i]["元宝"],
                    IP地址 = dBToDataTable.Rows[i]["IP地址"].ToString(),
                    时间 = DateTime.Parse(dBToDataTable.Rows[i]["时间"].ToString()),
                    说明 = dBToDataTable.Rows[i]["说明"].ToString(),
                    分区 = dBToDataTable.Rows[i]["分区"].ToString()
                };
                兑换码.TryAdd(兑换码Class2.ID, 兑换码Class2);
            }
            Form1.WriteLine(2, "加载CDK兑换码完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set兑换码1()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  兑换记录 ", "GameLog");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "Tải mã đổi quà CDK ---- Không có dữ liệu di động");
        }
        else
        {
            兑换码.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                兑换码Class 兑换码Class2 = new 兑换码Class
                {
                    ID = (int)dBToDataTable.Rows[i]["ID"],
                    FLD_CDK = dBToDataTable.Rows[i]["FLD_CDK"].ToString(),
                    玩家名字 = dBToDataTable.Rows[i]["玩家名字"].ToString(),
                    称号 = (int)dBToDataTable.Rows[i]["称号"],
                    物品编号 = (int)dBToDataTable.Rows[i]["物品编号"],
                    元宝 = (int)dBToDataTable.Rows[i]["元宝"],
                    IP地址 = dBToDataTable.Rows[i]["IP地址"].ToString(),
                    时间 = DateTime.Parse(dBToDataTable.Rows[i]["时间"].ToString()),
                    说明 = dBToDataTable.Rows[i]["说明"].ToString(),
                    分区 = dBToDataTable.Rows[i]["分区"].ToString()
                };
                兑换码.TryAdd(兑换码Class2.ID, 兑换码Class2);
            }
            Form1.WriteLine(2, "加载CDK兑换码完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void SetLever()
    {
        bool flag = false;
        try
        {
            if (CoBatCoCheLuuKinhNghiemLenDatabaseHayKhong == 1)
            {
                DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_EXP", "PublicDb");
                if (dBToDataTable != null)
                {
                    if (dBToDataTable.Rows.Count != 0)
                    {
                        flag = true;
                        lever.Clear();
                        for (int i = 0; i < dBToDataTable.Rows.Count; i++)
                        {
                            int key = (int)dBToDataTable.Rows[i]["FLD_LEVEL"];
                            double value = double.Parse(dBToDataTable.Rows[i]["FLD_EXP"].ToString());
                            if (!lever.ContainsKey(key))
                            {
                                lever.TryAdd(key, value);
                            }
                        }
                        Form1.WriteLine(15, "加载自定义等级经验数据完成" + dBToDataTable.Rows.Count);
                    }
                    else
                    {
                        Form1.WriteLine(15, "加载自定义等级经验出错----没有等级经验数据");
                    }
                    dBToDataTable.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(1, "加载自定义等级经验数据出错" + ex.ToString());
        }
        if (flag)
        {
            return;
        }
        lever.Clear();
        for (int j = 0; j < 256; j++)
        {
            if (j == 0)
            {
                lever.TryAdd(0, 80.0);
            }
            else if (j <= 20)
            {
                lever.TryAdd(j, lever[j - 1] * 1.6);
            }
            else if (j > 20 && j <= 40)
            {
                lever.TryAdd(j, lever[j - 1] * 1.27);
            }
            else if (j > 40 && j <= 60)
            {
                lever.TryAdd(j, lever[j - 1] * 1.129);
            }
            else if (j > 60 && j <= 80)
            {
                lever.TryAdd(j, lever[j - 1] * 1.08);
            }
            else if (j > 80 && j <= 100)
            {
                lever.TryAdd(j, lever[j - 1] * 1.08);
            }
            else if (j > 100)
            {
                lever.TryAdd(j, lever[j - 1] * 1.071);
            }
        }
        Form1.WriteLine(15, "加载经验表完成");
    }

    public void SetMover()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_VOME", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载移动出错----没有移动数据");
        }
        else
        {
            Mover.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                Mover.Add(new MoveClass
                {
                    MAP = (int)dBToDataTable.Rows[i]["MAP"],
                    X = float.Parse(dBToDataTable.Rows[i]["X"].ToString()),
                    Y = float.Parse(dBToDataTable.Rows[i]["Y"].ToString()),
                    Z = float.Parse(dBToDataTable.Rows[i]["Z"].ToString()),
                    ToMAP = (int)dBToDataTable.Rows[i]["ToMAP"],
                    ToX = float.Parse(dBToDataTable.Rows[i]["ToX"].ToString()),
                    ToY = float.Parse(dBToDataTable.Rows[i]["ToY"].ToString()),
                    ToZ = float.Parse(dBToDataTable.Rows[i]["ToZ"].ToString())
                });
            }
            Form1.WriteLine(2, "加载移动数据完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void SetKONGFU()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_KONGFU", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载武功出错----没有武功数据");
        }
        else
        {
            TBL_KONGFU.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
				LoaiVoCong 武功类2 = new LoaiVoCong
				{
					FLD_NAME = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
					FLD_DISPLAY_NAME = GetLocalizedText("PublicDB", "TBL_XWWL_KONGFU", dBToDataTable.Rows[i]["FLD_PID"], "FLD_NAME", dBToDataTable.Rows[i]["FLD_NAME"].ToString()),
                    FLD_AT = (int)dBToDataTable.Rows[i]["FLD_AT"],
                    FLD_EFFERT = (int)dBToDataTable.Rows[i]["FLD_EFFERT"],
                    FLD_INDEX = (int)dBToDataTable.Rows[i]["FLD_INDEX"],
                    FLD_JOB = (int)dBToDataTable.Rows[i]["FLD_JOB"],
                    FLD_JOBLEVEL = (int)dBToDataTable.Rows[i]["FLD_JOBLEVEL"],
                    FLD_LEVEL = (int)dBToDataTable.Rows[i]["FLD_LEVEL"],
                    FLD_MP = (int)dBToDataTable.Rows[i]["FLD_MP"],
                    FLD_NEEDEXP = (int)dBToDataTable.Rows[i]["FLD_NEEDEXP"],
                    FLD_PID = (int)dBToDataTable.Rows[i]["FLD_PID"],
                    FLD_TYPE = (int)dBToDataTable.Rows[i]["FLD_TYPE"],
                    FLD_ZX = (int)dBToDataTable.Rows[i]["FLD_ZX"],
                    FLD_攻击数量 = (int)dBToDataTable.Rows[i]["FLD_攻击数量"],
                    FLD_武功类型 = (int)dBToDataTable.Rows[i]["FLD_武功类型"],
                    FLD_每级加MP = (int)dBToDataTable.Rows[i]["FLD_每级加MP"],
                    FLD_每级加历练 = (int)dBToDataTable.Rows[i]["FLD_每级加历练"],
                    FLD_每级危害 = dBToDataTable.Rows[i]["FLD_每级危害"].ToString(),
                    FLD_每级加危害 = (int)dBToDataTable.Rows[i]["FLD_每级加危害"],
                    FLD_每级武功点数 = (int)dBToDataTable.Rows[i]["FLD_每级武功点数"],
                    FLD_TIME = (int)dBToDataTable.Rows[i]["FLD_TIME"],
                    FLD_DEATHTIME = (int)dBToDataTable.Rows[i]["FLD_DEATHTIME"],
                    FLD_CDTIME = (int)dBToDataTable.Rows[i]["FLD_CDTIME"],
                    FLD_CDTIME2 = (int)dBToDataTable.Rows[i]["FLD_CDTIME2"],
                    FLD_武功最高级别 = (int)dBToDataTable.Rows[i]["FLD_武功最高级别"],
                    FLD_每级加修炼等级 = (int)dBToDataTable.Rows[i]["FLD_每级加修炼等级"]
                };
                TBL_KONGFU.TryAdd(武功类2.FLD_PID, 武功类2);
            }
            Form1.WriteLine(2, "加载武功数据完成" + dBToDataTable.Rows.Count);
			// V25 FIX: keep the client job-14 skill dependency visible at startup.
			// The item catalog and the skill-effect table are separate contracts;
			// do not infer a skill just because YBi contains its book.
			// These families are proven by the V25 client/YBi contract.  7000501
			// is learned/tested by its direct skill PID because the current item
			// catalog has no book row that points to it; do not invent a book PID.
			// Ascension books 2214..2221 unlock two child skills per YBi parent
			// group, so every child is an explicit startup dependency.
			int[] v25Job14Families = new int[21]
			{
				7000405, 7000406, 7000407, 7000501, 7000502, 7000601, 7000602,
				7004101, 7004102, 7004201, 7004202, 7004301, 7004302,
				7004401, 7004402, 7004501, 7004502, 7006101, 7006102,
				7006201, 7006202
			};
			int v25MissingFamilies = 0;
			string v25MissingFamilyList = string.Empty;
			for (int j = 0; j < v25Job14Families.Length; j++)
			{
				if (!TBL_KONGFU.ContainsKey(v25Job14Families[j]))
				{
					v25MissingFamilies++;
					if (v25MissingFamilyList.Length > 0) v25MissingFamilyList += ",";
					v25MissingFamilyList += v25Job14Families[j].ToString();
				}
			}
			Form1.WriteLine(7, "V25JOB14_SKILL_CATALOG|phase=kongfu_load|dbRows=" + dBToDataTable.Rows.Count + "|missingFamilies=" + v25MissingFamilies + "|familyIds=" + v25MissingFamilyList + "|source=TBL_XWWL_KONGFU+Client.mugong|policy=no_speculative_insert");
        }
        dBToDataTable.Dispose();
    }

    public void SetBbgItem()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM ITEMSELL", "BBG");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(1, "加载百宝阁物品----没有百宝阁数据");
        }
        else
        {
            百宝阁属性物品类list.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                百宝阁类 百宝阁类2 = new 百宝阁类
                {
                    PID = (int)dBToDataTable.Rows[i]["FLD_PID"],
					NAME = GetLocalizedText("BBG", "ITEMSELL", dBToDataTable.Rows[i]["FLD_PID"], "FLD_NAME", dBToDataTable.Rows[i]["FLD_NAME"].ToString()),
                    PRICE = int.Parse(dBToDataTable.Rows[i]["FLD_PRICE"].ToString()),
					DESC = GetLocalizedText("BBG", "ITEMSELL", dBToDataTable.Rows[i]["FLD_PID"], "FLD_DESC", dBToDataTable.Rows[i]["FLD_DESC"].ToString()),
                    TYPE = (int)dBToDataTable.Rows[i]["FLD_TYPE"],
                    RETURN = (int)dBToDataTable.Rows[i]["FLD_RETURN"],
                    NUMBER = (int)dBToDataTable.Rows[i]["FLD_NUMBER"],
                    MAGIC0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"],
                    MAGIC1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"],
                    MAGIC2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"],
                    MAGIC3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"],
                    MAGIC4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"],
                    觉醒 = (int)dBToDataTable.Rows[i]["FLD_初级附魂"],
                    中级魂 = (int)dBToDataTable.Rows[i]["FLD_中级附魂"],
                    进化 = (int)dBToDataTable.Rows[i]["FLD_进化"],
                    绑定 = (int)dBToDataTable.Rows[i]["FLD_是否绑定"],
                    使用天数 = (int)dBToDataTable.Rows[i]["FLD_DAYS"],
                    是否锁定 = (int)dBToDataTable.Rows[i]["FLD_是否锁定"]
                };
                百宝阁属性物品类list.TryAdd(百宝阁类2.PID, 百宝阁类2);
            }
            Form1.WriteLine(2, "加载百宝阁数据完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
        if (百宝阁服务 == null)
        {
            百宝阁服务 = NewWebShopService.Create(IDMayChu, IDNhomMayChu, DiaChiBachBaoCacCu, 百宝阁数据库连接信息);
        }
        else
        {
            百宝阁服务.ReloadSaleItemAndCustomMenu();
        }
    }

    private void LoadV25ItemRoleMetadata()
    {
        int rows = 0;
        int applied = 0;
        int job14Allowed = 0;
        int job14Exclusive = 0;
        int invalidMasks = 0;
        try
        {
            DataTable metadata = DBA.GetDBToDataTable(
                "SELECT FLD_PID, CLIENT_ROLE_MASK, RAW_SUBTYPE FROM dbo.TBL_XWWL_ITEM_V25_META",
                "PublicDb");
            if (metadata == null)
            {
                Form1.WriteLine(7, "V25ITEM_ROLE_MASK|phase=load|rows=0|applied=0|job14Allowed=0|job14Exclusive=0|invalidMasks=0|fallback=1|reason=null_table");
                return;
            }
            rows = metadata.Rows.Count;
            foreach (DataRow row in metadata.Rows)
            {
                int pid = Convert.ToInt32(row["FLD_PID"]);
                byte[] mask = row["CLIENT_ROLE_MASK"] as byte[];
                if (mask == null || mask.Length != 24)
                {
                    invalidMasks++;
                    continue;
                }
                if (!Itme.TryGetValue(pid, out ItmeClass item))
                {
                    continue;
                }
                item.V25RoleMask = (byte[])mask.Clone();
                item.V25RawSubtype = row["RAW_SUBTYPE"] == DBNull.Value ? 0 : Convert.ToInt32(row["RAW_SUBTYPE"]);
                item.HasV25Metadata = true;
                applied++;
                if (mask[23] != 0)
                {
                    job14Allowed++;
                    int activeRoles = 0;
                    for (int i = 0; i < mask.Length; i++)
                    {
                        if (mask[i] != 0)
                        {
                            activeRoles++;
                        }
                    }
                    if (activeRoles == 1)
                    {
                        job14Exclusive++;
                    }
                }
            }
            metadata.Dispose();
            Form1.WriteLine(7, "V25ITEM_ROLE_MASK|phase=load|rows=" + rows + "|applied=" + applied + "|job14Allowed=" + job14Allowed + "|job14Exclusive=" + job14Exclusive + "|invalidMasks=" + invalidMasks + "|fallback=" + (applied == 0 ? 1 : 0) + "|source=PublicDB");
        }
        catch (Exception ex)
        {
            Form1.WriteLine(7, "V25ITEM_ROLE_MASK|phase=load|rows=" + rows + "|applied=" + applied + "|job14Allowed=" + job14Allowed + "|job14Exclusive=" + job14Exclusive + "|invalidMasks=" + invalidMasks + "|fallback=1|reason=" + ex.Message);
        }
    }

    public void SetItme()
    {
        int num = 0;
        int v25CompatibleRows = 0;
        int v25NativeJob14Rows = 0;
        int v25LoadFailures = 0;
        try
        {
            DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT *  FROM  TBL_XWWL_ITEM", "PublicDb");
            if (dBToDataTable == null)
            {
                return;
            }
            if (dBToDataTable.Rows.Count == 0)
            {
                Form1.WriteLine(2, "加载物品出错----没有物品数据");
            }
            else
            {
                PVP装备.Clear();
                Itme.Clear();
                for (int i = 0; i < dBToDataTable.Rows.Count; i++)
                {
                    try
                    {
                        ItmeClass itmeClass = new ItmeClass();
                        int num2 = (int)dBToDataTable.Rows[i]["FLD_NJ"];
                        itmeClass.FLD_AT = (int)dBToDataTable.Rows[i]["FLD_AT1"];
                        itmeClass.FLD_AT_Max = (int)dBToDataTable.Rows[i]["FLD_AT2"];
                        itmeClass.FLD_DF = (int)dBToDataTable.Rows[i]["FLD_DF"];
                        itmeClass.FLD_RESIDE1 = (int)dBToDataTable.Rows[i]["FLD_RESIDE1"];
                        if (itmeClass.FLD_RESIDE1 == 0 || (itmeClass.FLD_RESIDE1 >= 1 && itmeClass.FLD_RESIDE1 <= 13))
                        {
                            v25CompatibleRows++;
                        }
                        else if (itmeClass.FLD_RESIDE1 == 14)
                        {
                            v25NativeJob14Rows++;
                        }
                        itmeClass.FLD_RESIDE2 = (int)dBToDataTable.Rows[i]["FLD_RESIDE2"];
                        itmeClass.FLD_JOB_LEVEL = (int)dBToDataTable.Rows[i]["FLD_JOB_LEVEL"];
                        itmeClass.FLD_LEVEL = (int)dBToDataTable.Rows[i]["FLD_LEVEL"];
                        itmeClass.FLD_RECYCLE_MONEY = (int)dBToDataTable.Rows[i]["FLD_RECYCLE_MONEY"];
                        itmeClass.FLD_SALE_MONEY = (int)dBToDataTable.Rows[i]["FLD_SALE_MONEY"];
                        itmeClass.FLD_PID = int.Parse(dBToDataTable.Rows[i]["FLD_PID"].ToString());
                        itmeClass.FLD_SEX = (int)dBToDataTable.Rows[i]["FLD_SEX"];
                        itmeClass.FLD_WEIGHT = (int)dBToDataTable.Rows[i]["FLD_WEIGHT"];
                        itmeClass.FLD_ZX = (int)dBToDataTable.Rows[i]["FLD_ZX"];
                        itmeClass.FLD_SIDE = (int)dBToDataTable.Rows[i]["FLD_SIDE"];
                        itmeClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"];
                        itmeClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"];
                        itmeClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"];
                        itmeClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"];
                        itmeClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC5"];
                        itmeClass.FLD_UP_LEVEL = (int)dBToDataTable.Rows[i]["FLD_UP_LEVEL"];
                        itmeClass.FLD_XW = (int)dBToDataTable.Rows[i]["FLD_WX"];
                        itmeClass.FLD_XWJD = (int)dBToDataTable.Rows[i]["FLD_WXJD"];
                        itmeClass.FLD_TYPE = (int)dBToDataTable.Rows[i]["FLD_TYPE"];
                        itmeClass.FLD_QUESTITEM = (int)dBToDataTable.Rows[i]["FLD_QUESTITEM"];
						string originalItemName = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
						itmeClass.ItmeNAME = originalItemName;
						itmeClass.ItmeDisplayName = GetLocalizedText("PublicDB", "TBL_XWWL_ITEM", itmeClass.FLD_PID, "FLD_NAME", originalItemName);
                        itmeClass.FLD_NJ = num2;
                        itmeClass.FLD_LOCK = (int)dBToDataTable.Rows[i]["FLD_LOCK"];
                        itmeClass.FLD_NEED_MONEY = (double)dBToDataTable.Rows[i]["FLD_NEED_MONEY"];
                        itmeClass.FLD_NEED_FIGHTEXP = (int)dBToDataTable.Rows[i]["FLD_NEED_FIGHTEXP"];
                        itmeClass.FLD_INTEGRATION = (int)dBToDataTable.Rows[i]["FLD_INTEGRATION"];
                        itmeClass.FLD_SERIES = (int)dBToDataTable.Rows[i]["FLD_SERIES"];
                        itmeClass.FLD_HEAD_WEAR = (int)dBToDataTable.Rows[i]["FLD_HEAD_WEAR"];
						string originalItemDescription = dBToDataTable.Rows[i]["FLD_ZBSJ"].ToString();
						itmeClass.ItmeDES = originalItemDescription;
						itmeClass.ItmeDisplayDES = GetLocalizedText("PublicDB", "TBL_XWWL_ITEM", itmeClass.FLD_PID, "FLD_ZBSJ", originalItemDescription);
                        itmeClass.FLD_YCHP = (int)dBToDataTable.Rows[i]["FLD_YCHP"];
                        itmeClass.FLD_YCAT = (int)dBToDataTable.Rows[i]["FLD_YCAT"];
                        itmeClass.FLD_YCDF = (int)dBToDataTable.Rows[i]["FLD_YCDF"];
                        itmeClass.FLD_YCJY = (int)dBToDataTable.Rows[i]["FLD_YCJY"];
                        itmeClass.FLD_YCZL = (int)dBToDataTable.Rows[i]["FLD_YCZL"];
                        itmeClass.FLD_ATBFB = (int)dBToDataTable.Rows[i]["FLD_ATBFB"];
                        itmeClass.FLD_DFBFB = (int)dBToDataTable.Rows[i]["FLD_DFBFB"];
                        itmeClass.FLD_YCQG = (int)dBToDataTable.Rows[i]["FLD_YCQG"];
                        itmeClass.回收字段 = dBToDataTable.Rows[i]["FLD_ZBHS"].ToString();
                        itmeClass.FLD_SELL_TYPE = (int)dBToDataTable.Rows[i]["FLD_SELL_TYPE"];
                        itmeClass.FLD_DEAL_LOCK = (int)dBToDataTable.Rows[i]["FLD_EL"];
                        num = itmeClass.FLD_PID;
                        Itme.TryAdd(itmeClass.FLD_PID, itmeClass);
                        if (num2 == 1000)
                        {
                            PVP类 pVP类 = new PVP类
                            {
                                物品ID = int.Parse(dBToDataTable.Rows[i]["FLD_PID"].ToString()),
                                物品类型 = (int)dBToDataTable.Rows[i]["FLD_RESIDE2"],
                                物品等级 = (int)dBToDataTable.Rows[i]["FLD_LEVEL"]
                            };
                            PVP装备.TryAdd(pVP类.物品ID, pVP类);
                        }
                        foreach (百宝阁类 value in 百宝阁属性物品类list.Values)
                        {
                            if (num == value.PID)
                            {
                                itmeClass.FLD_LOCK = value.是否锁定;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        v25LoadFailures++;
                        Form1.WriteLine(1, num + "|" + ex.Message);
                    }
                }
                Form1.WriteLine(2, "加载物品数据完成" + dBToDataTable.Rows.Count);
                LoadV25ItemRoleMetadata();
                Form1.WriteLine(7, "V25ITEM_CATALOG|phase=world_load|dbRows=" + dBToDataTable.Rows.Count + "|loadedDictionary=" + Itme.Count + "|job14Compatible=" + v25CompatibleRows + "|nativeJob14=" + v25NativeJob14Rows + "|loadFailures=" + v25LoadFailures + "|source=PublicDB|job14Policy=role_mask_with_legacy_fallback");
            }
            dBToDataTable.Dispose();
        }
        catch (Exception ex2)
        {
            Form1.WriteLine(1, num + "|" + ex2.Message);
        }
    }

    public void SetShop()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_SELL  ORDER  BY  FLD_INDEX", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载物品商店----没有物品数据");
        }
        else
        {
            Shop.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                Shop.Add(new ShopClass
                {
                    FLD_NID = int.Parse(dBToDataTable.Rows[i]["FLD_NID"].ToString()),
                    FLD_INDEX = (int)dBToDataTable.Rows[i]["FLD_INDEX"],
                    FLD_PID = int.Parse(dBToDataTable.Rows[i]["FLD_PID"].ToString()),
                    FLD_MONEY = long.Parse(dBToDataTable.Rows[i]["FLD_MONEY"].ToString()),
                    FLD_MAGIC0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"],
                    FLD_MAGIC1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"],
                    FLD_MAGIC2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"],
                    FLD_MAGIC3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"],
                    FLD_MAGIC4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"],
                    武皇币 = (int)dBToDataTable.Rows[i]["FLD_武皇币"],
                    冰魄水玉 = (int)dBToDataTable.Rows[i]["FLD_冰魄水玉"],
                    FLD_累计充值 = (int)dBToDataTable.Rows[i]["FLD_累计充值"]
                });
            }
            Form1.WriteLine(2, "加载物品商店完成" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void 加载门战数据()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  门战胜利门派 where 分区信息= '" + MaPhanKhu + "'", "GameServer");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count != 0)
        {
            门战数据list.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                门战数据 门战数据2 = new 门战数据
                {
                    ID = (int)dBToDataTable.Rows[i]["帮派ID"],
                    门派名字 = dBToDataTable.Rows[i]["门派名字"].ToString(),
                    门战时间 = DateTime.Parse(dBToDataTable.Rows[i]["胜利时间"].ToString()),
                    门战胜利奖励时间 = DateTime.Parse(dBToDataTable.Rows[i]["胜利奖励时间"].ToString()),
                    门主名字 = dBToDataTable.Rows[i]["门主名字"].ToString()
                };
                门战数据list.TryAdd(门战数据2.ID, 门战数据2);
            }
        }
        dBToDataTable.Dispose();
    }

    public void 加载门派战绩()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT * FROM 门战记录 where 分区= '" + MaPhanKhu + "'", "GameLog");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count != 0)
        {
            门派战绩list.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                门派战绩 门派战绩2 = new 门派战绩
                {
                    ID = (int)dBToDataTable.Rows[i]["ID"],
                    战胜门派 = dBToDataTable.Rows[i]["战胜门派"].ToString(),
                    战败门派 = dBToDataTable.Rows[i]["战败门派"].ToString(),
                    时间 = DateTime.Parse(dBToDataTable.Rows[i]["时间"].ToString())
                };
                门派战绩list.TryAdd(门派战绩2.ID, 门派战绩2);
            }
        }
        dBToDataTable.Dispose();
    }

    public void Set制作物品()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  制作物品列表  ORDER  BY  物品ID", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载制作物品完成----没有制作物品数据");
            return;
        }
        制作物品列表.Clear();
        for (int i = 0; i < dBToDataTable.Rows.Count; i++)
        {
            CraftingItemRecipe craftingItemRecipe = new CraftingItemRecipe();
            try
            {
                craftingItemRecipe.ItemId = (int)dBToDataTable.Rows[i]["物品ID"];
                craftingItemRecipe.ItemName = dBToDataTable.Rows[i]["物品名"].ToString();
                craftingItemRecipe.ItemQuantity = (int)dBToDataTable.Rows[i]["物品数量"];
                craftingItemRecipe.CraftType = (int)dBToDataTable.Rows[i]["制作类型"];
                craftingItemRecipe.CraftLevel = (int)dBToDataTable.Rows[i]["制作等级"];
                craftingItemRecipe.RequiredVitalEnergy = (int)dBToDataTable.Rows[i]["消耗精力"];
                craftingItemRecipe.SuccessRate = (int)dBToDataTable.Rows[i]["制作成功率"];
                string[] array = dBToDataTable.Rows[i]["需要物品"].ToString().Split('|');
                craftingItemRecipe.RequiredItems.Clear();
                for (int j = 0; j < array.Length; j++)
                {
                    string[] array2 = array[j].Split(',');
                    craftingItemRecipe.RequiredItems.Add(new CraftingRequiredItem
                    {
                        ItemId = int.Parse(array2[0]),
                        Quantity = int.Parse(array2[1])
                    });
                }
                if (!制作物品列表.ContainsKey(craftingItemRecipe.ItemId))
                {
                    制作物品列表.TryAdd(craftingItemRecipe.ItemId, craftingItemRecipe);
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "加载制作物品  错误" + craftingItemRecipe.ItemId + "    " + ex.Message);
            }
        }
    }

    public static NpcClass AddNpc2(int pid, float x, float y, int mapid, bool 一次性怪, int NEWTIME)
    {
        try
        {
            if (MonSter.TryGetValue(pid, out var value))
            {
                NpcClass npcClass = new NpcClass
                {
                    FLD_PID = value.FLD_PID,
                    Name = value.Name,
                    Level = value.Level,
                    Rxjh_Exp = value.Rxjh_Exp,
                    Rxjh_X = x,
                    Rxjh_Y = y,
                    Rxjh_Z = 15f,
                    Rxjh_cs_X = x,
                    Rxjh_cs_Y = y,
                    Rxjh_cs_Z = 15f,
                    Rxjh_Map = mapid,
                    IsNpc = 0,
                    FLD_FACE1 = 0f,
                    FLD_FACE2 = 0f,
                    Max_Rxjh_HP = value.Rxjh_HP,
                    Rxjh_HP = value.Rxjh_HP,
                    FLD_AT = value.FLD_AT,
                    FLD_DF = value.FLD_DF,
                    FLD_AUTO = value.FLD_AUTO,
                    FLD_BOSS = ((mapid == 101 || mapid == 41001 || mapid == 29000) ? 1 : value.FLD_BOSS),
                    FLD_NEWTIME = NEWTIME,
                    一次性怪 = 一次性怪
                };
                if (Map.TryGetValue(npcClass.Rxjh_Map, out var value2))
                {
                    value2.add(npcClass);
                }
                else
                {
                    MapClass mapClass = new MapClass
                    {
                        MapID = npcClass.Rxjh_Map
                    };
                    mapClass.add(npcClass);
                    Map.TryAdd(mapClass.MapID, mapClass);
                }
                return npcClass;
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "增加怪  [" + pid + "]出错：" + ex);
        }
        return null;
    }

    public void SetDrop()
    {
        try
        {
            DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_DROP  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", "PublicDb");
            if (dBToDataTable == null)
            {
                return;
            }
            if (dBToDataTable.Rows.Count == 0)
            {
                Form1.WriteLine(2, "加载普通掉落物品完成----没有物品数据");
            }
            else
            {
                Drop.Clear();
                for (int i = 0; i < dBToDataTable.Rows.Count; i++)
                {
                    DropClass dropClass = new DropClass();
                    try
                    {
                        dropClass.ID = (int)dBToDataTable.Rows[i]["ID"];
                        dropClass.FLD_LEVEL1 = (int)dBToDataTable.Rows[i]["FLD_LEVEL1"];
                        dropClass.FLD_LEVEL2 = (int)dBToDataTable.Rows[i]["FLD_LEVEL2"];
                        dropClass.FLD_PID = (int)dBToDataTable.Rows[i]["FLD_PID"];
                        dropClass.FLD_PIDNew = (int)dBToDataTable.Rows[i]["FLD_PID"];
                        dropClass.FLD_PP = (int)dBToDataTable.Rows[i]["FLD_PP"];
                        dropClass.FLD_NAME = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        dropClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"];
                        dropClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"];
                        dropClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"];
                        dropClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"];
                        dropClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"];
                        dropClass.FLD_初级附魂 = (int)dBToDataTable.Rows[i]["FLD_初级附魂"];
                        dropClass.FLD_中级附魂 = (int)dBToDataTable.Rows[i]["FLD_中级附魂"];
                        dropClass.FLD_进化 = (int)dBToDataTable.Rows[i]["FLD_进化"];
                        dropClass.FLD_绑定 = (int)dBToDataTable.Rows[i]["FLD_绑定"];
                        dropClass.FLD_MAGICNew0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"];
                        dropClass.FLD_MAGICNew1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"];
                        dropClass.FLD_MAGICNew2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"];
                        dropClass.FLD_MAGICNew3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"];
                        dropClass.FLD_MAGICNew4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"];
                        dropClass.是否开启公告 = (int)dBToDataTable.Rows[i]["是否开启公告"];
                        dropClass.会员掉落 = (int)dBToDataTable.Rows[i]["会员掉落"];
                        dropClass.MAPID = (int)dBToDataTable.Rows[i]["掉落地图ID"];
                        dropClass.NPCPID = (int)dBToDataTable.Rows[i]["掉落怪物ID"];
                        dropClass.数量控制 = (int)dBToDataTable.Rows[i]["数量控制"];
                        dropClass.当前数量 = (int)dBToDataTable.Rows[i]["当前数量"];
                        dropClass.最大数量 = (int)dBToDataTable.Rows[i]["最大数量"];
                        dropClass.FLD_SUNX = (int)dBToDataTable.Rows[i]["FLD_SUNX"];
                        dropClass.FLD_SUND = (int)dBToDataTable.Rows[i]["FLD_SUND"];
                        Drop.Add(dropClass);
                    }
                    catch (Exception ex)
                    {
                        Form1.WriteLine(1, "加载普通掉落物品错误" + dropClass.FLD_NAME + "丨" + ex.Message);
                    }
                }
                Form1.WriteLine(2, "加载普通掉落物品" + dBToDataTable.Rows.Count);
            }
            dBToDataTable.Dispose();
        }
        catch (Exception ex2)
        {
            Form1.WriteLine(1, "加载普通掉落物品错误" + ex2.Message);
        }
    }

    public void Set_GSDrop()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_DROP_GS  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            BossDrop.Clear();
            Form1.WriteLine(2, "加载高手怪掉落物品完成----没有物品数据");
        }
        else
        {
            Drop_GS.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                DropClass dropClass = new DropClass();
                try
                {
                    dropClass.FLD_LEVEL1 = (int)dBToDataTable.Rows[i]["FLD_LEVEL1"];
                    dropClass.FLD_LEVEL2 = (int)dBToDataTable.Rows[i]["FLD_LEVEL2"];
                    dropClass.FLD_PID = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    dropClass.FLD_PP = (int)dBToDataTable.Rows[i]["FLD_PP"];
                    dropClass.FLD_PIDNew = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    dropClass.FLD_NAME = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                    dropClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"];
                    dropClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"];
                    dropClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"];
                    dropClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"];
                    dropClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"];
                    dropClass.FLD_初级附魂 = (int)dBToDataTable.Rows[i]["FLD_初级附魂"];
                    dropClass.FLD_中级附魂 = (int)dBToDataTable.Rows[i]["FLD_中级附魂"];
                    dropClass.FLD_进化 = (int)dBToDataTable.Rows[i]["FLD_进化"];
                    dropClass.FLD_绑定 = (int)dBToDataTable.Rows[i]["FLD_绑定"];
                    dropClass.FLD_MAGICNew0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"];
                    dropClass.FLD_MAGICNew1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"];
                    dropClass.FLD_MAGICNew2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"];
                    dropClass.FLD_MAGICNew3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"];
                    dropClass.FLD_MAGICNew4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"];
                    dropClass.是否开启公告 = (int)dBToDataTable.Rows[i]["是否开启公告"];
                    dropClass.会员掉落 = (int)dBToDataTable.Rows[i]["会员掉落"];
                    dropClass.MAPID = (int)dBToDataTable.Rows[i]["掉落地图ID"];
                    dropClass.NPCPID = (int)dBToDataTable.Rows[i]["掉落怪物ID"];
                    dropClass.FLD_SUNX = (int)dBToDataTable.Rows[i]["FLD_SUNX"];
                    dropClass.FLD_SUND = (int)dBToDataTable.Rows[i]["FLD_SUND"];
                    dropClass.是否必掉 = (int)dBToDataTable.Rows[i]["是否必掉"];
                    Drop_GS.Add(dropClass);
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "加载高手掉落物品错误" + dropClass.FLD_NAME + "丨" + ex.Message);
                }
            }
            Form1.WriteLine(2, "加载高手怪落物品" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void SetBossDrop()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_BossDROP  ORDER  BY  FLD_LEVEL1,  FLD_LEVEL2", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            BossDrop.Clear();
            Form1.WriteLine(2, "加载BOSS掉落物品完成----没有物品数据");
        }
        else
        {
            BossDrop.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                DropClass dropClass = new DropClass();
                try
                {
                    dropClass.FLD_LEVEL1 = (int)dBToDataTable.Rows[i]["FLD_LEVEL1"];
                    dropClass.FLD_LEVEL2 = (int)dBToDataTable.Rows[i]["FLD_LEVEL2"];
                    dropClass.FLD_PID = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    dropClass.FLD_PIDNew = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    dropClass.FLD_PP = (int)dBToDataTable.Rows[i]["FLD_PP"];
                    dropClass.FLD_NAME = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                    dropClass.FLD_MAGIC0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"];
                    dropClass.FLD_MAGIC1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"];
                    dropClass.FLD_MAGIC2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"];
                    dropClass.FLD_MAGIC3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"];
                    dropClass.FLD_MAGIC4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"];
                    dropClass.FLD_初级附魂 = (int)dBToDataTable.Rows[i]["FLD_初级附魂"];
                    dropClass.FLD_中级附魂 = (int)dBToDataTable.Rows[i]["FLD_中级附魂"];
                    dropClass.FLD_进化 = (int)dBToDataTable.Rows[i]["FLD_进化"];
                    dropClass.FLD_绑定 = (int)dBToDataTable.Rows[i]["FLD_绑定"];
                    dropClass.FLD_MAGICNew0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"];
                    dropClass.FLD_MAGICNew1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"];
                    dropClass.FLD_MAGICNew2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"];
                    dropClass.FLD_MAGICNew3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"];
                    dropClass.FLD_MAGICNew4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"];
                    dropClass.是否开启公告 = (int)dBToDataTable.Rows[i]["是否开启公告"];
                    dropClass.会员掉落 = (int)dBToDataTable.Rows[i]["会员掉落"];
                    dropClass.MAPID = (int)dBToDataTable.Rows[i]["掉落地图ID"];
                    dropClass.NPCPID = (int)dBToDataTable.Rows[i]["掉落怪物ID"];
                    dropClass.FLD_SUNX = (int)dBToDataTable.Rows[i]["FLD_SUNX"];
                    dropClass.FLD_SUND = (int)dBToDataTable.Rows[i]["FLD_SUND"];
                    dropClass.是否必掉 = (int)dBToDataTable.Rows[i]["是否必掉"];
                    BossDrop.Add(dropClass);
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "加载BOSS掉落物品  错误" + dropClass.FLD_NAME + "丨" + ex.Message);
                }
            }
            Form1.WriteLine(2, "加载BOSS掉落物品" + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void SetOpen()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_OPEN", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载开箱物品完成----没有开箱物品数据");
        }
        else
        {
            Open.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                Open.Add(new OpenClass
                {
                    FLD_PID = (int)dBToDataTable.Rows[i]["FLD_PID"],
                    FLD_PIDX = (int)dBToDataTable.Rows[i]["FLD_PIDX"],
                    FLD_NUMBER = (int)dBToDataTable.Rows[i]["FLD_NUMBER"],
                    FLD_MAGIC1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"],
                    FLD_MAGIC2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"],
                    FLD_MAGIC3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"],
                    FLD_MAGIC4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"],
                    FLD_MAGIC5 = (int)dBToDataTable.Rows[i]["FLD_MAGIC5"],
                    FLD_觉醒 = (int)dBToDataTable.Rows[i]["FLD_FJ_觉醒"],
                    FLD_进化 = (int)dBToDataTable.Rows[i]["FLD_FJ_进化"],
                    FLD_中级附魂 = (int)dBToDataTable.Rows[i]["FLD_FJ_中级附魂"],
                    FLD_BD = (int)dBToDataTable.Rows[i]["FLD_BD"],
                    FLD_DAYS = (int)dBToDataTable.Rows[i]["FLD_DAYS"],
                    FLD_PP = (int)dBToDataTable.Rows[i]["FLD_PP"],
                    FLD_NAME = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                    是否开启公告 = (int)dBToDataTable.Rows[i]["是否开启公告"],
                    FLD_NAMEX = dBToDataTable.Rows[i]["FLD_NAMEX"].ToString(),
                    FLD_SUNX = (int)dBToDataTable.Rows[i]["FLD_SUNX"],
                    FLD_SUND = (int)dBToDataTable.Rows[i]["FLD_SUND"],
                    装备等级 = (int)dBToDataTable.Rows[i]["装备等级"],
                    是否随机属性 = (int)dBToDataTable.Rows[i]["是否随机属性"]
                });
            }
            Form1.WriteLine(2, "加载开箱物品  " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void 充值排行()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT TOP 10  * FROM TBL_XWWL_Char where FLD_FQID='" + MaPhanKhu + "' and FLD_CZPH !=0  Order By FLD_CZPH Desc"), "GameServer");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(1, "Tải bảng xếp hạng nạp ---- Không có dữ liệu xếp hạng nạp");
        }
        else
        {
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                switch (i)
                {
                    case 0:
                        充值榜第一名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                    case 1:
                        充值榜第二名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                    case 2:
                        充值榜第三名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                    case 3:
                        充值榜第四名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                    case 4:
                        充值榜第五名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                    case 5:
                        充值榜第六名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                    case 6:
                        充值榜第七名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                    case 7:
                        充值榜第八名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                    case 8:
                        充值榜第九名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                    case 9:
                        充值榜第十名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        break;
                }
            }
        }
        dBToDataTable.Dispose();
    }

    public void 荣誉门派排行()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT TOP 10  * FROM 荣誉门派排行 where FLD_FQ='" + MaPhanKhu + "' Order By FLD_RY Desc"), "GameServer");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            门派排名数据.Clear();
            Form1.WriteLine(1, "加载荣誉门派排行----没有荣誉门派排行数据");
        }
        else
        {
            门派排名数据.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                门派排名 item = new 门派排名
                {
                    门派帮派名 = dBToDataTable.Rows[i]["FLD_BP"].ToString(),
                    门派人物名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                    门派正邪 = (int)dBToDataTable.Rows[i]["FLD_ZX"],
                    门派职业 = (int)dBToDataTable.Rows[i]["FLD_JOB"],
                    门派转职 = (int)dBToDataTable.Rows[i]["FLD_JOB_LEVEL"],
                    门派人物等级 = (int)dBToDataTable.Rows[i]["FLD_LEVEL"],
                    门派荣誉点 = (int)dBToDataTable.Rows[i]["FLD_RY"],
                    门派分区ID = dBToDataTable.Rows[i]["FLD_FQ"].ToString()
                };
                门派排名数据.Add(item);
            }
        }
        dBToDataTable.Dispose();
    }

    public void 荣誉势力排行()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT TOP 10  * FROM 荣誉势力排行 where FLD_FQ='" + MaPhanKhu + "' Order By FLD_RY Desc"), "GameServer");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            势力排名数据.Clear();
            Form1.WriteLine(1, "加载荣誉势力排行----没有荣誉势力排行数据");
        }
        else
        {
            势力排名数据.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                势力排名 item = new 势力排名
                {
                    势力帮派名 = dBToDataTable.Rows[i]["FLD_BP"].ToString(),
                    势力人物名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                    势力正邪 = (int)dBToDataTable.Rows[i]["FLD_ZX"],
                    势力职业 = (int)dBToDataTable.Rows[i]["FLD_JOB"],
                    势力人物等级 = (int)dBToDataTable.Rows[i]["FLD_LEVEL"],
                    势力转职 = (int)dBToDataTable.Rows[i]["FLD_JOB_LEVEL"],
                    势力荣誉点 = (int)dBToDataTable.Rows[i]["FLD_RY"],
                    势力分区ID = dBToDataTable.Rows[i]["FLD_FQ"].ToString()
                };
                势力排名数据.Add(item);
            }
        }
        dBToDataTable.Dispose();
    }

    public void 荣誉武林排行()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT TOP 10  * FROM 荣誉武林排行 where FLD_FQ='" + MaPhanKhu + "'  Order By FLD_RY Desc"), "GameServer");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            武林排名数据.Clear();
            Form1.WriteLine(1, "Tải bảng xếp hạng vinh dự võ lâm ---- Không có dữ liệu bảng xếp hạng vinh dự võ lâm");
        }
        else
        {
            武林排名数据.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                武林排名 item = new 武林排名
                {
                    武林帮派名 = dBToDataTable.Rows[i]["FLD_BP"].ToString(),
                    武林人物名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                    武林正邪 = (int)dBToDataTable.Rows[i]["FLD_ZX"],
                    武林职业 = (int)dBToDataTable.Rows[i]["FLD_JOB"],
                    武林人物等级 = (int)dBToDataTable.Rows[i]["FLD_LEVEL"],
                    武林转职 = (int)dBToDataTable.Rows[i]["FLD_JOB_LEVEL"],
                    武林荣誉点 = (int)dBToDataTable.Rows[i]["FLD_RY"],
                    武林分区ID = dBToDataTable.Rows[i]["FLD_FQ"].ToString()
                };
                武林排名数据.Add(item);
            }
        }
        dBToDataTable.Dispose();
    }

    public void 荣誉讨伐排行()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable(string.Format("SELECT TOP 10  * FROM 荣誉讨伐排行 where FLD_FQ='" + MaPhanKhu + "'  Order By FLD_RY Desc"), "GameServer");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            讨伐排名数据.Clear();
            Form1.WriteLine(1, "Tải bảng xếp hạng vinh dự thảo phạt ---- Không có dữ liệu bảng xếp hạng vinh dự thảo phạt");
        }
        else
        {
            讨伐排名数据.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                讨伐排名 item = new 讨伐排名
                {
                    讨伐帮派名 = dBToDataTable.Rows[i]["FLD_BP"].ToString(),
                    讨伐人物名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                    讨伐正邪 = (int)dBToDataTable.Rows[i]["FLD_ZX"],
                    讨伐职业 = (int)dBToDataTable.Rows[i]["FLD_JOB"],
                    讨伐人物等级 = (int)dBToDataTable.Rows[i]["FLD_LEVEL"],
                    讨伐转职 = (int)dBToDataTable.Rows[i]["FLD_JOB_LEVEL"],
                    讨伐荣誉点 = (int)dBToDataTable.Rows[i]["FLD_RY"],
                    讨伐分区ID = dBToDataTable.Rows[i]["FLD_FQ"].ToString()
                };
                讨伐排名数据.Add(item);
            }
        }
        dBToDataTable.Dispose();
    }

    public void boss攻城怪物()
    {
        攻城怪物列表.Clear();
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_攻城BOSS", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载攻城BOSS数据出错----没有攻城BOSS数据");
        }
        else
        {
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                try
                {
                    int num = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    if (MonSter.TryGetValue(num, out var _) && num >= 10000)
                    {
                        攻城怪物 攻城怪物2 = new 攻城怪物
                        {
                            FLD_PID = num,
                            FLD_MID = (int)dBToDataTable.Rows[i]["FLD_MID"],
                            FLD_X = (int)dBToDataTable.Rows[i]["FLD_X"],
                            FLD_Y = (int)dBToDataTable.Rows[i]["FLD_Y"]
                        };
                        攻城怪物 item = 攻城怪物2;
                        攻城怪物列表.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "加载攻城BOSS数据  出错：" + ex);
                }
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_攻城BOSS ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public static double 获得队伍加成(组队Class 组队a)
    {
        double result = 0.0;
        switch (组队a.组队列表.Count)
        {
            case 1:
                result = 0.0;
                break;
            case 2:
                result = TangTiLeKhiToDoi2Nguoi;
                break;
            case 3:
                result = TangTiLeKhiToDoi3Nguoi;
                break;
            case 4:
                result = TangTiLeKhiToDoi4Nguoi;
                break;
            case 5:
                result = TangTiLeKhiToDoi5Nguoi;
                break;
            case 6:
                result = TangTiLeKhiToDoi6Nguoi;
                break;
            case 7:
                result = TangTiLeKhiToDoi7Nguoi;
                break;
            case 8:
                result = TangTiLeKhiToDoi8Nguoi;
                break;
        }
        Players players = 检查玩家name(组队a.队长);
        if (players != null)
        {
            foreach (Players value in 组队a.组队列表.Values)
            {
                if (!value.查找范围玩家(组队范围距离, players))
                {
                    return 0.0;
                }
            }
        }
        return result;
    }

    public static double 获得队伍暴率加成(组队Class 组队a)
    {
        double result = 0.0;
        switch (组队a.组队列表.Count)
        {
            case 1:
                result = 0.0;
                break;
            case 2:
                result = PhanTramTyLeRoiDoKhiNhom2Nguoi;
                break;
            case 3:
                result = PhanTramTyLeRoiDoKhiNhom3Nguoi;
                break;
            case 4:
                result = PhanTramTyLeRoiDoKhiNhom4Nguoi;
                break;
            case 5:
                result = PhanTramTyLeRoiDoKhiNhom5Nguoi;
                break;
            case 6:
                result = PhanTramTyLeRoiDoKhiNhom6Nguoi;
                break;
            case 7:
                result = PhanTramTyLeRoiDoKhiNhom7Nguoi;
                break;
            case 8:
                result = PhanTramTyLeRoiDoKhiNhom8Nguoi;
                break;
        }
        Players players = 检查玩家name(组队a.队长);
        if (players != null)
        {
            foreach (Players value in 组队a.组队列表.Values)
            {
                if (!value.查找范围玩家(组队范围距离, players))
                {
                    return 0.0;
                }
            }
        }
        return result;
    }

    public void boss伏魔洞怪物()
    {
        伏魔洞怪物列表.Clear();
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_伏魔洞", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载伏魔洞数据出错----没有伏魔洞数据");
        }
        else
        {
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                try
                {
                    int num = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    if (MonSter.TryGetValue(num, out var _) && num >= 10000)
                    {
                        伏魔洞怪物 伏魔洞怪物2 = new 伏魔洞怪物
                        {
                            ID = (int)dBToDataTable.Rows[i]["ID"],
                            FLD_PID = num,
                            FLD_MID = (int)dBToDataTable.Rows[i]["FLD_MID"],
                            FLD_X = (int)dBToDataTable.Rows[i]["FLD_X"],
                            FLD_Y = (int)dBToDataTable.Rows[i]["FLD_Y"]
                        };
                        伏魔洞怪物 item = 伏魔洞怪物2;
                        伏魔洞怪物列表.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "加载伏魔洞数据  出错：" + ex);
                }
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_伏魔洞 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void boss冰宫内城怪物()
    {
        冰宫内城怪物列表.Clear();
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_冰宫内城", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载冰宫内城数据出错----没有冰宫内城数据");
        }
        else
        {
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                try
                {
                    int num = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    if (MonSter.TryGetValue(num, out var _) && num >= 10000)
                    {
                        冰宫内城怪物 冰宫内城怪物2 = new 冰宫内城怪物
                        {
                            ID = (int)dBToDataTable.Rows[i]["ID"],
                            FLD_PID = num,
                            FLD_MID = (int)dBToDataTable.Rows[i]["FLD_MID"],
                            FLD_X = (int)dBToDataTable.Rows[i]["FLD_X"],
                            FLD_Y = (int)dBToDataTable.Rows[i]["FLD_Y"]
                        };
                        冰宫内城怪物 item = 冰宫内城怪物2;
                        冰宫内城怪物列表.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "加载冰宫内城数据  出错：" + ex);
                }
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_冰宫内城 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void boss活动副本怪物()
    {
        活动副本怪物列表.Clear();
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_活动副本", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载活动副本数据出错----没有冰宫内城数据");
        }
        else
        {
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                try
                {
                    int num = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    if (MonSter.TryGetValue(num, out var _) && num >= 10000)
                    {
                        活动副本怪物 活动副本怪物2 = new 活动副本怪物
                        {
                            ID = (int)dBToDataTable.Rows[i]["ID"],
                            FLD_PID = num,
                            FLD_MID = (int)dBToDataTable.Rows[i]["FLD_MID"],
                            FLD_X = (int)dBToDataTable.Rows[i]["FLD_X"],
                            FLD_Y = (int)dBToDataTable.Rows[i]["FLD_Y"]
                        };
                        活动副本怪物 item = 活动副本怪物2;
                        活动副本怪物列表.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "加载活动副本数据  出错：" + ex);
                }
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_活动副本 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set套装()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  ITMECLSS", "WebDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载套装物品完成----没有套装物品数据");
        }
        else
        {
            套装数据.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                套装数据.Add(new ItemSellClass
                {
                    ID = (int)dBToDataTable.Rows[i]["ID"],
                    Type = (int)dBToDataTable.Rows[i]["FLD_TYPE"],
                    Reside = (int)dBToDataTable.Rows[i]["FLD_RESIDE"],
                    name = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                    sql = dBToDataTable.Rows[i]["FLD_SQL"].ToString(),
                    Magic0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"],
                    Magic1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"],
                    Magic2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"],
                    Magic3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"],
                    Magic4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"],
                    Magic5 = (int)dBToDataTable.Rows[i]["FLD_MAGIC5"],
                    NJ = (int)dBToDataTable.Rows[i]["FLD_FJ_NJ"],
                    DAYS = (int)dBToDataTable.Rows[i]["FLD_DAYS"],
                    进化 = (int)dBToDataTable.Rows[i]["FLD_FJ_进化"],
                    觉醒 = (int)dBToDataTable.Rows[i]["FLD_FJ_觉醒"],
                    中级附魂 = (int)dBToDataTable.Rows[i]["FLD_FJ_中级附魂"],
                    BD = (int)dBToDataTable.Rows[i]["FLD_BD"]
                });
            }
            Form1.WriteLine(2, "加载套装物品  " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set反制气功()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_FZQG  ORDER  BY  FLD_PID", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载反制气功完成----没有反制气功数据");
        }
        else
        {
            反制气功List.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                反制气功总类 反制气功总类2 = new 反制气功总类
                {
                    反制气功ID = (int)dBToDataTable.Rows[i]["FLD_PID"],
					反制气功名 = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
					反制气功显示名 = GetLocalizedText("PublicDB", "TBL_XWWL_FZQG", dBToDataTable.Rows[i]["FLD_PID"], "FLD_NAME", dBToDataTable.Rows[i]["FLD_NAME"].ToString()),
                    反制气功位置 = (int)dBToDataTable.Rows[i]["FLD_INDEX"],
                    FLD_每点加成比率值 = (double)dBToDataTable.Rows[i]["FLD_每点加成比率值1"]
                };
                反制气功List.TryAdd(反制气功总类2.反制气功ID, 反制气功总类2);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_XWWL_FZQG ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void Set升天气功()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  升天气功  ORDER  BY  气功ID", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载升天气功完成----没有升天气功数据");
        }
        else
        {
            升天气功List.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                升天气功总类 升天气功总类2 = new 升天气功总类
                {
                    气功ID = (int)dBToDataTable.Rows[i]["气功ID"],
					气功名 = dBToDataTable.Rows[i]["气功名"].ToString(),
					气功显示名 = GetLocalizedText("PublicDB", "升天气功", dBToDataTable.Rows[i]["气功ID"], "气功名", dBToDataTable.Rows[i]["气功名"].ToString()),
                    物品ID = (int)dBToDataTable.Rows[i]["物品ID"],
                    人物职业1 = (int)dBToDataTable.Rows[i]["人物职业1"],
                    人物职业2 = (int)dBToDataTable.Rows[i]["人物职业2"],
                    人物职业3 = (int)dBToDataTable.Rows[i]["人物职业3"],
                    人物职业4 = (int)dBToDataTable.Rows[i]["人物职业4"],
                    人物职业5 = (int)dBToDataTable.Rows[i]["人物职业5"],
                    人物职业6 = (int)dBToDataTable.Rows[i]["人物职业6"],
                    人物职业7 = (int)dBToDataTable.Rows[i]["人物职业7"],
                    人物职业8 = (int)dBToDataTable.Rows[i]["人物职业8"],
                    人物职业9 = (int)dBToDataTable.Rows[i]["人物职业9"],
                    人物职业10 = (int)dBToDataTable.Rows[i]["人物职业10"],
                    人物职业11 = (int)dBToDataTable.Rows[i]["人物职业11"],
                    人物职业12 = (int)dBToDataTable.Rows[i]["人物职业12"],
                    人物职业13 = (int)dBToDataTable.Rows[i]["人物职业13"],
                    FLD_每点加成比率值 = (double)dBToDataTable.Rows[i]["FLD_每点加成比率值"]
                };
                升天气功List.TryAdd(升天气功总类2.气功ID, 升天气功总类2);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ 升天气功 ] hoàn tất : " + dBToDataTable.Rows.Count);
			int[] v25Job14QigongItems = new int[11] { 1000002200, 1000002201, 1000002202, 1000002203, 1000002204, 1000002205, 1000002206, 1000002207, 1000002208, 1000002209, 1000002210 };
			int v25MissingQigongItems = 0;
			string v25MissingQigongList = string.Empty;
			for (int j = 0; j < v25Job14QigongItems.Length; j++)
			{
				bool found = false;
				foreach (升天气功总类 qigong in 升天气功List.Values)
				{
					if (qigong.物品ID == v25Job14QigongItems[j]) { found = true; break; }
				}
				if (!found)
				{
					v25MissingQigongItems++;
					if (v25MissingQigongList.Length > 0) v25MissingQigongList += ",";
					v25MissingQigongList += v25Job14QigongItems[j].ToString();
				}
			}
			Form1.WriteLine(7, "V25JOB14_SKILL_CATALOG|phase=qigong_load|dbRows=" + dBToDataTable.Rows.Count + "|missingItems=" + v25MissingQigongItems + "|itemPids=" + v25MissingQigongList + "|source=升天气功+Client.YBi|policy=YBi_proven_rows_only");
        }
        dBToDataTable.Dispose();
    }

    public void 假人商店出售物品()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("Select * from TBL_假人出售物品", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载假人出售物品列表完成----没有假人出售物品列表数据");
        }
        else
        {
            假人出售物品列表.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                假人出售物品 假人出售物品 = new 假人出售物品
                {
                    Id = (int)dBToDataTable.Rows[i]["Id"],
                    ItemPid = (int)dBToDataTable.Rows[i]["ItemPid"],
                    金币最低 = long.Parse(dBToDataTable.Rows[i]["金钱最低"].ToString()),
                    金币最高 = long.Parse(dBToDataTable.Rows[i]["金钱最高"].ToString()),
                    FLD_MAGIC0 = (int)dBToDataTable.Rows[i]["FLD_MAGIC0"],
                    FLD_MAGIC1 = (int)dBToDataTable.Rows[i]["FLD_MAGIC1"],
                    FLD_MAGIC2 = (int)dBToDataTable.Rows[i]["FLD_MAGIC2"],
                    FLD_MAGIC3 = (int)dBToDataTable.Rows[i]["FLD_MAGIC3"],
                    FLD_MAGIC4 = (int)dBToDataTable.Rows[i]["FLD_MAGIC4"],
                    ItemTitle = dBToDataTable.Rows[i]["ItemTitle"].ToString(),
                    数量最小值 = (int)dBToDataTable.Rows[i]["数量最小值"],
                    数量最大值 = (int)dBToDataTable.Rows[i]["数量最大值"],
                    元宝最低 = (int)dBToDataTable.Rows[i]["元宝最低"],
                    元宝最高 = (int)dBToDataTable.Rows[i]["元宝最高"]
                };
                假人出售物品 item = 假人出售物品;
                假人出售物品列表.Add(item);
            }
            Form1.WriteLine(2, "Reload cơ sở dữ liệu [ TBL_假人出售物品 ] hoàn tất : " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void SetMonSter()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_MONSTER", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载怪物数据完成----没有怪物数据");
        }
        else
        {
            MonSter.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                try
                {
                    MonSterClss monSterClss = new MonSterClss
                    {
                        FLD_PID = (int)dBToDataTable.Rows[i]["FLD_PID"],
                        FLD_AT = (int)dBToDataTable.Rows[i]["FLD_AT"],
                        FLD_AUTO = (int)dBToDataTable.Rows[i]["FLD_AUTO"],
                        FLD_BOSS = (int)dBToDataTable.Rows[i]["FLD_BOSS"],
                        FLD_DF = (int)dBToDataTable.Rows[i]["FLD_DF"],
                        Level = (int)dBToDataTable.Rows[i]["FLD_LEVEL"],
                        Name = dBToDataTable.Rows[i]["FLD_NAME"].ToString(),
                        Rxjh_Exp = (int)dBToDataTable.Rows[i]["FLD_EXP"],
                        Rxjh_HP = (int)dBToDataTable.Rows[i]["FLD_HP"],
                        FLD_NPC = (int)dBToDataTable.Rows[i]["FLD_NPC"],
                        FLD_最小等级 = (int)dBToDataTable.Rows[i]["FLD_桃木等级小"],
                        FLD_最大等级 = (int)dBToDataTable.Rows[i]["FLD_桃木等级大"]
                    };
                    MonSter.TryAdd(monSterClss.FLD_PID, monSterClss);
                    if (Map == null || Map.Count <= 0)
                    {
                        continue;
                    }
                    foreach (MapClass value in Map.Values)
                    {
                        foreach (NpcClass value2 in value.npcTemplate.Values)
                        {
                            if (value2.FLD_PID == monSterClss.FLD_PID)
                            {
                                value2.FLD_AT = monSterClss.FLD_AT;
                                value2.FLD_DF = monSterClss.FLD_DF;
                                value2.Rxjh_Exp = monSterClss.Rxjh_Exp;
                                value2.FLD_AUTO = monSterClss.FLD_AUTO;
                                value2.FLD_BOSS = monSterClss.FLD_BOSS;
                                value2.Level = monSterClss.Level;
                                value2.Rxjh_HP = monSterClss.Rxjh_HP;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "加载怪物数据  出错：" + ex);
                }
            }
            Form1.WriteLine(2, "加载怪物数据完成  " + dBToDataTable.Rows.Count);
        }
        dBToDataTable.Dispose();
    }

    public void SetNpc()
    {
        DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  *  FROM  TBL_XWWL_NPC", "PublicDb");
        if (dBToDataTable == null)
        {
            return;
        }
        if (dBToDataTable.Rows.Count == 0)
        {
            Form1.WriteLine(2, "加载NPC数据出错----没有NPC数据");
        }
        else
        {
            Map.Clear();
            NpcList.Clear();
            for (int i = 0; i < dBToDataTable.Rows.Count; i++)
            {
                try
                {
                    int sourceDbIndex = dBToDataTable.Columns.Contains("FLD_INDEX") && dBToDataTable.Rows[i]["FLD_INDEX"] != DBNull.Value
                        ? Convert.ToInt32(dBToDataTable.Rows[i]["FLD_INDEX"])
                        : 0;
                    NpcClass npcClass = new NpcClass();
                    npcClass.FLD_PID = (int)dBToDataTable.Rows[i]["FLD_PID"];
                    if (MonSter.TryGetValue(npcClass.FLD_PID, out var value) && npcClass.FLD_PID >= 10000)
                    {
                        npcClass.Name = value.Name;
                        npcClass.Level = value.Level;
                        npcClass.Rxjh_Exp = value.Rxjh_Exp;
                        npcClass.IsNpc = value.FLD_NPC;
                        npcClass.Max_Rxjh_HP = value.Rxjh_HP;
                        npcClass.Rxjh_HP = value.Rxjh_HP;
                        npcClass.FLD_AT = value.FLD_AT;
                        npcClass.FLD_DF = value.FLD_DF;
                        npcClass.FLD_AUTO = value.FLD_AUTO;
                        npcClass.FLD_BOSS = value.FLD_BOSS;
                        npcClass.FLD_NEWTIME = (int)dBToDataTable.Rows[i]["FLD_NEWTIME"];
                    }
                    else
                    {
                        npcClass.Name = dBToDataTable.Rows[i]["FLD_NAME"].ToString();
                        npcClass.Level = 0;
                        npcClass.Rxjh_Exp = 0;
                        npcClass.IsNpc = 1;
                        npcClass.Max_Rxjh_HP = 32000;
                        npcClass.Rxjh_HP = 32000;
                        npcClass.FLD_AT = 0.0;
                        npcClass.FLD_DF = 0.0;
                        npcClass.FLD_AUTO = 0;
                        npcClass.FLD_BOSS = 0;
                        npcClass.FLD_NEWTIME = 0;
                    }
                    npcClass.Rxjh_Map = (int)dBToDataTable.Rows[i]["FLD_MID"];
                    npcClass.FLD_FACE1 = float.Parse(dBToDataTable.Rows[i]["FLD_FACE0"].ToString());
                    npcClass.FLD_FACE2 = float.Parse(dBToDataTable.Rows[i]["FLD_FACE"].ToString());
                    npcClass.Rxjh_X = float.Parse(dBToDataTable.Rows[i]["FLD_X"].ToString());
                    npcClass.Rxjh_Y = float.Parse(dBToDataTable.Rows[i]["FLD_Y"].ToString());
                    npcClass.Rxjh_Z = float.Parse(dBToDataTable.Rows[i]["FLD_Z"].ToString());
                    npcClass.Rxjh_cs_X = float.Parse(dBToDataTable.Rows[i]["FLD_X"].ToString());
                    npcClass.Rxjh_cs_Y = float.Parse(dBToDataTable.Rows[i]["FLD_Y"].ToString());
                    npcClass.Rxjh_cs_Z = float.Parse(dBToDataTable.Rows[i]["FLD_Z"].ToString());
                    npcClass.FLD_SFYJ = (int)dBToDataTable.Rows[i]["FLD_SFYJ"];
                    if (Map.TryGetValue(npcClass.Rxjh_Map, out var value2))
                    {
                        value2.add(npcClass);
                    }
                    else
                    {
                        value2 = new MapClass
                        {
                            MapID = npcClass.Rxjh_Map
                        };
                        value2.add(npcClass);
                        Map.TryAdd(value2.MapID, value2);
                    }
                    if (npcClass.Rxjh_Map == 101 && i < 64)
                    {
                        Form1.WriteLine(7, "V25NPC_ID_MAP|dbIndex=" + sourceDbIndex +
                            "|runtimeEntity=" + npcClass.FLD_INDEX + "|pid=" + npcClass.FLD_PID +
                            "|isNpc=" + npcClass.IsNpc + "|map=" + npcClass.Rxjh_Map +
                            "|x=" + npcClass.Rxjh_X + "|z=" + npcClass.Rxjh_Z + "|y=" + npcClass.Rxjh_Y +
                            "|source=LoadNpcDataCore");
                    }
                    if (npcClass.IsNpc == 0)
                    {
                        switch (npcClass.Rxjh_Map)
                        {
                            case 101:
                                if (npcClass.Level > 0 && npcClass.Level < 30)
                                {
                                    一转地图.Add(npcClass);
                                }
                                break;
                            case 201:
                            case 301:
                            case 601:
                            case 701:
                                二转地图.Add(npcClass);
                                break;
                            case 1001:
                            case 1101:
                            case 1301:
                            case 1701:
                                三转地图.Add(npcClass);
                                break;
                            case 1401:
                            case 1501:
                            case 1801:
                            case 1901:
                                四转地图.Add(npcClass);
                                break;
                            case 2101:
                            case 2201:
                                五转地图.Add(npcClass);
                                break;
                            case 5001:
                                六转地图.Add(npcClass);
                                break;
                            case 6001:
                                七转地图.Add(npcClass);
                                break;
                            case 25100:
                                八转地图.Add(npcClass);
                                break;
                            case 26000:
                                九转地图.Add(npcClass);
                                break;
                            case 26100:
                                十转地图.Add(npcClass);
                                break;
                            case 26200:
                                十一转地图.Add(npcClass);
                                break;
                        }
                    }
                    if (npcClass.FLD_PID >= 10000)
                    {
                        try
                        {
                            if (!NpcList.ContainsKey(npcClass.FLD_PID))
                            {
                                NpcList.TryAdd(npcClass.FLD_PID, npcClass);
                            }
                        }
                        catch
                        {
                            goto end_IL_0063;
                        }
                    }
                    // Static NPCs must never retain the movement/attack timers.
                    // PID 3 and PID 5 are used by town NPCs as well as monster
                    // templates, so excluding those PIDs left Bình Thập Chỉ,
                    // Đao Kiếm Tiếu and Kim Hương Ngọc free to wander.  The
                    // constructor now starts timers disabled; this finalizes
                    // the state after every DB field has been assigned.
                    if (npcClass.IsNpc == 1)
                    {
                        if (npcClass.自动移动 != null)
                        {
                            npcClass.自动移动.Enabled = false;
                            npcClass.自动移动.Close();
                            npcClass.自动移动.Dispose();
                            npcClass.自动移动 = null;
                        }
                        if (npcClass.自动攻击 != null)
                        {
                            npcClass.自动攻击.Enabled = false;
                            npcClass.自动攻击.Close();
                            npcClass.自动攻击.Dispose();
                            npcClass.自动攻击 = null;
                        }
                        if (npcClass.自动复活 != null)
                        {
                            npcClass.自动复活.Enabled = false;
                        }
                        Form1.WriteLine(7, "V25NPC_STATIC_LOCK|entity=" + npcClass.FLD_INDEX + "|pid=" + npcClass.FLD_PID + "|name=" + (npcClass.Name ?? "").Replace("|", "/") + "|map=" + npcClass.Rxjh_Map + "|x=" + npcClass.Rxjh_cs_X.ToString("F2") + "|y=" + npcClass.Rxjh_cs_Y.ToString("F2") + "|moveTimer=disabled|attackTimer=disabled");
                    }
                    else if (npcClass.IsNpc == 0 && npcClass.自动移动 != null)
                    {
                        // Monsters may move, but only after all coordinates and
                        // template fields have been populated.
                        npcClass.自动移动.Enabled = true;
                    }
                end_IL_0063:;
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "加载NPC数据出错：" + ex);
                }
            }
			int loadedStaticNpc = 0;
			int loadedMonster = 0;
			int loadedMap101StaticNpc = 0;
			int loadedMap101Monster = 0;
			if (Map != null)
			{
				foreach (MapClass loadedMap in Map.Values)
				{
					foreach (NpcClass loadedNpc in loadedMap.npcTemplate.Values)
					{
						if (loadedNpc.IsNpc == 1)
						{
							loadedStaticNpc++;
							if (loadedMap.MapID == 101)
							{
								loadedMap101StaticNpc++;
							}
						}
						else
						{
							loadedMonster++;
							if (loadedMap.MapID == 101)
							{
								loadedMap101Monster++;
							}
						}
					}
				}
			}
			Form1.WriteLine(2, "加载NPC数据完成" + dBToDataTable.Rows.Count);
			Form1.WriteLine(7, "V25NPC_DB_LOAD|table=TBL_XWWL_NPC|rows=" + dBToDataTable.Rows.Count +
				"|loadedStaticNpc=" + loadedStaticNpc + "|loadedMonster=" + loadedMonster +
				"|map101StaticNpc=" + loadedMap101StaticNpc + "|map101Monster=" + loadedMap101Monster +
				"|monsterDefinitions=" + ((MonSter == null) ? 0 : MonSter.Count) +
				"|classification=NpcClass.IsNpc(1=staticNpc,0=monster)");
        }
        dBToDataTable.Dispose();
    }

    public static void delNpc(int mapp, int Npcid)
    {
        try
        {
            List<NpcClass> list = new List<NpcClass>();
            foreach (NpcClass value in MapClass.GetnpcTemplate(mapp).Values)
            {
                if (value.FLD_PID == Npcid)
                {
                    list.Add(value);
                }
            }
            if (list == null)
            {
                return;
            }
            foreach (NpcClass item in list)
            {
                item.Dispose();
            }
            list.Clear();
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "删除怪  [" + Npcid + "]出错：" + ex);
        }
    }

    public static void delBoss(int mapp, int Npcid)
    {
        try
        {
            List<NpcClass> list = new List<NpcClass>();
            foreach (NpcClass value in MapClass.GetnpcTemplate(mapp).Values)
            {
                if (value.FLD_PID == Npcid)
                {
                    list.Add(value);
                }
            }
            if (list == null)
            {
                return;
            }
            foreach (NpcClass item in list)
            {
                item.发送怪物一次性死亡数据();
            }
            list.Clear();
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "删除怪  [" + Npcid + "]出错：" + ex);
        }
    }

    public static NpcClass AddBossEveNpc(int Npcid, float x, float y, int mapp)
    {
        try
        {
            if (MonSter.TryGetValue(Npcid, out var value))
            {
                NpcClass npcClass = new NpcClass
                {
                    FLD_PID = value.FLD_PID,
                    Name = value.Name,
                    Level = value.Level,
                    Rxjh_Exp = value.Rxjh_Exp,
                    Rxjh_X = x,
                    Rxjh_Y = y,
                    Rxjh_Z = 15f,
                    Rxjh_cs_X = x,
                    Rxjh_cs_Y = y,
                    Rxjh_cs_Z = 15f,
                    Rxjh_Map = mapp,
                    IsNpc = 0,
                    FLD_FACE1 = 0f,
                    FLD_FACE2 = 0f,
                    Max_Rxjh_HP = value.Rxjh_HP,
                    Rxjh_HP = value.Rxjh_HP,
                    FLD_AT = value.FLD_AT,
                    FLD_DF = value.FLD_DF,
                    FLD_AUTO = value.FLD_AUTO,
                    FLD_BOSS = value.FLD_BOSS,
                    一次性怪 = true
                };
                if (Map.TryGetValue(npcClass.Rxjh_Map, out var value2))
                {
                    value2.add(npcClass);
                }
                else
                {
                    value2 = new MapClass
                    {
                        MapID = npcClass.Rxjh_Map
                    };
                    value2.add(npcClass);
                    Map.TryAdd(value2.MapID, value2);
                }
                npcClass.获取范围玩家发送增加数据包();
                Thread.Sleep(1);
                return npcClass;
            }
            return null;
        }
        catch (Exception ex)
        {
            string text = "增加BOSS攻城怪 [";
            string text2 = Npcid.ToString();
            string text3 = "]出错：";
            Form1.WriteLine(2, text + text2 + text3 + ex);
            return null;
        }
    }

    public static void AddNpc(int Npcid, float x, float y, int mapp)
    {
        try
        {
            if (MonSter.TryGetValue(Npcid, out var value))
            {
                NpcClass npcClass = new NpcClass
                {
                    FLD_PID = value.FLD_PID,
                    Name = value.Name,
                    Level = value.Level,
                    Rxjh_Exp = value.Rxjh_Exp,
                    Rxjh_X = x,
                    Rxjh_Y = y,
                    Rxjh_Z = 15f,
                    Rxjh_cs_X = x,
                    Rxjh_cs_Y = y,
                    Rxjh_cs_Z = 15f,
                    Rxjh_Map = mapp,
                    IsNpc = 0,
                    FLD_FACE1 = 0f,
                    FLD_FACE2 = 0f,
                    Max_Rxjh_HP = value.Rxjh_HP,
                    Rxjh_HP = value.Rxjh_HP,
                    FLD_AT = value.FLD_AT,
                    FLD_DF = value.FLD_DF,
                    FLD_AUTO = value.FLD_AUTO,
                    FLD_BOSS = ((mapp == 101 || mapp == 41001 || mapp == 29000) ? 1 : value.FLD_BOSS),
                    FLD_NEWTIME = 10,
                    一次性怪 = true
                };
                if (Map.TryGetValue(npcClass.Rxjh_Map, out var value2))
                {
                    value2.add(npcClass);
                }
                else
                {
                    MapClass mapClass = new MapClass
                    {
                        MapID = npcClass.Rxjh_Map
                    };
                    mapClass.add(npcClass);
                    Map.TryAdd(mapClass.MapID, mapClass);
                }
                npcClass.获取范围玩家发送增加数据包();
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "增加怪  [" + Npcid + "]出错：" + ex);
        }
    }

    public static void AddNpcboss(int Npcid, float x, float y, int mapp)
    {
        try
        {
            if (MonSter.TryGetValue(Npcid, out var value))
            {
                NpcClass npcClass = new NpcClass
                {
                    FLD_PID = value.FLD_PID,
                    Name = value.Name,
                    Level = value.Level,
                    Rxjh_Exp = value.Rxjh_Exp,
                    Rxjh_X = x,
                    Rxjh_Y = y,
                    Rxjh_Z = 15f,
                    Rxjh_cs_X = x,
                    Rxjh_cs_Y = y,
                    Rxjh_cs_Z = 15f,
                    Rxjh_Map = mapp,
                    IsNpc = 0,
                    FLD_FACE1 = 0f,
                    FLD_FACE2 = 0f,
                    Max_Rxjh_HP = value.Rxjh_HP,
                    Rxjh_HP = value.Rxjh_HP,
                    FLD_AT = value.FLD_AT,
                    FLD_DF = value.FLD_DF,
                    FLD_AUTO = value.FLD_AUTO,
                    FLD_BOSS = ((mapp == 101 || mapp == 801 || mapp == 41001) ? 1 : value.FLD_BOSS),
                    FLD_NEWTIME = 10,
                    一次性怪 = true
                };
                if (Map.TryGetValue(npcClass.Rxjh_Map, out var value2))
                {
                    value2.add(npcClass);
                }
                else
                {
                    MapClass mapClass = new MapClass
                    {
                        MapID = npcClass.Rxjh_Map
                    };
                    mapClass.add(npcClass);
                    Map.TryAdd(mapClass.MapID, mapClass);
                }
                npcClass.获取范围玩家发送增加数据包();
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "增加怪  [" + Npcid + "]出错：" + ex);
        }
    }

    public static NpcClass AddNpc(int FLD_PID, float Rxjh_cs_X, float Rxjh_cs_Y, int Rxjh_Map, int FLD_FACE1, int FLD_FACE2, bool 一次性怪, int 刷新时间)
    {
        try
        {
            if (MonSter.TryGetValue(FLD_PID, out var value))
            {
                NpcClass npcClass = new NpcClass
                {
                    FLD_PID = value.FLD_PID,
                    Name = value.Name,
                    Level = value.Level,
                    Rxjh_Exp = value.Rxjh_Exp,
                    Rxjh_X = Rxjh_cs_X,
                    Rxjh_Y = Rxjh_cs_Y,
                    Rxjh_Z = 15f,
                    Rxjh_cs_X = Rxjh_cs_X,
                    Rxjh_cs_Y = Rxjh_cs_Y,
                    Rxjh_cs_Z = 15f,
                    Rxjh_Map = Rxjh_Map,
                    IsNpc = 0,
                    FLD_FACE1 = FLD_FACE1,
                    FLD_FACE2 = FLD_FACE2,
                    Max_Rxjh_HP = value.Rxjh_HP,
                    Rxjh_HP = value.Rxjh_HP,
                    FLD_AT = value.FLD_AT,
                    FLD_DF = value.FLD_DF,
                    FLD_AUTO = value.FLD_AUTO,
                    FLD_BOSS = value.FLD_BOSS,
                    一次性怪 = 一次性怪,
                    FLD_NEWTIME = 刷新时间
                };
                if (Map.TryGetValue(npcClass.Rxjh_Map, out var value2))
                {
                    value2.add(npcClass);
                }
                else
                {
                    MapClass mapClass = new MapClass
                    {
                        MapID = npcClass.Rxjh_Map
                    };
                    mapClass.add(npcClass);
                    Map.TryAdd(mapClass.MapID, mapClass);
                }
                npcClass.获取范围玩家发送增加数据包();
                return npcClass;
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "增加怪  [" + FLD_PID + "]出错：" + ex.ToString());
        }
        return null;
    }

    public static void SerNpc(int Npcid, float x, float y, int mapp)
    {
        try
        {
            string text = "在MONSTER表,修改血,攻,防,等级,经验,主动BOSS";
            if (MonSter.TryGetValue(Npcid, out var value))
            {
                NpcClass npcClass = new NpcClass
                {
                    FLD_PID = value.FLD_PID,
                    Name = value.Name,
                    Level = value.Level,
                    Rxjh_Exp = value.Rxjh_Exp,
                    Rxjh_X = x,
                    Rxjh_Y = y,
                    Rxjh_Z = 15f,
                    Rxjh_cs_X = x,
                    Rxjh_cs_Y = y,
                    Rxjh_cs_Z = 15f,
                    Rxjh_Map = mapp,
                    IsNpc = 0,
                    FLD_FACE1 = 0f,
                    FLD_FACE2 = 0f,
                    Max_Rxjh_HP = value.Rxjh_HP,
                    Rxjh_HP = value.Rxjh_HP,
                    FLD_AT = value.FLD_AT,
                    FLD_DF = value.FLD_DF,
                    FLD_AUTO = value.FLD_AUTO,
                    FLD_BOSS = value.FLD_BOSS,
                    FLD_NEWTIME = 10,
                    FLD_SFYJ = 0
                };
                if (Map.TryGetValue(npcClass.Rxjh_Map, out var value2))
                {
                    value2.add(npcClass);
                }
                else
                {
                    MapClass mapClass = new MapClass
                    {
                        MapID = npcClass.Rxjh_Map
                    };
                    mapClass.add(npcClass);
                    Map.TryAdd(mapClass.MapID, mapClass);
                }
                npcClass.获取范围玩家发送增加数据包();
                DBA.ExeSqlCommand($"INSERT INTO TBL_XWWL_NPC(FLD_PID,FLD_X,FLD_Y,FLD_Z,FLD_FACE0,FLD_FACE,FLD_MID,FLD_NAME,FLD_HP,FLD_AT,FLD_DF,FLD_NPC,FLD_NEWTIME,FLD_LEVEL,FLD_EXP,FLD_SFYJ,FLD_备注)VALUES ({npcClass.FLD_PID},{x},{y},{15},{0},{0},{npcClass.Rxjh_Map},'{npcClass.Name}',{npcClass.Max_Rxjh_HP},{npcClass.FLD_AT},{npcClass.FLD_DF},{0},{10},{npcClass.Level},{npcClass.Rxjh_Exp},{0},'{text}')", "PublicDb");
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "增加怪[" + Npcid + "]出错：" + ex);
        }
    }

    public static int SerNpc刷怪(int Npcid, float x, float y, int mapp)
    {
        try
        {
            string text = "在MONSTER表,修改血,攻,防,等级,经验,主动BOSS";
            if (MonSter.TryGetValue(Npcid, out var value))
            {
                NpcClass npcClass = new NpcClass
                {
                    FLD_PID = value.FLD_PID,
                    Name = value.Name,
                    Level = value.Level,
                    Rxjh_Exp = value.Rxjh_Exp,
                    Rxjh_X = x,
                    Rxjh_Y = y,
                    Rxjh_Z = 15f,
                    Rxjh_cs_X = x,
                    Rxjh_cs_Y = y,
                    Rxjh_cs_Z = 15f,
                    Rxjh_Map = mapp,
                    IsNpc = 0,
                    FLD_FACE1 = 0f,
                    FLD_FACE2 = 0f,
                    Max_Rxjh_HP = value.Rxjh_HP,
                    Rxjh_HP = value.Rxjh_HP,
                    FLD_AT = value.FLD_AT,
                    FLD_DF = value.FLD_DF,
                    FLD_AUTO = value.FLD_AUTO,
                    FLD_BOSS = value.FLD_BOSS,
                    FLD_NEWTIME = 10,
                    FLD_SFYJ = 0
                };
                if (Map.TryGetValue(npcClass.Rxjh_Map, out var value2))
                {
                    value2.add(npcClass);
                }
                else
                {
                    MapClass mapClass = new MapClass
                    {
                        MapID = npcClass.Rxjh_Map
                    };
                    mapClass.add(npcClass);
                    Map.TryAdd(mapClass.MapID, mapClass);
                }
                npcClass.获取范围玩家发送增加数据包();
                DBA.ExeSqlCommand($"INSERT INTO TBL_XWWL_NPC(FLD_PID,FLD_X,FLD_Y,FLD_Z,FLD_FACE0,FLD_FACE,FLD_MID,FLD_NAME,FLD_HP,FLD_AT,FLD_DF,FLD_NPC,FLD_NEWTIME,FLD_LEVEL,FLD_EXP,FLD_SFYJ,FLD_备注)VALUES ({npcClass.FLD_PID},{x},{y},{15},{0},{0},{npcClass.Rxjh_Map},'{npcClass.Name}',{npcClass.Max_Rxjh_HP},{npcClass.FLD_AT},{npcClass.FLD_DF},{0},{10},{npcClass.Level},{npcClass.Rxjh_Exp},{0},'{text}')", "PublicDb");
            }
        }
        catch (Exception ex)
        {
            Form1.WriteLine(2, "增加怪[" + Npcid + "]出错：" + ex);
        }
        return -1;
    }

    public static void ProcessSqlQueue()
    {
        try
        {
            if (jlMsg == 1)
            {
                Form1.WriteLine(0, "ProcessSqlQueue111()");
            }
            while (SqlPool.Count > 0)
            {
                if (jlMsg == 1)
                {
                    Form1.WriteLine(0, "ProcessSqlQueue");
                }
                DbPoolClass dbPoolClass = (DbPoolClass)SqlPool.Dequeue();
                try
                {
                    if (DbPoolClass.DbPoolClassRun(dbPoolClass.Conn, dbPoolClass.Sql, dbPoolClass.Prams, dbPoolClass.Type, dbPoolClass.名字) == -1)
                    {
                        Players players = 检查玩家name(dbPoolClass.名字);
                        if (players != null)
                        {
                            RxjhClass.卡号记录(players.Userid, players.UserName, "卡数据队列5", players.Player_Job, MaPhanKhu);
                            players.Client.Dispose();
                        }
                        Form1.WriteLine(1, "ProcessSqlQueue()2 数据库连接出错 " + SqlPool.Count);
                    }
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "ProcessSqlQueue()1出错 " + ex);
                }
            }
        }
        catch (Exception ex2)
        {
            Form1.WriteLine(1, "ProcessSqlQueue()出错 " + ex2);
        }
    }

    public static void ZRape()
    {
        foreach (Players value in allConnectedChars.Values)
        {
            xiaoliu = "";
            SHA1 sHA = SHA1.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(value.UserName);
            byte[] array = sHA.ComputeHash(bytes);
            byte[] array2 = array;
            byte[] array3 = array2;
            foreach (byte b in array3)
            {
                xiaoliu += b.ToString("X2");
            }
        }
    }

    public static bool 是否讨伐副本危险区域(Players player)
    {
        if (player.NhanVatToaDo_BanDo == 43001 && player.NhanVatToaDo_X < 270f && player.NhanVatToaDo_X > -270f && player.NhanVatToaDo_Y < 110f && player.NhanVatToaDo_Y > -450f)
        {
            return true;
        }
        return false;
    }

    public static int GetRandomSeed()
    {
        byte[] array = new byte[4];
        new RNGCryptoServiceProvider().GetBytes(array);
        return BitConverter.ToInt32(array, 0);
    }

    public static void 异常状态效果(Players player, int 人物全服ID, int 异常ID, int 开关, int 异常数量, int 时间)
    {
        if (jlMsg == 1)
        {
            Form1.WriteLine(17, "异常状态类-状态效果");
        }
        byte[] array = Converter.hexStringToByte("AA553E00D3044015380000000000D30400001C000000010000000000000000000000000000000000000000000000000000000000000000000000000000000000000055AA");
        Buffer.BlockCopy(BitConverter.GetBytes(异常ID), 0, array, 18, 4);
        Buffer.BlockCopy(BitConverter.GetBytes(异常ID), 0, array, 58, 4);
        Buffer.BlockCopy(BitConverter.GetBytes(开关), 0, array, 22, 4);
        Buffer.BlockCopy(BitConverter.GetBytes(开关), 0, array, 62, 4);
        Buffer.BlockCopy(BitConverter.GetBytes(时间), 0, array, 38, 4);
        Buffer.BlockCopy(BitConverter.GetBytes(异常数量), 0, array, 42, 4);
        if (人物全服ID < 10000)
        {
            Players players = 检查玩家世界ID(人物全服ID);
            if (players != null)
            {
                Buffer.BlockCopy(BitConverter.GetBytes(players.ID_ToanServerCuaNhanVat), 0, array, 14, 2);
                Buffer.BlockCopy(BitConverter.GetBytes(players.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
                if (players.Client != null)
                {
                    players.Client.Send多包(array, array.Length);
                }
                players.发送当前范围广播数据多包(array, array.Length);
            }
        }
        else
        {
            NpcClass npc = MapClass.GetNpc(player.NhanVatToaDo_BanDo, 人物全服ID);
            if (npc != null)
            {
                Buffer.BlockCopy(BitConverter.GetBytes(npc.FLD_INDEX), 0, array, 14, 2);
                Buffer.BlockCopy(BitConverter.GetBytes(npc.FLD_INDEX), 0, array, 4, 2);
                npc.广播数据(array, array.Length);
            }
        }
    }

    public static int GetValue(int pid, int type)
    {
        int result = 0;
        try
        {
            switch (pid)
            {
                case 800000062:
                    {
                        int num13 = RNG.Next(0, 110);
                        int num14 = 1;
                        string text9 = ((type == 2) ? ((num13 < 0 || num13 >= 40) ? "11" : "2") : ((num13 >= 0 && num13 < 40) ? "2" : ((num13 >= 40 && num13 < 50) ? "3" : ((num13 >= 50 && num13 < 60) ? "4" : ((num13 < 60 || num13 >= 70) ? "11" : "6")))));
                        switch (type)
                        {
                            case 1:
                                if (text9 == null)
                                {
                                    break;
                                }
                                switch (text9)
                                {
                                    case "11":
                                        num14 = RNG.Next(23, 45);
                                        if (num14 % 2 != 0)
                                        {
                                            num14--;
                                        }
                                        break;
                                    case "6":
                                        num14 = RNG.Next(1, 10);
                                        break;
                                    case "4":
                                        num14 = RNG.Next(17, 36);
                                        if (num14 % 2 != 0)
                                        {
                                            num14--;
                                        }
                                        break;
                                    case "3":
                                        num14 = RNG.Next(30, 60);
                                        if (num14 % 2 != 0)
                                        {
                                            num14--;
                                        }
                                        break;
                                    case "2":
                                        num14 = RNG.Next(5, 9);
                                        break;
                                }
                                break;
                            case 2:
                                {
                                    string text10 = text9;
                                    string text11 = text10;
                                    if (!(text11 == "11"))
                                    {
                                        if (text11 == "2")
                                        {
                                            num14 = RNG.Next(11, 15);
                                        }
                                        break;
                                    }
                                    num14 = RNG.Next(80, 100);
                                    if (num14 >= 80 && num14 < 83)
                                    {
                                        num14 = 80;
                                    }
                                    else if (num14 >= 83 && num14 < 86)
                                    {
                                        num14 = 80;
                                    }
                                    else if (num14 >= 86 && num14 < 89)
                                    {
                                        num14 = 85;
                                    }
                                    else if (num14 >= 89 && num14 < 92)
                                    {
                                        num14 = 85;
                                    }
                                    else if (num14 >= 92 && num14 < 95)
                                    {
                                        num14 = 90;
                                    }
                                    else if (num14 >= 95 && num14 < 98)
                                    {
                                        num14 = 95;
                                    }
                                    else if (num14 >= 98 && num14 <= 100)
                                    {
                                        num14 = 100;
                                    }
                                    if (num14 != 85 && num14 != 95 && num14 % 2 != 0)
                                    {
                                        num14--;
                                    }
                                    break;
                                }
                            case 3:
                            case 4:
                            case 5:
                            case 6:
                                if (text9 == null)
                                {
                                    break;
                                }
                                switch (text9)
                                {
                                    case "11":
                                        num14 = RNG.Next(76, 100);
                                        if (num14 > 80 && num14 <= 83)
                                        {
                                            num14 = 80;
                                        }
                                        else if (num14 > 83 && num14 <= 86)
                                        {
                                            num14 = 80;
                                        }
                                        else if (num14 > 86 && num14 <= 89)
                                        {
                                            num14 = 85;
                                        }
                                        else if (num14 > 89 && num14 <= 92)
                                        {
                                            num14 = 90;
                                        }
                                        else if (num14 > 92 && num14 <= 95)
                                        {
                                            num14 = 90;
                                        }
                                        else if (num14 > 95 && num14 <= 98)
                                        {
                                            num14 = 95;
                                        }
                                        else if (num14 > 98 && num14 <= 100)
                                        {
                                            num14 = 95;
                                        }
                                        if (num14 != 85 && num14 != 95 && num14 % 2 != 0)
                                        {
                                            num14--;
                                        }
                                        break;
                                    case "6":
                                        num14 = RNG.Next(3, 10);
                                        break;
                                    case "4":
                                        num14 = RNG.Next(35, 50);
                                        if (num14 % 2 != 0)
                                        {
                                            num14--;
                                        }
                                        break;
                                    case "3":
                                        num14 = RNG.Next(50, 80);
                                        if (num14 % 2 != 0)
                                        {
                                            num14--;
                                        }
                                        break;
                                    case "2":
                                        num14 = RNG.Next(10, 14);
                                        break;
                                }
                                break;
                        }
                        result = int.Parse(text9) * 100000 + num14;
                        break;
                    }
                case 800000061:
                    {
                        int num9 = RNG.Next(0, 120);
                        int num10 = 1;
                        string text5 = ((type == 2) ? ((num9 >= 0 && num9 < 55) ? "1" : ((num9 < 55 || num9 >= 110) ? "8" : "7")) : ((num9 >= 0 && num9 < 30) ? "1" : ((num9 >= 30 && num9 < 40) ? "3" : ((num9 >= 40 && num9 < 45) ? "4" : ((num9 >= 45 && num9 < 50) ? "5" : ((num9 >= 50 && num9 < 110) ? "7" : ((num9 < 110 || num9 >= 115) ? "10" : "8")))))));
                        switch (type)
                        {
                            case 1:
                                switch (text5)
                                {
                                    case "4":
                                        num10 = RNG.Next(20, 25);
                                        if (num10 % 2 != 0)
                                        {
                                            num10--;
                                        }
                                        break;
                                    case "5":
                                        num10 = RNG.Next(1, 10);
                                        break;
                                    case "10":
                                        num10 = RNG.Next(10, 25);
                                        break;
                                    case "1":
                                        num10 = RNG.Next(10, 20);
                                        break;
                                    case "7":
                                        num10 = RNG.Next(15, 25);
                                        break;
                                    case "8":
                                        num10 = 1;
                                        break;
                                    case "3":
                                        num10 = RNG.Next(50, 70);
                                        if (num10 % 2 != 0)
                                        {
                                            num10--;
                                        }
                                        break;
                                }
                                break;
                            case 2:
                                if (text5 != null)
                                {
                                    switch (text5)
                                    {
                                        case "8":
                                            num10 = 2;
                                            break;
                                        case "7":
                                            num10 = RNG.Next(30, 35);
                                            break;
                                        case "1":
                                            num10 = RNG.Next(20, 25);
                                            break;
                                    }
                                }
                                break;
                            case 3:
                            case 4:
                            case 5:
                            case 6:
                                switch (text5)
                                {
                                    case "4":
                                        num10 = RNG.Next(25, 50);
                                        if (num10 % 2 != 0)
                                        {
                                            num10--;
                                        }
                                        break;
                                    case "5":
                                        num10 = RNG.Next(5, 10);
                                        break;
                                    case "10":
                                        num10 = RNG.Next(15, 25);
                                        break;
                                    case "1":
                                        num10 = RNG.Next(15, 24);
                                        break;
                                    case "7":
                                        num10 = RNG.Next(15, 34);
                                        break;
                                    case "8":
                                        num10 = RNG.Next(1, 2);
                                        break;
                                    case "3":
                                        num10 = RNG.Next(50, 80);
                                        if (num10 % 2 != 0)
                                        {
                                            num10--;
                                        }
                                        break;
                                }
                                break;
                        }
                        result = int.Parse(text5) * 100000 + num10;
                        break;
                    }
                case 800000001:
                case 800000011:
                    {
                        int num7 = RNG.Next(0, 120);
                        int num8 = 1;
                        string text4 = ((num7 >= 0 && num7 < 50) ? "1" : ((num7 >= 50 && num7 < 55) ? "3" : ((num7 >= 55 && num7 < 60) ? "4" : ((num7 >= 60 && num7 < 65) ? "5" : ((num7 >= 65 && num7 < 100) ? "7" : ((num7 < 100 || num7 >= 110) ? "10" : "8"))))));
                        switch (type)
                        {
                            case 2:
                            case 3:
                            case 4:
                            case 5:
                            case 6:
                                switch (text4)
                                {
                                    case "4":
                                        num8 = RNG.Next(25, 36);
                                        if (num8 % 2 != 0)
                                        {
                                            num8--;
                                        }
                                        break;
                                    case "5":
                                        num8 = RNG.Next(5, 10);
                                        break;
                                    case "10":
                                        num8 = RNG.Next(10, 25);
                                        break;
                                    case "1":
                                        num8 = RNG.Next(8, 15);
                                        break;
                                    case "7":
                                        num8 = RNG.Next(20, 25);
                                        break;
                                    case "8":
                                        num8 = RNG.Next(1, 2);
                                        break;
                                    case "3":
                                        num8 = RNG.Next(20, 40);
                                        if (num8 % 2 != 0)
                                        {
                                            num8--;
                                        }
                                        break;
                                }
                                break;
                            case 1:
                                switch (text4)
                                {
                                    case "4":
                                        num8 = RNG.Next(15, 25);
                                        if (num8 % 2 != 0)
                                        {
                                            num8--;
                                        }
                                        break;
                                    case "5":
                                        num8 = RNG.Next(1, 10);
                                        break;
                                    case "10":
                                        num8 = RNG.Next(20, 25);
                                        break;
                                    case "1":
                                        num8 = RNG.Next(5, 10);
                                        break;
                                    case "7":
                                        num8 = RNG.Next(15, 22);
                                        break;
                                    case "8":
                                        num8 = 1;
                                        break;
                                    case "3":
                                        num8 = RNG.Next(25, 30);
                                        if (num8 % 2 != 0)
                                        {
                                            num8--;
                                        }
                                        break;
                                }
                                break;
                        }
                        result = int.Parse(text4) * 100000 + num8;
                        break;
                    }
                case 800000002:
                case 800000012:
                    {
                        int num15 = RNG.Next(0, 100);
                        int num16 = 1;
                        string text12 = ((num15 >= 0 && num15 < 75) ? "2" : ((num15 >= 75 && num15 < 80) ? "3" : ((num15 >= 80 && num15 < 85) ? "4" : ((num15 < 85 || num15 >= 90) ? "11" : "6"))));
                        switch (type)
                        {
                            case 2:
                            case 3:
                            case 4:
                            case 5:
                            case 6:
                                if (text12 == null)
                                {
                                    break;
                                }
                                switch (text12)
                                {
                                    case "11":
                                        num16 = RNG.Next(35, 45);
                                        if (num16 % 2 != 0)
                                        {
                                            num16--;
                                        }
                                        break;
                                    case "6":
                                        num16 = RNG.Next(5, 10);
                                        break;
                                    case "4":
                                        num16 = RNG.Next(25, 50);
                                        if (num16 % 2 != 0)
                                        {
                                            num16--;
                                        }
                                        break;
                                    case "3":
                                        num16 = RNG.Next(25, 50);
                                        if (num16 % 2 != 0)
                                        {
                                            num16--;
                                        }
                                        break;
                                    case "2":
                                        num16 = RNG.Next(6, 10);
                                        break;
                                }
                                break;
                            case 1:
                                if (text12 == null)
                                {
                                    break;
                                }
                                switch (text12)
                                {
                                    case "11":
                                        num16 = RNG.Next(2, 35);
                                        if (num16 % 2 != 0)
                                        {
                                            num16--;
                                        }
                                        break;
                                    case "6":
                                        num16 = RNG.Next(1, 10);
                                        break;
                                    case "4":
                                        num16 = RNG.Next(20, 36);
                                        if (num16 % 2 != 0)
                                        {
                                            num16--;
                                        }
                                        break;
                                    case "3":
                                        num16 = RNG.Next(20, 40);
                                        if (num16 % 2 != 0)
                                        {
                                            num16--;
                                        }
                                        break;
                                    case "2":
                                        num16 = RNG.Next(4, 8);
                                        break;
                                }
                                break;
                        }
                        result = int.Parse(text12) * 100000 + num16;
                        break;
                    }
                case 800000013:
                    {
                        int num17 = 0;
                        string text13 = "0000";
                        int num18 = RNG.Next(0, 125);
                        int num19 = ((num18 >= 0 && num18 <= 40) ? 8 : ((num18 > 40 && num18 <= 70) ? 9 : ((num18 > 70 && num18 <= 90) ? 12 : ((num18 <= 90 || num18 > 110) ? 15 : 13))));
                        switch (num19)
                        {
                            case 8:
                                num17 = 1;
                                text13 = "0000";
                                break;
                            case 9:
                                num17 = 1;
                                break;
                            case 12:
                                num17 = 10;
                                break;
                            case 13:
                                num17 = 5;
                                break;
                            case 15:
                                num17 = 1;
                                break;
                        }
                        result = int.Parse((num19 != 12) ? (num19 + text13 + num17) : (num19 + "000" + num17));
                        break;
                    }
                case 800000023:
                    {
                        int num11 = RNG.Next(0, 120);
                        int num12 = 1;
                        string text6 = ((type == 2) ? ((num11 < 0 || num11 >= 30) ? "7" : "1") : ((num11 >= 0 && num11 < 20) ? "1" : ((num11 >= 20 && num11 < 30) ? "3" : ((num11 >= 30 && num11 < 35) ? "4" : ((num11 >= 35 && num11 < 40) ? "5" : ((num11 >= 40 && num11 < 110) ? "7" : ((num11 < 110 || num11 >= 115) ? "10" : "8")))))));
                        switch (type)
                        {
                            case 1:
                                switch (text6)
                                {
                                    case "4":
                                        num12 = RNG.Next(15, 25);
                                        if (num12 % 2 != 0)
                                        {
                                            num12--;
                                        }
                                        break;
                                    case "5":
                                        num12 = RNG.Next(1, 10);
                                        break;
                                    case "10":
                                        num12 = RNG.Next(10, 25);
                                        break;
                                    case "1":
                                        num12 = RNG.Next(8, 15);
                                        break;
                                    case "7":
                                        num12 = RNG.Next(15, 24);
                                        break;
                                    case "8":
                                        num12 = 1;
                                        break;
                                    case "3":
                                        num12 = RNG.Next(45, 70);
                                        if (num12 % 2 != 0)
                                        {
                                            num12--;
                                        }
                                        break;
                                }
                                break;
                            case 2:
                                {
                                    string text7 = text6;
                                    string text8 = text7;
                                    if (!(text8 == "7"))
                                    {
                                        if (text8 == "1")
                                        {
                                            num12 = RNG.Next(21, 24);
                                        }
                                    }
                                    else
                                    {
                                        num12 = RNG.Next(27, 31);
                                    }
                                    break;
                                }
                            case 3:
                            case 4:
                            case 5:
                            case 6:
                                switch (text6)
                                {
                                    case "4":
                                        num12 = RNG.Next(15, 50);
                                        if (num12 % 2 != 0)
                                        {
                                            num12--;
                                        }
                                        break;
                                    case "5":
                                        num12 = RNG.Next(5, 10);
                                        break;
                                    case "10":
                                        num12 = RNG.Next(10, 25);
                                        break;
                                    case "1":
                                        num12 = RNG.Next(13, 20);
                                        break;
                                    case "7":
                                        num12 = RNG.Next(24, 31);
                                        break;
                                    case "8":
                                        num12 = RNG.Next(1, 2);
                                        break;
                                    case "3":
                                        num12 = RNG.Next(25, 80);
                                        if (num12 % 2 != 0)
                                        {
                                            num12--;
                                        }
                                        break;
                                }
                                break;
                        }
                        result = int.Parse(text6) * 100000 + num12;
                        break;
                    }
                case 800000024:
                    {
                        int num5 = RNG.Next(0, 100);
                        int num6 = 1;
                        string text = ((type == 2) ? ((num5 < 0 || num5 >= 50) ? "11" : "2") : ((num5 >= 0 && num5 < 45) ? "2" : ((num5 >= 45 && num5 < 50) ? "3" : ((num5 >= 50 && num5 < 55) ? "4" : ((num5 < 55 || num5 >= 60) ? "11" : "6")))));
                        switch (type)
                        {
                            case 1:
                                if (text == null)
                                {
                                    break;
                                }
                                switch (text)
                                {
                                    case "11":
                                        num6 = RNG.Next(45, 70);
                                        if (num6 % 2 != 0)
                                        {
                                            num6--;
                                        }
                                        break;
                                    case "6":
                                        num6 = RNG.Next(1, 10);
                                        break;
                                    case "4":
                                        num6 = RNG.Next(20, 36);
                                        if (num6 % 2 != 0)
                                        {
                                            num6--;
                                        }
                                        break;
                                    case "3":
                                        num6 = RNG.Next(20, 36);
                                        if (num6 % 2 != 0)
                                        {
                                            num6--;
                                        }
                                        break;
                                    case "2":
                                        num6 = RNG.Next(5, 9);
                                        break;
                                }
                                break;
                            case 2:
                                {
                                    string text2 = text;
                                    string text3 = text2;
                                    if (!(text3 == "11"))
                                    {
                                        if (text3 == "2")
                                        {
                                            num6 = RNG.Next(8, 11);
                                        }
                                        break;
                                    }
                                    num6 = RNG.Next(74, 80);
                                    if (num6 % 2 != 0)
                                    {
                                        num6--;
                                    }
                                    break;
                                }
                            case 3:
                            case 4:
                            case 5:
                            case 6:
                                if (text == null)
                                {
                                    break;
                                }
                                switch (text)
                                {
                                    case "11":
                                        num6 = RNG.Next(64, 80);
                                        if (num6 % 2 != 0)
                                        {
                                            num6--;
                                        }
                                        break;
                                    case "6":
                                        num6 = RNG.Next(3, 10);
                                        break;
                                    case "4":
                                        num6 = RNG.Next(15, 30);
                                        if (num6 % 2 != 0)
                                        {
                                            num6--;
                                        }
                                        break;
                                    case "3":
                                        num6 = RNG.Next(30, 50);
                                        if (num6 % 2 != 0)
                                        {
                                            num6--;
                                        }
                                        break;
                                    case "2":
                                        num6 = RNG.Next(8, 11);
                                        break;
                                }
                                break;
                        }
                        result = int.Parse(text) * 100000 + num6;
                        break;
                    }
                case 800000025:
                    result = 1000000 + RNG.Next(15, 20);
                    break;
                case 800000026:
                    result = 700000 + RNG.Next(15, 25);
                    break;
                case 800000028:
                    result = int.Parse("200" + RNG.Next(1, 6) + "000");
                    break;
                case 800000030:
                case 800000034:
                    switch (type)
                    {
                        case 2:
                        case 3:
                        case 4:
                        case 5:
                        case 6:
                            {
                                int num4 = RNG.Next(0, 100);
                                result = ((num4 >= 0 && num4 < 20) ? RNG.Next(100005, 100015) : ((num4 >= 20 && num4 < 40) ? RNG.Next(700008, 700025) : ((num4 >= 40 && num4 < 60) ? RNG.Next(1000008, 1000025) : ((num4 < 60 || num4 >= 80) ? 1500001 : RNG.Next(200001, 200020)))));
                                break;
                            }
                        case 1:
                            {
                                int num3 = RNG.Next(0, 100);
                                result = ((num3 >= 0 && num3 < 20) ? RNG.Next(100005, 100010) : ((num3 >= 20 && num3 < 40) ? RNG.Next(700008, 700020) : ((num3 >= 40 && num3 < 60) ? RNG.Next(1000008, 1000020) : ((num3 < 60 || num3 >= 80) ? 1500001 : RNG.Next(200001, 200010)))));
                                break;
                            }
                    }
                    break;
                case 800000031:
                case 800000035:
                    switch (type)
                    {
                        case 2:
                        case 3:
                        case 4:
                        case 5:
                        case 6:
                            {
                                int num2 = RNG.Next(0, 100);
                                result = ((num2 >= 0 && num2 < 20) ? RNG.Next(100010, 100030) : ((num2 >= 20 && num2 < 40) ? RNG.Next(700015, 700035) : ((num2 >= 40 && num2 < 60) ? RNG.Next(500015, 500025) : ((num2 < 60 || num2 >= 80) ? RNG.Next(1500002, 1500005) : RNG.Next(200005, 200020)))));
                                break;
                            }
                        case 1:
                            {
                                int num = RNG.Next(0, 100);
                                result = ((num >= 0 && num < 20) ? RNG.Next(100005, 100020) : ((num >= 20 && num < 40) ? RNG.Next(700008, 700020) : ((num >= 40 && num < 60) ? RNG.Next(500008, 500020) : ((num < 60 || num >= 80) ? RNG.Next(1500001, 1500003) : RNG.Next(200001, 200010)))));
                                break;
                            }
                    }
                    break;
                case 800000032:
                case 800000036:
                    switch (type)
                    {
                        case 2:
                        case 3:
                        case 4:
                        case 5:
                        case 6:
                            result = RNG.Next(100005, 100030);
                            break;
                        case 1:
                            result = RNG.Next(100005, 100020);
                            break;
                    }
                    break;
                case 800000033:
                case 800000037:
                    switch (type)
                    {
                        case 2:
                        case 3:
                        case 4:
                        case 5:
                        case 6:
                            result = RNG.Next(100010, 100030);
                            break;
                        case 1:
                            result = RNG.Next(100005, 100020);
                            break;
                    }
                    break;
            }
        }
        catch
        {
            return 1;
        }
        return result;
    }

    private void WorldEventTimer1minute(/*object sender, ElapsedEventArgs e*/)
    {
        var nameTemp = new List<string>();
        foreach (Players player in World.allConnectedChars.Values)
        {
            ///////////////////////
            DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT account, SUM(Cash) AS Cash FROM TBL_ADDCASH GROUP BY account", "rxjhaccount");
            if (dBToDataTable != null)
            {
                ThreadSafeDictionary<string, int> listAddCash = new ThreadSafeDictionary<string, int>();
                for (int index = 0; index < dBToDataTable.Rows.Count; ++index)
                {
                    var account = dBToDataTable.Rows[index]["account"].ToString();
                    var cash = (int)dBToDataTable.Rows[index]["Cash"];
                    listAddCash.Add(account.ToLower(), cash);
                }
                foreach (Players players in World.allConnectedChars.Values)
                {
                    int Cash = 0;
                    if (listAddCash.TryGetValue(players.Userid.ToLower(), out Cash))
                    {
                        var oldCash = players.FLD_RXPIONT;
                        DBA.ExeSqlCommand(string.Format("DELETE TBL_ADDCASH WHERE account='{0}'", players.Userid), "rxjhaccount");
                        players.系统提示("Cash hiêòn taòi: " + player.FLD_RXPIONT + " @CASH", 7, "" + DateTime.Now.Hour + ":" + DateTime.Now.Minute + "");
                        players.检察元宝数据(Cash, 1, "充值");
                        //player.Check_cash_co_bug_khong += cash;
                        players.系统提示("Baòn výÌa nhâòn ðýõòc " + Cash + " @CASH týÌ Naòp theÒ", 7, "" + DateTime.Now.Hour + ":" + DateTime.Now.Minute + "");
                        players.系统提示("Baòn ðang sõÒ hýÞu: " + players.FLD_RXPIONT + " @CASH", 7, "" + DateTime.Now.Hour + ":" + DateTime.Now.Minute + "");
                        logo.logaddcash("1 SUCCESS! TK: " + players.Userid + " Nap " + Cash + " @CASH (" + oldCash + " + " + Cash + " = " + players.FLD_RXPIONT + ")");
                        players.LuuDuLieuCash();
                        players.LuuDuLieuNhanVat();
                        Form1.WriteLine(44, "Tài khoản " + players.Userid + " nhận được " + Cash + "Cash Thành công!");
                    }
                }
                listAddCash.Clear();
            }
        }

    }

    public static char ChrW(int KeyCode)
    {
        return Convert.ToChar((int)(KeyCode & 0xffff));
    }

    public static string CP1258ToUni(string source)
    {
        var uni = "ÁÀ" + ChrW(7842) + "Ã" + ChrW(7840) + ChrW(258) + ChrW(7854) + ChrW(7856) + ChrW(7858) + ChrW(7860) + ChrW(7862) + "Â" + ChrW(7844) + ChrW(7846) + ChrW(7848) + ChrW(7850) + ChrW(7852) + "ÉÈ" + ChrW(7866) + ChrW(7868) + ChrW(7864) + "Ê" + ChrW(7870) + ChrW(7872) + ChrW(7874) + ChrW(7876) + ChrW(7878) + "ÍÌ" + ChrW(7880) + ChrW(296) + ChrW(7882) + "ÓÒ" + ChrW(7886) + "Õ" + ChrW(7884) + "Ô" + ChrW(7888) + ChrW(7890) + ChrW(7892) + ChrW(7894) + ChrW(7896) + ChrW(416) + ChrW(7898) + ChrW(7900) + ChrW(7902) + ChrW(7904) + ChrW(7906) + "ÚÙ" + ChrW(7910) + ChrW(360) + ChrW(7908) + ChrW(431) + ChrW(7912) + ChrW(7914) + ChrW(7916) + ChrW(7918) + ChrW(7920) + "Ý" + ChrW(7922) + ChrW(7926) + ChrW(7928) + ChrW(7924) + ChrW(272) + "áà" + ChrW(7843) + "ã" + ChrW(7841) + ChrW(259) + ChrW(7855) + ChrW(7857) + ChrW(7859) + ChrW(7861) + ChrW(7863) + "â" + ChrW(7845) + ChrW(7847) + ChrW(7849) + ChrW(7851) + ChrW(7853) + "éè" + ChrW(7867) + ChrW(7869) + ChrW(7865) + "ê" + ChrW(7871) + ChrW(7873) + ChrW(7875) + ChrW(7877) + ChrW(7879) + "íì" + ChrW(7881) + ChrW(297) + ChrW(7883) + "óò" + ChrW(7887) + "õ" + ChrW(7885) + "ô" + ChrW(7889) + ChrW(7891) + ChrW(7893) + ChrW(7895) + ChrW(7897) + ChrW(417) + ChrW(7899) + ChrW(7901) + ChrW(7903) + ChrW(7905) + ChrW(7907) + "úù" + ChrW(7911) + ChrW(361) + ChrW(7909) + ChrW(432) + ChrW(7913) + ChrW(7915) + ChrW(7917) + ChrW(7919) + ChrW(7921) + "ý" + ChrW(7923) + ChrW(7927) + ChrW(7929) + ChrW(7925) + ChrW(273);
        var CP1258 = "AìAÌAÒAÞAòÃ@ÃìÃÌÃÒÃÞÃòÂ@ÂìÂÌÂÒÂÞÂòEìEÌEÒEÞEòÊ@ÊìÊÌÊÒÊÞÊòIìIÌIÒIÞIòOìOÌOÒOÞOòÔ@ÔìÔÌÔÒÔÞÔòÕ@ÕìÕÌÕÒÕÞÕòUìUÌUÒUÞUòÝ@ÝìÝÌÝÒÝÞÝòYìYÌYÒYÞYòÐ@aìaÌaÒaÞaòã@ãìãÌãÒãÞãòâ@âìâÌâÒâÞâòeìeÌeÒeÞeòê@êìêÌêÒêÞêòiìiÌiÒiÞiòoìoÌoÒoÞoòô@ôìôÌôÒôÞôòõ@õìõÌõÒõÞõòuìuÌuÒuÞuòý@ýìýÌýÒýÞýòyìyÌyÒyÞyòð@";

        string str = "";
        string N = "";
        string M;
        for (var i = 0; i < source.Length; i++)
        {
            M = source.Substring(i, 1);
            if (i + 1 < source.Length)
                N = source.Substring(i + 1, 1);
            var f = CP1258.IndexOf(M + N);
            if (f != -1)
            {
                str = str + uni.Substring((f + 1) / 2, 1);
                i++;
            }
            else
            {
                f = CP1258.IndexOf(M + "@");
                if (f != -1)
                    str = str + uni.Substring((f + 1) / 2, 1);
                else
                    str = str + M;
            }
        }
        return str;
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
}
