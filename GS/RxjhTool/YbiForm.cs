using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhTool;

public class YbiForm : Form
{
	public static ConcurrentDictionary<int, YbiClass> ybidate = new ConcurrentDictionary<int, YbiClass>();

	private static readonly byte[] key = new byte[64]
	{
		18, 29, 7, 25, 15, 31, 22, 27, 9, 26,
		3, 13, 19, 14, 20, 11, 5, 2, 23, 16,
		10, 24, 28, 17, 6, 30, 0, 21, 12, 8,
		4, 1, 26, 31, 17, 10, 30, 16, 24, 2,
		29, 8, 20, 15, 28, 11, 13, 4, 19, 23,
		0, 12, 14, 27, 6, 18, 21, 3, 9, 7,
		22, 1, 25, 5
	};

	private readonly byte[] byte_1A24628 = new byte[256];

	private byte[] 物品 = new byte[17040000];

	private byte[] KEY = new byte[64];

	private byte[] 武功 = new byte[6897664];

	private byte[] 气功 = new byte[1421312];

	private byte[] 称号 = new byte[9216];

	private byte[] 屏蔽1 = new byte[131072];

	private byte[] 屏蔽2 = new byte[262144];

	private byte[] NPC = new byte[16097280];

	private byte[] 未知1 = new byte[96];

	private byte[] 地图名 = new byte[102400];

	private byte[] 未知2 = new byte[98304];

	private MenuStrip menuStrip1;

	private ToolStripMenuItem 文件ToolStripMenuItem;

	private ToolStripMenuItem 打开YBIToolStripMenuItem;

	private ToolStripMenuItem 保存YBIToolStripMenuItem;

	private ListBox listBox1;

	private GroupBox groupBox1;

	private GroupBox groupBox2;

	private Label label1;

	private Label label11;

	private Label label10;

	private Label label9;

	private Label label8;

	private Label label7;

	private Label label6;

	private Label label5;

	private Label label4;

	private Label label3;

	private Label label2;

	private Label label19;

	private Label label18;

	private Label label17;

	private Label label16;

	private Label label15;

	private Label label14;

	private Label label13;

	private Label label12;

	private Label label25;

	private TextBox textBox13;

	private TextBox textBox12;

	private TextBox textBox11;

	private TextBox textBox10;

	private TextBox textBox9;

	private TextBox textBox8;

	private TextBox textBox7;

	private TextBox textBox6;

	private TextBox textBox5;

	private TextBox textBox4;

	private TextBox textBox3;

	private TextBox textBox2;

	private TextBox textBox1;

	private TextBox textBox14;

	private TextBox textBox21;

	private TextBox textBox22;

	private TextBox textBox23;

	private TextBox textBox24;

	private TextBox textBox25;

	private TextBox textBox26;

	private Label label27;

	private Label label28;

	private Button button1;

	private ToolStripMenuItem 功能ToolStripMenuItem;

	private ToolStripMenuItem 物品入库ToolStripMenuItem;

	private TextBox textBox15;

	private RadioButton radioButton1;

	private RadioButton radioButton2;

	private Button button2;

	private GroupBox groupBox3;

	private Label label20;

	private ComboBox comboBox1;

	private TextBox textBox16;

	private Label label22;

