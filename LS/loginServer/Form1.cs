using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using loginServer.DbClss;
using loginServer.HelperTools;

namespace loginServer
{
	public class Form1 : Form
	{
		private static List<TxtClass> txt = new List<TxtClass>();

		private bool runn;

		private Thread thThreadRead;

		private Thread thThreadRead2;

		private World world;

		private System.Timers.Timer 自动连接;

		private System.Timers.Timer 自动查询封号;

		private System.Timers.Timer 多开查询;

		private Listener l;

		private BbcServer T;

		private WGServer W;

		private IContainer components;

		private MenuStrip menuStrip1;

		private ToolStripMenuItem 用户ToolStripMenuItem;

		private ToolStripMenuItem 用户列表ToolStripMenuItem;

		private FlickerFreePanel GraphPanel;

		private System.Windows.Forms.Timer timer1;

		private ToolStripMenuItem 重读配置ToolStripMenuItem;

		private StatusStrip statusStrip1;

		private ToolStripMenuItem 公告发送ToolStripMenuItem;

		private ToolStripMenuItem 封IP列表ToolStripMenuItem;

		private ToolStripMenuItem iP列表ToolStripMenuItem;

		private ToolStrip toolStrip1;

		private ToolStripTextBox toolStripTextBox1;

		private ToolStripButton toolStripButton1;

		private System.Windows.Forms.Timer timer2;

		private ToolStripMenuItem toolStripMenuItem1;

		private ToolStripMenuItem toolStripMenuItem2;

		private ToolStripMenuItem 是否开启错误提示ToolStripMenuItem;

		private ToolStripMenuItem 踢出所有用户ToolStripMenuItem;

		public Form1()
		{
			InitializeComponent();
			_instance = this;
			KhoiTaoLogBox();
		}

		private static Form1 _instance;

		// === Log box moi (31/8): RichTextBox cho phep chon/copy log (Ctrl+A/Ctrl+C + menu chuot phai) ===
		private RichTextBox LogBox;

		private void KhoiTaoLogBox()
		{
			LogBox = new RichTextBox();
			LogBox.ReadOnly = true;
			LogBox.BackColor = Color.White;
			LogBox.Font = new Font("Consolas", 9f);
			LogBox.Dock = DockStyle.Fill;
			LogBox.BorderStyle = BorderStyle.None;
			LogBox.ContextMenuStrip = new ContextMenuStrip();
			var miCopy = new ToolStripMenuItem("Copy");
			miCopy.Click += delegate { LogBox.Copy(); };
			var miSelAll = new ToolStripMenuItem("Select all");
			miSelAll.Click += delegate { LogBox.SelectAll(); };
			LogBox.ContextMenuStrip.Items.Add(miCopy);
			LogBox.ContextMenuStrip.Items.Add(miSelAll);
			GraphPanel.Controls.Add(LogBox);
			LogBox.BringToFront();
		}

		// Mau theo loai log — dung chung cho RichTextBox (giong bang mau cua Graphics cu)
		private static Color MauLog(int type)
		{
			switch (type)
			{
				case 1: return Color.Red;
				case 3: return Color.Green;
				case 4: return Color.Teal;
				case 5: return Color.DodgerBlue;
				case 6: return Color.Blue;
				default: return Color.Black;
			}
		}

