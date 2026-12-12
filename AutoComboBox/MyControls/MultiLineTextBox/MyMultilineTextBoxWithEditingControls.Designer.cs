namespace AutoComboBox.MyControls.MultiLineTextBox
{
	// Token: 0x02000042 RID: 66
	public partial class MyMultilineTextBoxWithEditingControls : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000270 RID: 624 RVA: 0x00014368 File Offset: 0x00013368
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000143A0 File Offset: 0x000133A0
		private void InitializeComponent()
		{
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.btn_addNote = new global::System.Windows.Forms.ToolStripButton();
			this.btn_removeNote = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.btn_sort = new global::System.Windows.Forms.ToolStripButton();
			this.lbl_caption = new global::System.Windows.Forms.Label();
			this.txt = new global::AutoComboBox.MyControls.MultiLineTextBox.MyMultilineTextBox();
			this.toolStrip1.SuspendLayout();
			base.SuspendLayout();
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.btn_addNote, this.btn_removeNote, this.toolStripSeparator1, this.btn_sort });
			this.toolStrip1.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.Flow;
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 14);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Padding = new global::System.Windows.Forms.Padding(0, 0, 2, 0);
			this.toolStrip1.Size = new global::System.Drawing.Size(507, 23);
			this.toolStrip1.TabIndex = 1;
			this.toolStrip1.Text = "toolStrip1";
			this.btn_addNote.AccessibleDescription = "Add note";
			this.btn_addNote.AccessibleName = "Add note";
			this.btn_addNote.Image = global::AutoComboBox.Properties.Resources.add;
			this.btn_addNote.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_addNote.Name = "btn_addNote";
			this.btn_addNote.Size = new global::System.Drawing.Size(49, 20);
			this.btn_addNote.Text = "&Add";
			this.btn_addNote.Click += new global::System.EventHandler(this.btn_addNote_Click);
			this.btn_removeNote.AccessibleDescription = "Remove note";
			this.btn_removeNote.AccessibleName = "Remove note";
			this.btn_removeNote.Image = global::AutoComboBox.Properties.Resources.delete;
			this.btn_removeNote.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_removeNote.Name = "btn_removeNote";
			this.btn_removeNote.Size = new global::System.Drawing.Size(70, 20);
			this.btn_removeNote.Text = "&Remove";
			this.btn_removeNote.Click += new global::System.EventHandler(this.btn_removeNote_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 23);
			this.btn_sort.Image = global::AutoComboBox.Properties.Resources.up_down;
			this.btn_sort.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_sort.Name = "btn_sort";
			this.btn_sort.Size = new global::System.Drawing.Size(48, 20);
			this.btn_sort.Text = "S&ort";
			this.btn_sort.Click += new global::System.EventHandler(this.btn_sort_Click);
			this.lbl_caption.AutoSize = true;
			this.lbl_caption.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lbl_caption.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_caption.Location = new global::System.Drawing.Point(0, 0);
			this.lbl_caption.Name = "lbl_caption";
			this.lbl_caption.Size = new global::System.Drawing.Size(52, 14);
			this.lbl_caption.TabIndex = 2;
			this.lbl_caption.Text = "Caption:";
			this.lbl_caption.TextAlign = global::System.Drawing.ContentAlignment.BottomLeft;
			this.txt.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.txt.FormattingEnabled = true;
			this.txt.IsReadOnly = false;
			this.txt.Location = new global::System.Drawing.Point(0, 37);
			this.txt.Margin = new global::System.Windows.Forms.Padding(4);
			this.txt.Name = "txt";
			this.txt.ScrollAlwaysVisible = true;
			this.txt.Size = new global::System.Drawing.Size(507, 196);
			this.txt.TabIndex = 0;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(9f, 18f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.txt);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.lbl_caption);
			this.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.Name = "MyMultilineTextBoxWithEditingControls";
			base.Size = new global::System.Drawing.Size(507, 233);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001F5 RID: 501
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001F6 RID: 502
		private global::AutoComboBox.MyControls.MultiLineTextBox.MyMultilineTextBox txt;

		// Token: 0x040001F7 RID: 503
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x040001F8 RID: 504
		private global::System.Windows.Forms.ToolStripButton btn_addNote;

		// Token: 0x040001F9 RID: 505
		private global::System.Windows.Forms.Label lbl_caption;

		// Token: 0x040001FA RID: 506
		private global::System.Windows.Forms.ToolStripButton btn_removeNote;

		// Token: 0x040001FB RID: 507
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x040001FC RID: 508
		private global::System.Windows.Forms.ToolStripButton btn_sort;
	}
}
