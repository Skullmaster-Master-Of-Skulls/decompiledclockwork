namespace AutoComboBox.MyControls
{
	// Token: 0x02000009 RID: 9
	public partial class SearchControl : global::System.Windows.Forms.UserControl
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002B14 File Offset: 0x00001B14
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002B4C File Offset: 0x00001B4C
		private void InitializeComponent()
		{
			this.textBoxX1 = new global::DevComponents.DotNetBar.Controls.TextBoxX();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.lbl_matches = new global::System.Windows.Forms.ToolStripLabel();
			this.btn_previous = new global::System.Windows.Forms.ToolStripButton();
			this.btn_next = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.btn_close = new global::System.Windows.Forms.ToolStripButton();
			this.toolStrip1.SuspendLayout();
			base.SuspendLayout();
			this.textBoxX1.AutoCompleteMode = global::System.Windows.Forms.AutoCompleteMode.Suggest;
			this.textBoxX1.AutoCompleteSource = global::System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
			this.textBoxX1.Border.Class = "TextBoxBorder";
			this.textBoxX1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.textBoxX1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.textBoxX1.Location = new global::System.Drawing.Point(4, 4);
			this.textBoxX1.Name = "textBoxX1";
			this.textBoxX1.Size = new global::System.Drawing.Size(275, 21);
			this.textBoxX1.TabIndex = 1;
			this.textBoxX1.WatermarkBehavior = 1;
			this.textBoxX1.WatermarkText = "Enter a search string ...";
			this.textBoxX1.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.textBoxX1_KeyDown);
			this.textBoxX1.Leave += new global::System.EventHandler(this.textBoxX1_Leave);
			this.toolStrip1.AccessibleDescription = "Search results information";
			this.toolStrip1.AccessibleName = "Search results information";
			this.toolStrip1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.lbl_matches, this.btn_previous, this.btn_next, this.toolStripSeparator1, this.btn_close });
			this.toolStrip1.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.toolStrip1.Location = new global::System.Drawing.Point(279, 4);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(78, 24);
			this.toolStrip1.TabIndex = 4;
			this.toolStrip1.TabStop = true;
			this.toolStrip1.Text = "toolStrip1";
			this.toolStrip1.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.toolStrip1_KeyDown);
			this.lbl_matches.BackColor = global::System.Drawing.SystemColors.InactiveCaption;
			this.lbl_matches.ForeColor = global::System.Drawing.SystemColors.InactiveCaptionText;
			this.lbl_matches.Name = "lbl_matches";
			this.lbl_matches.Size = new global::System.Drawing.Size(0, 21);
			this.btn_previous.AccessibleDescription = "Move to previous search result for the selected search";
			this.btn_previous.AccessibleName = "Move to previous search result for the selected search";
			this.btn_previous.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_previous.Image = global::AutoComboBox.Properties.Resources.nav_up_blue;
			this.btn_previous.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_previous.Name = "btn_previous";
			this.btn_previous.Size = new global::System.Drawing.Size(23, 21);
			this.btn_previous.Text = "Move to previous search result for the selected search";
			this.btn_previous.ToolTipText = "Move to previous search result for the selected search";
			this.btn_previous.Click += new global::System.EventHandler(this.btn_previous_Click);
			this.btn_next.AccessibleDescription = "Move to next search result for the selected search";
			this.btn_next.AccessibleName = "Move to next search result for the selected search";
			this.btn_next.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_next.Image = global::AutoComboBox.Properties.Resources.nav_down_blue;
			this.btn_next.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_next.Name = "btn_next";
			this.btn_next.Size = new global::System.Drawing.Size(23, 21);
			this.btn_next.Text = "Move to next search result for the selected search";
			this.btn_next.Click += new global::System.EventHandler(this.btn_next_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 24);
			this.btn_close.AccessibleDescription = "Close this search box";
			this.btn_close.AccessibleName = "Close this search box";
			this.btn_close.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
			this.btn_close.Image = global::AutoComboBox.Properties.Resources.delete;
			this.btn_close.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_close.Name = "btn_close";
			this.btn_close.Size = new global::System.Drawing.Size(23, 21);
			this.btn_close.Text = "Close this search box";
			this.btn_close.ToolTipText = "Close this search box";
			this.btn_close.Click += new global::System.EventHandler(this.btn_close_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			base.Controls.Add(this.textBoxX1);
			base.Controls.Add(this.toolStrip1);
			base.Name = "SearchControl";
			base.Padding = new global::System.Windows.Forms.Padding(4);
			base.Size = new global::System.Drawing.Size(361, 32);
			base.Enter += new global::System.EventHandler(this.SearchControl_Enter);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000051 RID: 81
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000052 RID: 82
		private global::DevComponents.DotNetBar.Controls.TextBoxX textBoxX1;

		// Token: 0x04000053 RID: 83
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04000054 RID: 84
		private global::System.Windows.Forms.ToolStripButton btn_previous;

		// Token: 0x04000055 RID: 85
		private global::System.Windows.Forms.ToolStripButton btn_next;

		// Token: 0x04000056 RID: 86
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04000057 RID: 87
		private global::System.Windows.Forms.ToolStripButton btn_close;

		// Token: 0x04000058 RID: 88
		private global::System.Windows.Forms.ToolStripLabel lbl_matches;
	}
}
