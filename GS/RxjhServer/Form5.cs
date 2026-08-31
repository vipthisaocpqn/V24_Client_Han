using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RxjhServer.DbClss;

namespace RxjhServer;

public class Form5 : Form
{
	private IContainer icontainer_0;

	private Button button1;

	private Label label1;

	private TextBox textBox1;

	private Label label2;

	public Form5()
	{
		icontainer_0 = null;
		InitializeComponent();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		string text = textBox1.Text;
		string sqlCommand = "UPDATE TBL_ACCOUNT SET FLD_FQ = '" + text + "'";
		string sqlCommand2 = "UPDATE TBL_XWWL_Char SET FLD_FQID='" + text + "'";
		string sqlCommand3 = "UPDATE TBL_XWWL_Cw SET 分区='" + text + "'";
		string sqlCommand4 = "UPDATE TBL_XWWL_CWarehouse SET 分区='" + text + "'";
		string sqlCommand5 = "UPDATE TBL_XWWL_Guild SET 分区='" + text + "'";
		string sqlCommand6 = "UPDATE TBL_XWWL_GuildMember SET 分区='" + text + "'";
		string sqlCommand7 = "UPDATE TBL_XWWL_LWarehouse SET 分区='" + text + "'";
		string sqlCommand8 = "UPDATE TBL_XWWL_PublicWarehouse SET 分区='" + text + "'";
		string sqlCommand9 = "UPDATE TBL_XWWL_Warehouse SET 分区='" + text + "'";
		string sqlCommand10 = "UPDATE TBL_师徒数据 SET 分区='" + text + "'";
		string sqlCommand11 = "UPDATE 充值排名 SET 分区信息='" + text + "'";
		string sqlCommand12 = "UPDATE 每日任务 SET 分区='" + text + "'";
		string sqlCommand13 = "UPDATE 门战胜利门派 SET 分区信息='" + text + "'";
		string sqlCommand14 = "UPDATE 荣誉比武排行 SET 分区信息='" + text + "'";
		string sqlCommand15 = "UPDATE 荣誉乱斗排行 SET 分区信息='" + text + "'";
		string sqlCommand16 = "UPDATE 荣誉门派排行 SET FLD_FQ='" + text + "'";
		string sqlCommand17 = "UPDATE 荣誉势力排行 SET FLD_FQ='" + text + "'";
		string sqlCommand18 = "UPDATE 荣誉系统排行 SET FLD_FQ='" + text + "'";
		string sqlCommand19 = "UPDATE 岳父玫瑰排行 SET FLD_FQ='" + text + "'";
		string sqlCommand20 = "UPDATE 荣誉仙魔排行 SET 分区信息='" + text + "'";
		string sqlCommand21 = "UPDATE 天魔神宫信息 SET 分区='" + text + "'";
		string sqlCommand22 = "UPDATE 荣誉武林排行 SET FLD_FQ='" + text + "'";
		string sqlCommand23 = "UPDATE 荣誉讨伐排行 SET FLD_FQ='" + text + "'";
		DBA.ExeSqlCommand(sqlCommand, "rxjhaccount");
		DBA.ExeSqlCommand(sqlCommand2, "GameServer");
		DBA.ExeSqlCommand(sqlCommand3, "GameServer");
		DBA.ExeSqlCommand(sqlCommand4, "GameServer");
		DBA.ExeSqlCommand(sqlCommand5, "GameServer");
		DBA.ExeSqlCommand(sqlCommand6, "GameServer");
		DBA.ExeSqlCommand(sqlCommand7, "GameServer");
		DBA.ExeSqlCommand(sqlCommand8, "GameServer");
		DBA.ExeSqlCommand(sqlCommand9, "GameServer");
		DBA.ExeSqlCommand(sqlCommand10, "GameServer");
		DBA.ExeSqlCommand(sqlCommand11, "GameServer");
		DBA.ExeSqlCommand(sqlCommand12, "GameServer");
		DBA.ExeSqlCommand(sqlCommand13, "GameServer");
		DBA.ExeSqlCommand(sqlCommand14, "GameServer");
		DBA.ExeSqlCommand(sqlCommand15, "GameServer");
		DBA.ExeSqlCommand(sqlCommand16, "GameServer");
		DBA.ExeSqlCommand(sqlCommand17, "GameServer");
		DBA.ExeSqlCommand(sqlCommand18, "GameServer");
		DBA.ExeSqlCommand(sqlCommand19, "GameServer");
		DBA.ExeSqlCommand(sqlCommand20, "GameServer");
		DBA.ExeSqlCommand(sqlCommand21, "GameServer");
		DBA.ExeSqlCommand(sqlCommand22, "GameServer");
		DBA.ExeSqlCommand(sqlCommand23, "GameServer");
		Form1.WriteLine(3, "合区完成，可以开启游戏了！");
		MessageBox.Show("合区完成,可以进行开区了！", "友情提示");
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(201, 14);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Xác nhận hợp server";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã phân khu:";
            // 
            // textBox1
            // 
            this.textBox1.ForeColor = System.Drawing.Color.Red;
            this.textBox1.Location = new System.Drawing.Point(83, 15);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 21);
            this.textBox1.TabIndex = 2;
            this.textBox1.Text = "Điền khu cần giữ";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(14, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(264, 99);
            this.label2.TabIndex = 3;
            this.label2.Text = "CẢNH BÁO!! Trước khi hợp server xác nhận mã khu mới/cũ, mã hợp = khu đích...";
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(296, 163);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form5";
            this.Text = "Công cụ hợp server";
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}
