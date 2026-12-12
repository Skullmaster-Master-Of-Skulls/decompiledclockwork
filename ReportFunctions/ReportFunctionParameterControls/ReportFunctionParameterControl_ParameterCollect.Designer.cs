namespace ReportFunctions.ReportFunctionParameterControls
{
	// Token: 0x02000008 RID: 8
	public partial class ReportFunctionParameterControl_ParameterCollect : global::System.Windows.Forms.UserControl, global::ReportFunctions.iReportFunctionParameter
	{
		// Token: 0x06000046 RID: 70 RVA: 0x00002E90 File Offset: 0x00001E90
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002EC8 File Offset: 0x00001EC8
		private void InitializeComponent()
		{
			this.btn_editP = new global::System.Windows.Forms.Button();
			this.p_data = new global::System.Windows.Forms.Panel();
			base.SuspendLayout();
			this.btn_editP.Location = new global::System.Drawing.Point(3, 3);
			this.btn_editP.Name = "btn_editP";
			this.btn_editP.Size = new global::System.Drawing.Size(75, 23);
			this.btn_editP.TabIndex = 0;
			this.btn_editP.Text = "&Edit Form";
			this.btn_editP.UseVisualStyleBackColor = true;
			this.btn_editP.Click += new global::System.EventHandler(this.button1_Click);
			this.p_data.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.p_data.BackColor = global::System.Drawing.SystemColors.ControlDark;
			this.p_data.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.p_data.Location = new global::System.Drawing.Point(4, 33);
			this.p_data.Name = "p_data";
			this.p_data.Size = new global::System.Drawing.Size(266, 91);
			this.p_data.TabIndex = 1;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.p_data);
			base.Controls.Add(this.btn_editP);
			base.Name = "ReportFunctionParameterControl_ParameterCollect";
			base.Size = new global::System.Drawing.Size(273, 127);
			base.Load += new global::System.EventHandler(this.ReportFunctionParameterControl_ParameterCollect_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x040000A0 RID: 160
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000A1 RID: 161
		private global::System.Windows.Forms.Button btn_editP;

		// Token: 0x040000A2 RID: 162
		private global::System.Windows.Forms.Panel p_data;
	}
}
