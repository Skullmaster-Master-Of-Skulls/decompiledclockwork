namespace AutoComboBox
{
	// Token: 0x020000CA RID: 202
	public partial class MyTabPage : global::System.Windows.Forms.UserControl
	{
		// Token: 0x060007CA RID: 1994 RVA: 0x0003E014 File Offset: 0x0003D014
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.components != null)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x0003E04F File Offset: 0x0003D04F
		private void InitializeComponent()
		{
			this.AutoScroll = true;
			base.Name = "MyTabPage";
			base.Size = new global::System.Drawing.Size(592, 464);
		}

		// Token: 0x040005EC RID: 1516
		private global::System.ComponentModel.Container components = null;
	}
}
