using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RxjhServer.DbClss;
using RxjhServer.Network;

namespace RxjhServer;

public class frmRobot : Form
{
	private List<string> waitLogins = new List<string>();

	private Listener listener;

	private UserNameGene NameGene;

	private static List<string> _names = new List<string>();

	private Button btnSetFirsrNames;

	private GroupBox groupBox5;

	private TextBox txtInitLv;

	private Label label7;

	private TextBox txtloginSum;

	private RadioButton tbSelect;

	private RadioButton rbSetSum;

	private Button btnLogin;

	private RadioButton rbAll;

	private Label lblMsg;

	private TextBox txtFirstNamePath;

	private GroupBox groupBox2;

	private GroupBox groupBox7;

	private Label label4;

	private GroupBox groupBox1;

	private TextBox txtRegidEnd;

	private Label label5;

	private Button btnReg;

	private TextBox txtRegSum;

	private Label label2;

	private TextBox txtRegidStart;

	private Label label1;

	private TextBox txtFQ;

	private Label label3;

	private GroupBox groupBox4;

	private RadioButton rbGJ;

	private RadioButton rbKD;

	private RadioButton rbGjie;

	private RadioButton radioButton1;

	private TextBox textBox1;

	private Label label6;

	private GroupBox groupBox6;

	private TextBox textBox2;

	private Label label8;

	private TextBox textBox3;

	private Label label9;

	private Button button16;

	private Button button2;

	private Label label13;

	private Button button13;

	private TextBox textBox4;

	private Label label12;

	private Label label10;

	private LinkLabel linkLabel1;

	private ListBox listBox1;

	private GroupBox groupBox3;

	private LinkLabel lbRefresh;

	private ListBox lbCanUseUid;

	private Button button12;

	private Button button1;

	private Button button3;

	private Button button4;

	private Button button5;
    private LinkLabel linkLabel2;
    private RadioButton radioButton2;

	public frmRobot(Listener l)
	{
		InitializeComponent();
		listener = l;
		if (World.假人加入门派 == 1)
		{
			button2.Text = "Gia nhập môn phái hiện đang mở";
		}
		if (World.假人加入门派 == 0)
		{
			button2.Text = "Gia nhập môn phái hiện đang đóng";
		}
		if (World.假人自动结婚 == 0)
		{
			button16.Text = "Hệ thống kết hôn hiện đang đóng";
		}
		if (World.假人自动结婚 == 1)
		{
			button16.Text = "Hệ thống kết hôn hiện đang mở";
		}
	}

	private void btnReg_Click(object sender, EventArgs e)
	{
		Task.Factory.StartNew(Reg);
	}

