namespace AutoComboBox
{
	// Token: 0x020000E7 RID: 231
	public partial class TextBoxLabelled : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060008FD RID: 2301 RVA: 0x00045904 File Offset: 0x00044904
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

		// Token: 0x060008FE RID: 2302 RVA: 0x00045940 File Offset: 0x00044940
		private void InitializeComponent()
		{
			this.lbl = new global::System.Windows.Forms.Label();
			this.txt = new global::System.Windows.Forms.TextBox();
			this.lbl_spacerTop = new global::System.Windows.Forms.Label();
			this.chk_showPassword = new global::System.Windows.Forms.CheckBox();
			base.SuspendLayout();
			this.lbl.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lbl.Location = new global::System.Drawing.Point(0, 0);
			this.lbl.Name = "lbl";
			this.lbl.Size = new global::System.Drawing.Size(120, 40);
			this.lbl.TabIndex = 0;
			this.lbl.Text = "The label:";
			this.lbl.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.txt.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt.Location = new global::System.Drawing.Point(120, 8);
			this.txt.Name = "txt";
			this.txt.Size = new global::System.Drawing.Size(128, 20);
			this.txt.TabIndex = 1;
			this.lbl_spacerTop.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lbl_spacerTop.Location = new global::System.Drawing.Point(120, 0);
			this.lbl_spacerTop.Name = "lbl_spacerTop";
			this.lbl_spacerTop.Size = new global::System.Drawing.Size(128, 8);
			this.lbl_spacerTop.TabIndex = 2;
			this.chk_showPassword.AutoSize = true;
			this.chk_showPassword.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.chk_showPassword.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.chk_showPassword.Location = new global::System.Drawing.Point(248, 0);
			this.chk_showPassword.Name = "chk_showPassword";
			this.chk_showPassword.Padding = new global::System.Windows.Forms.Padding(4, 0, 0, 0);
			this.chk_showPassword.Size = new global::System.Drawing.Size(112, 40);
			this.chk_showPassword.TabIndex = 3;
			this.chk_showPassword.Text = "Show password";
			this.chk_showPassword.UseVisualStyleBackColor = true;
			this.chk_showPassword.Visible = false;
			this.chk_showPassword.CheckedChanged += new global::System.EventHandler(this.chk_showPassword_CheckedChanged);
			base.Controls.Add(this.txt);
			base.Controls.Add(this.lbl_spacerTop);
			base.Controls.Add(this.lbl);
			base.Controls.Add(this.chk_showPassword);
			base.Name = "TextBoxLabelled";
			base.Size = new global::System.Drawing.Size(360, 40);
			base.SizeChanged += new global::System.EventHandler(this.TextBoxLabelled_SizeChanged);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000686 RID: 1670
		private global::System.Windows.Forms.TextBox txt;

		// Token: 0x04000687 RID: 1671
		private global::System.Windows.Forms.Label lbl_spacerTop;

		// Token: 0x04000688 RID: 1672
		private global::System.Windows.Forms.Label lbl;

		// Token: 0x04000689 RID: 1673
		private global::System.Windows.Forms.CheckBox chk_showPassword;

		// Token: 0x0400068A RID: 1674
		private global::System.ComponentModel.Container components = null;
	}
}
