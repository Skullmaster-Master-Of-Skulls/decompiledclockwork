namespace AutoComboBox.MyControls
{
	// Token: 0x02000065 RID: 101
	public partial class MyDateTimePickerForAccommodationsExpiry : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x060003A8 RID: 936 RVA: 0x0001D038 File Offset: 0x0001C038
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0001D070 File Offset: 0x0001C070
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.dtp = new global::AutoComboBox.MyDateTimePicker();
			this.label1 = new global::System.Windows.Forms.Label();
			this.btn_setEndOfCurrentSchoolYear = new global::System.Windows.Forms.Button();
			this.btn_userPresetDate = new global::System.Windows.Forms.Button();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.btn_previousTerm = new global::System.Windows.Forms.Button();
			this.btn_nextTerm = new global::System.Windows.Forms.Button();
			this.btn_editPresetDates = new global::System.Windows.Forms.Button();
			this.cms_presetDates = new global::System.Windows.Forms.ContextMenuStrip(this.components);
			base.SuspendLayout();
			this.dtp.BaseValue = new global::System.DateTime(2010, 4, 25, 9, 25, 47, 932);
			this.dtp.CalcButtonCid = 0;
			this.dtp.CustomFormat = "MMMM dd, yyyy";
			this.dtp.DefaultCustomFormat = null;
			this.dtp.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.dtp.Format = global::System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp.GreyedOut = false;
			this.dtp.Location = new global::System.Drawing.Point(3, 27);
			this.dtp.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dtp.Name = "dtp";
			this.dtp.Size = new global::System.Drawing.Size(180, 22);
			this.dtp.TabIndex = 1;
			this.dtp.Value = new global::System.DateTime(2010, 4, 25, 9, 25, 47, 932);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(0, 8);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(183, 14);
			this.label1.TabIndex = 0;
			this.label1.Text = "Accommodations will expiry on:";
			this.btn_setEndOfCurrentSchoolYear.AccessibleName = "Set to end of current term";
			this.btn_setEndOfCurrentSchoolYear.Location = new global::System.Drawing.Point(222, 3);
			this.btn_setEndOfCurrentSchoolYear.Name = "btn_setEndOfCurrentSchoolYear";
			this.btn_setEndOfCurrentSchoolYear.Size = new global::System.Drawing.Size(86, 22);
			this.btn_setEndOfCurrentSchoolYear.TabIndex = 3;
			this.btn_setEndOfCurrentSchoolYear.Text = "End of term";
			this.btn_setEndOfCurrentSchoolYear.UseVisualStyleBackColor = true;
			this.btn_setEndOfCurrentSchoolYear.Click += new global::System.EventHandler(this.btn_setEndOfCurrentSchoolYear_Click);
			this.btn_userPresetDate.AccessibleName = "Use a preset date";
			this.btn_userPresetDate.Location = new global::System.Drawing.Point(189, 27);
			this.btn_userPresetDate.Name = "btn_userPresetDate";
			this.btn_userPresetDate.Size = new global::System.Drawing.Size(119, 22);
			this.btn_userPresetDate.TabIndex = 5;
			this.btn_userPresetDate.Text = "Use preset date";
			this.btn_userPresetDate.UseVisualStyleBackColor = true;
			this.btn_userPresetDate.Click += new global::System.EventHandler(this.btn_userPresetDate_Click);
			this.btn_previousTerm.AccessibleName = "Set to end date of previous term";
			this.btn_previousTerm.Image = global::AutoComboBox.Properties.Resources.arrow_left_blue;
			this.btn_previousTerm.Location = new global::System.Drawing.Point(189, 3);
			this.btn_previousTerm.Name = "btn_previousTerm";
			this.btn_previousTerm.Size = new global::System.Drawing.Size(27, 22);
			this.btn_previousTerm.TabIndex = 2;
			this.toolTip1.SetToolTip(this.btn_previousTerm, "Set to end date of previous term");
			this.btn_previousTerm.UseVisualStyleBackColor = true;
			this.btn_previousTerm.Click += new global::System.EventHandler(this.btn_previousTerm_Click);
			this.btn_nextTerm.AccessibleName = "Set to end date of next term";
			this.btn_nextTerm.Image = global::AutoComboBox.Properties.Resources.arrow_right_blue;
			this.btn_nextTerm.Location = new global::System.Drawing.Point(313, 3);
			this.btn_nextTerm.Name = "btn_nextTerm";
			this.btn_nextTerm.Size = new global::System.Drawing.Size(27, 22);
			this.btn_nextTerm.TabIndex = 4;
			this.toolTip1.SetToolTip(this.btn_nextTerm, "Set to end date of next term");
			this.btn_nextTerm.UseVisualStyleBackColor = true;
			this.btn_nextTerm.Click += new global::System.EventHandler(this.btn_nextTerm_Click);
			this.btn_editPresetDates.AccessibleName = "Edit preset dates";
			this.btn_editPresetDates.Location = new global::System.Drawing.Point(313, 27);
			this.btn_editPresetDates.Name = "btn_editPresetDates";
			this.btn_editPresetDates.Size = new global::System.Drawing.Size(27, 22);
			this.btn_editPresetDates.TabIndex = 6;
			this.btn_editPresetDates.Text = "...";
			this.toolTip1.SetToolTip(this.btn_editPresetDates, "Edit preset dates");
			this.btn_editPresetDates.UseVisualStyleBackColor = true;
			this.btn_editPresetDates.Click += new global::System.EventHandler(this.btn_editPresetDates_Click);
			this.cms_presetDates.Name = "cms_presetDates";
			this.cms_presetDates.Size = new global::System.Drawing.Size(153, 26);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 14f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			base.Controls.Add(this.btn_editPresetDates);
			base.Controls.Add(this.btn_previousTerm);
			base.Controls.Add(this.btn_nextTerm);
			base.Controls.Add(this.btn_userPresetDate);
			base.Controls.Add(this.btn_setEndOfCurrentSchoolYear);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.dtp);
			this.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "MyDateTimePickerForAccommodationsExpiry";
			base.Size = new global::System.Drawing.Size(344, 55);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400036E RID: 878
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400036F RID: 879
		private global::AutoComboBox.MyDateTimePicker dtp;

		// Token: 0x04000370 RID: 880
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000371 RID: 881
		private global::System.Windows.Forms.Button btn_setEndOfCurrentSchoolYear;

		// Token: 0x04000372 RID: 882
		private global::System.Windows.Forms.Button btn_userPresetDate;

		// Token: 0x04000373 RID: 883
		private global::System.Windows.Forms.Button btn_nextTerm;

		// Token: 0x04000374 RID: 884
		private global::System.Windows.Forms.ToolTip toolTip1;

		// Token: 0x04000375 RID: 885
		private global::System.Windows.Forms.Button btn_previousTerm;

		// Token: 0x04000376 RID: 886
		private global::System.Windows.Forms.Button btn_editPresetDates;

		// Token: 0x04000377 RID: 887
		private global::System.Windows.Forms.ContextMenuStrip cms_presetDates;
	}
}
