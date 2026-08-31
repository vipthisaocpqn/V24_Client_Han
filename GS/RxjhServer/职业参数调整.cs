using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer;

public class 职业参数调整 : Form
{
	private IContainer components = null;

	private Button button1;

	private ListView listView2;

	private ColumnHeader columnHeader11;

	private ColumnHeader columnHeader12;

	private ColumnHeader columnHeader13;

	private ColumnHeader columnHeader14;

	private TextBox textBox1;

	private Label label1;

	private Label label2;

	private TextBox textBox2;

	private Label label3;

	private TextBox textBox3;

	private ToolTip toolTip1;

	private ColumnHeader columnHeader1;

	private ColumnHeader columnHeader2;

	private TextBox textBox4;

	private Label label5;

	private ComboBox comboBox1;

	private Label label20;

	private ColumnHeader columnHeader3;

	private TextBox textBox5;

	private TextBox textBox6;

	private Label label6;

	private Label label7;

	private Label label4;

	public 职业参数调整()
	{
		InitializeComponent();
	}

	// Load form sua tham so nghe
	private void SuaThamSoNghe_Load(object sender, EventArgs e)
	{
		comboBox1.SelectedIndex = 0;
	}

	// Tra ve ten nghe theo ma nghe
	private string LayTenNghe(int 类型)
	{
		string result = "Nghề sai";
		switch (类型)
		{
		case 1:
			result = "Đao Khách";
			break;
		case 2:
			result = "Kiếm Khách";
			break;
		case 3:
			result = "Thương Khách";
			break;
		case 4:
			result = "Cung Thủ";
			break;
		case 5:
			result = "Đại Phu";
			break;
		case 6:
			result = "Thích Khách";
			break;
		case 7:
			result = "Cầm Sư";
			break;
		case 8:
			result = "Quyền Sư";
			break;
		case 9:
			result = "Hàn Bảo Quân";
			break;
		case 10:
			result = "Đàm Hoa Liên";
			break;
		case 11:
			result = "Mai Liễu Chân";
			break;
		case 12:
			result = "Tử Hào";
			break;
		case 13:
			result = "Thần Nữ";
			break;
		}
		return result;
	}

	// Tra ve so lan chuyen sinh theo ten
	private string LaySoChuyenSinh(int 类型)
	{
		string result = "Chưa chuyển nghề";
		switch (类型)
		{
		case 1:
			result = "Nhất chuyển";
			break;
		case 2:
			result = "Nhị chuyển";
			break;
		case 3:
			result = "Tam chuyển";
			break;
		case 4:
			result = "Tứ chuyển";
			break;
		case 5:
			result = "Ngũ chuyển";
			break;
		case 6:
			result = "Lục chuyển";
			break;
		case 7:
			result = "Thất chuyển";
			break;
		case 8:
			result = "Bát chuyển";
			break;
		case 9:
			result = "Cửu chuyển";
			break;
		case 10:
			result = "Thập chuyển";
			break;
		case 11:
			result = "Thập nhất chuyển";
			break;
		}
		return result;
	}

