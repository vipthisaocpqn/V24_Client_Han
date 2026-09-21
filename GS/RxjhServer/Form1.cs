using ClassLibrary;
using NLua;
using RxjhServer.bbg;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;
using RxjhServer.Network;
using RxjhTool;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using ToolGM;
using YulgangServer.RxjhServer.TMTool;

namespace RxjhServer;

public class Form1 : Form
{
    private static List<TxtClass> txt = new List<TxtClass>();

    private static int kjdx = 300;

    private static readonly Font GraphHeaderFont = new Font("Segoe UI", 9F, FontStyle.Bold);

    private System.Timers.Timer 狮子吼 = new System.Timers.Timer(21000.0);

    private DateTime sj = DateTime.Now;

    private System.Timers.Timer 复查IP用户;

    private int 自动公告ID;

    private static World world;

    private Thread thThreadRead;

    private static Thread timerThread;

    private Listener l;

    private bool runn;

    private StatusStrip statusStrip1;

    private ToolStripStatusLabel statusLabel1;

    private ToolStripStatusLabel statusLabel2;

    private MainMenu mainMenu1;

    private MenuItem menuItem1;

    private MenuItem menuItem3;

    private MenuItem menuItem4;

    private MenuItem menuItem5;

    private MenuItem menuItem6;

    private MenuItem menuItem7;

    private ImageList imageList1;

    private MenuItem menuItem8;

    private MenuItem menuItem9;

    private MenuItem menuItem10;

    private MenuItem menuItem11;

    private MenuItem menuItem12;

    private MenuItem menuItem13;

    private MenuItem menuItem14;

    private ToolStripStatusLabel statusLabel3;

    private MenuItem menuItem15;

    private MenuItem menuItem16;

    private MenuItem menuItem17;

    private ToolStripStatusLabel statusLabel4;

    private ToolStripStatusLabel statusLabel5;

    private MenuItem menuItem18;

    private MenuItem menuItem19;

    private MenuItem menuItem20;

    private FlickerFreePanel GraphPanel;

    private System.Windows.Forms.Timer timer1;

    private MenuItem menuItem21;

    private MenuItem menuItem22;

    private MenuItem menuItem23;

    private ToolStrip toolStrip1;

    private ToolStripTextBox toolStripTextBox1;

    private ToolStripButton toolStripButton1;

    private ToolStripTextBox toolStripTextBox2;

    private ToolStripComboBox toolStripComboBox1;

    private ToolStripButton toolStripButton2;

    private ToolStripSeparator toolStripSeparator1;

    private ToolStripButton toolStripButton3;

    private ToolStripSeparator toolStripSeparator2;

    private ToolStripButton toolStripButton4;

    private ToolStripLabel toolStripLabel1;

    private ToolStripLabel toolStripLabel2;

    private ToolStripLabel toolStripLabel3;

    private ToolStripSeparator toolStripSeparator3;

    private ToolStripLabel toolStripLabelSpring;

    private ToolStripControlHost toolStripHost;

    private MenuItem menuItem25;

    private MenuItem menuItem26;

    private ToolStripComboBox toolStripComboBox2;

    private MenuItem menuItem27;

    private MenuItem menuItem28;

    private MenuItem menuItem30;

    private MenuItem menuItem32;

    private MenuItem menuItem37;

    private MenuItem menuItem38;

    private MenuItem menuItem39;

    private MenuItem menuItem40;

    private MenuItem menuItem42;

    private MenuItem menuItem43;

    private MenuItem menuItem44;

    private MenuItem menuItem45;

    private MenuItem menuItem24;

    private MenuItem menuItem49;

    private MenuItem menuItem50;

    private MenuItem menuItem52;

    private MenuItem menuItem46;

    private MenuItem menuItem48;

    private MenuItem menuItem53;

    private MenuItem menuItem55;

    private MenuItem menuItem47;

    private MenuItem menuItem56;

    private MenuItem menuItem31;

    private MenuItem menuItem60;

    private MenuItem menuItem61;

    private MenuItem menuItem62;

    private MenuItem menuItem63;

    private MenuItem menuItem51;

    private MenuItem menuItem59;

    private MenuItem menuItem64;

    private MenuItem menuItem65;

    private MenuItem menuItem66;

    private MenuItem menuItem67;

    private MenuItem menuItem41;

    private MenuItem menuItem68;

    private MenuItem menuItem69;

    private MenuItem menuItem70;

    private MenuItem menuItem71;

    private MenuItem menuItem72;

    private MenuItem menuItem73;

    private MenuItem menuItem74;

    private MenuItem menuItem75;

    private MenuItem menuItem76;

    private MenuItem menuItem77;

    private MenuItem menuItem78;

    private MenuItem menuItem79;

    private MenuItem menuItem80;

    private MenuItem menuItem81;

    private MenuItem menuItem82;

    private MenuItem menuItem83;

    private MenuItem menuItem85;

    private MenuItem menuItem86;

    private MenuItem menuItem88;

    private MenuItem menuItem89;

    private MenuItem menuItem90;

    private MenuItem menuItem91;

    private MenuItem menuItem92;

    private MenuItem menuItem93;

    private MenuItem menuItem54;

    private MenuItem menuItem95;

    private MenuItem menuItem58;

    private MenuItem menuItem96;

    private MenuItem menuItem97;

    private MenuItem menuItem98;

    private MenuItem menuItem99;

    private MenuItem menuItem100;

    private MenuItem menuItem101;

    private MenuItem menuItem33;

    private MenuItem menuItem34;

    private MenuItem menuItem35;

    private MenuItem menuItem36;

    private MenuItem menuItem57;

    private MenuItem menuItem102;

    private MenuItem menuItem103;

    private MenuItem menuItem104;

    private MenuItem menuItem2;

    private MenuItem menuItem29;

    private MenuItem menuItem87;

    private MenuItem menuItem105;

    private MenuItem menuItem106;

    private MenuItem menuItem107;

    private MenuItem menuItem108;

    private MenuItem menuItem109;

    private MenuItem menuItem110;

    private MenuItem menuItem111;

    private MenuItem menuItem112;

    private MenuItem menuItem113;

    private MenuItem menuItem114;

    private MenuItem menuItem115;

    private MenuItem menuItem116;

    private MenuItem menuItem117;

    private MenuItem menuItem118;

    private MenuItem menuItem119;

    private MenuItem menuItem120;

    private MenuItem menuItem121;

    private MenuItem menuItem122;

    private MenuItem menuItem123;

    private MenuItem menuItem124;

    private MenuItem menuItem125;

    private MenuItem menuItem126;

    private MenuItem menuItem127;

    private MenuItem menuItem84;
    private RichTextBox richTextBox;
    private CheckBox checkBox_ShowTextNew;
    private MenuItem menuItem94;
    private IContainer components;

