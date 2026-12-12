namespace DynamicScreens.Controls
{
	// Token: 0x02000046 RID: 70
	public partial class CalculationButton : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x00034E00 File Offset: 0x00033E00
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00034E38 File Offset: 0x00033E38
		private void InitializeComponent()
		{
			this.button1 = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.button1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.button1.Location = new global::System.Drawing.Point(2, 2);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(120, 29);
			this.button1.TabIndex = 0;
			this.button1.Text = "button1";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.button1);
			base.Name = "CalculationButton";
			base.Padding = new global::System.Windows.Forms.Padding(2);
			base.Size = new global::System.Drawing.Size(124, 33);
			base.ResumeLayout(false);
		}

		// Token: 0x040002CB RID: 715
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040002CC RID: 716
		private global::System.Windows.Forms.Button button1;
	}
}
