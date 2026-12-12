namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x02000025 RID: 37
	public partial class NotesEditor : global::AutoComboBox.MyControls.CustomTableControls.ColumnTypeEditorPanel
	{
		// Token: 0x06000113 RID: 275 RVA: 0x0000BE50 File Offset: 0x0000AE50
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000BE88 File Offset: 0x0000AE88
		private void InitializeComponent()
		{
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.textBox1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.textBox1.Location = new global::System.Drawing.Point(3, 27);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(285, 193);
			this.textBox1.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(3, 11);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(61, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "Enter notes";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.label1);
			base.Controls.Add(this.textBox1);
			base.Name = "NotesEditor";
			base.Size = new global::System.Drawing.Size(291, 223);
			base.Load += new global::System.EventHandler(this.NotesEditor_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400015A RID: 346
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400015B RID: 347
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x0400015C RID: 348
		private global::System.Windows.Forms.Label label1;
	}
}
