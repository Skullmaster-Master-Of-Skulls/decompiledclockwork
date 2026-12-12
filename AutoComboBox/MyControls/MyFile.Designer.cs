namespace AutoComboBox.MyControls
{
	// Token: 0x020000C6 RID: 198
	public partial class MyFile : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x0600078E RID: 1934 RVA: 0x0003C154 File Offset: 0x0003B154
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0003C18C File Offset: 0x0003B18C
		private void InitializeComponent()
		{
			this.txt = new global::DevComponents.DotNetBar.Controls.TextBoxX();
			base.SuspendLayout();
			this.txt.Border.Class = "TextBoxBorder";
			this.txt.ButtonCustom.Image = global::AutoComboBox.Properties.Resources.folder_out;
			this.txt.ButtonCustom.Text = "view";
			this.txt.ButtonCustom.Visible = true;
			this.txt.ButtonCustom2.Image = global::AutoComboBox.Properties.Resources.paperclip;
			this.txt.ButtonCustom2.Text = "browse";
			this.txt.ButtonCustom2.Visible = true;
			this.txt.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.txt.Location = new global::System.Drawing.Point(0, 0);
			this.txt.Margin = new global::System.Windows.Forms.Padding(4);
			this.txt.Name = "txt";
			this.txt.Size = new global::System.Drawing.Size(388, 22);
			this.txt.TabIndex = 0;
			this.txt.ButtonCustomClick += new global::System.EventHandler(this.txt_ButtonCustomClick);
			this.txt.ButtonCustom2Click += new global::System.EventHandler(this.txt_ButtonCustom2Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(9f, 18f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.txt);
			this.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.Name = "MyFile";
			base.Size = new global::System.Drawing.Size(388, 28);
			base.ResumeLayout(false);
		}

		// Token: 0x040005C3 RID: 1475
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040005C4 RID: 1476
		private global::DevComponents.DotNetBar.Controls.TextBoxX txt;
	}
}
