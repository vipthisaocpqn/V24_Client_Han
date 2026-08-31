using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace loginServer
{
	public class FormGg : Form
	{
		private ComboBox comboBox1;

		private TextBox textBox1;

		private Button button1;

		public FormGg()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (comboBox1.Text == "系统公告")
			{
				公告(0, textBox1.Text);
			}
			else if (comboBox1.Text == "系统滚动公告")
			{
				公告(1, textBox1.Text);
			}
			else if (comboBox1.Text == "系统提示")
			{
				公告(2, textBox1.Text);
			}
		}

		public void 公告(int id, string txt)
		{
			foreach (SockClient value in World.ServerLst.Values)
			{
				value.Sendd("发送公告|" + id + "|" + txt);
			}
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginServer.FormGg));
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			base.SuspendLayout();
			this.comboBox1.AutoCompleteCustomSource.AddRange(new string[3] { "系统公告", "系统滚动公告", "系统提示" });
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[3] { "系统公告", "系统滚动公告", "系统提示" });
			this.comboBox1.Location = new System.Drawing.Point(12, 12);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(92, 20);
			this.comboBox1.TabIndex = 0;
			this.comboBox1.Text = "系统公告";
			this.textBox1.Location = new System.Drawing.Point(12, 38);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(292, 151);
			this.textBox1.TabIndex = 1;
			this.button1.Location = new System.Drawing.Point(217, 9);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 2;
			this.button1.Text = "发送";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(button1_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(316, 201);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.comboBox1);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.Name = "FormGg";
			this.Text = "FormGg";
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
