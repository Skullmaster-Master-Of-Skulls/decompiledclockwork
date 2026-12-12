using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Spire.License;
using Spire.Pdf;
using Spire.Pdf.Annotations;
using Spire.Pdf.General;
using Spire.Pdf.Graphics;
using Spire.Xls.Collections;
using Spire.Xls.Conversion.Element.HeaderFooter;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Converter
{
	// Token: 0x02000020 RID: 32
	public class PdfConverter : IDisposable
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000089 RID: 137 RVA: 0x00007A88 File Offset: 0x00005C88
		// (remove) Token: 0x0600008A RID: 138 RVA: 0x00007B20 File Offset: 0x00005D20
		public event ProgressEventHandler CurrentProgressChanged
		{
			add
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						ProgressEventHandler progressEventHandler = this.\u171D;
						int num = 0;
						for (;;)
						{
							ProgressEventHandler progressEventHandler2;
							switch (num)
							{
							case 0:
								goto IL_0053;
							case 1:
								if (progressEventHandler == progressEventHandler2)
								{
									num = 2;
									continue;
								}
								goto IL_0053;
							case 2:
								return;
							}
							break;
							IL_0053:
							progressEventHandler2 = progressEventHandler;
							ProgressEventHandler progressEventHandler3 = (ProgressEventHandler)Delegate.Combine(progressEventHandler2, value);
							progressEventHandler = Interlocked.CompareExchange<ProgressEventHandler>(ref this.\u171D, progressEventHandler3, progressEventHandler2);
							num = 1;
						}
						break;
					}
					}
				}
			}
			remove
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						ProgressEventHandler progressEventHandler = this.\u171D;
						int num = 2;
						for (;;)
						{
							ProgressEventHandler progressEventHandler2;
							switch (num)
							{
							case 0:
								if (progressEventHandler == progressEventHandler2)
								{
									num = 1;
									continue;
								}
								goto IL_0053;
							case 1:
								return;
							case 2:
								goto IL_0053;
							}
							break;
							IL_0053:
							progressEventHandler2 = progressEventHandler;
							ProgressEventHandler progressEventHandler3 = (ProgressEventHandler)Delegate.Remove(progressEventHandler2, value);
							progressEventHandler = Interlocked.CompareExchange<ProgressEventHandler>(ref this.\u171D, progressEventHandler3, progressEventHandler2);
							num = 0;
						}
						break;
					}
					}
				}
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600008B RID: 139 RVA: 0x00007BB8 File Offset: 0x00005DB8
		// (remove) Token: 0x0600008C RID: 140 RVA: 0x00007C50 File Offset: 0x00005E50
		public event SheetFinishedEventHandler SheetAfterDrawn
		{
			add
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (false)
						{
						}
						SheetFinishedEventHandler sheetFinishedEventHandler = this.\u171E;
						int num = 0;
						for (;;)
						{
							SheetFinishedEventHandler sheetFinishedEventHandler2;
							switch (num)
							{
							case 0:
								goto IL_004B;
							case 1:
								return;
							case 2:
								if (sheetFinishedEventHandler == sheetFinishedEventHandler2)
								{
									if (true)
									{
									}
									num = 1;
									continue;
								}
								goto IL_004B;
							}
							break;
							IL_004B:
							sheetFinishedEventHandler2 = sheetFinishedEventHandler;
							SheetFinishedEventHandler sheetFinishedEventHandler3 = (SheetFinishedEventHandler)Delegate.Combine(sheetFinishedEventHandler2, value);
							sheetFinishedEventHandler = Interlocked.CompareExchange<SheetFinishedEventHandler>(ref this.\u171E, sheetFinishedEventHandler3, sheetFinishedEventHandler2);
							num = 2;
						}
						break;
					}
					}
				}
			}
			remove
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (false)
						{
						}
						SheetFinishedEventHandler sheetFinishedEventHandler = this.\u171E;
						int num = 1;
						for (;;)
						{
							SheetFinishedEventHandler sheetFinishedEventHandler2;
							switch (num)
							{
							case 0:
								if (sheetFinishedEventHandler == sheetFinishedEventHandler2)
								{
									if (true)
									{
									}
									num = 2;
									continue;
								}
								goto IL_004B;
							case 1:
								goto IL_004B;
							case 2:
								return;
							}
							break;
							IL_004B:
							sheetFinishedEventHandler2 = sheetFinishedEventHandler;
							SheetFinishedEventHandler sheetFinishedEventHandler3 = (SheetFinishedEventHandler)Delegate.Remove(sheetFinishedEventHandler2, value);
							sheetFinishedEventHandler = Interlocked.CompareExchange<SheetFinishedEventHandler>(ref this.\u171E, sheetFinishedEventHandler3, sheetFinishedEventHandler2);
							num = 0;
						}
						break;
					}
					}
				}
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600008D RID: 141 RVA: 0x00007CE8 File Offset: 0x00005EE8
		// (remove) Token: 0x0600008E RID: 142 RVA: 0x00007D80 File Offset: 0x00005F80
		public event SheetStartEventHandler SheetBeforeDrawn
		{
			add
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (false)
						{
						}
						SheetStartEventHandler sheetStartEventHandler = this.ᜟ;
						int num = 1;
						for (;;)
						{
							SheetStartEventHandler sheetStartEventHandler2;
							switch (num)
							{
							case 0:
								return;
							case 1:
								goto IL_004B;
							case 2:
								if (sheetStartEventHandler == sheetStartEventHandler2)
								{
									num = 0;
									continue;
								}
								goto IL_004B;
							}
							break;
							IL_004B:
							sheetStartEventHandler2 = sheetStartEventHandler;
							SheetStartEventHandler sheetStartEventHandler3 = (SheetStartEventHandler)Delegate.Combine(sheetStartEventHandler2, value);
							sheetStartEventHandler = Interlocked.CompareExchange<SheetStartEventHandler>(ref this.ᜟ, sheetStartEventHandler3, sheetStartEventHandler2);
							if (true)
							{
							}
							num = 2;
						}
						break;
					}
					}
				}
			}
			remove
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						SheetStartEventHandler sheetStartEventHandler = this.ᜟ;
						int num = 2;
						for (;;)
						{
							SheetStartEventHandler sheetStartEventHandler2;
							switch (num)
							{
							case 0:
								return;
							case 1:
								if (sheetStartEventHandler == sheetStartEventHandler2)
								{
									num = 0;
									continue;
								}
								goto IL_0053;
							case 2:
								goto IL_0053;
							}
							break;
							IL_0053:
							sheetStartEventHandler2 = sheetStartEventHandler;
							SheetStartEventHandler sheetStartEventHandler3 = (SheetStartEventHandler)Delegate.Remove(sheetStartEventHandler2, value);
							sheetStartEventHandler = Interlocked.CompareExchange<SheetStartEventHandler>(ref this.ᜟ, sheetStartEventHandler3, sheetStartEventHandler2);
							num = 1;
						}
						break;
					}
					}
				}
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00007E18 File Offset: 0x00006018
		public PdfConverter()
		{
			this.ᜍ = new PdfUnitConvertor();
			this.ᜎ = new sprᯏ();
			this.ᜑ = SizeF.Empty;
			this.\u1712 = -1f;
			this.\u1719 = 1f;
			this.\u171A = true;
			base..ctor();
			this.ᜃ = new spr\u2310();
			this.ᜉ = new PdfDocument();
			this.ᜌ = new PdfConverterSettings();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00007E8C File Offset: 0x0000608C
		public PdfConverter(Workbook workBook)
			: this()
		{
			this.ᜆ = workBook;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00007EA8 File Offset: 0x000060A8
		public PdfConverter(Worksheet workSheet)
			: this()
		{
			this.ᜏ = workSheet;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00007EC4 File Offset: 0x000060C4
		public PdfConverter(Stream stream)
		{
			int num = 14;
			this..ctor();
			if (stream.CanSeek)
			{
				if (stream.CanRead)
				{
					this.ᜆ = new Workbook();
					this.ᜆ.LoadFromStream(stream);
					this.\u171B = true;
					return;
				}
			}
			throw new Exception(SheetFinishedEventHandler.b("뛄돆믈껊곌ꋎ", num));
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00007F28 File Offset: 0x00006128
		public PdfConverter(string filePath)
		{
			int num = 18;
			this..ctor();
			if (!File.Exists(filePath))
			{
				throw new FileNotFoundException(SheetFinishedEventHandler.b("꿈ꋊꇌ\uaace臐닒ꇔ뿖", num));
			}
			this.ᜆ = new Workbook();
			if (filePath.ToString().EndsWith(SheetFinishedEventHandler.b("\ue7c8돊ꇌ볎꧐", num), StringComparison.InvariantCultureIgnoreCase))
			{
				this.ᜆ.LoadFromFile(filePath, ExcelVersion.Version2007);
				this.\u171B = true;
				return;
			}
			if (filePath.ToString().EndsWith(SheetFinishedEventHandler.b("\ue7c8돊ꇌ볎", num), StringComparison.InvariantCultureIgnoreCase))
			{
				this.ᜆ.LoadFromFile(filePath, ExcelVersion.Version97to2003);
				this.\u171B = true;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00007FD8 File Offset: 0x000061D8
		private FitToPageType FitToPage
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0075;
					case 1:
						if (this.ᜌ.EnableExcelPageBreak)
						{
							num = 0;
							continue;
						}
						goto IL_0081;
					case 3:
						num = 1;
						continue;
					}
					if (true)
					{
					}
					if (this.ᜌ == null)
					{
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 3;
						break;
					}
				}
				return FitToPageType.None;
				IL_0075:
				return FitToPageType.None;
				IL_0081:
				return this.ᜌ.FitSheetToOnePage;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00008074 File Offset: 0x00006274
		private bool EnableExcelPageBreak
		{
			get
			{
				while (this.ᜌ != null)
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
						return this.ᜌ.EnableExcelPageBreak;
					}
				}
				return false;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000080C8 File Offset: 0x000062C8
		private XlsFont DefaultXlsFont
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_00AC;
					case 2:
						if (true)
						{
						}
						num = 7;
						continue;
					case 3:
						goto IL_00CE;
					case 4:
						goto IL_00EF;
					case 5:
						this.\u1714 = this.ᜆ.DefaultFont;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CE;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 6:
						if (this.ᜏ != null)
						{
							num = 3;
							continue;
						}
						goto IL_00F1;
					case 7:
						if (this.ᜆ != null)
						{
							num = 5;
							continue;
						}
						num = 6;
						continue;
					}
					if (this.\u1714 == null)
					{
						num = 2;
						continue;
					}
					break;
					IL_00CE:
					this.\u1714 = this.ᜏ.Workbook.DefaultFont;
					num = 4;
				}
				IL_00AC:
				IL_00EF:
				IL_00F1:
				return this.\u1714;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000081CC File Offset: 0x000063CC
		private Font DefaultFont
		{
			get
			{
				int num = 1;
				for (;;)
				{
					XlsFont xlsFont;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							goto IL_007F;
						case 2:
							xlsFont = this.DefaultXlsFont;
							if (true)
							{
							}
							num = 3;
							continue;
						case 3:
							if (xlsFont != null)
							{
								num = 0;
								continue;
							}
							this.\u1713 = new Font(FontFamily.GenericSansSerif, 11f);
							num = 4;
							continue;
						case 4:
							goto IL_007D;
						case 5:
							goto IL_0096;
						}
						if (this.\u1713 == null)
						{
							num = 2;
							continue;
						}
						goto IL_00C2;
					}
					IL_007F:
					this.\u1713 = xlsFont.GenerateNativeFont();
					num = 5;
				}
				IL_007D:
				IL_0096:
				IL_00C2:
				return this.\u1713;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000098 RID: 152 RVA: 0x000082A4 File Offset: 0x000064A4
		private PdfTrueTypeFont DefaultPdfFont
		{
			get
			{
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0075;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						this.\u1715 = new PdfTrueTypeFont(this.DefaultFont);
						num = 2;
						continue;
					case 2:
						goto IL_0075;
					}
					if (this.\u1715 != null)
					{
						break;
					}
					num = 1;
				}
				IL_0075:
				return this.\u1715;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00008330 File Offset: 0x00006530
		private void ᜃ()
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
			this.ᜉ.Bookmarks.Add(this.ᜏ.Name).Destination = new PdfDestination(this.ᜅ, new PointF(0f, 0f));
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000083A8 File Offset: 0x000065A8
		private PointF ᜀ(PointF[] A_0, RectangleF A_1, PdfTextAlignment A_2, PdfVerticalAlignment A_3)
		{
			switch (0)
			{
			default:
			{
				float num;
				float num2;
				for (;;)
				{
					num = 0f;
					num2 = 0f;
					float num3 = float.MaxValue;
					float num4 = float.MaxValue;
					float num5 = float.MinValue;
					float num6 = float.MinValue;
					int num7 = 0;
					int num8 = A_0.Length;
					int num9 = 8;
					for (;;)
					{
						switch (num9)
						{
						case 0:
							goto IL_02E7;
						case 1:
							goto IL_023B;
						case 2:
						{
							PointF pointF;
							if (num3 > pointF.X)
							{
								num9 = 15;
								continue;
							}
							goto IL_016E;
						}
						case 3:
							goto IL_01FD;
						case 4:
						{
							PointF pointF;
							if (num6 < pointF.Y)
							{
								num9 = 27;
								continue;
							}
							goto IL_02D0;
						}
						case 5:
							goto IL_0161;
						case 6:
							switch (A_3)
							{
							case PdfVerticalAlignment.Top:
								num = A_1.Height - num6;
								num9 = 1;
								continue;
							case PdfVerticalAlignment.Middle:
								num2 = (A_1.Height - num6) / 2f;
								num9 = 13;
								continue;
							case PdfVerticalAlignment.Bottom:
								num2 = -num4;
								num9 = 26;
								continue;
							}
							goto IL_030A;
						case 7:
							num9 = 14;
							continue;
						case 8:
							goto IL_01D7;
						case 9:
							goto IL_02D0;
						case 10:
							goto IL_02E7;
						case 11:
						{
							PointF pointF;
							num4 = pointF.Y;
							num9 = 23;
							continue;
						}
						case 12:
						{
							if (num7 >= num8)
							{
								num9 = 17;
								continue;
							}
							PointF pointF = A_0[num7];
							num9 = 2;
							continue;
						}
						case 13:
							goto IL_01D2;
						case 14:
							goto IL_02E7;
						case 15:
						{
							PointF pointF;
							num3 = pointF.X;
							num9 = 21;
							continue;
						}
						case 16:
						{
							PointF pointF;
							num5 = pointF.X;
							num9 = 3;
							continue;
						}
						case 17:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_030A;
							default:
								if (false)
								{
								}
								num9 = 20;
								continue;
							}
							break;
						case 18:
						{
							PointF pointF;
							if (num4 > pointF.Y)
							{
								num9 = 11;
								continue;
							}
							goto IL_032C;
						}
						case 19:
							goto IL_02E7;
						case 20:
							switch (A_2)
							{
							case PdfTextAlignment.Left:
								num = -num3;
								num9 = 19;
								continue;
							case PdfTextAlignment.Center:
								num = (A_1.Width - num5) / 2f;
								num9 = 10;
								continue;
							case PdfTextAlignment.Right:
								num = A_1.Width - num5;
								num9 = 0;
								continue;
							default:
								num9 = 7;
								continue;
							}
							break;
						case 21:
							goto IL_016E;
						case 22:
							num9 = 5;
							continue;
						case 23:
							goto IL_032C;
						case 24:
						{
							PointF pointF;
							if (num5 < pointF.X)
							{
								num9 = 16;
								continue;
							}
							goto IL_01FD;
						}
						case 25:
							goto IL_01D7;
						case 26:
							goto IL_024F;
						case 27:
						{
							PointF pointF;
							num6 = pointF.Y;
							num9 = 9;
							continue;
						}
						}
						break;
						IL_016E:
						num9 = 24;
						continue;
						IL_01D7:
						num9 = 12;
						continue;
						IL_01FD:
						num9 = 18;
						continue;
						IL_02D0:
						num7++;
						num9 = 25;
						continue;
						IL_02E7:
						num9 = 6;
						continue;
						IL_030A:
						num9 = 22;
						continue;
						IL_032C:
						num9 = 4;
					}
				}
				IL_0161:
				if (true)
				{
				}
				IL_01D2:
				IL_023B:
				IL_024F:
				return new PointF(num, num2);
			}
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00008720 File Offset: 0x00006920
		private Image ᜀ(Image A_0, RectangleF A_1, int A_2, int A_3)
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
			Bitmap bitmap = new Bitmap(A_0, new Size(A_2, A_3));
			return bitmap.Clone(A_1, bitmap.PixelFormat);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00008778 File Offset: 0x00006978
		private void ᜂ()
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
			this.\u1716 = new List<Worksheet>();
			this.ᜋ = new Dictionary<Worksheet, PdfPageSettings>();
			this.\u1717 = new Dictionary<Worksheet, spr\u1719[]>();
			this.\u1712 = -1f;
			this.\u1713 = null;
			this.\u1714 = null;
			this.\u1715 = null;
			this.\u171C = new Dictionary<long, Metafile>();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00008800 File Offset: 0x00006A00
		private void ᜀ(bool A_0)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.\u171C != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					num = 2;
					continue;
				case 2:
					if (A_0)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					goto IL_00C1;
				case 4:
				{
					Dictionary<long, Metafile>.ValueCollection.Enumerator enumerator = this.\u171C.Values.GetEnumerator();
					goto IL_005E;
				}
				case 5:
					if (true)
					{
					}
					break;
				case 6:
					return;
				case 7:
					try
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_018E;
							case 1:
								num = 0;
								continue;
							case 4:
							{
								Dictionary<long, Metafile>.ValueCollection.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								Metafile metafile = enumerator.Current;
								metafile.Dispose();
								num = 3;
								continue;
							}
							}
							IL_0153:
							num = 4;
							continue;
							goto IL_0153;
						}
						IL_018E:
						goto IL_0083;
					}
					finally
					{
						Dictionary<long, Metafile>.ValueCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					return;
					IL_0083:
					this.\u171C.Clear();
					this.\u171C = null;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005E;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				}
				if (!this.\u171A)
				{
					num = 1;
					continue;
				}
				goto IL_00C1;
				IL_005E:
				num = 7;
				continue;
				IL_00C1:
				this.\u1716 = null;
				this.ᜋ = null;
				this.\u1717 = null;
				this.\u1712 = -1f;
				this.\u1713 = null;
				this.\u1714 = null;
				this.\u1715 = null;
				this.\u171A = true;
				num = 0;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000089C0 File Offset: 0x00006BC0
		[Obsolete("Use Convert(PdfConverterSettings converterSettings) instead")]
		public PdfDocument Convert()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜂ();
					int num = 35;
					for (;;)
					{
						Worksheet worksheet;
						int num3;
						int count;
						switch (num)
						{
						case 0:
							if (worksheet.HasPictures)
							{
								num = 31;
								continue;
							}
							goto IL_0108;
						case 1:
							goto IL_0130;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01E7;
							default:
								if (false)
								{
								}
								this.\u1719 = this.ᜌ.ScalePage.Value;
								num = 1;
								continue;
							}
							break;
						case 3:
							this.ᜀ(this.ᜉ);
							num = 20;
							continue;
						case 4:
							if (!worksheet.IsEmpty)
							{
								num = 26;
								continue;
							}
							goto IL_049C;
						case 5:
							goto IL_049C;
						case 6:
							goto IL_0413;
						case 7:
							goto IL_02AA;
						case 8:
							this.ᜀ(this.ᜏ.Workbook, this.ᜉ);
							num = 11;
							continue;
						case 9:
							if (this.ᜏ != null)
							{
								num = 8;
								continue;
							}
							goto IL_055E;
						case 10:
							if (this.ᜆ != null)
							{
								num = 36;
								continue;
							}
							num = 34;
							continue;
						case 11:
							goto IL_02A5;
						case 12:
							if (!this.ᜀ(this.ᜏ.Index))
							{
								num = 21;
								continue;
							}
							goto IL_01AA;
						case 13:
							num = 14;
							continue;
						case 14:
							if (this.ᜌ.ExportDocumentProperties)
							{
								num = 3;
								continue;
							}
							goto IL_0158;
						case 15:
							if (!this.ᜌ.ExportBookmarks)
							{
								num = 30;
								continue;
							}
							goto IL_02AA;
						case 16:
							this.\u1718 = spr\u21BD.ᜁ(this.ᜏ);
							this.ᜉ = this.ᜀ(this.ᜏ, this.ᜏ.AllocatedRange);
							this.ᜂ(this.ᜏ.Index);
							num = 19;
							continue;
						case 17:
							if (worksheet.IsEmpty)
							{
								num = 27;
								continue;
							}
							goto IL_0108;
						case 18:
						{
							float? num2 = this.ᜌ.ScalePage;
							num = 24;
							continue;
						}
						case 19:
							goto IL_01BF;
						case 20:
							goto IL_052B;
						case 21:
							num = 15;
							continue;
						case 22:
							if (this.ᜁ)
							{
								num = 7;
								continue;
							}
							goto IL_0413;
						case 23:
							if (this.ᜌ != null)
							{
								num = 18;
								continue;
							}
							goto IL_0130;
						case 24:
						{
							float? num2;
							if (num2 != null)
							{
								num = 2;
								continue;
							}
							goto IL_0130;
						}
						case 25:
							goto IL_00E4;
						case 26:
							this.ᜉ = this.ᜀ(this.ᜏ, this.ᜏ.AllocatedRange);
							num = 5;
							continue;
						case 27:
							num = 0;
							continue;
						case 28:
							goto IL_049C;
						case 29:
							goto IL_04EB;
						case 30:
							num = 22;
							continue;
						case 31:
							if (true)
							{
							}
							goto IL_01E7;
						case 32:
							if (num3 >= count)
							{
								num = 13;
								continue;
							}
							this.ᜏ = this.ᜆ.Worksheets[num3];
							num = 12;
							continue;
						case 33:
							this.ᜑ = new SizeF(this.ᜉ.PageSettings.Width, this.ᜉ.PageSettings.Height);
							num = 29;
							continue;
						case 34:
							if (!this.ᜀ(this.ᜏ.Index))
							{
								num = 16;
								continue;
							}
							goto IL_01BF;
						case 35:
							if (this.ᜉ != null)
							{
								num = 33;
								continue;
							}
							goto IL_04EB;
						case 36:
							count = this.ᜆ.Worksheets.Count;
							num3 = 0;
							num = 25;
							continue;
						case 37:
							goto IL_00E4;
						case 38:
							goto IL_01AA;
						}
						break;
						IL_00E4:
						num = 32;
						continue;
						IL_0108:
						num = 4;
						continue;
						IL_0130:
						num = 10;
						continue;
						IL_01AA:
						num3++;
						num = 37;
						continue;
						IL_01BF:
						num = 9;
						continue;
						IL_01E7:
						this.ᜉ = this.ᜁ(worksheet);
						num = 28;
						continue;
						IL_02AA:
						this.ᜌ.ExportBookmarks = true;
						num = 6;
						continue;
						IL_0413:
						worksheet = this.ᜏ;
						this.\u1718 = spr\u21BD.ᜁ(this.ᜏ);
						this.ᜀ(count, this.ᜏ.Index);
						num = 17;
						continue;
						IL_049C:
						this.ᜂ(this.ᜏ.Index);
						num = 38;
						continue;
						IL_04EB:
						num = 23;
					}
				}
				IL_0158:
				this.ᜀ(this.ᜆ, this.ᜉ);
				this.ᜀ(false);
				return this.ᜉ;
				IL_02A5:
				goto IL_055E;
				IL_052B:
				goto IL_0158;
				IL_055E:
				this.ᜀ(false);
				return this.ᜉ;
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00008F38 File Offset: 0x00007138
		public PdfDocument Convert(PdfConverterSettings converterSettings)
		{
			switch (0)
			{
			default:
			{
				PdfDocument templateDocument;
				for (;;)
				{
					this.\u171A = false;
					int num = 0;
					for (;;)
					{
						PdfDocument pdfDocument;
						float num2;
						float num3;
						float left;
						float top;
						float num9;
						float num8;
						float num11;
						float num10;
						PdfMargins margins;
						switch (num)
						{
						case 0:
							if (converterSettings == null)
							{
								num = 1;
								continue;
							}
							goto IL_093E;
						case 1:
							goto IL_0911;
						case 2:
							goto IL_0939;
						case 3:
							try
							{
								pdfDocument.PageSettings.Margins.ᜀ(0f);
								pdfDocument.PageSettings.Height = num2;
								pdfDocument.PageSettings.Width = num3;
								converterSettings.TemplateDocument = pdfDocument;
								this.ᜉ = pdfDocument;
								this.ᜌ = converterSettings;
								this.Convert();
								MemoryStream memoryStream = new MemoryStream();
								try
								{
									for (;;)
									{
										pdfDocument.SaveToStream(memoryStream);
										PdfDocument pdfDocument2 = new PdfDocument(memoryStream.ToArray());
										float num4 = 1f;
										num = 2;
										for (;;)
										{
											IEnumerator enumerator;
											switch (num)
											{
											case 0:
												try
												{
													num = 11;
													for (;;)
													{
														switch (num)
														{
														case 0:
															goto IL_0239;
														case 1:
															goto IL_01B4;
														case 2:
															num = 7;
															continue;
														case 3:
														{
															SizeF size;
															float num5 = num3 / size.Width;
															num = 1;
															continue;
														}
														case 4:
														{
															if (!enumerator.MoveNext())
															{
																num = 2;
																continue;
															}
															PdfPageBase pdfPageBase = (PdfPageBase)enumerator.Current;
															SizeF size = pdfPageBase.Size;
															float num5 = 1f;
															float num6 = 1f;
															num = 10;
															continue;
														}
														case 5:
														{
															float num5;
															num4 = num5;
															num = 6;
															continue;
														}
														case 6:
															goto IL_01FC;
														case 7:
															goto IL_02DC;
														case 9:
														{
															float num5;
															if (num4 > num5)
															{
																num = 5;
																continue;
															}
															goto IL_01FC;
														}
														case 10:
														{
															SizeF size;
															if (size.Width > num3)
															{
																num = 3;
																continue;
															}
															goto IL_01B4;
														}
														case 12:
														{
															float num6;
															num4 = num6;
															num = 8;
															continue;
														}
														case 13:
														{
															SizeF size;
															if (size.Height > num2)
															{
																num = 15;
																continue;
															}
															goto IL_0239;
														}
														case 14:
														{
															float num6;
															if (num4 > num6)
															{
																num = 12;
																continue;
															}
															break;
														}
														case 15:
														{
															SizeF size;
															float num6 = num2 / size.Height;
															num = 0;
															continue;
														}
														}
														goto IL_019B;
														IL_01B4:
														num = 13;
														continue;
														IL_01D3:
														num = 4;
														continue;
														IL_019B:
														goto IL_01D3;
														IL_01FC:
														num = 14;
														continue;
														IL_0239:
														num = 9;
													}
													IL_02DC:
													goto IL_084E;
												}
												finally
												{
													for (;;)
													{
														IDisposable disposable = enumerator as IDisposable;
														num = 0;
														for (;;)
														{
															switch (num)
															{
															case 0:
																if (disposable != null)
																{
																	num = 2;
																	continue;
																}
																goto IL_0329;
															case 1:
																goto IL_0327;
															case 2:
																disposable.Dispose();
																num = 1;
																continue;
															}
															break;
														}
													}
													IL_0327:
													IL_0329:;
												}
												goto Block_7;
											case 1:
												goto IL_088A;
											case 2:
												if (this.FitToPage == FitToPageType.ScaleWithSameFactor)
												{
													num = 3;
													continue;
												}
												goto IL_084E;
											case 3:
												goto IL_082F;
											case 4:
												goto IL_032A;
											}
											break;
											IL_082F:
											enumerator = pdfDocument2.Pages.GetEnumerator();
											num = 0;
											continue;
											Block_7:
											IEnumerator enumerator2;
											int num13;
											int count;
											try
											{
												IL_032A:
												num = 2;
												for (;;)
												{
													PdfNewPage pdfNewPage;
													PdfGraphicsState pdfGraphicsState;
													float num7;
													PdfPageBase pdfPageBase2;
													PdfSection pdfSection4;
													float num12;
													switch (num)
													{
													case 0:
														goto IL_06DC;
													case 1:
														goto IL_0645;
													case 4:
													{
														PdfSection pdfSection = templateDocument.Sections.Add();
														pdfSection.PageSettings.Margins.ᜀ(0f);
														pdfNewPage = pdfSection.Pages.Add();
														pdfGraphicsState = pdfNewPage.Canvas.Save();
														pdfNewPage.Canvas.TranslateTransform(left, top);
														num = 1;
														continue;
													}
													case 5:
													{
														SizeF size2;
														if (size2.Width > num3)
														{
															num = 20;
															continue;
														}
														goto IL_06DC;
													}
													case 6:
														goto IL_05AE;
													case 7:
														num = 18;
														continue;
													case 8:
													{
														SizeF size2;
														if (size2.Height > num2)
														{
															num = 14;
															continue;
														}
														goto IL_05AE;
													}
													case 9:
														pdfNewPage.Canvas.ScaleTransform(num4, num4);
														goto IL_07C4;
													case 10:
														goto IL_0645;
													case 11:
														goto IL_0645;
													case 12:
														if (num4 != 1f)
														{
															num = 9;
															continue;
														}
														goto IL_0645;
													case 13:
														goto IL_0645;
													case 14:
													{
														SizeF size2;
														num7 = num2 / size2.Height;
														num = 6;
														continue;
													}
													case 15:
														if (num4 != 1f)
														{
															num = 19;
															continue;
														}
														goto IL_0645;
													case 16:
													{
														FitToPageType fitToPageType;
														switch (fitToPageType)
														{
														case FitToPageType.NoScale:
														{
															SizeF size3 = pdfPageBase2.Size;
															PdfSection pdfSection2 = templateDocument.Sections.Add();
															PdfPageSettings pageSettings = pdfSection2.PageSettings;
															num8 = size3.Width * num9 + pageSettings.Margins.Left + pageSettings.Margins.Right;
															num10 = size3.Height * num11 + pageSettings.Margins.Top + pageSettings.Margins.Bottom;
															pageSettings.Width = num8;
															pageSettings.Height = num10;
															pageSettings.Margins.ᜀ(0f);
															pdfNewPage = pdfSection2.Pages.Add();
															pdfGraphicsState = pdfNewPage.Canvas.Save();
															pdfNewPage.Canvas.TranslateTransform(left, top);
															num = 10;
															continue;
														}
														case FitToPageType.ScaleWithSameFactor:
														{
															PdfSection pdfSection3 = templateDocument.Sections.Add();
															pdfSection3.PageSettings.Margins.ᜀ(0f);
															pdfNewPage = pdfSection3.Pages.Add();
															pdfGraphicsState = pdfNewPage.Canvas.Save();
															pdfNewPage.Canvas.TranslateTransform(left, top);
															num = 12;
															continue;
														}
														case FitToPageType.ScaleWidthDifferentFactor:
														{
															SizeF size2 = pdfPageBase2.Size;
															pdfSection4 = templateDocument.Sections.Add();
															pdfSection4.PageSettings.Margins.ᜀ(0f);
															num12 = 1f;
															num7 = 1f;
															num = 5;
															continue;
														}
														default:
															num = 21;
															continue;
														}
														break;
													}
													case 17:
													{
														if (!enumerator2.MoveNext())
														{
															num = 7;
															continue;
														}
														pdfPageBase2 = (PdfPageBase)enumerator2.Current;
														pdfNewPage = null;
														pdfGraphicsState = null;
														FitToPageType fitToPageType = this.FitToPage;
														num = 16;
														continue;
													}
													case 18:
														goto IL_07E1;
													case 19:
														switch ((1 == 1) ? 1 : 0)
														{
														case 0:
														case 2:
															goto IL_07C4;
														default:
															if (false)
															{
															}
															pdfNewPage.Canvas.ScaleTransform(num4, num4);
															num = 11;
															continue;
														}
														break;
													case 20:
													{
														SizeF size2;
														num12 = num3 / size2.Width;
														num = 0;
														continue;
													}
													case 21:
														num = 4;
														continue;
													}
													goto IL_0394;
													IL_05AE:
													num4 = Math.Min(num12, num7);
													pdfNewPage = pdfSection4.Pages.Add();
													pdfGraphicsState = pdfNewPage.Canvas.Save();
													pdfNewPage.Canvas.TranslateTransform(left, top);
													num = 15;
													continue;
													IL_0645:
													pdfNewPage.Canvas.Save();
													pdfNewPage.Canvas.ScaleTransform(num9, num11);
													RectangleF rectangleF = new RectangleF(PointF.Empty, pdfPageBase2.Size);
													pdfPageBase2.CreateTemplate().Draw(pdfNewPage, rectangleF, converterSettings.EmbedFonts);
													pdfNewPage.Canvas.Restore();
													pdfNewPage.Canvas.Restore(pdfGraphicsState);
													Worksheet worksheet = this.\u1716[num13];
													this.ᜀ(pdfNewPage, worksheet, margins, num4, num13 + 1, count);
													num13++;
													num = 3;
													continue;
													IL_06DC:
													num = 8;
													continue;
													IL_0707:
													num = 17;
													continue;
													IL_0394:
													goto IL_0707;
													IL_07C4:
													num = 13;
												}
												IL_07E1:
												goto IL_087E;
											}
											finally
											{
												for (;;)
												{
													IDisposable disposable2 = enumerator2 as IDisposable;
													num = 2;
													for (;;)
													{
														switch (num)
														{
														case 0:
															disposable2.Dispose();
															num = 1;
															continue;
														case 1:
															goto IL_082C;
														case 2:
															if (disposable2 != null)
															{
																num = 0;
																continue;
															}
															goto IL_082E;
														}
														break;
													}
												}
												IL_082C:
												IL_082E:;
											}
											goto IL_082F;
											IL_087E:
											num = 1;
											continue;
											IL_084E:
											num13 = 0;
											count = pdfDocument2.Pages.Count;
											enumerator2 = pdfDocument2.Pages.GetEnumerator();
											num = 4;
										}
									}
									IL_088A:;
								}
								finally
								{
									num = 0;
									for (;;)
									{
										switch (num)
										{
										case 1:
											goto IL_08C9;
										case 2:
											((IDisposable)memoryStream).Dispose();
											num = 1;
											continue;
										}
										if (memoryStream == null)
										{
											break;
										}
										num = 2;
									}
									IL_08C9:;
								}
								goto IL_0061;
							}
							finally
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										((IDisposable)pdfDocument).Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_090E;
									}
									if (pdfDocument == null)
									{
										break;
									}
									num = 0;
								}
								IL_090E:;
							}
							goto IL_0911;
							IL_0061:
							if (true)
							{
							}
							converterSettings.TemplateDocument = templateDocument;
							num = 4;
							continue;
						case 4:
							if (converterSettings.ExportDocumentProperties)
							{
								num = 5;
								continue;
							}
							goto IL_09F7;
						case 5:
							this.ᜀ(templateDocument);
							num = 2;
							continue;
						case 6:
							goto IL_093E;
						}
						break;
						IL_0911:
						converterSettings = PdfConverterSettings.Default;
						num = 6;
						continue;
						IL_093E:
						templateDocument = converterSettings.TemplateDocument;
						margins = templateDocument.PageSettings.Margins;
						left = margins.Left;
						top = margins.Top;
						float right = margins.Right;
						float bottom = margins.Bottom;
						num10 = templateDocument.PageSettings.Height - top - bottom;
						num2 = this.ᜍ.ConvertToPixels(num10, this.ᜉ.PageSettings.Unit);
						num11 = num10 / num2;
						num8 = templateDocument.PageSettings.Width - left - right;
						num3 = this.ᜍ.ConvertToPixels(num8, this.ᜉ.PageSettings.Unit);
						num9 = num8 / num3;
						pdfDocument = new PdfDocument();
						num = 3;
					}
				}
				IL_0939:
				IL_09F7:
				this.ᜀ(this.ᜆ, templateDocument);
				this.ᜀ(true);
				return templateDocument;
			}
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000099B8 File Offset: 0x00007BB8
		private spr\u1719[] ᜂ(Worksheet A_0)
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
				if (this.\u1717.ContainsKey(A_0))
				{
					return this.\u1717[A_0];
				}
				break;
			}
			if (true)
			{
			}
			spr\u1719[] array = spr\u1719.ᜀ(A_0);
			this.\u1717[A_0] = array;
			return array;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00009A28 File Offset: 0x00007C28
		private void ᜀ(PdfPageBase A_0, Worksheet A_1, PdfMargins A_2, float A_3, int A_4, int A_5)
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
				switch (0)
				{
				default:
					for (;;)
					{
						if (true)
						{
						}
						spr\u1719[] array = this.ᜂ(A_1);
						float num = this.ᜍ.ConvertUnits((float)A_1.PageSetup.HeaderMarginInch, PdfGraphicsUnit.Inch, PdfGraphicsUnit.Point);
						float num2 = this.ᜍ.ConvertUnits((float)A_1.PageSetup.FooterMarginInch, PdfGraphicsUnit.Inch, PdfGraphicsUnit.Point);
						int num3 = 6;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (array[1].ᜂ() != null)
								{
									num3 = 17;
									continue;
								}
								goto IL_00E6;
							case 1:
								if (array[0].ᜀ() != null)
								{
									num3 = 3;
									continue;
								}
								goto IL_0468;
							case 2:
							{
								float num4 = A_0.Size.Width - A_2.Right;
								float num5 = A_0.Size.Height - num2;
								PointF pointF = new PointF(num4, num5);
								PdfStringFormat pdfStringFormat = new PdfStringFormat
								{
									Alignment = PdfTextAlignment.Right,
									LineAlignment = PdfVerticalAlignment.Bottom
								};
								this.ᜀ(A_0.Canvas, pointF, array[1].ᜁ(), A_3, A_4, A_5, pdfStringFormat);
								num3 = 4;
								continue;
							}
							case 3:
							{
								float num6 = (A_0.Size.Width - A_2.Left - A_2.Right) / 2f + A_2.Left;
								float num7 = num;
								PointF pointF2 = new PointF(num6, num7);
								PdfStringFormat pdfStringFormat2 = new PdfStringFormat
								{
									Alignment = PdfTextAlignment.Center,
									LineAlignment = PdfVerticalAlignment.Top
								};
								this.ᜀ(A_0.Canvas, pointF2, array[0].ᜀ(), A_3, A_4, A_5, pdfStringFormat2);
								num3 = 16;
								continue;
							}
							case 4:
								goto IL_0302;
							case 5:
								if (array[1].ᜀ() != null)
								{
									num3 = 9;
									continue;
								}
								goto IL_016B;
							case 6:
								if (array[0].ᜂ() != null)
								{
									num3 = 12;
									continue;
								}
								goto IL_0141;
							case 7:
								if (array[1].ᜁ() != null)
								{
									num3 = 2;
									continue;
								}
								return;
							case 8:
								goto IL_0141;
							case 9:
							{
								float num8 = (A_0.Size.Width - A_2.Left - A_2.Right) / 2f + A_2.Left;
								float num9 = A_0.Size.Height - num2;
								PointF pointF3 = new PointF(num8, num9);
								PdfStringFormat pdfStringFormat3 = new PdfStringFormat
								{
									Alignment = PdfTextAlignment.Center,
									LineAlignment = PdfVerticalAlignment.Bottom
								};
								this.ᜀ(A_0.Canvas, pointF3, array[1].ᜀ(), A_3, A_4, A_5, pdfStringFormat3);
								num3 = 11;
								continue;
							}
							case 10:
							{
								float num10 = A_0.Size.Width - A_2.Right;
								float num11 = num;
								PointF pointF4 = new PointF(num10, num11);
								PdfStringFormat pdfStringFormat4 = new PdfStringFormat
								{
									Alignment = PdfTextAlignment.Right,
									LineAlignment = PdfVerticalAlignment.Top
								};
								this.ᜀ(A_0.Canvas, pointF4, array[0].ᜁ(), A_3, A_4, A_5, pdfStringFormat4);
								num3 = 14;
								continue;
							}
							case 11:
								goto IL_016B;
							case 12:
							{
								float left = A_2.Left;
								float num12 = num;
								PointF pointF5 = new PointF(left, num12);
								PdfStringFormat pdfStringFormat5 = new PdfStringFormat
								{
									Alignment = PdfTextAlignment.Left,
									LineAlignment = PdfVerticalAlignment.Top
								};
								this.ᜀ(A_0.Canvas, pointF5, array[0].ᜂ(), A_3, A_4, A_5, pdfStringFormat5);
								num3 = 8;
								continue;
							}
							case 13:
								goto IL_00E6;
							case 14:
								goto IL_011A;
							case 15:
								if (array[0].ᜁ() != null)
								{
									num3 = 10;
									continue;
								}
								goto IL_011A;
							case 16:
								goto IL_0468;
							case 17:
							{
								float left2 = A_2.Left;
								float num13 = A_0.Size.Height - num2;
								PointF pointF6 = new PointF(left2, num13);
								PdfStringFormat pdfStringFormat6 = new PdfStringFormat
								{
									Alignment = PdfTextAlignment.Left,
									LineAlignment = PdfVerticalAlignment.Bottom
								};
								this.ᜀ(A_0.Canvas, pointF6, array[1].ᜂ(), A_3, A_4, A_5, pdfStringFormat6);
								num3 = 13;
								continue;
							}
							}
							break;
							IL_00E6:
							num3 = 5;
							continue;
							IL_011A:
							num3 = 0;
							continue;
							IL_0141:
							num3 = 1;
							continue;
							IL_016B:
							num3 = 7;
							continue;
							IL_0468:
							num3 = 15;
						}
					}
					IL_0302:
					break;
				}
				break;
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00009EC8 File Offset: 0x000080C8
		private void ᜀ(PdfCanvas A_0, PointF A_1, sprṶ A_2, float A_3, int A_4, int A_5, PdfStringFormat A_6)
		{
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				for (;;)
				{
					stringBuilder = new StringBuilder();
					List<sprḧ>.Enumerator enumerator = A_2.ᜀ().GetEnumerator();
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							try
							{
								num = 0;
								for (;;)
								{
									sprᴘ sprᴘ;
									switch (num)
									{
									case 1:
									{
										if (!enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										sprḧ sprḧ = enumerator.Current;
										num = 11;
										continue;
									}
									case 2:
										num = 9;
										continue;
									case 3:
										goto IL_00F9;
									case 4:
										goto IL_00F9;
									case 5:
										goto IL_00F9;
									case 6:
									{
										sprḧ sprḧ;
										sprᴘ = sprḧ as sprᴘ;
										HFFieldType hffieldType = sprᴘ.ᜂ();
										num = 8;
										continue;
									}
									case 8:
									{
										HFFieldType hffieldType;
										switch (hffieldType)
										{
										case HFFieldType.PageNumber:
											sprᴘ.ᜀ(A_4.ToString());
											num = 5;
											continue;
										case HFFieldType.NumberOfPages:
											sprᴘ.ᜀ(A_5.ToString());
											num = 3;
											continue;
										default:
											num = 10;
											continue;
										}
										break;
									}
									case 9:
										goto IL_01C4;
									case 10:
										num = 4;
										continue;
									case 11:
									{
										sprḧ sprḧ;
										if (sprḧ is sprᴘ)
										{
											num = 6;
											continue;
										}
										break;
									}
									}
									goto IL_00D3;
									IL_00F9:
									stringBuilder.Append(sprᴘ.ᜁ());
									num = 7;
									continue;
									IL_0111:
									num = 1;
									continue;
									IL_00D3:
									goto IL_0111;
								}
								IL_01C4:
								goto IL_0040;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							goto IL_01D7;
							IL_0040:
							num = 2;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0049;
							}
							goto Block_2;
						case 2:
							goto IL_0049;
						}
						break;
						IL_0049:
						if (A_3 == 1f)
						{
							goto IL_0221;
						}
						num = 1;
					}
				}
				Block_2:
				if (true)
				{
				}
				if (false)
				{
				}
				IL_01D7:
				A_0.Save();
				A_0.TranslateTransform(A_1.X, A_1.Y);
				A_0.ScaleTransform(A_3, A_3);
				A_0.DrawString(stringBuilder.ToString(), this.DefaultPdfFont, PdfBrushes.Black, PointF.Empty, A_6);
				A_0.Restore();
				return;
				IL_0221:
				A_0.DrawString(stringBuilder.ToString(), this.DefaultPdfFont, PdfBrushes.Black, A_1, A_6);
				return;
			}
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000A12C File Offset: 0x0000832C
		private PdfPen ᜁ(IBorder A_0)
		{
			switch (0)
			{
			default:
			{
				PdfPen pdfPen;
				for (;;)
				{
					pdfPen = new PdfPen(this.ᜀ(A_0.Color), this.ᜀ(A_0));
					LineStyleType lineStyle = A_0.LineStyle;
					int num = 10;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return pdfPen;
						case 1:
							num = 8;
							continue;
						case 2:
							goto IL_01A9;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0202;
							default:
								goto IL_0224;
							}
							break;
						case 4:
							goto IL_01D8;
						case 5:
							goto IL_013A;
						case 6:
							goto IL_0169;
						case 7:
							goto IL_0122;
						case 8:
							goto IL_017A;
						case 9:
							return pdfPen;
						case 10:
							switch (lineStyle)
							{
							case LineStyleType.Thin:
							case LineStyleType.Medium:
							case LineStyleType.Thick:
							case LineStyleType.Double:
								pdfPen.DashStyle = PdfDashStyle.Solid;
								num = 5;
								continue;
							case LineStyleType.Dashed:
								pdfPen.DashStyle = PdfDashStyle.Custom;
								pdfPen.DashPattern = new float[] { 4f, 4f };
								num = 9;
								continue;
							case LineStyleType.Dotted:
								pdfPen.DashStyle = PdfDashStyle.Custom;
								pdfPen.DashPattern = new float[] { 2f, 4f };
								goto IL_0202;
							case LineStyleType.Hair:
								pdfPen.DashStyle = PdfDashStyle.Custom;
								pdfPen.DashPattern = new float[] { 1f, 4f };
								num = 0;
								continue;
							case LineStyleType.MediumDashed:
								pdfPen.DashStyle = PdfDashStyle.Custom;
								pdfPen.DashPattern = new float[] { 6f, 3f };
								num = 7;
								continue;
							case LineStyleType.DashDot:
								pdfPen.DashStyle = PdfDashStyle.Custom;
								pdfPen.DashPattern = new float[] { 6f, 4f, 2f, 4f };
								num = 2;
								continue;
							case LineStyleType.MediumDashDot:
								pdfPen.DashStyle = PdfDashStyle.Custom;
								pdfPen.DashPattern = new float[] { 4f, 2f, 1f, 2f };
								num = 11;
								continue;
							case LineStyleType.DashDotDot:
								pdfPen.DashStyle = PdfDashStyle.Custom;
								pdfPen.DashPattern = new float[] { 6f, 4f, 2f, 4f, 2f, 4f };
								num = 6;
								continue;
							case LineStyleType.MediumDashDotDot:
								pdfPen.DashStyle = PdfDashStyle.Custom;
								pdfPen.DashPattern = new float[] { 4f, 2f, 1f, 2f, 1f, 2f };
								num = 4;
								continue;
							default:
								num = 1;
								continue;
							}
							break;
						case 11:
							goto IL_00E8;
						}
						break;
						IL_0202:
						num = 3;
					}
				}
				IL_00E8:
				IL_0122:
				IL_013A:
				IL_0169:
				IL_017A:
				IL_01A9:
				IL_01D8:
				return pdfPen;
				IL_0224:
				if (false)
				{
				}
				if (true)
				{
				}
				return pdfPen;
			}
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000A3EC File Offset: 0x000085EC
		public void Dispose()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜆ.Dispose();
					num = 1;
					continue;
				case 1:
					return;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0089;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 3:
					if (true)
					{
					}
					break;
				case 4:
					if (this.ᜆ != null)
					{
						goto IL_0089;
					}
					return;
				}
				if (this.\u171B)
				{
					num = 2;
					continue;
				}
				break;
				IL_0089:
				num = 0;
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000A48C File Offset: 0x0000868C
		private void ᜀ(spr\u192F A_0, RectangleF A_1, PdfCanvas A_2)
		{
			int num = 11;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					PdfBrush pdfBrush = new PdfSolidBrush(A_0.ᜰ());
					A_2.DrawRectangle(pdfBrush, A_1);
					if (true)
					{
					}
					num = 3;
					continue;
				}
				case 1:
				{
					ExcelPatternType excelPatternType;
					if (excelPatternType != ExcelPatternType.Solid)
					{
						num = 12;
						continue;
					}
					PdfBrush pdfBrush = new PdfSolidBrush(this.ᜀ(A_0.ᜰ()));
					A_2.DrawRectangle(pdfBrush, A_1);
					num = 7;
					continue;
				}
				case 2:
					goto IL_005D;
				case 3:
					goto IL_00EF;
				case 4:
				{
					ExcelPatternType excelPatternType;
					if (excelPatternType != ExcelPatternType.Gradient)
					{
						num = 10;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005D;
					default:
						if (false)
						{
						}
						this.ᜎ.ᜀ(A_0, A_1, A_2);
						num = 6;
						continue;
					}
					break;
				}
				case 5:
					if (A_1.Width > 0f)
					{
						num = 8;
						continue;
					}
					return;
				case 6:
					goto IL_00EF;
				case 7:
					goto IL_00EF;
				case 8:
				{
					A_0.ᜤ();
					ExcelPatternType excelPatternType = A_0.ᜤ();
					num = 1;
					continue;
				}
				case 9:
					return;
				case 10:
					num = 0;
					continue;
				case 12:
					num = 4;
					continue;
				}
				if (A_1.Height > 0f)
				{
					num = 2;
					continue;
				}
				break;
				IL_005D:
				num = 5;
				continue;
				IL_00EF:
				num = 9;
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000A628 File Offset: 0x00008828
		private void ᜀ(XlsRange A_0, RectangleF A_1, PdfCanvas A_2)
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
			spr\u192F spr_u192F = ((A_0.Style as CellStyle).Wrapped as spr\u21A0).Wrapped;
			spr_u192F = this.ᜃ.ᜀ(A_0, spr_u192F);
			spr_u192F = this.\u1718.ᜀ(A_0, spr_u192F);
			this.ᜀ(spr_u192F, A_1, A_2);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000A6A4 File Offset: 0x000088A4
		private void ᜀ(Worksheet A_0, int A_1, int A_2, int A_3, int A_4, PdfCanvas A_5, sprᱥ A_6, sprᱥ A_7, PdfConverter.ᜀ A_8)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u24F1 spr_u24F = new spr\u24F1(A_0.AppImplementation, A_0);
					int num = A_1;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int num3;
							if (num3 > 0)
							{
								goto IL_00F7;
							}
							goto IL_0066;
						}
						case 1:
							goto IL_0105;
						case 2:
							goto IL_0151;
						case 3:
						{
							if (num > A_3)
							{
								num2 = 9;
								continue;
							}
							int num4 = A_6.ᜀ(A_1, num - 1);
							int num3 = A_6.ᜀ(num);
							num2 = 0;
							continue;
						}
						case 4:
						{
							int num5 = A_2;
							num2 = 2;
							continue;
						}
						case 5:
							goto IL_0105;
						case 6:
							goto IL_0151;
						case 7:
							goto IL_0066;
						case 8:
						{
							int num5;
							if (num5 > A_4)
							{
								num2 = 7;
								continue;
							}
							int num6 = A_7.ᜀ(A_2, num5 - 1);
							spr_u24F.ᜀ(num, num5);
							int num7 = A_7.ᜀ(num5);
							int num3;
							int num4;
							RectangleF rectangleF = new Rectangle(num6, num4, num7, num3);
							A_8(spr_u24F, rectangleF, A_5);
							num5++;
							num2 = 6;
							continue;
						}
						case 9:
							return;
						}
						break;
						IL_0066:
						num++;
						num2 = 5;
						continue;
						IL_00F7:
						num2 = 4;
						continue;
						IL_0105:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F7;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						IL_0151:
						if (true)
						{
						}
						num2 = 8;
					}
				}
				return;
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000A830 File Offset: 0x00008A30
		private void ᜁ(IBorders A_0, IBorder A_1, float A_2, float A_3, float A_4, float A_5, PdfCanvas A_6, XlsRange A_7)
		{
			for (;;)
			{
				LineStyleType lineStyle = A_1.LineStyle;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0068;
					case 1:
						if (lineStyle != LineStyleType.SlantedDashDot)
						{
							num = 5;
							continue;
						}
						goto IL_0080;
					case 2:
						if (lineStyle != LineStyleType.None)
						{
							num = 3;
							continue;
						}
						return;
					case 3:
						if (true)
						{
						}
						num = 6;
						continue;
					case 4:
						num = 1;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004C;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 6:
						if (lineStyle != LineStyleType.Double)
						{
							num = 4;
							continue;
						}
						goto IL_004C;
					}
					break;
				}
			}
			IL_004C:
			this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7);
			return;
			IL_0068:
			this.ᜀ(A_1, A_2, A_3, A_4, A_5, A_6);
			return;
			IL_0080:
			this.ᜁ(A_1, A_2, A_3, A_4, A_5, A_6);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000A924 File Offset: 0x00008B24
		private void ᜀ(IBorders A_0, RectangleF A_1, PdfCanvas A_2, XlsRange A_3)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IBorder border = A_0[BordersLineType.EdgeLeft];
					this.ᜁ(A_0, border, A_1.Left, A_1.Top, A_1.Left, A_1.Bottom, A_2, A_3);
					border = A_0[BordersLineType.EdgeRight];
					int num = 21;
					for (;;)
					{
						bool flag;
						int num2;
						int num3;
						IXLSRange mergeArea;
						switch (num)
						{
						case 0:
						{
							IBorder border2;
							if (border2.LineStyle == LineStyleType.Double)
							{
								num = 3;
								continue;
							}
							goto IL_02DD;
						}
						case 1:
							num = 23;
							continue;
						case 2:
							goto IL_02B0;
						case 3:
							flag = false;
							num = 11;
							continue;
						case 4:
						{
							IBorder border3;
							border = border3;
							goto IL_021B;
						}
						case 5:
							goto IL_013C;
						case 6:
							if (border.ShowDiagonalLine)
							{
								num = 25;
								continue;
							}
							goto IL_02B0;
						case 7:
							num2 = A_3.LastRow;
							goto IL_038B;
						case 8:
						{
							XlsRange xlsRange = this.ᜏ.Range[num3 + 1, A_3.Column];
							int extendedFormatIndex = (int)xlsRange.ExtendedFormatIndex;
							spr\u192F spr_u192F = xlsRange.Workbook.InnerExtFormats.ᜁ(extendedFormatIndex);
							spr_u192F = this.\u1718.ᜀ(xlsRange, spr_u192F);
							IBorder border4 = spr_u192F.ᜪ()[BordersLineType.EdgeTop];
							num = 24;
							continue;
						}
						case 9:
							if (mergeArea != null)
							{
								num = 13;
								continue;
							}
							if (true)
							{
							}
							num = 7;
							continue;
						case 10:
							if (border.ShowDiagonalLine)
							{
								num = 18;
								continue;
							}
							return;
						case 11:
							goto IL_02DD;
						case 12:
							return;
						case 13:
							num = 30;
							continue;
						case 14:
							num = 22;
							continue;
						case 15:
						{
							IBorder border3;
							if (border3.LineStyle != LineStyleType.None)
							{
								num = 4;
								continue;
							}
							goto IL_013C;
						}
						case 16:
						{
							XlsRange xlsRange2 = this.ᜏ.Range[num3 + 1, A_3.Column];
							int extendedFormatIndex2 = (int)xlsRange2.ExtendedFormatIndex;
							spr\u192F spr_u192F2 = xlsRange2.Workbook.InnerExtFormats.ᜁ(extendedFormatIndex2);
							IBorder border2 = spr_u192F2.ᜪ()[BordersLineType.EdgeTop];
							num = 0;
							continue;
						}
						case 17:
						{
							IBorder border4;
							border = border4;
							num = 19;
							continue;
						}
						case 18:
							this.ᜁ(A_0, border, A_1.Left, A_1.Bottom, A_1.Right, A_1.Top, A_2, A_3);
							num = 12;
							continue;
						case 19:
							goto IL_04FA;
						case 20:
						{
							XlsRange xlsRange3 = this.ᜏ.Range[A_3.Row, A_3.Column + 1];
							int extendedFormatIndex3 = (int)xlsRange3.ExtendedFormatIndex;
							spr\u192F spr_u192F3 = xlsRange3.Workbook.InnerExtFormats.ᜁ(extendedFormatIndex3);
							spr_u192F3 = this.\u1718.ᜀ(xlsRange3, spr_u192F3);
							IBorder border3 = spr_u192F3.ᜪ()[BordersLineType.EdgeLeft];
							num = 15;
							continue;
						}
						case 21:
							if (border.LineStyle == LineStyleType.None)
							{
								num = 14;
								continue;
							}
							goto IL_013C;
						case 22:
							if (A_3.Column == this.ᜐ.LastColumn)
							{
								num = 20;
								continue;
							}
							goto IL_013C;
						case 23:
							if (A_3.Row == this.ᜐ.LastRow)
							{
								num = 8;
								continue;
							}
							goto IL_04FA;
						case 24:
						{
							IBorder border4;
							if (border4.LineStyle != LineStyleType.None)
							{
								num = 17;
								continue;
							}
							goto IL_04FA;
						}
						case 25:
							this.ᜁ(A_0, border, A_1.Left, A_1.Top, A_1.Right, A_1.Bottom, A_2, A_3);
							num = 2;
							continue;
						case 26:
							goto IL_01C2;
						case 27:
							if (flag)
							{
								num = 29;
								continue;
							}
							goto IL_01C2;
						case 28:
							if (border.LineStyle == LineStyleType.None)
							{
								num = 1;
								continue;
							}
							goto IL_04FA;
						case 29:
							border = A_0[BordersLineType.EdgeBottom];
							num = 28;
							continue;
						case 30:
							num2 = A_3.MergeArea.LastRow;
							goto IL_038B;
						case 31:
							if (num3 < this.ᜐ.LastRow)
							{
								num = 16;
								continue;
							}
							goto IL_02DD;
						}
						break;
						IL_013C:
						this.ᜁ(A_0, border, A_1.Right, A_1.Top, A_1.Right, A_1.Bottom, A_2, A_3);
						border = A_0[BordersLineType.EdgeTop];
						this.ᜁ(A_0, border, A_1.Left, A_1.Top, A_1.Right, A_1.Top, A_2, A_3);
						flag = true;
						mergeArea = A_3.MergeArea;
						num = 9;
						continue;
						IL_01C2:
						border = A_0[BordersLineType.DiagonalDown];
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_021B:
							num = 5;
							continue;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						IL_02B0:
						border = A_0[BordersLineType.DiagonalUp];
						num = 10;
						continue;
						IL_02DD:
						num = 27;
						continue;
						IL_038B:
						num3 = num2;
						num = 31;
						continue;
						IL_04FA:
						this.ᜁ(A_0, border, A_1.Left, A_1.Bottom, A_1.Right, A_1.Bottom, A_2, A_3);
						num = 26;
					}
				}
				return;
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000AEA8 File Offset: 0x000090A8
		private void ᜀ(spr\u24F1 A_0, RectangleF A_1, RectangleF A_2, PdfCanvas A_3)
		{
			int num = 3;
			for (;;)
			{
				IL_0009:
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_3 != null)
						{
							goto IL_00A2;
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
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0034;
					case 2:
						goto IL_0084;
					}
					if (A_0 == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
				}
			}
			IL_0034:
			throw new ArgumentNullException(SheetFinishedEventHandler.b("\ud9b9\ud9bb튽겿", num));
			IL_0084:
			if (true)
			{
			}
			throw new ArgumentNullException(SheetFinishedEventHandler.b("\uddb9캻\udfbd낿\uaac1귃ꗅ믇", num));
			IL_00A2:
			int extendedFormatIndex = (int)A_0.ExtendedFormatIndex;
			spr\u192F spr_u192F = A_0.Workbook.InnerExtFormats.ᜁ(extendedFormatIndex);
			this.ᜀ(spr_u192F, A_0, A_1, A_2, A_3);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000AF7C File Offset: 0x0000917C
		private void ᜂ(spr\u192F A_0, XlsRange A_1, string A_2, PdfTrueTypeFont A_3, PdfBrush A_4, RectangleF A_5, RectangleF A_6, PdfStringFormat A_7, PdfCanvas A_8)
		{
			switch (0)
			{
			default:
			{
				int num = 5;
				PdfMetafile pdfMetafile;
				float num3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_029B;
					default:
					{
						if (false)
						{
						}
						PdfVerticalAlignment lineAlignment;
						switch (num)
						{
						case 0:
						{
							long num2;
							pdfMetafile = (PdfMetafile)PdfImage.FromImage(this.\u171C[num2]);
							num = 2;
							continue;
						}
						case 1:
							switch (lineAlignment)
							{
							case PdfVerticalAlignment.Middle:
								num3 = (A_6.Height - (float)pdfMetafile.Height) / 2f;
								num = 6;
								continue;
							case PdfVerticalAlignment.Bottom:
								num3 = A_6.Height - (float)pdfMetafile.Height;
								num = 3;
								continue;
							default:
								num = 14;
								continue;
							}
							break;
						case 2:
							goto IL_01D5;
						case 3:
							goto IL_0133;
						case 4:
						{
							long num2;
							if (this.\u171C.ContainsKey(num2))
							{
								num = 0;
								continue;
							}
							pdfMetafile = (PdfMetafile)PdfImage.FromRtf(A_1.RichText.RtfText, A_6.Width * 72f / 96f, PdfImageType.Metafile, A_7);
							num = 12;
							continue;
						}
						case 6:
							goto IL_0159;
						case 7:
							goto IL_00A2;
						case 8:
							num = 9;
							continue;
						case 9:
							if (A_2.Trim().Length > 0)
							{
								num = 10;
								continue;
							}
							goto IL_029B;
						case 10:
						{
							pdfMetafile = null;
							long num2 = (long)(A_1.Row | A_1.Column);
							num = 4;
							continue;
						}
						case 11:
							if (A_1.HasRichText)
							{
								num = 8;
								continue;
							}
							goto IL_029B;
						case 12:
							goto IL_01D5;
						case 13:
							return;
						case 14:
							num = 7;
							continue;
						}
						if (true)
						{
						}
						if (string.IsNullOrEmpty(A_2))
						{
							num = 13;
							break;
						}
						num = 11;
						break;
						IL_01D5:
						PdfMetafileLayoutFormat pdfMetafileLayoutFormat = new PdfMetafileLayoutFormat();
						pdfMetafileLayoutFormat.SplitTextLines = true;
						A_8.Save();
						A_8.SetClip(A_6);
						A_8.TranslateTransform(A_6.X, A_6.Y);
						float num4 = 1.3333334f;
						A_8.ScaleTransform(num4, num4);
						num3 = 0f;
						A_0.ᝏ();
						lineAlignment = A_7.LineAlignment;
						num = 1;
						break;
					}
					}
				}
				return;
				IL_00A2:
				IL_0133:
				IL_0159:
				num3 = num3 * 72f / 96f;
				pdfMetafile.Draw(A_8, 0f, num3);
				A_8.Restore();
				return;
				IL_029B:
				A_3 = this.ᜀ(A_3);
				this.ᜁ(A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8);
				return;
			}
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000B244 File Offset: 0x00009444
		private void ᜁ(spr\u192F A_0, XlsRange A_1, string A_2, PdfTrueTypeFont A_3, PdfBrush A_4, RectangleF A_5, RectangleF A_6, PdfStringFormat A_7, PdfCanvas A_8)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					A_8.Save();
					A_8.SetClip(A_6);
					int num = 8;
					for (;;)
					{
						float num2;
						RectangleF rectangleF;
						float num5;
						SizeF sizeF2;
						float num6;
						float num7;
						PdfVerticalAlignment lineAlignment2;
						float num8;
						float num9;
						PdfVerticalAlignment lineAlignment3;
						switch (num)
						{
						case 0:
							goto IL_01CE;
						case 1:
							goto IL_053F;
						case 2:
						{
							SizeF sizeF = A_3.MeasureString(A_2, A_7);
							num = 26;
							continue;
						}
						case 3:
							goto IL_05D6;
						case 4:
							goto IL_0195;
						case 5:
							num = 24;
							continue;
						case 6:
						{
							SizeF sizeF;
							float num3;
							num2 = num3 / sizeF.Width;
							float num4 = sizeF.Height * num2;
							rectangleF = new RectangleF(PointF.Empty, sizeF);
							num5 = A_6.Height - num4;
							PdfVerticalAlignment lineAlignment = A_7.LineAlignment;
							num = 9;
							continue;
						}
						case 7:
							goto IL_05D6;
						case 8:
						{
							if (true)
							{
							}
							if (A_7.WordWrap == PdfWordWrapType.None)
							{
								num = 10;
								continue;
							}
							sizeF2 = A_3.MeasureString(A_2, A_6.Width, A_7);
							num6 = 0f;
							num7 = 0f;
							PdfTextAlignment alignment = A_7.Alignment;
							num = 37;
							continue;
						}
						case 9:
						{
							PdfVerticalAlignment lineAlignment;
							switch (lineAlignment)
							{
							case PdfVerticalAlignment.Top:
								num5 = 0f;
								num = 11;
								continue;
							case PdfVerticalAlignment.Middle:
								num5 /= 2f;
								num = 36;
								continue;
							default:
								num = 40;
								continue;
							}
							break;
						}
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03E4;
							default:
							{
								if (false)
								{
								}
								bool flag = false;
								SizeF sizeF = SizeF.Empty;
								float num3 = A_5.Width - this.ᜀ(A_0);
								num = 18;
								continue;
							}
							}
							break;
						case 11:
							goto IL_0434;
						case 12:
							switch (lineAlignment2)
							{
							case PdfVerticalAlignment.Top:
								num8 = 0f;
								num = 1;
								continue;
							case PdfVerticalAlignment.Middle:
								num8 = A_6.Height / 2f;
								num = 21;
								continue;
							case PdfVerticalAlignment.Bottom:
								num8 = A_6.Height;
								num = 35;
								continue;
							default:
								num = 5;
								continue;
							}
							break;
						case 13:
						{
							bool flag;
							if (flag)
							{
								num = 6;
								continue;
							}
							num9 = 0f;
							num8 = 0f;
							PdfTextAlignment alignment2 = A_7.Alignment;
							num = 17;
							continue;
						}
						case 14:
							num = 41;
							continue;
						case 15:
							goto IL_0434;
						case 16:
							num = 7;
							continue;
						case 17:
						{
							PdfTextAlignment alignment2;
							switch (alignment2)
							{
							case PdfTextAlignment.Left:
							case PdfTextAlignment.Justify:
								num9 = 0f;
								num = 3;
								continue;
							case PdfTextAlignment.Center:
								num9 = A_6.Width / 2f;
								num = 43;
								continue;
							case PdfTextAlignment.Right:
								num9 = A_6.Width;
								num = 28;
								continue;
							default:
								num = 16;
								continue;
							}
							break;
						}
						case 18:
							if (A_0.ᝏ())
							{
								num = 2;
								continue;
							}
							goto IL_036D;
						case 19:
							goto IL_0195;
						case 20:
							goto IL_02B2;
						case 21:
							goto IL_053F;
						case 22:
							goto IL_02B2;
						case 23:
							goto IL_0195;
						case 24:
							goto IL_053F;
						case 25:
						{
							bool flag = true;
							num = 32;
							continue;
						}
						case 26:
							if (A_5.Left < A_6.Left)
							{
								num = 29;
								continue;
							}
							goto IL_01CE;
						case 27:
							goto IL_02B2;
						case 28:
							goto IL_05D6;
						case 29:
						{
							float num3;
							num3 -= A_6.Left - A_5.Left;
							num = 0;
							continue;
						}
						case 30:
						{
							SizeF sizeF;
							float num3;
							if (sizeF.Width > num3)
							{
								num = 25;
								continue;
							}
							goto IL_036D;
						}
						case 31:
							goto IL_0576;
						case 32:
							goto IL_036D;
						case 33:
							goto IL_0473;
						case 34:
							switch (lineAlignment3)
							{
							case PdfVerticalAlignment.Top:
								num7 = 0f;
								num = 20;
								continue;
							case PdfVerticalAlignment.Middle:
								num7 = (A_6.Height - sizeF2.Height) / 2f;
								num = 22;
								continue;
							case PdfVerticalAlignment.Bottom:
								num7 = A_6.Height - sizeF2.Height;
								num = 27;
								continue;
							default:
								num = 14;
								continue;
							}
							break;
						case 35:
							goto IL_053F;
						case 36:
							goto IL_0434;
						case 37:
						{
							PdfTextAlignment alignment;
							switch (alignment)
							{
							case PdfTextAlignment.Left:
							case PdfTextAlignment.Justify:
								num6 = 0f;
								num = 38;
								continue;
							case PdfTextAlignment.Center:
								num6 = (A_6.Width - sizeF2.Width) / 2f;
								num = 23;
								continue;
							case PdfTextAlignment.Right:
								num6 = A_6.Width - sizeF2.Width;
								num = 19;
								continue;
							default:
								num = 42;
								continue;
							}
							break;
						}
						case 38:
							goto IL_03E4;
						case 39:
							goto IL_02F7;
						case 40:
							num = 15;
							continue;
						case 41:
							goto IL_02B2;
						case 42:
							num = 4;
							continue;
						case 43:
							goto IL_05D6;
						}
						break;
						IL_0195:
						lineAlignment3 = A_7.LineAlignment;
						num = 34;
						continue;
						IL_03E4:
						goto IL_0195;
						IL_01CE:
						num = 30;
						continue;
						IL_02B2:
						RectangleF rectangleF2 = new RectangleF(num6 + A_6.X, num7 + A_6.Y, sizeF2.Width, sizeF2.Height);
						A_8.DrawString(A_2, A_3, A_4, rectangleF2, A_7);
						num = 39;
						continue;
						IL_036D:
						num = 13;
						continue;
						IL_0434:
						num5 = A_6.Top + num5;
						A_8.TranslateTransform(A_6.Left, num5);
						A_8.ScaleTransform(num2, num2);
						A_8.DrawString(A_2, A_3, A_4, rectangleF);
						num = 33;
						continue;
						IL_053F:
						PointF pointF = new PointF(A_6.X + num9, A_6.Y + num8);
						A_8.DrawString(A_2, A_3, A_4, pointF, A_7);
						num = 31;
						continue;
						IL_05D6:
						lineAlignment2 = A_7.LineAlignment;
						num = 12;
					}
				}
				IL_02F7:
				IL_0473:
				IL_0576:
				A_8.Restore();
				return;
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000B8B4 File Offset: 0x00009AB4
		private void ᜀ(spr\u192F A_0, XlsRange A_1, string A_2, PdfTrueTypeFont A_3, PdfBrush A_4, RectangleF A_5, RectangleF A_6, PdfStringFormat A_7, PdfCanvas A_8)
		{
			switch (0)
			{
			default:
			{
				int num = 11;
				float num2;
				PdfTemplate pdfTemplate;
				float num5;
				for (;;)
				{
					PdfTextAlignment alignment;
					float width;
					PdfMetafile pdfMetafile;
					float num4;
					RectangleF rectangleF;
					PdfVerticalAlignment lineAlignment;
					float height;
					switch (num)
					{
					case 0:
						goto IL_042D;
					case 1:
						if (A_0.\u171B() > 90)
						{
							num = 6;
							continue;
						}
						num = 12;
						continue;
					case 2:
						switch (alignment)
						{
						case PdfTextAlignment.Left:
						case PdfTextAlignment.Justify:
							num2 = 0f;
							num = 18;
							continue;
						case PdfTextAlignment.Center:
							num2 = (A_6.Width - width) / 2f;
							num = 24;
							continue;
						case PdfTextAlignment.Right:
							num2 = A_6.Width - width;
							num = 23;
							continue;
						default:
							num = 10;
							continue;
						}
						break;
					case 3:
					{
						float num3 = 1.3333334f;
						pdfTemplate.Graphics.ScaleTransform(num3, num3);
						pdfMetafile.Draw(pdfTemplate.Graphics);
						num = 8;
						continue;
					}
					case 4:
						goto IL_0349;
					case 5:
						goto IL_00C4;
					case 6:
						num = 7;
						continue;
					case 7:
						num4 = (float)(A_0.\u171B() - 90);
						goto IL_0234;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0289;
						default:
							if (false)
							{
							}
							goto IL_010B;
						}
						break;
					case 9:
						num = 14;
						continue;
					case 10:
						num = 5;
						continue;
					case 12:
						num4 = (float)(-(float)A_0.\u171B());
						goto IL_0234;
					case 13:
						goto IL_0344;
					case 14:
						if (A_2.Trim().Length > 0)
						{
							num = 20;
							continue;
						}
						goto IL_03AD;
					case 15:
						goto IL_0349;
					case 16:
						goto IL_01A9;
					case 17:
						if (pdfMetafile != null)
						{
							num = 3;
							continue;
						}
						if (true)
						{
						}
						pdfTemplate.Graphics.DrawString(A_2, A_3, A_4, rectangleF, A_7);
						num = 19;
						continue;
					case 18:
						goto IL_00C4;
					case 19:
						goto IL_010B;
					case 20:
						goto IL_0289;
					case 21:
						switch (lineAlignment)
						{
						case PdfVerticalAlignment.Top:
							num5 = 0f;
							num = 26;
							continue;
						case PdfVerticalAlignment.Middle:
							num5 = (A_6.Height - height) / 2f;
							num = 13;
							continue;
						case PdfVerticalAlignment.Bottom:
							num5 = A_6.Height - height;
							num = 0;
							continue;
						default:
							num = 25;
							continue;
						}
						break;
					case 22:
						return;
					case 23:
						goto IL_00C4;
					case 24:
						goto IL_00C4;
					case 25:
						num = 16;
						continue;
					case 26:
						goto IL_03F6;
					case 27:
						if (A_1.HasRichText)
						{
							num = 9;
							continue;
						}
						goto IL_03AD;
					}
					if (string.IsNullOrEmpty(A_2))
					{
						num = 22;
						continue;
					}
					A_8.Save();
					A_8.SetClip(A_6);
					A_8.TranslateTransform(A_6.X, A_6.Y);
					pdfMetafile = null;
					rectangleF = default(RectangleF);
					num = 1;
					continue;
					IL_00C4:
					lineAlignment = A_7.LineAlignment;
					num = 21;
					continue;
					IL_010B:
					width = pdfTemplate.Width;
					height = pdfTemplate.Height;
					num2 = 0f;
					num5 = 0f;
					alignment = A_7.Alignment;
					num = 2;
					continue;
					IL_0234:
					float num6 = num4;
					float num7 = (float)((double)A_6.Height / Math.Sin((double)Math.Abs(num6) * 3.141592653589793 / 180.0));
					num = 27;
					continue;
					IL_0289:
					string rtfText = A_1.RichText.RtfText;
					float num8 = 1.3333334f;
					num7 = A_6.Width / num8;
					pdfMetafile = (PdfMetafile)PdfImage.FromRtf(rtfText, num7, PdfImageType.Metafile, A_7);
					rectangleF = this.ᜀ(pdfMetafile.InternalImage, A_7);
					num = 15;
					continue;
					IL_0349:
					RectangleF rectangleF2 = this.ᜀ(rectangleF, num6);
					pdfTemplate = new PdfTemplate(rectangleF2.Size);
					pdfTemplate.Graphics.TranslateTransform(-rectangleF2.X, -rectangleF2.Y);
					pdfTemplate.Graphics.RotateTransform(num6);
					num = 17;
					continue;
					IL_03AD:
					A_3 = this.ᜀ(A_3);
					SizeF sizeF = A_3.MeasureString(A_2, num7, A_7);
					rectangleF = new RectangleF(PointF.Empty, sizeF);
					num = 4;
				}
				return;
				IL_01A9:
				IL_0344:
				IL_03F6:
				IL_042D:
				PointF pointF = new PointF(num2, num5);
				pdfTemplate.Draw(A_8, pointF);
				A_8.Restore();
				return;
			}
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000BD68 File Offset: 0x00009F68
		private void ᜀ(spr\u192F A_0, XlsRange A_1, RectangleF A_2, RectangleF A_3, PdfCanvas A_4)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				PdfBrush pdfBrush;
				for (;;)
				{
					IL_0017:
					for (;;)
					{
						A_0 = this.ᜃ.ᜀ(A_1, A_0);
						A_0 = this.\u1718.ᜀ(A_1, A_0);
						int num2 = 15;
						for (;;)
						{
							string text;
							PdfTrueTypeFont pdfTrueTypeFont;
							PdfStringFormat pdfStringFormat;
							IFont font;
							switch (num2)
							{
							case 0:
								num2 = 18;
								continue;
							case 1:
								A_3.Width -= this.ᜂ;
								A_3.Height -= this.ᜂ;
								num2 = 25;
								continue;
							case 2:
								this.ᜀ(A_1, A_3);
								this.ᜂ(A_0, A_1, text, pdfTrueTypeFont, pdfBrush, A_2, A_3, pdfStringFormat, A_4);
								num2 = 5;
								continue;
							case 3:
								num2 = 6;
								continue;
							case 4:
								if (pdfStringFormat.Alignment == PdfTextAlignment.Right)
								{
									num2 = 23;
									continue;
								}
								A_3.X += this.ᜂ;
								A_3.Height -= this.ᜂ;
								this.ᜂ(A_0, A_1, text, pdfTrueTypeFont, pdfBrush, A_2, A_3, pdfStringFormat, A_4);
								num2 = 17;
								continue;
							case 5:
								goto IL_02D3;
							case 6:
								if (pdfStringFormat.Alignment == PdfTextAlignment.Right)
								{
									num2 = 1;
									continue;
								}
								A_3.X += this.ᜂ;
								A_3.Height -= this.ᜂ;
								num2 = 24;
								continue;
							case 7:
								pdfTrueTypeFont = new PdfTrueTypeFont(font.GenerateNativeFont(), this.ᜌ.EmbedFonts);
								num2 = 21;
								continue;
							case 8:
								if (!string.IsNullOrEmpty(text))
								{
									num2 = 7;
									continue;
								}
								goto IL_04D2;
							case 9:
								if (A_0.\u171B() != 255)
								{
									num2 = 12;
									continue;
								}
								goto IL_0185;
							case 10:
							{
								HorizontalAlignType horizontalAlignType;
								switch (horizontalAlignType)
								{
								case HorizontalAlignType.Left:
								{
									float num3;
									A_3 = new RectangleF(A_3.Left + num3, A_3.Top, A_3.Width - num3, A_3.Height);
									num2 = 22;
									continue;
								}
								case HorizontalAlignType.Center:
									goto IL_00DA;
								case HorizontalAlignType.Right:
								{
									float num3;
									A_3 = new RectangleF(A_3.Left, A_3.Top, A_3.Width - num3, A_3.Height);
									num2 = 13;
									continue;
								}
								default:
									num2 = 0;
									continue;
								}
								break;
							}
							case 11:
								if (A_0.\u171B() != 0)
								{
									num2 = 3;
									continue;
								}
								goto IL_0185;
							case 12:
								num2 = 11;
								continue;
							case 13:
								goto IL_00DA;
							case 14:
								goto IL_0270;
							case 15:
								if (A_0.\u171A() > 0)
								{
									num2 = 16;
									continue;
								}
								goto IL_00DA;
							case 16:
							{
								float num3 = this.ᜀ(A_1, A_0.\u171A());
								HorizontalAlignType horizontalAlignType = A_0.ᜋ();
								num2 = 10;
								continue;
							}
							case 17:
								goto IL_0488;
							case 18:
								goto IL_00DA;
							case 19:
							{
								PdfStringFormat pdfStringFormat2 = pdfStringFormat;
								if (A_1.Style == null)
								{
									goto IL_03CF;
								}
								if (A_1.Style.WrapText)
								{
									goto IL_03CF;
								}
								PdfWordWrapType pdfWordWrapType = PdfWordWrapType.None;
								IL_03D2:
								pdfStringFormat2.WordWrap = pdfWordWrapType;
								text = A_1.NumberText;
								text = this.ᜁ(text, A_0.\u171B());
								num2 = 8;
								continue;
								IL_03CF:
								pdfWordWrapType = PdfWordWrapType.Word;
								goto IL_03D2;
							}
							case 20:
								goto IL_0224;
							case 21:
								if (A_1.CellStyleName == SheetFinishedEventHandler.b("\uf6bd릿닁ꇃ듅\ua4c7ꏉꋋꗍ", num))
								{
									num2 = 2;
									continue;
								}
								num2 = 9;
								continue;
							case 22:
								goto IL_00DA;
							case 23:
								A_3.Width -= this.ᜂ;
								A_3.Height -= this.ᜂ;
								this.ᜂ(A_0, A_1, text, pdfTrueTypeFont, pdfBrush, A_2, A_3, pdfStringFormat, A_4);
								num2 = 14;
								continue;
							case 24:
								goto IL_01E9;
							case 25:
								goto IL_01E9;
							}
							break;
							IL_00DA:
							font = A_0.ᜀ();
							pdfBrush = new PdfSolidBrush(this.ᜀ(font.Color));
							pdfStringFormat = new PdfStringFormat();
							pdfStringFormat.Alignment = this.ᜀ(A_0, A_1);
							pdfStringFormat.LineAlignment = this.ᜀ(A_0);
							pdfStringFormat.LineLimit = false;
							pdfStringFormat.NoClip = true;
							num2 = 19;
							continue;
							IL_0185:
							if (true)
							{
							}
							num2 = 4;
							continue;
							IL_01E9:
							this.ᜀ(A_0, A_1, text, pdfTrueTypeFont, pdfBrush, A_2, A_3, pdfStringFormat, A_4);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0017;
							default:
								if (false)
								{
								}
								num2 = 20;
								break;
							}
						}
					}
				}
				IL_0224:
				IL_0270:
				IL_02D3:
				IL_0488:
				IL_04D2:
				pdfBrush = null;
				this.ᜀ(A_0.ᜪ(), A_2, A_4, A_1);
				return;
			}
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000C25C File Offset: 0x0000A45C
		private void ᜀ(Worksheet A_0, int A_1, int A_2, int A_3, int A_4, PdfCanvas A_5, sprᱥ A_6, sprᱥ A_7)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0053:
					spr\u24F1 spr_u24F = new spr\u24F1(A_0.AppImplementation, A_0);
					spr\u24F1 spr_u24F2 = new spr\u24F1(A_0.AppImplementation, A_0);
					int num = A_1;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00EE:
						num2 = 3;
						break;
					default:
						if (false)
						{
						}
						num2 = 13;
						break;
					}
					int num4;
					int num5;
					int num6;
					int num7;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							if (num3 > A_4)
							{
								num2 = 2;
								continue;
							}
							num4 = A_7.ᜀ(A_2, num3 - 1);
							spr_u24F.ᜀ(num, num3);
							num2 = 9;
							continue;
						case 1:
							num3 = A_2;
							num2 = 7;
							continue;
						case 2:
							goto IL_0117;
						case 3:
							goto IL_0166;
						case 4:
							goto IL_017D;
						case 5:
							return;
						case 6:
							if (num5 > 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_0166;
						case 7:
							goto IL_009C;
						case 8:
							goto IL_01C7;
						case 9:
							if (!spr_u24F.HasMerged)
							{
								num2 = 14;
								continue;
							}
							goto IL_0166;
						case 10:
							if (num6 > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0117;
						case 11:
							if (num > A_3)
							{
								num2 = 5;
								continue;
							}
							if (true)
							{
							}
							num7 = A_6.ᜀ(A_1, num - 1);
							num6 = A_6.ᜀ(num);
							num2 = 10;
							continue;
						case 12:
							goto IL_009C;
						case 13:
							goto IL_017D;
						case 14:
							num5 = A_7.ᜀ(num3);
							num2 = 6;
							continue;
						}
						goto IL_0053;
						IL_009C:
						num2 = 0;
						continue;
						IL_0117:
						num++;
						num2 = 4;
						continue;
						IL_0166:
						num3++;
						num2 = 12;
						continue;
						IL_017D:
						num2 = 11;
					}
					IL_01C7:
					RectangleF rectangleF = new Rectangle(num4, num7, num5, num6);
					RectangleF rectangleF2 = this.ᜀ(spr_u24F, rectangleF, A_7, A_2, spr_u24F2);
					this.ᜀ(spr_u24F, rectangleF, rectangleF2, A_5);
					goto IL_00EE;
				}
				return;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000C474 File Offset: 0x0000A674
		private void ᜀ(IBorders A_0, IBorder A_1, float A_2, float A_3, float A_4, float A_5, PdfCanvas A_6, XlsRange A_7)
		{
			PdfPen pdfPen;
			BordersLineType bordersLineType;
			int num2;
			int num3;
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						pdfPen = this.ᜁ(A_1);
						bordersLineType = (A_1 as XlsBorder).BorderIndex;
						BordersLineType bordersLineType2 = bordersLineType;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch (bordersLineType2)
								{
								case BordersLineType.EdgeLeft:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0000;
									default:
										if (false)
										{
										}
										num2 = -1;
										num3 = 0;
										num = 3;
										continue;
									}
									break;
								case BordersLineType.EdgeTop:
									num2 = 0;
									num3 = -1;
									num = 6;
									continue;
								case BordersLineType.EdgeBottom:
									num2 = 0;
									num3 = 1;
									num = 4;
									continue;
								case BordersLineType.EdgeRight:
									num2 = 1;
									num3 = 0;
									num = 1;
									continue;
								default:
									num = 5;
									continue;
								}
								break;
							case 1:
								goto IL_0088;
							case 2:
								goto IL_00CF;
							case 3:
								goto IL_00FD;
							case 4:
								goto IL_010F;
							case 5:
								num = 7;
								continue;
							case 6:
								goto IL_009D;
							case 7:
								if (true)
								{
								}
								num2 = 1;
								num3 = 1;
								num = 2;
								continue;
							}
							break;
						}
					}
					break;
				}
			}
			IL_0088:
			IL_009D:
			IL_00CF:
			IL_00FD:
			IL_010F:
			this.ᜁ(A_6, pdfPen, A_0, bordersLineType, A_2, A_3, A_4, A_5, num2, num3, A_7);
			this.ᜀ(A_6, pdfPen, A_0, bordersLineType, A_2, A_3, A_4, A_5, num2, num3, A_7);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000C5C0 File Offset: 0x0000A7C0
		private void ᜀ(PdfDocument A_0, Worksheet A_1, float A_2, float A_3)
		{
			int num = 2;
			for (;;)
			{
				RectangleF rectangleF = default(RectangleF);
				int num2 = 48;
				for (;;)
				{
					Dictionary<string, string> dictionary;
					switch (num2)
					{
					case 0:
						if (!(A_1.PageSetup.LeftHeader != ""))
						{
							num2 = 14;
							continue;
						}
						goto IL_06D0;
					case 1:
						return;
					case 2:
						goto IL_0530;
					case 3:
						goto IL_0764;
					case 4:
						if (A_1.PageSetup.RightFooter != "")
						{
							num2 = 43;
							continue;
						}
						return;
					case 5:
						num2 = 42;
						continue;
					case 6:
						if (A_1.PageSetup.CenterFooter != "")
						{
							num2 = 27;
							continue;
						}
						goto IL_01F7;
					case 7:
						goto IL_04C9;
					case 8:
						goto IL_012F;
					case 9:
						if (A_1.PageSetup.CenterHeaderImage == null)
						{
							num2 = 21;
							continue;
						}
						goto IL_042F;
					case 10:
						dictionary.Add(SheetFinishedEventHandler.b("視", num), A_1.PageSetup.CenterHeader);
						num2 = 24;
						continue;
					case 11:
						goto IL_0465;
					case 12:
						if (A_1.PageSetup.RightHeaderImage != null)
						{
							num2 = 50;
							continue;
						}
						goto IL_055B;
					case 13:
						if (A_1.PageSetup.RightHeader != "")
						{
							num2 = 49;
							continue;
						}
						goto IL_0530;
					case 14:
						num2 = 44;
						continue;
					case 15:
						num2 = 9;
						continue;
					case 16:
						if (A_1.PageSetup.LeftHeaderImage == null)
						{
							num2 = 29;
							continue;
						}
						goto IL_03F1;
					case 17:
						num2 = 13;
						continue;
					case 18:
						dictionary.Add(SheetFinishedEventHandler.b("\uf5b8", num), A_1.PageSetup.LeftHeader);
						num2 = 7;
						continue;
					case 19:
						if (A_1.PageSetup.RightFooter == null)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02B1;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 20:
						if (A_1.PageSetup.LeftFooterImage == null)
						{
							num2 = 51;
							continue;
						}
						goto IL_03F1;
					case 21:
						num2 = 12;
						continue;
					case 22:
						if (A_1.PageSetup.LeftFooter == null)
						{
							num2 = 35;
							continue;
						}
						goto IL_012F;
					case 23:
						num2 = 30;
						continue;
					case 24:
						goto IL_04FB;
					case 25:
						if (A_1.PageSetup.RightFooter != "")
						{
							num2 = 32;
							continue;
						}
						goto IL_0465;
					case 26:
						if (A_1.PageSetup.LeftHeaderImage == null)
						{
							num2 = 15;
							continue;
						}
						goto IL_042F;
					case 27:
						dictionary.Add(SheetFinishedEventHandler.b("視", num), A_1.PageSetup.CenterFooter);
						num2 = 55;
						continue;
					case 28:
						dictionary.Add(SheetFinishedEventHandler.b("\uebb8", num), A_1.PageSetup.RightHeader);
						num2 = 41;
						continue;
					case 29:
						num2 = 20;
						continue;
					case 30:
						if (A_1.PageSetup.RightFooterImage != null)
						{
							num2 = 53;
							continue;
						}
						goto IL_01CC;
					case 31:
						dictionary.Add(SheetFinishedEventHandler.b("\uf5b8", num), A_1.PageSetup.LeftFooter);
						num2 = 3;
						continue;
					case 32:
						dictionary.Add(SheetFinishedEventHandler.b("\uebb8", num), A_1.PageSetup.RightFooter);
						num2 = 11;
						continue;
					case 33:
						if (A_1.PageSetup.CenterFooterImage == null)
						{
							num2 = 23;
							continue;
						}
						goto IL_03F1;
					case 34:
						num2 = 45;
						continue;
					case 35:
						num2 = 47;
						continue;
					case 36:
						num2 = 16;
						continue;
					case 37:
						goto IL_01CC;
					case 38:
						if (A_1.PageSetup.RightHeader != "")
						{
							num2 = 28;
							continue;
						}
						goto IL_0700;
					case 39:
						num2 = 19;
						continue;
					case 40:
						if (A_1.PageSetup.LeftHeader != "")
						{
							num2 = 18;
							continue;
						}
						goto IL_04C9;
					case 41:
						goto IL_0700;
					case 42:
						goto IL_02B1;
					case 43:
						goto IL_036A;
					case 44:
						if (!(A_1.PageSetup.CenterHeader != ""))
						{
							num2 = 17;
							continue;
						}
						goto IL_06D0;
					case 45:
						if (A_1.PageSetup.CenterHeaderImage == null)
						{
							num2 = 36;
							continue;
						}
						goto IL_03F1;
					case 46:
						if (A_1.PageSetup.CenterHeader != "")
						{
							num2 = 10;
							continue;
						}
						goto IL_04FB;
					case 47:
						if (A_1.PageSetup.CenterFooter == null)
						{
							num2 = 39;
							continue;
						}
						goto IL_012F;
					case 48:
						if (A_1.PageSetup.RightHeaderImage == null)
						{
							num2 = 34;
							continue;
						}
						goto IL_03F1;
					case 49:
						goto IL_06D0;
					case 50:
						goto IL_042F;
					case 51:
						if (true)
						{
						}
						num2 = 33;
						continue;
					case 52:
						num2 = 4;
						continue;
					case 53:
						goto IL_03F1;
					case 54:
						if (A_1.PageSetup.LeftFooter != "")
						{
							num2 = 31;
							continue;
						}
						goto IL_0764;
					case 55:
						goto IL_01F7;
					case 56:
						goto IL_055B;
					case 57:
						if (!(A_1.PageSetup.LeftFooter != ""))
						{
							num2 = 5;
							continue;
						}
						goto IL_036A;
					}
					break;
					IL_012F:
					rectangleF = new RectangleF(0f, 0f, this.ᜉ.PageSettings.Width, 50f);
					PdfPageTemplateElement pdfPageTemplateElement = new PdfPageTemplateElement(rectangleF);
					dictionary = new Dictionary<string, string>();
					num2 = 54;
					continue;
					IL_01CC:
					num2 = 26;
					continue;
					IL_01F7:
					num2 = 25;
					continue;
					IL_02B1:
					if (!(A_1.PageSetup.CenterFooter != ""))
					{
						num2 = 52;
						continue;
					}
					IL_036A:
					this.ᜀ(dictionary, this.ᜉ, A_1, A_2, pdfPageTemplateElement, SheetFinishedEventHandler.b("ﾸ풺튼쮾꓀뇂", num), A_3);
					num2 = 1;
					continue;
					IL_03F1:
					this.ᜀ();
					num2 = 37;
					continue;
					IL_042F:
					rectangleF = new RectangleF(0f, 0f, this.ᜉ.PageSettings.Width, 50f);
					num2 = 56;
					continue;
					IL_0465:
					num2 = 57;
					continue;
					IL_04C9:
					num2 = 46;
					continue;
					IL_04FB:
					num2 = 38;
					continue;
					IL_0530:
					num2 = 22;
					continue;
					IL_055B:
					pdfPageTemplateElement = new PdfPageTemplateElement(rectangleF);
					dictionary = new Dictionary<string, string>();
					num2 = 40;
					continue;
					IL_06D0:
					this.ᜀ(dictionary, this.ᜉ, A_1, A_2, pdfPageTemplateElement, SheetFinishedEventHandler.b("\uf1b8\udeba\udcbc\udbbe꓀뇂", num), A_3);
					num2 = 2;
					continue;
					IL_0700:
					num2 = 0;
					continue;
					IL_0764:
					num2 = 6;
				}
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000CD70 File Offset: 0x0000AF70
		private PdfDocument ᜁ(Worksheet A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					sprᱥ sprᱥ = new sprᱥ(new sprᱥ.ᜀ(A_0.GetRowHeightPixels));
					sprᱥ sprᱥ2 = new sprᱥ(new sprᱥ.ᜀ(A_0.GetColumnWidthPixels));
					PdfPageSettings pdfPageSettings = this.ᜉ.PageSettings;
					CellRange cellRange = A_0.AllocatedRange;
					int num = 2;
					for (;;)
					{
						int num2;
						int num3;
						IPictures pictures;
						int num4;
						int count;
						int[] array;
						float num5;
						float num6;
						int num7;
						float num8;
						float num9;
						int num11;
						switch (num)
						{
						case 0:
							goto IL_033F;
						case 1:
							goto IL_029A;
						case 2:
							if (this.FitToPage != FitToPageType.None)
							{
								num = 20;
								continue;
							}
							goto IL_0474;
						case 3:
							goto IL_026C;
						case 4:
							num2 = 1;
							num = 21;
							continue;
						case 5:
							if (num3 >= pictures.Count)
							{
								num = 4;
								continue;
							}
							num = 15;
							continue;
						case 6:
						{
							if (num4 >= count)
							{
								num = 18;
								continue;
							}
							IPictureShape pictureShape = pictures[num4];
							array[num4] = (this.ᜀ(pictureShape).Y / (int)num5 + 1) * (pictureShape.Width / (int)num6 + 1);
							num4++;
							num = 23;
							continue;
						}
						case 7:
							goto IL_01F1;
						case 8:
							num = 17;
							continue;
						case 9:
							if (num7 >= pictures.Count)
							{
								num = 22;
								continue;
							}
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
								IPictureShape pictureShape2 = pictures[num7];
								Point point = this.ᜀ(pictureShape2);
								num8 = (float)(point.X - point.X / (int)num6 * (int)num6);
								num9 = (float)(point.Y - point.Y / (int)num5 * (int)num5);
								PdfImage pdfImage = new PdfBitmap(pictureShape2.Picture);
								num = 11;
								continue;
							}
							}
							break;
						case 10:
						{
							PdfPageBase pdfPageBase;
							PdfCanvas pdfCanvas = pdfPageBase.Canvas;
							IPictureShape pictureShape2;
							PdfImage pdfImage;
							pdfCanvas.DrawImage(pdfImage, new RectangleF(num8, num9, (float)pictureShape2.Width, (float)pictureShape2.Height));
							num = 24;
							continue;
						}
						case 11:
							if (array[num7] == num2)
							{
								num = 8;
								continue;
							}
							goto IL_0374;
						case 12:
						{
							int num10 = array[num3];
							num = 31;
							continue;
						}
						case 13:
							goto IL_0374;
						case 14:
						{
							PdfPageBase pdfPageBase = this.ᜁ();
							num = 7;
							continue;
						}
						case 15:
						{
							int num10;
							if (num10 < array[num3])
							{
								num = 12;
								continue;
							}
							goto IL_0328;
						}
						case 16:
							goto IL_0474;
						case 17:
						{
							if (num11 == 0)
							{
								num = 10;
								continue;
							}
							IPictureShape pictureShape2;
							PdfImage pdfImage;
							PdfCanvas pdfCanvas;
							pdfCanvas.DrawImage(pdfImage, new RectangleF(num8, num9, (float)pictureShape2.Width, (float)pictureShape2.Height));
							num = 26;
							continue;
						}
						case 18:
						{
							int num10 = array[0];
							num3 = 1;
							num = 28;
							continue;
						}
						case 19:
							goto IL_02ED;
						case 20:
							cellRange = this.ᜀ(A_0, cellRange, sprᱥ, sprᱥ2);
							pdfPageSettings = this.ᜄ.PageSettings;
							num = 16;
							continue;
						case 21:
							goto IL_026C;
						case 22:
							num = 29;
							continue;
						case 23:
							goto IL_02ED;
						case 24:
							goto IL_00F9;
						case 25:
							goto IL_033F;
						case 26:
							goto IL_00F9;
						case 27:
						{
							if (true)
							{
							}
							int num10;
							if (num2 > num10)
							{
								num = 30;
								continue;
							}
							PdfPageBase pdfPageBase = this.ᜁ();
							PdfCanvas pdfCanvas = pdfPageBase.Canvas;
							num11 = 0;
							num7 = 0;
							num = 25;
							continue;
						}
						case 28:
							goto IL_029A;
						case 29:
							if (num11 == 0)
							{
								num = 14;
								continue;
							}
							goto IL_01F1;
						case 30:
							goto IL_0295;
						case 31:
							goto IL_0328;
						}
						break;
						IL_00F9:
						num11++;
						num = 13;
						continue;
						IL_01F1:
						num2++;
						num = 3;
						continue;
						IL_026C:
						num = 27;
						continue;
						IL_029A:
						num = 5;
						continue;
						IL_02ED:
						num = 6;
						continue;
						IL_0328:
						num3++;
						num = 1;
						continue;
						IL_033F:
						num = 9;
						continue;
						IL_0374:
						num7++;
						num = 0;
						continue;
						IL_0474:
						float num12 = pdfPageSettings.Height - (pdfPageSettings.Margins.Top + pdfPageSettings.Margins.Bottom);
						float num13 = pdfPageSettings.Width - (pdfPageSettings.Margins.Left + pdfPageSettings.Margins.Right);
						pictures = A_0.Pictures;
						num5 = num12;
						num6 = num13;
						num8 = 0f;
						num9 = 0f;
						array = new int[100];
						num4 = 0;
						count = pictures.Count;
						num = 19;
					}
				}
				IL_0295:
				return this.ᜉ;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000D27C File Offset: 0x0000B47C
		private float ᜀ(Worksheet A_0, float A_1, float A_2, PdfPageTemplateElement A_3, string A_4, string A_5)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				float num2;
				for (;;)
				{
					num2 = A_1 / 3f;
					int num3 = 52;
					for (;;)
					{
						if (true)
						{
						}
						int width;
						int width2;
						int width4;
						int num4;
						switch (num3)
						{
						case 0:
							if (A_5 == SheetFinishedEventHandler.b("\uf8bd꾿귁냃ꏅ뫇", num))
							{
								num3 = 48;
								continue;
							}
							return num2;
						case 1:
							if (A_4 == SheetFinishedEventHandler.b("\uecbd", num))
							{
								num3 = 22;
								continue;
							}
							return num2;
						case 2:
							goto IL_055A;
						case 3:
							goto IL_0606;
						case 4:
							width = A_0.PageSetup.CenterHeaderImage.Width;
							num3 = 54;
							continue;
						case 5:
							num3 = 57;
							continue;
						case 6:
							if (A_4 == SheetFinishedEventHandler.b("ﶽ", num))
							{
								num3 = 35;
								continue;
							}
							goto IL_0492;
						case 7:
							if (width2 <= 590)
							{
								goto IL_0843;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02F7;
							default:
								if (false)
								{
								}
								num3 = 40;
								continue;
							}
							break;
						case 8:
							num3 = 31;
							continue;
						case 9:
						{
							int width3;
							if ((float)width3 > num2)
							{
								num3 = 38;
								continue;
							}
							num2 *= 2f;
							num3 = 51;
							continue;
						}
						case 10:
							if ((float)width4 > A_1)
							{
								num3 = 41;
								continue;
							}
							goto IL_0859;
						case 11:
							if (A_5 == SheetFinishedEventHandler.b("\uf6bdꖿꏁꃃꏅ뫇", num))
							{
								num3 = 37;
								continue;
							}
							goto IL_07A6;
						case 12:
							goto IL_05D2;
						case 13:
							this.ᜇ.DrawImage(new PdfBitmap(A_0.PageSetup.LeftHeaderImage), new PointF(0f, 0f));
							num2 = (float)A_0.PageSetup.LeftHeaderImage.Width;
							num3 = 34;
							continue;
						case 14:
							goto IL_075B;
						case 15:
							num3 = 30;
							continue;
						case 16:
							if (A_0.PageSetup.CenterFooterImage != null)
							{
								num3 = 53;
								continue;
							}
							goto IL_0215;
						case 17:
							if (A_0.PageSetup.CenterHeaderImage != null)
							{
								num3 = 61;
								continue;
							}
							goto IL_0492;
						case 18:
							num3 = 10;
							continue;
						case 19:
							num3 = 16;
							continue;
						case 20:
							goto IL_0492;
						case 21:
							if (A_0.PageSetup.RightFooterImage != null)
							{
								num3 = 60;
								continue;
							}
							return num2;
						case 22:
							num3 = 21;
							continue;
						case 23:
							if (A_5 == SheetFinishedEventHandler.b("\uf8bd꾿귁냃ꏅ뫇", num))
							{
								num3 = 55;
								continue;
							}
							goto IL_0215;
						case 24:
							goto IL_0606;
						case 25:
							if ((float)width4 > num2)
							{
								num3 = 18;
								continue;
							}
							goto IL_0859;
						case 26:
							if (A_5 == SheetFinishedEventHandler.b("\uf6bdꖿꏁꃃꏅ뫇", num))
							{
								num3 = 13;
								continue;
							}
							goto IL_0674;
						case 27:
							num3 = 11;
							continue;
						case 28:
							if (A_5 == SheetFinishedEventHandler.b("\uf8bd꾿귁냃ꏅ뫇", num))
							{
								num3 = 43;
								continue;
							}
							goto IL_055A;
						case 29:
							if (A_4 == SheetFinishedEventHandler.b("ﶽ", num))
							{
								num3 = 19;
								continue;
							}
							goto IL_0215;
						case 30:
							if (width > 590)
							{
								num3 = 36;
								continue;
							}
							goto IL_0329;
						case 31:
							if (A_0.PageSetup.LeftFooterImage != null)
							{
								num3 = 42;
								continue;
							}
							goto IL_055A;
						case 32:
							goto IL_05D2;
						case 33:
							num3 = 26;
							continue;
						case 34:
							goto IL_0674;
						case 35:
							num3 = 17;
							continue;
						case 36:
							num2 = 0f;
							num3 = 24;
							continue;
						case 37:
							width2 = A_0.PageSetup.RightHeaderImage.Width;
							num3 = 46;
							continue;
						case 38:
							goto IL_02F7;
						case 39:
							return num2;
						case 40:
							num2 = 0f;
							num3 = 14;
							continue;
						case 41:
							num2 = 0f;
							num3 = 32;
							continue;
						case 42:
							num3 = 28;
							continue;
						case 43:
							num4 = (int)A_2 - A_0.PageSetup.LeftFooterImage.Height;
							this.ᜇ.DrawImage(new PdfBitmap(A_0.PageSetup.LeftFooterImage), new PointF(0f, (float)num4));
							num3 = 2;
							continue;
						case 44:
							if (A_4 == SheetFinishedEventHandler.b("\uecbd", num))
							{
								num3 = 5;
								continue;
							}
							goto IL_07A6;
						case 45:
							goto IL_0215;
						case 46:
							if ((float)width2 > num2)
							{
								num3 = 58;
								continue;
							}
							goto IL_0843;
						case 47:
							goto IL_0386;
						case 48:
						{
							int width3 = A_0.PageSetup.RightFooterImage.Width;
							num4 = (int)A_2 - A_0.PageSetup.RightFooterImage.Height;
							num3 = 9;
							continue;
						}
						case 49:
							goto IL_075B;
						case 50:
							num3 = 56;
							continue;
						case 51:
							goto IL_0386;
						case 52:
							if (A_4 == SheetFinishedEventHandler.b("\uf2bd", num))
							{
								num3 = 50;
								continue;
							}
							goto IL_0674;
						case 53:
							num3 = 23;
							continue;
						case 54:
							if ((float)width > num2)
							{
								num3 = 15;
								continue;
							}
							goto IL_0329;
						case 55:
							num4 = (int)A_2 - A_0.PageSetup.CenterFooterImage.Height;
							width4 = A_0.PageSetup.CenterFooterImage.Width;
							num3 = 25;
							continue;
						case 56:
							if (A_0.PageSetup.LeftHeaderImage != null)
							{
								num3 = 33;
								continue;
							}
							goto IL_0674;
						case 57:
							if (A_0.PageSetup.RightHeaderImage != null)
							{
								num3 = 27;
								continue;
							}
							goto IL_07A6;
						case 58:
							num3 = 7;
							continue;
						case 59:
							if (A_4 == SheetFinishedEventHandler.b("\uf2bd", num))
							{
								num3 = 8;
								continue;
							}
							goto IL_055A;
						case 60:
							num3 = 0;
							continue;
						case 61:
							num3 = 62;
							continue;
						case 62:
							if (A_5 == SheetFinishedEventHandler.b("\uf6bdꖿꏁꃃꏅ뫇", num))
							{
								num3 = 4;
								continue;
							}
							goto IL_0492;
						case 63:
							goto IL_07A6;
						}
						break;
						IL_0215:
						num3 = 1;
						continue;
						IL_02F7:
						num2 = 0f;
						num3 = 47;
						continue;
						IL_0329:
						num2 = A_1 / 2f - (float)width;
						num3 = 3;
						continue;
						IL_0386:
						this.ᜇ.DrawImage(new PdfBitmap(A_0.PageSetup.RightFooterImage), new PointF(num2, (float)num4));
						num3 = 39;
						continue;
						IL_0492:
						num3 = 44;
						continue;
						IL_055A:
						num3 = 29;
						continue;
						IL_05D2:
						this.ᜇ.DrawImage(new PdfBitmap(A_0.PageSetup.CenterFooterImage), new PointF(num2, (float)num4));
						num3 = 45;
						continue;
						IL_0606:
						this.ᜇ.DrawImage(new PdfBitmap(A_0.PageSetup.CenterHeaderImage), new PointF(num2, 0f));
						num3 = 20;
						continue;
						IL_0674:
						num3 = 6;
						continue;
						IL_075B:
						this.ᜇ.DrawImage(new PdfBitmap(A_0.PageSetup.RightHeaderImage), new PointF(num2, 0f));
						num3 = 63;
						continue;
						IL_07A6:
						num3 = 59;
						continue;
						IL_0843:
						num2 = A_1 - (float)width2;
						num3 = 49;
						continue;
						IL_0859:
						num2 = A_1 / 2f - (float)width4;
						num3 = 12;
					}
				}
				return num2;
			}
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000DB24 File Offset: 0x0000BD24
		private void ᜀ(Worksheet A_0, PdfCanvas A_1, int A_2, int A_3, int A_4, int A_5, sprᱥ A_6, sprᱥ A_7)
		{
			switch (0)
			{
			default:
			{
				int num = 3;
				for (;;)
				{
					int num6;
					switch (num)
					{
					case 0:
					{
						IPictureShape pictureShape;
						PdfImage pdfImage = new PdfBitmap(pictureShape.Picture);
						Point point;
						RectangleF rectangleF = new RectangleF((float)point.X, (float)point.Y, (float)pictureShape.Width, (float)pictureShape.Height);
						int num2;
						int num3;
						rectangleF.Offset((float)(-(float)num2), (float)(-(float)num3));
						A_1.DrawImage(pdfImage, rectangleF);
						num = 11;
						continue;
					}
					case 1:
					{
						IPictures pictures = A_0.Pictures;
						int num2 = A_7.ᜁ(A_3 - 1);
						int num3 = A_6.ᜁ(A_2 - 1);
						int num4 = A_7.ᜁ(A_5);
						int num5 = A_6.ᜁ(A_4);
						num6 = 0;
						int count = pictures.Count;
						num = 5;
						continue;
					}
					case 2:
						num = 8;
						continue;
					case 4:
						num = 14;
						continue;
					case 5:
						goto IL_0167;
					case 6:
					{
						int count;
						if (num6 >= count)
						{
							num = 9;
							continue;
						}
						IPictures pictures;
						IPictureShape pictureShape = pictures[num6];
						Point point = this.ᜀ(pictureShape);
						num = 7;
						continue;
					}
					case 7:
					{
						Point point;
						int num5;
						if (point.Y <= num5)
						{
							num = 4;
							continue;
						}
						goto IL_01DC;
					}
					case 8:
					{
						Point point;
						int num4;
						if (point.X <= num4)
						{
							num = 13;
							continue;
						}
						goto IL_01DC;
					}
					case 9:
						return;
					case 10:
						goto IL_0167;
					case 11:
						goto IL_01DC;
					case 12:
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
							IPictureShape pictureShape;
							Point point;
							int num2;
							if (point.X + pictureShape.Width >= num2)
							{
								num = 0;
								continue;
							}
							goto IL_01DC;
						}
						}
						break;
					case 13:
						num = 12;
						continue;
					case 14:
					{
						IPictureShape pictureShape;
						Point point;
						int num3;
						if (point.Y + pictureShape.Height >= num3)
						{
							num = 2;
							continue;
						}
						goto IL_01DC;
					}
					}
					if (A_0.HasPictures)
					{
						num = 1;
						continue;
					}
					break;
					IL_0167:
					num = 6;
					continue;
					IL_01DC:
					num6++;
					num = 10;
				}
				return;
			}
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000DD84 File Offset: 0x0000BF84
		private void ᜁ(PdfCanvas A_0, PdfPen A_1, IBorders A_2, BordersLineType A_3, float A_4, float A_5, float A_6, float A_7, int A_8, int A_9, XlsRange A_10)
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
			BordersLineType bordersLineType;
			BordersLineType bordersLineType2;
			this.ᜀ(A_3, out bordersLineType, out bordersLineType2);
			int num = A_8;
			int num2 = A_8;
			int num3 = A_9;
			int num4 = A_9;
			int row = A_10.Row;
			int column = A_10.Column;
			IWorksheet worksheet = A_10.Worksheet;
			this.ᜀ(worksheet, row, column, -A_8, -A_9, ref num, ref num3, false, A_2, bordersLineType2, bordersLineType, true);
			this.ᜀ(worksheet, row, column, -A_8, -A_9, ref num2, ref num4, false, A_2, bordersLineType, bordersLineType2, false);
			A_0.DrawLine(A_1, A_4 - (float)num, A_5 - (float)num3, A_6 - (float)num2, A_7 - (float)num4);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000DE48 File Offset: 0x0000C048
		private void ᜀ(Worksheet A_0, int A_1, int A_2, int A_3, int A_4, PdfCanvas A_5, sprᱥ A_6, sprᱥ A_7, float A_8, float A_9)
		{
			switch (0)
			{
			default:
			{
				int num = 5;
				for (;;)
				{
					PdfPen pdfPen;
					PdfPen pdfPen2;
					int num4;
					int num5;
					switch (num)
					{
					case 0:
						pdfPen = new PdfPen(A_0.Workbook.GetPaletteColor(A_0.GridLineColor));
						goto IL_01C6;
					case 1:
						num = 8;
						continue;
					case 2:
					{
						int num2;
						if (num2 > A_4)
						{
							num = 7;
							continue;
						}
						int num3;
						num3 += A_7.ᜀ(num2);
						A_5.DrawLine(pdfPen2, (float)num3, 0f, (float)num3, A_9);
						num2++;
						num = 3;
						continue;
					}
					case 3:
						goto IL_01A4;
					case 4:
						pdfPen = PdfPens.LightGray;
						goto IL_01C6;
					case 6:
						goto IL_017F;
					case 7:
						return;
					case 8:
						if (!A_0.DefaultGridlineColor)
						{
							num = 9;
							continue;
						}
						num = 4;
						continue;
					case 9:
						num = 0;
						continue;
					case 10:
						goto IL_017F;
					case 11:
						if (num4 > A_3)
						{
							num = 12;
							continue;
						}
						num5 += A_6.ᜀ(num4);
						A_5.DrawLine(pdfPen2, 0f, (float)num5, A_8, (float)num5);
						num4++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						break;
					case 12:
					{
						A_5.DrawLine(pdfPen2, 0f, 0f, 0f, A_9);
						int num2 = A_2;
						int num3 = 0;
						num = 13;
						continue;
					}
					case 13:
						goto IL_01A4;
					}
					if (A_0.GridLinesVisible)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					break;
					IL_017F:
					num = 11;
					continue;
					IL_01A4:
					num = 2;
					continue;
					IL_01C6:
					pdfPen2 = pdfPen;
					A_5.DrawLine(pdfPen2, 0f, 0f, A_8, 0f);
					num4 = A_1;
					num5 = 0;
					num = 10;
				}
				return;
			}
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000E064 File Offset: 0x0000C264
		private void ᜁ(Worksheet A_0, spr\u25A6.ᜀ A_1, int A_2, int A_3, PdfCanvas A_4, sprᱥ A_5, sprᱥ A_6)
		{
			for (;;)
			{
				spr\u192F spr_u192F = A_0.MergeCells.ᜀ(A_1);
				Rectangle rectangle = this.ᜀ(A_0, A_1, A_2, A_3, A_5, A_6);
				CellRange cellRange = A_0[A_1.ᜂ() + 1, A_1.ᜅ() + 1];
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0074:
					if (rectangle.Height <= 0)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ(spr_u192F, cellRange, rectangle, rectangle, A_4);
						num = 1;
						continue;
					case 1:
						return;
					case 2:
						if (true)
						{
						}
						num = 4;
						continue;
					case 3:
						goto IL_0074;
					case 4:
						if (rectangle.Width > 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000E154 File Offset: 0x0000C354
		private void ᜀ(Worksheet A_0, spr\u25A6.ᜀ A_1, int A_2, int A_3, PdfCanvas A_4, sprᱥ A_5, sprᱥ A_6)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u192F spr_u192F = A_0.MergeCells.ᜀ(A_1);
					int num = A_5.ᜁ(A_1.ᜂ());
					int num2 = A_6.ᜁ(A_1.ᜅ());
					num -= A_5.ᜁ(A_2 - 1);
					num2 -= A_6.ᜁ(A_3 - 1);
					int num3 = A_5.ᜀ(A_1.ᜂ() + 1, A_1.ᜇ() + 1);
					int num4 = A_6.ᜀ(A_1.ᜅ() + 1, A_1.ᜃ() + 1);
					Rectangle rectangle = new Rectangle(num2, num, num4, num3);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (false)
						{
						}
						int num5 = 1;
						for (;;)
						{
							switch (num5)
							{
							case 0:
								if (true)
								{
								}
								num5 = 3;
								continue;
							case 1:
								if (num3 > 0)
								{
									num5 = 0;
									continue;
								}
								return;
							case 2:
								this.ᜀ(spr_u192F, rectangle, A_4);
								num5 = 4;
								continue;
							case 3:
								if (num4 > 0)
								{
									num5 = 2;
									continue;
								}
								return;
							case 4:
								return;
							}
							break;
						}
						break;
					}
					}
				}
				return;
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000E298 File Offset: 0x0000C498
		private void ᜁ(IBorder A_0, float A_1, float A_2, float A_3, float A_4, PdfCanvas A_5)
		{
			switch (0)
			{
			default:
			{
				PdfTilingBrush pdfTilingBrush;
				for (;;)
				{
					float num = Math.Abs(A_3 - A_1);
					float num2 = Math.Abs(A_4 - A_2);
					float num3 = Math.Max(num, num2);
					num2 = (float)((double)num3 * Math.Sqrt(2.0));
					pdfTilingBrush = new PdfTilingBrush(new RectangleF(0f, 0f, num3, num3));
					PdfBrush pdfBrush = new PdfSolidBrush(this.ᜀ(A_0.Color));
					pdfTilingBrush.Graphics.TranslateTransform(num3 / 2f, -num3 / 2f);
					pdfTilingBrush.Graphics.RotateTransform(45f);
					float num4 = 0f;
					int num5 = 1;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0111;
						}
						if (false)
						{
						}
						switch (num5)
						{
						case 0:
							goto IL_00EA;
						case 1:
							goto IL_00EA;
						case 2:
							goto IL_010F;
						case 3:
							if (num4 >= num2)
							{
								num5 = 2;
								continue;
							}
							goto IL_0111;
						}
						break;
						IL_00EA:
						if (true)
						{
						}
						num5 = 3;
						continue;
						IL_0111:
						pdfTilingBrush.Graphics.DrawRectangle(pdfBrush, num4, 0f, 6f, num2);
						pdfTilingBrush.Graphics.DrawRectangle(pdfBrush, num4 + 8f, 0f, 2f, num2);
						num4 += 12f;
						num5 = 0;
					}
				}
				IL_010F:
				PdfPen pdfPen = new PdfPen(pdfTilingBrush, this.ᜀ(A_0));
				A_5.DrawLine(pdfPen, A_1, A_2, A_3, A_4);
				return;
			}
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000E428 File Offset: 0x0000C628
		private void ᜀ(IBorder A_0, float A_1, float A_2, float A_3, float A_4, PdfCanvas A_5)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (false)
						{
						}
						PdfPen pdfPen = this.ᜁ(A_0);
						A_5.DrawLine(pdfPen, A_1, A_2, A_3, A_4);
						num = 0;
						continue;
					}
					}
					break;
				}
				if (A_0.LineStyle == LineStyleType.None)
				{
					break;
				}
				num = 1;
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000E4B4 File Offset: 0x0000C6B4
		private void ᜀ(PdfCanvas A_0, PdfPen A_1, IBorders A_2, BordersLineType A_3, float A_4, float A_5, float A_6, float A_7, int A_8, int A_9, XlsRange A_10)
		{
			switch (0)
			{
			default:
			{
				BordersLineType bordersLineType;
				BordersLineType bordersLineType2;
				int num;
				int num2;
				int num3;
				int num4;
				int num5;
				int num6;
				for (;;)
				{
					IL_002F:
					this.ᜀ(A_3, out bordersLineType, out bordersLineType2);
					num = A_8;
					num2 = A_8;
					num3 = A_9;
					num4 = A_9;
					num5 = A_10.Row + A_9;
					num6 = A_10.Column + A_8;
					for (;;)
					{
						IL_0061:
						int num7 = 5;
						for (;;)
						{
							switch (num7)
							{
							case 0:
								if (num5 == 0)
								{
									num7 = 2;
									continue;
								}
								goto IL_00E7;
							case 1:
								goto IL_00B6;
							case 2:
								num5 = 1;
								num7 = 1;
								continue;
							case 3:
								goto IL_00B8;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0061;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									num6 = 1;
									num7 = 3;
									continue;
								}
								break;
							case 5:
								if (num6 == 0)
								{
									num7 = 4;
									continue;
								}
								goto IL_00B8;
							}
							goto IL_002F;
							IL_00B8:
							num7 = 0;
						}
					}
				}
				IL_00B6:
				IL_00E7:
				IBorders borders = A_10.Worksheet[num5, num6].Borders;
				this.ᜀ(A_10.Worksheet, num5, num6, A_8, A_9, ref num, ref num3, true, borders, bordersLineType2, bordersLineType, true);
				this.ᜀ(A_10.Worksheet, num5, num6, A_8, A_9, ref num2, ref num4, true, borders, bordersLineType, bordersLineType2, false);
				A_0.DrawLine(A_1, A_4 + (float)num, A_5 + (float)num3, A_6 + (float)num2, A_7 + (float)num4);
				return;
			}
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0000E61C File Offset: 0x0000C81C
		private PdfDocument ᜀ(Worksheet A_0, int A_1, int A_2, int A_3, int A_4, CellRange A_5, float A_6, float A_7, sprᱥ A_8, sprᱥ A_9, bool A_10)
		{
			switch (0)
			{
			default:
			{
				float num;
				float num2;
				for (;;)
				{
					IL_002F:
					num = (float)A_8.ᜀ(A_3, A_4);
					num2 = (float)A_9.ᜀ(A_1, A_2);
					for (;;)
					{
						IL_0049:
						int num3 = 5;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								this.ᜀ(A_0, A_3, A_1, A_4, A_2, this.ᜇ, A_8, A_9, num2, num);
								num3 = 3;
								continue;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0049;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									this.ᜀ();
									num3 = 4;
									continue;
								}
								break;
							case 2:
								if ((this.ᜌ.DisplayGridLines == PdfConverterSettings.GridLinesDisplayStyle.Auto) | (this.ᜌ.DisplayGridLines == PdfConverterSettings.GridLinesDisplayStyle.Visible))
								{
									num3 = 0;
									continue;
								}
								goto IL_0103;
							case 3:
								goto IL_00B4;
							case 4:
								goto IL_00B6;
							case 5:
								if (A_10)
								{
									num3 = 1;
									continue;
								}
								goto IL_00B6;
							}
							goto IL_002F;
							IL_00B6:
							num3 = 2;
						}
					}
				}
				IL_00B4:
				IL_0103:
				this.ᜀ(A_0, A_3, A_1, A_4, A_2, this.ᜇ, A_8, A_9, new PdfConverter.ᜀ(this.ᜀ));
				PdfGraphicsState pdfGraphicsState = this.ᜇ.Save();
				this.ᜇ.SetClip(new RectangleF(0f, 0f, num2, num));
				this.ᜀ(A_0, A_3, A_1, A_4, A_2, this.ᜇ, A_8, A_9, new PdfConverter.ᜁ(this.ᜀ));
				this.ᜀ(A_0, A_3, A_1, A_4, A_2, this.ᜇ, A_8, A_9, new PdfConverter.ᜁ(this.ᜁ));
				this.ᜇ.Restore(pdfGraphicsState);
				this.ᜀ(A_0, A_3, A_1, A_4, A_2, this.ᜇ, A_8, A_9);
				this.ᜀ(A_0, this.ᜇ, A_3, A_1, A_4, A_2, A_8, A_9);
				this.ᜀ(A_0, this.ᜇ, A_6, A_7);
				return this.ᜉ;
			}
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000E810 File Offset: 0x0000CA10
		private void ᜀ(Worksheet A_0, PdfCanvas A_1, float A_2, float A_3)
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				for (;;)
				{
					int num6;
					switch (num)
					{
					case 0:
					{
						ITextBoxes textBoxes = A_0.TextBoxes;
						float num2 = this.ᜉ.PageSettings.Height - (this.ᜉ.PageSettings.Margins.Top + this.ᜉ.PageSettings.Margins.Bottom);
						float num3 = this.ᜉ.PageSettings.Width - (this.ᜉ.PageSettings.Margins.Left + this.ᜉ.PageSettings.Margins.Right);
						float num4 = A_2 + num3;
						float num5 = A_3 + num2;
						num6 = 0;
						num = 7;
						continue;
					}
					case 2:
						goto IL_01CD;
					case 3:
					{
						ITextBoxShape textBoxShape;
						ExcelFont excelFont = textBoxShape.RichText.GetFont(1) as ExcelFont;
						PdfStringFormat pdfStringFormat = new PdfStringFormat();
						pdfStringFormat.Alignment = this.ᜁ(textBoxShape);
						pdfStringFormat.LineLimit = false;
						pdfStringFormat.NoClip = true;
						PdfTrueTypeFont pdfTrueTypeFont = new PdfTrueTypeFont(this.ᜀ(excelFont, excelFont.FontName, (int)excelFont.Size), this.ᜌ.EmbedFonts);
						pdfTrueTypeFont = this.ᜀ(pdfTrueTypeFont);
						pdfStringFormat.LineAlignment = this.ᜀ(textBoxShape);
						Rectangle rectangle;
						A_1.DrawString(textBoxShape.Text, pdfTrueTypeFont, new PdfSolidBrush(this.ᜀ(excelFont.Color)), rectangle, pdfStringFormat);
						num = 2;
						continue;
					}
					case 4:
						return;
					case 5:
					{
						ITextBoxShape textBoxShape;
						if ((float)textBoxShape.Top >= A_3)
						{
							num = 16;
							continue;
						}
						goto IL_01CD;
					}
					case 6:
					{
						ITextBoxShape textBoxShape;
						if (textBoxShape.Visible)
						{
							goto IL_01BC;
						}
						goto IL_01CD;
					}
					case 7:
						goto IL_02E9;
					case 8:
						goto IL_02E9;
					case 9:
					{
						ITextBoxShape textBoxShape;
						Rectangle rectangle;
						A_1.DrawRectangle(PdfPens.Black, new PdfSolidBrush(this.ᜀ(textBoxShape.Fill.ForeColor)), rectangle);
						num = 14;
						continue;
					}
					case 10:
					{
						float num4;
						ITextBoxShape textBoxShape;
						if ((float)textBoxShape.Left <= num4)
						{
							num = 17;
							continue;
						}
						goto IL_01CD;
					}
					case 11:
					{
						float num5;
						ITextBoxShape textBoxShape;
						if ((float)textBoxShape.Top <= num5)
						{
							num = 18;
							continue;
						}
						goto IL_01CD;
					}
					case 12:
					{
						ITextBoxes textBoxes;
						if (num6 >= textBoxes.Count)
						{
							num = 4;
							continue;
						}
						ITextBoxShape textBoxShape = textBoxes[num6];
						num = 6;
						continue;
					}
					case 13:
					{
						ITextBoxShape textBoxShape;
						if ((float)textBoxShape.Left >= A_2)
						{
							num = 9;
							continue;
						}
						goto IL_01CD;
					}
					case 14:
					{
						ITextBoxShape textBoxShape;
						if (textBoxShape.RichText.Text != "")
						{
							num = 3;
							continue;
						}
						goto IL_01CD;
					}
					case 15:
					{
						float num3;
						ITextBoxShape textBoxShape;
						int num7 = textBoxShape.Left - (int)((float)(textBoxShape.Left / (int)num3) * num3);
						float num2;
						int num8 = textBoxShape.Top - (int)((float)(textBoxShape.Top / (int)num2) * num2);
						int height = textBoxShape.Height;
						int width = textBoxShape.Width;
						Rectangle rectangle = new Rectangle(num7, num8, width, height);
						num = 11;
						continue;
					}
					case 16:
						num = 10;
						continue;
					case 17:
						num = 13;
						continue;
					case 18:
						num = 5;
						continue;
					}
					if (A_0.TextBoxes != null)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01BC;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
					IL_01BC:
					num = 15;
					continue;
					IL_01CD:
					num6++;
					num = 8;
					continue;
					IL_02E9:
					num = 12;
				}
				return;
			}
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000EC04 File Offset: 0x0000CE04
		private CellRange ᜀ(Worksheet A_0, CellRange A_1, sprᱥ A_2, sprᱥ A_3)
		{
			switch (0)
			{
			default:
			{
				int num;
				int num2;
				for (;;)
				{
					PdfSection pdfSection = this.ᜉ.Sections.Add();
					PdfPageSettings pageSettings = pdfSection.PageSettings;
					this.ᜄ = pdfSection;
					pageSettings.Width = this.ᜑ.Width;
					pageSettings.Height = this.ᜑ.Height;
					num = A_1.LastRow;
					num2 = A_1.LastColumn;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					int num7 = 48;
					for (;;)
					{
						int num12;
						int num13;
						int num14;
						int num15;
						float num17;
						switch (num7)
						{
						case 0:
							pageSettings.Height = (float)num6;
							num7 = 45;
							continue;
						case 1:
							num7 = 20;
							continue;
						case 2:
						{
							int num8;
							CellRange[] mergedCells;
							if (num8 >= mergedCells.Length)
							{
								num7 = 6;
								continue;
							}
							CellRange cellRange = mergedCells[num8];
							num4 = Math.Max(num4, cellRange.LastRow);
							num3 = Math.Max(num3, cellRange.LastColumn);
							num8++;
							num7 = 47;
							continue;
						}
						case 3:
						{
							int num9;
							if (num9 > num6)
							{
								num7 = 67;
								continue;
							}
							goto IL_0268;
						}
						case 4:
							goto IL_0768;
						case 5:
							goto IL_0933;
						case 6:
							goto IL_03A5;
						case 7:
							goto IL_03EA;
						case 8:
							try
							{
								num7 = 1;
								for (;;)
								{
									IPictureShape pictureShape;
									Point point;
									int num11;
									switch (num7)
									{
									case 0:
									{
										int num10;
										num5 = num10;
										num7 = 2;
										continue;
									}
									case 2:
										goto IL_06CE;
									case 3:
										goto IL_0676;
									case 4:
										goto IL_065B;
									case 5:
										goto IL_0723;
									case 6:
									{
										IEnumerator<IPictureShape> enumerator;
										if (!enumerator.MoveNext())
										{
											num7 = 3;
											continue;
										}
										pictureShape = enumerator.Current;
										point = this.ᜀ(pictureShape);
										int num10 = point.X + pictureShape.Width;
										num7 = 9;
										continue;
									}
									case 7:
										if (num11 > num6)
										{
											num7 = 8;
											continue;
										}
										goto IL_065B;
									case 8:
										num6 = num11;
										num7 = 4;
										continue;
									case 9:
									{
										int num10;
										if (num10 > num5)
										{
											num7 = 0;
											continue;
										}
										goto IL_06CE;
									}
									}
									goto IL_063D;
									IL_065B:
									num7 = 6;
									continue;
									IL_063D:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										IL_0676:
										num7 = 5;
										continue;
									default:
										if (false)
										{
										}
										goto IL_065B;
									}
									IL_06CE:
									num11 = point.Y + pictureShape.Height;
									num7 = 7;
								}
								IL_0723:
								goto IL_08DB;
							}
							finally
							{
								num7 = 1;
								for (;;)
								{
									IEnumerator<IPictureShape> enumerator;
									switch (num7)
									{
									case 0:
										goto IL_0765;
									case 2:
										enumerator.Dispose();
										num7 = 0;
										continue;
									}
									if (enumerator == null)
									{
										break;
									}
									num7 = 2;
								}
								IL_0765:;
							}
							goto IL_0768;
						case 9:
							goto IL_08B6;
						case 10:
							goto IL_0268;
						case 11:
							goto IL_07BF;
						case 12:
							if (A_2.ᜀ(1, num) > num6)
							{
								num7 = 34;
								continue;
							}
							goto IL_07BF;
						case 13:
							goto IL_03EA;
						case 14:
							num7 = 44;
							continue;
						case 15:
						{
							SizeF sizeF = SizeF.Empty;
							num7 = 43;
							continue;
						}
						case 16:
							num7 = 64;
							continue;
						case 17:
							num7 = 60;
							continue;
						case 18:
							num7 = 33;
							continue;
						case 19:
							if (true)
							{
							}
							if ((float)num6 > pageSettings.Height)
							{
								num7 = 0;
								continue;
							}
							goto IL_082A;
						case 20:
						{
							CellRange cellRange2;
							if (!this.ᜁ(cellRange2))
							{
								num7 = 24;
								continue;
							}
							goto IL_035B;
						}
						case 21:
						{
							CellRange cellRange2;
							if (cellRange2.IsBlank)
							{
								num7 = 1;
								continue;
							}
							goto IL_035B;
						}
						case 22:
						{
							if (num12 <= 0)
							{
								num7 = 23;
								continue;
							}
							CellRange cellRange3 = A_0.Range[num13, num12];
							num7 = 61;
							continue;
						}
						case 23:
							goto IL_091F;
						case 24:
							num2--;
							num7 = 7;
							continue;
						case 25:
							if (A_0.MergedCells != null)
							{
								num7 = 14;
								continue;
							}
							goto IL_03A5;
						case 26:
						{
							CellRange cellRange4;
							if (cellRange4.IsBlank)
							{
								num7 = 59;
								continue;
							}
							goto IL_07BF;
						}
						case 27:
							goto IL_03C5;
						case 28:
							goto IL_01AD;
						case 29:
						{
							CellRange cellRange3;
							if (!cellRange3.Style.WrapText)
							{
								num7 = 15;
								continue;
							}
							goto IL_091F;
						}
						case 30:
							if (num14 > num5)
							{
								num7 = 31;
								continue;
							}
							goto IL_0421;
						case 31:
							num5 = num14;
							num7 = 53;
							continue;
						case 32:
							goto IL_0903;
						case 33:
							goto IL_035B;
						case 34:
							num7 = 50;
							continue;
						case 35:
							if ((float)num5 > pageSettings.Width)
							{
								num7 = 62;
								continue;
							}
							goto IL_07D6;
						case 36:
							goto IL_0903;
						case 37:
							if (num == A_1.LastRow)
							{
								num7 = 57;
								continue;
							}
							goto IL_095B;
						case 38:
						{
							num2 = num15;
							int num9 = A_2.ᜀ(1, num);
							num7 = 3;
							continue;
						}
						case 39:
							goto IL_01AD;
						case 40:
							num--;
							num7 = 66;
							continue;
						case 41:
							goto IL_0933;
						case 42:
							if (num2 != A_1.LastColumn)
							{
								num7 = 52;
								continue;
							}
							return A_1;
						case 43:
						{
							CellRange cellRange3;
							if (cellRange3.HasRichText)
							{
								num7 = 46;
								continue;
							}
							SizeF sizeF = A_0.ᜀ(cellRange3, false, false);
							num7 = 36;
							continue;
						}
						case 44:
							if (A_0.MergedCells.Length > 0)
							{
								num7 = 49;
								continue;
							}
							goto IL_03A5;
						case 45:
							goto IL_082A;
						case 46:
						{
							CellRange cellRange3;
							Metafile metafile = sprᯏ.ᜀ(cellRange3.RichText.RtfText);
							GraphicsUnit graphicsUnit = GraphicsUnit.Pixel;
							SizeF sizeF = metafile.GetBounds(ref graphicsUnit).Size;
							long num16 = (long)(cellRange3.Row | cellRange3.Column);
							this.\u171C[num16] = metafile;
							num7 = 32;
							continue;
						}
						case 47:
							goto IL_03C5;
						case 48:
							if (A_0.HasPictures)
							{
								num7 = 63;
								continue;
							}
							goto IL_08DB;
						case 49:
						{
							CellRange[] mergedCells = A_0.MergedCells;
							int num8 = 0;
							num7 = 27;
							continue;
						}
						case 50:
						{
							if (num <= num4)
							{
								num7 = 11;
								continue;
							}
							CellRange cellRange4 = A_0.Range[num, 1, num, num2];
							num7 = 26;
							continue;
						}
						case 51:
							goto IL_07D6;
						case 52:
							goto IL_0356;
						case 53:
							goto IL_0421;
						case 54:
						{
							SizeF sizeF;
							if (num17 >= sizeF.Width)
							{
								num7 = 16;
								continue;
							}
							num15++;
							num17 = (float)A_3.ᜀ(num12, num15);
							num7 = 41;
							continue;
						}
						case 55:
							if (num13 > num)
							{
								num7 = 38;
								continue;
							}
							num12 = num2;
							num7 = 39;
							continue;
						case 56:
						{
							CellRange cellRange4;
							if (!this.ᜀ(cellRange4))
							{
								num7 = 40;
								continue;
							}
							goto IL_07BF;
						}
						case 57:
							num7 = 42;
							continue;
						case 58:
							if (A_3.ᜀ(1, num2) > num5)
							{
								num7 = 17;
								continue;
							}
							goto IL_035B;
						case 59:
							num7 = 56;
							continue;
						case 60:
						{
							if (num2 <= num3)
							{
								num7 = 18;
								continue;
							}
							CellRange cellRange2 = A_0.Range[1, num2, num, num2];
							num7 = 21;
							continue;
						}
						case 61:
						{
							CellRange cellRange3;
							if (!cellRange3.IsBlank)
							{
								num7 = 4;
								continue;
							}
							num12--;
							num7 = 28;
							continue;
						}
						case 62:
							pageSettings.Width = (float)num5;
							num7 = 51;
							continue;
						case 63:
						{
							IEnumerator<IPictureShape> enumerator = A_0.Pictures.GetEnumerator();
							num7 = 8;
							continue;
						}
						case 64:
							goto IL_091F;
						case 65:
							goto IL_08B6;
						case 66:
							goto IL_035B;
						case 67:
						{
							int num9;
							num6 = num9;
							num7 = 10;
							continue;
						}
						}
						break;
						IL_01AD:
						num7 = 22;
						continue;
						IL_0268:
						num14 = A_3.ᜀ(1, num2);
						num7 = 30;
						continue;
						IL_035B:
						num7 = 12;
						continue;
						IL_03A5:
						num2 = Math.Max(num2, num3);
						num = Math.Max(num, num4);
						num7 = 13;
						continue;
						IL_03C5:
						num7 = 2;
						continue;
						IL_03EA:
						num7 = 58;
						continue;
						IL_0421:
						num7 = 19;
						continue;
						IL_0768:
						num7 = 29;
						continue;
						IL_07BF:
						num15 = num2;
						num13 = 1;
						num7 = 9;
						continue;
						IL_07D6:
						num7 = 37;
						continue;
						IL_082A:
						num7 = 35;
						continue;
						IL_08B6:
						num7 = 55;
						continue;
						IL_08DB:
						num7 = 25;
						continue;
						IL_0903:
						num17 = (float)A_3.ᜀ(num12, num15);
						num7 = 5;
						continue;
						IL_091F:
						num13++;
						num7 = 65;
						continue;
						IL_0933:
						num7 = 54;
					}
				}
				IL_0356:
				IL_095B:
				return A_0.Range[1, 1, num, num2];
			}
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000F5A8 File Offset: 0x0000D7A8
		private bool ᜁ(CellRange A_0)
		{
			switch (0)
			{
			default:
			{
				IEnumerator<IXLSRange> enumerator = A_0.GetEnumerator();
				bool flag;
				try
				{
					int num = 10;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0152;
						case 1:
						{
							BordersCollection borders;
							if (borders[BordersLineType.EdgeTop].LineStyle == LineStyleType.None)
							{
								num = 3;
								continue;
							}
							goto IL_00DE;
						}
						case 2:
							goto IL_00DE;
						case 3:
							num = 5;
							continue;
						case 4:
							goto IL_0099;
						case 5:
						{
							BordersCollection borders;
							if (borders[BordersLineType.EdgeRight].LineStyle == LineStyleType.None)
							{
								num = 6;
								continue;
							}
							goto IL_00DE;
						}
						case 6:
							num = 7;
							continue;
						case 7:
						{
							BordersCollection borders;
							if (borders[BordersLineType.EdgeBottom].LineStyle != LineStyleType.None)
							{
								num = 2;
								continue;
							}
							goto IL_007F;
						}
						case 8:
						{
							if (!enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							CellRange cellRange = (CellRange)enumerator.Current;
							BordersCollection borders = cellRange.Style.Borders;
							num = 1;
							continue;
						}
						case 9:
							goto IL_00EC;
						}
						goto IL_0061;
						IL_007F:
						num = 8;
						continue;
						IL_0061:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0099:
							num = 0;
							continue;
						default:
							if (false)
							{
							}
							goto IL_007F;
						}
						IL_00DE:
						flag = true;
						num = 9;
					}
					IL_00EC:
					return flag;
					IL_0152:
					return false;
				}
				finally
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							enumerator.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0192;
						}
						if (enumerator == null)
						{
							goto IL_019C;
						}
						num = 0;
					}
					IL_0192:
					if (true)
					{
					}
					IL_019C:;
				}
				return flag;
			}
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000F770 File Offset: 0x0000D970
		private bool ᜀ(CellRange A_0)
		{
			switch (0)
			{
			default:
			{
				IEnumerator<IXLSRange> enumerator = A_0.GetEnumerator();
				bool flag;
				try
				{
					int num = 7;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num = 6;
								continue;
							}
							CellRange cellRange = (CellRange)enumerator.Current;
							BordersCollection borders = cellRange.Style.Borders;
							num = 1;
							continue;
						}
						case 1:
						{
							BordersCollection borders;
							if (borders[BordersLineType.EdgeLeft].LineStyle == LineStyleType.None)
							{
								num = 5;
								continue;
							}
							goto IL_00E6;
						}
						case 2:
							goto IL_00F4;
						case 3:
						{
							BordersCollection borders;
							if (borders[BordersLineType.EdgeRight].LineStyle == LineStyleType.None)
							{
								num = 10;
								continue;
							}
							goto IL_00E6;
						}
						case 4:
						{
							BordersCollection borders;
							if (borders[BordersLineType.EdgeBottom].LineStyle != LineStyleType.None)
							{
								num = 9;
								continue;
							}
							goto IL_0087;
						}
						case 5:
							num = 3;
							continue;
						case 6:
							goto IL_00A1;
						case 8:
							goto IL_015A;
						case 9:
							goto IL_00E6;
						case 10:
							num = 4;
							continue;
						}
						goto IL_0061;
						IL_0087:
						num = 0;
						continue;
						IL_0061:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00A1:
							num = 8;
							continue;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0087;
						}
						IL_00E6:
						flag = true;
						num = 2;
					}
					IL_00F4:
					return flag;
					IL_015A:
					return false;
				}
				finally
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_019A;
						case 1:
							enumerator.Dispose();
							num = 0;
							continue;
						}
						if (enumerator == null)
						{
							break;
						}
						num = 1;
					}
					IL_019A:;
				}
				return flag;
			}
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000F938 File Offset: 0x0000DB38
		private int[] ᜀ(Worksheet A_0)
		{
			int num = 3;
			Match match;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007B;
				case 1:
					num = 7;
					continue;
				case 2:
					if (A_0.PageSetup.PrintTitleRows != null)
					{
						num = 4;
						continue;
					}
					goto IL_0119;
				case 4:
					match = PdfConverter.ᜀ.Match(A_0.PageSetup.PrintTitleRows);
					num = 5;
					continue;
				case 5:
					if (match.Success)
					{
						num = 0;
						continue;
					}
					goto IL_0119;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DE;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 7:
					if (A_0.PageSetup != null)
					{
						num = 6;
						continue;
					}
					goto IL_0119;
				}
				if (A_0 == null)
				{
					goto IL_0119;
				}
				num = 1;
			}
			IL_007B:
			IL_00DE:
			return new int[]
			{
				int.Parse(match.Groups[1].Value),
				int.Parse(match.Groups[2].Value)
			};
			IL_0119:
			if (true)
			{
			}
			return null;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000FA68 File Offset: 0x0000DC68
		private PdfDocument ᜀ(Worksheet A_0, CellRange A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					sprᱥ sprᱥ = new sprᱥ(new sprᱥ.ᜀ(A_0.GetRowHeightPixels));
					sprᱥ sprᱥ2 = new sprᱥ(new sprᱥ.ᜀ(A_0.GetColumnWidthPixels));
					PdfPageSettings pdfPageSettings = this.ᜉ.PageSettings;
					int num = 1;
					for (;;)
					{
						List<int> list;
						int num2;
						List<int> list2;
						int num3;
						List<int> list3;
						float num4;
						float num5;
						int[] array;
						PdfGraphicsState pdfGraphicsState;
						int num6;
						int num8;
						int num7;
						int num9;
						int lastColumn;
						int num10;
						List<int> list4;
						int num12;
						List<int> list5;
						int num13;
						int num14;
						float num15;
						float num16;
						bool flag;
						int num18;
						int num19;
						int lastRow;
						switch (num)
						{
						case 0:
							list = new List<int>();
							num2 = 0;
							list2 = new List<int>();
							list2.Add(1);
							num3 = 1;
							num = 7;
							continue;
						case 1:
							if (this.FitToPage != FitToPageType.None)
							{
								num = 47;
								continue;
							}
							goto IL_0612;
						case 2:
							num = 73;
							continue;
						case 3:
							num = 48;
							continue;
						case 4:
							this.ᜃ();
							this.ᜌ.ExportBookmarks = false;
							this.ᜁ = true;
							num = 26;
							continue;
						case 5:
							try
							{
								num = 4;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0802;
									case 2:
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
										num = 0;
										continue;
									case 3:
									{
										IEnumerator<IVPageBreak> enumerator;
										if (!enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										VPageBreak vpageBreak = (VPageBreak)enumerator.Current;
										list3.Add(vpageBreak.Column);
										num = 1;
										continue;
									}
									}
									IL_0796:
									num = 3;
									continue;
									goto IL_0796;
								}
								IL_0802:
								goto IL_0C51;
							}
							finally
							{
								num = 0;
								for (;;)
								{
									IEnumerator<IVPageBreak> enumerator;
									switch (num)
									{
									case 1:
										enumerator.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0844;
									}
									if (enumerator == null)
									{
										break;
									}
									num = 1;
								}
								IL_0844:;
							}
							goto IL_0847;
						case 6:
						{
							RectangleF rectangleF = new RectangleF((float)(num2 + 1), 0f, num4 - (float)num2, num5);
							this.ᜅ.Canvas.DrawRectangle(PdfBrushes.White, rectangleF);
							num = 83;
							continue;
						}
						case 7:
							goto IL_0CF0;
						case 8:
							if (array != null)
							{
								num = 44;
								continue;
							}
							goto IL_0B5E;
						case 9:
							goto IL_05D7;
						case 10:
							goto IL_0612;
						case 11:
							num = 65;
							continue;
						case 12:
							if (this.ᜌ.ExportBookmarks)
							{
								num = 4;
								continue;
							}
							goto IL_0417;
						case 13:
							this.ᜅ.Canvas.Restore(pdfGraphicsState);
							num = 84;
							continue;
						case 14:
							goto IL_06BF;
						case 15:
							num6 = 1;
							num = 58;
							continue;
						case 16:
							goto IL_0448;
						case 17:
							num7 = num8;
							num = 42;
							continue;
						case 18:
							if ((float)num2 > num4)
							{
								num = 22;
								continue;
							}
							num = 20;
							continue;
						case 19:
							num9--;
							num = 30;
							continue;
						case 20:
							if (num3 != lastColumn)
							{
								num = 2;
								continue;
							}
							goto IL_04ED;
						case 21:
							if (num10 >= list4.Count)
							{
								num = 77;
								continue;
							}
							num = 52;
							continue;
						case 22:
							goto IL_0847;
						case 23:
							num = 71;
							continue;
						case 24:
							goto IL_0C4C;
						case 25:
						{
							int num11;
							if (num2 == num11)
							{
								num = 64;
								continue;
							}
							num2 -= num11;
							num3--;
							num = 41;
							continue;
						}
						case 26:
							goto IL_0417;
						case 27:
							num12 = list4[num10 - 1] + 1;
							goto IL_0CCA;
						case 28:
							num12 = list4[0];
							goto IL_0CCA;
						case 29:
							goto IL_03D5;
						case 30:
							goto IL_049A;
						case 31:
							if (true)
							{
							}
							num = 27;
							continue;
						case 32:
							goto IL_0CF0;
						case 33:
							num8 = sprᱥ.ᜀ(array[0], array[1]);
							num = 49;
							continue;
						case 34:
							num7 = num8;
							num = 36;
							continue;
						case 35:
							num = 66;
							continue;
						case 36:
							goto IL_0C0F;
						case 37:
							if (array != null)
							{
								num = 33;
								continue;
							}
							goto IL_092A;
						case 38:
							if (array != null)
							{
								num = 3;
								continue;
							}
							goto IL_0A44;
						case 39:
							if (num6 == 0)
							{
								num = 15;
								continue;
							}
							goto IL_096B;
						case 40:
							num = 60;
							continue;
						case 41:
							goto IL_0727;
						case 42:
							goto IL_0C0F;
						case 43:
						{
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0257;
									case 2:
									{
										IEnumerator<IHPageBreak> enumerator2;
										if (!enumerator2.MoveNext())
										{
											num = 3;
											continue;
										}
										HPageBreak hpageBreak = (HPageBreak)enumerator2.Current;
										list5.Add(hpageBreak.Row);
										num = 4;
										continue;
									}
									case 3:
										num = 0;
										continue;
									}
									IL_0231:
									num = 2;
									continue;
									goto IL_0231;
								}
								IL_0257:
								goto IL_0A58;
							}
							finally
							{
								num = 1;
								for (;;)
								{
									IEnumerator<IHPageBreak> enumerator2;
									switch (num)
									{
									case 0:
										enumerator2.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0299;
									}
									if (enumerator2 == null)
									{
										break;
									}
									num = 0;
								}
								IL_0299:;
							}
							goto IL_029C;
							IL_0A58:
							IEnumerator<IVPageBreak> enumerator = A_0.VPageBreaks.GetEnumerator();
							num = 5;
							continue;
						}
						case 44:
							num = 90;
							continue;
						case 45:
							goto IL_0B72;
						case 46:
							goto IL_04ED;
						case 47:
							A_1 = this.ᜀ(A_0, A_1, sprᱥ, sprᱥ2);
							pdfPageSettings = this.ᜄ.PageSettings;
							num = 10;
							continue;
						case 48:
							if (num9 >= array[1])
							{
								num = 17;
								continue;
							}
							goto IL_0A44;
						case 49:
							goto IL_092A;
						case 50:
							this.ᜉ = this.ᜀ(A_0, num13, num14, array[0], array[1], A_1, num15, num16, sprᱥ, sprᱥ2, true);
							flag = false;
							num16 += (float)num8;
							pdfGraphicsState = this.ᜅ.Canvas.Save();
							this.ᜅ.Canvas.TranslateTransform(0f, (float)num8);
							num = 79;
							continue;
						case 51:
							if (array != null)
							{
								num = 23;
								continue;
							}
							goto IL_0309;
						case 52:
							if (num10 != 1)
							{
								num = 31;
								continue;
							}
							num = 28;
							continue;
						case 53:
							if (num13 == 0)
							{
								num = 63;
								continue;
							}
							goto IL_09BC;
						case 54:
							if (this.ᜐ.IsBlank)
							{
								num = 82;
								continue;
							}
							goto IL_0448;
						case 55:
							if ((float)num7 > num5)
							{
								num = 40;
								continue;
							}
							num = 68;
							continue;
						case 56:
							if (this.ᜐ.HasPictures)
							{
								num = 16;
								continue;
							}
							goto IL_0BBD;
						case 57:
							list.Add((num3 == lastColumn) ? ((int)Math.Ceiling((double)num4)) : num2);
							list2.Add(num3);
							num2 = 0;
							num = 29;
							continue;
						case 58:
							goto IL_096B;
						case 59:
						{
							if (num3 > lastColumn)
							{
								num = 74;
								continue;
							}
							int num11 = sprᱥ2.ᜀ(num3);
							num2 += num11;
							num = 18;
							continue;
						}
						case 60:
						{
							int num17;
							if (num7 >= num17)
							{
								num = 19;
								continue;
							}
							goto IL_049A;
						}
						case 61:
							if (num18 >= list2.Count)
							{
								num = 24;
								continue;
							}
							num = 88;
							continue;
						case 62:
							goto IL_0C0F;
						case 63:
							num13 = 1;
							num = 86;
							continue;
						case 64:
							num2 = (int)Math.Ceiling((double)num4);
							num = 75;
							continue;
						case 65:
							num19 = list2[num18 - 1] + 1;
							goto IL_0A08;
						case 66:
							if (list5.Contains(num9))
							{
								num = 9;
								continue;
							}
							goto IL_0C0F;
						case 67:
							num19 = list2[0];
							goto IL_0A08;
						case 68:
							if (num9 != lastRow)
							{
								num = 35;
								continue;
							}
							goto IL_05D7;
						case 69:
							goto IL_03D5;
						case 70:
						{
							if (num9 > lastRow)
							{
								num = 0;
								continue;
							}
							int num17 = sprᱥ.ᜀ(num9);
							num7 += num17;
							num = 55;
							continue;
						}
						case 71:
							if (num6 > array[1])
							{
								num = 50;
								continue;
							}
							goto IL_0309;
						case 72:
							if (this.EnableExcelPageBreak)
							{
								num = 81;
								continue;
							}
							goto IL_0C51;
						case 73:
							if (list3.Contains(num3))
							{
								num = 46;
								continue;
							}
							goto IL_03D5;
						case 74:
							num15 = 0f;
							num18 = 1;
							num = 78;
							continue;
						case 75:
							goto IL_0727;
						case 76:
							if (num2 != 0)
							{
								num = 6;
								continue;
							}
							goto IL_0BBD;
						case 77:
							num15 += num4;
							num18++;
							num = 87;
							continue;
						case 78:
							goto IL_0C26;
						case 79:
							goto IL_0309;
						case 80:
							goto IL_06BF;
						case 81:
						{
							IEnumerator<IHPageBreak> enumerator2 = A_0.HPageBreaks.GetEnumerator();
							num = 43;
							continue;
						}
						case 82:
							goto IL_029C;
						case 83:
							goto IL_0BBD;
						case 84:
							goto IL_03AB;
						case 85:
							goto IL_0C0F;
						case 86:
							goto IL_09BC;
						case 87:
							goto IL_0C26;
						case 88:
							if (num18 != 1)
							{
								num = 11;
								continue;
							}
							num = 67;
							continue;
						case 89:
							goto IL_0B72;
						case 90:
							if (num9 >= array[1])
							{
								num = 34;
								continue;
							}
							goto IL_0B5E;
						case 91:
							if (pdfGraphicsState != null)
							{
								num = 13;
								continue;
							}
							goto IL_03AB;
						}
						break;
						IL_029C:
						num = 56;
						continue;
						IL_0309:
						int num20;
						this.ᜉ = this.ᜀ(A_0, num13, num14, num6, num20, A_1, num15, num16, sprᱥ, sprᱥ2, flag);
						num = 91;
						continue;
						IL_03AB:
						num = 12;
						continue;
						IL_03D5:
						num3++;
						num = 32;
						continue;
						IL_0417:
						num2 = list[num18 - 1];
						num = 76;
						continue;
						IL_0448:
						pdfGraphicsState = null;
						flag = true;
						num = 51;
						continue;
						IL_049A:
						list4.Add(num9);
						num = 38;
						continue;
						IL_04ED:
						num = 57;
						continue;
						IL_05D7:
						list4.Add(num9);
						num = 8;
						continue;
						IL_0612:
						num5 = pdfPageSettings.Height - (pdfPageSettings.Margins.Top + pdfPageSettings.Margins.Bottom);
						num4 = pdfPageSettings.Width - (pdfPageSettings.Margins.Left + pdfPageSettings.Margins.Right);
						lastColumn = A_1.LastColumn;
						lastRow = A_1.LastRow;
						sprᱥ.ᜀ(1, lastRow);
						sprᱥ2.ᜀ(1, lastColumn);
						list5 = new List<int>();
						list3 = new List<int>();
						num = 72;
						continue;
						IL_06BF:
						num = 21;
						continue;
						IL_0727:
						list.Add(num2);
						list2.Add(num3);
						num2 = 0;
						num = 69;
						continue;
						IL_0847:
						num = 25;
						continue;
						IL_092A:
						num9 = 1;
						num = 45;
						continue;
						IL_096B:
						num20 = list4[num10];
						this.ᜐ = A_0.Range[num6, num13, num20, num14];
						num = 54;
						continue;
						IL_09BC:
						num14 = list2[num18];
						num16 = 0f;
						num10 = 1;
						num = 14;
						continue;
						IL_0A08:
						num13 = num19;
						num = 53;
						continue;
						IL_0A44:
						num7 = 0;
						num = 62;
						continue;
						IL_0B5E:
						num7 = 0;
						num = 85;
						continue;
						IL_0B72:
						num = 70;
						continue;
						IL_0BBD:
						num16 += num5;
						num10++;
						num = 80;
						continue;
						IL_0C0F:
						num9++;
						num = 89;
						continue;
						IL_0C26:
						num = 61;
						continue;
						IL_0C51:
						list4 = new List<int>();
						list4.Add(1);
						num7 = 0;
						array = this.ᜀ(A_0);
						num8 = 0;
						num = 37;
						continue;
						IL_0CCA:
						num6 = num12;
						num = 39;
						continue;
						IL_0CF0:
						num = 59;
					}
				}
				IL_0C4C:
				return this.ᜉ;
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000107B0 File Offset: 0x0000E9B0
		private RectangleF ᜀ(XlsRange A_0, RectangleF A_1, sprᱥ A_2, int A_3, spr\u24F1 A_4)
		{
			switch (0)
			{
			default:
			{
				RectangleF rectangleF;
				int num2;
				int num6;
				for (;;)
				{
					rectangleF = A_1;
					int num = 21;
					for (;;)
					{
						int num3;
						int num4;
						long num5;
						SizeF sizeF;
						Worksheet worksheet;
						int num7;
						int num8;
						int num9;
						int maxColumnCount;
						switch (num)
						{
						case 0:
							return rectangleF;
						case 1:
							num2 = 1;
							num = 25;
							continue;
						case 2:
							if (!A_0.IsWrapText)
							{
								num = 32;
								continue;
							}
							return rectangleF;
						case 3:
							num = 19;
							continue;
						case 4:
							goto IL_041A;
						case 5:
							if (!A_0.HasString)
							{
								num = 9;
								continue;
							}
							goto IL_0117;
						case 6:
							num3 = 1;
							num = 11;
							continue;
						case 7:
							goto IL_00D4;
						case 8:
							num4 = -1;
							num = 18;
							continue;
						case 9:
							num = 34;
							continue;
						case 10:
						{
							GraphicsUnit graphicsUnit = GraphicsUnit.Pixel;
							sizeF = this.\u171C[num5].GetBounds(ref graphicsUnit).Size;
							num = 17;
							continue;
						}
						case 11:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0261;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								goto IL_02BE;
							}
							break;
						case 12:
							goto IL_0189;
						case 13:
							num = 2;
							continue;
						case 14:
							goto IL_041A;
						case 15:
							if (this.\u171C.ContainsKey(num5))
							{
								num = 10;
								continue;
							}
							sizeF = worksheet.ᜀ(A_0, false, false);
							num = 20;
							continue;
						case 16:
							if (num3 == 0)
							{
								num = 6;
								continue;
							}
							goto IL_02BE;
						case 17:
							goto IL_03A0;
						case 18:
							goto IL_03D8;
						case 19:
							if (num6 > 0)
							{
								num = 24;
								continue;
							}
							goto IL_01A2;
						case 20:
							goto IL_03A0;
						case 21:
							if (!A_0.IsBlank)
							{
								num = 13;
								continue;
							}
							return rectangleF;
						case 22:
							num = 31;
							continue;
						case 23:
						{
							HorizontalAlignType horizontalAlignment;
							if (horizontalAlignment == HorizontalAlignType.Right)
							{
								num = 8;
								continue;
							}
							goto IL_03D8;
						}
						case 24:
							num = 35;
							continue;
						case 25:
							goto IL_0275;
						case 26:
							goto IL_0261;
						case 27:
							if (A_4.IsBlank)
							{
								num = 22;
								continue;
							}
							goto IL_01A2;
						case 28:
							num7 = 1;
							num = 7;
							continue;
						case 29:
							if (num2 == 0)
							{
								num = 1;
								continue;
							}
							goto IL_044D;
						case 30:
						{
							if (num8 <= num9)
							{
								num = 0;
								continue;
							}
							HorizontalAlignType horizontalAlignment = A_0.Style.HorizontalAlignment;
							num4 = 1;
							num = 23;
							continue;
						}
						case 31:
							if (num6 < maxColumnCount)
							{
								num = 3;
								continue;
							}
							goto IL_01A2;
						case 32:
							num = 5;
							continue;
						case 33:
							if (num7 == 0)
							{
								num = 28;
								continue;
							}
							goto IL_00D4;
						case 34:
							if (A_0.FormulaStringValue == null)
							{
								num = 12;
								continue;
							}
							goto IL_0117;
						case 35:
							if (num8 <= num9)
							{
								num = 26;
								continue;
							}
							num7 = A_4.Column;
							num = 33;
							continue;
						}
						break;
						IL_00D4:
						num9 += A_2.ᜀ(num7);
						num6 += num4;
						int row;
						A_4.ᜀ(row, num6 + num4);
						num = 4;
						continue;
						IL_0117:
						row = A_0.Row;
						num3 = A_0.Column;
						num = 16;
						continue;
						IL_01A2:
						num2 = Math.Min(num6, A_0.Column);
						num = 29;
						continue;
						IL_0261:
						goto IL_01A2;
						IL_02BE:
						num6 = num3;
						worksheet = A_0.Worksheet as Worksheet;
						maxColumnCount = worksheet.ParentWorkbook.MaxColumnCount;
						sizeF = SizeF.Empty;
						num5 = (long)(A_0.Row | A_0.Column);
						num = 15;
						continue;
						IL_03A0:
						num9 = A_2.ᜀ(num3);
						num8 = (int)sizeF.Width;
						num = 30;
						continue;
						IL_03D8:
						A_4.ᜀ(row, num6 + num4);
						num = 14;
						continue;
						IL_041A:
						num = 27;
					}
				}
				IL_0189:
				return rectangleF;
				IL_0275:
				IL_044D:
				int num10 = Math.Max(num6, A_0.Column);
				int num11 = A_2.ᜀ(A_3, num2 - 1);
				int num12 = A_2.ᜀ(num2, num10);
				return new RectangleF((float)num11, A_1.Y, (float)num12, A_1.Height);
			}
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00010C4C File Offset: 0x0000EE4C
		private float ᜀ(IBorder A_0)
		{
			for (;;)
			{
				LineStyleType lineStyle = A_0.LineStyle;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_011C;
					case 1:
						switch (lineStyle)
						{
						case LineStyleType.Thin:
						case LineStyleType.Dashed:
						case LineStyleType.Dotted:
						case LineStyleType.Hair:
						case LineStyleType.DashDot:
						case LineStyleType.DashDotDot:
							this.ᜂ = 0.75f;
							num = 0;
							continue;
						case LineStyleType.Medium:
						case LineStyleType.MediumDashed:
						case LineStyleType.MediumDashDot:
						case LineStyleType.MediumDashDotDot:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00EC;
							default:
								if (false)
								{
								}
								this.ᜂ = 1.5f;
								num = 7;
								continue;
							}
							break;
						case LineStyleType.Thick:
							this.ᜂ = 2f;
							num = 2;
							continue;
						case LineStyleType.Double:
							this.ᜂ = 0.5f;
							num = 6;
							continue;
						case LineStyleType.SlantedDashDot:
							this.ᜂ = 1.5f;
							num = 5;
							continue;
						default:
							num = 3;
							continue;
						}
						break;
					case 2:
						goto IL_00A8;
					case 3:
						if (true)
						{
						}
						num = 4;
						continue;
					case 4:
						goto IL_00EC;
					case 5:
						goto IL_0134;
					case 6:
						goto IL_0104;
					case 7:
						goto IL_00DF;
					}
					break;
				}
			}
			IL_00A8:
			IL_00DF:
			IL_00EC:
			IL_0104:
			IL_011C:
			IL_0134:
			return this.ᜂ;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00010D98 File Offset: 0x0000EF98
		private string ᜁ(string A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						IL_0096:
						StringBuilder stringBuilder;
						A_0 = stringBuilder.ToString();
						num = 4;
						continue;
					}
					case 1:
						goto IL_005A;
					case 2:
						goto IL_005A;
					case 3:
					{
						StringBuilder stringBuilder = new StringBuilder(A_0);
						int num2 = 0;
						int num3 = 1;
						int length = A_0.Length;
						num = 2;
						continue;
					}
					case 4:
						return A_0;
					case 5:
					{
						int num2;
						int length;
						if (num2 >= length)
						{
							num = 0;
							continue;
						}
						StringBuilder stringBuilder;
						int num3;
						stringBuilder.Insert(num3, '\n');
						num2++;
						num3 += 2;
						num = 1;
						continue;
					}
					}
					if (A_1 == 255)
					{
						num = 3;
						continue;
					}
					break;
					IL_005A:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0096;
					default:
						if (false)
						{
						}
						num = 5;
						break;
					}
				}
				return A_0;
			}
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00010E94 File Offset: 0x0000F094
		private int ᜁ(int A_0)
		{
			if (A_0 > 90)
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
					A_0 -= 90;
					return A_0;
				}
			}
			if (true)
			{
			}
			A_0 = -A_0;
			return A_0;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00010EE4 File Offset: 0x0000F0E4
		private Font ᜀ(string A_0, int A_1)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				FontStyle fontStyle;
				FontStyle fontStyle2;
				string text;
				for (;;)
				{
					fontStyle = FontStyle.Regular;
					fontStyle2 = FontStyle.Regular;
					new Font(SheetFinishedEventHandler.b("\uedb8튺킼\udabe닀\ue3c2评ꋆ뻈\uebca鿌ꃎ볐닒믔", num), 12f);
					text = SheetFinishedEventHandler.b("\uedb8튺킼\udabe닀\ue3c2评ꋆ뻈\uebca鿌ꃎ볐닒믔", num);
					string[] array = A_0.Split(new char[] { '"' })[1].Split(new char[] { ',' });
					int num2 = 11;
					for (;;)
					{
						IL_0019:
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_00ED;
						case 1:
						{
							string[] array2;
							while (array2[num3] == SheetFinishedEventHandler.b("\ufbb8풺톼\udbbe", num))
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
									num2 = 3;
									goto IL_0019;
								}
							}
							goto IL_00ED;
						}
						case 2:
						{
							text = array[0];
							string[] array2 = array[1].Split(new char[] { ' ' });
							num3 = 0;
							num2 = 7;
							continue;
						}
						case 3:
							fontStyle = FontStyle.Bold;
							num2 = 0;
							continue;
						case 4:
						{
							string[] array2;
							if (array2[num3] == SheetFinishedEventHandler.b("\uf0b8쾺\udcbc펾\ua8c0ꃂ", num))
							{
								num2 = 6;
								continue;
							}
							goto IL_01C5;
						}
						case 5:
							goto IL_01C5;
						case 6:
							fontStyle2 = FontStyle.Italic;
							num2 = 5;
							continue;
						case 7:
							goto IL_0174;
						case 8:
							goto IL_0194;
						case 9:
							goto IL_0174;
						case 10:
						{
							string[] array2;
							if (num3 >= array2.Length)
							{
								num2 = 8;
								continue;
							}
							num2 = 1;
							continue;
						}
						case 11:
							if (array.Length > 1)
							{
								num2 = 2;
								continue;
							}
							goto IL_01F4;
						}
						break;
						IL_00ED:
						num2 = 4;
						continue;
						IL_0174:
						num2 = 10;
						continue;
						IL_01C5:
						if (true)
						{
						}
						num3++;
						num2 = 9;
					}
				}
				IL_0194:
				IL_01F4:
				return new Font(text, (float)A_1, fontStyle | fontStyle2);
			}
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000110F0 File Offset: 0x0000F2F0
		private Font ᜀ(ExcelFont A_0, string A_1, int A_2)
		{
			int num = 5;
			FontStyle fontStyle;
			FontStyle fontStyle2;
			FontStyle fontStyle3;
			for (;;)
			{
				new Font(A_1, (float)A_2);
				fontStyle = FontStyle.Regular;
				int num2 = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						fontStyle = FontStyle.Bold;
						num2 = 1;
						continue;
					case 1:
						goto IL_00B2;
					case 2:
						fontStyle2 = FontStyle.Underline;
						num2 = 9;
						continue;
					case 3:
						if (A_0.IsBold)
						{
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012A;
						default:
							if (false)
							{
							}
							fontStyle = FontStyle.Regular;
							num2 = 7;
							continue;
						}
						break;
					case 4:
						goto IL_012A;
					case 5:
						fontStyle3 = FontStyle.Italic;
						num2 = 4;
						continue;
					case 6:
						if (A_0.Underline.ToString() == SheetFinishedEventHandler.b("\uefbbힽ꺿ꗁ\ua8c3ꏅ", num))
						{
							num2 = 2;
							continue;
						}
						goto IL_012F;
					case 7:
						goto IL_00B2;
					case 8:
						if (A_0.IsItalic)
						{
							num2 = 5;
							continue;
						}
						goto IL_0073;
					case 9:
						goto IL_00F0;
					}
					break;
					IL_0073:
					fontStyle2 = FontStyle.Regular;
					num2 = 6;
					continue;
					IL_012A:
					goto IL_0073;
					IL_00B2:
					fontStyle3 = FontStyle.Regular;
					num2 = 8;
				}
			}
			IL_00F0:
			IL_012F:
			return new Font(A_1, (float)A_2, fontStyle | fontStyle3 | fontStyle2);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0001123C File Offset: 0x0000F43C
		private Color ᜀ(string A_0)
		{
			switch (0)
			{
			default:
			{
				Color color;
				for (;;)
				{
					color = default(Color);
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B8;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								if (A_0.Length > 1)
								{
									num = 1;
									continue;
								}
								return color;
							}
							break;
						case 1:
						{
							int num2 = int.Parse(A_0.Substring(1, 2), NumberStyles.HexNumber);
							int num3 = int.Parse(A_0.Substring(3, 2), NumberStyles.HexNumber);
							int num4 = int.Parse(A_0.Substring(5, 2), NumberStyles.HexNumber);
							color = Color.FromArgb(num2, num3, num4);
							goto IL_00B8;
						}
						case 2:
							return color;
						}
						break;
						IL_00B8:
						num = 2;
					}
				}
				return color;
			}
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00011310 File Offset: 0x0000F510
		private float ᜀ(PdfDocument A_0, Worksheet A_1, string A_2, PdfPageTemplateElement A_3, float A_4, Dictionary<int, Dictionary<Color, Font>> A_5, float A_6)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				Font font = new Font(SheetFinishedEventHandler.b("\uefba풼튾꓀냂\ue5c4视곈볊\uedcc鷎뻐뻒듔맖", num), 12f);
				Color color = default(Color);
				Dictionary<int, Dictionary<Color, Font>>.Enumerator enumerator = A_5.GetEnumerator();
				try
				{
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								num2 = 1;
								continue;
							}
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
								KeyValuePair<int, Dictionary<Color, Font>> keyValuePair = enumerator.Current;
								Dictionary<Color, Font>.Enumerator enumerator2 = keyValuePair.Value.GetEnumerator();
								num2 = 4;
								continue;
							}
							}
							break;
						case 1:
							goto IL_0156;
						case 2:
							goto IL_0162;
						case 4:
							try
							{
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 3;
										continue;
									case 1:
									{
										Dictionary<Color, Font>.Enumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num2 = 0;
											continue;
										}
										KeyValuePair<Color, Font> keyValuePair2 = enumerator2.Current;
										color = keyValuePair2.Key;
										font = keyValuePair2.Value;
										num2 = 2;
										continue;
									}
									case 3:
										goto IL_0143;
									}
									IL_00FA:
									num2 = 1;
									continue;
									goto IL_00FA;
								}
								IL_0143:
								break;
							}
							finally
							{
								Dictionary<Color, Font>.Enumerator enumerator2;
								((IDisposable)enumerator2).Dispose();
							}
							goto IL_0156;
						}
						IL_00B2:
						num2 = 0;
						continue;
						goto IL_00B2;
						IL_0156:
						num2 = 2;
					}
					IL_0162:;
				}
				finally
				{
					if (true)
					{
					}
					((IDisposable)enumerator).Dispose();
				}
				A_3.Graphics.DrawString(A_2, new PdfTrueTypeFont(font, this.ᜌ.EmbedFonts), new PdfSolidBrush(color), new PointF(A_4, A_6));
				return A_6 + font.Size;
			}
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00011508 File Offset: 0x0000F708
		private void ᜀ(Dictionary<string, string> A_0, PdfDocument A_1, Worksheet A_2, float A_3, PdfPageTemplateElement A_4, string A_5, float A_6)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				string[] array = new string[10];
				DateTime now = DateTime.Now;
				float num2 = 0f;
				Dictionary<string, string>.Enumerator enumerator = A_0.GetEnumerator();
				try
				{
					int num3 = 25;
					for (;;)
					{
						string[] array2;
						int num5;
						int num6;
						Dictionary<int, Dictionary<Color, Font>> dictionary;
						StringBuilder stringBuilder;
						KeyValuePair<string, string> keyValuePair;
						float num7;
						switch (num3)
						{
						case 0:
							goto IL_0885;
						case 1:
							num3 = 19;
							continue;
						case 2:
						{
							string text;
							int num4 = text.LastIndexOf('"');
							text = text.Substring(num4, text.Length);
							num3 = 24;
							continue;
						}
						case 3:
						{
							string[] files = Directory.GetFiles(Directory.GetCurrentDirectory(), SheetFinishedEventHandler.b("钽\ueebf닁ꃃꃅ", num));
							Array.Copy(array2, num5, array, 0, num6 - num5);
							dictionary = this.ᜀ(array, num6 - num5);
							stringBuilder.Append(files[0]);
							num5 = num6 + 1;
							num3 = 13;
							continue;
						}
						case 4:
						{
							string text2;
							if ((text2 = array2[num6].Trim()) != null)
							{
								num3 = 8;
								continue;
							}
							goto IL_01C7;
						}
						case 5:
							goto IL_03CB;
						case 6:
							goto IL_01C7;
						case 7:
							goto IL_0370;
						case 8:
							num3 = 39;
							continue;
						case 9:
							if (num6 >= array2.Length)
							{
								num3 = 1;
								continue;
							}
							num3 = 4;
							continue;
						case 10:
							num3 = 12;
							continue;
						case 11:
							num3 = 16;
							continue;
						case 12:
							goto IL_08D0;
						case 13:
							goto IL_01C7;
						case 14:
							goto IL_01C7;
						case 15:
							if (array2[array2.Length - 1].Length > 1)
							{
								num3 = 28;
								continue;
							}
							break;
						case 16:
							goto IL_01C7;
						case 17:
							goto IL_01C7;
						case 18:
							goto IL_089C;
						case 19:
							if (stringBuilder.Length != 0)
							{
								num3 = 30;
								continue;
							}
							goto IL_015A;
						case 20:
						{
							FileInfo[] files2;
							if (files2.Length != 0)
							{
								num3 = 21;
								continue;
							}
							goto IL_0885;
						}
						case 21:
						{
							FileInfo[] files2;
							stringBuilder.Append(files2[0].ToString());
							num3 = 0;
							continue;
						}
						case 22:
							goto IL_01C7;
						case 23:
							num2 = 0f;
							num3 = 7;
							continue;
						case 24:
							goto IL_07E7;
						case 26:
						{
							string text = text.Substring(7, text.Length - 7);
							num3 = 36;
							continue;
						}
						case 27:
							goto IL_01C7;
						case 28:
						{
							string text = array2[array2.Length - 1];
							num3 = 33;
							continue;
						}
						case 29:
							if (keyValuePair.Key == SheetFinishedEventHandler.b("\uecbd", num))
							{
								num3 = 41;
								continue;
							}
							goto IL_0370;
						case 30:
							num7 = this.ᜀ(A_1, A_2, stringBuilder.ToString(), A_4, num2, dictionary, num7);
							num3 = 40;
							continue;
						case 31:
							if (keyValuePair.Key == SheetFinishedEventHandler.b("\uf2bd", num))
							{
								num3 = 23;
								continue;
							}
							num3 = 38;
							continue;
						case 32:
							goto IL_01C7;
						case 33:
						{
							string text;
							if (text[0] == 'K')
							{
								num3 = 26;
								continue;
							}
							num3 = 35;
							continue;
						}
						case 34:
							if (!enumerator.MoveNext())
							{
								num3 = 10;
								continue;
							}
							keyValuePair = enumerator.Current;
							num3 = 31;
							continue;
						case 35:
						{
							string text;
							if (text[0] == '"')
							{
								num3 = 2;
								continue;
							}
							goto IL_07E7;
						}
						case 36:
							goto IL_07E7;
						case 37:
						{
							if (array2[num6 - 1] == SheetFinishedEventHandler.b("\ue4bd", num))
							{
								num3 = 3;
								continue;
							}
							FileInfo[] files2 = new DirectoryInfo(Directory.GetCurrentDirectory()).GetFiles(SheetFinishedEventHandler.b("钽\ueebf닁ꃃꃅ", num));
							Array.Copy(array2, num5, array, 0, num6 - num5);
							dictionary = this.ᜀ(array, num6 - num5);
							num3 = 20;
							continue;
						}
						case 38:
							if (keyValuePair.Key == SheetFinishedEventHandler.b("ﶽ", num))
							{
								num3 = 44;
								continue;
							}
							num3 = 29;
							continue;
						case 39:
							if (spr\u224A.ᜄ == null)
							{
								num3 = 49;
								continue;
							}
							goto IL_03CB;
						case 40:
							goto IL_015A;
						case 41:
							num2 = A_3;
							num3 = 47;
							continue;
						case 42:
						{
							int num8;
							switch (num8)
							{
							case 0:
								Array.Copy(array2, num5, array, 0, num6 - num5);
								dictionary = this.ᜀ(array, num6 - num5);
								stringBuilder.Append(A_2.Name);
								num5 = num6 + 1;
								num3 = 48;
								continue;
							case 1:
								Array.Copy(array2, num5, array, 0, num6 - num5);
								dictionary = this.ᜀ(array, num6 - num5);
								stringBuilder.Append(this.ᜈ++);
								num5 = num6 + 1;
								num3 = 22;
								continue;
							case 2:
								Array.Copy(array2, num5, array, 0, num6 - num5);
								dictionary = this.ᜀ(array, num6 - num5);
								stringBuilder.Append(this.ᜈ);
								num5 = num6 + 1;
								num3 = 17;
								continue;
							case 3:
								Array.Copy(array2, num5, array, 0, num6 - num5);
								dictionary = this.ᜀ(array, num6 - num5);
								stringBuilder.Append(now.ToShortDateString());
								num5 = num6 + 1;
								num3 = 6;
								continue;
							case 4:
								Array.Copy(array2, num5, array, 0, num6 - num5);
								dictionary = this.ᜀ(array, num6 - num5);
								stringBuilder.Append(now.ToShortTimeString());
								num5 = num6 + 1;
								num3 = 14;
								continue;
							case 5:
								num3 = 37;
								continue;
							case 6:
								num2 = this.ᜀ(A_2, this.ᜉ.PageSettings.Width, A_6, A_4, keyValuePair.Key, A_5);
								num3 = 27;
								continue;
							default:
								num3 = 11;
								continue;
							}
							break;
						}
						case 44:
							num2 = A_3 / 2f;
							num3 = 51;
							continue;
						case 45:
							num3 = 42;
							continue;
						case 46:
							goto IL_089C;
						case 47:
							IL_03C9:
							goto IL_0370;
						case 48:
							goto IL_01C7;
						case 49:
							spr\u224A.ᜄ = new Dictionary<string, int>(7)
							{
								{
									SheetFinishedEventHandler.b("ﾽ", num),
									0
								},
								{
									SheetFinishedEventHandler.b("\ueebd", num),
									1
								},
								{
									SheetFinishedEventHandler.b("\uf0bd", num),
									2
								},
								{
									SheetFinishedEventHandler.b("諾", num),
									3
								},
								{
									SheetFinishedEventHandler.b("\ueabd", num),
									4
								},
								{
									SheetFinishedEventHandler.b("\uf8bd", num),
									5
								},
								{
									SheetFinishedEventHandler.b("尿", num),
									6
								}
							};
							num3 = 5;
							continue;
						case 50:
						{
							string text2;
							int num8;
							if (spr\u224A.ᜄ.TryGetValue(text2, out num8))
							{
								num3 = 45;
								continue;
							}
							goto IL_01C7;
						}
						case 51:
							goto IL_0370;
						}
						goto IL_0126;
						IL_015A:
						num3 = 15;
						continue;
						IL_01C7:
						num6++;
						num3 = 46;
						continue;
						IL_02B2:
						num3 = 34;
						continue;
						IL_0126:
						goto IL_02B2;
						IL_0370:
						array2 = keyValuePair.Value.Split(new char[] { '&' });
						dictionary = new Dictionary<int, Dictionary<Color, Font>>();
						num5 = 1;
						num7 = 0f;
						stringBuilder = new StringBuilder();
						num6 = 0;
						num3 = 18;
						continue;
						IL_07E7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03C9;
						default:
						{
							if (false)
							{
							}
							Array.Copy(array2, num5, array, 0, array2.Length - num5);
							dictionary = this.ᜀ(array, array2.Length - num5);
							string text;
							num7 = this.ᜀ(A_1, A_2, text, A_4, num2, dictionary, num7);
							num3 = 43;
							continue;
						}
						}
						IL_03CB:
						num3 = 50;
						continue;
						IL_0885:
						num5 = num6 + 1;
						num3 = 32;
						continue;
						IL_089C:
						num3 = 9;
					}
					IL_08D0:;
				}
				finally
				{
					if (true)
					{
					}
					((IDisposable)enumerator).Dispose();
				}
				return;
			}
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00011E1C File Offset: 0x0001001C
		private Dictionary<int, Dictionary<Color, Font>> ᜀ(string[] A_0, int A_1)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				Dictionary<int, Dictionary<Color, Font>> dictionary;
				Dictionary<Color, Font> dictionary2;
				Font font;
				Color color;
				for (;;)
				{
					dictionary = new Dictionary<int, Dictionary<Color, Font>>();
					dictionary2 = new Dictionary<Color, Font>();
					int num2 = 8;
					font = new Font(SheetFinishedEventHandler.b("鷈ꋊꃌ\uaaceꋐ\uf3d2鯔닖께ﯚ远냞賠苢诤", num), (float)num2);
					string text = null;
					color = Color.FromArgb(255, 0, 0, 0);
					int num3 = 0;
					int num4 = 1;
					for (;;)
					{
						if (true)
						{
						}
						switch (num4)
						{
						case 0:
							goto IL_017B;
						case 1:
							goto IL_00AF;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_018C;
							default:
								if (false)
								{
								}
								if (A_0[num3].Substring(0, 1) == SheetFinishedEventHandler.b("苈", num))
								{
									num4 = 3;
									continue;
								}
								goto IL_01F0;
							}
							break;
						case 3:
							color = this.ᜀ(A_0[num3]);
							goto IL_018C;
						case 4:
							goto IL_00AF;
						case 5:
							num4 = 10;
							continue;
						case 6:
							if (A_0[num3].Length == 2)
							{
								num4 = 8;
								continue;
							}
							goto IL_019A;
						case 7:
							goto IL_019A;
						case 8:
							num2 = int.Parse(A_0[num3].Trim(), NumberStyles.Any);
							num4 = 7;
							continue;
						case 9:
							font = this.ᜀ(text, num2);
							num4 = 0;
							continue;
						case 10:
							if (text != null)
							{
								num4 = 9;
								continue;
							}
							goto IL_021D;
						case 11:
							goto IL_014E;
						case 12:
							goto IL_01F0;
						case 13:
							text = A_0[num3];
							num4 = 11;
							continue;
						case 14:
							if (num3 >= A_1)
							{
								num4 = 5;
								continue;
							}
							num4 = 6;
							continue;
						case 15:
							if (A_0[num3].IndexOf('"') == 0)
							{
								num4 = 13;
								continue;
							}
							goto IL_014E;
						}
						break;
						IL_00AF:
						num4 = 14;
						continue;
						IL_014E:
						num3++;
						num4 = 4;
						continue;
						IL_018C:
						num4 = 12;
						continue;
						IL_019A:
						num4 = 2;
						continue;
						IL_01F0:
						num4 = 15;
					}
				}
				IL_017B:
				IL_021D:
				dictionary2.Add(color, font);
				dictionary.Add(1, dictionary2);
				return dictionary;
			}
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00012064 File Offset: 0x00010264
		private PdfTextAlignment ᜀ(IExtendedFormat A_0, XlsRange A_1)
		{
			for (;;)
			{
				int horizontalAlignment = (int)A_0.HorizontalAlignment;
				int num = 8;
				for (;;)
				{
					XlsWorkbook xlsWorkbook;
					switch (num)
					{
					case 0:
						return PdfTextAlignment.Left;
					case 1:
						if (A_1.FormulaStringValue == null)
						{
							num = 4;
							continue;
						}
						return PdfTextAlignment.Left;
					case 2:
						num = 12;
						continue;
					case 3:
						if (A_1.HasFormula)
						{
							num = 16;
							continue;
						}
						return PdfTextAlignment.Left;
					case 4:
						num = 13;
						continue;
					case 5:
						num = 0;
						continue;
					case 6:
						num = 9;
						continue;
					case 7:
						if (A_0.Rotation != 255)
						{
							num = 2;
							continue;
						}
						return PdfTextAlignment.Center;
					case 8:
						switch (horizontalAlignment)
						{
						case 0:
							num = 7;
							continue;
						case 1:
						case 4:
						case 5:
							return PdfTextAlignment.Left;
						case 2:
						case 6:
							return PdfTextAlignment.Center;
						case 3:
							return PdfTextAlignment.Right;
						default:
							num = 5;
							continue;
						}
						break;
					case 9:
						if (!A_1.HasFormulaBoolValue)
						{
							num = 15;
							continue;
						}
						return PdfTextAlignment.Left;
					case 10:
						if (xlsWorkbook.InnerFormats.ᜁ(A_0.NumberFormatIndex).ᜀ(A_1.NumberValue) != CellFormatType.Text)
						{
							num = 14;
							continue;
						}
						return PdfTextAlignment.Left;
					case 11:
						num = 3;
						continue;
					case 12:
						if (!A_1.HasNumber)
						{
							num = 11;
							continue;
						}
						goto IL_008F;
					case 13:
						if (!A_1.HasFormulaErrorValue)
						{
							num = 6;
							continue;
						}
						return PdfTextAlignment.Left;
					case 14:
						goto IL_00D5;
					case 15:
						goto IL_008F;
					case 16:
						if (true)
						{
						}
						num = 1;
						continue;
					}
					break;
					IL_008F:
					xlsWorkbook = A_1.Worksheet.Workbook as XlsWorkbook;
					num = 10;
				}
			}
			return PdfTextAlignment.Left;
			IL_00D5:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return PdfTextAlignment.Left;
			default:
				if (false)
				{
				}
				return PdfTextAlignment.Right;
			}
			return PdfTextAlignment.Center;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00012260 File Offset: 0x00010460
		private Rectangle ᜀ(Worksheet A_0, spr\u25A6.ᜀ A_1, int A_2, int A_3, sprᱥ A_4, sprᱥ A_5)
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
			int num = A_4.ᜁ(A_1.ᜂ());
			int num2 = A_5.ᜁ(A_1.ᜅ());
			num -= A_4.ᜁ(A_2 - 1);
			num2 -= A_5.ᜁ(A_3 - 1);
			int num3 = A_4.ᜀ(A_1.ᜂ() + 1, A_1.ᜇ() + 1);
			int num4 = A_5.ᜀ(A_1.ᜅ() + 1, A_1.ᜃ() + 1);
			return new Rectangle(num2, num, num4, num3);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0001230C File Offset: 0x0001050C
		private Point ᜀ(IShape A_0)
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
			int left = A_0.Left;
			int top = A_0.Top;
			return new Point(left, top);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0001235C File Offset: 0x0001055C
		private float ᜀ(spr\u192F A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				Bitmap bitmap = new Bitmap(1, 1);
				float num3;
				try
				{
					if (true)
					{
					}
					Graphics graphics = Graphics.FromImage(bitmap);
					Font font = A_0.ᜀ().GenerateNativeFont();
					string text = SheetFinishedEventHandler.b("ힹ", num);
					string text2 = SheetFinishedEventHandler.b("ힹ톻", num);
					SizeF sizeF = graphics.MeasureString(text, font);
					float num2 = graphics.MeasureString(text2, font).Width - sizeF.Width;
					num3 = (sizeF.Width - num2) * 0.8f;
				}
				finally
				{
					for (;;)
					{
						IL_0095:
						int num4 = 0;
						for (;;)
						{
							switch (num4)
							{
							case 1:
								goto IL_00EC;
							case 2:
								((IDisposable)bitmap).Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0095;
								default:
									if (false)
									{
									}
									num4 = 1;
									continue;
								}
								break;
							}
							if (bitmap == null)
							{
								goto IL_00EE;
							}
							num4 = 2;
						}
					}
					IL_00EC:
					IL_00EE:;
				}
				return num3;
			}
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00012474 File Offset: 0x00010674
		private float ᜀ(XlsRange A_0, int A_1)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				int num = 2;
				for (;;)
				{
					Bitmap bitmap;
					IFont font2;
					switch (num)
					{
					case 0:
						try
						{
							for (;;)
							{
								Graphics graphics = Graphics.FromImage(bitmap);
								Font font = font2.GenerateNativeFont();
								font = new Font(font.FontFamily, font.Size, font.Style);
								float num2 = 0f;
								int num3 = 26;
								int num4 = 0;
								num = 5;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										int num5;
										if (num5 >= num3)
										{
											num = 6;
											continue;
										}
										string text = new string((char)(num5 + 65), 1);
										num2 += graphics.MeasureString(text, font).Width;
										num5++;
										num = 7;
										continue;
									}
									case 1:
										goto IL_00CB;
									case 2:
									{
										int num5 = 0;
										num = 1;
										continue;
									}
									case 3:
									{
										if (num4 >= num3)
										{
											num = 2;
											continue;
										}
										string text2 = new string((char)(num4 + 97), 1);
										num2 += graphics.MeasureString(text2, font).Width;
										num4++;
										num = 8;
										continue;
									}
									case 4:
										goto IL_01C5;
									case 5:
										goto IL_0174;
									case 6:
										this.\u1712 = num2 / (float)(2 * num3);
										this.\u1712 = (float)Math.Round((double)this.\u1712, MidpointRounding.AwayFromZero);
										num = 4;
										continue;
									case 7:
										goto IL_00CB;
									case 8:
										goto IL_0174;
									}
									break;
									IL_00CB:
									num = 0;
									continue;
									IL_0174:
									num = 3;
								}
							}
							IL_01C5:
							goto IL_025E;
						}
						finally
						{
							for (;;)
							{
								IL_01CA:
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0221;
									case 2:
										((IDisposable)bitmap).Dispose();
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_01CA;
										default:
											if (false)
											{
											}
											num = 0;
											continue;
										}
										break;
									}
									if (bitmap == null)
									{
										goto IL_0223;
									}
									num = 2;
								}
							}
							IL_0221:
							IL_0223:;
						}
						goto IL_0224;
					case 1:
						goto IL_0224;
					}
					if (this.\u1712 <= 0f)
					{
						num = 1;
						continue;
					}
					break;
					IL_0224:
					font2 = A_0.Workbook.InnerExtFormats.ᜁ(A_0.Workbook.DefaultXFIndex).ᜀ();
					bitmap = new Bitmap(1, 1);
					num = 0;
				}
				IL_025E:
				return this.\u1712 * (float)A_1;
			}
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00012704 File Offset: 0x00010904
		private void ᜀ(BordersLineType A_0, out BordersLineType A_1, out BordersLineType A_2)
		{
			if (true)
			{
			}
			A_1 = (BordersLineType)(-1);
			A_2 = (BordersLineType)(-1);
			switch (A_0)
			{
			case BordersLineType.EdgeLeft:
			case BordersLineType.EdgeRight:
				A_1 = BordersLineType.EdgeTop;
				A_2 = BordersLineType.EdgeBottom;
				return;
			case BordersLineType.EdgeTop:
			case BordersLineType.EdgeBottom:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					A_1 = BordersLineType.EdgeLeft;
					A_2 = BordersLineType.EdgeRight;
					return;
				}
				break;
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00012774 File Offset: 0x00010974
		private PdfTextAlignment ᜁ(ITextBoxShape A_0)
		{
			for (;;)
			{
				CommentHAlignType halignment = A_0.HAlignment;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_004F;
					case 1:
						switch (halignment)
						{
						case CommentHAlignType.Left:
							return PdfTextAlignment.Left;
						case CommentHAlignType.Center:
							return PdfTextAlignment.Center;
						case CommentHAlignType.Right:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004F;
							default:
								goto IL_006F;
							}
							break;
						default:
							num = 0;
							continue;
						}
						break;
					case 2:
						goto IL_0057;
					}
					break;
					IL_004F:
					num = 2;
				}
			}
			return PdfTextAlignment.Center;
			IL_0057:
			if (true)
			{
			}
			return PdfTextAlignment.Justify;
			IL_006F:
			if (false)
			{
			}
			return PdfTextAlignment.Right;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00012804 File Offset: 0x00010A04
		private PdfVerticalAlignment ᜀ(IExtendedFormat A_0)
		{
			for (;;)
			{
				IL_0000:
				for (;;)
				{
					VerticalAlignType verticalAlignment = A_0.VerticalAlignment;
					int num = 1;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							num = 2;
							continue;
						case 1:
							switch (verticalAlignment)
							{
							case VerticalAlignType.Top:
								return PdfVerticalAlignment.Top;
							case VerticalAlignType.Center:
								return PdfVerticalAlignment.Middle;
							default:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								}
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 2:
							return PdfVerticalAlignment.Bottom;
						}
						break;
					}
				}
			}
			return PdfVerticalAlignment.Middle;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0001288C File Offset: 0x00010A8C
		private PdfVerticalAlignment ᜀ(ITextBoxShape A_0)
		{
			for (;;)
			{
				IL_0000:
				for (;;)
				{
					if (true)
					{
					}
					CommentVAlignType valignment = A_0.VAlignment;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return PdfVerticalAlignment.Top;
						case 1:
							switch (valignment)
							{
							case CommentVAlignType.Center:
								return PdfVerticalAlignment.Middle;
							case CommentVAlignType.Bottom:
								return PdfVerticalAlignment.Bottom;
							default:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								}
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 2:
							num = 0;
							continue;
						}
						break;
					}
				}
			}
			return PdfVerticalAlignment.Bottom;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00012914 File Offset: 0x00010B14
		private PdfPageBase ᜁ()
		{
			switch (0)
			{
			default:
			{
				PdfPageBase pdfPageBase;
				for (;;)
				{
					pdfPageBase = null;
					int num = 9;
					for (;;)
					{
						PdfPageSettings pdfPageSettings;
						switch (num)
						{
						case 0:
							pdfPageSettings = this.ᜋ[this.ᜏ];
							num = 12;
							continue;
						case 1:
							pdfPageBase = this.ᜄ.Pages.Add();
							num = 10;
							continue;
						case 2:
							num = 4;
							continue;
						case 3:
						{
							if (this.ᜋ.ContainsKey(this.ᜏ))
							{
								num = 0;
								continue;
							}
							pdfPageSettings = new PdfPageSettings();
							PageSetup pageSetup = this.ᜏ.PageSetup;
							num = 7;
							continue;
						}
						case 4:
							if (this.ᜌ.IsUsingExcelPageSetup)
							{
								num = 14;
								continue;
							}
							goto IL_02B6;
						case 5:
							goto IL_00F1;
						case 6:
							goto IL_01CE;
						case 7:
						{
							PageSetup pageSetup;
							if (pageSetup == null)
							{
								num = 15;
								continue;
							}
							pdfPageSettings.Width = (float)pageSetup.PageWidth;
							pdfPageSettings.Height = (float)pageSetup.PageHeight;
							float num2 = this.ᜍ.ConvertUnits((float)pageSetup.LeftMargin, PdfGraphicsUnit.Inch, PdfGraphicsUnit.Point);
							float num3 = this.ᜍ.ConvertUnits((float)pageSetup.TopMargin, PdfGraphicsUnit.Inch, PdfGraphicsUnit.Point);
							float num4 = this.ᜍ.ConvertUnits((float)pageSetup.RightMargin, PdfGraphicsUnit.Inch, PdfGraphicsUnit.Point);
							float num5 = this.ᜍ.ConvertUnits((float)pageSetup.BottomMargin, PdfGraphicsUnit.Inch, PdfGraphicsUnit.Point);
							pdfPageSettings.SetMargins(num2, num3, num4, num5);
							num = 20;
							continue;
						}
						case 8:
							if (this.ᜄ != null)
							{
								num = 1;
								continue;
							}
							goto IL_0294;
						case 9:
							if (this.ᜌ != null)
							{
								num = 2;
								continue;
							}
							goto IL_02B6;
						case 10:
							goto IL_00F1;
						case 11:
							goto IL_00F1;
						case 12:
							goto IL_00F1;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00F1;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num = 8;
								continue;
							}
							break;
						case 14:
							pdfPageSettings = null;
							num = 3;
							continue;
						case 15:
							pdfPageSettings.Size = PdfPageSize.A4;
							pdfPageSettings.SetMargins(51f, 54f, 51f, 54f);
							num = 18;
							continue;
						case 16:
							pdfPageBase.Canvas.Save();
							pdfPageBase.Canvas.ScaleTransform(this.\u1719, this.\u1719);
							num = 6;
							continue;
						case 17:
							if (this.FitToPage != FitToPageType.None)
							{
								num = 13;
								continue;
							}
							goto IL_0294;
						case 18:
							goto IL_00AE;
						case 19:
							if (this.\u1719 != 1f)
							{
								num = 16;
								continue;
							}
							goto IL_0348;
						case 20:
							goto IL_00AE;
						}
						break;
						IL_00AE:
						this.ᜋ[this.ᜏ] = pdfPageSettings;
						num = 11;
						continue;
						IL_00F1:
						num = 19;
						continue;
						IL_0294:
						pdfPageBase = this.ᜉ.Pages.Add();
						num = 5;
						continue;
						IL_02B6:
						num = 17;
					}
				}
				IL_01CE:
				IL_0348:
				this.\u1716.Add(this.ᜏ);
				return pdfPageBase;
			}
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00012C7C File Offset: 0x00010E7C
		private void ᜀ()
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
			this.ᜅ = this.ᜁ();
			this.ᜇ = this.ᜅ.Canvas;
			this.ᜈ++;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00012CE4 File Offset: 0x00010EE4
		private void ᜀ(Worksheet A_0, int A_1, int A_2, int A_3, int A_4, PdfCanvas A_5, sprᱥ A_6, sprᱥ A_7, PdfConverter.ᜁ A_8)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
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
						List<spr\u25A6.ᜀ> list = new List<spr\u25A6.ᜀ>();
						A_0.MergeCells.ᜀ(A_0[A_1, A_2, A_3, A_4], list);
						int num2 = 0;
						int count = list.Count;
						break;
					}
					}
					num = 5;
					continue;
				case 1:
					goto IL_0063;
				case 2:
					return;
				case 3:
				{
					if (true)
					{
					}
					int num2;
					int count;
					if (num2 >= count)
					{
						num = 2;
						continue;
					}
					List<spr\u25A6.ᜀ> list;
					A_8(A_0, list[num2], A_1, A_2, A_5, A_6, A_7);
					num2++;
					num = 1;
					continue;
				}
				case 5:
					goto IL_0063;
				}
				if (A_0.HasMergedCells)
				{
					num = 0;
					continue;
				}
				break;
				IL_0063:
				num = 3;
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00012DD0 File Offset: 0x00010FD0
		private Color ᜀ(Color A_0)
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
			return Color.FromArgb(255, (int)A_0.R, (int)A_0.G, (int)A_0.B);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00012E2C File Offset: 0x0001102C
		internal void ᜀ(int A_0, int A_1)
		{
			for (;;)
			{
				IL_0000:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
					{
						ProgressEventArgs e = new ProgressEventArgs(A_0, A_1, this);
						this.\u171D(this, e);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					case 2:
						if (true)
						{
						}
						break;
					}
					if (this.\u171D == null)
					{
						return;
					}
					num = 1;
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00012EB8 File Offset: 0x000110B8
		internal void ᜂ(int A_0)
		{
			for (;;)
			{
				IL_0000:
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
					{
						SheetFinishedEventArgs e = new SheetFinishedEventArgs(A_0, this);
						this.\u171E(this, e);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					}
					if (true)
					{
					}
					if (this.\u171E == null)
					{
						return;
					}
					num = 2;
				}
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00012F40 File Offset: 0x00011140
		internal void ᜀ(SheetStartEventArgs A_0)
		{
			for (;;)
			{
				IL_0000:
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜟ(this, A_0);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						return;
					}
					if (this.ᜟ == null)
					{
						return;
					}
					num = 0;
				}
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00012FC0 File Offset: 0x000111C0
		private bool ᜀ(int A_0)
		{
			bool flag;
			for (;;)
			{
				for (;;)
				{
					flag = false;
					if (true)
					{
					}
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							SheetStartEventArgs e = new SheetStartEventArgs(A_0, this);
							this.ᜀ(e);
							flag = e.Skip;
							num = 1;
							continue;
						}
						case 1:
							return flag;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (this.ᜟ != null)
								{
									num = 0;
									continue;
								}
								return flag;
							}
							break;
						}
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0001304C File Offset: 0x0001124C
		private PointF[] ᜀ(SizeF A_0, int A_1)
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
			Matrix matrix = new Matrix();
			PointF[] array = new PointF[]
			{
				new PointF(0f, 0f),
				new PointF(0f, A_0.Height),
				new PointF(A_0.Width, A_0.Height),
				new PointF(A_0.Width, 0f)
			};
			matrix.Rotate((float)A_1);
			matrix.TransformPoints(array);
			return array;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0001311C File Offset: 0x0001131C
		private void ᜀ(PdfDocument A_0)
		{
			for (;;)
			{
				Workbook workbook = this.ᜆ;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_017A;
					case 1:
						A_0.DocumentInformation.Author = workbook.DocumentProperties.Author;
						A_0.DocumentInformation.Creator = workbook.DocumentProperties.ApplicationName;
						A_0.DocumentInformation.Producer = workbook.DocumentProperties.Company;
						A_0.DocumentInformation.Title = workbook.DocumentProperties.Title;
						A_0.DocumentInformation.Subject = workbook.DocumentProperties.Subject;
						A_0.DocumentInformation.Keywords = workbook.DocumentProperties.Keywords;
						A_0.DocumentInformation.CreationDate = workbook.DocumentProperties.CreatedTime;
						num = 0;
						continue;
					case 2:
						if (workbook == null)
						{
							num = 6;
							continue;
						}
						goto IL_0073;
					case 3:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017C;
						default:
							if (false)
							{
							}
							if (workbook != null)
							{
								num = 9;
								continue;
							}
							goto IL_0198;
						}
						break;
					case 4:
						if (this.ᜏ != null)
						{
							num = 7;
							continue;
						}
						goto IL_0073;
					case 5:
						if (workbook.DocumentProperties != null)
						{
							num = 1;
							continue;
						}
						goto IL_0198;
					case 6:
						num = 4;
						continue;
					case 7:
						goto IL_017C;
					case 8:
						goto IL_0073;
					case 9:
						num = 5;
						continue;
					}
					break;
					IL_0073:
					num = 3;
					continue;
					IL_017C:
					workbook = this.ᜏ.Workbook;
					num = 8;
				}
			}
			IL_017A:
			IL_0198:
			A_0.DocumentInformation.ModificationDate = DateTime.Now;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000132D4 File Offset: 0x000114D4
		private void ᜀ(XlsRange A_0, RectangleF A_1)
		{
			XlsHyperLinksCollection hyperLinks;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_005E:
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
					{
						PdfFileLinkAnnotation pdfFileLinkAnnotation = new PdfFileLinkAnnotation(A_1, hyperLinks.InnerList[0].Address);
						pdfFileLinkAnnotation.Border.Width = 0f;
						this.ᜅ.AnnotationsWidget.Add(pdfFileLinkAnnotation);
						num = 0;
						continue;
					}
					case 2:
						goto IL_0112;
					case 3:
						if (hyperLinks.InnerList.Count > 0)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						if (hyperLinks.InnerList[0].Type == HyperLinkType.Url)
						{
							num = 2;
							continue;
						}
						num = 6;
						continue;
					case 5:
						num = 4;
						continue;
					case 6:
						if (hyperLinks.InnerList[0].Type == HyperLinkType.File)
						{
							num = 1;
							continue;
						}
						return;
					}
					goto IL_004A;
				}
				IL_0112:
				PdfUriAnnotation pdfUriAnnotation = new PdfUriAnnotation(A_1, hyperLinks.InnerList[0].Address);
				pdfUriAnnotation.Border.Width = 0f;
				this.ᜅ.AnnotationsWidget.Add(pdfUriAnnotation);
				return;
			}
			default:
				if (false)
				{
				}
				break;
			}
			IL_004A:
			if (true)
			{
			}
			hyperLinks = this.ᜏ.HyperLinks;
			goto IL_005E;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0001343C File Offset: 0x0001163C
		private void ᜀ(IWorksheet A_0, int A_1, int A_2, int A_3, int A_4, ref int A_5, ref int A_6, bool A_7, IBorders A_8, BordersLineType A_9, BordersLineType A_10, bool A_11)
		{
			switch (0)
			{
			default:
			{
				int num6;
				for (;;)
				{
					int num = A_1 + A_3;
					int num2 = A_2 + A_4;
					IWorkbook workbook = A_0.Workbook;
					int maxRowCount = workbook.MaxRowCount;
					int maxColumnCount = workbook.MaxColumnCount;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0177;
					default:
					{
						if (false)
						{
						}
						int num3 = 32;
						for (;;)
						{
							int num4;
							bool flag;
							int num5;
							bool flag2;
							switch (num3)
							{
							case 0:
								if (num2 <= maxColumnCount)
								{
									num3 = 10;
									continue;
								}
								return;
							case 1:
								return;
							case 2:
								num4 = -1;
								goto IL_035F;
							case 3:
								flag = !flag;
								num3 = 6;
								continue;
							case 4:
								num3 = 22;
								continue;
							case 5:
								num3 = 14;
								continue;
							case 6:
								goto IL_0238;
							case 7:
								num3 = 20;
								continue;
							case 8:
								if (A_10 != (BordersLineType)(-1))
								{
									num3 = 21;
									continue;
								}
								goto IL_01A1;
							case 9:
								num3 = 13;
								continue;
							case 10:
							{
								IBorders borders = A_0[A_1 + A_3, A_2 + A_4].Borders;
								num3 = 17;
								continue;
							}
							case 11:
								if (true)
								{
								}
								num3 = 31;
								continue;
							case 12:
								if (!A_11)
								{
									num3 = 5;
									continue;
								}
								num3 = 18;
								continue;
							case 13:
								if (num <= maxRowCount)
								{
									num3 = 24;
									continue;
								}
								return;
							case 14:
								num5 = -1;
								goto IL_0302;
							case 15:
								goto IL_0177;
							case 16:
								if (A_3 != 0)
								{
									num3 = 29;
									continue;
								}
								return;
							case 17:
								if (A_8[A_10].LineStyle != LineStyleType.Double)
								{
									num3 = 7;
									continue;
								}
								num3 = 19;
								continue;
							case 18:
								num5 = 1;
								goto IL_0302;
							case 19:
								flag2 = true;
								goto IL_02C7;
							case 20:
							{
								IBorders borders;
								flag2 = borders[A_9].LineStyle == LineStyleType.Double;
								goto IL_02C7;
							}
							case 21:
								num3 = 30;
								continue;
							case 22:
								num4 = 1;
								goto IL_035F;
							case 23:
								if (A_7)
								{
									num3 = 3;
									continue;
								}
								goto IL_0238;
							case 24:
								num3 = 26;
								continue;
							case 25:
								num3 = 0;
								continue;
							case 26:
								if (num2 > 0)
								{
									num3 = 25;
									continue;
								}
								return;
							case 27:
								goto IL_015B;
							case 28:
								if (A_4 != 0)
								{
									num3 = 15;
									continue;
								}
								num3 = 16;
								continue;
							case 29:
								A_6 = num6;
								num3 = 1;
								continue;
							case 30:
								if (flag)
								{
									num3 = 11;
									continue;
								}
								goto IL_01A1;
							case 31:
								if (!A_11)
								{
									num3 = 4;
									continue;
								}
								num3 = 2;
								continue;
							case 32:
								if (num > 0)
								{
									num3 = 9;
									continue;
								}
								return;
							case 33:
								goto IL_015B;
							}
							break;
							IL_015B:
							num3 = 28;
							continue;
							IL_01A1:
							num3 = 12;
							continue;
							IL_0238:
							num3 = 8;
							continue;
							IL_02C7:
							flag = flag2;
							num3 = 23;
							continue;
							IL_0302:
							num6 = num5;
							num3 = 27;
							continue;
							IL_035F:
							num6 = num4;
							num3 = 33;
						}
						break;
					}
					}
				}
				IL_0177:
				A_5 = num6;
				return;
			}
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000137DC File Offset: 0x000119DC
		private RectangleF ᜀ(RectangleF A_0, IBorders A_1)
		{
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0.Height += 1f;
					num = 11;
					continue;
				case 1:
					A_0.Offset(0f, -1f);
					A_0.Height += 1f;
					num = 4;
					continue;
				case 2:
					if (A_1[BordersLineType.EdgeBottom].LineStyle != LineStyleType.None)
					{
						num = 0;
						continue;
					}
					goto IL_0153;
				case 3:
					return A_0;
				case 4:
					goto IL_0083;
				case 5:
					if (A_1[BordersLineType.EdgeRight].LineStyle != LineStyleType.None)
					{
						num = 7;
						continue;
					}
					return A_0;
				case 7:
					A_0.Width += 1f;
					num = 3;
					continue;
				case 8:
					if (A_1[BordersLineType.EdgeTop].LineStyle != LineStyleType.None)
					{
						num = 1;
						continue;
					}
					goto IL_0083;
				case 9:
					A_0.Offset(-1f, 0f);
					A_0.Width += 1f;
					num = 10;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						goto IL_00AD;
					}
					break;
				case 11:
					goto IL_0153;
				}
				IL_0040:
				if (true)
				{
				}
				if (A_1[BordersLineType.EdgeLeft].LineStyle != LineStyleType.None)
				{
					num = 9;
					continue;
				}
				goto IL_00AD;
				goto IL_0040;
				IL_0083:
				num = 2;
				continue;
				IL_00AD:
				num = 8;
				continue;
				IL_0153:
				num = 5;
			}
			return A_0;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0001399C File Offset: 0x00011B9C
		private PdfTrueTypeFont ᜀ(PdfTrueTypeFont A_0)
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
			float num = A_0.Size * 96f / 72f;
			return new PdfTrueTypeFont(A_0, num);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000139F4 File Offset: 0x00011BF4
		private RectangleF ᜀ(Image A_0, PdfStringFormat A_1)
		{
			switch (0)
			{
			default:
			{
				RectangleF rectangleF = default(RectangleF);
				Bitmap bitmap = new Bitmap(A_0);
				try
				{
					for (;;)
					{
						int num = bitmap.Width;
						int num2 = -1;
						PdfTextAlignment alignment = A_1.Alignment;
						int num3 = 45;
						for (;;)
						{
							int num4;
							int num5;
							int num6;
							int num7;
							int num8;
							int num9;
							int num10;
							int num11;
							switch (num3)
							{
							case 0:
								if (num4 > num2)
								{
									num3 = 24;
									continue;
								}
								goto IL_0943;
							case 1:
							{
								if (num4 >= bitmap.Width)
								{
									num3 = 42;
									continue;
								}
								Color pixel = bitmap.GetPixel(num4, num5);
								num3 = 71;
								continue;
							}
							case 2:
								if (true)
								{
								}
								num6 = 0;
								num3 = 4;
								continue;
							case 3:
								if (num7 < num)
								{
									num3 = 19;
									continue;
								}
								goto IL_0852;
							case 4:
								goto IL_0454;
							case 5:
								goto IL_038A;
							case 6:
								if (num8 > num2)
								{
									num3 = 8;
									continue;
								}
								goto IL_05CD;
							case 7:
								goto IL_0254;
							case 8:
								num2 = num8;
								num3 = 50;
								continue;
							case 9:
								goto IL_06A1;
							case 10:
							{
								Color pixel2;
								if (pixel2.R == 255)
								{
									num3 = 31;
									continue;
								}
								goto IL_03EA;
							}
							case 11:
								goto IL_0321;
							case 12:
								goto IL_05F8;
							case 13:
							{
								Color pixel3;
								if (pixel3.G == 255)
								{
									num3 = 93;
									continue;
								}
								goto IL_08C5;
							}
							case 14:
							{
								Color pixel;
								if (pixel.R == 255)
								{
									num3 = 29;
									continue;
								}
								goto IL_0A17;
							}
							case 15:
								num2 = num9;
								num3 = 80;
								continue;
							case 16:
							{
								Color pixel4;
								if (pixel4.R == 255)
								{
									num3 = 94;
									continue;
								}
								goto IL_066B;
							}
							case 17:
								if (num2 >= num)
								{
									num3 = 2;
									continue;
								}
								num4 = 0;
								num3 = 55;
								continue;
							case 18:
							{
								if (num8 <= num2)
								{
									num3 = 76;
									continue;
								}
								Color pixel3 = bitmap.GetPixel(num8, num5);
								num3 = 22;
								continue;
							}
							case 19:
								num = num7;
								num3 = 26;
								continue;
							case 20:
								goto IL_0A3C;
							case 21:
								rectangleF = new RectangleF(0f, 0f, (float)(num2 + 1), (float)bitmap.Height);
								num3 = 27;
								continue;
							case 22:
							{
								Color pixel3;
								if (pixel3.A == 255)
								{
									num3 = 90;
									continue;
								}
								goto IL_08C5;
							}
							case 23:
								goto IL_058D;
							case 24:
								num2 = num4;
								num3 = 53;
								continue;
							case 25:
								goto IL_058D;
							case 26:
								goto IL_0A3C;
							case 27:
								goto IL_0A8D;
							case 28:
								goto IL_0439;
							case 29:
								num3 = 52;
								continue;
							case 30:
							{
								if (num6 >= num)
								{
									num3 = 83;
									continue;
								}
								Color pixel5 = bitmap.GetPixel(num6, num5);
								num3 = 79;
								continue;
							}
							case 31:
								num3 = 56;
								continue;
							case 32:
								goto IL_08C5;
							case 33:
								num3 = 54;
								continue;
							case 34:
							{
								Color pixel5;
								if (pixel5.R == 255)
								{
									num3 = 95;
									continue;
								}
								goto IL_06C6;
							}
							case 35:
								rectangleF = new RectangleF((float)num, 0f, (float)(bitmap.Width - num), (float)bitmap.Height);
								num3 = 77;
								continue;
							case 36:
								num3 = 10;
								continue;
							case 37:
								if (num10 >= bitmap.Height)
								{
									num3 = 21;
									continue;
								}
								num9 = bitmap.Width - 1;
								num3 = 59;
								continue;
							case 38:
								rectangleF = new RectangleF((float)num, 0f, (float)(num2 - num + 1), (float)bitmap.Height);
								num3 = 67;
								continue;
							case 39:
								num3 = 14;
								continue;
							case 40:
								goto IL_038A;
							case 41:
							{
								Color pixel;
								if (pixel.B != 255)
								{
									num3 = 69;
									continue;
								}
								goto IL_0943;
							}
							case 42:
								goto IL_05F8;
							case 43:
								goto IL_0321;
							case 44:
								if (num6 < num)
								{
									num3 = 87;
									continue;
								}
								goto IL_05E1;
							case 45:
								switch (alignment)
								{
								case PdfTextAlignment.Left:
									num10 = 0;
									num3 = 40;
									continue;
								case PdfTextAlignment.Center:
								case PdfTextAlignment.Justify:
									num5 = 0;
									num3 = 64;
									continue;
								case PdfTextAlignment.Right:
									num11 = 0;
									num3 = 11;
									continue;
								default:
									num3 = 33;
									continue;
								}
								break;
							case 46:
								num3 = 13;
								continue;
							case 47:
							{
								Color pixel2;
								if (pixel2.B != 255)
								{
									num3 = 57;
									continue;
								}
								goto IL_0852;
							}
							case 48:
								num3 = 16;
								continue;
							case 49:
								num3 = 34;
								continue;
							case 50:
								goto IL_05F8;
							case 51:
							{
								Color pixel2;
								if (pixel2.A == 255)
								{
									num3 = 36;
									continue;
								}
								goto IL_03EA;
							}
							case 52:
							{
								Color pixel;
								if (pixel.G == 255)
								{
									num3 = 97;
									continue;
								}
								goto IL_0A17;
							}
							case 53:
								goto IL_0943;
							case 54:
								goto IL_0A8D;
							case 55:
								goto IL_07EE;
							case 56:
							{
								Color pixel2;
								if (pixel2.G == 255)
								{
									num3 = 84;
									continue;
								}
								goto IL_03EA;
							}
							case 57:
								goto IL_03EA;
							case 58:
							{
								if (num9 <= num2)
								{
									num3 = 98;
									continue;
								}
								Color pixel4 = bitmap.GetPixel(num9, num10);
								num3 = 63;
								continue;
							}
							case 59:
								goto IL_03B4;
							case 60:
								goto IL_0A99;
							case 61:
							{
								Color pixel3;
								if (pixel3.R == 255)
								{
									num3 = 46;
									continue;
								}
								goto IL_08C5;
							}
							case 62:
								if (num11 >= bitmap.Height)
								{
									num3 = 35;
									continue;
								}
								num7 = 0;
								num3 = 9;
								continue;
							case 63:
							{
								Color pixel4;
								if (pixel4.A == 255)
								{
									num3 = 48;
									continue;
								}
								goto IL_066B;
							}
							case 64:
								goto IL_040F;
							case 65:
								goto IL_0454;
							case 66:
							{
								if (num7 >= num)
								{
									num3 = 20;
									continue;
								}
								Color pixel2 = bitmap.GetPixel(num7, num11);
								num3 = 51;
								continue;
							}
							case 67:
								goto IL_0A8D;
							case 68:
							{
								Color pixel4;
								if (pixel4.G == 255)
								{
									num3 = 73;
									continue;
								}
								goto IL_066B;
							}
							case 69:
								goto IL_0A17;
							case 70:
							{
								Color pixel5;
								if (pixel5.B != 255)
								{
									num3 = 75;
									continue;
								}
								goto IL_05E1;
							}
							case 71:
							{
								Color pixel;
								if (pixel.A == 255)
								{
									num3 = 39;
									continue;
								}
								goto IL_0A17;
							}
							case 72:
								goto IL_066B;
							case 73:
								num3 = 86;
								continue;
							case 74:
								goto IL_06A1;
							case 75:
								goto IL_06C6;
							case 76:
								num3 = 12;
								continue;
							case 77:
								goto IL_0A8D;
							case 78:
								num = num4;
								num3 = 7;
								continue;
							case 79:
							{
								Color pixel5;
								if (pixel5.A == 255)
								{
									num3 = 49;
									continue;
								}
								goto IL_06C6;
							}
							case 80:
								goto IL_075B;
							case 81:
							{
								Color pixel3;
								if (pixel3.B != 255)
								{
									num3 = 32;
									continue;
								}
								goto IL_05CD;
							}
							case 82:
								goto IL_07EE;
							case 83:
								goto IL_0439;
							case 84:
								num3 = 47;
								continue;
							case 85:
								if (num4 < num)
								{
									num3 = 78;
									continue;
								}
								goto IL_0254;
							case 86:
							{
								Color pixel4;
								if (pixel4.B != 255)
								{
									num3 = 72;
									continue;
								}
								goto IL_06EB;
							}
							case 87:
								num = num6;
								num3 = 28;
								continue;
							case 88:
								goto IL_03B4;
							case 89:
							{
								Color pixel5;
								if (pixel5.G == 255)
								{
									num3 = 96;
									continue;
								}
								goto IL_06C6;
							}
							case 90:
								num3 = 61;
								continue;
							case 91:
								if (num9 > num2)
								{
									num3 = 15;
									continue;
								}
								goto IL_06EB;
							case 92:
								if (num5 >= bitmap.Height)
								{
									num3 = 38;
									continue;
								}
								num3 = 17;
								continue;
							case 93:
								num3 = 81;
								continue;
							case 94:
								num3 = 68;
								continue;
							case 95:
								num3 = 89;
								continue;
							case 96:
								num3 = 70;
								continue;
							case 97:
								num3 = 41;
								continue;
							case 98:
								goto IL_075B;
							case 99:
								goto IL_040F;
							}
							break;
							IL_0254:
							num3 = 0;
							continue;
							IL_0321:
							num3 = 62;
							continue;
							IL_038A:
							num3 = 37;
							continue;
							IL_03B4:
							num3 = 58;
							continue;
							IL_03EA:
							num3 = 3;
							continue;
							IL_040F:
							num3 = 92;
							continue;
							IL_0439:
							num8 = bitmap.Width - 1;
							num3 = 25;
							continue;
							IL_0454:
							num3 = 30;
							continue;
							IL_058D:
							num3 = 18;
							continue;
							IL_05CD:
							num8--;
							num3 = 23;
							continue;
							IL_05E1:
							num6++;
							num3 = 65;
							continue;
							IL_05F8:
							num5++;
							num3 = 99;
							continue;
							IL_066B:
							num3 = 91;
							continue;
							IL_06A1:
							num3 = 66;
							continue;
							IL_06C6:
							num3 = 44;
							continue;
							IL_06EB:
							num9--;
							num3 = 88;
							continue;
							IL_075B:
							num10++;
							num3 = 5;
							continue;
							IL_07EE:
							num3 = 1;
							continue;
							IL_0852:
							num7++;
							num3 = 74;
							continue;
							IL_08C5:
							num3 = 6;
							continue;
							IL_0943:
							num4++;
							num3 = 82;
							continue;
							IL_0A17:
							num3 = 85;
							continue;
							IL_0A3C:
							num11++;
							num3 = 43;
							continue;
							IL_0A8D:
							num3 = 60;
						}
					}
					IL_0A99:;
				}
				finally
				{
					int num3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0AD8:
						num3 = 0;
						break;
					default:
						if (false)
						{
						}
						num3 = 1;
						break;
					}
					for (;;)
					{
						switch (num3)
						{
						case 0:
							((IDisposable)bitmap).Dispose();
							num3 = 2;
							continue;
						case 2:
							goto IL_0AF2;
						}
						break;
					}
					if (bitmap != null)
					{
						goto IL_0AD8;
					}
					IL_0AF2:;
				}
				float num12 = 1f;
				return new RectangleF(rectangleF.X / num12, rectangleF.Y / num12, rectangleF.Width / num12, rectangleF.Height / num12);
			}
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00014550 File Offset: 0x00012750
		private RectangleF ᜀ(RectangleF A_0, float A_1)
		{
			switch (0)
			{
			default:
			{
				PointF[] array;
				for (;;)
				{
					double num = (double)(A_1 / 180f) * 3.141592653589793;
					double num2 = Math.Sin(num);
					double num3 = Math.Cos(num);
					array = new PointF[]
					{
						new PointF(A_0.Left, A_0.Top),
						new PointF(A_0.Right, A_0.Top),
						new PointF(A_0.Right, A_0.Bottom),
						new PointF(A_0.Left, A_0.Bottom)
					};
					int num4 = 0;
					int num5 = 4;
					for (;;)
					{
						switch (num5)
						{
						case 0:
						{
							if (true)
							{
							}
							if (num4 >= array.Length)
							{
								num5 = 3;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							if (false)
							{
							}
							float num6 = (float)((double)array[num4].X * num3 - (double)array[num4].Y * num2);
							float num7 = (float)((double)array[num4].X * num2 + (double)array[num4].Y * num3);
							array[num4] = new PointF(num6, num7);
							num4++;
							num5 = 1;
							continue;
						}
						case 1:
							goto IL_0114;
						case 2:
							if (A_1 > 0f)
							{
								num5 = 5;
								continue;
							}
							goto IL_0245;
						case 3:
							num5 = 2;
							continue;
						case 4:
							goto IL_0114;
						case 5:
							goto IL_010F;
						}
						break;
						IL_0114:
						num5 = 0;
					}
				}
				IL_010F:
				PointF pointF = new PointF(array[3].X, array[0].Y);
				float num8 = array[1].X - array[3].X;
				float num9 = array[2].Y - array[0].Y;
				return new RectangleF(pointF.X, pointF.Y, num8, num9);
				IL_0245:
				PointF pointF2 = new PointF(array[0].X, array[1].Y);
				float num10 = array[2].X - array[0].X;
				float num11 = array[3].Y - array[1].Y;
				return new RectangleF(pointF2.X, pointF2.Y, num10, num11);
			}
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00014810 File Offset: 0x00012A10
		private void ᜀ(Workbook A_0, PdfDocument A_1)
		{
			int num = 1;
			switch (0)
			{
			default:
				if (A_0 != null)
				{
					goto IL_001F;
					try
					{
						for (;;)
						{
							IL_001F:
							for (;;)
							{
								License license = null;
								LicenseManager.IsValid(typeof(Workbook), A_0, out license);
								LicenseType licenseType = spr\u2067.ᜀ(license);
								int num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_00FA;
									case 1:
										goto IL_00EE;
									case 2:
										if ((licenseType & LicenseType.Runtime) == LicenseType.Runtime)
										{
											num2 = 3;
											continue;
										}
										goto IL_00EE;
									case 3:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											break;
										default:
											if (false)
											{
											}
											A_1.InternalLicense = new InternalLicense
											{
												License = (LicenseInfo)license,
												LicenseType = licenseType,
												ProductName = SheetFinishedEventHandler.b("\uebb7쪹햻첽ꖿ\uecc1鳃諅鯇", num),
												AssemblyList = new string[] { SheetFinishedEventHandler.b("\uebb7쪹햻첽ꖿ\uecc1鳃諅鯇", num) }
											};
											num2 = 1;
											continue;
										}
										break;
									}
									break;
									IL_00EE:
									num2 = 0;
								}
							}
						}
						IL_00FA:
						return;
					}
					catch (Exception)
					{
						return;
					}
				}
				if (true)
				{
				}
				return;
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00014940 File Offset: 0x00012B40
		// Note: this type is marked as 'beforefieldinit'.
		static PdfConverter()
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			PdfConverter.ᜀ = new Regex(SheetFinishedEventHandler.b("铇\ueec9\ue4cb鋍\ua7cf六\ufdd3\uecd5蓗ﻙ\uf4db苝韟짡췣", num));
		}

		// Token: 0x04000057 RID: 87
		private static Regex ᜀ;

		// Token: 0x04000058 RID: 88
		private bool ᜁ;

		// Token: 0x04000059 RID: 89
		private float ᜂ;

		// Token: 0x0400005A RID: 90
		private spr\u2310 ᜃ;

		// Token: 0x0400005B RID: 91
		private PdfSection ᜄ;

		// Token: 0x0400005C RID: 92
		private PdfPageBase ᜅ;

		// Token: 0x0400005D RID: 93
		private Workbook ᜆ;

		// Token: 0x0400005E RID: 94
		private PdfCanvas ᜇ;

		// Token: 0x0400005F RID: 95
		private int ᜈ;

		// Token: 0x04000060 RID: 96
		private PdfDocument ᜉ;

		// Token: 0x04000061 RID: 97
		private bool ᜊ;

		// Token: 0x04000062 RID: 98
		private Dictionary<Worksheet, PdfPageSettings> ᜋ;

		// Token: 0x04000063 RID: 99
		private PdfConverterSettings ᜌ;

		// Token: 0x04000064 RID: 100
		private PdfUnitConvertor ᜍ;

		// Token: 0x04000065 RID: 101
		private sprᯏ ᜎ;

		// Token: 0x04000066 RID: 102
		private Worksheet ᜏ;

		// Token: 0x04000067 RID: 103
		private CellRange ᜐ;

		// Token: 0x04000068 RID: 104
		private SizeF ᜑ;

		// Token: 0x04000069 RID: 105
		private float \u1712;

		// Token: 0x0400006A RID: 106
		private Font \u1713;

		// Token: 0x0400006B RID: 107
		private XlsFont \u1714;

		// Token: 0x0400006C RID: 108
		private PdfTrueTypeFont \u1715;

		// Token: 0x0400006D RID: 109
		private List<Worksheet> \u1716;

		// Token: 0x0400006E RID: 110
		private Dictionary<Worksheet, spr\u1719[]> \u1717;

		// Token: 0x0400006F RID: 111
		private spr\u21BD \u1718;

		// Token: 0x04000070 RID: 112
		private float \u1719;

		// Token: 0x04000071 RID: 113
		private bool \u171A;

		// Token: 0x04000072 RID: 114
		private bool \u171B;

		// Token: 0x04000073 RID: 115
		private Dictionary<long, Metafile> \u171C;

		// Token: 0x04000074 RID: 116
		private ProgressEventHandler \u171D;

		// Token: 0x04000075 RID: 117
		private SheetFinishedEventHandler \u171E;

		// Token: 0x04000076 RID: 118
		private SheetStartEventHandler ᜟ;

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000E9 RID: 233
		private delegate void ᜀ(XlsRange A_0, RectangleF A_1, PdfCanvas A_2);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000ED RID: 237
		private delegate void ᜁ(Worksheet A_0, spr\u25A6.ᜀ A_1, int A_2, int A_3, PdfCanvas A_4, sprᱥ A_5, sprᱥ A_6);
	}
}
