namespace ImportExportClassLibrary.Controls
{
	// Token: 0x02000020 RID: 32
	public partial class FilePreview : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00004FB2 File Offset: 0x00003FB2
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004FD4 File Offset: 0x00003FD4
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::ImportExportClassLibrary.Controls.FilePreview));
			this.richTextBox1 = new global::System.Windows.Forms.RichTextBox();
			this.myWebBrowser1 = new global::AutoComboBox.MyControls.MyWebBrowser();
			base.SuspendLayout();
			this.richTextBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.richTextBox1.Location = new global::System.Drawing.Point(0, 0);
			this.richTextBox1.Name = "richTextBox1";
			this.richTextBox1.Size = new global::System.Drawing.Size(540, 375);
			this.richTextBox1.TabIndex = 0;
			this.richTextBox1.Text = "";
			this.richTextBox1.Visible = false;
			this.myWebBrowser1.Css = componentResourceManager.GetString("myWebBrowser1.Css");
			this.myWebBrowser1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.myWebBrowser1.Location = new global::System.Drawing.Point(0, 0);
			this.myWebBrowser1.MyPanel = null;
			this.myWebBrowser1.Name = "myWebBrowser1";
			this.myWebBrowser1.Size = new global::System.Drawing.Size(540, 375);
			this.myWebBrowser1.TabIndex = 1;
			this.myWebBrowser1.Title = "";
			this.myWebBrowser1.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.myWebBrowser1);
			base.Controls.Add(this.richTextBox1);
			base.Name = "FilePreview";
			base.Size = new global::System.Drawing.Size(540, 375);
			base.ResumeLayout(false);
		}

		// Token: 0x04000039 RID: 57
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400003A RID: 58
		private global::System.Windows.Forms.RichTextBox richTextBox1;

		// Token: 0x0400003B RID: 59
		private global::AutoComboBox.MyControls.MyWebBrowser myWebBrowser1;
	}
}
