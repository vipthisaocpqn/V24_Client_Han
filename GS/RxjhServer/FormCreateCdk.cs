using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer;

public class FormCreateCdk : Form
{
	private IContainer components = null;

	private Button btnCopyNotUsed;

	private Button btnRefresh;

	private Button btnAddCdkey;

	private ListView listView2;

	private ColumnHeader columnHeader7;

	private ColumnHeader columnHeader8;

	private ColumnHeader columnHeader9;

	private ColumnHeader columnHeader15;

	private ColumnHeader columnHeader16;

	private ColumnHeader columnHeader10;

	private ColumnHeader columnHeader11;

	private ColumnHeader columnHeader12;

	private ColumnHeader columnHeader13;

	private ListView listView1;

	private ColumnHeader columnHeader1;

	private ColumnHeader columnHeader5;

	private ColumnHeader columnHeader6;

	private ColumnHeader columnHeader2;

	private ColumnHeader columnHeader3;

	private ColumnHeader columnHeader4;

	private Button btnQuery;

	private ComboBox cbbUsed;

	private ColumnHeader columnHeader17;

	private ColumnHeader columnHeader18;

	private ColumnHeader columnHeader19;

	private ColumnHeader columnHeader20;

	private ColumnHeader columnHeader21;

	private Label label3;

	private TextBox txtFQ;

	private Label label2;

	private TextBox textBox1;

	private TextBox textBox2;

	private Label label4;

	private TextBox txtRegSum;

	private Label label1;

	private Label label5;

	private TextBox textBox3;

	private Label label6;

	private TextBox textBox4;

	private ColumnHeader columnHeader14;

	private ComboBox cbbCdkeyName;

	public FormCreateCdk()
	{
		InitializeComponent();
	}

	private void FormCreateCdk_Load(object sender, EventArgs e)
	{
		try
		{
			listView1.Items.Clear();
			string text = "SELECT * FROM 兑换记录 WHERE TrangThaiSuDung=0 AND 说明='动态称号' AND 分区='" + World.MaPhanKhu + "'";
			text += "  order by TrangThaiSuDung,时间 desc";
			DataTable dBToDataTable = DBA.GetDBToDataTable(text, "GameLog");
			if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					DataRow dataRow = dBToDataTable.Rows[i];
					string[] array = new string[10]
					{
						dataRow["ID"]?.ToString() ?? "",
						dataRow["FLD_CDK"]?.ToString() ?? "",
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					int key = (int)dataRow["ID"];
					兑换码Class 兑换码Class2 = World.兑换码[key];
					array[2] = 兑换码Class2.玩家名字;
					array[3] = LayTenDanhHieu(兑换码Class2.称号).ToString();
					array[4] = 兑换码Class2.物品编号.ToString();
					array[5] = 兑换码Class2.元宝.ToString();
					array[6] = 兑换码Class2.IP地址.ToString();
					array[7] = (((int)dataRow["TrangThaiSuDung"] == 1) ? "Đã dùng" : "Chưa dùng");
					array[8] = dataRow["时间"]?.ToString() ?? "";
					array[9] = dataRow["说明"]?.ToString();
					listView1.Items.Add(new ListViewItem(array));
				}
				dBToDataTable.Dispose();
			}
			else
			{
				listView1.Items.Clear();
			}
			cbbCdkeyName.SelectedIndex = 0;
			cbbUsed.SelectedIndex = 0;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi tải mẫu CDK: " + ex.Message);
		}
	}

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		FormCreateCdk_Load(sender, e);
	}

	private void btnAddCdkey_Click(object sender, EventArgs e)
	{
		try
		{
			string 小写 = "qwertyuiopasdfghjklzxcvbnm";
			int regScueessQty = 0;
			int regFailQty = 0;
			string 分区 = textBox4.Text;
			if (textBox4.Text != World.MaPhanKhu)
			{
				分区 = World.MaPhanKhu;
			}
			Invoke((Action)delegate
			{
				int num = int.Parse(txtRegSum.Text);
				for (int i = 1; i <= num; i++)
				{
					string text = Get10ReadomStr(out 小写);
					string sqlCommand = "select * from 兑换记录 where FLD_CDK = '" + text + "'";
					DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "GameLog");
					if (dBToDataTable != null && dBToDataTable.Rows.Count == 0)
					{
						sqlCommand = "INSERT [兑换记录] (FLD_CDK,玩家名字,称号,物品编号,元宝,IP地址,TrangThaiSuDung,时间,说明,分区) VALUES ('" + text + "','" + string.Empty + "'," + int.Parse(txtFQ.Text) + "," + int.Parse(textBox3.Text) + " ," + int.Parse(textBox1.Text) + ",'" + string.Empty + "',0 ,'" + DateTime.Now.ToString() + "','" + textBox2.Text + "','" + 分区 + "')";
						if (DBA.ExeSqlCommand(sqlCommand, "GameLog") > 0)
						{
							regScueessQty++;
						}
						else
						{
							regFailQty++;
						}
					}
				}
			});
			World.Set兑换码();
			MessageBox.Show("Ghi thành công " + regScueessQty + " mã, thất bại " + regFailQty + " mã");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi tạo CDK", ex.Message);
		}
	}

	private static string Get10ReadomStr(out string key)
	{
		string text = Guid.NewGuid().ToString().Replace("-", "")
			.ToLower();
		key = text.Substring(0, 10);
		return key;
	}

	private void btnCopyNotUsed_Click(object sender, EventArgs e)
	{
		try
		{
			string sqlCommand = "SELECT [ID],[FLD_CDK] FROM 兑换记录 WHERE TrangThaiSuDung=0 AND 说明='动态称号'";
			DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "GameLog");
			Dictionary<int, List<string>> dictionary = new Dictionary<int, List<string>>();
			if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					DataRow dataRow = dBToDataTable.Rows[i];
					int key = (int)dataRow["ID"];
					兑换码Class 兑换码Class2 = World.兑换码[key];
					string text = dataRow["FLD_CDK"].ToString();
					string item = "Danh hiệu: " + LayTenDanhHieu(兑换码Class2.称号) + " | Loại: " + 兑换码Class2.说明 + " | Mã thẻ: " + text + " | Phân khu: " + LayTenPhanKhu(兑换码Class2.分区) + " | Trạng thái: " + TrangThaiSuDung(兑换码Class2.是否使用);
					if (dictionary.ContainsKey(key))
					{
						dictionary[key].Add(item);
						continue;
					}
					dictionary.Add(key, new List<string> { item });
				}
			}
			FormCdkeyShow formCdkeyShow = new FormCdkeyShow(dictionary);
			formCdkeyShow.ShowDialog();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi xem CDK chưa sử dụng", ex.Message);
		}
	}
