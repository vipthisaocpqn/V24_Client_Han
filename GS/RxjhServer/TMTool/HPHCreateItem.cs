using Newtonsoft.Json.Linq;
using Properties;
using RxjhServer;
using RxjhServer.DbClss;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Timers;
using System.Windows.Forms;

namespace ToolGM
{
    public partial class HPHaddITEM : Form
    {
        private bool Mo_khoa_Reload;

        private int Mo_Trang_bi_SO = 0;
        private bool CheDoOffline = false;

        public readonly Dictionary<int, string> _listCuonghoa = new Dictionary<int, string>();

        private static readonly List<BangPILL> ListPILL = new List<BangPILL>();

        public List<int> DanhSachPill = new List<int>();

        public class BangPILL
        {
            public int ID_PILL { get; set; }
            //public string ItemID
            //{
            //    get
            //    {
            //        return "8" + ID.ToString("D3") + "00";
            //    }
            //}
            public string Name_PILL { get; set; }

            public string TIME_PILL { get; set; }

            //public string ClassName { get; set; }

            public BangPILL(int id, string NamePILL, string TIME)
            {
                this.ID_PILL = id;
                this.Name_PILL = NamePILL;
                this.TIME_PILL = TIME;
            }
        }
        public class ItemOp
        {
            public int IdOp { get; set; }
            public string NameOp { get; set; }
        }

