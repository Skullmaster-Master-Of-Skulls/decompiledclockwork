namespace AutoComboBox
{
	// Token: 0x02000046 RID: 70
	public partial class AttachmentsControl : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000297 RID: 663 RVA: 0x00015738 File Offset: 0x00014738
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00015770 File Offset: 0x00014770
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::AutoComboBox.AttachmentsControl));
			this.lv = new global::DevComponents.DotNetBar.Controls.ListViewEx();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.openToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.removeToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.copyFilenameToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.attachNewFileToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.imageList1 = new global::System.Windows.Forms.ImageList(this.components);
			this.openFileDialog1 = new global::System.Windows.Forms.OpenFileDialog();
			this.labelX1 = new global::DevComponents.DotNetBar.LabelX();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.lv.AccessibleDescription = "Attachments listing";
			this.lv.AccessibleName = "Attachments listing";
			this.lv.Border.Class = "ListViewBorder";
			this.lv.ContextMenuStrip = this.contextMenuStrip1;
			this.lv.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lv.Location = new global::System.Drawing.Point(2, 19);
			this.lv.Name = "lv";
			this.lv.Size = new global::System.Drawing.Size(133, 116);
			this.lv.SmallImageList = this.imageList1;
			this.lv.TabIndex = 0;
			this.lv.UseCompatibleStateImageBehavior = false;
			this.lv.View = global::System.Windows.Forms.View.List;
			this.lv.DoubleClick += new global::System.EventHandler(this.lv_DoubleClick);
			this.lv.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.lv_KeyDown);
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.openToolStripMenuItem, this.removeToolStripMenuItem, this.toolStripSeparator1, this.copyFilenameToolStripMenuItem, this.toolStripMenuItem1, this.attachNewFileToolStripMenuItem });
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(154, 126);
			this.contextMenuStrip1.Opening += new global::System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
			this.openToolStripMenuItem.Name = "openToolStripMenuItem";
			this.openToolStripMenuItem.Size = new global::System.Drawing.Size(153, 22);
			this.openToolStripMenuItem.Text = "&Open";
			this.openToolStripMenuItem.Click += new global::System.EventHandler(this.openToolStripMenuItem_Click);
			this.removeToolStripMenuItem.Name = "removeToolStripMenuItem";
			this.removeToolStripMenuItem.Size = new global::System.Drawing.Size(153, 22);
			this.removeToolStripMenuItem.Text = "&Remove";
			this.removeToolStripMenuItem.Click += new global::System.EventHandler(this.removeToolStripMenuItem_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(150, 6);
			this.copyFilenameToolStripMenuItem.Name = "copyFilenameToolStripMenuItem";
			this.copyFilenameToolStripMenuItem.Size = new global::System.Drawing.Size(153, 22);
			this.copyFilenameToolStripMenuItem.Text = "Co&py filename";
			this.copyFilenameToolStripMenuItem.Click += new global::System.EventHandler(this.copyFilenameToolStripMenuItem_Click);
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(150, 6);
			this.attachNewFileToolStripMenuItem.Name = "attachNewFileToolStripMenuItem";
			this.attachNewFileToolStripMenuItem.Size = new global::System.Drawing.Size(153, 22);
			this.attachNewFileToolStripMenuItem.Text = "&Attach new file";
			this.attachNewFileToolStripMenuItem.Click += new global::System.EventHandler(this.attachNewFileToolStripMenuItem_Click);
			this.imageList1.ImageStream = (global::System.Windows.Forms.ImageListStreamer)componentResourceManager.GetObject("imageList1.ImageStream");
			this.imageList1.TransparentColor = global::System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "page_excel.png");
			this.imageList1.Images.SetKeyName(1, "page_white_word.png");
			this.imageList1.Images.SetKeyName(2, "page_white_link.png");
			this.imageList1.Images.SetKeyName(3, "application_firefox.gif");
			this.imageList1.Images.SetKeyName(4, "file_acrobat.gif");
			this.openFileDialog1.FileName = "openFileDialog1";
			this.labelX1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.labelX1.Location = new global::System.Drawing.Point(2, 2);
			this.labelX1.Name = "labelX1";
			this.labelX1.Size = new global::System.Drawing.Size(133, 17);
			this.labelX1.TabIndex = 1;
			this.labelX1.Text = "Attachments:";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.lv);
			base.Controls.Add(this.labelX1);
			base.Name = "AttachmentsControl";
			base.Padding = new global::System.Windows.Forms.Padding(2);
			base.Size = new global::System.Drawing.Size(137, 137);
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000212 RID: 530
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000213 RID: 531
		private global::DevComponents.DotNetBar.Controls.ListViewEx lv;

		// Token: 0x04000214 RID: 532
		private global::System.Windows.Forms.ImageList imageList1;

		// Token: 0x04000215 RID: 533
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x04000216 RID: 534
		private global::System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;

		// Token: 0x04000217 RID: 535
		private global::System.Windows.Forms.ToolStripMenuItem removeToolStripMenuItem;

		// Token: 0x04000218 RID: 536
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04000219 RID: 537
		private global::System.Windows.Forms.ToolStripMenuItem attachNewFileToolStripMenuItem;

		// Token: 0x0400021A RID: 538
		private global::System.Windows.Forms.OpenFileDialog openFileDialog1;

		// Token: 0x0400021B RID: 539
		private global::DevComponents.DotNetBar.LabelX labelX1;

		// Token: 0x0400021C RID: 540
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x0400021D RID: 541
		private global::System.Windows.Forms.ToolStripMenuItem copyFilenameToolStripMenuItem;
	}
}
