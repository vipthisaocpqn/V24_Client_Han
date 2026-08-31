using System;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Windows.Forms;
using RxjhServer.DbClss;
using RxjhServer.Network;

namespace RxjhServer;

public class BinIP : Form
{
	private IContainer components;

	private Button button1;

	private ContextMenuStrip contextMenuStrip1;

	private ToolStripMenuItem 删除ToolStripMenuItem;

	private GroupBox groupBox1;

	private ListView listView2;

	private ColumnHeader columnHeader1;

	private GroupBox groupBox2;

	private ListView listView1;

	private ColumnHeader columnHeader2;

	private GroupBox groupBox3;

	private Label label2;

	private NumericUpDown numericUpDown1;

	private Label label1;

	private GroupBox groupBox4;

	private CheckBox checkBox1;

	private CheckBox checkBox3;

	private CheckBox checkBox2;

	private GroupBox groupBox5;

	private ContextMenuStrip contextMenuStrip2;

	private ToolStripMenuItem toolStripMenuItem1;

	private ToolStripMenuItem toolStripMenuItem2;

	private ColumnHeader columnHeader3;

	private ColumnHeader columnHeader4;

	private Label label5;

	private NumericUpDown numericUpDown3;

	private CheckBox checkBox6;

	private Label label7;

	private NumericUpDown numericUpDown4;

	private Label label8;

	private Label label9;

	private NumericUpDown numericUpDown5;

	private Label label10;

	private Label label6;

	private System.Windows.Forms.Timer timerLamMoi;

	private CheckBox chkAutoRefresh;

	private StatusStrip statusChinh;

	private ToolStripStatusLabel tssKetNoi;

	private ToolStripStatusLabel tssLocIp;

	public BinIP()
	{
		InitializeComponent();
	}

	// Timer tu dong lam moi danh sach ket noi de GM thay realtime (co the tat bang checkbox)
	private void timerLamMoi_Tick(object sender, EventArgs e)
	{
		bind2();
	}

	// Dem so ket noi theo IP de to mau canh bao (>=3 cam, >=5 do)
	private int DemKetNoiTheoIp(string ip)
	{
		int soLuong = 0;
		foreach (NetState netState in World.list.Values)
		{
			if (netState.ToString() == ip)
			{
				soLuong++;
			}
		}
		return soLuong;
	}

	// To mau hang theo muc do nguy hiem cua IP (so ket noi cung luc tu 1 IP)
	private void ToMauCanhBao(ListViewItem item, string ip)
	{
		int soKetNoi = DemKetNoiTheoIp(ip);
		item.SubItems.Add(soKetNoi.ToString());
		if (soKetNoi >= 5)
		{
			item.BackColor = Color.MistyRose;
			item.ForeColor = Color.Firebrick;
		}
		else if (soKetNoi >= 3)
		{
			item.BackColor = Color.LemonChiffon;
			item.ForeColor = Color.FromArgb(156, 101, 0);
		}
		else
		{
			item.BackColor = Color.White;
			item.ForeColor = Color.Black;
		}
	}


	private void button1_Click(object sender, EventArgs e)
	{
		World.ChanIP = checkBox1.Checked;
		World.SoKetNoiToiDaCuaCongDangNhapGame = (int)numericUpDown1.Value;
		World.ThoiGianKetNoiToiDaCuaCongDangNhapGame = (int)numericUpDown3.Value;
		World.NgatKetNoi = checkBox2.Checked;
		World.ThemVaoDanhSachLoc = checkBox3.Checked;
		World.BatKetNoiNhanh = checkBox6.Checked;
		World.SoLanGioiHanKetNoiNhanh = (int)numericUpDown4.Value;
		World.ThoiGianGioiHanKetNoiNhanh = (int)numericUpDown5.Value;
		Config.IniWriteValue("GameServer", "开启快速连接", checkBox1.Checked.ToString());
		Config.IniWriteValue("GameServer", "快速连接限制次数", numericUpDown1.Value.ToString());
		Config.IniWriteValue("GameServer", "快速连接限制时间", numericUpDown3.Value.ToString());
		Config.IniWriteValue("GameServer", "封IP", checkBox1.Checked.ToString());
		Config.IniWriteValue("GameServer", "断开连接", checkBox2.Checked.ToString());
		Config.IniWriteValue("GameServer", "加入过滤列表", checkBox3.Checked.ToString());
		Config.IniWriteValue("GameServer", "游戏登陆端口最大连接数", numericUpDown1.Value.ToString());
		Config.IniWriteValue("GameServer", "游戏登陆端口最大连接时间数", numericUpDown3.Value.ToString());
		Config.IniWriteValue("GameServer", "开启快速连接", checkBox6.Checked.ToString());
		Config.IniWriteValue("GameServer", "快速连接限制次数", numericUpDown4.Value.ToString());
		Config.IniWriteValue("GameServer", "快速连接限制时间", numericUpDown5.Value.ToString());
		Close();
	}

