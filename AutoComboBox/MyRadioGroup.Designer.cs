namespace AutoComboBox
{
	// Token: 0x02000040 RID: 64
	public partial class MyRadioGroup : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000238 RID: 568 RVA: 0x00012FD4 File Offset: 0x00011FD4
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

		// Token: 0x06000239 RID: 569 RVA: 0x00013010 File Offset: 0x00012010
		private void InitializeComponent()
		{
			this.contextMenu1 = new global::System.Windows.Forms.ContextMenu();
			this.MENU_clearSelected = new global::System.Windows.Forms.MenuItem();
			this.p_rbs = new global::System.Windows.Forms.Panel();
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.contextMenu1.MenuItems.AddRange(new global::System.Windows.Forms.MenuItem[] { this.MENU_clearSelected });
			this.MENU_clearSelected.Index = 0;
			this.MENU_clearSelected.Text = "&Clear selected";
			this.MENU_clearSelected.Click += new global::System.EventHandler(this.MENU_clearSelected_Click);
			this.p_rbs.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.p_rbs.Location = new global::System.Drawing.Point(0, 14);
			this.p_rbs.Name = "p_rbs";
			this.p_rbs.Size = new global::System.Drawing.Size(282, 16);
			this.p_rbs.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.label1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(0, 0);
			this.label1.Name = "label1";
			this.label1.Padding = new global::System.Windows.Forms.Padding(0, 0, 10, 0);
			this.label1.Size = new global::System.Drawing.Size(41, 14);
			this.label1.TabIndex = 0;
			this.label1.Text = "Title";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.Visible = false;
			this.AutoScroll = true;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			this.ContextMenu = this.contextMenu1;
			base.Controls.Add(this.p_rbs);
			base.Controls.Add(this.label1);
			base.Name = "MyRadioGroup";
			base.Size = new global::System.Drawing.Size(282, 30);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.MyRadioGroup_KeyDown);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001E1 RID: 481
		private global::System.ComponentModel.Container components = null;

		// Token: 0x040001E6 RID: 486
		private global::System.Windows.Forms.ContextMenu contextMenu1;

		// Token: 0x040001E7 RID: 487
		private global::System.Windows.Forms.MenuItem MENU_clearSelected;

		// Token: 0x040001E8 RID: 488
		private global::System.Windows.Forms.Panel p_rbs;

		// Token: 0x040001E9 RID: 489
		private global::System.Windows.Forms.Label label1;
	}
}
