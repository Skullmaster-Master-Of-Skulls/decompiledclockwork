namespace DynamicScreens.CustomControls.DynamicControls
{
	// Token: 0x0200000F RID: 15
	public partial class AppointmentHistory : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x0000820C File Offset: 0x0000720C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00008244 File Offset: 0x00007244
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
			this.grid.MultiSelect = true;
			this.grid.Name = "grid";
			this.grid.Padding = new global::System.Windows.Forms.Padding(0, 0, 0, 1);
			this.grid.EnableGrouping = false;
			this.grid.Size = new global::System.Drawing.Size(150, 109);
			this.grid.TabIndex = 55;
			this.grid.ThemeName = "Office2010Silver";
			this.toolStrip1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.btn_email });
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 125);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(150, 25);
			this.toolStrip1.TabIndex = 57;
			this.toolStrip1.TabStop = true;
			this.btn_email.Image = global::DynamicScreens.Properties.Resources.star_yellow_new;
			this.btn_email.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_email.Name = "btn_email";
			this.btn_email.Size = new global::System.Drawing.Size(128, 22);
			this.btn_email.Text = "&New appointment";
			this.lbl.AutoSize = true;
			this.lbl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lbl.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl.Location = new global::System.Drawing.Point(0, 0);
			this.lbl.Name = "lbl";
			this.lbl.Size = new global::System.Drawing.Size(135, 16);
			this.lbl.TabIndex = 56;
			this.lbl.Text = "Appointment history";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.grid);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.lbl);
			base.Name = "AppointmentHistory";
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000076 RID: 118
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000077 RID: 119
		private global::System.Windows.Forms.ToolStripButton btn_email;

		// Token: 0x04000078 RID: 120
		private global::TechnoPro.Common.UI.WinForms.CoreComponents.Controls.Grid.CtrlGrid grid;

		// Token: 0x04000079 RID: 121
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x0400007A RID: 122
		private global::System.Windows.Forms.Label lbl;
	}
}
