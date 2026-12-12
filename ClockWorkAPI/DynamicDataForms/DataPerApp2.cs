using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AutoComboBox;
using DevComponents.DotNetBar;
using EncryptionClassLibrary;
using UnivOleDb;

namespace ClockWorkAPI.DynamicDataForms
{
	// Token: 0x02000017 RID: 23
	public partial class DataPerApp2 : UserControl
	{
		// Token: 0x060000CA RID: 202 RVA: 0x00005F11 File Offset: 0x00004F11
		public DataPerApp2()
		{
			this.InitializeComponent();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005F2A File Offset: 0x00004F2A
		public void RenderForm(UnivDataAdapter da, TripleDESEncryptionClass tripleDES, int screenNum)
		{
			this.Cursor = Cursors.WaitCursor;
			base.SuspendLayout();
			base.ResumeLayout();
			this.Cursor = Cursors.Default;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005F53 File Offset: 0x00004F53
		private void btn_cancel_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00005F56 File Offset: 0x00004F56
		private void btn_save_Click(object sender, EventArgs e)
		{
		}
	}
}