	private Label label21;

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RxjhTool.YbiForm));
		this.menuStrip1 = new System.Windows.Forms.MenuStrip();
		this.文件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.打开YBIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.保存YBIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.功能ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.物品入库ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.listBox1 = new System.Windows.Forms.ListBox();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.textBox16 = new System.Windows.Forms.TextBox();
		this.label22 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.button1 = new System.Windows.Forms.Button();
		this.textBox14 = new System.Windows.Forms.TextBox();
		this.textBox21 = new System.Windows.Forms.TextBox();
		this.textBox22 = new System.Windows.Forms.TextBox();
		this.textBox23 = new System.Windows.Forms.TextBox();
		this.textBox24 = new System.Windows.Forms.TextBox();
		this.textBox25 = new System.Windows.Forms.TextBox();
		this.textBox26 = new System.Windows.Forms.TextBox();
		this.textBox13 = new System.Windows.Forms.TextBox();
		this.textBox12 = new System.Windows.Forms.TextBox();
		this.textBox11 = new System.Windows.Forms.TextBox();
		this.textBox10 = new System.Windows.Forms.TextBox();
		this.textBox9 = new System.Windows.Forms.TextBox();
		this.textBox8 = new System.Windows.Forms.TextBox();
		this.textBox7 = new System.Windows.Forms.TextBox();
		this.textBox6 = new System.Windows.Forms.TextBox();
		this.textBox5 = new System.Windows.Forms.TextBox();
		this.textBox4 = new System.Windows.Forms.TextBox();
		this.textBox3 = new System.Windows.Forms.TextBox();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.label25 = new System.Windows.Forms.Label();
		this.label19 = new System.Windows.Forms.Label();
		this.label18 = new System.Windows.Forms.Label();
		this.label17 = new System.Windows.Forms.Label();
		this.label16 = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.label13 = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.label27 = new System.Windows.Forms.Label();
		this.label28 = new System.Windows.Forms.Label();
		this.textBox15 = new System.Windows.Forms.TextBox();
		this.radioButton1 = new System.Windows.Forms.RadioButton();
		this.radioButton2 = new System.Windows.Forms.RadioButton();
		this.button2 = new System.Windows.Forms.Button();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.comboBox1 = new System.Windows.Forms.ComboBox();
		this.label21 = new System.Windows.Forms.Label();
		this.menuStrip1.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox3.SuspendLayout();
		base.SuspendLayout();
		this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
		this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.文件ToolStripMenuItem, this.功能ToolStripMenuItem });
		this.menuStrip1.Location = new System.Drawing.Point(0, 0);
		this.menuStrip1.Name = "menuStrip1";
		this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
		this.menuStrip1.Size = new System.Drawing.Size(799, 25);
		this.menuStrip1.TabIndex = 0;
		this.menuStrip1.Text = "menuStrip1";
		this.文件ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.打开YBIToolStripMenuItem, this.保存YBIToolStripMenuItem });
		this.文件ToolStripMenuItem.Name = "文件ToolStripMenuItem";
		this.文件ToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
		this.文件ToolStripMenuItem.Text = "文件";
		this.打开YBIToolStripMenuItem.Name = "打开YBIToolStripMenuItem";
		this.打开YBIToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
		this.打开YBIToolStripMenuItem.Text = "打开YBi.cfg";
		this.打开YBIToolStripMenuItem.Click += new System.EventHandler(打开YBIToolStripMenuItem_Click);
		this.保存YBIToolStripMenuItem.Name = "保存YBIToolStripMenuItem";
		this.保存YBIToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
		this.保存YBIToolStripMenuItem.Text = "保存YBi.cfg";
		this.保存YBIToolStripMenuItem.Click += new System.EventHandler(保存YBIToolStripMenuItem_Click);
		this.功能ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.物品入库ToolStripMenuItem });
		this.功能ToolStripMenuItem.Name = "功能ToolStripMenuItem";
		this.功能ToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
		this.功能ToolStripMenuItem.Text = "功能";
		this.物品入库ToolStripMenuItem.Name = "物品入库ToolStripMenuItem";
		this.物品入库ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
		this.物品入库ToolStripMenuItem.Text = "物品入库";
		this.物品入库ToolStripMenuItem.Click += new System.EventHandler(物品入库ToolStripMenuItem_Click);
		this.listBox1.FormattingEnabled = true;
		this.listBox1.ItemHeight = 12;
		this.listBox1.Location = new System.Drawing.Point(17, 26);
		this.listBox1.Name = "listBox1";
		this.listBox1.Size = new System.Drawing.Size(192, 352);
		this.listBox1.TabIndex = 1;
		this.listBox1.SelectedValueChanged += new System.EventHandler(listBox1_SelectedValueChanged);
		this.groupBox1.Controls.Add(this.listBox1);
		this.groupBox1.Location = new System.Drawing.Point(12, 97);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(225, 399);
		this.groupBox1.TabIndex = 2;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "物品列表";
		this.groupBox2.Controls.Add(this.textBox16);
		this.groupBox2.Controls.Add(this.label22);
		this.groupBox2.Controls.Add(this.label20);
		this.groupBox2.Controls.Add(this.button1);
		this.groupBox2.Controls.Add(this.textBox14);
		this.groupBox2.Controls.Add(this.textBox21);
		this.groupBox2.Controls.Add(this.textBox22);
		this.groupBox2.Controls.Add(this.textBox23);
		this.groupBox2.Controls.Add(this.textBox24);
		this.groupBox2.Controls.Add(this.textBox25);
		this.groupBox2.Controls.Add(this.textBox26);
		this.groupBox2.Controls.Add(this.textBox13);
		this.groupBox2.Controls.Add(this.textBox12);
		this.groupBox2.Controls.Add(this.textBox11);
		this.groupBox2.Controls.Add(this.textBox10);
		this.groupBox2.Controls.Add(this.textBox9);
		this.groupBox2.Controls.Add(this.textBox8);
		this.groupBox2.Controls.Add(this.textBox7);
		this.groupBox2.Controls.Add(this.textBox6);
		this.groupBox2.Controls.Add(this.textBox5);
		this.groupBox2.Controls.Add(this.textBox4);
		this.groupBox2.Controls.Add(this.textBox3);
		this.groupBox2.Controls.Add(this.textBox2);
		this.groupBox2.Controls.Add(this.textBox1);
		this.groupBox2.Controls.Add(this.label25);
		this.groupBox2.Controls.Add(this.label19);
		this.groupBox2.Controls.Add(this.label18);
		this.groupBox2.Controls.Add(this.label17);
		this.groupBox2.Controls.Add(this.label16);
		this.groupBox2.Controls.Add(this.label15);
		this.groupBox2.Controls.Add(this.label14);
		this.groupBox2.Controls.Add(this.label13);
		this.groupBox2.Controls.Add(this.label12);
		this.groupBox2.Controls.Add(this.label11);
		this.groupBox2.Controls.Add(this.label10);
		this.groupBox2.Controls.Add(this.label9);
		this.groupBox2.Controls.Add(this.label8);
		this.groupBox2.Controls.Add(this.label7);
		this.groupBox2.Controls.Add(this.label6);
		this.groupBox2.Controls.Add(this.label5);
		this.groupBox2.Controls.Add(this.label4);
		this.groupBox2.Controls.Add(this.label3);
		this.groupBox2.Controls.Add(this.label2);
		this.groupBox2.Controls.Add(this.label1);
		this.groupBox2.Location = new System.Drawing.Point(265, 97);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(518, 399);
		this.groupBox2.TabIndex = 3;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "物品属性";
		this.textBox16.Location = new System.Drawing.Point(356, 194);
		this.textBox16.Name = "textBox16";
		this.textBox16.Size = new System.Drawing.Size(136, 21);
		this.textBox16.TabIndex = 55;
		this.label22.AutoSize = true;
		this.label22.Location = new System.Drawing.Point(274, 196);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(47, 12);
		this.label22.TabIndex = 54;
		this.label22.Text = "持久力:";
		this.label20.AutoSize = true;
		this.label20.Location = new System.Drawing.Point(274, 269);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(77, 12);
		this.label20.TabIndex = 53;
		this.label20.Text = "注:120字以内";
		this.button1.Location = new System.Drawing.Point(417, 368);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(75, 23);
		this.button1.TabIndex = 52;
		this.button1.Text = "修改";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click);
		this.textBox14.Location = new System.Drawing.Point(356, 288);
		this.textBox14.Multiline = true;
		this.textBox14.Name = "textBox14";
		this.textBox14.Size = new System.Drawing.Size(136, 71);
		this.textBox14.TabIndex = 51;
		this.textBox21.Location = new System.Drawing.Point(356, 163);
		this.textBox21.Name = "textBox21";
		this.textBox21.Size = new System.Drawing.Size(136, 21);
		this.textBox21.TabIndex = 44;
		this.textBox22.Location = new System.Drawing.Point(356, 135);
		this.textBox22.Name = "textBox22";
		this.textBox22.Size = new System.Drawing.Size(136, 21);
		this.textBox22.TabIndex = 43;
		this.textBox23.Location = new System.Drawing.Point(356, 107);
		this.textBox23.Name = "textBox23";
		this.textBox23.Size = new System.Drawing.Size(136, 21);
		this.textBox23.TabIndex = 42;
		this.textBox24.Location = new System.Drawing.Point(356, 79);
		this.textBox24.Name = "textBox24";
		this.textBox24.Size = new System.Drawing.Size(136, 21);
		this.textBox24.TabIndex = 41;
		this.textBox25.Location = new System.Drawing.Point(356, 51);
		this.textBox25.Name = "textBox25";
		this.textBox25.Size = new System.Drawing.Size(136, 21);
		this.textBox25.TabIndex = 40;
		this.textBox26.Location = new System.Drawing.Point(356, 23);
		this.textBox26.Name = "textBox26";
		this.textBox26.Size = new System.Drawing.Size(136, 21);
		this.textBox26.TabIndex = 39;
		this.textBox13.Location = new System.Drawing.Point(108, 350);
		this.textBox13.Name = "textBox13";
		this.textBox13.Size = new System.Drawing.Size(136, 21);
		this.textBox13.TabIndex = 38;
		this.textBox12.Location = new System.Drawing.Point(108, 323);
		this.textBox12.Name = "textBox12";
		this.textBox12.Size = new System.Drawing.Size(136, 21);
		this.textBox12.TabIndex = 37;
		this.textBox11.Location = new System.Drawing.Point(108, 296);
		this.textBox11.Name = "textBox11";
		this.textBox11.Size = new System.Drawing.Size(136, 21);
		this.textBox11.TabIndex = 36;
		this.textBox10.Location = new System.Drawing.Point(108, 269);
		this.textBox10.Name = "textBox10";
		this.textBox10.Size = new System.Drawing.Size(136, 21);
		this.textBox10.TabIndex = 35;
		this.textBox9.Location = new System.Drawing.Point(108, 242);
		this.textBox9.Name = "textBox9";
		this.textBox9.Size = new System.Drawing.Size(136, 21);
		this.textBox9.TabIndex = 34;
		this.textBox8.Location = new System.Drawing.Point(108, 215);
		this.textBox8.Name = "textBox8";
		this.textBox8.Size = new System.Drawing.Size(136, 21);
		this.textBox8.TabIndex = 33;
		this.textBox7.Location = new System.Drawing.Point(108, 188);
		this.textBox7.Name = "textBox7";
		this.textBox7.Size = new System.Drawing.Size(136, 21);
		this.textBox7.TabIndex = 32;
		this.textBox6.Location = new System.Drawing.Point(108, 161);
		this.textBox6.Name = "textBox6";
		this.textBox6.Size = new System.Drawing.Size(136, 21);
		this.textBox6.TabIndex = 31;
		this.textBox5.Location = new System.Drawing.Point(108, 134);
		this.textBox5.Name = "textBox5";
		this.textBox5.Size = new System.Drawing.Size(136, 21);
		this.textBox5.TabIndex = 30;
		this.textBox4.Location = new System.Drawing.Point(108, 107);
		this.textBox4.Name = "textBox4";
		this.textBox4.Size = new System.Drawing.Size(136, 21);
		this.textBox4.TabIndex = 29;
		this.textBox3.Location = new System.Drawing.Point(108, 80);
		this.textBox3.Name = "textBox3";
		this.textBox3.Size = new System.Drawing.Size(136, 21);
		this.textBox3.TabIndex = 28;
		this.textBox2.Location = new System.Drawing.Point(108, 53);
		this.textBox2.Name = "textBox2";
		this.textBox2.Size = new System.Drawing.Size(136, 21);
		this.textBox2.TabIndex = 27;
		this.textBox1.Enabled = false;
		this.textBox1.Location = new System.Drawing.Point(108, 26);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(136, 21);
		this.textBox1.TabIndex = 26;
		this.label25.AutoSize = true;
		this.label25.Location = new System.Drawing.Point(282, 296);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(53, 12);
		this.label25.TabIndex = 24;
		this.label25.Text = "FLD_DES:";
		this.label19.AutoSize = true;
		this.label19.Location = new System.Drawing.Point(274, 161);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(59, 12);
		this.label19.TabIndex = 18;
		this.label19.Text = "FLD_TYPE:";
		this.label18.AutoSize = true;
		this.label18.Location = new System.Drawing.Point(12, 56);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(89, 12);
		this.label18.TabIndex = 17;
		this.label18.Text = "FLD_QUESTITEM:";
		this.label17.AutoSize = true;
		this.label17.Location = new System.Drawing.Point(274, 53);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(59, 12);
		this.label17.TabIndex = 16;
		this.label17.Text = "FLD_WXJD:";
		this.label16.AutoSize = true;
		this.label16.Location = new System.Drawing.Point(274, 26);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(47, 12);
		this.label16.TabIndex = 15;
		this.label16.Text = "FLD_WX:";
		this.label15.AutoSize = true;
		this.label15.Location = new System.Drawing.Point(274, 80);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(47, 12);
		this.label15.TabIndex = 14;
		this.label15.Text = "FLD_EL:";
		this.label14.AutoSize = true;
		this.label14.Location = new System.Drawing.Point(274, 107);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(65, 12);
		this.label14.TabIndex = 13;
		this.label14.Text = "FLD_MONEY:";
		this.label13.AutoSize = true;
		this.label13.Location = new System.Drawing.Point(12, 110);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(47, 12);
		this.label13.TabIndex = 12;
		this.label13.Text = "FLD_NJ:";
		this.label12.AutoSize = true;
		this.label12.Location = new System.Drawing.Point(12, 218);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(47, 12);
		this.label12.TabIndex = 11;
		this.label12.Text = "FLD_DF:";
		this.label11.AutoSize = true;
		this.label11.Location = new System.Drawing.Point(12, 272);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(53, 12);
		this.label11.TabIndex = 10;
		this.label11.Text = "FLD_AT2:";
		this.label10.AutoSize = true;
		this.label10.Location = new System.Drawing.Point(12, 245);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(53, 12);
		this.label10.TabIndex = 9;
		this.label10.Text = "FLD_AT1:";
		this.label9.AutoSize = true;
		this.label9.Location = new System.Drawing.Point(274, 134);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(71, 12);
		this.label9.TabIndex = 8;
		this.label9.Text = "FLD_WEIGHT:";
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(12, 164);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(77, 12);
		this.label8.TabIndex = 7;
		this.label8.Text = "FLD_RESIDE2:";
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(12, 191);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(53, 12);
		this.label7.TabIndex = 6;
		this.label7.Text = "FLD_SEX:";
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(12, 326);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(89, 12);
		this.label6.TabIndex = 5;
		this.label6.Text = "FLD_JOB_LEVEL:";
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(12, 299);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(65, 12);
		this.label5.TabIndex = 4;
		this.label5.Text = "FLD_LEVEL:";
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(12, 137);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(77, 12);
		this.label4.TabIndex = 3;
		this.label4.Text = "FLD_RESIDE1:";
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(12, 353);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(47, 12);
		this.label3.TabIndex = 2;
		this.label3.Text = "FLD_ZX:";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(12, 83);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(59, 12);
		this.label2.TabIndex = 1;
		this.label2.Text = "FLD_NAME:";
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(12, 29);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(53, 12);
		this.label1.TabIndex = 0;
		this.label1.Text = "FLD_PID:";
		this.label27.AutoSize = true;
		this.label27.Location = new System.Drawing.Point(27, 502);
		this.label27.Name = "label27";
		this.label27.Size = new System.Drawing.Size(59, 12);
		this.label27.TabIndex = 4;
		this.label27.Text = "物品总数:";
		this.label28.AutoSize = true;
		this.label28.Location = new System.Drawing.Point(92, 502);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(47, 12);
		this.label28.TabIndex = 5;
		this.label28.Text = "label28";
		this.textBox15.Location = new System.Drawing.Point(267, 17);
		this.textBox15.Name = "textBox15";
		this.textBox15.Size = new System.Drawing.Size(132, 21);
		this.textBox15.TabIndex = 6;
		this.radioButton1.AutoSize = true;
		this.radioButton1.Location = new System.Drawing.Point(420, 18);
		this.radioButton1.Name = "radioButton1";
		this.radioButton1.Size = new System.Drawing.Size(41, 16);
		this.radioButton1.TabIndex = 7;
		this.radioButton1.TabStop = true;
		this.radioButton1.Text = "PID";
		this.radioButton1.UseVisualStyleBackColor = true;
		this.radioButton2.AutoSize = true;
		this.radioButton2.Location = new System.Drawing.Point(467, 18);
		this.radioButton2.Name = "radioButton2";
		this.radioButton2.Size = new System.Drawing.Size(59, 16);
		this.radioButton2.TabIndex = 8;
		this.radioButton2.TabStop = true;
		this.radioButton2.Text = "物品名";
		this.radioButton2.UseVisualStyleBackColor = true;
		this.button2.Location = new System.Drawing.Point(537, 15);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(67, 23);
		this.button2.TabIndex = 9;
		this.button2.Text = "确定";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(button2_Click);
		this.groupBox3.Controls.Add(this.comboBox1);
		this.groupBox3.Controls.Add(this.label21);
		this.groupBox3.Controls.Add(this.button2);
		this.groupBox3.Controls.Add(this.textBox15);
		this.groupBox3.Controls.Add(this.radioButton2);
		this.groupBox3.Controls.Add(this.radioButton1);
		this.groupBox3.Location = new System.Drawing.Point(12, 34);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(771, 48);
		this.groupBox3.TabIndex = 10;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "查找";
		this.comboBox1.FormattingEnabled = true;
		this.comboBox1.Items.AddRange(new object[17]
		{
			"全部", "衣服", "护手", "武器", "靴子", "内甲", "项链", "耳环", "戒指", "披风",
			"灵兽", "石头", "盒子", "符文", "任务物品", "百宝", "其他"
		});
		this.comboBox1.Location = new System.Drawing.Point(88, 15);
		this.comboBox1.Name = "comboBox1";
		this.comboBox1.Size = new System.Drawing.Size(121, 20);
		this.comboBox1.TabIndex = 11;
		this.comboBox1.SelectedValueChanged += new System.EventHandler(comboBox1_SelectedValueChanged);
		this.label21.AutoSize = true;
		this.label21.Location = new System.Drawing.Point(15, 20);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(59, 12);
		this.label21.TabIndex = 10;
		this.label21.Text = "物品类型:";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(799, 523);
		base.Controls.Add(this.groupBox3);
		base.Controls.Add(this.label28);
		base.Controls.Add(this.label27);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.menuStrip1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.menuStrip1;
		base.Name = "YbiForm";
		this.Text = "YBI编辑器";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(YbiForm_FormClosing);
		base.Load += new System.EventHandler(YbiForm_Load);
		this.menuStrip1.ResumeLayout(false);
		this.menuStrip1.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public YbiForm()
	{
		InitializeComponent();
		int num = 0;
		do
		{
			byte_1A24628[num] = (byte)(((uint)(num >> 4) & 1u) | ((uint)(num >> 2) & 0x18u) | ((uint)(num >> 1) & 0x40u) | (uint)(2 * ((num & 3) | (4 * ((num & 4) | (2 * (num & 0xF8)))))));
			num++;
		}
		while (num < 256);
	}

	private void 打开YBIToolStripMenuItem_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "cfg   files   (*.cfg)|*.cfg|All   files   (*.*)|*.*";
		openFileDialog.FilterIndex = 1;
		openFileDialog.RestoreDirectory = true;
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		Stream stream;
		if ((stream = openFileDialog.OpenFile()) != null)
		{
			BinaryReader binaryReader = new BinaryReader(stream);
			using (FileStream fileStream = new FileStream("YBi.cfg.bak", FileMode.Create, FileAccess.Write, FileShare.Read))
			{
				int value = binaryReader.ReadInt32();
				int value2 = binaryReader.ReadInt32();
				fileStream.Write(BitConverter.GetBytes(value), 0, 4);
				fileStream.Write(BitConverter.GetBytes(value2), 0, 4);
				byte[] array = new byte[4];
				while (binaryReader.Read(array, 0, 4) > 0)
				{
					fileStream.Write(BitConverter.GetBytes(YbiDecrypt(BitConverter.ToUInt32(array, 0), 0)), 0, 4);
				}
			}
			stream.Close();
		}
		读物品全();
	}

	private void 读物品全()
	{
		using (FileStream input = new FileStream("YBi.cfg.bak", FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			BinaryReader binaryReader = new BinaryReader(input);
			binaryReader.ReadInt32();
			binaryReader.ReadInt32();
			读取数据(binaryReader, 852, 20000, ref 物品);
			读取数据(binaryReader, 64, 1, ref KEY);
			读取数据(binaryReader, 6736, 1024, ref 武功);
			读取数据(binaryReader, 1388, 1024, ref 气功);
			读取数据(binaryReader, 72, 128, ref 称号);
			读取数据(binaryReader, 64, 2048, ref 屏蔽1);
			读取数据(binaryReader, 128, 2048, ref 屏蔽2);
			读取数据(binaryReader, 7860, 2048, ref NPC);
			读取数据(binaryReader, 16, 6, ref 未知1);
			读取数据(binaryReader, 100, 1024, ref 地图名);
			读取数据(binaryReader, 96, 1024, ref 未知2);
		}
		显示物品名();
	}

	private void 显示物品名()
	{
		ybidate.Clear();
		for (int i = 0; i < 20000; i++)
		{
			int num = 0;
			int fLD_TYPE = 0;
			YbiClass ybiClass = new YbiClass();
			byte[] array = new byte[852];
			Buffer.BlockCopy(物品, i * array.Length, array, 0, array.Length);
			if (BitConverter.ToInt32(array, 0) == 0)
			{
				break;
			}
			string text = Encoding.Default.GetString(array, 8, 64).Replace("\0", string.Empty).Replace('\'', ' ');
			if (text.Length == 0)
			{
				text = "未知物品(待命名)";
			}
			string text2 = Encoding.Default.GetString(array, 156, 256).Replace("\0", string.Empty).Replace('\'', ' ');
			if (text2.Length == 0 || text2 == " ")
			{
				text2 = text;
			}
			int num2 = array[80];
			listBox1.Items.Add(text);
			int num3 = BitConverter.ToInt32(array, 0);
			int num4 = BitConverter.ToInt16(array, 96);
			ybiClass.FLD_PID = num3;
			ybiClass.FLD_Name = text;
			ybiClass.FLD_说明 = text2;
			ybiClass.FLD_ZX = array[73];
			ybiClass.FLD_RESIDE1 = array[74];
			ybiClass.FLD_LEVEL = BitConverter.ToInt16(array, 76);
			ybiClass.FLD_JOB_LEVEL = array[78];
			ybiClass.FLD_SEX = array[79];
			ybiClass.FLD_WEIGHT = BitConverter.ToInt16(array, 82);
			ybiClass.FLD_AT1 = BitConverter.ToInt16(array, 84);
			ybiClass.FLD_AT2 = BitConverter.ToInt16(array, 86);
			ybiClass.FLD_DF = BitConverter.ToInt16(array, 88);
			ybiClass.FLD_NJ = num4;
			ybiClass.FLD_MONEY = BitConverter.ToInt32(array, 100);
			ybiClass.FLD_EL = BitConverter.ToInt16(array, 113);
			ybiClass.FLD_MM1 = BitConverter.ToInt32(array, 108);
			ybiClass.FLD_MM2 = BitConverter.ToInt32(array, 100);
			switch (ybiClass.FLD_RESIDE1)
			{
			case 11:
				ybiClass.FLD_RESIDE1 = 6;
				break;
			case 12:
				ybiClass.FLD_RESIDE1 = 7;
				break;
			case 13:
				ybiClass.FLD_RESIDE1 = 8;
				break;
			case 14:
				ybiClass.FLD_RESIDE1 = 9;
				break;
			case 15:
				ybiClass.FLD_RESIDE1 = 10;
				break;
			case 16:
				ybiClass.FLD_RESIDE1 = 10;
				break;
			case 17:
				ybiClass.FLD_RESIDE1 = 11;
				break;
			case 18:
				ybiClass.FLD_RESIDE1 = 12;
				break;
			case 19:
				ybiClass.FLD_RESIDE1 = 13;
				break;
			}
			switch (num2)
			{
			case 1:
				ybiClass.FLD_RESIDE2 = 1;
				break;
			case 2:
				ybiClass.FLD_RESIDE2 = 2;
				break;
			case 3:
				ybiClass.FLD_RESIDE2 = 4;
				break;
			case 4:
				ybiClass.FLD_RESIDE2 = 5;
				break;
			case 5:
				ybiClass.FLD_RESIDE2 = 6;
				break;
			case 6:
				ybiClass.FLD_RESIDE2 = 7;
				break;
			case 7:
				ybiClass.FLD_RESIDE2 = 8;
				break;
			case 8:
				ybiClass.FLD_RESIDE2 = 10;
				break;
			case 9:
				ybiClass.FLD_RESIDE2 = 12;
				break;
			case 10:
				ybiClass.FLD_RESIDE2 = 16;
				break;
			case 11:
				ybiClass.FLD_RESIDE2 = 18;
				break;
			case 12:
				ybiClass.FLD_RESIDE2 = 16;
				break;
			case 19:
				ybiClass.FLD_RESIDE2 = 19;
				break;
			case 21:
				ybiClass.FLD_RESIDE2 = 14;
				break;
			case 22:
				ybiClass.FLD_RESIDE2 = 15;
				break;
			}
			ybiClass.FLD_WX = BitConverter.ToInt32(array, 412);
			ybiClass.FLD_WXJD = BitConverter.ToInt32(array, 416);
			if (num3 > 900000001 && num3 < 1000000000)
			{
				num = 1;
			}
			ybiClass.FLD_QUESTITEM = num;
			if (num3.ToString().Contains("1008000") || num3.ToString().Contains("16900") || num3.ToString().Contains("26900") || num3.ToString().Contains("1007000"))
			{
				fLD_TYPE = 1;
			}
			ybiClass.FLD_TYPE = fLD_TYPE;
			ybiClass.FLD_QGSLL = BitConverter.ToInt32(array, 412);
			if (num4 != 0)
			{
				string text3 = "2000000";
				switch (num4.ToString().Length)
				{
				case 1:
					text3 = "200000000";
					break;
				case 2:
					text3 = "20000000";
					break;
				case 4:
					text3 = "200000";
					break;
				}
				int.Parse(text3 + num4);
			}
			if (ybiClass.FLD_Name.Contains("升天一式 ") || ybiClass.FLD_Name.Contains("升天二式 ") || ybiClass.FLD_Name.Contains("升天三式 ") || ybiClass.FLD_Name.Contains("升天四式 "))
			{
				ybiClass.FLD_RESIDE2 = 19;
			}
			if (ybiClass.FLD_Name.Contains("气功"))
			{
				ybiClass.FLD_RESIDE2 = 19;
				ybiClass.FLD_MAGIC1 = 0;
				ybiClass.FLD_WXJD = 0;
			}
			if (ybiClass.FLD_Name.Contains("灵宠 "))
			{
				ybiClass.FLD_RESIDE2 = 16;
			}
			if (ybiClass.FLD_Name.Contains("灵宠月兔") || ybiClass.FLD_Name.Contains(" 灵宠龙猫"))
			{
				ybiClass.FLD_RESIDE2 = 16;
			}
			if (ybiClass.FLD_Name.Contains("灵宠小白熊") || ybiClass.FLD_Name.Contains("灵宠龙猫") || ybiClass.FLD_Name.Contains("灵宠小白熊"))
			{
				ybiClass.FLD_RESIDE2 = 16;
			}
			if (ybiClass.FLD_Name.Contains("箱"))
			{
				ybiClass.FLD_RESIDE2 = 17;
			}
			if (ybiClass.FLD_Name.Contains("真-"))
			{
				ybiClass.FLD_TZ = 1;
			}
			if (ybiClass.FLD_Name.Contains("天元") || ybiClass.FLD_Name.Contains("轩舞") || ybiClass.FLD_Name.Contains("浩天"))
			{
				ybiClass.FLD_TZ = 1;
			}
			if (ybiClass.FLD_Name.Contains("邪元") || ybiClass.FLD_Name.Contains("赤夜") || ybiClass.FLD_Name.Contains("魔渊"))
			{
				ybiClass.FLD_TZ = 1;
			}
			if (ybiClass.FLD_Name.Contains("真武圣"))
			{
				ybiClass.FLD_TZ = 1;
			}
			if (ybiClass.FLD_Name.Contains("月光圣"))
			{
				ybiClass.FLD_TZ = 1;
			}
			if (ybiClass.FLD_Name.Contains("真武血"))
			{
				ybiClass.FLD_TZ = 1;
			}
			if (ybiClass.FLD_Name.Contains("月光血"))
			{
				ybiClass.FLD_TZ = 1;
			}
			if (ybiClass.FLD_Name.Contains("未完成"))
			{
				ybiClass.FLD_TZ = 1;
			}
			if (ybiClass.FLD_Name.Contains("神龙"))
			{
				ybiClass.FLD_TZ = 1;
				ybiClass.FLD_NJ = 1000;
			}
			if (ybiClass.FLD_Name.Contains("飞流"))
			{
				ybiClass.FLD_TZ = 1;
				ybiClass.FLD_NJ = 1000;
			}
			if (ybiClass.FLD_Name.Contains("强化石") || ybiClass.FLD_Name.Contains("高级强化石"))
			{
				ybiClass.FLD_SIDE = 1;
			}
			if (ybiClass.FLD_Name.Contains("纹龙") || ybiClass.FLD_Name.Contains("绣龙") || ybiClass.FLD_Name.Contains("金龙"))
			{
				ybiClass.FLD_NJ = 1000;
			}
			if (ybiClass.FLD_Name == "玄武" || ybiClass.FLD_Name == "北天玄武刀" || ybiClass.FLD_Name.Contains("玄武龙啸"))
			{
				ybiClass.FLD_NJ = 1000;
			}
			if (ybiClass.FLD_Name == "青龙" || ybiClass.FLD_Name == "青天青龙剑" || ybiClass.FLD_Name.Contains("青龙缠天"))
			{
				ybiClass.FLD_NJ = 1000;
			}
			if (ybiClass.FLD_Name == "朱雀" || ybiClass.FLD_Name == "南天朱雀弓" || ybiClass.FLD_Name.Contains("朱雀覆火"))
			{
				ybiClass.FLD_NJ = 1000;
			}
			if (ybiClass.FLD_Name == "麒麟" || ybiClass.FLD_Name == "中天麒麟枪" || ybiClass.FLD_Name.Contains("麒麟踏宇"))
			{
				ybiClass.FLD_NJ = 1000;
			}
			if (ybiClass.FLD_Name == "白虎" || ybiClass.FLD_Name == "西天白虎扇" || ybiClass.FLD_Name.Contains("虎扇吞日"))
			{
				ybiClass.FLD_NJ = 1000;
			}
			if (ybiClass.FLD_Name == "鬼牙" || ybiClass.FLD_Name == "玄天鬼牙刃" || ybiClass.FLD_Name.Contains("天兆鬼牙"))
			{
				ybiClass.FLD_NJ = 1000;
			}
			if (ybiClass.FLD_Name == "鳳凰" || ybiClass.FLD_Name == "齐天凤凰琴" || ybiClass.FLD_Name.Contains("凤凰栾鸣"))
			{
				ybiClass.FLD_NJ = 1000;
			}
			ybiClass.FLD_MAGIC1 = 0;
			ybiClass.FLD_SIDE = ((num == 1) ? 1 : 0);
			ybiClass.FLD_MAGIC2 = 0;
			ybiClass.FLD_MAGIC3 = 0;
			ybiClass.FLD_MAGIC4 = 0;
			ybiClass.FLD_MAGIC5 = 0;
			ybiClass.FLD_byte = array;
			if (!ybidate.ContainsKey(num3))
			{
				ybidate.TryAdd(num3, ybiClass);
			}
		}
		label28.Text = listBox1.Items.Count.ToString();
	}

	private void 保存YBIToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			if (listBox1.Items.Count == 0)
			{
				MessageBox.Show("请先打开Ybi.cfg文件!", "提示");
				return;
			}
			using (FileStream fileStream = new FileStream("YBi.cfg.bak", FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				using FileStream fileStream2 = new FileStream("YBi.cfg1.bak", FileMode.Create, FileAccess.Write, FileShare.Read);
				using BinaryReader binaryReader = new BinaryReader(fileStream);
				fileStream2.Write(BitConverter.GetBytes(binaryReader.ReadInt32()), 0, 4);
				fileStream2.Write(BitConverter.GetBytes(binaryReader.ReadInt32()), 0, 4);
				int num = 8;
				fileStream2.Seek(8L, SeekOrigin.Begin);
				foreach (YbiClass value in ybidate.Values)
				{
					byte[] fLD_byte = value.FLD_byte;
					byte[] bytes = Encoding.Default.GetBytes(value.FLD_Name + "\0");
					byte[] bytes2 = Encoding.Default.GetBytes(value.FLD_说明 + "\0");
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_PID), 0, fLD_byte, 0, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_JOB_LEVEL), 0, fLD_byte, 78, 1);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_ZX), 0, fLD_byte, 73, 1);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_RESIDE1), 0, fLD_byte, 74, 1);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_LEVEL), 0, fLD_byte, 76, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_SEX), 0, fLD_byte, 79, 1);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_RESIDE2), 0, fLD_byte, 80, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_WEIGHT), 0, fLD_byte, 82, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_AT1), 0, fLD_byte, 84, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_AT2), 0, fLD_byte, 86, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_DF), 0, fLD_byte, 88, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_NJ), 0, fLD_byte, 96, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_MONEY), 0, fLD_byte, 100, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_EL), 0, fLD_byte, 113, 2);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_WX), 0, fLD_byte, 372, 4);
					Buffer.BlockCopy(BitConverter.GetBytes(value.FLD_WXJD), 0, fLD_byte, 376, 4);
					Buffer.BlockCopy(bytes, 0, fLD_byte, 8, bytes.Length);
					Buffer.BlockCopy(bytes2, 0, fLD_byte, 156, bytes2.Length);
					fileStream2.Write(fLD_byte, 0, fLD_byte.Length);
					num += 852;
				}
				fileStream.Seek(num, SeekOrigin.Begin);
				byte[] array = new byte[4];
				while (binaryReader.Read(array, 0, 4) > 0)
				{
					fileStream2.Write(array, 0, array.Length);
				}
			}
			生成新的文件ybi();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString(), "错误");
		}
	}

	private void 生成新的文件ybi()
	{
		try
		{
			using (FileStream input = new FileStream("YBi.cfg1.bak", FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				using FileStream fileStream = new FileStream("YBiNew.cfg", FileMode.Create, FileAccess.Write, FileShare.Read);
				BinaryReader binaryReader = new BinaryReader(input);
				fileStream.Write(BitConverter.GetBytes(binaryReader.ReadInt32()), 0, 4);
				fileStream.Write(BitConverter.GetBytes(binaryReader.ReadInt32()), 0, 4);
				byte[] array = new byte[4];
				while (binaryReader.Read(array, 0, 4) > 0)
				{
					fileStream.Write(BitConverter.GetBytes(YbiDecrypt(BitConverter.ToUInt32(array, 0), 1)), 0, 4);
				}
			}
			MessageBox.Show("完成,新的文件为'YBiNew.cfg'", "提示");
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString(), "错误");
		}
	}

	private YbiClass getitem(string name)
	{
		foreach (YbiClass value in ybidate.Values)
		{
			if (value.FLD_Name == name)
			{
				return value;
			}
		}
		return null;
	}

	private YbiClass getitem(int pid)
	{
		foreach (YbiClass value in ybidate.Values)
		{
			if (value.FLD_PID == pid)
			{
				return value;
			}
		}
		return null;
	}

	public static int YbiDecrypt(uint pValue, int inlen)
	{
		int num = 0;
		int num2 = 0;
		while (pValue != 0)
		{
			int num3 = (int)pValue & -2;
			int num4 = (int)(pValue - num3);
			pValue >>= 1;
			if (num4 > 0)
			{
				int num5 = ((inlen != 0) ? key[num2 + 32] : key[num2]);
				num += num4 << num5;
			}
			num2++;
		}
		return num;
	}

	public void 读取数据(BinaryReader tdbReader, int Size, int Count, ref byte[] 数据)
	{
		for (int i = 0; i < Count; i++)
		{
			byte[] array = new byte[Size];
			tdbReader.Read(array, 0, array.Length);
			Buffer.BlockCopy(array, 0, 数据, i * array.Length, array.Length);
		}
	}

	private void YbiForm_Load(object sender, EventArgs e)
	{
		label28.Text = "0";
		radioButton1.Checked = true;
		comboBox1.SelectedText = "全部";
	}

	private void listBox1_SelectedValueChanged(object sender, EventArgs e)
	{
		YbiClass ybiClass = getitem(listBox1.SelectedItem.ToString());
		if (ybiClass != null)
		{
			textBox1.Text = ybiClass.FLD_PID.ToString();
			textBox2.Text = ybiClass.FLD_QUESTITEM.ToString();
			textBox3.Text = ybiClass.FLD_Name;
			textBox4.Text = ybiClass.FLD_NJ.ToString();
			textBox5.Text = ybiClass.FLD_RESIDE1.ToString();
			textBox6.Text = ybiClass.FLD_RESIDE2.ToString();
			textBox7.Text = ybiClass.FLD_SEX.ToString();
			textBox8.Text = ybiClass.FLD_DF.ToString();
			textBox9.Text = ybiClass.FLD_AT1.ToString();
			textBox10.Text = ybiClass.FLD_AT2.ToString();
			textBox11.Text = ybiClass.FLD_LEVEL.ToString();
			textBox12.Text = ybiClass.FLD_JOB_LEVEL.ToString();
			textBox13.Text = ybiClass.FLD_ZX.ToString();
			textBox14.Text = ybiClass.FLD_说明;
			textBox21.Text = ybiClass.FLD_TYPE.ToString();
			textBox22.Text = ybiClass.FLD_WEIGHT.ToString();
			textBox23.Text = ybiClass.FLD_MONEY.ToString();
			textBox24.Text = ybiClass.FLD_EL.ToString();
			textBox25.Text = ybiClass.FLD_WXJD.ToString();
			textBox26.Text = ybiClass.FLD_WX.ToString();
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (listBox1.Items.Count == 0)
		{
			MessageBox.Show("请先打开Ybi.cfg文件!", "提示");
			return;
		}
		if (textBox1.Text.Length == 0)
		{
			MessageBox.Show("请先选择要修改的物品!", "提示");
			return;
		}
		if (textBox14.Text.Length > 120)
		{
			MessageBox.Show("装备说明不能超过120个文字!");
			return;
		}
		if (textBox3.Text.Length > 15)
		{
			MessageBox.Show("装备名称不能超过15个文字!");
			return;
		}
		YbiClass ybiClass = getitem(int.Parse(textBox1.Text));
		if (ybiClass != null)
		{
			ybiClass.FLD_QUESTITEM = int.Parse(textBox2.Text);
			ybiClass.FLD_Name = textBox3.Text;
			ybiClass.FLD_NJ = int.Parse(textBox4.Text);
			ybiClass.FLD_RESIDE1 = int.Parse(textBox5.Text);
			ybiClass.FLD_RESIDE2 = int.Parse(textBox6.Text);
			ybiClass.FLD_SEX = int.Parse(textBox7.Text);
			ybiClass.FLD_DF = int.Parse(textBox8.Text);
			ybiClass.FLD_AT1 = int.Parse(textBox9.Text);
			ybiClass.FLD_AT2 = int.Parse(textBox10.Text);
			ybiClass.FLD_LEVEL = int.Parse(textBox11.Text);
			ybiClass.FLD_JOB_LEVEL = int.Parse(textBox12.Text);
			ybiClass.FLD_ZX = int.Parse(textBox13.Text);
			ybiClass.FLD_说明 = textBox14.Text;
			ybiClass.FLD_TYPE = int.Parse(textBox21.Text);
			ybiClass.FLD_WEIGHT = int.Parse(textBox22.Text);
			ybiClass.FLD_MONEY = int.Parse(textBox23.Text);
			ybiClass.FLD_EL = int.Parse(textBox24.Text);
			ybiClass.FLD_WXJD = int.Parse(textBox25.Text);
			ybiClass.FLD_WX = int.Parse(textBox26.Text);
			MessageBox.Show("修改成功!");
		}
		else
		{
			MessageBox.Show("查找物品出错!");
		}
	}

	private void 物品入库ToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			if (listBox1.Items.Count == 0)
			{
				MessageBox.Show("请先打开Ybi.cfg文件!", "提示");
				return;
			}
			int fLD_MAGIC = 0;
			int num = 0;
			foreach (YbiClass value in ybidate.Values)
			{
				if (value.FLD_PID > 900000001 && value.FLD_PID < 1000000000)
				{
					if (value.FLD_LEVEL > 1)
					{
						value.FLD_QUESTITEM = 0;
						value.FLD_SIDE = 0;
					}
					else
					{
						value.FLD_QUESTITEM = 1;
						value.FLD_SIDE = 1;
					}
				}
				else
				{
					value.FLD_SIDE = 0;
					value.FLD_QUESTITEM = 0;
				}
				if (value.FLD_PID > 1000000166 && value.FLD_PID < 1000000178)
				{
					value.FLD_SIDE = 1;
				}
				if (value.FLD_Name.Contains("肉"))
				{
					value.FLD_SIDE = 1;
				}
				if (value.FLD_Name.Contains("灵兽宝珠"))
				{
					value.FLD_RESIDE2 = 17;
					value.FLD_TYPE = 0;
				}
				if (value.FLD_Name.Contains("强化"))
				{
					value.FLD_SIDE = 1;
					value.FLD_MAGIC1 = 0;
					value.FLD_WXJD = 0;
				}
				if ((value.FLD_Name.Contains("箭") || value.FLD_Name.Contains("回城") || value.FLD_说明.Contains("材料")) && !value.FLD_Name.Contains("箭破残阳") && !value.FLD_Name.Contains("石"))
				{
					value.FLD_SIDE = 1;
				}
				if (value.FLD_Name.Contains("箭"))
				{
					value.FLD_RESIDE2 = 13;
				}
				if (value.FLD_Name.Contains("鞍"))
				{
					value.FLD_RESIDE2 = 5;
				}
				if (value.FLD_Name.Contains("璀璨耀石"))
				{
					value.FLD_SIDE = 1;
				}
				if (value.FLD_Name.Contains("石") || value.FLD_Name.Contains("魂结晶"))
				{
					value.FLD_SIDE = 1;
				}
				if (value.FLD_Name.Contains("晶石碎片"))
				{
					value.FLD_SIDE = 1;
				}
				if (value.FLD_PID > 1000000713 && value.FLD_PID < 1000000996)
				{
					value.FLD_SIDE = 1;
				}
				if (value.FLD_PID > 1000000122 && value.FLD_PID < 1000000188)
				{
					value.FLD_SIDE = 1;
				}
				if (value.FLD_PID > 1000000312 && value.FLD_PID < 1000000321)
				{
					value.FLD_RESIDE2 = 1792;
				}
				if (value.FLD_Name.Contains("药") || value.FLD_Name.Contains("玫瑰") || value.FLD_Name.Contains("参") || value.FLD_Name.Contains("丹"))
				{
					value.FLD_SIDE = 1;
				}
				if (value.FLD_Name.Contains("盒") || value.FLD_Name.Contains("箱"))
				{
					value.FLD_RESIDE2 = 17;
				}
				if (value.FLD_Name.Contains("武功秘传"))
				{
					value.FLD_RESIDE2 = 1792;
					value.FLD_MAGIC1 = 0;
					value.FLD_WXJD = 0;
					value.FLD_WX = 0;
				}
				if (value.FLD_Name.Contains("武功秘籍"))
				{
					value.FLD_RESIDE2 = 1792;
					value.FLD_MAGIC1 = 0;
					value.FLD_WXJD = 0;
					value.FLD_WX = 0;
				}
				if (value.FLD_Name.Contains("武功秘传"))
				{
					value.FLD_RESIDE2 = 1792;
					value.FLD_MAGIC1 = 0;
					value.FLD_WXJD = 0;
					value.FLD_WX = 0;
				}
				if (value.FLD_Name.Contains("失传的秘籍("))
				{
					value.FLD_RESIDE2 = 1792;
					value.FLD_MAGIC1 = 0;
					value.FLD_WXJD = 0;
					value.FLD_WX = 0;
				}
				if (value.FLD_Name.Contains("武功秘笈"))
				{
					value.FLD_RESIDE2 = 1792;
					value.FLD_MAGIC1 = 0;
					value.FLD_WXJD = 0;
					value.FLD_WX = 0;
				}
				if (value.FLD_LEVEL >= 130 && value.FLD_RESIDE2 == 4)
				{
					value.FLD_TZ = 1;
				}
				if (value.FLD_LEVEL >= 130 && value.FLD_RESIDE2 == 1)
				{
					value.FLD_TZ = 1;
				}
				if (value.FLD_LEVEL >= 130 && value.FLD_RESIDE2 == 5)
				{
					value.FLD_TZ = 1;
				}
				if (value.FLD_LEVEL >= 130 && value.FLD_RESIDE2 == 2)
				{
					value.FLD_TZ = 1;
				}
				if (value.FLD_LEVEL >= 130 && value.FLD_RESIDE2 == 6)
				{
					value.FLD_TZ = 1;
				}
				if (value.FLD_PID == 1008000569)
				{
					value.FLD_LEVEL = 1;
				}
				value.FLD_TYPE = ((value.FLD_PID.ToString().Contains("1008000") || value.FLD_PID.ToString().Contains("16900") || value.FLD_PID.ToString().Contains("26900") || value.FLD_PID.ToString().Contains("1007000")) ? 6 : 0);
				value.FLD_MAGIC1 = fLD_MAGIC;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				DataTable dBToDataTable = DBA.GetDBToDataTable("SELECT  * FROM TBL_XWWL_ITEM  WHERE  FLD_PID = " + value.FLD_PID, "PublicDb");
				if (dBToDataTable != null)
				{
					if (dBToDataTable.Rows.Count == 0)
					{
						DBA.ExeSqlCommand(string.Format("INSERT INTO TBL_XWWL_ITEM (FLD_PID,FLD_NAME,FLD_RESIDE1,FLD_RESIDE2,FLD_SEX,FLD_DF,FLD_AT1,FLD_AT2,FLD_LEVEL,FLD_JOB_LEVEL,FLD_ZX,FLD_MONEY,FLD_WEIGHT,FLD_DES,FLD_WX,FLD_WXJD,FLD_EL,FLD_QUESTITEM,FLD_NJ,FLD_TYPE,FLD_MAGIC1,FLD_MAGIC2,FLD_MAGIC3,FLD_MAGIC4,FLD_MAGIC5,FLD_SIDE,FLD_NEED_FIGHTEXP,FLD_RECYCLE_MONEY,FLD_SALE_MONEY,FLD_UP_LEVEL,FLD_SERIES,FLD_LOCK,FLD_INTEGRATION,FLD_NEED_MONEY,FLD_ZBSJ,FLD_YCDF,FLD_YCAT,FLD_YCHP,FLD_YCJY,FLD_ZBHS,FLD_YCQG,FLD_DFBFB,FLD_ATBFB)  VALUES  ({0},  '{1}',  {2},  {3},{4},  {5},  {6},  {7},  {8},  {9},  {10},  {11},  {12},'{13}',{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},'{34}',{35},{36},{37},{38},'{39}',{40},{41},{42})", value.FLD_PID, value.FLD_Name, value.FLD_RESIDE1, value.FLD_RESIDE2, value.FLD_SEX, value.FLD_DF, value.FLD_AT1, value.FLD_AT2, value.FLD_LEVEL, value.FLD_JOB_LEVEL, value.FLD_ZX, value.FLD_MONEY, value.FLD_WEIGHT, value.FLD_说明, value.FLD_WX, value.FLD_WXJD, value.FLD_EL, value.FLD_QUESTITEM, value.FLD_NJ, value.FLD_TYPE, value.FLD_MAGIC1, 0, 0, 0, 0, value.FLD_SIDE, value.FLD_QGSLL, value.FLD_MM1, value.FLD_MM2, value.FLD_TZ, num2, num3, num4, num5, "YBI新增", 0, 0, 0, 0, "不可回收", 0, 0, 0), "PublicDb");
						num++;
					}
					dBToDataTable.Clear();
					dBToDataTable.Dispose();
				}
			}
			MessageBox.Show("完成,共增加新物品" + num, "提示");
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.ToString(), "错误");
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		if (listBox1.Items.Count == 0)
		{
			MessageBox.Show("请先打开Ybi.cfg文件!", "提示");
			return;
		}
		if (textBox15.Text.Length == 0)
		{
			MessageBox.Show("请先输入要查询的内容!", "提示");
			return;
		}
		if (radioButton1.Checked)
		{
			try
			{
				YbiClass ybiClass = getitem(Convert.ToInt32(textBox15.Text));
				if (ybiClass != null)
				{
					textBox1.Text = ybiClass.FLD_PID.ToString();
					textBox2.Text = ybiClass.FLD_QUESTITEM.ToString();
					textBox3.Text = ybiClass.FLD_Name;
					textBox4.Text = ybiClass.FLD_NJ.ToString();
					textBox5.Text = ybiClass.FLD_RESIDE1.ToString();
					textBox6.Text = ybiClass.FLD_RESIDE2.ToString();
					textBox7.Text = ybiClass.FLD_SEX.ToString();
					textBox8.Text = ybiClass.FLD_DF.ToString();
					textBox9.Text = ybiClass.FLD_AT1.ToString();
					textBox10.Text = ybiClass.FLD_AT2.ToString();
					textBox11.Text = ybiClass.FLD_LEVEL.ToString();
					textBox12.Text = ybiClass.FLD_JOB_LEVEL.ToString();
					textBox13.Text = ybiClass.FLD_ZX.ToString();
					textBox14.Text = ybiClass.FLD_说明;
					textBox21.Text = ybiClass.FLD_TYPE.ToString();
					textBox22.Text = ybiClass.FLD_WEIGHT.ToString();
					textBox23.Text = ybiClass.FLD_MONEY.ToString();
					textBox24.Text = ybiClass.FLD_EL.ToString();
					textBox25.Text = ybiClass.FLD_WXJD.ToString();
					textBox26.Text = ybiClass.FLD_WX.ToString();
					for (int i = 0; i < listBox1.Items.Count; i++)
					{
						if (listBox1.Items[i].Equals(textBox3.Text))
						{
							listBox1.SetSelected(i, value: true);
							break;
						}
					}
				}
				else
				{
					MessageBox.Show("无此物品,请检查PID是否正确！", "提示");
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), "错误");
				return;
			}
		}
		if (radioButton2.Checked)
		{
			try
			{
				YbiClass ybiClass2 = getitem(textBox15.Text);
				if (ybiClass2 != null)
				{
					textBox1.Text = ybiClass2.FLD_PID.ToString();
					textBox2.Text = ybiClass2.FLD_QUESTITEM.ToString();
					textBox3.Text = ybiClass2.FLD_Name;
					textBox4.Text = ybiClass2.FLD_NJ.ToString();
					textBox5.Text = ybiClass2.FLD_RESIDE1.ToString();
					textBox6.Text = ybiClass2.FLD_RESIDE2.ToString();
					textBox7.Text = ybiClass2.FLD_SEX.ToString();
					textBox8.Text = ybiClass2.FLD_DF.ToString();
					textBox9.Text = ybiClass2.FLD_AT1.ToString();
					textBox10.Text = ybiClass2.FLD_AT2.ToString();
					textBox11.Text = ybiClass2.FLD_LEVEL.ToString();
					textBox12.Text = ybiClass2.FLD_JOB_LEVEL.ToString();
					textBox13.Text = ybiClass2.FLD_ZX.ToString();
					textBox14.Text = ybiClass2.FLD_说明;
					textBox21.Text = ybiClass2.FLD_TYPE.ToString();
					textBox22.Text = ybiClass2.FLD_WEIGHT.ToString();
					textBox23.Text = ybiClass2.FLD_MONEY.ToString();
					textBox24.Text = ybiClass2.FLD_EL.ToString();
					textBox25.Text = ybiClass2.FLD_WXJD.ToString();
					textBox26.Text = ybiClass2.FLD_WX.ToString();
				}
				else
				{
					MessageBox.Show("无此物品,请检查物品名是否正确！", "提示");
				}
				return;
			}
			catch (Exception ex2)
			{
				MessageBox.Show(ex2.ToString(), "错误");
				return;
			}
		}
		MessageBox.Show("请选择查询的类型", "提示");
	}

	private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
	{
		string text = comboBox1.SelectedItem.ToString();
		if (1 == 0)
		{
		}
		int num = text switch
		{
			"灵兽" => 15, 
			"任务物品" => 1000, 
			"其他" => 2000, 
			"盒子" => 17, 
			"武器" => 4, 
			"衣服" => 1, 
			"全部" => 3000, 
			"项链" => 7, 
			"戒指" => 10, 
			"护手" => 2, 
			"耳环" => 8, 
			"符文" => 18, 
			"披风" => 12, 
			"石头" => 16, 
			"靴子" => 5, 
			"内甲" => 6, 
			"百宝" => 4000, 
			_ => 3000, 
		};
		if (1 == 0)
		{
		}
		int num2 = num;
		listBox1.Items.Clear();
		switch (num2)
		{
		case 1000:
			foreach (YbiClass value in ybidate.Values)
			{
				if (value.FLD_PID > 900000001 && value.FLD_PID < 1000000000)
				{
					listBox1.Items.Add(value.FLD_Name);
				}
			}
			break;
		case 1:
			foreach (YbiClass value2 in ybidate.Values)
			{
				if (value2.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value2.FLD_Name);
				}
			}
			break;
		case 2:
			foreach (YbiClass value3 in ybidate.Values)
			{
				if (value3.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value3.FLD_Name);
				}
			}
			break;
		case 4:
			foreach (YbiClass value4 in ybidate.Values)
			{
				if (value4.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value4.FLD_Name);
				}
			}
			break;
		case 5:
			foreach (YbiClass value5 in ybidate.Values)
			{
				if (value5.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value5.FLD_Name);
				}
			}
			break;
		case 6:
			foreach (YbiClass value6 in ybidate.Values)
			{
				if (value6.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value6.FLD_Name);
				}
			}
			break;
		case 7:
			foreach (YbiClass value7 in ybidate.Values)
			{
				if (value7.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value7.FLD_Name);
				}
			}
			break;
		case 8:
			foreach (YbiClass value8 in ybidate.Values)
			{
				if (value8.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value8.FLD_Name);
				}
			}
			break;
		case 10:
			foreach (YbiClass value9 in ybidate.Values)
			{
				if (value9.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value9.FLD_Name);
				}
			}
			break;
		case 12:
			foreach (YbiClass value10 in ybidate.Values)
			{
				if (value10.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value10.FLD_Name);
				}
			}
			break;
		case 15:
			foreach (YbiClass value11 in ybidate.Values)
			{
				if (value11.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value11.FLD_Name);
				}
			}
			break;
		case 16:
			foreach (YbiClass value12 in ybidate.Values)
			{
				if (value12.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value12.FLD_Name);
				}
			}
			break;
		case 17:
			foreach (YbiClass value13 in ybidate.Values)
			{
				if (value13.FLD_PID == 1000000001 || value13.FLD_PID == 1000000251 || value13.FLD_PID == 1000000250 || value13.FLD_PID == 1000000071 || value13.FLD_PID == 1000000006 || value13.FLD_PID == 1000000005 || value13.FLD_PID == 1000000026 || value13.FLD_PID == 1000000023 || value13.FLD_PID == 1000000008 || value13.FLD_PID == 1000000003 || value13.FLD_PID == 1000000002)
				{
					listBox1.Items.Add(value13.FLD_Name);
				}
			}
			break;
		case 18:
			foreach (YbiClass value14 in ybidate.Values)
			{
				if (value14.FLD_RESIDE2 == num2)
				{
					listBox1.Items.Add(value14.FLD_Name);
				}
			}
			break;
		default:
			foreach (YbiClass value15 in ybidate.Values)
			{
				if (value15.FLD_RESIDE2 != 1 && value15.FLD_RESIDE2 != 2 && value15.FLD_RESIDE2 != 4 && value15.FLD_RESIDE2 != 5 && value15.FLD_RESIDE2 != 6 && value15.FLD_RESIDE2 != 7 && value15.FLD_RESIDE2 != 8 && value15.FLD_RESIDE2 != 10 && value15.FLD_RESIDE2 != 12 && value15.FLD_RESIDE2 != 15 && value15.FLD_RESIDE2 != 16 && value15.FLD_RESIDE2 != 17 && value15.FLD_RESIDE2 != 18 && value15.FLD_PID != 1000000001 && value15.FLD_PID != 1000000251 && value15.FLD_PID != 1000000250 && value15.FLD_PID != 1000000071 && value15.FLD_PID != 1000000006 && value15.FLD_PID != 1000000005 && value15.FLD_PID != 1000000026 && value15.FLD_PID != 1000000023 && value15.FLD_PID != 1000000008 && value15.FLD_PID != 1000000003 && value15.FLD_PID != 1000000002 && (value15.FLD_PID <= 900000001 || value15.FLD_PID >= 1000000000) && value15.FLD_TYPE != 6)
				{
					listBox1.Items.Add(value15.FLD_Name);
				}
			}
			break;
		case 4000:
			foreach (YbiClass value16 in ybidate.Values)
			{
				if (value16.FLD_TYPE == 6)
				{
					listBox1.Items.Add(value16.FLD_Name);
				}
			}
			break;
		case 3000:
		{
			using (IEnumerator<YbiClass> enumerator = ybidate.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					listBox1.Items.Add(enumerator.Current.FLD_Name);
				}
			}
			break;
		}
		}
		label28.Text = listBox1.Items.Count.ToString();
	}

	private void YbiForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (ybidate != null)
			{
				ybidate.Clear();
			}
			物品 = null;
			KEY = null;
			武功 = null;
			气功 = null;
			称号 = null;
			屏蔽1 = null;
			屏蔽2 = null;
			NPC = null;
			未知1 = null;
			地图名 = null;
			未知2 = null;
		}
		catch (Exception)
		{
		}
	}
}
