using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AutoComboBox.Properties;
using DevComponents.DotNetBar.Controls;

namespace AutoComboBox.MyControls
{
	// Token: 0x020000C6 RID: 198
	public partial class MyFile : UserControl, MyDynamicControl
	{
		// Token: 0x06000785 RID: 1925 RVA: 0x0003BFE8 File Offset: 0x0003AFE8
		public new string ToString()
		{
			return "Un-supported";
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0003BFFF File Offset: 0x0003AFFF
		public void FromString(string s)
		{
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x0003C004 File Offset: 0x0003B004
		public object ReportObject
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0003C018 File Offset: 0x0003B018
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x0003C030 File Offset: 0x0003B030
		public string Filename
		{
			get
			{
				return this.filename;
			}
			set
			{
				this.filename = value;
				this.txt.Text = this.filename;
			}
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0003C04C File Offset: 0x0003B04C
		public MyFile()
		{
			this.filename = "";
			this.InitializeComponent();
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0003C070 File Offset: 0x0003B070
		private void txt_ButtonCustomClick(object sender, EventArgs e)
		{
			if (this.filename.Length < 1)
			{
				MessageBox.Show("No file!");
			}
			else if (!File.Exists(this.filename))
			{
				MessageBox.Show("Can't find file!");
			}
			else
			{
				try
				{
					Process.Start(this.filename);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0003C0F0 File Offset: 0x0003B0F0
		private void txt_ButtonCustom2Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			DialogResult dialogResult = openFileDialog.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				this.Filename = openFileDialog.FileName;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0003C128 File Offset: 0x0003B128
		public bool FilledIn
		{
			get
			{
				return this.txt.Text.Trim().Length > 0;
			}
		}

		// Token: 0x040005C2 RID: 1474
		private string filename;
	}
}
