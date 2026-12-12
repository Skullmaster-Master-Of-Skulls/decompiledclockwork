namespace AutoComboBox.MyControls
{
	// Token: 0x02000075 RID: 117
	public partial class MyRadioGroupPrimaryCheckboxMultiple : global::System.Windows.Forms.UserControl, global::AutoComboBox.MyControls.MyDynamicControl
	{
		// Token: 0x06000497 RID: 1175 RVA: 0x000255EC File Offset: 0x000245EC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00025624 File Offset: 0x00024624
		private void InitializeComponent()
		{
			this.chk = new global::AutoComboBox.MyCheckBox();
			this.rb = new global::AutoComboBox.MyRadioButton();
			base.SuspendLayout();
			this.chk.AutoCheckThisBoxWhenOtherControlModified_cid = 0;
			this.chk.AutoResizeMode = global::AutoComboBox.CheckBoxAutoResizeMode.none;
			this.chk.AutoSize = true;
			this.chk.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.chk.Location = new global::System.Drawing.Point(24, 3);
			this.chk.Name = "chk";
			this.chk.Padding = new global::System.Windows.Forms.Padding(0, 1, 0, 0);
			this.chk.SetEnabledControl = null;
			this.chk.SetEnabledControlId = -1;
			this.chk.Size = new global::System.Drawing.Size(208, 20);
			this.chk.TabIndex = 2;
			this.chk.Text = "Chronic Medical / System / Medical Condition Chronic Medical / System / Medical Condition";
			this.chk.UseVisualStyleBackColor = true;
			this.chk.CheckedChanged += new global::System.EventHandler(this.checkBoxX1_CheckedChanged);
			this.rb.AutoCheck = false;
			this.rb.AutoSizeHeight = false;
			this.rb.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.rb.Location = new global::System.Drawing.Point(0, 3);
			this.rb.Name = "rb";
			this.rb.Size = new global::System.Drawing.Size(24, 20);
			this.rb.TabIndex = 1;
			this.rb.TabStop = true;
			this.rb.UseVisualStyleBackColor = true;
			this.rb.CheckedChanged += new global::System.EventHandler(this.myRadioButton1_CheckedChanged);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.chk);
			base.Controls.Add(this.rb);
			base.Margin = new global::System.Windows.Forms.Padding(0);
			base.Name = "MyRadioGroupPrimaryCheckboxMultiple";
			base.Padding = new global::System.Windows.Forms.Padding(0, 3, 0, 3);
			base.Size = new global::System.Drawing.Size(232, 26);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040003F3 RID: 1011
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040003F4 RID: 1012
		private global::AutoComboBox.MyCheckBox chk;

		// Token: 0x040003F5 RID: 1013
		private global::AutoComboBox.MyRadioButton rb;
	}
}
