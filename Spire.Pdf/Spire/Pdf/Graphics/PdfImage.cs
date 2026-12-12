using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the base class for images.
	/// </summary>
	// Token: 0x02000EE5 RID: 3813
	public abstract class PdfImage : PdfShapeWidget, sprℓ
	{
		/// <summary>
		/// Gets the height of the image in pixels.
		/// </summary>
		/// <value>The height.</value>
		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06007018 RID: 28696 RVA: 0x005AFD9C File Offset: 0x005AED9C
		public int Height
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.InternalImage.Height;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06007019 RID: 28697 RVA: 0x005AFDE4 File Offset: 0x005AEDE4
		// (set) Token: 0x0600701A RID: 28698 RVA: 0x005AFE28 File Offset: 0x005AEE28
		internal PdfCanvas Canvas
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜄ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets the width of the image in pixels.
		/// </summary>
		/// <value>The width.</value>
		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x0600701B RID: 28699 RVA: 0x005AFE6C File Offset: 0x005AEE6C
		public int Width
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.InternalImage.Width;
			}
		}

		/// <summary>
		/// Gets the horizontal resolution, in pixels per inch, of this Image. 
		/// </summary>
		/// <value>The horizontal resolution.</value>
		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x0600701C RID: 28700 RVA: 0x005AFEB4 File Offset: 0x005AEEB4
		public float HorizontalResolution
		{
			get
			{
				int num = 4;
				float num2;
				for (;;)
				{
					float horizontalResolution;
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 1:
						if (num2 <= 0f)
						{
							num = 6;
							continue;
						}
						return num2;
					case 2:
						IL_00BD:
						horizontalResolution = this.InternalImage.HorizontalResolution;
						goto IL_006D;
					case 3:
						horizontalResolution = this.ᜂ;
						goto IL_006D;
					case 5:
						return num2;
					case 6:
						num2 = PdfUnitConvertor.ᜀ;
						num = 5;
						continue;
					}
					if (this.ᜂ != 0f)
					{
						num = 0;
						continue;
					}
					num = 2;
					continue;
					IL_006D:
					num2 = horizontalResolution;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BD;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 1;
						break;
					}
				}
				return num2;
			}
		}

		/// <summary>
		/// Gets the vertical resolution, in pixels per inch, of this Image. 
		/// </summary>
		/// <value>The vertical resolution.</value>
		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x0600701D RID: 28701 RVA: 0x005AFF8C File Offset: 0x005AEF8C
		public float VerticalResolution
		{
			get
			{
				int num = 2;
				float num2;
				for (;;)
				{
					float verticalResolution;
					switch (num)
					{
					case 0:
						IL_00BD:
						verticalResolution = this.InternalImage.VerticalResolution;
						goto IL_0075;
					case 1:
						verticalResolution = this.ᜃ;
						goto IL_0075;
					case 3:
						if (num2 <= 0f)
						{
							num = 6;
							continue;
						}
						return num2;
					case 4:
						if (true)
						{
						}
						num = 1;
						continue;
					case 5:
						return num2;
					case 6:
						num2 = PdfUnitConvertor.ᜁ;
						num = 5;
						continue;
					}
					if (this.ᜃ != 0f)
					{
						num = 4;
						continue;
					}
					num = 0;
					continue;
					IL_0075:
					num2 = verticalResolution;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BD;
					default:
						if (false)
						{
						}
						num = 3;
						break;
					}
				}
				return num2;
			}
		}

		/// <summary>
		/// Returns the size of the image in points.
		/// </summary>
		/// <remarks>This property uses HorizontalResolution and VerticalResolution for calculating the size in points.</remarks>
		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x0600701E RID: 28702 RVA: 0x005B0064 File Offset: 0x005AF064
		public virtual SizeF PhysicalDimension
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ = this.GetPointSize((float)this.Width, (float)this.Height, this.HorizontalResolution, this.VerticalResolution);
						goto IL_008C;
					case 1:
						goto IL_0094;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_008C:
						num = 1;
						break;
					default:
						if (false)
						{
						}
						if (!(this.ᜁ == SizeF.Empty))
						{
							goto IL_0096;
						}
						num = 0;
						break;
					}
				}
				IL_0094:
				IL_0096:
				return this.ᜁ;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x0600701F RID: 28703
		internal abstract Image InternalImage { get; }

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06007020 RID: 28704 RVA: 0x005B0110 File Offset: 0x005AF110
		// (set) Token: 0x06007021 RID: 28705 RVA: 0x005B0194 File Offset: 0x005AF194
		internal sprᩏ Stream
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006F;
					case 1:
						this.ᜀ = new sprᩏ();
						goto IL_0067;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0067:
						num = 0;
						break;
					default:
						if (false)
						{
						}
						if (this.ᜀ != null)
						{
							goto IL_0071;
						}
						if (true)
						{
						}
						num = 1;
						break;
					}
				}
				IL_006F:
				IL_0071:
				return this.ᜀ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Creates PdfImage from a file.
		/// </summary>
		/// <param name="path">Path to a file.</param>
		/// <returns>Returns a created PdfImage object.</returns>
		// Token: 0x06007022 RID: 28706 RVA: 0x005B01D8 File Offset: 0x005AF1D8
		public static PdfImage FromFile(string path)
		{
			int num = 18;
			if (path == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\ue08f\uf391\ue093ﺕ", num));
				}
			}
			Image image = Image.FromFile(spr\u1A63.ᜀ(path));
			return PdfImage.FromImage(image);
		}

		/// <summary>
		/// Creates PdfImage from stream.
		/// </summary>
		/// <param name="stream">The stream.</param>
		/// <returns>Returns a created PdfImage object.</returns>
		// Token: 0x06007023 RID: 28707 RVA: 0x005B024C File Offset: 0x005AF24C
		public static PdfImage FromStream(Stream stream)
		{
			int num = 6;
			if (true)
			{
			}
			if (stream == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\uf783\uf285慎\uef89\ued8b\ue38d", num));
				}
			}
			Image image = Image.FromStream(PdfImage.ᜀ(stream));
			return PdfImage.FromImage(image);
		}

		/// <summary>
		/// Converts a  object into a PDF image.
		/// </summary>
		/// <param name="image">The image.</param>
		/// <returns>Returns a created PdfImage object.</returns>
		// Token: 0x06007024 RID: 28708 RVA: 0x005B02C0 File Offset: 0x005AF2C0
		public static PdfImage FromImage(Image image)
		{
			int num = 5;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					PdfImage pdfImage;
					return pdfImage;
				}
				case 1:
				{
					if (image is Metafile)
					{
						goto IL_008A;
					}
					PdfImage pdfImage = new PdfBitmap(image);
					num2 = 2;
					continue;
				}
				case 2:
				{
					PdfImage pdfImage;
					return pdfImage;
				}
				case 4:
					goto IL_0060;
				case 5:
				{
					PdfImage pdfImage = new PdfMetafile(image as Metafile);
					num2 = 0;
					continue;
				}
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_008A:
					num2 = 5;
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					if (image == null)
					{
						num2 = 4;
					}
					else
					{
						PdfImage pdfImage = null;
						num2 = 1;
					}
					break;
				}
			}
			IL_0060:
			throw new ArgumentNullException(PdfNamedAction.b("\uea82\ue884\ue686\uee88\uee8a", num));
		}

		/// <summary>
		/// Creates a new image instance from RTF text.
		/// </summary>
		/// <param name="rtf">RTF text data.</param>
		/// <param name="width">Width of the image in points.</param>
		/// <param name="type">Type of the image that should be created.</param>
		/// <param name="format">The text string format.</param>
		/// <returns>PdfImage containing RTF text.</returns>
		// Token: 0x06007025 RID: 28709 RVA: 0x005B0394 File Offset: 0x005AF394
		public static PdfImage FromRtf(string rtf, float width, PdfImageType type, PdfStringFormat format)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PdfImage.FromRtf(rtf, width, 0f, type, format);
		}

		/// <summary>
		/// Creates a new image instance from RTF text.
		/// </summary>
		/// <param name="rtf">RTF text data.</param>
		/// <param name="width">Width of the image in points.</param>
		/// <param name="type">Type of the image that should be created.</param>
		/// <returns>PdfImage containing RTF text.</returns>
		// Token: 0x06007026 RID: 28710 RVA: 0x005B03E0 File Offset: 0x005AF3E0
		public static PdfImage FromRtf(string rtf, float width, PdfImageType type)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PdfImage.FromRtf(rtf, width, 0f, type, null);
		}

		/// <summary>
		/// Creates a new image instance from RTF text.
		/// </summary>
		/// <param name="rtf">RTF text data.</param>
		/// <param name="width">Width of the image in points.</param>
		/// <param name="height">Height of the image in points.</param>
		/// <param name="type">Type of the image that should be created.</param>
		/// <returns>PdfImage containing RTF text.</returns>
		// Token: 0x06007027 RID: 28711 RVA: 0x005B042C File Offset: 0x005AF42C
		public static PdfImage FromRtf(string rtf, float width, float height, PdfImageType type)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PdfImage.FromRtf(rtf, width, height, type, null);
		}

		/// <summary>
		/// Creates a new image instance from RTF text.
		/// </summary>
		/// <param name="rtf">RTF text data.</param>
		/// <param name="width">Width of the image in points.</param>
		/// <param name="height">Height of the image in points.</param>
		/// <param name="type">Type of the image that should be created.</param>
		/// <param name="format">The text string format.</param>
		/// <returns>PdfImage containing RTF text.</returns>
		// Token: 0x06007028 RID: 28712 RVA: 0x005B0474 File Offset: 0x005AF474
		public static PdfImage FromRtf(string rtf, float width, float height, PdfImageType type, PdfStringFormat format)
		{
			int num = 4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num2 = 3;
				Image image;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0058;
					case 1:
						goto IL_00AB;
					case 2:
						if (image == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00C1;
					}
					if (rtf == null)
					{
						num2 = 0;
					}
					else
					{
						SizeF pixelSize = PdfImage.GetPixelSize(width, height);
						image = sprᦢ.ᜀ(rtf, pixelSize.Width, pixelSize.Height, type, format);
						num2 = 2;
					}
				}
				IL_0058:
				throw new ArgumentNullException(PdfNamedAction.b("\uf081\uf083\ue085", num));
				IL_00C1:
				PdfImage pdfImage = PdfImage.FromImage(image);
				pdfImage.SetResolution(PdfUnitConvertor.ᜀ, PdfUnitConvertor.ᜁ);
				return pdfImage;
			}
			}
			IL_00AB:
			throw new PdfException(PdfNamedAction.b("솁\ueb83\ue885ﺇ\uef89ﺋ揄낏\ue091\ue093\uf095뢗\uee99\uf39b뺝즟쾡얣솥춧誩쪫쾭\ud9af\udeb1톳튵隷", num));
		}

		/// <summary>
		/// Gets the wrapped element.
		/// </summary>
		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06007029 RID: 28713 RVA: 0x005B055C File Offset: 0x005AF55C
		spr\u23E2 sprℓ.Element
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜀ;
			}
		}

		// Token: 0x0600702A RID: 28714 RVA: 0x005B05A0 File Offset: 0x005AF5A0
		internal static Stream ᜀ(Stream A_0)
		{
			int num = 9;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0058;
					case 2:
						goto IL_0096;
					case 3:
						if (A_0.Length <= 0L)
						{
							num2 = 2;
							continue;
						}
						return A_0;
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 0;
					}
					else
					{
						num2 = 3;
					}
				}
				IL_0058:
				throw new ArgumentNullException(PdfNamedAction.b("\uf486ﶈ力\ue88c\uee8eﲐ", num));
			}
			}
			IL_0096:
			throw new ArgumentException(PdfNamedAction.b("펆\ue188\uee8a권ﲎ\ue590\ue192\uf094\uf696\uf498뮚ﺜﺞ쾠莢쮤좦\udda8讪쾬쪮醰횲\ud8b4잶춸슺", num), PdfNamedAction.b("\uf486ﶈ力\ue88c\uee8eﲐ", num));
		}

		// Token: 0x0600702B RID: 28715 RVA: 0x005B0664 File Offset: 0x005AF664
		protected static SizeF GetPixelSize(float width, float height)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			float num = PdfUnitConvertor.ᜀ;
			float num2 = PdfUnitConvertor.ᜁ;
			PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor(num);
			float num3 = pdfUnitConvertor.ConvertToPixels(width, PdfGraphicsUnit.Point);
			pdfUnitConvertor = new PdfUnitConvertor(num2);
			float num4 = pdfUnitConvertor.ConvertToPixels(height, PdfGraphicsUnit.Point);
			SizeF sizeF = new SizeF(num3, num4);
			return sizeF;
		}

		// Token: 0x0600702C RID: 28716
		internal abstract void Save();

		// Token: 0x0600702D RID: 28717
		internal abstract void Save(int compressionQuality);

		// Token: 0x0600702E RID: 28718 RVA: 0x005B06D8 File Offset: 0x005AF6D8
		internal void ᜀ(spr\u23E2 A_0)
		{
			int num = 13;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (!(A_0 is sprᩏ))
						{
							num2 = 3;
							continue;
						}
						goto IL_00B4;
					case 2:
						goto IL_0058;
					case 3:
						goto IL_0094;
					}
					if (A_0 == null)
					{
						num2 = 2;
					}
					else
					{
						num2 = 1;
					}
				}
				IL_0058:
				throw new ArgumentNullException(PdfNamedAction.b("\ue88a\ue28c\ue18e\ue590\uf692ﮔ\ue396", num));
				IL_00B4:
				this.ᜀ = A_0 as sprᩏ;
				return;
			}
			}
			IL_0094:
			throw new ArgumentException(PdfNamedAction.b("\udf8a\ue58c\uea8e놐\uf092杖練\ued98ﺚ\uf39c\ueb9e膠쪢횤螦잨쒪\ud9ac辮킰鎲운쎶쮸\udeba\udcbc튾\uefc0", num), PdfNamedAction.b("\ue88a\ue28c\ue18e\ue590\uf692ﮔ\ue396", num));
		}

		// Token: 0x0600702F RID: 28719 RVA: 0x005B07A8 File Offset: 0x005AF7A8
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 6;
			if (graphics == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\ue383\uf485\ue987憎\ue48b\ue78d\uf38f\ue191", num));
				}
			}
			graphics.DrawImage(this, PointF.Empty);
		}

		// Token: 0x06007030 RID: 28720 RVA: 0x005B0814 File Offset: 0x005AF814
		protected override RectangleF GetBoundsInternal()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return new RectangleF(PointF.Empty, this.PhysicalDimension);
		}

		// Token: 0x06007031 RID: 28721 RVA: 0x005B0860 File Offset: 0x005AF860
		protected internal SizeF GetPointSize(float width, float height)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			float num = PdfUnitConvertor.ᜀ;
			float num2 = PdfUnitConvertor.ᜁ;
			return this.GetPointSize(width, height, num, num2);
		}

		// Token: 0x06007032 RID: 28722 RVA: 0x005B08B4 File Offset: 0x005AF8B4
		protected internal SizeF GetPointSize(float width, float height, float horizontalResolution, float verticalResolution)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor(horizontalResolution);
			PdfUnitConvertor pdfUnitConvertor2 = new PdfUnitConvertor(verticalResolution);
			float num = pdfUnitConvertor.ConvertUnits(width, PdfGraphicsUnit.Pixel, PdfGraphicsUnit.Point);
			float num2 = pdfUnitConvertor2.ConvertUnits(height, PdfGraphicsUnit.Pixel, PdfGraphicsUnit.Point);
			SizeF sizeF = new SizeF(num, num2);
			return sizeF;
		}

		// Token: 0x06007033 RID: 28723 RVA: 0x005B0920 File Offset: 0x005AF920
		protected void SetResolution(float horizontalResolution, float verticalResolution)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜂ = horizontalResolution;
			this.ᜃ = verticalResolution;
		}

		// Token: 0x04005D33 RID: 23859
		private new sprᩏ ᜀ;

		// Token: 0x04005D34 RID: 23860
		private long[] \u25D8\u009A\u00A5\u008B;

		// Token: 0x04005D35 RID: 23861
		private SizeF ᜁ;

		// Token: 0x04005D36 RID: 23862
		private float ᜂ;

		// Token: 0x04005D37 RID: 23863
		private byte[] \u2460\u0088\u008E\u00A8;

		// Token: 0x04005D38 RID: 23864
		private byte[] \u2460\u009A\u0095\u00A5;

		// Token: 0x04005D39 RID: 23865
		private float[] \u2593\u00A0\u009Eª;

		// Token: 0x04005D3A RID: 23866
		private float ᜃ;

		// Token: 0x04005D3B RID: 23867
		private int \u2609\u0090\u0081\u0086;

		// Token: 0x04005D3C RID: 23868
		private float \u25D9\u0095\u0088\u00AE;

		// Token: 0x04005D3D RID: 23869
		private PdfCanvas ᜄ;
	}
}
