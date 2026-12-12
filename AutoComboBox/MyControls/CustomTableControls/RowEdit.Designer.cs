namespace AutoComboBox.MyControls.CustomTableControls
{
	// Token: 0x02000103 RID: 259
	public partial class RowEdit : global::System.Windows.Forms.UserControl
	{
		// Token: 0x06000A2D RID: 2605 RVA: 0x0004E418 File Offset: 0x0004D418
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0004E450 File Offset: 0x0004D450
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.Name = "RowEdit";
			base.Size = new global::System.Drawing.Size(457, 301);
			base.Load += new global::System.EventHandler(this.RowEdit_Load);
			base.ResumeLayout(false);
		}

		// Token: 0x04000772 RID: 1906
		private global::System.ComponentModel.IContainer components = null;
	}
}