        private List<ItemOp> CreateListType()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "NONE" },
                new ItemOp() { IdOp = 100000, NameOp = "Vũ khí cường hóa" },
                new ItemOp() { IdOp = 200000, NameOp = "Trang bị cường hóa" },
                new ItemOp() { IdOp = 1, NameOp = "Trang bị như trong database" },
                new ItemOp() { IdOp = 2, NameOp = "Máu/sâm siêu thị" },
                new ItemOp() { IdOp = 3, NameOp = "Ngọc KC, HNT" },
                new ItemOp() { IdOp = 4, NameOp = "Võ công Nhiệt Huyết Thạch" },
                new ItemOp() { IdOp = 5, NameOp = "Kỳ ngọc thạch" },
                new ItemOp() { IdOp = 6, NameOp = "Cường hóa trang sức" },
                new ItemOp() { IdOp = 7, NameOp = "Cường hóa PET Heaven" },
                new ItemOp() { IdOp = 8, NameOp = "Cường hóa Áo Choàng" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateListOp()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "No Options" },
                new ItemOp() { IdOp = 10000, NameOp = "Công lực" },
                new ItemOp() { IdOp = 20000, NameOp = "Lực Phòng Ngự" },
                new ItemOp() { IdOp = 110000, NameOp = "Phòng Ngự võ công" },
                new ItemOp() { IdOp = 70000, NameOp = "Công Lực Võ Công" },
                new ItemOp() { IdOp = 80000, NameOp = "Khí Công" },
                new ItemOp() { IdOp = 90000, NameOp = "May mắn" },
                new ItemOp() { IdOp = 30000, NameOp = "Sinh mệnh" },
                new ItemOp() { IdOp = 40000, NameOp = "Nội Công" },
                new ItemOp() { IdOp = 50000, NameOp = "Chính Xác" },
                new ItemOp() { IdOp = 60000, NameOp = "Né Tránh" },
                new ItemOp() { IdOp = 100000, NameOp = "Thêm điểm đả kích" },
                new ItemOp() { IdOp = 120000, NameOp = "Tiền" },
                new ItemOp() { IdOp = 130000, NameOp = "Giảm tổn Thất Exp" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateListSoulMedium()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 800000046, NameOp = "Hạ cấp kỳ ngọc thạch" },
                new ItemOp() { IdOp = 800000047, NameOp = "Trung cấp kỳ ngọc thạch" },
                new ItemOp() { IdOp = 800000048, NameOp = "Cao cấp kỳ ngọc thạch" },
                new ItemOp() { IdOp = 800000049, NameOp = "Siêu cấp kỳ ngọc thạch" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateListJewelry()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "No Options" },
                new ItemOp() { IdOp = 100000, NameOp = "Công lực" },
                new ItemOp() { IdOp = 700000, NameOp = "Công Lực Võ Công" },
                new ItemOp() { IdOp = 200000, NameOp = "Lực Phòng Ngự" },
                new ItemOp() { IdOp = 800000, NameOp = "Khí Công" },
                new ItemOp() { IdOp = 900000, NameOp = "May mắn" },
                new ItemOp() { IdOp = 300000, NameOp = "Sinh mệnh" },
                new ItemOp() { IdOp = 400000, NameOp = "Nội Công" },
                new ItemOp() { IdOp = 500000, NameOp = "Chính Xác" },
                new ItemOp() { IdOp = 600000, NameOp = "Né Tránh" },
                new ItemOp() { IdOp = 1100000, NameOp = "Phòng Ngự võ công" },
                new ItemOp() { IdOp = 1000000, NameOp = "Thêm điểm đả kích" },
                new ItemOp() { IdOp = 1200000, NameOp = "Tiền" },
                new ItemOp() { IdOp = 1300000, NameOp = "Giảm tổn Thất Exp" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateListTT()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "No Options" },
                new ItemOp() { IdOp = 1, NameOp = "Hỏa Công" },
                new ItemOp() { IdOp = 2, NameOp = "Thủy Công" },
                new ItemOp() { IdOp = 3, NameOp = "Phong Công" },
                new ItemOp() { IdOp = 4, NameOp = "Nội Công" },
                new ItemOp() { IdOp = 5, NameOp = "Ngoại Công" },
                new ItemOp() { IdOp = 6, NameOp = "Độc Công" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateTypeTrangSuc()
        {
            // BUG-TRANGSUC FIX 2026-09-04 (round-7): prefix giờ tự chọn theo FLD_RESIDE2 của item
            // (Nhẫn=10→100000 súc tấn công, Dây chuyền=7→200000 né tránh võ công, Khuyên tai=8→300000 sinh lực).
            // Combo này giữ làm hiển thị chú thích; giá trị không còn được dùng để encode m0.
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "Tự chọn theo loại item (RESIDE2)" },
                new ItemOp() { IdOp = 100000, NameOp = "Nhẫn (RESIDE2=10): súc tấn công" },
                new ItemOp() { IdOp = 200000, NameOp = "Dây chuyền (RESIDE2=7): né tránh võ công" },
                new ItemOp() { IdOp = 300000, NameOp = "Khuyên tai (RESIDE2=8): sinh lực" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateTHPet()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 220000000, NameOp = "Cấp độ 1" },
                new ItemOp() { IdOp = 220000001, NameOp = "Cấp độ 2" },
                new ItemOp() { IdOp = 220000002, NameOp = "Cấp độ 3" },
                new ItemOp() { IdOp = 220000003, NameOp = "Cấp độ 4" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateListTTSoulTrung()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "List kỳ ngọc thạch" },
                new ItemOp() { IdOp = 27, NameOp = "Phục cừu 5% Vũ khí" },
                new ItemOp() { IdOp = 30, NameOp = "Hấp hồn 3% Vũ khí" },
                new ItemOp() { IdOp = 33, NameOp = "Kỳ duyên 3% Vũ khí" },
                new ItemOp() { IdOp = 36, NameOp = "Phẫn nộ 3% Vũ khí" },
                new ItemOp() { IdOp = 41, NameOp = "Di tinh 5% Áo giáp" },
                new ItemOp() { IdOp = 46, NameOp = "Hộ thể 5% Áo giáp" },
                new ItemOp() { IdOp = 51, NameOp = "Hỗn Nguyên 5% Áo giáp" },
                new ItemOp() { IdOp = 5, NameOp = "Tâm 5%" },
                new ItemOp() { IdOp = 10, NameOp = "Khí 5%" },
                new ItemOp() { IdOp = 15, NameOp = "Thể 5%" },
                new ItemOp() { IdOp = 21, NameOp = "Hồn 1%" },
                new ItemOp() { IdOp = 22, NameOp = "Tỉnh ngộ cấp +1" },
                new ItemOp() { IdOp = 23, NameOp = "Tỉnh ngộ cấp +2" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateEditClass()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "NONE" },
                new ItemOp() { IdOp = 1, NameOp = "Đao" },
                new ItemOp() { IdOp = 2, NameOp = "Kiếm" },
                new ItemOp() { IdOp = 3, NameOp = "Thương" },
                new ItemOp() { IdOp = 4, NameOp = "Cung" },
                new ItemOp() { IdOp = 5, NameOp = "Đ.Phu" },
                new ItemOp() { IdOp = 6, NameOp = "Ninja" },
                new ItemOp() { IdOp = 7, NameOp = "C.Sư" },
                new ItemOp() { IdOp = 8, NameOp = "HBQ" },
                new ItemOp() { IdOp = 9, NameOp = "ĐHL" },
                new ItemOp() { IdOp = 10, NameOp = "QS" },
                new ItemOp() { IdOp = 11, NameOp = "MLC" },
                new ItemOp() { IdOp = 12, NameOp = "T.Hào" },
                new ItemOp() { IdOp = 13, NameOp = "T.Nữ" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateTheLuc()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "Chưa" },
                new ItemOp() { IdOp = 1, NameOp = "Chính" },
                new ItemOp() { IdOp = 2, NameOp = "Tà" }
            };
            return ListOp;
        }

        private List<ItemOp> CreateSEX()
        {
            List<ItemOp> ListOp = new List<ItemOp>()
            {
                new ItemOp() { IdOp = 0, NameOp = "NONE" },
                new ItemOp() { IdOp = 1, NameOp = "Nam" },
                new ItemOp() { IdOp = 2, NameOp = "Nữ" }
            };
            return ListOp;
        }

        private static Players HKplayer = null;
        private DataGridView dgvSearch;
        //Players HKplayer;

        public HPHaddITEM()
        {
            InitializeComponent();
            dgvSearch = new DataGridView
            {
                AllowUserToAddRows = false,
                AutoGenerateColumns = true,
                BackgroundColor = Color.White,
                Location = new Point(638, 673),
                MultiSelect = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Size = new Size(513, 190)
            };
            tabOne.Controls.Add(dgvSearch);
            // Click vào dòng kết quả tìm kiếm trong grid -> mở ItemInfo của item đó
            dgvSearch.CellClick += GrvData_CellClick;
        }

        // Mở chi tiết item khi click vào dòng kết quả tìm kiếm (map loại kho về LoaiKho chuẩn của ItemInfo)
        private void GrvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || HKplayer == null) return;
                // Loại kho đi kèm từng dòng kết quả (cột ẩn LoaiKho) — không suy ra từ tên hiển thị
                // để không lệch mapping giữa lúc quét và lúc mở dialog.
                object oLoai = dgvSearch.Rows[e.RowIndex].Cells["LoaiKho"].Value;
                if (oLoai == null || oLoai == DBNull.Value) return;
                int loaiKho = Convert.ToInt32(oLoai);
                int soO = Convert.ToInt32(dgvSearch.Rows[e.RowIndex].Cells["Ô"].Value);
                int itemId = Convert.ToInt32(dgvSearch.Rows[e.RowIndex].Cells["ItemID"].Value);
                LoaiVatPham vp = LayVatPhamTheoKho(loaiKho, soO);
                if (vp == null || vp.Get物品ID == 0) return;
                ItemInfo Info = new ItemInfo(itemId, ItmeClass.得到物品显示名称(itemId), vp.FLD_FJ_进化, vp.FLD_强化数量, (ItmeClass.GetItmeID(itemId) != null) ? ItmeClass.GetItmeID(itemId).FLD_LEVEL : 0, (ItmeClass.GetItmeID(itemId) != null) ? ItmeClass.GetItmeID(itemId).FLD_ZX : 0, vp.属性1.属性类型, vp.属性1.属性数量, vp.属性2.属性类型, vp.属性2.属性数量, vp.属性3.属性类型, vp.属性3.属性数量, vp.属性4.属性类型, vp.属性4.属性数量, vp.物品属性阶段类型, vp.物品属性阶段数, vp.FLD_FJ_觉醒, vp.FLD_FJ_中级附魂, vp.物品绑定 ? 1 : 0, loaiKho, soO, HKplayer);
                Info.ShowDialog();
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] GrvData_CellClick Erro: " + ex.Message);
            }
        }

        // Lấy LoaiVatPham theo loại kho + ô (dùng chung cho tìm kiếm)
        private LoaiVatPham LayVatPhamTheoKho(int loaiKho, int soO)
        {
            return ItemStorageResolver.Get(HKplayer, loaiKho, soO);
        }

        private void CbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Combo bind từ CreateListType(): 0=NONE, 1=Vũ khí CH, 2=Trang bị CH, 3=Trang bị như DB,
            // 4=Máu/sâm, 5=Ngọc KC/HNT, 6=Võ công NHT, 7=Kỳ ngọc thạch, 8=CH trang sức,
            // 9=CH pet Heaven, 10=CH áo choàng.
            // Ô ID item phải luôn mở vì mọi nhánh add đều đọc tbIDItem (kể cả NONE).
            tbIDItem.Enabled = true;
            switch (cbType.SelectedIndex)
            {
                case 1:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    cbTinhNgo.Enabled = true;
                    cbPhamChat.Enabled = true;
                    cbTuLinh.Enabled = true;
                    groupHeaven.Enabled = false;
                    break;
                case 2:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    cbTinhNgo.Enabled = true;
                    cbPhamChat.Enabled = true;
                    cbTuLinh.Enabled = true;
                    groupHeaven.Enabled = false;
                    break;
                case 3:
                    // Trang bị như trong database: thuộc tính lấy nguyên từ DB nên tắt panel nhập tay.
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
                case 4:
                    grbTTCH.Enabled = false;
                    grpNgoc.Enabled = false;
                    grbMauSt.Enabled = true;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
                case 5:
                    grpNgoc.Enabled = true;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
                case 6:
                    grpNgoc.Enabled = true;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = true;
                    gtbSoulTrung.Enabled = false;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
                case 7:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
                case 8:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    grbCHTrangSuc.Enabled = true;
                    groupHeaven.Enabled = false;
                    break;
                case 9:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = true;
                    break;
                case 10:
                    grpNgoc.Enabled = false;
                    grbTTCH.Enabled = true;
                    grbMauSt.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = true;
                    grbCHTrangSuc.Enabled = false;
                    cbTinhNgo.Enabled = true;
                    cbPhamChat.Enabled = true;
                    cbTuLinh.Enabled = true;
                    groupHeaven.Enabled = false;
                    break;
                default:
                    // NONE: item thường, mọi magic bị ép 0 trong SendItems nên tắt panel thuộc tính,
                    // nhưng KHÔNG khóa tbIDItem và KHÔNG đụng groupAddLevel (do STOP SET MEM quản lý).
                    grbTTCH.Enabled = false;
                    grbMauSt.Enabled = false;
                    grpNgoc.Enabled = false;
                    grbNHT.Enabled = false;
                    gtbSoulTrung.Enabled = false;
                    grbCHTrangSuc.Enabled = false;
                    groupHeaven.Enabled = false;
                    break;
            }
        }

        private void CbNameNpc_SelectedIndexChanged(object sender, EventArgs e)
        {
            //foreach (var item in World.allConnectedChars.Values)
            //{
            //    if (item.UserName.Equals(cbNameNpc.SelectedValue))
            //    {
            //        HKplayer = item;
            //        break;
            //    }
            //}
        }

        private void FrmCreateItem_Load(object sender, EventArgs e)
        {
            try
            {
                cbNameNpc.AutoCompleteMode = AutoCompleteMode.Suggest;
                cbNameNpc.AutoCompleteSource = AutoCompleteSource.ListItems;
                this.cbNameNpc.DataSource = World.allConnectedChars.Values;
                this.cbNameNpc.DisplayMember = "UserName";
                this.cbNameNpc.ValueMember = "UserName";
                if (World.allConnectedChars.Values.Count > 0)
                {
                    HKplayer = World.allConnectedChars.Values.First();
                }
                //
                grbTTCH.Enabled = false;
                grbOnline.Enabled = false;
                groupBox_Chuyen_Class.Enabled = false;

                this.cbOption1.DataSource = CreateListOp();
                this.cbOption1.DisplayMember = "NameOp";
                this.cbOption1.ValueMember = "IdOp";
                this.cbOption1.SelectedIndex = 0;

                this.cbOption2.DataSource = CreateListOp();
                this.cbOption2.DisplayMember = "NameOp";
                this.cbOption2.ValueMember = "IdOp";
                this.cbOption2.SelectedIndex = 0;

                this.cbOption3.DataSource = CreateListOp();
                this.cbOption3.DisplayMember = "NameOp";
                this.cbOption3.ValueMember = "IdOp";
                this.cbOption3.SelectedIndex = 0;


                this.cbOption4.DataSource = CreateListOp();
                this.cbOption4.DisplayMember = "NameOp";
                this.cbOption4.ValueMember = "IdOp";
                this.cbOption4.SelectedIndex = 0;


                this.cbThuocTinh.DataSource = CreateListTT();
                this.cbThuocTinh.DisplayMember = "NameOp";
                this.cbThuocTinh.ValueMember = "IdOp";
                this.cbThuocTinh.SelectedIndex = 0;

                this.cbType.DataSource = CreateListType();
                this.cbType.DisplayMember = "NameOp";
                this.cbType.ValueMember = "IdOp";
                this.cbType.SelectedIndex = 0;

                this.cboJewelry.DataSource = CreateListJewelry();
                this.cboJewelry.DisplayMember = "NameOp";
                this.cboJewelry.ValueMember = "IdOp";
                this.cboJewelry.SelectedIndex = 0;

                this.cboSoulTrung.DataSource = CreateListSoulMedium();
                this.cboSoulTrung.DisplayMember = "NameOp";
                this.cboSoulTrung.ValueMember = "IdOp";
                this.cboSoulTrung.SelectedIndex = 0;

                this.cbxCHTrangSuc.DataSource = CreateTypeTrangSuc();
                this.cbxCHTrangSuc.DisplayMember = "NameOp";
                this.cbxCHTrangSuc.ValueMember = "IdOp";
                this.cbxCHTrangSuc.SelectedIndex = 0;

                this.cbxCHHeaven.DataSource = CreateTHPet();
                this.cbxCHHeaven.DisplayMember = "NameOp";
                this.cbxCHHeaven.ValueMember = "IdOp";
                this.cbxCHHeaven.SelectedIndex = 0;

                this.cbxChuyenClass.DataSource = CreateEditClass();
                this.cbxChuyenClass.DisplayMember = "NameOp";
                this.cbxChuyenClass.ValueMember = "IdOp";
                this.cbxChuyenClass.SelectedIndex = 0;

                this.cbxTheLuc.DataSource = CreateTheLuc();
                this.cbxTheLuc.DisplayMember = "NameOp";
                this.cbxTheLuc.ValueMember = "IdOp";
                this.cbxTheLuc.SelectedIndex = 0;

                this.cbxSEX.DataSource = CreateSEX();
                this.cbxSEX.DisplayMember = "NameOp";
                this.cbxSEX.ValueMember = "IdOp";
                this.cbxSEX.SelectedIndex = 0;

                this.cbTTSoulTrung.DataSource = CreateListTTSoulTrung();
                this.cbTTSoulTrung.DisplayMember = "NameOp";
                this.cbTTSoulTrung.ValueMember = "IdOp";
                this.cbTTSoulTrung.SelectedIndex = 0;

            }
            catch (Exception)
            {
                Form1.WriteLine(1, "FrmCreateItem_Load; erro:");
                throw;
            }
        }

        private bool ValidateText()
        {
            if (HKplayer == null || string.IsNullOrWhiteSpace(cbNameNpc.Text))
            {
                MessageBox.Show("Hãy chọn một nhân vật đang online.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(tbIDItem.Text.Trim(), out int itemId) || itemId <= 0 || ItmeClass.GetItmeID(itemId) == null)
            {
                MessageBox.Show("ID vật phẩm không tồn tại trong database.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtSL.Text.Trim(), out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if ((cbType.SelectedIndex == 1 || cbType.SelectedIndex == 2) &&
                (!int.TryParse(tbCuongHoa.Text.Trim(), out int enhancement) || enhancement < 0 || enhancement > 99))
            {
                MessageBox.Show("Cường hóa phải là số từ 0 đến 99.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!chkNoExpiry.Checked && (!int.TryParse(txtHSD.Text.Trim(), out int durationDays) || durationDays <= 0))
            {
                MessageBox.Show("Số ngày sử dụng phải lớn hơn 0, hoặc bật Vĩnh viễn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cbType.SelectedIndex != 1 && cbType.SelectedIndex != 3)
            {
                if (cbNameNpc.Text == "")
                {
                    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (string.IsNullOrEmpty(tbCuongHoa.Text))
                {
                    MessageBox.Show("Cường hóa không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbCuongHoa.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Cường hóa Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbThuocTinh.Text))
                {
                    MessageBox.Show("Thuộc tính không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbThuocTinh.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Thuộc tính Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption1.Text))
                {
                    MessageBox.Show("Option 1 không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption1.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 1 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption2.Text))
                {
                    MessageBox.Show("Option 2 không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption2.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 2 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption3.Text))
                {
                    MessageBox.Show("Option 3 không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption3.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 3 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(tbOption4.Text))
                {
                    MessageBox.Show("Option 4 không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(tbOption4.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Option 4 Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }

            }
            else if (cbType.SelectedIndex == 5)
            {
                if (string.IsNullOrEmpty(txtSLJew.Text))
                {
                    MessageBox.Show("Thuộc tính của Ngọc không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        int.Parse(txtSLJew.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Thuộc tính của Ngọc Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
            }
            else if (cbType.SelectedIndex == 7)
            {
                if (string.IsNullOrEmpty(cbTTSoulTrung.SelectedValue.ToString()/*txtTTSoulTrung.Text*/))
                {
                    MessageBox.Show("Thuộc tính của Ngọc không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        var inns = int.Parse(cbTTSoulTrung.SelectedValue.ToString()/*txtTTSoulTrung.Text*/);
                        GetMinMaxValueOfSould(inns, cboSoulTrung.SelectedIndex);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Thuộc tính của Ngọc Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
            }
            else if (cbType.SelectedIndex == 8)
            {
                if (string.IsNullOrEmpty(txtTSUpgrade.Text))
                {
                    MessageBox.Show("Cấp độ cường hóa trang sức không đc để trống");
                    return false;
                }
                else
                {
                    try
                    {
                        var inns = int.Parse(txtTSUpgrade.Text);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Cấp độ cường hóa trang sức Không hợp lệ. Vui lòng thiết lập lại");
                        return false;
                    }
                }
            }

            if (string.IsNullOrEmpty(txtHeavenCuongHoa.Text))
            {
                MessageBox.Show("Cấp độ cường hóa Heaven không đc để trống");
                return false;
            }
            else
            {
                try
                {
                    var ints = int.Parse(txtHeavenCuongHoa.Text);
                    if (ints > 99)
                    {
                        MessageBox.Show("Số lượng cường hóa Không đc lớn hơn 99");
                        return false;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Cấp độ cường hóa Heaven Không hợp lệ. Vui lòng thiết lập lại");
                    return false;
                }
            }



            if (string.IsNullOrEmpty(txtSL.Text))
            {
                MessageBox.Show("Số lượng không đc để trống");
                return false;
            }
            else
            {
                try
                {
                    var ints = int.Parse(txtSL.Text);
                    if (ints <= 0)
                    {
                        MessageBox.Show("Số lượng Không đc nhỏ hơn 1");
                        return false;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Số lượng Không hợp lệ. Vui lòng thiết lập lại");
                    return false;
                }
            }
            return true;
        }

        private bool GetMinMaxValueOfSould(int value, int type)
        {
            //var arr = ("0,0").Split(new char[] { ';' });
            //switch (type)
            //{
            //    case 0:
            //        arr = World.百宝阁初级奇玉石.Split(new char[] { ';' });
            //        break;
            //    case 1:
            //        arr = World.百宝阁中级奇玉石.Split(new char[] { ';' });
            //        break;
            //    case 2:
            //        arr = World.百宝阁高级奇玉石.Split(new char[] { ';' });
            //        break;
            //    case 3:
            //        arr = ("81,99").Split(new char[] { ';' });
            //        break;
            //}

            //if (value <= int.Parse(arr[0]) || value >= int.Parse(arr[1]))
            //{
            //    MessageBox.Show(string.Format("Thuộc tính Không hợp lệ [{0} - {1}]. Vui lòng thiết lập lại", arr[0], arr[1]));
            //    return false;
            //}
            //return true;
            var arr = ("0,0").Split(new char[] { ';' });
            switch (type)
            {
                case 0:
                    arr = ("1,22").Split(new char[] { ';' });
                    break;
                case 1:
                    arr = ("23,51").Split(new char[] { ';' });
                    break;
                case 2:
                    arr = ("52,80").Split(new char[] { ';' });
                    break;
                case 3:
                    arr = ("81,99").Split(new char[] { ';' });
                    break;
            }

            if (value <= int.Parse(arr[0]) || value >= int.Parse(arr[1]))
            {
                MessageBox.Show(string.Format("thuộc tính không hộp lệ [{0} - {1}]. Vui lòng thiếp lập lại!", arr[0], arr[1]));
                return false;
            }
            return true;
        }


        private void ClearAttribute()
        {
            txtSL.Text = "1";
            chkSendAll.Checked = false;

        }

        // Ở chế độ OFFLINE, HKplayer là đối tượng nạp từ DB (không có trong World).
        // Các nút SET dùng helper này thay vì World.检查玩家name.
        private Players LayNhanVatDangMo()
        {
            if (CheDoOffline)
            {
                return HKplayer;
            }
            return World.检查玩家name(HKplayer.UserName);
        }

        private void SendItems(Players player)
        {
            int num = player.GetUsableInventoryEmptySlot();
            if (num < 0)
            {
                MessageBox.Show(string.Format("Người chơi [{0}] đã hết chỗ trống trong túi đồ, không thể gửi thêm!", player.UserName), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Form1.WriteLine(1, "SendItems Erro: " + player.UserName + " het cho trong tui do");
                return;
            }
            Form1.WriteLine(2, "[Tool Add Item GM] Gửi đồ cho [" + player.UserName + "] - Slot: " + num);
            logo.GMToolLog("[Tool Add Item GM] Gui do cho [" + player.UserName + "] - Slot: " + num);
            var IdItem = this.tbIDItem.Enabled == true ? int.Parse(this.tbIDItem.Text.Trim()) : 0;
            var Valuesch = int.Parse(this.tbCuongHoa.Text);
            var Valuestt = int.Parse(this.tbThuocTinh.Text);
            var Values1 = int.Parse(this.tbOption1.Text);
            var Values2 = int.Parse(this.tbOption2.Text);
            var Values3 = int.Parse(this.tbOption3.Text);
            var Values4 = int.Parse(this.tbOption4.Text);
            int TinhNgo = cbTinhNgo.SelectedIndex + 1;
            int PhamChat = cbPhamChat.SelectedIndex;
            int TuLinh = cbTuLinh.SelectedIndex;
            var souldTrung = int.Parse(cbTTSoulTrung.SelectedValue.ToString()/*txtTTSoulTrung.Text*/);//cbTTSoulTrung
            var soluong = int.Parse(this.txtSL.Text);
            int cuonghoa = 0;

            int vintLock = chkKhoa.Checked ? 1 : 0;

            int magic1 = ((cbOption1.SelectedIndex >= 1) ? int.Parse(cbOption1.SelectedValue.ToString() + Values1.ToString("D3")) : 0);
            int magic2 = ((cbOption2.SelectedIndex >= 1) ? int.Parse(cbOption2.SelectedValue.ToString() + Values2.ToString("D3")) : 0);
            int magic3 = ((cbOption3.SelectedIndex >= 1) ? int.Parse(cbOption3.SelectedValue.ToString() + Values3.ToString("D3")) : 0);
            int magic4 = ((cbOption4.SelectedIndex >= 1) ? int.Parse(cbOption4.SelectedValue.ToString() + Values4.ToString("D3")) : 0);
            int thuoctinh = ((cbThuocTinh.SelectedIndex >= 1) ? int.Parse(cbThuocTinh.SelectedValue.ToString()) : 0);

            if (this.cbTinhNgo.SelectedIndex < 1)
            {
                TinhNgo = 0;
            }
            else
            {
                TinhNgo = int.Parse(this.cbTinhNgo.SelectedIndex.ToString());
            }

            if (this.cbPhamChat.SelectedIndex < 1)
            {
                PhamChat = 0;
            }
            else
            {
                PhamChat = int.Parse(this.cbPhamChat.SelectedIndex.ToString());
            }

            if (this.cbTuLinh.SelectedIndex < 1)
            {
                TuLinh = 0;
            }
            else
            {
                TuLinh = int.Parse(this.cbTuLinh.SelectedIndex.ToString());
            }

            string strChTT = "0";
            // cường hóa pad D2 dùng chung cho encode thuộc tính nguyên tố phía dưới
            string strchPad = int.Parse(tbCuongHoa.Text).ToString("D2");
            if (thuoctinh > 0)
            {
                // TOOL FIX 2026-09-03 (thuộc tính nguyên tố KHÔNG CÔNG khi add):
                // Công thức cũ "100000"+tt+value+"00" tạo ra chuỗi mà chữ số idx2 (强类型) = '0'
                // → 得到强化 case 10 break ở cả 2 nhánh (强类型 phải là 1=vũ khí hoặc 2=giáp) → 0 stat.
                // Format chuẩn lấy từ item thật trong DB (slot16 vũ khí Hỏa stage10 CH12 = 1010001912):
                // "10" + 强类型(1 vk / 2 giáp) + "000" + nguyên tố(tt) + (stage-1) + cường hóa(D2).
                // 强类型 lấy theo FLD_RESIDE2 của item: 4=vũ khí → 1; 1=giáp → 2; mặc định 1.
                // Đối chiếu parser 10-digit 得到强化: 强类型@idx2, nguyên tố@idx6, stage-1@idx7, 强@idx8-9.
                int qType = 1;
                ItmeClass ttItem = ItmeClass.GetItmeID(IdItem);
                if (ttItem != null && ttItem.FLD_RESIDE2 == 1)
                {
                    qType = 2;
                }
                strChTT = "10" + qType + "000" + thuoctinh + (int.Parse(tbThuocTinh.Text) - 1) + strchPad;
            }
            var strch = int.Parse(tbCuongHoa.Text).ToString("D2");
            switch (this.cbType.SelectedIndex)
            {
                case 0:
                    {
                        cuonghoa = 0;
                        magic1 = 0;
                        magic2 = 0;
                        magic3 = 0;
                        magic4 = 0;
                        break;
                    }
                case 1:
                    {
                        // TOOL FIX 2026-09-03: khi chọn thuộc tính nguyên tố, magic0 phải là
                        // combined 10-digit (strChTT đã chứa cả 强=strchPad) — không được CỘNG
                        // 2 format (8-digit + 10-digit sẽ ra số sai type).
                        cuonghoa = (thuoctinh > 0) ? int.Parse(strChTT) : int.Parse("100000" + strch);
                        break;
                    }
                case 2:
                    {
                        cuonghoa = (thuoctinh > 0) ? int.Parse(strChTT) : int.Parse("200000" + strch);
                        break;
                    }
                case 3:
                    {
                        cuonghoa = 1;
                        break;
                    }
                case 4:
                    {
                        break;
                    }
                case 9:
                    {
                        cuonghoa = int.Parse("1900000" + int.Parse(txtHeavenCuongHoa.Text).ToString("D2"));
                        magic1 = int.Parse(cbxCHHeaven.SelectedValue.ToString());
                        break;
                    }
                case 10:
                    {
                        cuonghoa = int.Parse("400000" + strch);
                        break;
                    }
            }
            var hsd = chkNoExpiry.Checked ? -1 : int.Parse(txtHSD.Text);
            // ROUND-9: log đầy đủ tham số add để tra chứng cứ khi user báo item sai dữ liệu
            // (bài học từ bug HSD: tool chỉ log "Slot: N" nên không biết hsd/lock đã truyền gì).
            logo.GMToolLog("[Tool Add Item GM] Tham so: item=" + IdItem + " cbType=" + cbType.SelectedIndex
                + " soluong=" + soluong + " m0=" + cuonghoa + " m1=" + magic1 + " m2=" + magic2
                + " m3=" + magic3 + " m4=" + magic4 + " soul=" + souldTrung + " TuLinh=" + TuLinh
                + " khoa=" + vintLock + " hsd=" + hsd + (chkNoExpiry.Checked ? " (Vinh vien)" : " (co HSD)"));
            if (cbType.SelectedIndex == 0)//do trang
            {
                if (soluong > 1)//do khong gop
                {
                    for (int i = 0; i < soluong; i++)
                    {
                        player.制造物品(num, BitConverter.GetBytes(IdItem), 0);
                    }
                }
                else if (soluong == 1)
                {
                    player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, cuonghoa, magic1, magic2, magic3, magic4, 0, 0, 0, TuLinh, vintLock, hsd);
                }
                RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
            }
            else if (cbType.SelectedIndex == 3)//do trong shop
            {
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    //var itemamount = Items.FLD_WEIGHT;
                    var testmagic1 = Items.FLD_MAGIC1;
                    var testmagic2 = Items.FLD_MAGIC2;
                    var testmagic3 = Items.FLD_MAGIC3;
                    var testmagic4 = Items.FLD_MAGIC4;
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, Items.FLD_MAGIC0, testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, TuLinh, vintLock, hsd);
                        }
                    }
                    else
                    {
                        player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), soluong, Items.FLD_MAGIC0, testmagic1, testmagic2, testmagic3, testmagic4, 0, 0, 0, TuLinh, vintLock, hsd);//IncreaseItemWithAttributes
                    }
                    RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }
            }
            else if (cbType.SelectedIndex == 4)
            {//Máu sâm siêu thị
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    var testmagic1 = 1110000000;
                    int a = 0;
                    if (int.TryParse(txtSLMau.Text, out a))
                    {
                        testmagic1 += a;
                    }
                    //var itemamount = Items.FLD_WEIGHT;
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, Items.FLD_MAGIC0, testmagic1, 0, 0, 0, 0, 0, 0, TuLinh, vintLock, hsd);
                        }
                    }
                    else
                    {
                        player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), soluong, Items.FLD_MAGIC0, testmagic1, 0, 0, 0, 0, 0, 0, TuLinh, vintLock, hsd);
                    }
                    RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }
            }
            else if (cbType.SelectedIndex == 5)
            {//Han ngoc thach, Kim cuong thach
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    var testmagic1 = int.Parse(cboJewelry.SelectedValue.ToString());
                    int a = 0;
                    if (int.TryParse(txtSLJew.Text, out a))
                    {
                        testmagic1 += a;
                    }
                    else
                    {
                        return;
                    }
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, testmagic1, 0, 0, 0, 0, 0, 0, 0, TuLinh, vintLock, hsd);
                        }
                    }
                    else
                    {
                        player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), soluong, testmagic1, 0, 0, 0, 0, 0, 0, 0, TuLinh, vintLock, hsd);
                    }
                    RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }
            }
            else if (cbType.SelectedIndex == 6)
            {//Nhiet huyet thach Vo cong
                var magic0NHT = int.Parse(txtIDVCNHT.Text);
                int a = 0;
                if (int.TryParse(txtSoKC.Text, out a))
                {
                    magic0NHT += a;
                }
                else
                {
                    return;
                }
                for (int i = 0; i < soluong; i++)
                {
                    player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, magic0NHT, 0, 0, 0, 0, 0, 0, 0, TuLinh, vintLock, hsd);
                }
                RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
            }
            else if (cbType.SelectedIndex == 7)
            {//Ky ngoc thach
             //var souldTrung = int.Parse(cbTTSoulTrung.SelectedValue.ToString()/*txtTTSoulTrung.Text*/);
                for (int i = 0; i < soluong; i++)
                {
                    player.增加物品带属性(int.Parse(cboSoulTrung.SelectedValue.ToString()), player.GetUsableInventoryEmptySlot(), 1, souldTrung, 0, 0, 0, 0, 0, 0, 0, TuLinh, vintLock, hsd);
                }
                RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
            }
            else if (cbType.SelectedIndex == 8)
            {//Trang suc cuong hoa
                // BUG-TRANGSUC FIX 2026-09-04 (round-7): prefix m0 phải chọn theo FLD_RESIDE2 của item,
                // không theo combo. Đối chứng 227/231 trang sức thật toàn server (không phải tool add):
                //   Nhẫn (RESIDE2=10) → m0 = 100000xx (强类型=1: súc tấn công, case 1 parser check RESIDE2==10)
                //   Dây chuyền (RESIDE2=7) → m0 = 200000xx (强类型=2, case 7 parser: né tránh võ công)
                //   Khuyên tai (RESIDE2=8) → m0 = 300000xx (强类型=3, case 3 parser: sinh lực * hệ số level)
                // 强类型=2 với RESIDE2=8-13 → case 8..13 break TRỐNG = 0 thuộc tính (round-5 đổi Khuyên
                // tai sang 200000 là sai hướng; code case 3 vốn là chuẩn server gốc).
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    int tsPrefix = Items.FLD_RESIDE2 == 10 ? 100000
                                 : Items.FLD_RESIDE2 == 7 ? 200000
                                 : Items.FLD_RESIDE2 == 8 ? 300000
                                 : 0;
                    if (tsPrefix == 0)
                    {
                        MessageBox.Show("Loại trang sức này (FLD_RESIDE2=" + Items.FLD_RESIDE2 + ") không có đường cường hóa trên server — parser 得到强化 không xử lý. Dùng 'Vũ khi cường hóa' hoặc 'Trang bị cường hóa'.");
                        return;
                    }
                    var strTSUpgrade = tsPrefix.ToString() + (int.Parse(txtTSUpgrade.Text)).ToString("D2");
                    // ROUND-8 FIX (option + soul trung cho trang suc):
                    // Doi chung item that cua 5 user khac (ILoveyou丶/呆呆/东离/K/白玉):
                    // trang suc that mang 2-3 option 8 chu so trong m1-m4 (vd 20000045=Luc PN+45,
                    // 70000012=Cong luc vo cong+12, 30000150=Sinh menh+150) — dung dung format
                    // combo cbOption1-4 (IdOp 5 chu so + value D3). Truoc day case 8 chi lay
                    // FLD_MAGIC1-4 mac dinh DB → GM khong the them option rieng.
                    // Soul trung: encode = 物品_byte[38-39]=flag 1 + [40-43]=ma (Players.cs 81740);
                    // combo cbTTSoulTrung da dung ma soul (27/30/33/36/41/46/51/5/10/15/21/22/23)
                    // — truyen vao o 中级附魂 (tham so thu 11) thay vi 0 nhu truoc.
                    var tsSoulTrung = (cbTTSoulTrung.SelectedIndex >= 1) ? souldTrung : 0;
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, int.Parse(strTSUpgrade), magic1, magic2, magic3, magic4, 0, tsSoulTrung, 0, TuLinh, vintLock, hsd);
                        }
                    }
                    else
                    {
                        player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), soluong, int.Parse(strTSUpgrade), magic1, magic2, magic3, magic4, 0, tsSoulTrung, 0, TuLinh, vintLock, hsd);
                    }
                    RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }

            }
            else if (cbType.SelectedIndex == 9)//pet heaven cuong hoa
            {
                //var CuonghoaHeaven = cbxCHHeaven.SelectedValue.ToString() + (int.Parse(txtHeavenCuongHoa.Text)).ToString("D2");
                ItmeClass Items = ItmeClass.GetItmeID(IdItem);
                if (Items != null)
                {
                    if (soluong > 1 && Items.FLD_SIDE != 1)//do khong gop
                    {
                        for (int i = 0; i < soluong; i++)
                        {
                            player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, cuonghoa, magic1, 0, 0, 0, 0, 0, 0, TuLinh, vintLock, hsd);
                        }
                    }
                    else
                    {
                        player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), soluong, cuonghoa, magic1, 0, 0, 0, 0, 0, 0, TuLinh, vintLock, hsd);
                    }
                    RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                }
            }
            else if (cbType.SelectedIndex == 10)// cuong hoa ao choang
            {
                //cuonghoa = cuonghoa + int.Parse(strChTT);
                if (strch.Equals("00"))
                {
                    cuonghoa = 0;
                }
                if (soluong > 1)//do khong gop
                {
                    for (int i = 0; i < soluong; i++)
                    {
                        player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, 0, 0, TuLinh, vintLock, hsd);
                    }
                }
                else if (soluong == 1)
                {
                    player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, souldTrung, PhamChat, TuLinh, vintLock, hsd);
                }
                RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
            }
            else
            {
                //var magic_op0 = thuoctinh + cuonghoa + (Valuestt >= 10 ? Valuestt = 9 : Valuestt) * 100;
                // TOOL FIX 2026-09-03: strChTT giờ là combined 10-digit chuẩn (chứa cả 强=strchPad)
                // — phải REPLACE chứ không CỘNG (cộng 2 format ra số sai type). Nếu không chọn
                // nguyên tố (strChTT="0") thì giữ nguyên cuonghoa của cbType.
                if (thuoctinh > 0)
                {
                    cuonghoa = int.Parse(strChTT);
                }
                if (strch.Equals("00") && thuoctinh <= 0)
                {
                    cuonghoa = 0;
                }
                if (soluong > 1)//do khong gop
                {
                    for (int i = 0; i < soluong; i++)
                    {
                        player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, 0, 0, TuLinh, vintLock, hsd);
                    }
                }
                else if (soluong == 1)
                {
                    player.增加物品带属性(IdItem, player.GetUsableInventoryEmptySlot(), 1, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, souldTrung, PhamChat, TuLinh, vintLock, hsd);
                }
                RxjhClass.BachBaoCacRecord(player.Userid, player.UserName, (double)IdItem, "AA" + cuonghoa + "RE" + magic1 + "GC" + magic2 + "LI" + magic2, soluong, DateTime.Now.Minute);
                //string textlog = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss") + "Tool Create Item: ";
                //textlog = textlog + ' ' + string.Format(@"Send User {0}, Itemid {1}, So luong {2}, cuong hoa {3}, option 1 {4},
                //option 2 {5}, option3 {6}, option4 {7}, TinhNgo {8}, souldTrung {9}, Lock {10}, hsd {11}",
                //player.UserName, IdItem, soluong, cuonghoa, magic1, magic2, magic3, magic4, TinhNgo, souldTrung, vintLock, hsd);
                //logo.gmtools(textlog, player.GM模式);
            }
        }


        //private bool ValidateBoiCanh()
        //{
        //    if (string.IsNullOrEmpty(txtBoiCanh.Text.Trim()))
        //    {
        //        MessageBox.Show("Bối cảnh nick name không đc để trống!");
        //        return false;
        //    }
        //    if (int.Parse(txtBoiCanh.Text.Trim()) == 0)
        //    {
        //        MessageBox.Show("Bối cảnh nickname không hợp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor1R.Text))
        //    {
        //        MessageBox.Show("Màu 1Red không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor1G.Text))
        //    {
        //        MessageBox.Show("Màu 1Green không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor1B.Text))
        //    {
        //        MessageBox.Show("Màu 1Blue không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor2R.Text))
        //    {
        //        MessageBox.Show("Màu 2Red không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor2G.Text))
        //    {
        //        MessageBox.Show("Màu 2Green không hơp lệ!");
        //        return false;
        //    }
        //    if (!CheckNumber(txtColor2B.Text))
        //    {
        //        MessageBox.Show("Màu 2Blue không hơp lệ!");
        //        return false;
        //    }
        //    return true;
        //}

        //private bool CheckNumber(string text)
        //{
        //    if (string.IsNullOrEmpty(text.Trim()))
        //    {
        //        return false;
        //    }
        //    try
        //    {
        //        if (int.Parse(text.Trim()) >= 0)
        //        {
        //            return true;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        Form1.WriteLine(1, "CheckNumber Erro");
        //        return false;
        //    }
        //    return false;
        //}

        //public void ZodiacSetVipName(Players p_Player, int type, int value, byte[] color1, byte[] color2)
        //{
        //    try
        //    {
        //        int days = int.Parse(txtHieuLuc.Text);
        //        if (days <= 0)
        //        {
        //            MessageBox.Show("Ngày hiệu lực phải lớn hơn 0!");
        //            return;
        //        }

        //        p_Player.SaveDataCharProcedure();
        //        BoiCanhDAO dao = new BoiCanhDAO();
        //        var record = dao.SaveDataBoiCanh(p_Player, days, value, color1, color2);
        //        if (record > 0)
        //        {
        //            MessageBox.Show("Thực hiện thay đổi Bối cảnh NickName User thành Công!");
        //        }
        //    }
        //    catch (Exception exception)
        //    {
        //        MessageBox.Show("Đã có lỗi xảy ra: !" + Environment.NewLine + exception.Message);
        //        return;
        //    }
        //}

        private void BtnVipDelete_Click(object sender, EventArgs e)
        {
            //BoiCanhDAO dao = new BoiCanhDAO();
            HKplayer.ThongBaoHeThong("Bôìi caÒnh NickName của bạn đã hêìt hạn!", 10, DateTime.Now.ToString("HH:mm"));
            //ZodiacSetVipName(HKplayer, 2, 0, BitConverter.GetBytes(-1), BitConverter.GetBytes(-1));
            //dao.DeleteBoiCanh(HKplayer);
        }

        private void TbIDItem_TextChanged(object sender, EventArgs e)
        {
            if (tbIDItem.Text.Trim().Length > 0)
            {
                try
                {
                    ptbItem.Image = Image.FromFile(Application.StartupPath + "\\items\\" + tbIDItem.Text.Trim() + ".jpg");
                }
                catch
                {
                    ptbItem.Image = Image.FromFile(Application.StartupPath + "\\items\\" + 0 + ".jpg");
                }
            }
        }

        private void ChkSendAll_CheckedChanged(object sender, EventArgs e)
        {
            grbOnline.Enabled = chkSendAll.Checked;
            rdbAll.Checked = true;
            tbIDItem.Enabled = true;
        }

        private void BtAdd_Click(object sender, EventArgs e)
        {
            Players players = World.检查玩家name(HKplayer.UserName);
            if (players != null)
            {
                if (ValidateText())
                {
                    try
                    {
                        if (chkSendAll.Checked)
                        {
                            if (rdbAll.Checked)
                            {
                                if (MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ NGƯỜI CHƠI HAY KHÔNG?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                                {
                                    foreach (var item in World.allConnectedChars.Values)
                                    {
                                        SendItems(item);
                                        item.ThongBaoHeThong("bạn nhận đc món quá bất ngờ từ Gm hãy kiểm tra trong túi đồ!", 10, "Hệ Thống");
                                        // TOOL FIX 2026-09-03: 3 hàm add server (增加物品带属性/增加物品/制造物品)
                                        // chỉ ghi TuiOTrangBi trong RAM — không lưu DB → item GM mất khi relog.
                                        item.LuuDuLieuNhanVat();
                                    }
                                    MessageBox.Show("Gửi quà cho Tất cả người chơi đang online thành Công!");
                                }
                            }
                            else if (rdbAllChinh.Checked)
                            {
                                if (MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ CHÍNH PHÁI KHÔNG?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                                {
                                    foreach (var playeri in World.allConnectedChars.Values)
                                    {
                                        if (playeri.Player_Zx == 1)
                                        {
                                            SendItems(playeri);
                                            playeri.ThongBaoHeThong("bạn nhận đc món quá bất ngờ từ Gm hãy kiểm tra trong túi đồ!", 10, "Hệ Thống");
                                            // TOOL FIX 2026-09-03: lưu DB ngay sau add — tránh mất item khi relog
                                            playeri.LuuDuLieuNhanVat();
                                        }
                                    }

                                    MessageBox.Show("Gửi quà cho Tất cả người chơi chính phái đang online thành Công!");
                                }
                            }
                            else if (rdbAllTa.Checked)
                            {
                                if (MessageBox.Show("Bạn có muốn tặng quà cho TOÀN BỘ TÀ PHÁI KHÔNG?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                                {
                                    foreach (var playeri in World.allConnectedChars.Values)
                                    {
                                        if (playeri.Player_Zx == 2)
                                        {
                                            SendItems(playeri);
                                            playeri.ThongBaoHeThong("bạn nhận đc món quá bất ngờ từ Gm hãy kiểm tra trong túi đồ!", 10, "Hệ Thống");
                                            // TOOL FIX 2026-09-03: lưu DB ngay sau add — tránh mất item khi relog
                                            playeri.LuuDuLieuNhanVat();
                                        }
                                    }
                                    MessageBox.Show("Gửi quà cho Tất cả người chơi tà phái đang online thành Công!");
                                }
                            }
                        }
                        else
                        {
                            if (MessageBox.Show(string.Format("Bạn có muốn tặng quà cho người chơi {0}?", HKplayer.UserName), "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                            {
                                SendItems(HKplayer);
                                HKplayer.ThongBaoHeThong("bạn nhận đc món quá bất ngờ từ Gm hãy kiểm tra trong túi đồ!", 10, "Hệ Thống");
                            }
                        }
                        HKplayer.初始化装备篮包裹();
                        HKplayer.初始化凝神珠包裹();
                        HKplayer.更新金钱和负重();
                        // TOOL FIX 2026-09-03: 3 hàm add server chỉ ghi RAM —
                        // không lưu DB → item GM add MẤT khi relog. Lưu ngay tại đây.
                        HKplayer.LuuDuLieuNhanVat();
                        ClearAttribute();
                        Reload_Gui();
                    }
                    catch (Exception ex)
                    {
                        Form1.WriteLine(1, "BtAdd_Click Erro [" + HKplayer.UserName + "]: " + ex.Message + " | Stack: " + ex.StackTrace);
                        MessageBox.Show("Đã có lỗi xảy ra khi gửi vật phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }


        //private void btnGetInfo_Click(object sender, EventArgs e)
        //{
        //    CreateInfoItem();
        //}

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch ((sender as TabControl).SelectedIndex)
            {
                case 0:
                    // Do nothing here (let's suppose that TabPage index 0 is the address information which is already loaded.
                    break;
                case 1:
                    //BoiCanhDAO dao = new BoiCanhDAO();
                    dgvListVipName.AutoGenerateColumns = false;
                    //dgvListVipName.DataSource = dao.GetAllList();
                    LoadGrid();
                    break;
            }
        }

        private void LoadGrid()
        {

            dgvListVipName.Columns[0].DataPropertyName = "ID";
            dgvListVipName.Columns[1].DataPropertyName = "FLD_PID";
            dgvListVipName.Columns[2].DataPropertyName = "FLD_NAME";
            dgvListVipName.Columns[3].DataPropertyName = "TYPE";
            dgvListVipName.Columns[4].DataPropertyName = "FromDate";
            dgvListVipName.Columns[5].DataPropertyName = "ToDate";
        }

        private void TxtBoiCanh_TextChanged(object sender, EventArgs e)
        {
            if (txtBoiCanh.Text.Trim().Length > 0)
            {
                try
                {
                    ptbBoiCanh.Image = Image.FromFile(Application.StartupPath + "\\items\\BC_" + txtBoiCanh.Text.Trim() + ".png");
                }
                catch (Exception)
                {
                    Form1.WriteLine(1, "txtBoiCanh_TextChanged Erro");
                }

            }
        }

        private void LblShowKC_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //frmShowKC frm = new frmShowKC();
            //frm.Show();
        }

        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            StringBuilder strShow = new StringBuilder();
            strShow.AppendLine("========Thuộc tính Trung cấp kỳ ngọc thạch=============");
            strShow.AppendLine("27    Phục cừu 5% Vũ khí - Xác suất giảm 1/3 HP (chỉ tác dụng trên quái)");
            strShow.AppendLine("30    Hấp hồn 3% Vũ khí - Xác suất tăng gấp đôi tỉ lệ hút hồn");
            strShow.AppendLine("33    Kỳ duyên 3% Vũ khí - Xác suất tăng x2 kinh nghiệm");
            strShow.AppendLine("36    Phẫn nộ 3% Vũ khí - Xác suất xuất hiện 20% sát thương");
            strShow.AppendLine("41    Di tinh 5% Áo giáp - Xác suất giảm 1/2 sát thương võ công khi bị tấn công");
            strShow.AppendLine("46    Hộ thể 5% Áo giáp - Khi bị quái tấn công có xác suất nhận được trạng thái bất tử trong 3s.");
            strShow.AppendLine("51    Hỗn Nguyên 5% Áo giáp - Khi bị quái tấn công có xác suất chuyển sát thương nhận vào thành năng lượng (MP)");
            strShow.AppendLine("==========Thuộc tính Hạ cấp kỳ ngọc thạch=========");
            strShow.AppendLine("5    Tâm 5% - tăng lượng mana và ulpt (1~5% )");
            strShow.AppendLine("10   Khí 5% - tăng sức tấn công (1~5% )");
            strShow.AppendLine("15     Thể 5% - tăng lượng máu và def (1~5% )");
            strShow.AppendLine("21     Hồn 1% - tăng né tránh và chính xác (1~5% )");
            strShow.AppendLine("22     Tỉnh ngộ cấp +1");
            strShow.AppendLine("23     Tỉnh ngộ cấp +2");

            // Hiển thị thông tin trong MessageBox với nút OK
            MessageBox.Show(strShow.ToString(), "Thông tin kỳ ngọc thạch", MessageBoxButtons.OK);
        }

        //private void FormInventory_Load(object sender, EventArgs e)
        //{
        //    Reload.Stop();
        //}

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (!Mo_khoa_Reload)
            {
                if (cbNameNpc.Text == "")
                {
                    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (HKplayer == null)
                {
                    MessageBox.Show("Chưa có nhân vật nào online!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    Players players2 = World.检查玩家name(cbNameNpc.Text.Trim());
                    if (players2 != null)
                    {
                        if (players2.UserName == cbNameNpc.Text.Trim())
                        {
                            cbNameNpc.Enabled = false;

                            HKplayer = players2;

                            btnSubmit.Text = "Mở khóa";

                            LoadUserInfo();
                            LoadCharInfo();
                            Reload.Start();

                            HamTaoClick();
                            if (Mo_Trang_bi_SO == 6)
                            {
                                HamTaoTuiDoNhiemVu();
                            }
                            else
                            {
                                HamTaoTuiDoChinh();
                                HamTaoTuiDoPhu();
                                HamTaoKhoRieng();//
                                HamTaoKhoChung();//
                                HamTaoKhoHeaven();

                                HamTaoDanhItemTuiPet();//

                                HamTaoKhoMoRong();//
                                ReloadPillList();
                                HamTaoDanhSachPill();
                            }
                            tbIDItem.Enabled = true;
                            Mo_khoa_Reload = true;
                            groupBox_Chuyen_Class.Enabled = true;
                        }
                        else
                        {
                            // KHÔNG online -> chế độ OFFLINE: nạp thẳng từ DB theo tên.
                            // Chỉ cho phép xem/sửa thông số và tiền; thao tác item/túi
                            // cần Players online nên bị khóa ở chế độ này.
                            try
                            {
                                DataTable dtChar = DBA.GetDBToDataTable(string.Format(
                                    "SELECT TOP 1 FLD_ID, FLD_NAME FROM TBL_XWWL_Char WHERE FLD_NAME='{0}'",
                                    cbNameNpc.Text.Trim().Replace("'", "''")), "GameServer");
                                if (dtChar.Rows.Count == 0)
                                {
                                    MessageBox.Show("Tên nhân vật không đúng hoặc không có trong DB!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                                Players offlinePlayer = new Players(null);
                                offlinePlayer.Userid = Convert.ToString(dtChar.Rows[0]["FLD_ID"]);
                                offlinePlayer.UserName = cbNameNpc.Text.Trim();
                                offlinePlayer.读出人物数据();
                                HKplayer = offlinePlayer;
                                CheDoOffline = true;
                                cbNameNpc.Enabled = false;
                                btnSubmit.Text = "Mở khóa";
                                LoadUserInfo();
                                LoadCharInfo();
                                ReloadPillList();
                                HamTaoDanhSachPill();
                                tbIDItem.Enabled = false;      // thao tác item cần online
                                groupBox_Chuyen_Class.Enabled = false;
                                textOnAndOFF.Text = "OFFLINE";
                                Mo_khoa_Reload = false;        // timer KHÔNG chạy offline
                                groupAddLevel.Enabled = true;  // cho phép sửa thông số
                                MessageBox.Show("Đã nạp nhân vật [" + HKplayer.UserName + "] ở CHẾ ĐỘ OFFLINE từ DB.\r\n\r\n- Được: xem + sửa tiền (@/@X/Coin/vàng), ATK/DEF/HP/MP/VH, level.\r\n- Không được: add/xóa item, thao tác túi/kho — nhân vật phải online.",
                                    "Chế độ offline", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                Form1.WriteLine(1, "[Tool GM] Mo offline erro: " + ex.Message);
                                MessageBox.Show("Lỗi nạp nhân vật offline: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            else if (Mo_khoa_Reload)
            {
                btnSubmit.Text = "Mở";
                Reload.Stop();
                Reload.Enabled = false;
                KhoaHet();
                CheDoOffline = false;
            }
        }

        private void Reload_Tick_item(object sender, EventArgs e)
        {
            if (Mo_khoa_Reload)
            {
                int checknum = 1;
                try
                {
                    checknum = 2;
                    Players players = World.检查玩家name(HKplayer.UserName);
                    checknum = 3;
                    if (players != null)
                    {
                        checknum = 4;
                        LoadUserInfo();
                        checknum = 5;
                        // BUG-REFRESH FIX 2026-09-04 (round-7): LoadInventor (17 ô trang bị đang mặc),
                        // LoadInventor_NTC (15 ô ngưng thần châu) và GetKhoMoRongItem (4 grid kho mở rộng)
                        // trước đây KHÔNG có trong chu kỳ refresh nào — chỉ chạy 1 lần lúc bấm Mở.
                        // Kéo item giữa túi ↔ người / trong 4 grid đó thì tool không bao giờ cập nhật.
                        checknum = 16;
                        LoadInventor();
                        LoadInventor_NTC();
                        GetKhoMoRongItem();
                        if (Mo_Trang_bi_SO != 6)
                        {
                            checknum = 6;
                            GetTuiDoChinhItem();
                            checknum = 7;
                            GetTuiDoPhuItem();
                            checknum = 8;
                            GetKhoRiengItem();
                            checknum = 9;
                            GetKhoChungItem();
                            checknum = 10;
                            GetKhoHeavenItem();
                        }
                        else
                        {
                            checknum = 11;
                            GetTuiDoItemNhiemVu();
                            checknum = 12;
                            GetTuiDoPhuItem();
                            checknum = 13;
                            GetKhoRiengItem();
                            checknum = 14;
                            GetKhoChungItem();
                            checknum = 15;
                            GetKhoHeavenItem();
                        }
                        checknum = 17;
                    }
                    else
                    {
                        checknum = 18;
                        Mo_khoa_Reload = false;
                        checknum = 19;
                        Reload.Stop();
                        KhoaHet();
                        checknum = 20;
                        //MessageBox.Show("Nhân vật đã thoát game rồi!");
                        //checknum = 21;
                    }
                    checknum = 22;
                }
                catch
                {
                    Mo_khoa_Reload = false;
                    Reload.Stop();
                    Form1.WriteLine(1, "Reload_Tick_item Erro checknum: " + checknum);
                }
            }
        }

        private void Reload_Gui()
        {
            if (Mo_khoa_Reload)
            {
                LoadUserInfo();
                if (Mo_Trang_bi_SO != 6)
                {
                    GetTuiDoChinhItem();
                    GetTuiDoPhuItem();
                    GetKhoRiengItem();
                    GetKhoChungItem();
                    GetKhoHeavenItem();
                }
                else
                {
                    GetTuiDoItemNhiemVu();
                    GetTuiDoPhuItem();
                    GetKhoRiengItem();
                    GetKhoChungItem();
                    GetKhoHeavenItem();
                }
            }
        }

        PictureBox ViTriTuiDo;
        List<PictureBox> TuiDoChinh;
        List<PictureBox> TuiDoPhu;

        PictureBox ViTriTuiNhiemVu;
        List<PictureBox> TuiDoNhiemVu;


        PictureBox ViTriKhoDo;
        List<PictureBox> KhoRieng;
        List<PictureBox> KhoChung;

        PictureBox ViTriKhoHeaven;
        List<PictureBox> KhoHeaven;

        PictureBox ViTri_Tui_Pet;
        List<PictureBox> ITEM_Tui_Pet;


        PictureBox ViTriPILL;
        List<PictureBox> Pill_List;

        List<PictureBox> NTC_Dong;

        List<PictureBox> AoChoang_Grid;

        List<PictureBox> HopTo_Grid;

        List<PictureBox> NgocTT_Grid;

        List<PictureBox> KhoLinhThu_Grid;

        private void KhoaHet()
        {
            Reload.Stop();
            Reload.Enabled = false;
            btnSubmit.Text = "Mở";
            cbNameNpc.Enabled = true;
            textID.Clear();
            textPASS.Clear();
            text_Mail.Clear();
            text_Trade.Clear();
            text_IP.Clear();
            //txtName.Clear();
            //txtLevel.Clear();
            textBoxAddLevel.Clear();
            txtHePhai.Clear();
            txtTheLuc.Clear();
            txtJobLv.Clear();
            txtMoney.Clear();
            txtVoHuan.Clear();
            txtSEX.Clear();
            txtMoney_kho_rieng.Clear();
            txtMoney_kho_chung.Clear();
            textBoxAddDonate.Clear();
            textBox_addCash.Clear();
            textBox_addCashX.Clear();
            textBox_addCoin.Clear();
            textBox_add_ATK.Clear();
            textBox_add_DEF.Clear();
            textBox_add_HP.Clear();
            textBox_add_MP.Clear();
            textBox_add_VH.Clear();
            //txtCash.Clear();
            cbxChuyenClass.Text = "NONE";
            cbxTheLuc.Text = "NONE";
            cbxSEX.Text = "NONE";
            textOnAndOFF.Clear();
            cbTinhNgo.Enabled = false;
            groupAddLevel.Enabled = false;
            checkBox_Dung_Loading.Checked = false;

            tbIDItem.Enabled = false;
            groupBox_Chuyen_Class.Enabled = false;
            //
            ListPILL.Clear();
            DanhSachPill.Clear();
            grvData.DataSource = null;
            for (int i = 0; i <= 16; i++)
            {
                HideInventor(i);
            }
            for (int ntc = 0; ntc < 15; ntc++)
            {
                HideInventor_NTC(ntc);
            }
            HideInventor_Khoa();
            HideKhoMoRong();
        }

        private void HideInventor_Khoa()
        {
            if (TuiDoChinh != null && TuiDoChinh.Count > 0)
            {
                foreach (PictureBox ViTri in TuiDoChinh)
                {
                    ViTri.Visible = false;
                }
            }
            if (Mo_Trang_bi_SO == 6)
            {
                if (TuiDoNhiemVu != null && TuiDoNhiemVu.Count > 0)
                {
                    foreach (PictureBox ViTri in TuiDoNhiemVu)
                    {
                        ViTri.Visible = false;
                    }
                }
            }
            if (TuiDoPhu != null && TuiDoPhu.Count > 0)
            {
                foreach (PictureBox ViTri in TuiDoPhu)
                {
                    ViTri.Visible = false;
                }
            }
            if (KhoChung != null && KhoChung.Count > 0)
            {
                foreach (PictureBox ViTri in KhoChung)
                {
                    ViTri.Visible = false;
                }
            }
            if (KhoRieng != null && KhoRieng.Count > 0)
            {
                foreach (PictureBox ViTri in KhoRieng)
                {
                    ViTri.Visible = false;
                }
            }
            if (KhoHeaven != null && KhoHeaven.Count > 0)
            {
                foreach (PictureBox ViTri in KhoHeaven)
                {
                    ViTri.Visible = false;
                }
            }
            if (ITEM_Tui_Pet != null && ITEM_Tui_Pet.Count > 0)
            {
                foreach (PictureBox ViTri in ITEM_Tui_Pet)
                {
                    ViTri.Visible = false;
                }
            }
            if (Pill_List != null && Pill_List.Count > 0)
            {
                foreach (PictureBox ViTri in Pill_List)
                {
                    ViTri.Visible = false;
                }
            }
            Mo_khoa_Reload = false;
        }

        private void HideInventor(int index)
        {
            switch (index)
            {
                case 0:
                    picAo.Visible = false;
                    break;
                case 1:
                    picTayTrai.Visible = false;
                    break;
                case 2:
                    picTayPhai.Visible = false;
                    break;
                case 3:
                    picVuKhi.Visible = false;
                    break;
                case 4:
                    picGiay.Visible = false;
                    break;
                case 5:
                    picGiap.Visible = false;
                    break;
                case 6:
                    picDayChuyen.Visible = false;
                    break;
                case 7:
                    picBongTaiTrai.Visible = false;
                    break;
                case 8:
                    picBongTaiPhai.Visible = false;
                    break;
                case 9:
                    picNhanTrai.Visible = false;
                    break;
                case 10:
                    picNhanPhai.Visible = false;
                    break;

                case 11:
                    picAoChoang.Visible = false;
                    break;
                case 12:
                    picPhuKien.Visible = false;
                    break;
                case 13:
                    picAoGuild.Visible = false;
                    break;
                case 14:
                    picPet.Visible = false;
                    break;
                case 15:
                    picPET2.Visible = false;
                    break;
                case 16:
                    pic_Ha_Ngoc.Visible = false;
                    break;
            }
        }

        private void HideInventor_NTC(int index)
        {
            if (index < 6)
            {
                switch (index)
                {
                    case 0:
                        picture_NTC1.Visible = false;
                        break;
                    case 1:
                        picture_NTC2.Visible = false;
                        break;
                    case 2:
                        picture_NTC3.Visible = false;
                        break;
                    case 3:
                        picture_NTC4.Visible = false;
                        break;
                    case 4:
                        picture_NTC5.Visible = false;
                        break;
                    case 5:
                        picture_NTC6.Visible = false;
                        break;
                }
            }
            else if (NTC_Dong != null && index - 6 < NTC_Dong.Count)
            {
                NTC_Dong[index - 6].Visible = false;
                NTC_Dong[index - 6].Image = null;
            }
        }

        private void HamTaoKhoRieng()
        {
            KhoRieng = new List<PictureBox>();
            for (int i = 0; i < 60; i++)
            {
                var name = string.Format("KhoRiengViTri{0}", i);
                ViTriKhoDo = new PictureBox
                {
                    Tag = i,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 918 + 33 * Vitri;
                int Y = 113 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoDo.Location = point;
                this.Controls.Add(ViTriKhoDo);
                KhoRieng.Add(ViTriKhoDo);
                ViTriKhoDo.BringToFront();
                ViTriKhoDo.Click += HienThiInfo_kho;
                ViTriKhoDo.Name = name;
            }
            GetKhoRiengItem();
        }
        private void GetKhoRiengItem()
        {
            try
            {
                for (int i = 0; i < 60; i++)
                {
                    int ItemID = BitConverter.ToInt32(HKplayer.KhoLuuRieng[i].物品ID, 0);//库 - > kho rieng
                    var name = string.Format("KhoRiengViTri{0}", i);
                    foreach (PictureBox ViTri in KhoRieng)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetKhoRiengItem Erro");
            }
        }
        private void HamTaoKhoChung()
        {
            KhoChung = new List<PictureBox>();
            for (int i = 0; i < 60; i++)
            {
                var name = string.Format("KhoChungViTri{0}", i);
                ViTriKhoDo = new PictureBox
                {
                    Tag = i + 100,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 1202 + 33 * Vitri;
                int Y = 113 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoDo.Location = point;
                this.Controls.Add(ViTriKhoDo);
                KhoChung.Add(ViTriKhoDo);
                ViTriKhoDo.BringToFront();
                ViTriKhoDo.Click += HienThiInfo_kho;
                ViTriKhoDo.Name = name;
            }
            GetKhoChungItem();
        }

        private void GetKhoChungItem()
        {
            try
            {
                for (int i = 0; i < 60; i++)
                {
                    int ItemID = BitConverter.ToInt32(HKplayer.KhoLuuChung[i].物品ID, 0);// KHO CHUNG
                    var name = string.Format("KhoChungViTri{0}", i);
                    foreach (PictureBox ViTri in KhoChung)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetKhoChungItem Erro");
            }
        }

        private void HamTaoKhoHeaven()
        {
            KhoHeaven = new List<PictureBox>();
            for (int i = 0; i < 20; i++)
            {
                var name = string.Format("KhoHeavenViTri{0}", i);
                ViTriKhoHeaven = new PictureBox
                {
                    Tag = i,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 4;
                int SoDong = i / 4;
                int X = 1484 + 33 * Vitri;
                int Y = 368 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriKhoHeaven.Location = point;
                this.Controls.Add(ViTriKhoHeaven);
                KhoHeaven.Add(ViTriKhoHeaven);
                ViTriKhoHeaven.BringToFront();
                ViTriKhoHeaven.Click += HienThiInfo_kho_Heaven;
                ViTriKhoHeaven.Name = name;
            }
            GetKhoHeavenItem();
        }

        private void GetKhoHeavenItem()
        {
            try
            {
                for (int i = 0; i < 20; i++)
                {
                    int ItemID = BitConverter.ToInt32(HKplayer.灵宠仓库[i].物品ID, 0);// KHO CHUNG
                    var name = string.Format("KhoHeavenViTri{0}", i);
                    foreach (PictureBox ViTri in KhoHeaven)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetKhoChungItem Erro");
            }
        }

        private void HamTaoTuiDoPhu()
        {
            TuiDoPhu = new List<PictureBox>();
            for (int i = 36; i < 96; i++)
            {
                var name = string.Format("Vitri{0}", i);
                ViTriTuiDo = new PictureBox
                {
                    Tag = i + 100,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                //ViTriTuiDo = new PictureBox();
                //ViTriTuiDo.Tag = i + 100;
                //ViTriTuiDo.BackColor = Color.Black;
                //ViTriTuiDo.Size = new Size(32, 32);
                //ViTriTuiDo.Visible = false;
                int Vitri = (i - 36) % 6;
                int SoDong = (i - 36) / 6;
                int X = 36 + 33 * Vitri;
                int Y = 306 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriTuiDo.Location = point;
                this.Controls.Add(ViTriTuiDo);
                TuiDoPhu.Add(ViTriTuiDo);
                ViTriTuiDo.BringToFront();
                ViTriTuiDo.Click += HienThiInfo;
                ViTriTuiDo.Name = name;
            }
            GetTuiDoPhuItem();
        }
        private void GetTuiDoPhuItem()
        {
            try
            {
                HKplayer.初始化凝神珠包裹();
                for (int i = 36; i < 96; i++)
                {
                    int ItemID = (int)HKplayer.TuiOTrangBi[i].Get物品ID;
                    var name = string.Format("Vitri{0}", i);
                    foreach (PictureBox ViTri in TuiDoPhu)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetTuiDoPhuItem Erro");
            }
        }

        private void HamTaoDanhItemTuiPet()
        {
            if (HKplayer.人物灵兽 != null)
            {
                ITEM_Tui_Pet = new List<PictureBox>();
                for (int i = 0; i < 16; i++)
                {
                    var name = string.Format("ViTriTuiPet{0}", i);
                    ViTri_Tui_Pet = new PictureBox
                    {
                        Tag = i,
                        BackColor = Color.Black,
                        Size = new Size(32, 32),
                        Visible = false
                    };
                    int Vitri = i % 4;
                    int SoDong = i / 4;
                    int X = 1465 + 33 * Vitri;
                    int Y = 91 + 35 * SoDong;
                    Point point = new Point(X, Y);
                    ViTri_Tui_Pet.Location = point;
                    this.Controls.Add(ViTri_Tui_Pet);
                    ITEM_Tui_Pet.Add(ViTri_Tui_Pet);
                    ViTri_Tui_Pet.BringToFront();
                    ViTri_Tui_Pet.Click += HienThiInfo_Tui_Pet;
                    ViTri_Tui_Pet.Name = name;
                }
                GetHamTaoDanhTuiPet();
            }
        }

        private void GetHamTaoDanhTuiPet()
        {
            try
            {
                for (int i = 0; i < 16; i++)
                {
                    int ItemID = (int)HKplayer.人物灵兽.宠物装备栏[i].Get物品ID;
                    var name = string.Format("ViTriTuiPet{0}", i);
                    foreach (PictureBox ViTri in ITEM_Tui_Pet)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetHamTaoDanhTuiPet Erro");
            }
        }

        //

        private void HamTaoDanhSachPill()
        {
            if (Pill_List != null)
            {
                foreach (PictureBox old in Pill_List)
                {
                    Controls.Remove(old);
                    old.Dispose();
                }
            }
            Pill_List = new List<PictureBox>();
            for (int i = 0; i < 50; i++)
            {
                var name = string.Format("PILLViTri{0}", i);
                ViTriPILL = new PictureBox
                {
                    Tag = i,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 8;
                int SoDong = i / 8;
                int X = 1160 + 33 * Vitri;
                int Y = 516 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriPILL.Location = point;
                this.Controls.Add(ViTriPILL);
                Pill_List.Add(ViTriPILL);
                ViTriPILL.BringToFront();
                ViTriPILL.Click += HienThiInfo_Pill;
                ViTriPILL.Name = name;
            }
            GetHamTaoDanhSachPill();
        }

        private void GetHamTaoDanhSachPill()
        {
            try
            {
                for (int i = 0; i < DanhSachPill.Count; i++)//DanhSachPill
                {
                    int ItemID = DanhSachPill[i];
                    var name = string.Format("PILLViTri{0}", i);
                    foreach (PictureBox ViTri in Pill_List)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetHamTaoDanhSachPill Erro");
            }
        }

        private void HienThiInfo(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);

            // Ô silhouette: trang 0 = đồ đang mặc, trang 1 = đồ phụ, trang 2 = đồ thần.
            // Tag >= 100 là ô túi nhân vật (TuiOTrangBi). Mapping phải khớp LoadInventor
            // để item hiển thị và item mở trong ItemInfo luôn là cùng một ô kho.
            int loaiTrangBi;
            if (index >= 100) loaiTrangBi = ItemStorageResolver.Inventory;
            else if (Mo_Trang_bi_SO == 1) loaiTrangBi = ItemStorageResolver.SupportEquipment;
            else if (Mo_Trang_bi_SO == 2) loaiTrangBi = ItemStorageResolver.DivineEquipment;
            else loaiTrangBi = ItemStorageResolver.Equipped;
            if (index < 100)
            {
                if (GetItemID(index, loaiTrangBi) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, loaiTrangBi), ItmeClass.得到物品显示名称(GetItemID(index, loaiTrangBi)), GetItemPhamChat(index, loaiTrangBi), GetItemCuongHoa(index, loaiTrangBi), GetItemLevel(index, loaiTrangBi), GetItemTheLuc(index, loaiTrangBi), GetItemOptionType(index, 1, loaiTrangBi), GetItemOptionLevel(index, 1, loaiTrangBi), GetItemOptionType(index, 2, loaiTrangBi), GetItemOptionLevel(index, 2, loaiTrangBi), GetItemOptionType(index, 3, loaiTrangBi), GetItemOptionLevel(index, 3, loaiTrangBi), GetItemOptionType(index, 4, loaiTrangBi), GetItemOptionLevel(index, 4, loaiTrangBi), GetThuocTinh(index, loaiTrangBi), GetThuocTinhLevel(index, loaiTrangBi), GetTinhNgo(index, loaiTrangBi), GetTrungCap(index, loaiTrangBi), GetKhoa(index, loaiTrangBi), loaiTrangBi, index, HKplayer);
                    Info.ShowDialog();
                }
            }
            else
            {
                index -= 100;
                // Tag ô túi = i+100 → index 0..95 trên TuiOTrangBi (96 ô). Trước đây gọi type 1
                // (TrangBiOHoTro — 15 ô) nên crash IndexOutOfRange từ ô thứ 15 trở đi.
                if (GetItemID(index, 3) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 3), ItmeClass.得到物品显示名称(GetItemID(index, 3)), GetItemPhamChat(index, 3), GetItemCuongHoa(index, 3), GetItemLevel(index, 3), GetItemTheLuc(index, 3), GetItemOptionType(index, 1, 3), GetItemOptionLevel(index, 1, 3), GetItemOptionType(index, 2, 3), GetItemOptionLevel(index, 2, 3), GetItemOptionType(index, 3, 3), GetItemOptionLevel(index, 3, 3), GetItemOptionType(index, 4, 3), GetItemOptionLevel(index, 4, 3), GetThuocTinh(index, 3), GetThuocTinhLevel(index, 3), GetTinhNgo(index, 3), GetTrungCap(index, 3), GetKhoa(index, 3), 3, index, HKplayer);
                    Info.ShowDialog();
                }
            }
        }

        private void HienThiInfo_NhiemVu(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (Mo_Trang_bi_SO == 6)
            {
                if (GetItemID(index, 6) != 0)// tui do than
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 6), ItmeClass.得到物品显示名称(GetItemID(index, 6)), GetItemPhamChat(index, 6), GetItemCuongHoa(index, 6), GetItemLevel(index, 6), GetItemTheLuc(index, 6), GetItemOptionType(index, 1, 6), GetItemOptionLevel(index, 1, 6), GetItemOptionType(index, 2, 6), GetItemOptionLevel(index, 2, 6), GetItemOptionType(index, 3, 6), GetItemOptionLevel(index, 3, 6), GetItemOptionType(index, 4, 6), GetItemOptionLevel(index, 4, 6), GetThuocTinh(index, 6), GetThuocTinhLevel(index, 6), GetTinhNgo(index, 6), GetTrungCap(index, 6), GetKhoa(index, 6), 6, index, HKplayer);
                    Info.ShowDialog();
                }
            }
        }


        private void HienThiInfo_kho(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (index < 100)
            {
                if (GetItemID(index, 4) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 4), ItmeClass.得到物品显示名称(GetItemID(index, 4)), GetItemPhamChat(index, 4), GetItemCuongHoa(index, 4), GetItemLevel(index, 4), GetItemTheLuc(index, 4), GetItemOptionType(index, 1, 4), GetItemOptionLevel(index, 1, 4), GetItemOptionType(index, 2, 4), GetItemOptionLevel(index, 2, 4), GetItemOptionType(index, 3, 4), GetItemOptionLevel(index, 3, 4), GetItemOptionType(index, 4, 4), GetItemOptionLevel(index, 4, 4), GetThuocTinh(index, 4), GetThuocTinhLevel(index, 4), GetTinhNgo(index, 4), GetTrungCap(index, 4), GetKhoa(index, 4), 4, index, HKplayer);
                    Info.ShowDialog();
                }
            }
            else
            {
                index -= 100;
                if (GetItemID(index, 5) != 0)
                {
                    ItemInfo Info = new ItemInfo(GetItemID(index, 5), ItmeClass.得到物品显示名称(GetItemID(index, 5)), GetItemPhamChat(index, 5), GetItemCuongHoa(index, 5), GetItemLevel(index, 5), GetItemTheLuc(index, 5), GetItemOptionType(index, 1, 5), GetItemOptionLevel(index, 1, 5), GetItemOptionType(index, 2, 5), GetItemOptionLevel(index, 2, 5), GetItemOptionType(index, 3, 5), GetItemOptionLevel(index, 3, 5), GetItemOptionType(index, 4, 5), GetItemOptionLevel(index, 4, 5), GetThuocTinh(index, 5), GetThuocTinhLevel(index, 5), GetTinhNgo(index, 5), GetTrungCap(index, 5), GetKhoa(index, 5), 5, index, HKplayer);
                    Info.ShowDialog();
                }
            }
        }

        private void HienThiInfo_NTC(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (GetItemID(index, 10) != 0)// trang bi than (Ngung Than Chau)
            {
                ItemInfo Info = new ItemInfo(GetItemID(index, 10), ItmeClass.得到物品显示名称(GetItemID(index, 10)), GetItemPhamChat(index, 10), GetItemCuongHoa(index, 10), GetItemLevel(index, 10), GetItemTheLuc(index, 10), GetItemOptionType(index, 1, 10), GetItemOptionLevel(index, 1, 10), GetItemOptionType(index, 2, 10), GetItemOptionLevel(index, 2, 10), GetItemOptionType(index, 3, 10), GetItemOptionLevel(index, 3, 10), GetItemOptionType(index, 4, 10), GetItemOptionLevel(index, 4, 10), GetThuocTinh(index, 10), GetThuocTinhLevel(index, 10), GetTinhNgo(index, 10), GetTrungCap(index, 10), GetKhoa(index, 10), 10, index, HKplayer);
                Info.ShowDialog();
            }
        }

        // Click item ở 4 kho mở rộng -> mở ItemInfo (LoaiKho 11=Áo choàng, 12=Hợp tổ, 13=Ngọc TT, 14=Kho灵兽)
        private void HienThiInfo_KhoMoRong(object sender, EventArgs e)
        {
            int soO = Convert.ToInt32(((PictureBox)sender).Tag);
            int loaiKho;
            LoaiVatPham[] mang;
            PictureBox pbClick = sender as PictureBox;
            if (AoChoang_Grid != null && AoChoang_Grid.Contains(pbClick)) { loaiKho = 11; mang = HKplayer.BaLoAoChoang; }
            else if (HopTo_Grid != null && HopTo_Grid.Contains(pbClick)) { loaiKho = 12; mang = HKplayer.TuiBaLoHangTapHoa; }
            else if (NgocTT_Grid != null && NgocTT_Grid.Contains(pbClick)) { loaiKho = 13; mang = HKplayer.TuiNgocTinhThan; }
            else { loaiKho = 14; mang = HKplayer.灵兽仓库; }
            try
            {
                if (soO >= mang.Length) return;
                LoaiVatPham vp = mang[soO];
                int itemId = Convert.ToInt32(vp.Get物品ID);
                if (itemId == 0) return;
                ItmeClass cls = ItmeClass.GetItmeID(itemId);
                ItemInfo Info = new ItemInfo(itemId, ItmeClass.得到物品显示名称(itemId), vp.FLD_FJ_进化, vp.FLD_强化数量, (cls != null) ? cls.FLD_LEVEL : 0, (cls != null) ? cls.FLD_ZX : 0, vp.属性1.属性类型, vp.属性1.属性数量, vp.属性2.属性类型, vp.属性2.属性数量, vp.属性3.属性类型, vp.属性3.属性数量, vp.属性4.属性类型, vp.属性4.属性数量, vp.物品属性阶段类型, vp.物品属性阶段数, vp.FLD_FJ_觉醒, vp.FLD_FJ_中级附魂, vp.物品绑定 ? 1 : 0, loaiKho, soO, HKplayer);
                Info.ShowDialog();
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] HienThiInfo_KhoMoRong Erro: " + ex.Message);
            }
        }

        private void HienThiInfo_Pill(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (index < DanhSachPill.Count && GetItemID(index, 7) != 0)
            {
                ItemInfo Info = new ItemInfo(GetItemID(index, 7), ItmeClass.得到物品显示名称(GetItemID(index, 7)), GetItemPhamChat(index, 7), GetItemCuongHoa(index, 7), GetItemLevel(index, 7), GetItemTheLuc(index, 7), GetItemOptionType(index, 1, 7), GetItemOptionLevel(index, 1, 7), GetItemOptionType(index, 2, 7), GetItemOptionLevel(index, 2, 7), GetItemOptionType(index, 3, 7), GetItemOptionLevel(index, 3, 7), GetItemOptionType(index, 4, 7), GetItemOptionLevel(index, 4, 7), GetThuocTinh(index, 7), GetThuocTinhLevel(index, 7), GetTinhNgo(index, 7), GetTrungCap(index, 7), GetKhoa(index, 7), 7, index, HKplayer);
                Info.ShowDialog();
            }
        }

        private void HienThiInfo_Tui_Pet(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (GetItemID(index, 8) != 0)
            {
                ItemInfo Info = new ItemInfo(GetItemID(index, 8), ItmeClass.得到物品显示名称(GetItemID(index, 8)), GetItemPhamChat(index, 8), GetItemCuongHoa(index, 8), GetItemLevel(index, 8), GetItemTheLuc(index, 8), GetItemOptionType(index, 1, 8), GetItemOptionLevel(index, 1, 8), GetItemOptionType(index, 2, 8), GetItemOptionLevel(index, 2, 8), GetItemOptionType(index, 3, 8), GetItemOptionLevel(index, 3, 8), GetItemOptionType(index, 4, 8), GetItemOptionLevel(index, 4, 8), GetThuocTinh(index, 8), GetThuocTinhLevel(index, 8), GetTinhNgo(index, 8), GetTrungCap(index, 8), GetKhoa(index, 8), 8, index, HKplayer);
                Info.ShowDialog();
            }
        }

        private void HienThiInfo_kho_Heaven(object sender, EventArgs e)
        {
            int index = Convert.ToInt32(((PictureBox)sender).Tag);
            if (GetItemID(index, 9) != 0)
            {
                ItemInfo Info = new ItemInfo(GetItemID(index, 9), ItmeClass.得到物品显示名称(GetItemID(index, 9)), GetItemPhamChat(index, 9), GetItemCuongHoa(index, 9), GetItemLevel(index, 9), GetItemTheLuc(index, 9), GetItemOptionType(index, 1, 9), GetItemOptionLevel(index, 1, 9), GetItemOptionType(index, 2, 9), GetItemOptionLevel(index, 2, 9), GetItemOptionType(index, 3, 9), GetItemOptionLevel(index, 3, 9), GetItemOptionType(index, 4, 9), GetItemOptionLevel(index, 4, 9), GetThuocTinh(index, 9), GetThuocTinhLevel(index, 9), GetTinhNgo(index, 9), GetTrungCap(index, 9), GetKhoa(index, 9), 9, index, HKplayer);
                Info.ShowDialog();
            }
        }

        private long GetItemHeaven(int index, int type)
        {
            if (type == 0)
            {
                if (HKplayer.TrangBiDaMacTrongO[index].Get物品ID >= 1000001170 && HKplayer.TrangBiDaMacTrongO[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.TrangBiDaMacTrongO[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].属性1.属性数量;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].属性1.属性数量;
            }
            else if (type == 4)
            {
                if (HKplayer.KhoLuuRieng[index].Get物品ID >= 1000001170 && HKplayer.KhoLuuRieng[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.KhoLuuRieng[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
            else if (type == 5)
            {
                if (HKplayer.KhoLuuChung[index].Get物品ID >= 1000001170 && HKplayer.KhoLuuChung[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.KhoLuuChung[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                if (HKplayer.灵宠仓库[index].Get物品ID >= 1000001170 && HKplayer.灵宠仓库[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.灵宠仓库[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                if (HKplayer.TuiOTrangBi[index].Get物品ID >= 1000001170 && HKplayer.TuiOTrangBi[index].Get物品ID <= 1000001175)
                {
                    return HKplayer.TuiOTrangBi[index].属性1.属性数量;
                }
                else
                {
                    return 0;
                }
            }
        }

        private long GetItemSeri(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].Get物品全局ID;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].Get物品全局ID;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].Get物品全局ID;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].Get物品全局ID;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].Get物品全局ID;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].Get物品全局ID;
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].Get物品全局ID;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].Get物品全局ID;
            }
        }

        private int GetItemAmount(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].Get物品数量;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].Get物品数量;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].Get物品数量;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].Get物品数量;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].Get物品数量;
            }
            else if (type == 6)
            {
                return HKplayer.VatPhamNhiemVu[index].物品数量;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].Get物品数量;
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].Get物品数量;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].Get物品数量;
            }
        }

        private int GetItemGender(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].GetGender();
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].GetGender();
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].GetGender();
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].GetGender();
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].GetGender();
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].GetGender();
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].GetGender();
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].GetGender();
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].GetGender();
            }
        }

        private string GetItemName(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].得到物品显示名称();
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].得到物品显示名称();
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].得到物品显示名称();
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].得到物品显示名称();
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].得到物品显示名称();
            }
            else if (type == 6)
            {
                return "VatPham_NhiemVu";
            }
            else if (type == 7)
            {
                return "VatPham_Pill";
            }
            else if (type == 8)
            {
                return "Item_Tui_Pet";
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].得到物品显示名称();
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].得到物品显示名称();
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].得到物品显示名称();
            }
        }

        private int GetItemPhamChat(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_FJ_进化;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_进化;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_进化;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].FLD_FJ_进化;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_FJ_进化;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_FJ_进化;
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].FLD_FJ_进化;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].FLD_FJ_进化;
            }
        }

        private int GetItemCuongHoa(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_强化数量;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_强化数量;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_强化数量;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].FLD_强化数量;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_强化数量;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_强化数量;
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].FLD_强化数量;
            }
            else
            {
                if (HKplayer.TuiOTrangBi[index].FLD_RESIDE2 == 16)
                {
                    return HKplayer.TuiOTrangBi[index].FLD_MAGIC0;

                }
                else
                {
                    return HKplayer.TuiOTrangBi[index].FLD_强化数量;
                }
            }
        }

        private int GetItemLevel(int index, int type)
        {
            ItmeClass ITEM;
            if (type == 0)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 0));
            }
            else if (type == 1)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 1));
            }
            else if (type == 2)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 2));
            }
            else if (type == 4)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 4));
            }
            else if (type == 5)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 5));
            }
            else if (type == 6)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 6));
            }
            else if (type == 7)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 7));
            }
            else if (type == 8)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 8));
            }
            else if (type == 9)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 9));
            }
            else if (type == 10)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 10));
            }
            else
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, type));
            }
            return (ITEM == null) ? 0 : ITEM.FLD_LEVEL;
        }

        private int GetItemID(int index, int type)
        {
            if (type == 0)
            {
                return Convert.ToInt32(HKplayer.TrangBiDaMacTrongO[index].Get物品ID);
            }
            else if (type == 1)
            {
                return Convert.ToInt32(HKplayer.TrangBiOHoTro[index].Get物品ID);
            }
            else if (type == 2)
            {
                return Convert.ToInt32(HKplayer.TrangBiOHoTro[index].Get物品ID);
            }
            else if (type == 4)
            {
                return Convert.ToInt32(HKplayer.KhoLuuRieng[index].Get物品ID);
            }
            else if (type == 5)
            {
                return Convert.ToInt32(HKplayer.KhoLuuChung[index].Get物品ID);
            }
            else if (type == 6)
            {
                return Convert.ToInt32(HKplayer.VatPhamNhiemVu[index].物品ID);
            }
            else if (type == 7)
            {
                return DanhSachPill[index];
            }
            else if (type == 8)
            {
                return 0;
            }
            else if (type == 9)
            {
                return Convert.ToInt32(HKplayer.灵宠仓库[index].Get物品ID);
            }
            else if (type == 10)
            {
                return Convert.ToInt32(HKplayer.TrangBiONgoc[index].Get物品ID);
            }
            else
            {
                return Convert.ToInt32(HKplayer.TuiOTrangBi[index].Get物品ID);
            }
        }

        //private int GetItemID_kho(int index, int type)
        //{
        //    if (type == 4)
        //    {
        //        return Convert.ToInt32(HKplayer.KhoLuuRieng[index].Get物品ID);
        //    }
        //    else
        //    {
        //        return Convert.ToInt32(HKplayer.KhoLuuChung[index].Get物品ID);
        //    }
        //}

        private int GetItemID_NhiemVu(int index, int type)
        {
            if (type == 6)
            {
                return Convert.ToInt32(HKplayer.VatPhamNhiemVu[index].物品ID);
            }
            else
            {
                return Convert.ToInt32(HKplayer.TuiOTrangBi[index].Get物品ID);
            }
        }

        private int GetItemTheLuc(int index, int type)
        {
            ItmeClass ITEM;
            if (type == 0)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 0));
            }
            else if (type == 1)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 1));
            }
            else if (type == 2)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 2));
            }
            else if (type == 4)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 4));
            }
            else if (type == 5)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 5));
            }
            else if (type == 6)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 6));
            }
            else if (type == 7)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 7));
            }
            else if (type == 8)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 8));
            }
            else if (type == 9)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 9));
            }
            else if (type == 10)
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, 10));
            }
            else
            {
                ITEM = ItmeClass.GetItmeID(GetItemID(index, type));
            }
            return (ITEM == null) ? 0 : ITEM.FLD_ZX;
        }
        private int GetItemOptionType(int index, int SoDong, int type)
        {
            int OptionType = 0;
            if (type == 0)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.TrangBiDaMacTrongO[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.TrangBiDaMacTrongO[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.TrangBiDaMacTrongO[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.TrangBiDaMacTrongO[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 1)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 2)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.TrangBiOHoTro[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 4)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.KhoLuuRieng[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.KhoLuuRieng[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.KhoLuuRieng[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.KhoLuuRieng[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 5)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.KhoLuuChung[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.KhoLuuChung[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.KhoLuuChung[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.KhoLuuChung[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 6)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = 0;
                        break;
                    case 2:
                        OptionType = 0;
                        break;
                    case 3:
                        OptionType = 0;
                        break;
                    case 4:
                        OptionType = 0;
                        break;
                }
            }
            else if (type == 7)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = 0;
                        break;
                    case 2:
                        OptionType = 0;
                        break;
                    case 3:
                        OptionType = 0;
                        break;
                    case 4:
                        OptionType = 0;
                        break;
                }
            }
            else if (type == 8)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.人物灵兽.宠物装备栏[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.人物灵兽.宠物装备栏[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.人物灵兽.宠物装备栏[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.人物灵兽.宠物装备栏[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 9)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.灵宠仓库[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.灵宠仓库[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.灵宠仓库[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.灵宠仓库[index].属性4.属性类型;
                        break;
                }
            }
            else if (type == 10)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.TrangBiONgoc[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.TrangBiONgoc[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.TrangBiONgoc[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.TrangBiONgoc[index].属性4.属性类型;
                        break;
                }
            }
            else
            {
                switch (SoDong)
                {
                    case 1:
                        OptionType = HKplayer.TuiOTrangBi[index].属性1.属性类型;
                        break;
                    case 2:
                        OptionType = HKplayer.TuiOTrangBi[index].属性2.属性类型;
                        break;
                    case 3:
                        OptionType = HKplayer.TuiOTrangBi[index].属性3.属性类型;
                        break;
                    case 4:
                        OptionType = HKplayer.TuiOTrangBi[index].属性4.属性类型;
                        break;
                }
            }
            return OptionType;
        }

        private int GetItemOptionLevel(int index, int SoDong, int type)
        {
            int OptionLevel = 0;
            if (type == 0)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.TrangBiDaMacTrongO[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.TrangBiDaMacTrongO[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.TrangBiDaMacTrongO[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.TrangBiDaMacTrongO[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 1)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 2)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.TrangBiOHoTro[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 4)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.KhoLuuRieng[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.KhoLuuRieng[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.KhoLuuRieng[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.KhoLuuRieng[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 5)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.KhoLuuChung[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.KhoLuuChung[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.KhoLuuChung[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.KhoLuuChung[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 6)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = 0;
                        break;
                    case 2:
                        OptionLevel = 0;
                        break;
                    case 3:
                        OptionLevel = 0;
                        break;
                    case 4:
                        OptionLevel = 0;
                        break;
                }
            }
            else if (type == 7)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = 0;
                        break;
                    case 2:
                        OptionLevel = 0;
                        break;
                    case 3:
                        OptionLevel = 0;
                        break;
                    case 4:
                        OptionLevel = 0;
                        break;
                }
            }
            else if (type == 8)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.人物灵兽.宠物装备栏[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.人物灵兽.宠物装备栏[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.人物灵兽.宠物装备栏[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.人物灵兽.宠物装备栏[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 9)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.灵宠仓库[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.灵宠仓库[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.灵宠仓库[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.灵宠仓库[index].属性4.属性数量;
                        break;
                }
            }
            else if (type == 10)
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.TrangBiONgoc[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.TrangBiONgoc[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.TrangBiONgoc[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.TrangBiONgoc[index].属性4.属性数量;
                        break;
                }
            }
            else
            {
                switch (SoDong)
                {
                    case 1:
                        OptionLevel = HKplayer.TuiOTrangBi[index].属性1.属性数量;
                        break;
                    case 2:
                        OptionLevel = HKplayer.TuiOTrangBi[index].属性2.属性数量;
                        break;
                    case 3:
                        OptionLevel = HKplayer.TuiOTrangBi[index].属性3.属性数量;
                        break;
                    case 4:
                        OptionLevel = HKplayer.TuiOTrangBi[index].属性4.属性数量;
                        break;
                }
            }
            return OptionLevel;
        }

        private int GetThuocTinh(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].物品属性阶段类型;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].物品属性阶段类型;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].物品属性阶段类型;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].物品属性阶段类型;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].物品属性阶段类型;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].物品属性阶段类型;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].物品属性阶段类型;
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].物品属性阶段类型;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].物品属性阶段类型;
            }
        }
        private int GetThuocTinhLevel(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].物品属性阶段数;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].物品属性阶段数;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].物品属性阶段数;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].物品属性阶段数;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].物品属性阶段数;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].物品属性阶段数;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].物品属性阶段数;
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].物品属性阶段数;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].物品属性阶段数;
            }
        }
        private int GetTinhNgo(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_FJ_觉醒;
            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_觉醒;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_觉醒;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].FLD_FJ_觉醒;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_FJ_觉醒;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].FLD_FJ_觉醒;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_FJ_觉醒;
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].FLD_FJ_觉醒;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].FLD_FJ_觉醒;
            }
        }

        private int GetTrungCap(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_FJ_中级附魂;

            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_中级附魂;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_中级附魂;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].FLD_FJ_中级附魂;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_FJ_中级附魂;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].FLD_FJ_中级附魂;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_FJ_中级附魂;
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].FLD_FJ_中级附魂;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].FLD_FJ_中级附魂;
            }
        }

        private int GetTuLinh(int index, int type)
        {
            if (type == 0)
            {
                return HKplayer.TrangBiDaMacTrongO[index].FLD_FJ_四神之力;

            }
            else if (type == 1)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_四神之力;
            }
            else if (type == 2)
            {
                return HKplayer.TrangBiOHoTro[index].FLD_FJ_四神之力;
            }
            else if (type == 4)
            {
                return HKplayer.KhoLuuRieng[index].FLD_FJ_四神之力;
            }
            else if (type == 5)
            {
                return HKplayer.KhoLuuChung[index].FLD_FJ_四神之力;
            }
            else if (type == 6)
            {
                return 0;
            }
            else if (type == 7)
            {
                return 0;
            }
            else if (type == 8)
            {
                return HKplayer.人物灵兽.宠物装备栏[index].FLD_FJ_四神之力;
            }
            else if (type == 9)
            {
                return HKplayer.灵宠仓库[index].FLD_FJ_四神之力;
            }
            else if (type == 10)
            {
                return HKplayer.TrangBiONgoc[index].FLD_FJ_四神之力;
            }
            else
            {
                return HKplayer.TuiOTrangBi[index].FLD_FJ_四神之力;
            }
        }

        private int GetKhoa(int index, int type)
        {
            bool isKhoa;
            if (type == 0)
            {
                isKhoa = HKplayer.TrangBiDaMacTrongO[index].物品绑定;
            }
            else if (type == 1)
            {
                isKhoa = HKplayer.TrangBiOHoTro[index].物品绑定;
            }
            else if (type == 2)
            {
                isKhoa = HKplayer.TrangBiOHoTro[index].物品绑定;
            }
            else if (type == 3)
            {
                isKhoa = HKplayer.TuiOTrangBi[index].物品绑定;
            }
            else if (type == 4)
            {
                isKhoa = HKplayer.KhoLuuRieng[index].物品绑定;
            }
            else if (type == 5)
            {
                isKhoa = HKplayer.KhoLuuChung[index].物品绑定;
            }
            else if (type == 6)
            {
                isKhoa = HKplayer.灵宠仓库[index].物品绑定;
            }
            else if (type == 9)
            {
                isKhoa = HKplayer.灵宠仓库[index].物品绑定;
            }
            else if (type == 10)
            {
                isKhoa = HKplayer.TrangBiONgoc[index].物品绑定;
            }
            else
            {
                // Kho mở rộng (áo choàng/hợp tổ/ngọc tinh thần/kho linh thú) đi qua resolver.
                LoaiVatPham vpKhoa = ItemStorageResolver.Get(HKplayer, type, index);
                isKhoa = (vpKhoa != null) && vpKhoa.物品绑定;
            }
            int Khoa = 0;
            if (isKhoa)
                Khoa = 1;
            return Khoa;
        }

        private void HamTaoTuiDoChinh()
        {
            // Xóa các PictureBox cũ nếu đã tạo (chống trùng lặp khi bấm nút chuyển túi nhiều lần)
            // Túi chính hiển thị ô 0-35 (ô 36-95 là hành trang - xem ở tab Túi phụ)
            if (TuiDoChinh != null)
            {
                foreach (PictureBox old in TuiDoChinh)
                {
                    this.Controls.Remove(old);
                    old.Dispose();
                }
            }
            TuiDoChinh = new List<PictureBox>();
            for (int i = 0; i < 36; i++)
            {
                var name = string.Format("Vitri{0}", i);
                ViTriTuiDo = new PictureBox
                {
                    Tag = i + 100,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 291 + 33 * Vitri;
                int Y = 343 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriTuiDo.Location = point;
                this.Controls.Add(ViTriTuiDo);
                TuiDoChinh.Add(ViTriTuiDo);
                ViTriTuiDo.BringToFront();
                ViTriTuiDo.Click += HienThiInfo;
                ViTriTuiDo.Name = name;
            }
            GetTuiDoChinhItem();
        }
        private void GetTuiDoChinhItem()
        {
            try
            {
                for (int i = 0; i < 36; i++)
                {
                    int ItemID = (int)HKplayer.TuiOTrangBi[i].Get物品ID;
                    var name = string.Format("Vitri{0}", i);
                    foreach (PictureBox ViTri in TuiDoChinh)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetTuiDoChinhItem Erro");
            }
        }

        private void HamTaoTuiDoNhiemVu()
        {
            TuiDoNhiemVu = new List<PictureBox>();
            for (int i = 0; i < 36; i++)
            {
                var name = string.Format("Vitri{0}", i);
                ViTriTuiNhiemVu = new PictureBox
                {
                    Tag = i,
                    BackColor = Color.Black,
                    Size = new Size(32, 32),
                    Visible = false
                };
                int Vitri = i % 6;
                int SoDong = i / 6;
                int X = 290 + 33 * Vitri;
                int Y = 343 + 35 * SoDong;
                Point point = new Point(X, Y);
                ViTriTuiNhiemVu.Location = point;
                this.Controls.Add(ViTriTuiNhiemVu);
                TuiDoNhiemVu.Add(ViTriTuiNhiemVu);
                ViTriTuiNhiemVu.BringToFront();
                ViTriTuiNhiemVu.Click += HienThiInfo_NhiemVu;
                ViTriTuiNhiemVu.Name = name;
            }
            GetTuiDoItemNhiemVu();
        }

        private void GetTuiDoItemNhiemVu()
        {
            try
            {
                for (int i = 0; i < 36; i++)
                {
                    int ItemID = (int)HKplayer.VatPhamNhiemVu[i].物品ID;
                    var name = string.Format("Vitri{0}", i);
                    foreach (PictureBox ViTri in TuiDoNhiemVu)
                    {
                        if (ViTri.Name == name)
                        {
                            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)) && ItemID != 0)
                            {
                                ViTri.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                                ViTri.Visible = true;
                            }
                            else
                            {
                                ViTri.Visible = false;
                                ViTri.Image = null;
                            }
                        }
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "GetTuiDoItemNhiemVu Erro");
            }
        }

        private void HamTaoClick()
        {
            this.picAo.Click += HienThiInfo;
            this.picTayTrai.Click += HienThiInfo;
            this.picTayPhai.Click += HienThiInfo;
            this.picVuKhi.Click += HienThiInfo;
            this.picGiay.Click += HienThiInfo;
            this.picGiap.Click += HienThiInfo;
            this.picDayChuyen.Click += HienThiInfo;
            this.picBongTaiTrai.Click += HienThiInfo;
            this.picBongTaiPhai.Click += HienThiInfo;
            this.picNhanTrai.Click += HienThiInfo;
            this.picNhanPhai.Click += HienThiInfo;
            this.picAoChoang.Click += HienThiInfo;
            this.picPhuKien.Click += HienThiInfo;
            this.picAoGuild.Click += HienThiInfo;
            this.picPet.Click += HienThiInfo;
            this.picPET2.Click += HienThiInfo;
            this.pic_Ha_Ngoc.Click += HienThiInfo;
            // Trang bị thần (Ngưng Thần Châu) - clickable để xem thuộc tính / xóa
            this.picture_NTC1.Click += HienThiInfo_NTC;
            this.picture_NTC2.Click += HienThiInfo_NTC;
            this.picture_NTC3.Click += HienThiInfo_NTC;
            this.picture_NTC4.Click += HienThiInfo_NTC;
            this.picture_NTC5.Click += HienThiInfo_NTC;
            this.picture_NTC6.Click += HienThiInfo_NTC;
        }
        void LoadUserInfo()
        {
            textID.Text = HKplayer.Userid;
            textPASS.Text = HKplayer.Password;
            //text_Mail.Text = HKplayer.User_Mail;
            text_IP.Text = HKplayer.lastloginip;
            //txtName.Text = HKplayer.UserName;
            //txtLevel.Text = HKplayer.Player_Level.ToString();
            textBoxAddLevel.Text = HKplayer.Player_Level.ToString();
            //textBoxAddDonate.Text = HKplayer.Player_Diem_Donate.ToString();
            textBox_addCash.Text = HKplayer.FLD_RXPIONT.ToString();
            textBox_addCashX.Text = HKplayer.FLD_RXPIONTX.ToString();
            textBox_addCoin.Text = HKplayer.FLD_Coin.ToString();
            textBox_add_ATK.Text = HKplayer.TanCong_Them_ChuyenSinh.ToString();
            textBox_add_DEF.Text = HKplayer.PhongNgu_Them_ChuyenSinh.ToString();
            textBox_add_HP.Text = HKplayer.SinhMenh_Them_ChuyenSinh.ToString();
            textBox_add_MP.Text = HKplayer.NhanVatThemToiDa_MP.ToString();
            textBox_add_VH.Text = HKplayer.Player_WuXun.ToString("n0");
            //txtJobLv.Text = HKplayer.Player_Job_level.ToString();
            txtJobLv.Text = "TC: " + HKplayer.Player_Job_leve.ToString() + "";
            txtMoney.Text = HKplayer.Player_Money.ToString("n0");//D3//N3
            txtVoHuan.Text = HKplayer.Player_WuXun.ToString("n0");//D3//N3
            //txtCash.Text = HKplayer.FLD_RXPIONT.ToString();
            txtMoney_kho_rieng.Text = HKplayer.SoTienTrongKhoCaNhan.ToString("n0");
            txtMoney_kho_chung.Text = HKplayer.SoTienTrongKhoLuuChung.ToString("n0");
            LoadInventor();
            LoadInventor_NTC();
        }

        void LoadCharInfo()
        {
            string Job;
            switch (HKplayer.Player_Job)
            {
                case 1:
                    Job = "Đao";
                    break;
                case 2:
                    Job = "Kiếm";
                    break;
                case 3:
                    Job = "Thương";
                    break;
                case 4:
                    Job = "Cung";
                    break;
                case 5:
                    Job = "Đ.Phu";
                    break;
                case 6:
                    Job = "Ninja";
                    break;
                case 7:
                    Job = "C.Sư";
                    break;
                case 8:
                    Job = "HBQ";
                    break;
                case 9:
                    Job = "ĐHL";
                    break;
                case 10:
                    Job = "QS";
                    break;
                case 11:
                    Job = "MLC";
                    break;
                case 12:
                    Job = "T.Hào";
                    break;
                case 13:
                    Job = "T.Nữ";
                    break;
                default:
                    Job = "Không";
                    break;
            }

            string Zx;
            switch (HKplayer.Player_Zx)
            {
                case 1:
                    Zx = "Chính";
                    break;

                case 2:
                    Zx = "Tà";
                    break;

                default:
                    Zx = "Không";
                    break;
            }
            txtTheLuc.Text = Zx;//

            string SEX;
            switch (HKplayer.Player_Sex)
            {
                case 1:
                    SEX = "Nam";
                    break;

                case 2:
                    SEX = "Nữ";
                    break;

                default:
                    SEX = "Không";
                    break;
            }
            txtSEX.Text = SEX;
            string Trade_GD = "Không";
            if (HKplayer.GiaoDich != null && HKplayer.GiaoDich.DangGiaoDich)
            {
                Trade_GD = HKplayer.GiaoDich.交易人.UserName;
            }

            if (HKplayer.Client.云挂机)
            {
                textOnAndOFF.Text = "OFF";
            }
            else
            {
                textOnAndOFF.Text = "ON";
            }


            text_Trade.Text = Trade_GD;
            txtHePhai.Text = Job;


            //
            cbxChuyenClass.Text = Job;//
            cbxTheLuc.Text = Zx;//
            cbxSEX.Text = SEX;
        }
        private void LoadInventor_NTC()
        {
            // Tạo 9 PictureBox động cho ô 6-14 của trang bị thần (15 ô tổng, 6 ô đầu dùng picture_NTC1-6 có sẵn)
            if (NTC_Dong == null)
            {
                NTC_Dong = new List<PictureBox>();
                for (int i = 6; i < 15; i++)
                {
                    var pb = new PictureBox
                    {
                        Tag = i,
                        BackColor = Color.Black,
                        Size = new Size(31, 31),
                        Visible = false,
                        Name = string.Format("NTCDong{0}", i)
                    };
                    int Vitri = (i - 6) % 6;
                    int SoDong = (i - 6) / 6;
                    int X = 287 + 33 * Vitri;
                    int Y = 630 + 34 * SoDong;
                    pb.Location = new Point(X, Y);
                    this.Controls.Add(pb);
                    pb.BringToFront();
                    pb.Click += HienThiInfo_NTC;
                    NTC_Dong.Add(pb);
                }
            }
            for (int i = 0; i < 15; i++)
            {
                LoadItem_ngungthanchau(i);
            }
        }
        private void LoadItem_ngungthanchau(int index)
        {
            // Xác định PictureBox tương ứng: ô 0-5 dùng picture_NTC1-6, ô 6-14 dùng PictureBox động
            PictureBox pb = null;
            if (index < 6)
            {
                switch (index)
                {
                    case 0: pb = picture_NTC1; break;
                    case 1: pb = picture_NTC2; break;
                    case 2: pb = picture_NTC3; break;
                    case 3: pb = picture_NTC4; break;
                    case 4: pb = picture_NTC5; break;
                    case 5: pb = picture_NTC6; break;
                }
            }
            else if (NTC_Dong != null && index - 6 < NTC_Dong.Count)
            {
                pb = NTC_Dong[index - 6];
            }
            if (pb == null)
            {
                return;
            }
            if (GetItemID_NTC(index, 0) > 0)
            {
                pb.Visible = true;
                pb.Image = GetItemImage_NTC(index);
            }
            else
            {
                pb.Visible = false;
                pb.Image = null;
            }
        }
        // ============ 4 kho bổ sung: Áo choàng / Hợp tổ / Ngọc tinh thần / Kho灵兽 ============
        // Tạo grid PictureBox động cho một kho (vị trí, số ô, số cột, prefix tên)
        private List<PictureBox> TaoGridDong(int x0, int y0, int soO, int soCot, string prefix)
        {
            List<PictureBox> grid = new List<PictureBox>();
            for (int i = 0; i < soO; i++)
            {
                var pb = new PictureBox
                {
                    Tag = i,
                    BackColor = Color.Black,
                    Size = new Size(24, 24),
                    Visible = false,
                    Name = string.Format("{0}{1}", prefix, i)
                };
                int X = x0 + 25 * (i % soCot);
                int Y = y0 + 25 * (i / soCot);
                pb.Location = new Point(X, Y);
                this.Controls.Add(pb);
                pb.BringToFront();
                pb.Click += HienThiInfo_KhoMoRong;
                grid.Add(pb);
            }
            return grid;
        }

        // Cập nhật ảnh cho một grid động theo mảng vật phẩm
        private void CapNhatGridDong(List<PictureBox> grid, LoaiVatPham[] mang)
        {
            if (grid == null || mang == null) return;
            try
            {
                for (int i = 0; i < grid.Count && i < mang.Length; i++)
                {
                    int ItemID = Convert.ToInt32(mang[i].Get物品ID);
                    PictureBox pb = grid[i];
                    if (ItemID != 0 && File.Exists(string.Format(@"Items\{0}.jpg", ItemID)))
                    {
                        pb.Image = Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
                        pb.Visible = true;
                    }
                    else
                    {
                        pb.Visible = false;
                        pb.Image = null;
                    }
                }
            }
            catch
            {
                Form1.WriteLine(1, "CapNhatGridDong Erro");
            }
        }

        // Tạo + nạp 4 grid kho mở rộng (gọi một lần sau khi mở khóa nhân vật)
        private void HamTaoKhoMoRong()
        {
            if (AoChoang_Grid == null)
            {
                AoChoang_Grid = TaoGridDong(36, 700, 60, 10, "AoChoang");      // 60 ô: 10 cột x 6 hàng
                HopTo_Grid = TaoGridDong(320, 700, 24, 8, "HopTo");            // 24 ô: 8 cột x 3 hàng
                NgocTT_Grid = TaoGridDong(320, 790, 6, 6, "NgocTT");           // 6 ô: 1 hàng
                KhoLinhThu_Grid = TaoGridDong(520, 790, 3, 3, "KhoLinhThu");   // 3 ô: 1 hàng
            }
            GetKhoMoRongItem();
        }

        // Nạp ảnh 4 kho mở rộng
        private void GetKhoMoRongItem()
        {
            CapNhatGridDong(AoChoang_Grid, HKplayer.BaLoAoChoang);
            CapNhatGridDong(HopTo_Grid, HKplayer.TuiBaLoHangTapHoa);
            CapNhatGridDong(NgocTT_Grid, HKplayer.TuiNgocTinhThan);
            CapNhatGridDong(KhoLinhThu_Grid, HKplayer.灵兽仓库);
        }

        // Ẩn 4 grid mở rộng (khi khóa form)
        private void HideKhoMoRong()
        {
            if (AoChoang_Grid != null) foreach (var pb in AoChoang_Grid) { pb.Visible = false; pb.Image = null; }
            if (HopTo_Grid != null) foreach (var pb in HopTo_Grid) { pb.Visible = false; pb.Image = null; }
            if (NgocTT_Grid != null) foreach (var pb in NgocTT_Grid) { pb.Visible = false; pb.Image = null; }
            if (KhoLinhThu_Grid != null) foreach (var pb in KhoLinhThu_Grid) { pb.Visible = false; pb.Image = null; }
        }

        private Image GetItemImage_NTC(int index)
        {
            int ItemID = GetItemID_NTC(index, 0);
            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID)))
            {
                return Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID));
            }
            return null;
        }
        private int GetItemID_NTC(int index, int type)
        {
            if (type == 0)
            {
                return Convert.ToInt32(HKplayer.TrangBiONgoc[index].Get物品ID);
            }
            else
            {
                return Convert.ToInt32(HKplayer.TrangBiONgoc[index].Get物品ID);
            }
        }

        private void LoadInventor()
        {
            if (Mo_Trang_bi_SO == 0)
            {
                for (int i = 0; i <= 16; i++)
                {
                    LoadItem(i, Mo_Trang_bi_SO);
                }
            }
            else if (Mo_Trang_bi_SO == 1)
            {
                for (int i = 0; i < 14; i++)
                {
                    LoadItem(i, Mo_Trang_bi_SO);
                }
                picPet.Visible = false;
                picPET2.Visible = false;
                pic_Ha_Ngoc.Visible = false;
            }
            else if (Mo_Trang_bi_SO == 2)
            {
                // Trang "Thần": ô silhouette đọc TrangBiONgoc (type 10) — trước đây dùng type 2
                // (alias TrangBiOHoTro) nên trang này chỉ lặp lại 6 ô đầu của trang "Trang Bị Phụ".
                for (int i = 0; i < 6; i++)
                {
                    LoadItem(i, ItemStorageResolver.DivineEquipment);
                }
                picDayChuyen.Visible = false;
                picBongTaiTrai.Visible = false;
                picBongTaiPhai.Visible = false;
                picNhanTrai.Visible = false;
                picNhanPhai.Visible = false;
                picAoChoang.Visible = false;
                picPhuKien.Visible = false;
                picAoGuild.Visible = false;
                picPet.Visible = false;
                picPET2.Visible = false;
                pic_Ha_Ngoc.Visible = false;
            }
        }

        private void LoadItem(int index, int type)
        {
            if (GetItemID(index, type) > 0)
            {
                switch (index)
                {
                    case 0:
                        picAo.Visible = true;
                        picAo.Image = GetItemImage(index, type);
                        break;
                    case 1:
                        picTayTrai.Visible = true;
                        picTayTrai.Image = GetItemImage(index, type);
                        break;
                    case 2:
                        picTayPhai.Visible = true;
                        picTayPhai.Image = GetItemImage(index, type);
                        break;
                    case 3:
                        picVuKhi.Visible = true;
                        picVuKhi.Image = GetItemImage(index, type);
                        break;
                    case 4:
                        picGiay.Visible = true;
                        picGiay.Image = GetItemImage(index, type);
                        break;
                    case 5:
                        picGiap.Visible = true;
                        picGiap.Image = GetItemImage(index, type);
                        break;
                    case 6:
                        picDayChuyen.Visible = true;
                        picDayChuyen.Image = GetItemImage(index, type);
                        break;
                    case 7:
                        picBongTaiTrai.Visible = true;
                        picBongTaiTrai.Image = GetItemImage(index, type);
                        break;
                    case 8:
                        picBongTaiPhai.Visible = true;
                        picBongTaiPhai.Image = GetItemImage(index, type);
                        break;
                    case 9:
                        picNhanTrai.Visible = true;
                        picNhanTrai.Image = GetItemImage(index, type);
                        break;
                    case 10:
                        picNhanPhai.Visible = true;
                        picNhanPhai.Image = GetItemImage(index, type);
                        break;
                    case 11:
                        picAoChoang.Visible = true;
                        picAoChoang.Image = GetItemImage(index, type);
                        break;
                    case 12:
                        picPhuKien.Visible = true;
                        picPhuKien.Image = GetItemImage(index, type);
                        break;
                    case 13:
                        picAoGuild.Visible = true;
                        picAoGuild.Image = GetItemImage(index, type);
                        break;
                    case 14:
                        picPet.Visible = true;
                        picPet.Image = GetItemImage(index, type);
                        break;
                    case 15:
                        picPET2.Visible = true;
                        picPET2.Image = GetItemImage(index, type);
                        break;
                    case 16:
                        pic_Ha_Ngoc.Visible = true;
                        pic_Ha_Ngoc.Image = GetItemImage(index, type);
                        break;
                }
            }
            else
            {
                switch (index)
                {
                    case 0:
                        picAo.Visible = false;
                        break;
                    case 1:
                        picTayTrai.Visible = false;
                        break;
                    case 2:
                        picTayPhai.Visible = false;
                        break;
                    case 3:
                        picVuKhi.Visible = false;
                        break;
                    case 4:
                        picGiay.Visible = false;
                        break;
                    case 5:
                        picGiap.Visible = false;
                        break;
                    case 6:
                        picDayChuyen.Visible = false;
                        break;
                    case 7:
                        picBongTaiTrai.Visible = false;
                        break;
                    case 8:
                        picBongTaiPhai.Visible = false;
                        break;
                    case 9:
                        picNhanTrai.Visible = false;
                        break;
                    case 10:
                        picNhanPhai.Visible = false;
                        break;
                    case 11:
                        picAoChoang.Visible = false;
                        break;
                    case 12:
                        picPhuKien.Visible = false;
                        break;
                    case 13:
                        picAoGuild.Visible = false;
                        break;
                    case 14:
                        picPet.Visible = false;
                        break;
                    case 15:
                        picPET2.Visible = false;
                        break;
                    case 16:
                        pic_Ha_Ngoc.Visible = false;
                        break;
                }
            }
        }

        private Image GetItemImage(int index, int type)
        {
            int ItemID = GetItemID(index, type);
            string sub = "";
            //MessageBox.Show("Bạn phải nhập "+ HKplayer.TuiOTrangBi[index].FLD_RESIDE2 + "", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (ItemID >= 1000001170 && ItemID <= 1000001175)
            {
                if (HKplayer.TrangBiDaMacTrongO[index].FLD_MAGIC1 == 220000000 || HKplayer.TuiOTrangBi[index].FLD_MAGIC1 == 220000000)
                {
                    sub = "";
                }
                else if (HKplayer.TrangBiDaMacTrongO[index].FLD_MAGIC1 == 220000001 || HKplayer.TuiOTrangBi[index].FLD_MAGIC1 == 220000001)
                {
                    sub = "_e";
                }
                else if (HKplayer.TrangBiDaMacTrongO[index].FLD_MAGIC1 == 220000002 || HKplayer.TuiOTrangBi[index].FLD_MAGIC1 == 220000002)
                {
                    sub = "_h";
                }
                else if (HKplayer.TrangBiDaMacTrongO[index].FLD_MAGIC1 == 220000003 || HKplayer.TuiOTrangBi[index].FLD_MAGIC1 == 220000003)
                {
                    sub = "_i";
                }
            }
            if (File.Exists(string.Format(@"Items\{0}.jpg", ItemID + sub)))
            {
                return Image.FromFile(string.Format(@"Items\{0}.jpg", ItemID + sub));
            }
            return null;
        }

        private void Reload_Tick()
        {
            if (Mo_khoa_Reload)
            {
                LoadUserInfo();
                // BUG-REFRESH FIX 2026-09-04 (round-7): nút Reload / nút tab cũng phải vẽ lại
                // trang bị đang mặc + ngưng thần châu + 4 grid kho mở rộng, không chỉ túi.
                LoadInventor();
                LoadInventor_NTC();
                GetKhoMoRongItem();
                if (Mo_Trang_bi_SO == 6)
                {
                    GetTuiDoItemNhiemVu();
                }
                else
                {
                    GetTuiDoChinhItem();
                    GetTuiDoPhuItem();
                }
            }
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void BtnGetInfo_Click(object sender, EventArgs e)
        {

        }

        private void TxtSL_TextChanged(object sender, EventArgs e)
        {

        }


        private void Button1_Click_1(object sender, EventArgs e)
        {
            this.Reload_Tick();
            this.Reload_Tick_kho();
        }

        private void CboSoulTrung_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TabOne_Click(object sender, EventArgs e)
        {

        }

        private void GrbCHTrangSuc_Enter(object sender, EventArgs e)
        {

        }

        private void CbTinhNgo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CbPhamChat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TxtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void GroupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void TbCuongHoa_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            if (HKplayer == null)
            {
                MessageBox.Show("Hãy chọn một nhân vật đang online.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Players players = World.检查玩家name(HKplayer.UserName);
            if (players == null)
            {
                MessageBox.Show("Nhân vật đã thoát game!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Kick nhân vật [" + players.UserName + "] ra khỏi game?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }
            if (players.Client != null)
            {
                players.Client.Dispose();
                if (players.CheDoOfflineAutoDanhQuai == 1)
                {
                    players.Client.DisposedOffline();
                }
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            if (HKplayer == null)
            {
                MessageBox.Show("Hãy chọn một nhân vật đang online.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Players players = World.检查玩家name(HKplayer.UserName);
            if (players == null)
            {
                MessageBox.Show("Nhân vật đã thoát game!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("KHÓA tài khoản [" + players.Userid + "] của nhân vật [" + players.UserName + "]?\r\nTài khoản sẽ không đăng nhập được cho tồi khi mở khóa thủ công trong DB.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }
            if (players.Client != null || players.CheDoOfflineAutoDanhQuai == 1)
            {
                DBA.ExeSqlCommand(string.Format("UPDATE TBL_ACCOUNT SET FLD_ZT=9999999 WHERE FLD_ID='{0}'", players.Userid), "rxjhaccount");
                DBA.ExeSqlCommand(string.Format("UPDATE TBL_KyGuiVatPham SET FLD_STATUS=1 WHERE FLD_ID='{0}'", players.Userid), "GameServer");
                players.Client.Dispose();
                if (players.CheDoOfflineAutoDanhQuai == 1)
                {
                    players.Client.DisposedOffline();
                }
            }
            else
            {
                MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void Reload_Tick_kho()
        {
            LoadUserInfo();
            GetKhoRiengItem();
            GetKhoChungItem();
            GetKhoHeavenItem();
        }

        private void TxtCash_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtMoney_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtJobLv_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtTheLuc_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtHePhai_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtSEX_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label34_Click(object sender, EventArgs e)
        {

        }

        private void PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Label13_Click(object sender, EventArgs e)
        {

        }

        private void CboJewelry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TxtIDVCNHT_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button5_Click(object sender, EventArgs e)
        {
            //new FormWareHouse().ShowDialog();
        }

        private void PicPhuKien_Click(object sender, EventArgs e)
        {

        }

        private void PicTayTrai_Click(object sender, EventArgs e)
        {

        }

        private void Picture_NTC1_Click(object sender, EventArgs e)
        {

        }

        private void TextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void TextPASS_TextChanged(object sender, EventArgs e)
        {

        }

        private void CbxCHHeaven_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CbxCHTrangSuc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void TxtHeavenCuongHoaUpgrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtTSUpgrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtTTSoulTrung_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtHeavenCuongHoaBienHoa_TextChanged(object sender, EventArgs e)
        {

        }

        private void PicSubBag_Click(object sender, EventArgs e)
        {

        }

        private void TextBox_add_level_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button6_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = LayNhanVatDangMo();
            if (players != null)
            {
                players.Player_Level = int.Parse(textBoxAddLevel.Text);
                players.KinhNghiemNhanVat = int.Parse(textBoxAddLevel.Text);
                players.计算人物基本数据();
                players.更新HP_MP_SP();
                players.更新经验和历练();
                players.初始化装备篮包裹();
                players.更新人物数据(players);
                players.升级后的提示(1);
                players.LuuDuLieuNhanVat();
                MessageBox.Show("SET nhân vật " + players.UserName + "LV:[" + players.Player_Level + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void TxtLevel_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button7_Click(object sender, EventArgs e)
        {
            KhoaHet();
            Close();
        }

        private void CheckBox_Dung_Loading_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_Dung_Loading.Checked)
            {
                groupAddLevel.Enabled = true;
                Reload.Stop();
                //MessageBox.Show("Dừng loading nhân vật!");
            }
            else
            {
                groupAddLevel.Enabled = false;
                if (Mo_khoa_Reload)
                {
                    Reload.Start();
                }
                //MessageBox.Show("Mở loading nhân vật!");
            }
        }

        private void Button9_Click(object sender, EventArgs e)
        {

        }

        private void TrangBi_Click(object sender, EventArgs e)
        {
            //picInventor.BackgroundImage = Resources.window_inventory_bag;
            Mo_Trang_bi_SO = 0;
            Reload_Tick();
        }

        private void TrangBiPhu_Click(object sender, EventArgs e)
        {
            //picInventor.BackgroundImage = Resources.window_inventory_bag02;
            Mo_Trang_bi_SO = 1;
            Reload_Tick();
        }

        private void TrangBiDoThan_Click(object sender, EventArgs e)
        {
            //picInventor.BackgroundImage = Resources.window_inventory_bag03;
            Mo_Trang_bi_SO = 2;
            Reload_Tick();
        }

        private void Button_NhiemVu_Click(object sender, EventArgs e)
        {
            foreach (PictureBox ViTri in TuiDoChinh)
            {
                ViTri.Visible = false;
            }
            foreach (PictureBox ViTri in TuiDoPhu)
            {
                ViTri.Visible = false;
            }
            Mo_Trang_bi_SO = 6;
            HamTaoTuiDoNhiemVu();
            Reload_Tick();

        }

        private void Button4_Click(object sender, EventArgs e)
        {
            Mo_Trang_bi_SO = 0;
            HamTaoTuiDoChinh();
            HamTaoTuiDoPhu();
            Reload_Tick();
        }

        private void RdbAllChinh_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Label33_Click(object sender, EventArgs e)
        {

        }

        private void Button_Tai_Lai_Name_User_Click(object sender, EventArgs e)
        {
            cbNameNpc.AutoCompleteMode = AutoCompleteMode.Suggest;
            cbNameNpc.AutoCompleteSource = AutoCompleteSource.ListItems;
            this.cbNameNpc.DataSource = World.allConnectedChars.Values;
            this.cbNameNpc.DisplayMember = "UserName";
            this.cbNameNpc.ValueMember = "UserName";
            if (World.allConnectedChars.Values.Count > 0)
            {
                HKplayer = World.allConnectedChars.Values.First();
            }
        }

        private void TextBox_add_Donate_TextChanged(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.检查玩家name(HKplayer.UserName);
            if (players != null)
            {
                players.NapTichLuy = int.Parse(textBoxAddDonate.Text);
                players.初始化装备篮包裹();
                players.更新人物数据(players);
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm Donate:[" + players.NapTichLuy + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ReloadPillList();
            HamTaoDanhSachPill();
        }

        private void ChkNoExpiry_CheckedChanged(object sender, EventArgs e)
        {
            txtHSD.Enabled = !chkNoExpiry.Checked;
            if (chkNoExpiry.Checked)
            {
                txtHSD.Text = "0";
            }
        }

        // ROUND-9 FIX (HSD không tác dụng khi add): root cause — chkNoExpiry "Vĩnh viễn"
        // mặc định tick, và khi còn tick thì hsd luôn = -1 bất chấp ô txtHSD có số.
        // User tick "Vật phẩm khóa" + nhập số ngày nhưng quên/không nhận ra checkbox
        // Vĩnh viễn còn tick (ô ngày bị disable màu xám) → item không bao giờ dính HSD.
        // Bằng chứng: item add 12:23-12:24 (slot 1, 8) không có KSSJ/JSSJ trong DB.
        // Fix UX: nhập số > 0 vào ô ngày → tự BỎ tick Vĩnh viễn; nhập 0/rỗng → tự tick lại.
        private void TxtHSD_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtHSD.Text.Trim(), out int days) && days > 0)
            {
                if (chkNoExpiry.Checked)
                {
                    chkNoExpiry.Checked = false;
                }
            }
        }

        private void BtnCongVang_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBoxAddDonate.Text.Trim()) || !int.TryParse(textBoxAddDonate.Text.Trim(), out int soTien) || soTien <= 0)
                {
                    MessageBox.Show("Nhập số vàng hợp lệ (ô CASH bên cạnh)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            Players players = LayNhanVatDangMo();
                if (players == null)
                {
                    MessageBox.Show("Nhân vật đã thoát game!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                players.Player_Money += soTien;
                players.UpdateMoneyAndWeight();
                players.LuuDuLieuNhanVat();
                txtMoney.Text = players.Player_Money.ToString("n0");
                players.系统提示("获得游戏币" + soTien + "个", 50, "");
                logo.GMToolLog("[Tool GM] Cong " + soTien + " vang cho " + players.UserName + " (tong: " + players.Player_Money + ")");
                MessageBox.Show("Đã cộng " + soTien.ToString("n0") + " vàng cho " + players.UserName + "!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] BtnCongVang Erro [" + HKplayer.UserName + "]: " + ex.Message);
                MessageBox.Show("Lỗi khi cộng vàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTruVang_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBoxAddDonate.Text.Trim()) || !int.TryParse(textBoxAddDonate.Text.Trim(), out int soTien) || soTien <= 0)
                {
                    MessageBox.Show("Nhập số vàng hợp lệ (ô CASH bên cạnh)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            Players players = LayNhanVatDangMo();
                if (players == null)
                {
                    MessageBox.Show("Nhân vật đã thoát game!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (players.Player_Money < soTien)
                {
                    MessageBox.Show("Nhân vật chỉ có " + players.Player_Money.ToString("n0") + " vàng, không thể trừ " + soTien.ToString("n0") + "!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                players.Player_Money -= soTien;
                players.UpdateMoneyAndWeight();
                players.LuuDuLieuNhanVat();
                txtMoney.Text = players.Player_Money.ToString("n0");
                players.系统提示("被系统扣除" + soTien + "游戏币", 50, "");
                logo.GMToolLog("[Tool GM] Tru " + soTien + " vang cua " + players.UserName + " (con: " + players.Player_Money + ")");
                MessageBox.Show("Đã trừ " + soTien.ToString("n0") + " vàng của " + players.UserName + "!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] BtnTruVang Erro [" + HKplayer.UserName + "]: " + ex.Message);
                MessageBox.Show("Lỗi khi trừ vàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tìm kiếm item theo tên/ID trên toàn bộ 10 kho của nhân vật
        private void BtnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Mo_khoa_Reload || HKplayer == null)
                {
                    MessageBox.Show("Hãy mở khóa một nhân vật trước khi tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string tuKhoa = txtTimKiem.Text.Trim();
                if (string.IsNullOrEmpty(tuKhoa) || tuKhoa == "Tên/ID item...")
                {
                    MessageBox.Show("Nhập tên item hoặc ID item cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Danh sách kết quả: [Kho, Ô, ItemID, Tên, SL, Khóa] + cột ẩn LoaiKho (type chuẩn ItemStorageResolver)
                DataTable kq = new DataTable();
                kq.Columns.Add("Kho", typeof(string));
                kq.Columns.Add("Ô", typeof(int));
                kq.Columns.Add("ItemID", typeof(int));
                kq.Columns.Add("Tên item", typeof(string));
                kq.Columns.Add("SL", typeof(int));
                kq.Columns.Add("Khóa", typeof(string));
                kq.Columns.Add("LoaiKho", typeof(int));
                int soID;
                bool timTheoID = int.TryParse(tuKhoa, out soID);
                string tuKhoaLower = tuKhoa.ToLower();
                int tongTim = 0;
                Action<string, int, LoaiVatPham[]> quet = (tenKho, loaiKho, mang) =>
                {
                    if (mang == null) return;
                    for (int i = 0; i < mang.Length; i++)
                    {
                        LoaiVatPham vp = mang[i];
                        if (vp == null || vp.Get物品ID == 0) continue;
                        int id = (int)vp.Get物品ID;
                        bool match = timTheoID ? (id == soID) : (vp.得到物品显示名称() ?? "").ToLower().Contains(tuKhoaLower);
                        if (!match) continue;
                        kq.Rows.Add(tenKho, i, id, vp.得到物品显示名称(), vp.Get物品数量, vp.物品绑定 ? "Đã khóa" : "Không", loaiKho);
                        tongTim++;
                    }
                };
                quet("Đồ đang mặc", ItemStorageResolver.Equipped, HKplayer.TrangBiDaMacTrongO);
                quet("Đồ phụ", ItemStorageResolver.SupportEquipment, HKplayer.TrangBiOHoTro);
                quet("Túi đồ", ItemStorageResolver.Inventory, HKplayer.TuiOTrangBi);
                quet("Kho riêng", ItemStorageResolver.PersonalWarehouse, HKplayer.KhoLuuRieng);
                quet("Kho chung", ItemStorageResolver.SharedWarehouse, HKplayer.KhoLuuChung);
                quet("Đồ thần", ItemStorageResolver.DivineEquipment, HKplayer.TrangBiONgoc);
                quet("Kho pet", ItemStorageResolver.PetWarehouse, HKplayer.灵宠仓库);
                quet("Kho linh thú", ItemStorageResolver.SpiritWarehouse, HKplayer.灵兽仓库);
                quet("Áo choàng", ItemStorageResolver.CloakBag, HKplayer.BaLoAoChoang);
                quet("Hợp tổ", ItemStorageResolver.FusionBag, HKplayer.TuiBaLoHangTapHoa);
                quet("Ngọc tinh thần", ItemStorageResolver.SpiritGemBag, HKplayer.TuiNgocTinhThan);
                if (HKplayer.人物灵兽 != null) quet("Túi pet", ItemStorageResolver.PetEquipment, HKplayer.人物灵兽.宠物装备栏);
                dgvSearch.DataSource = kq;
                if (dgvSearch.Columns["LoaiKho"] != null) dgvSearch.Columns["LoaiKho"].Visible = false;
                dgvSearch.UseWaitCursor = false;
                if (tongTim == 0)
                {
                    MessageBox.Show("Không tìm thấy item nào khớp \"" + tuKhoa + "\" trên 12 kho!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] BtnTimKiem Erro [" + HKplayer.UserName + "]: " + ex.Message);
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoaPill_Click(object sender, EventArgs e)
        {
            try
            {
                if (grvData.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Hãy chọn pill cần gỡ trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int selectedID = Convert.ToInt32(grvData.SelectedRows[0].Cells["ID_PILL"].Value);
            Players players = World.检查玩家name(HKplayer.UserName);
                if (players == null)
                {
                    MessageBox.Show("Nhân vật đã thoát game!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string tenPill = ItmeClass.得到物品显示名称(selectedID);
                if (MessageBox.Show("Bạn có chắc muốn GỠ hiệu ứng [" + tenPill + "] (ID: " + selectedID + ") của nhân vật " + players.UserName + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    return;
                }
                int daXoa = 0;
                // 1. Hiệu ứng追加状态 (trạng thái thêm từ pill)
                if (players.DanhSachTrangThaiThem != null && players.DanhSachTrangThaiThem.ContainsKey(selectedID))
                {
                    if (players.DanhSachTrangThaiThem.TryRemove(selectedID, out var removed1))
                    {
                        removed1?.时间结束事件();
                        removed1?.Dispose();
                        daXoa++;
                    }
                }
                if (players.DanhSachTrangThaiThemMoi != null && players.DanhSachTrangThaiThemMoi.ContainsKey(selectedID))
                {
                    if (players.DanhSachTrangThaiThemMoi.TryRemove(selectedID, out var removed2))
                    {
                        removed2?.时间结束事件();
                        removed2?.Dispose();
                        daXoa++;
                    }
                }
                // 2. Thuốc công cộng (符列表)
                if (players.符列表 != null && players.符列表.ContainsKey(selectedID))
                {
                    if (players.符列表.TryRemove(selectedID, out var _))
                    {
                        daXoa++;
                    }
                }
                // 3. Thuốc danh hiệu
                if (players.ThuocDanhHieu != null && players.ThuocDanhHieu.ContainsKey(selectedID))
                {
                    if (players.ThuocDanhHieu.TryRemove(selectedID, out var _))
                    {
                        daXoa++;
                    }
                }
                // 4. Thuốc theo thời gian
                if (players.ThuocTheoThoiGian != null)
                {
                    var keys = players.ThuocTheoThoiGian.Where(kvp => kvp.Value.IDThuoc == selectedID).Select(kvp => kvp.Key).ToList();
                    foreach (var key in keys)
                    {
                        if (players.ThuocTheoThoiGian.TryRemove(key, out var _))
                        {
                            daXoa++;
                        }
                    }
                }
                if (daXoa > 0)
                {
                    players.更新人物数据(players);
                    logo.GMToolLog("[Tool GM] Da go " + daXoa + " hieu ung pill [" + tenPill + "] cua " + players.UserName);
                    players.ThongBaoHeThong("Hiệu ứng [" + tenPill + "] đã được GM gỡ bỏ!", 10, "Hệ Thống");
                    MessageBox.Show("Đã gỡ " + daXoa + " hiệu ứng [" + tenPill + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Reload danh sách pill
                    ListPILL.Clear();
                    DanhSachPill.Clear();
                    ReloadPillList();
                    HamTaoDanhSachPill();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hiệu ứng [" + tenPill + "] trên nhân vật này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] BtnXoaPill Erro [" + HKplayer.UserName + "]: " + ex.Message);
                MessageBox.Show("Lỗi khi gỡ pill: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMaintenance_Click(object sender, EventArgs e)
        {
            Players player = World.检查玩家name(HKplayer == null ? string.Empty : HKplayer.UserName);
            using (GMAddItemMaintenanceForm form = new GMAddItemMaintenanceForm(player))
            {
                form.ShowDialog(this);
            }
        }

        private void Button8_Click_1(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = LayNhanVatDangMo();
            if (players != null)
            {
                players.FLD_RXPIONT = int.Parse(textBox_addCash.Text);
                players.LuuDuLieuCash();
                players.更新人物数据(players);
                players.LuuDuLieuNhanVat();
                players.ThongBaoHeThong("bạn đang sở hữu: " + players.FLD_RXPIONT + " @CASH", 7, DateTime.Now.ToString("HH:mm"));
                MessageBox.Show("SET tài khoản " + players.Userid + " số cash :[" + int.Parse(textBox_addCash.Text.Trim()) + "]@ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void LoadData()
        {
            Players players = World.检查玩家name(HKplayer.UserName);
            if (players != null)
            {
                if (HKplayer.DanhSachTrangThaiThem != null)
                {
                    foreach (LoaiTrangThaiThem PILL_THUONG in HKplayer.DanhSachTrangThaiThem.Values)//Itme.ItmeNAME
                    {
                        if (HKplayer.DanhSachTrangThaiThem != null)
                        {
                            DateTime thoigian_1 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(PILL_THUONG.FLD_sj);
                            ListPILL.Add(new BangPILL(PILL_THUONG.FLD_PID, ItmeClass.得到物品显示名称((int)PILL_THUONG.FLD_PID), "" + thoigian_1 + ""));
                            DanhSachPill.Add(PILL_THUONG.FLD_PID);
                        }
                    }
                }
                if (HKplayer.符列表 != null)
                {
                    foreach (LoaiThuocCongCong PILL_DAY_2 in HKplayer.符列表.Values)
                    {
                        if (HKplayer.符列表 != null)
                        {
                            DateTime thoigian_2 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(PILL_DAY_2.时间);
                            ListPILL.Add(new BangPILL(PILL_DAY_2.药品ID, ItmeClass.得到物品显示名称((int)PILL_DAY_2.药品ID), "" + thoigian_2 + ""));
                            DanhSachPill.Add(PILL_DAY_2.药品ID);
                        }
                    }
                }
                if (HKplayer.ThuocDanhHieu != null)
                {

                    foreach (LoaiThuocDanhHieu PILL_DAY_3 in HKplayer.ThuocDanhHieu.Values)
                    {
                        if (HKplayer.ThuocDanhHieu != null)
                        {
                            DateTime thoigian_3 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(PILL_DAY_3.时间);
                            ListPILL.Add(new BangPILL(PILL_DAY_3.药品ID, ItmeClass.得到物品显示名称((int)PILL_DAY_3.药品ID), "" + thoigian_3 + ""));
                            DanhSachPill.Add(PILL_DAY_3.药品ID);
                        }
                    }
                }
                if (HKplayer.ThuocTheoThoiGian != null)
                {
                    foreach (LoaiThuocTheoThoiGian PILL_DAY_4 in HKplayer.ThuocTheoThoiGian.Values)
                    {
                        if (HKplayer.ThuocTheoThoiGian != null)
                        {
                            DateTime thoigian_4 = new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(PILL_DAY_4.ThoiGian);
                            ListPILL.Add(new BangPILL(PILL_DAY_4.IDThuoc, ItmeClass.得到物品显示名称((int)PILL_DAY_4.IDThuoc), "" + thoigian_4 + ""));
                            DanhSachPill.Add(PILL_DAY_4.IDThuoc);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void ReloadPillList()
        {
            ListPILL.Clear();
            DanhSachPill.Clear();
            if (HKplayer == null)
            {
                grvData.DataSource = null;
                return;
            }
            LoadData();
            grvData.DataSource = null;
            grvData.DataSource = ListPILL.OrderBy(m => m.ID_PILL).ToList();
        }

        private void Label15_Click(object sender, EventArgs e)
        {

        }

        private void Button_CONG_DAME_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = LayNhanVatDangMo();
            if (players != null)
            {
                players.TanCong_Them_ChuyenSinh = int.Parse(textBox_add_ATK.Text);
                players.UpdateSkillsAndStatus();
                players.更新HP_MP_SP();
                players.更新人物数据(players);
                players.LuuDuLieuNhanVat();
                players.系统提示("GM đã đặt lại công kích thêm của bạn!", 10, "Hệ thống");
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm Dame:[" + players.TanCong_Them_ChuyenSinh + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void Button_CONG_DEF_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = LayNhanVatDangMo();
            if (players != null)
            {
                players.PhongNgu_Them_ChuyenSinh = int.Parse(textBox_add_DEF.Text);
                players.UpdateSkillsAndStatus();
                players.更新HP_MP_SP();
                players.更新人物数据(players);
                players.LuuDuLieuNhanVat();
                players.系统提示("GM đã đặt lại phòng ngự thêm của bạn!", 10, "Hệ thống");
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm DEF:[" + players.PhongNgu_Them_ChuyenSinh + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void Button_CONG_HP_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = LayNhanVatDangMo();
            if (players != null)
            {
                players.SinhMenh_Them_ChuyenSinh = int.Parse(textBox_add_HP.Text);
                players.UpdateSkillsAndStatus();
                players.更新HP_MP_SP();
                players.更新人物数据(players);
                players.LuuDuLieuNhanVat();
                players.系统提示("GM đã đặt lại sinh mệnh thêm của bạn!", 10, "Hệ thống");
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm HP:[" + players.SinhMenh_Them_ChuyenSinh + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void Button_CONG_MP_Click(object sender, EventArgs e)
        {
            Players players = LayNhanVatDangMo();
            if (players != null)
            {
                players.NhanVatThemToiDa_MP = int.Parse(textBox_add_MP.Text);
                players.UpdateSkillsAndStatus();
                players.更新HP_MP_SP();
                players.更新人物数据(players);
                players.LuuDuLieuNhanVat();
                MessageBox.Show("SET MP cho " + players.UserName + " = " + players.NhanVatThemToiDa_MP + " thành công!\r\n\r\nLưu ý: MP dùng field buff nội công trong phiên chơi (cùng field với Tăng/Giảm nội công của GMGJ) nên sẽ mất khi nhân vật relog — DB chưa có cột FLD_ADD_MP như FLD_ADD_AT/DF/HP.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = LayNhanVatDangMo();
            if (players != null)
            {
                players.FLD_RXPIONTX = int.Parse(textBox_addCashX.Text);
                //players.KiemSoatCash_SoLuongX(int.Parse(textBox_addCashX.Text), 1);
                players.LuuDuLieuCash();
                players.更新人物数据(players);
                players.LuuDuLieuNhanVat();
                players.ThongBaoHeThong("bạn đang sở hữu: " + players.FLD_RXPIONTX + " @CASHX", 7, DateTime.Now.ToString("HH:mm"));
                MessageBox.Show("SET tài khoản " + players.Userid + " số cashX :[" + int.Parse(textBox_addCashX.Text.Trim()) + "]@X thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void pictureBox_goi_pet_Click(object sender, EventArgs e)
        {
            //if (txtName.Text == "")
            //{
            //    MessageBox.Show("Bạn phải nhập tên nhân vật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}
            Players players = World.检查玩家name(HKplayer.UserName);
            //if (players != null)
            //{
            //    long ID_PET = BitConverter.ToInt64(players.TrangBiDaMacTrongO[14].物品ID, 0);
            //    if (players.人物灵兽 == null)
            //    {
            //        players.人物灵兽(ID_PET, players);
            //        if (players.人物灵兽 != null && players.人物灵兽.ZrName == players.UserName)
            //        {
            //            players.人物灵兽.Playe = players;
            //        }
            //        HamTaoDanhItemTuiPet();//
            //        pictureBox_goi_pet.Image = Resources.pet_recall_already;
            //    }
            //    else
            //    {
            //        pictureBox_goi_pet.Image = Resources.pet_recall_already;
            //        MessageBox.Show("Đã gọi PET ra rồi!");
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Nhân vật đã thoát game!");
            //}
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Players players = World.检查玩家name(HKplayer.UserName);
            if (players != null)
            {
                if (players.Client.云挂机 || players.Client.挂机)
                {
                    MessageBox.Show("Nhân vật đang treo Offauto không thể chuyển đổi!");
                    return;
                }
                //if (players.TrangBiDaMacTrongO[0].Get物品ID != 0)
                //{
                //    MessageBox.Show("Nhân vật còn đang trang bị áo!");
                //    players.ThongBaoHeThong("Bạn phải tháo áo đang mặc!", 7);
                //    return;
                //}
                //if (players.TrangBiDaMacTrongO[3].Get物品ID != 0)
                //{
                //    MessageBox.Show("Nhân vật còn đang vũ khí!");
                //    players.ThongBaoHeThong("Bạn phải tháo vũ khí đang mặc!", 7);
                //    return;
                //}
                int Class = int.Parse(cbxChuyenClass.SelectedValue.ToString());
                int TheLuc = int.Parse(cbxTheLuc.SelectedValue.ToString());
                int SEX = int.Parse(cbxSEX.SelectedValue.ToString());
                if (Class == 0)
                {
                    MessageBox.Show("Vui lòng chọn hệ phái cho nhân vật!");
                    return;
                }
                if (TheLuc == 0)
                {
                    MessageBox.Show("Vui lòng chọn Thể Lực cho nhân vật!");
                    return;
                }
                if (SEX == 0)
                {
                    MessageBox.Show("Vui lòng chọn giới tính cho nhân vật!");
                    return;
                }
                switch (Class)
                {
                    case 12:
                        if (players.Player_Sex != 1)
                        {
                            players.New人物模版.性别 = 1;
                            players.Player_Sex = 1;
                        }
                        break;
                    case 13:
                        if (players.Player_Sex != 2)
                        {
                            players.New人物模版.性别 = 2;
                            players.Player_Sex = 1;
                        }
                        break;
                }
                players.Player_Zx = TheLuc;
                players.Player_Job = Class;
                if (SEX == 1)
                {
                    players.New人物模版.性别 = 1;
                    players.Player_Sex = 1;
                }
                else if (SEX == 2)
                {
                    players.New人物模版.性别 = 2;
                    players.Player_Sex = 2;
                }
                // reset khi cong
                int num30 = 0;
                for (int num31 = 0; num31 < 15; num31++)
                {
                    if (players.KhiCong[num31].气功量 != 255)
                    {
                        num30 += players.KhiCong[num31].气功量;
                        players.KhiCong[num31].气功量 = 0;
                    }
                }
                foreach (LoaiNangCapKhiCongThangThien value30 in players.NangCapKhiCongThangThien.Values)
                {
                    num30 += value30.气功量;
                    value30.气功量 = 0;
                }

                players.Player_Qigong_point += num30;
                //players.ThayDoiVatPhamTheoJob();
                players.ThongBaoHeThong("Chuyển char thành công!", 7);
                players.保存人物数据存储过程();
                players.更新气功();
                players.CharacterRelog(null, 0);
                MessageBox.Show("Đổi char thành công!");
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void button8_Click_2(object sender, EventArgs e)
        {
            Players players = LayNhanVatDangMo();
            if (players != null)
            {
                players.FLD_Coin = int.Parse(textBox_addCoin.Text);
                //players.CheckTheDataOfHuaXiaCoin(int.Parse(textBox_addCoin.Text), 1);
                players.LuuDuLieuCash();
                players.更新人物数据(players);
                players.LuuDuLieuNhanVat();
                players.ThongBaoHeThong("bạn đang sở hữu: " + players.FLD_Coin + " @Coin", 7, DateTime.Now.ToString("HH:mm"));
                MessageBox.Show("SET tài khoản " + players.Userid + " số Coin :[" + int.Parse(textBox_addCoin.Text.Trim()) + "] Coin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }

        private void button_CONG_VH_Click(object sender, EventArgs e)
        {
            Players players = LayNhanVatDangMo();
            if (players != null)
            {
                players.Player_WuXun = int.Parse(textBox_add_VH.Text.Replace(",", ""));
                players.UpdateSkillsAndStatus();
                players.更新人物数据(players);
                players.LuuDuLieuNhanVat();
                players.系统提示("GM đã đặt lại võ huân của bạn!", 10, "Hệ thống");
                MessageBox.Show("SET nhân vật " + players.UserName + " điểm Võ Huân:[" + players.Player_WuXun + "] thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Nhân vật đã thoát game!");
            }
        }
    }
}
