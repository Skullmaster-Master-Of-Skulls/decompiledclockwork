using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using AutoComboBox.Properties;

namespace AutoComboBox.MyControls
{
	// Token: 0x02000061 RID: 97
	public partial class MyPicture : UserControl
	{
		// Token: 0x06000365 RID: 869 RVA: 0x0001BF38 File Offset: 0x0001AF38
		public MyPicture()
		{
			this.ImageSaveLoadSize = Size.Empty;
			this.InitializeComponent();
			this.pictureBox1.SizeMode = MyPictureBox.PhotoBoxSizeMode.ScaleImage;
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0001BF6C File Offset: 0x0001AF6C
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0001BF83 File Offset: 0x0001AF83
		public Size ImageSaveLoadSize { get; set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0001BF8C File Offset: 0x0001AF8C
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0001BFA9 File Offset: 0x0001AFA9
		public new BorderStyle BorderStyle
		{
			get
			{
				return this.pictureBox1.BorderStyle;
			}
			set
			{
				this.pictureBox1.BorderStyle = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0001BFBC File Offset: 0x0001AFBC
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0001BFD9 File Offset: 0x0001AFD9
		public Image Image
		{
			get
			{
				return this.pictureBox1.Image;
			}
			set
			{
				this.pictureBox1.Image = value;
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0001BFEC File Offset: 0x0001AFEC
		public string GetBase64String()
		{
			Image image = this.Image;
			string text;
			if (image == null)
			{
				text = "";
			}
			else
			{
				if (this.ImageSaveLoadSize != Size.Empty)
				{
					Image image2 = image;
					Size size = this.GenerateImageDimensions(image2.Width, image2.Height, this.pictureBox1.Width, this.pictureBox1.Height);
					Bitmap bitmap = new Bitmap(image2, size.Width, size.Height);
					image = bitmap;
				}
				ImageConverter imageConverter = new ImageConverter();
				byte[] array = new byte[1];
				Bitmap bitmap2 = (Bitmap)image;
				array = (byte[])imageConverter.ConvertTo(bitmap2, typeof(byte[]));
				string text2 = Convert.ToBase64String(array);
				text = text2;
			}
			return text;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0001C0BC File Offset: 0x0001B0BC
		// (set) Token: 0x0600036E RID: 878 RVA: 0x0001C0DC File Offset: 0x0001B0DC
		public string Title
		{
			get
			{
				return this.lbl_formSummary.Text;
			}
			set
			{
				if (string.IsNullOrEmpty(this.lbl_formSummary.Text))
				{
					this.lbl_formSummary.Visible = false;
				}
				else
				{
					this.lbl_formSummary.Text = value;
					if (!this.lbl_formSummary.Visible)
					{
						this.lbl_formSummary.Visible = true;
					}
					base.AccessibleDescription = value;
					base.AccessibleName = value;
				}
			}
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0001C150 File Offset: 0x0001B150
		private void btn_load_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Title = "Please select an image";
			openFileDialog.Filter = "Image Files|*.jpg;*.gif;*.bmp;*.png;*.jpeg|All Files|*.*";
			if (openFileDialog.ShowDialog(this) == DialogResult.OK)
			{
				this.Image = Image.FromFile(openFileDialog.FileName);
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0001C1A1 File Offset: 0x0001B1A1
		private void btn_clearImage_Click(object sender, EventArgs e)
		{
			this.Image = null;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0001C1AC File Offset: 0x0001B1AC
		public Size GenerateImageDimensions(int currW, int currH, int destW, int destH)
		{
			double num = 0.0;
			string text;
			if (currH > currW)
			{
				text = "portrait";
			}
			else
			{
				text = "landscape";
			}
			string text2 = text.ToLower();
			if (text2 != null)
			{
				if (!(text2 == "portrait"))
				{
					if (text2 == "landscape")
					{
						if (destH > destW)
						{
							num = (double)destW / (double)currW;
						}
						else
						{
							num = (double)destH / (double)currH;
						}
					}
				}
				else if (destH > destW)
				{
					num = (double)destW / (double)currW;
				}
				else
				{
					num = (double)destH / (double)currH;
				}
			}
			return new Size((int)((double)currW * num), (int)((double)currH * num));
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0001C25C File Offset: 0x0001B25C
		private void copyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Image image = this.Image;
			if (image != null)
			{
				Clipboard.SetImage(image);
			}
			else
			{
				MessageBox.Show("No image to copy!");
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0001C290 File Offset: 0x0001B290
		private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (Clipboard.GetDataObject().GetDataPresent("Bitmap"))
			{
				object data = Clipboard.GetDataObject().GetData("Bitmap");
				if (data != null)
				{
					this.pictureBox1.Image = (Image)data;
				}
			}
		}
	}
}
