namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x0200001C RID: 28
	public partial class TopPanel : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00008208 File Offset: 0x00007208
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00008240 File Offset: 0x00007240
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.tb_ColumnName = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.cb_ColumnType = new global::System.Windows.Forms.ComboBox();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(3, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(76, 13);
			this.label1.TabIndex = 0;
			this.label1.Text = "Column Name:";
			this.tb_ColumnName.Location = new global::System.Drawing.Point(85, 0);
			this.tb_ColumnName.Name = "tb_ColumnName";
			this.tb_ColumnName.Size = new global::System.Drawing.Size(200, 20);
			this.tb_ColumnName.TabIndex = 1;
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(302, 0);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(72, 13);
			this.label2.TabIndex = 2;
			this.label2.Text = "Column Type:";
			this.cb_ColumnType.FormattingEnabled = true;
			this.cb_ColumnType.Location = new global::System.Drawing.Point(380, 0);
			this.cb_ColumnType.Name = "cb_ColumnType";
			this.cb_ColumnType.Size = new global::System.Drawing.Size(121, 21);
			this.cb_ColumnType.TabIndex = 3;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.cb_ColumnType);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.tb_ColumnName);
			base.Controls.Add(this.label1);
			base.Name = "TopPanel";
			base.Size = new global::System.Drawing.Size(512, 23);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000122 RID: 290
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000123 RID: 291
		private global::System.Windows.Forms.Label label1;

		// Token: 0x04000124 RID: 292
		private global::System.Windows.Forms.TextBox tb_ColumnName;

		// Token: 0x04000125 RID: 293
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000126 RID: 294
		private global::System.Windows.Forms.ComboBox cb_ColumnType;
	}
}
