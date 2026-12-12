using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Imaging;
using System.IO;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002F5 RID: 757
	[Editor(typeof(ImageListImageEditor), typeof(UITypeEditor))]
	internal class ImageListImage
	{
		// Token: 0x06001E32 RID: 7730 RVA: 0x000B6E27 File Offset: 0x000B5027
		public ImageListImage(Bitmap image)
		{
			this.Image = image;
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x000B6E36 File Offset: 0x000B5036
		public ImageListImage(Bitmap image, string name)
		{
			this.Image = image;
			this.Name = name;
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x000B6E4C File Offset: 0x000B504C
		// (set) Token: 0x06001E35 RID: 7733 RVA: 0x000B6E62 File Offset: 0x000B5062
		public string Name
		{
			get
			{
				if (this._name != null)
				{
					return this._name;
				}
				return "";
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x000B6E6B File Offset: 0x000B506B
		// (set) Token: 0x06001E37 RID: 7735 RVA: 0x000B6E73 File Offset: 0x000B5073
		[Browsable(false)]
		public Bitmap Image
		{
			get
			{
				return this._image;
			}
			set
			{
				this._image = value;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x000B6E7C File Offset: 0x000B507C
		public float HorizontalResolution
		{
			get
			{
				return this._image.HorizontalResolution;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x000B6E89 File Offset: 0x000B5089
		public float VerticalResolution
		{
			get
			{
				return this._image.VerticalResolution;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x000B6E96 File Offset: 0x000B5096
		public PixelFormat PixelFormat
		{
			get
			{
				return this._image.PixelFormat;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x000B6EA3 File Offset: 0x000B50A3
		public ImageFormat RawFormat
		{
			get
			{
				return this._image.RawFormat;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x000B6EB0 File Offset: 0x000B50B0
		public Size Size
		{
			get
			{
				return this._image.Size;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x000B6EBD File Offset: 0x000B50BD
		public SizeF PhysicalDimension
		{
			get
			{
				return this._image.Size;
			}
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000B6ECF File Offset: 0x000B50CF
		public static ImageListImage ImageListImageFromStream(Stream stream, bool imageIsIcon)
		{
			if (imageIsIcon)
			{
				return new ImageListImage(new Icon(stream).ToBitmap());
			}
			return new ImageListImage((Bitmap)global::System.Drawing.Image.FromStream(stream));
		}

		// Token: 0x040017C4 RID: 6084
		private string _name;

		// Token: 0x040017C5 RID: 6085
		private Bitmap _image;
	}
}
