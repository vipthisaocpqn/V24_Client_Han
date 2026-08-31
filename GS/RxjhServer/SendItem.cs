using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;

namespace RxjhServer;

public class SendItem : Form
{
	private Players Player;

	private readonly object AsyncLock = new object();

	private static readonly ConcurrentDictionary<int, NpcClass> List = new ConcurrentDictionary<int, NpcClass>();

	private int FLD_MAP = 0;

	private int FLD_PID = 0;

	private string FLD_Name = "Không rõ";

	private Label label1;

	private TextBox textBox2;

	private CheckBox checkBox1;

	private ComboBox comboBox1;

	private ComboBox comboBox2;

	private ComboBox comboBox3;

	private Button button13;

	private TabControl tabControl1;

	private TabPage tabPage1;

	private GroupBox groupBox3;

	private Button button8;

	private TextBox textBox27;

	private Label label27;

	private Label label24;

	private ListBox listBox1;

	private Button button9;

	private Button button11;

	private TextBox textBox16;

	private ListBox listBox2;

	private TextBox textBox17;

	private Button button10;

	private TextBox textBox18;

	private Label label26;

	private TextBox textBox19;

	private Label label25;

	private TextBox textBox20;

	private TextBox textBox21;

	private Label label23;

	private TextBox textBox22;

	private Label label22;

	private TextBox textBox23;

	private Label label21;

	private TextBox textBox24;

	private Label label18;

	private TextBox textBox25;

	private Label label17;

	private TextBox textBox26;

	private Label label19;

	private Label label16;

	private Label label20;

	private TabPage tabPage2;

	private GroupBox groupBox2;

	private Button button7;

	private TextBox textBox14;

	private Label label13;

	private Button button6;

	private TextBox textBox12;

	private Label label12;

	private Button button5;

	private Button button4;

	private Button button3;

	private Button button2;

	private Label label2;

	private TextBox textBox3;

	private TextBox textBox11;

	private Label label4;

	private Label label7;

	private TextBox textBox4;

	private TextBox textBox5;

	private Label label5;

	private TabPage tabPage3;

	private GroupBox groupBox1;

	private Label label15;

	private TextBox textBox15;

	private TextBox textBox13;

	private Label label40;

	private Button button1;

	private Label label3;

	private TextBox textBox1;

	private ListBox listBox3;

	private ComboBox comboBox11;

	private Label label14;

	private Label label6;

	private TextBox textBox6;

	private Label label11;

	private TextBox textBox7;

	private Label label10;

	private TextBox textBox8;

	private Label label9;

	private TextBox textBox9;

	private Label label8;

	private TextBox textBox10;

	private Label label29;

	private Button button12;

	private Button button14;

	private TextBox textBox28;

	private Label label28;

	private Button button15;

	private Button button17;

	private Label label31;

	private TextBox textBox30;

	private Button button16;

	private Label label30;

	private TextBox textBox29;

	private Button button18;

	private Label label32;

	private TextBox textBox31;

	private Button button19;

	private Label label33;

	private Label label34;

	private Button button20;

	private TextBox textBox33;

	private Button button21;

	private TextBox textBox34;

	private Label label35;

	private Button button22;

	private Button button23;

	private Button button24;

	private TextBox textBox35;

	private Label label36;

	private Button button25;

	private TextBox textBox36;

	private Label label37;

	private Button button26;

	private TextBox textBox32;

	public SendItem()
	{
		InitializeComponent();
	}

	public bool SetUser(string UserName)
	{
		Player = World.检查玩家name(UserName);
		if (Player != null)
		{
			return true;
		}
		return false;
	}

	public void SetUserName(string UserName)
	{
	}

	private void SendItem_Load(object sender, EventArgs e)
	{
		Player = null;
		textBox1.Text = "1";
		textBox6.Text = "0";
		textBox7.Text = "0";
		textBox8.Text = "0";
		textBox9.Text = "0";
		textBox10.Text = "0";
		comboBox1.Items.Clear();
		comboBox2.Items.Clear();
		comboBox3.Items.Clear();
		comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
		try
		{
			foreach (string value in World.Maplist.Values)
			{
				comboBox2.Items.Add(value);
			}
			foreach (DropClass item in World.Drop)
			{
				comboBox3.Items.Add(item.FLD_NAME);
			}
		}
		catch (Exception exLog) { Form1.WriteLine(6, "[SendItem.SendItem_Load] " + exLog.Message); }
	}

	private void comboBox11_SelectedIndexChanged(object sender, EventArgs e)
	{
		string text = "";
		switch (comboBox11.Text)
		{
		case "Vũ khí":
			text = "4";
			break;
		case "Áo":
			text = "1";
			break;
		case "Găng":
			text = "2";
			break;
		case "Giày":
			text = "5";
			break;
		case "Nội giáp":
			text = "6";
			break;
		case "Dây chuyền":
			text = "7";
			break;
		case "Bông tai":
			text = "8";
			break;
		case "Nhẫn":
			text = "10";
			break;
		case "Áo choàng":
			text = "12";
			break;
		case "Cung tên":
			text = "13";
			break;
		case "Môn giáp":
			text = "14";
			break;
		case "Pet":
			text = "15";
			break;
		case "其他":
			text = "0";
			break;
		case "Đá":
			text = "11";
			break;
		case "Linh sủng":
			text = "16";
			break;
		}
		listBox3.Items.Clear();
		string sqlCommand = "select * from TBL_XWWL_ITEM where FLD_RESIDE2='" + text + "'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
		for (int i = 0; i < dBToDataTable.Rows.Count; i++)
		{
			listBox3.Items.Add(dBToDataTable.Rows[i]["FLD_NAME"].ToString());
		}
		dBToDataTable.Dispose();
	}

