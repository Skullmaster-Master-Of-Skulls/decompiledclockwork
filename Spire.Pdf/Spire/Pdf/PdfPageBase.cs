using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Exporting;
using Spire.Pdf.Graphics;
using Spire.Pdf.Widget;

namespace Spire.Pdf
{
	/// <summary>
	/// The base class for all pages.
	/// </summary>
	// Token: 0x02000DEB RID: 3563
	public abstract class PdfPageBase : sprℓ
	{
		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06006949 RID: 26953 RVA: 0x00550568 File Offset: 0x0054F568
		internal spr\u1C3E PageDictionary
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
				return this.ᜅ;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x0600694A RID: 26954 RVA: 0x005505AC File Offset: 0x0054F5AC
		internal sprỘ RenderPage
		{
			get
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
							goto IL_007D;
						case 2:
							this.\u171A = new sprỘ(this);
							this.\u171A.ᜀ(this, false);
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
						if (true)
						{
						}
						if (this.\u171A != null)
						{
							goto IL_007F;
						}
						num = 2;
					}
				}
				IL_007D:
				IL_007F:
				return this.\u171A;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x0600694B RID: 26955 RVA: 0x00550640 File Offset: 0x0054F640
		internal string PageID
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
				return this.\u1717;
			}
		}

		/// <summary>
		/// Returns the visible region of the page.
		/// </summary>
		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x0600694C RID: 26956 RVA: 0x00550684 File Offset: 0x0054F684
		public RectangleF CropBox
		{
			get
			{
				int num = 8;
				switch (0)
				{
				default:
				{
					RectangleF empty;
					for (;;)
					{
						IL_0058:
						empty = RectangleF.Empty;
						int num2 = 2;
						for (;;)
						{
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
								spr\u2077 spr_u;
								float num3;
								float num4;
								switch (num2)
								{
								case 0:
									if ((spr_u.ᜂ(3) as spr\u22BC).ᜂ() == 0f)
									{
										num2 = 6;
										continue;
									}
									num2 = 3;
									continue;
								case 1:
									return empty;
								case 2:
									if (this.Dictionary.ᜆ(PdfNamedAction.b("얅慎\ue589ﲋ첍ﾏ\uea91", num)))
									{
										num2 = 5;
										continue;
									}
									return empty;
								case 3:
									num3 = (spr_u.ᜂ(3) as spr\u22BC).ᜂ();
									goto IL_0158;
								case 4:
									num3 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
									goto IL_0158;
								case 5:
									spr_u = this.Dictionary.ᜀ(this.CrossTable, PdfNamedAction.b("얅慎\ue589ﲋ첍ﾏ\uea91", num), PdfNamedAction.b("횅\ue987\uf889\ue98b\ue08d\ue48f", num)) as spr\u2077;
									num4 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
									num2 = 0;
									continue;
								case 6:
									goto IL_0153;
								}
								goto IL_0058;
								IL_0158:
								float num5 = num3;
								float num6 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
								float num7 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
								empty = new RectangleF(new PointF(num6, num7), new SizeF(num4, num5));
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							}
							IL_0153:
							num2 = 4;
						}
					}
					return empty;
				}
				}
			}
		}

		/// <summary>
		/// Returns page region after clipping.
		/// </summary>
		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x0600694D RID: 26957 RVA: 0x00550840 File Offset: 0x0054F840
		public RectangleF BleedBox
		{
			get
			{
				int num = 6;
				switch (0)
				{
				default:
				{
					RectangleF empty;
					for (;;)
					{
						IL_0058:
						empty = RectangleF.Empty;
						int num2 = 0;
						for (;;)
						{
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
								spr\u2077 spr_u;
								float num3;
								float num4;
								switch (num2)
								{
								case 0:
									if (this.Dictionary.ᜆ(PdfNamedAction.b("욃\uea85\ued87\uef89\ue88b첍ﾏ\uea91", num)))
									{
										num2 = 5;
										continue;
									}
									return empty;
								case 1:
									num3 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
									goto IL_0160;
								case 2:
									if ((spr_u.ᜂ(3) as spr\u22BC).ᜂ() == 0f)
									{
										num2 = 6;
										continue;
									}
									num2 = 4;
									continue;
								case 3:
									return empty;
								case 4:
									num3 = (spr_u.ᜂ(3) as spr\u22BC).ᜂ();
									goto IL_0160;
								case 5:
									spr_u = this.Dictionary.ᜀ(this.CrossTable, PdfNamedAction.b("욃\uea85\ued87\uef89\ue88b첍ﾏ\uea91", num), PdfNamedAction.b("풃\ue785慎\uef89\ue28b揄", num)) as spr\u2077;
									num4 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
									if (true)
									{
									}
									num2 = 2;
									continue;
								case 6:
									goto IL_015B;
								}
								goto IL_0058;
								IL_0160:
								float num5 = num3;
								float num6 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
								float num7 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
								empty = new RectangleF(new PointF(num6, num7), new SizeF(num4, num5));
								num2 = 3;
								continue;
							}
							}
							IL_015B:
							num2 = 1;
						}
					}
					return empty;
				}
				}
			}
		}

		/// <summary>
		/// Returns page region after trimming.
		/// </summary>
		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x0600694E RID: 26958 RVA: 0x005509FC File Offset: 0x0054F9FC
		public RectangleF TrimBox
		{
			get
			{
				int num = 4;
				switch (0)
				{
				default:
				{
					RectangleF empty;
					for (;;)
					{
						IL_003C:
						spr\u2077 spr_u;
						float num2;
						int num3;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00A4:
							num2 = (spr_u.ᜂ(3) as spr\u22BC).ᜂ();
							goto IL_0156;
						default:
							if (false)
							{
							}
							empty = RectangleF.Empty;
							if (true)
							{
							}
							num3 = 1;
							break;
						}
						float num4;
						for (;;)
						{
							IL_0019:
							switch (num3)
							{
							case 0:
								goto IL_00C6;
							case 1:
								if (this.Dictionary.ᜆ(PdfNamedAction.b("횁\uf683\uef85\ue587좉\ue38b\uf68d", num)))
								{
									num3 = 6;
									continue;
								}
								return empty;
							case 2:
								num3 = 0;
								continue;
							case 3:
								return empty;
							case 4:
								if ((spr_u.ᜂ(3) as spr\u22BC).ᜂ() == 0f)
								{
									num3 = 2;
									continue;
								}
								num3 = 5;
								continue;
							case 5:
								goto IL_00A4;
							case 6:
								spr_u = this.Dictionary.ᜀ(this.CrossTable, PdfNamedAction.b("횁\uf683\uef85\ue587좉\ue38b\uf68d", num), PdfNamedAction.b("튁\ue583\uf485\ued87\ue489\uf88b", num)) as spr\u2077;
								num4 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
								num3 = 4;
								continue;
							}
							goto IL_003C;
						}
						IL_00C6:
						num2 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
						IL_0156:
						float num5 = num2;
						float num6 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
						float num7 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
						empty = new RectangleF(new PointF(num6, num7), new SizeF(num4, num5));
						num3 = 3;
						goto IL_0019;
					}
					return empty;
				}
				}
			}
		}

		/// <summary>
		/// Returns page region containing content.
		/// </summary>
		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x0600694F RID: 26959 RVA: 0x00550BB8 File Offset: 0x0054FBB8
		public RectangleF ArtBox
		{
			get
			{
				int num = 18;
				switch (0)
				{
				default:
				{
					RectangleF empty;
					for (;;)
					{
						IL_003C:
						spr\u2077 spr_u;
						float num2;
						int num3;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00A4:
							num2 = (spr_u.ᜂ(3) as spr\u22BC).ᜂ();
							goto IL_0156;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							empty = RectangleF.Empty;
							num3 = 4;
							break;
						}
						float num4;
						for (;;)
						{
							IL_0019:
							switch (num3)
							{
							case 0:
								if ((spr_u.ᜂ(3) as spr\u22BC).ᜂ() == 0f)
								{
									num3 = 5;
									continue;
								}
								num3 = 3;
								continue;
							case 1:
								goto IL_00C6;
							case 2:
								spr_u = this.Dictionary.ᜀ(this.CrossTable, PdfNamedAction.b("톏\ue091\ue093풕\uf797\ue299", num), PdfNamedAction.b("삏\uf391\ue693\uf395\uf697\uee99", num)) as spr\u2077;
								num4 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
								num3 = 0;
								continue;
							case 3:
								goto IL_00A4;
							case 4:
								if (this.Dictionary.ᜆ(PdfNamedAction.b("톏\ue091\ue093풕\uf797\ue299", num)))
								{
									num3 = 2;
									continue;
								}
								return empty;
							case 5:
								num3 = 1;
								continue;
							case 6:
								return empty;
							}
							goto IL_003C;
						}
						IL_00C6:
						num2 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
						IL_0156:
						float num5 = num2;
						float num6 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
						float num7 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
						empty = new RectangleF(new PointF(num6, num7), new SizeF(num4, num5));
						num3 = 6;
						goto IL_0019;
					}
					return empty;
				}
				}
			}
		}

		/// <summary>
		/// Gets the field collection.
		/// </summary>
		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06006950 RID: 26960 RVA: 0x00550D74 File Offset: 0x0054FD74
		// (set) Token: 0x06006951 RID: 26961 RVA: 0x00550DFC File Offset: 0x0054FDFC
		public PdfAnnotationWidgetCollection AnnotationsWidget
		{
			get
			{
				int num = 1;
				for (;;)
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
						switch (num)
						{
						case 0:
							this.ᜊ = new PdfAnnotationWidgetCollection(this);
							goto IL_005E;
						case 2:
							goto IL_0066;
						}
						if (this.ᜊ == null)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						goto IL_0072;
					}
					IL_005E:
					num = 2;
				}
				IL_0066:
				IL_0072:
				return this.ᜊ;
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
				this.ᜊ = value;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06006952 RID: 26962 RVA: 0x00550E40 File Offset: 0x0054FE40
		// (set) Token: 0x06006953 RID: 26963 RVA: 0x00550E84 File Offset: 0x0054FE84
		internal List<spr\u1C3E> TerminalAnnotation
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
				return this.ᜉ;
			}
			set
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
				this.ᜉ = value;
			}
		}

		/// <summary>
		/// Gets the information about the extracted image.
		/// </summary>
		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06006954 RID: 26964 RVA: 0x00550EC8 File Offset: 0x0054FEC8
		public PdfImageInfo[] ImagesInfo
		{
			get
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
					switch (0)
					{
					default:
						if (this.ᜑ != null)
						{
							goto IL_01CE;
						}
						break;
					}
					break;
				}
				try
				{
					for (;;)
					{
						Image[] array = this.ExtractImages();
						int num = 0;
						int num2 = 0;
						IEnumerator enumerator = this.ᜏ.GetEnumerator();
						int num3 = 9;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									num3 = 3;
									continue;
								}
								num3 = 1;
								continue;
							case 1:
								if (!this.ᜑ[num].IsImageExtracted)
								{
									num3 = 6;
									continue;
								}
								num3 = 2;
								continue;
							case 2:
								if (this.ᜑ[num].IsImageExtracted)
								{
									num3 = 5;
									continue;
								}
								goto IL_00A1;
							case 3:
								num3 = 4;
								continue;
							case 4:
								goto IL_01C3;
							case 5:
							{
								Image image = array[num2];
								this.ᜑ[num].Bounds = (RectangleF)enumerator.Current;
								this.ᜑ[num].Image = image;
								this.ᜑ[num].Index = num;
								num++;
								num2++;
								num3 = 8;
								continue;
							}
							case 6:
								this.ᜑ[num].Bounds = (RectangleF)enumerator.Current;
								this.ᜑ[num].Image = null;
								this.ᜑ[num].Index = num;
								num++;
								num3 = 7;
								continue;
							case 7:
								goto IL_00A1;
							case 8:
								goto IL_00A1;
							case 9:
								goto IL_00A1;
							}
							break;
							IL_00A1:
							num3 = 0;
						}
					}
					IL_01C3:
					goto IL_003F;
				}
				catch (Exception)
				{
					goto IL_003F;
				}
				goto IL_01CE;
				IL_003F:
				return this.ᜑ;
				IL_01CE:
				return this.ᜑ;
			}
		}

		/// <summary>
		/// Gets the graphics of the .
		/// </summary>
		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06006955 RID: 26965 RVA: 0x005510D0 File Offset: 0x005500D0
		public PdfCanvas Canvas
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
				return this.DefaultLayer.Graphics;
			}
		}

		/// <summary>
		/// Gets the parent section of the page.
		/// </summary>
		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06006956 RID: 26966 RVA: 0x00551118 File Offset: 0x00550118
		// (set) Token: 0x06006957 RID: 26967 RVA: 0x00551180 File Offset: 0x00550180
		public PdfSection Section
		{
			get
			{
				int num = 13;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0041;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				if (this.ᜃ != null)
				{
					return this.ᜃ;
				}
				IL_0041:
				throw new PdfException(PdfNamedAction.b("\udb8a\uec8c\ue88e\uf490뎒\uf894\ue296\uea98\uef9a붜ﶞ쒠莢쒤쎦춨캪즬辮얰\udcb2閴쒶횸횺\ud8bc龾닀ꛂꛄ돆ꃈ\ua4caꏌ\uefce돐뛒돔룖ꯘ뻚\ufddc꫞鋠諢诤胦쟨", num));
			}
			internal set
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
				this.ᜃ = value;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06006958 RID: 26968 RVA: 0x005511C4 File Offset: 0x005501C4
		internal bool IsAddedToSection
		{
			get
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
				return this.ᜃ != null;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06006959 RID: 26969 RVA: 0x0055120C File Offset: 0x0055020C
		public virtual PdfDocumentBase Document
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0030;
				}
				if (false)
				{
				}
				if (this.ᜃ == null)
				{
					return null;
				}
				IL_0030:
				if (true)
				{
				}
				return this.ᜃ.Parent.Document;
			}
		}

		/// <summary>
		/// Gets the collection of the page's layers.
		/// </summary>
		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x0600695A RID: 26970 RVA: 0x00551264 File Offset: 0x00550264
		public PdfPageLayerCollection PageLayers
		{
			get
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							goto IL_003E;
						}
						break;
					case 1:
						if (this.ᜇ.Count == 0)
						{
							num = 0;
							continue;
						}
						goto IL_0099;
					case 2:
						goto IL_0052;
					case 4:
						if (true)
						{
						}
						num = 1;
						continue;
					}
					if (this.ᜇ != null)
					{
						num = 4;
						continue;
					}
					IL_003E:
					this.ᜇ = new PdfPageLayerCollection(this);
					num = 2;
				}
				IL_0052:
				IL_0099:
				return this.ᜇ;
			}
		}

		/// <summary>
		/// Gets or sets index of the default layer.
		/// </summary>
		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x0600695B RID: 26971 RVA: 0x00551310 File Offset: 0x00550310
		// (set) Token: 0x0600695C RID: 26972 RVA: 0x005513D0 File Offset: 0x005503D0
		public int DefaultLayerIndex
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜌ == -1)
						{
							num = 4;
							continue;
						}
						goto IL_00A4;
					case 2:
						num = 0;
						continue;
					case 3:
						goto IL_0061;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							goto IL_003B;
						}
						break;
					}
					if (this.ᜇ.Count != 0)
					{
						num = 2;
						continue;
					}
					IL_003B:
					PdfPageLayer pdfPageLayer = this.ᜇ.Add();
					this.ᜌ = this.PageLayers.IndexOf(pdfPageLayer);
					num = 3;
				}
				IL_0061:
				IL_00A4:
				if (true)
				{
				}
				return this.ᜌ;
			}
			set
			{
				int num = 19;
				int num2 = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (value > this.PageLayers.Count - 1)
							{
								num2 = 1;
								continue;
							}
							goto IL_00AC;
						}
						break;
					case 1:
						goto IL_00AA;
					case 2:
						num2 = 0;
						continue;
					}
					if (value < 0)
					{
						break;
					}
					num2 = 2;
				}
				IL_003F:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue790\uf292璉\ue296ﲘ", num), PdfNamedAction.b("\ud890ﶒ\uf194\uf296\ue198뮚ﺜﺞ쾠莢쮤좦\udda8讪쾬쪮醰\udfb2킴쒶쪸鮺趼龾ꃀ귂ꇄ\ue7c6껈맊\ua8cc껎ꗐ뛒\ua7d4\uf7d6闘뫚ꓜ뫞鏠郢쯤ꓦ蛨黪菬鯮퇰\udef2헴웶", num));
				IL_00AA:
				goto IL_003F;
				IL_00AC:
				this.ᜌ = value;
			}
		}

		/// <summary>
		/// Gets the default layer of the page.
		/// </summary>
		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x0600695D RID: 26973 RVA: 0x00551490 File Offset: 0x00550490
		public PdfPageLayer DefaultLayer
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
				return this.PageLayers[this.DefaultLayerIndex];
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x0600695E RID: 26974
		internal abstract PointF Origin { get; }

		/// <summary>
		/// Gets the size of the page.
		/// </summary>
		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x0600695F RID: 26975
		public abstract SizeF Size { get; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06006960 RID: 26976 RVA: 0x005514DC File Offset: 0x005504DC
		internal spr\u2077 Contents
		{
			get
			{
				int num = 1;
				switch (0)
				{
				default:
				{
					spr\u1736 spr_u2;
					spr\u2077 spr_u;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_010A:
						spr_u = spr_u2.ᜅ() as spr\u2077;
						num2 = 1;
						break;
					default:
						if (false)
						{
						}
						goto IL_006E;
					}
					for (;;)
					{
						IL_003F:
						switch (num2)
						{
						case 0:
							goto IL_00B3;
						case 1:
							if (spr_u == null)
							{
								num2 = 3;
								continue;
							}
							goto IL_00B3;
						case 2:
							if (spr\u1736.ᜀ(spr_u2, null))
							{
								num2 = 8;
								continue;
							}
							goto IL_00B3;
						case 3:
						{
							if (true)
							{
							}
							sprᩏ sprᩏ = spr_u2.ᜅ() as sprᩏ;
							num2 = 5;
							continue;
						}
						case 4:
							if (spr_u == null)
							{
								num2 = 7;
								continue;
							}
							return spr_u;
						case 5:
						{
							sprᩏ sprᩏ;
							if (sprᩏ != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_00B3;
						}
						case 6:
						{
							spr_u = new spr\u2077();
							sprᩏ sprᩏ;
							spr_u.ᜃ(new spr\u1736(sprᩏ));
							this.ᜅ.ᜀ(PdfNamedAction.b("㱾\uee80\ued82\uf184\ue286\ue788ﾊﺌ", num), spr_u);
							num2 = 0;
							continue;
						}
						case 7:
							spr_u = new spr\u2077();
							this.ᜅ.ᜀ(PdfNamedAction.b("㱾\uee80\ued82\uf184\ue286\ue788ﾊﺌ", num), spr_u);
							num2 = 9;
							continue;
						case 8:
							goto IL_00B1;
						case 9:
							return spr_u;
						}
						goto IL_006E;
						IL_00B3:
						num2 = 4;
					}
					IL_00B1:
					goto IL_010A;
					IL_006E:
					spr\u23E2 spr_u23E = this.ᜅ.ᜈ(PdfNamedAction.b("㱾\uee80\ued82\uf184\ue286\ue788ﾊﺌ", num));
					spr_u = spr_u23E as spr\u2077;
					spr_u2 = spr_u23E as spr\u1736;
					num2 = 2;
					goto IL_003F;
				}
				}
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06006961 RID: 26977 RVA: 0x00551684 File Offset: 0x00550684
		internal spr\u1C3E Dictionary
		{
			get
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
				return this.ᜅ;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06006962 RID: 26978 RVA: 0x005516C8 File Offset: 0x005506C8
		internal PdfPageRotateAngle Rotation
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
				return this.ᜀ();
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06006963 RID: 26979 RVA: 0x0055170C File Offset: 0x0055070C
		internal PdfPageOrientation Orientation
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
				return this.ᜁ();
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06006964 RID: 26980 RVA: 0x00551750 File Offset: 0x00550750
		internal spr\u202B CrossTable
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
		/// Gets or sets page's background image.
		/// </summary>
		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06006965 RID: 26981 RVA: 0x00551794 File Offset: 0x00550794
		// (set) Token: 0x06006966 RID: 26982 RVA: 0x005517D8 File Offset: 0x005507D8
		public Image BackgroundImage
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
				this.ᜁ = value;
				this.ᜅ.ᜄ(true);
			}
		}

		/// <summary>
		/// Gets or sets page's background color.
		/// </summary>
		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06006967 RID: 26983 RVA: 0x00551828 File Offset: 0x00550828
		// (set) Token: 0x06006968 RID: 26984 RVA: 0x0055186C File Offset: 0x0055086C
		public Color BackgroundColor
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
			set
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
				this.ᜀ = value;
				this.ᜅ.ᜄ(true);
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06006969 RID: 26985 RVA: 0x005518BC File Offset: 0x005508BC
		// (set) Token: 0x0600696A RID: 26986 RVA: 0x00551900 File Offset: 0x00550900
		internal bool IsConvertFromXps
		{
			get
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
				return this.\u171B;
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
				this.\u171B = value;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x0600696B RID: 26987 RVA: 0x00551944 File Offset: 0x00550944
		// (set) Token: 0x0600696C RID: 26988 RVA: 0x00551988 File Offset: 0x00550988
		internal bool IsConvertToDoc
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
				return this.\u171C;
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
				this.\u171C = value;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x0600696D RID: 26989 RVA: 0x005519CC File Offset: 0x005509CC
		// (set) Token: 0x0600696E RID: 26990 RVA: 0x00551A10 File Offset: 0x00550A10
		public float BackgroudOpacity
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
				return this.ᜂ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0096;
						default:
							if (false)
							{
							}
							value = 1f;
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_006D;
					case 3:
						goto IL_0096;
					case 4:
						goto IL_006F;
					case 5:
						if (value > 1f)
						{
							num = 0;
							continue;
						}
						goto IL_00AA;
					}
					if (true)
					{
					}
					if (value < 0f)
					{
						num = 3;
						continue;
					}
					IL_006F:
					num = 5;
					continue;
					IL_0096:
					value = 0f;
					num = 4;
				}
				IL_006D:
				IL_00AA:
				this.ᜂ = value;
			}
		}

		// Token: 0x0600696F RID: 26991 RVA: 0x00551AD0 File Offset: 0x00550AD0
		internal PdfPageBase(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 16;
			this.ᜂ = 0.25f;
			this.ᜉ = new List<spr\u1C3E>();
			this.ᜌ = -1;
			this.ᜐ = new spr\u2205();
			this.\u1715 = new Stack<GraphicsState>();
			this.\u1716 = new char[] { '(', ')', '[', ']', '<', '>' };
			this.\u1717 = string.Empty;
			this.\u1719 = new List<spr\u24C5>();
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uea8d憐\uf191", num));
			}
			this.ᜅ = A_0;
			this.ᜄ = A_1;
			this.\u1717 = Guid.NewGuid().ToString(PdfNamedAction.b("삍", num));
		}

		// Token: 0x06006970 RID: 26992 RVA: 0x00551B94 File Offset: 0x00550B94
		internal PdfPageBase(spr\u1C3E A_0)
		{
			int num = 2;
			this.ᜂ = 0.25f;
			this.ᜉ = new List<spr\u1C3E>();
			this.ᜌ = -1;
			this.ᜐ = new spr\u2205();
			this.\u1715 = new Stack<GraphicsState>();
			this.\u1716 = new char[] { '(', ')', '[', ']', '<', '>' };
			this.\u1717 = string.Empty;
			this.\u1719 = new List<spr\u24C5>();
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue47f\ueb81\ue783", num));
			}
			this.\u1717 = Guid.NewGuid().ToString(PdfNamedAction.b("칿", num));
			this.ᜅ = A_0;
		}

		/// <summary>
		/// Returns a page size reduced by page margins and page template dimensions.
		/// </summary>
		/// <remarks>It's the actual size of the page where some output can be performed.</remarks>
		/// <returns>Returns a page size reduced by page margins and page template dimensions.</returns>
		// Token: 0x06006971 RID: 26993 RVA: 0x00551C54 File Offset: 0x00550C54
		public SizeF GetClientSize()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					while (this.Document == null)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_009C;
						}
					}
					num = 3;
					continue;
				case 2:
					goto IL_0030;
				case 3:
					goto IL_006E;
				}
				if (this.ᜃ != null)
				{
					num = 2;
				}
				else
				{
					if (true)
					{
					}
					num = 1;
				}
			}
			IL_0030:
			return this.ᜃ.ᜀ(this, true).Size;
			IL_006E:
			return this.ᜇ(true).Size;
			IL_009C:
			if (false)
			{
			}
			return this.Size;
		}

		// Token: 0x06006972 RID: 26994 RVA: 0x00551D0C File Offset: 0x00550D0C
		internal RectangleF ᜄ(bool A_0)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				RectangleF rectangleF;
				for (;;)
				{
					rectangleF = RectangleF.Empty;
					int num = 8;
					for (;;)
					{
						float num2;
						float num3;
						SizeF sizeF;
						PointF empty;
						SizeF sizeF2;
						switch (num)
						{
						case 0:
							num2 = 0f;
							goto IL_020E;
						case 1:
						{
							PdfDocumentBase document;
							num3 = document.PageSettings.Margins.Top;
							goto IL_01F0;
						}
						case 2:
						{
							PdfDocumentBase document;
							num2 = document.PageSettings.Margins.Left;
							goto IL_020E;
						}
						case 3:
						{
							PdfDocumentBase document;
							sizeF = document.PageSettings.ᜁ();
							goto IL_0158;
						}
						case 4:
							if (!A_0)
							{
								num = 15;
								continue;
							}
							num = 3;
							continue;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0182;
							default:
								if (false)
								{
								}
								rectangleF = this.ᜃ.ᜀ(this, true);
								num = 7;
								continue;
							}
							break;
						case 6:
						{
							PdfDocumentBase document;
							sizeF = document.PageSettings.Size;
							goto IL_0158;
						}
						case 7:
							return rectangleF;
						case 8:
						{
							if (this.ᜃ != null)
							{
								num = 5;
								continue;
							}
							PdfDocumentBase document = this.Document;
							empty = PointF.Empty;
							sizeF2 = SizeF.Empty;
							num = 10;
							continue;
						}
						case 9:
							num = 0;
							continue;
						case 10:
						{
							PdfDocumentBase document;
							if (document != null)
							{
								num = 12;
								continue;
							}
							goto IL_0179;
						}
						case 11:
							if (!A_0)
							{
								num = 17;
								continue;
							}
							num = 1;
							continue;
						case 12:
							num = 4;
							continue;
						case 13:
							num3 = 0f;
							goto IL_01F0;
						case 14:
							goto IL_0179;
						case 15:
							num = 6;
							continue;
						case 16:
							return rectangleF;
						case 17:
							num = 13;
							continue;
						case 18:
							if (!A_0)
							{
								num = 9;
								continue;
							}
							num = 2;
							continue;
						}
						break;
						IL_0158:
						sizeF2 = sizeF;
						num = 18;
						continue;
						IL_0182:
						num = 16;
						continue;
						IL_0179:
						rectangleF = new RectangleF(empty, sizeF2);
						goto IL_0182;
						IL_01F0:
						float num4 = num3;
						float num5;
						empty = new PointF(num5, num4);
						num = 14;
						continue;
						IL_020E:
						num5 = num2;
						num = 11;
					}
				}
				return rectangleF;
			}
			}
		}

		// Token: 0x06006973 RID: 26995 RVA: 0x00551F60 File Offset: 0x00550F60
		internal RectangleF ᜇ(bool A_0)
		{
			switch (0)
			{
			default:
			{
				RectangleF rectangleF;
				for (;;)
				{
					IL_002B:
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0081:
						rectangleF = this.Section.ᜀ(this, true);
						num = 4;
						break;
					default:
						if (false)
						{
						}
						rectangleF = RectangleF.Empty;
						if (true)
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
							goto IL_006F;
						case 1:
							return rectangleF;
						case 2:
						{
							rectangleF.Size = (A_0 ? this.Document.PageSettings.Size : this.Document.PageSettings.ᜁ());
							float num2 = this.ᜁ(A_0);
							float num3 = this.ᜂ(A_0);
							float num4 = this.ᜃ(A_0);
							float num5 = this.ᜅ(A_0);
							rectangleF.X += num2;
							rectangleF.Y += num3;
							rectangleF.Width -= num2 + num4;
							rectangleF.Height -= num3 + num5;
							num = 1;
							continue;
						}
						case 3:
							if (this.Section != null)
							{
								num = 0;
								continue;
							}
							num = 2;
							continue;
						case 4:
							return rectangleF;
						}
						goto IL_002B;
					}
					IL_006F:
					goto IL_0081;
				}
				return rectangleF;
			}
			}
		}

		// Token: 0x06006974 RID: 26996 RVA: 0x005520B4 File Offset: 0x005510B4
		internal float ᜁ(bool A_0)
		{
			int num = 5;
			float num3;
			for (;;)
			{
				float num2;
				switch (num)
				{
				case 0:
					num2 = 0f;
					goto IL_00C9;
				case 1:
					goto IL_0061;
				case 2:
					goto IL_007D;
				case 3:
					goto IL_00A0;
				case 4:
					num = 0;
					continue;
				case 6:
					num = 1;
					continue;
				case 7:
					if (this.Document.Template.ᜃ(this) == null)
					{
						if (true)
						{
						}
						num = 6;
						continue;
					}
					num = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A0:
					num2 = this.Document.PageSettings.Margins.Left;
					break;
				default:
					if (false)
					{
					}
					if (!A_0)
					{
						num = 4;
						continue;
					}
					num = 3;
					continue;
				}
				IL_00C9:
				num3 = num2;
				num = 7;
			}
			IL_0061:
			float num4 = 0f;
			goto IL_0100;
			IL_007D:
			num4 = this.Document.Template.ᜃ(this).Width;
			IL_0100:
			float num5 = num4;
			num3 += num5;
			return num3;
		}

		// Token: 0x06006975 RID: 26997 RVA: 0x005521C8 File Offset: 0x005511C8
		internal float ᜂ(bool A_0)
		{
			int num = 0;
			float num3;
			for (;;)
			{
				float num2;
				switch (num)
				{
				case 1:
					num = 6;
					continue;
				case 2:
					if (this.Document.Template.ᜁ(this) == null)
					{
						num = 5;
						continue;
					}
					num = 4;
					continue;
				case 3:
					goto IL_00A8;
				case 4:
					goto IL_0085;
				case 5:
					num = 7;
					continue;
				case 6:
					num2 = 0f;
					goto IL_00D1;
				case 7:
					goto IL_0073;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A8:
					num2 = this.Document.PageSettings.Margins.Top;
					break;
				default:
					if (false)
					{
					}
					if (!A_0)
					{
						num = 1;
						continue;
					}
					num = 3;
					continue;
				}
				IL_00D1:
				num3 = num2;
				num = 2;
			}
			IL_0073:
			float num4 = 0f;
			goto IL_0100;
			IL_0085:
			num4 = this.Document.Template.ᜁ(this).Height;
			IL_0100:
			float num5 = num4;
			num3 += num5;
			return num3;
		}

		// Token: 0x06006976 RID: 26998 RVA: 0x005522DC File Offset: 0x005512DC
		internal float ᜃ(bool A_0)
		{
			int num = 1;
			float num3;
			for (;;)
			{
				float num2;
				switch (num)
				{
				case 0:
					num = 6;
					continue;
				case 2:
					if (this.Document.Template.ᜄ(this) == null)
					{
						num = 4;
						continue;
					}
					num = 7;
					continue;
				case 3:
					goto IL_0061;
				case 4:
					num = 3;
					continue;
				case 5:
					goto IL_00A8;
				case 6:
					num2 = 0f;
					goto IL_00D1;
				case 7:
					goto IL_007D;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A8:
					num2 = this.Document.PageSettings.Margins.Right;
					break;
				default:
					if (false)
					{
					}
					if (!A_0)
					{
						num = 0;
						continue;
					}
					num = 5;
					continue;
				}
				IL_00D1:
				num3 = num2;
				num = 2;
			}
			IL_0061:
			float num4 = 0f;
			goto IL_0100;
			IL_007D:
			if (true)
			{
			}
			num4 = this.Document.Template.ᜄ(this).Width;
			IL_0100:
			float num5 = num4;
			num3 += num5;
			return num3;
		}

		// Token: 0x06006977 RID: 26999 RVA: 0x005523F0 File Offset: 0x005513F0
		internal float ᜅ(bool A_0)
		{
			int num = 0;
			float num3;
			for (;;)
			{
				float num2;
				switch (num)
				{
				case 1:
					goto IL_007D;
				case 2:
					num = 6;
					continue;
				case 3:
					num = 7;
					continue;
				case 4:
					goto IL_00A8;
				case 5:
					if (this.Document.Template.ᜂ(this) == null)
					{
						num = 3;
						continue;
					}
					num = 1;
					continue;
				case 6:
					num2 = 0f;
					goto IL_00D1;
				case 7:
					goto IL_0061;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A8:
					num2 = this.Document.PageSettings.Margins.Bottom;
					break;
				default:
					if (false)
					{
					}
					if (!A_0)
					{
						num = 2;
						continue;
					}
					if (true)
					{
					}
					num = 4;
					continue;
				}
				IL_00D1:
				num3 = num2;
				num = 5;
			}
			IL_0061:
			float num4 = 0f;
			goto IL_0100;
			IL_007D:
			num4 = this.Document.Template.ᜂ(this).Height;
			IL_0100:
			float num5 = num4;
			num3 += num5;
			return num3;
		}

		/// <summary>
		/// Replace the Image at index's Position.
		/// </summary>
		/// <param name="index">index of an image</param>
		/// <param name="image">The New Replace image</param>
		// Token: 0x06006978 RID: 27000 RVA: 0x00552504 File Offset: 0x00551504
		public void ReplaceImage(int imageIndex, PdfImage image)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (imageIndex < 0)
						{
							num2 = 2;
							continue;
						}
						num2 = 5;
						continue;
					case 1:
						goto IL_0052;
					case 2:
						goto IL_00AA;
					case 4:
						goto IL_0087;
					case 5:
						if (image == null)
						{
							num2 = 4;
							continue;
						}
						goto IL_00C3;
					}
					if (image is PdfMetafile)
					{
						num2 = 1;
					}
					else
					{
						if (true)
						{
						}
						num2 = 0;
					}
				}
				IL_0052:
				throw new NotSupportedException(PdfNamedAction.b("㍽\ue57f\uf681\ue583ꚅ\uee87\ue389\ue08b\ueb8d낏ﮑ煉\uf795ﾗﾙ벛ﶝ솟첡蒣좥잧\udea9貫\udcad햯슱\ud8b3ힵ\udbb7\udfb9\ud8bb", num));
				IL_0087:
				throw new NullReferenceException(PdfNamedAction.b("\u177d\ued7f\ue381\ue383\ue385", num));
				IL_00AA:
				goto IL_0E77;
				try
				{
					IL_00C3:
					for (;;)
					{
						IL_00EC:
						PdfImageInfo[] imagesInfo = this.ImagesInfo;
						image.Save();
						spr\u1736 spr_u = new spr\u1736(image);
						spr\u25C9 resources = this.GetResources();
						for (;;)
						{
							IL_0107:
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0E63;
								case 1:
									goto IL_0E08;
								case 2:
									if (resources.ᜆ(PdfNamedAction.b("♽콿\ue081\uee83\ue385\ueb87ﺉ", num)))
									{
										num2 = 1;
										continue;
									}
									goto IL_0E57;
								case 3:
									goto IL_01B4;
								case 4:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0107;
									default:
									{
										if (false)
										{
										}
										spr\u1C3E spr_u1C3E = resources.ᜈ(PdfNamedAction.b("♽콿\ue081\uee83\ue385\ueb87ﺉ", num)) as spr\u1C3E;
										Dictionary<spr\u2017, spr\u23E2> dictionary = spr_u1C3E.\u1714();
										num2 = 6;
										continue;
									}
									}
									break;
								case 5:
									if (resources.ᜈ(PdfNamedAction.b("♽콿\ue081\uee83\ue385\ueb87ﺉ", num)) is spr\u1C3E)
									{
										num2 = 4;
										continue;
									}
									goto IL_0E57;
								case 6:
								{
									Dictionary<spr\u2017, spr\u23E2> dictionary;
									if (imageIndex >= dictionary.Count)
									{
										num2 = 3;
										continue;
									}
									int num3 = 0;
									bool flag = false;
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = dictionary.GetEnumerator();
									num2 = 7;
									continue;
								}
								case 7:
									try
									{
										num2 = 7;
										for (;;)
										{
											spr\u1C3E spr_u1C3E;
											KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
											PdfImageInfo pdfImageInfo;
											long num6;
											float num8;
											float num10;
											switch (num2)
											{
											case 0:
											{
												int num4;
												if (num4 < ((this as PdfPageWidget).Document as spr\u2586).Pages.Count - 1)
												{
													num2 = 33;
													continue;
												}
												num2 = 44;
												continue;
											}
											case 1:
												goto IL_09A9;
											case 2:
												goto IL_0822;
											case 3:
												if (this is PdfPageWidget)
												{
													num2 = 13;
													continue;
												}
												goto IL_0822;
											case 4:
												if ((keyValuePair.Value as spr\u1736).ᜅ() is sprᩏ)
												{
													num2 = 76;
													continue;
												}
												goto IL_0584;
											case 5:
												goto IL_0822;
											case 6:
												goto IL_0584;
											case 8:
												num2 = 66;
												continue;
											case 9:
											{
												Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
												if (!enumerator.MoveNext())
												{
													num2 = 50;
													continue;
												}
												keyValuePair = enumerator.Current;
												num2 = 53;
												continue;
											}
											case 10:
												num2 = 39;
												continue;
											case 11:
												if (pdfImageInfo.Image != null)
												{
													num2 = 62;
													continue;
												}
												num2 = 58;
												continue;
											case 12:
											{
												bool flag2;
												if (!flag2)
												{
													num2 = 79;
													continue;
												}
												goto IL_0822;
											}
											case 13:
											{
												int num5 = ((this as PdfPageWidget).Document as spr\u2586).Pages.IndexOf(this);
												int count = ((this as PdfPageWidget).Document as spr\u2586).Pages.Count;
												num2 = 24;
												continue;
											}
											case 14:
												if (this is PdfPageWidget)
												{
													num2 = 75;
													continue;
												}
												goto IL_0822;
											case 15:
											{
												bool flag3;
												if (!flag3)
												{
													num2 = 10;
													continue;
												}
												goto IL_0822;
											}
											case 16:
												if (this is PdfPageWidget)
												{
													num2 = 55;
													continue;
												}
												goto IL_0584;
											case 17:
												goto IL_0584;
											case 18:
												spr_u1C3E.\u1714().Add(keyValuePair.Key, spr_u);
												spr_u1C3E.\u1718();
												num2 = 65;
												continue;
											case 19:
											{
												int num4;
												PdfPageWidget pdfPageWidget = ((this as PdfPageWidget).Document as spr\u2586).Pages[num4 - 1] as PdfPageWidget;
												bool flag4 = this.ᜀ(pdfPageWidget, keyValuePair.Key.ToString(), spr_u, num6);
												num2 = 67;
												continue;
											}
											case 20:
											{
												int num3;
												num3++;
												num2 = 77;
												continue;
											}
											case 21:
											{
												int num5;
												PdfPageWidget pdfPageWidget2 = ((this as PdfPageWidget).Document as spr\u2586).Pages[num5 - 1] as PdfPageWidget;
												long num7;
												bool flag2 = this.ᜀ(pdfPageWidget2, keyValuePair.Key.ToString(), spr_u, num7);
												num2 = 12;
												continue;
											}
											case 22:
												if (num8 >= 0f)
												{
													num2 = 18;
													continue;
												}
												spr_u1C3E.\u1714().Add(keyValuePair.Key, spr_u);
												spr_u1C3E.\u1718();
												num2 = 3;
												continue;
											case 23:
												goto IL_09A9;
											case 24:
											{
												int num5;
												if (num5 < ((this as PdfPageWidget).Document as spr\u2586).Pages.Count - 1)
												{
													num2 = 43;
													continue;
												}
												num2 = 63;
												continue;
											}
											case 25:
											{
												int num4;
												PdfPageWidget pdfPageWidget = ((this as PdfPageWidget).Document as spr\u2586).Pages[num4 + 1] as PdfPageWidget;
												bool flag4 = this.ᜀ(pdfPageWidget, keyValuePair.Key.ToString(), spr_u, num6);
												num2 = 5;
												continue;
											}
											case 26:
											{
												sprᩏ sprᩏ;
												sprᩏ.\u1718();
												sprᩏ.ᜋ();
												num2 = 80;
												continue;
											}
											case 27:
											{
												sprᩏ sprᩏ2 = (keyValuePair.Value as spr\u1736).ᜅ() as sprᩏ;
												num2 = 31;
												continue;
											}
											case 28:
												goto IL_0B28;
											case 29:
												if (this is PdfNewPage)
												{
													num2 = 60;
													continue;
												}
												num2 = 16;
												continue;
											case 30:
											{
												bool flag;
												if (!flag)
												{
													num2 = 20;
													continue;
												}
												goto IL_0DEC;
											}
											case 31:
												if (this is PdfNewPage)
												{
													num2 = 54;
													continue;
												}
												num2 = 51;
												continue;
											case 32:
												goto IL_0584;
											case 33:
											{
												int num4;
												PdfPageWidget pdfPageWidget3 = ((this as PdfPageWidget).Document as spr\u2586).Pages[num4 + 1] as PdfPageWidget;
												bool flag3 = this.ᜀ(pdfPageWidget3, keyValuePair.Key.ToString(), spr_u, num6);
												num2 = 15;
												continue;
											}
											case 34:
											{
												if ((this as PdfNewPage).Document.FileStructure.IncrementalUpdate)
												{
													num2 = 56;
													continue;
												}
												sprᩏ sprᩏ2;
												sprᩏ2.ᜋ();
												num2 = 23;
												continue;
											}
											case 35:
												goto IL_09A9;
											case 36:
											{
												if ((this as PdfPageWidget).Document.FileStructure.IncrementalUpdate)
												{
													num2 = 26;
													continue;
												}
												sprᩏ sprᩏ;
												sprᩏ.ᜋ();
												num2 = 6;
												continue;
											}
											case 37:
											{
												int num5;
												PdfPageWidget pdfPageWidget2 = ((this as PdfPageWidget).Document as spr\u2586).Pages[num5 + 1] as PdfPageWidget;
												long num7;
												bool flag2 = this.ᜀ(pdfPageWidget2, keyValuePair.Key.ToString(), spr_u, num7);
												num2 = 82;
												continue;
											}
											case 38:
											{
												if ((this as PdfNewPage).Document.FileStructure.IncrementalUpdate)
												{
													num2 = 81;
													continue;
												}
												sprᩏ sprᩏ;
												sprᩏ.ᜋ();
												num2 = 32;
												continue;
											}
											case 39:
											{
												int num4;
												if (num4 > 0)
												{
													num2 = 45;
													continue;
												}
												goto IL_0822;
											}
											case 40:
											{
												string text = keyValuePair.Key.ToString();
												PdfImageInfo[] array = imagesInfo;
												int num9 = 0;
												num2 = 28;
												continue;
											}
											case 41:
											{
												sprᩏ sprᩏ2;
												sprᩏ2.\u1718();
												sprᩏ2.ᜋ();
												num2 = 48;
												continue;
											}
											case 42:
												num2 = 68;
												continue;
											case 43:
											{
												int num5;
												PdfPageWidget pdfPageWidget4 = ((this as PdfPageWidget).Document as spr\u2586).Pages[num5 + 1] as PdfPageWidget;
												long num7;
												bool flag5 = this.ᜀ(pdfPageWidget4, keyValuePair.Key.ToString(), spr_u, num7);
												num2 = 47;
												continue;
											}
											case 44:
											{
												int num4;
												if (num4 > 0)
												{
													num2 = 19;
													continue;
												}
												goto IL_0822;
											}
											case 45:
											{
												int num4;
												PdfPageWidget pdfPageWidget3 = ((this as PdfPageWidget).Document as spr\u2586).Pages[num4 - 1] as PdfPageWidget;
												bool flag3 = this.ᜀ(pdfPageWidget3, keyValuePair.Key.ToString(), spr_u, num6);
												num2 = 2;
												continue;
											}
											case 46:
											{
												int num5;
												PdfPageWidget pdfPageWidget4 = ((this as PdfPageWidget).Document as spr\u2586).Pages[num5 - 1] as PdfPageWidget;
												long num7;
												bool flag5 = this.ᜀ(pdfPageWidget4, keyValuePair.Key.ToString(), spr_u, num7);
												num2 = 71;
												continue;
											}
											case 47:
											{
												bool flag5;
												if (!flag5)
												{
													num2 = 42;
													continue;
												}
												goto IL_0822;
											}
											case 48:
												goto IL_09A9;
											case 49:
												goto IL_0822;
											case 50:
												goto IL_0DEC;
											case 51:
												if (this is PdfPageWidget)
												{
													num2 = 8;
													continue;
												}
												goto IL_09A9;
											case 52:
												goto IL_0822;
											case 53:
											{
												int num3;
												if (num3 == imageIndex)
												{
													num2 = 40;
													continue;
												}
												goto IL_0822;
											}
											case 54:
												num2 = 34;
												continue;
											case 55:
												num2 = 36;
												continue;
											case 56:
											{
												sprᩏ sprᩏ2;
												sprᩏ2.\u1718();
												sprᩏ2.ᜋ();
												num2 = 1;
												continue;
											}
											case 57:
											{
												PdfImageInfo[] array;
												int num9;
												if (num9 >= array.Length)
												{
													num2 = 49;
													continue;
												}
												pdfImageInfo = array[num9];
												num2 = 69;
												continue;
											}
											case 58:
												if ((keyValuePair.Value as spr\u1736).ᜅ() is sprᩏ)
												{
													num2 = 27;
													continue;
												}
												goto IL_09A9;
											case 59:
												goto IL_0DF8;
											case 60:
												num2 = 38;
												continue;
											case 61:
											{
												bool flag = true;
												num2 = 11;
												continue;
											}
											case 62:
											{
												long num7 = (keyValuePair.Value as spr\u1736).ᜁ().ᜀ;
												num2 = 4;
												continue;
											}
											case 63:
											{
												int num5;
												if (num5 > 0)
												{
													num2 = 21;
													continue;
												}
												goto IL_0822;
											}
											case 64:
												num2 = 74;
												continue;
											case 65:
												goto IL_0822;
											case 66:
											{
												if ((this as PdfPageWidget).Document.FileStructure.IncrementalUpdate)
												{
													num2 = 41;
													continue;
												}
												sprᩏ sprᩏ2;
												sprᩏ2.ᜋ();
												num2 = 35;
												continue;
											}
											case 67:
											{
												bool flag4;
												if (!flag4)
												{
													num2 = 64;
													continue;
												}
												goto IL_0822;
											}
											case 68:
											{
												int num5;
												if (num5 > 0)
												{
													num2 = 46;
													continue;
												}
												goto IL_0822;
											}
											case 69:
											{
												string text;
												if (pdfImageInfo.Name == text)
												{
													num2 = 61;
													continue;
												}
												int num9;
												num9++;
												num2 = 78;
												continue;
											}
											case 70:
												spr_u1C3E.\u1714().Add(keyValuePair.Key, spr_u);
												spr_u1C3E.\u1718();
												num2 = 52;
												continue;
											case 71:
												goto IL_0822;
											case 72:
												if (num10 >= 0f)
												{
													num2 = 70;
													continue;
												}
												spr_u1C3E.\u1714().Add(keyValuePair.Key, spr_u);
												spr_u1C3E.\u1718();
												num2 = 14;
												continue;
											case 73:
											{
												int num5;
												int count;
												if (num5 < count - 1)
												{
													num2 = 37;
													continue;
												}
												goto IL_0822;
											}
											case 74:
											{
												int num4;
												int count2;
												if (num4 < count2 - 1)
												{
													num2 = 25;
													continue;
												}
												goto IL_0822;
											}
											case 75:
											{
												int num4 = ((this as PdfPageWidget).Document as spr\u2586).Pages.IndexOf(this);
												int count2 = ((this as PdfPageWidget).Document as spr\u2586).Pages.Count;
												num2 = 0;
												continue;
											}
											case 76:
											{
												sprᩏ sprᩏ = (keyValuePair.Value as spr\u1736).ᜅ() as sprᩏ;
												num2 = 29;
												continue;
											}
											case 78:
												goto IL_0B28;
											case 79:
												num2 = 73;
												continue;
											case 80:
												goto IL_0584;
											case 81:
											{
												sprᩏ sprᩏ;
												sprᩏ.\u1718();
												sprᩏ.ᜋ();
												num2 = 17;
												continue;
											}
											case 82:
												goto IL_0822;
											}
											goto IL_031A;
											IL_0584:
											spr_u1C3E.\u1714().Remove(keyValuePair.Key);
											float num11 = (float)pdfImageInfo.Image.Height;
											float top = pdfImageInfo.Bounds.Top;
											num8 = this.Size.Height - (top + num11);
											num2 = 22;
											continue;
											IL_0822:
											num2 = 30;
											continue;
											IL_09A9:
											num6 = (keyValuePair.Value as spr\u1736).ᜁ().ᜀ;
											spr_u1C3E.\u1714().Remove(keyValuePair.Key);
											float height = pdfImageInfo.Bounds.Height;
											float top2 = pdfImageInfo.Bounds.Top;
											num10 = this.Size.Height - (top2 + height);
											num2 = 72;
											continue;
											IL_0B28:
											num2 = 57;
											continue;
											IL_0D65:
											num2 = 9;
											continue;
											IL_031A:
											goto IL_0D65;
											IL_0DEC:
											num2 = 59;
										}
										IL_0DF8:
										goto IL_0E57;
									}
									finally
									{
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
										((IDisposable)enumerator).Dispose();
									}
									goto IL_0E08;
								}
								goto IL_00EC;
								IL_0E08:
								num2 = 5;
								continue;
								IL_0E57:
								num2 = 0;
							}
						}
					}
					IL_01B4:
					throw new ArgumentException(PdfNamedAction.b("㝽\ued7f\ue381\ue383\ue385ꢇ쎉\ue28b\uea8d\uf58f\uea91뒓ﾕ\ueb97몙\uf29b\uf19d풟芡튣장쒧쎩좫", num));
					IL_0E63:
					return;
				}
				catch (Exception ex)
				{
					if (ex is ArgumentException)
					{
						throw ex;
					}
					return;
				}
				IL_0E77:
				throw new ArgumentException(PdfNamedAction.b("㝽\ued7f\ue381\ue383\ue385ꢇ\ue389\ue28b\uea8d\uf58f\uea91뒓ﾕ\ueb97몙\uf29b\uf19d풟芡튣장쒧쎩좫", num));
			}
			}
		}

		// Token: 0x06006979 RID: 27001 RVA: 0x005533D0 File Offset: 0x005523D0
		private bool ᜀ(PdfPageWidget A_0, string A_1, spr\u1736 A_2, long A_3)
		{
			int num = 19;
			switch (0)
			{
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_0037;
				default:
					goto IL_0037;
				}
				for (;;)
				{
					IL_005A:
					spr\u25C9 resources = A_0.GetResources();
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (resources.ᜈ(PdfNamedAction.b("즐\udc92\uf794ﶖﲘ\uf89a\ue99c", num)) is spr\u1C3E)
							{
								num2 = 1;
								continue;
							}
							return false;
						case 1:
						{
							spr\u1C3E spr_u1C3E = resources.ᜈ(PdfNamedAction.b("즐\udc92\uf794ﶖﲘ\uf89a\ue99c", num)) as spr\u1C3E;
							Dictionary<spr\u2017, spr\u23E2> dictionary = spr_u1C3E.\u1714();
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = dictionary.GetEnumerator();
							num2 = 2;
							continue;
						}
						case 2:
							try
							{
								num2 = 5;
								bool flag;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										long num3;
										if (num3 == A_3)
										{
											num2 = 4;
											continue;
										}
										break;
									}
									case 1:
									{
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 6;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
										long num3 = (keyValuePair.Value as spr\u1736).ᜁ().ᜀ;
										num2 = 0;
										continue;
									}
									case 2:
										goto IL_0175;
									case 3:
										goto IL_0121;
									case 4:
									{
										spr\u1C3E spr_u1C3E;
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
										spr_u1C3E.\u1714().Remove(keyValuePair.Key);
										spr_u1C3E.\u1714().Add(keyValuePair.Key, A_2);
										spr_u1C3E.\u1718();
										flag = true;
										num2 = 3;
										continue;
									}
									case 6:
										num2 = 2;
										continue;
									}
									IL_00C9:
									num2 = 1;
									continue;
									goto IL_00C9;
								}
								IL_0121:
								return flag;
								IL_0175:
								return false;
							}
							finally
							{
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0185;
						case 3:
							if (true)
							{
							}
							goto IL_0185;
						case 4:
							if (resources.ᜆ(PdfNamedAction.b("즐\udc92\uf794ﶖﲘ\uf89a\ue99c", num)))
							{
								num2 = 3;
								continue;
							}
							return false;
						}
						break;
						IL_0185:
						num2 = 0;
					}
				}
				return false;
				IL_0037:
				if (false)
				{
				}
				goto IL_005A;
			}
		}

		/// <summary>
		/// Creates a template from page content and all annotation appearances.
		/// </summary>
		/// <returns>The created template.</returns>
		// Token: 0x0600697A RID: 27002 RVA: 0x005535E8 File Offset: 0x005525E8
		public PdfTemplate CreateTemplate()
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
			PdfTemplate pdfTemplate = new PdfTemplate(this.Size);
			PdfTemplate pdfTemplate2 = this.\u1712();
			PdfCanvas graphics = pdfTemplate.Graphics;
			graphics.DrawTemplate(pdfTemplate2, PointF.Empty);
			return pdfTemplate;
		}

		// Token: 0x0600697B RID: 27003 RVA: 0x0055364C File Offset: 0x0055264C
		internal string ᜋ()
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				string text;
				List<spr\u2017> list;
				List<spr\u23E2> list2;
				Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
				for (;;)
				{
					new Regex(PdfNamedAction.b("쪐춒閔몖\ue698욚", num), RegexOptions.None);
					MemoryStream memoryStream = new MemoryStream();
					this.PageLayers.ᜀ(memoryStream);
					this.ᜍ();
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u25C9 resources = this.GetResources();
							num2 = 12;
							continue;
						}
						case 1:
							goto IL_00EB;
						case 2:
							if (text == string.Empty)
							{
								if (true)
								{
								}
								num2 = 10;
								continue;
							}
							return text;
						case 3:
							if (this.ᜍ != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0B3A;
						case 4:
							if (this.ᜍ.Count > 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_0A94;
						case 5:
							num2 = 6;
							continue;
						case 6:
						{
							spr\u25C9 resources;
							if (resources.ᜈ(PdfNamedAction.b("즐\udc92\uf794ﶖﲘ\uf89a\ue99c", num)) is spr\u1C3E)
							{
								num2 = 7;
								continue;
							}
							return text;
						}
						case 7:
						{
							spr\u25C9 resources;
							spr\u1C3E spr_u1C3E = resources.ᜈ(PdfNamedAction.b("즐\udc92\uf794ﶖﲘ\uf89a\ue99c", num)) as spr\u1C3E;
							Dictionary<spr\u2017, spr\u23E2> dictionary = spr_u1C3E.\u1714();
							list = new List<spr\u2017>();
							list2 = new List<spr\u23E2>();
							enumerator = dictionary.GetEnumerator();
							num2 = 1;
							continue;
						}
						case 8:
							num2 = 4;
							continue;
						case 9:
							text = spr\u1B78.ᜁ(memoryStream.ToArray(), this, this.ᜍ, this.ᜎ);
							num2 = 2;
							continue;
						case 10:
							num2 = 11;
							continue;
						case 11:
							if (this is PdfPageWidget)
							{
								num2 = 0;
								continue;
							}
							return text;
						case 12:
						{
							spr\u25C9 resources;
							if (resources.ᜆ(PdfNamedAction.b("즐\udc92\uf794ﶖﲘ\uf89a\ue99c", num)))
							{
								num2 = 5;
								continue;
							}
							return text;
						}
						}
						break;
					}
				}
				IL_00EB:
				try
				{
					int num2;
					Dictionary<spr\u2017, spr\u23E2> dictionary2;
					Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_051C:
						list.Clear();
						list2.Clear();
						enumerator2 = dictionary2.GetEnumerator();
						num2 = 27;
						break;
					default:
						if (false)
						{
						}
						num2 = 11;
						break;
					}
					for (;;)
					{
						sprᩏ sprᩏ;
						bool flag;
						string text2;
						bool flag3;
						switch (num2)
						{
						case 0:
							goto IL_05DF;
						case 1:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("힐ﲒﮔ\ue396", num)))
							{
								num2 = 21;
								continue;
							}
							goto IL_05DF;
						}
						case 2:
						{
							spr\u1C3E spr_u1C3E3 = sprᩏ.ᜈ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)) as spr\u1C3E;
							num2 = 30;
							continue;
						}
						case 3:
							goto IL_0616;
						case 4:
							try
							{
								num2 = 9;
								for (;;)
								{
									Dictionary<spr\u2017, spr\u23E2> dictionary3;
									bool flag2;
									switch (num2)
									{
									case 0:
										goto IL_099F;
									case 1:
										if (flag)
										{
											num2 = 5;
											continue;
										}
										goto IL_0949;
									case 2:
									{
										list.Clear();
										list2.Clear();
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator3 = dictionary3.GetEnumerator();
										num2 = 15;
										continue;
									}
									case 3:
										flag2 = true;
										goto IL_0896;
									case 4:
										goto IL_0949;
									case 5:
										sprᩏ.ᜅ();
										num2 = 4;
										continue;
									case 6:
									{
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator4;
										if (!enumerator4.MoveNext())
										{
											num2 = 13;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator4.Current;
										sprᩏ = (keyValuePair.Value as spr\u1736).ᜅ() as sprᩏ;
										num2 = 12;
										continue;
									}
									case 7:
										num2 = 10;
										continue;
									case 8:
										if (dictionary3 != null)
										{
											num2 = 2;
											continue;
										}
										text2 = spr\u1B78.ᜁ(sprᩏ.ᜃ(), this, this.ᜍ, this.ᜎ);
										text += text2;
										num2 = 11;
										continue;
									case 10:
										flag2 = !(sprᩏ.ᜈ(PdfNamedAction.b("힐朗璉\ue396ﲘ\ue99a", num)).ToString() == PdfNamedAction.b("뺐힒횔쎖\udd98ﺚﺜ\uf09e얠욢", num));
										goto IL_0896;
									case 12:
										if (sprᩏ.ᜆ(PdfNamedAction.b("힐朗璉\ue396ﲘ\ue99a", num)))
										{
											num2 = 7;
											continue;
										}
										num2 = 3;
										continue;
									case 13:
										num2 = 0;
										continue;
									case 15:
										try
										{
											num2 = 2;
											for (;;)
											{
												switch (num2)
												{
												case 0:
												{
													Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator3;
													if (!enumerator3.MoveNext())
													{
														num2 = 4;
														continue;
													}
													KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2 = enumerator3.Current;
													list.Add(keyValuePair2.Key);
													list2.Add(keyValuePair2.Value);
													num2 = 1;
													continue;
												}
												case 3:
													goto IL_07A9;
												case 4:
													num2 = 3;
													continue;
												}
												IL_0753:
												num2 = 0;
												continue;
												goto IL_0753;
											}
											IL_07A9:;
										}
										finally
										{
											Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator3;
											((IDisposable)enumerator3).Dispose();
										}
										text2 = spr\u1B78.ᜁ(sprᩏ.ᜃ(), this, list, list2);
										text += text2;
										num2 = 14;
										continue;
									}
									goto IL_0726;
									IL_0896:
									flag = flag2;
									num2 = 1;
									continue;
									IL_08BC:
									num2 = 6;
									continue;
									IL_0726:
									goto IL_08BC;
									IL_0949:
									spr\u1C3E spr_u1C3E4 = sprᩏ.ᜈ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)) as spr\u1C3E;
									dictionary3 = this.ᜃ(spr_u1C3E4);
									num2 = 8;
								}
								IL_099F:
								goto IL_0360;
							}
							finally
							{
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator4;
								((IDisposable)enumerator4).Dispose();
							}
							goto IL_09B2;
							IL_0360:
							num2 = 24;
							continue;
						case 5:
							if (!(sprᩏ.ᜈ(PdfNamedAction.b("힐朗璉\ue396ﲘ\ue99a", num)).ToString() == PdfNamedAction.b("뺐힒횔쎖\udd98ﺚﺜ\uf09e얠욢", num)))
							{
								num2 = 35;
								continue;
							}
							num2 = 10;
							continue;
						case 6:
							num2 = 29;
							continue;
						case 7:
							goto IL_0616;
						case 8:
						{
							spr\u1C3E spr_u1C3E3;
							if (spr_u1C3E3.ᜈ(PdfNamedAction.b("즐\udc92\uf794ﶖﲘ\uf89a\ue99c", num)) is spr\u1C3E)
							{
								num2 = 38;
								continue;
							}
							break;
						}
						case 9:
							flag3 = true;
							goto IL_0671;
						case 10:
							flag3 = false;
							goto IL_0671;
						case 12:
							goto IL_05DF;
						case 13:
							goto IL_063A;
						case 14:
							if (sprᩏ.ᜆ(PdfNamedAction.b("힐朗璉\ue396ﲘ\ue99a", num)))
							{
								num2 = 40;
								continue;
							}
							num2 = 9;
							continue;
						case 15:
						{
							spr\u1C3E spr_u1C3E2;
							dictionary2 = this.ᜃ(spr_u1C3E2);
							num2 = 34;
							continue;
						}
						case 16:
							if (sprᩏ == null)
							{
								num2 = 19;
								continue;
							}
							num2 = 14;
							continue;
						case 17:
							num2 = 25;
							continue;
						case 18:
							flag3 = !(sprᩏ.ᜈ(PdfNamedAction.b("힐朗璉\ue396ﲘ\ue99a", num)).ToString() == PdfNamedAction.b("뺐킒횔\ude96춘쾚\udb9cﺞ\ud9a0\ue7a2삤쒦욨쾪좬", num));
							goto IL_0671;
						case 20:
							if (flag)
							{
								num2 = 39;
								continue;
							}
							goto IL_063A;
						case 21:
							num2 = 36;
							continue;
						case 22:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2 != null)
							{
								num2 = 33;
								continue;
							}
							goto IL_05DF;
						}
						case 23:
							sprᩏ = sprᩏ.ᜈ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)) as sprᩏ;
							num2 = 7;
							continue;
						case 24:
							if (sprᩏ.ᜆ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)))
							{
								num2 = 23;
								continue;
							}
							goto IL_0616;
						case 25:
							goto IL_0A81;
						case 26:
							if (sprᩏ.ᜆ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)))
							{
								num2 = 32;
								continue;
							}
							text2 = spr\u1B78.ᜁ(sprᩏ.ᜃ(), this, this.ᜍ, this.ᜎ);
							num2 = 12;
							continue;
						case 27:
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
										if (!enumerator2.MoveNext())
										{
											num2 = 0;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair3 = enumerator2.Current;
										list.Add(keyValuePair3.Key);
										list2.Add(keyValuePair3.Value);
										num2 = 2;
										continue;
									}
									case 3:
										goto IL_0491;
									}
									IL_046B:
									num2 = 1;
									continue;
									goto IL_046B;
								}
								IL_0491:
								goto IL_09B2;
							}
							finally
							{
								((IDisposable)enumerator2).Dispose();
							}
							goto IL_04A4;
						case 28:
							num2 = 8;
							continue;
						case 29:
						{
							spr\u1C3E spr_u1C3E3;
							if (spr_u1C3E3.ᜆ(PdfNamedAction.b("즐\udc92\uf794ﶖﲘ\uf89a\ue99c", num)))
							{
								num2 = 28;
								continue;
							}
							break;
						}
						case 30:
						{
							spr\u1C3E spr_u1C3E3;
							if (spr_u1C3E3 != null)
							{
								num2 = 6;
								continue;
							}
							break;
						}
						case 31:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 17;
								continue;
							}
							KeyValuePair<spr\u2017, spr\u23E2> keyValuePair4 = enumerator.Current;
							sprᩏ = (keyValuePair4.Value as spr\u1736).ᜅ() as sprᩏ;
							num2 = 3;
							continue;
						}
						case 32:
						{
							spr\u1C3E spr_u1C3E2 = sprᩏ.ᜈ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)) as spr\u1C3E;
							num2 = 22;
							continue;
						}
						case 33:
							num2 = 1;
							continue;
						case 34:
							if (dictionary2 != null)
							{
								num2 = 41;
								continue;
							}
							goto IL_09B2;
						case 35:
							goto IL_04A4;
						case 36:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2.ᜈ(PdfNamedAction.b("힐ﲒﮔ\ue396", num)) is spr\u1C3E)
							{
								num2 = 15;
								continue;
							}
							goto IL_05DF;
						}
						case 37:
							if (sprᩏ.ᜆ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)))
							{
								num2 = 2;
								continue;
							}
							break;
						case 38:
						{
							spr\u1C3E spr_u1C3E3;
							spr\u1C3E spr_u1C3E = spr_u1C3E3.ᜈ(PdfNamedAction.b("즐\udc92\uf794ﶖﲘ\uf89a\ue99c", num)) as spr\u1C3E;
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator4 = spr_u1C3E.\u1714().GetEnumerator();
							num2 = 4;
							continue;
						}
						case 39:
							sprᩏ.ᜅ();
							num2 = 13;
							continue;
						case 40:
							num2 = 5;
							continue;
						case 41:
							goto IL_05DA;
						}
						goto IL_0241;
						IL_04A4:
						num2 = 18;
						continue;
						IL_05DF:
						num2 = 37;
						continue;
						IL_0616:
						num2 = 16;
						continue;
						IL_063A:
						num2 = 26;
						continue;
						IL_0671:
						flag = flag3;
						num2 = 20;
						continue;
						IL_09B2:
						text2 = spr\u1B78.ᜁ(sprᩏ.ᜃ(), this, list, list2);
						text += text2;
						num2 = 0;
						continue;
						IL_0A4F:
						num2 = 31;
						continue;
						IL_0241:
						goto IL_0A4F;
					}
					IL_05DA:
					goto IL_051C;
					IL_0A81:
					return text;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				IL_0A94:
				return null;
				IL_0B3A:
				return null;
			}
			}
		}

		/// <summary>
		/// Extracts text from the given PDF Page.
		/// </summary>
		/// <returns>The Extracted Text.</returns>
		// Token: 0x0600697C RID: 27004 RVA: 0x005541F8 File Offset: 0x005531F8
		public string ExtractText()
		{
			switch (0)
			{
			default:
			{
				int num = 12;
				for (;;)
				{
					MemoryStream memoryStream;
					switch (num)
					{
					case 0:
						try
						{
							this.PageLayers.ᜀ(memoryStream);
							memoryStream.Position = 0L;
							spr\u22B3 spr_u22B = new spr\u22B3(memoryStream.ToArray());
							this.\u1712 = spr_u22B.ᜃ();
							goto IL_02A7;
						}
						finally
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									((IDisposable)memoryStream).Dispose();
									num = 1;
									continue;
								case 1:
									goto IL_0196;
								}
								if (memoryStream == null)
								{
									break;
								}
								num = 0;
							}
							IL_0196:;
						}
						goto IL_0199;
						IL_02A7:
						this.\u1713 = spr\u2205.ᜀ().ᜀ(this);
						this.ᜀ(this.\u1712, this.\u1713);
						num = 11;
						continue;
					case 1:
						if (this.ᜎ.Count > 0)
						{
							num = 9;
							continue;
						}
						goto IL_006D;
					case 2:
						num = 1;
						continue;
					case 3:
						goto IL_00DA;
					case 4:
						if (this.ᜎ != null)
						{
							num = 2;
							continue;
						}
						goto IL_006D;
					case 5:
						goto IL_00DF;
					case 6:
						goto IL_0290;
					case 7:
						goto IL_01B0;
					case 8:
						try
						{
							num = 7;
							for (;;)
							{
								spr\u23E2 spr_u23E2;
								switch (num)
								{
								case 0:
									num = 1;
									continue;
								case 1:
									goto IL_027D;
								case 2:
								{
									spr\u23E2 spr_u23E;
									if (spr_u23E is spr\u1736)
									{
										num = 4;
										continue;
									}
									goto IL_0226;
								}
								case 3:
								{
									List<spr\u23E2>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									spr\u23E2 spr_u23E = enumerator.Current;
									spr_u23E2 = null;
									num = 2;
									continue;
								}
								case 4:
								{
									spr\u23E2 spr_u23E;
									spr_u23E2 = (spr_u23E as spr\u1736).ᜅ();
									num = 5;
									continue;
								}
								case 5:
									goto IL_0226;
								}
								goto IL_01E7;
								IL_0226:
								spr\u1C3E spr_u1C3E = spr_u23E2 as spr\u1C3E;
								spr\u24C5 spr_u24C = new spr\u24C5(spr_u1C3E);
								this.\u1719.Add(spr_u24C);
								num = 6;
								continue;
								IL_024E:
								num = 3;
								continue;
								IL_01E7:
								goto IL_024E;
							}
							IL_027D:
							goto IL_006D;
						}
						finally
						{
							List<spr\u23E2>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0290;
					case 9:
					{
						List<spr\u23E2>.Enumerator enumerator = this.ᜎ.GetEnumerator();
						num = 8;
						continue;
					}
					case 10:
						this.\u171D = this.ᜂ(this.\u171D);
						num = 3;
						continue;
					case 11:
						if (this.\u171D != null)
						{
							goto IL_02E1;
						}
						goto IL_0199;
					}
					if (this.ᜎ == null)
					{
						num = 6;
						continue;
					}
					goto IL_00DF;
					IL_006D:
					if (true)
					{
					}
					memoryStream = new MemoryStream();
					num = 0;
					continue;
					IL_00DF:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_02E1:
						num = 10;
						continue;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					IL_0199:
					this.\u171D = string.Empty;
					num = 7;
					continue;
					IL_0290:
					this.ᜍ();
					num = 5;
				}
				IL_00DA:
				IL_01B0:
				return this.\u171D;
			}
			}
		}

		// Token: 0x0600697D RID: 27005 RVA: 0x00554538 File Offset: 0x00553538
		private void ᜀ(sprᠰ A_0, PdfPageResources A_1)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num2)
					{
					case 0:
						goto IL_05D8;
					case 2:
						try
						{
							num2 = 5;
							for (;;)
							{
								int num4;
								switch (num2)
								{
								case 0:
								{
									int num3;
									switch (num3)
									{
									case 0:
										this.\u171D += PdfNamedAction.b("誆莈", num);
										num2 = 2;
										continue;
									case 1:
									case 2:
										num2 = 8;
										continue;
									case 3:
									{
										string[] array;
										this.ᜀ(array);
										num2 = 1;
										continue;
									}
									case 4:
									case 5:
									{
										this.\u171D += PdfNamedAction.b("誆莈", num);
										string[] array;
										string text2;
										string text = this.ᜀ(array, text2, A_1);
										text = this.ᜅ(text);
										this.\u171D += text;
										num2 = 23;
										continue;
									}
									case 6:
									case 7:
									{
										this.\u171D += PdfNamedAction.b("誆莈", num);
										string[] array;
										string text2;
										string text3 = this.ᜀ(array, text2, A_1);
										text3 = this.ᜅ(text3);
										this.\u171D += text3;
										num2 = 6;
										continue;
									}
									case 8:
									{
										string[] array;
										this.ᜀ(array, A_1);
										num2 = 15;
										continue;
									}
									default:
										num2 = 25;
										continue;
									}
									break;
								}
								case 3:
								{
									int num3;
									string text4;
									if (spr᱅.ᠹ.TryGetValue(text4, out num3))
									{
										num2 = 16;
										continue;
									}
									break;
								}
								case 4:
									goto IL_0456;
								case 7:
									num2 = 28;
									continue;
								case 8:
								{
									string[] array;
									if (array.Length > 1)
									{
										num2 = 14;
										continue;
									}
									break;
								}
								case 9:
								{
									char[] u;
									if (num4 >= u.Length)
									{
										num2 = 7;
										continue;
									}
									char c = u[num4];
									num2 = 10;
									continue;
								}
								case 10:
								{
									string text2;
									char c;
									if (text2.Contains(c.ToString()))
									{
										num2 = 18;
										continue;
									}
									goto IL_03B3;
								}
								case 12:
									goto IL_03B3;
								case 13:
									if (spr᱅.ᠹ == null)
									{
										num2 = 22;
										continue;
									}
									goto IL_0456;
								case 14:
								{
									CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
									Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
									string[] array;
									float num5 = float.Parse(array[1]);
									Thread.CurrentThread.CurrentCulture = currentCulture;
									num5 = Math.Abs(num5);
									num2 = 26;
									continue;
								}
								case 16:
									num2 = 0;
									continue;
								case 17:
									num2 = 20;
									continue;
								case 18:
								{
									char c;
									string text2 = text2.Replace(c.ToString(), "");
									num2 = 12;
									continue;
								}
								case 19:
									goto IL_01FA;
								case 20:
									goto IL_056E;
								case 21:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 17;
										continue;
									}
									sprᳵ sprᳵ = (sprᳵ)enumerator.Current;
									string text2 = sprᳵ.ᜁ();
									string[] array = sprᳵ.ᜀ();
									char[] u = this.\u1716;
									num4 = 0;
									num2 = 27;
									continue;
								}
								case 22:
									spr᱅.ᠹ = new Dictionary<string, int>(9)
									{
										{
											PdfNamedAction.b("펆ꎈ", num),
											0
										},
										{
											PdfNamedAction.b("펆\ued88", num),
											1
										},
										{
											PdfNamedAction.b("펆춈", num),
											2
										},
										{
											PdfNamedAction.b("펆\uef88", num),
											3
										},
										{
											PdfNamedAction.b("펆쎈", num),
											4
										},
										{
											PdfNamedAction.b("펆\ue388", num),
											5
										},
										{
											PdfNamedAction.b("ꂆ", num),
											6
										},
										{
											PdfNamedAction.b("ꖆ", num),
											7
										},
										{
											PdfNamedAction.b("쎆\ue688", num),
											8
										}
									};
									num2 = 4;
									continue;
								case 24:
									this.\u171D += PdfNamedAction.b("誆莈", num);
									num2 = 30;
									continue;
								case 25:
									num2 = 11;
									continue;
								case 26:
								{
									float num5;
									if (num5 > 0f)
									{
										num2 = 24;
										continue;
									}
									break;
								}
								case 27:
									goto IL_01FA;
								case 28:
								{
									string text2;
									string text4;
									if ((text4 = text2.Trim()) != null)
									{
										num2 = 29;
										continue;
									}
									break;
								}
								case 29:
									num2 = 13;
									continue;
								}
								goto IL_00EC;
								IL_01FA:
								num2 = 9;
								continue;
								IL_0277:
								num2 = 21;
								continue;
								IL_00EC:
								goto IL_0277;
								IL_03B3:
								num4++;
								num2 = 19;
								continue;
								IL_0456:
								num2 = 3;
							}
							IL_056E:
							return;
						}
						finally
						{
							for (;;)
							{
								IL_0588:
								IDisposable disposable;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_05BA:
									num2 = 1;
									break;
								default:
									if (false)
									{
									}
									disposable = enumerator as IDisposable;
									num2 = 2;
									break;
								}
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_05D5;
									case 1:
										disposable.Dispose();
										num2 = 0;
										continue;
									case 2:
										goto IL_05B6;
									}
									goto IL_0588;
								}
								IL_05B6:
								if (disposable != null)
								{
									goto IL_05BA;
								}
								break;
							}
							IL_05D5:;
						}
						goto IL_05D8;
					}
					if (true)
					{
					}
					if (A_0 != null)
					{
						num2 = 0;
						continue;
					}
					break;
					IL_05D8:
					enumerator = A_0.ᜀ();
					num2 = 2;
				}
				return;
			}
			}
		}

		// Token: 0x0600697E RID: 27006 RVA: 0x00554B54 File Offset: 0x00553B54
		private string ᜅ(string A_0)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 25;
				for (;;)
				{
					char c5;
					string text;
					int num3;
					char c7;
					MatchCollection matchCollection2;
					string text4;
					switch (num2)
					{
					case 0:
						goto IL_0676;
					case 1:
					{
						char c;
						char c2;
						if (c == c2)
						{
							num2 = 12;
							continue;
						}
						char c3 = '[';
						char c4 = ']';
						num2 = 15;
						continue;
					}
					case 2:
					{
						char c;
						if (c == c5)
						{
							num2 = 19;
							continue;
						}
						num2 = 22;
						continue;
					}
					case 3:
						num2 = 16;
						continue;
					case 4:
					{
						char c3;
						char c4;
						text = text.Replace(c3, c4);
						num2 = 29;
						continue;
					}
					case 5:
					{
						MatchCollection matchCollection;
						if (matchCollection != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_047E;
					}
					case 6:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 1;
										continue;
									}
									Match match = (Match)enumerator.Current;
									string value = match.Value;
									string text2 = this.ᜄ(value);
									text = text.Replace(value, text2);
									num2 = 4;
									continue;
								}
								case 1:
									num2 = 3;
									continue;
								case 3:
									goto IL_01BA;
								}
								IL_0194:
								num2 = 0;
								continue;
								goto IL_0194;
							}
							IL_01BA:
							goto IL_047E;
						}
						finally
						{
							for (;;)
							{
								IL_01D4:
								IDisposable disposable;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_0206:
									num2 = 0;
									break;
								default:
								{
									if (false)
									{
									}
									IEnumerator enumerator;
									disposable = enumerator as IDisposable;
									num2 = 1;
									break;
								}
								}
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable.Dispose();
										num2 = 2;
										continue;
									case 1:
										goto IL_0202;
									case 2:
										goto IL_0221;
									}
									goto IL_01D4;
								}
								IL_0202:
								if (disposable != null)
								{
									goto IL_0206;
								}
								break;
							}
							IL_0221:;
						}
						goto IL_0224;
					case 7:
					{
						if (num3 >= text.Length)
						{
							num2 = 18;
							continue;
						}
						char c = text[num3];
						char c6 = '“';
						char c2 = '”';
						num2 = 38;
						continue;
					}
					case 8:
						goto IL_0325;
					case 9:
						goto IL_0676;
					case 10:
						num2 = 41;
						continue;
					case 11:
						goto IL_00E6;
					case 12:
					{
						char c2;
						char c6;
						text = text.Replace(c2, c6);
						num2 = 40;
						continue;
					}
					case 13:
						goto IL_0325;
					case 14:
						goto IL_0676;
					case 15:
					{
						char c;
						char c3;
						if (c == c3)
						{
							num2 = 4;
							continue;
						}
						num2 = 28;
						continue;
					}
					case 16:
					{
						MatchCollection matchCollection;
						if (matchCollection.Count > 0)
						{
							num2 = 37;
							continue;
						}
						goto IL_047E;
					}
					case 17:
					{
						char c3;
						char c4;
						text = text.Replace(c4, c3);
						num2 = 14;
						continue;
					}
					case 18:
						return text;
					case 19:
						text = text.Replace(c5, c7);
						num2 = 31;
						continue;
					case 20:
					{
						char c;
						char c8;
						if (c == c8)
						{
							num2 = 36;
							continue;
						}
						num2 = 21;
						continue;
					}
					case 21:
					{
						char c;
						char c9;
						if (c == c9)
						{
							num2 = 34;
							continue;
						}
						goto IL_0224;
					}
					case 22:
					{
						char c;
						if (c == c7)
						{
							num2 = 33;
							continue;
						}
						goto IL_0676;
					}
					case 23:
					{
						char c2;
						char c6;
						text = text.Replace(c6, c2);
						num2 = 27;
						continue;
					}
					case 24:
					{
						IEnumerator enumerator2 = matchCollection2.GetEnumerator();
						num2 = 26;
						continue;
					}
					case 26:
						try
						{
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 2;
										continue;
									}
									Match match2 = (Match)enumerator2.Current;
									string value2 = match2.Value;
									string text3 = this.ᜄ(value2);
									text = text.Replace(value2, text3);
									num2 = 4;
									continue;
								}
								case 1:
									goto IL_055D;
								case 2:
									num2 = 1;
									continue;
								}
								IL_0537:
								num2 = 0;
								continue;
								goto IL_0537;
							}
							IL_055D:
							goto IL_03F9;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable2 = enumerator2 as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable2.Dispose();
										num2 = 2;
										continue;
									case 1:
										if (disposable2 != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_05AA;
									case 2:
										goto IL_05A8;
									}
									break;
								}
							}
							IL_05A8:
							IL_05AA:;
						}
						goto IL_05AB;
					case 27:
						goto IL_0676;
					case 28:
					{
						char c;
						char c4;
						if (c == c4)
						{
							num2 = 17;
							continue;
						}
						char c8 = '{';
						char c9 = '}';
						num2 = 20;
						continue;
					}
					case 29:
						goto IL_0676;
					case 30:
					{
						if (!Regex.IsMatch(A_0, text4))
						{
							num2 = 39;
							continue;
						}
						text = "";
						text = this.ᜄ(A_0);
						string text5 = PdfNamedAction.b("≽\ue27f\ud981\ue583ꮅ\uf287쮉ꆋ풍춏릑좓\uf495", num);
						MatchCollection matchCollection = Regex.Matches(text, text5);
						num2 = 5;
						continue;
					}
					case 31:
						goto IL_0676;
					case 32:
						goto IL_0224;
					case 33:
						text = text.Replace(c7, c5);
						num2 = 0;
						continue;
					case 34:
					{
						char c8;
						char c9;
						text = text.Replace(c9, c8);
						num2 = 32;
						continue;
					}
					case 35:
						if (matchCollection2 != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_03F9;
					case 36:
					{
						char c8;
						char c9;
						text = text.Replace(c8, c9);
						num2 = 9;
						continue;
					}
					case 37:
					{
						MatchCollection matchCollection;
						IEnumerator enumerator = matchCollection.GetEnumerator();
						num2 = 6;
						continue;
					}
					case 38:
					{
						char c;
						char c6;
						if (c == c6)
						{
							num2 = 23;
							continue;
						}
						num2 = 1;
						continue;
					}
					case 39:
						goto IL_062A;
					case 40:
						goto IL_0676;
					case 41:
						if (matchCollection2.Count > 0)
						{
							num2 = 24;
							continue;
						}
						goto IL_03F9;
					}
					if (A_0 == null)
					{
						num2 = 11;
						continue;
					}
					text4 = PdfNamedAction.b("≽\ue27fꪁ\udf83\uda85ﶇ몉릋쪍ꂏ뾑좓\ue395ꢗ꾙\ud99b\udf9dﶟ计辣瘟쪧", num);
					num2 = 30;
					continue;
					IL_0224:
					c5 = '<';
					c7 = '>';
					num2 = 2;
					continue;
					IL_0325:
					num2 = 7;
					continue;
					IL_03F9:
					num3 = 0;
					num2 = 13;
					continue;
					IL_047E:
					string text6 = PdfNamedAction.b("≽\ue47f\ua981것ꮅ풇\uee89ꞋꞍ몏", num);
					matchCollection2 = Regex.Matches(text, text6);
					num2 = 35;
					continue;
					IL_0676:
					num3++;
					num2 = 8;
				}
				IL_00E6:
				return null;
				IL_05AB:
				if (true)
				{
				}
				return A_0;
				IL_062A:
				goto IL_05AB;
			}
			}
		}

		// Token: 0x0600697F RID: 27007 RVA: 0x0055520C File Offset: 0x0055420C
		private string ᜄ(string A_0)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2 < 0)
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					string text;
					text += A_0[num2];
					num2--;
					goto IL_0068;
				}
				case 1:
					goto IL_004F;
				case 2:
					goto IL_008D;
				case 3:
					goto IL_008D;
				case 4:
				{
					string text;
					return text;
				}
				}
				if (A_0 != null)
				{
					string text = "";
					int num2 = A_0.Length - 1;
					num = 3;
					continue;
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
					num = 1;
					continue;
				}
				IL_0068:
				num = 2;
				continue;
				IL_008D:
				num = 0;
			}
			IL_004F:
			return null;
		}

		// Token: 0x06006980 RID: 27008 RVA: 0x005552D8 File Offset: 0x005542D8
		private string ᜃ(string A_0)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 15;
				int num3;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						text = A_0.Substring(num3 + 1, 1);
						if (true)
						{
						}
						num2 = 11;
						continue;
					case 1:
						if (num3 < 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_0084;
					case 2:
						goto IL_00C1;
					case 3:
						if (num3 + 1 < A_0.Length)
						{
							num2 = 0;
							continue;
						}
						return A_0;
					case 4:
						if (num3 < 0)
						{
							return A_0;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0144;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 5:
						num3 = A_0.IndexOf(PdfNamedAction.b("릅", num));
						num2 = 2;
						continue;
					case 6:
						num3 = A_0.IndexOf(PdfNamedAction.b("ꞅ", num));
						num2 = 13;
						continue;
					case 7:
						num2 = 3;
						continue;
					case 8:
						goto IL_022E;
					case 9:
						return A_0;
					case 10:
						if (num3 < 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_022E;
					case 11:
						goto IL_0144;
					case 12:
						num3 = A_0.IndexOf(PdfNamedAction.b("ꢅ", num));
						num2 = 8;
						continue;
					case 13:
						goto IL_0084;
					case 14:
						goto IL_0169;
					case 16:
						if (num3 < 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_00C1;
					}
					if (A_0.Length < 2)
					{
						num2 = 9;
						continue;
					}
					num3 = A_0.IndexOf(PdfNamedAction.b("ꪅ", num));
					num2 = 10;
					continue;
					IL_0084:
					num2 = 4;
					continue;
					IL_00C1:
					num2 = 1;
					continue;
					IL_0144:
					if (Regex.IsMatch(text, PdfNamedAction.b("\uda85ﾇ", num)))
					{
						num2 = 14;
						continue;
					}
					return A_0;
					IL_022E:
					num2 = 16;
				}
				return A_0;
				IL_0169:
				string text2 = A_0.Substring(0, num3);
				string text3 = A_0.Substring(num3, 1);
				string text4 = A_0.Substring(num3 + 1);
				A_0 = text2 + text4 + text3;
				return A_0;
			}
			}
		}

		// Token: 0x06006981 RID: 27009 RVA: 0x00555538 File Offset: 0x00554538
		private void ᜀ(string[] A_0, PdfPageResources A_1)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 9;
				for (;;)
				{
					sprᠰ sprᠰ;
					PdfPageResources pdfPageResources;
					switch (num2)
					{
					case 0:
						num2 = 4;
						continue;
					case 1:
						goto IL_007B;
					case 2:
					{
						spr\u1C3E spr_u1C3E2;
						spr\u1C3E spr_u1C3E = (spr_u1C3E2.ᜈ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)) as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 5;
						continue;
					}
					case 3:
					{
						sprᠰ = (A_1[this.ᜀ(A_0[0])] as spr\u1FFD).ᜀ(A_1, this.\u1715);
						spr\u1C3E spr_u1C3E2 = (A_1[this.ᜀ(A_0[0])] as spr\u1FFD).ᜂ();
						pdfPageResources = new PdfPageResources();
						spr\u1C3E spr_u1C3E = new spr\u1C3E();
						num2 = 7;
						continue;
					}
					case 4:
					{
						spr\u1C3E spr_u1C3E2;
						if (spr_u1C3E2.ᜈ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)) is spr\u1736)
						{
							num2 = 2;
							continue;
						}
						spr\u1C3E spr_u1C3E = spr_u1C3E2.ᜈ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)) as spr\u1C3E;
						num2 = 1;
						continue;
					}
					case 5:
						goto IL_007B;
					case 6:
						return;
					case 7:
					{
						IL_0162:
						spr\u1C3E spr_u1C3E2;
						if (spr_u1C3E2.ᜆ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_0190;
					}
					case 8:
						goto IL_0190;
					}
					if (A_1.ContainsKey(this.ᜀ(A_0[0])))
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					break;
					IL_007B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0162;
					default:
					{
						if (false)
						{
						}
						spr\u1C3E spr_u1C3E;
						pdfPageResources = this.ᜐ.ᜀ(pdfPageResources, this.ᜐ.ᜁ(spr_u1C3E));
						pdfPageResources = this.ᜐ.ᜀ(pdfPageResources, this.ᜐ.ᜀ(spr_u1C3E));
						num2 = 8;
						continue;
					}
					}
					IL_0190:
					this.ᜀ(sprᠰ, pdfPageResources);
					num2 = 6;
				}
				return;
			}
			}
		}

		// Token: 0x06006982 RID: 27010 RVA: 0x00555750 File Offset: 0x00554750
		internal spr\u23E2 ᜀ(spr\u23E2 A_0, string A_1)
		{
			spr\u1C3E spr_u1C3E;
			for (;;)
			{
				spr_u1C3E = A_0 as spr\u1C3E;
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (spr_u1C3E.ᜆ(A_1))
						{
							num = 4;
							continue;
						}
						goto IL_00BF;
					case 1:
						if (spr_u1C3E != null)
						{
							num = 3;
							continue;
						}
						goto IL_00BF;
					case 2:
						spr_u1C3E = (A_0 as spr\u1736).ᜅ() as spr\u1C3E;
						num = 5;
						continue;
					case 3:
						num = 0;
						continue;
					case 4:
						goto IL_0059;
					case 5:
						goto IL_005B;
					case 6:
						if (spr_u1C3E == null)
						{
							num = 2;
							continue;
						}
						goto IL_005B;
					}
					break;
					IL_005B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
				}
			}
			IL_0059:
			return spr_u1C3E.ᜈ(A_1);
			IL_00BF:
			if (true)
			{
			}
			return null;
		}

		// Token: 0x06006983 RID: 27011 RVA: 0x00555828 File Offset: 0x00554828
		internal string ᜁ(spr\u23E2 A_0, string A_1)
		{
			spr\u23E2 spr_u23E;
			for (;;)
			{
				spr\u1C3E spr_u1C3E = A_0 as spr\u1C3E;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (spr_u1C3E == null)
						{
							num = 3;
							continue;
						}
						goto IL_00DB;
					case 1:
						spr_u23E = spr_u1C3E.ᜈ(A_1);
						goto IL_0070;
					case 2:
						goto IL_0066;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0070;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							spr_u1C3E = (A_0 as spr\u1736).ᜅ() as spr\u1C3E;
							num = 4;
							continue;
						}
						break;
					case 4:
						goto IL_00DB;
					case 5:
						if (spr_u23E is spr\u2017)
						{
							num = 6;
							continue;
						}
						num = 7;
						continue;
					case 6:
						goto IL_008B;
					case 7:
						if (spr_u23E is sprᡧ)
						{
							num = 2;
							continue;
						}
						goto IL_0115;
					case 8:
						if (spr_u1C3E.ᜆ(A_1))
						{
							num = 1;
							continue;
						}
						goto IL_0115;
					}
					break;
					IL_0070:
					num = 5;
					continue;
					IL_00DB:
					num = 8;
				}
			}
			IL_0066:
			return (spr_u23E as sprᡧ).ᜋ();
			IL_008B:
			return (spr_u23E as spr\u2017).ᜅ();
			IL_0115:
			return null;
		}

		// Token: 0x06006984 RID: 27012 RVA: 0x0055594C File Offset: 0x0055494C
		private string ᜀ(string[] A_0, string A_1, PdfPageResources A_2)
		{
			int num = 17;
			string text5;
			try
			{
				switch (0)
				{
				default:
					for (;;)
					{
						string text = string.Join("", A_0);
						int length = text.Length;
						int num2 = 28;
						for (;;)
						{
							List<spr\u24C5> list;
							List<spr\u24C5> list2;
							List<spr\u24C5> list5;
							List<spr\u24C5> list6;
							List<spr\u24C5>.Enumerator enumerator7;
							List<spr\u24C5>.Enumerator enumerator9;
							switch (num2)
							{
							case 0:
								goto IL_036F;
							case 1:
								if (list.Count > 0)
								{
									num2 = 36;
									continue;
								}
								goto IL_08CC;
							case 2:
								if (list.Count > 0)
								{
									num2 = 34;
									continue;
								}
								goto IL_0B4B;
							case 3:
								if (list2.Count > 0)
								{
									num2 = 29;
									continue;
								}
								goto IL_0610;
							case 4:
								goto IL_0CBC;
							case 5:
							{
								spr\u24C5 spr_u24C;
								int num3 = spr_u24C.ᜇ().Count;
								num2 = 19;
								continue;
							}
							case 6:
								try
								{
									num2 = 4;
									for (;;)
									{
										switch (num2)
										{
										case 0:
										{
											string text2;
											string text3;
											if (text2 == text3)
											{
												num2 = 5;
												continue;
											}
											break;
										}
										case 1:
											goto IL_09E6;
										case 2:
										{
											List<spr\u24C5>.Enumerator enumerator;
											if (!enumerator.MoveNext())
											{
												num2 = 3;
												continue;
											}
											spr\u24C5 spr_u24C2 = enumerator.Current;
											string text2 = this.ᜁ(spr_u24C2.ᜆ(), PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num));
											num2 = 0;
											continue;
										}
										case 3:
											num2 = 1;
											continue;
										case 5:
										{
											spr\u24C5 spr_u24C2;
											list2.Add(spr_u24C2);
											num2 = 6;
											continue;
										}
										}
										IL_09B7:
										num2 = 2;
										continue;
										goto IL_09B7;
									}
									IL_09E6:
									goto IL_0B4B;
								}
								finally
								{
									List<spr\u24C5>.Enumerator enumerator;
									((IDisposable)enumerator).Dispose();
								}
								goto IL_09F9;
							case 7:
							{
								List<spr\u24C5> list3 = new List<spr\u24C5>();
								spr\u24C5 spr_u24C;
								List<spr\u1C3E> list4;
								list4.Remove(spr_u24C.ᜆ());
								List<spr\u1C3E>.Enumerator enumerator2 = list4.GetEnumerator();
								num2 = 38;
								continue;
							}
							case 8:
							{
								bool flag;
								if (flag)
								{
									num2 = 21;
									continue;
								}
								goto IL_0A13;
							}
							case 9:
								goto IL_01A1;
							case 10:
								goto IL_0CCB;
							case 11:
							{
								spr\u24C5 spr_u24C;
								List<spr\u1C3E> list4;
								if (list4.Contains(spr_u24C.ᜆ()))
								{
									num2 = 7;
									continue;
								}
								goto IL_0A13;
							}
							case 12:
								try
								{
									num2 = 3;
									for (;;)
									{
										spr\u24C5 spr_u24C3;
										switch (num2)
										{
										case 0:
											goto IL_0C62;
										case 1:
											goto IL_0C73;
										case 2:
											goto IL_0C73;
										case 4:
											num2 = 7;
											continue;
										case 5:
											if (spr_u24C3.ᜈ().Count <= 0)
											{
												num2 = 4;
												continue;
											}
											goto IL_0C62;
										case 6:
											goto IL_0C7F;
										case 7:
											if (spr_u24C3.ᜇ().Count > 0)
											{
												num2 = 0;
												continue;
											}
											goto IL_0C73;
										case 8:
										{
											List<spr\u24C5>.Enumerator enumerator3;
											if (!enumerator3.MoveNext())
											{
												num2 = 1;
												continue;
											}
											spr_u24C3 = enumerator3.Current;
											num2 = 5;
											continue;
										}
										}
										num2 = 8;
										continue;
										IL_0C62:
										spr\u24C5 spr_u24C4 = spr_u24C3;
										num2 = 2;
										continue;
										IL_0C73:
										num2 = 6;
									}
									IL_0C7F:
									goto IL_0A13;
								}
								finally
								{
									List<spr\u24C5>.Enumerator enumerator3;
									((IDisposable)enumerator3).Dispose();
								}
								goto IL_0C92;
							case 13:
								goto IL_09F9;
							case 14:
							{
								spr\u24C5 spr_u24C = this.\u1713[this.\u1714] as spr\u24C5;
								spr_u24C.ᜆ();
								spr\u24C5 spr_u24C4 = null;
								bool flag = spr_u24C.ᜅ();
								int num3 = spr_u24C.ᜈ().Count;
								num2 = 31;
								continue;
							}
							case 15:
							{
								List<spr\u1C3E> list4 = new List<spr\u1C3E>();
								List<spr\u24C5>.Enumerator enumerator4 = this.\u1719.GetEnumerator();
								num2 = 9;
								continue;
							}
							case 16:
								try
								{
									num2 = 8;
									for (;;)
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
											switch (num2)
											{
											case 0:
											{
												string text3;
												string text4;
												if (text4 == text3)
												{
													num2 = 1;
													continue;
												}
												break;
											}
											case 1:
												num2 = 6;
												continue;
											case 2:
												goto IL_035C;
											case 3:
											{
												List<spr\u24C5>.Enumerator enumerator5;
												if (!enumerator5.MoveNext())
												{
													num2 = 5;
													continue;
												}
												spr\u24C5 spr_u24C5 = enumerator5.Current;
												string text4 = this.ᜁ(spr_u24C5.ᜆ(), PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num));
												FontStyle fontStyle = spr_u24C5.ᜉ();
												num2 = 0;
												continue;
											}
											case 4:
											{
												spr\u24C5 spr_u24C5;
												list5.Add(spr_u24C5);
												num2 = 7;
												continue;
											}
											case 5:
												num2 = 2;
												continue;
											case 6:
											{
												FontStyle fontStyle;
												FontStyle fontStyle2;
												if (fontStyle == fontStyle2)
												{
													num2 = 4;
													continue;
												}
												break;
											}
											}
											break;
										}
										num2 = 3;
									}
									IL_035C:
									goto IL_08CC;
								}
								finally
								{
									List<spr\u24C5>.Enumerator enumerator5;
									((IDisposable)enumerator5).Dispose();
								}
								goto IL_036F;
							case 17:
								goto IL_0A9A;
							case 18:
							{
								spr\u24C5 spr_u24C4;
								if (spr_u24C4 != null)
								{
									num2 = 27;
									continue;
								}
								spr\u24C5 spr_u24C;
								text = spr_u24C.ᜉ(text);
								num2 = 4;
								continue;
							}
							case 19:
								goto IL_0A57;
							case 20:
								goto IL_0539;
							case 21:
								num2 = 25;
								continue;
							case 22:
								if (list6.Count > 0)
								{
									num2 = 13;
									continue;
								}
								goto IL_0C92;
							case 23:
								if (list.Count > 0)
								{
									num2 = 0;
									continue;
								}
								goto IL_0A13;
							case 24:
							{
								List<spr\u24C5>.Enumerator enumerator6 = list5.GetEnumerator();
								num2 = 37;
								continue;
							}
							case 25:
							{
								int num3;
								if (num3 == 0)
								{
									num2 = 15;
									continue;
								}
								goto IL_0A13;
							}
							case 26:
								try
								{
									num2 = 4;
									for (;;)
									{
										spr\u24C5 spr_u24C6;
										switch (num2)
										{
										case 0:
											if (spr_u24C6.ᜇ().Count > 0)
											{
												num2 = 7;
												continue;
											}
											goto IL_0864;
										case 1:
											goto IL_0864;
										case 2:
											goto IL_0864;
										case 3:
											if (spr_u24C6.ᜈ().Count <= 0)
											{
												num2 = 5;
												continue;
											}
											goto IL_0830;
										case 5:
											num2 = 0;
											continue;
										case 6:
											goto IL_0870;
										case 7:
											goto IL_0830;
										case 8:
											if (!enumerator7.MoveNext())
											{
												num2 = 2;
												continue;
											}
											spr_u24C6 = enumerator7.Current;
											num2 = 3;
											continue;
										}
										num2 = 8;
										continue;
										IL_0830:
										spr\u24C5 spr_u24C4 = spr_u24C6;
										num2 = 1;
										continue;
										IL_0864:
										num2 = 6;
									}
									IL_0870:
									goto IL_0A13;
								}
								finally
								{
									((IDisposable)enumerator7).Dispose();
								}
								goto IL_0883;
							case 27:
							{
								spr\u24C5 spr_u24C;
								spr\u24C5 spr_u24C4;
								text = spr_u24C.ᜀ(text, spr_u24C4.ᜈ(), spr_u24C4.ᜇ());
								text5 = text;
								num2 = 17;
								continue;
							}
							case 28:
								if (A_2.ContainsKey(this.\u1714))
								{
									num2 = 14;
									continue;
								}
								goto IL_0CBC;
							case 29:
							{
								List<spr\u24C5>.Enumerator enumerator3 = list2.GetEnumerator();
								num2 = 12;
								continue;
							}
							case 30:
								try
								{
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											num2 = 4;
											continue;
										case 1:
										{
											spr\u24C5 spr_u24C7;
											list.Add(spr_u24C7);
											num2 = 7;
											continue;
										}
										case 3:
										{
											List<spr\u24C5>.Enumerator enumerator8;
											if (!enumerator8.MoveNext())
											{
												num2 = 8;
												continue;
											}
											spr\u24C5 spr_u24C7 = enumerator8.Current;
											bool flag2 = spr_u24C7.ᜅ();
											num2 = 5;
											continue;
										}
										case 4:
										{
											bool flag2;
											if (flag2)
											{
												num2 = 1;
												continue;
											}
											break;
										}
										case 5:
										{
											spr\u24C5 spr_u24C7;
											string text6;
											if (spr_u24C7.ᜄ() == text6)
											{
												num2 = 0;
												continue;
											}
											break;
										}
										case 6:
											goto IL_0526;
										case 8:
											num2 = 6;
											continue;
										}
										IL_0492:
										num2 = 3;
										continue;
										goto IL_0492;
									}
									IL_0526:
									goto IL_072B;
								}
								finally
								{
									List<spr\u24C5>.Enumerator enumerator8;
									((IDisposable)enumerator8).Dispose();
								}
								goto Block_11;
							case 31:
							{
								int num3;
								if (num3 == 0)
								{
									num2 = 5;
									continue;
								}
								goto IL_0A57;
							}
							case 32:
								if (list5.Count > 0)
								{
									num2 = 24;
									continue;
								}
								goto IL_0224;
							case 33:
								if (list.Count > 0)
								{
									num2 = 39;
									continue;
								}
								goto IL_03A2;
							case 34:
							{
								List<spr\u24C5>.Enumerator enumerator = list.GetEnumerator();
								num2 = 6;
								continue;
							}
							case 35:
								try
								{
									num2 = 4;
									for (;;)
									{
										switch (num2)
										{
										case 0:
										{
											if (!enumerator9.MoveNext())
											{
												num2 = 6;
												continue;
											}
											spr\u24C5 spr_u24C8 = enumerator9.Current;
											FontStyle fontStyle3 = spr_u24C8.ᜉ();
											num2 = 1;
											continue;
										}
										case 1:
										{
											FontStyle fontStyle2;
											FontStyle fontStyle3;
											if (fontStyle3 == fontStyle2)
											{
												num2 = 5;
												continue;
											}
											break;
										}
										case 2:
											goto IL_0B38;
										case 5:
										{
											spr\u24C5 spr_u24C8;
											list6.Add(spr_u24C8);
											num2 = 3;
											continue;
										}
										case 6:
											num2 = 2;
											continue;
										}
										IL_0AE3:
										num2 = 0;
										continue;
										goto IL_0AE3;
									}
									IL_0B38:
									goto IL_03A2;
								}
								finally
								{
									((IDisposable)enumerator9).Dispose();
								}
								goto IL_0B4B;
							case 36:
							{
								List<spr\u24C5>.Enumerator enumerator5 = list.GetEnumerator();
								num2 = 16;
								continue;
							}
							case 37:
								try
								{
									num2 = 0;
									for (;;)
									{
										spr\u24C5 spr_u24C9;
										switch (num2)
										{
										case 1:
											num2 = 2;
											continue;
										case 2:
											if (spr_u24C9.ᜇ().Count > 0)
											{
												num2 = 6;
												continue;
											}
											goto IL_070C;
										case 3:
											goto IL_0718;
										case 4:
											goto IL_070C;
										case 5:
											goto IL_070C;
										case 6:
											goto IL_06AF;
										case 7:
											if (spr_u24C9.ᜈ().Count <= 0)
											{
												num2 = 1;
												continue;
											}
											goto IL_06AF;
										case 8:
										{
											List<spr\u24C5>.Enumerator enumerator6;
											if (!enumerator6.MoveNext())
											{
												num2 = 4;
												continue;
											}
											spr_u24C9 = enumerator6.Current;
											num2 = 7;
											continue;
										}
										}
										num2 = 8;
										continue;
										IL_06AF:
										spr\u24C5 spr_u24C4 = spr_u24C9;
										num2 = 5;
										continue;
										IL_070C:
										num2 = 3;
									}
									IL_0718:
									goto IL_0A13;
								}
								finally
								{
									List<spr\u24C5>.Enumerator enumerator6;
									((IDisposable)enumerator6).Dispose();
								}
								goto IL_072B;
							case 38:
							{
								List<spr\u24C5> list3;
								try
								{
									num2 = 4;
									for (;;)
									{
										switch (num2)
										{
										case 1:
											num2 = 3;
											continue;
										case 2:
										{
											List<spr\u1C3E>.Enumerator enumerator2;
											if (!enumerator2.MoveNext())
											{
												num2 = 1;
												continue;
											}
											spr\u1C3E spr_u1C3E = enumerator2.Current;
											list3.Add(new spr\u24C5(spr_u1C3E));
											num2 = 0;
											continue;
										}
										case 3:
											goto IL_018E;
										}
										IL_0146:
										num2 = 2;
										continue;
										goto IL_0146;
									}
									IL_018E:
									goto IL_075C;
								}
								finally
								{
									List<spr\u1C3E>.Enumerator enumerator2;
									((IDisposable)enumerator2).Dispose();
								}
								goto Block_5;
								IL_075C:
								spr\u24C5 spr_u24C;
								string text6 = spr_u24C.ᜄ();
								string text3 = this.ᜁ(spr_u24C.ᜆ(), PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num));
								FontStyle fontStyle2 = spr_u24C.ᜉ();
								list = new List<spr\u24C5>();
								List<spr\u24C5>.Enumerator enumerator8 = list3.GetEnumerator();
								num2 = 30;
								continue;
							}
							case 39:
								goto IL_0883;
							}
							break;
							IL_0224:
							num2 = 3;
							continue;
							Block_5:
							try
							{
								IL_01A1:
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 2:
									{
										List<spr\u24C5>.Enumerator enumerator4;
										if (!enumerator4.MoveNext())
										{
											num2 = 4;
											continue;
										}
										spr\u24C5 spr_u24C10 = enumerator4.Current;
										List<spr\u1C3E> list4;
										list4.Add(spr_u24C10.ᜆ());
										num2 = 0;
										continue;
									}
									case 3:
										goto IL_0211;
									case 4:
										num2 = 3;
										continue;
									}
									IL_01C9:
									num2 = 2;
									continue;
									goto IL_01C9;
								}
								IL_0211:
								goto IL_089D;
							}
							finally
							{
								List<spr\u24C5>.Enumerator enumerator4;
								((IDisposable)enumerator4).Dispose();
							}
							goto IL_0224;
							IL_089D:
							num2 = 11;
							continue;
							IL_036F:
							List<spr\u24C5>.Enumerator enumerator10 = list.GetEnumerator();
							num2 = 20;
							continue;
							IL_03A2:
							list2 = new List<spr\u24C5>();
							num2 = 2;
							continue;
							IL_0610:
							num2 = 22;
							continue;
							Block_11:
							try
							{
								IL_0539:
								num2 = 7;
								for (;;)
								{
									spr\u24C5 spr_u24C11;
									switch (num2)
									{
									case 0:
										goto IL_05FD;
									case 1:
										num2 = 2;
										continue;
									case 2:
										if (spr_u24C11.ᜇ().Count > 0)
										{
											num2 = 4;
											continue;
										}
										goto IL_05F1;
									case 3:
										goto IL_05F1;
									case 4:
										goto IL_0594;
									case 5:
										if (spr_u24C11.ᜈ().Count <= 0)
										{
											num2 = 1;
											continue;
										}
										goto IL_0594;
									case 6:
										if (!enumerator10.MoveNext())
										{
											num2 = 8;
											continue;
										}
										spr_u24C11 = enumerator10.Current;
										num2 = 5;
										continue;
									case 8:
										goto IL_05F1;
									}
									num2 = 6;
									continue;
									IL_0594:
									spr\u24C5 spr_u24C4 = spr_u24C11;
									num2 = 3;
									continue;
									IL_05F1:
									num2 = 0;
								}
								IL_05FD:
								goto IL_0A13;
							}
							finally
							{
								((IDisposable)enumerator10).Dispose();
							}
							goto IL_0610;
							IL_072B:
							list6 = new List<spr\u24C5>();
							num2 = 33;
							continue;
							IL_0883:
							enumerator9 = list.GetEnumerator();
							num2 = 35;
							continue;
							IL_08CC:
							num2 = 32;
							continue;
							IL_09F9:
							enumerator7 = list6.GetEnumerator();
							num2 = 26;
							continue;
							IL_0A13:
							num2 = 18;
							continue;
							IL_0A57:
							num2 = 8;
							continue;
							IL_0B4B:
							list5 = new List<spr\u24C5>();
							num2 = 1;
							continue;
							IL_0C92:
							num2 = 23;
							continue;
							IL_0CBC:
							text5 = text;
							num2 = 10;
						}
					}
					IL_0A9A:
					IL_0CCB:
					break;
				}
			}
			catch
			{
				text5 = null;
			}
			if (true)
			{
			}
			return text5;
		}

		// Token: 0x06006985 RID: 27013 RVA: 0x0055674C File Offset: 0x0055574C
		private void ᜀ(string[] A_0)
		{
			int num = 2;
			if (true)
			{
			}
			int num2;
			for (;;)
			{
				num2 = 0;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00C1;
					case 1:
						if (num2 >= A_0.Length)
						{
							num3 = 2;
							continue;
						}
						goto IL_0093;
					case 2:
						return;
					case 3:
						goto IL_00C3;
					case 4:
						goto IL_00C3;
					case 5:
						if (A_0[num2].Contains(PdfNamedAction.b("꽿", num)))
						{
							num3 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0093;
						default:
							if (false)
							{
							}
							num2++;
							num3 = 3;
							continue;
						}
						break;
					}
					break;
					IL_0093:
					num3 = 5;
					continue;
					IL_00C3:
					num3 = 1;
				}
			}
			IL_00C1:
			this.\u1714 = A_0[num2].Replace(PdfNamedAction.b("꽿", num), "");
		}

		// Token: 0x06006986 RID: 27014 RVA: 0x0055683C File Offset: 0x0055583C
		private string ᜂ(string A_0)
		{
			int num = 18;
			for (;;)
			{
				int num2 = -1;
				int num3 = 9;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 >= 0)
						{
							num3 = 14;
							continue;
						}
						goto IL_015D;
					case 1:
						goto IL_015D;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F5;
						default:
							if (false)
							{
							}
							if (num2 < 0)
							{
								num3 = 12;
								continue;
							}
							goto IL_00FB;
						}
						break;
					case 3:
						A_0 = A_0.Remove(num2, 1);
						num2 = -1;
						num3 = 10;
						continue;
					case 4:
						num3 = 5;
						continue;
					case 5:
					{
						string text;
						if (!(text == PdfNamedAction.b("뢏", num)))
						{
							num3 = 16;
							continue;
						}
						goto IL_0146;
					}
					case 6:
						if (num2 >= 0)
						{
							num3 = 3;
							continue;
						}
						goto IL_015D;
					case 7:
						if (A_0.Length > num2 + 1)
						{
							num3 = 8;
							continue;
						}
						num3 = 6;
						continue;
					case 8:
					{
						string text = A_0[num2 + 1].ToString();
						num3 = 0;
						continue;
					}
					case 9:
						goto IL_00FB;
					case 10:
						goto IL_015D;
					case 11:
					{
						string text;
						if (!(text == PdfNamedAction.b("첏", num)))
						{
							goto IL_01F5;
						}
						goto IL_0146;
					}
					case 12:
						return A_0;
					case 13:
					{
						string text;
						if (text == PdfNamedAction.b("릏", num))
						{
							num3 = 15;
							continue;
						}
						goto IL_015D;
					}
					case 14:
						num3 = 11;
						continue;
					case 15:
						goto IL_0146;
					case 16:
						if (true)
						{
						}
						num3 = 13;
						continue;
					}
					break;
					IL_00FB:
					num2 = A_0.IndexOf(PdfNamedAction.b("첏", num), num2 + 1);
					num3 = 7;
					continue;
					IL_0146:
					A_0 = A_0.Remove(num2, 1);
					num3 = 1;
					continue;
					IL_015D:
					num3 = 2;
					continue;
					IL_01F5:
					num3 = 4;
				}
			}
			return A_0;
		}

		// Token: 0x06006987 RID: 27015 RVA: 0x00556A4C File Offset: 0x00555A4C
		internal Dictionary<spr\u2017, spr\u23E2> ᜃ(spr\u1C3E A_0)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				List<spr\u23E2> list;
				List<spr\u2017> list2;
				Dictionary<spr\u2017, spr\u23E2> dictionary2;
				Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u1C3E spr_u1C3E = A_0.ᜈ(PdfNamedAction.b("쪋\ue18dﺏ\ue691", num)) as spr\u1C3E;
						list = new List<spr\u23E2>();
						list2 = new List<spr\u2017>();
						Dictionary<spr\u2017, spr\u23E2> dictionary = spr_u1C3E.\u1714();
						dictionary2 = new Dictionary<spr\u2017, spr\u23E2>();
						enumerator = dictionary.GetEnumerator();
						num2 = 3;
						continue;
					}
					case 1:
						if (A_0.ᜈ(PdfNamedAction.b("쪋\ue18dﺏ\ue691", num)) is spr\u1C3E)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						goto IL_01E9;
					case 3:
						goto IL_00A8;
					case 4:
						num2 = 1;
						continue;
					case 5:
						num2 = 6;
						continue;
					case 6:
						if (A_0.ᜆ(PdfNamedAction.b("쪋\ue18dﺏ\ue691", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_01E9;
					}
					if (A_0 == null)
					{
						goto IL_01E9;
					}
					num2 = 5;
				}
				IL_00A8:
				try
				{
					num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_01D6;
						case 1:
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
								if (!enumerator.MoveNext())
								{
									num2 = 3;
									continue;
								}
								KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
								list2.Add(keyValuePair.Key);
								list.Add(keyValuePair.Value);
								dictionary2.Add(keyValuePair.Key, keyValuePair.Value);
								num2 = 4;
								continue;
							}
							}
							break;
						case 3:
							num2 = 0;
							continue;
						}
						IL_014B:
						num2 = 1;
						continue;
						goto IL_014B;
					}
					IL_01D6:
					return dictionary2;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				IL_01E9:
				return null;
			}
			}
		}

		// Token: 0x06006988 RID: 27016 RVA: 0x00556C54 File Offset: 0x00555C54
		internal void ᜍ()
		{
			int num = 17;
			switch (0)
			{
			default:
				for (;;)
				{
					this.Dictionary;
					int num2 = 1;
					for (;;)
					{
						spr\u1C3E spr_u1C3E;
						spr\u1C3E spr_u1C3E3;
						spr\u23E2 spr_u23E;
						spr\u1C3E spr_u1C3E4;
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator3;
						spr\u1736 spr_u3;
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator7;
						switch (num2)
						{
						case 0:
						{
							spr\u1C3E spr_u1C3E2;
							spr_u1C3E = spr_u1C3E2.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) as spr\u1C3E;
							num2 = 16;
							continue;
						}
						case 1:
							if (true)
							{
							}
							if (this.Dictionary.ᜆ(PdfNamedAction.b("\udd8e\uf490\ue092杖\ue296\ueb98\uf89a\uf89c\uec9e", num)))
							{
								num2 = 12;
								continue;
							}
							return;
						case 2:
							goto IL_077C;
						case 3:
							num2 = 35;
							continue;
						case 4:
							goto IL_0460;
						case 5:
							goto IL_0A86;
						case 6:
							if (spr_u1C3E3 != null)
							{
								num2 = 5;
								continue;
							}
							return;
						case 7:
							try
							{
								spr\u1C3E spr_u1C3E2;
								spr\u25C9 spr_u25C = new spr\u25C9(spr\u202B.ᜂ(spr_u1C3E2.ᜈ(PdfNamedAction.b("힎\ude90\uf192ﾔ\uf296滛\uef9a", num)) as spr\u1C3E) as spr\u1C3E);
								spr_u23E = this.ᜀ(spr_u25C);
								goto IL_09A7;
							}
							catch
							{
								goto IL_0652;
							}
							goto IL_05CA;
						case 8:
						{
							if (spr_u1C3E4.ᜆ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)))
							{
								num2 = 47;
								continue;
							}
							spr\u1C3E spr_u1C3E2 = null;
							spr\u25C9 spr_u25C = this.GetResources();
							spr_u23E = this.ᜀ(spr_u25C);
							num2 = 27;
							continue;
						}
						case 9:
							goto IL_0652;
						case 10:
							goto IL_096F;
						case 11:
							num2 = 17;
							continue;
						case 12:
							goto IL_02FA;
						case 13:
						{
							spr\u1C3E spr_u1C3E6;
							spr\u1C3E spr_u1C3E5 = spr_u1C3E6.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) as spr\u1C3E;
							num2 = 50;
							continue;
						}
						case 14:
							if (spr_u1C3E != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_015C;
						case 15:
							if (spr_u23E != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0652;
						case 16:
							goto IL_0652;
						case 17:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)))
							{
								num2 = 0;
								continue;
							}
							num2 = 15;
							continue;
						}
						case 18:
							try
							{
								num2 = 12;
								for (;;)
								{
									spr\u1C3E spr_u1C3E7;
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
									spr\u1C3E spr_u1C3E8;
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
									switch (num2)
									{
									case 0:
										if (spr_u1C3E7 == null)
										{
											num2 = 11;
											continue;
										}
										goto IL_0BD2;
									case 1:
										try
										{
											num2 = 4;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													num2 = 2;
													continue;
												case 2:
													goto IL_0D03;
												case 3:
												{
													if (!enumerator.MoveNext())
													{
														num2 = 0;
														continue;
													}
													KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
													this.ᜍ.Add(keyValuePair.Key);
													this.ᜎ.Add(keyValuePair.Value);
													num2 = 1;
													continue;
												}
												}
												IL_0CDD:
												num2 = 3;
												continue;
												goto IL_0CDD;
											}
											IL_0D03:
											break;
										}
										finally
										{
											((IDisposable)enumerator).Dispose();
										}
										goto IL_0D16;
									case 2:
										this.ᜍ = new List<spr\u2017>();
										this.ᜎ = new List<spr\u23E2>();
										spr_u1C3E7 = spr_u1C3E8.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) as spr\u1C3E;
										num2 = 0;
										continue;
									case 3:
										goto IL_0DAC;
									case 4:
										if (!enumerator2.MoveNext())
										{
											num2 = 8;
											continue;
										}
										keyValuePair2 = enumerator2.Current;
										num2 = 15;
										continue;
									case 5:
										num2 = 13;
										continue;
									case 6:
										if (spr_u1C3E8 != null)
										{
											num2 = 5;
											continue;
										}
										break;
									case 7:
										goto IL_0D16;
									case 8:
										num2 = 3;
										continue;
									case 9:
										spr_u1C3E8 = spr_u1C3E8.ᜈ(PdfNamedAction.b("\udd8e\uf490\ue092杖\ue296\ueb98\uf89a\uf89c\uec9e", num)) as spr\u1C3E;
										num2 = 6;
										continue;
									case 10:
										goto IL_0BD2;
									case 11:
									{
										spr\u1736 spr_u = spr_u1C3E8.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) as spr\u1736;
										num2 = 17;
										continue;
									}
									case 13:
										if (spr_u1C3E8.ᜆ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)))
										{
											num2 = 2;
											continue;
										}
										break;
									case 14:
										if (spr_u1C3E8.ᜆ(PdfNamedAction.b("\udd8e\uf490\ue092杖\ue296\ueb98\uf89a\uf89c\uec9e", num)))
										{
											num2 = 9;
											continue;
										}
										break;
									case 15:
										if (keyValuePair2.Value is spr\u1736)
										{
											num2 = 7;
											continue;
										}
										break;
									case 16:
									{
										spr\u1736 spr_u;
										spr_u1C3E7 = spr_u.ᜅ() as spr\u1C3E;
										num2 = 10;
										continue;
									}
									case 17:
									{
										spr\u1736 spr_u;
										if (spr\u1736.ᜀ(spr_u, null))
										{
											num2 = 16;
											continue;
										}
										goto IL_0BD2;
									}
									}
									goto IL_0B00;
									IL_0BD2:
									Dictionary<spr\u2017, spr\u23E2> dictionary = spr_u1C3E7.\u1714();
									enumerator = dictionary.GetEnumerator();
									num2 = 1;
									continue;
									IL_0BF5:
									num2 = 4;
									continue;
									IL_0B00:
									goto IL_0BF5;
									IL_0D16:
									spr\u1736 spr_u2 = keyValuePair2.Value as spr\u1736;
									spr_u1C3E8 = spr_u2.ᜅ() as spr\u1C3E;
									num2 = 14;
								}
								IL_0DAC:
								return;
							}
							finally
							{
								((IDisposable)enumerator2).Dispose();
							}
							goto IL_0DBF;
						case 19:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2 != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0652;
						}
						case 20:
							try
							{
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0769;
									case 1:
									{
										if (!enumerator3.MoveNext())
										{
											num2 = 3;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair3 = enumerator3.Current;
										this.ᜍ.Add(keyValuePair3.Key);
										this.ᜎ.Add(keyValuePair3.Value);
										num2 = 2;
										continue;
									}
									case 3:
										num2 = 0;
										continue;
									}
									IL_070B:
									num2 = 1;
									continue;
									goto IL_070B;
								}
								IL_0769:
								goto IL_015C;
							}
							finally
							{
								((IDisposable)enumerator3).Dispose();
							}
							goto IL_077C;
						case 21:
						{
							spr\u1C3E spr_u1C3E6;
							if (spr_u1C3E6.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) is spr\u1C3E)
							{
								num2 = 13;
								continue;
							}
							num2 = 29;
							continue;
						}
						case 22:
							spr_u1C3E = null;
							num2 = 8;
							continue;
						case 23:
						{
							spr\u1C3E spr_u1C3E6 = spr_u3.ᜅ() as spr\u1C3E;
							num2 = 21;
							continue;
						}
						case 24:
							if (spr_u1C3E4.ᜆ(PdfNamedAction.b("힎\ude90\uf192ﾔ\uf296滛\uef9a", num)))
							{
								num2 = 26;
								continue;
							}
							return;
						case 25:
							goto IL_0DBF;
						case 26:
							spr_u1C3E3 = spr_u1C3E4.ᜈ(PdfNamedAction.b("힎\ude90\uf192ﾔ\uf296滛\uef9a", num)) as spr\u1C3E;
							num2 = 6;
							continue;
						case 27:
							goto IL_09A7;
						case 28:
						{
							this.ᜍ = new List<spr\u2017>();
							this.ᜎ = new List<spr\u23E2>();
							spr\u1C3E spr_u1C3E5;
							Dictionary<spr\u2017, spr\u23E2> dictionary2 = spr_u1C3E5.\u1714();
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator4 = dictionary2.GetEnumerator();
							num2 = 33;
							continue;
						}
						case 29:
						{
							spr\u1C3E spr_u1C3E6;
							if (spr_u1C3E6.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) is spr\u1736)
							{
								num2 = 43;
								continue;
							}
							return;
						}
						case 30:
							if (spr_u1C3E4 == null)
							{
								num2 = 25;
								continue;
							}
							return;
						case 31:
							if (spr_u3.ᜅ() is spr\u1C3E)
							{
								num2 = 23;
								continue;
							}
							return;
						case 32:
							if (spr_u1C3E4.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) is spr\u1736)
							{
								num2 = 2;
								continue;
							}
							goto IL_015C;
						case 33:
							try
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 2:
										goto IL_0A73;
									case 3:
									{
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator4;
										if (!enumerator4.MoveNext())
										{
											num2 = 4;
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
											KeyValuePair<spr\u2017, spr\u23E2> keyValuePair4 = enumerator4.Current;
											this.ᜍ.Add(keyValuePair4.Key);
											this.ᜎ.Add(keyValuePair4.Value);
											break;
										}
										}
										num2 = 0;
										continue;
									}
									case 4:
										num2 = 2;
										continue;
									}
									IL_09F3:
									num2 = 3;
									continue;
									goto IL_09F3;
								}
								IL_0A73:
								return;
							}
							finally
							{
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator4;
								((IDisposable)enumerator4).Dispose();
							}
							goto IL_0A86;
						case 34:
							if (spr\u1736.ᜀ(spr_u3, null))
							{
								num2 = 49;
								continue;
							}
							return;
						case 35:
							if (spr_u23E is spr\u1C3E)
							{
								num2 = 4;
								continue;
							}
							goto IL_05CA;
						case 36:
						{
							this.ᜍ = new List<spr\u2017>();
							this.ᜎ = new List<spr\u23E2>();
							spr\u1C3E spr_u1C3E9;
							Dictionary<spr\u2017, spr\u23E2> dictionary3 = spr_u1C3E9.\u1714();
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator5 = dictionary3.GetEnumerator();
							num2 = 45;
							continue;
						}
						case 37:
							if (spr_u1C3E4 != null)
							{
								num2 = 22;
								continue;
							}
							num2 = 30;
							continue;
						case 38:
						{
							spr\u1C3E spr_u1C3E9;
							if (spr_u1C3E9 != null)
							{
								num2 = 36;
								continue;
							}
							return;
						}
						case 39:
							num2 = 24;
							continue;
						case 40:
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										num2 = 4;
										continue;
									case 3:
									{
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator6;
										if (!enumerator6.MoveNext())
										{
											num2 = 1;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair5 = enumerator6.Current;
										this.ᜍ.Add(keyValuePair5.Key);
										this.ᜎ.Add(keyValuePair5.Value);
										num2 = 0;
										continue;
									}
									case 4:
										goto IL_02E7;
									}
									IL_02C1:
									num2 = 3;
									continue;
									goto IL_02C1;
								}
								IL_02E7:
								goto IL_015C;
							}
							finally
							{
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator6;
								((IDisposable)enumerator6).Dispose();
							}
							goto IL_02FA;
						case 41:
						{
							this.ᜍ = new List<spr\u2017>();
							this.ᜎ = new List<spr\u23E2>();
							Dictionary<spr\u2017, spr\u23E2> dictionary4 = spr_u1C3E.\u1714();
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator6 = dictionary4.GetEnumerator();
							num2 = 40;
							continue;
						}
						case 42:
							if (spr_u23E != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_05CA;
						case 43:
						{
							spr\u1C3E spr_u1C3E6;
							spr\u1C3E spr_u1C3E9 = (spr_u1C3E6.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) as spr\u1736).ᜅ() as spr\u1C3E;
							num2 = 38;
							continue;
						}
						case 44:
							if (spr_u1C3E == null)
							{
								num2 = 39;
								continue;
							}
							return;
						case 45:
							try
							{
								num2 = 3;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 2;
										continue;
									case 1:
									{
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator5;
										if (!enumerator5.MoveNext())
										{
											num2 = 0;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair6 = enumerator5.Current;
										this.ᜍ.Add(keyValuePair6.Key);
										this.ᜎ.Add(keyValuePair6.Value);
										num2 = 4;
										continue;
									}
									case 2:
										goto IL_095C;
									}
									IL_08FE:
									num2 = 1;
									continue;
									goto IL_08FE;
								}
								IL_095C:
								return;
							}
							finally
							{
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator5;
								((IDisposable)enumerator5).Dispose();
							}
							goto IL_096F;
						case 46:
							if (spr_u1C3E != null)
							{
								num2 = 41;
								continue;
							}
							num2 = 32;
							continue;
						case 47:
							spr_u1C3E = spr_u1C3E4.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) as spr\u1C3E;
							num2 = 9;
							continue;
						case 48:
							try
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
									{
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair7;
										sprᩏ sprᩏ = ((spr\u1736)keyValuePair7.Value).ᜅ() as sprᩏ;
										spr\u1C3E spr_u1C3E10 = sprᩏ;
										num2 = 4;
										continue;
									}
									case 2:
									{
										if (!enumerator7.MoveNext())
										{
											num2 = 3;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair7 = enumerator7.Current;
										num2 = 5;
										continue;
									}
									case 3:
										num2 = 7;
										continue;
									case 4:
									{
										spr\u1C3E spr_u1C3E10;
										if (spr_u1C3E10.ᜆ(PdfNamedAction.b("\udd8e\uf490\ue092杖\ue296\ueb98\uf89a\uf89c\uec9e", num)))
										{
											num2 = 6;
											continue;
										}
										break;
									}
									case 5:
									{
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair7;
										if (keyValuePair7.Value is spr\u1736)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									case 6:
									{
										spr\u1C3E spr_u1C3E10;
										spr\u1C3E spr_u1C3E2 = spr_u1C3E10.ᜈ(PdfNamedAction.b("\udd8e\uf490\ue092杖\ue296\ueb98\uf89a\uf89c\uec9e", num)) as spr\u1C3E;
										num2 = 8;
										continue;
									}
									case 7:
										goto IL_044D;
									}
									IL_039A:
									num2 = 2;
									continue;
									goto IL_039A;
								}
								IL_044D:
								goto IL_05CA;
							}
							finally
							{
								((IDisposable)enumerator7).Dispose();
							}
							goto IL_0460;
						case 49:
							num2 = 31;
							continue;
						case 50:
						{
							spr\u1C3E spr_u1C3E5;
							if (spr_u1C3E5 != null)
							{
								num2 = 28;
								continue;
							}
							return;
						}
						}
						break;
						IL_015C:
						num2 = 44;
						continue;
						IL_02FA:
						spr_u1C3E4 = this.Dictionary.ᜈ(PdfNamedAction.b("\udd8e\uf490\ue092杖\ue296\ueb98\uf89a\uf89c\uec9e", num)) as spr\u1C3E;
						num2 = 37;
						continue;
						IL_0460:
						Dictionary<spr\u2017, spr\u23E2> dictionary5 = ((spr\u1C3E)spr_u23E).\u1714();
						enumerator7 = dictionary5.GetEnumerator();
						num2 = 48;
						continue;
						IL_05CA:
						num2 = 19;
						continue;
						IL_0652:
						num2 = 46;
						continue;
						IL_077C:
						spr_u1C3E = (spr_u1C3E4.ᜈ(PdfNamedAction.b("즎ﺐﶒ\ue194", num)) as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 14;
						continue;
						IL_096F:
						this.ᜍ = new List<spr\u2017>();
						this.ᜎ = new List<spr\u23E2>();
						Dictionary<spr\u2017, spr\u23E2> dictionary6 = spr_u1C3E.\u1714();
						enumerator3 = dictionary6.GetEnumerator();
						num2 = 20;
						continue;
						IL_09A7:
						num2 = 42;
						continue;
						IL_0A86:
						Dictionary<spr\u2017, spr\u23E2> dictionary7 = spr_u1C3E3.\u1714();
						enumerator2 = dictionary7.GetEnumerator();
						num2 = 18;
						continue;
						IL_0DBF:
						spr_u3 = this.Dictionary.ᜈ(PdfNamedAction.b("\udd8e\uf490\ue092杖\ue296\ueb98\uf89a\uf89c\uec9e", num)) as spr\u1736;
						num2 = 34;
					}
				}
				return;
			}
		}

		// Token: 0x06006989 RID: 27017 RVA: 0x00557B30 File Offset: 0x00556B30
		private spr\u23E2 ᜀ(spr\u25C9 A_0)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				spr\u23E2 spr_u23E = null;
				Dictionary<spr\u2017, spr\u23E2> dictionary = A_0.\u1714();
				using (Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = dictionary.GetEnumerator())
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
							if (keyValuePair.Key.ToString() == PdfNamedAction.b("兽\ud87f춁\ue683\uec85\ued87\ue989\uf88b", num))
							{
								num2 = 4;
								continue;
							}
							break;
						}
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 6;
								continue;
							}
							KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
							num2 = 0;
							continue;
						}
						case 3:
							goto IL_00FE;
						case 4:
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
								if (true)
								{
								}
								KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
								spr_u23E = spr\u202B.ᜂ(keyValuePair.Value);
								num2 = 5;
								continue;
							}
							}
							break;
						case 6:
							num2 = 3;
							continue;
						}
						IL_0096:
						num2 = 2;
						continue;
						goto IL_0096;
					}
					IL_00FE:;
				}
				return spr_u23E;
			}
			}
		}

		// Token: 0x0600698A RID: 27018 RVA: 0x00557C68 File Offset: 0x00556C68
		private float ᜁ(string A_0)
		{
			switch (0)
			{
			default:
			{
				float num;
				for (;;)
				{
					MemoryStream memoryStream = new MemoryStream();
					this.PageLayers.ᜀ(memoryStream);
					num = 12f;
					string text = sprᡧ.ᜂ(memoryStream.ToArray());
					spr\u1D58 spr_u1D = new spr\u1D58(text);
					int num2 = 0;
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							if (text.Contains(A_0))
							{
								goto IL_0081;
							}
							return num;
						case 1:
						{
							string[] array;
							if (array.Length == 3)
							{
								num2 = 4;
								continue;
							}
							num = 12f;
							num2 = 5;
							continue;
						}
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0081;
							default:
							{
								if (false)
								{
								}
								int num3 = text.IndexOf(A_0);
								spr_u1D.ᜁ(num3);
								string text2 = spr_u1D.ᜇ();
								string[] array = text2.Split(new char[] { ' ' });
								num2 = 1;
								continue;
							}
							}
							break;
						case 3:
							return num;
						case 4:
						{
							string[] array;
							num = float.Parse(array[1]);
							num2 = 3;
							continue;
						}
						case 5:
							return num;
						}
						break;
						IL_0081:
						num2 = 2;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x0600698B RID: 27019 RVA: 0x00557DA8 File Offset: 0x00556DA8
		internal PdfFontBase[] ᜏ()
		{
			int num = 9;
			List<PdfFontBase> list;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
					for (;;)
					{
						list = new List<PdfFontBase>();
						this.ᜍ();
						int num2 = 2;
						for (;;)
						{
							List<spr\u23E2>.Enumerator enumerator;
							switch (num2)
							{
							case 0:
								try
								{
									num2 = 14;
									for (;;)
									{
										string text;
										string text2;
										int num3;
										FontStyle fontStyle;
										float num4;
										sprᦂ sprᦂ;
										int num5;
										FontFamily[] array;
										PdfFontBase pdfFontBase;
										FontFamily[] array2;
										FontStyle fontStyle3;
										bool flag;
										sprᦂ sprᦂ3;
										switch (num2)
										{
										case 0:
											if (text.Contains(PdfNamedAction.b("캆ﶈ\uea8a\ue18c\ue68e\uf290", num)))
											{
												num2 = 51;
												continue;
											}
											goto IL_01CD;
										case 1:
											if (text2.Contains(PdfNamedAction.b("힆\uda88욊\ud98c", num)))
											{
												num2 = 47;
												continue;
											}
											num2 = 16;
											continue;
										case 2:
										{
											spr\u1C3E spr_u1C3E;
											if (spr_u1C3E.ᜆ(PdfNamedAction.b("펆\ue688\ude8a\ue38c\ue68e\uf290ﲒ\uf194\uf296", num)))
											{
												num2 = 10;
												continue;
											}
											goto IL_0A51;
										}
										case 3:
											goto IL_0A51;
										case 4:
										{
											string text3;
											if (text2.Contains(text3))
											{
												num2 = 15;
												continue;
											}
											num3++;
											num2 = 33;
											continue;
										}
										case 5:
											if (text.Contains(PdfNamedAction.b("힆\uda88", num)))
											{
												num2 = 49;
												continue;
											}
											goto IL_04D3;
										case 6:
											goto IL_0A75;
										case 7:
											fontStyle = FontStyle.Bold;
											num2 = 58;
											continue;
										case 8:
											goto IL_0D0C;
										case 9:
											goto IL_0ACB;
										case 10:
										{
											spr\u1C3E spr_u1C3E;
											spr\u2077 spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("쎆\uec88\uf88a\uee8c\uea8eﾐ\uf792\uf494練\ued98\udd9a\uf29c\uf19e햠킢", num)) as spr\u2077;
											spr\u1C3E spr_u1C3E2 = (spr_u.ᜂ(0) as spr\u1736).ᜅ() as spr\u1C3E;
											spr\u1736 spr_u2 = spr_u1C3E2.ᜈ(PdfNamedAction.b("솆\ue688\ue58a歷쮎\uf490\ue092\uf694\ue596\uf098\ueb9a\ue99c\uf09e펠", num)) as spr\u1736;
											spr\u1C3E spr_u1C3E3 = spr_u2.ᜅ() as spr\u1C3E;
											spr\u2017 spr_u3 = spr_u1C3E3.ᜈ(PdfNamedAction.b("솆\ue688\ue58a歷솎\uf090ﺒ\uf094", num)) as spr\u2017;
											sprᦂ = this.ᜀ(spr_u1C3E2, num4, spr_u3);
											text = spr_u3.ᜅ().Substring(spr_u3.ᜅ().IndexOf('+') + 1);
											fontStyle = FontStyle.Regular;
											num2 = 35;
											continue;
										}
										case 11:
											goto IL_0485;
										case 12:
										{
											string text4;
											if (text.Contains(text4))
											{
												num2 = 31;
												continue;
											}
											num5++;
											num2 = 36;
											continue;
										}
										case 13:
											num2 = 8;
											continue;
										case 15:
										{
											FontFamily fontFamily;
											text2 = fontFamily.Name;
											num2 = 38;
											continue;
										}
										case 16:
											if (text2.Contains(PdfNamedAction.b("얆\ue688\ue78a\ue98c", num)))
											{
												num2 = 42;
												continue;
											}
											num2 = 41;
											continue;
										case 17:
											if (text2.Contains(PdfNamedAction.b("ꪆ", num)))
											{
												num2 = 19;
												continue;
											}
											goto IL_0A75;
										case 18:
										{
											spr\u1C3E spr_u1C3E;
											spr\u2017 spr_u4 = this.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("풆ﲈ\ue98a歷\uf68e\ue190\uf692", num))) as spr\u2017;
											num2 = 32;
											continue;
										}
										case 19:
											text2 = text2.Remove(text2.IndexOf(PdfNamedAction.b("ꪆ", num)));
											num2 = 6;
											continue;
										case 20:
										{
											if (num5 >= array.Length)
											{
												num2 = 53;
												continue;
											}
											FontFamily fontFamily2 = array[num5];
											string text4 = fontFamily2.Name.Replace(PdfNamedAction.b("Ꞇ", num), string.Empty);
											num2 = 12;
											continue;
										}
										case 21:
										{
											spr\u2017 spr_u4;
											if (spr_u4.ᜅ() == PdfNamedAction.b("펆ﮈﺊ\ue88c\udb8e\ue890\ue392\uf094", num))
											{
												num2 = 68;
												continue;
											}
											num2 = 52;
											continue;
										}
										case 22:
											goto IL_07DB;
										case 23:
											try
											{
												spr\u2017 spr_u5;
												PdfFontFamily fontFamily3 = this.GetFontFamily(spr_u5.ᜅ());
												PdfFontStyle fontStyle2 = this.GetFontStyle(spr_u5.ᜅ());
												pdfFontBase = new PdfFont(fontFamily3, num4, fontStyle2);
											}
											catch (ArgumentException)
											{
												spr\u1C3E spr_u1C3E;
												spr\u2017 spr_u5;
												sprᦂ sprᦂ2 = this.ᜀ(spr_u1C3E, num4, spr_u5);
												string text5 = spr_u5.ᜅ().Substring(spr_u5.ᜅ().IndexOf('+') + 1);
												PdfFontStyle pdfFontStyle = PdfFontStyle.Regular;
												if (text5.Contains(PdfNamedAction.b("힆\uda88욊\ud98c", num)))
												{
													text5 = text5.Remove(text5.IndexOf(PdfNamedAction.b("힆\uda88욊\ud98c", num)));
												}
												else if (text5.Contains(PdfNamedAction.b("얆\ue688\ue78a\ue98c", num)))
												{
													pdfFontStyle = PdfFontStyle.Bold;
												}
												else if (text5.Contains(PdfNamedAction.b("캆ﶈ\uea8a\ue18c\ue68e\uf290", num)))
												{
													pdfFontStyle = PdfFontStyle.Italic;
												}
												if (text5.Contains(PdfNamedAction.b("얆\ue688\ue78a\ue98c욎\ue590\uf292璉ﺖ滛", num)))
												{
													pdfFontStyle = PdfFontStyle.Bold | PdfFontStyle.Italic;
												}
												if (text5.Contains(PdfNamedAction.b("힆\uda88", num)))
												{
													text5 = text5.Remove(text5.IndexOf(PdfNamedAction.b("힆\uda88", num)));
												}
												if (text5.Contains(PdfNamedAction.b("ꪆ", num)))
												{
													text5 = text5.Remove(text5.IndexOf(PdfNamedAction.b("ꪆ", num)));
												}
												pdfFontBase = new PdfFont((PdfFont)PdfNewDocument.DefaultFont, num4, pdfFontStyle);
												spr\u254D spr_u254D = pdfFontBase.Metrics.ᜁ();
												pdfFontBase.Metrics = sprᦂ2;
												pdfFontBase.Metrics.ᜂ = text5;
												pdfFontBase.Metrics.ᜀ(spr_u254D);
											}
											goto IL_0A51;
										case 24:
											goto IL_0A51;
										case 25:
											goto IL_0BB9;
										case 26:
										{
											if (num3 >= array2.Length)
											{
												num2 = 71;
												continue;
											}
											FontFamily fontFamily = array2[num3];
											string text3 = fontFamily.Name.Replace(PdfNamedAction.b("Ꞇ", num), string.Empty);
											num2 = 4;
											continue;
										}
										case 27:
										{
											spr\u1C3E spr_u1C3E;
											if (spr_u1C3E.ᜆ(PdfNamedAction.b("펆\ue688\ude8a\ue38c\ue68e\uf290ﲒ\uf194\uf296", num)))
											{
												num2 = 50;
												continue;
											}
											goto IL_0B0F;
										}
										case 28:
										{
											if (!enumerator.MoveNext())
											{
												num2 = 13;
												continue;
											}
											spr\u1736 spr_u6 = (spr\u1736)enumerator.Current;
											spr\u1C3E spr_u1C3E = spr_u6.ᜅ() as spr\u1C3E;
											num4 = 12f;
											spr\u2017 spr_u5 = this.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("얆\ue888\uf88a\ue88c즎ﺐﶒ\ue194", num))) as spr\u2017;
											pdfFontBase = new PdfFont((PdfFont)PdfNewDocument.DefaultFont, num4);
											string text6 = this.ᜀ(spr_u5);
											num4 = this.ᜁ(text6);
											num2 = 61;
											continue;
										}
										case 29:
											text = text.Remove(text.IndexOf(PdfNamedAction.b("ꪆ", num)));
											num2 = 9;
											continue;
										case 30:
											goto IL_04D3;
										case 31:
										{
											FontFamily fontFamily2;
											text = fontFamily2.Name;
											num2 = 22;
											continue;
										}
										case 32:
										{
											spr\u2017 spr_u4;
											if (spr_u4.ᜅ() == PdfNamedAction.b("펆\uf088ﮊ\ue88c뺎", num))
											{
												num2 = 23;
												continue;
											}
											num2 = 21;
											continue;
										}
										case 33:
											goto IL_0524;
										case 34:
											goto IL_0524;
										case 35:
											if (text.Contains(PdfNamedAction.b("힆\uda88욊\ud98c", num)))
											{
												num2 = 56;
												continue;
											}
											num2 = 62;
											continue;
										case 36:
											goto IL_0204;
										case 37:
											if (text.Contains(PdfNamedAction.b("얆\ue688\ue78a\ue98c욎\ue590\uf292璉ﺖ滛", num)))
											{
												num2 = 66;
												continue;
											}
											goto IL_0BB9;
										case 38:
											goto IL_07A2;
										case 39:
											goto IL_030B;
										case 40:
											if (text.Contains(PdfNamedAction.b("ꪆ", num)))
											{
												num2 = 29;
												continue;
											}
											goto IL_0ACB;
										case 41:
											if (text2.Contains(PdfNamedAction.b("캆ﶈ\uea8a\ue18c\ue68e\uf290", num)))
											{
												num2 = 44;
												continue;
											}
											goto IL_030B;
										case 42:
											fontStyle3 = FontStyle.Bold;
											num2 = 55;
											continue;
										case 43:
											goto IL_01CD;
										case 44:
											fontStyle3 = FontStyle.Italic;
											num2 = 39;
											continue;
										case 45:
											fontStyle3 = FontStyle.Bold | FontStyle.Italic;
											num2 = 11;
											continue;
										case 46:
											if (text2.Contains(PdfNamedAction.b("힆\uda88", num)))
											{
												num2 = 64;
												continue;
											}
											goto IL_0560;
										case 47:
											text2 = text2.Remove(text2.IndexOf(PdfNamedAction.b("힆\uda88욊\ud98c", num)));
											num2 = 60;
											continue;
										case 48:
											goto IL_0204;
										case 49:
											text = text.Remove(text.IndexOf(PdfNamedAction.b("힆\uda88", num)));
											num2 = 30;
											continue;
										case 50:
											flag = true;
											num2 = 63;
											continue;
										case 51:
											fontStyle = FontStyle.Italic;
											num2 = 43;
											continue;
										case 52:
										{
											spr\u2017 spr_u4;
											if (spr_u4.ᜅ() == PdfNamedAction.b("펆\uf088ﮊ\ue88c뾎", num))
											{
												num2 = 67;
												continue;
											}
											goto IL_0A51;
										}
										case 53:
											goto IL_07DB;
										case 55:
											goto IL_030B;
										case 56:
											text = text.Remove(text.IndexOf(PdfNamedAction.b("힆\uda88욊\ud98c", num)));
											num2 = 57;
											continue;
										case 57:
											goto IL_01CD;
										case 58:
											goto IL_01CD;
										case 59:
										{
											spr\u2017 spr_u5;
											pdfFontBase.InternalFontName = spr_u5.ᜅ();
											list.Add(pdfFontBase);
											num2 = 54;
											continue;
										}
										case 60:
											goto IL_030B;
										case 61:
										{
											spr\u1C3E spr_u1C3E;
											if (spr_u1C3E.ᜆ(PdfNamedAction.b("풆ﲈ\ue98a歷\uf68e\ue190\uf692", num)))
											{
												num2 = 18;
												continue;
											}
											goto IL_0A51;
										}
										case 62:
											if (text.Contains(PdfNamedAction.b("얆\ue688\ue78a\ue98c", num)))
											{
												num2 = 7;
												continue;
											}
											num2 = 0;
											continue;
										case 63:
											goto IL_0B0F;
										case 64:
											text2 = text2.Remove(text2.IndexOf(PdfNamedAction.b("힆\uda88", num)));
											num2 = 70;
											continue;
										case 65:
											if (text2.Contains(PdfNamedAction.b("얆\ue688\ue78a\ue98c욎\ue590\uf292璉ﺖ滛", num)))
											{
												num2 = 45;
												continue;
											}
											goto IL_0485;
										case 66:
											fontStyle = FontStyle.Bold | FontStyle.Italic;
											num2 = 25;
											continue;
										case 67:
											num2 = 2;
											continue;
										case 68:
										{
											spr\u1C3E spr_u1C3E;
											spr\u2017 spr_u5;
											sprᦂ3 = this.ᜀ(spr_u1C3E, num4, spr_u5);
											text2 = spr_u5.ᜅ().Substring(spr_u5.ᜅ().IndexOf('+') + 1);
											fontStyle3 = FontStyle.Regular;
											num2 = 1;
											continue;
										}
										case 69:
											if (pdfFontBase != null)
											{
												num2 = 59;
												continue;
											}
											break;
										case 70:
											goto IL_0560;
										case 71:
											goto IL_07A2;
										}
										goto IL_0199;
										IL_01CD:
										num2 = 37;
										continue;
										IL_0204:
										num2 = 20;
										continue;
										IL_030B:
										num2 = 65;
										continue;
										IL_0485:
										num2 = 46;
										continue;
										IL_04D3:
										num2 = 40;
										continue;
										IL_0524:
										num2 = 26;
										continue;
										IL_0560:
										num2 = 17;
										continue;
										IL_07A2:
										flag = false;
										num2 = 27;
										continue;
										IL_07DB:
										pdfFontBase = new PdfTrueTypeFont(new Font(text, Math.Abs(num4), fontStyle), true);
										spr\u254D spr_u254D2 = pdfFontBase.Metrics.ᜁ();
										pdfFontBase.Metrics = sprᦂ;
										pdfFontBase.Metrics.ᜂ = text;
										pdfFontBase.Metrics.ᜀ(spr_u254D2);
										num2 = 3;
										continue;
										IL_0A51:
										num2 = 69;
										continue;
										IL_0A75:
										FontFamily[] families = FontFamily.Families;
										array2 = families;
										num3 = 0;
										num2 = 34;
										continue;
										IL_0ACB:
										FontFamily[] families2 = FontFamily.Families;
										array = families2;
										num5 = 0;
										num2 = 48;
										continue;
										IL_0B0F:
										pdfFontBase = new PdfTrueTypeFont(new Font(text2, num4, fontStyle3), flag);
										spr\u254D spr_u254D3 = pdfFontBase.Metrics.ᜁ();
										pdfFontBase.Metrics = sprᦂ3;
										pdfFontBase.Metrics.ᜂ = text2;
										pdfFontBase.Metrics.ᜀ(spr_u254D3);
										num2 = 24;
										continue;
										IL_0BB9:
										num2 = 5;
										continue;
										IL_0C01:
										num2 = 28;
										continue;
										IL_0199:
										goto IL_0C01;
									}
									IL_0D0C:
									goto IL_0D5E;
								}
								finally
								{
									((IDisposable)enumerator).Dispose();
								}
								goto IL_0D1C;
							case 1:
								goto IL_0D1C;
							case 2:
								if (this.ᜎ != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0D65;
							}
							break;
							IL_0D1C:
							enumerator = this.ᜎ.GetEnumerator();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num2 = 0;
								break;
							}
						}
					}
					break;
				}
			}
			IL_0D5E:
			return list.ToArray();
			IL_0D65:
			return list.ToArray();
		}

		// Token: 0x0600698C RID: 27020 RVA: 0x00558B54 File Offset: 0x00557B54
		internal sprᦂ ᜀ(spr\u1C3E A_0, float A_1, spr\u2017 A_2)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				sprᦂ sprᦂ;
				for (;;)
				{
					IL_0054:
					sprᦂ = new sprᦂ();
					for (;;)
					{
						IL_005A:
						int num2 = 5;
						for (;;)
						{
							spr\u2077 spr_u;
							int[] array;
							int num3;
							switch (num2)
							{
							case 0:
								spr_u = A_0.ᜈ(PdfNamedAction.b("풂\uec84\ue386ﶈ\ue38aﺌ", num)) as spr\u2077;
								num2 = 6;
								continue;
							case 1:
								goto IL_00A9;
							case 2:
								goto IL_00A9;
							case 3:
							{
								spr\u1C3E spr_u1C3E = (A_0.ᜈ(PdfNamedAction.b("얂\uea84\ue986ﶈ쾊\ue88cﲎ\uf290\ue192ﲔ\ue796\ued98\uf49a\uef9c", num)) as spr\u1736).ᜅ() as spr\u1C3E;
								sprᦂ.ᜀ = (float)(spr_u1C3E.ᜈ(PdfNamedAction.b("슂\uf684\ue486\uec88\ue58a歷", num)) as spr\u22BC).ᜀ();
								sprᦂ.ᜁ = (float)(spr_u1C3E.ᜈ(PdfNamedAction.b("잂\ue084\uf486\uea88\uee8a\ue38cﮎ", num)) as spr\u22BC).ᜀ();
								sprᦂ.ᜅ = A_1;
								sprᦂ.ᜆ = sprᦂ.ᜀ - sprᦂ.ᜁ;
								sprᦂ.ᜄ = A_2.ᜅ();
								spr_u = null;
								num2 = 7;
								continue;
							}
							case 4:
								goto IL_0247;
							case 5:
								if (!A_0.ᜆ(PdfNamedAction.b("얂\uea84\ue986ﶈ쾊\ue88cﲎ\uf290\ue192ﲔ\ue796\ued98\uf49a\uef9c", num)))
								{
									return sprᦂ;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_005A;
								default:
									if (false)
									{
									}
									num2 = 3;
									continue;
								}
								break;
							case 6:
								if (spr_u == null)
								{
									num2 = 9;
									continue;
								}
								goto IL_0247;
							case 7:
								if (A_0.ᜆ(PdfNamedAction.b("풂\uec84\ue386ﶈ\ue38aﺌ", num)))
								{
									num2 = 0;
									continue;
								}
								goto IL_0140;
							case 8:
								return sprᦂ;
							case 9:
							{
								spr\u1736 spr_u2 = A_0.ᜈ(PdfNamedAction.b("풂\uec84\ue386ﶈ\ue38aﺌ", num)) as spr\u1736;
								spr_u = spr_u2.ᜅ() as spr\u2077;
								num2 = 4;
								continue;
							}
							case 10:
								goto IL_0140;
							case 11:
								sprᦂ.ᜀ(new sprᠬ(array));
								num2 = 10;
								continue;
							case 12:
								if (num3 >= spr_u.ᜈ())
								{
									num2 = 11;
									continue;
								}
								array[num3] = (spr_u.ᜂ(num3) as spr\u22BC).ᜀ();
								num3++;
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							goto IL_0054;
							IL_00A9:
							num2 = 12;
							continue;
							IL_0140:
							sprᦂ.ᜂ = A_2.ᜅ();
							num2 = 8;
							continue;
							IL_0247:
							array = new int[spr_u.ᜈ()];
							num3 = 0;
							num2 = 2;
						}
					}
				}
				return sprᦂ;
			}
			}
		}

		// Token: 0x0600698D RID: 27021 RVA: 0x00558E08 File Offset: 0x00557E08
		protected PdfFontStyle GetFontStyle(string fontFamilyString)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				PdfFontStyle pdfFontStyle;
				for (;;)
				{
					int num2 = fontFamilyString.IndexOf(PdfNamedAction.b("卽", num));
					pdfFontStyle = PdfFontStyle.Regular;
					int num3 = 11;
					for (;;)
					{
						if (true)
						{
						}
						string text;
						string text2;
						switch (num3)
						{
						case 0:
							num3 = 1;
							continue;
						case 1:
							if (!(text == PdfNamedAction.b("㝽\uf47f\ue381\ue883\uef85\ueb87", num)))
							{
								num3 = 10;
								continue;
							}
							goto IL_00A8;
						case 2:
							if (!(text == PdfNamedAction.b("㱽\uef7f\uee81\ue083즅\uea87\ue689\ue58bﾍ\ue58f\uf791", num)))
							{
								num3 = 7;
								continue;
							}
							goto IL_01A7;
						case 3:
							return pdfFontStyle;
						case 4:
							num3 = 17;
							continue;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_017D;
							default:
								if (false)
								{
								}
								text2 = fontFamilyString.Substring(num2 + 1, fontFamilyString.Length - num2 - 1);
								num3 = 15;
								continue;
							}
							break;
						case 6:
							return pdfFontStyle;
						case 7:
							num3 = 8;
							continue;
						case 8:
							return pdfFontStyle;
						case 9:
							return pdfFontStyle;
						case 10:
							num3 = 16;
							continue;
						case 11:
							if (num2 >= 0)
							{
								num3 = 5;
								continue;
							}
							return pdfFontStyle;
						case 12:
							num3 = 2;
							continue;
						case 13:
							if (!(text == PdfNamedAction.b("㱽\uef7f\uee81\ue083", num)))
							{
								num3 = 4;
								continue;
							}
							pdfFontStyle = PdfFontStyle.Bold;
							num3 = 9;
							continue;
						case 14:
							num3 = 13;
							continue;
						case 15:
							goto IL_017D;
						case 16:
							if (!(text == PdfNamedAction.b("ㅽ\ue27f\uee81\ued83\uf785ﶇ\uef89", num)))
							{
								num3 = 14;
								continue;
							}
							goto IL_00A8;
						case 17:
							if (!(text == PdfNamedAction.b("㱽\uef7f\uee81\ue083쾅ﲇ\ueb89\ue08b\ue78d\uf38f", num)))
							{
								num3 = 12;
								continue;
							}
							goto IL_01A7;
						}
						break;
						IL_00A8:
						pdfFontStyle = PdfFontStyle.Italic;
						num3 = 3;
						continue;
						IL_017D:
						if ((text = text2) != null)
						{
							num3 = 0;
							continue;
						}
						return pdfFontStyle;
						IL_01A7:
						pdfFontStyle = PdfFontStyle.Bold | PdfFontStyle.Italic;
						num3 = 6;
					}
				}
				return pdfFontStyle;
			}
			}
		}

		// Token: 0x0600698E RID: 27022 RVA: 0x0055906C File Offset: 0x0055806C
		protected PdfFontFamily GetFontFamily(string fontFamilyString)
		{
			int num = 18;
			PdfFontFamily pdfFontFamily;
			for (;;)
			{
				IL_002D:
				int num2 = fontFamilyString.IndexOf(PdfNamedAction.b("붏", num));
				pdfFontFamily = PdfFontFamily.Helvetica;
				string text = fontFamilyString;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_007A:
					num3 = 0;
					break;
				default:
					if (false)
					{
					}
					num3 = 5;
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return pdfFontFamily;
					case 1:
						goto IL_00BA;
					case 2:
						goto IL_008E;
					case 3:
						return pdfFontFamily;
					case 4:
						text = fontFamilyString.Substring(0, num2);
						if (true)
						{
						}
						num3 = 2;
						continue;
					case 5:
						if (num2 >= 0)
						{
							num3 = 4;
							continue;
						}
						goto IL_008E;
					case 6:
						if (text == PdfNamedAction.b("쒏ﮑ煉\uf395\ueb97", num))
						{
							num3 = 1;
							continue;
						}
						pdfFontFamily = (PdfFontFamily)Enum.Parse(typeof(PdfFontFamily), text, true);
						num3 = 3;
						continue;
					}
					goto IL_002D;
					IL_008E:
					num3 = 6;
				}
				IL_00BA:
				pdfFontFamily = PdfFontFamily.TimesRoman;
				goto IL_007A;
			}
			return pdfFontFamily;
		}

		// Token: 0x0600698F RID: 27023 RVA: 0x00559178 File Offset: 0x00558178
		internal string ᜀ(spr\u2017 A_0)
		{
			int num = 11;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u25C9 resources = this.GetResources();
					int num2 = 0;
					for (;;)
					{
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
						string text;
						spr\u1C3E spr_u1C3E2;
						switch (num2)
						{
						case 0:
							if (resources.ᜆ(PdfNamedAction.b("쾈\ue48a\ue38cﮎ", num)))
							{
								num2 = 6;
								continue;
							}
							goto IL_01D1;
						case 1:
							goto IL_0183;
						case 2:
							goto IL_0183;
						case 3:
							try
							{
								num2 = 0;
								string text2;
								for (;;)
								{
									switch (num2)
									{
									case 1:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
										spr\u1736 spr_u = keyValuePair.Value as spr\u1736;
										spr\u1C3E spr_u1C3E = spr_u.ᜅ() as spr\u1C3E;
										spr\u2017 spr_u2 = this.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쮈\uea8aﺌ\uea8e힐ﲒﮔ\ue396", num))) as spr\u2017;
										num2 = 5;
										continue;
									}
									case 2:
									{
										KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
										text = keyValuePair.Key.ᜅ();
										text2 = text;
										num2 = 4;
										continue;
									}
									case 3:
										num2 = 6;
										continue;
									case 4:
										goto IL_00BF;
									case 5:
									{
										spr\u2017 spr_u2;
										if (spr_u2.ᜅ() == A_0.ᜅ())
										{
											num2 = 2;
											continue;
										}
										break;
									}
									case 6:
										goto IL_0173;
									}
									IL_0141:
									num2 = 1;
									continue;
									goto IL_0141;
								}
								IL_00BF:
								return text2;
								IL_0173:
								goto IL_01D1;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0183;
						case 4:
							spr_u1C3E2 = resources.ᜈ(PdfNamedAction.b("쾈\ue48a\ue38cﮎ", num)) as spr\u1C3E;
							num2 = 1;
							continue;
						case 5:
							if (resources.ᜈ(PdfNamedAction.b("쾈\ue48a\ue38cﮎ", num)) is spr\u1C3E)
							{
								num2 = 4;
								continue;
							}
							if (true)
							{
							}
							spr_u1C3E2 = (resources.ᜈ(PdfNamedAction.b("쾈\ue48a\ue38cﮎ", num)) as spr\u1736).ᜅ() as spr\u1C3E;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0198;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 6:
							num2 = 5;
							continue;
						}
						break;
						IL_0198:
						num2 = 3;
						continue;
						IL_0183:
						Dictionary<spr\u2017, spr\u23E2> dictionary = spr_u1C3E2.\u1714();
						text = string.Empty;
						enumerator = dictionary.GetEnumerator();
						goto IL_0198;
					}
				}
				IL_01D1:
				return null;
			}
		}

		/// <summary>
		/// Extracts images from the given PDF Page.
		/// </summary>
		/// <returns>Returns the extracted image as Image[].</returns>
		// Token: 0x06006990 RID: 27024 RVA: 0x00559410 File Offset: 0x00558410
		public Image[] ExtractImages()
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				ArrayList arrayList;
				for (;;)
				{
					spr\u23E2 spr_u23E = null;
					spr\u1C3E spr_u1C3E = new spr\u1C3E();
					arrayList = new ArrayList();
					this.ᜏ = new List<RectangleF>();
					spr\u2077 spr_u = this.Contents;
					spr\u25C9 spr_u25C = this.GetResources();
					Dictionary<spr\u2017, spr\u23E2> dictionary = spr_u25C.\u1714();
					sprᩏ sprᩏ = null;
					string text = string.Empty;
					Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = dictionary.GetEnumerator();
					if (true)
					{
					}
					int num2 = 2;
					for (;;)
					{
						spr\u1C3E spr_u1C3E2;
						switch (num2)
						{
						case 0:
							goto IL_0645;
						case 1:
						{
							if (spr_u1C3E2 == null)
							{
								num2 = 3;
								continue;
							}
							Dictionary<spr\u2017, spr\u23E2> dictionary2 = spr_u1C3E2.\u1714();
							this.ᜑ = new PdfImageInfo[spr_u1C3E2.\u1714().Count];
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2 = dictionary2.GetEnumerator();
							num2 = 0;
							continue;
						}
						case 2:
							try
							{
								num2 = 1;
								for (;;)
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									switch (num2)
									{
									case 0:
										goto IL_0632;
									case 2:
										goto IL_053A;
									case 3:
										if (!enumerator.MoveNext())
										{
											num2 = 6;
											continue;
										}
										keyValuePair = enumerator.Current;
										num2 = 9;
										continue;
									case 4:
										try
										{
											num2 = 1;
											for (;;)
											{
												switch (num2)
												{
												case 0:
												{
													Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator3;
													if (!enumerator3.MoveNext())
													{
														num2 = 2;
														continue;
													}
													KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2 = enumerator3.Current;
													num2 = 11;
													continue;
												}
												case 2:
													num2 = 9;
													continue;
												case 3:
													goto IL_041C;
												case 4:
													try
													{
														num2 = 0;
														for (;;)
														{
															Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator4;
															KeyValuePair<spr\u2017, spr\u23E2> keyValuePair3;
															switch (num2)
															{
															case 1:
																if (!enumerator4.MoveNext())
																{
																	num2 = 4;
																	continue;
																}
																goto IL_038D;
															case 2:
															{
																spr_u23E = spr\u202B.ᜂ(keyValuePair3.Value);
																Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator5 = (spr_u23E as spr\u1C3E).\u1714().GetEnumerator();
																num2 = 6;
																continue;
															}
															case 3:
																goto IL_0409;
															case 4:
																num2 = 3;
																continue;
															case 5:
																if (keyValuePair3.Key.ToString() == PdfNamedAction.b("뺐쮒\uda94\uf596\uf398ﺚﺜ\ueb9e", num))
																{
																	num2 = 2;
																	continue;
																}
																break;
															case 6:
															{
																try
																{
																	num2 = 2;
																	for (;;)
																	{
																		switch (num2)
																		{
																		case 0:
																			goto IL_037A;
																		case 1:
																		{
																			Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator5;
																			if (!enumerator5.MoveNext())
																			{
																				num2 = 7;
																				continue;
																			}
																			KeyValuePair<spr\u2017, spr\u23E2> keyValuePair4 = enumerator5.Current;
																			num2 = 5;
																			continue;
																		}
																		case 3:
																		{
																			KeyValuePair<spr\u2017, spr\u23E2> keyValuePair4;
																			spr_u1C3E.\u1714().Add(keyValuePair4.Key, keyValuePair4.Value);
																			num2 = 6;
																			continue;
																		}
																		case 5:
																		{
																			KeyValuePair<spr\u2017, spr\u23E2> keyValuePair4;
																			if (!spr_u1C3E.ᜁ(keyValuePair4.Key))
																			{
																				num2 = 3;
																				continue;
																			}
																			spr_u1C3E.\u1714().Add(new spr\u2017(Guid.NewGuid().ToString().Split(new char[] { '-' })[0]), keyValuePair4.Value);
																			num2 = 4;
																			continue;
																		}
																		case 7:
																			num2 = 0;
																			continue;
																		}
																		IL_02FB:
																		num2 = 1;
																		continue;
																		goto IL_02FB;
																	}
																	IL_037A:
																	goto IL_023B;
																}
																finally
																{
																	Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator5;
																	((IDisposable)enumerator5).Dispose();
																}
																goto IL_038D;
																IL_023B:
																sprᩏ sprᩏ2;
																sprᩏ = sprᩏ2;
																num2 = 7;
																continue;
															}
															}
															goto IL_0236;
															IL_038D:
															keyValuePair3 = enumerator4.Current;
															num2 = 5;
															continue;
															IL_03D7:
															num2 = 1;
															continue;
															IL_0236:
															goto IL_03D7;
														}
														IL_0409:
														break;
													}
													finally
													{
														Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator4;
														((IDisposable)enumerator4).Dispose();
													}
													goto IL_041C;
												case 5:
												{
													spr\u1C3E spr_u1C3E3;
													spr\u23E2 spr_u23E2 = spr_u1C3E3.ᜈ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num));
													spr\u23E2 spr_u23E3 = spr\u202B.ᜂ(spr_u23E2);
													spr_u25C = new spr\u25C9(spr_u23E3 as spr\u1C3E);
													dictionary = spr_u25C.\u1714();
													Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator4 = dictionary.GetEnumerator();
													num2 = 4;
													continue;
												}
												case 6:
												{
													spr\u1C3E spr_u1C3E3;
													if (spr_u1C3E3.ᜆ(PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num)))
													{
														num2 = 5;
														continue;
													}
													break;
												}
												case 7:
												{
													KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
													if (keyValuePair2.Value is spr\u1736)
													{
														num2 = 12;
														continue;
													}
													break;
												}
												case 8:
													goto IL_041C;
												case 9:
													goto IL_052A;
												case 10:
												{
													KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
													spr_u1C3E.\u1714().Add(keyValuePair2.Key, keyValuePair2.Value);
													num2 = 3;
													continue;
												}
												case 11:
												{
													KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
													if (!spr_u1C3E.ᜁ(keyValuePair2.Key))
													{
														num2 = 10;
														continue;
													}
													spr_u1C3E.\u1714().Add(new spr\u2017(Guid.NewGuid().ToString().Split(new char[] { '-' })[0]), keyValuePair2.Value);
													num2 = 8;
													continue;
												}
												case 12:
												{
													KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
													sprᩏ sprᩏ2 = ((spr\u1736)keyValuePair2.Value).ᜅ() as sprᩏ;
													spr\u1C3E spr_u1C3E3 = sprᩏ2;
													num2 = 6;
													continue;
												}
												}
												IL_01DB:
												num2 = 0;
												continue;
												goto IL_01DB;
												IL_041C:
												num2 = 7;
											}
											IL_052A:
											break;
										}
										finally
										{
											Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator3;
											((IDisposable)enumerator3).Dispose();
										}
										goto IL_053A;
									case 5:
										if (spr_u23E != null)
										{
											num2 = 7;
											continue;
										}
										break;
									case 6:
										num2 = 0;
										continue;
									case 7:
										num2 = 10;
										continue;
									case 8:
									{
										Dictionary<spr\u2017, spr\u23E2> dictionary3 = ((spr\u1C3E)spr_u23E).\u1714();
										Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator3 = dictionary3.GetEnumerator();
										num2 = 4;
										continue;
									}
									case 9:
										if (keyValuePair.Key.ToString() == PdfNamedAction.b("뺐쮒\uda94\uf596\uf398ﺚﺜ\ueb9e", num))
										{
											num2 = 2;
											continue;
										}
										break;
									case 10:
										if (spr_u23E is spr\u1C3E)
										{
											num2 = 8;
											continue;
										}
										break;
									}
									goto IL_0111;
									IL_053A:
									spr_u23E = spr\u202B.ᜂ(keyValuePair.Value);
									num2 = 5;
									continue;
									IL_0567:
									num2 = 3;
									continue;
									IL_0111:
									goto IL_0567;
								}
								IL_0632:
								goto IL_0BEE;
							}
							finally
							{
								((IDisposable)enumerator).Dispose();
							}
							goto Block_2;
						case 3:
							goto IL_0C10;
						}
						break;
						IL_0BEE:
						spr_u1C3E2 = spr_u1C3E;
						num2 = 1;
						continue;
						Block_2:
						try
						{
							IL_0645:
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 2;
										continue;
									}
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair5 = enumerator2.Current;
									num2 = 1;
									continue;
								}
								case 1:
									try
									{
										for (;;)
										{
											KeyValuePair<spr\u2017, spr\u23E2> keyValuePair5;
											spr_u23E = spr\u202B.ᜂ(keyValuePair5.Value);
											sprᩏ sprᩏ3 = (sprᩏ)spr_u23E;
											num2 = 26;
											for (;;)
											{
												int num3;
												int num4;
												int num5;
												sprᩏ sprᩏ4;
												sprỼ sprỼ;
												RectangleF rectangleF;
												spr\u239C spr_u239C;
												switch (num2)
												{
												case 0:
													switch ((1 == 1) ? 1 : 0)
													{
													case 0:
													case 2:
														goto IL_0993;
													default:
														if (false)
														{
														}
														if (num3 >= spr_u.ᜈ())
														{
															num2 = 13;
															continue;
														}
														num2 = 11;
														continue;
													}
													break;
												case 1:
													if (sprᩏ3.ᜆ(PdfNamedAction.b("펐톒杖\uef96", num)))
													{
														num2 = 6;
														continue;
													}
													goto IL_09A4;
												case 2:
													num4 = (sprᩏ3.ᜈ(PdfNamedAction.b("욐朗\uf194\ue396\uf198", num)) as spr\u22BC).ᜀ();
													num5 = (sprᩏ3.ᜈ(PdfNamedAction.b("\ud990\uf692ﲔ\uf096\uf198\uef9a", num)) as spr\u22BC).ᜀ();
													num2 = 9;
													continue;
												case 3:
													sprᩏ4 = sprᩏ;
													num2 = 22;
													continue;
												case 4:
													if (sprỼ.ᜃ() == -1f)
													{
														num2 = 19;
														continue;
													}
													goto IL_0952;
												case 5:
													goto IL_0AF8;
												case 6:
												{
													spr\u2077 spr_u2 = sprᩏ3.ᜈ(PdfNamedAction.b("펐톒杖\uef96", num)) as spr\u2077;
													num4 = (spr_u2.ᜂ(2) as spr\u22BC).ᜀ();
													num5 = (spr_u2.ᜂ(3) as spr\u22BC).ᜀ();
													num2 = 10;
													continue;
												}
												case 7:
													if (sprᩏ3.ᜆ(PdfNamedAction.b("욐朗\uf194\ue396\uf198", num)))
													{
														num2 = 2;
														continue;
													}
													num2 = 1;
													continue;
												case 8:
													goto IL_080E;
												case 9:
													goto IL_09A4;
												case 10:
													goto IL_09A4;
												case 11:
													if (sprᩏ != null)
													{
														num2 = 3;
														continue;
													}
													sprᩏ4 = (spr_u.ᜂ(num3) as spr\u1736).ᜅ() as sprᩏ;
													num2 = 8;
													continue;
												case 12:
													goto IL_0AF8;
												case 13:
													goto IL_0A47;
												case 14:
													if (sprỼ != null)
													{
														num2 = 16;
														continue;
													}
													rectangleF = new RectangleF(0f, 0f, (float)num4, (float)num5);
													num2 = 18;
													continue;
												case 15:
													goto IL_0B3F;
												case 16:
													num2 = 24;
													continue;
												case 17:
													goto IL_0A47;
												case 18:
													goto IL_0B3F;
												case 19:
													rectangleF = new RectangleF(new PointF(Math.Abs(sprỼ.ᜅ()), Math.Abs(sprỼ.ᜄ())), new SizeF((float)Math.Abs(num4), (float)Math.Abs(num5)));
													num2 = 15;
													continue;
												case 20:
													goto IL_0B3F;
												case 21:
													goto IL_07E0;
												case 22:
													goto IL_080E;
												case 23:
													sprᩏ3.ᜅ();
													num2 = 21;
													continue;
												case 24:
													if (sprỼ.ᜂ() == -1f)
													{
														num2 = 29;
														continue;
													}
													goto IL_0952;
												case 25:
													sprỼ = new sprỼ(spr_u239C, text, this.Size);
													num2 = 17;
													continue;
												case 26:
													if (sprᩏ3.ᜈ())
													{
														num2 = 23;
														continue;
													}
													goto IL_07E0;
												case 27:
													goto IL_0BC7;
												case 28:
													if (spr_u239C.ReadToEnd().Contains(text))
													{
														num2 = 25;
														continue;
													}
													num3++;
													num2 = 5;
													continue;
												case 29:
													num2 = 4;
													continue;
												}
												break;
												IL_07E0:
												text = keyValuePair5.Key.ToString().Substring(1);
												spr_u239C = null;
												sprỼ = null;
												num3 = 0;
												num2 = 12;
												continue;
												IL_080E:
												sprᩏ4.ᜅ();
												MemoryStream memoryStream = sprᩏ4.ᜆ();
												memoryStream.Position = 0L;
												spr_u239C = new spr\u239C(memoryStream);
												spr_u239C.ᜀ(0L);
												num2 = 28;
												continue;
												IL_0993:
												num2 = 20;
												continue;
												IL_0952:
												rectangleF = new RectangleF(new PointF(Math.Abs(sprỼ.ᜅ()), Math.Abs(sprỼ.ᜄ())), new SizeF(Math.Abs(sprỼ.ᜂ()), Math.Abs(sprỼ.ᜃ())));
												goto IL_0993;
												IL_09A4:
												num2 = 14;
												continue;
												IL_0A47:
												num4 = 0;
												num5 = 0;
												num2 = 7;
												continue;
												IL_0AF8:
												num2 = 0;
												continue;
												IL_0B3F:
												this.ᜏ.Add(rectangleF);
												this.ᜑ[this.ᜏ.Count - 1] = new PdfImageInfo();
												this.ᜑ[this.ᜏ.Count - 1].Name = keyValuePair5.Key.ToString();
												Bitmap bitmap = new Bitmap(sprᩏ3.ᜆ());
												arrayList.Add(bitmap);
												this.ᜑ[this.ᜏ.Count - 1].IsImageExtracted = true;
												num2 = 27;
											}
										}
										IL_0BC7:
										break;
									}
									catch (Exception)
									{
										break;
									}
									goto IL_0BD2;
								case 2:
									goto IL_0BD2;
								case 4:
									goto IL_0BDE;
								}
								IL_0670:
								num2 = 0;
								continue;
								goto IL_0670;
								IL_0BD2:
								num2 = 4;
							}
							IL_0BDE:
							goto IL_0C15;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						goto IL_0BEE;
					}
				}
				IL_0C10:
				return null;
				IL_0C15:
				Image[] array = new Image[arrayList.Count];
				arrayList.CopyTo(array);
				return array;
			}
			}
		}

		// Token: 0x06006991 RID: 27025 RVA: 0x0055A0E0 File Offset: 0x005590E0
		private string ᜀ(string A_0)
		{
			int num = 18;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return A_0.Replace(PdfNamedAction.b("뾏", num), "");
		}

		// Token: 0x06006992 RID: 27026 RVA: 0x0055A140 File Offset: 0x00559140
		internal virtual spr\u25C9 GetResources()
		{
			int num = 17;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0041;
				case 1:
					goto IL_0075;
				}
				if (this.ᜆ == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0075;
				IL_0041:
				this.ᜆ = new spr\u25C9();
				this.Dictionary.ᜀ(PdfNamedAction.b("\udd8e\uf490\ue092杖\ue296\ueb98\uf89a\uf89c\uec9e", num), this.ᜆ);
				num2 = 1;
				continue;
				IL_0075:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0041;
				default:
					goto IL_008B;
				}
			}
			IL_008B:
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜆ;
		}

		// Token: 0x06006993 RID: 27027 RVA: 0x0055A1EC File Offset: 0x005591EC
		internal void ᜁ(spr\u25C9 A_0)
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
			this.ᜆ = A_0;
		}

		/// <summary>
		/// Gets the wrapped element.
		/// </summary>
		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06006994 RID: 27028 RVA: 0x0055A230 File Offset: 0x00559230
		spr\u23E2 sprℓ.Element
		{
			get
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
				return this.ᜅ;
			}
		}

		// Token: 0x06006995 RID: 27029 RVA: 0x0055A274 File Offset: 0x00559274
		private bool ᜀ(spr\u23E2 A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u2586 spr_u = this.Document as spr\u2586;
					int num = 12;
					for (;;)
					{
						spr\u1736 spr_u2;
						switch (num)
						{
						case 0:
							if (spr_u.Form != null)
							{
								num = 2;
								continue;
							}
							goto IL_02A9;
						case 1:
							return true;
						case 2:
							num = 11;
							continue;
						case 3:
							if (this.\u1718.Contains(spr_u2.ᜁ().ᜀ))
							{
								num = 1;
								continue;
							}
							goto IL_02A9;
						case 4:
							num = 3;
							continue;
						case 5:
							if (spr\u1A7C.ᜀ(spr_u2.ᜁ(), null))
							{
								num = 4;
								continue;
							}
							goto IL_02A9;
						case 6:
							if (this.Document.Form != null)
							{
								num = 8;
								continue;
							}
							goto IL_00A2;
						case 7:
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 2:
										goto IL_023F;
									case 3:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										PdfFieldWidget pdfFieldWidget = (PdfFieldWidget)enumerator.Current;
										spr\u1C3E spr_u1C3E = pdfFieldWidget.ᜁ(pdfFieldWidget.Dictionary, pdfFieldWidget.CrossTable);
										spr\u1A7C spr_u1A7C = this.CrossTable.ᜃ(spr_u1C3E);
										this.\u1718.Add(spr_u1A7C.ᜀ);
										num = 0;
										continue;
									}
									case 4:
										num = 2;
										continue;
									}
									IL_01CA:
									num = 3;
									continue;
									goto IL_01CA;
								}
								IL_023F:
								goto IL_00A2;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_02A8;
											default:
												if (false)
												{
												}
												disposable.Dispose();
												num = 2;
												continue;
											}
											break;
										case 1:
											if (disposable != null)
											{
												num = 0;
												continue;
											}
											goto IL_02A8;
										case 2:
											goto IL_02A6;
										}
										break;
									}
								}
								IL_02A6:
								IL_02A8:;
							}
							goto IL_02A9;
						case 8:
						{
							this.\u1718 = new List<long>();
							IEnumerator enumerator = this.Document.Form.Fields.GetEnumerator();
							num = 7;
							continue;
						}
						case 9:
							num = 5;
							continue;
						case 10:
							num = 6;
							continue;
						case 11:
							if (this.\u1718.Count > 0)
							{
								num = 9;
								continue;
							}
							goto IL_02A9;
						case 12:
							if (this.\u1718 == null)
							{
								num = 10;
								continue;
							}
							goto IL_00A2;
						}
						break;
						IL_00A2:
						spr_u2 = A_0 as spr\u1736;
						num = 0;
					}
				}
				return true;
				IL_02A9:
				if (true)
				{
				}
				return false;
			}
		}

		// Token: 0x06006996 RID: 27030 RVA: 0x0055A544 File Offset: 0x00559544
		internal void \u1713()
		{
			int num = 6;
			switch (0)
			{
			default:
				for (;;)
				{
					PdfPageBase.ᜋ = true;
					spr\u2077 spr_u = null;
					if (true)
					{
					}
					int num2 = 17;
					for (;;)
					{
						spr\u1C3E spr_u1C3E;
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_00B8;
						case 1:
							num2 = 11;
							continue;
						case 2:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("튃", num)))
							{
								num2 = 13;
								continue;
							}
							goto IL_00B8;
						case 3:
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 14;
								continue;
							}
							spr_u1C3E = this.ᜄ.ᜄ(spr_u.ᜂ(num3)) as spr\u1C3E;
							num2 = 8;
							continue;
						case 4:
							if (!this.ᜀ(spr_u.ᜂ(num3)))
							{
								num2 = 12;
								continue;
							}
							goto IL_0272;
						case 5:
							return;
						case 6:
							num2 = 4;
							continue;
						case 7:
							spr_u1C3E.ᜇ(PdfNamedAction.b("슃튅", num));
							num2 = 18;
							continue;
						case 8:
						{
							spr\u2586 spr_u2;
							if (spr_u2 != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0272;
						}
						case 9:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("슃튅", num)))
							{
								num2 = 7;
								continue;
							}
							goto IL_00D5;
						case 10:
							goto IL_013A;
						case 11:
						{
							spr\u2586 spr_u2;
							if (!spr_u2.ᜎ())
							{
								num2 = 6;
								continue;
							}
							goto IL_0272;
						}
						case 12:
							num2 = 9;
							continue;
						case 13:
							for (;;)
							{
								spr_u1C3E.ᜇ(PdfNamedAction.b("튃", num));
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_01C2;
								}
							}
							IL_01C2:
							if (false)
							{
							}
							num2 = 0;
							continue;
						case 14:
							this.ᜊ = new PdfAnnotationWidgetCollection(this);
							num2 = 5;
							continue;
						case 15:
						{
							spr_u = this.ᜄ.ᜄ(this.Dictionary.ᜈ(PdfNamedAction.b("얃\ue885\ue687\ue589\uf88bﶍ", num))) as spr\u2077;
							spr\u2586 spr_u2 = this.Document as spr\u2586;
							num3 = 0;
							num2 = 10;
							continue;
						}
						case 16:
							goto IL_0272;
						case 17:
							if (this.Dictionary.ᜆ(PdfNamedAction.b("얃\ue885\ue687\ue589\uf88bﶍ", num)))
							{
								num2 = 15;
								continue;
							}
							return;
						case 18:
							goto IL_00D5;
						case 19:
							goto IL_013A;
						}
						break;
						IL_00B8:
						this.ᜉ.Add(spr_u1C3E);
						num2 = 16;
						continue;
						IL_00D5:
						num2 = 2;
						continue;
						IL_013A:
						num2 = 3;
						continue;
						IL_0272:
						num3++;
						num2 = 19;
					}
				}
				return;
			}
		}

		// Token: 0x06006997 RID: 27031 RVA: 0x0055A82C File Offset: 0x0055982C
		internal void ᜀ(PdfAnnotation A_0)
		{
			int num = 7;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_005C;
				case 2:
					goto IL_00C6;
				}
				if (true)
				{
				}
				if (this.Dictionary.ᜆ(PdfNamedAction.b("쒄\ue986\ue788\ue48a歷ﲎ", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00C6;
				IL_005C:
				spr\u2077 spr_u = this.ᜄ.ᜄ(this.Dictionary.ᜈ(PdfNamedAction.b("쒄\ue986\ue788\ue48a歷ﲎ", num))) as spr\u2077;
				spr\u1736 spr_u2 = new spr\u1736(A_0.Dictionary);
				spr_u.ᜂ(spr_u2);
				spr_u.ᜇ();
				this.Dictionary.ᜁ(PdfNamedAction.b("쒄\ue986\ue788\ue48a歷ﲎ", num), spr_u);
				num2 = 2;
				continue;
				IL_00C6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005C;
				default:
					goto IL_00DC;
				}
			}
			IL_00DC:
			if (false)
			{
			}
			PdfAnnotationWidget pdfAnnotationWidget = A_0 as PdfAnnotationWidget;
		}

		// Token: 0x06006998 RID: 27032 RVA: 0x0055A924 File Offset: 0x00559924
		internal PdfTemplate \u1712()
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			MemoryStream memoryStream = new MemoryStream();
			this.PageLayers.ᜀ(memoryStream);
			spr\u1C3E spr_u1C3E = spr\u202B.ᜂ(this.Dictionary.ᜈ(PdfNamedAction.b("펀\ue682\uf684\ue886ﲈ力\uee8c\uea8e\ue290", num))) as spr\u1C3E;
			return new PdfTemplate(this.Origin, this.Size, memoryStream, spr_u1C3E);
		}

		// Token: 0x06006999 RID: 27033 RVA: 0x0055A9B4 File Offset: 0x005599B4
		private PdfPageOrientation ᜁ()
		{
			for (;;)
			{
				SizeF size = this.Size;
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0089;
					case 1:
						if (size.Width <= this.Size.Height)
						{
							num = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0089;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 2:
						num = 0;
						continue;
					case 3:
						goto IL_007E;
					}
					break;
				}
			}
			IL_007E:
			return PdfPageOrientation.Landscape;
			IL_0089:
			return PdfPageOrientation.Portrait;
		}

		// Token: 0x0600699A RID: 27034 RVA: 0x0055AA50 File Offset: 0x00559A50
		internal void ᜀ(PdfDocumentBase A_0, PdfPageBase A_1, List<spr\u2077> A_2)
		{
			int num = 1;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u2077 spr_u = A_1.ᜃ();
					int num2 = 2;
					for (;;)
					{
						IEnumerator enumerator;
						spr\u1736 spr_u3;
						spr\u2077 spr_u4;
						switch (num2)
						{
						case 0:
							try
							{
								num2 = 8;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										spr\u2077 spr_u2;
										if (spr_u2 != null)
										{
											num2 = 7;
											continue;
										}
										break;
									}
									case 2:
										goto IL_0198;
									case 3:
									{
										spr\u1C3E spr_u1C3E;
										spr\u2077 spr_u2 = this.ᜀ(A_0, spr_u1C3E);
										num2 = 0;
										continue;
									}
									case 4:
										num2 = 2;
										continue;
									case 5:
									{
										spr\u1C3E spr_u1C3E;
										if (spr_u1C3E.ᜆ(PdfNamedAction.b("㭾\ue480\uf082\uf184", num)))
										{
											num2 = 3;
											continue;
										}
										break;
									}
									case 6:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 4;
											continue;
										}
										spr\u23E2 spr_u23E = (spr\u23E2)enumerator.Current;
										spr\u1C3E spr_u1C3E = new spr\u1C3E(spr\u202B.ᜂ(spr_u23E) as spr\u1C3E);
										spr_u1C3E.ᜁ(PdfNamedAction.b("⽾", num), spr_u3);
										spr_u4.ᜃ(new spr\u1736(spr_u1C3E));
										num2 = 5;
										continue;
									}
									case 7:
									{
										spr\u2077 spr_u2;
										A_2.Add(spr_u2);
										spr\u1C3E spr_u1C3E;
										spr_u1C3E.ᜀ(PdfNamedAction.b("㭾\ue480\uf082\uf184", num), spr_u2);
										num2 = 1;
										continue;
									}
									}
									IL_009A:
									num2 = 6;
									continue;
									goto IL_009A;
								}
								IL_0198:
								return;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num2 = 1;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_01FF;
										case 1:
											if (disposable != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_0201;
										case 2:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_0201;
											default:
												if (false)
												{
												}
												disposable.Dispose();
												num2 = 0;
												continue;
											}
											break;
										}
										break;
									}
								}
								IL_01FF:
								IL_0201:;
							}
							goto IL_0202;
						case 1:
							if (true)
							{
							}
							goto IL_0202;
						case 2:
							if (spr_u != null)
							{
								num2 = 1;
								continue;
							}
							return;
						}
						break;
						IL_0202:
						spr_u4 = new spr\u2077();
						spr_u3 = new spr\u1736(this);
						this.Dictionary.ᜀ(PdfNamedAction.b("㹾\uef80\ued82\uea84\uf386愈", num), spr_u4);
						enumerator = spr_u.ᜀ();
						num2 = 0;
					}
				}
				return;
			}
		}

		// Token: 0x0600699B RID: 27035 RVA: 0x0055ACBC File Offset: 0x00559CBC
		internal void ᜀ(PdfDocumentBase A_0, PdfPageBase A_1)
		{
			int num = 0;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u2077 spr_u = A_1.ᜃ();
					int num2 = 0;
					for (;;)
					{
						IEnumerator enumerator;
						spr\u1736 spr_u2;
						spr\u2077 spr_u3;
						switch (num2)
						{
						case 0:
							if (spr_u != null)
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							return;
						case 1:
							try
							{
								num2 = 4;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										spr\u23E2 spr_u23E = (spr\u23E2)enumerator.Current;
										spr\u1C3E spr_u1C3E = new spr\u1C3E(spr\u202B.ᜂ(spr_u23E) as spr\u1C3E);
										spr_u1C3E.ᜁ(PdfNamedAction.b("\u2e7d", num), spr_u2);
										spr_u3.ᜃ(new spr\u1736(spr_u1C3E));
										num2 = 1;
										continue;
									}
									case 2:
										goto IL_0103;
									case 3:
										num2 = 2;
										continue;
									}
									IL_008A:
									num2 = 0;
									continue;
									goto IL_008A;
								}
								IL_0103:
								return;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_016C;
										case 1:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_016C;
											default:
												if (false)
												{
												}
												disposable.Dispose();
												num2 = 2;
												continue;
											}
											break;
										case 2:
											goto IL_016A;
										}
										break;
									}
								}
								IL_016A:
								IL_016C:;
							}
							goto IL_016D;
						case 2:
							goto IL_016D;
						}
						break;
						IL_016D:
						spr_u3 = new spr\u2077();
						spr_u2 = new spr\u1736(this);
						this.Dictionary.ᜀ(PdfNamedAction.b("㽽\uee7f\uec81\ueb83\uf285ﮇ", num), spr_u3);
						enumerator = spr_u.ᜀ();
						num2 = 1;
					}
				}
				return;
			}
		}

		// Token: 0x0600699C RID: 27036 RVA: 0x0055AE88 File Offset: 0x00559E88
		private spr\u2077 ᜀ(PdfDocumentBase A_0, spr\u1C3E A_1)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				spr\u2077 spr_u2;
				for (;;)
				{
					spr\u23E2 spr_u23E = A_1.ᜈ(PdfNamedAction.b("㭾\ue480\uf082\uf184", num));
					spr_u23E = spr\u202B.ᜂ(spr_u23E);
					spr\u2017 spr_u = spr_u23E as spr\u2017;
					sprᡧ sprᡧ = spr_u23E as sprᡧ;
					spr_u2 = spr_u23E as spr\u2077;
					int num2 = 4;
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_00AA;
						case 1:
							goto IL_00AA;
						case 2:
							spr_u2 = new spr\u2077(spr_u2);
							num2 = 6;
							continue;
						case 3:
							if (sprᡧ != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_00AA;
						case 4:
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num2 = 7;
								continue;
							}
							num2 = 3;
							continue;
						case 5:
							spr_u2 = A_0.ᜀ(sprᡧ);
							num2 = 1;
							continue;
						case 6:
							return spr_u2;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								spr_u2 = A_0.ᜀ(spr_u);
								num2 = 0;
								continue;
							}
							break;
						case 8:
							if (spr_u2 != null)
							{
								num2 = 2;
								continue;
							}
							return spr_u2;
						}
						break;
						IL_00AA:
						num2 = 8;
					}
				}
				return spr_u2;
			}
			}
		}

		// Token: 0x0600699D RID: 27037 RVA: 0x0055AFE0 File Offset: 0x00559FE0
		internal spr\u2077 ᜃ()
		{
			int num = 17;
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
			spr\u2077 spr_u2;
			for (;;)
			{
				if (true)
				{
				}
				spr\u23E2 spr_u23E = this.Dictionary.ᜁ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num), PdfNamedAction.b("\udf8e\uf090\ue192\uf094練\ued98", num));
				spr\u1736 spr_u = spr_u23E as spr\u1736;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr\u1736.ᜀ(spr_u, null))
						{
							num2 = 3;
							continue;
						}
						spr_u2 = spr_u23E as spr\u2077;
						num2 = 2;
						continue;
					case 1:
						return spr_u2;
					case 2:
						return spr_u2;
					case 3:
						spr_u2 = spr_u.ᜅ() as spr\u2077;
						num2 = 1;
						continue;
					}
					break;
				}
			}
			return spr_u2;
		}

		// Token: 0x0600699E RID: 27038 RVA: 0x0055B0B4 File Offset: 0x0055A0B4
		private PdfPageRotateAngle ᜀ()
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2;
				spr\u22BC spr_u22BC;
				for (;;)
				{
					IL_0068:
					num2 = 90;
					spr\u1C3E spr_u1C3E = this.Dictionary;
					spr_u22BC = null;
					int num3 = 6;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0068;
						default:
							if (false)
							{
							}
							switch (num3)
							{
							case 0:
								num3 = 7;
								continue;
							case 1:
								goto IL_011F;
							case 2:
								goto IL_0082;
							case 3:
								goto IL_011D;
							case 4:
								if (spr_u1C3E != null)
								{
									num3 = 0;
									continue;
								}
								goto IL_0082;
							case 5:
								spr_u22BC = new spr\u22BC(0);
								num3 = 3;
								continue;
							case 6:
								goto IL_011F;
							case 7:
								if (spr_u22BC != null)
								{
									num3 = 2;
									continue;
								}
								spr_u22BC = (spr\u22BC)spr_u1C3E.ᜈ(PdfNamedAction.b("펀\uec82\uf184\ue686ﶈ\uee8a", num));
								spr_u1C3E = spr\u202B.ᜂ(spr_u1C3E.ᜈ(PdfNamedAction.b("톀\ue282\uf784\ue286\ue788ﾊ", num))) as spr\u1C3E;
								num3 = 1;
								continue;
							case 8:
								if (spr_u22BC == null)
								{
									num3 = 5;
									continue;
								}
								goto IL_0142;
							}
							goto IL_0068;
							IL_0082:
							num3 = 8;
							break;
							IL_011F:
							num3 = 4;
							break;
						}
					}
				}
				IL_011D:
				IL_0142:
				int num4 = spr_u22BC.ᜀ() / num2;
				return (PdfPageRotateAngle)(num4 % 4);
			}
			}
		}

		// Token: 0x0600699F RID: 27039 RVA: 0x0055B218 File Offset: 0x0055A218
		private void ᜀ(PdfCanvas A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					spr\u2077 spr_u = this.ᜃ();
					int num = 2;
					for (;;)
					{
						IEnumerator enumerator;
						switch (num)
						{
						case 0:
							try
							{
								num = 9;
								for (;;)
								{
									PdfTemplate pdfTemplate;
									spr\u1C3E spr_u1C3E;
									switch (num)
									{
									case 0:
										if (pdfTemplate != null)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										goto IL_00FB;
									case 2:
									{
										PointF pointF = this.ᜂ(spr_u1C3E);
										pointF = this.ᜀ(pointF, A_0, pdfTemplate);
										A_0.DrawTemplate(pdfTemplate, pointF);
										num = 3;
										continue;
									}
									case 4:
									{
										spr\u1736 spr_u2;
										spr_u1C3E = spr_u2.ᜅ() as spr\u1C3E;
										num = 10;
										continue;
									}
									case 5:
										goto IL_0183;
									case 6:
									{
										if (!enumerator.MoveNext())
										{
											num = 8;
											continue;
										}
										spr\u23E2 spr_u23E = (spr\u23E2)enumerator.Current;
										spr\u1736 spr_u2 = spr_u23E as spr\u1736;
										num = 7;
										continue;
									}
									case 7:
									{
										spr\u1736 spr_u2;
										if (spr\u1736.ᜀ(spr_u2, null))
										{
											num = 4;
											continue;
										}
										spr\u23E2 spr_u23E;
										spr_u1C3E = spr_u23E as spr\u1C3E;
										num = 1;
										continue;
									}
									case 8:
										num = 5;
										continue;
									case 10:
										goto IL_00FB;
									}
									goto IL_0097;
									IL_00FB:
									pdfTemplate = this.ᜀ(spr_u1C3E);
									num = 0;
									continue;
									IL_0125:
									num = 6;
									continue;
									IL_0097:
									goto IL_0125;
								}
								IL_0183:
								return;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num = 2;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_01EA;
										case 1:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_01EC;
											default:
												if (false)
												{
												}
												disposable.Dispose();
												num = 0;
												continue;
											}
											break;
										case 2:
											if (disposable != null)
											{
												num = 1;
												continue;
											}
											goto IL_01EC;
										}
										break;
									}
								}
								IL_01EA:
								IL_01EC:;
							}
							goto IL_01ED;
						case 1:
							goto IL_01ED;
						case 2:
							if (spr_u != null)
							{
								num = 1;
								continue;
							}
							return;
						}
						break;
						IL_01ED:
						enumerator = spr_u.ᜀ();
						num = 0;
					}
				}
				return;
			}
		}

		// Token: 0x060069A0 RID: 27040 RVA: 0x0055B448 File Offset: 0x0055A448
		private PointF ᜀ(PointF A_0, PdfCanvas A_1, PdfTemplate A_2)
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
			A_0.Y = A_1.Size.Height - A_0.Y - A_2.Height;
			return A_0;
		}

		// Token: 0x060069A1 RID: 27041 RVA: 0x0055B4A8 File Offset: 0x0055A4A8
		private PointF ᜂ(spr\u1C3E A_0)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				spr\u2077 spr_u;
				for (;;)
				{
					spr\u23E2 spr_u23E = A_0.ᜈ(PdfNamedAction.b("쎐\uf692\uf694\ue396", num));
					spr_u = spr\u202B.ᜂ(spr_u23E) as spr\u2077;
					if (true)
					{
					}
					int num2 = 0;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0096;
						}
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							if (spr_u == null)
							{
								num2 = 3;
								continue;
							}
							num2 = 2;
							continue;
						case 1:
							goto IL_00CB;
						case 2:
							if (spr_u.ᜈ() < 4)
							{
								num2 = 1;
								continue;
							}
							goto IL_00E1;
						case 3:
							goto IL_0094;
						}
						break;
					}
				}
				IL_0094:
				throw new PdfDocumentException(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞잠첢\ud7a4쪦좨\udfaa鞬辮킰\uddb2\udbb4\ud8b6춸\udaba즼횾껀귂\ue5c4ꏆꃈ\ua8ca만ꛎ뻐뷒듔ꗖꃘﯚ맜냞蓠郢诤샦鷨쯪軬胮鿰蟲铴黶韸\udbfa迼髾戀眂搄椆済朊栌⼎瀐愒朔瘖怘㔚", num));
				IL_0096:
				throw new PdfDocumentException(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞잠첢\ud7a4쪦좨\udfaa鞬辮킰\uddb2\udbb4\ud8b6춸\udaba즼횾껀귂\ue5c4뗆곈\ua8ca만껎뿐듒맔닖律돚볜곞쇠迢胤铦髨쯪駬蟮铰鷲헴釶雸軺迼\udffe搀漂怄樆氈攊礌簎㼐", num));
				IL_00CB:
				goto IL_0096;
				IL_00E1:
				spr\u22BC spr_u22BC = spr_u.ᜂ(0) as spr\u22BC;
				spr\u22BC spr_u22BC2 = spr_u.ᜂ(1) as spr\u22BC;
				spr\u22BC spr_u22BC3 = spr_u.ᜂ(2) as spr\u22BC;
				spr\u22BC spr_u22BC4 = spr_u.ᜂ(3) as spr\u22BC;
				float num3 = Math.Min(spr_u22BC.ᜂ(), spr_u22BC3.ᜂ());
				float num4 = Math.Min(spr_u22BC2.ᜂ(), spr_u22BC4.ᜂ());
				PointF pointF = new PointF(num3, num4);
				return pointF;
			}
			}
		}

		// Token: 0x060069A2 RID: 27042 RVA: 0x0055B604 File Offset: 0x0055A604
		private SizeF ᜁ(spr\u1C3E A_0)
		{
			int num = 5;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜀ(A_0, PdfNamedAction.b("톂\ue084\ue486ﶈ", num));
		}

		// Token: 0x060069A3 RID: 27043 RVA: 0x0055B660 File Offset: 0x0055A660
		private SizeF ᜀ(spr\u1C3E A_0, string A_1)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				spr\u2077 spr_u;
				for (;;)
				{
					spr\u23E2 spr_u23E = A_0.ᜈ(A_1);
					spr_u = spr\u202B.ᜂ(spr_u23E) as spr\u2077;
					int num2 = 0;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0081;
						}
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							if (spr_u == null)
							{
								num2 = 1;
								continue;
							}
							num2 = 3;
							continue;
						case 1:
							goto IL_007F;
						case 2:
							goto IL_00B6;
						case 3:
							if (spr_u.ᜈ() < 4)
							{
								num2 = 2;
								continue;
							}
							goto IL_00D4;
						}
						break;
					}
				}
				IL_007F:
				throw new PdfDocumentException(PdfNamedAction.b("㝽\uee7f\uf481\ue583\uea85\ue187\uee89겋\ue88dﾏ\ue091煉\uf795\uec97ꂙ벛瞧즟송킣쾥잧쒩춫\udcad즯銱킳\ud9b5\uddb7즹튻馽뒿\ue2c1ꟃ꧅ꛇ뻉귋ꟍ뻏\uf2d1ꛓ돕믗껙뷛냝蟟軡臣웥觧飩黫迭觯\udcf1", num));
				IL_0081:
				throw new PdfDocumentException(PdfNamedAction.b("㝽\uee7f\uf481\ue583\uea85\ue187\uee89겋\ue88dﾏ\ue091煉\uf795\uec97ꂙ벛\uec9d얟송킣장욧충삫쮭邯펱욳쒵\ud9b7쎹鲻횽ꆿ뇁\ue4c3\uaac5귇막뿋\ueecd\ua4cf뫑뇓룕\uf8d7볙돛ꯝ鋟싡臣諥跧蟩觫胭蓯臱\udaf3", num));
				IL_00B6:
				if (true)
				{
				}
				goto IL_0081;
				IL_00D4:
				spr\u22BC spr_u22BC = spr_u.ᜂ(0) as spr\u22BC;
				spr\u22BC spr_u22BC2 = spr_u.ᜂ(1) as spr\u22BC;
				spr\u22BC spr_u22BC3 = spr_u.ᜂ(2) as spr\u22BC;
				spr\u22BC spr_u22BC4 = spr_u.ᜂ(3) as spr\u22BC;
				float num3 = Math.Abs(spr_u22BC.ᜂ() - spr_u22BC3.ᜂ());
				float num4 = Math.Abs(spr_u22BC2.ᜂ() - spr_u22BC4.ᜂ());
				SizeF sizeF = new SizeF(num3, num4);
				return sizeF;
			}
			}
		}

		// Token: 0x060069A4 RID: 27044 RVA: 0x0055B7B0 File Offset: 0x0055A7B0
		private PdfTemplate ᜀ(spr\u1C3E A_0)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				PdfTemplate pdfTemplate;
				for (;;)
				{
					if (true)
					{
					}
					spr\u23E2 spr_u23E = A_0.ᜈ(PdfNamedAction.b("㽽큿", num));
					spr\u1C3E spr_u1C3E = spr\u202B.ᜂ(spr_u23E) as spr\u1C3E;
					pdfTemplate = null;
					int num2 = 6;
					for (;;)
					{
						spr\u2017 spr_u;
						IEnumerator enumerator;
						switch (num2)
						{
						case 0:
						{
							sprᩏ sprᩏ = spr\u202B.ᜂ(spr_u1C3E.ᜀ(spr_u)) as sprᩏ;
							num2 = 9;
							continue;
						}
						case 1:
							goto IL_01A7;
						case 2:
							spr_u = spr\u202B.ᜂ(A_0.ᜈ(PdfNamedAction.b("㽽퍿", num))) as spr\u2017;
							num2 = 1;
							continue;
						case 3:
							spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("ぽ", num));
							spr_u1C3E = spr\u202B.ᜂ(spr_u23E) as spr\u1C3E;
							num2 = 16;
							continue;
						case 4:
							goto IL_02BD;
						case 5:
							return pdfTemplate;
						case 6:
							if (spr_u1C3E != null)
							{
								num2 = 3;
								continue;
							}
							return pdfTemplate;
						case 7:
						{
							sprᩏ sprᩏ;
							spr_u23E = sprᩏ.ᜈ(PdfNamedAction.b("ⱽ\ue57f\uf181\ueb83\uf385慎\ue989\ue98bﶍ", num));
							spr\u1C3E spr_u1C3E2 = spr\u202B.ᜂ(spr_u23E) as spr\u1C3E;
							SizeF sizeF = this.ᜀ(sprᩏ, PdfNamedAction.b("㱽쉿\ued81ﲃ", num));
							pdfTemplate = new PdfTemplate(sizeF, sprᩏ.ᜆ(), spr_u1C3E2);
							num2 = 5;
							continue;
						}
						case 8:
							goto IL_01A7;
						case 9:
							goto IL_0143;
						case 10:
							spr_u = null;
							num2 = 17;
							continue;
						case 11:
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num2 = 0;
								continue;
							}
							goto IL_0143;
						case 12:
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02BD;
							}
							if (false)
							{
							}
							sprᩏ sprᩏ = spr_u1C3E as sprᩏ;
							num2 = 13;
							continue;
						}
						case 13:
						{
							sprᩏ sprᩏ;
							if (sprᩏ == null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0143;
						}
						case 14:
							if (enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							goto IL_01A7;
						case 15:
						{
							sprᩏ sprᩏ;
							if (sprᩏ != null)
							{
								num2 = 7;
								continue;
							}
							return pdfTemplate;
						}
						case 16:
							if (spr_u1C3E != null)
							{
								num2 = 12;
								continue;
							}
							return pdfTemplate;
						case 17:
							if (A_0.ᜆ(PdfNamedAction.b("㽽퍿", num)))
							{
								num2 = 2;
								continue;
							}
							enumerator = spr_u1C3E.\u1715().GetEnumerator();
							num2 = 14;
							continue;
						}
						break;
						IL_0143:
						num2 = 15;
						continue;
						IL_01A7:
						num2 = 11;
						continue;
						IL_02BD:
						spr_u = enumerator.Current as spr\u2017;
						num2 = 8;
					}
				}
				return pdfTemplate;
			}
			}
		}

		/// <summary>
		/// Insert rich text to page
		/// </summary>
		/// <param name="rtf">rich text</param>
		/// <param name="width">width</param>
		// Token: 0x060069A5 RID: 27045 RVA: 0x0055BA80 File Offset: 0x0055AA80
		public void LoadFromRTF(string rtf, float width, bool IsSplitLine)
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
			PdfMetafile pdfMetafile = (PdfMetafile)PdfImage.FromRtf(rtf, width, PdfImageType.Metafile);
			pdfMetafile.Draw(this, 0f, 0f, new PdfMetafileLayoutFormat
			{
				SplitTextLines = IsSplitLine
			});
		}

		/// <summary>
		/// Insert rich text to page
		/// </summary>
		/// <param name="rtf">rich text</param>
		/// <param name="width">width</param>
		// Token: 0x060069A6 RID: 27046 RVA: 0x0055BAEC File Offset: 0x0055AAEC
		public void LoadFromRTF(string rtf, float width, float height, bool IsSplitLine)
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
			PdfMetafile pdfMetafile = (PdfMetafile)PdfImage.FromRtf(rtf, width, height, PdfImageType.Metafile);
			pdfMetafile.Draw(this, 0f, 0f, new PdfMetafileLayoutFormat
			{
				SplitTextLines = IsSplitLine
			});
		}

		// Token: 0x060069A7 RID: 27047 RVA: 0x0055BB58 File Offset: 0x0055AB58
		protected virtual void OnBeginSave(EventArgs e)
		{
			for (;;)
			{
				if (true)
				{
				}
				this.DrawBackground();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.\u171E != null)
						{
							num = 1;
							continue;
						}
						goto IL_005D;
					case 1:
						this.\u171E(this, e);
						num = 2;
						continue;
					case 2:
						goto IL_005D;
					}
					break;
					IL_005D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0073;
					}
				}
			}
			IL_0073:
			if (false)
			{
			}
		}

		// Token: 0x060069A8 RID: 27048 RVA: 0x0055BBE0 File Offset: 0x0055ABE0
		protected void DrawBackground()
		{
			int num = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
				{
					if (true)
					{
					}
					PdfBrush pdfBrush = new PdfSolidBrush(this.ᜀ);
					this.Canvas.SetTransparency(this.ᜂ, this.ᜂ, PdfBlendMode.Normal);
					this.Canvas.DrawRectangle(pdfBrush, new RectangleF(PointF.Empty, this.Size));
					num = 2;
					continue;
				}
				case 2:
					return;
				case 3:
					if (this.ᜀ != Color.Empty)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					goto IL_005A;
				}
				if (this.ᜁ != null)
				{
					num = 4;
				}
				else
				{
					num = 3;
				}
			}
			IL_005A:
			PdfBitmap pdfBitmap = new PdfBitmap(this.ᜁ);
			this.Canvas.SetTransparency(this.ᜂ, this.ᜂ, PdfBlendMode.Normal);
			this.Canvas.DrawImage(pdfBitmap, new RectangleF(PointF.Empty, this.Canvas.ClientSize));
		}

		/// <summary>
		/// Raises before the page saves.
		/// </summary>
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060069A9 RID: 27049 RVA: 0x0055BD1C File Offset: 0x0055AD1C
		// (remove) Token: 0x060069AA RID: 27050 RVA: 0x0055BDB0 File Offset: 0x0055ADB0
		public event EventHandler BeginSave
		{
			add
			{
				for (;;)
				{
					EventHandler eventHandler = this.\u171E;
					int num = 2;
					for (;;)
					{
						EventHandler eventHandler2;
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_0078;
							}
							break;
						case 1:
							if (eventHandler == eventHandler2)
							{
								num = 0;
								continue;
							}
							goto IL_002F;
						case 2:
							goto IL_002F;
						}
						break;
						IL_002F:
						eventHandler2 = eventHandler;
						EventHandler eventHandler3 = (EventHandler)Delegate.Combine(eventHandler2, value);
						eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.\u171E, eventHandler3, eventHandler2);
						num = 1;
					}
				}
				IL_0078:
				if (true)
				{
				}
				if (false)
				{
				}
			}
			remove
			{
				for (;;)
				{
					EventHandler eventHandler = this.\u171E;
					int num = 0;
					for (;;)
					{
						EventHandler eventHandler2;
						switch (num)
						{
						case 0:
							goto IL_002F;
						case 1:
							if (true)
							{
							}
							if (eventHandler == eventHandler2)
							{
								num = 2;
								continue;
							}
							goto IL_002F;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_0080;
							}
							break;
						}
						break;
						IL_002F:
						eventHandler2 = eventHandler;
						EventHandler eventHandler3 = (EventHandler)Delegate.Remove(eventHandler2, value);
						eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.\u171E, eventHandler3, eventHandler2);
						num = 1;
					}
				}
				IL_0080:
				if (false)
				{
				}
			}
		}

		// Token: 0x060069AB RID: 27051 RVA: 0x0055BE44 File Offset: 0x0055AE44
		// Note: this type is marked as 'beforefieldinit'.
		static PdfPageBase()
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
		}

		// Token: 0x040053E8 RID: 21480
		private Color ᜀ;

		// Token: 0x040053E9 RID: 21481
		private Image ᜁ;

		// Token: 0x040053EA RID: 21482
		private float ᜂ;

		// Token: 0x040053EB RID: 21483
		internal PdfSection ᜃ;

		// Token: 0x040053EC RID: 21484
		internal spr\u202B ᜄ;

		// Token: 0x040053ED RID: 21485
		private spr\u1C3E ᜅ;

		// Token: 0x040053EE RID: 21486
		private spr\u25C9 ᜆ;

		// Token: 0x040053EF RID: 21487
		private PdfPageLayerCollection ᜇ;

		// Token: 0x040053F0 RID: 21488
		private PdfAnnotationWidgetCollection ᜈ;

		// Token: 0x040053F1 RID: 21489
		private List<spr\u1C3E> ᜉ;

		// Token: 0x040053F2 RID: 21490
		private PdfAnnotationWidgetCollection ᜊ;

		// Token: 0x040053F3 RID: 21491
		internal static bool ᜋ;

		// Token: 0x040053F4 RID: 21492
		private int ᜌ;

		// Token: 0x040053F5 RID: 21493
		private bool[] \u2609\u00A7\u0087\u008C;

		// Token: 0x040053F6 RID: 21494
		private List<spr\u2017> ᜍ;

		// Token: 0x040053F7 RID: 21495
		internal List<spr\u23E2> ᜎ;

		// Token: 0x040053F8 RID: 21496
		private List<RectangleF> ᜏ;

		// Token: 0x040053F9 RID: 21497
		private string[] \u25D8\u00A4\u00A4\u00A8;

		// Token: 0x040053FA RID: 21498
		private spr\u2205 ᜐ;

		// Token: 0x040053FB RID: 21499
		private bool[] \u2460\u00A9ª\u009E;

		// Token: 0x040053FC RID: 21500
		private PdfImageInfo[] ᜑ;

		// Token: 0x040053FD RID: 21501
		private sprᠰ \u1712;

		// Token: 0x040053FE RID: 21502
		private PdfPageResources \u1713;

		// Token: 0x040053FF RID: 21503
		private string \u1714;

		// Token: 0x04005400 RID: 21504
		private Stack<GraphicsState> \u1715;

		// Token: 0x04005401 RID: 21505
		private char[] \u1716;

		// Token: 0x04005402 RID: 21506
		private bool \u25D9\u0099\u0083\u009B;

		// Token: 0x04005403 RID: 21507
		private string \u1717;

		// Token: 0x04005404 RID: 21508
		private List<long> \u1718;

		// Token: 0x04005405 RID: 21509
		private int \u2460\u0084\u0095\u00AE;

		// Token: 0x04005406 RID: 21510
		private List<spr\u24C5> \u1719;

		// Token: 0x04005407 RID: 21511
		private sprỘ \u171A;

		// Token: 0x04005408 RID: 21512
		private bool \u171B;

		// Token: 0x04005409 RID: 21513
		private int \u25D8\u00AC\u00A6\u00A1;

		// Token: 0x0400540A RID: 21514
		private bool \u171C;

		// Token: 0x0400540B RID: 21515
		private string \u171D;

		// Token: 0x0400540C RID: 21516
		private EventHandler \u171E;
	}
}
