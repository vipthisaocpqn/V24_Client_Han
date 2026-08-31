using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RxjhServer;

public class FormUser组队 : Form
{
	private IContainer components;

	private ListView listView1;

	private ColumnHeader columnHeader5;

	private ColumnHeader columnHeader1;

	private SplitContainer splitContainer1;

	private ListView listView2;

	private ColumnHeader columnHeader2;

	private ColumnHeader columnHeader3;

	private ColumnHeader columnHeader4;

	private ColumnHeader columnHeader6;

	private ColumnHeader columnHeader9;

	private ColumnHeader columnHeader7;

	private ColumnHeader columnHeader8;

	private ColumnHeader columnHeader10;

	private ColumnHeader columnHeader11;

	private ColumnHeader columnHeader12;

	private ColumnHeader columnHeader14;

	private ColumnHeader columnHeader13;

	private ColumnHeader columnHeader15;

	private ColumnHeader columnHeader16;

	private ColumnHeader columnHeader17;

	private ColumnHeader columnHeader18;

	private ColumnHeader columnHeader19;

	private ColumnHeader columnHeader20;

	private ColumnHeader columnHeader21;

	private ContextMenuStrip contextMenuStrip1;

	private ToolStripMenuItem 刷新队伍ToolStripMenuItem;

	private ToolStripMenuItem 踢出人物;

	public FormUser组队()
	{
		InitializeComponent();
	}
// Load form

	private void FormUserNhom_Load(object sender, EventArgs e)
	{
		foreach (组队Class value in World.W组队.Values)
		{
			string[] array = new string[3];
			try
			{
				array[0] = value.组队id.ToString();
				array[1] = value.组队列表.Count.ToString();
				array[2] = value.队长;
				listView1.Items.Insert(listView1.Items.Count, new ListViewItem(array));
			}
			catch (Exception exLog) { Form1.WriteLine(6, "[FormUser组队.FormUserNhom_Load] " + exLog.Message); }
		}
	}

	private void listView1_Click(object sender, EventArgs e)
	{
		if (listView1.SelectedItems.Count <= 0 || !World.W组队.TryGetValue(int.Parse(listView1.SelectedItems[0].SubItems[0].Text), out var value))
		{
			return;
		}
		listView2.Items.Clear();
		foreach (Players value2 in value.组队列表.Values)
		{
			string[] array = new string[18];
			try
			{
				string[] array2 = array;
				string text = (array2[0] = value2.ID_ToanServerCuaNhanVat.ToString());
				array[1] = value2.Userid;
				array[2] = value2.UserName;
				string[] array3 = array;
				string text2 = (array3[3] = value2.Player_Level.ToString());
				string[] array4 = array;
				string text3 = (array4[4] = value2.HP_NhanVat.ToString());
				if (value2.Client != null)
				{
					array[5] = value2.Client.ToString();
				}
				string[] array5 = array;
				string text4 = (array5[6] = value2.NhanVatToaDo_BanDo.ToString());
				array[7] = value2.NhanVatToaDo_X.ToString();
				array[8] = value2.NhanVatToaDo_Y.ToString();
				string[] array6 = array;
				string text5 = (array6[9] = value2.FLD_NhanVatCoBan_TanCong.ToString());
				array[10] = value2.FLD_ThemPhanTram_TanCong.ToString();
				string[] array7 = array;
				string text6 = (array7[11] = value2.FLD_NhanVatCoBan_PhongThu.ToString());
				array[12] = value2.FLD_ThemPhanTram_PhongThu.ToString();
				string[] array8 = array;
				string text7 = (array8[13] = value2.FLD_TrangBi_Them_KhiCong.ToString());
				array[14] = ((!value2.Client.假人) ? "Không" : "Có");
				string[] array9 = array;
				string text8 = (array9[15] = value2.FLD_TrangBi_Them_VuKhi_CuongHoa.ToString());
				string[] array10 = array;
				string text9 = (array10[16] = value2.FLD_TrangBi_Them_Giap_CuongHoa.ToString());
				array[17] = ((!value2.Client.云挂机) ? "Không" : "Có");
			}
			catch
			{
				array[0] = value2.ID_ToanServerCuaNhanVat.ToString();
				array[1] = value2.Userid;
				array[2] = value2.UserName;
				string[] array11 = array;
				string text10 = (array11[3] = value2.Player_Level.ToString());
			}
			listView2.Items.Insert(listView2.Items.Count, new ListViewItem(array));
		}
	}
// Da nguoi choi khoi nhom va thong bao

