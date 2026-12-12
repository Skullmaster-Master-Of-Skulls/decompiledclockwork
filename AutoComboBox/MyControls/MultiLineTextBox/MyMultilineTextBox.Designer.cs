namespace AutoComboBox.MyControls.MultiLineTextBox
{
	// Token: 0x020000DA RID: 218
	public partial class MyMultilineTextBox : global::System.Windows.Forms.ListBox
	{
		// Token: 0x06000892 RID: 2194 RVA: 0x00042604 File Offset: 0x00041604
		protected override void Dispose(bool disposing)
		{
			if (this.tbox != null)
			{
				this.tbox.Dispose();
				this.tbox = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00042D4C File Offset: 0x00041D4C
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.Size = new global::System.Drawing.Size(120, 95);
			base.ResumeLayout(false);
		}

		// Token: 0x04000640 RID: 1600
		private global::AutoComboBox.MyControls.MultiLineTextBox.MyMultiLinePopupEdit tbox;
	}
}
