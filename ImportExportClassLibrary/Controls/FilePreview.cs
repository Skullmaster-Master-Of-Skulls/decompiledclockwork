using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AutoComboBox.MyControls;

namespace ImportExportClassLibrary.Controls
{
	// Token: 0x02000020 RID: 32
	public partial class FilePreview : UserControl
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x00005174 File Offset: 0x00004174
		public FilePreview()
		{
			this.InitializeComponent();
			this.myWebBrowser1.HideEverythingButBrowser();
			this.myWebBrowser1.RemoveNavigatingHandler();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005198 File Offset: 0x00004198
		public string PreviewFile(string fileName)
		{
			this.HideAll();
			string text = Path.GetExtension(fileName).ToLower();
			string text2;
			switch (text2 = text)
			{
			case ".html":
			case ".htm":
				return this.ShowBrowser(fileName);
			case ".pdf":
				return this.ShowBrowser(fileName);
			case ".doc":
			case ".docx":
				return this.ShowRichTextBox(fileName);
			case ".xls":
			case ".xlsx":
				return "Not supported";
			case ".txt":
				return this.ShowRichTextBox(fileName);
			case ".rtf":
				return this.ShowRichTextBox(fileName);
			case ".jpg":
			case ".jpeg":
				return this.ShowBrowser(fileName);
			case ".png":
				return this.ShowBrowser(fileName);
			case ".gif":
				return this.ShowBrowser(fileName);
			case ".bmp":
				return this.ShowBrowser(fileName);
			case ".tiff":
				return this.ShowBrowser(fileName);
			}
			return "Not supported";
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005348 File Offset: 0x00004348
		private string ShowRichTextBox(string fileName)
		{
			this.richTextBox1.Visible = true;
			string text3;
			try
			{
				string text = Path.GetExtension(fileName).ToLower();
				string text2;
				if ((text2 = text) != null)
				{
					if (text2 == ".doc" || text2 == ".docx")
					{
						TemplatesClass.PreviewWord(fileName, this.richTextBox1);
						return null;
					}
					if (text2 == ".rtf")
					{
						this.richTextBox1.Rtf = File.ReadAllText(fileName);
						return null;
					}
				}
				this.richTextBox1.Text = File.ReadAllText(fileName);
				text3 = null;
			}
			catch (Exception ex)
			{
				text3 = ex.Message;
			}
			return text3;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000053F0 File Offset: 0x000043F0
		private string ShowBrowser(string fileName)
		{
			string text;
			try
			{
				this.myWebBrowser1.Visible = true;
				text = this.myWebBrowser1.NavigateTo(fileName);
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			return text;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005434 File Offset: 0x00004434
		public void HideAll()
		{
			this.myWebBrowser1.Visible = false;
			this.richTextBox1.Visible = false;
		}
	}
}
