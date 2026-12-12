namespace AutoComboBox.MyControls
{
	// Token: 0x02000010 RID: 16
	public partial class MyPictureBox : global::System.Windows.Forms.PictureBox
	{
		// Token: 0x06000053 RID: 83 RVA: 0x00003D80 File Offset: 0x00002D80
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003DB7 File Offset: 0x00002DB7
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.SizeMode = global::AutoComboBox.MyControls.MyPictureBox.PhotoBoxSizeMode.AutoSize;
		}

		// Token: 0x0400006A RID: 106
		private global::System.ComponentModel.IContainer components = null;
	}
}
