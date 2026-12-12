namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x02000051 RID: 81
	public partial class ReportFunctionParameterControl_ControlIdChooser : global::System.Windows.Forms.UserControl, global::ReportFunctions.iReportFunctionParameter
	{
		// Token: 0x060004A4 RID: 1188 RVA: 0x0004F93C File Offset: 0x0004E93C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0004F974 File Offset: 0x0004E974
		private void InitializeComponent()
		{
			this.dynamicControlChooser1 = new global::DynamicScreens.CustomControls.DynamicControlChooser();
			base.SuspendLayout();
			this.dynamicControlChooser1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.dynamicControlChooser1.Location = new global::System.Drawing.Point(0, 0);
			this.dynamicControlChooser1.Name = "dynamicControlChooser1";
			this.dynamicControlChooser1.Size = new global::System.Drawing.Size(150, 150);
			this.dynamicControlChooser1.TabIndex = 0;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.dynamicControlChooser1);
			base.Name = "ReportFunctionParameterControl_ControlIdChooser";
			base.ResumeLayout(false);
		}

		// Token: 0x04000286 RID: 646
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000287 RID: 647
		private global::DynamicScreens.CustomControls.DynamicControlChooser dynamicControlChooser1;
	}
}