    public Form1()
    {
        InitializeComponent();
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.mainMenu1 = new System.Windows.Forms.MainMenu(this.components);
            this.menuItem1 = new System.Windows.Forms.MenuItem();
            this.menuItem32 = new System.Windows.Forms.MenuItem();
            this.menuItem3 = new System.Windows.Forms.MenuItem();
            this.menuItem17 = new System.Windows.Forms.MenuItem();
            this.menuItem31 = new System.Windows.Forms.MenuItem();
            this.menuItem2 = new System.Windows.Forms.MenuItem();
            this.menuItem29 = new System.Windows.Forms.MenuItem();
            this.menuItem87 = new System.Windows.Forms.MenuItem();
            this.menuItem72 = new System.Windows.Forms.MenuItem();
            this.menuItem85 = new System.Windows.Forms.MenuItem();
            this.menuItem86 = new System.Windows.Forms.MenuItem();
            this.menuItem88 = new System.Windows.Forms.MenuItem();
            this.menuItem91 = new System.Windows.Forms.MenuItem();
            this.menuItem54 = new System.Windows.Forms.MenuItem();
            this.menuItem4 = new System.Windows.Forms.MenuItem();
            this.menuItem5 = new System.Windows.Forms.MenuItem();
            this.menuItem27 = new System.Windows.Forms.MenuItem();
            this.menuItem37 = new System.Windows.Forms.MenuItem();
            this.menuItem20 = new System.Windows.Forms.MenuItem();
            this.menuItem38 = new System.Windows.Forms.MenuItem();
            this.menuItem19 = new System.Windows.Forms.MenuItem();
            this.menuItem15 = new System.Windows.Forms.MenuItem();
            this.menuItem18 = new System.Windows.Forms.MenuItem();
            this.menuItem21 = new System.Windows.Forms.MenuItem();
            this.menuItem26 = new System.Windows.Forms.MenuItem();
            this.menuItem48 = new System.Windows.Forms.MenuItem();
            this.menuItem55 = new System.Windows.Forms.MenuItem();
            this.menuItem47 = new System.Windows.Forms.MenuItem();
            this.menuItem106 = new System.Windows.Forms.MenuItem();
            this.menuItem60 = new System.Windows.Forms.MenuItem();
            this.menuItem61 = new System.Windows.Forms.MenuItem();
            this.menuItem62 = new System.Windows.Forms.MenuItem();
            this.menuItem63 = new System.Windows.Forms.MenuItem();
            this.menuItem65 = new System.Windows.Forms.MenuItem();
            this.menuItem66 = new System.Windows.Forms.MenuItem();
            this.menuItem67 = new System.Windows.Forms.MenuItem();
            this.menuItem70 = new System.Windows.Forms.MenuItem();
            this.menuItem71 = new System.Windows.Forms.MenuItem();
            this.menuItem79 = new System.Windows.Forms.MenuItem();
            this.menuItem81 = new System.Windows.Forms.MenuItem();
            this.menuItem93 = new System.Windows.Forms.MenuItem();
            this.menuItem34 = new System.Windows.Forms.MenuItem();
            this.menuItem104 = new System.Windows.Forms.MenuItem();
            this.menuItem105 = new System.Windows.Forms.MenuItem();
            this.menuItem108 = new System.Windows.Forms.MenuItem();
            this.menuItem125 = new System.Windows.Forms.MenuItem();
            this.menuItem6 = new System.Windows.Forms.MenuItem();
            this.menuItem7 = new System.Windows.Forms.MenuItem();
            this.menuItem30 = new System.Windows.Forms.MenuItem();
            this.menuItem28 = new System.Windows.Forms.MenuItem();
            this.menuItem8 = new System.Windows.Forms.MenuItem();
            this.menuItem22 = new System.Windows.Forms.MenuItem();
            this.menuItem23 = new System.Windows.Forms.MenuItem();
            this.menuItem9 = new System.Windows.Forms.MenuItem();
            this.menuItem25 = new System.Windows.Forms.MenuItem();
            this.menuItem10 = new System.Windows.Forms.MenuItem();
            this.menuItem11 = new System.Windows.Forms.MenuItem();
            this.menuItem12 = new System.Windows.Forms.MenuItem();
            this.menuItem13 = new System.Windows.Forms.MenuItem();
            this.menuItem50 = new System.Windows.Forms.MenuItem();
            this.menuItem14 = new System.Windows.Forms.MenuItem();
            this.menuItem16 = new System.Windows.Forms.MenuItem();
            this.menuItem39 = new System.Windows.Forms.MenuItem();
            this.menuItem42 = new System.Windows.Forms.MenuItem();
            this.menuItem43 = new System.Windows.Forms.MenuItem();
            this.menuItem44 = new System.Windows.Forms.MenuItem();
            this.menuItem45 = new System.Windows.Forms.MenuItem();
            this.menuItem24 = new System.Windows.Forms.MenuItem();
            this.menuItem52 = new System.Windows.Forms.MenuItem();
            this.menuItem46 = new System.Windows.Forms.MenuItem();
            this.menuItem53 = new System.Windows.Forms.MenuItem();
            this.menuItem41 = new System.Windows.Forms.MenuItem();
            this.menuItem68 = new System.Windows.Forms.MenuItem();
            this.menuItem80 = new System.Windows.Forms.MenuItem();
            this.menuItem82 = new System.Windows.Forms.MenuItem();
            this.menuItem83 = new System.Windows.Forms.MenuItem();
            this.menuItem89 = new System.Windows.Forms.MenuItem();
            this.menuItem90 = new System.Windows.Forms.MenuItem();
            this.menuItem92 = new System.Windows.Forms.MenuItem();
            this.menuItem33 = new System.Windows.Forms.MenuItem();
            this.menuItem35 = new System.Windows.Forms.MenuItem();
            this.menuItem36 = new System.Windows.Forms.MenuItem();
            this.menuItem109 = new System.Windows.Forms.MenuItem();
            this.menuItem112 = new System.Windows.Forms.MenuItem();
            this.menuItem127 = new System.Windows.Forms.MenuItem();
            this.menuItem40 = new System.Windows.Forms.MenuItem();
            this.menuItem49 = new System.Windows.Forms.MenuItem();
            this.menuItem69 = new System.Windows.Forms.MenuItem();
            this.menuItem73 = new System.Windows.Forms.MenuItem();
            this.menuItem74 = new System.Windows.Forms.MenuItem();
            this.menuItem76 = new System.Windows.Forms.MenuItem();
            this.menuItem57 = new System.Windows.Forms.MenuItem();
            this.menuItem103 = new System.Windows.Forms.MenuItem();
            this.menuItem110 = new System.Windows.Forms.MenuItem();
            this.menuItem111 = new System.Windows.Forms.MenuItem();
            this.menuItem122 = new System.Windows.Forms.MenuItem();
            this.menuItem123 = new System.Windows.Forms.MenuItem();
            this.menuItem126 = new System.Windows.Forms.MenuItem();
            this.menuItem56 = new System.Windows.Forms.MenuItem();
            this.menuItem51 = new System.Windows.Forms.MenuItem();
            this.menuItem59 = new System.Windows.Forms.MenuItem();
            this.menuItem64 = new System.Windows.Forms.MenuItem();
            this.menuItem75 = new System.Windows.Forms.MenuItem();
            this.menuItem58 = new System.Windows.Forms.MenuItem();
            this.menuItem96 = new System.Windows.Forms.MenuItem();
            this.menuItem97 = new System.Windows.Forms.MenuItem();
            this.menuItem98 = new System.Windows.Forms.MenuItem();
            this.menuItem99 = new System.Windows.Forms.MenuItem();
            this.menuItem100 = new System.Windows.Forms.MenuItem();
            this.menuItem101 = new System.Windows.Forms.MenuItem();
            this.menuItem113 = new System.Windows.Forms.MenuItem();
            this.menuItem114 = new System.Windows.Forms.MenuItem();
            this.menuItem115 = new System.Windows.Forms.MenuItem();
            this.menuItem116 = new System.Windows.Forms.MenuItem();
            this.menuItem117 = new System.Windows.Forms.MenuItem();
            this.menuItem118 = new System.Windows.Forms.MenuItem();
            this.menuItem119 = new System.Windows.Forms.MenuItem();
            this.menuItem120 = new System.Windows.Forms.MenuItem();
            this.menuItem124 = new System.Windows.Forms.MenuItem();
            this.menuItem77 = new System.Windows.Forms.MenuItem();
            this.menuItem78 = new System.Windows.Forms.MenuItem();
            this.menuItem107 = new System.Windows.Forms.MenuItem();
            this.menuItem95 = new System.Windows.Forms.MenuItem();
            this.menuItem84 = new System.Windows.Forms.MenuItem();
            this.menuItem102 = new System.Windows.Forms.MenuItem();
            this.menuItem121 = new System.Windows.Forms.MenuItem();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel3 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabelSpring = new System.Windows.Forms.ToolStripLabel();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripComboBox2 = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripTextBox2 = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripComboBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.checkBox_ShowTextNew = new System.Windows.Forms.CheckBox();
            this.GraphPanel = new RxjhServer.FlickerFreePanel();
            this.richTextBox = new System.Windows.Forms.RichTextBox();
            this.menuItem94 = new System.Windows.Forms.MenuItem();
            this.toolStripHost = new System.Windows.Forms.ToolStripControlHost(this.checkBox_ShowTextNew);
            this.toolStrip1.SuspendLayout();
            this.GraphPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.White;
            this.statusStrip1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel1,
            this.statusLabel2,
            this.statusLabel3,
            this.statusLabel4,
            this.statusLabel5});
            this.statusStrip1.Location = new System.Drawing.Point(0, 651);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(8, 2, 14, 3);
            this.statusStrip1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.statusStrip1.ShowItemToolTips = true;
            this.statusStrip1.SizingGrip = true;
            this.statusStrip1.Size = new System.Drawing.Size(784, 22);
            this.statusStrip1.TabIndex = 6;
            // 
            // statusLabel1
            // 
            this.statusLabel1.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.statusLabel1.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusLabel1.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.statusLabel1.Name = "statusLabel1";
            this.statusLabel1.Size = new System.Drawing.Size(300, 16);
            this.statusLabel1.Text = "Kết nối: 0   Online: 0";
            // 
            // statusLabel2
            // 
            this.statusLabel2.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.statusLabel2.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusLabel2.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.statusLabel2.Name = "statusLabel2";
            this.statusLabel2.Size = new System.Drawing.Size(180, 16);
            this.statusLabel2.Text = "Vật phẩm: 0   Quái: 0";
            // 
            // statusLabel3
            // 
            this.statusLabel3.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.statusLabel3.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusLabel3.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.statusLabel3.Name = "statusLabel3";
            this.statusLabel3.Size = new System.Drawing.Size(200, 16);
            this.statusLabel3.Text = "Nhận: 0B/s   Gửi: 0B/s";
            // 
            // statusLabel4
            // 
            this.statusLabel4.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.statusLabel4.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusLabel4.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.statusLabel4.Name = "statusLabel4";
            this.statusLabel4.Size = new System.Drawing.Size(120, 16);
            this.statusLabel4.Text = "Uptime: 0s";
            // 
            // statusLabel5
            // 
            this.statusLabel5.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.statusLabel5.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusLabel5.Margin = new System.Windows.Forms.Padding(0, 1, 3, 1);
            this.statusLabel5.Name = "statusLabel5";
            this.statusLabel5.Size = new System.Drawing.Size(140, 16);
            this.statusLabel5.Text = "Cổng xác thực: -";
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // mainMenu1
            // 
            this.mainMenu1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem1,
            this.menuItem4,
            this.menuItem6,
            this.menuItem40,
            this.menuItem56,
            this.menuItem113,
            this.menuItem77});
            // 
            // menuItem1
            // 
            this.menuItem1.Index = 0;
            this.menuItem1.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem32,
            this.menuItem3,
            this.menuItem17,
            this.menuItem31,
            this.menuItem2,
            this.menuItem29,
            this.menuItem87,
            this.menuItem72,
            this.menuItem85,
            this.menuItem86,
            this.menuItem88,
            this.menuItem91,
            this.menuItem54});
            this.menuItem1.Text = "Dịch Vụ";
            // 
            // menuItem32
            // 
            this.menuItem32.Index = 0;
            this.menuItem32.Text = "Bắt đầu dịch vụ đăng nhập";
            this.menuItem32.Click += new System.EventHandler(this.menuItem32_Click);
            // 
            // menuItem3
            // 
            this.menuItem3.Index = 1;
            this.menuItem3.Text = "Dừng dịch vụ đăng nhập";
            this.menuItem3.Click += new System.EventHandler(this.menuItem3_Click);
            // 
            // menuItem17
            // 
            this.menuItem17.Index = 2;
            this.menuItem17.Text = "Nhân vật lưu trữ";
            this.menuItem17.Click += new System.EventHandler(this.menuItem17_Click);
            // 
            // menuItem31
            // 
            this.menuItem31.Index = 3;
            this.menuItem31.Text = "Lưu tất cả";
            this.menuItem31.Click += new System.EventHandler(this.menuItem31_Click_1);
            // 
            // menuItem2
            // 
            this.menuItem2.Index = 4;
            this.menuItem2.Text = "Cấm PK theo kênh";
            this.menuItem2.Click += new System.EventHandler(this.menuItem2_Click);
            // 
            // menuItem29
            // 
            this.menuItem29.Index = 5;
            this.menuItem29.Text = "Cấm mở cửa hàng theo kênh";
            this.menuItem29.Click += new System.EventHandler(this.menuItem29_Click);
            // 
            // menuItem87
            // 
            this.menuItem87.Index = 6;
            this.menuItem87.Text = "Cấm giao dịch theo kênh";
            this.menuItem87.Click += new System.EventHandler(this.menuItem87_Click);
            // 
            // menuItem72
            // 
            this.menuItem72.Index = 7;
            this.menuItem72.Text = "Bật cảnh tuyết rơi";
            this.menuItem72.Click += new System.EventHandler(this.menuItem72_Click);
            // 
            // menuItem85
            // 
            this.menuItem85.Index = 8;
            this.menuItem85.Text = "Bật thông báo lỗi tấn công";
            this.menuItem85.Click += new System.EventHandler(this.menuItem85_Click);
            // 
            // menuItem86
            // 
            this.menuItem86.Index = 9;
            this.menuItem86.Text = "Bật thông báo rơi đồ";
            this.menuItem86.Click += new System.EventHandler(this.menuItem86_Click);
            // 
            // menuItem88
            // 
            this.menuItem88.Index = 10;
            this.menuItem88.Text = "Bật thông báo lỗi khác";
            this.menuItem88.Click += new System.EventHandler(this.menuItem88_Click);
            // 
            // menuItem91
            // 
            this.menuItem91.Index = 11;
            this.menuItem91.Text = "Có bật khuyến mãi hoàn tiền không";
            this.menuItem91.Click += new System.EventHandler(this.menuItem91_Click);
            // 
            // menuItem54
            // 
            this.menuItem54.Index = 12;
            this.menuItem54.Text = "Có bật chức năng xóa nhân vật không";
            this.menuItem54.Click += new System.EventHandler(this.menuItem54_Click);
            // 
            // menuItem4
            // 
            this.menuItem4.Index = 1;
            this.menuItem4.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem5,
            this.menuItem27,
            this.menuItem37,
            this.menuItem20,
            this.menuItem38,
            this.menuItem19,
            this.menuItem15,
            this.menuItem18,
            this.menuItem21,
            this.menuItem26,
            this.menuItem48,
            this.menuItem55,
            this.menuItem47,
            this.menuItem106,
            this.menuItem60,
            this.menuItem61,
            this.menuItem62,
            this.menuItem63,
            this.menuItem65,
            this.menuItem66,
            this.menuItem67,
            this.menuItem70,
            this.menuItem71,
            this.menuItem79,
            this.menuItem81,
            this.menuItem93,
            this.menuItem34,
            this.menuItem104,
            this.menuItem105,
            this.menuItem108,
            this.menuItem125});
            this.menuItem4.Text = "Kiểm Soát";
            // 
            // menuItem5
            // 
            this.menuItem5.Index = 0;
            this.menuItem5.Text = "Người dùng";
            this.menuItem5.Click += new System.EventHandler(this.menuItem5_Click);
            // 
            // menuItem27
            // 
            this.menuItem27.Index = 1;
            this.menuItem27.Text = "Tổ đội";
            this.menuItem27.Click += new System.EventHandler(this.menuItem27_Click);
            // 
            // menuItem37
            // 
            this.menuItem37.Index = 2;
            this.menuItem37.Text = "Vật phẩm trên mặt đất";
            this.menuItem37.Click += new System.EventHandler(this.menuItem37_Click);
            // 
            // menuItem20
            // 
            this.menuItem20.Checked = true;
            this.menuItem20.Index = 3;
            this.menuItem20.Text = "Hiển thị lịch sử";
            this.menuItem20.Click += new System.EventHandler(this.menuItem20_Click);
            // 
            // menuItem38
            // 
            this.menuItem38.Index = 4;
            this.menuItem38.Text = "Hiển thị rơi đồ";
            this.menuItem38.Click += new System.EventHandler(this.menuItem38_Click);
            // 
            // menuItem19
            // 
            this.menuItem19.Index = 5;
            this.menuItem19.Text = "Ghi nhật ký";
            this.menuItem19.Click += new System.EventHandler(this.menuItem19_Click);
            // 
            // menuItem15
            // 
            this.menuItem15.Index = 6;
            this.menuItem15.Text = "Ghi gói dữ liệu";
            this.menuItem15.Click += new System.EventHandler(this.menuItem15_Click);
            // 
            // menuItem18
            // 
            this.menuItem18.Index = 7;
            this.menuItem18.Text = "Xác thực máy chủ";
            this.menuItem18.Click += new System.EventHandler(this.menuItem18_Click);
            // 
            // menuItem21
            // 
            this.menuItem21.Checked = true;
            this.menuItem21.Index = 8;
            this.menuItem21.Text = "Kiểm tra sao chép";
            this.menuItem21.Click += new System.EventHandler(this.menuItem21_Click);
            // 
            // menuItem26
            // 
            this.menuItem26.Index = 9;
            this.menuItem26.Text = "Kiểm tra SQL";
            this.menuItem26.Click += new System.EventHandler(this.menuItem26_Click);
            // 
            // menuItem48
            // 
            this.menuItem48.Index = 10;
            this.menuItem48.Text = "Điều khiển NPC";
            this.menuItem48.Click += new System.EventHandler(this.menuItem48_Click);
            // 
            // menuItem55
            // 
            this.menuItem55.Index = 11;
            this.menuItem55.Text = "Điều khiển đá";
            this.menuItem55.Click += new System.EventHandler(this.menuItem55_Click);
            // 
            // menuItem47
            // 
            this.menuItem47.Index = 12;
            this.menuItem47.Text = "Điều khiển Khí Công";
            this.menuItem47.Click += new System.EventHandler(this.menuItem47_Click);
            // 
            // menuItem106
            // 
            this.menuItem106.Checked = true;
            this.menuItem106.Index = 13;
            this.menuItem106.Text = "Tự động dọn dẹp bộ nhớ";
            this.menuItem106.Click += new System.EventHandler(this.menuItem106_Click);
            // 
            // menuItem60
            // 
            this.menuItem60.Index = 14;
            this.menuItem60.Text = "仙魔大战  未开";
            this.menuItem60.Click += new System.EventHandler(this.menuItem60_Click);
            // 
            // menuItem61
            // 
            this.menuItem61.Index = 15;
            this.menuItem61.Text = "Công thành chiến: Chưa mở";
            this.menuItem61.Click += new System.EventHandler(this.menuItem61_Click);
            // 
            // menuItem62
            // 
            this.menuItem62.Index = 16;
            this.menuItem62.Text = "Chiến tranh bang: Chưa mở";
            this.menuItem62.Click += new System.EventHandler(this.menuItem62_Click);
            // 
            // menuItem63
            // 
            this.menuItem63.Index = 17;
            this.menuItem63.Text = "Võ lâm huyết chiến: Chưa mở";
            this.menuItem63.Click += new System.EventHandler(this.menuItem63_Click);
            // 
            // menuItem65
            // 
            this.menuItem65.Index = 18;
            this.menuItem65.Text = "异口同声  未开";
            this.menuItem65.Click += new System.EventHandler(this.menuItem65_Click);
            // 
            // menuItem66
            // 
            this.menuItem66.Index = 19;
            this.menuItem66.Text = "全服双倍  未开";
            this.menuItem66.Click += new System.EventHandler(this.menuItem66_Click);
            // 
            // menuItem67
            // 
            this.menuItem67.Index = 20;
            this.menuItem67.Text = "Người chơi may mắn: Chưa mở";
            this.menuItem67.Click += new System.EventHandler(this.menuItem67_Click);
            // 
            // menuItem70
            // 
            this.menuItem70.Index = 21;
            this.menuItem70.Text = "Boss công thành: Chưa mở";
            this.menuItem70.Click += new System.EventHandler(this.menuItem70_Click);
            // 
            // menuItem71
            // 
            this.menuItem71.Index = 22;
            this.menuItem71.Text = "World Boss: Chưa mở";
            this.menuItem71.Click += new System.EventHandler(this.menuItem71_Click);
            // 
            // menuItem79
            // 
            this.menuItem79.Index = 23;
            this.menuItem79.Text = "Thế lực chiến: Chưa mở";
            this.menuItem79.Click += new System.EventHandler(this.menuItem79_Click);
            // 
            // menuItem81
            // 
            this.menuItem81.Index = 24;
            this.menuItem81.Text = "Boss ngoài bản đồ: Chưa mở";
            this.menuItem81.Click += new System.EventHandler(this.menuItem81_Click);
            // 
            // menuItem93
            // 
            this.menuItem93.Index = 25;
            this.menuItem93.Text = "Bất tử sau khi chết: Chưa mở";
            this.menuItem93.Click += new System.EventHandler(this.menuItem93_Click);
            // 
            // menuItem34
            // 
            this.menuItem34.Index = 26;
            this.menuItem34.Text = "Tích điểm khi tham gia đấu võ: Chưa mở";
            this.menuItem34.Click += new System.EventHandler(this.menuItem34_Click);
            // 
            // menuItem104
            // 
            this.menuItem104.Index = 27;
            this.menuItem104.Text = "Bao lì xì trời rơi: Chưa mở";
            this.menuItem104.Click += new System.EventHandler(this.menuItem104_Click);
            // 
            // menuItem105
            // 
            this.menuItem105.Index = 28;
            this.menuItem105.Text = "Trung Lý Nam Lâm: Chưa mở";
            this.menuItem105.Click += new System.EventHandler(this.menuItem105_Click);
            // 
            // menuItem108
            // 
            this.menuItem108.Index = 29;
            this.menuItem108.Text = "Đại loạn đấu: Chưa mở";
            this.menuItem108.Click += new System.EventHandler(this.menuItem108_Click);
            // 
            // menuItem125
            // 
            this.menuItem125.Index = 30;
            this.menuItem125.Text = "Đấu võ cực hạn: Chưa mở";
            this.menuItem125.Click += new System.EventHandler(this.menuItem125_Click);
            // 
            // menuItem6
            // 
            this.menuItem6.Index = 2;
            this.menuItem6.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem7,
            this.menuItem30,
            this.menuItem28,
            this.menuItem8,
            this.menuItem22,
            this.menuItem23,
            this.menuItem9,
            this.menuItem25,
            this.menuItem10,
            this.menuItem11,
            this.menuItem12,
            this.menuItem13,
            this.menuItem50,
            this.menuItem14,
            this.menuItem16,
            this.menuItem39,
            this.menuItem42,
            this.menuItem43,
            this.menuItem44,
            this.menuItem45,
            this.menuItem24,
            this.menuItem52,
            this.menuItem46,
            this.menuItem53,
            this.menuItem41,
            this.menuItem68,
            this.menuItem80,
            this.menuItem82,
            this.menuItem83,
            this.menuItem89,
            this.menuItem90,
            this.menuItem92,
            this.menuItem33,
            this.menuItem35,
            this.menuItem36,
            this.menuItem109,
            this.menuItem112,
            this.menuItem127});
            this.menuItem6.Text = "Reload Cơ Sở Dữ Liệu";
            // 
            // menuItem7
            // 
            this.menuItem7.Index = 0;
            this.menuItem7.Text = "Reload toàn bộ cấu hình";
            this.menuItem7.Click += new System.EventHandler(this.menuItem7_Click);
            // 
            // menuItem30
            // 
            this.menuItem30.Index = 1;
            this.menuItem30.Text = "Reload TBL_XWWL_KONGFU";
            this.menuItem30.Click += new System.EventHandler(this.menuItem30_Click);
            // 
            // menuItem28
            // 
            this.menuItem28.Index = 2;
            this.menuItem28.Text = "Reload XWWL_kill";
            this.menuItem28.Click += new System.EventHandler(this.menuItem28_Click);
            // 
            // menuItem8
            // 
            this.menuItem8.Index = 3;
            this.menuItem8.Text = "Reload TBL_XWWL_NPC";
            this.menuItem8.Click += new System.EventHandler(this.menuItem8_Click);
            // 
            // menuItem22
            // 
            this.menuItem22.Index = 4;
            this.menuItem22.Text = "Reload TBL_XWWL_MONSTER";
            this.menuItem22.Click += new System.EventHandler(this.menuItem22_Click);
            // 
            // menuItem23
            // 
            this.menuItem23.Index = 5;
            this.menuItem23.Text = "Reload TBL_XWWL_BossDROP";
            this.menuItem23.Click += new System.EventHandler(this.menuItem23_Click);
            // 
            // menuItem9
            // 
            this.menuItem9.Index = 6;
            this.menuItem9.Text = "Reload TBL_XWWL_DROP";
            this.menuItem9.Click += new System.EventHandler(this.menuItem9_Click);
            // 
            // menuItem25
            // 
            this.menuItem25.Index = 7;
            this.menuItem25.Text = "Reload TBL_XWWL_DROP_GS";
            this.menuItem25.Click += new System.EventHandler(this.menuItem25_Click);
            // 
            // menuItem10
            // 
            this.menuItem10.Index = 8;
            this.menuItem10.Text = "Reload TBL_XWWL_OPEN";
            this.menuItem10.Click += new System.EventHandler(this.menuItem10_Click);
            // 
            // menuItem11
            // 
            this.menuItem11.Index = 9;
            this.menuItem11.Text = "Reload TBL_XWWL_ITEM";
            this.menuItem11.Click += new System.EventHandler(this.menuItem11_Click);
            // 
            // menuItem12
            // 
            this.menuItem12.Index = 10;
            this.menuItem12.Text = "Reload TBL_XWWL_SELL";
            this.menuItem12.Click += new System.EventHandler(this.menuItem12_Click);
            // 
            // menuItem13
            // 
            this.menuItem13.Index = 11;
            this.menuItem13.Text = "Reload TBL_XWWL_VOME";
            this.menuItem13.Click += new System.EventHandler(this.menuItem13_Click);
            // 
            // menuItem50
            // 
            this.menuItem50.Index = 12;
            this.menuItem50.Text = "Reload TBL_XWWL_MAP";
            this.menuItem50.Click += new System.EventHandler(this.menuItem50_Click);
            // 
            // menuItem14
            // 
            this.menuItem14.Index = 13;
            this.menuItem14.Text = "Reload TBL_XWWL_Gg";
            this.menuItem14.Click += new System.EventHandler(this.menuItem14_Click);
            // 
            // menuItem16
            // 
            this.menuItem16.Index = 14;
            this.menuItem16.Text = "Reload config.ini";
            this.menuItem16.Click += new System.EventHandler(this.menuItem16_Click);
            // 
            // menuItem39
            // 
            this.menuItem39.Index = 15;
            this.menuItem39.Text = "Reload Script";
            this.menuItem39.Click += new System.EventHandler(this.menuItem39_Click);
            // 
            // menuItem42
            // 
            this.menuItem42.Index = 16;
            this.menuItem42.Text = "Reload 制作物品列表";
            this.menuItem42.Click += new System.EventHandler(this.menuItem42_Click);
            // 
            // menuItem43
            // 
            this.menuItem43.Index = 17;
            this.menuItem43.Text = "Reload ITEMSELL";
            this.menuItem43.Click += new System.EventHandler(this.menuItem43_Click);
            // 
            // menuItem44
            // 
            this.menuItem44.Index = 18;
            this.menuItem44.Text = "Reload ITMECLSS";
            this.menuItem44.Click += new System.EventHandler(this.menuItem44_Click);
            // 
            // menuItem45
            // 
            this.menuItem45.Index = 19;
            this.menuItem45.Text = "Reload 等级奖励";
            this.menuItem45.Click += new System.EventHandler(this.menuItem45_Click);
            // 
            // menuItem24
            // 
            this.menuItem24.Index = 20;
            this.menuItem24.Text = "Reload 物品兑换";
            this.menuItem24.Click += new System.EventHandler(this.menuItem24_Click);
            // 
            // menuItem52
            // 
            this.menuItem52.Index = 21;
            this.menuItem52.Text = "Reload TBL_XWWL_MISSION";
            this.menuItem52.Click += new System.EventHandler(this.menuItem52_Click);
            // 
            // menuItem46
            // 
            this.menuItem46.Index = 22;
            this.menuItem46.Text = "Reload TBL_XWWL_SKILL";
            this.menuItem46.Click += new System.EventHandler(this.menuItem46_Click);
            // 
            // menuItem53
            // 
            this.menuItem53.Index = 23;
            this.menuItem53.Text = "Reload TBL_XWWL_STONE";
            this.menuItem53.Click += new System.EventHandler(this.menuItem53_Click);
            // 
            // menuItem41
            // 
            this.menuItem41.Index = 24;
            this.menuItem41.Text = "Reload TBL_装备洗髓";
            this.menuItem41.Click += new System.EventHandler(this.menuItem41_Click_1);
            // 
            // menuItem68
            // 
            this.menuItem68.Index = 25;
            this.menuItem68.Text = "Reload TBL_英雄职业武器";
            this.menuItem68.Click += new System.EventHandler(this.menuItem68_Click);
            // 
            // menuItem80
            // 
            this.menuItem80.Index = 26;
            this.menuItem80.Text = "Reload TBL_XWWL_攻城BOSS";
            this.menuItem80.Click += new System.EventHandler(this.menuItem80_Click);
            // 
            // menuItem82
            // 
            this.menuItem82.Index = 27;
            this.menuItem82.Text = "Reload quái vật trong phụ bản hoạt động";
            this.menuItem82.Click += new System.EventHandler(this.menuItem82_Click);
            // 
            // menuItem83
            // 
            this.menuItem83.Index = 28;
            this.menuItem83.Text = "Reload 物品回收";
            this.menuItem83.Click += new System.EventHandler(this.menuItem83_Click);
            // 
            // menuItem89
            // 
            this.menuItem89.Index = 29;
            this.menuItem89.Text = "Reload nạp tích lũy";
            this.menuItem89.Click += new System.EventHandler(this.menuItem89_Click);
            // 
            // menuItem90
            // 
            this.menuItem90.Index = 30;
            this.menuItem90.Text = "Reload 假人等级奖励";
            this.menuItem90.Click += new System.EventHandler(this.menuItem90_Click);
            // 
            // menuItem92
            // 
            this.menuItem92.Index = 31;
            this.menuItem92.Text = "Reload bản đồ vượt ải";
            this.menuItem92.Click += new System.EventHandler(this.menuItem92_Click);
            // 
            // menuItem33
            // 
            this.menuItem33.Index = 32;
            this.menuItem33.Text = "Reload phần thưởng tích điểm";
            this.menuItem33.Click += new System.EventHandler(this.menuItem33_Click);
            // 
            // menuItem35
            // 
            this.menuItem35.Index = 33;
            this.menuItem35.Text = "Reload TBL_XWWL_职业参数";
            this.menuItem35.Click += new System.EventHandler(this.menuItem35_Click);
            // 
            // menuItem36
            // 
            this.menuItem36.Index = 34;
            this.menuItem36.Text = "Reload TBL_XWWL_强化参数";
            this.menuItem36.Click += new System.EventHandler(this.menuItem36_Click_1);
            // 
            // menuItem109
            // 
            this.menuItem109.Index = 35;
            this.menuItem109.Text = "Reload phần thưởng đại loạn đấu";
            this.menuItem109.Click += new System.EventHandler(this.menuItem109_Click);
            // 
            // menuItem112
            // 
            this.menuItem112.Index = 36;
            this.menuItem112.Text = "Reload TBL_假人出售物品";
            this.menuItem112.Click += new System.EventHandler(this.menuItem112_Click);
            // 
            // menuItem127
            // 
            this.menuItem127.Index = 37;
            this.menuItem127.Text = "Reload tổ hợp đạo cụ";
            this.menuItem127.Click += new System.EventHandler(this.menuItem127_Click);
            // 
            // menuItem40
            // 
            this.menuItem40.Index = 3;
            this.menuItem40.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem49,
            this.menuItem69,
            this.menuItem73,
            this.menuItem74,
            this.menuItem76,
            this.menuItem57,
            this.menuItem103,
            this.menuItem110,
            this.menuItem111,
            this.menuItem122,
            this.menuItem123,
            this.menuItem126,
            this.menuItem94});
            this.menuItem40.Text = "Công Cụ";
            this.menuItem40.Click += new System.EventHandler(this.menuItem40_Click);
            // 
            // menuItem49
            // 
            this.menuItem49.Index = 0;
            this.menuItem49.Text = "Trình chỉnh sửa YBI";
            this.menuItem49.Click += new System.EventHandler(this.menuItem49_Click);
            // 
            // menuItem69
            // 
            this.menuItem69.Index = 1;
            this.menuItem69.Text = "Công cụ GM phiên bản cũ";
            this.menuItem69.Click += new System.EventHandler(this.menuItem69_Click);
            // 
            // menuItem73
            // 
            this.menuItem73.Index = 2;
            this.menuItem73.Text = "Tự động chỉnh sửa thông báo";
            this.menuItem73.Click += new System.EventHandler(this.menuItem73_Click);
            // 
            // menuItem74
            // 
            this.menuItem74.Index = 3;
            this.menuItem74.Text = "Tham số di chuyển theo thời gian thực";
            this.menuItem74.Click += new System.EventHandler(this.menuItem74_Click);
            // 
            // menuItem76
            // 
            this.menuItem76.Index = 4;
            this.menuItem76.Text = "Di chuyển toàn bộ sang kênh khác";
            this.menuItem76.Click += new System.EventHandler(this.menuItem76_Click);
            // 
            // menuItem57
            // 
            this.menuItem57.Index = 5;
            this.menuItem57.Text = "Công cụ GM phiên bản mới";
            this.menuItem57.Click += new System.EventHandler(this.menuItem57_Click);
            // 
            // menuItem103
            // 
            this.menuItem103.Index = 6;
            this.menuItem103.Text = "Tải dữ liệu xếp hạng nạp tiền";
            this.menuItem103.Click += new System.EventHandler(this.menuItem103_Click);
            // 
            // menuItem110
            // 
            this.menuItem110.Index = 7;
            this.menuItem110.Text = "Thiết Lập x2 Phân Bổ Kinh Nghiệm";
            this.menuItem110.Click += new System.EventHandler(this.menuItem110_Click);
            // 
            // menuItem111
            // 
            this.menuItem111.Index = 8;
            this.menuItem111.Text = "Đăng ký và đăng nhập giả lập nhân vật";
            this.menuItem111.Click += new System.EventHandler(this.menuItem111_Click);
            // 
            // menuItem122
            // 
            this.menuItem122.Index = 9;
            this.menuItem122.Text = "Điều chỉnh sát thương theo nghề nghiệp";
            this.menuItem122.Click += new System.EventHandler(this.menuItem122_Click);
            // 
            // menuItem123
            // 
            this.menuItem123.Index = 10;
            this.menuItem123.Text = "Điều chỉnh tham số nâng cao";
            this.menuItem123.Click += new System.EventHandler(this.menuItem123_Click);
            // 
            // menuItem126
            // 
            this.menuItem126.Index = 11;
            this.menuItem126.Text = "Điều chỉnh đổi CDK";
            this.menuItem126.Click += new System.EventHandler(this.menuItem126_Click);
            // 
            // menuItem56
            // 
            this.menuItem56.Index = 4;
            this.menuItem56.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem51,
            this.menuItem59,
            this.menuItem64,
            this.menuItem75,
            this.menuItem58,
            this.menuItem96,
            this.menuItem97,
            this.menuItem98,
            this.menuItem99,
            this.menuItem100,
            this.menuItem101});
            this.menuItem56.Text = "Dọn Dẹp ";
            // 
            // menuItem51
            // 
            this.menuItem51.Index = 0;
            this.menuItem51.Text = "Xóa lịch sử phân vùng (số ngày)";
            this.menuItem51.Click += new System.EventHandler(this.menuItem51_Click_2);
            // 
            // menuItem59
            // 
            this.menuItem59.Index = 1;
            this.menuItem59.Text = "Xóa dữ liệu phân vùng (nhân vật)";
            this.menuItem59.Click += new System.EventHandler(this.menuItem59_Click_1);
            // 
            // menuItem64
            // 
            this.menuItem64.Index = 2;
            this.menuItem64.Text = "Xóa tài khoản phân vùng (tất cả)";
            this.menuItem64.Click += new System.EventHandler(this.menuItem64_Click_1);
            // 
            // menuItem75
            // 
            this.menuItem75.Index = 3;
            this.menuItem75.Text = "Xóa tất cả lịch sử phân vùng";
            this.menuItem75.Click += new System.EventHandler(this.menuItem75_Click);
            // 
            // menuItem58
            // 
            this.menuItem58.Index = 4;
            this.menuItem58.Text = "Xóa tài khoản không đăng nhập 30 ngày";
            this.menuItem58.Click += new System.EventHandler(this.menuItem58_Click_1);
            // 
            // menuItem96
            // 
            this.menuItem96.Index = 5;
            this.menuItem96.Text = "Xóa tài khoản không đăng nhập 60 ngày";
            this.menuItem96.Click += new System.EventHandler(this.menuItem96_Click);
            // 
            // menuItem97
            // 
            this.menuItem97.Index = 6;
            this.menuItem97.Text = "清理90天未登录账号";
            this.menuItem97.Click += new System.EventHandler(this.menuItem97_Click);
            // 
            // menuItem98
            // 
            this.menuItem98.Index = 7;
            this.menuItem98.Text = "清理无账号人物数据";
            this.menuItem98.Click += new System.EventHandler(this.menuItem98_Click);
            // 
            // menuItem99
            // 
            this.menuItem99.Index = 8;
            this.menuItem99.Text = "清理无账号综合仓库";
            this.menuItem99.Click += new System.EventHandler(this.menuItem99_Click);
            // 
            // menuItem100
            // 
            this.menuItem100.Index = 9;
            this.menuItem100.Text = "清理无账号个人仓库";
            this.menuItem100.Click += new System.EventHandler(this.menuItem100_Click);
            // 
            // menuItem101
            // 
            this.menuItem101.Index = 10;
            this.menuItem101.Text = "清理无账号帮派数据";
            this.menuItem101.Click += new System.EventHandler(this.menuItem101_Click);
            // 
            // menuItem113
            // 
            this.menuItem113.Index = 5;
            this.menuItem113.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem114,
            this.menuItem115,
            this.menuItem116,
            this.menuItem117,
            this.menuItem118,
            this.menuItem119,
            this.menuItem120,
            this.menuItem124});
            this.menuItem113.Text = "Công Cụ GM";
            // 
            // menuItem114
            // 
            this.menuItem114.Index = 0;
            this.menuItem114.Text = "Quản lý nhân vật";
            this.menuItem114.Click += new System.EventHandler(this.menuItem114_Click);
            // 
            // menuItem115
            // 
            this.menuItem115.Index = 1;
            this.menuItem115.Text = "Sửa dữ liệu Bách Bảo Các";
            this.menuItem115.Click += new System.EventHandler(this.menuItem115_Click);
            // 
            // menuItem116
            // 
            this.menuItem116.Index = 2;
            this.menuItem116.Text = "Sửa dữ liệu cửa hàng";
            this.menuItem116.Click += new System.EventHandler(this.menuItem116_Click);
            // 
            // menuItem117
            // 
            this.menuItem117.Index = 3;
            this.menuItem117.Text = "Sửa dữ liệu mở rương";
            this.menuItem117.Click += new System.EventHandler(this.menuItem117_Click);
            // 
            // menuItem118
            // 
            this.menuItem118.Index = 4;
            this.menuItem118.Text = "Sửa dữ liệu vật phẩm";
            this.menuItem118.Click += new System.EventHandler(this.menuItem118_Click);
            // 
            // menuItem119
            // 
            this.menuItem119.Index = 5;
            this.menuItem119.Text = "Sửa đổi đổi tên nhân vật";
            this.menuItem119.Click += new System.EventHandler(this.menuItem119_Click);
            // 
            // menuItem120
            // 
            this.menuItem120.Index = 6;
            this.menuItem120.Text = "Công cụ spawn quái";
            this.menuItem120.Click += new System.EventHandler(this.menuItem120_Click);
            // 
            // menuItem124
            // 
            this.menuItem124.Index = 7;
            this.menuItem124.Text = "Tra cứu cộng dồn toàn server";
            this.menuItem124.Click += new System.EventHandler(this.menuItem124_Click);
            // 
            // menuItem77
            // 
            this.menuItem77.Index = 6;
            this.menuItem77.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItem78,
            this.menuItem107,
            this.menuItem95,
            this.menuItem84,
            this.menuItem102,
            this.menuItem121});
            this.menuItem77.Text = "Giới Thiệu";
            // 
            // menuItem78
            // 
            this.menuItem78.Index = 0;
            this.menuItem78.Text = "Thỏa thuận cấp phép";
            this.menuItem78.Click += new System.EventHandler(this.menuItem78_Click);
            // 
            // menuItem107
            // 
            this.menuItem107.Index = 1;
            this.menuItem107.Text = "Cài đặt mạng";
            this.menuItem107.Click += new System.EventHandler(this.menuItem107_Click);
            // 
            // menuItem95
            // 
            this.menuItem95.Index = 2;
            this.menuItem95.Text = "Cài đặt chống CC";
            this.menuItem95.Click += new System.EventHandler(this.menuItem95_Click);
            // 
            // menuItem84
            // 
            this.menuItem84.Index = 3;
            this.menuItem84.Text = "Hợp server 1 click";
            this.menuItem84.Click += new System.EventHandler(this.menuItem84_Click);
            // 
            // menuItem102
            // 
            this.menuItem102.Index = 4;
            this.menuItem102.Text = "Mở server 1 click";
            this.menuItem102.Click += new System.EventHandler(this.menuItem102_Click);
            // 
            // menuItem121
            // 
            this.menuItem121.Index = 5;
            this.menuItem121.Text = "Khởi tạo lại cơ sở dữ liệu (nhấn nhầm)";
            this.menuItem121.Click += new System.EventHandler(this.menuItem121_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.White;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.toolStripTextBox1,
            this.toolStripComboBox2,
            this.toolStripButton1,
            this.toolStripSeparator3,
            this.toolStripLabel2,
            this.toolStripTextBox2,
            this.toolStripComboBox1,
            this.toolStripButton2,
            this.toolStripSeparator1,
            this.toolStripButton3,
            this.toolStripSeparator2,
            this.toolStripButton4,
            this.toolStripLabelSpring,
            this.toolStripHost});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(10, 2, 10, 2);
            this.toolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.toolStrip1.Size = new System.Drawing.Size(784, 28);
            this.toolStrip1.TabIndex = 15;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(58, 20);
            this.toolStripLabel1.Text = "Gói hex:";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(65, 20);
            this.toolStripLabel2.Text = "Thông báo:";
            // 
            // toolStripLabel3
            // 
            this.toolStripLabel3.Name = "toolStripLabel3";
            this.toolStripLabel3.Size = new System.Drawing.Size(40, 20);
            this.toolStripLabel3.Text = "Loại:";
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Font = new System.Drawing.Font("Consolas", 9F);
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(200, 25);
            this.toolStripTextBox1.Text = resources.GetString("toolStripTextBox1.Text");
            // 
            // toolStripComboBox2
            // 
            this.toolStripComboBox2.DropDownWidth = 75;
            this.toolStripComboBox2.IntegralHeight = false;
            this.toolStripComboBox2.Items.AddRange(new object[] {
            "正常",
            "加密"});
            this.toolStripComboBox2.Name = "toolStripComboBox2";
            this.toolStripComboBox2.Size = new System.Drawing.Size(90, 25);
            this.toolStripComboBox2.Text = "Bình thường";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(40, 22);
            this.toolStripButton1.Text = "Gửi";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // toolStripTextBox2
            // 
            this.toolStripTextBox2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBox2.Name = "toolStripTextBox2";
            this.toolStripTextBox2.Size = new System.Drawing.Size(180, 25);
            this.toolStripTextBox2.Text = "Trống";
            // 
            // toolStripComboBox1
            // 
            this.toolStripComboBox1.Items.AddRange(new object[] {
            "10",
            "9"});
            this.toolStripComboBox1.Name = "toolStripComboBox1";
            this.toolStripComboBox1.Size = new System.Drawing.Size(75, 25);
            this.toolStripComboBox1.Text = "10";
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(40, 22);
            this.toolStripButton2.Text = "Gửi";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(128, 22);
            this.toolStripButton3.Text = "Kiểm tra lại hoạt động";
            this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(49, 22);
            this.toolStripButton4.Text = "Tra cứu";
            this.toolStripButton4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // toolStripLabelSpring
            // 
            this.toolStripLabelSpring.Name = "toolStripLabelSpring";
            this.toolStripLabelSpring.Overflow = System.Windows.Forms.ToolStripItemOverflow.Never;
            this.toolStripLabelSpring.AutoSize = false;
            this.toolStripLabelSpring.Size = new System.Drawing.Size(10, 20);
            this.toolStripLabelSpring.Text = "";
            // 
            // toolStripHost
            // 
            this.toolStripHost.AutoSize = false;
            this.toolStripHost.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.toolStripHost.Name = "toolStripHost";
            this.toolStripHost.Size = new System.Drawing.Size(110, 24);
            this.toolStripHost.Text = "toolStripHost";
            // 
            // checkBox_ShowTextNew
            // 
            this.checkBox_ShowTextNew.AutoSize = true;
            this.checkBox_ShowTextNew.Margin = new System.Windows.Forms.Padding(2, 1, 2, 0);
            this.checkBox_ShowTextNew.MinimumSize = new System.Drawing.Size(0, 20);
            this.checkBox_ShowTextNew.Name = "checkBox_ShowTextNew";
            this.checkBox_ShowTextNew.Size = new System.Drawing.Size(95, 21);
            this.checkBox_ShowTextNew.TabIndex = 19;
            this.checkBox_ShowTextNew.Text = "Thanh Cuộn";
            this.checkBox_ShowTextNew.UseVisualStyleBackColor = true;
            this.checkBox_ShowTextNew.CheckedChanged += new System.EventHandler(this.checkBox_ShowTextNew_CheckedChanged);
            // 
            // GraphPanel
            // 
            this.GraphPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GraphPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.GraphPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.GraphPanel.Controls.Add(this.richTextBox);
            this.GraphPanel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GraphPanel.Location = new System.Drawing.Point(10, 33);
            this.GraphPanel.Margin = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.GraphPanel.Name = "GraphPanel";
            this.GraphPanel.Size = new System.Drawing.Size(764, 613);
            this.GraphPanel.TabIndex = 0;
            this.GraphPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GraphPanel_Paint);
            // 
            // richTextBox
            // 
            this.richTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBox.BackColor = System.Drawing.Color.FromArgb(250, 251, 253);
            this.richTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox.ForeColor = System.Drawing.SystemColors.Window;
            this.richTextBox.HideSelection = false;
            this.richTextBox.Location = new System.Drawing.Point(8, 32);
            this.richTextBox.MaxLength = 1024000;
            this.richTextBox.Name = "richTextBox";
            this.richTextBox.ReadOnly = true;
            this.richTextBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Horizontal;
            this.richTextBox.Size = new System.Drawing.Size(748, 573);
            this.richTextBox.TabIndex = 18;
            this.richTextBox.Text = "";
            this.richTextBox.WordWrap = false;
            // 
            // menuItem94
            // 
            this.menuItem94.Index = 12;
            this.menuItem94.Text = "Tool Add Item GM";
            this.menuItem94.Click += new System.EventHandler(this.menuItem94_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 243, 248);
            this.ClientSize = new System.Drawing.Size(784, 673);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.GraphPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Menu = this.mainMenu1;
            this.MinimumSize = new System.Drawing.Size(560, 420);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RxjhServer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Layout += new System.Windows.Forms.LayoutEventHandler(this.Form1_Layout);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.GraphPanel.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(defaultValue: false);
        Application.Run(new Form1());
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        try
        {
            timerThread = new Thread(new Timer.TimerThread().TimerMain);
            timerThread.Name = "Timer  Thread";
            timerThread.Start();
            world = new World();
            world.SetConfig();
            world.SetConfig2();
            // Allow a deliberately short, operator-controlled V25 packet
            // capture without changing the production default.  Set
            // YB_V25_HIGH_FREQUENCY_TRACE=1 only for the capture process;
            // an unset or invalid value keeps the safe default (0).
            string highFrequencyTrace = Environment.GetEnvironmentVariable("YB_V25_HIGH_FREQUENCY_TRACE");
            if (int.TryParse(highFrequencyTrace, out int highFrequencyTraceValue) && (highFrequencyTraceValue == 0 || highFrequencyTraceValue == 1))
            {
                World.V25HighFrequencyTrace = highFrequencyTraceValue;
                WriteLine(7, "V25TRACE_CONFIG|source=environment|name=YB_V25_HIGH_FREQUENCY_TRACE|value=" + highFrequencyTraceValue);
            }
            天魔神宫.读取天魔神宫占领数据();
			if (World.检查数据库配置())
			{
				GameTextLocalization.Load();
				world.SetMonSter();
                world.SetNpc();
                world.SetDrop();
                world.Set_GSDrop();
                world.SetBossDrop();
                world.SetOpen();
                world.Set套装();
                world.SetBbgItem();
                world.SetLever();
                world.SetWxLever();
                world.SetKONGFU();
                world.SetItme();
                // Prove in the independent audit file that the V25 logging
                // path and item table were initialized in the running GS.
                // This is diagnostic only and does not change protocol/storage.
                WriteLine(7, "V25STARTUP_CONTRACT|phase=itemTableLoaded|dbItemStride=" + World.数据库单个物品大小 + "|wireItemStride=" + World.发包单个物品大小 + "|mainArrayCurrent=17|mainArrayCandidateV25=19|supportArray=15|gemArrayCurrent=15|gemArrayCandidateV25=6|inventoryArray=96|itemTableCount=" + (World.Itme == null ? 0 : World.Itme.Count) + "|itemGroundTableCount=" + (World.ItmeTeM == null ? 0 : World.ItmeTeM.Count) + "|audit=V25_Audit_yyyy_MM_dd.log|interpretation=runtime_contract_only");
                world.SetShop();
                world.SetMover();
                world.Set公告();
                world.Set等级奖励();
                world.Set假人等级奖励();
                world.Set比武泡点奖励();
                world.Set大乱斗奖励();
                world.Set物品兑换();
                world.Set神器兑换();
                world.Set移动();
                world.Set制药物品();
                world.Set安全区();
                world.SetKill();
                world.SetJianc();
                world.Set升天气功();
                world.Set反制气功();
                world.Set道具组合();
                world.假人商店出售物品();
                world.Set制作物品();
                world.SetScript();
                world.Set任务数据新();
                world.SetQG();
                world.Set石头属性();
                world.加载职业系数();
                world.强化概率参数();
                world.充值排行();
                world.荣誉门派排行();
                world.荣誉势力排行();
                world.荣誉武林排行();
                world.荣誉讨伐排行();
                world.boss攻城怪物();
                world.boss伏魔洞怪物();
                world.boss冰宫内城怪物();
                world.boss活动副本怪物();
                world.加载门战数据();
                world.加载门派战绩();
                world.安全地图区域();
                world.加载物品回收();
                world.加载装备洗髓();
                world.加载装备首爆();
                world.加载英雄职业武器();
                world.加载累计充值称号();
                world.SetLjcz();
                world.Set冲关地图();
                world.Set兑换码1();
                World.更新所有排行数据();
                WriteLine(7, "V25STARTUP_CONTRACT|phase=preListeners|gamePort=" + World.CongMayChuTroChoi + "|audit=V25_Audit_yyyy_MM_dd.log|interpretation=runtime_contract_only");
                World.conn = new Connect();
                World.conn.Sestup();
                l = new Listener((ushort)World.CongMayChuTroChoi);
                new AuthServer(World.老百宝阁服务器IP, World.CongMayChuBachBaoCacCu);
                new AuthServer(World.新百宝阁服务器IP, World.CongMayChuBachBaoCacMoi);
                //Text = Text + "_" + World.服务器名 + "_" + Assembly.GetExecutingAssembly().GetName().Version.ToString();
                this.Text = string.Concat(new string[]
                    {
                        this.Text,
                        "_",
                        "HIỆP KHÁCH GIANG HỒ [ VERSION 24.0 ]- KÊNH [ 1 ] - PHIÊN BẢN BUILD VERSION : ",
                        "_",
                        Assembly.GetExecutingAssembly().GetName().Version.ToString()
                    });
                thThreadRead = new Thread(FlushAll);
                thThreadRead.Name = "FlushAll";
                thThreadRead.Priority = ThreadPriority.Lowest;
                thThreadRead.Start();
                Timer.DelayCall(TimeSpan.FromMilliseconds(World.ThoiGianLamMoiThongBao * 1000), TimeSpan.FromMilliseconds(World.ThoiGianLamMoiThongBao * 1000), 自动公告事件);
                Timer.DelayCall(TimeSpan.FromMilliseconds(World.ThoiGianLamMoiBangXepHang * 1000), TimeSpan.FromMilliseconds(World.ThoiGianLamMoiBangXepHang * 1000), 自动更新荣誉);
                狮子吼 = new System.Timers.Timer(21000.0);
                狮子吼.Elapsed += 狮子吼事件;
                狮子吼.AutoReset = true;
                狮子吼.Enabled = true;
                复查IP用户 = new System.Timers.Timer(60000.0);
                复查IP用户.Elapsed += 复查IP用户事件;
                复查IP用户.AutoReset = true;
                复查IP用户.Enabled = true;
                Connsend.Send(World.sql, "启动成功", "启动成功", "0");
                Thread1();
                this.richTextBox.ScrollBars = RichTextBoxScrollBars.Both;
                this.richTextBox.Visible = this.checkBox_ShowTextNew.Checked;
            }
        }
        catch (Exception ex)
        {
            WriteLine(1, "Form1_Load  错误" + ex.Message);
        }
    }

    public void 自动更新荣誉()
    {
        if (World.jlMsg == 1)
        {
            WriteLine(0, "刷新荣誉事件");
        }
        World.更新所有排行数据();
        world.充值排行();
        world.荣誉门派排行();
        world.荣誉势力排行();
        world.荣誉武林排行();
        world.荣誉讨伐排行();
        world.加载门派战绩();
        WriteLine(2, "Làm mới dữ liệu bảng xếp hạng vinh dự hoàn tất");
    }

    private void 复查IP用户事件(object source, ElapsedEventArgs e)
    {
        try
        {
            World.privateTeams.Clear();
            foreach (Players value in World.allConnectedChars.Values)
            {
                if (!World.privateTeams.ContainsKey(value.Client.ToString()) && !value.Client.挂机)
                {
                    World.privateTeams.TryAdd(value.Client.ToString(), value);
                }
            }
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[Form1.复查IP用户事件] " + exLog.Message); }
    }

    private void menuItem32_Click(object sender, EventArgs e)
    {
        if (World.conn != null)
        {
            World.conn.Dispose();
            World.conn = null;
        }
        World.conn = new Connect();
        World.conn.Sestup();
    }

    private void menuItem3_Click(object sender, EventArgs e)
    {
        World.conn.Dispose();
        List<Players> list = new List<Players>();
        foreach (Players value in World.allConnectedChars.Values)
        {
            list.Add(value);
        }
        foreach (Players item in list)
        {
            try
            {
                if (item.Client != null || item.Client.挂机)
                {
                    item.ThongBaoHeThong("Hệ Thống dừng dịch vụ đăng nhập tiến hành bảo trì máy chủ....", 7, DateTime.Now.ToString("HH:mm"));
                    item.Client.Dispose();
                    item.Client.DisposedOffline();
                }
            }
            catch (Exception ex)
            {
                WriteLine(1, "SaveCharacterData  lỗi" + ex.Message);
            }
        }
        list.Clear();
        World.Dung_may_chu = true;
        WriteLine(2, "Dung_may_chu  true");
    }

    private void 狮子吼事件(object source, ElapsedEventArgs e)
    {
        World.Process狮子吼Queue();
    }

    private static void Thread1()
    {
        try
        {
            LuaFunction function = World.脚本.pLuaVM.GetFunction("OpenItmeTrigGer");
            if (function != null)
            {
                object[] args = new object[4] { 0, 100, 0, 1 };
                object[] array = function.Call(args);
            }
        }
        catch (Exception value)
        {
            Console.WriteLine(value);
        }
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        try
        {
            if (World.SqlPool.Count > 0)
            {
                if (MessageBox.Show("数据列队还没有完成  " + World.SqlPool.Count, "数据列队还没有完成", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk) == DialogResult.OK)
                {
                    runn = true;
                    timerThread.Abort();
                    thThreadRead.Abort();
                    if (l != null)
                    {
                        l.Dispose();
                        l = null;
                    }
                    World.极限比武台服务.EndCompetition();
                }
                else
                {
                    e.Cancel = true;
                }
            }
            else if (World.allConnectedChars.Count > 0)
            {
                foreach (Players value in World.allConnectedChars.Values)
                {
                    if (value.TaiKhoanCoPhaiDangOnline > 0)
                    {
                        value.TaiKhoanCoPhaiDangOnline = 0;
                        value.保存在线账号数据();
                    }
                    if (value.DangOnlineTrongThoiGianNgauNhien > 0)
                    {
                        value.DangOnlineTrongThoiGianNgauNhien = 0;
                        value.保存随机检测();
                    }
                    if (value.NhanVatCoHayKhongOnline > 0)
                    {
                        value.NhanVatCoHayKhongOnline = 0;
                        value.更新玩家是否在线();
                    }
                }
                Thread.Sleep(500);
                if (MessageBox.Show("有人物在线  " + World.allConnectedChars.Count, "还有人物在线", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk) == DialogResult.OK)
                {
                    foreach (Players value2 in World.allConnectedChars.Values)
                    {
                        if (value2.Client.假人)
                        {
                            RxjhClass.设置账号在线状态(value2.Userid, 0);
                        }
                        value2.LuuDuLieuNhanVat();
                        value2.Logout("关GS");
                        value2.Dispose();
                    }
                    runn = true;
                    timerThread.Abort();
                    thThreadRead.Abort();
                    if (l != null)
                    {
                        l.Dispose();
                        l = null;
                    }
                    World.极限比武台服务.EndCompetition();
                }
                else
                {
                    e.Cancel = true;
                }
            }
            else
            {
                runn = true;
                timerThread.Abort();
                thThreadRead.Abort();
                if (l != null)
                {
                    l.Dispose();
                    l = null;
                }
                World.极限比武台服务.EndCompetition();
            }
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[Form1.Form1_FormClosing] " + exLog.Message); }
    }

    private void FlushAll()
    {
        try
        {
            while (!runn)
            {
                Timer.Slice();
                Thread.Sleep(10);
                World.ProcessSqlQueue();
            }
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[Form1.FlushAll] " + exLog.Message); }
    }

    public void 自动公告事件()
    {
        World.conn.复查用户登陆();
        if (World.公告.Count > 0)
        {
            公告类 公告类2 = World.公告[自动公告ID];
            World.conn.全线发送公告(公告类2.type, 公告类2.msg);
            自动公告ID++;
            if (自动公告ID >= World.公告.Count)
            {
                自动公告ID = 0;
            }
        }
        if (World.TuDongLuu == 1)
        {
            menuItem17.PerformClick();
        }
        try
        {
            if (World.allConnectedChars.Count > World.list.Count)
            {
                Queue queue = Queue.Synchronized(new Queue());
                foreach (Players value3 in World.allConnectedChars.Values)
                {
                    queue.Enqueue(value3);
                }
                while (queue.Count > 0)
                {
                    Players players = (Players)queue.Dequeue();
                    if (!World.list.TryGetValue(players.ID_ToanServerCuaNhanVat, out var _))
                    {
                        World.allConnectedChars.TryRemove(players.ID_ToanServerCuaNhanVat, out var _);
                    }
                }
                if (World.allConnectedChars.Count > World.list.Count)
                {
                    World.conn.Dispose();
                    menuItem3.PerformClick();
                    World.TuDongLuu = 0;
                }
            }
            if (World.CoBatVuongLongKhong == 1)
            {
                foreach (Players value4 in World.allConnectedChars.Values)
                {
                    if (value4.NhanVatToaDo_BanDo >= 23001 && value4.NhanVatToaDo_BanDo <= 24000)
                    {
                        byte[] array = Converter.hexStringToByte("AA5516002C01121708000000000000000000000000000000558D55AA");
                        Buffer.BlockCopy(BitConverter.GetBytes(World.王龙的金币), 0, array, 10, 8);
                        if (value4.Client != null)
                        {
                            value4.Client.Send(array, array.Length);
                        }
                    }
                }
            }
            if (World.LichSuTruyenThu == 1)
            {
                DBA.ExeSqlCommand("DELETE FROM 传书记录 WHERE DateDiff(dd,传书时间,getdate())>" + World.ThoiGianLuuTruThu, "GameLog");
            }
            World.SoNguoiOnlineToiDa = int.Parse(Config.IniReadValue("GameServer", "最大在线").Trim());
            World.conn.发送("更新服务器配置|" + World.IDMayChu + "|" + World.SoNguoiOnlineToiDa);
            World.week = (int)DateTime.Now.DayOfWeek;
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[Form1.自动公告事件] " + exLog.Message); }
    }

    private void timer1_Tick(object source, EventArgs e)
    {
        GraphPanel.Invalidate();
        statusLabel1.Text = "Kết nối: " + World.list.Count + "   Online: " + World.allConnectedChars.Count + "   Shop: " + World.离线数量 + "   NV giả: " + World.假人数量 + "   Cloud: " + World.SoLuongTreoMayTrenDamMay;
        string text = World.ItmeTeM.Count.ToString();
        string text2 = MapClass.GetNpcConn().ToString();
        statusLabel2.Text = "Vật phẩm: " + text + "   Quái: " + text2;
        double num = World.接收速度 / World.CoSoPhatBaoLiXi;
        double num2 = World.发送速度 / World.CoSoPhatBaoLiXi;
        string text3 = ((!(num >= 1024.0)) ? (Math.Round(num, 0) + "B") : (Math.Round(num / 1024.0, 0) + "K"));
        string text4 = ((!(num2 >= 1024.0)) ? (Math.Round(num2, 0) + "B") : (Math.Round(num2 / 1024.0, 0) + "K"));
        statusLabel3.Text = "Nhận: " + text3 + "/s   Gửi: " + text4 + "/s";
        TimeSpan timeSpan = DateTime.Now.Subtract(sj);
        statusLabel4.Text = "Uptime: " + (timeSpan.Days > 0 ? timeSpan.Days + "d " : "") + timeSpan.Hours.ToString("00") + ":" + timeSpan.Minutes.ToString("00") + ":" + timeSpan.Seconds.ToString("00");
        statusLabel5.Text = "Cổng xác thực: " + World.PortMayChuXacThucTaiKhoan;
    }

    private void menuItem5_Click(object sender, EventArgs e)
    {
        new UserList().ShowDialog();
    }

    private void menuItem27_Click(object sender, EventArgs e)
    {
        new FormUser组队().ShowDialog();
    }

	private void menuItem7_Click(object sender, EventArgs e)
	{
		GameTextLocalization.Load();
		world.SetDrop();
        world.Set_GSDrop();
        world.SetBossDrop();
        world.SetOpen();
        world.Set套装();
        world.SetBbgItem();
        world.SetLever();
        world.SetWxLever();
        world.SetKONGFU();
        world.SetItme();
        world.SetShop();
        world.SetMover();
        world.Set公告();
        world.Set等级奖励();
        world.Set假人等级奖励();
        world.Set比武泡点奖励();
        world.Set大乱斗奖励();
        world.Set物品兑换();
        world.Set神器兑换();
        world.Set移动();
        world.Set制药物品();
        world.Set安全区();
        world.SetKill();
        world.SetJianc();
        world.Set反制气功();
        world.Set升天气功();
        world.Set道具组合();
        world.假人商店出售物品();
        world.Set制作物品();
        world.SetScript();
        world.Set任务数据新();
        world.SetQG();
        world.Set石头属性();
        world.加载职业系数();
        world.强化概率参数();
        world.充值排行();
        world.荣誉门派排行();
        world.荣誉势力排行();
        world.荣誉武林排行();
        world.荣誉讨伐排行();
        world.boss攻城怪物();
        world.boss伏魔洞怪物();
        world.boss冰宫内城怪物();
        world.boss活动副本怪物();
        world.加载门战数据();
        world.加载门派战绩();
        world.安全地图区域();
        world.加载物品回收();
        world.加载装备洗髓();
        world.加载装备首爆();
        world.加载英雄职业武器();
        world.加载累计充值称号();
        world.SetLjcz();
        world.Set冲关地图();
        world.Set兑换码1();
        World.更新所有排行数据();
    }

    private void menuItem8_Click(object sender, EventArgs e)
    {
        Queue queue = Queue.Synchronized(new Queue());
        foreach (MapClass value in World.Map.Values)
        {
            foreach (NpcClass value2 in value.npcTemplate.Values)
            {
                queue.Enqueue(value2);
            }
        }
        while (queue.Count > 0)
        {
            ((NpcClass)queue.Dequeue()).Dispose();
        }
        world.SetNpc();
    }

    private void menuItem9_Click(object sender, EventArgs e)
    {
        world.SetDrop();
    }

    private void menuItem10_Click(object sender, EventArgs e)
    {
        world.SetOpen();
    }

    private void menuItem11_Click(object sender, EventArgs e)
    {
        world.SetItme();
    }

    private void menuItem12_Click(object sender, EventArgs e)
    {
        world.SetShop();
    }

    private void menuItem13_Click(object sender, EventArgs e)
    {
        world.SetMover();
    }

    private void menuItem14_Click(object sender, EventArgs e)
    {
        world.Set公告();
    }

    // Nap lai bang thong bao tu DB vao bo nho server (dung cho form Quan ly thong bao goi tu ngoai)
    public static bool ReloadThongBaoTuDB()
    {
        if (world == null)
        {
            return false;
        }
        world.Set公告();
        return true;
    }

    private void menuItem15_Click(object sender, EventArgs e)
    {
        if (menuItem15.Checked)
        {
            menuItem15.Checked = false;
            World.Log = 0;
        }
        else
        {
            menuItem15.Checked = true;
            World.Log = 1;
        }
    }

    private void menuItem26_Click(object sender, EventArgs e)
    {
        if (menuItem26.Checked)
        {
            menuItem26.Checked = false;
            World.jlMsg = 0;
        }
        else
        {
            menuItem26.Checked = true;
            World.jlMsg = 1;
        }
    }

    private void menuItem16_Click(object sender, EventArgs e)
    {
        world.SetConfig();
        WriteLine(2, "Đang tải lại các tệp cấu hình máy chủ đã hoàn tất");
    }

    private void menuItem17_Click(object sender, EventArgs e)
    {
        List<Players> list = new List<Players>();
        foreach (Players value in World.allConnectedChars.Values)
        {
            list.Add(value);
        }
        foreach (Players item in list)
        {
            try
            {
                item.FLD_KiemTraVang = item.Player_Money;
                item.UpdateMoneyAndWeight();
                item.LuuDuLieuNhanVat();
            }
            catch (Exception ex)
            {
                WriteLine(1, "保存人物的数据  错误" + ex.Message);
            }
        }
        list.Clear();
        WriteLine(8, "Lưu dữ liệu nhân vật hoàn tất");
    }

    private void menuItem18_Click(object sender, EventArgs e)
    {
        if (menuItem18.Checked)
        {
            menuItem18.Checked = false;
            World.验证服务器log = 0;
        }
        else
        {
            menuItem18.Checked = true;
            World.验证服务器log = 1;
        }
    }

    private void menuItem19_Click(object sender, EventArgs e)
    {
        if (menuItem19.Checked)
        {
            menuItem19.Checked = false;
            World.jllog = 0;
        }
        else
        {
            menuItem19.Checked = true;
            World.jllog = 1;
        }
    }

    private void menuItem20_Click(object sender, EventArgs e)
    {
        if (menuItem20.Checked)
        {
            menuItem20.Checked = false;
            World.AlWorldlog = false;
        }
        else
        {
            menuItem20.Checked = true;
            World.AlWorldlog = true;
        }
    }

    private void menuItem21_Click(object sender, EventArgs e)
    {
        try
        {
            if (menuItem21.Checked)
            {
                menuItem21.Checked = false;
                World.AllItmelog = 0;
            }
            else
            {
                menuItem21.Checked = true;
                World.AllItmelog = 1;
            }
        }
        catch (Exception ex)
        {
            WriteLine(1, "查物品错误错误" + ex.Message);
        }
    }

    private void menuItem22_Click(object sender, EventArgs e)
    {
        world.SetMonSter();
    }

    private void menuItem23_Click(object sender, EventArgs e)
    {
        world.SetBossDrop();
    }

    private void menuItem25_Click(object sender, EventArgs e)
    {
        world.Set_GSDrop();
    }

    private void menuItem28_Click(object sender, EventArgs e)
    {
        world.SetKill();
        world.SetJianc();
    }

    private void menuItem30_Click(object sender, EventArgs e)
    {
        world.SetKONGFU();
    }

    private void toolStripButton1_Click(object sender, EventArgs e)
    {
        try
        {
            byte[] array = Converter.hexStringToByte2(toolStripTextBox1.Text);
            foreach (NetState value in World.list.Values)
            {
                if (value != null)
                {
                    if (toolStripComboBox2.Text == "正常")
                    {
                        Buffer.BlockCopy(BitConverter.GetBytes(value.WorldId), 0, array, 5, 2);
                        value.Send单包(array, array.Length);
                    }
                    else
                    {
                        value.Send多包(array, array.Length);
                    }
                }
            }
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[Form1.toolStripButton1_Click] " + exLog.Message); }
    }

    private void toolStripButton2_Click(object sender, EventArgs e)
    {
        try
        {
            foreach (Players value in World.allConnectedChars.Values)
            {
                value?.系统提示(toolStripTextBox2.Text, int.Parse(toolStripComboBox1.SelectedItem.ToString()), "系统信息");
            }
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[Form1.toolStripButton2_Click] " + exLog.Message); }
    }

    private void toolStripButton3_Click(object sender, EventArgs e)
    {
        活动开启状态();
        World.conn.复查用户登陆();
        WriteLine(6, "手动复查人物清理内存/活动开启状态/完成");
    }

    private void toolStripButton4_Click(object sender, EventArgs e)
    {
        try
        {
            foreach (MapClass value in World.Map.Values)
            {
                foreach (NpcClass value2 in value.npcTemplate.Values)
                {
                    value2.getbl();
                }
            }
            foreach (组队Class value3 in World.W组队.Values)
            {
                WriteLine(2, "组队:" + value3.组队id + "人物：" + value3.组队列表.Count);
                foreach (Players value4 in value3.组队列表.Values)
                {
                    WriteLine(2, "组队员:" + value4.Userid + "人物:" + value4.UserName);
                }
            }
        }
        catch (Exception ex)
        {
            WriteLine(1, ex.ToString());
        }
    }

    private void GraphPanel_Paint(object sender, PaintEventArgs e)
    {
        try
        {
            Graphics Grfx = e.Graphics;
            Grfx.SmoothingMode = SmoothingMode.AntiAlias;
            Grfx.PixelOffsetMode = PixelOffsetMode.None;
            int headerHeight = 26;
            Rectangle headerRect = new Rectangle(0, 0, GraphPanel.ClientSize.Width, headerHeight);
            using (LinearGradientBrush headerBrush = new LinearGradientBrush(headerRect, Color.FromArgb(30, 41, 59), Color.FromArgb(51, 65, 85), LinearGradientMode.Horizontal))
            {
                Grfx.FillRectangle(headerBrush, headerRect);
            }
            using (Pen headerLine = new Pen(Color.FromArgb(203, 213, 225)))
            {
                Grfx.DrawLine(headerLine, 0, headerHeight, GraphPanel.ClientSize.Width, headerHeight);
            }
            bool isOnline = World.conn != null;
            using (SolidBrush dotBrush = new SolidBrush(isOnline ? Color.FromArgb(74, 222, 128) : Color.FromArgb(148, 163, 184)))
            {
                Grfx.FillEllipse(dotBrush, 10, headerHeight / 2 - 4, 8, 8);
            }
            string s = "Kết nối:" + World.list.Count + "/" + World.SoNguoiOnlineToiDa + "  Online :" + World.Iplist.Count + "  IP:" + World.privateTeams.Count + "  Đường truyền:" + World.IDMayChu + "  Cổng:" + World.CongMayChuTroChoi + "  Tổ đội:" + World.W组队.Count + "  Offline:" + World.m_Disposed.Count + "  Offline SQL:" + World.SqlPool.Count + "  Sư tử hống:" + World.狮子吼List.Count;
            Grfx.DrawString(s, GraphHeaderFont, Brushes.WhiteSmoke, new Point(24, 4));
            int j = 0;

            // WriteLine() appends to this list from network/game threads.  A
            // paint pass must enumerate a stable snapshot; enumerating the
            // live list races with WriteLine and caused the recurring
            // "Collection was modified" exception during V25 range updates.
            TxtClass[] pendingTrace;
            lock (Form1.txt)
            {
                pendingTrace = Form1.txt.ToArray();
                if (this.richTextBox.Visible && pendingTrace.Length > 0)
                {
                    Form1.txt.Clear();
                }
            }

            if (this.richTextBox.Visible)
            {
                bool flag_ScrollToEnd = false;
                foreach (TxtClass trace in pendingTrace)
                {
                    switch (trace.type)
                    {
                        case 0:
                            {
                                this.AppendTrace(trace.Txt, Color.FromArgb(15, 23, 42));
                                break;
                            }
                        case 1:
                            {
                                this.AppendTrace(trace.Txt, Color.FromArgb(220, 38, 38));
                                break;
                            }
                        case 2:
                            {
                                this.AppendTrace(trace.Txt, Color.FromArgb(15, 23, 42));
                                break;
                            }
                        case 3:
                            {
                                this.AppendTrace(trace.Txt, Color.FromArgb(21, 128, 61));
                                break;
                            }
                        case 4:
                        case 44:
                            {
                                this.AppendTrace(trace.Txt, Color.FromArgb(13, 148, 136));
                                break;
                            }
                        case 5:
                        case 55:
                            {
                                this.AppendTrace(trace.Txt, Color.FromArgb(2, 132, 199));
                                break;
                            }
                        case 6:
                            {
                                this.AppendTrace(trace.Txt, Color.FromArgb(37, 99, 235));
                                break;
                            }
                        default:
                            {

                                this.AppendTrace(trace.Txt, Color.FromArgb(15, 23, 42));
                                break;
                            }
                    }
                    flag_ScrollToEnd = true;
                }
                if (flag_ScrollToEnd)
                {
                    this.richTextBox.ScrollToCaret();
                    this.richTextBox.Refresh();
                }
            }

            foreach (TxtClass var in pendingTrace)
            {
                switch (var.type)
                {
                    case 0:
                        {
                            Grfx.DrawString(var.Txt, Control.DefaultFont, Brushes.Black, new Point(8, 30 + (j += 17)));
                            //Grfx.DrawString(var.Txt, DefaultFont, Brushes.Yellow, new Point(5, j += 17));
                        }
                        break;
                    case 1:
                        {
                            Grfx.DrawString(var.Txt, Control.DefaultFont, Brushes.Red, new Point(8, 30 + (j += 17)));
                            //Grfx.DrawString(var.Txt, DefaultFont, Brushes.Blue, new Point(5, j += 17));
                        }
                        break;
                    case 2:
                        {
                            Grfx.DrawString(var.Txt, Control.DefaultFont, Brushes.Black, new Point(8, 30 + (j += 17)));
                            //Grfx.DrawString(var.Txt, DefaultFont, Brushes.Yellow, new Point(5, j += 17));
                        }
                        break;
                    case 3:
                        {
                            Grfx.DrawString(var.Txt, Control.DefaultFont, Brushes.Green, new Point(8, 30 + (j += 17)));
                            //Grfx.DrawString(var.Txt, DefaultFont, Brushes.Green, new Point(5, j += 17));
                        }
                        break;
                    case 4:
                        {
                            Grfx.DrawString(var.Txt, Control.DefaultFont, Brushes.Teal, new Point(8, 30 + (j += 17)));
                            //Grfx.DrawString(var.Txt, DefaultFont, Brushes.Teal, new Point(5, j += 17));
                        }
                        break;
                    case 5:
                        {
                            Grfx.DrawString(var.Txt, Control.DefaultFont, Brushes.DodgerBlue, new Point(8, 30 + (j += 17)));
                            //Grfx.DrawString(var.Txt, DefaultFont, Brushes.DodgerBlue, new Point(5, j += 17));
                        }
                        break;
                    case 6:
                        {
                            Grfx.DrawString(var.Txt, Control.DefaultFont, Brushes.Blue, new Point(8, 30 + (j += 17)));
                            //Grfx.DrawString(var.Txt, DefaultFont, Brushes.Blue, new Point(5, j += 17));
                        }
                        break;
                    default:
                        {
                            Grfx.DrawString(var.Txt, Control.DefaultFont, Brushes.Black, new Point(8, 30 + (j += 17)));
                            //Grfx.DrawString(var.Txt, DefaultFont, Brushes.Yellow, new Point(5, j += 17));
                        }
                        break;

                }
            }
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[Form1.GraphPanel_Paint] " + exLog.Message); }
    }

    public void AppendTrace(string text, Color textcolor)
    {
        // keep textbox trimmed and avoid overflow
        // when kiosk has been running for awhile

        Int32 maxsize = 102400;
        Int32 dropsize = maxsize / 4;

        if (this.richTextBox.Text.Length > maxsize)
        {
            // this method preserves the text colouring
            // find the first end-of-line past the endmarker

            Int32 endmarker = this.richTextBox.Text.IndexOf('\n', dropsize) + 1;
            if (endmarker < dropsize)
                endmarker = dropsize;

            //var clipString = Clipboard.GetText();
            this.richTextBox.Select(0, endmarker);
            this.richTextBox.ReadOnly = false;
            //this.richTextBox.Cut();
            this.richTextBox.SelectedText = "";
            this.richTextBox.ReadOnly = true;
            //Clipboard.SetText(clipString);
        }

        try
        {
            // trap exception which occurs when processing
            // as application shutdown is occurring

            this.richTextBox.SelectionStart = this.richTextBox.Text.Length;
            this.richTextBox.SelectionLength = 0;
            this.richTextBox.SelectionColor = textcolor;
            this.richTextBox.AppendText(text + Environment.NewLine);
        }
        catch (Exception exception)
        {
            WriteLine(1, "AppendTrace 错误" + exception.Message);
        }
    }

    public static void WriteLine(int type, string txtt)
    {
        int num = kjdx / 18;
        lock (txt)
        {
            // V25 forensic records are duplicated into a dedicated audit file
            // before the normal global-log guards.  This prevents an operator
            // menu choice (AlWorldlog/jllog) from erasing the evidence needed
            // to diagnose a client loading hang.
            if (txtt != null && txtt.StartsWith("V25", StringComparison.Ordinal))
            {
                logo.V25AuditLog(txtt);
            }
            if (!World.AlWorldlog)
            {
                return;
            }
            if (World.jllog == 1)
            {
                switch (type)
                {
                    case 1:
                        logo.FileTxtLog(txtt);
                        break;
                    case 2:
                        logo.FileCQTxtLog(txtt);
                        break;
                    case 3:
                        logo.FileLoninTxtLog(txtt);
                        break;
                    case 4:
                        logo.FileDropItmeTxtLog(txtt);
                        break;
                    case 5:
                        logo.FileItmeTxtLog(txtt);
                        break;
                    case 6:
                        logo.FileBugTxtLog(txtt);
                        break;
                    case 7:
                        logo.FilePakTxtLog(txtt);
                        break;
                    case 8:
                        logo.SeveTxtLog(txtt);
                        break;
                }
            }
            switch (type)
            {
                case 9:
                    logo.zhtfTxtLog(txtt);
                    break;
                case 10:
                    logo.zhjsTxtLog(txtt);
                    break;
                case 22:
                    logo.jshdLog(txtt);
                    break;
                case 33:
                    logo.ljczLog(txtt);
                    break;
                case 44:
                    logo.bbcjLog(txtt);
                    break;
                case 55:
                    logo.deleteLog(txtt);
                    break;
                case 66:
                    logo.sjhdLog(txtt);
                    break;
                case 77:
                    logo.cfzTxtLog(txtt);
                    break;
                case 88:
                    logo.pzTxtLog(txtt);
                    break;
                case 99:
                    logo.FileTxtLog(txtt);
                    break;
                case 100:
                    {
                        logo.FileTxtLog(txtt);
                        txt.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
                        int count2 = txt.Count;
                        if (num <= 0)
                        {
                            num = 20;
                        }
                        if (count2 > num)
                        {
                            for (int j = 0; j < count2 - num; j++)
                            {
                                txt.RemoveAt(0);
                            }
                        }
                        break;
                    }
                case 101:
                    {
                        logo.WGTxtLog(txtt);
                        txt.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
                        int count = txt.Count;
                        if (num <= 0)
                        {
                            num = 20;
                        }
                        if (count > num)
                        {
                            for (int i = 0; i < count - num; i++)
                            {
                                txt.RemoveAt(0);
                            }
                        }
                        break;
                    }
            }
            txt.Add(new TxtClass(type, DateTime.Now.ToString() + "  " + txtt));
            int count3 = txt.Count;
            if (num <= 0)
            {
                num = 20;
            }
            if (count3 > num)
            {
                for (int k = 0; k < count3 - num; k++)
                {
                    txt.RemoveAt(0);
                }
            }
        }
    }

    public void 活动开启状态()
    {
        if (World.仙魔大战 != null)
        {
            menuItem60.Text = "仙魔大战  开启";
        }
        else
        {
            menuItem60.Text = "仙魔大战  未开";
        }
        if (World.攻城 != null)
        {
            menuItem61.Text = "攻城战  开启";
        }
        else
        {
            menuItem61.Text = "攻城战  未开";
        }
        if (World.帮战 != null)
        {
            menuItem62.Text = "帮战  开启";
        }
        else
        {
            menuItem62.Text = "帮战  未开";
        }
        if (World.武林血战进程 != 0)
        {
            menuItem63.Text = "武林血战  开启";
        }
        else
        {
            menuItem63.Text = "武林血战  未开";
        }
        if (World.开启异口同声 != null)
        {
            menuItem65.Text = "异口同声  开启";
        }
        else
        {
            menuItem65.Text = "异口同声  未开";
        }
        if (World.开启全服经验 != null)
        {
            menuItem66.Text = "全服双倍  开启";
        }
        else
        {
            menuItem66.Text = "全服双倍  未开";
        }
        if (World.开启幸运玩家 != null)
        {
            menuItem67.Text = "幸运玩家  开启";
        }
        else
        {
            menuItem67.Text = "幸运玩家  未开";
        }
        if (World.boss攻城 != null)
        {
            menuItem70.Text = "boss攻城  开启";
        }
        else
        {
            menuItem70.Text = "boss攻城  未开";
        }
        if (World.世界boss != null)
        {
            menuItem71.Text = "世界boss  开启";
        }
        else
        {
            menuItem71.Text = "世界boss  未开";
        }
        if (World.红包雨 != null)
        {
            menuItem104.Text = "天降红包 开始";
        }
        else
        {
            menuItem104.Text = "天降红包 未开";
        }
        if (World.南林钟离 != null)
        {
            menuItem105.Text = "南林钟离 开启";
        }
        else
        {
            menuItem105.Text = "南林钟离 未开";
        }
        if (World.大乱斗 != null)
        {
            menuItem108.Text = "大乱斗 开始";
        }
        else
        {
            menuItem108.Text = "大乱斗 未开";
        }
        if (World.开启死亡无敌 == 0)
        {
            menuItem93.Text = "死亡无敌  未开";
        }
        else
        {
            menuItem93.Text = "死亡无敌  开启";
        }
        if (World.极限比武台服务.IsCompetitionStarted())
        {
            menuItem125.Text = "极限比武 开始";
        }
        else
        {
            menuItem125.Text = "极限比武 未开";
        }
        if (World.比武泡点 != null)
        {
            menuItem34.Text = "比武泡点 开启";
        }
        else
        {
            menuItem34.Text = "比武泡点 未开";
        }
        if (World.野外boss != null)
        {
            menuItem81.Text = "野外boss  开启";
        }
        else
        {
            menuItem81.Text = "野外boss  未开";
        }
        if (World.eve != null)
        {
            menuItem79.Text = "势力战  开启";
        }
        else
        {
            menuItem79.Text = "势力战  未开";
        }
    }

    private void Form1_Layout(object sender, LayoutEventArgs e)
    {
        if (GraphPanel.Height != 0)
        {
            kjdx = GraphPanel.Height;
        }
    }

    private void menuItem37_Click(object sender, EventArgs e)
    {
        int num = (int)new Form2().ShowDialog();
    }

    private void menuItem38_Click(object sender, EventArgs e)
    {
        if (menuItem38.Checked)
        {
            menuItem38.Checked = false;
            World.Droplog = false;
        }
        else
        {
            menuItem38.Checked = true;
            World.Droplog = true;
        }
    }

    private void menuItem39_Click(object sender, EventArgs e)
    {
        world.SetScript();
    }

    private void menuItem42_Click(object sender, EventArgs e)
    {
        world.Set制作物品();
    }

	private void menuItem43_Click(object sender, EventArgs e)
	{
		GameTextLocalization.Load();
		world.SetBbgItem();
    }

    private void menuItem44_Click(object sender, EventArgs e)
    {
        world.Set套装();
    }

    private void menuItem45_Click(object sender, EventArgs e)
    {
        world.Set等级奖励();
    }

    private void menuItem24_Click(object sender, EventArgs e)
    {
        world.Set物品兑换();
        world.Set神器兑换();
    }

    private void menuItem49_Click(object sender, EventArgs e)
    {
        new YbiForm().ShowDialog();
    }

    private void menuItem50_Click(object sender, EventArgs e)
    {
        world.Set移动();
    }

    private void menuItem52_Click(object sender, EventArgs e)
    {
        world.Set任务数据新();
    }

	private void menuItem46_Click(object sender, EventArgs e)
	{
		GameTextLocalization.Load();
		world.SetQG();
        world.Set升天气功();
        world.Set反制气功();
    }

    private void menuItem48_Click(object sender, EventArgs e)
    {
        new NpcList().Show();
    }

    private void menuItem53_Click(object sender, EventArgs e)
    {
        world.Set石头属性();
    }

    private void menuItem55_Click(object sender, EventArgs e)
    {
        new 石头属性调整().Show();
    }

    private void menuItem47_Click(object sender, EventArgs e)
    {
        new SkillContrl().Show();
    }

    private void menuItem31_Click_1(object sender, EventArgs e)
    {
        try
        {
            foreach (Players value in World.allConnectedChars.Values)
            {
                if (value.Client != null)
                {
                    value.KiemTraTen = value.UserName;
                    value.FLD_KiemTraVang = value.Player_Money;
                    value.UpdateMoneyAndWeight();
                    value.LuuDuLieuNhanVat();
                }
            }
        }
        catch (Exception ex)
        {
            WriteLine(1, "保存人物的数据出错|" + ex.Message);
        }
        WriteLine(6, "保存人物所有数据完成");
    }

    private void menuItem60_Click(object sender, EventArgs e)
    {
        if (World.仙魔大战 == null)
        {
            DBA.ExeSqlCommand("DELETE FROM 荣誉仙魔排行 where 分区信息='" + World.MaPhanKhu + "'", "GameServer");
            WriteLine(55, "活动删除荣誉仙魔排行");
            World.仙魔大战 = new 仙魔大战Class();
            WriteLine(2, "仙魔大战开始啦再次点击关闭仙魔大战");
            menuItem60.Text = "仙魔大战  开启";
        }
        else
        {
            World.仙魔大战.Dispose();
            WriteLine(2, "仙魔大战结束啦再次点击开启仙魔大战");
            menuItem60.Text = "仙魔大战  未开";
        }
    }

    private void menuItem61_Click(object sender, EventArgs e)
    {
        if (World.攻城 == null)
        {
            World.攻城 = new 攻城战();
            WriteLine(2, "单线攻城战开启成功");
            menuItem61.Text = "攻城战  开启";
        }
        else
        {
            World.攻城.Dispose();
            WriteLine(2, "单线攻城战结束");
            menuItem61.Text = "攻城战  未开";
        }
    }

    private void menuItem62_Click(object sender, EventArgs e)
    {
        if (World.帮战 == null)
        {
            World.是否开启门战系统 = 1;
            World.胜利帮派ID = 0;
            World.帮战 = new 帮派战_门战();
            WriteLine(2, "帮战开始成功");
            menuItem62.Text = "帮战  开启";
        }
        else
        {
            World.是否开启门战系统 = 0;
            World.帮战.Dispose();
            World.帮战 = null;
            WriteLine(2, "帮战结束成功");
            menuItem62.Text = "帮战  未开";
        }
    }

    private void menuItem63_Click(object sender, EventArgs e)
    {
        try
        {
            if (World.武林血战进程 == 0)
            {
                if (World.个人血战 != null)
                {
                    World.个人血战.Dispose();
                    World.个人血战 = null;
                }
                World.个人血战 = new 武林血战();
                WriteLine(1, "武林血战开始！");
                menuItem63.Text = "武林血战  开启";
            }
            else if (MessageBox.Show("个人血战正在进行中确定要结束么？", "警告", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (World.个人血战 != null)
                {
                    World.个人血战.Dispose();
                    World.个人血战 = null;
                }
                WriteLine(1, "武林血战结束！");
                menuItem63.Text = "武林血战  未开";
            }
        }
        catch (Exception exLog) { Form1.WriteLine(6, "[Form1.menuItem63_Click] " + exLog.Message); }
    }

    private void menuItem51_Click_2(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除" + World.MaPhanKhu + "区" + World.ThoiGianLuuTruLichSu + "天前记录数据吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAll8);
            thread.Name = "Timer  Thread";
            thread.Start();
        }
    }

    private void menuItem59_Click_1(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除" + World.MaPhanKhu + "人物吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAll7);
            thread.Name = "Timer  Thread";
            thread.Start();
        }
    }

    private void menuItem64_Click_1(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除" + World.MaPhanKhu + "账号吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAll9);
            thread.Name = "Timer  Thread";
            thread.Start();
        }
    }

    private void menuItem65_Click(object sender, EventArgs e)
    {
        if (World.开启异口同声 == null)
        {
            World.开启异口同声 = new 异口同声();
            WriteLine(2, "异口同声开启完成");
            menuItem65.Text = "异口同声  开启";
        }
        else
        {
            World.开启异口同声.Dispose();
            World.开启异口同声 = null;
            WriteLine(2, "异口同声结束完成");
            menuItem65.Text = "异口同声  未开";
        }
    }

    private void menuItem66_Click(object sender, EventArgs e)
    {
        if (World.开启全服经验 == null)
        {
            World.开启全服经验 = new 全服经验();
            World.发送特殊公告("全服双倍已经开启,请各位大侠做好准备", 6, "公告");
            WriteLine(2, "双倍经验开始");
            menuItem66.Text = "全服双倍  开启";
        }
        else
        {
            World.开启全服经验.Dispose();
            World.开启全服经验 = null;
            WriteLine(2, "双倍经验结束");
            menuItem66.Text = "全服双倍  未开";
        }
    }

    private void menuItem67_Click(object sender, EventArgs e)
    {
        if (World.开启幸运玩家 == null)
        {
            World.开启幸运玩家 = new 幸运玩家();
            WriteLine(2, "幸运奖开始");
            menuItem67.Text = "幸运玩家  开启";
        }
        else
        {
            World.开启幸运玩家.Dispose();
            World.开启幸运玩家 = null;
            WriteLine(2, "幸运奖开始结束");
            menuItem67.Text = "幸运玩家  未开";
        }
    }

    private void menuItem41_Click_1(object sender, EventArgs e)
    {
        world.加载装备洗髓();
        WriteLine(2, "装备洗髓加载完成");
        world.加载装备首爆();
        WriteLine(2, "装备首爆加载完成");
    }

    private void menuItem68_Click(object sender, EventArgs e)
    {
        world.加载英雄职业武器();
        WriteLine(2, "英雄职业武器加载完成");
    }

    private void menuItem69_Click(object sender, EventArgs e)
    {
        new SendItem().Show();
    }

    private void menuItem70_Click(object sender, EventArgs e)
    {
        if (World.boss攻城 == null)
        {
            World.boss攻城 = new boss攻城();
            WriteLine(2, "boss开始");
            menuItem70.Text = "boss攻城  开启";
        }
        else
        {
            World.boss攻城.Dispose();
            World.boss攻城 = null;
            WriteLine(2, "boss结束");
            menuItem70.Text = "boss攻城  未开";
        }
    }

    private void menuItem71_Click(object sender, EventArgs e)
    {
        if (World.世界boss == null)
        {
            World.世界boss = new 世界BOSS();
            WriteLine(2, "世界boss开始");
            menuItem71.Text = "世界boss  开启";
        }
        else
        {
            World.世界boss.Dispose();
            World.世界boss = null;
            WriteLine(2, "世界boss结束");
            menuItem71.Text = "世界boss  未开";
        }
    }

    private void menuItem72_Click(object sender, EventArgs e)
    {
        if (menuItem72.Checked)
        {
            menuItem72.Checked = false;
            World.开启下雪场景 = 0;
        }
        else
        {
            menuItem72.Checked = true;
            World.开启下雪场景 = 1;
        }
        foreach (Players value in World.allConnectedChars.Values)
        {
            value.更新服务器时间和场景();
        }
    }

    private void menuItem73_Click(object sender, EventArgs e)
    {
        游戏公告 游戏公告2 = new 游戏公告();
        游戏公告2.StartPosition = FormStartPosition.CenterParent;
        游戏公告2.ShowDialog();
    }

    private void menuItem74_Click(object sender, EventArgs e)
    {
        Move move = new Move();
        move.StartPosition = FormStartPosition.CenterParent;
        move.ShowDialog();
    }

    private void menuItem75_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除" + World.MaPhanKhu + "区记录数据吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAll6);
            thread.Name = "Timer  Thread";
            thread.Start();
        }
    }

    private void menuItem76_Click(object sender, EventArgs e)
    {
        全体跨线 全体跨线2 = new 全体跨线();
        全体跨线2.StartPosition = FormStartPosition.CenterParent;
        全体跨线2.ShowDialog();
    }

    private void menuItem78_Click(object sender, EventArgs e)
    {
        Form3 form = new Form3();
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog();
    }

    private void menuItem79_Click(object sender, EventArgs e)
    {
        if (World.eve == null)
        {
            World.势力战参加最低转职 = 2;
            World.势力战参加最高转职 = 12;
            World.势力战类型 = 0;
            World.eve = new EventClass();
            World.势力战开启公告(World.势力战参加最低转职, World.势力战参加最高转职);
            WriteLine(2, "势力战开始啦再次点击关闭势力战");
            menuItem79.Text = "势力战  开启";
        }
        else
        {
            World.eve.Dispose();
            World.eve = null;
            WriteLine(2, "势力战结束啦再次点击开启势力战");
            menuItem79.Text = "势力战  未开";
        }
    }

    private void menuItem80_Click(object sender, EventArgs e)
    {
        world.boss攻城怪物();
    }

    private void menuItem81_Click(object sender, EventArgs e)
    {
        if (World.野外boss == null)
        {
            World.野外boss = new 野外BOSS();
            WriteLine(2, "野外boss 开始");
            menuItem81.Text = "野外boss  开启";
        }
        else
        {
            World.野外boss.Dispose();
            World.野外boss = null;
            WriteLine(2, "野外boss 结束");
            menuItem81.Text = "野外boss  未开";
        }
    }

    private void menuItem82_Click(object sender, EventArgs e)
    {
        world.boss伏魔洞怪物();
        world.boss冰宫内城怪物();
        world.boss活动副本怪物();
    }

    private void menuItem83_Click(object sender, EventArgs e)
    {
        world.加载物品回收();
    }

    private void menuItem85_Click(object sender, EventArgs e)
    {
        if (menuItem85.Checked)
        {
            menuItem85.Checked = false;
            World.是否开启票红字 = 0;
            WriteLine(2, "关闭错误红字完成");
        }
        else
        {
            menuItem85.Checked = true;
            World.是否开启票红字 = 1;
            WriteLine(2, "开启错误红字完成");
        }
    }

    private void menuItem86_Click(object sender, EventArgs e)
    {
        if (menuItem86.Checked)
        {
            menuItem86.Checked = false;
            World.是否开启公告掉落提示 = 0;
            WriteLine(2, "关闭公告掉落完成");
        }
        else
        {
            menuItem86.Checked = true;
            World.是否开启公告掉落提示 = 1;
            WriteLine(2, "开启公告掉落完成");
        }
    }

    private void menuItem88_Click(object sender, EventArgs e)
    {
        if (menuItem88.Checked)
        {
            menuItem88.Checked = false;
            World.是否开启票红字2 = 0;
            WriteLine(2, "关闭其他错误完成");
        }
        else
        {
            menuItem88.Checked = true;
            World.是否开启票红字2 = 1;
            WriteLine(2, "开启其他错误完成");
        }
    }

    private void menuItem89_Click(object sender, EventArgs e)
    {
        world.加载累计充值称号();
        world.SetLjcz();
        WriteLine(2, "累计充值称号加载完成");
        WriteLine(2, "加载百宝充值完成");
    }

    private void menuItem90_Click(object sender, EventArgs e)
    {
        world.Set假人等级奖励();
    }

    private void menuItem91_Click(object sender, EventArgs e)
    {
        if (menuItem91.Checked)
        {
            menuItem91.Checked = false;
            World.是否开启推广返利 = 0;
            WriteLine(2, "关闭推广返利完成");
        }
        else
        {
            menuItem91.Checked = true;
            World.是否开启推广返利 = 1;
            WriteLine(2, "开启推广返利完成");
        }
    }

    private void menuItem92_Click(object sender, EventArgs e)
    {
        world.Set冲关地图();
    }

    private void menuItem93_Click(object sender, EventArgs e)
    {
        if (menuItem93.Checked)
        {
            menuItem93.Checked = false;
            World.开启死亡无敌 = 0;
            WriteLine(2, "关闭死亡无敌完成");
            menuItem93.Text = "死亡无敌  未开";
        }
        else
        {
            menuItem93.Checked = true;
            World.开启死亡无敌 = 1;
            WriteLine(2, "开启死亡无敌完成");
            menuItem93.Text = "死亡无敌  开启";
        }
    }

    private void menuItem54_Click(object sender, EventArgs e)
    {
        if (menuItem54.Checked)
        {
            menuItem54.Checked = false;
            World.开启人物删除 = 0;
            WriteLine(55, "关闭人物删除");
        }
        else
        {
            menuItem54.Checked = true;
            World.开启人物删除 = 1;
            WriteLine(55, "开启人物删除");
        }
    }

    private void menuItem95_Click(object sender, EventArgs e)
    {
        new BinIP().ShowDialog();
    }

    private void menuItem58_Click_1(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除" + World.MaPhanKhu + "分区30天未登陆账号吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            string sqlCommand = string.Format("DELETE FROM TBL_ACCOUNT where FLD_FQ='" + World.MaPhanKhu + "'and 是否假人=0 and DateDiff(dd,FLD_LASTLOGINTIME,getdate())>30");
            DBA.ExeSqlCommand(sqlCommand, "rxjhaccount");
            WriteLine(55, "30天未登陆分区账号库清楚完成");
        }
    }

    private void menuItem96_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除" + World.MaPhanKhu + "分区60天未登陆账号吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            string sqlCommand = string.Format("DELETE FROM TBL_ACCOUNT where FLD_FQ='" + World.MaPhanKhu + "'and 是否假人=0 and DateDiff(dd,FLD_LASTLOGINTIME,getdate())>60");
            DBA.ExeSqlCommand(sqlCommand, "rxjhaccount");
            WriteLine(55, "60天未登陆分区账号库清楚完成");
        }
    }

    private void menuItem97_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除" + World.MaPhanKhu + "分区90天未登陆账号吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            string sqlCommand = string.Format("DELETE FROM TBL_ACCOUNT where FLD_FQ='" + World.MaPhanKhu + "'and 是否假人=0 and DateDiff(dd,FLD_LASTLOGINTIME,getdate())>90");
            DBA.ExeSqlCommand(sqlCommand, "rxjhaccount");
            WriteLine(55, "90天未登陆分区账号库清楚完成");
        }
    }

    private void menuItem98_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除无账号人物数据吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAll1);
            thread.Name = "Timer  Thread";
            thread.Start();
            WriteLine(55, "无账号人物数据删除完成");
        }
    }

    private void menuItem99_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除无账号综合仓库数据吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAll3);
            thread.Name = "Timer  Thread";
            thread.Start();
            WriteLine(55, "无账号综合仓库删除完成");
        }
    }

    private void menuItem100_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除无账号个人仓库数据吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAll2);
            thread.Name = "Timer  Thread";
            thread.Start();
            WriteLine(55, "无账号个人仓库删除完成");
        }
    }

    private void menuItem101_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除无账号帮派数据吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAll4);
            thread.Name = "Timer  Thread";
            thread.Start();
            WriteLine(55, "无账号帮派数据删除完成");
        }
    }

    private void menuItem33_Click(object sender, EventArgs e)
    {
        world.Set比武泡点奖励();
    }

    private void menuItem34_Click(object sender, EventArgs e)
    {
        if (World.比武泡点 == null)
        {
            DBA.ExeSqlCommand("DELETE FROM 荣誉比武排行 where 分区信息='" + World.MaPhanKhu + "'", "GameServer");
            World.比武泡点 = new 比武泡点系统();
            WriteLine(2, "比武泡点 开始");
            menuItem34.Text = "结束比武泡点 ";
        }
        else
        {
            World.比武泡点.Dispose();
            World.比武泡点 = null;
            WriteLine(2, "比武泡点 结束");
            menuItem34.Text = "开启比武泡点 ";
        }
    }

    private void menuItem35_Click(object sender, EventArgs e)
    {
        world.加载职业系数();
    }

    private void menuItem36_Click_1(object sender, EventArgs e)
    {
        world.强化概率参数();
    }

    private void menuItem57_Click(object sender, EventArgs e)
    {
        GMGJ gMGJ = new GMGJ();
        gMGJ.StartPosition = FormStartPosition.CenterParent;
        gMGJ.ShowDialog();
    }

    private void menuItem102_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要删除" + World.MaPhanKhu + "全部数据吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAll0);
            thread.Name = "Timer  Thread";
            thread.Start();
            WriteLine(55, "一键开" + World.MaPhanKhu + "区完成.数据清理");
        }
    }

    private void menuItem103_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要加载充值排名吗..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.加载充值排名);
            thread.Name = "Timer  Thread";
            thread.Start();
            WriteLine(55, "加载充值排名完成");
        }
    }

    private void menuItem104_Click(object sender, EventArgs e)
    {
        if (World.红包雨 == null)
        {
            World.红包雨 = new 红包雨系统();
            WriteLine(2, "天降红包 开始");
            menuItem104.Text = "天降红包 开始";
        }
        else
        {
            World.红包雨.Dispose();
            World.红包雨 = null;
            WriteLine(2, "天降红包 结束");
            menuItem104.Text = "天降红包 未开";
        }
    }

    private void menuItem2_Click(object sender, EventArgs e)
    {
        if (menuItem2.Checked)
        {
            menuItem2.Checked = false;
            World.禁止PK = 0;
            WriteLine(55, "关闭禁止线路PK");
        }
        else
        {
            menuItem2.Checked = true;
            World.禁止PK = 1;
            WriteLine(55, "开启禁止线路PK");
        }
    }

    private void menuItem29_Click(object sender, EventArgs e)
    {
        if (menuItem29.Checked)
        {
            menuItem29.Checked = false;
            World.禁止开店 = 0;
            WriteLine(55, "关闭禁止线路开店");
        }
        else
        {
            menuItem29.Checked = true;
            World.禁止开店 = 1;
            WriteLine(55, "开启禁止线路开店");
        }
    }

    private void menuItem87_Click(object sender, EventArgs e)
    {
        if (menuItem87.Checked)
        {
            menuItem87.Checked = false;
            World.禁止交易 = 0;
            WriteLine(55, "关闭禁止线路交易");
        }
        else
        {
            menuItem87.Checked = true;
            World.禁止交易 = 1;
            WriteLine(55, "开启禁止线路交易");
        }
    }

    private void menuItem105_Click(object sender, EventArgs e)
    {
        if (World.南林钟离 == null)
        {
            World.南林钟离 = new BossClass();
            WriteLine(2, "南林钟离 开始");
            menuItem105.Text = "南林钟离 开启";
        }
        else
        {
            World.南林钟离.Dispose();
            World.南林钟离 = null;
            WriteLine(2, "南林钟离 结束");
            menuItem105.Text = "南林钟离 未开";
        }
    }

    private void menuItem106_Click(object sender, EventArgs e)
    {
        try
        {
            if (menuItem106.Checked)
            {
                menuItem106.Checked = false;
                World.AutGC = 0;
            }
            else
            {
                menuItem106.Checked = true;
                World.AutGC = 1;
            }
        }
        catch (Exception ex)
        {
            WriteLine(1, "自动清理内存错误" + ex.Message);
        }
    }

    private void menuItem107_Click(object sender, EventArgs e)
    {
        if (l != null)
        {
            new NetSet(l.Server).Show();
        }
    }

    private void menuItem108_Click(object sender, EventArgs e)
    {
        if (World.大乱斗 == null)
        {
            DBA.ExeSqlCommand("DELETE FROM 荣誉乱斗排行 where 分区信息='" + World.MaPhanKhu + "'", "GameServer");
            World.大乱斗 = new 大乱斗系统();
            WriteLine(2, "大乱斗 开始");
            menuItem108.Text = "大乱斗 开始";
        }
        else
        {
            World.大乱斗.Dispose();
            World.大乱斗 = null;
            WriteLine(2, "大乱斗 结束");
            menuItem108.Text = "大乱斗 未开";
        }
    }

    private void menuItem109_Click(object sender, EventArgs e)
    {
        world.Set大乱斗奖励();
    }

    private void menuItem110_Click(object sender, EventArgs e)
    {
        等级封印 等级封印2 = new 等级封印();
        等级封印2.Show();
    }

    private void menuItem111_Click(object sender, EventArgs e)
    {
        frmRobot frmRobot2 = new frmRobot(l);
        frmRobot2.Show();
    }

    private void menuItem112_Click(object sender, EventArgs e)
    {
        world.假人商店出售物品();
    }

    private void menuItem114_Click(object sender, EventArgs e)
    {
        RWSXB rWSXB = new RWSXB();
        rWSXB.textBoxName.Text = "";
        rWSXB.ShowDialog();
    }

    private void menuItem115_Click(object sender, EventArgs e)
    {
        BBGEdit bBGEdit = new BBGEdit();
        bBGEdit.Show();
    }

    private void menuItem117_Click(object sender, EventArgs e)
    {
        OpenEdit openEdit = new OpenEdit();
        openEdit.StartPosition = FormStartPosition.CenterParent;
        openEdit.ShowDialog();
    }

    private void menuItem116_Click(object sender, EventArgs e)
    {
        SELL sELL = new SELL();
        sELL.StartPosition = FormStartPosition.CenterParent;
        sELL.ShowDialog();
    }

    private void menuItem118_Click(object sender, EventArgs e)
    {
        ItemEdit itemEdit = new ItemEdit();
        itemEdit.StartPosition = FormStartPosition.CenterParent;
        itemEdit.ShowDialog();
    }

    private void menuItem119_Click(object sender, EventArgs e)
    {
        Form4 form = new Form4();
        form.ShowDialog();
    }

    private void menuItem120_Click(object sender, EventArgs e)
    {
        NPCADD nPCADD = new NPCADD();
        nPCADD.StartPosition = FormStartPosition.CenterParent;
        nPCADD.ShowDialog();
    }

    private void menuItem121_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("确定要初始化删除全部数据吗..无法恢复请在三考虑..", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
        {
            Thread thread = new Thread(Form2.FlushAl23);
            thread.Name = "Timer  Thread";
            thread.Start();
            WriteLine(55, "初始化数据完成.数据清理");
        }
    }

    private void menuItem122_Click(object sender, EventArgs e)
    {
        职业参数调整 职业参数调整2 = new 职业参数调整();
        职业参数调整2.StartPosition = FormStartPosition.CenterParent;
        职业参数调整2.ShowDialog();
    }

    private void menuItem123_Click(object sender, EventArgs e)
    {
        强化参数调整 强化参数调整2 = new 强化参数调整();
        强化参数调整2.StartPosition = FormStartPosition.CenterParent;
        强化参数调整2.ShowDialog();
    }

    private void menuItem126_Click(object sender, EventArgs e)
    {
        FormCreateCdk formCreateCdk = new FormCreateCdk();
        formCreateCdk.ShowDialog();
    }

    private void menuItem124_Click(object sender, EventArgs e)
    {
        全服叠加数 全服叠加数2 = new 全服叠加数();
        全服叠加数2.ShowDialog();
    }

    private void menuItem125_Click(object sender, EventArgs e)
    {
        if (!World.极限比武台服务.IsCompetitionStarted())
        {
            World.极限比武台服务.StartCompetition();
            WriteLine(2, "极限比武 开始");
            menuItem125.Text = "极限比武 开始";
        }
        else
        {
            World.极限比武台服务.EndCompetition();
            WriteLine(2, "极限比武 结束");
            menuItem125.Text = "极限比武 未开";
        }
    }

    private void menuItem127_Click(object sender, EventArgs e)
    {
        world.Set道具组合();
    }

    private void menuItem84_Click(object sender, EventArgs e)
    {
        Form5 form = new Form5();
        form.ShowDialog();
    }

    private void menuItem40_Click(object sender, EventArgs e)
    {

    }

    private void checkBox_ShowTextNew_CheckedChanged(object sender, EventArgs e)
    {
        this.richTextBox.Visible = this.checkBox_ShowTextNew.Checked;
    }

    private void menuItem94_Click(object sender, EventArgs e)
    {
        var MoTool = new HPHaddITEM();
        MoTool.Show();
    }
}
