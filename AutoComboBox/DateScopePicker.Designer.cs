namespace AutoComboBox
{
	// Token: 0x020000AD RID: 173
	public partial class DateScopePicker : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000675 RID: 1653 RVA: 0x00033C64 File Offset: 0x00032C64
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

		// Token: 0x06000676 RID: 1654 RVA: 0x00033CA0 File Offset: 0x00032CA0
		private void InitializeComponent()
		{
			this.lbl_yearRange = new global::System.Windows.Forms.Label();
			this.btn_now = new global::System.Windows.Forms.Button();
			this.btn_yearUp = new global::System.Windows.Forms.Button();
			this.btn_yearDown = new global::System.Windows.Forms.Button();
			this.lbl_availableDateRange = new global::System.Windows.Forms.Label();
			this.cmb_availableDateRanges = new global::AutoComboBox.AutoComboBox();
			base.SuspendLayout();
			this.lbl_yearRange.BackColor = global::System.Drawing.SystemColors.Info;
			this.lbl_yearRange.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.lbl_yearRange.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.lbl_yearRange.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_yearRange.ForeColor = global::System.Drawing.SystemColors.InfoText;
			this.lbl_yearRange.Location = new global::System.Drawing.Point(300, 2);
			this.lbl_yearRange.Name = "lbl_yearRange";
			this.lbl_yearRange.Size = new global::System.Drawing.Size(88, 28);
			this.lbl_yearRange.TabIndex = 5;
			this.lbl_yearRange.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.btn_now.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_now.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btn_now.Font = new global::System.Drawing.Font("Arial", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btn_now.Location = new global::System.Drawing.Point(388, 2);
			this.btn_now.Name = "btn_now";
			this.btn_now.Size = new global::System.Drawing.Size(56, 28);
			this.btn_now.TabIndex = 8;
			this.btn_now.Text = "NOW";
			this.btn_now.Click += new global::System.EventHandler(this.btn_now_Click);
			this.btn_yearUp.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_yearUp.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btn_yearUp.Font = new global::System.Drawing.Font("Marlett", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 2);
			this.btn_yearUp.Location = new global::System.Drawing.Point(444, 2);
			this.btn_yearUp.Name = "btn_yearUp";
			this.btn_yearUp.Size = new global::System.Drawing.Size(32, 28);
			this.btn_yearUp.TabIndex = 7;
			this.btn_yearUp.Text = "5";
			this.btn_yearUp.Click += new global::System.EventHandler(this.btn_yearUp_Click);
			this.btn_yearDown.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn_yearDown.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
			this.btn_yearDown.Font = new global::System.Drawing.Font("Marlett", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 2);
			this.btn_yearDown.Location = new global::System.Drawing.Point(476, 2);
			this.btn_yearDown.Name = "btn_yearDown";
			this.btn_yearDown.Size = new global::System.Drawing.Size(32, 28);
			this.btn_yearDown.TabIndex = 6;
			this.btn_yearDown.Text = "6";
			this.btn_yearDown.Click += new global::System.EventHandler(this.btn_yearDown_Click);
			this.lbl_availableDateRange.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.lbl_availableDateRange.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lbl_availableDateRange.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_availableDateRange.Location = new global::System.Drawing.Point(2, 2);
			this.lbl_availableDateRange.Name = "lbl_availableDateRange";
			this.lbl_availableDateRange.Size = new global::System.Drawing.Size(298, 28);
			this.lbl_availableDateRange.TabIndex = 10;
			this.lbl_availableDateRange.Text = "label1";
			this.lbl_availableDateRange.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.cmb_availableDateRanges.AutoCompleteEnabled = true;
			this.cmb_availableDateRanges.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.cmb_availableDateRanges.Location = new global::System.Drawing.Point(2, 2);
			this.cmb_availableDateRanges.Name = "cmb_availableDateRanges";
			this.cmb_availableDateRanges.Size = new global::System.Drawing.Size(298, 26);
			this.cmb_availableDateRanges.TabIndex = 11;
			this.cmb_availableDateRanges.Visible = false;
			base.Controls.Add(this.cmb_availableDateRanges);
			base.Controls.Add(this.lbl_availableDateRange);
			base.Controls.Add(this.lbl_yearRange);
			base.Controls.Add(this.btn_now);
			base.Controls.Add(this.btn_yearUp);
			base.Controls.Add(this.btn_yearDown);
			base.DockPadding.All = 2;
			this.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Name = "DateScopePicker";
			base.Size = new global::System.Drawing.Size(510, 32);
			base.Load += new global::System.EventHandler(this.DateScopePicker_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000516 RID: 1302
		private global::System.Windows.Forms.Label lbl_yearRange;

		// Token: 0x04000517 RID: 1303
		private global::System.Windows.Forms.Button btn_now;

		// Token: 0x04000518 RID: 1304
		private global::System.Windows.Forms.Button btn_yearUp;

		// Token: 0x04000519 RID: 1305
		private global::System.Windows.Forms.Button btn_yearDown;

		// Token: 0x0400051A RID: 1306
		private global::System.Windows.Forms.Label lbl_availableDateRange;

		// Token: 0x0400051B RID: 1307
		private global::AutoComboBox.AutoComboBox cmb_availableDateRanges;

		// Token: 0x0400051C RID: 1308
		private global::System.ComponentModel.Container components = null;
	}
}
