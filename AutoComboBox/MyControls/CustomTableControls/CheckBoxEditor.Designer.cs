namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x020000CD RID: 205
	public partial class CheckBoxEditor : global::AutoComboBox.MyControls.CustomTableControls.ColumnTypeEditorPanel
	{
		// Token: 0x060007D7 RID: 2007 RVA: 0x0003E2E0 File Offset: 0x0003D2E0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0003E318 File Offset: 0x0003D318
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 6);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(469, 13);
			this.label1.TabIndex = 0;
			this.label1.Text = "There is no property to be edited. A CheckBox would allow user to select yes or no on a parameter";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.label1);
			base.Name = "CheckBoxEditor";
			base.Size = new global::System.Drawing.Size(486, 24);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040005F3 RID: 1523
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040005F4 RID: 1524
		private global::System.Windows.Forms.Label label1;
	}
}
