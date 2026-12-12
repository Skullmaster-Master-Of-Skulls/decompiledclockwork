namespace AutoComboBox.HelperControls
{
	// Token: 0x020000ED RID: 237
	public partial class FilterPanel : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000975 RID: 2421 RVA: 0x0004A354 File Offset: 0x00049354
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0004A38C File Offset: 0x0004938C
		private void InitializeComponent()
		{
			this.button1 = new global::System.Windows.Forms.Button();
			this.p_filters = new global::System.Windows.Forms.Panel();
			this.lbl = new global::System.Windows.Forms.Label();
			this.p_filters.SuspendLayout();
			base.SuspendLayout();
			this.button1.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.button1.Location = new global::System.Drawing.Point(0, 0);
			this.button1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(59, 69);
			this.button1.TabIndex = 0;
			this.button1.Text = "&Clear filters";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.p_filters.AutoScroll = true;
			this.p_filters.Controls.Add(this.lbl);
			this.p_filters.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.p_filters.Location = new global::System.Drawing.Point(59, 0);
			this.p_filters.Name = "p_filters";
			this.p_filters.Size = new global::System.Drawing.Size(116, 69);
			this.p_filters.TabIndex = 1;
			this.lbl.AutoSize = true;
			this.lbl.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl.Location = new global::System.Drawing.Point(26, 26);
			this.lbl.Name = "lbl";
			this.lbl.Size = new global::System.Drawing.Size(39, 14);
			this.lbl.TabIndex = 0;
			this.lbl.Text = "label1";
			this.lbl.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.p_filters);
			base.Controls.Add(this.button1);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "FilterPanel";
			base.Size = new global::System.Drawing.Size(175, 69);
			this.p_filters.ResumeLayout(false);
			this.p_filters.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040006D8 RID: 1752
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040006D9 RID: 1753
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040006DA RID: 1754
		private global::System.Windows.Forms.Panel p_filters;

		// Token: 0x040006DB RID: 1755
		private global::System.Windows.Forms.Label lbl;
	}
}
