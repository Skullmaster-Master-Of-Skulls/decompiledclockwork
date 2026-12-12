namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x0200009B RID: 155
	public partial class WhoenteredEditor : global::AutoComboBox.MyControls.CustomTableControls.ColumnTypeEditorPanel
	{
		// Token: 0x06000605 RID: 1541 RVA: 0x000312D8 File Offset: 0x000302D8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00031310 File Offset: 0x00030310
		private void InitializeComponent()
		{
			this.comboBoxEx1 = new global::DevComponents.DotNetBar.Controls.ComboBoxEx();
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.comboBoxEx1.DisplayMember = "Text";
			this.comboBoxEx1.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.comboBoxEx1.FormattingEnabled = true;
			this.comboBoxEx1.ItemHeight = 14;
			this.comboBoxEx1.Location = new global::System.Drawing.Point(3, 30);
			this.comboBoxEx1.Name = "comboBoxEx1";
			this.comboBoxEx1.Size = new global::System.Drawing.Size(121, 20);
			this.comboBoxEx1.TabIndex = 0;
			this.comboBoxEx1.Text = "Whoentered";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(3, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(170, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "This feature is not yet implemented";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Controls.Add(this.label1);
			base.Controls.Add(this.comboBoxEx1);
			base.Name = "WhoenteredEditor";
			base.Size = new global::System.Drawing.Size(206, 53);
			base.Load += new global::System.EventHandler(this.WhoenteredEditor_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040004D4 RID: 1236
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040004D5 RID: 1237
		private global::DevComponents.DotNetBar.Controls.ComboBoxEx comboBoxEx1;

		// Token: 0x040004D6 RID: 1238
		private global::System.Windows.Forms.Label label1;
	}
}
