namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x02000066 RID: 102
	public partial class FileNameEditor : global::AutoComboBox.MyControls.CustomTableControls.ColumnTypeEditorPanel
	{
		// Token: 0x060003B0 RID: 944 RVA: 0x0001D730 File Offset: 0x0001C730
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001D768 File Offset: 0x0001C768
		private void InitializeComponent()
		{
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.textBox1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.textBox1.Location = new global::System.Drawing.Point(6, 26);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(415, 20);
			this.textBox1.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(3, 10);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(77, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "Enter file name";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.label1);
			base.Controls.Add(this.textBox1);
			base.Name = "FileNameEditor";
			base.Size = new global::System.Drawing.Size(427, 53);
			base.Load += new global::System.EventHandler(this.FileNameEditor_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400037B RID: 891
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400037C RID: 892
		private global::System.Windows.Forms.TextBox textBox1;

		// Token: 0x0400037D RID: 893
		private global::System.Windows.Forms.Label label1;
	}
}
