namespace AutoComboBox.MyControls
{
	// Token: 0x02000062 RID: 98
	public partial class MyPasswordStrength : global::System.Windows.Forms.UserControl
	{
		// Token: 0x0600037E RID: 894 RVA: 0x0001C53C File Offset: 0x0001B53C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0001C574 File Offset: 0x0001B574
		private void InitializeComponent()
		{
			this.progressBar1 = new global::System.Windows.Forms.ProgressBar();
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.progressBar1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.progressBar1.Location = new global::System.Drawing.Point(0, 0);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new global::System.Drawing.Size(305, 23);
			this.progressBar1.TabIndex = 0;
			this.label1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(0, 23);
			this.label1.Name = "label1";
			this.label1.Padding = new global::System.Windows.Forms.Padding(0, 4, 0, 0);
			this.label1.Size = new global::System.Drawing.Size(305, 39);
			this.label1.TabIndex = 1;
			this.label1.Text = "* This meter does not guarantee that your password is strong and should only be used as a personal reference.";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.label1);
			base.Controls.Add(this.progressBar1);
			base.Name = "MyPasswordStrength";
			base.Size = new global::System.Drawing.Size(305, 62);
			base.ResumeLayout(false);
		}

		// Token: 0x04000364 RID: 868
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000365 RID: 869
		private global::System.Windows.Forms.ProgressBar progressBar1;

		// Token: 0x04000366 RID: 870
		private global::System.Windows.Forms.Label label1;
	}
}
