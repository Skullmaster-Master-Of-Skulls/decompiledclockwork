namespace AutoComboBox.MyControls
{
	// Token: 0x0200002E RID: 46
	public partial class MyTimePicker : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000159 RID: 345 RVA: 0x0000E814 File Offset: 0x0000D814
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000E84C File Offset: 0x0000D84C
		private void InitializeComponent()
		{
			this.dateTimePicker1 = new global::System.Windows.Forms.DateTimePicker();
			base.SuspendLayout();
			this.dateTimePicker1.CustomFormat = "h:mm tt";
			this.dateTimePicker1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.dateTimePicker1.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker1.Location = new global::System.Drawing.Point(0, 0);
			this.dateTimePicker1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.ShowUpDown = true;
			this.dateTimePicker1.Size = new global::System.Drawing.Size(105, 22);
			this.dateTimePicker1.TabIndex = 0;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 16f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.dateTimePicker1);
			this.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "MyTimePicker";
			base.Size = new global::System.Drawing.Size(105, 26);
			base.ResumeLayout(false);
		}

		// Token: 0x04000186 RID: 390
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000187 RID: 391
		private global::System.Windows.Forms.DateTimePicker dateTimePicker1;
	}
}
