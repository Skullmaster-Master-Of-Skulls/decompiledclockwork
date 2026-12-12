namespace DynamicScreens.CustomControls.DynamicControls
{
	// Token: 0x02000045 RID: 69
	public partial class EmailHistory : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x00033AA0 File Offset: 0x00032AA0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00033AD8 File Offset: 0x00032AD8
		private void InitializeComponent()
		{
			this.grid = new global::TechnoPro.Common.UI.WinForms.CoreComponents.Controls.Grid.CtrlGrid();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.btn_email = new global::System.Windows.Forms.ToolStripButton();
			this.lbl = new global::System.Windows.Forms.Label();
			this.toolStrip1.SuspendLayout();
			base.SuspendLayout();
			this.grid.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grid.Location = new global::System.Drawing.Point(0, 16);
			this.grid.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.grid.Name = "grid";
			this.grid.Size = new global::System.Drawing.Size(444, 242);
			this.grid.TabIndex = 52;
			this.grid.ThemeName = "Office2010Silver";
			this.toolStrip1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.btn_email });
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 258);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(444, 25);
			this.toolStrip1.TabIndex = 54;
			this.toolStrip1.TabStop = true;
			this.btn_email.Image = global::DynamicScreens.Properties.Resources.star_yellow_new;
			this.btn_email.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_email.Name = "btn_email";
			this.btn_email.Size = new global::System.Drawing.Size(51, 22);
			this.btn_email.Text = "&Email";
			this.btn_email.Click += new global::System.EventHandler(this.btn_email_Click);
			this.lbl.AutoSize = true;
			this.lbl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lbl.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl.Location = new global::System.Drawing.Point(0, 0);
			this.lbl.Name = "lbl";
			this.lbl.Size = new global::System.Drawing.Size(90, 16);
			this.lbl.TabIndex = 53;
			this.lbl.Text = "Email history";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.grid);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.lbl);
			base.Name = "EmailHistory";
			base.Size = new global::System.Drawing.Size(444, 283);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040002BF RID: 703
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040002C0 RID: 704
		private global::TechnoPro.Common.UI.WinForms.CoreComponents.Controls.Grid.CtrlGrid grid;

		// Token: 0x040002C1 RID: 705
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x040002C2 RID: 706
		private global::System.Windows.Forms.ToolStripButton btn_email;

		// Token: 0x040002C3 RID: 707
		private global::System.Windows.Forms.Label lbl;
	}
}