// Tra ve ten danh hieu theo ID

	public static string LayTenDanhHieu(int mapid)
	{
		if (1 == 0)
		{
		}
		string result = mapid switch
		{
			300 => "Ngạo Thị Quần Hùng", 
			500 => "Thế Bất Khả Đương", 
			800 => "Cử Thế Vô Song", 
			1100 => "Hoành Hành Thiên Hạ", 
			1500 => "Tráng Chí Lăng Vân", 
			2000 => "Tung Hoành Thiên Hạ", 
			3000 => "Quân Lâm Thiên Hạ", 
			5000 => "Kiếm Chỉ Thương Khung", 
			_ => string.Empty, 
		};
		if (1 == 0)
		{
		}
		return result;
	}
// Tra ve trang thai da su dung cua CDK

	public static string TrangThaiSuDung(int mapid)
	{
		if (1 == 0)
		{
		}
		string result = mapid switch
		{
			0 => "Chưa dùng", 
			1 => "Đã dùng", 
			_ => string.Empty, 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	private void btnQuery_Click(object sender, EventArgs e)
	{
		try
		{
			listView2.Items.Clear();
			string text = "SELECT * FROM 兑换记录 WHERE 1=1";
			if (cbbUsed.SelectedIndex != 0)
			{
				text += $"AND TrangThaiSuDung={cbbUsed.SelectedIndex - 1}";
			}
			if (cbbCdkeyName.SelectedIndex != 0)
			{
				text = text + "AND 说明='" + cbbCdkeyName.Text + "'";
			}
			text += "order by TrangThaiSuDung,时间 desc";
			DataTable dBToDataTable = DBA.GetDBToDataTable(text, "GameLog");
			if (dBToDataTable != null && dBToDataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dBToDataTable.Rows.Count; i++)
				{
					DataRow dataRow = dBToDataTable.Rows[i];
					string[] array = new string[11]
					{
						dataRow["ID"]?.ToString() ?? "",
						dataRow["FLD_CDK"]?.ToString() ?? "",
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					int key = (int)dataRow["ID"];
					兑换码Class 兑换码Class2 = World.兑换码[key];
					array[2] = 兑换码Class2.玩家名字;
					array[3] = 兑换码Class2.称号.ToString();
					array[4] = 兑换码Class2.物品编号.ToString();
					array[5] = 兑换码Class2.元宝.ToString();
					array[6] = RxjhClass.GetUserIpadds(兑换码Class2.IP地址.ToString()).ToString();
					array[7] = (((int)dataRow["TrangThaiSuDung"] == 1) ? "Đã dùng" : "Chưa dùng");
					array[8] = dataRow["时间"]?.ToString() ?? "";
					array[9] = dataRow["说明"]?.ToString();
					array[10] = LayTenPhanKhu(dataRow["分区"]?.ToString()).ToString();
					listView2.Items.Add(new ListViewItem(array));
				}
				dBToDataTable.Dispose();
			}
			else
			{
				listView2.Items.Clear();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi tra cứu lịch sử sử dụng CDK", ex.Message);
		}
	}
// Tra ve ten phan khu theo ma phan khu

	public static string LayTenPhanKhu(string 分区)
	{
		if (1 == 0)
		{
		}
		string result = 分区 switch
		{
			"d1" => "Khu 1", 
			"d2" => "Khu 2", 
			"d3" => "Khu 3", 
			"d4" => "Khu 4", 
			"d5" => "Khu 5", 
			"d6" => "Khu 6", 
			"d7" => "Khu 7", 
			"d8" => "Khu 8", 
			_ => string.Empty, 
		};
		if (1 == 0)
		{
		}
		return result;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCreateCdk));
            this.btnCopyNotUsed = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnAddCdkey = new System.Windows.Forms.Button();
            this.listView2 = new System.Windows.Forms.ListView();
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader21 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader18 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader19 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader20 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnQuery = new System.Windows.Forms.Button();
            this.cbbUsed = new System.Windows.Forms.ComboBox();
            this.cbbCdkeyName = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFQ = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtRegSum = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnCopyNotUsed
            // 
            this.btnCopyNotUsed.Location = new System.Drawing.Point(998, 68);
            this.btnCopyNotUsed.Name = "btnCopyNotUsed";
            this.btnCopyNotUsed.Size = new System.Drawing.Size(89, 48);
            this.btnCopyNotUsed.TabIndex = 10;
            this.btnCopyNotUsed.Text = "Copy CDK chưa dùng";
            this.btnCopyNotUsed.UseVisualStyleBackColor = true;
            this.btnCopyNotUsed.Click += new System.EventHandler(this.btnCopyNotUsed_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(998, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(89, 50);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnAddCdkey
            // 
            this.btnAddCdkey.ForeColor = System.Drawing.Color.Blue;
            this.btnAddCdkey.Location = new System.Drawing.Point(1010, 243);
            this.btnAddCdkey.Name = "btnAddCdkey";
            this.btnAddCdkey.Size = new System.Drawing.Size(89, 30);
            this.btnAddCdkey.TabIndex = 9;
            this.btnAddCdkey.Text = "Tạo hàng loạt";
            this.btnAddCdkey.UseVisualStyleBackColor = true;
            this.btnAddCdkey.Click += new System.EventHandler(this.btnAddCdkey_Click);
            // 
            // listView2
            // 
            this.listView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader15,
            this.columnHeader16,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader12,
            this.columnHeader13,
            this.columnHeader21,
            this.columnHeader14});
            this.listView2.FullRowSelect = true;
            this.listView2.GridLines = true;
            this.listView2.HideSelection = false;
            this.listView2.Location = new System.Drawing.Point(14, 275);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(1085, 281);
            this.listView2.TabIndex = 7;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Mã số";
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "FLD_CDK";
            this.columnHeader8.Width = 120;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Tên người chơi";
            this.columnHeader9.Width = 120;
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "Danh hiệu";
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "Mã vật phẩm";
            this.columnHeader16.Width = 120;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Nguyên bảo";
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Địa chỉ IP";
            this.columnHeader11.Width = 120;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Đã dùng";
            this.columnHeader12.Width = 120;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Thời gian";
            this.columnHeader13.Width = 120;
            // 
            // columnHeader21
            // 
            this.columnHeader21.Text = "Ghi chú";
            this.columnHeader21.Width = 120;
            // 
            // columnHeader14
            // 
            this.columnHeader14.Text = "Phân khu";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader17,
            this.columnHeader18,
            this.columnHeader19,
            this.columnHeader20});
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 12);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(967, 230);
            this.listView1.TabIndex = 6;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Mã số";
            this.columnHeader1.Width = 80;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "FLD_CDK";
            this.columnHeader5.Width = 120;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Tên người chơi";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Danh hiệu";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Mã vật phẩm";
            this.columnHeader3.Width = 120;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Nguyên bảo";
            // 
            // columnHeader17
            // 
            this.columnHeader17.Text = "Địa chỉ IP";
            this.columnHeader17.Width = 120;
            // 
            // columnHeader18
            // 
            this.columnHeader18.Text = "Đã dùng";
            this.columnHeader18.Width = 120;
            // 
            // columnHeader19
            // 
            this.columnHeader19.Text = "Thời gian";
            this.columnHeader19.Width = 120;
            // 
            // columnHeader20
            // 
            this.columnHeader20.Text = "Ghi chú";
            this.columnHeader20.Width = 120;
            // 
            // btnQuery
            // 
            this.btnQuery.Location = new System.Drawing.Point(329, 248);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(75, 23);
            this.btnQuery.TabIndex = 13;
            this.btnQuery.Text = "Tra cứu";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // cbbUsed
            // 
            this.cbbUsed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbUsed.FormattingEnabled = true;
            this.cbbUsed.Items.AddRange(new object[] {
            "Tất cả",
            "Chưa dùng",
            "Đã dùng"});
            this.cbbUsed.Location = new System.Drawing.Point(202, 250);
            this.cbbUsed.Name = "cbbUsed";
            this.cbbUsed.Size = new System.Drawing.Size(121, 20);
            this.cbbUsed.TabIndex = 12;
            // 
            // cbbCdkeyName
            // 
            this.cbbCdkeyName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCdkeyName.FormattingEnabled = true;
            this.cbbCdkeyName.Items.AddRange(new object[] {
            "Tất cả",
            "动态称号",
            "新人路费",
            "新人礼包"});
            this.cbbCdkeyName.Location = new System.Drawing.Point(14, 250);
            this.cbbCdkeyName.Name = "cbbCdkeyName";
            this.cbbCdkeyName.Size = new System.Drawing.Size(182, 20);
            this.cbbCdkeyName.TabIndex = 11;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(420, 254);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 14;
            this.label3.Text = "Danh hiệu";
            // 
            // txtFQ
            // 
            this.txtFQ.Location = new System.Drawing.Point(454, 249);
            this.txtFQ.Name = "txtFQ";
            this.txtFQ.Size = new System.Drawing.Size(101, 21);
            this.txtFQ.TabIndex = 15;
            this.txtFQ.Text = "300";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(572, 254);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 17;
            this.label2.Text = "Nguyên bảo";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(606, 250);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(101, 21);
            this.textBox1.TabIndex = 18;
            this.textBox1.Text = "1000";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(903, 250);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(101, 21);
            this.textBox2.TabIndex = 19;
            this.textBox2.Text = "Danh hiệu động";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(868, 256);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(29, 12);
            this.label4.TabIndex = 20;
            this.label4.Text = "Ghi chú";
            // 
            // txtRegSum
            // 
            this.txtRegSum.Location = new System.Drawing.Point(754, 250);
            this.txtRegSum.Name = "txtRegSum";
            this.txtRegSum.Size = new System.Drawing.Size(103, 21);
            this.txtRegSum.TabIndex = 21;
            this.txtRegSum.Text = "20";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(722, 255);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 22;
            this.label1.Text = "Số lượng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(983, 138);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 23;
            this.label5.Text = "Mã vật phẩm";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(985, 157);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(101, 21);
            this.textBox3.TabIndex = 24;
            this.textBox3.Text = "1008000530";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Blue;
            this.label6.Location = new System.Drawing.Point(983, 191);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 12);
            this.label6.TabIndex = 25;
            this.label6.Text = "Phân khu";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(985, 210);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(101, 21);
            this.textBox4.TabIndex = 26;
            this.textBox4.Text = "d1";
            this.textBox4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // FormCreateCdk
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1111, 570);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRegSum);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtFQ);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnQuery);
            this.Controls.Add(this.cbbUsed);
            this.Controls.Add(this.cbbCdkeyName);
            this.Controls.Add(this.btnCopyNotUsed);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnAddCdkey);
            this.Controls.Add(this.listView2);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormCreateCdk";
            this.Text = "FormCreateCdk";
            this.Load += new System.EventHandler(this.FormCreateCdk_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

	}

	private void label6_Click(object sender, EventArgs e)
	{
	}

	private void textBox4_TextChanged(object sender, EventArgs e)
	{
	}
}