	private void BinIP_Load(object sender, EventArgs e)
	{
		bind();
		bind2();
		bind3();
		chkAutoRefresh.Checked = true;
	}

	public void bind3()
	{
		checkBox1.Checked = World.ChanIP;
		numericUpDown1.Value = World.SoKetNoiToiDaCuaCongDangNhapGame;
		numericUpDown3.Value = World.ThoiGianKetNoiToiDaCuaCongDangNhapGame;
		checkBox2.Checked = World.NgatKetNoi;
		checkBox3.Checked = World.ThemVaoDanhSachLoc;
		checkBox6.Checked = World.BatKetNoiNhanh;
		numericUpDown4.Value = World.SoLanGioiHanKetNoiNhanh;
		numericUpDown5.Value = World.ThoiGianGioiHanKetNoiNhanh;
	}

	public void bind()
	{
		listView1.Items.Clear();
		foreach (IPAddress bip in World.BipList)
		{
			listView1.Items.Insert(listView1.Items.Count, new ListViewItem(new string[1] { bip.ToString() }));
		}
	}

	public void bind2()
	{
		try
		{
			listView2.BeginUpdate();
			listView2.Items.Clear();
			foreach (NetState value in World.list.Values)
			{
				string ipText = value.ToString();
				ListViewItem listViewItem = new ListViewItem(new string[2]
				{
					value.WorldId.ToString(),
					ipText
				});
				ToMauCanhBao(listViewItem, ipText);
				listView2.Items.Add(listViewItem);
			}
			tssKetNoi.Text = "Đang online: " + listView2.Items.Count + " kết nối";
		}
		finally
		{
			listView2.EndUpdate();
		}
	}
// Xoa IP duoc chon khoi danh sach loc

