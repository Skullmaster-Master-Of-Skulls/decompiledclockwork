namespace AutoComboBox
{
	// Token: 0x020000C4 RID: 196
	public partial class MyPanel : global::System.Windows.Forms.Panel
	{
		// Token: 0x06000769 RID: 1897 RVA: 0x0003B376 File Offset: 0x0003A376
		protected override void Dispose(bool disposing)
		{
			this.alreadyDisabledControls.Clear();
			this.RemoveEnabledChangedHandlers(this);
			base.Dispose(disposing);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0003BF24 File Offset: 0x0003AF24
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040005B8 RID: 1464
		private global::System.Collections.ArrayList alreadyDisabledControls = new global::System.Collections.ArrayList();
	}
}