	private void DaKhoiDoi(object sender, EventArgs e)
	{
		if (MessageBox.Show("Xac nhan da khoi doi?..", "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK && listView1.SelectedItems.Count > 0 && listView2.SelectedItems.Count > 0)
		{
			string s = listView1.SelectedItems[0].SubItems[0].Text;
			string s2 = listView2.SelectedItems[0].SubItems[0].Text;
			Players players = World.检查玩家世界ID(int.Parse(s2));
			if (World.W组队.TryGetValue(int.Parse(s), out var value))
			{
				value.退出(players, 0);
			}
			Form1.WriteLine(2, "ID doi: [" + int.Parse(s) + "] Nhan vat: (" + players.UserName + ") da bi da.");
		}
	}

	private void InitializeComponent()
	{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUser组队));
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader21 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.listView2 = new System.Windows.Forms.ListView();
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader18 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader19 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader20 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.踢出人物 = new System.Windows.Forms.ToolStripMenuItem();
            this.刷新队伍ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader1,
            this.columnHeader21});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(0, 0);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(550, 168);
            this.listView1.TabIndex = 9;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.Click += new System.EventHandler(this.listView1_Click);
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "ID tổ đội";
            this.columnHeader5.Width = 71;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Số thành viên";
            this.columnHeader1.Width = 90;
            // 
            // columnHeader21
            // 
            this.columnHeader21.Text = "Trưởng nhóm";
            this.columnHeader21.Width = 90;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.listView1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.listView2);
            this.splitContainer1.Size = new System.Drawing.Size(550, 372);
            this.splitContainer1.SplitterDistance = 168;
            this.splitContainer1.TabIndex = 10;
            // 
            // listView2
            // 
            this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader6,
            this.columnHeader9,
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader12,
            this.columnHeader14,
            this.columnHeader13,
            this.columnHeader15,
            this.columnHeader16,
            this.columnHeader17,
            this.columnHeader18,
            this.columnHeader19,
            this.columnHeader20});
            this.listView2.ContextMenuStrip = this.contextMenuStrip1;
            this.listView2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView2.ForeColor = System.Drawing.SystemColors.WindowText;
            this.listView2.FullRowSelect = true;
            this.listView2.GridLines = true;
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(0, 0);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(550, 200);
            this.listView2.TabIndex = 2;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "STT";
            this.columnHeader2.Width = 36;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "ID";
            this.columnHeader3.Width = 66;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Tên NV";
            this.columnHeader4.Width = 98;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Cấp";
            this.columnHeader6.Width = 38;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "HP";
            this.columnHeader9.Width = 47;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "IP";
            this.columnHeader7.Width = 113;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Bản đồ";
            this.columnHeader8.Width = 42;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "X";
            this.columnHeader10.Width = 61;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Y";
            this.columnHeader11.Width = 61;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Công";
            this.columnHeader12.Width = 36;
            // 
            // columnHeader14
            // 
            this.columnHeader14.Text = "Công+";
            this.columnHeader14.Width = 41;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Thủ";
            this.columnHeader13.Width = 37;
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "Thủ+";
            this.columnHeader15.Width = 39;
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "Khí";
            this.columnHeader16.Width = 39;
            // 
            // columnHeader17
            // 
            this.columnHeader17.Text = "NV giả";
            this.columnHeader17.Width = 39;
            // 
            // columnHeader18
            // 
            this.columnHeader18.Text = "VK công";
            this.columnHeader18.Width = 39;
            // 
            // columnHeader19
            // 
            this.columnHeader19.Text = "VK thủ";
            this.columnHeader19.Width = 37;
            // 
            // columnHeader20
            // 
            this.columnHeader20.Text = "Cloud";
            this.columnHeader20.Width = 59;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.踢出人物,
            this.刷新队伍ToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(125, 48);
            // 
            // 踢出人物
            // 
            this.踢出人物.Name = "踢出人物";
            this.踢出人物.Size = new System.Drawing.Size(124, 22);
            this.踢出人物.Text = "Đá khỏi đội";
            this.踢出人物.Click += new System.EventHandler(this.DaKhoiDoi);
            // 
            // 刷新队伍ToolStripMenuItem
            // 
            this.刷新队伍ToolStripMenuItem.Name = "刷新队伍ToolStripMenuItem";
            this.刷新队伍ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.刷新队伍ToolStripMenuItem.Text = "Làm mới đội";
            this.刷新队伍ToolStripMenuItem.Click += new System.EventHandler(this.LamMoiDoiToolStripMenuItem_Click);
            // 
            // FormUser组队
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 372);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormUser组队";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý tổ đội";
            this.Load += new System.EventHandler(this.FormUserNhom_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

	}
// Lam moi danh sach cac nhom dang hoat dong

	private void LamMoiDoiToolStripMenuItem_Click(object sender, EventArgs e)
	{
		listView1.Items.Clear();
		listView2.Items.Clear();
		FormUserNhom_Load(this, null);
	}
}