	private void XoaToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (listView1.SelectedItems.Count > 0)
		{
			int daXoa = 0;
			for (int i = 0; i < listView1.SelectedItems.Count; i++)
			{
				string ipString = listView1.SelectedItems[i].SubItems[0].Text;
				if (IPAddress.TryParse(ipString, out var ip))
				{
					World.BipList.Remove(ip);
					daXoa++;
					Form1.WriteLine(2, "[BinIP] Xóa IP khỏi danh sách lọc: " + ipString);
				}
				else
				{
					Form1.WriteLine(1, "[BinIP] Xóa IP thất bại (IP không hợp lệ): " + ipString);
				}
			}
			tssLocIp.Text = "Đã xóa " + daXoa + " IP khỏi danh sách lọc";
			bind();
		}
	}

	private void toolStripMenuItem1_Click(object sender, EventArgs e)
	{
		if (listView2.SelectedItems.Count <= 0)
		{
			return;
		}
		int daNgat = 0;
		for (int i = 0; i < listView2.SelectedItems.Count; i++)
		{
			string s = listView2.SelectedItems[i].SubItems[0].Text;
			if (int.TryParse(s, out var worldId) && World.list.TryGetValue(worldId, out var value))
			{
				Form1.WriteLine(2, "[BinIP] Ngắt kết nối WorldId=" + worldId + " IP=" + value.ToString());
				value.Dispose();
				daNgat++;
			}
		}
		tssKetNoi.Text = "Đã ngắt " + daNgat + " kết nối";
		bind2();
	}

	private void toolStripMenuItem2_Click(object sender, EventArgs e)
	{
		if (listView2.SelectedItems.Count <= 0)
		{
			return;
		}
		int daKhoa = 0;
		for (int i = 0; i < listView2.SelectedItems.Count; i++)
		{
			string s = listView2.SelectedItems[i].SubItems[0].Text;
			string binip = listView2.SelectedItems[i].SubItems[1].Text;
			if (int.TryParse(s, out var worldId) && World.list.TryGetValue(worldId, out var value))
			{
				RxjhClass.AddBinIp(binip);
				Form1.WriteLine(2, "[BinIP] Khóa IP " + binip + " (WorldId=" + worldId + ") và ngắt kết nối");
				value.Dispose();
				daKhoa++;
			}
		}
		tssLocIp.Text = "Đã thêm " + daKhoa + " IP vào danh sách khóa";
		bind2();
		bind();
	}

	// Bat/tat timer lam moi danh sach ket noi
	private void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
	{
		timerLamMoi.Enabled = chkAutoRefresh.Checked;
		if (timerLamMoi.Enabled)
		{
			Form1.WriteLine(2, "[BinIP] Bật tự động làm mới danh sách kết nối (5 giây/lần)");
		}
		else
		{
			Form1.WriteLine(2, "[BinIP] Tắt tự động làm mới");
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BinIP));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.删除ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.listView2 = new System.Windows.Forms.ListView();
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDown3 = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.numericUpDown4 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown5 = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.timerLamMoi = new System.Windows.Forms.Timer(this.components);
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.statusChinh = new System.Windows.Forms.StatusStrip();
            this.tssKetNoi = new System.Windows.Forms.ToolStripStatusLabel();
            this.tssLocIp = new System.Windows.Forms.ToolStripStatusLabel();
            this.contextMenuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.contextMenuStrip2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).BeginInit();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown5)).BeginInit();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.删除ToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(101, 26);
            // 
            // 删除ToolStripMenuItem
            // 
            this.删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
            this.删除ToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
            this.删除ToolStripMenuItem.Text = "Xóa";
            this.删除ToolStripMenuItem.Click += new System.EventHandler(this.XoaToolStripMenuItem_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(79, 248);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "Xác nhận";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listView2);
            this.groupBox1.Location = new System.Drawing.Point(8, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(151, 280);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Kết nối hiện tại";
            // 
            // listView2
            // 
            this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader3,
            this.columnHeader1,
            this.columnHeader4});
            this.listView2.ContextMenuStrip = this.contextMenuStrip2;
            this.listView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView2.FullRowSelect = true;
            this.listView2.GridLines = true;
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(3, 17);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(195, 260);
            this.listView2.TabIndex = 4;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "ID";
            this.columnHeader3.Width = 35;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "IP";
            this.columnHeader1.Width = 110;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Số";
            this.columnHeader4.Width = 40;
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.toolStripMenuItem2});
            this.contextMenuStrip2.Name = "contextMenuStrip1";
            this.contextMenuStrip2.Size = new System.Drawing.Size(125, 48);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem1.Text = "Ngắt kết nối";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(124, 22);
            this.toolStripMenuItem2.Text = "Khóa IP người chơi";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.listView1);
            this.groupBox2.Location = new System.Drawing.Point(165, 9);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(156, 280);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh sách lọc";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader2});
            this.listView1.ContextMenuStrip = this.contextMenuStrip1;
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(3, 17);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(150, 260);
            this.listView1.TabIndex = 5;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "IP";
            this.columnHeader2.Width = 150;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.numericUpDown3);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.groupBox5);
            this.groupBox3.Controls.Add(this.groupBox4);
            this.groupBox3.Controls.Add(this.checkBox1);
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.numericUpDown1);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Location = new System.Drawing.Point(327, 9);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(162, 280);
            this.groupBox3.TabIndex = 8;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Bảo vệ tấn công";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(137, 65);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(17, 12);
            this.label5.TabIndex = 18;
            this.label5.Text = "giây";
            // 
            // numericUpDown3
            // 
            this.numericUpDown3.Location = new System.Drawing.Point(65, 61);
            this.numericUpDown3.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.numericUpDown3.Name = "numericUpDown3";
            this.numericUpDown3.Size = new System.Drawing.Size(60, 21);
            this.numericUpDown3.TabIndex = 17;
            this.numericUpDown3.Value = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 65);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 16;
            this.label6.Text = "Thời gian kết nối";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.checkBox6);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.numericUpDown4);
            this.groupBox5.Controls.Add(this.numericUpDown5);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Location = new System.Drawing.Point(6, 152);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(150, 90);
            this.groupBox5.TabIndex = 15;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Bảo vệ tấn công mới";
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(6, 20);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(108, 16);
            this.checkBox6.TabIndex = 9;
            this.checkBox6.Text = "Bật bảo vệ mới";
            this.checkBox6.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1, 44);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 12);
            this.label7.TabIndex = 10;
            this.label7.Text = "Giới hạn kết nối";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(118, 67);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(17, 12);
            this.label10.TabIndex = 19;
            this.label10.Text = "giây";
            // 
            // numericUpDown4
            // 
            this.numericUpDown4.Location = new System.Drawing.Point(55, 38);
            this.numericUpDown4.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericUpDown4.Name = "numericUpDown4";
            this.numericUpDown4.Size = new System.Drawing.Size(38, 21);
            this.numericUpDown4.TabIndex = 11;
            this.numericUpDown4.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // numericUpDown5
            // 
            this.numericUpDown5.Location = new System.Drawing.Point(54, 62);
            this.numericUpDown5.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.numericUpDown5.Name = "numericUpDown5";
            this.numericUpDown5.Size = new System.Drawing.Size(60, 21);
            this.numericUpDown5.TabIndex = 18;
            this.numericUpDown5.Value = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(97, 42);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(47, 12);
            this.label8.TabIndex = 12;
            this.label8.Text = "Kết nối/IP";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1, 67);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 12);
            this.label9.TabIndex = 17;
            this.label9.Text = "Thời gian kết nối";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.checkBox3);
            this.groupBox4.Controls.Add(this.checkBox2);
            this.groupBox4.Location = new System.Drawing.Point(6, 85);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(150, 61);
            this.groupBox4.TabIndex = 7;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Thao tác chống tấn công";
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(13, 33);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(96, 16);
            this.checkBox3.TabIndex = 13;
            this.checkBox3.Text = "Thêm vào danh sách lọc";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(14, 14);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(72, 16);
            this.checkBox2.TabIndex = 12;
            this.checkBox2.Text = "Ngắt kết nối";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(11, 17);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(96, 16);
            this.checkBox1.TabIndex = 6;
            this.checkBox1.Text = "Bật bảo vệ tấn công";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(109, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "Kết nối/IP";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(65, 37);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(38, 21);
            this.numericUpDown1.TabIndex = 1;
            this.numericUpDown1.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "Giới hạn kết nối";
            // 
            // timerLamMoi
            // 
            this.timerLamMoi.Interval = 5000;
            this.timerLamMoi.Tick += new System.EventHandler(this.timerLamMoi_Tick);
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Checked = true;
            this.chkAutoRefresh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoRefresh.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.chkAutoRefresh.Location = new System.Drawing.Point(3, 300);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(195, 16);
            this.chkAutoRefresh.TabIndex = 5;
            this.chkAutoRefresh.Text = "Tự động làm mới (5 giây)";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            this.chkAutoRefresh.CheckedChanged += new System.EventHandler(this.chkAutoRefresh_CheckedChanged);
            // 
            // statusChinh
            // 
            this.statusChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tssKetNoi,
            this.tssLocIp});
            this.statusChinh.Location = new System.Drawing.Point(0, 312);
            this.statusChinh.Name = "statusChinh";
            this.statusChinh.Size = new System.Drawing.Size(487, 22);
            this.statusChinh.TabIndex = 3;
            // 
            // tssKetNoi
            // 
            this.tssKetNoi.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.tssKetNoi.Name = "tssKetNoi";
            this.tssKetNoi.Size = new System.Drawing.Size(100, 17);
            this.tssKetNoi.Text = "Đang online: 0 kết nối";
            // 
            // tssLocIp
            // 
            this.tssLocIp.Name = "tssLocIp";
            this.tssLocIp.Size = new System.Drawing.Size(120, 17);
            this.tssLocIp.Text = "Sẵn sàng";
            // 
            // BinIP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 334);
            this.Controls.Add(this.statusChinh);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "BinIP";
            this.Text = "Cài đặt chống CC";
            this.Load += new System.EventHandler(this.BinIP_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.contextMenuStrip2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown5)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.statusChinh.ResumeLayout(false);
            this.statusChinh.PerformLayout();
            this.ResumeLayout(false);

	}
}