	private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
	{
		string sqlCommand = $"select * from TBL_XWWL_ITEM where FLD_NAME='{listBox3.SelectedItem}'";
		DataTable dBToDataTable = DBA.GetDBToDataTable(sqlCommand, "PublicDb");
		textBox13.Text = dBToDataTable.Rows[0]["FLD_PID"].ToString();
		dBToDataTable.Dispose();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		Player = World.检查玩家name(textBox2.Text);
		if (Player != null)
		{
			int num = Player.GetInventoryEmptySlot(Player);
			if (num == -1)
			{
				MessageBox.Show("Het cho trong");
				return;
			}
			int num2 = int.Parse(textBox13.Text);
			int 数量 = int.Parse(textBox1.Text);
			int 物品属性 = int.Parse(textBox6.Text);
			int 物品属性2 = int.Parse(textBox7.Text);
			int 物品属性3 = int.Parse(textBox8.Text);
			int 物品属性4 = int.Parse(textBox9.Text);
			int 物品属性5 = int.Parse(textBox10.Text);
			Player.AddItemWithAttributes(num2, num, 数量, 物品属性, 物品属性2, 物品属性3, 物品属性4, 物品属性5, 0, 0, 0, 0, 0);
			if (checkBox1.Checked && textBox15.Text != "")
			{
				string text = "Chuc mung [" + Player.UserName + "] tu [" + 坐标Class.getmapname(Player.NhanVatToaDo_BanDo) + "] nhan duoc [" + FLD_Name + "] tu nhan vat [" + textBox15.Text + "]";
				World.conn.发送("刷怪掉宝|" + int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[0]) + "|" + text + "|" + World.IDMayChu);
			}
			RxjhClass.进化记录(Player.Userid, Player.UserName, num2, "GS内置工具1", 数量, (int)RxjhClass.GetDBItmeId(), ItmeClass.得到物品名称(num2), World.MaPhanKhu);
			MessageBox.Show("Gui thanh cong, nhan vat:" + Player.UserName + " Vat pham: " + listBox3.SelectedItem);
		}
		else
		{
			MessageBox.Show("Nguoi choi khong online, nhap lai");
		}
	}

	private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		NpcClass npcClass = method_0(comboBox1.SelectedItem.ToString());
		if (npcClass != null)
		{
			FLD_PID = npcClass.FLD_PID;
			FLD_Name = npcClass.Name;
		}
	}

	private NpcClass method_0(string string_0)
	{
		foreach (NpcClass value in List.Values)
		{
			if (value.Name == string_0)
			{
				return value;
			}
		}
		return null;
	}

	private void button2_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.Player_ExpErience += int.Parse(textBox3.Text);
				Player.UpdateExperienceAndTraining();
				Player.UpdateMoneyAndWeight();
				MessageBox.Show("Gui thanh cong, luyen hien tai:" + Player.Player_ExpErience + " Cong luyen: " + int.Parse(textBox3.Text));
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button3_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.KinhNghiemNhanVat += int.Parse(textBox4.Text);
				Player.CalculateCharacterBaseData3();
				Player.UpdateExperienceAndTraining();
				Player.UpdateMoneyAndWeight();
				MessageBox.Show("Gui thanh cong, kinh nghiem hien tai:" + Player.KinhNghiemNhanVat + " Cong kinh nghiem: " + int.Parse(textBox4.Text));
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button4_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.Player_Level = int.Parse(textBox5.Text);
				Player.KinhNghiemNhanVat = 0L;
				Player.升级后的提示(1);
				Player.CalculateCharacterBaseData3();
				Player.UpdateExperienceAndTraining();
				Player.UpdateMoneyAndWeight();
				MessageBox.Show("Gui thanh cong, cap hien tai:" + Player.Player_Level + " Cong cap: " + int.Parse(textBox5.Text));
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button5_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.Player_Money += int.Parse(textBox11.Text);
				Player.UpdateMoneyAndWeight();
				MessageBox.Show("Gui thanh cong, vang hien tai:" + Player.Player_Money + " Cong vang: " + int.Parse(textBox11.Text));
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button6_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.检察元宝数据(int.Parse(textBox12.Text), 1, "GM tool");
				MessageBox.Show("Gui thanh cong, nguyen bao hien tai:" + Player.FLD_RXPIONT + " Cong nguyen bao: " + int.Parse(textBox12.Text));
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button7_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text) && int.Parse(textBox14.Text) != 0)
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.GMTool_XacSuat_CuongHoa_HopThanh += int.Parse(textBox14.Text);
				Player.系统提示("Xac suat cuong hoa hop thanh hien tai:" + Player.GMTool_XacSuat_CuongHoa_HopThanh + "% relog ve binh thuong", 50, "GM thong bao");
				MessageBox.Show("发送成功，当前概率:" + Player.GMTool_XacSuat_CuongHoa_HopThanh);
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (KeyValuePair<int, string> item in World.Maplist)
		{
			if (item.Value == comboBox2.SelectedItem.ToString())
			{
				FLD_MAP = item.Key;
			}
		}
		List.Clear();
		comboBox1.Items.Clear();
		foreach (NpcClass value in World.NpcList.Values)
		{
			try
			{
				if (value.Rxjh_Map == FLD_MAP)
				{
					List.TryAdd(value.FLD_PID, value);
					comboBox1.Items.Add(value.Name);
				}
			}
			catch
			{
				MessageBox.Show(value.FLD_PID + "|" + value.Name);
			}
		}
	}

	private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (DropClass item in World.Drop)
		{
			if (item.FLD_NAME == comboBox3.SelectedItem.ToString())
			{
				textBox13.Text = item.FLD_PID.ToString();
				textBox15.Text = item.FLD_NAME;
				textBox6.Text = item.FLD_MAGIC0.ToString();
				textBox7.Text = item.FLD_MAGIC1.ToString();
				textBox8.Text = item.FLD_MAGIC2.ToString();
				textBox9.Text = item.FLD_MAGIC3.ToString();
				textBox10.Text = item.FLD_MAGIC4.ToString();
				if (item.是否开启公告 == 1)
				{
					checkBox1.Checked = true;
				}
				else
				{
					checkBox1.Checked = false;
				}
			}
		}
	}

	private void button9_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		Player = World.检查玩家name(textBox2.Text);
		if (Player != null)
		{
			if (Player.个人商店 == null)
			{
				label29.Text = "Cửa hàng chưa mở";
				return;
			}
			if (Player.个人商店 != null && !Player.个人商店.个人商店是否开启)
			{
				listBox1.Items.Clear();
				foreach (个人商店物品类 value in Player.个人商店.商店物品列表.Values)
				{
					listBox1.Items.Add(value.物品.Get物品全局ID);
				}
				label29.Text = "Đã lên kệ, chưa mở hàng";
				return;
			}
			listBox1.Items.Clear();
			foreach (个人商店物品类 value2 in Player.个人商店.商店物品列表.Values)
			{
				listBox1.Items.Add(value2.物品.Get物品全局ID);
			}
			label29.Text = "Đang mở cửa hàng";
		}
		else
		{
			MessageBox.Show("Nguoi choi khong online, nhap lai");
		}
	}

	private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Player == null || Player.个人商店 == null || listBox1.SelectedItem == null)
		{
			return;
		}
		int num = int.Parse(listBox1.SelectedItem.ToString());
		foreach (个人商店物品类 value in Player.个人商店.商店物品列表.Values)
		{
			if (value.物品.Get物品全局ID == num)
			{
				textBox16.Text = value.物品.得到物品名称();
				textBox17.Text = value.位置.ToString();
				textBox18.Text = value.数量.ToString();
				textBox19.Text = value.价格.ToString();
				textBox20.Text = value.物品.Get物品全局ID.ToString();
				textBox21.Text = value.物品.Get物品ID.ToString();
				textBox22.Text = value.物品.FLD_MAGIC0.ToString();
				textBox23.Text = value.物品.FLD_MAGIC1.ToString();
				textBox24.Text = value.物品.FLD_MAGIC2.ToString();
				textBox25.Text = value.物品.FLD_MAGIC3.ToString();
				textBox26.Text = value.物品.FLD_MAGIC4.ToString();
			}
		}
	}

	private void button10_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		Player = World.检查玩家name(textBox2.Text);
		if (Player != null)
		{
			if (Player.个人商店 == null)
			{
				label29.Text = "Hãy mở cửa hàng trước";
				return;
			}
			if (textBox19.Text.Length <= 0)
			{
				label29.Text = "Hãy đặt đơn giá";
				return;
			}
			if (Player.个人商店.商店物品列表.Count >= 8)
			{
				label29.Text = "Đồ bán + túi đã đầy";
				return;
			}
			Player.TuiOTrangBi[int.Parse(textBox17.Text)].锁定 = true;
			个人商店物品类 个人商店物品类2 = new 个人商店物品类();
			个人商店物品类2.数量 = int.Parse(textBox18.Text);
			个人商店物品类2.价格 = long.Parse(textBox19.Text);
			个人商店物品类2.位置 = int.Parse(textBox17.Text);
			个人商店物品类2.物品 = Player.TuiOTrangBi[int.Parse(textBox17.Text)];
			Player.个人商店.商店物品列表.TryAdd(BitConverter.ToInt64(Player.TuiOTrangBi[int.Parse(textBox17.Text)].物品全局ID, 0), 个人商店物品类2);
			using (发包类 发包类 = new 发包类())
			{
				发包类.Write(2);
				发包类.Write(2);
				发包类.Write8(个人商店物品类2.物品.Get物品ID);
				发包类.Write8(个人商店物品类2.物品.Get物品全局ID);
				发包类.Write2(个人商店物品类2.数量);
				发包类.Write2(个人商店物品类2.位置);
				发包类.Write8(个人商店物品类2.价格);
				发包类.Write4(个人商店物品类2.物品.FLD_MAGIC0);
				发包类.Write4(个人商店物品类2.物品.FLD_MAGIC1);
				发包类.Write4(个人商店物品类2.物品.FLD_MAGIC2);
				发包类.Write4(个人商店物品类2.物品.FLD_MAGIC3);
				发包类.Write4(个人商店物品类2.物品.FLD_MAGIC4);
				发包类.Write2(个人商店物品类2.物品.FLD_FJ_MAGIC0);
				发包类.Write2(个人商店物品类2.物品.FLD_FJ_MAGIC1);
				发包类.Write2(个人商店物品类2.物品.FLD_FJ_中级附魂);
				发包类.Write2(个人商店物品类2.物品.FLD_FJ_MAGIC2);
				发包类.Write2(个人商店物品类2.物品.FLD_FJ_MAGIC3);
				发包类.Write2(个人商店物品类2.物品.FLD_FJ_MAGIC4);
				发包类.Write2(个人商店物品类2.物品.FLD_FJ_MAGIC5);
				发包类.Write2(0);
				发包类.Write4(个人商店物品类2.物品.FLD_KSSJ);
				发包类.Write4(个人商店物品类2.物品.FLD_JSSJ);
				发包类.Write2(个人商店物品类2.物品.FLD_FJ_NJ);
				发包类.Write4(个人商店物品类2.物品.FLD_FJ_觉醒);
				发包类.Write2(0);
				发包类.Write2(个人商店物品类2.物品.FLD_FJ_进化);
				发包类.Write2(0);
				发包类.Write4(个人商店物品类2.物品.FLD_FJ_四神之力);
				发包类.Write4(0);
				发包类.Write4(0);
				发包类.Write4(0);
				if (Player.Client != null)
				{
					Player.Client.SendPak(发包类, 52480, Player.ID_ToanServerCuaNhanVat);
				}
			}
			if (Player.是否灵兽((int)个人商店物品类2.物品.Get物品ID))
			{
				Player.发送灵兽数据((int)个人商店物品类2.物品.Get物品全局ID);
			}
			listBox1.Items.Clear();
			foreach (个人商店物品类 value in Player.个人商店.商店物品列表.Values)
			{
				listBox1.Items.Add(value.物品.Get物品全局ID);
			}
			listBox2.Items.Clear();
			LoaiVatPham[] 装备栏包裹 = Player.TuiOTrangBi;
			LoaiVatPham[] array = 装备栏包裹;
			LoaiVatPham[] array2 = array;
			foreach (LoaiVatPham 物品类2 in array2)
			{
				if (!物品类2.锁定 && 物品类2.Get物品全局ID != 0)
				{
					listBox2.Items.Add(物品类2.Get物品全局ID);
				}
			}
		}
		else
		{
			MessageBox.Show("Nguoi choi khong online, nhap lai");
		}
	}

	private void button11_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		Player = World.检查玩家name(textBox2.Text);
		if (Player != null)
		{
			listBox2.Items.Clear();
			LoaiVatPham[] 装备栏包裹 = Player.TuiOTrangBi;
			LoaiVatPham[] array = 装备栏包裹;
			LoaiVatPham[] array2 = array;
			foreach (LoaiVatPham 物品类2 in array2)
			{
				if (!物品类2.锁定 && 物品类2.Get物品全局ID != 0)
				{
					listBox2.Items.Add(物品类2.Get物品全局ID);
				}
			}
		}
		else
		{
			MessageBox.Show("Nguoi choi khong online, nhap lai");
		}
	}

	private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Player == null || listBox2.SelectedItem == null)
		{
			return;
		}
		int num = int.Parse(listBox2.SelectedItem.ToString());
		LoaiVatPham[] 装备栏包裹 = Player.TuiOTrangBi;
		LoaiVatPham[] array = 装备栏包裹;
		LoaiVatPham[] array2 = array;
		foreach (LoaiVatPham 物品类2 in array2)
		{
			if (物品类2.Get物品全局ID == num)
			{
				textBox16.Text = 物品类2.得到物品名称();
				textBox17.Text = 物品类2.物品位置.ToString();
				textBox18.Text = 物品类2.Get物品数量.ToString();
				textBox20.Text = 物品类2.Get物品全局ID.ToString();
				textBox21.Text = 物品类2.Get物品ID.ToString();
				textBox22.Text = 物品类2.FLD_MAGIC0.ToString();
				textBox23.Text = 物品类2.FLD_MAGIC1.ToString();
				textBox24.Text = 物品类2.FLD_MAGIC2.ToString();
				textBox25.Text = 物品类2.FLD_MAGIC3.ToString();
				textBox26.Text = 物品类2.FLD_MAGIC4.ToString();
			}
		}
	}

	private void button8_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		Player = World.检查玩家name(textBox2.Text);
		if (Player != null)
		{
			if (Player.个人商店 == null)
			{
				if (textBox27.Text.Length >= 4 && textBox27.Text.Length <= 22)
				{
					Player.开店(textBox27.Text);
				}
				else
				{
					label29.Text = "Tên cửa hàng quá ngắn/quá dài";
				}
			}
			else if (Player.个人商店 != null && !Player.个人商店.个人商店是否开启)
			{
				Player.个人商店.个人商店是否开启 = true;
				byte[] array = Converter.hexStringToByte("AA5510000000CD0002000303000000000000000055AA");
				Buffer.BlockCopy(BitConverter.GetBytes(Player.ID_ToanServerCuaNhanVat), 0, array, 4, 2);
				if (Player.Client != null)
				{
					Player.Client.Send(array, array.Length);
				}
				string hex = "000000000000000055AA";
				byte[] array2 = Converter.hexStringToByte("AA5522000000CA0014000100000000000000000000000600");
				byte[] array3 = Converter.hexStringToByte(hex);
				byte[] array4 = new byte[array2.Length + array3.Length + Player.个人商店.商店名.Length];
				Buffer.BlockCopy(array2, 0, array4, 0, array2.Length);
				Buffer.BlockCopy(Player.个人商店.商店名, 0, array4, 24, Player.个人商店.商店名.Length);
				Buffer.BlockCopy(array3, 0, array4, array4.Length - array3.Length, array3.Length);
				array4[2] = (byte)(28 + Player.个人商店.商店名.Length);
				array4[9] = (byte)(14 + Player.个人商店.商店名.Length);
				array4[22] = (byte)Player.个人商店.商店名.Length;
				Buffer.BlockCopy(BitConverter.GetBytes(Player.ID_ToanServerCuaNhanVat), 0, array4, 14, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(Player.ID_ToanServerCuaNhanVat), 0, array4, 18, 4);
				Buffer.BlockCopy(BitConverter.GetBytes(Player.ID_ToanServerCuaNhanVat), 0, array4, 4, 2);
				Player.个人商店.个人商店是否开启 = true;
				if (Player.Client != null)
				{
					Player.Client.Send(array4, array4.Length);
				}
				Player.发送当前范围广播数据(array4, array4.Length);
				label29.Text = "Đang mở cửa hàng";
			}
			else if (Player.个人商店 != null && Player.个人商店.个人商店是否开启)
			{
				DialogResult dialogResult = MessageBox.Show("Xac nhan dong cua hang?", "Dong hang", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.OK)
				{
					Player.关店();
					label29.Text = "Đã đóng cửa hàng";
				}
			}
		}
		else
		{
			MessageBox.Show("Nguoi choi khong online, nhap lai");
		}
	}

	private void button13_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text) && !string.IsNullOrEmpty(textBox15.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				DropClass drop = GetDrop(textBox15.Text);
				RocVatPham(drop, Player);
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	public static DropClass GetDrop(string leve)
	{
		try
		{
			List<DropClass> list = new List<DropClass>();
			foreach (DropClass item in World.Drop)
			{
				if (item.FLD_NAME == leve)
				{
					list.Add(item);
				}
			}
			return (list.Count == 0) ? null : list[0];
		}
		catch (Exception ex)
		{
			Form1.WriteLine(1, "GetDrop loi" + ex.Message);
			return null;
		}
	}
// // Xu ly vat pham roi xuong dat khi quai chet / GM spawn (tinh toan vi tri roi + gui packet)

	public byte[] RocVatPham(DropClass drop, Players yxqname)
	{
		try
		{
			using (new Lock(AsyncLock, "Ro chet"))
			{
				long dBItmeId = RxjhClass.GetDBItmeId();
				byte[] array = new byte[World.数据库单个物品大小];
				byte[] bytes = BitConverter.GetBytes(dBItmeId);
				byte[] array2 = new byte[20];
				if (!World.Itme.TryGetValue(drop.FLD_PID, out var value))
				{
					return null;
				}
				if (value.FLD_QUESTITEM == 1)
				{
					if (yxqname != null)
					{
						int num = yxqname.GetInventoryEmptySlot(yxqname);
						if (num != -1)
						{
							yxqname.AddItem(bytes, BitConverter.GetBytes(drop.FLD_PID), num, BitConverter.GetBytes(1), new byte[60]);
						}
					}
					return null;
				}
				try
				{
					if (World.Droplog)
					{
						Form1.WriteLine(4, "VP roi--ten VP:" + drop.FLD_NAME + " 属性1[" + drop.FLD_MAGIC0 + "]属性2[" + drop.FLD_MAGIC1 + "]属性3[" + drop.FLD_MAGIC2 + "]属性4[" + drop.FLD_MAGIC3 + "]属性5[" + drop.FLD_MAGIC4 + "]");
					}
					if (drop.是否开启公告 == 1)
					{
						string text = "Chuc mung [" + yxqname.UserName + "] tu [" + 坐标Class.getmapname(Player.NhanVatToaDo_BanDo) + "] nhan duoc [" + FLD_Name + "] tu nhan vat [" + drop.FLD_NAME + "]";
						World.conn.发送("刷怪掉宝|" + int.Parse(World.MauThongBaoRoiDoMoHopVaGietNguoi[0]) + "|" + text + "|" + World.IDMayChu);
					}
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC0), 0, array2, 0, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC1), 0, array2, 4, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC2), 0, array2, 8, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC3), 0, array2, 12, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_MAGIC4), 0, array2, 16, 4);
					Buffer.BlockCopy(bytes, 0, array, 0, 4);
					Buffer.BlockCopy(array2, 0, array, 16, 20);
					Buffer.BlockCopy(BitConverter.GetBytes(drop.FLD_PID), 0, array, 8, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(1), 0, array, 12, 4);
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "RocVatPham1   出错   " + FLD_PID + "|" + FLD_Name + "   " + ex.Message);
					return null;
				}
				LoaiVatPhamTrenMatDat 地面物品类2;
				LoaiVatPhamTrenMatDat value2;
				try
				{
					地面物品类2 = new LoaiVatPhamTrenMatDat(array, yxqname.NhanVatToaDo_X, yxqname.NhanVatToaDo_Y, yxqname.NhanVatToaDo_Z, yxqname.NhanVatToaDo_BanDo, yxqname, 0);
					if (地面物品类2 == null)
					{
						Form1.WriteLine(1, "RocVatPham2   出错   " + FLD_PID + "|" + FLD_Name);
						return null;
					}
					if (!World.ItmeTeM.TryGetValue(dBItmeId, out value2))
					{
						World.ItmeTeM.TryAdd(dBItmeId, 地面物品类2);
					}
				}
				catch (Exception ex2)
				{
					Form1.WriteLine(1, "RocVatPham3   出错   " + FLD_PID + "|" + FLD_Name + "   " + ex2.Message);
					return null;
				}
				try
				{
					if (World.ItmeTeM.TryGetValue(dBItmeId, out value2))
					{
						地面物品类2.获取范围玩家发送地面增加物品数据包();
					}
					return array;
				}
				catch (Exception ex3)
				{
					Form1.WriteLine(1, "RocVatPham4   出错   " + FLD_PID + "|" + FLD_Name + "   " + ex3.Message);
					return null;
				}
			}
		}
		catch (Exception ex4)
		{
			Form1.WriteLine(1, "RocVatPham5   出错   " + FLD_PID + "|" + FLD_Name + "   " + ex4.Message);
			return null;
		}
		finally
		{
			drop.FLD_MAGIC0 = drop.FLD_MAGICNew0;
			drop.FLD_MAGIC1 = drop.FLD_MAGICNew1;
			drop.FLD_MAGIC2 = drop.FLD_MAGICNew2;
			drop.FLD_MAGIC3 = drop.FLD_MAGICNew3;
			drop.FLD_MAGIC4 = drop.FLD_MAGICNew4;
		}
	}

	private void textBox19_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar != '\b' && !char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void button12_Click(object sender, EventArgs e)
	{
		try
		{
			int num = int.Parse(textBox17.Text);
			if (Player == null || num <= 0)
			{
				return;
			}
			for (int i = 0; i < 96; i++)
			{
				if (i == num)
				{
					Player.TuiOTrangBi[i].物品_byte = new byte[37];
				}
			}
			Player.初始化装备篮包裹();
			Player.系统提示("Don dep xong.", 50, "He thong");
		}
		catch (Exception exLog) { Form1.WriteLine(6, "[SendItem.button12_Click] " + exLog.Message); }
	}

	private void button14_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		Player = World.检查玩家name(textBox2.Text);
		if (Player != null)
		{
			Player.NapTichLuy += int.Parse(textBox28.Text);
			if (Player.NapTichLuy <= 0)
			{
				Player.NapTichLuy = 0;
			}
			Player.LuuDuLieuNhanVat();
			MessageBox.Show("Gui thanh cong, NV hien tai:" + Player.NapTichLuy);
		}
		else
		{
			MessageBox.Show("Nguoi choi khong online, nhap lai");
		}
	}

	private void button15_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				MessageBox.Show("Nguoi choi online, dang o" + 坐标Class.getname(Player.NhanVatToaDo_BanDo));
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button16_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.Player_Job_leve = int.Parse(textBox29.Text);
				Player.系统提示("Doi nghe thanh cong, relog de ap dung!", 9, "GM thong bao");
				MessageBox.Show("Doi thanh cong, relog de ap dung");
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button17_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.Player_Zx = int.Parse(textBox30.Text);
				Player.系统提示("Doi chinh/ta thanh cong, relog de ap dung!", 9, "GM thong bao");
				MessageBox.Show("Doi thanh cong, relog de ap dung");
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button18_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		Player = World.检查玩家name(textBox2.Text);
		if (Player != null)
		{
			Player.武勋加减(int.Parse(textBox31.Text), 1, "GM工具3");
			if (Player.Player_WuXun <= 0)
			{
				Player.Player_WuXun = 0;
			}
			Player.UpdateSkillsAndStatus();
			Player.系统提示("Vo hun tang" + int.Parse(textBox31.Text) + ".", 9, "GM thong bao");
			MessageBox.Show("Da gui, vao game xem");
		}
		else
		{
			MessageBox.Show("Nguoi choi khong online, nhap lai");
		}
	}

	private void button19_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.检察钻石数据(int.Parse(textBox32.Text), 1, "GM tool");
				MessageBox.Show("Da gui, vao game xem");
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void InitializeComponent()
	{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SendItem));
            this.label1 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.button13 = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button12 = new System.Windows.Forms.Button();
            this.label29 = new System.Windows.Forms.Label();
            this.button8 = new System.Windows.Forms.Button();
            this.textBox27 = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.button9 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.textBox16 = new System.Windows.Forms.TextBox();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.textBox17 = new System.Windows.Forms.TextBox();
            this.button10 = new System.Windows.Forms.Button();
            this.textBox18 = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.textBox19 = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.textBox20 = new System.Windows.Forms.TextBox();
            this.textBox21 = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.textBox22 = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.textBox23 = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.textBox24 = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.textBox25 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.textBox26 = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button25 = new System.Windows.Forms.Button();
            this.textBox36 = new System.Windows.Forms.TextBox();
            this.label37 = new System.Windows.Forms.Label();
            this.button24 = new System.Windows.Forms.Button();
            this.textBox35 = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.button21 = new System.Windows.Forms.Button();
            this.textBox34 = new System.Windows.Forms.TextBox();
            this.label35 = new System.Windows.Forms.Label();
            this.button20 = new System.Windows.Forms.Button();
            this.textBox33 = new System.Windows.Forms.TextBox();
            this.label34 = new System.Windows.Forms.Label();
            this.button19 = new System.Windows.Forms.Button();
            this.label33 = new System.Windows.Forms.Label();
            this.textBox32 = new System.Windows.Forms.TextBox();
            this.button18 = new System.Windows.Forms.Button();
            this.label32 = new System.Windows.Forms.Label();
            this.textBox31 = new System.Windows.Forms.TextBox();
            this.button17 = new System.Windows.Forms.Button();
            this.label31 = new System.Windows.Forms.Label();
            this.textBox30 = new System.Windows.Forms.TextBox();
            this.button16 = new System.Windows.Forms.Button();
            this.label30 = new System.Windows.Forms.Label();
            this.textBox29 = new System.Windows.Forms.TextBox();
            this.button14 = new System.Windows.Forms.Button();
            this.textBox28 = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.button7 = new System.Windows.Forms.Button();
            this.textBox14 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            this.textBox12 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox11 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label15 = new System.Windows.Forms.Label();
            this.textBox15 = new System.Windows.Forms.TextBox();
            this.textBox13 = new System.Windows.Forms.TextBox();
            this.label40 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.listBox3 = new System.Windows.Forms.ListBox();
            this.comboBox11 = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBox8 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.textBox9 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox10 = new System.Windows.Forms.TextBox();
            this.button15 = new System.Windows.Forms.Button();
            this.button22 = new System.Windows.Forms.Button();
            this.button23 = new System.Windows.Forms.Button();
            this.button26 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Gửi cho";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(51, 13);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(129, 20);
            this.textBox2.TabIndex = 53;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(371, 154);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(74, 17);
            this.checkBox1.TabIndex = 69;
            this.checkBox1.Text = "Giả lập thông báo";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(371, 89);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 72;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(371, 61);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(121, 21);
            this.comboBox2.TabIndex = 73;
            this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // comboBox3
            // 
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Location = new System.Drawing.Point(371, 119);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(121, 21);
            this.comboBox3.TabIndex = 74;
            this.comboBox3.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged);
            // 
            // button13
            // 
            this.button13.Location = new System.Drawing.Point(371, 262);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(82, 31);
            this.button13.TabIndex = 72;
            this.button13.Text = "Rơi xuống đất";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.button13_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(6, 44);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(576, 386);
            this.tabControl1.TabIndex = 75;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPage1.Controls.Add(this.groupBox3);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(568, 360);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Cửa hàng";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button12);
            this.groupBox3.Controls.Add(this.label29);
            this.groupBox3.Controls.Add(this.button8);
            this.groupBox3.Controls.Add(this.textBox27);
            this.groupBox3.Controls.Add(this.label27);
            this.groupBox3.Controls.Add(this.label24);
            this.groupBox3.Controls.Add(this.listBox1);
            this.groupBox3.Controls.Add(this.button9);
            this.groupBox3.Controls.Add(this.button11);
            this.groupBox3.Controls.Add(this.textBox16);
            this.groupBox3.Controls.Add(this.listBox2);
            this.groupBox3.Controls.Add(this.textBox17);
            this.groupBox3.Controls.Add(this.button10);
            this.groupBox3.Controls.Add(this.textBox18);
            this.groupBox3.Controls.Add(this.label26);
            this.groupBox3.Controls.Add(this.textBox19);
            this.groupBox3.Controls.Add(this.label25);
            this.groupBox3.Controls.Add(this.textBox20);
            this.groupBox3.Controls.Add(this.textBox21);
            this.groupBox3.Controls.Add(this.label23);
            this.groupBox3.Controls.Add(this.textBox22);
            this.groupBox3.Controls.Add(this.label22);
            this.groupBox3.Controls.Add(this.textBox23);
            this.groupBox3.Controls.Add(this.label21);
            this.groupBox3.Controls.Add(this.textBox24);
            this.groupBox3.Controls.Add(this.label18);
            this.groupBox3.Controls.Add(this.textBox25);
            this.groupBox3.Controls.Add(this.label17);
            this.groupBox3.Controls.Add(this.textBox26);
            this.groupBox3.Controls.Add(this.label19);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Location = new System.Drawing.Point(7, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(555, 344);
            this.groupBox3.TabIndex = 74;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Quản lý cửa hàng";
            // 
            // button12
            // 
            this.button12.Location = new System.Drawing.Point(346, 276);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(82, 31);
            this.button12.TabIndex = 100;
            this.button12.Text = "Xóa vật phẩm";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.ForeColor = System.Drawing.Color.Red;
            this.label29.Location = new System.Drawing.Point(130, 314);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(31, 13);
            this.label29.TabIndex = 99;
            this.label29.Text = "Chú ý";
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(235, 276);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(82, 31);
            this.button8.TabIndex = 94;
            this.button8.Text = "Mở cửa hàng";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // textBox27
            // 
            this.textBox27.Location = new System.Drawing.Point(323, 183);
            this.textBox27.MaxLength = 16;
            this.textBox27.Name = "textBox27";
            this.textBox27.Size = new System.Drawing.Size(105, 20);
            this.textBox27.TabIndex = 97;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(288, 187);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(31, 13);
            this.label27.TabIndex = 96;
            this.label27.Text = "Tên cửa hàng";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(124, 63);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(43, 13);
            this.label24.TabIndex = 87;
            this.label24.Text = "Ô túi đồ";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(6, 21);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(106, 316);
            this.listBox1.TabIndex = 72;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // button9
            // 
            this.button9.Location = new System.Drawing.Point(126, 224);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(82, 31);
            this.button9.TabIndex = 72;
            this.button9.Text = "Xem cửa hàng";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // button11
            // 
            this.button11.Location = new System.Drawing.Point(346, 224);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(82, 31);
            this.button11.TabIndex = 92;
            this.button11.Text = "Xem túi đồ";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // textBox16
            // 
            this.textBox16.Location = new System.Drawing.Point(171, 30);
            this.textBox16.Name = "textBox16";
            this.textBox16.ReadOnly = true;
            this.textBox16.Size = new System.Drawing.Size(105, 20);
            this.textBox16.TabIndex = 72;
            // 
            // listBox2
            // 
            this.listBox2.FormattingEnabled = true;
            this.listBox2.Location = new System.Drawing.Point(443, 21);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(106, 316);
            this.listBox2.TabIndex = 91;
            this.listBox2.SelectedIndexChanged += new System.EventHandler(this.listBox2_SelectedIndexChanged);
            // 
            // textBox17
            // 
            this.textBox17.Location = new System.Drawing.Point(171, 60);
            this.textBox17.Name = "textBox17";
            this.textBox17.ReadOnly = true;
            this.textBox17.Size = new System.Drawing.Size(105, 20);
            this.textBox17.TabIndex = 75;
            // 
            // button10
            // 
            this.button10.Location = new System.Drawing.Point(235, 224);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(82, 31);
            this.button10.TabIndex = 90;
            this.button10.Text = "Thêm vật phẩm";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // textBox18
            // 
            this.textBox18.Location = new System.Drawing.Point(171, 89);
            this.textBox18.Name = "textBox18";
            this.textBox18.ReadOnly = true;
            this.textBox18.Size = new System.Drawing.Size(105, 20);
            this.textBox18.TabIndex = 76;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(130, 124);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(31, 13);
            this.label26.TabIndex = 89;
            this.label26.Text = "Đơn giá";
            // 
            // textBox19
            // 
            this.textBox19.Location = new System.Drawing.Point(171, 120);
            this.textBox19.MaxLength = 10;
            this.textBox19.Name = "textBox19";
            this.textBox19.Size = new System.Drawing.Size(105, 20);
            this.textBox19.TabIndex = 77;
            this.textBox19.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox19_KeyPress);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(130, 94);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(31, 13);
            this.label25.TabIndex = 88;
            this.label25.Text = "Số lượng";
            // 
            // textBox20
            // 
            this.textBox20.Location = new System.Drawing.Point(171, 150);
            this.textBox20.Name = "textBox20";
            this.textBox20.ReadOnly = true;
            this.textBox20.Size = new System.Drawing.Size(105, 20);
            this.textBox20.TabIndex = 78;
            // 
            // textBox21
            // 
            this.textBox21.Location = new System.Drawing.Point(171, 182);
            this.textBox21.Name = "textBox21";
            this.textBox21.ReadOnly = true;
            this.textBox21.Size = new System.Drawing.Size(105, 20);
            this.textBox21.TabIndex = 79;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(122, 34);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(43, 13);
            this.label23.TabIndex = 86;
            this.label23.Text = "Tên vật phẩm";
            // 
            // textBox22
            // 
            this.textBox22.Location = new System.Drawing.Point(323, 30);
            this.textBox22.Name = "textBox22";
            this.textBox22.ReadOnly = true;
            this.textBox22.Size = new System.Drawing.Size(105, 20);
            this.textBox22.TabIndex = 80;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(124, 153);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(42, 13);
            this.label22.TabIndex = 85;
            this.label22.Text = "ID toàn cục";
            // 
            // textBox23
            // 
            this.textBox23.Location = new System.Drawing.Point(323, 60);
            this.textBox23.Name = "textBox23";
            this.textBox23.ReadOnly = true;
            this.textBox23.Size = new System.Drawing.Size(105, 20);
            this.textBox23.TabIndex = 81;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(124, 187);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(42, 13);
            this.label21.TabIndex = 72;
            this.label21.Text = "ID vật phẩm";
            // 
            // textBox24
            // 
            this.textBox24.Location = new System.Drawing.Point(323, 89);
            this.textBox24.Name = "textBox24";
            this.textBox24.ReadOnly = true;
            this.textBox24.Size = new System.Drawing.Size(105, 20);
            this.textBox24.TabIndex = 82;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(282, 156);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(37, 13);
            this.label18.TabIndex = 74;
            this.label18.Text = "Thuộc tính 5";
            // 
            // textBox25
            // 
            this.textBox25.Location = new System.Drawing.Point(323, 118);
            this.textBox25.Name = "textBox25";
            this.textBox25.ReadOnly = true;
            this.textBox25.Size = new System.Drawing.Size(105, 20);
            this.textBox25.TabIndex = 83;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(282, 69);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(37, 13);
            this.label17.TabIndex = 72;
            this.label17.Text = "Thuộc tính 2";
            // 
            // textBox26
            // 
            this.textBox26.Location = new System.Drawing.Point(323, 147);
            this.textBox26.Name = "textBox26";
            this.textBox26.ReadOnly = true;
            this.textBox26.Size = new System.Drawing.Size(105, 20);
            this.textBox26.TabIndex = 84;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(282, 127);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(37, 13);
            this.label19.TabIndex = 73;
            this.label19.Text = "Thuộc tính 4";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(282, 36);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(37, 13);
            this.label16.TabIndex = 72;
            this.label16.Text = "Thuộc tính 1";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(282, 98);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(37, 13);
            this.label20.TabIndex = 72;
            this.label20.Text = "Thuộc tính 3";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(568, 360);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Thuộc tính";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button25);
            this.groupBox2.Controls.Add(this.textBox36);
            this.groupBox2.Controls.Add(this.label37);
            this.groupBox2.Controls.Add(this.button24);
            this.groupBox2.Controls.Add(this.textBox35);
            this.groupBox2.Controls.Add(this.label36);
            this.groupBox2.Controls.Add(this.button21);
            this.groupBox2.Controls.Add(this.textBox34);
            this.groupBox2.Controls.Add(this.label35);
            this.groupBox2.Controls.Add(this.button20);
            this.groupBox2.Controls.Add(this.textBox33);
            this.groupBox2.Controls.Add(this.label34);
            this.groupBox2.Controls.Add(this.button19);
            this.groupBox2.Controls.Add(this.label33);
            this.groupBox2.Controls.Add(this.textBox32);
            this.groupBox2.Controls.Add(this.button18);
            this.groupBox2.Controls.Add(this.label32);
            this.groupBox2.Controls.Add(this.textBox31);
            this.groupBox2.Controls.Add(this.button17);
            this.groupBox2.Controls.Add(this.label31);
            this.groupBox2.Controls.Add(this.textBox30);
            this.groupBox2.Controls.Add(this.button16);
            this.groupBox2.Controls.Add(this.label30);
            this.groupBox2.Controls.Add(this.textBox29);
            this.groupBox2.Controls.Add(this.button14);
            this.groupBox2.Controls.Add(this.textBox28);
            this.groupBox2.Controls.Add(this.label28);
            this.groupBox2.Controls.Add(this.button7);
            this.groupBox2.Controls.Add(this.textBox14);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.button6);
            this.groupBox2.Controls.Add(this.textBox12);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.button5);
            this.groupBox2.Controls.Add(this.button4);
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.textBox3);
            this.groupBox2.Controls.Add(this.textBox11);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.textBox4);
            this.groupBox2.Controls.Add(this.textBox5);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(6, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(559, 351);
            this.groupBox2.TabIndex = 64;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thao tác khác";
            // 
            // button25
            // 
            this.button25.Location = new System.Drawing.Point(197, 312);
            this.button25.Name = "button25";
            this.button25.Size = new System.Drawing.Size(82, 31);
            this.button25.TabIndex = 123;
            this.button25.Text = "Gửi";
            this.button25.UseVisualStyleBackColor = true;
            this.button25.Click += new System.EventHandler(this.button25_Click);
            // 
            // textBox36
            // 
            this.textBox36.Location = new System.Drawing.Point(50, 317);
            this.textBox36.MaxLength = 10;
            this.textBox36.Name = "textBox36";
            this.textBox36.Size = new System.Drawing.Size(129, 20);
            this.textBox36.TabIndex = 122;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(5, 323);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(31, 13);
            this.label37.TabIndex = 121;
            this.label37.Text = "Tỉ lệ rơi";
            // 
            // button24
            // 
            this.button24.Location = new System.Drawing.Point(471, 278);
            this.button24.Name = "button24";
            this.button24.Size = new System.Drawing.Size(82, 31);
            this.button24.TabIndex = 120;
            this.button24.Text = "Gửi";
            this.button24.UseVisualStyleBackColor = true;
            this.button24.Click += new System.EventHandler(this.button24_Click);
            // 
            // textBox35
            // 
            this.textBox35.Location = new System.Drawing.Point(324, 283);
            this.textBox35.MaxLength = 10;
            this.textBox35.Name = "textBox35";
            this.textBox35.Size = new System.Drawing.Size(129, 20);
            this.textBox35.TabIndex = 119;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(285, 287);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(31, 13);
            this.label36.TabIndex = 118;
            this.label36.Text = "Nghề";
            // 
            // button21
            // 
            this.button21.Location = new System.Drawing.Point(471, 235);
            this.button21.Name = "button21";
            this.button21.Size = new System.Drawing.Size(82, 31);
            this.button21.TabIndex = 117;
            this.button21.Text = "Gửi";
            this.button21.UseVisualStyleBackColor = true;
            this.button21.Click += new System.EventHandler(this.button21_Click);
            // 
            // textBox34
            // 
            this.textBox34.Location = new System.Drawing.Point(324, 239);
            this.textBox34.MaxLength = 10;
            this.textBox34.Name = "textBox34";
            this.textBox34.Size = new System.Drawing.Size(129, 20);
            this.textBox34.TabIndex = 116;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(285, 244);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(31, 13);
            this.label35.TabIndex = 115;
            this.label35.Text = "Sát thương";
            // 
            // button20
            // 
            this.button20.Location = new System.Drawing.Point(471, 195);
            this.button20.Name = "button20";
            this.button20.Size = new System.Drawing.Size(82, 31);
            this.button20.TabIndex = 114;
            this.button20.Text = "Gửi";
            this.button20.UseVisualStyleBackColor = true;
            this.button20.Click += new System.EventHandler(this.button20_Click);
            // 
            // textBox33
            // 
            this.textBox33.Location = new System.Drawing.Point(324, 198);
            this.textBox33.MaxLength = 10;
            this.textBox33.Name = "textBox33";
            this.textBox33.Size = new System.Drawing.Size(129, 20);
            this.textBox33.TabIndex = 113;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(285, 202);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(31, 13);
            this.label34.TabIndex = 112;
            this.label34.Text = "Thiên Cơ";
            // 
            // button19
            // 
            this.button19.Location = new System.Drawing.Point(471, 157);
            this.button19.Name = "button19";
            this.button19.Size = new System.Drawing.Size(82, 31);
            this.button19.TabIndex = 109;
            this.button19.Text = "Gửi";
            this.button19.UseVisualStyleBackColor = true;
            this.button19.Click += new System.EventHandler(this.button19_Click);
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(285, 165);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(31, 13);
            this.label33.TabIndex = 110;
            this.label33.Text = "Kim cương";
            // 
            // textBox32
            // 
            this.textBox32.Location = new System.Drawing.Point(324, 161);
            this.textBox32.MaxLength = 10;
            this.textBox32.Name = "textBox32";
            this.textBox32.Size = new System.Drawing.Size(129, 20);
            this.textBox32.TabIndex = 111;
            // 
            // button18
            // 
            this.button18.Location = new System.Drawing.Point(473, 112);
            this.button18.Name = "button18";
            this.button18.Size = new System.Drawing.Size(82, 31);
            this.button18.TabIndex = 106;
            this.button18.Text = "Gửi";
            this.button18.UseVisualStyleBackColor = true;
            this.button18.Click += new System.EventHandler(this.button18_Click);
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(285, 119);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(31, 13);
            this.label32.TabIndex = 107;
            this.label32.Text = "Võ huân";
            // 
            // textBox31
            // 
            this.textBox31.Location = new System.Drawing.Point(326, 116);
            this.textBox31.MaxLength = 10;
            this.textBox31.Name = "textBox31";
            this.textBox31.Size = new System.Drawing.Size(129, 20);
            this.textBox31.TabIndex = 108;
            // 
            // button17
            // 
            this.button17.Location = new System.Drawing.Point(473, 67);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(82, 31);
            this.button17.TabIndex = 103;
            this.button17.Text = "Gửi";
            this.button17.UseVisualStyleBackColor = true;
            this.button17.Click += new System.EventHandler(this.button17_Click);
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(285, 75);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(31, 13);
            this.label31.TabIndex = 104;
            this.label31.Text = "Chính/Tà";
            // 
            // textBox30
            // 
            this.textBox30.Location = new System.Drawing.Point(326, 72);
            this.textBox30.MaxLength = 10;
            this.textBox30.Name = "textBox30";
            this.textBox30.Size = new System.Drawing.Size(129, 20);
            this.textBox30.TabIndex = 105;
            // 
            // button16
            // 
            this.button16.Location = new System.Drawing.Point(473, 24);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(82, 31);
            this.button16.TabIndex = 100;
            this.button16.Text = "Gửi";
            this.button16.UseVisualStyleBackColor = true;
            this.button16.Click += new System.EventHandler(this.button16_Click);
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(285, 31);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(31, 13);
            this.label30.TabIndex = 101;
            this.label30.Text = "Chuyển nghề";
            // 
            // textBox29
            // 
            this.textBox29.Location = new System.Drawing.Point(326, 28);
            this.textBox29.MaxLength = 10;
            this.textBox29.Name = "textBox29";
            this.textBox29.Size = new System.Drawing.Size(129, 20);
            this.textBox29.TabIndex = 102;
            // 
            // button14
            // 
            this.button14.Location = new System.Drawing.Point(197, 277);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(82, 31);
            this.button14.TabIndex = 99;
            this.button14.Text = "Gửi";
            this.button14.UseVisualStyleBackColor = true;
            this.button14.Click += new System.EventHandler(this.button14_Click);
            // 
            // textBox28
            // 
            this.textBox28.Location = new System.Drawing.Point(50, 283);
            this.textBox28.MaxLength = 10;
            this.textBox28.Name = "textBox28";
            this.textBox28.Size = new System.Drawing.Size(129, 20);
            this.textBox28.TabIndex = 98;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(6, 287);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(31, 13);
            this.label28.TabIndex = 97;
            this.label28.Text = "Danh hiệu";
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(197, 234);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(82, 31);
            this.button7.TabIndex = 96;
            this.button7.Text = "Gửi";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // textBox14
            // 
            this.textBox14.Location = new System.Drawing.Point(50, 239);
            this.textBox14.MaxLength = 2;
            this.textBox14.Name = "textBox14";
            this.textBox14.Size = new System.Drawing.Size(129, 20);
            this.textBox14.TabIndex = 69;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 244);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(31, 13);
            this.label13.TabIndex = 68;
            this.label13.Text = "Xác suất";
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(197, 193);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(82, 31);
            this.button6.TabIndex = 67;
            this.button6.Text = "Gửi";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // textBox12
            // 
            this.textBox12.Location = new System.Drawing.Point(50, 197);
            this.textBox12.MaxLength = 10;
            this.textBox12.Name = "textBox12";
            this.textBox12.Size = new System.Drawing.Size(129, 20);
            this.textBox12.TabIndex = 66;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(9, 200);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(31, 13);
            this.label12.TabIndex = 65;
            this.label12.Text = "Nguyên bảo";
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(197, 150);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(82, 31);
            this.button5.TabIndex = 64;
            this.button5.Text = "Gửi";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(197, 107);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(82, 31);
            this.button4.TabIndex = 63;
            this.button4.Text = "Gửi";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(197, 63);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(82, 31);
            this.button3.TabIndex = 62;
            this.button3.Text = "Gửi";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(197, 23);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(82, 31);
            this.button2.TabIndex = 53;
            this.button2.Text = "Gửi";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 13);
            this.label2.TabIndex = 54;
            this.label2.Text = "Luyện";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(50, 27);
            this.textBox3.MaxLength = 10;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(129, 20);
            this.textBox3.TabIndex = 55;
            // 
            // textBox11
            // 
            this.textBox11.Location = new System.Drawing.Point(50, 154);
            this.textBox11.MaxLength = 10;
            this.textBox11.Name = "textBox11";
            this.textBox11.Size = new System.Drawing.Size(129, 20);
            this.textBox11.TabIndex = 61;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 69);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 13);
            this.label4.TabIndex = 56;
            this.label4.Text = "Kinh nghiệm";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 157);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 13);
            this.label7.TabIndex = 60;
            this.label7.Text = "Vàng";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(50, 66);
            this.textBox4.MaxLength = 10;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(129, 20);
            this.textBox4.TabIndex = 57;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(50, 112);
            this.textBox5.MaxLength = 3;
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(129, 20);
            this.textBox5.TabIndex = 59;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 119);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 13);
            this.label5.TabIndex = 58;
            this.label5.Text = "Cấp độ";
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPage3.Controls.Add(this.groupBox1);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(568, 360);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Vật phẩm";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.button13);
            this.groupBox1.Controls.Add(this.textBox15);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.comboBox3);
            this.groupBox1.Controls.Add(this.textBox13);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.label40);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.comboBox2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.listBox3);
            this.groupBox1.Controls.Add(this.comboBox11);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.textBox6);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.textBox7);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.textBox8);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.textBox9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.textBox10);
            this.groupBox1.Location = new System.Drawing.Point(6, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(556, 344);
            this.groupBox1.TabIndex = 63;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Spawn Trang bị";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(161, 245);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(67, 13);
            this.label15.TabIndex = 71;
            this.label15.Text = "Tên VP rơi";
            // 
            // textBox15
            // 
            this.textBox15.Location = new System.Drawing.Point(238, 239);
            this.textBox15.Name = "textBox15";
            this.textBox15.Size = new System.Drawing.Size(93, 20);
            this.textBox15.TabIndex = 70;
            // 
            // textBox13
            // 
            this.textBox13.Location = new System.Drawing.Point(202, 61);
            this.textBox13.Name = "textBox13";
            this.textBox13.Size = new System.Drawing.Size(129, 20);
            this.textBox13.TabIndex = 68;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(155, 35);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(43, 13);
            this.label40.TabIndex = 39;
            this.label40.Text = "Tên vật phẩm";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(371, 202);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(82, 31);
            this.button1.TabIndex = 0;
            this.button1.Text = "Gửi túi đồ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(161, 281);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Số lượng";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(202, 277);
            this.textBox1.MaxLength = 3;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(52, 20);
            this.textBox1.TabIndex = 6;
            this.textBox1.Text = "0";
            // 
            // listBox3
            // 
            this.listBox3.FormattingEnabled = true;
            this.listBox3.Location = new System.Drawing.Point(16, 21);
            this.listBox3.Name = "listBox3";
            this.listBox3.Size = new System.Drawing.Size(121, 316);
            this.listBox3.TabIndex = 38;
            this.listBox3.SelectedIndexChanged += new System.EventHandler(this.listBox3_SelectedIndexChanged);
            // 
            // comboBox11
            // 
            this.comboBox11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox11.FormattingEnabled = true;
            this.comboBox11.Items.AddRange(new object[] {
            "Áo",
            "Găng",
            "Giày",
            "Vũ khí",
            "Nội giáp",
            "Bông tai",
            "Dây chuyền",
            "Nhẫn",
            "Áo choàng",
            "Môn giáp",
            "Pet",
            "Cung tên",
            "Linh sủng",
            "Đá",
            "其他"});
            this.comboBox11.Location = new System.Drawing.Point(202, 31);
            this.comboBox11.MaxDropDownItems = 20;
            this.comboBox11.Name = "comboBox11";
            this.comboBox11.Size = new System.Drawing.Size(129, 21);
            this.comboBox11.TabIndex = 40;
            this.comboBox11.SelectedIndexChanged += new System.EventHandler(this.comboBox11_SelectedIndexChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(155, 65);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(42, 13);
            this.label14.TabIndex = 42;
            this.label14.Text = "ID vật phẩm";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(161, 93);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 13);
            this.label6.TabIndex = 43;
            this.label6.Text = "Thuộc tính 1";
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(202, 90);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(129, 20);
            this.textBox6.TabIndex = 44;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(161, 210);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(37, 13);
            this.label11.TabIndex = 52;
            this.label11.Text = "Thuộc tính 5";
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(202, 119);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(129, 20);
            this.textBox7.TabIndex = 45;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(161, 181);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(37, 13);
            this.label10.TabIndex = 51;
            this.label10.Text = "Thuộc tính 4";
            // 
            // textBox8
            // 
            this.textBox8.Location = new System.Drawing.Point(202, 148);
            this.textBox8.Name = "textBox8";
            this.textBox8.Size = new System.Drawing.Size(129, 20);
            this.textBox8.TabIndex = 46;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(161, 152);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(37, 13);
            this.label9.TabIndex = 50;
            this.label9.Text = "Thuộc tính 3";
            // 
            // textBox9
            // 
            this.textBox9.Location = new System.Drawing.Point(202, 178);
            this.textBox9.Name = "textBox9";
            this.textBox9.Size = new System.Drawing.Size(129, 20);
            this.textBox9.TabIndex = 47;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(161, 122);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(37, 13);
            this.label8.TabIndex = 49;
            this.label8.Text = "Thuộc tính 2";
            // 
            // textBox10
            // 
            this.textBox10.Location = new System.Drawing.Point(202, 207);
            this.textBox10.Name = "textBox10";
            this.textBox10.Size = new System.Drawing.Size(129, 20);
            this.textBox10.TabIndex = 48;
            // 
            // button15
            // 
            this.button15.Location = new System.Drawing.Point(188, 8);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(82, 31);
            this.button15.TabIndex = 76;
            this.button15.Text = "Có online";
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.button15_Click);
            // 
            // button22
            // 
            this.button22.Location = new System.Drawing.Point(276, 8);
            this.button22.Name = "button22";
            this.button22.Size = new System.Drawing.Size(82, 31);
            this.button22.TabIndex = 77;
            this.button22.Text = "Nhân vật giả trực tuyến";
            this.button22.UseVisualStyleBackColor = true;
            this.button22.Click += new System.EventHandler(this.button22_Click);
            // 
            // button23
            // 
            this.button23.Location = new System.Drawing.Point(364, 8);
            this.button23.Name = "button23";
            this.button23.Size = new System.Drawing.Size(82, 31);
            this.button23.TabIndex = 78;
            this.button23.Text = "Bán hàng offline";
            this.button23.UseVisualStyleBackColor = true;
            this.button23.Click += new System.EventHandler(this.button23_Click);
            // 
            // button26
            // 
            this.button26.Location = new System.Drawing.Point(452, 8);
            this.button26.Name = "button26";
            this.button26.Size = new System.Drawing.Size(82, 31);
            this.button26.TabIndex = 79;
            this.button26.Text = "Mở băng tất cả";
            this.button26.UseVisualStyleBackColor = true;
            this.button26.Click += new System.EventHandler(this.button26_Click);
            // 
            // SendItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 450);
            this.Controls.Add(this.button26);
            this.Controls.Add(this.button23);
            this.Controls.Add(this.button22);
            this.Controls.Add(this.button15);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SendItem";
            this.Text = "Gửi vật phẩm";
            this.Load += new System.EventHandler(this.SendItem_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

	}

	private void button20_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		Player = World.检查玩家name(textBox2.Text);
		if (Player != null)
		{
			Player.DiemVoCongThangThien += int.Parse(textBox33.Text);
			if (Player.DiemVoCongThangThien <= 0)
			{
				Player.DiemVoCongThangThien = 0;
			}
			Player.UpdateSkillsAndStatus();
			Player.LuuDuLieuNhanVat();
			MessageBox.Show("Gui thanh cong, NV hien tai:" + Player.DiemVoCongThangThien);
		}
		else
		{
			MessageBox.Show("Nguoi choi khong online, nhap lai");
		}
	}

	private void button21_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		if (int.Parse(textBox34.Text) != 0)
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.设置固定伤害 = int.Parse(textBox34.Text);
				MessageBox.Show("Gui thanh cong, sat thuong voi quai hien tai:" + Player.设置固定伤害);
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
			return;
		}
		foreach (Players value in World.allConnectedChars.Values)
		{
			value.设置固定伤害 = 0;
		}
		MessageBox.Show("Gui thanh cong, sat thuong voi quai hien tai:" + Player.设置固定伤害);
	}

	private void button22_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBox2.Text))
		{
			return;
		}
		Player = World.检查玩家name(textBox2.Text);
		if (!Player.DangVaoCuaHang)
		{
			Player.CheDoOfflineAutoDanhQuai = 1;
			Player.ToaDoKhiTreoMayTuDong_X = (int)Player.NhanVatToaDo_X;
			Player.ToaDoKhiTreoMayTuDong_Y = (int)Player.NhanVatToaDo_Y;
			Player.BanDoTreoMayTuDong = Player.NhanVatToaDo_BanDo;
			Player.IDVoCongKhiTreoMayOffline = Player.DatDuocVoCongCaoNhat();
			Player.Client.假人 = true;
			if (Player.GiaoDich != null && Player.GiaoDich.DangGiaoDich)
			{
				Player.DongGiaoDich(152, 6);
			}
			Player.LuuDuLieuCash();
			Player.LuuDuLieuNhanVat();
			World.假人数量++;
			Player.Client.离线挂机();
			Form1.WriteLine(3, "Tọa độ X tự động đánh quái của người chơi :" + Player.ToaDoKhiTreoMayTuDong_X + " Tọa độ Y khi treo máy :" + Player.ToaDoKhiTreoMayTuDong_Y);
		}
		else
		{
			Player.系统提示("Hay dong cua hang truoc khi mo auto thong minh!", 10, "Thong bao");
		}
	}

	private void button23_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player.DangVaoCuaHang)
			{
				Player.系统提示("Cua hang dang mo, khong dung duoc offline auto.", 50, "He thong");
				return;
			}
			if (Player.GiaoDich != null && Player.GiaoDich.DangGiaoDich)
			{
				Player.系统提示("Dang giao dich, khong dung duoc offline auto.", 50, "He thong");
				return;
			}
			if (World.ChoPhepTuDanhAFK == 0)
			{
				Player.系统提示("Kenh nay khong cho phep offline auto.", 50, "He thong");
				return;
			}
			if (Player.组队id != 0)
			{
				Player.系统提示("Dang trong nhom, khong dung duoc offline auto.", 50, "He thong");
				return;
			}
			World.conn.发送("离线挂机|" + Player.Userid);
			Player.保存人物数据存储过程();
			Player.Client.Offline();
		}
	}

	private void button24_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.Player_Job = int.Parse(textBox35.Text);
				Player.系统提示("Doi nghe thanh cong, relog de ap dung!", 9, "GM thong bao");
				MessageBox.Show("Doi thanh cong, relog de ap dung");
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button25_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(textBox2.Text))
		{
			Player = World.检查玩家name(textBox2.Text);
			if (Player != null)
			{
				Player.NhanVatTyLeChiMang = int.Parse(textBox36.Text);
				Player.系统提示("Loi ca nhan hien tai:" + Player.NhanVatTyLeChiMang + "Tỉ lệ rơi vĩnh viễn");
				Player.保存人物数据存储过程();
				MessageBox.Show("Sua thanh cong");
			}
			else
			{
				MessageBox.Show("Nguoi choi khong online, nhap lai");
			}
		}
	}

	private void button26_Click(object sender, EventArgs e)
	{
		if (textBox2.Text.Length < 1)
		{
			return;
		}
		Players players = null;
		foreach (Players value in World.allConnectedChars.Values)
		{
			if (value.UserName == textBox2.Text)
			{
				players = value;
				break;
			}
		}
		if (players == null)
		{
			MessageBox.Show("Nguoi choi khac kenh hoac khong online");
			return;
		}
		bool flag = false;
		for (int i = 0; i < 96; i++)
		{
			if (players.TuiOTrangBi[i].FLD_道具锁时间 != 0 && players.TuiOTrangBi[i].FLD_道具锁时间 == players.FLD_ThoiGianKhoaDaoCu)
			{
				players.TuiOTrangBi[i].FLD_道具锁时间 = 0;
				players.系统提示("GM mo khoa tui do, co the giao dich lai", 3, "Thong bao mo khoa");
				players.初始化装备篮包裹();
				flag = true;
			}
		}
		for (int j = 0; j < 17; j++)
		{
			if (players.TrangBiDaMacTrongO[j].FLD_道具锁时间 != 0 && players.TuiOTrangBi[j].FLD_道具锁时间 == players.FLD_ThoiGianKhoaDaoCu)
			{
				players.TrangBiDaMacTrongO[j].FLD_道具锁时间 = 0;
				players.系统提示("GM mo khoa trang bi, co the giao dich lai", 3, "Thong bao mo khoa");
				players.InitializeEquippedItems();
				flag = true;
			}
		}
		if (flag)
		{
			MessageBox.Show("[" + players.UserName + "] trang bi mo khoa thanh cong");
		}
	}
}
