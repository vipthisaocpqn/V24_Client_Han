using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace loginServer
{
	public class FormIpList : Form
	{
		private IContainer components;

		private ListView listView1;

		private ColumnHeader columnHeader5;

		private ColumnHeader columnHeader1;

		private ColumnHeader columnHeader2;

		private ColumnHeader columnHeader3;

		private ColumnHeader columnHeader4;

		private ContextMenuStrip contextMenuStrip1;

		private ToolStripMenuItem 封IPToolStripMenuItem;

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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginServer.FormIpList));
			this.listView1 = new System.Windows.Forms.ListView();
			this.columnHeader5 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader1 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader2 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader3 = new System.Windows.Forms.ColumnHeader();
			this.columnHeader4 = new System.Windows.Forms.ColumnHeader();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.封IPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[5] { this.columnHeader5, this.columnHeader1, this.columnHeader2, this.columnHeader3, this.columnHeader4 });
			this.listView1.ContextMenuStrip = this.contextMenuStrip1;
			this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.listView1.FullRowSelect = true;
			this.listView1.GridLines = true;
			this.listView1.HideSelection = false;
			this.listView1.Location = new System.Drawing.Point(0, 0);
			this.listView1.Name = "listView1";
			this.listView1.Size = new System.Drawing.Size(531, 388);
			this.listView1.TabIndex = 3;
			this.listView1.UseCompatibleStateImageBehavior = false;
			this.listView1.View = System.Windows.Forms.View.Details;
			this.columnHeader5.Text = "id";
			this.columnHeader5.Width = 95;
			this.columnHeader1.Text = "用户IP";
			this.columnHeader1.Width = 124;
			this.columnHeader2.Text = "所在服务器";
			this.columnHeader2.Width = 135;
			this.columnHeader3.Text = "在线时长";
			this.columnHeader3.Width = 75;
			this.columnHeader4.Text = "conn";
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.封IPToolStripMenuItem });
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(100, 26);
			this.封IPToolStripMenuItem.Name = "封IPToolStripMenuItem";
			this.封IPToolStripMenuItem.Size = new System.Drawing.Size(99, 22);
			this.封IPToolStripMenuItem.Text = "封IP";
			this.封IPToolStripMenuItem.Click += new System.EventHandler(封IPToolStripMenuItem_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(531, 388);
			base.Controls.Add(this.listView1);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "FormIpList";
			this.Text = "FormIpList";
			base.Load += new System.EventHandler(FormIpList_Load);
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		public FormIpList()
		{
			InitializeComponent();
		}

		private void FormIpList_Load(object sender, EventArgs e)
		{
			Bing();
		}

		private void Bing()
		{
			try
			{
				listView1.ListViewItemSorter = new ListViewColumnSorter();
				listView1.ColumnClick += ListViewHelper.ListView_ColumnClick;
				foreach (NetState value in World.ConnectLst.Values)
				{
					if (value != null)
					{
						listView1.Items.Insert(listView1.Items.Count, new ListViewItem(new string[5]
						{
							value.WorldId.ToString(),
							value.ToString(),
							value.packconn.ToString(),
							null,
							null
						}));
					}
				}
			}
			catch (Exception exLog) { loginServer.Form1.WriteLine(6, "[FormIpList.Bing] " + exLog.Message); }
		}

		private void 封IPToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		public void bind()
		{
		}
	}
}
