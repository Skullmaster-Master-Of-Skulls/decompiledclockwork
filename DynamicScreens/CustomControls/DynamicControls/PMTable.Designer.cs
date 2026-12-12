namespace DynamicScreens.CustomControls.DynamicControls
{
	// Token: 0x02000058 RID: 88
	public partial class PMTable : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x060004C3 RID: 1219 RVA: 0x0003F9F0 File Offset: 0x0003E9F0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0003FA28 File Offset: 0x0003EA28
		private void InitializeComponent()
		{
			this.lbl = new global::System.Windows.Forms.Label();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.btn_addNew = new global::System.Windows.Forms.ToolStripButton();
			this.ctrlGrid1 = new global::TechnoPro.Common.UI.WinForms.CoreComponents.Controls.Grid.CtrlGrid();
			this.toolStrip1.SuspendLayout();
			base.SuspendLayout();
			this.lbl.AutoSize = true;
			this.lbl.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lbl.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl.Location = new global::System.Drawing.Point(0, 0);
			this.lbl.Name = "lbl";
			this.lbl.Size = new global::System.Drawing.Size(45, 16);
			this.lbl.TabIndex = 49;
			this.lbl.Text = "Cases";
			this.toolStrip1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.toolStrip1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.btn_addNew });
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 148);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(360, 25);
			this.toolStrip1.TabIndex = 51;
			this.toolStrip1.TabStop = true;
			this.btn_addNew.Image = global::DynamicScreens.Properties.Resources.star_yellow_new;
			this.btn_addNew.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_addNew.Name = "btn_addNew";
			this.btn_addNew.Size = new global::System.Drawing.Size(72, 22);
			this.btn_addNew.Text = "&Add new";
			this.btn_addNew.Click += new global::System.EventHandler(this.btn_addNew_Click);
			this.ctrlGrid1.AutoGenerateColumns = true;
			this.ctrlGrid1.DataSource = null;
			this.ctrlGrid1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.ctrlGrid1.DontShowFilteringRow = false;
			this.ctrlGrid1.EnableAlternatingRowColor = true;
			this.ctrlGrid1.EnableFiltering = true;
			this.ctrlGrid1.EnableGrouping = true;
			this.ctrlGrid1.Location = new global::System.Drawing.Point(0, 16);
			this.ctrlGrid1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.ctrlGrid1.MultiSelect = false;
			this.ctrlGrid1.Name = "ctrlGrid1";
			this.ctrlGrid1.Size = new global::System.Drawing.Size(360, 132);
			this.ctrlGrid1.TabIndex = 52;
			this.ctrlGrid1.ThemeName = "Office2010Silver";
			this.ctrlGrid1.DoubleClick += new global::System.EventHandler(this.ctrlGrid1_DoubleClick);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.ctrlGrid1);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.lbl);
			this.Font = new global::System.Drawing.Font("Arial Narrow", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "PMTable";
			base.Size = new global::System.Drawing.Size(360, 173);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400035F RID: 863
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000360 RID: 864
		private global::System.Windows.Forms.Label lbl;

		// Token: 0x04000361 RID: 865
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04000362 RID: 866
		private global::System.Windows.Forms.ToolStripButton btn_addNew;

		// Token: 0x04000363 RID: 867
		private global::TechnoPro.Common.UI.WinForms.CoreComponents.Controls.Grid.CtrlGrid ctrlGrid1;
	}
}
