using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RxjhServer;

namespace RxjhServer
{
    public partial class ItemInfo : Form
    {
        private int ItemID = 0;
        private string ItemName = "";
        private int PhamChat = 0;
        private int CuongHoa = 0;
        private int DangCap = 0;
        private int TheLuc = 0;

        private int Option1Type = 0;
        private int Option1Level = 0;

        private int Option2Type = 0;
        private int Option2Level = 0;

        private int Option3Type = 0;
        private int Option3Level = 0;

        private int Option4Type = 0;
        private int Option4Level = 0;

        private int ThuocTinh = 0;
        private int ThuocTinhLevel = 0;

        private int TinhNgo = 0;
        private int TrungCap = 0;

        private int Khoa = 0;
        private int LoaiKho = 0;
        private Players Player;
        private int index = 0;

        public ItemInfo(int ItemID, string ItemName, int PhamChat, int CuongHoa, int DangCap, int TheLuc, int Option1Type, int Option1Level, int Option2Type, int Option2Level, int Option3Type, int Option3Level, int Option4Type, int Option4Level, int ThuocTinh, int ThuocTinhLevel, int TinhNgo, int TrungCap, int Khoa, int LoaiKho, int index, Players Player)
        {
            InitializeComponent();

            this.ItemID = ItemID;
            this.ItemName = ItemName;
            txtItemID.Text = ItemID.ToString();
            this.PhamChat = PhamChat;
            this.CuongHoa = CuongHoa;
            this.DangCap = DangCap;
            this.TheLuc = TheLuc;
            this.Option1Type = Option1Type;
            this.Option1Level = Option1Level;
            this.Option2Type = Option2Type;
            this.Option2Level = Option2Level;
            this.Option3Type = Option3Type;
            this.Option3Level = Option3Level;
            this.Option4Type = Option4Type;
            this.Option4Level = Option4Level;
            this.ThuocTinh = ThuocTinh;
            this.ThuocTinhLevel = ThuocTinhLevel;
            this.TinhNgo = TinhNgo;
            this.TrungCap = TrungCap;
            this.Khoa = Khoa;
            this.LoaiKho = LoaiKho;
            this.Player = Player;
            this.index = index;

            HienThi();
            NapDuLieuPanelSua();
        }

        private void HienThi()
        {
            HienThiTen();
            HienThiDangCap();
            HienThiTheLuc();
            HienThiOption1();
            HienThiOption2();
            HienThiOption3();
            HienThiOption4();
            HienThiThuocTinh();
            HienThiTinhNgo();
            HienThiTrungCap();
        }


