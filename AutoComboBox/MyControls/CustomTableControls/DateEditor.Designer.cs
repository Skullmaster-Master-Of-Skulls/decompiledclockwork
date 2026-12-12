namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x0200003A RID: 58
	public partial class DateEditor : global::AutoComboBox.MyControls.CustomTableControls.ColumnTypeEditorPanel
	{
		// Token: 0x060001FD RID: 509 RVA: 0x0001217C File Offset: 0x0001117C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000121B4 File Offset: 0x000111B4
		private void InitializeComponent()
		{
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.textBox1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.textBox1.Location = new global::System.Drawing.Point(6, 25);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(162, 20);
			this.textBox1.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(3, 9);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(127, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "Enter Date (in any format)";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.label1);
			base.Controls.Add(this.textBox1);
			base.Name = "DateEditor";
			base.Size = new global::System.Drawing.Size(174, 51);
			base.Load += new global::System.EventHandler(this.DateEditor_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040001D5 RID: 469
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040001D6 RID: 470
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x040001D7 RID: 471
		private global::System.Windows.Forms.Label label1;
	}
}
