using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.HtmlToPdf
{
	/// <summary>
	/// Represents the result of html to pdf conversion.
	/// </summary>
	// Token: 0x02000E27 RID: 3623
	public class HtmlToPdfResult : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="image">The image.</param>
		/// <param name="pageBreaks">The page breaks.</param>
		/// <param name="anchors">The anchors.</param>
		// Token: 0x06006B9F RID: 27551 RVA: 0x00571088 File Offset: 0x00570088
		public HtmlToPdfResult(Image[] image, ArrayList pageBreaks, ArrayList anchors)
		{
			this.ᜂ = image;
			this.ᜁ = anchors;
			this.ᜀ = pageBreaks;
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06006BA0 RID: 27552 RVA: 0x005710B0 File Offset: 0x005700B0
		internal ArrayList PageBreakCollection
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
				return this.ᜀ;
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06006BA1 RID: 27553 RVA: 0x005710F4 File Offset: 0x005700F4
		internal ArrayList AnchorsCollection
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
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Gets the rendered image.
		/// </summary>
		/// <value>The rendered image.</value>
		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06006BA2 RID: 27554 RVA: 0x00571138 File Offset: 0x00570138
		public Image RenderedImage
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
				return this.ᜂ[0];
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06006BA3 RID: 27555 RVA: 0x0057117C File Offset: 0x0057017C
		internal Image[] Images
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Draws the HtmlToPdfResults on to the document.
		/// </summary>
		/// <param name="page">The Pdf Page.</param>
		/// <param name="format">The Metafile layout format.</param>
		// Token: 0x06006BA4 RID: 27556 RVA: 0x005711C0 File Offset: 0x005701C0
		public PdfLayoutResult Render(PdfPageBase page, PdfTextLayout format)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 22;
				for (;;)
				{
					float height;
					int num4;
					float num3;
					Image image;
					int num5;
					Image[] array;
					PdfLayoutResult pdfLayoutResult;
					PdfTextLayout pdfTextLayout;
					PdfLayoutResult pdfLayoutResult2;
					switch (num2)
					{
					case 0:
						if (this.ᜀ.Count > 1)
						{
							num2 = 6;
							continue;
						}
						goto IL_025E;
					case 1:
					{
						ArrayList arrayList;
						arrayList.Add(height);
						num3 = (float)this.ᜀ[num4] - height;
						num2 = 36;
						continue;
					}
					case 2:
						goto IL_0508;
					case 3:
						if (this.ᜀ != null)
						{
							num2 = 33;
							continue;
						}
						goto IL_025E;
					case 4:
						if (!(image is Metafile))
						{
							num2 = 24;
							continue;
						}
						num2 = 38;
						continue;
					case 5:
						if ((float)this.ᜀ[num4] > height)
						{
							num2 = 1;
							continue;
						}
						goto IL_03CB;
					case 6:
					{
						ArrayList arrayList = new ArrayList();
						height = page.Size.Height;
						num4 = 0;
						num2 = 32;
						continue;
					}
					case 7:
					{
						ArrayList arrayList;
						arrayList.Add(this.ᜀ[num4]);
						num2 = 25;
						continue;
					}
					case 8:
						goto IL_062D;
					case 9:
						if (image is Metafile)
						{
							num2 = 10;
							continue;
						}
						goto IL_0316;
					case 10:
						num2 = 43;
						continue;
					case 11:
						if ((float)this.ᜀ[num4] <= height)
						{
							num2 = 7;
							continue;
						}
						num2 = 5;
						continue;
					case 12:
					{
						ArrayList arrayList;
						arrayList.Add(height);
						num2 = 34;
						continue;
					}
					case 13:
						if (num3 <= 0f)
						{
							num2 = 19;
							continue;
						}
						goto IL_04A1;
					case 14:
						goto IL_05D3;
					case 15:
						goto IL_0608;
					case 16:
						if (num5 >= array.Length)
						{
							num2 = 47;
							continue;
						}
						image = array[num5];
						num2 = 45;
						continue;
					case 17:
						goto IL_0455;
					case 18:
						goto IL_00FE;
					case 19:
						goto IL_03CB;
					case 20:
						if (num4 >= this.ᜀ.Count)
						{
							num2 = 44;
							continue;
						}
						num2 = 11;
						continue;
					case 21:
						goto IL_05D3;
					case 23:
					{
						if (num3 > height)
						{
							num2 = 12;
							continue;
						}
						ArrayList arrayList;
						arrayList.Add(num3);
						num2 = 17;
						continue;
					}
					case 24:
						num2 = 42;
						continue;
					case 25:
						goto IL_03CB;
					case 26:
						pdfLayoutResult = this.ᜀ((Metafile)image, page, RectangleF.Empty, format);
						num2 = 21;
						continue;
					case 27:
						if (format != null)
						{
							num2 = 15;
							continue;
						}
						num2 = 46;
						continue;
					case 28:
						if (this.ᜂ == null)
						{
							num2 = 8;
							continue;
						}
						num2 = 27;
						continue;
					case 29:
						goto IL_05D3;
					case 30:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0608;
						default:
							if (false)
							{
							}
							pdfTextLayout = format;
							goto IL_0198;
						}
						break;
					case 31:
						goto IL_025E;
					case 32:
						goto IL_036B;
					case 33:
						num2 = 0;
						continue;
					case 34:
						if (true)
						{
						}
						goto IL_0455;
					case 35:
						goto IL_0508;
					case 36:
						goto IL_04A1;
					case 37:
						page = pdfLayoutResult.Page;
						num2 = 4;
						continue;
					case 38:
						pdfLayoutResult2 = this.ᜀ((Metafile)image, page, new RectangleF(0f, pdfLayoutResult.Bounds.Size.Height, page.Size.Width, 0f), format);
						goto IL_0303;
					case 39:
						goto IL_036B;
					case 40:
					{
						SizeF size;
						if (size.Height <= page.Size.Height)
						{
							num2 = 37;
							continue;
						}
						goto IL_02AB;
					}
					case 41:
					{
						SizeF size = pdfLayoutResult.Bounds.Size;
						num2 = 40;
						continue;
					}
					case 42:
						pdfLayoutResult2 = this.ᜀ((Bitmap)image, page, new RectangleF(0f, pdfLayoutResult.Bounds.Size.Height, page.Size.Width, 0f), format);
						goto IL_0303;
					case 43:
						if (pdfLayoutResult == null)
						{
							num2 = 26;
							continue;
						}
						goto IL_0316;
					case 44:
					{
						ArrayList arrayList;
						this.ᜀ = arrayList;
						num2 = 31;
						continue;
					}
					case 45:
						if (pdfLayoutResult != null)
						{
							num2 = 41;
							continue;
						}
						goto IL_02AB;
					case 46:
						pdfTextLayout = new PdfTextLayout();
						goto IL_0198;
					case 47:
						return pdfLayoutResult;
					}
					if (page == null)
					{
						num2 = 18;
						continue;
					}
					num2 = 28;
					continue;
					IL_0198:
					format = pdfTextLayout;
					num2 = 3;
					continue;
					IL_025E:
					pdfLayoutResult = null;
					array = this.ᜂ;
					num5 = 0;
					num2 = 35;
					continue;
					IL_02AB:
					num2 = 9;
					continue;
					IL_0303:
					pdfLayoutResult = pdfLayoutResult2;
					num2 = 14;
					continue;
					IL_0316:
					pdfLayoutResult = this.ᜀ((Bitmap)image, page, RectangleF.Empty, format);
					num2 = 29;
					continue;
					IL_036B:
					num2 = 20;
					continue;
					IL_03CB:
					num4++;
					num2 = 39;
					continue;
					IL_0455:
					num3 -= height;
					num2 = 13;
					continue;
					IL_04A1:
					num2 = 23;
					continue;
					IL_0508:
					num2 = 16;
					continue;
					IL_05D3:
					num5++;
					num2 = 2;
					continue;
					IL_0608:
					num2 = 30;
				}
				IL_00FE:
				throw new PdfException(PdfNamedAction.b("\uda89\ued8b\ue98d\uf58f늑\uf793\uf795\uf697\uf499\uf39b\uea9d肟삡솣蚥욧\udfa9삫슭麯", num));
				IL_062D:
				throw new PdfException(PdfNamedAction.b("쎉\ue18b\uef8d\uf78f\uf791뒓\uf595聯\uf499\uf29b\uf19d풟芡욣쎥袧쒩\ud9ab슭\udcaf鲱", num));
			}
			}
		}

		// Token: 0x06006BA5 RID: 27557 RVA: 0x00571804 File Offset: 0x00570804
		private PdfLayoutResult ᜀ(Metafile A_0, PdfPageBase A_1, RectangleF A_2, PdfTextLayout A_3)
		{
			PdfMetafile pdfMetafile;
			PdfMetafileLayoutFormat pdfMetafileLayoutFormat2;
			float[] array;
			for (;;)
			{
				pdfMetafile = new PdfMetafile(A_0);
				int num = 2;
				for (;;)
				{
					PdfMetafileLayoutFormat pdfMetafileLayoutFormat;
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
						if (true)
						{
						}
						num = 6;
						continue;
					case 2:
						if (!(A_3 is PdfMetafileLayoutFormat))
						{
							num = 0;
							continue;
						}
						num = 3;
						continue;
					case 3:
						pdfMetafileLayoutFormat = A_3 as PdfMetafileLayoutFormat;
						goto IL_009D;
					case 4:
						pdfMetafileLayoutFormat = new PdfMetafileLayoutFormat();
						goto IL_009D;
					case 5:
						goto IL_0073;
					case 6:
						goto IL_0064;
					case 7:
						if (A_3 != null)
						{
							num = 1;
							continue;
						}
						num = 5;
						continue;
					}
					break;
					IL_009D:
					pdfMetafileLayoutFormat2 = pdfMetafileLayoutFormat;
					array = new float[this.ᜀ.Count];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
						if (false)
						{
						}
						num = 7;
						break;
					}
				}
			}
			IL_0064:
			PdfTextLayout pdfTextLayout = A_3;
			goto IL_00EA;
			IL_0073:
			pdfTextLayout = new PdfMetafileLayoutFormat();
			IL_00EA:
			A_3 = pdfTextLayout;
			this.ᜀ.CopyTo(array);
			pdfMetafile.HtmlHyperlinksCollection = this.ᜁ;
			return pdfMetafile.ᜀ((PdfNewPage)A_1, A_2, array, pdfMetafileLayoutFormat2);
		}

		// Token: 0x06006BA6 RID: 27558 RVA: 0x00571924 File Offset: 0x00570924
		private PdfLayoutResult ᜀ(Bitmap A_0, PdfPageBase A_1, RectangleF A_2, PdfTextLayout A_3)
		{
			PdfBitmap pdfBitmap;
			for (;;)
			{
				pdfBitmap = new PdfBitmap(A_0);
				if (true)
				{
				}
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0065;
						}
						break;
					case 2:
						goto IL_007A;
					case 3:
						if (A_3 != null)
						{
							num = 0;
							continue;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
			IL_0065:
			if (false)
			{
			}
			PdfTextLayout pdfTextLayout = new PdfTextLayout();
			goto IL_007E;
			IL_007A:
			pdfTextLayout = A_3;
			IL_007E:
			A_3 = pdfTextLayout;
			return pdfBitmap.Draw((PdfNewPage)A_1, A_2.Location, A_3);
		}

		/// <summary>
		/// Performs application-defined tasks associated with releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x06006BA7 RID: 27559 RVA: 0x005719C8 File Offset: 0x005709C8
		void IDisposable.Dispose()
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
			this.ᜂ = null;
			this.ᜀ = null;
		}

		// Token: 0x0400559D RID: 21917
		private ArrayList ᜀ;

		// Token: 0x0400559E RID: 21918
		private long[] \u2609\u0087\u008F\u009D;

		// Token: 0x0400559F RID: 21919
		private string \u25D8\u0085\u00A6\u008D;

		// Token: 0x040055A0 RID: 21920
		private ArrayList ᜁ;

		// Token: 0x040055A1 RID: 21921
		private long \u25D9\u00AD\u0092\u00A6;

		// Token: 0x040055A2 RID: 21922
		private Image[] ᜂ;
	}
}
