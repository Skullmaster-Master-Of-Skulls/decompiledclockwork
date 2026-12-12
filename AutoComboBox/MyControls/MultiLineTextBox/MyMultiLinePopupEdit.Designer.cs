namespace AutoComboBox.MyControls.MultiLineTextBox
{
	// Token: 0x02000045 RID: 69
	public partial class MyMultiLinePopupEdit : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000285 RID: 645 RVA: 0x000151F4 File Offset: 0x000141F4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0001522C File Offset: 0x0001422C
		private void InitializeComponent()
		{
			this.txt = new global::AutoComboBox.MyControls.MultiLineTextBox.NTextBox();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.btn_spellCheck = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.btn_close = new global::System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			base.SuspendLayout();
			this.txt.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt.Location = new global::System.Drawing.Point(2, 2);
			this.txt.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.txt.Multiline = true;
			this.txt.Name = "txt";
			this.txt.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.txt.Size = new global::System.Drawing.Size(466, 271);
			this.txt.TabIndex = 0;
			this.txt.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txt_KeyDown);
			this.toolStrip1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.btn_spellCheck, this.toolStripSeparator1, this.btn_close });
			this.toolStrip1.Location = new global::System.Drawing.Point(2, 273);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(466, 25);
			this.toolStrip1.TabIndex = 2;
			this.toolStrip1.Text = "toolStrip1";
			this.btn_spellCheck.Image = global::AutoComboBox.Properties.Resources.spellcheck;
			this.btn_spellCheck.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_spellCheck.Name = "btn_spellCheck";
			this.btn_spellCheck.Size = new global::System.Drawing.Size(86, 22);
			this.btn_spellCheck.Text = "Spe&ll check";
			this.btn_spellCheck.Click += new global::System.EventHandler(this.btn_spellCheck_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 25);
			this.btn_close.Image = global::AutoComboBox.Properties.Resources.delete2;
			this.btn_close.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_close.Name = "btn_close";
			this.btn_close.Size = new global::System.Drawing.Size(56, 22);
			this.btn_close.Text = "&Close";
			this.btn_close.Click += new global::System.EventHandler(this.btn_close_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			base.Controls.Add(this.txt);
			base.Controls.Add(this.toolStrip1);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "MyMultiLinePopupEdit";
			base.Padding = new global::System.Windows.Forms.Padding(2);
			base.Size = new global::System.Drawing.Size(470, 300);
			base.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.MyMultiLinePopupEdit_KeyUp);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000209 RID: 521
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400020A RID: 522
		private global::AutoComboBox.MyControls.MultiLineTextBox.NTextBox txt;

		// Token: 0x0400020B RID: 523
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x0400020C RID: 524
		private global::System.Windows.Forms.ToolStripButton btn_spellCheck;

		// Token: 0x0400020D RID: 525
		private global::System.Windows.Forms.ToolStripButton btn_close;

		// Token: 0x0400020E RID: 526
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
	}
}
