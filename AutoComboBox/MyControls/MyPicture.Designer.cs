namespace AutoComboBox.MyControls
{
	// Token: 0x02000061 RID: 97
	public partial class MyPicture : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000363 RID: 867 RVA: 0x0001B7FC File Offset: 0x0001A7FC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0001B834 File Offset: 0x0001A834
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.lbl_formSummary = new global::System.Windows.Forms.Label();
			this.cm_image = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			this.copyToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pasteToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pictureBox1 = new global::AutoComboBox.MyControls.MyPictureBox();
			this.btn_load = new global::System.Windows.Forms.ToolStripButton();
			this.btn_clearImage = new global::System.Windows.Forms.ToolStripButton();
			this.toolStripDropDownButton1 = new global::System.Windows.Forms.ToolStripDropDownButton();
			this.printToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.printPreviewToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pageSetupToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStrip1.SuspendLayout();
			this.cm_image.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.btn_load, this.btn_clearImage, this.toolStripSeparator1, this.toolStripDropDownButton1 });
			this.toolStrip1.Location = new global::System.Drawing.Point(0, 16);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new global::System.Drawing.Size(318, 25);
			this.toolStrip1.TabIndex = 5;
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(6, 25);
			this.toolStripSeparator1.Visible = false;
			this.lbl_formSummary.AutoSize = true;
			this.lbl_formSummary.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.lbl_formSummary.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lbl_formSummary.Location = new global::System.Drawing.Point(0, 0);
			this.lbl_formSummary.Name = "lbl_formSummary";
			this.lbl_formSummary.Size = new global::System.Drawing.Size(53, 16);
			this.lbl_formSummary.TabIndex = 4;
			this.lbl_formSummary.Text = "Picture";
			this.cm_image.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.copyToolStripMenuItem, this.pasteToolStripMenuItem });
			this.cm_image.Name = "cm_image";
			this.cm_image.Size = new global::System.Drawing.Size(103, 48);
			this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
			this.copyToolStripMenuItem.Size = new global::System.Drawing.Size(102, 22);
			this.copyToolStripMenuItem.Text = "Copy";
			this.copyToolStripMenuItem.Click += new global::System.EventHandler(this.copyToolStripMenuItem_Click);
			this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
			this.pasteToolStripMenuItem.Size = new global::System.Drawing.Size(102, 22);
			this.pasteToolStripMenuItem.Text = "Paste";
			this.pasteToolStripMenuItem.Click += new global::System.EventHandler(this.pasteToolStripMenuItem_Click);
			this.pictureBox1.ContextMenuStrip = this.cm_image;
			this.pictureBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pictureBox1.Location = new global::System.Drawing.Point(0, 41);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(318, 239);
			this.pictureBox1.SizeMode = global::AutoComboBox.MyControls.MyPictureBox.PhotoBoxSizeMode.AutoSize;
			this.pictureBox1.TabIndex = 6;
			this.pictureBox1.TabStop = false;
			this.btn_load.AccessibleDescription = "load image";
			this.btn_load.AccessibleName = "load image";
			this.btn_load.Image = global::AutoComboBox.Properties.Resources.disk_blue;
			this.btn_load.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_load.Name = "btn_load";
			this.btn_load.Size = new global::System.Drawing.Size(89, 22);
			this.btn_load.Text = "Load image";
			this.btn_load.Click += new global::System.EventHandler(this.btn_load_Click);
			this.btn_clearImage.Image = global::AutoComboBox.Properties.Resources.document_plain;
			this.btn_clearImage.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.btn_clearImage.Name = "btn_clearImage";
			this.btn_clearImage.Size = new global::System.Drawing.Size(90, 22);
			this.btn_clearImage.Text = "Clear image";
			this.btn_clearImage.Click += new global::System.EventHandler(this.btn_clearImage_Click);
			this.toolStripDropDownButton1.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.printToolStripMenuItem, this.toolStripMenuItem1, this.printPreviewToolStripMenuItem, this.pageSetupToolStripMenuItem });
			this.toolStripDropDownButton1.Image = global::AutoComboBox.Properties.Resources.printer;
			this.toolStripDropDownButton1.ImageTransparentColor = global::System.Drawing.Color.Magenta;
			this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
			this.toolStripDropDownButton1.Size = new global::System.Drawing.Size(61, 22);
			this.toolStripDropDownButton1.Text = "&Print";
			this.toolStripDropDownButton1.Visible = false;
			this.printToolStripMenuItem.Image = global::AutoComboBox.Properties.Resources.printer;
			this.printToolStripMenuItem.Name = "printToolStripMenuItem";
			this.printToolStripMenuItem.Size = new global::System.Drawing.Size(143, 22);
			this.printToolStripMenuItem.Text = "&Print (ctrl+p)";
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(140, 6);
			this.printPreviewToolStripMenuItem.Name = "printPreviewToolStripMenuItem";
			this.printPreviewToolStripMenuItem.Size = new global::System.Drawing.Size(143, 22);
			this.printPreviewToolStripMenuItem.Text = "Print pre&view";
			this.pageSetupToolStripMenuItem.Image = global::AutoComboBox.Properties.Resources.printer_view;
			this.pageSetupToolStripMenuItem.Name = "pageSetupToolStripMenuItem";
			this.pageSetupToolStripMenuItem.Size = new global::System.Drawing.Size(143, 22);
			this.pageSetupToolStripMenuItem.Text = "Page setu&p";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.toolStrip1);
			base.Controls.Add(this.lbl_formSummary);
			base.Name = "MyPicture";
			base.Size = new global::System.Drawing.Size(318, 280);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.cm_image.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000353 RID: 851
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000354 RID: 852
		private global::System.Windows.Forms.ToolStrip toolStrip1;

		// Token: 0x04000355 RID: 853
		private global::System.Windows.Forms.ToolStripButton btn_load;

		// Token: 0x04000356 RID: 854
		private global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		// Token: 0x04000357 RID: 855
		private global::System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;

		// Token: 0x04000358 RID: 856
		private global::System.Windows.Forms.ToolStripMenuItem printToolStripMenuItem;

		// Token: 0x04000359 RID: 857
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

		// Token: 0x0400035A RID: 858
		private global::System.Windows.Forms.ToolStripMenuItem printPreviewToolStripMenuItem;

		// Token: 0x0400035B RID: 859
		private global::System.Windows.Forms.ToolStripMenuItem pageSetupToolStripMenuItem;

		// Token: 0x0400035C RID: 860
		private global::System.Windows.Forms.Label lbl_formSummary;

		// Token: 0x0400035D RID: 861
		private global::AutoComboBox.MyControls.MyPictureBox pictureBox1;

		// Token: 0x0400035E RID: 862
		private global::System.Windows.Forms.ToolStripButton btn_clearImage;

		// Token: 0x0400035F RID: 863
		private global::System.Windows.Forms.ContextMenuStrip cm_image;

		// Token: 0x04000360 RID: 864
		private global::System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;

		// Token: 0x04000361 RID: 865
		private global::System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
	}
}