	private void Reg()
	{
		Invoke((Action)delegate
		{
			int num = 0;
			int num2 = 0;
			int num3 = int.Parse(txtRegSum.Text);
			for (int i = 1; i <= num3; i++)
			{
				ShowMsg($"Đang đăng ký người thứ : {i} tài khoản");
				string text = $"{txtRegidStart.Text}{i}{txtRegidEnd.Text}";
				int num4 = i % 2 + 1;
				string sqlCommand = "select * from [TBL_ACCOUNT] where FLD_ID = '" + text + "'";
				DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "rxjhaccount");
				if (dBToDataTable != null && dBToDataTable.Rows.Count == 0)
				{
					sqlCommand = "INSERT [TBL_ACCOUNT] (FLD_ID,FLD_PASSWORD,FLD_CARD,FLD_NAME,FLD_QU,FLD_ANSWER,FLD_Mail,FLD_SEX,FLD_VIP,FLD_RXPIONT,FLD_REGIP,FLD_FQ,FLD_ONLINE,FLD_SAFEWORD,是否假人) " + $"VALUES ('{text}','{txtFQ.Text}','500000000000000000','热血江湖','是否机器人','机器人','qq.com',{num4},0,0,'127.0.0.1','{World.MaPhanKhu}',0,'12345678'," + textBox1.Text + ")";
					if (DBA.ExeSqlCommand(sqlCommand, "rxjhaccount") > 0)
					{
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			ShowMsg($"Đăng ký tài khoản hoàn tất, thành công : {num} tài khoản, thất bại {num2} người");
			InitData();
			在线假人();
		});
	}

	private void ShowMsg(string msg)
	{
		BeginInvoke((Action)delegate
		{
			lblMsg.Text = msg;
		});
	}

	private void InitData()
	{
		lbCanUseUid.Items.Clear();
		string sqlCommand = "select * from [TBL_ACCOUNT] where 是否假人=1 and 账号是否在线 = 0";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "rxjhaccount");
		if (dBToDataTable == null || dBToDataTable.Rows.Count <= 0)
		{
			return;
		}
		foreach (DataRow row in dBToDataTable.Rows)
		{
			lbCanUseUid.Items.Add(row["FLD_ID"]);
		}
	}

	private async void btnLogin_Click(object sender, EventArgs e)
	{
		waitLogins.Clear();
		if (tbSelect.Checked)
		{
			if (lbCanUseUid.SelectedItems.Count > 0)
			{
				foreach (object item2 in lbCanUseUid.SelectedItems)
				{
					waitLogins.Add(item2.ToString());
				}
			}
			else
			{
				MessageBox.Show("Vui lòng chọn tài khoản cần đăng nhập trước");
			}
		}
		if (rbSetSum.Checked)
		{
			for (int i = 0; i < int.Parse(txtloginSum.Text); i++)
			{
				waitLogins.Add(lbCanUseUid.Items[i].ToString());
			}
		}
		if (rbAll.Checked)
		{
			foreach (object item in lbCanUseUid.Items)
			{
				waitLogins.Add(item.ToString());
			}
		}
		if (waitLogins.Count > 0)
		{
			Task<int> task = LoginAsync(waitLogins.ToArray());
			int sum = await task;
			InitData();
			在线假人();
			lblMsg.Text = $"Đăng nhập tổng cộng : {sum} nhân vật giả";
		}
	}

	private async Task<int> LoginAsync(string[] uids)
	{
		int initLv = int.Parse(txtInitLv.Text);
		int sum = 0;
		try
		{
			return await Task.Run(delegate
			{
				string[] array = uids;
				string[] array2 = array;
				foreach (string uid in array2)
				{
					Players players = World.allConnectedChars.Values.FirstOrDefault((Players a) => a.Userid == uid);
					if (players == null)
					{
						string text = RxjhClass.得到账号下第一个人物名字(uid);
						string empty = string.Empty;
						empty = (string.IsNullOrEmpty(text) ? CreatedUser(uid) : text);
						ShowMsg("开始登录账号：" + uid + "，角色：" + empty);
						NetState netState = listener.生成一个假人连接();
						netState.Player.假人连接登陆(uid);
						netState.Player.假人人物登陆(empty);
						netState.Player.Config.组队 = 1;
						netState.Player.是否人物离线挂机 = true;
						if (netState.Player.Player_Level < initLv)
						{
							netState.Player.Player_Level = initLv;
						}
						if (rbGJ.Checked)
						{
							netState.Player.假人开始挂机();
							netState.假人 = true;
						}
						else if (radioButton2.Checked)
						{
							netState.Player.假人开始打架();
							netState.假人 = true;
						}
						else if (rbGjie.Checked)
						{
							netState.Player.CheDoOfflineAutoDanhQuai = 3;
							netState.Player.开启自动逛街();
							netState.挂机 = true;
						}
						else if (rbKD.Checked)
						{
							netState.Player.CheDoOfflineAutoDanhQuai = 2;
							netState.Player.假人自动开店(1);
							netState.挂机 = true;
						}
						else if (radioButton1.Checked)
						{
							netState.Player.CheDoOfflineAutoDanhQuai = 2;
							netState.Player.假人自动开店(0);
							netState.挂机 = true;
						}
						netState.在线 = true;
						netState.登陆 = true;
						netState.Player.OpClient(1);
						RxjhClass.设置账号在线状态(uid, 1);
						ShowMsg("Tài khoản : " + uid + "，Đăng nhập thành công!");
						sum++;
					}
				}
				return sum;
			});
		}
		catch (Exception ex2)
		{
			Exception ex = ex2;
			Exception e = ex;
			Console.WriteLine(e);
			return sum;
		}
	}

	private string CreatedUser(string id)
	{
		if (_names.Count < 1)
		{
			throw new Exception("Kho từ tên không có dữ liệu, không thể tạo nhân vật");
		}
		string name = NameGene.GetName();
		int num = RNG.Next(int.Parse(textBox2.Text), int.Parse(textBox3.Text));
		int num2 = RNG.Next(1, 10);
		byte b = 1;
		if (num2 >= 5)
		{
			b = 2;
		}
		if (num == 12)
		{
			b = 1;
		}
		if (num == 13)
		{
			b = 2;
		}
		byte[] array = new byte[10] { 1, 0, 0, 1, 1, 0, 0, 0, 0, 0 };
		array[5] = b;
		byte[] coue = array;
		RxjhClass.SetUserName(id, name, num, coue);
		return name;
	}

	private void frmRobot_Load(object sender, EventArgs e)
	{
		InitData();
		InitDicData();
		在线假人();
	}

	private void InitDicData()
	{
		_names.Clear();
		_names = ReadTxtContent(txtFirstNamePath.Text);
		NameGene = new UserNameGene(_names);
	}

	private List<string> ReadTxtContent(string Path)
	{
		List<string> list = new List<string>();
		StreamReader streamReader = new StreamReader(Path, Encoding.UTF8);
		string text = streamReader.ReadToEnd();
		if (string.IsNullOrEmpty(text))
		{
			MessageBox.Show("Thư viện từ : " + Path + " Không có dữ liệu, vui lòng kiểm tra");
		}
		string[] array = text.Split(',');
		string[] array2 = array;
		string[] array3 = array2;
		foreach (string item in array3)
		{
			list.Add(item);
		}
		return list;
	}

	private void lbRefresh_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		InitData();
		在线假人();
	}