        private void BtnCopyID_Click(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(txtItemID.Text);
                txtItemID.SelectAll();
                txtItemID.Focus();
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] CopyID erro: " + ex.Message);
            }
        }

        private void HienThiTen()
        {
            string TenTrangBi = ItemName;

            switch (PhamChat)
            {
                case 0:
                    break;
                case 1:
                    TenTrangBi += " (Khá tốt) ";
                    break;
                case 2:
                    TenTrangBi += " (Cao cấp) ";
                    break;
            }

            if (CuongHoa > 0)
            {
                TenTrangBi += "[" + CuongHoa + "]";
            }

            if (TrungCap > 0)
                lblItem.ForeColor = Color.Aqua;

            if (TrungCap == 0 && CuongHoa > 0)
                lblItem.ForeColor = Color.Blue;

            if (TrungCap == 0 && CuongHoa == 0)
                lblItem.ForeColor = Color.White;

            lblItem.Text = TenTrangBi;
        }

        private void HienThiDangCap()
        {
            lblLevel.Text = "Đẳng cấp:" + DangCap + "";
        }

        private void HienThiTheLuc()
        {
            string TheLuc = "Thế lực: ";

            switch (this.TheLuc)
            {
                case 0:
                    TheLuc += "Không";
                    break;
                case 1:
                    TheLuc += "Chính phái";
                    break;
                case 2:
                    TheLuc += "Tà phái";
                    break;
            }

            lblZx.Text = TheLuc;
        }

        private void HienThiOption1()
        {
            string Option1 = "";

            switch (Option1Type)
            {
                case 0:
                    lblOption1.Visible = false;
                    break;
                case 1:
                    Option1 += "Sức tấn công " + Option1Level + " Tăng";
                    break;
                case 2:
                    Option1 += "Sức phòng ngự " + Option1Level + " Tăng";
                    break;
                case 3:
                    Option1 += "Điểm Hp " + Option1Level + " Tăng";
                    break;
                case 4:
                    Option1 += "Mp " + Option1Level + " Tăng";
                    break;
                case 5:
                    Option1 += "Tỉ lệ chính xác " + Option1Level + " Tăng";
                    break;
                case 6:
                    Option1 += "Tỉ lệ tránh né " + Option1Level + " Tăng";
                    break;
                case 7:
                    Option1 += "Sức tấn công của võ công " + Option1Level + " % Tăng";
                    break;
                case 8:
                    Option1 += "Tất cả đẳng cấp khí công " + Option1Level + " Tăng";
                    break;
                case 9:
                    Option1 += "X.suất hợp thành cường hóa thành công " + Option1Level + " % Tăng";
                    break;
                case 10:
                    Option1 += "Thêm điểm đả kích " + Option1Level + " Tăng";
                    break;
                case 11:
                    Option1 += "Sức phòng ngự của võ công " + Option1Level + " Tăng";
                    break;
                case 12:
                    Option1 += "X.suất nhận tiền " + Option1Level + " % Tăng";
                    break;
                case 13:
                    Option1 += "Điểm Exp tổn thất khi chết " + Option1Level + " % Tăng";
                    break;
            }

            lblOption1.Text = Option1;
        }

        private void HienThiOption2()
        {
            string Option2 = "";

            switch (Option2Type)
            {
                case 0:
                    lblOption2.Visible = false;
                    break;
                case 1:
                    Option2 += "Sức tấn công "+ Option2Level +" Tăng";
                    break;
                case 2:
                    Option2 += "Sức phòng ngự " + Option2Level +" Tăng";
                    break;
                case 3:
                    Option2 += "Điểm Hp " + Option2Level +" Tăng";
                    break;
                case 4:
                    Option2 += "Mp "  +Option2Level +" Tăng";
                    break;
                case 5:
                    Option2 += "Tỉ lệ chính xác " + Option2Level + " Tăng";
                    break;
                case 6:
                    Option2 += "Tỉ lệ tránh né " + Option2Level + " Tăng";
                    break;
                case 7:
                    Option2 += "Sức tấn công của võ công " + Option2Level + " % Tăng";
                    break;
                case 8:
                    Option2 += "Tất cả đẳng cấp khí công " + Option2Level + " Tăng";
                    break;
                case 9:
                    Option2 += "X.suất hợp thành cường hóa thành công " + Option2Level + " % Tăng";
                    break;
                case 10:
                    Option2 += "Thêm điểm đả kích " + Option2Level + " Tăng";
                    break;
                case 11:
                    Option2 += "Sức phòng ngự của võ công " + Option2Level + " Tăng";
                    break;
                case 12:
                    Option2 += "X.suất nhận tiền " + Option2Level + " % Tăng";
                    break;
                case 13:
                    Option2 += "Điểm Exp tổn thất khi chết " + Option2Level + " % Tăng";
                    break;
            }

            lblOption2.Text = Option2;
        }

        private void HienThiOption3()
        {
            string Option3 = "";

            switch (Option3Type)
            {
                case 0:
                    lblOption3.Visible = false;
                    break;
                case 1:
                    Option3 += "Sức tấn công " + Option3Level + " Tăng";
                    break;
                case 2:
                    Option3 += "Sức phòng ngự " + Option3Level + " Tăng";
                    break;
                case 3:
                    Option3 += "Điểm Hp " + Option3Level + " Tăng";
                    break;
                case 4:
                    Option3 += "Mp " + Option3Level + " Tăng";
                    break;
                case 5:
                    Option3 += "Tỉ lệ chính xác " + Option3Level + " Tăng";
                    break;
                case 6:
                    Option3 += "Tỉ lệ tránh né " + Option3Level + " Tăng";
                    break;
                case 7:
                    Option3 += "Sức tấn công của võ công " + Option3Level + " % Tăng";
                    break;
                case 8:
                    Option3 += "Tất cả đẳng cấp khí công " + Option3Level + " Tăng";
                    break;
                case 9:
                    Option3 += "X.suất hợp thành cường hóa thành công " + Option3Level + " % Tăng";
                    break;
                case 10:
                    Option3 += "Thêm điểm đả kích " + Option3Level + " Tăng";
                    break;
                case 11:
                    Option3 += "Sức phòng ngự của võ công " + Option3Level + " Tăng";
                    break;
                case 12:
                    Option3 += "X.suất nhận tiền  " + Option3Level + " % Tăng";
                    break;
                case 13:
                    Option3 += "Điểm Exp tổn thất khi chết " + Option3Level + " % Tăng";
                    break;
            }

            lblOption3.Text = Option3;
        }

        private void HienThiOption4()
        {
            string Option4 = "";

            switch (Option4Type)
            {
                case 0:
                    lblOption4.Visible = false;
                    break;
                case 1:
                    Option4 += "Sức tấn công " + Option4Level + " Tăng";
                    break;
                case 2:
                    Option4 += "Sức phòng ngự " + Option4Level + " Tăng";
                    break;
                case 3:
                    Option4 += "Điểm Hp " + Option4Level + "Tăng";
                    break;
                case 4:
                    Option4 += "Mp " + Option4Level + " Tăng";
                    break;
                case 5:
                    Option4 += "Tỉ lệ chính xác " + Option4Level + " Tăng";
                    break;
                case 6:
                    Option4 += "Tỉ lệ tránh né" + Option4Level + " Tăng";
                    break;
                case 7:
                    Option4 += "Sức tấn công của võ công " + Option4Level + " % Tăng";
                    break;
                case 8:
                    Option4 += "Tất cả đẳng cấp khí công " + Option4Level + " Tăng";
                    break;
                case 9:
                    Option4 += "X.suất hợp thành cường hóa thành công " + Option4Level + " % Tăng";
                    break;
                case 10:
                    Option4 += "Thêm điểm đả kích " + Option4Level + " Tăng";
                    break;
                case 11:
                    Option4 += "Sức phòng ngự của võ công " + Option4Level + " Tăng";
                    break;
                case 12:
                    Option4 += "X.suất nhận tiền " + Option4Level + " % Tăng";
                    break;
                case 13:
                    Option4 += "Điểm Exp tổn thất khi chết " + Option4Level + " % Tăng";
                    break;
            }

            lblOption4.Text = Option4;
        }

        private void HienThiThuocTinh()
        {
            string ThuocTinh = "Tính ";
            switch (this.ThuocTinh)
            {
                case 0:
                    lblThuocTinh.Visible = false;
                    break;
                case 1:
                    ThuocTinh += " Hỏa ";
                    break;
                case 2:
                    ThuocTinh += " Thủy ";
                    break;
                case 3:
                    ThuocTinh += " Phong ";
                    break;
                case 4:
                    ThuocTinh += " Nội ";
                    break;
                case 5:
                    ThuocTinh += " Ngoại ";
                    break;
                case 6:
                    ThuocTinh += " Độc ";
                    break;
            }
            ThuocTinh += +ThuocTinhLevel + "Giai đoạn";
            lblThuocTinh.Text = ThuocTinh;
        }

        private void HienThiTinhNgo()
        {
            string TinhNgo = "Tính ngộ cấp: " + this.TinhNgo + " Giai đoạn";
            if (this.TinhNgo == 0)
                lblTinhNgo.Visible = false;
            lblTinhNgo.Text = TinhNgo;
        }

        private void HienThiTrungCap()
        {
            string TrungCap = "[Trung cấp] ";
            int TrungCapLevel = 0;

            if (this.TrungCap <= 51 && this.TrungCap >= 47)
            {
                TrungCapLevel = this.TrungCap - 46;
                TrungCap += "Hỗn nguyên  " + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 46 && this.TrungCap >= 42)
            {
                TrungCapLevel = this.TrungCap - 41;
                TrungCap += "Hộ thể" + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 41 && this.TrungCap >= 37)
            {
                TrungCapLevel = this.TrungCap - 36;
                TrungCap += "Di tinh " + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 36 && this.TrungCap >= 34)
            {
                TrungCapLevel = this.TrungCap - 33;
                TrungCap += "Phẫn nộ" + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 33 && this.TrungCap >= 31)
            {
                TrungCapLevel = this.TrungCap - 30;
                TrungCap += "Kỳ duyên " + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 30 && this.TrungCap >= 28)
            {
                TrungCapLevel = this.TrungCap - 30;
                TrungCap += "Hấp hồn " + TrungCapLevel + "%";
            }
            else if (this.TrungCap <= 27 && this.TrungCap >= 23)
            {
                TrungCapLevel = this.TrungCap - 22;
                TrungCap += "Phục cừu " + TrungCapLevel + "%";
            }
            else if (this.TrungCap == 0)
            {
                lblTrungCap.Visible = false;
            }
            lblTrungCap.Text = TrungCap;
        }

        private void HienThiKhoa()
        {
            if (Khoa == 0)
            {
                lblKhoa.Visible = false;
            }
            else
            {
                lblKhoa.Visible = true;
            }
        }
        
        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Lấy tham chiếu LoaiVatPham của item hiện tại theo loại kho
        private LoaiVatPham LayVatPhamHienTai()
        {
            return ItemStorageResolver.Get(Player, LoaiKho, index);
        }

        // Điền giá trị hiện tại vào các ô nhập của panel sửa thuộc tính
        private void NapDuLieuPanelSua()
        {
            try
            {
                LoaiVatPham vp = LayVatPhamHienTai();
                if (vp == null || vp.Get物品ID == 0)
                {
                    pnlEdit.Visible = false;
                    btnApply.Visible = false;
                    return;
                }
                pnlEdit.Visible = true;
                btnApply.Visible = true;
                txtEditCuongHoa.Text = vp.FLD_强化数量.ToString();
                txtEditTinhNgo.Text = vp.FLD_FJ_觉醒.ToString();
                txtEditTrungCap.Text = vp.FLD_FJ_中级附魂.ToString();
                txtEditM1.Text = vp.FLD_MAGIC1.ToString();
                txtEditM2.Text = vp.FLD_MAGIC2.ToString();
                txtEditM3.Text = vp.FLD_MAGIC3.ToString();
                txtEditM4.Text = vp.FLD_MAGIC4.ToString();
                // Round-8: hiển thị hạn sử dụng hiện tại (0 = vĩnh viễn)
                txtEditHSD.Text = (vp.FLD_JSSJ > 0 && vp.FLD_JSSJ > vp.FLD_KSSJ)
                    ? Math.Max(1, (int)Math.Ceiling(new DateTime(1970, 1, 1, 8, 0, 0).AddSeconds(vp.FLD_JSSJ).Subtract(DateTime.Now).TotalDays)).ToString()
                    : "0";
            }
            catch
            {
                pnlEdit.Visible = false;
                btnApply.Visible = false;
            }
        }

        // Khóa / Mở khóa item (theo chuẩn RWSXB - Quản lý nhân vật)
        private void btnKhoa_Click(object sender, EventArgs e)
        {
            LoaiVatPham vp = LayVatPhamHienTai();
            if (vp == null || vp.Get物品ID == 0)
            {
                MessageBox.Show("Không tìm thấy vật phẩm để khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                bool bindMoi = !vp.物品绑定;
                string hanhDong = bindMoi ? "KHÓA" : "MỞ KHÓA";
                if (MessageBox.Show("Bạn có chắc muốn " + hanhDong + " [" + ItmeClass.得到物品显示名称(ItemID) + "]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    return;
                }
                vp.物品绑定 = bindMoi;
                vp.锁定 = bindMoi;
                // Refresh theo kho dung mot mapping duy nhat (ItemStorageResolver).
                ItemStorageResolver.Refresh(Player, LoaiKho);
                Player.LuuDuLieuNhanVat();
                logo.GMToolLog("[Tool GM] " + hanhDong + " [" + ItmeClass.得到物品显示名称(ItemID) + "] cua " + Player.UserName);
                Player.系统提示(hanhDong + " thành công vật phẩm [" + ItmeClass.得到物品显示名称(ItemID) + "]", 10, "Hệ thống");
                MessageBox.Show(hanhDong + " item thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblKhoa.Visible = bindMoi;
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] btnKhoa Erro [" + Player.UserName + "]: " + ex.Message);
                MessageBox.Show("Lỗi khi khóa/mở khóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Round-8: Sửa hạn sử dụng item có sẵn.
        // Trước đây KHÔNG có cách nào đổi HSD item đã add: overload add chỉ ghi KSSJ/JSSJ
        // khi 使用天数 > 0, và đường stack ghi đè chỉ chạy lúc add lại cùng item.
        // Giờ: nhập số ngày > 0 → KSSJ = now, JSSJ = now + N ngày; nhập 0 → xóa (vĩnh viễn).
        private void btnSuaHSD_Click(object sender, EventArgs e)
        {
            LoaiVatPham vp = LayVatPhamHienTai();
            if (vp == null || vp.Get物品ID == 0)
            {
                MessageBox.Show("Không tìm thấy vật phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtEditHSD.Text.Trim(), out int soNgay) || soNgay < 0 || soNgay > 3650)
            {
                MessageBox.Show("Số ngày phải từ 0 (vĩnh viễn) đến 3650!", "Lỗi nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string tenItem = ItmeClass.得到物品显示名称(ItemID);
                string moTa = (soNgay == 0) ? "VĨNH VIỄN (xóa hạn sử dụng)" : ("hạn " + soNgay + " ngày kể từ bây giờ");
                if (MessageBox.Show("Đặt [" + tenItem + "] thành " + moTa + "?", "Xác nhận sửa HSD", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                if (soNgay == 0)
                {
                    vp.FLD_KSSJ = 0;
                    vp.FLD_JSSJ = 0;
                }
                else
                {
                    DateTime epoch = new DateTime(1970, 1, 1, 8, 0, 0);
                    vp.FLD_KSSJ = (int)DateTime.Now.Subtract(epoch).TotalSeconds;
                    vp.FLD_JSSJ = (int)DateTime.Now.AddDays(soNgay).Subtract(epoch).TotalSeconds;
                }
                ItemStorageResolver.Refresh(Player, LoaiKho);
                Player.LuuDuLieuNhanVat();
                logo.GMToolLog("[Tool GM] Sua HSD [" + tenItem + "] cua " + Player.UserName + " (kho " + LoaiKho + " o " + index + "): " + moTa);
                Player.系统提示("GM đã đặt vật phẩm [" + tenItem + "] thành " + moTa, 10, "Hệ thống");
                MessageBox.Show("Đã sửa hạn sử dụng thành " + moTa + "!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieuPanelSua();
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] btnSuaHSD Erro [" + Player.UserName + "]: " + ex.Message);
                MessageBox.Show("Lỗi khi sửa HSD: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblOption1_Click(object sender, EventArgs e)
        {

        }

        // Clone item hiện tại vào ô trống đầu tiên của túi đồ (khôi phục đồ cho người chơi)
        private void btnClone_Click(object sender, EventArgs e)
        {
            LoaiVatPham vp = LayVatPhamHienTai();
            if (vp == null || vp.Get物品ID == 0)
            {
                MessageBox.Show("Không có vật phẩm để sao chép!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int itemId = (int)vp.Get物品ID;
                if (ItmeClass.GetItmeID(itemId) == null)
                {
                    MessageBox.Show("Item ID không hợp lệ: " + itemId, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                int slotTrong = Player.GetInventoryEmptySlotPosition();
                if (slotTrong < 0)
                {
                    MessageBox.Show("Túi đồ người chơi đã đầy, không thể clone!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string tenItem = ItmeClass.得到物品显示名称(itemId);
                if (MessageBox.Show("Sao chép [" + tenItem + "] (M0-M4: " + vp.FLD_MAGIC0 + ", " + vp.FLD_MAGIC1 + ", " + vp.FLD_MAGIC2 + ", " + vp.FLD_MAGIC3 + ", " + vp.FLD_MAGIC4 + ")\nvào ô trống " + slotTrong + " của túi đồ?", "Xác nhận Clone", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                Player.增加物品带属性(itemId, slotTrong, 1, vp.FLD_MAGIC0, vp.FLD_MAGIC1, vp.FLD_MAGIC2, vp.FLD_MAGIC3, vp.FLD_MAGIC4, vp.FLD_FJ_觉醒, vp.FLD_FJ_中级附魂, vp.FLD_FJ_进化, vp.FLD_FJ_四神之力, vp.物品绑定 ? 1 : 0, 0);
                Player.初始化装备篮包裹();
                Player.LuuDuLieuNhanVat();
                logo.GMToolLog("[Tool GM] Clone [" + tenItem + "] vao tui cua " + Player.UserName + " (nguon: kho " + LoaiKho + " o " + index + ")");
                Player.系统提示("Bạn nhận được [" + tenItem + "] từ GM!", 10, "Hệ Thống");
                MessageBox.Show("Clone item thành công vào ô " + slotTrong + "!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "[Tool GM] btnClone Erro [" + Player.UserName + "]: " + ex.Message);
                MessageBox.Show("Lỗi khi clone: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Áp dụng: ghi đè thuộc tính item trực tiếp
        private void btnApply_Click(object sender, EventArgs e)
        {
            LoaiVatPham vp = LayVatPhamHienTai();
            if (vp == null || vp.Get物品ID == 0)
            {
                MessageBox.Show("Không tìm thấy vật phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int cuongHoaMoi, tinhNgoMoi, trungCapMoi, m1, m2, m3, m4;
                if (!int.TryParse(txtEditCuongHoa.Text.Trim(), out cuongHoaMoi) || cuongHoaMoi < 0 || cuongHoaMoi > 99)
                {
                    MessageBox.Show("Cường hóa phải là số 0-99!", "Lỗi nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtEditTinhNgo.Text.Trim(), out tinhNgoMoi) || tinhNgoMoi < 0)
                {
                    MessageBox.Show("Tỉnh ngộ phải là số >= 0!", "Lỗi nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtEditTrungCap.Text.Trim(), out trungCapMoi) || trungCapMoi < 0)
                {
                    MessageBox.Show("Trung cấp phải là số >= 0!", "Lỗi nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtEditM1.Text.Trim(), out m1) || !int.TryParse(txtEditM2.Text.Trim(), out m2) || !int.TryParse(txtEditM3.Text.Trim(), out m3) || !int.TryParse(txtEditM4.Text.Trim(), out m4))
                {
                    MessageBox.Show("Option 1-4 phải là số nguyên!", "Lỗi nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string tenItem = ItmeClass.得到物品显示名称(ItemID);
                if (MessageBox.Show("Ghi đè thuộc tính [" + tenItem + "]?\nCường+: " + cuongHoaMoi + " | Tỉnh ngộ: " + tinhNgoMoi + " | Trung cấp: " + trungCapMoi + "\nM1: " + m1 + " | M2: " + m2 + " | M3: " + m3 + " | M4: " + m4, "Xác nhận ghi đè", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    return;
                }
                // Cường hóa = 2 chữ số cuối của MAGIC0 (giữ prefix loại cường hóa)
                int magic0Cu = vp.FLD_MAGIC0;
                // Ca 2 dinh dang MAGIC0 deu de cuong hoa o 2 chu so cuoi:
                //   thuong 8 so:    "100000" + CH (vu khi) / "200000" + CH (giap)
                //   nguyen to 10 so: "10" + loai + "000" + nguyen to + (stage-1) + CH
                // nen giu nguyen prefix va chi ghi lai 2 so cuoi. Khi MAGIC0 dang la 0
                // thi dung format thuong theo FLD_RESIDE2 cua item (1 = giap).
                int magic0Moi;
                if (magic0Cu > 0)
                {
                    magic0Moi = (magic0Cu / 100) * 100 + cuongHoaMoi;
                }
                else if (cuongHoaMoi > 0)
                {
                    ItmeClass clsItem = ItmeClass.GetItmeID(ItemID);
                    magic0Moi = ((clsItem != null && clsItem.FLD_RESIDE2 == 1) ? 20000000 : 10000000) + cuongHoaMoi;
                }
                else
                {
                    magic0Moi = 0;
                }
                vp.FLD_MAGIC0 = magic0Moi;
                vp.FLD_MAGIC1 = m1;
                vp.FLD_MAGIC2 = m2;
                vp.FLD_MAGIC3 = m3;
                vp.FLD_MAGIC4 = m4;
                vp.FLD_FJ_觉醒 = tinhNgoMoi;
                vp.FLD_FJ_中级附魂 = trungCapMoi;
                // Refresh theo kho dung mot mapping duy nhat (ItemStorageResolver).
                ItemStorageResolver.Refresh(Player, LoaiKho);
                Player.更新装备效果();
                Player.LuuDuLieuNhanVat();
                logo.GMToolLog("[Tool GM] Ghi de thuoc tinh [" + tenItem + "] cua " + Player.UserName + " (kho " + LoaiKho + " o " + index + "): C+" + cuongHoaMoi + " TN=" + tinhNgoMoi + " TC=" + trungCapMoi + " M1=" + m1 + " M2=" + m2 + " M3=" + m3 + " M4=" + m4);
                Player.系统提示("GM đã điều chỉnh thuộc tính vật phẩm [" + tenItem + "] của bạn!", 10, "Hệ thống");
                MessageBox.Show("Ghi đè thuộc tính thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDuLieuPanelSua();
                HienThi();
            }
            catch (Exception ex)
            {
                logo.GMToolLog("[Tool GM] btnApply Erro [" + Player.UserName + "]: " + ex.Message);
                MessageBox.Show("Lỗi khi ghi đè thuộc tính: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa item này?", "Hệ Thống", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    if (LoaiKho != ItemStorageResolver.QuestInventory && ItemStorageResolver.Clear(Player, LoaiKho, index))
                    {
                        logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] kho " + LoaiKho + " o " + index + " cua " + Player.UserName);
                        Player.更新人物数据(Player);
                        Player.更新装备效果();
                        Player.UpdateMoneyAndWeight();
                        Player.LuuDuLieuNhanVat();
                        MessageBox.Show("Xóa item thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                        return;
                    }

                    string tenKho = "";
                    switch (LoaiKho)
                    {
                        case 0: //trang bị trên người
                            tenKho = "trang bị đang mặc";
                            Player.TrangBiDaMacTrongO[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.InitializeEquippedItems();
                            Player.更新装备效果();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi trang bi dang mac o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa một vật phẩm trên người của bạn .", 10, "Hệ thống");
                            break;

                        case 1: //đồ phụ đang trang bị
                            tenKho = "đồ phụ đang trang bị";
                            Player.TrangBiOHoTro[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.InitializeEquippedItems();
                            Player.更新装备效果();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item đồ phụ ở ô thứ " + (index + 1), 10, "Hệ thống");
                            break;

                        case 3: //túi đồ Nhân vật
                            tenKho = "túi đồ";
                            Player.TuiOTrangBi[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.初始化装备篮包裹();
                            Player.更新人物数据(Player);
                            Player.LuuDuLieuNhanVat();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong túi đồ của bạn", 10, "Hệ thống");
                            break;

                        case 2: //kho riêng (chuẩn cũ)
                        case 4: //kho riêng (map từ tool HPHaddITEM)
                            tenKho = "kho riêng";
                            Player.KhoLuuRieng[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.初始化个人仓库();
                            Player.初始化综合仓库();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong kho riêng của bạn", 10, "Hệ thống");
                            break;

                        case 5: //kho chung
                            tenKho = "kho chung";
                            Player.KhoLuuChung[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.初始化个人仓库();
                            Player.初始化综合仓库();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong kho chung của bạn", 10, "Hệ thống");
                            break;

                        case 6: //túi đồ nhiệm vụ
                            tenKho = "túi nhiệm vụ";
                            Player.VatPhamNhiemVu[index].物品ID = 0;
                            Player.VatPhamNhiemVu[index].物品数量 = 0;
                            Player.初始化装备篮包裹();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong túi nhiệm vụ của bạn", 10, "Hệ thống");
                            break;

                        case 8: //túi đồ pet
                            tenKho = "túi đồ pet";
                            if (Player.人物灵兽 != null && Player.人物灵兽.宠物装备栏 != null && index < Player.人物灵兽.宠物装备栏.Length)
                            {
                                Player.人物灵兽.宠物装备栏[index].物品_byte = new byte[World.数据库单个物品大小];
                                Player.更新灵兽初始话装备篮包裹();
                            }
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong túi đồ pet của bạn", 10, "Hệ thống");
                            break;

                        case 9: //kho pet (kho heaven)
                            tenKho = "kho pet";
                            Player.灵宠仓库[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.初始化灵宠仓库();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong kho pet của bạn", 10, "Hệ thống");
                            break;

                        case 10: //trang bị thần (Ngưng Thần Châu) đang mặc
                            tenKho = "trang bị thần";
                            Player.TrangBiONgoc[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.更新装备效果();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi trang bi than o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa trang bị thần ở ô thứ " + (index + 1) + " của bạn", 10, "Hệ thống");
                            break;

                        case 11: //túi áo choàng (hành trang áo choàng)
                            tenKho = "túi áo choàng";
                            Player.BaLoAoChoang[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.初始化披风行囊();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong túi áo choàng của bạn", 10, "Hệ thống");
                            break;

                        case 12: //túi hợp tổ
                            tenKho = "túi hợp tổ";
                            Player.TuiBaLoHangTapHoa[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.初始化装备篮包裹();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong túi hợp tổ của bạn", 10, "Hệ thống");
                            break;

                        case 13: //túi ngọc tinh thần
                            tenKho = "túi ngọc tinh thần";
                            Player.TuiNgocTinhThan[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.初始化装备篮包裹();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong túi ngọc tinh thần của bạn", 10, "Hệ thống");
                            break;

                        case 14: //kho灵兽
                            tenKho = "kho灵兽";
                            Player.灵兽仓库[index].物品_byte = new byte[World.数据库单个物品大小];
                            Player.初始化灵兽仓库();
                            logo.GMToolLog("[Tool GM] Xóa [" + ItmeClass.得到物品显示名称(ItemID) + "] khoi " + tenKho + " o " + index + " cua " + Player.UserName);
                            Player.系统提示("Đã xóa item ở ô thứ " + (index + 1) + " trong kho灵兽 của bạn", 10, "Hệ thống");
                            break;

                        default:
                            MessageBox.Show("Loại kho không hỗ trợ xóa: " + LoaiKho, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                    }
                    Player.初始化装备篮包裹();
                    Player.更新装备效果();
                    Player.UpdateMoneyAndWeight();
                    Player.LuuDuLieuNhanVat();
                    this.Close();
                }
                catch (Exception ex)
                {
                    Form1.WriteLine(1, "[Tool GM] btnDelete Erro [" + Player.UserName + "]: " + ex.Message);
                    MessageBox.Show("Lỗi khi xóa item: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