	public void TaiLaiDuLieu(int JOB)
	{
		JOB++;
		listView2.Items.Clear();
		string sqlCommand = string.Format("SELECT * FxOM TBL_XWWL_LayTenNghe参数 where FLD_LayTenNghe=" + JOB);
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
		for (int i = 0; i < dBToDataTable.Rows.Count; i++)
		{
			ListViewItem listViewItem = new ListViewItem();
			listViewItem.SubItems.Clear();
			listViewItem.SubItems[0].Text = dBToDataTable.Rows[i]["ID"].ToString();
			string text = LaySoChuyenSinh(int.Parse(dBToDataTable.Rows[i]["FLD_几转"].ToString()));
			listViewItem.SubItems.Add(text);
			listViewItem.SubItems.Add(dBToDataTable.Rows[i]["物理对怪伤害"].ToString());
			listViewItem.SubItems.Add(dBToDataTable.Rows[i]["物理对人伤害"].ToString());
			listViewItem.SubItems.Add(dBToDataTable.Rows[i]["技能对怪伤害"].ToString());
			listViewItem.SubItems.Add(dBToDataTable.Rows[i]["技能对人伤害"].ToString());
			string text2 = LayTenNghe(int.Parse(dBToDataTable.Rows[i]["FLD_LayTenNghe"].ToString()));
			listViewItem.SubItems.Add(text2);
			listView2.Items.Add(listViewItem);
		}
		dBToDataTable.Dispose();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		try
		{
			int num = 0;
			switch (textBox6.Text)
			{
			case "Đao Khách":
				num = 1;
				break;
			case "Kiếm Khách":
				num = 2;
				break;
			case "Thương Khách":
				num = 3;
				break;
			case "Cung Thủ":
				num = 4;
				break;
			case "Đại Phu":
				num = 5;
				break;
			case "Thích Khách":
				num = 6;
				break;
			case "Cầm Sư":
				num = 7;
				break;
			case "Quyền Sư":
				num = 8;
				break;
			case "Hàn Bảo Quân":
				num = 9;
				break;
			case "Đàm Hoa Liên":
				num = 10;
				break;
			case "Mai Liễu Chân":
				num = 11;
				break;
			case "Tử Hào":
				num = 12;
				break;
			case "Thần Nữ":
				num = 13;
				break;
			}
			int 几转 = 0;
			switch (textBox5.Text)
			{
			case "Nhất chuyển":
				几转 = 1;
				break;
			case "Nhị chuyển":
				几转 = 2;
				break;
			case "Tam chuyển":
				几转 = 3;
				break;
			case "Tứ chuyển":
				几转 = 4;
				break;
			case "Ngũ chuyển":
				几转 = 5;
				break;
			case "Lục chuyển":
				几转 = 6;
				break;
			case "Thất chuyển":
				几转 = 7;
				break;
			case "Bát chuyển":
				几转 = 8;
				break;
			case "Cửu chuyển":
				几转 = 9;
				break;
			case "Thập chuyển":
				几转 = 10;
				break;
			case "Thập nhất chuyển":
				几转 = 11;
				break;
			}
			GhiDuLieu(num, 几转, textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
			ListView.SelectedIndexCollection selectedIndices = listView2.SelectedIndices;
			listView2.Items[selectedIndices[0]].SubItems[6].Text = textBox6.Text;
			listView2.Items[selectedIndices[0]].SubItems[1].Text = textBox5.Text;
			listView2.Items[selectedIndices[0]].SubItems[2].Text = textBox1.Text;
			listView2.Items[selectedIndices[0]].SubItems[3].Text = textBox2.Text;
			listView2.Items[selectedIndices[0]].SubItems[4].Text = textBox3.Text;
			listView2.Items[selectedIndices[0]].SubItems[5].Text = textBox4.Text;
			new World().加载职业系数();
			TaiLaiDuLieu(num - 1);
		}
		catch
		{
			MessageBox.Show("Nhap sai, hay kiem tra!");
		}
	}

	private void listView2_MouseClick(object sender, MouseEventArgs e)
	{
		ListView.SelectedIndexCollection selectedIndices = listView2.SelectedIndices;
		textBox6.Text = listView2.Items[selectedIndices[0]].SubItems[6].Text;
		textBox5.Text = listView2.Items[selectedIndices[0]].SubItems[1].Text;
		textBox1.Text = listView2.Items[selectedIndices[0]].SubItems[2].Text;
		textBox2.Text = listView2.Items[selectedIndices[0]].SubItems[3].Text;
		textBox3.Text = listView2.Items[selectedIndices[0]].SubItems[4].Text;
		textBox4.Text = listView2.Items[selectedIndices[0]].SubItems[5].Text;
	}

	// Ghi du lieu tham so nghe vao DB
	private int GhiDuLieu(int LayTenNghe, int 几转, string 物理对怪, string 物理对人, string 技能对怪, string 技能对人)
	{
		string sqlCommand = string.Format("UPDATE TBL_XWWL_LayTenNghe参数 SET 物理对怪伤害='{2}', 物理对人伤害='{3}', 技能对怪伤害='{4}',技能对人伤害='{5}' WHExE FLD_LayTenNghe={0} AND  FLD_几转={1}", LayTenNghe, 几转, 物理对怪, 物理对人, 技能对怪, 技能对人);
		try
		{
			int num = DBA.ExeSqlCommand(sqlCommand, "PublicDb");
			if (num == -1)
			{
				MessageBox.Show("Loi ghi bang 1, kiem tra|");
				return -1;
			}
		}
		catch
		{
			MessageBox.Show("Loi ghi bang 2, kiem tra|");
		}
		return -1;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(职业参数调整));
            this.button1 = new System.Windows.Forms.Button();
            this.listView2 = new System.Windows.Forms.ListView();
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(862, 187);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(219, 31);
            this.button1.TabIndex = 54;
            this.button1.Text = "Xác nhận";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listView2
            // 
            this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader11,
            this.columnHeader12,
            this.columnHeader13,
            this.columnHeader14,
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.listView2.FullRowSelect = true;
            this.listView2.GridLines = true;
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(15, 45);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(831, 188);
            this.listView2.TabIndex = 55;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            this.listView2.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listView2_MouseClick);
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "id";
            this.columnHeader11.Width = 40;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Số lần chuyển nghề";
            this.columnHeader12.Width = 109;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Sát thương vật lý lên quái";
            this.columnHeader13.Width = 134;
            // 
            // columnHeader14
            // 
            this.columnHeader14.Text = "Sát thương vật lý lên người";
            this.columnHeader14.Width = 141;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Sát thương kỹ năng lên quái";
            this.columnHeader1.Width = 145;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Sát thương kỹ năng lên người";
            this.columnHeader2.Width = 152;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Tên nghề nghiệp";
            this.columnHeader3.Width = 96;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(1015, 67);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(66, 20);
            this.textBox1.TabIndex = 56;
            this.toolTip1.SetToolTip(this.textBox1, "Loai thuoc tinh da tuong ung");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(859, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 13);
            this.label1.TabIndex = 57;
            this.label1.Text = "Sát thương vật lý đối với người";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(858, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 13);
            this.label2.TabIndex = 59;
            this.label2.Text = "Sát thương vật lý đối với quái";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(1016, 96);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(66, 20);
            this.textBox2.TabIndex = 58;
            this.toolTip1.SetToolTip(this.textBox2, "Gia tri thuoc tinh da tuong ung");
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(858, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 13);
            this.label3.TabIndex = 61;
            this.label3.Text = "Kỹ năng đối với quái";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(1015, 126);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(66, 20);
            this.textBox3.TabIndex = 60;
            this.toolTip1.SetToolTip(this.textBox3, "So am la tru, nguoc lai cong");
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(857, 221);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(162, 13);
            this.label4.TabIndex = 63;
            this.label4.Text = "Nhấn chuột vào đây để xem loại";
            this.toolTip1.SetToolTip(this.label4, "\"平砍对怪伤害\":1\r\n\"对砍对人伤害\":2\r\n\"技能对怪伤害\":3\r\n\"技能对人伤害\":4\r\n\"1.0倍不增加\":5  \r\n\"越大伤害越高\":6\r\n\"小于1.0" +
        "伤害降低\":7\r\n\"可以设置每转\":9   \r\n\"对应的伤害值\":10  \r\n\"重读配置即可生效\" ");
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(1015, 158);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(66, 20);
            this.textBox4.TabIndex = 64;
            this.toolTip1.SetToolTip(this.textBox4, "So am la tru, nguoc lai cong");
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(1016, 38);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(66, 20);
            this.textBox5.TabIndex = 68;
            this.toolTip1.SetToolTip(this.textBox5, "So am la tru, nguoc lai cong");
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(1017, 9);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(66, 20);
            this.textBox6.TabIndex = 69;
            this.toolTip1.SetToolTip(this.textBox6, "So am la tru, nguoc lai cong");
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(858, 162);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 13);
            this.label5.TabIndex = 65;
            this.label5.Text = "Kỹ năng đối với người";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Đao Khách",
            "Kiếm Khách",
            "Thương Khách",
            "Cung Thủ",
            "Đại Phu",
            "Thích Khách",
            "Cầm Sư",
            "Quyền Sư",
            "Hàn Bảo Quân",
            "Đàm Hoa Liên",
            "Mai Liễu Chân",
            "Tử Hào",
            "Thần Nữ"});
            this.comboBox1.Location = new System.Drawing.Point(75, 12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(93, 21);
            this.comboBox1.TabIndex = 66;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(12, 16);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(62, 13);
            this.label20.TabIndex = 67;
            this.label20.Text = "Chọn nghề:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(860, 13);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 13);
            this.label6.TabIndex = 70;
            this.label6.Text = "Nghề nghiệp";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(859, 41);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 13);
            this.label7.TabIndex = 71;
            this.label7.Text = "Mấy lần chuyển";
            // 
            // 职业参数调整
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1089, 241);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.listView2);
            this.Controls.Add(this.button1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "职业参数调整";
            this.Text = "Điều chỉnh sát thương lên nhân vật";
            this.Load += new System.EventHandler(this.SuaThamSoNghe_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

	}

	private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		TaiLaiDuLieu(comboBox1.SelectedIndex);
	}
}
