namespace AutoComboBox
{
	// Token: 0x02000088 RID: 136
	public partial class SchoolYearChooserCtrl : global::System.Windows.Forms.UserControl
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x0002D560 File Offset: 0x0002C560
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0002D59C File Offset: 0x0002C59C
		private void InitializeComponent()
		{
			this.btn_moveRight = new global::System.Windows.Forms.Button();
			this.btn_moveLeft = new global::System.Windows.Forms.Button();
			this.lbl_year = new global::System.Windows.Forms.Label();
			this.lbl_dates = new global::System.Windows.Forms.Label();
			this.btn_now = new global::System.Windows.Forms.Button();
			this.p_yearText = new global::System.Windows.Forms.Panel();
			this.p_yearText.SuspendLayout();
			base.SuspendLayout();
			this.btn_moveRight.BackColor = global::System.Drawing.SystemColors.Control;
			this.btn_moveRight.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_moveRight.Font = new global::System.Drawing.Font("Marlett", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 2);
			this.btn_moveRight.Location = new global::System.Drawing.Point(188, 0);
			this.btn_moveRight.Name = "btn_moveRight";
			this.btn_moveRight.Size = new global::System.Drawing.Size(36, 35);
			this.btn_moveRight.TabIndex = 0;
			this.btn_moveRight.Text = "4";
			this.btn_moveRight.Click += new global::System.EventHandler(this.btn_moveRight_Click);
			this.btn_moveLeft.BackColor = global::System.Drawing.SystemColors.Control;
			this.btn_moveLeft.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_moveLeft.Font = new global::System.Drawing.Font("Marlett", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 2);
			this.btn_moveLeft.Location = new global::System.Drawing.Point(112, 0);
			this.btn_moveLeft.Name = "btn_moveLeft";
			this.btn_moveLeft.Size = new global::System.Drawing.Size(36, 35);
			this.btn_moveLeft.TabIndex = 1;
			this.btn_moveLeft.Text = "3";
			this.btn_moveLeft.Click += new global::System.EventHandler(this.btn_moveLeft_Click);
			this.lbl_year.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lbl_year.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_year.Location = new global::System.Drawing.Point(2, 2);
			this.lbl_year.Name = "lbl_year";
			this.lbl_year.Size = new global::System.Drawing.Size(106, 21);
			this.lbl_year.TabIndex = 2;
			this.lbl_year.Text = "2005 - 2006";
			this.lbl_year.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.lbl_dates.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.lbl_dates.Font = new global::System.Drawing.Font("Arial", 6f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_dates.Location = new global::System.Drawing.Point(2, 23);
			this.lbl_dates.Name = "lbl_dates";
			this.lbl_dates.Size = new global::System.Drawing.Size(106, 8);
			this.lbl_dates.TabIndex = 3;
			this.lbl_dates.Text = "May 1 - April 30";
			this.lbl_dates.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.btn_now.BackColor = global::System.Drawing.SystemColors.Control;
			this.btn_now.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_now.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btn_now.Location = new global::System.Drawing.Point(148, 0);
			this.btn_now.Name = "btn_now";
			this.btn_now.Size = new global::System.Drawing.Size(40, 35);
			this.btn_now.TabIndex = 4;
			this.btn_now.Text = "Now";
			this.btn_now.Click += new global::System.EventHandler(this.btn_now_Click);
			this.p_yearText.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.p_yearText.Controls.Add(this.lbl_year);
			this.p_yearText.Controls.Add(this.lbl_dates);
			this.p_yearText.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.p_yearText.DockPadding.All = 2;
			this.p_yearText.Location = new global::System.Drawing.Point(0, 0);
			this.p_yearText.Name = "p_yearText";
			this.p_yearText.Size = new global::System.Drawing.Size(112, 35);
			this.p_yearText.TabIndex = 5;
			this.BackColor = global::System.Drawing.SystemColors.ControlLightLight;
			base.Controls.Add(this.p_yearText);
			base.Controls.Add(this.btn_moveLeft);
			base.Controls.Add(this.btn_now);
			base.Controls.Add(this.btn_moveRight);
			this.ForeColor = global::System.Drawing.SystemColors.ControlText;
			base.Name = "SchoolYearChooserCtrl";
			base.Size = new global::System.Drawing.Size(224, 35);
			this.p_yearText.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000482 RID: 1154
		private global::System.Windows.Forms.Button btn_moveRight;

		// Token: 0x04000483 RID: 1155
		private global::System.Windows.Forms.Button btn_moveLeft;

		// Token: 0x04000484 RID: 1156
		private global::System.Windows.Forms.Label lbl_year;

		// Token: 0x04000485 RID: 1157
		private global::System.Windows.Forms.Label lbl_dates;

		// Token: 0x04000486 RID: 1158
		private global::System.Windows.Forms.Panel p_yearText;

		// Token: 0x04000487 RID: 1159
		private global::System.Windows.Forms.Button btn_now;

		// Token: 0x04000488 RID: 1160
		private global::System.ComponentModel.Container components = null;
	}
}
