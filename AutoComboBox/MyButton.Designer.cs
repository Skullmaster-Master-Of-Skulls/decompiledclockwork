namespace AutoComboBox
{
	// Token: 0x020000B0 RID: 176
	public partial class MyButton : global::System.Windows.Forms.Button
	{
		// Token: 0x0600068E RID: 1678 RVA: 0x00035070 File Offset: 0x00034070
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					this.components.Dispose();
				}
				if (this.foregroundBrush != null)
				{
					this.foregroundBrush.Dispose();
				}
				if (this.backgroundBrush != null)
				{
					this.backgroundBrush.Dispose();
				}
				if (this.borderPen != null)
				{
					this.borderPen.Dispose();
				}
				if (this.backgroundHighlightBrush != null)
				{
					this.backgroundHighlightBrush.Dispose();
				}
				if (this.foregroundHighlightBrush != null)
				{
					this.foregroundHighlightBrush.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0003512B File Offset: 0x0003412B
		private void InitializeComponent()
		{
			base.Name = "MyButton";
			base.Size = new global::System.Drawing.Size(320, 48);
		}

		// Token: 0x0400052B RID: 1323
		private global::System.ComponentModel.Container components = null;

		// Token: 0x0400052C RID: 1324
		private global::System.Drawing.Brush foregroundBrush = null;

		// Token: 0x0400052D RID: 1325
		private global::System.Drawing.Brush foregroundHighlightBrush = null;

		// Token: 0x0400052E RID: 1326
		private global::System.Drawing.Brush backgroundBrush = null;

		// Token: 0x0400052F RID: 1327
		private global::System.Drawing.Brush backgroundHighlightBrush = null;

		// Token: 0x0400053C RID: 1340
		private global::System.Drawing.Pen borderPen = new global::System.Drawing.Pen(global::System.Drawing.SystemColors.WindowFrame);
	}
}
