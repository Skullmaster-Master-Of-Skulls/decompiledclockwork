namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x02000007 RID: 7
	public partial class ReportFunctionParameterControl_PlainText : global::System.Windows.Forms.UserControl, global::ReportFunctions.iReportFunctionParameter
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002A90 File Offset: 0x00001A90
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002AC8 File Offset: 0x00001AC8
		private void InitializeComponent()
		{
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			base.SuspendLayout();
			this.textBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.textBox1.Location = new global::System.Drawing.Point(0, 0);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.ScrollBars = global::System.Windows.Forms.ScrollBars.Both;
			this.textBox1.Size = new global::System.Drawing.Size(150, 150);
			this.textBox1.TabIndex = 0;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.textBox1);
			base.Name = "ReportFunctionParameterControl_PlainText";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400009B RID: 155
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400009C RID: 156
		private global::System.Windows.Forms.TextBox textBox1;
	}
}
