namespace ClockWorkAPI.DynamicDataForms
{
	// Token: 0x02000036 RID: 54
	public partial class DataPerStudent : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060002AB RID: 683 RVA: 0x0001041C File Offset: 0x0000F41C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00010454 File Offset: 0x0000F454
		private void InitializeComponent()
		{
			this.p_data = new global::AutoComboBox.MyPanel();
			base.SuspendLayout();
			this.p_data.AutoScroll = true;
			this.p_data.BalloonTip = null;
			this.p_data.Caption = "";
			this.p_data.DefaultActiveControl = 0;
			this.p_data.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.p_data.FirstName = null;
			this.p_data.Font = new global::System.Drawing.Font("Arial Narrow", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.p_data.IsDynamicScreenContainer = false;
			this.p_data.IsTopLevelDynamicControlsContainer = false;
			this.p_data.LastName = null;
			this.p_data.Location = new global::System.Drawing.Point(0, 0);
			this.p_data.Name = "p_data";
			this.p_data.Pid = 0;
			this.p_data.PrimaryClientDescription = null;
			this.p_data.PrimaryClientPid = 0;
			this.p_data.Screen = null;
			this.p_data.Size = new global::System.Drawing.Size(502, 435);
			this.p_data.Student_no = null;
			this.p_data.TabIndex = 1;
			this.p_data.Tag2 = null;
			this.p_data.Tag3 = null;
			this.p_data.TagInt = -1;
			this.p_data.Tooltip = null;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.p_data);
			base.Name = "DataPerStudent";
			base.Size = new global::System.Drawing.Size(502, 435);
			base.ResumeLayout(false);
		}

		// Token: 0x04000165 RID: 357
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000166 RID: 358
		private global::AutoComboBox.MyPanel p_data;
	}
}