		private void AppendLogSafe(TxtClass item)
		{
			try
			{
				if (LogBox == null || LogBox.IsDisposed) return;
				if (LogBox.InvokeRequired)
				{
					LogBox.BeginInvoke((MethodInvoker)delegate { AppendLogSafe(item); });
					return;
				}
				Color c = MauLog(item.type);
				LogBox.SelectionStart = LogBox.TextLength;
				LogBox.SelectionLength = 0;
				LogBox.SelectionColor = c;
				LogBox.AppendText(item.Txt + Environment.NewLine);
				// gioi han ~500 dong de tranh RAM phinh
				if (LogBox.Lines.Length > 500)
				{
					LogBox.Lines = LogBox.Lines.Skip(LogBox.Lines.Length - 500).ToArray();
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[Form1.AppendLogSafe] " + exLog.Message); }
		}

		private void GraphPanel_Paint(object sender, PaintEventArgs e)
		{
			try
			{
				Graphics graphics = e.Graphics;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.PixelOffsetMode = PixelOffsetMode.None;
				string s = "连接:" + World.ConnectLst.Count + "  主Socket:" + World.主Socket + "  服务器数量:" + World.ServerLst.Count + "  在线玩家:" + World.Players.Count + "  登陆列队:" + World.Connect.Count + "  狮子列队:" + World.狮子吼List.Count;
				graphics.DrawString(s, Control.DefaultFont, Brushes.Black, new Point(50, 5));
				int num = 0;
				foreach (TxtClass item in txt)
				{
					switch (item.type)
					{
					case 0:
						graphics.DrawString(item.Txt, Control.DefaultFont, Brushes.Black, new Point(5, num += 17));
						break;
					case 1:
						graphics.DrawString(item.Txt, Control.DefaultFont, Brushes.Red, new Point(5, num += 17));
						break;
					case 2:
						graphics.DrawString(item.Txt, Control.DefaultFont, Brushes.Black, new Point(5, num += 17));
						break;
					case 3:
						graphics.DrawString(item.Txt, Control.DefaultFont, Brushes.Green, new Point(5, num += 17));
						break;
					case 4:
						graphics.DrawString(item.Txt, Control.DefaultFont, Brushes.Teal, new Point(5, num += 17));
						break;
					case 5:
						graphics.DrawString(item.Txt, Control.DefaultFont, Brushes.DodgerBlue, new Point(5, num += 17));
						break;
					case 6:
						graphics.DrawString(item.Txt, Control.DefaultFont, Brushes.Blue, new Point(5, num += 17));
						break;
					default:
						graphics.DrawString(item.Txt, Control.DefaultFont, Brushes.Black, new Point(5, num += 17));
						break;
					}
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[Form1.GraphPanel_Paint] " + exLog.Message); }
		}

		public static void WriteLine(int type, string txtt)
		{
			switch (type)
			{
			case 1:
				logo.FileTxtLog(txtt);
				break;
			case 5:
				logo.FileTxtLog3(txtt);
				break;
			case 6:
				logo.FileTxtLog2(txtt);
				break;
			case 99:
				logo.FileTxtLog1(txtt);
				txt.Add(new TxtClass(type, txtt));
				return;
			}
			int num = 20;
			TxtClass item = new TxtClass(type, txtt);
			lock (txt)
			{
				txt.Add(item);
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
			}
			// RichTextBox log (31/8): cap nhat UI tu socket thread an toan qua BeginInvoke
			try
			{
				if (_instance != null && _instance.LogBox != null && !_instance.LogBox.IsDisposed)
				{
					_instance.AppendLogSafe(item);
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[Form1.WriteLine.LogBox] " + exLog.Message); }
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			world = new World();
			world.SetConfig();
			l = new Listener((ushort)World.游戏登陆服务器端口);
			T = new BbcServer("127.0.0.1", World.帐号验证服务器端口);
			new BbdServer("127.0.0.1", World.AtPort).Start();
			World.游戏登陆服务器端口1 = World.游戏登陆服务器端口;
			W = new WGServer("127.0.0.1", World.转发器网关服务端口);
			W.Start();
			thThreadRead = new Thread(FlushAll);
			thThreadRead.Name = "FlushAll";
			thThreadRead.Start();
			thThreadRead2 = new Thread(FlushSERAll);
			thThreadRead2.Name = "FlushSERAll";
			thThreadRead2.Start();
			自动连接 = new System.Timers.Timer(10000.0);
			自动连接.Elapsed += 自动连接事件;
			自动连接.AutoReset = true;
			自动连接.Enabled = true;
			自动查询封号 = new System.Timers.Timer(3600000.0);
			自动查询封号.Elapsed += 查询封号;
			自动查询封号.AutoReset = true;
			自动查询封号.Enabled = true;
			多开查询 = new System.Timers.Timer(180000.0);
			多开查询.Elapsed += 多开查询时间结束事件;
			多开查询.AutoReset = true;
			多开查询.Enabled = true;
			Text = Text + "_" + World.服务器名 + "_" + Assembly.GetExecutingAssembly().GetName().Version.ToString();
		}

		private void 自动连接事件(object source, ElapsedEventArgs e)
		{
			自动连接.Interval = World.自动连接时间 * 1000;
			if (toolStripMenuItem1.Checked)
			{
				if (l != null)
				{
					l.Dispose();
				}
				Random random = new Random();
				World.游戏登陆服务器端口1 = World.游戏登陆服务器端口 + random.Next(1, 101);
				l = new Listener((ushort)World.游戏登陆服务器端口1);
				World.端口更换通知();
			}
			if (!World.主Socket)
			{
				if (l != null)
				{
					l.Dispose();
				}
				l = new Listener((ushort)World.游戏登陆服务器端口1);
				World.端口更换通知();
			}
		}

		private void 多开查询时间结束事件(object source, ElapsedEventArgs e)
		{
			int num = 0;
			ThreadSafeDictionary<string, playerS> threadSafeDictionary = new ThreadSafeDictionary<string, playerS>();
			ThreadSafeDictionary<string, playerS> threadSafeDictionary2 = new ThreadSafeDictionary<string, playerS>();
			Queue queue = Queue.Synchronized(new Queue());
			Queue queue2 = Queue.Synchronized(new Queue());
			List<string> list = new List<string>();
			try
			{
				world.加载多开用户();
				if (World.复查查询多开 == 0)
				{
					return;
				}
				playerS value;
				foreach (playerS item in (IEnumerable<playerS>)World.Players.Values)
				{
					if (item == null)
					{
						continue;
					}
					num = 1;
					if (item.绑定账号.Length > 0 && int.Parse(item.离线挂机) == 0 && item.UserId.Length > 0)
					{
						num = 2;
						queue2.Enqueue(item);
						num = 3;
						if (!threadSafeDictionary2.TryGetValue(item.UserId, out value))
						{
							num = 4;
							threadSafeDictionary2.Add(item.UserId, item);
							num = 5;
						}
					}
				}
				num = 6;
				while (queue2.Count > 0)
				{
					playerS playerS2 = (playerS)queue2.Dequeue();
					if (!list.Contains(playerS2.绑定账号))
					{
						list.Add(playerS2.绑定账号);
						foreach (playerS value3 in threadSafeDictionary2.Values)
						{
							if (RxjhClass.IsEquals(playerS2.绑定账号, value3.绑定账号) && !threadSafeDictionary.TryGetValue(value3.UserId, out value))
							{
								num = 11;
								threadSafeDictionary.Add(value3.UserId, value3);
							}
						}
						foreach (playerS value4 in threadSafeDictionary.Values)
						{
							queue.Enqueue(value4);
						}
						while (queue.Count > World.复查多开数量)
						{
							playerS playerS3 = (playerS)queue.Dequeue();
							bool flag = false;
							if (World.RunMoreClass.TryGetValue(playerS3.绑定账号, out var value2) && DateTime.Now < value2.Time && queue.Count <= value2.Number)
							{
								flag = true;
							}
							if (flag)
							{
								continue;
							}
							switch (World.复查查询操作)
							{
							case 1:
							{
								num = 16;
								WriteLine(99, "多开被踢号  数量：" + threadSafeDictionary.Count + "  帐号：" + playerS3.UserId + "  绑定帐号：" + playerS3.绑定账号);
								num = 17;
								playerS playerS5 = World.查询玩家(playerS3.UserId);
								num = 17;
								if (playerS5 != null)
								{
									num = 19;
									World.Players.Remove(playerS3.UserId);
									num = 20;
									World.服务器踢出ID(playerS5.ServerID, playerS5.WorldID);
									num = 20;
									playerS5.npcyd.Dispose();
									num = 21;
								}
								Thread.Sleep(5);
								break;
							}
							case 2:
							{
								WriteLine(99, "多开被封号  数量：" + threadSafeDictionary.Count + "  帐号：" + playerS3.UserId + "  绑定帐号：" + playerS3.绑定账号);
								playerS playerS4 = World.查询玩家(playerS3.UserId);
								if (playerS4 != null)
								{
									World.Players.Remove(playerS3.UserId);
									World.服务器踢出ID(playerS4.ServerID, playerS4.WorldID);
									playerS4.npcyd.Dispose();
								}
								DBA.ExeSqlCommand("UPDATE  TBL_ACCOUNT  SET  FLD_ZT=24  WHERE  FLD_ID='" + playerS3.UserId + "'", "rxjhaccount");
								Thread.Sleep(5);
								break;
							}
							}
						}
						Thread.Sleep(5);
					}
					Thread.Sleep(5);
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, num + "  查询多开出错  ：" + ex.Message);
			}
			finally
			{
				queue.Clear();
				list.Clear();
				threadSafeDictionary.Clear();
				threadSafeDictionary2.Clear();
				queue2.Clear();
			}
		}

		private void 查询封号(object source, ElapsedEventArgs e)
		{
			try
			{
				World.查询封号();
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[Form1.查询封号] " + exLog.Message); }
		}

		private void toolStripMenuItem1_Click(object sender, EventArgs e)
		{
			if (toolStripMenuItem1.Checked)
			{
				toolStripMenuItem1.Checked = false;
			}
			else
			{
				toolStripMenuItem1.Checked = true;
			}
		}

		private void toolStripMenuItem2_Click(object sender, EventArgs e)
		{
			if (l != null)
			{
				l.Dispose();
				l = null;
				return;
			}
			Random random = new Random();
			World.游戏登陆服务器端口1 = World.游戏登陆服务器端口 + random.Next(1, 101);
			l = new Listener((ushort)World.游戏登陆服务器端口1);
			World.端口更换通知();
		}

		private void FlushAll()
		{
			try
			{
				while (true)
				{
					if (!toolStripMenuItem1.Checked && World.ConnectLst.Count > World.游戏登陆端口最大连接数)
					{
						if (l != null)
						{
							l.Dispose();
						}
						Random random = new Random();
						World.游戏登陆服务器端口1 = World.游戏登陆服务器端口 + random.Next(1, 101);
						l = new Listener((ushort)World.游戏登陆服务器端口1);
						World.端口更换通知();
					}
					Thread.Sleep(1);
					World.ProcessDisposedQueue();
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, "FlushAll  错误" + ex.Message);
				if (!runn)
				{
					thThreadRead = new Thread(FlushAll);
					thThreadRead.Name = "FlushAll";
					thThreadRead.Start();
				}
			}
		}

		private void FlushSERAll()
		{
			try
			{
				while (true)
				{
					Thread.Sleep(1);
					World.ProcessSerQueue();
				}
			}
			catch (Exception ex)
			{
				WriteLine(1, "FlushSERAll  错误" + ex.Message);
				if (!runn)
				{
					thThreadRead2 = new Thread(FlushSERAll);
					thThreadRead2.Name = "FlushSERAll";
					thThreadRead2.Start();
				}
			}
		}

		private void timer2_Tick(object sender, EventArgs e)
		{
			World.Process狮子吼Queue();
		}

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			try
			{
				runn = true;
				Thread.Sleep(10);
				thThreadRead.Abort();
				thThreadRead = null;
				thThreadRead2.Abort();
				thThreadRead2 = null;
				if (l != null)
				{
					l.Dispose();
					l = null;
				}
				if (T != null)
				{
					T.Dispose();
					T = null;
				}
				if (W != null)
				{
					W.Dispose();
					W = null;
				}
				if (自动连接 != null)
				{
					自动连接.Enabled = false;
					自动连接.Close();
					自动连接.Dispose();
					自动连接 = null;
				}
				if (自动查询封号 != null)
				{
					自动查询封号.Enabled = false;
					自动查询封号.Close();
					自动查询封号.Dispose();
					自动查询封号 = null;
				}
				if (多开查询 != null)
				{
					多开查询.Enabled = false;
					多开查询.Close();
					多开查询.Dispose();
					多开查询 = null;
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[Form1.Form1_FormClosing] " + exLog.Message); }
		}

		private void Form1_FormClosed(object sender, FormClosedEventArgs e)
		{
		}

		private void 用户列表ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new userlist().ShowDialog();
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			GraphPanel.Invalidate();
		}

		private void 重读配置ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			world.SetConfig();
		}

		private void 公告发送ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new FormGg().ShowDialog();
		}

		private void 封IP列表ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new BinIP().ShowDialog();
		}

		private void iP列表ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			new FormIpList().ShowDialog();
		}

		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			try
			{
				byte[] array = Converter.hexStringToByte(toolStripTextBox1.Text);
				foreach (NetState value in World.ConnectLst.Values)
				{
					value?.Send(array, array.Length);
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[Form1.toolStripButton1_Click] " + exLog.Message); }
		}

		private void 踢出所有用户ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				lock (World.Players)
				{
					foreach (playerS item in (IEnumerable<playerS>)World.Players.Values)
					{
						if (item != null)
						{
							World.Players.Remove(item.UserId);
							World.服务器踢出ID(item.ServerID, item.WorldID);
							item.npcyd.Dispose();
							Thread.Sleep(5);
						}
					}
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[Form1.踢出所有用户ToolStripMenuItem_Click] " + exLog.Message); }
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginServer.Form1));
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.用户ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
			this.用户列表ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.重读配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.公告发送ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.封IP列表ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.iP列表ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.踢出所有用户ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.是否开启错误提示ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.toolStrip1 = new System.Windows.Forms.ToolStrip();
			this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
			this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
			this.timer2 = new System.Windows.Forms.Timer(this.components);
			this.GraphPanel = new loginServer.FlickerFreePanel();
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.menuStrip1.SuspendLayout();
			this.toolStrip1.SuspendLayout();
			this.GraphPanel.SuspendLayout();
			base.SuspendLayout();
			this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.用户ToolStripMenuItem });
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
			this.menuStrip1.Size = new System.Drawing.Size(671, 25);
			this.menuStrip1.TabIndex = 0;
			this.menuStrip1.Text = "menuStrip1";
			this.用户ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[9] { this.toolStripMenuItem1, this.toolStripMenuItem2, this.用户列表ToolStripMenuItem, this.重读配置ToolStripMenuItem, this.公告发送ToolStripMenuItem, this.封IP列表ToolStripMenuItem, this.iP列表ToolStripMenuItem, this.踢出所有用户ToolStripMenuItem, this.是否开启错误提示ToolStripMenuItem });
			this.用户ToolStripMenuItem.Name = "用户ToolStripMenuItem";
			this.用户ToolStripMenuItem.Size = new System.Drawing.Size(44, 21);
			this.用户ToolStripMenuItem.Text = "用户";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new System.Drawing.Size(172, 22);
			this.toolStripMenuItem1.Text = "自动连接";
			this.toolStripMenuItem1.Click += new System.EventHandler(toolStripMenuItem1_Click);
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new System.Drawing.Size(172, 22);
			this.toolStripMenuItem2.Text = "开始";
			this.toolStripMenuItem2.Click += new System.EventHandler(toolStripMenuItem2_Click);
			this.用户列表ToolStripMenuItem.Name = "用户列表ToolStripMenuItem";
			this.用户列表ToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
			this.用户列表ToolStripMenuItem.Text = "用户列表";
			this.用户列表ToolStripMenuItem.Click += new System.EventHandler(用户列表ToolStripMenuItem_Click);
			this.重读配置ToolStripMenuItem.Name = "重读配置ToolStripMenuItem";
			this.重读配置ToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
			this.重读配置ToolStripMenuItem.Text = "重读配置";
			this.重读配置ToolStripMenuItem.Click += new System.EventHandler(重读配置ToolStripMenuItem_Click);
			this.公告发送ToolStripMenuItem.Name = "公告发送ToolStripMenuItem";
			this.公告发送ToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
			this.公告发送ToolStripMenuItem.Text = "公告发送";
			this.公告发送ToolStripMenuItem.Click += new System.EventHandler(公告发送ToolStripMenuItem_Click);
			this.封IP列表ToolStripMenuItem.Name = "封IP列表ToolStripMenuItem";
			this.封IP列表ToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
			this.封IP列表ToolStripMenuItem.Text = "封IP列表";
			this.封IP列表ToolStripMenuItem.Click += new System.EventHandler(封IP列表ToolStripMenuItem_Click);
			this.iP列表ToolStripMenuItem.Name = "iP列表ToolStripMenuItem";
			this.iP列表ToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
			this.iP列表ToolStripMenuItem.Text = "IP列表";
			this.iP列表ToolStripMenuItem.Click += new System.EventHandler(iP列表ToolStripMenuItem_Click);
			this.踢出所有用户ToolStripMenuItem.Name = "踢出所有用户ToolStripMenuItem";
			this.踢出所有用户ToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
			this.踢出所有用户ToolStripMenuItem.Text = "踢出所有用户";
			this.踢出所有用户ToolStripMenuItem.Click += new System.EventHandler(踢出所有用户ToolStripMenuItem_Click);
			this.是否开启错误提示ToolStripMenuItem.Name = "是否开启错误提示ToolStripMenuItem";
			this.是否开启错误提示ToolStripMenuItem.Size = new System.Drawing.Size(172, 22);
			this.是否开启错误提示ToolStripMenuItem.Text = "是否开启错误提示";
			this.是否开启错误提示ToolStripMenuItem.Click += new System.EventHandler(是否开启错误提示ToolStripMenuItem_Click);
			this.timer1.Enabled = true;
			this.timer1.Interval = 500;
			this.timer1.Tick += new System.EventHandler(timer1_Tick);
			this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.toolStripTextBox1, this.toolStripButton1 });
			this.toolStrip1.Location = new System.Drawing.Point(0, 25);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new System.Drawing.Size(671, 25);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			this.toolStripTextBox1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9f);
			this.toolStripTextBox1.Name = "toolStripTextBox1";
			this.toolStripTextBox1.Size = new System.Drawing.Size(200, 25);
			this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
			this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolStripButton1.Name = "toolStripButton1";
			this.toolStripButton1.Size = new System.Drawing.Size(36, 22);
			this.toolStripButton1.Text = "发送";
			this.toolStripButton1.Click += new System.EventHandler(toolStripButton1_Click);
			this.timer2.Enabled = true;
			this.timer2.Interval = 21000;
			this.timer2.Tick += new System.EventHandler(timer2_Tick);
			this.GraphPanel.BackColor = System.Drawing.Color.GhostWhite;
			this.GraphPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.GraphPanel.Controls.Add(this.statusStrip1);
			this.GraphPanel.Dock = System.Windows.Forms.DockStyle.Fill;
			this.GraphPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			this.GraphPanel.Location = new System.Drawing.Point(0, 50);
			this.GraphPanel.Name = "GraphPanel";
			this.GraphPanel.Size = new System.Drawing.Size(671, 394);
			this.GraphPanel.TabIndex = 0;
			this.GraphPanel.Paint += new System.Windows.Forms.PaintEventHandler(GraphPanel_Paint);
			this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.statusStrip1.Location = new System.Drawing.Point(0, 368);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.Size = new System.Drawing.Size(667, 22);
			this.statusStrip1.TabIndex = 0;
			this.statusStrip1.Text = "statusStrip1";
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(671, 444);
			base.Controls.Add(this.GraphPanel);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.menuStrip1);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MainMenuStrip = this.menuStrip1;
			base.Name = "Form1";
			this.Text = "LoginServer";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(Form1_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(Form1_FormClosed);
			base.Load += new System.EventHandler(Form1_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.GraphPanel.ResumeLayout(false);
			this.GraphPanel.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private void 是否开启错误提示ToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (是否开启错误提示ToolStripMenuItem.Checked)
			{
				是否开启错误提示ToolStripMenuItem.Checked = false;
				World.是否开启票红字 = 0;
			}
			else
			{
				是否开启错误提示ToolStripMenuItem.Checked = true;
				World.是否开启票红字 = 1;
			}
		}
	}
}
