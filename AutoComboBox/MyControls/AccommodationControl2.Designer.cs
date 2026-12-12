namespace AutoComboBox.MyControls
{
	// Token: 0x02000047 RID: 71
	public partial class AccommodationControl2 : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x060002AB RID: 683 RVA: 0x00016298 File Offset: 0x00015298
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000162D0 File Offset: 0x000152D0
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::AutoComboBox.MyControls.AccommodationControl2));
			this.lbl = new global::System.Windows.Forms.Label();
			this.btn = new global::System.Windows.Forms.Button();
			this.chk = new global::System.Windows.Forms.CheckBox();
			this.cmb = new global::AutoComboBox.AutoComboBox();
			this.txt = new global::System.Windows.Forms.TextBox();
			this.dtp = new global::AutoComboBox.MyDateTimePicker();
			base.SuspendLayout();
			this.lbl.BackColor = global::System.Drawing.SystemColors.Info;
			this.lbl.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.lbl.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.lbl.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl.ForeColor = global::System.Drawing.SystemColors.InfoText;
			this.lbl.Location = new global::System.Drawing.Point(485, 1);
			this.lbl.Name = "lbl";
			this.lbl.Size = new global::System.Drawing.Size(143, 30);
			this.lbl.TabIndex = 22;
			this.lbl.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.btn.AccessibleDescription = "Open popup window editor for this information";
			this.btn.AccessibleName = "Open popup window editor for this information";
			this.btn.BackColor = global::System.Drawing.SystemColors.Control;
			this.btn.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("btn.BackgroundImage");
			this.btn.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Center;
			this.btn.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.btn.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.btn.ForeColor = global::System.Drawing.SystemColors.Control;
			this.btn.Location = new global::System.Drawing.Point(628, 1);
			this.btn.Name = "btn";
			this.btn.Size = new global::System.Drawing.Size(18, 30);
			this.btn.TabIndex = 31;
			this.btn.TabStop = false;
			this.btn.UseVisualStyleBackColor = false;
			this.btn.Click += new global::System.EventHandler(this.btn_Click);
			this.chk.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.chk.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chk.Location = new global::System.Drawing.Point(1, 1);
			this.chk.Name = "chk";
			this.chk.Size = new global::System.Drawing.Size(184, 30);
			this.chk.TabIndex = 33;
			this.chk.Text = "Accommodation";
			this.chk.UseVisualStyleBackColor = true;
			this.chk.CheckedChanged += new global::System.EventHandler(this.chk_CheckedChanged);
			this.cmb.AccessibleRole = global::System.Windows.Forms.AccessibleRole.ComboBox;
			this.cmb.AllowUserToEnterAnyText = true;
			this.cmb.AltValueMember = null;
			this.cmb.AutoCompleteEnabled = true;
			this.cmb.CalcButtonCid = 0;
			this.cmb.ChildLookupGroupId = 0;
			this.cmb.CidToNotifyWithValueMember = 0;
			this.cmb.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.cmb.FormattingEnabled = true;
			this.cmb.GotoNextItemOnDoubleClick = false;
			this.cmb.IgnoreScrollWheel = true;
			this.cmb.Location = new global::System.Drawing.Point(185, 1);
			this.cmb.LookupGroupId = 0;
			this.cmb.Name = "cmb";
			this.cmb.Size = new global::System.Drawing.Size(300, 21);
			this.cmb.TabIndex = 34;
			this.cmb.TryToSelectOnFocusLeave = true;
			this.cmb.Visible = false;
			this.cmb.Leave += new global::System.EventHandler(this.cmb_Leave);
			this.txt.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt.Location = new global::System.Drawing.Point(185, 1);
			this.txt.Name = "txt";
			this.txt.Size = new global::System.Drawing.Size(300, 20);
			this.txt.TabIndex = 35;
			this.txt.Visible = false;
			this.txt.TextChanged += new global::System.EventHandler(this.txt_TextChanged);
			this.dtp.BaseValue = new global::System.DateTime(2009, 4, 16, 18, 51, 16, 335);
			this.dtp.CustomFormat = "MMMM dd, yyyy";
			this.dtp.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.dtp.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtp.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp.GreyedOut = false;
			this.dtp.Location = new global::System.Drawing.Point(185, 1);
			this.dtp.Name = "dtp";
			this.dtp.Size = new global::System.Drawing.Size(300, 22);
			this.dtp.TabIndex = 36;
			this.dtp.Value = new global::System.DateTime(2009, 4, 16, 18, 51, 16, 335);
			this.dtp.Visible = false;
			this.dtp.ValueChanged += new global::System.EventHandler(this.dtp_ValueChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.txt);
			base.Controls.Add(this.dtp);
			base.Controls.Add(this.cmb);
			base.Controls.Add(this.chk);
			base.Controls.Add(this.lbl);
			base.Controls.Add(this.btn);
			base.Name = "AccommodationControl2";
			base.Padding = new global::System.Windows.Forms.Padding(1);
			base.Size = new global::System.Drawing.Size(647, 32);
			base.Resize += new global::System.EventHandler(this.AccommodationControl2_Resize);
			base.SizeChanged += new global::System.EventHandler(this.AccommodationControl2_SizeChanged);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400021E RID: 542
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400021F RID: 543
		private global::System.Windows.Forms.Label lbl;

		// Token: 0x04000220 RID: 544
		private global::System.Windows.Forms.Button btn;

		// Token: 0x04000221 RID: 545
		private global::System.Windows.Forms.CheckBox chk;

		// Token: 0x04000222 RID: 546
		private global::AutoComboBox.AutoComboBox cmb;

		// Token: 0x04000223 RID: 547
		private global::System.Windows.Forms.TextBox txt;

		// Token: 0x04000224 RID: 548
		private global::AutoComboBox.MyDateTimePicker dtp;
	}
}
