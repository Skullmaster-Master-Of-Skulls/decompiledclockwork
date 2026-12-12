namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x02000079 RID: 121
	public partial class BtmPanel : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060004D0 RID: 1232 RVA: 0x00026F98 File Offset: 0x00025F98
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00026FD0 File Offset: 0x00025FD0
		private void InitializeComponent()
		{
			this.btn_OK = new global::System.Windows.Forms.Button();
			this.btn_Cancel = new global::System.Windows.Forms.Button();
			this.btn_Apply = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.btn_OK.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
			this.btn_OK.Location = new global::System.Drawing.Point(85, 4);
			this.btn_OK.Name = "btn_OK";
			this.btn_OK.Size = new global::System.Drawing.Size(75, 23);
			this.btn_OK.TabIndex = 1;
			this.btn_OK.Text = "OK";
			this.btn_OK.UseVisualStyleBackColor = true;
			this.btn_OK.Click += new global::System.EventHandler(this.btn_OK_Click);
			this.btn_Cancel.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
			this.btn_Cancel.Location = new global::System.Drawing.Point(166, 4);
			this.btn_Cancel.Name = "btn_Cancel";
			this.btn_Cancel.Size = new global::System.Drawing.Size(75, 23);
			this.btn_Cancel.TabIndex = 2;
			this.btn_Cancel.Text = "Cancel";
			this.btn_Cancel.UseVisualStyleBackColor = true;
			this.btn_Cancel.Click += new global::System.EventHandler(this.btn_Cancel_Click);
			this.btn_Apply.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
			this.btn_Apply.Location = new global::System.Drawing.Point(4, 4);
			this.btn_Apply.Name = "btn_Apply";
			this.btn_Apply.Size = new global::System.Drawing.Size(75, 23);
			this.btn_Apply.TabIndex = 3;
			this.btn_Apply.Text = "Apply";
			this.btn_Apply.UseVisualStyleBackColor = true;
			this.btn_Apply.Click += new global::System.EventHandler(this.btn_Apply_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.btn_Apply);
			base.Controls.Add(this.btn_Cancel);
			base.Controls.Add(this.btn_OK);
			base.Name = "BtmPanel";
			base.Size = new global::System.Drawing.Size(246, 30);
			base.ResumeLayout(false);
		}

		// Token: 0x04000403 RID: 1027
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000404 RID: 1028
		private global::System.Windows.Forms.Button btn_OK;

		// Token: 0x04000405 RID: 1029
		private global::System.Windows.Forms.Button btn_Cancel;

		// Token: 0x04000406 RID: 1030
		private global::System.Windows.Forms.Button btn_Apply;
	}
}
