namespace AutoComboBox
{
	// Token: 0x020000F3 RID: 243
	public partial class ListViewEx : global::System.Windows.Forms.ListView
	{
		// Token: 0x060009E5 RID: 2533 RVA: 0x0004C484 File Offset: 0x0004B484
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.AddNewClick != null)
				{
					this.AddNewClick = null;
				}
				if (this.components != null)
				{
					this.components.Dispose();
				}
				if (this.tag2 != null)
				{
					this.tag2 = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0004C4E8 File Offset: 0x0004B4E8
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.MENU_print = new global::System.Windows.Forms.ToolStripMenuItem();
			this.MENU_printAll = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.MENU_selectAll = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mi_filesSeparator = new global::System.Windows.Forms.ToolStripSeparator();
			this.mi_emailAllFiles = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mi_emailSelectedFiles = new global::System.Windows.Forms.ToolStripMenuItem();
			this.mi_openSelectedFile = new global::System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.mi_emailAllFiles, this.mi_emailSelectedFiles, this.mi_openSelectedFile, this.mi_filesSeparator, this.MENU_print, this.MENU_printAll, this.toolStripSeparator1, this.MENU_selectAll });
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(174, 148);
			this.MENU_print.Name = "MENU_print";
			this.MENU_print.Size = new global::System.Drawing.Size(173, 22);
			this.MENU_print.Text = "&Print selected";
			this.MENU_printAll.Name = "MENU_printAll";
			this.MENU_printAll.Size = new global::System.Drawing.Size(173, 22);
			this.MENU_printAll.Text = "Print a&ll";
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(170, 6);
			this.MENU_selectAll.Name = "MENU_selectAll";
			this.MENU_selectAll.Size = new global::System.Drawing.Size(173, 22);
			this.MENU_selectAll.Text = "Select &all";
			this.mi_filesSeparator.Name = "mi_filesSeparator";
			this.mi_filesSeparator.Size = new global::System.Drawing.Size(170, 6);
			this.mi_filesSeparator.Visible = false;
			this.mi_emailAllFiles.Name = "mi_emailAllFiles";
			this.mi_emailAllFiles.Size = new global::System.Drawing.Size(173, 22);
			this.mi_emailAllFiles.Text = "Email all files";
			this.mi_emailAllFiles.Visible = false;
			this.mi_emailAllFiles.Click += new global::System.EventHandler(this.mi_emailAllFiles_Click);
			this.mi_emailSelectedFiles.Name = "mi_emailSelectedFiles";
			this.mi_emailSelectedFiles.Size = new global::System.Drawing.Size(173, 22);
			this.mi_emailSelectedFiles.Text = "Email selected files";
			this.mi_emailSelectedFiles.Visible = false;
			this.mi_emailSelectedFiles.Click += new global::System.EventHandler(this.mi_emailSelectedFiles_Click);
			this.mi_openSelectedFile.Name = "mi_openSelectedFile";
			this.mi_openSelectedFile.Size = new global::System.Drawing.Size(173, 22);
			this.mi_openSelectedFile.Text = "Open selected file";
			this.mi_openSelectedFile.Visible = false;
			this.mi_openSelectedFile.Click += new global::System.EventHandler(this.mi_openSelectedFile_Click);
			this.ContextMenuStrip = this.contextMenuStrip1;
			base.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.ListViewEx_KeyPress);
			base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.ListViewEx_KeyDown);
			base.BackColorChanged += new global::System.EventHandler(this.ListViewEx_BackColorChanged);
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x04000709 RID: 1801
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

		// Token: 0x0400070A RID: 1802
		private global::System.Windows.Forms.ToolStripMenuItem MENU_print;

		// Token: 0x0400070B RID: 1803
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x0400070C RID: 1804
		private global::System.Windows.Forms.ToolStripMenuItem MENU_selectAll;

		// Token: 0x0400070D RID: 1805
		private global::System.Windows.Forms.ToolStripMenuItem MENU_printAll;

		// Token: 0x0400070E RID: 1806
		private global::System.Windows.Forms.ToolStripMenuItem mi_emailAllFiles;

		// Token: 0x0400070F RID: 1807
		private global::System.Windows.Forms.ToolStripSeparator mi_filesSeparator;

		// Token: 0x04000710 RID: 1808
		private global::System.Windows.Forms.ToolStripMenuItem mi_emailSelectedFiles;

		// Token: 0x04000711 RID: 1809
		private global::System.Windows.Forms.ToolStripMenuItem mi_openSelectedFile;

		// Token: 0x0400071F RID: 1823
		private object tag2 = null;

		// Token: 0x04000728 RID: 1832
		private global::System.EventHandler AddNewClick = null;

		// Token: 0x0400072D RID: 1837
		private global::System.ComponentModel.IContainer components;
	}
}