	private void 在线假人()
	{
		listBox1.Items.Clear();
		string sqlCommand = "select * from [TBL_ACCOUNT] where 是否假人=1 and 账号是否在线 = 1";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "rxjhaccount");
		if (dBToDataTable != null)
		{
			if (dBToDataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dBToDataTable.Rows)
				{
					listBox1.Items.Add(row["FLD_ID"]);
				}
				return;
			}
			Form1.WriteLine(2, "Không có dữ liệu trực tuyến");
		}
		else
		{
			Form1.WriteLine(2, "Không tìm thấy tệp dữ liệu");
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		if (World.假人加入门派 == 0)
		{
			World.假人加入门派 = 1;
			button2.Text = "Gia nhập môn phái hiện đang mở";
		}
		else
		{
			World.假人加入门派 = 0;
			button2.Text = "Gia nhập môn phái hiện đang đóng";
		}
	}

	private void button16_Click(object sender, EventArgs e)
	{
		if (World.假人自动结婚 == 1)
		{
			World.假人自动结婚 = 0;
			button16.Text = "Hệ thống kết hôn hiện đang đóng";
		}
		else
		{
			World.假人自动结婚 = 1;
			button16.Text = "Hệ thống kết hôn hiện đang mở";
		}
	}

	private void button13_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Xác nhận tạo môn phái chứ?", " Thông báo nhẹ nhàng", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return;
		}
		int num = 0;
		try
		{
			if (textBox4.Text == "")
			{
				label13.Text = "Vui lòng nhập số Ả Rập";
				return;
			}
			if (int.Parse(textBox4.Text) >= 6)
			{
				label13.Text = "Không được lớn hơn 6, bao gồm cả 6";
				return;
			}
			int leve = RNG.Next(5, 7);
			int num2 = int.Parse(textBox4.Text);
			if (num2 == 1)
			{
				num = 1;
				RxjhClass.创建帮派(World.假人帮派数据一[0], World.假人帮派数据一[1], leve, World.MaPhanKhu, 1);
				label13.Text = "Môn phái đầu tiên được tạo thành công";
			}
			if (num2 == 2)
			{
				num = 6;
				RxjhClass.创建帮派(World.假人帮派数据二[0], World.假人帮派数据二[1], leve, World.MaPhanKhu, 1);
				label13.Text = "Môn phái thứ hai được tạo thành công";
			}
			if (num2 == 3)
			{
				num = 11;
				RxjhClass.创建帮派(World.假人帮派数据三[0], World.假人帮派数据三[1], leve, World.MaPhanKhu, 1);
				label13.Text = "Môn phái thứ ba được tạo thành công";
			}
			if (num2 == 4)
			{
				num = 11;
				RxjhClass.创建帮派(World.假人帮派数据四[0], World.假人帮派数据四[1], leve, World.MaPhanKhu, 1);
				label13.Text = "Môn phái thứ tư được tạo thành công";
			}
			if (num2 == 5)
			{
				num = 11;
				RxjhClass.创建帮派(World.假人帮派数据五[0], World.假人帮派数据五[1], leve, World.MaPhanKhu, 1);
				label13.Text = "Môn phái thứ năm được tạo thành công";
			}
		}
		catch
		{
			label13.Text = "Vui lòng nhập số Ả Rập";
			Form1.WriteLine(1, "Robot tạo môn phái tại vị trí ---" + num);
		}
	}

	private void InitializeComponent()
	{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRobot));
            this.btnSetFirsrNames = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.txtInitLv = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtloginSum = new System.Windows.Forms.TextBox();
            this.tbSelect = new System.Windows.Forms.RadioButton();
            this.rbSetSum = new System.Windows.Forms.RadioButton();
            this.btnLogin = new System.Windows.Forms.Button();
            this.rbAll = new System.Windows.Forms.RadioButton();
            this.lblMsg = new System.Windows.Forms.Label();
            this.txtFirstNamePath = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.button16 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.button13 = new System.Windows.Forms.Button();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lbRefresh = new System.Windows.Forms.LinkLabel();
            this.lbCanUseUid = new System.Windows.Forms.ListBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.rbGJ = new System.Windows.Forms.RadioButton();
            this.rbKD = new System.Windows.Forms.RadioButton();
            this.rbGjie = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtFQ = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRegidEnd = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnReg = new System.Windows.Forms.Button();
            this.txtRegSum = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRegidStart = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.groupBox5.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSetFirsrNames
            // 
            this.btnSetFirsrNames.Location = new System.Drawing.Point(247, 26);
            this.btnSetFirsrNames.Name = "btnSetFirsrNames";
            this.btnSetFirsrNames.Size = new System.Drawing.Size(79, 51);
            this.btnSetFirsrNames.TabIndex = 9;
            this.btnSetFirsrNames.Text = "Lựa chọn";
            this.btnSetFirsrNames.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.button5);
            this.groupBox5.Controls.Add(this.button4);
            this.groupBox5.Controls.Add(this.button3);
            this.groupBox5.Controls.Add(this.button12);
            this.groupBox5.Controls.Add(this.txtInitLv);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.txtloginSum);
            this.groupBox5.Controls.Add(this.tbSelect);
            this.groupBox5.Controls.Add(this.rbSetSum);
            this.groupBox5.Controls.Add(this.btnLogin);
            this.groupBox5.Controls.Add(this.rbAll);
            this.groupBox5.Location = new System.Drawing.Point(494, 178);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(461, 179);
            this.groupBox5.TabIndex = 15;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Tùy chọn đăng nhập";
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.button5.ForeColor = System.Drawing.Color.Red;
            this.button5.Location = new System.Drawing.Point(6, 135);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(90, 29);
            this.button5.TabIndex = 92;
            this.button5.Text = "Đuổi tất cả bot";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.button4.ForeColor = System.Drawing.Color.Red;
            this.button4.Location = new System.Drawing.Point(125, 135);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(90, 29);
            this.button4.TabIndex = 91;
            this.button4.Text = "Đuổi bot đi dạo";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.button3.ForeColor = System.Drawing.Color.Red;
            this.button3.Location = new System.Drawing.Point(238, 89);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(146, 29);
            this.button3.TabIndex = 90;
            this.button3.Text = "Đuổi bot khỏi cửa hàng";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button12
            // 
            this.button12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.button12.ForeColor = System.Drawing.Color.Red;
            this.button12.Location = new System.Drawing.Point(238, 135);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(146, 29);
            this.button12.TabIndex = 89;
            this.button12.Text = "Đuổi bot đang đánh quái";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // txtInitLv
            // 
            this.txtInitLv.Location = new System.Drawing.Point(132, 95);
            this.txtInitLv.Name = "txtInitLv";
            this.txtInitLv.Size = new System.Drawing.Size(82, 20);
            this.txtInitLv.TabIndex = 23;
            this.txtInitLv.Text = "10";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 98);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 13);
            this.label7.TabIndex = 22;
            this.label7.Text = "Level khởi đầu:";
            // 
            // txtloginSum
            // 
            this.txtloginSum.Location = new System.Drawing.Point(132, 60);
            this.txtloginSum.Name = "txtloginSum";
            this.txtloginSum.Size = new System.Drawing.Size(82, 20);
            this.txtloginSum.TabIndex = 4;
            this.txtloginSum.Text = "10";
            // 
            // tbSelect
            // 
            this.tbSelect.AutoSize = true;
            this.tbSelect.Checked = true;
            this.tbSelect.Location = new System.Drawing.Point(12, 22);
            this.tbSelect.Name = "tbSelect";
            this.tbSelect.Size = new System.Drawing.Size(70, 17);
            this.tbSelect.TabIndex = 1;
            this.tbSelect.TabStop = true;
            this.tbSelect.Text = "Lựa chọn";
            this.tbSelect.UseVisualStyleBackColor = true;
            // 
            // rbSetSum
            // 
            this.rbSetSum.AutoSize = true;
            this.rbSetSum.Location = new System.Drawing.Point(12, 59);
            this.rbSetSum.Name = "rbSetSum";
            this.rbSetSum.Size = new System.Drawing.Size(115, 17);
            this.rbSetSum.TabIndex = 2;
            this.rbSetSum.Text = "Tùy chỉnh số lượng";
            this.rbSetSum.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(238, 22);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(146, 44);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text = "Đăng nhập";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // rbAll
            // 
            this.rbAll.AutoSize = true;
            this.rbAll.Location = new System.Drawing.Point(136, 22);
            this.rbAll.Name = "rbAll";
            this.rbAll.Size = new System.Drawing.Size(56, 17);
            this.rbAll.TabIndex = 3;
            this.rbAll.Text = "Tất cả";
            this.rbAll.UseVisualStyleBackColor = true;
            // 
            // lblMsg
            // 
            this.lblMsg.AutoSize = true;
            this.lblMsg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lblMsg.Location = new System.Drawing.Point(488, 127);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(0, 13);
            this.lblMsg.TabIndex = 10;
            // 
            // txtFirstNamePath
            // 
            this.txtFirstNamePath.Location = new System.Drawing.Point(45, 54);
            this.txtFirstNamePath.Name = "txtFirstNamePath";
            this.txtFirstNamePath.Size = new System.Drawing.Size(182, 20);
            this.txtFirstNamePath.TabIndex = 8;
            this.txtFirstNamePath.Text = "./Script/机器人名字库.txt";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.linkLabel2);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.linkLabel1);
            this.groupBox2.Controls.Add(this.listBox1);
            this.groupBox2.Controls.Add(this.button16);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.button13);
            this.groupBox2.Controls.Add(this.textBox4);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.groupBox6);
            this.groupBox2.Controls.Add(this.groupBox7);
            this.groupBox2.Controls.Add(this.groupBox5);
            this.groupBox2.Controls.Add(this.lblMsg);
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 91);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(976, 697);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Đăng nhập hàng loạt";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(269, 20);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(151, 13);
            this.label10.TabIndex = 86;
            this.label10.Text = "Tài khoản bot đang trực tuyến";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(348, 20);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(44, 13);
            this.linkLabel1.TabIndex = 87;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Refresh";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked_1);
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listBox1.BackColor = System.Drawing.SystemColors.Window;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(266, 46);
            this.listBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(212, 641);
            this.listBox1.TabIndex = 88;
            // 
            // button16
            // 
            this.button16.BackColor = System.Drawing.Color.White;
            this.button16.Location = new System.Drawing.Point(672, 627);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(206, 31);
            this.button16.TabIndex = 85;
            this.button16.Text = "Hệ thống kết hôn hiện đang đóng";
            this.button16.UseVisualStyleBackColor = false;
            this.button16.Click += new System.EventHandler(this.button16_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(672, 589);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(206, 31);
            this.button2.TabIndex = 82;
            this.button2.Text = "Hiện tại không thể gia nhập môn phái";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.OrangeRed;
            this.label13.Location = new System.Drawing.Point(884, 595);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(59, 13);
            this.label13.TabIndex = 81;
            this.label13.Text = "Thông báo";
            // 
            // button13
            // 
            this.button13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.button13.Location = new System.Drawing.Point(494, 630);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(160, 24);
            this.button13.TabIndex = 80;
            this.button13.Text = "Tạo môn phái chỉ với 1 click";
            this.button13.UseVisualStyleBackColor = false;
            this.button13.Click += new System.EventHandler(this.button13_Click);
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(494, 595);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(160, 20);
            this.textBox4.TabIndex = 79;
            this.textBox4.Text = "1，2，3，4，5";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.Blue;
            this.label12.Location = new System.Drawing.Point(492, 573);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(377, 13);
            this.label12.TabIndex = 75;
            this.label12.Text = "Sau khi sửa tên bang trong bảng cấu hình, phân bổ bang theo thứ tự 1 2 3 4 5";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.textBox3);
            this.groupBox6.Controls.Add(this.label9);
            this.groupBox6.Controls.Add(this.textBox2);
            this.groupBox6.Controls.Add(this.label8);
            this.groupBox6.Location = new System.Drawing.Point(494, 378);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(332, 76);
            this.groupBox6.TabIndex = 19;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Thiết lập lựa chọn nghề";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(269, 31);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(39, 20);
            this.textBox3.TabIndex = 10;
            this.textBox3.Text = "13";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(162, 35);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 13);
            this.label9.TabIndex = 9;
            this.label9.Text = "Cấp nghề cao nhất:";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(92, 31);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(44, 20);
            this.textBox2.TabIndex = 8;
            this.textBox2.Text = "1";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 13);
            this.label8.TabIndex = 0;
            this.label8.Text = "Nghề tối thiểu :";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.btnSetFirsrNames);
            this.groupBox7.Controls.Add(this.txtFirstNamePath);
            this.groupBox7.Controls.Add(this.label4);
            this.groupBox7.Location = new System.Drawing.Point(494, 473);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(332, 96);
            this.groupBox7.TabIndex = 17;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Cài đặt từ điển tên nhân vật";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Danh sách từ tên :";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lbRefresh);
            this.groupBox3.Controls.Add(this.lbCanUseUid);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupBox3.Location = new System.Drawing.Point(3, 16);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(244, 678);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Tài khoản có thể sử dụng";
            // 
            // lbRefresh
            // 
            this.lbRefresh.AutoSize = true;
            this.lbRefresh.Location = new System.Drawing.Point(152, 1);
            this.lbRefresh.Name = "lbRefresh";
            this.lbRefresh.Size = new System.Drawing.Size(44, 13);
            this.lbRefresh.TabIndex = 13;
            this.lbRefresh.TabStop = true;
            this.lbRefresh.Text = "Refresh";
            this.lbRefresh.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lbRefresh_LinkClicked);
            // 
            // lbCanUseUid
            // 
            this.lbCanUseUid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbCanUseUid.FormattingEnabled = true;
            this.lbCanUseUid.Location = new System.Drawing.Point(3, 16);
            this.lbCanUseUid.Name = "lbCanUseUid";
            this.lbCanUseUid.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lbCanUseUid.Size = new System.Drawing.Size(238, 659);
            this.lbCanUseUid.TabIndex = 12;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.radioButton2);
            this.groupBox4.Controls.Add(this.radioButton1);
            this.groupBox4.Controls.Add(this.rbGJ);
            this.groupBox4.Controls.Add(this.rbKD);
            this.groupBox4.Controls.Add(this.rbGjie);
            this.groupBox4.Location = new System.Drawing.Point(494, 22);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(461, 118);
            this.groupBox4.TabIndex = 18;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Thiết lập hoạt động khi offline";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(300, 24);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(153, 17);
            this.radioButton2.TabIndex = 15;
            this.radioButton2.Text = "Đánh nhau khi ngoại tuyến";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(14, 59);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(131, 17);
            this.radioButton1.TabIndex = 14;
            this.radioButton1.Text = "Mở shop bằng @Cash";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // rbGJ
            // 
            this.rbGJ.AutoSize = true;
            this.rbGJ.Checked = true;
            this.rbGJ.Location = new System.Drawing.Point(14, 25);
            this.rbGJ.Name = "rbGJ";
            this.rbGJ.Size = new System.Drawing.Size(149, 17);
            this.rbGJ.TabIndex = 11;
            this.rbGJ.TabStop = true;
            this.rbGJ.Text = "Đánh quái khi ngoại tuyến";
            this.rbGJ.UseVisualStyleBackColor = true;
            // 
            // rbKD
            // 
            this.rbKD.AutoSize = true;
            this.rbKD.Location = new System.Drawing.Point(168, 59);
            this.rbKD.Name = "rbKD";
            this.rbKD.Size = new System.Drawing.Size(126, 17);
            this.rbKD.TabIndex = 12;
            this.rbKD.Text = "Mở shop bằng Lượng";
            this.rbKD.UseVisualStyleBackColor = true;
            // 
            // rbGjie
            // 
            this.rbGjie.AutoSize = true;
            this.rbGjie.Location = new System.Drawing.Point(168, 25);
            this.rbGjie.Name = "rbGjie";
            this.rbGjie.Size = new System.Drawing.Size(131, 17);
            this.rbGjie.TabIndex = 13;
            this.rbGjie.Text = "Đi dạo khi ngoại tuyến";
            this.rbGjie.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(732, 26);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(88, 39);
            this.button1.TabIndex = 89;
            this.button1.Text = "Thoát";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtFQ);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtRegidEnd);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btnReg);
            this.groupBox1.Controls.Add(this.txtRegSum);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtRegidStart);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(976, 91);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Đăng ký tài khoản hàng loạt";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(561, 36);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(49, 20);
            this.textBox1.TabIndex = 17;
            this.textBox1.Text = "1";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(489, 40);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 13);
            this.label6.TabIndex = 16;
            this.label6.Text = "Nhân vật giả";
            // 
            // txtFQ
            // 
            this.txtFQ.Location = new System.Drawing.Point(304, 36);
            this.txtFQ.Name = "txtFQ";
            this.txtFQ.Size = new System.Drawing.Size(52, 20);
            this.txtFQ.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(249, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Mật khẩu";
            // 
            // txtRegidEnd
            // 
            this.txtRegidEnd.Location = new System.Drawing.Point(190, 36);
            this.txtRegidEnd.Name = "txtRegidEnd";
            this.txtRegidEnd.Size = new System.Drawing.Size(53, 20);
            this.txtRegidEnd.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(131, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Phần cuối";
            // 
            // btnReg
            // 
            this.btnReg.Location = new System.Drawing.Point(619, 27);
            this.btnReg.Name = "btnReg";
            this.btnReg.Size = new System.Drawing.Size(94, 38);
            this.btnReg.TabIndex = 4;
            this.btnReg.Text = "Đăng ký";
            this.btnReg.UseVisualStyleBackColor = true;
            this.btnReg.Click += new System.EventHandler(this.btnReg_Click);
            // 
            // txtRegSum
            // 
            this.txtRegSum.Location = new System.Drawing.Point(423, 36);
            this.txtRegSum.Name = "txtRegSum";
            this.txtRegSum.Size = new System.Drawing.Size(55, 20);
            this.txtRegSum.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(371, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Số lượng";
            // 
            // txtRegidStart
            // 
            this.txtRegidStart.Location = new System.Drawing.Point(63, 36);
            this.txtRegidStart.Name = "txtRegidStart";
            this.txtRegidStart.Size = new System.Drawing.Size(52, 20);
            this.txtRegidStart.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Phần đầu";
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Location = new System.Drawing.Point(431, 20);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(44, 13);
            this.linkLabel2.TabIndex = 89;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Refresh";
            // 
            // frmRobot
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(976, 788);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRobot";
            this.Text = "BẢNG ĐIỀU KHIỂN BOT";
            this.Load += new System.EventHandler(this.frmRobot_Load);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

	}

	private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
	{
		InitData();
		在线假人();
	}

	private void button12_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Bạn có chắc muốn đá tất cả các nhân vật giả đang đánh quái không? ", " Lời nhắc thân thiện", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return;
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.CheDoOfflineAutoDanhQuai == 1)
			{
				value.CheDoOfflineAutoDanhQuai = 0;
				value.Client.DisposedOffline();
				//World.假人数量--;
				//if (World.假人数量 < 0)
				//{
				//	World.假人数量 = 0;
				//}
				RxjhClass.设置账号在线状态(value.Userid, 0);
			}
		}
		InitData();
		在线假人();
		lblMsg.Text = "Đá nhân vật giả đang đánh quái hoàn tất";
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(this, "Bạn có chắc muốn đặt lại trạng thái trực tuyến của tài khoản không? Sau khi đặt lại sẽ không thể khôi phục", " Xác nhận đặt lại chứ?", MessageBoxButtons.YesNo) == DialogResult.Yes)
		{
			try
			{
				DBA.ExeSqlCommand("UPDATE  TBL_ACCOUNT  SET  账号是否在线=0", "rxjhaccount");
				DBA.ExeSqlCommand("UPDATE  TBL_XWWL_Char  SET  角色是否在线=0", "GameServer");
				MessageBox.Show("Trạng thái trực tuyến của tài khoản đã được đăng xuất hoàn tất, có thể đăng nhập bình thường");
				InitData();
				在线假人();
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Đặt lại trạng thái đăng xuất của tài khoản gặp lỗi : " + ex.StackTrace);
			}
		}
	}

	private void button3_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Bạn có chắc muốn đá nhân vật giả trong cửa hàng không?", " Lời nhắc thân thiện", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return;
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.CheDoOfflineAutoDanhQuai == 2)
			{
				value.CheDoOfflineAutoDanhQuai = 0;
				World.离线数量--;
				if (World.离线数量 < 0)
				{
					World.离线数量 = 0;
				}
				RxjhClass.设置账号在线状态(value.Userid, 0);
				value.Client.DisposedOffline();
			}
		}
		InitData();
		在线假人();
		lblMsg.Text = "Đá nhân vật giả đang mở cửa hàng hoàn tất";
	}

	private void button4_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Bạn có chắc muốn đá/đuổi tất cả các nhân vật giả đang đi dạo (đi mua sắm) không?", " Lời nhắc thân thiện", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return;
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.CheDoOfflineAutoDanhQuai == 3)
			{
				value.CheDoOfflineAutoDanhQuai = 0;
				//World.假人数量--;
				//if (World.假人数量 < 0)
				//{
				//	World.假人数量 = 0;
				//}
				RxjhClass.设置账号在线状态(value.Userid, 0);
				value.Client.DisposedOffline();
			}
		}
		InitData();
		在线假人();
		lblMsg.Text = "Đá nhân vật giả đang đi dạo hoàn tất";
	}

	private void button5_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Bạn có chắc muốn đá tất cả các nhân vật giả không? ", " Lời nhắc thân thiện", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
		{
			return;
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.CheDoOfflineAutoDanhQuai >= 1 || value.CheDoOfflinePvP == 1)
			{
				value.CheDoOfflinePvP = 0;
				value.CheDoOfflineAutoDanhQuai = 0;
				//World.假人数量--;
				//World.离线数量--;
				//if (World.假人数量 < 0)
				//{
				//	World.假人数量 = 0;
				//}
				//if (World.离线数量 < 0)
				//{
				//	World.离线数量 = 0;
				//}
				RxjhClass.设置账号在线状态(value.Userid, 0);
				value.Client.DisposedOffline();
			}
		}
		InitData();
		在线假人();
		lblMsg.Text = "Đuổi tất cả NPC giả hoàn tất";
	}
}
