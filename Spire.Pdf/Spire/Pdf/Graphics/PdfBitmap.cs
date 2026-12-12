using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the bitmap images.
	/// </summary>
	// Token: 0x02000F06 RID: 3846
	public class PdfBitmap : PdfImage, IDisposable
	{
		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x060071BE RID: 29118 RVA: 0x005C402C File Offset: 0x005C302C
		// (set) Token: 0x060071BF RID: 29119 RVA: 0x005C4070 File Offset: 0x005C3070
		internal int Check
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
				return this.ᜎ;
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
				this.ᜎ = value;
			}
		}

		/// <summary>
		/// Gets or sets the active frame of the bitmap.
		/// </summary>
		/// <value>The active frame index.</value>
		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x060071C0 RID: 29120 RVA: 0x005C40B4 File Offset: 0x005C30B4
		// (set) Token: 0x060071C1 RID: 29121 RVA: 0x005C40F8 File Offset: 0x005C30F8
		public int ActiveFrame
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
				return this.ᜅ;
			}
			set
			{
				int num = 9;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0092;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
						if (value >= this.FrameCount)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						goto IL_0094;
					case 3:
						num2 = 2;
						continue;
					}
					if (value < 0)
					{
						break;
					}
					num2 = 3;
				}
				IL_005D:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("욆\uea88ﾊ\ue48c年\uf490햒\ue794\uf696\uf498ﺚ", num));
				IL_0092:
				goto IL_005D;
				IL_0094:
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Gets the number of frames in the bitmap.
		/// </summary>
		/// <value>The frame count.</value>
		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x060071C2 RID: 29122 RVA: 0x005C41A0 File Offset: 0x005C31A0
		public int FrameCount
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
				return this.ᜄ.GetFrameCount(this.ᜆ);
			}
		}

		/// <summary>
		/// Gets or sets the mask of bitmap.
		/// </summary>
		/// <value>New PdfMask.</value>
		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x060071C3 RID: 29123 RVA: 0x005C41EC File Offset: 0x005C31EC
		// (set) Token: 0x060071C4 RID: 29124 RVA: 0x005C4230 File Offset: 0x005C3230
		public PdfMask Mask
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
				return this.ᜇ;
			}
			set
			{
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A3;
					case 1:
					{
						Image image;
						if (this.ᜄ.Size != image.Size)
						{
							num2 = 0;
							continue;
						}
						goto IL_00E8;
					}
					case 2:
					{
						if (true)
						{
						}
						PdfImageMask pdfImageMask = value as PdfImageMask;
						num2 = 5;
						continue;
					}
					case 3:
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
							break;
						}
						PdfImageMask pdfImageMask;
						Image image = pdfImageMask.Mask.ᜄ;
						num2 = 1;
						continue;
					}
					case 5:
					{
						PdfImageMask pdfImageMask;
						if (pdfImageMask.SoftMask)
						{
							num2 = 3;
							continue;
						}
						goto IL_00E8;
					}
					}
					if (!(value is PdfImageMask))
					{
						goto IL_00E8;
					}
					num2 = 2;
				}
				IL_00A3:
				throw new ArgumentException(PdfNamedAction.b("\u2d7d\uef7f\ue481\uf083ꚅ\ue587\ueb89ﾋ\ue58d낏ﾑ\ue193\ue595\uec97몙ﺛﮝ肟횡첣쎥袧\ud9a9춫쎭햯銱잳\udfb5슷\udfb9鲻\udfbd뎿\ue2c1ꃃ듅꧇뷉ꗋꃍ럏\uf2d1뷓믕맗뷙맛\uf0dd", num));
				IL_00E8:
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Gets or sets the quality.
		/// </summary>
		/// <remarks>When the image is stored into PDF not as a mask,
		/// you may reduce its quality, which saves the disk space.</remarks>
		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x060071C5 RID: 29125 RVA: 0x005C432C File Offset: 0x005C332C
		// (set) Token: 0x060071C6 RID: 29126 RVA: 0x005C4370 File Offset: 0x005C3370
		public long Quality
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
				return this.ᜍ;
			}
			set
			{
				int num = 9;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (value < 0L)
						{
							num2 = 2;
							continue;
						}
						goto IL_00A6;
					case 1:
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
							break;
						}
						break;
					case 2:
						goto IL_00A4;
					case 3:
						num2 = 0;
						continue;
					}
					if (value > 100L)
					{
						break;
					}
					num2 = 3;
				}
				IL_0067:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("횆ﲈ\uea8a\ue18c\ue68e\ue590\uea92", num), value, PdfNamedAction.b("펆\ue188\uee8a권\ude8e\ue490\uf292璉ﺖ\ued98\ue29a붜\uec9e즠첢키쮦춨讪쾬쪮醰\udab2\udbb4鞶춸펺\ud8bc龾돀ꋂꯄꃆ곈\uebcaꯌ뷎뻐뻒\uf5d4\ue6d6\ue9d8\uebda\ufddcꯞ軠쏢헤짦", num));
				IL_00A4:
				goto IL_0067;
				IL_00A6:
				this.ᜍ = value;
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x060071C7 RID: 29127 RVA: 0x005C442C File Offset: 0x005C342C
		internal override Image InternalImage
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
				return this.ᜄ;
			}
		}

		/// <summary>
		/// Creates new PdfBitmap instance.
		/// </summary>
		/// <param name="image">The image.</param>
		// Token: 0x060071C8 RID: 29128 RVA: 0x005C4470 File Offset: 0x005C3470
		public PdfBitmap(Image image)
		{
			int num = 4;
			this.ᜍ = 100L;
			base..ctor();
			if (image == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ueb81\ue983\ue785\uef87\uef89", num));
			}
			if (image is Metafile)
			{
				image = new Bitmap(image);
			}
			if (image.PixelFormat == (PixelFormat)8207)
			{
				this.ᜏ = new MemoryStream();
				image.Save(this.ᜏ, image.RawFormat);
				this.ᜏ.Position = 0L;
				this.ᜉ = PdfColorSpace.CMYK;
			}
			this.ᜄ = image;
			this.ᜈ = this.ᜀ(image.PixelFormat);
			Guid[] frameDimensionsList = this.ᜄ.FrameDimensionsList;
			this.ᜆ = new FrameDimension(frameDimensionsList[0]);
			int frameCount = this.FrameCount;
			this.ᜋ = new int[frameCount];
			for (int i = 0; i < frameCount; i++)
			{
				this.ᜋ[i] = -1;
			}
		}

		/// <summary>
		/// Creates new PdfBitmap instance.
		/// </summary>
		/// <param name="path">The image path.</param>
		// Token: 0x060071C9 RID: 29129 RVA: 0x005C4578 File Offset: 0x005C3578
		public PdfBitmap(string path)
			: this(new Bitmap(spr\u1A63.ᜀ(path)))
		{
		}

		/// <summary>
		/// Creates new PdfBitmap instance.
		/// </summary>
		/// <param name="stream">The stream.</param>
		// Token: 0x060071CA RID: 29130 RVA: 0x005C4598 File Offset: 0x005C3598
		public PdfBitmap(Stream stream)
			: this(Image.FromStream(PdfImage.ᜀ(stream)))
		{
		}

		/// <summary>
		/// Releases unmanaged resources and performs other cleanup operations before the
		///  is reclaimed by garbage collection.
		/// </summary>
		// Token: 0x060071CB RID: 29131 RVA: 0x005C45B8 File Offset: 0x005C35B8
		~PdfBitmap()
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
			this.ᜀ(false);
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing,
		/// releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x060071CC RID: 29132 RVA: 0x005C4614 File Offset: 0x005C3614
		public void Dispose()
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
			this.ᜀ(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060071CD RID: 29133 RVA: 0x005C465C File Offset: 0x005C365C
		private void ᜀ(bool A_0)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.InternalImage.Dispose();
					num = 4;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0068;
					}
					if (false)
					{
					}
					break;
				case 3:
					num = 5;
					continue;
				case 4:
					goto IL_0068;
				case 5:
					if (A_0)
					{
						num = 1;
						continue;
					}
					goto IL_0068;
				}
				if (true)
				{
				}
				if (!this.ᜌ)
				{
					num = 3;
					continue;
				}
				break;
				IL_0068:
				this.ᜄ = null;
				this.ᜌ = true;
				num = 0;
			}
		}

		// Token: 0x060071CE RID: 29134 RVA: 0x005C4714 File Offset: 0x005C3714
		internal override void Save()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (true)
					{
					}
					base.ᜀ(new sprᩏ());
					this.ᜂ();
					this.ᜄ();
					this.ᜁ();
					this.ᜃ();
					this.ᜀ();
					num = 2;
					continue;
				case 2:
					goto IL_0079;
				}
				IL_001C:
				if (!this.ᜀ(this.ActiveFrame))
				{
					num = 1;
					continue;
				}
				IL_0079:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_001C;
				default:
					goto IL_008F;
				}
			}
			IL_008F:
			if (false)
			{
			}
		}

		// Token: 0x060071CF RID: 29135 RVA: 0x005C47B8 File Offset: 0x005C37B8
		internal override void Save(int compressionQuality)
		{
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜍ = (long)compressionQuality;
					base.ᜀ(new sprᩏ());
					this.ᜂ();
					this.ᜄ();
					this.ᜁ();
					this.ᜃ();
					this.ᜀ();
					num = 2;
					continue;
				case 2:
					goto IL_0081;
				}
				IL_0024:
				if (!this.ᜀ(this.ActiveFrame))
				{
					num = 0;
					continue;
				}
				IL_0081:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0024;
				default:
					goto IL_0097;
				}
			}
			IL_0097:
			if (false)
			{
			}
		}

		// Token: 0x060071D0 RID: 29136 RVA: 0x005C4864 File Offset: 0x005C3864
		private int ᜀ(PixelFormat A_0)
		{
			for (;;)
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0 != PixelFormat.Format16bppGrayScale)
						{
							num = 8;
							continue;
						}
						return 1;
					case 1:
						num = 23;
						continue;
					case 2:
						if (true)
						{
						}
						num = 32;
						continue;
					case 3:
						goto IL_0144;
					case 4:
						if (A_0 <= PixelFormat.Format16bppArgb1555)
						{
							num = 1;
							continue;
						}
						num = 12;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_018E;
						default:
							if (false)
							{
							}
							num = 15;
							continue;
						}
						break;
					case 6:
						if (A_0 != PixelFormat.Format16bppArgb1555)
						{
							num = 27;
							continue;
						}
						return 8;
					case 7:
						if (A_0 != PixelFormat.Format32bppRgb)
						{
							num = 24;
							continue;
						}
						return 8;
					case 8:
						num = 31;
						continue;
					case 9:
						num = 10;
						continue;
					case 10:
						switch (A_0)
						{
						case PixelFormat.Format16bppRgb555:
						case PixelFormat.Format16bppRgb565:
							return 8;
						default:
							num = 20;
							continue;
						}
						break;
					case 11:
						num = 21;
						continue;
					case 12:
						if (A_0 <= PixelFormat.Format48bppRgb)
						{
							goto IL_018E;
						}
						num = 14;
						continue;
					case 13:
						num = 0;
						continue;
					case 14:
						if (A_0 != PixelFormat.Format64bppPArgb)
						{
							num = 25;
							continue;
						}
						return 16;
					case 15:
						if (A_0 != PixelFormat.Format8bppIndexed)
						{
							num = 26;
							continue;
						}
						return 8;
					case 16:
						if (A_0 != PixelFormat.Format24bppRgb)
						{
							num = 22;
							continue;
						}
						return 8;
					case 17:
						if (A_0 != PixelFormat.Format32bppArgb)
						{
							num = 2;
							continue;
						}
						return 8;
					case 18:
						num = 29;
						continue;
					case 19:
						if (A_0 != PixelFormat.Format1bppIndexed)
						{
							num = 5;
							continue;
						}
						return 1;
					case 20:
						num = 16;
						continue;
					case 21:
						goto IL_0171;
					case 22:
						num = 7;
						continue;
					case 23:
						if (A_0 <= PixelFormat.Format32bppRgb)
						{
							num = 9;
							continue;
						}
						num = 19;
						continue;
					case 24:
						num = 28;
						continue;
					case 25:
						num = 17;
						continue;
					case 26:
						num = 6;
						continue;
					case 27:
						num = 30;
						continue;
					case 28:
						goto IL_01A9;
					case 29:
						if (A_0 != PixelFormat.Format32bppPArgb)
						{
							num = 13;
							continue;
						}
						return 8;
					case 30:
						return 8;
					case 31:
						if (A_0 != PixelFormat.Format48bppRgb)
						{
							num = 11;
							continue;
						}
						return 16;
					case 32:
						if (A_0 == PixelFormat.Format64bppArgb)
						{
							num = 3;
							continue;
						}
						return 8;
					}
					break;
					IL_018E:
					num = 18;
				}
			}
			IL_0144:
			return 16;
			IL_0171:
			return 8;
			IL_01A9:
			return 8;
		}

		// Token: 0x060071D1 RID: 29137 RVA: 0x005C4B90 File Offset: 0x005C3B90
		private ImageCodecInfo ᜀ(string A_0)
		{
			ImageCodecInfo[] imageEncoders;
			int num;
			for (;;)
			{
				imageEncoders = ImageCodecInfo.GetImageEncoders();
				num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (imageEncoders[num].MimeType == A_0)
						{
							num2 = 3;
							continue;
						}
						num++;
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0050;
						default:
							goto IL_00A7;
						}
						break;
					case 2:
						goto IL_0050;
					case 3:
						goto IL_0076;
					case 4:
						if (num >= imageEncoders.Length)
						{
							num2 = 1;
							continue;
						}
						num2 = 0;
						continue;
					case 5:
						goto IL_0078;
					}
					break;
					IL_0078:
					num2 = 4;
					continue;
					IL_0050:
					goto IL_0078;
				}
			}
			IL_0076:
			return imageEncoders[num];
			IL_00A7:
			if (false)
			{
			}
			return null;
		}

		// Token: 0x060071D2 RID: 29138 RVA: 0x005C4C50 File Offset: 0x005C3C50
		private ImageCodecInfo ᜀ(Guid A_0)
		{
			ImageCodecInfo[] imageEncoders;
			int num;
			for (;;)
			{
				imageEncoders = ImageCodecInfo.GetImageEncoders();
				num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= imageEncoders.Length)
						{
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					case 1:
						goto IL_006E;
					case 2:
						goto IL_0048;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0048;
						default:
							goto IL_009F;
						}
						break;
					case 4:
						goto IL_0070;
					case 5:
						if (imageEncoders[num].FormatID == A_0)
						{
							num2 = 1;
							continue;
						}
						num++;
						num2 = 2;
						continue;
					}
					break;
					IL_0070:
					num2 = 0;
					continue;
					IL_0048:
					goto IL_0070;
				}
			}
			IL_006E:
			return imageEncoders[num];
			IL_009F:
			if (false)
			{
			}
			if (true)
			{
			}
			return null;
		}

		// Token: 0x060071D3 RID: 29139 RVA: 0x005C4D10 File Offset: 0x005C3D10
		private void ᜆ()
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					ImageCodecInfo imageCodecInfo = this.ᜀ(PdfNamedAction.b("\ue28a\ue08c\uee8e\uf690\uf692몔ﶖ\ue998ﺚ煮", num));
					EncoderParameters encoderParameters = new EncoderParameters(1);
					encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, this.ᜍ);
					MemoryStream memoryStream = base.Stream.ᜆ();
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00A0:
						if (this.ᜏ != null)
						{
							num2 = 3;
						}
						else
						{
							this.ᜄ.Save(memoryStream, imageCodecInfo, encoderParameters);
							this.ᜉ = this.ᜀ(memoryStream);
							num2 = 2;
						}
						break;
					default:
						if (false)
						{
						}
						num2 = 0;
						break;
					}
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_00A0;
						case 1:
							goto IL_0142;
						case 2:
							goto IL_00DD;
						case 3:
						{
							byte[] array = new byte[this.ᜏ.Length];
							this.ᜏ.Position = 0L;
							this.ᜏ.Read(array, 0, (int)this.ᜏ.Length - 1);
							base.Stream.ᜀ(new MemoryStream(array));
							this.ᜏ.Dispose();
							num2 = 1;
							continue;
						}
						}
						break;
					}
				}
				IL_00DD:
				IL_0142:
				this.ᜈ = 8;
				return;
			}
		}

		// Token: 0x060071D4 RID: 29140 RVA: 0x005C4E74 File Offset: 0x005C3E74
		private void ᜅ()
		{
			switch (0)
			{
			default:
			{
				Bitmap bitmap;
				BitmapData bitmapData;
				byte[] array;
				MemoryStream memoryStream;
				for (;;)
				{
					bitmap = this.ᜄ as Bitmap;
					int width = this.ᜄ.Width;
					int height = this.ᜄ.Height;
					bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, this.ᜄ.PixelFormat);
					int pixelFormatSize = Image.GetPixelFormatSize(bitmap.PixelFormat);
					int num = pixelFormatSize / 8;
					int num2 = num * width;
					int num3 = 30;
					for (;;)
					{
						int num7;
						int num8;
						IntPtr scan;
						byte[] array2;
						int stride;
						switch (num3)
						{
						case 0:
							num2 = num * width;
							num3 = 5;
							continue;
						case 1:
							if (width * pixelFormatSize % 8 != 0)
							{
								num3 = 29;
								continue;
							}
							goto IL_0307;
						case 2:
							goto IL_01ED;
						case 3:
						{
							int num4;
							int num5;
							if (num4 >= num5)
							{
								num3 = 7;
								continue;
							}
							int num6;
							byte[] buffer;
							array[num6 + 2] = buffer[num4];
							array[num6 + 1] = buffer[num4 + 1];
							array[num6] = buffer[num4 + 2];
							num6 += 3;
							num4 += 4;
							num3 = 21;
							continue;
						}
						case 4:
							goto IL_023E;
						case 5:
							goto IL_0307;
						case 6:
							num3 = 9;
							continue;
						case 7:
							goto IL_02B4;
						case 8:
							if (!this.ᜊ)
							{
								num3 = 23;
								continue;
							}
							goto IL_04C1;
						case 9:
							goto IL_019C;
						case 10:
							goto IL_0166;
						case 11:
							if (num7 >= num8)
							{
								num3 = 26;
								continue;
							}
							Marshal.Copy(scan, array2, 0, array2.Length);
							scan = new IntPtr(stride + scan.ToInt32());
							memoryStream.Write(array2, 0, array2.Length);
							num7++;
							num3 = 15;
							continue;
						case 12:
							num2 = width * pixelFormatSize / 8;
							num3 = 1;
							continue;
						case 13:
							num3 = 4;
							continue;
						case 14:
						{
							int num9;
							switch (num9)
							{
							case 0:
								this.ᜉ = PdfColorSpace.GrayScale;
								array = memoryStream.GetBuffer();
								num3 = 8;
								continue;
							case 1:
								this.ᜉ = PdfColorSpace.Indexed;
								array = memoryStream.GetBuffer();
								num3 = 20;
								continue;
							case 2:
								this.ᜉ = PdfColorSpace.RGB;
								array = memoryStream.GetBuffer();
								num3 = 2;
								continue;
							case 3:
							{
								this.ᜉ = PdfColorSpace.RGB;
								array = memoryStream.GetBuffer();
								int num10 = (int)memoryStream.Length;
								int num11 = 0;
								num3 = 17;
								continue;
							}
							case 4:
							{
								this.ᜉ = PdfColorSpace.RGB;
								array = new byte[width * height * 3];
								int num5 = width * height * 4;
								byte[] buffer = memoryStream.GetBuffer();
								int num4 = 0;
								int num6 = 0;
								num3 = 18;
								continue;
							}
							default:
								num3 = 13;
								continue;
							}
							break;
						}
						case 15:
							goto IL_02B9;
						case 16:
						{
							int num10;
							int num11;
							if (num11 >= num10)
							{
								num3 = 6;
								continue;
							}
							int num12 = num11 + 2;
							byte b = array[num12];
							array[num12] = array[num11];
							array[num11] = b;
							num11 += 3;
							num3 = 19;
							continue;
						}
						case 17:
							goto IL_03B3;
						case 18:
							goto IL_0293;
						case 19:
							goto IL_03B3;
						case 20:
							goto IL_0498;
						case 21:
							goto IL_0293;
						case 22:
							if (num == 1)
							{
								goto IL_017F;
							}
							goto IL_0307;
						case 23:
						{
							spr\u1CCD spr_u1CCD = new spr\u1CCD();
							array = spr_u1CCD.ᜁ(array, width, height);
							num3 = 10;
							continue;
						}
						case 24:
							goto IL_0307;
						case 25:
							num2 = bitmap.Width;
							num3 = 31;
							continue;
						case 26:
						{
							int num9 = num;
							num3 = 14;
							continue;
						}
						case 27:
							if (num == 0)
							{
								num3 = 12;
								continue;
							}
							num3 = 22;
							continue;
						case 28:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_017F;
							default:
								if (false)
								{
								}
								goto IL_02B9;
							}
							break;
						case 29:
							num2++;
							num3 = 24;
							continue;
						case 30:
							if (num == 3)
							{
								num3 = 0;
								continue;
							}
							num3 = 27;
							continue;
						case 31:
							goto IL_0307;
						}
						break;
						IL_017F:
						num3 = 25;
						continue;
						IL_0293:
						num3 = 3;
						continue;
						IL_02B9:
						num3 = 11;
						continue;
						IL_0307:
						array2 = new byte[num2];
						array = null;
						memoryStream = new MemoryStream();
						scan = bitmapData.Scan0;
						num8 = height;
						stride = bitmapData.Stride;
						num7 = 0;
						num3 = 28;
						continue;
						IL_03B3:
						num3 = 16;
					}
				}
				IL_0166:
				IL_019C:
				IL_01ED:
				IL_023E:
				IL_02B4:
				IL_0498:
				IL_04C1:
				MemoryStream memoryStream2 = base.Stream.ᜆ();
				memoryStream2.Write(array, 0, array.Length);
				bitmap.UnlockBits(bitmapData);
				memoryStream.Close();
				return;
			}
			}
		}

		// Token: 0x060071D5 RID: 29141 RVA: 0x005C536C File Offset: 0x005C436C
		private PdfColorSpace ᜀ(MemoryStream A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					int num2 = 2;
					byte[] buffer = A_0.GetBuffer();
					ushort num3 = BitConverter.ToUInt16(buffer, num);
					int num4 = 7;
					for (;;)
					{
						ushort num5;
						switch (num4)
						{
						case 0:
							if (num5 == 56063)
							{
								num4 = 4;
								continue;
							}
							num4 = 9;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0079;
							default:
								if (false)
								{
								}
								num4 = 6;
								continue;
							}
							break;
						case 2:
							goto IL_0079;
						case 3:
						{
							num += num2;
							ushort num6 = BitConverter.ToUInt16(buffer, num);
							num6 &= 61695;
							num4 = 10;
							continue;
						}
						case 4:
						{
							num += num2 + 2;
							byte b = buffer[num];
							num4 = 8;
							continue;
						}
						case 5:
							goto IL_00EC;
						case 6:
							if (true)
							{
							}
							goto IL_0079;
						case 7:
							if (num3 == 55551)
							{
								num4 = 3;
								continue;
							}
							goto IL_01B1;
						case 8:
						{
							byte b;
							switch (b)
							{
							case 1:
								return PdfColorSpace.GrayScale;
							case 2:
								goto IL_0079;
							case 3:
								return PdfColorSpace.RGB;
							case 4:
								return PdfColorSpace.CMYK;
							default:
								num4 = 1;
								continue;
							}
							break;
						}
						case 9:
							if (num5 == 55807)
							{
								num4 = 5;
								continue;
							}
							goto IL_0079;
						case 10:
						{
							ushort num6;
							if (num6 == 57599)
							{
								num4 = 2;
								continue;
							}
							goto IL_01B1;
						}
						}
						break;
						IL_0079:
						num += num2;
						int num7 = (int)BitConverter.ToUInt16(buffer, num);
						num7 = (num7 >> 8) | ((num7 << 8) & 65535);
						num += num7;
						num5 = BitConverter.ToUInt16(buffer, num);
						num4 = 0;
					}
				}
				return PdfColorSpace.RGB;
				IL_00EC:
				IL_01B1:
				return this.ᜉ;
			}
		}

		// Token: 0x060071D6 RID: 29142 RVA: 0x005C5530 File Offset: 0x005C4530
		private void ᜄ()
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2 = 5;
				PdfBitmap mask;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0120;
					case 1:
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0141;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 3:
					{
						if (this.ᜇ is PdfColorMask)
						{
							goto IL_0141;
						}
						PdfImageMask pdfImageMask = this.ᜇ as PdfImageMask;
						mask = pdfImageMask.Mask;
						mask.ᜊ = true;
						num2 = 4;
						continue;
					}
					case 4:
					{
						PdfImageMask pdfImageMask;
						if (pdfImageMask.SoftMask)
						{
							num2 = 0;
							continue;
						}
						mask.Save();
						mask.Stream.ᜀ(PdfNamedAction.b("좀\uee82\ue484\ue086\uec88욊\uec8cﲎ敖", num), new spr\u1DD5(true));
						base.Stream.ᜀ(PdfNamedAction.b("첀\ue282\uf684\uec86", num), new spr\u1736(mask));
						num2 = 1;
						continue;
					}
					case 6:
						goto IL_014D;
					}
					if (this.ᜇ != null)
					{
						num2 = 2;
						continue;
					}
					return;
					IL_0141:
					num2 = 6;
				}
				IL_0120:
				mask.Save();
				mask.Stream.ᜀ(PdfNamedAction.b("슀\uec82\ue984\ue886ﮈ\ud88aﶌ\uee8e\uf290\uf692", num), new spr\u2017(PdfNamedAction.b("얀\ue682\uf384\uee86\uea88\uee8a쪌ﶎ\uf090\uea92", num)));
				base.Stream.ᜀ(PdfNamedAction.b("튀캂\ue484\uf486\ue288", num), new spr\u1736(mask));
				return;
				IL_014D:
				spr\u2077 spr_u = new spr\u2077();
				PdfColorMask pdfColorMask = this.ᜇ as PdfColorMask;
				PdfRGBColor startColor = pdfColorMask.StartColor;
				PdfRGBColor endColor = pdfColorMask.EndColor;
				spr_u.ᜃ(new spr\u22BC((int)startColor.R));
				spr_u.ᜃ(new spr\u22BC((int)startColor.G));
				spr_u.ᜃ(new spr\u22BC((int)startColor.B));
				spr_u.ᜃ(new spr\u22BC((int)endColor.R));
				spr_u.ᜃ(new spr\u22BC((int)endColor.G));
				spr_u.ᜃ(new spr\u22BC((int)endColor.B));
				base.Stream.ᜀ(PdfNamedAction.b("첀\ue282\uf684\uec86", num), spr_u);
				return;
			}
			}
		}

		// Token: 0x060071D7 RID: 29143 RVA: 0x005C578C File Offset: 0x005C478C
		private void ᜃ()
		{
			int num = 16;
			sprᩏ sprᩏ;
			spr\u2017 spr_u;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
					for (;;)
					{
						sprᩏ = base.Stream;
						spr_u = sprᩏ.ᜅ(PdfNamedAction.b("획\udf8f\uf091ﺓ\uf395ﮗ\uee99", num));
						spr\u1C3E spr_u1C3E = sprᩏ;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (true)
								{
								}
								this.Check = 1;
								num2 = 1;
								continue;
							case 1:
								goto IL_00B5;
							case 2:
								if (!spr_u1C3E.ᜆ(PdfNamedAction.b("좍憐ﺑ\ue093\uf395\uea97", num)))
								{
									goto IL_00B7;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0009;
								default:
									if (false)
									{
									}
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
					break;
				}
			}
			IL_00B5:
			IL_00B7:
			sprᩏ.ᜀ(PdfNamedAction.b("\uda8d\ue98f\ue291\uf193", num), spr_u);
			spr\u2017 spr_u2 = sprᩏ.ᜅ(PdfNamedAction.b("잍ﶏ\uf391\uf393\uf395", num));
			sprᩏ.ᜀ(PdfNamedAction.b("\udd8d\ue58f\uf091\ue093\uef95\ue897ﾙ", num), spr_u2);
			sprᩏ.ᜀ(PdfNamedAction.b("\ud98d憐\uf691\ue093ﺕ", num), new spr\u22BC(this.ᜄ.Width));
			sprᩏ.ᜀ(PdfNamedAction.b("욍\uf58fﮑ\uf393ﺕ\uec97", num), new spr\u22BC(this.ᜄ.Height));
			sprᩏ.ᜀ(PdfNamedAction.b("첍憐\ue691\ue793욕ﶗ\ue899\udf9b\uf19d춟튡쮣좥춧쒩\ud8ab", num), new spr\u22BC(this.ᜈ));
		}

		// Token: 0x060071D8 RID: 29144 RVA: 0x005C58F8 File Offset: 0x005C48F8
		internal static Bitmap ᜁ(Image A_0)
		{
			switch (0)
			{
			default:
			{
				Bitmap bitmap;
				Bitmap bitmap2;
				BitmapData bitmapData;
				BitmapData bitmapData2;
				for (;;)
				{
					bitmap = A_0 as Bitmap;
					int width = A_0.Width;
					int height = A_0.Height;
					bitmap2 = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
					bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, A_0.PixelFormat);
					bitmapData2 = bitmap2.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, bitmap2.PixelFormat);
					IntPtr scan = bitmapData2.Scan0;
					IntPtr scan2 = bitmapData.Scan0;
					int num = 0;
					int stride = bitmapData2.Stride;
					int stride2 = bitmapData.Stride;
					int num2 = stride - bitmap2.Width;
					int num3 = 0;
					int num4 = 0;
					int num5 = 4;
					for (;;)
					{
						byte b;
						int num6;
						switch (num5)
						{
						case 0:
							num5 = 6;
							continue;
						case 1:
							goto IL_00FF;
						case 2:
							Marshal.WriteByte(scan, num, b);
							num5 = 3;
							continue;
						case 3:
							if (true)
							{
							}
							goto IL_01EE;
						case 4:
							goto IL_01C5;
						case 5:
							goto IL_01C5;
						case 6:
							if (stride == width)
							{
								goto IL_0153;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_013B;
							default:
								if (false)
								{
								}
								num5 = 7;
								continue;
							}
							break;
						case 7:
							num += num2;
							num5 = 10;
							continue;
						case 8:
							goto IL_013B;
						case 9:
						{
							if (num3 >= height)
							{
								num5 = 13;
								continue;
							}
							num6 = 0;
							int num7 = width * 4;
							num5 = 1;
							continue;
						}
						case 10:
							goto IL_0153;
						case 11:
							goto IL_00FF;
						case 12:
						{
							int num7;
							if (num6 >= num7)
							{
								num5 = 0;
								continue;
							}
							b = Marshal.ReadByte(scan2, num4 + num6 + 3);
							num5 = 8;
							continue;
						}
						case 13:
							goto IL_01E2;
						}
						break;
						IL_00FF:
						num5 = 12;
						continue;
						IL_013B:
						if (b != 0)
						{
							num5 = 2;
							continue;
						}
						goto IL_01EE;
						IL_0153:
						num3++;
						num4 += stride2;
						num5 = 5;
						continue;
						IL_01C5:
						num5 = 9;
						continue;
						IL_01EE:
						num++;
						num6 += 4;
						num5 = 11;
					}
				}
				IL_01E2:
				bitmap2.UnlockBits(bitmapData2);
				bitmap.UnlockBits(bitmapData);
				return bitmap2;
			}
			}
		}

		// Token: 0x060071D9 RID: 29145 RVA: 0x005C5B44 File Offset: 0x005C4B44
		internal static Image ᜀ(Image A_0)
		{
			switch (0)
			{
			default:
			{
				Bitmap bitmap2;
				BitmapData bitmapData;
				for (;;)
				{
					Bitmap bitmap = A_0 as Bitmap;
					int width = A_0.Width;
					int height = A_0.Height;
					bitmap2 = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
					bitmapData = bitmap2.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, bitmap2.PixelFormat);
					IntPtr scan = bitmapData.Scan0;
					int num = 0;
					int stride = bitmapData.Stride;
					int num2 = stride - bitmap2.Width;
					int num3 = 0;
					int num4 = 12;
					for (;;)
					{
						byte a;
						int num5;
						switch (num4)
						{
						case 0:
							Marshal.WriteByte(scan, num, a);
							num4 = 7;
							continue;
						case 1:
							num += num2;
							num4 = 10;
							continue;
						case 2:
							goto IL_0194;
						case 3:
						{
							if (num3 >= height)
							{
								num4 = 8;
								continue;
							}
							num5 = 0;
							int num6 = width;
							num4 = 13;
							continue;
						}
						case 4:
							goto IL_00D2;
						case 5:
							if (stride == width)
							{
								goto IL_012B;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0113;
							default:
								if (false)
								{
								}
								num4 = 1;
								continue;
							}
							break;
						case 6:
							num4 = 5;
							continue;
						case 7:
							goto IL_01BD;
						case 8:
							goto IL_01B1;
						case 9:
						{
							int num6;
							if (num5 >= num6)
							{
								num4 = 6;
								continue;
							}
							a = bitmap.GetPixel(num5, num3).A;
							num4 = 11;
							continue;
						}
						case 10:
							goto IL_012B;
						case 11:
							goto IL_0113;
						case 12:
							goto IL_0194;
						case 13:
							goto IL_00D2;
						}
						break;
						IL_00D2:
						num4 = 9;
						continue;
						IL_0113:
						if (a != 0)
						{
							num4 = 0;
							continue;
						}
						goto IL_01BD;
						IL_012B:
						num3++;
						num4 = 2;
						continue;
						IL_0194:
						num4 = 3;
						continue;
						IL_01BD:
						num++;
						num5++;
						if (true)
						{
						}
						num4 = 4;
					}
				}
				IL_01B1:
				bitmap2.UnlockBits(bitmapData);
				return bitmap2;
			}
			}
		}

		// Token: 0x060071DA RID: 29146 RVA: 0x005C5D58 File Offset: 0x005C4D58
		private void ᜂ()
		{
			int num = 4;
			for (;;)
			{
				spr\u2077 spr_u = new spr\u2077();
				ImageFormat rawFormat = this.ᜄ.RawFormat;
				int num2 = 12;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (Image.IsAlphaPixelFormat(this.ᜄ.PixelFormat))
						{
							num2 = 7;
							continue;
						}
						goto IL_01FB;
					case 1:
						this.Mask = new PdfImageMask(new PdfBitmap(PdfBitmap.ᜁ(this.ᜄ)));
						num2 = 6;
						continue;
					case 2:
						if (Image.IsAlphaPixelFormat(this.ᜄ.PixelFormat))
						{
							num2 = 1;
							continue;
						}
						goto IL_00BE;
					case 3:
						goto IL_01FB;
					case 4:
						this.ᜀ(spr_u);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0281;
						default:
							if (false)
							{
							}
							num2 = 13;
							continue;
						}
						break;
					case 5:
						goto IL_019D;
					case 6:
						goto IL_00BE;
					case 7:
						this.Mask = new PdfImageMask(new PdfBitmap(PdfBitmap.ᜁ(this.ᜄ)));
						num2 = 3;
						continue;
					case 8:
						goto IL_0281;
					case 9:
						base.Stream.ᜀ(PdfNamedAction.b("쒁\ued83\uea85ﲇ\uef89ﺋ", num), spr_u);
						num2 = 15;
						continue;
					case 10:
						if (rawFormat.Equals(ImageFormat.MemoryBmp))
						{
							num2 = 24;
							continue;
						}
						this.ᜀ(spr_u);
						num2 = 5;
						continue;
					case 11:
						goto IL_019D;
					case 12:
						if (rawFormat.Equals(ImageFormat.Jpeg))
						{
							num2 = 8;
							continue;
						}
						if (true)
						{
						}
						num2 = 25;
						continue;
					case 13:
						goto IL_019D;
					case 14:
						goto IL_019D;
					case 15:
						return;
					case 16:
						if (rawFormat.Equals(ImageFormat.Bmp))
						{
							num2 = 4;
							continue;
						}
						num2 = 20;
						continue;
					case 17:
						goto IL_019D;
					case 18:
						num2 = 0;
						continue;
					case 19:
						if (rawFormat.Equals(ImageFormat.Tiff))
						{
							num2 = 22;
							continue;
						}
						num2 = 16;
						continue;
					case 20:
						if (rawFormat.Equals(ImageFormat.Gif))
						{
							num2 = 27;
							continue;
						}
						num2 = 10;
						continue;
					case 21:
						if (spr_u.ᜈ() > 0)
						{
							num2 = 9;
							continue;
						}
						return;
					case 22:
						this.ᜄ.SelectActiveFrame(this.ᜆ, this.ᜅ);
						this.ᜅ();
						num2 = 26;
						continue;
					case 23:
						goto IL_019D;
					case 24:
						this.ᜀ(spr_u);
						num2 = 14;
						continue;
					case 25:
						if (rawFormat.Equals(ImageFormat.Png))
						{
							num2 = 18;
							continue;
						}
						num2 = 19;
						continue;
					case 26:
						goto IL_019D;
					case 27:
						this.ᜄ.SelectActiveFrame(this.ᜆ, this.ᜅ);
						num2 = 2;
						continue;
					}
					break;
					IL_00BE:
					this.ᜀ(spr_u);
					num2 = 23;
					continue;
					IL_019D:
					num2 = 21;
					continue;
					IL_01FB:
					this.ᜀ(spr_u);
					num2 = 11;
					continue;
					IL_0281:
					this.ᜀ(spr_u);
					num2 = 17;
				}
			}
		}

		// Token: 0x060071DB RID: 29147 RVA: 0x005C60F4 File Offset: 0x005C50F4
		private void ᜀ(spr\u2077 A_0)
		{
			int num = 10;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (!this.ᜊ)
				{
					this.ᜆ();
					A_0.ᜃ(new spr\u2017(PdfNamedAction.b("첇즉\ud88b쪍\uf58f\uf191ﮓ\uf295ﶗ", num)));
					return;
				}
				break;
			}
			if (true)
			{
			}
			this.ᜅ();
		}

		// Token: 0x060071DC RID: 29148 RVA: 0x005C6168 File Offset: 0x005C5168
		private void ᜁ()
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				sprᩏ sprᩏ;
				sprᩏ sprᩏ2;
				int num3;
				byte[] array;
				for (;;)
				{
					sprᩏ = base.Stream;
					PdfColorSpace pdfColorSpace = this.ᜉ;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch (pdfColorSpace)
							{
							case PdfColorSpace.RGB:
								goto IL_00D8;
							case PdfColorSpace.CMYK:
								goto IL_012B;
							case PdfColorSpace.GrayScale:
								goto IL_0210;
							case PdfColorSpace.Indexed:
							{
								sprᩏ2 = new sprᩏ();
								Color[] entries = this.ᜄ.Palette.Entries;
								num3 = entries.Length;
								array = new byte[num3 * 3];
								int num4 = 0;
								num2 = 6;
								continue;
							}
							default:
								num2 = 1;
								continue;
							}
							break;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								break;
							}
							num2 = 4;
							continue;
						case 2:
						{
							int num4;
							if (num4 >= num3)
							{
								num2 = 5;
								continue;
							}
							if (true)
							{
							}
							int num5 = num4 * 3;
							Color[] entries;
							array[num5] = entries[num4].R;
							array[num5 + 1] = entries[num4].G;
							array[num5 + 2] = entries[num4].B;
							num4++;
							num2 = 3;
							continue;
						}
						case 3:
							goto IL_017E;
						case 4:
							goto IL_01AC;
						case 5:
							goto IL_019B;
						case 6:
							goto IL_017E;
						}
						break;
						IL_017E:
						num2 = 2;
					}
				}
				IL_00D8:
				sprᩏ.ᜀ(PdfNamedAction.b("쮎\uf490\uf092杖\uf396ﲘ", num), new spr\u2077(new float[] { 0f, 1f, 0f, 1f, 0f, 1f }));
				sprᩏ.ᜀ(PdfNamedAction.b("첎ﺐﾒ杖\ue596쪘\ueb9aﲜﲞ쒠", num), sprᩏ.ᜅ(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ즚\uda9c\udd9e", num)));
				return;
				IL_012B:
				sprᩏ.ᜀ(PdfNamedAction.b("쮎\uf490\uf092杖\uf396ﲘ", num), new spr\u2077(new float[] { 1f, 0f, 1f, 0f, 1f, 0f, 1f, 0f }));
				sprᩏ.ᜀ(PdfNamedAction.b("첎ﺐﾒ杖\ue596쪘\ueb9aﲜﲞ쒠", num), sprᩏ.ᜅ(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ\ud89a킜욞\ueaa0", num)));
				return;
				IL_019B:
				sprᩏ2.ᜁ(array);
				spr\u2077 spr_u = new spr\u2077();
				spr_u.ᜃ(new spr\u2017(PdfNamedAction.b("욎ﾐ\uf792\uf094\uef96ﲘﾚ", num)));
				spr_u.ᜃ(new spr\u2017(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ즚\uda9c\udd9e", num)));
				spr_u.ᜃ(new spr\u22BC(num3 - 1));
				spr_u.ᜃ(new spr\u1736(sprᩏ2));
				sprᩏ.ᜀ(PdfNamedAction.b("첎ﺐﾒ杖\ue596쪘\ueb9aﲜﲞ쒠", num), spr_u);
				return;
				IL_01AC:
				goto IL_00D8;
				IL_0210:
				sprᩏ.ᜀ(PdfNamedAction.b("쮎\uf490\uf092杖\uf396ﲘ", num), new spr\u2077(new float[] { 0f, 1f }));
				sprᩏ.ᜀ(PdfNamedAction.b("첎ﺐﾒ杖\ue596쪘\ueb9aﲜﲞ쒠", num), sprᩏ.ᜅ(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ\udc9a\uef9cﺞ\ud8a0", num)));
				return;
			}
			}
		}

		// Token: 0x060071DD RID: 29149 RVA: 0x005C6450 File Offset: 0x005C5450
		private void ᜀ()
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.Check == 1)
						{
							num2 = 5;
							continue;
						}
						return;
					case 1:
						goto IL_0196;
					case 2:
						goto IL_0091;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0196;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 5:
					{
						sprᩏ sprᩏ = base.Stream;
						sprᩏ.ᜀ(PdfNamedAction.b("얂\uec84\ueb86ﶈ\uee8aﾌ", num), new spr\u2017(PdfNamedAction.b("잂욄펆춈\uee8a\uee8c\ue08e\uf590\uf692", num)));
						spr\u1C3E spr_u1C3E = new spr\u1C3E();
						spr_u1C3E.ᜀ(PdfNamedAction.b("좂", num), new spr\u22BC(-1));
						spr_u1C3E.ᜀ(PdfNamedAction.b("삂\uea84\ueb86ﲈ\ue68a\ue38cﲎ", num), new spr\u22BC(base.Width));
						spr_u1C3E.ᜀ(PdfNamedAction.b("톂\uea84\uf086愈", num), new spr\u22BC(base.Height));
						spr_u1C3E.ᜀ(PdfNamedAction.b("솂\ue984\ue686\uea88\ue08a쒌ﲎꂐ", num), new spr\u1DD5(true));
						sprᩏ.ᜀ(PdfNamedAction.b("잂\ue084\ue486\ue688\uef8a\ue88c\udf8e\uf090\ue192\uf894\ue496", num), spr_u1C3E);
						sprᩏ.ᜀ(false);
						num2 = 7;
						continue;
					}
					case 6:
					{
						sprᩏ sprᩏ2 = base.Stream;
						sprᩏ2.ᜀ(PdfNamedAction.b("얂\uec84\ueb86ﶈ\uee8aﾌ", num), new spr\u2017(PdfNamedAction.b("삂욄캆\udd88\udf8a쮌\uee8e\ue990힒\uf094\uf496\uf698ﾚ\uf89c", num)));
						spr\u1C3E spr_u1C3E2 = new spr\u1C3E();
						spr_u1C3E2.ᜀ(PdfNamedAction.b("좂", num), new spr\u22BC(-1));
						spr_u1C3E2.ᜀ(PdfNamedAction.b("삂\uea84\ueb86ﲈ\ue68a\ue38cﲎ", num), new spr\u22BC(base.Width));
						spr_u1C3E2.ᜀ(PdfNamedAction.b("톂\uea84\uf086愈", num), new spr\u22BC(base.Height));
						spr_u1C3E2.ᜀ(PdfNamedAction.b("솂\ue984\ue686\uea88\ue08a쒌ﲎꂐ", num), new spr\u1DD5(true));
						sprᩏ2.ᜀ(PdfNamedAction.b("잂\ue084\ue486\ue688\uef8a\ue88c\udf8e\uf090\ue192\uf894\ue496", num), spr_u1C3E2);
						sprᩏ2.ᜀ(false);
						num2 = 2;
						continue;
					}
					case 7:
						return;
					}
					if (true)
					{
					}
					if (this.ᜈ == 1)
					{
						num2 = 3;
						continue;
					}
					IL_0091:
					num2 = 0;
					continue;
					IL_0196:
					if (!this.ᜄ.RawFormat.Equals(ImageFormat.Tiff))
					{
						goto IL_0091;
					}
					num2 = 6;
				}
				return;
			}
			}
		}

		// Token: 0x060071DE RID: 29150 RVA: 0x005C66F0 File Offset: 0x005C56F0
		private bool ᜀ(int A_0)
		{
			int num;
			for (;;)
			{
				int frameCount = this.FrameCount;
				num = 0;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0080:
					num2 = 4;
					break;
				default:
					if (false)
					{
					}
					num2 = 6;
					break;
				}
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_00BA;
					case 1:
						if (num >= frameCount)
						{
							num2 = 7;
							continue;
						}
						num2 = 2;
						continue;
					case 2:
						if (this.ᜋ[num] == -1)
						{
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					case 3:
						goto IL_00B8;
					case 4:
						return true;
					case 5:
						if (this.ᜋ[num] == A_0)
						{
							goto IL_0080;
						}
						num++;
						num2 = 0;
						continue;
					case 6:
						goto IL_00BA;
					case 7:
						return false;
					}
					break;
					IL_00BA:
					num2 = 1;
				}
			}
			return true;
			IL_00B8:
			this.ᜋ[num] = A_0;
			return false;
		}

		// Token: 0x04005E2B RID: 24107
		private new const ushort ᜀ = 55551;

		// Token: 0x04005E2C RID: 24108
		private const ushort ᜁ = 57599;

		// Token: 0x04005E2D RID: 24109
		private const ushort ᜂ = 56063;

		// Token: 0x04005E2E RID: 24110
		private const ushort ᜃ = 55807;

		// Token: 0x04005E2F RID: 24111
		private Image ᜄ;

		// Token: 0x04005E30 RID: 24112
		private int ᜅ;

		// Token: 0x04005E31 RID: 24113
		private FrameDimension ᜆ;

		// Token: 0x04005E32 RID: 24114
		private PdfMask ᜇ;

		// Token: 0x04005E33 RID: 24115
		private int ᜈ;

		// Token: 0x04005E34 RID: 24116
		private byte[] \u2593\u00A5\u00A8\u0086;

		// Token: 0x04005E35 RID: 24117
		private PdfColorSpace ᜉ;

		// Token: 0x04005E36 RID: 24118
		private bool ᜊ;

		// Token: 0x04005E37 RID: 24119
		private int[] ᜋ;

		// Token: 0x04005E38 RID: 24120
		private bool ᜌ;

		// Token: 0x04005E39 RID: 24121
		private long ᜍ;

		// Token: 0x04005E3A RID: 24122
		private int ᜎ;

		// Token: 0x04005E3B RID: 24123
		private Stream ᜏ;
	}
}
