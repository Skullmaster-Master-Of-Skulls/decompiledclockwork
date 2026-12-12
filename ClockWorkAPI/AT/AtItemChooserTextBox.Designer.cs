namespace ClockWorkAPI.AT
{
	// Token: 0x0200001A RID: 26
	public partial class AtItemChooserTextBox : global::System.Windows.Forms.UserControl, global::System.IDisposable
	{
		// Token: 0x060000DF RID: 223 RVA: 0x000068F0 File Offset: 0x000058F0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00006928 File Offset: 0x00005928
		private void InitializeComponent()
		{
			this.txt = new global::System.Windows.Forms.TextBox();
			this.link_createNewItem = new global::System.Windows.Forms.LinkLabel();
			base.SuspendLayout();
			this.txt.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.txt.Location = new global::System.Drawing.Point(2, 2);
			this.txt.Margin = new global::System.Windows.Forms.Padding(4);
			this.txt.Name = "txt";
			this.txt.Size = new global::System.Drawing.Size(281, 26);
			this.txt.TabIndex = 0;
			this.txt.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.txt_KeyDown);
			this.txt.Leave += new global::System.EventHandler(this.txt_Leave);
			this.txt.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.txt_KeyUp);
			this.txt.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.txt_KeyPress);
			this.link_createNewItem.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.link_createNewItem.Enabled = false;
			this.link_createNewItem.Location = new global::System.Drawing.Point(283, 2);
			this.link_createNewItem.Name = "link_createNewItem";
			this.link_createNewItem.Size = new global::System.Drawing.Size(133, 27);
			this.link_createNewItem.TabIndex = 1;
			this.link_createNewItem.TabStop = true;
			this.link_createNewItem.Text = "&Create new item";
			this.link_createNewItem.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(9f, 18f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.txt);
			base.Controls.Add(this.link_createNewItem);
			this.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.Name = "AtItemChooserTextBox";
			base.Padding = new global::System.Windows.Forms.Padding(2);
			base.Size = new global::System.Drawing.Size(418, 31);
			base.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.AtItemChooserTextBox_KeyPress);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400007D RID: 125
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400007E RID: 126
		private global::System.Windows.Forms.TextBox txt;

		// Token: 0x0400007F RID: 127
		private global::System.Windows.Forms.LinkLabel link_createNewItem;
	}
}
