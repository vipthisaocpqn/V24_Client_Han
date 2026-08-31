using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer;

public class 游戏公告 : Form
{
	// Ban ghi 1 thong bao doc tu bang TBL_XWWL_Gg
	private sealed class BanGhiThongBao
	{
		public int Id;

		public string NoiDung = string.Empty;

		public int Loai;

		public override string ToString()
		{
			string text = NoiDung.Replace("\r", " ").Replace("\n", " ");
			if (text.Length > 60)
			{
				text = text.Substring(0, 60) + "...";
			}
			return "[" + Id + "] (L" + Loai + ") " + text;
		}
	}

	private readonly IContainer icontainer_0;

	private readonly List<BanGhiThongBao> danhSach = new List<BanGhiThongBao>();

	private ToolStrip toolStripChinh;

	private ToolStripButton tsbLamMoi;

	private ToolStripButton tsbThem;

	private ToolStripButton tsbSua;

	private ToolStripButton tsbXoa;

	private ToolStripButton tsbApDung;

	private ToolStripSeparator tsSep1;

	private ToolStripSeparator tsSep2;

	private SplitContainer splitChinh;

	private GroupBox grpChiTiet;

	private Label lblGoiY;

	private StatusStrip statusChinh;

	private ToolStripStatusLabel tssTong;

	private ToolStripStatusLabel tssTrangThai;

	private Label label118;

	private TextBox textBox_0;

	private Label label117;

	private TextBox textBox_1;

	private ListBox listBox_0;

	private Label label116;

	private Label label1;

	private TextBox textBox1;

	public 游戏公告()
	{
		icontainer_0 = null;
		InitializeComponent();
		NapDanhSach();
	}

