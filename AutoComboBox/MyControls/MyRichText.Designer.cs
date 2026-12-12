namespace AutoComboBox.MyControls
{
	// Token: 0x02000074 RID: 116
	public partial class MyRichText : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x06000495 RID: 1173 RVA: 0x00024D50 File Offset: 0x00023D50
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				if (this.sharpSpell != null)
				{
					this.sharpSpell.Dispose();
					this.sharpSpell = null;
				}
				this.rtf.KeyPress -= new global::System.Windows.Forms.KeyPressEventHandler(this.MyRichText_KeyPress);
				this.rtf.KeyUp -= new global::System.Windows.Forms.KeyEventHandler(this.MyRichText_KeyUp);
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00024DDC File Offset: 0x00023DDC
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::AutoComboBox.MyControls.MyRichText));
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.txt_fontBold = new global::System.Windows.Forms.ToolStripButton();
			this.txt_fontItalic = new global::System.Windows.Forms.ToolStripButton();
			this.txt_fontUnderline = new global::System.Windows.Forms.ToolStripButton();
			this.btn_fontStrikeout = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.btn_alignLeft = new global::System.Windows.Forms.ToolStripButton();
			this.btn_alignCenter = new global::System.Windows.Forms.ToolStripButton();
			this.btn_alignRight = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.btn_bullets = new global::System.Windows.Forms.ToolStripButton();
			this.lbl = new global::System.Windows.Forms.Label();
			this.rtf = new global::AutoComboBox.MyControls.ExtendedRichTextBox.ExtendedRichTextBoxCtrl();
			this.toolStrip1.SuspendLayout();
			base.SuspendLayout();
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.txt_fontBold, this.txt_fontItalic, this.txt_fontUnderline, this.btn_fontStrikeout, this.toolStripSeparator1, this.btn_alignLeft, this.btn_alignCenter, this.btn_alignRight, this.toolStripSeparator2, this.btn_bullets });
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 16);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(457, 25);
			this.toolStrip1.TabIndex = 0;
			this.toolStrip1.Text = "toolStrip1";
			this.txt_fontBold.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.txt_fontBold.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("txt_fontBold.Image");
			this.txt_fontBold.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.txt_fontBold.Name = "txt_fontBold";
			this.txt_fontBold.Size = new global::System.Drawing.Size(23, 22);
			this.txt_fontBold.Text = "Bold";
			this.txt_fontBold.Click += new global::System.EventHandler(this.txt_fontBold_Click);
			this.txt_fontItalic.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.txt_fontItalic.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("txt_fontItalic.Image");
			this.txt_fontItalic.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.txt_fontItalic.Name = "txt_fontItalic";
			this.txt_fontItalic.Size = new global::System.Drawing.Size(23, 22);
			this.txt_fontItalic.Text = "Italic";
			this.txt_fontItalic.Click += new global::System.EventHandler(this.txt_fontItalic_Click);
			this.txt_fontUnderline.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.txt_fontUnderline.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("txt_fontUnderline.Image");
			this.txt_fontUnderline.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.txt_fontUnderline.Name = "txt_fontUnderline";
			this.txt_fontUnderline.Size = new global::System.Drawing.Size(23, 22);
			this.txt_fontUnderline.Text = "Underline";
			this.txt_fontUnderline.Click += new global::System.EventHandler(this.txt_fontUnderline_Click);
			this.btn_fontStrikeout.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_fontStrikeout.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("btn_fontStrikeout.Image");
			this.btn_fontStrikeout.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_fontStrikeout.Name = "btn_fontStrikeout";
			this.btn_fontStrikeout.Size = new global::System.Drawing.Size(23, 22);
			this.btn_fontStrikeout.Text = "Strikeout";
			this.btn_fontStrikeout.Click += new global::System.EventHandler(this.btn_fontStrikeout_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 25);
			this.btn_alignLeft.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_alignLeft.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("btn_alignLeft.Image");
			this.btn_alignLeft.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_alignLeft.Name = "btn_alignLeft";
			this.btn_alignLeft.Size = new global::System.Drawing.Size(23, 22);
			this.btn_alignLeft.Text = "Align &left";
			this.btn_alignLeft.Click += new global::System.EventHandler(this.btn_alignLeft_Click);
			this.btn_alignCenter.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_alignCenter.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("btn_alignCenter.Image");
			this.btn_alignCenter.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_alignCenter.Name = "btn_alignCenter";
			this.btn_alignCenter.Size = new global::System.Drawing.Size(23, 22);
			this.btn_alignCenter.Text = "Align &center";
			this.btn_alignCenter.Click += new global::System.EventHandler(this.btn_alignCenter_Click);
			this.btn_alignRight.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_alignRight.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("btn_alignRight.Image");
			this.btn_alignRight.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_alignRight.Name = "btn_alignRight";
			this.btn_alignRight.Size = new global::System.Drawing.Size(23, 22);
			this.btn_alignRight.Text = "Align &right";
			this.btn_alignRight.Click += new global::System.EventHandler(this.btn_alignRight_Click);
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new global::System.Drawing.Size(6, 25);
			this.btn_bullets.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_bullets.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("btn_bullets.Image");
			this.btn_bullets.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_bullets.Name = "btn_bullets";
			this.btn_bullets.Size = new global::System.Drawing.Size(23, 22);
			this.btn_bullets.Text = "Bullets";
			this.btn_bullets.Click += new global::System.EventHandler(this.btn_bullets_Click);
			this.lbl.AutoSize = true;
			this.lbl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lbl.Location = new global::System.Drawing.Point(0, 0);
			this.lbl.Name = "lbl";
			this.lbl.Size = new global::System.Drawing.Size(42, 16);
			this.lbl.TabIndex = 2;
			this.lbl.Text = "&Notes";
			this.rtf.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.rtf.EnableAutoDragDrop = true;
			this.rtf.Location = new global::System.Drawing.Point(0, 41);
			this.rtf.Name = "rtf";
			this.rtf.OnlyAllowAdding = false;
			this.rtf.Size = new global::System.Drawing.Size(457, 21);
			this.rtf.TabIndex = 3;
			this.rtf.Text = "";
			this.rtf.WhoAmIName = "";
			this.rtf.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.rtf_KeyDown);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.rtf);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.lbl);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "MyRichText";
			base.Size = new global::System.Drawing.Size(457, 62);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040003E4 RID: 996
		private global::SpellCheckerEx.SpellCheckEx sharpSpell = null;

		// Token: 0x040003E5 RID: 997
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040003E6 RID: 998
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x040003E7 RID: 999
		private global::System.Windows.Forms.ToolStripButton txt_fontBold;

		// Token: 0x040003E8 RID: 1000
		private global::System.Windows.Forms.ToolStripButton txt_fontItalic;

		// Token: 0x040003E9 RID: 1001
		private global::System.Windows.Forms.ToolStripButton txt_fontUnderline;

		// Token: 0x040003EA RID: 1002
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x040003EB RID: 1003
		private global::System.Windows.Forms.ToolStripButton btn_alignLeft;

		// Token: 0x040003EC RID: 1004
		private global::System.Windows.Forms.Label lbl;

		// Token: 0x040003ED RID: 1005
		private global::AutoComboBox.MyControls.ExtendedRichTextBox.ExtendedRichTextBoxCtrl rtf;

		// Token: 0x040003EE RID: 1006
		private global::System.Windows.Forms.ToolStripButton btn_alignCenter;

		// Token: 0x040003EF RID: 1007
		private global::System.Windows.Forms.ToolStripButton btn_alignRight;

		// Token: 0x040003F0 RID: 1008
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator2;

		// Token: 0x040003F1 RID: 1009
		private global::System.Windows.Forms.ToolStripButton btn_fontStrikeout;

		// Token: 0x040003F2 RID: 1010
		private global::System.Windows.Forms.ToolStripButton btn_bullets;
	}
}