	// Doc toan bo thong bao tu DB vao ListBox (cache lai de tranh truy van lap va tranh loi dau nhay trong noi dung)
	private void NapDanhSach()
	{
		try
		{
			danhSach.Clear();
			listBox_0.BeginUpdate();
			listBox_0.Items.Clear();
			DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT ID, txt, type FROM TBL_XWWL_Gg ORDER BY ID", "PublicDb");
			if (dBToDataTable != null)
			{
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					DataRow dataRow = dBToDataTable.Rows[i];
					BanGhiThongBao banGhiThongBao = new BanGhiThongBao
					{
						Id = ((dataRow["ID"] == DBNull.Value) ? 0 : Convert.ToInt32(dataRow["ID"])),
						NoiDung = (dataRow["txt"]?.ToString() ?? string.Empty),
						Loai = ((dataRow["type"] == DBNull.Value) ? 0 : Convert.ToInt32(dataRow["type"]))
					};
					danhSach.Add(banGhiThongBao);
					listBox_0.Items.Add(banGhiThongBao);
				}
				dBToDataTable.Dispose();
			}
			listBox_0.EndUpdate();
			tssTong.Text = "Tổng: " + danhSach.Count + " thông báo";
			tssTrangThai.Text = "Đã tải danh sách lúc " + DateTime.Now.ToString("HH:mm:ss");
		}
		catch (Exception ex)
		{
			listBox_0.EndUpdate();
			tssTrangThai.Text = "Lỗi tải danh sách";
			Form1.WriteLine(1, "[Thông báo game] Lỗi tải danh sách: " + ex.Message);
			MessageBox.Show("Lỗi tải danh sách thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	// Kiem tra du lieu nhap truoc khi ghi DB; tra ve false neu khong hop le
	private bool KiemTraDuLieu(out int id, out int loai, out string noiDung)
	{
		id = 0;
		loai = 0;
		noiDung = textBox_1.Text.Trim();
		if (noiDung.Length == 0)
		{
			MessageBox.Show("Nội dung thông báo không được để trống.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			textBox_1.Focus();
			return false;
		}
		if (!int.TryParse(textBox1.Text.Trim(), out id))
		{
			MessageBox.Show("ID phải là số nguyên.", "Sai dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			textBox1.Focus();
			return false;
		}
		if (!int.TryParse(textBox_0.Text.Trim(), out loai))
		{
			MessageBox.Show("Loại phải là số nguyên.", "Sai dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			textBox_0.Focus();
			return false;
		}
		return true;
	}

	private void tsbLamMoi_Click(object sender, EventArgs e)
	{
		NapDanhSach();
	}

	// Them 1 thong bao moi vao DB (dung tham so hoa de an toan voi dau nhay trong noi dung)
	private void tsbThem_Click(object sender, EventArgs e)
	{
		if (!KiemTraDuLieu(out var id, out var loai, out var noiDung))
		{
			return;
		}
		try
		{
			SqlParameter[] prams = new SqlParameter[3]
			{
				new SqlParameter("@ID", id),
				new SqlParameter("@txt", noiDung),
				new SqlParameter("@type", loai)
			};
			if (DBA.ExeSqlCommand("INSERT INTO TBL_XWWL_Gg(ID, txt, type) VALUES(@ID, @txt, @type)", prams, "PublicDb") > 0)
			{
				tssTrangThai.Text = "Đã thêm thông báo ID " + id;
				Form1.WriteLine(2, "[Thông báo game] Thêm thông báo ID " + id + " loại " + loai);
				NapDanhSach();
			}
			else
			{
				tssTrangThai.Text = "Thêm thất bại";
				MessageBox.Show("Không thêm được thông báo. Kiểm tra ID có bị trùng không.", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "[Thông báo game] Lỗi thêm: " + ex.Message);
			MessageBox.Show("Lỗi thêm thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	// Sua thong bao dang chon theo ID (chinh xac hon cach cu la sua theo noi dung)
	private void tsbSua_Click(object sender, EventArgs e)
	{
		int selectedIndex = listBox_0.SelectedIndex;
		if (selectedIndex < 0 || selectedIndex >= danhSach.Count)
		{
			MessageBox.Show("Hãy chọn thông báo cần sửa trong danh sách.", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}
		if (!KiemTraDuLieu(out var id, out var loai, out var noiDung))
		{
			return;
		}
		int idCu = danhSach[selectedIndex].Id;
		try
		{
			SqlParameter[] prams = new SqlParameter[4]
			{
				new SqlParameter("@ID", id),
				new SqlParameter("@txt", noiDung),
				new SqlParameter("@type", loai),
				new SqlParameter("@IDCu", idCu)
			};
			if (DBA.ExeSqlCommand("UPDATE TBL_XWWL_Gg SET ID = @ID, txt = @txt, type = @type WHERE ID = @IDCu", prams, "PublicDb") > 0)
			{
				tssTrangThai.Text = "Đã sửa thông báo ID " + idCu;
				Form1.WriteLine(2, "[Thông báo game] Sửa thông báo ID " + idCu + " -> ID " + id + " loại " + loai);
				NapDanhSach();
			}
			else
			{
				tssTrangThai.Text = "Sửa thất bại";
				MessageBox.Show("Không sửa được thông báo ID " + idCu + ".", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "[Thông báo game] Lỗi sửa: " + ex.Message);
			MessageBox.Show("Lỗi sửa thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	// Xoa thong bao dang chon theo ID, co xac nhan truoc khi xoa
	private void tsbXoa_Click(object sender, EventArgs e)
	{
		int selectedIndex = listBox_0.SelectedIndex;
		if (selectedIndex < 0 || selectedIndex >= danhSach.Count)
		{
			MessageBox.Show("Hãy chọn thông báo cần xóa trong danh sách.", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}
		BanGhiThongBao banGhiThongBao = danhSach[selectedIndex];
		if (MessageBox.Show("Xóa thông báo ID " + banGhiThongBao.Id + "?\r\n\r\n" + banGhiThongBao.NoiDung, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		try
		{
			SqlParameter[] prams = new SqlParameter[1]
			{
				new SqlParameter("@ID", banGhiThongBao.Id)
			};
			if (DBA.ExeSqlCommand("DELETE FROM TBL_XWWL_Gg WHERE ID = @ID", prams, "PublicDb") > 0)
			{
				tssTrangThai.Text = "Đã xóa thông báo ID " + banGhiThongBao.Id;
				Form1.WriteLine(2, "[Thông báo game] Xóa thông báo ID " + banGhiThongBao.Id);
				NapDanhSach();
			}
			else
			{
				tssTrangThai.Text = "Xóa thất bại";
				MessageBox.Show("Không xóa được thông báo ID " + banGhiThongBao.Id + ".", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "[Thông báo game] Lỗi xóa: " + ex.Message);
			MessageBox.Show("Lỗi xóa thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	// Nap lai bang thong bao tu DB vao bo nho server de thay doi co hieu luc ngay (khong can vao menu Reload)
	private void tsbApDung_Click(object sender, EventArgs e)
	{
		try
		{
			if (Form1.ReloadThongBaoTuDB())
			{
				tssTrangThai.Text = "Đã áp dụng lên server lúc " + DateTime.Now.ToString("HH:mm:ss");
				Form1.WriteLine(2, "[Thông báo game] Áp dụng dữ liệu thông báo lên server");
				MessageBox.Show("Đã nạp lại dữ liệu thông báo vào server.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
			else
			{
				tssTrangThai.Text = "Server chưa khởi động";
				MessageBox.Show("Server chưa khởi động nên chưa thể áp dụng. Hãy bật server rồi thử lại.", "Chưa áp dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "[Thông báo game] Lỗi áp dụng: " + ex.Message);
			MessageBox.Show("Lỗi áp dụng lên server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	// Do du lieu ban ghi dang chon sang cac o soan thao (doc tu cache, khong truy van lai DB)
	private void listBox_0_SelectedIndexChanged(object sender, EventArgs e)
	{
		int selectedIndex = listBox_0.SelectedIndex;
		if (selectedIndex >= 0 && selectedIndex < danhSach.Count)
		{
			BanGhiThongBao banGhiThongBao = danhSach[selectedIndex];
			textBox1.Text = banGhiThongBao.Id.ToString();
			textBox_0.Text = banGhiThongBao.Loai.ToString();
			textBox_1.Text = banGhiThongBao.NoiDung;
			tssTrangThai.Text = "Đang xem thông báo ID " + banGhiThongBao.Id;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(游戏公告));
            this.toolStripChinh = new System.Windows.Forms.ToolStrip();
            this.tsbLamMoi = new System.Windows.Forms.ToolStripButton();
            this.tsSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbThem = new System.Windows.Forms.ToolStripButton();
            this.tsbSua = new System.Windows.Forms.ToolStripButton();
            this.tsbXoa = new System.Windows.Forms.ToolStripButton();
            this.tsSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbApDung = new System.Windows.Forms.ToolStripButton();
            this.splitChinh = new System.Windows.Forms.SplitContainer();
            this.listBox_0 = new System.Windows.Forms.ListBox();
            this.label116 = new System.Windows.Forms.Label();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.textBox_1 = new System.Windows.Forms.TextBox();
            this.label118 = new System.Windows.Forms.Label();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.textBox_0 = new System.Windows.Forms.TextBox();
            this.label117 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.statusChinh = new System.Windows.Forms.StatusStrip();
            this.tssTong = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssTrangThai = new System.Windows.Forms.ToolStripStatusLabel();
            this.splitChinh.Panel1.SuspendLayout();
            this.splitChinh.Panel2.SuspendLayout();
            this.splitChinh.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            this.statusChinh.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripChinh
            // 
            this.toolStripChinh.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripChinh.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStripChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbLamMoi,
            this.tsSep1,
            this.tsbThem,
            this.tsbSua,
            this.tsbXoa,
            this.tsSep2,
            this.tsbApDung});
            this.toolStripChinh.Location = new System.Drawing.Point(0, 0);
            this.toolStripChinh.Name = "toolStripChinh";
            this.toolStripChinh.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.toolStripChinh.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.toolStripChinh.Size = new System.Drawing.Size(784, 31);
            this.toolStripChinh.TabIndex = 0;
            // 
            // tsbLamMoi
            // 
            this.tsbLamMoi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLamMoi.Name = "tsbLamMoi";
            this.tsbLamMoi.Size = new System.Drawing.Size(66, 24);
            this.tsbLamMoi.Text = "Làm mới";
            this.tsbLamMoi.ToolTipText = "Tải lại danh sách thông báo từ cơ sở dữ liệu";
            this.tsbLamMoi.Click += new System.EventHandler(this.tsbLamMoi_Click);
            // 
            // tsSep1
            // 
            this.tsSep1.Name = "tsSep1";
            this.tsSep1.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbThem
            // 
            this.tsbThem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbThem.Name = "tsbThem";
            this.tsbThem.Size = new System.Drawing.Size(52, 24);
            this.tsbThem.Text = "Thêm";
            this.tsbThem.ToolTipText = "Thêm thông báo mới theo nội dung đang soạn";
            this.tsbThem.Click += new System.EventHandler(this.tsbThem_Click);
            // 
            // tsbSua
            // 
            this.tsbSua.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSua.Name = "tsbSua";
            this.tsbSua.Size = new System.Drawing.Size(40, 24);
            this.tsbSua.Text = "Sửa";
            this.tsbSua.ToolTipText = "Lưu thay đổi cho thông báo đang chọn";
            this.tsbSua.Click += new System.EventHandler(this.tsbSua_Click);
            // 
            // tsbXoa
            // 
            this.tsbXoa.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbXoa.ForeColor = System.Drawing.Color.Firebrick;
            this.tsbXoa.Name = "tsbXoa";
            this.tsbXoa.Size = new System.Drawing.Size(42, 24);
            this.tsbXoa.Text = "Xóa";
            this.tsbXoa.ToolTipText = "Xóa thông báo đang chọn (có xác nhận)";
            this.tsbXoa.Click += new System.EventHandler(this.tsbXoa_Click);
            // 
            // tsSep2
            // 
            this.tsSep2.Name = "tsSep2";
            this.tsSep2.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbApDung
            // 
            this.tsbApDung.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbApDung.ForeColor = System.Drawing.Color.FromArgb(0, 90, 158);
            this.tsbApDung.Name = "tsbApDung";
            this.tsbApDung.Size = new System.Drawing.Size(120, 24);
            this.tsbApDung.Text = "Áp dụng lên server";
            this.tsbApDung.ToolTipText = "Nạp lại dữ liệu thông báo vào bộ nhớ server để có hiệu lực ngay";
            this.tsbApDung.Click += new System.EventHandler(this.tsbApDung_Click);
            // 
            // splitChinh
            // 
            this.splitChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitChinh.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitChinh.Location = new System.Drawing.Point(0, 31);
            this.splitChinh.Name = "splitChinh";
            this.splitChinh.Panel1.Controls.Add(this.listBox_0);
            this.splitChinh.Panel1.Controls.Add(this.label116);
            this.splitChinh.Panel1.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            this.splitChinh.Panel2.Controls.Add(this.grpChiTiet);
            this.splitChinh.Panel2.Padding = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.splitChinh.Size = new System.Drawing.Size(784, 349);
            this.splitChinh.SplitterDistance = 300;
            this.splitChinh.TabIndex = 1;
            // 
            // label116
            // 
            this.label116.Dock = System.Windows.Forms.DockStyle.Top;
            this.label116.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label116.Location = new System.Drawing.Point(8, 6);
            this.label116.Name = "label116";
            this.label116.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.label116.Size = new System.Drawing.Size(288, 22);
            this.label116.TabIndex = 0;
            this.label116.Text = "Danh sách thông báo";
            // 
            // listBox_0
            // 
            this.listBox_0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBox_0.Font = new System.Drawing.Font("Consolas", 9F);
            this.listBox_0.FormattingEnabled = true;
            this.listBox_0.IntegralHeight = false;
            this.listBox_0.ItemHeight = 15;
            this.listBox_0.Location = new System.Drawing.Point(8, 28);
            this.listBox_0.Name = "listBox_0";
            this.listBox_0.Size = new System.Drawing.Size(288, 315);
            this.listBox_0.TabIndex = 1;
            this.listBox_0.SelectedIndexChanged += new System.EventHandler(this.listBox_0_SelectedIndexChanged);
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.textBox_1);
            this.grpChiTiet.Controls.Add(this.label118);
            this.grpChiTiet.Controls.Add(this.lblGoiY);
            this.grpChiTiet.Controls.Add(this.textBox_0);
            this.grpChiTiet.Controls.Add(this.label117);
            this.grpChiTiet.Controls.Add(this.textBox1);
            this.grpChiTiet.Controls.Add(this.label1);
            this.grpChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpChiTiet.Location = new System.Drawing.Point(4, 6);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
            this.grpChiTiet.Size = new System.Drawing.Size(468, 337);
            this.grpChiTiet.TabIndex = 0;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết thông báo";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(48, 29);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(70, 23);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "0";
            // 
            // label117
            // 
            this.label117.AutoSize = true;
            this.label117.Location = new System.Drawing.Point(140, 32);
            this.label117.Name = "label117";
            this.label117.Size = new System.Drawing.Size(31, 15);
            this.label117.TabIndex = 2;
            this.label117.Text = "Loại";
            // 
            // textBox_0
            // 
            this.textBox_0.Location = new System.Drawing.Point(178, 29);
            this.textBox_0.Name = "textBox_0";
            this.textBox_0.Size = new System.Drawing.Size(70, 23);
            this.textBox_0.TabIndex = 3;
            this.textBox_0.Text = "0";
            // 
            // lblGoiY
            // 
            this.lblGoiY.AutoSize = true;
            this.lblGoiY.ForeColor = System.Drawing.Color.Gray;
            this.lblGoiY.Location = new System.Drawing.Point(258, 32);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Size = new System.Drawing.Size(200, 15);
            this.lblGoiY.TabIndex = 4;
            this.lblGoiY.Text = "Loại quyết định kiểu hiển thị trong game";
            // 
            // label118
            // 
            this.label118.AutoSize = true;
            this.label118.Location = new System.Drawing.Point(14, 64);
            this.label118.Name = "label118";
            this.label118.Size = new System.Drawing.Size(120, 15);
            this.label118.TabIndex = 5;
            this.label118.Text = "Nội dung thông báo";
            // 
            // textBox_1
            // 
            this.textBox_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.textBox_1.Location = new System.Drawing.Point(14, 84);
            this.textBox_1.Multiline = true;
            this.textBox_1.Name = "textBox_1";
            this.textBox_1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox_1.Size = new System.Drawing.Size(440, 240);
            this.textBox_1.TabIndex = 6;
            // 
            // statusChinh
            // 
            this.statusChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tssTong,
            this.tssTrangThai});
            this.statusChinh.Location = new System.Drawing.Point(0, 380);
            this.statusChinh.Name = "statusChinh";
            this.statusChinh.Size = new System.Drawing.Size(784, 22);
            this.statusChinh.TabIndex = 2;
            // 
            // tssTong
            // 
            this.tssTong.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.tssTong.Name = "tssTong";
            this.tssTong.Size = new System.Drawing.Size(130, 17);
            this.tssTong.Text = "Tổng: 0 thông báo";
            // 
            // tssTrangThai
            // 
            this.tssTrangThai.Name = "tssTrangThai";
            this.tssTrangThai.Spring = true;
            this.tssTrangThai.Text = "Sẵn sàng";
            this.tssTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // 游戏公告
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 243, 248);
            this.ClientSize = new System.Drawing.Size(784, 402);
            this.Controls.Add(this.splitChinh);
            this.Controls.Add(this.statusChinh);
            this.Controls.Add(this.toolStripChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(660, 380);
            this.Name = "游戏公告";
            this.Text = "Thông báo game";
            this.splitChinh.Panel1.ResumeLayout(false);
            this.splitChinh.Panel2.ResumeLayout(false);
            this.splitChinh.ResumeLayout(false);
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            this.statusChinh.ResumeLayout(false);
            this.statusChinh.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}
