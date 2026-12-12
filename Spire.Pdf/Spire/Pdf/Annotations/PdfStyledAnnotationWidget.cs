using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the PdfLoadedStyledAnnotation.
	/// </summary>
	// Token: 0x020000AE RID: 174
	public class PdfStyledAnnotationWidget : PdfAnnotationWidget
	{
		/// <summary>
		/// Gets or sets the color.
		/// </summary>
		/// <value>The color.</value>
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0009963C File Offset: 0x0009863C
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x00099680 File Offset: 0x00098680
		public new PdfRGBColor Color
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
				return this.ᜂ();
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
				base.Color = value;
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		/// <value>The text.</value>
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x000996CC File Offset: 0x000986CC
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x00099710 File Offset: 0x00098710
		public new string Text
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
				return this.ᜄ();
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
				base.Text = value;
				this.ᜄ = value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0009975C File Offset: 0x0009875C
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x00099838 File Offset: 0x00098838
		public RectangleF Bounds
		{
			get
			{
				RectangleF rectangleF;
				for (;;)
				{
					rectangleF = this.ᜀ(base.Dictionary, base.CrossTable);
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							rectangleF.Y = base.PageWidget.Size.Height - (rectangleF.Y + rectangleF.Height);
							num = 1;
							continue;
						case 1:
							return rectangleF;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								if (base.PageWidget != null)
								{
									num = 0;
									continue;
								}
								rectangleF.Y += rectangleF.Height;
								if (true)
								{
								}
								num = 3;
								continue;
							}
							break;
						case 3:
							return rectangleF;
						}
						break;
					}
				}
				return rectangleF;
			}
			set
			{
				int num = 14;
				switch (0)
				{
				default:
				{
					spr\u22BC[] array;
					spr\u1C3E spr_u1C3E;
					for (;;)
					{
						IL_005A:
						if (true)
						{
						}
						RectangleF rectangleF = value;
						int num2 = 1;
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
									goto IL_0155;
								case 1:
								{
									if (rectangleF == RectangleF.Empty)
									{
										num2 = 3;
										continue;
									}
									float height = base.PageWidget.Size.Height;
									array = new spr\u22BC[]
									{
										new spr\u22BC(rectangleF.X),
										new spr\u22BC(height - (rectangleF.Y + rectangleF.Height)),
										new spr\u22BC(rectangleF.X + rectangleF.Width),
										new spr\u22BC(height - rectangleF.Y)
									};
									spr_u1C3E = base.Dictionary;
									num2 = 4;
									continue;
								}
								case 2:
									goto IL_00A7;
								case 3:
									goto IL_0083;
								case 4:
									if (!spr_u1C3E.ᜆ(PdfNamedAction.b("\ude8b\ueb8d\uf38f\ue691", num)))
									{
										num2 = 0;
										continue;
									}
									goto IL_016E;
								}
								goto IL_005A;
							}
							IL_0155:
							spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
							num2 = 2;
						}
					}
					IL_0083:
					throw new ArgumentNullException(PdfNamedAction.b("ﺋ\ueb8d\uf38f\ue691\uf593\uf895ﾗ\uf699鍊", num));
					IL_00A7:
					IL_016E:
					spr_u1C3E.ᜀ(PdfNamedAction.b("\ude8b\ueb8d\uf38f\ue691", num), array);
					base.Changed = true;
					return;
				}
				}
			}
		}

		/// <summary>
		/// Gets or sets the annotation's border.
		/// </summary>
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x000999D0 File Offset: 0x000989D0
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x00099A14 File Offset: 0x00098A14
		public new PdfAnnotationBorder Border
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
				return this.ᜃ();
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
				base.Border = value;
				base.Changed = true;
			}
		}

		/// <summary>
		/// Gets or sets the location.
		/// </summary>
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00099A60 File Offset: 0x00098A60
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x00099AAC File Offset: 0x00098AAC
		public new PointF Location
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
				return this.Bounds.Location;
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
				this.Bounds = new RectangleF(value, this.Bounds.Size);
			}
		}

		/// <summary>
		/// Gets or sets the size.
		/// </summary>
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x00099B04 File Offset: 0x00098B04
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x00099B50 File Offset: 0x00098B50
		public new SizeF Size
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
				return this.Bounds.Size;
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
				this.Bounds = new RectangleF(this.Bounds.Location, value);
			}
		}

		/// <summary>
		/// Gets or sets the annotation flags.
		/// </summary>
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00099BA8 File Offset: 0x00098BA8
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x00099BEC File Offset: 0x00098BEC
		public PdfAnnotationFlags AnnotationFlags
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
				return this.ᜀ();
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
				base.Flags = value;
				base.Changed = true;
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00099C38 File Offset: 0x00098C38
		private string ᜄ()
		{
			int num = 4;
			if (base.Dictionary.ᜆ(PdfNamedAction.b("솁\ueb83\ue885ﲇ\uef89\ue28b揄\ue38f", num)))
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0048;
					}
				}
				IL_0048:
				if (true)
				{
				}
				if (false)
				{
				}
				sprᡧ sprᡧ = base.Dictionary.ᜈ(PdfNamedAction.b("솁\ueb83\ue885ﲇ\uef89\ue28b揄\ue38f", num)) as sprᡧ;
				string text = sprᡧ.ᜋ().ToString();
				return text.Trim(new char[] { '/' });
			}
			return PdfNamedAction.b("ꊁ", num);
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00099CEC File Offset: 0x00098CEC
		private new RectangleF ᜀ(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 3;
			spr\u2077 spr_u;
			for (;;)
			{
				spr_u = null;
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (A_0.ᜆ(PdfNamedAction.b("쪀\uea82\ue184\uf486", num)))
						{
							num2 = 1;
							continue;
						}
						num2 = 7;
						continue;
					case 1:
					{
						spr\u1C3E spr_u1C3E = base.ᜁ(A_0, A_1);
						num2 = 2;
						continue;
					}
					case 2:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("펀\ue682\ue684\uf386", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_014B;
					}
					case 3:
						spr_u = A_1.ᜄ(A_0.ᜈ(PdfNamedAction.b("펀\ue682\ue684\uf386", num))) as spr\u2077;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C6;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 4:
						goto IL_0149;
					case 5:
					{
						spr\u1C3E spr_u1C3E;
						spr_u = A_1.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("펀\ue682\ue684\uf386", num))) as spr\u2077;
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_00C6;
					case 7:
						if (A_0.ᜆ(PdfNamedAction.b("펀\ue682\ue684\uf386", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_014B;
					}
					break;
				}
			}
			IL_00C6:
			IL_0149:
			IL_014B:
			return spr_u.ᜃ();
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00099E4C File Offset: 0x00098E4C
		private PdfAnnotationBorder ᜃ()
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				PdfAnnotationBorder pdfAnnotationBorder;
				for (;;)
				{
					pdfAnnotationBorder = null;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u2077 spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("쉿\ued81\uf683\ue285\ued87\uf889", num)) as spr\u2077;
							float num3 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
							float num4 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
							float num5 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
							pdfAnnotationBorder = new PdfAnnotationBorder(num3, num4, num5);
							pdfAnnotationBorder.Width = num5;
							pdfAnnotationBorder.HorizontalRadius = num3;
							pdfAnnotationBorder.VerticalRadius = num4;
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						case 1:
							return pdfAnnotationBorder;
						case 2:
							if (!base.Dictionary.ᜆ(PdfNamedAction.b("쉿\ued81\uf683\ue285\ued87\uf889", num)))
							{
								return pdfAnnotationBorder;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return pdfAnnotationBorder;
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
				return pdfAnnotationBorder;
			}
			}
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00099F6C File Offset: 0x00098F6C
		private PdfRGBColor ᜂ()
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				spr\u2077 spr_u;
				for (;;)
				{
					PdfColorSpace pdfColorSpace = PdfColorSpace.RGB;
					spr_u = null;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00BA;
						case 1:
							IL_0069:
							spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("캌", num)) as spr\u2077;
							num2 = 2;
							continue;
						case 2:
							goto IL_00BA;
						case 3:
							if (true)
							{
							}
							if (base.Dictionary.ᜆ(PdfNamedAction.b("캌", num)))
							{
								num2 = 1;
								continue;
							}
							spr_u = this.ᜃ.ᜀ(pdfColorSpace);
							num2 = 0;
							continue;
						}
						break;
						IL_00BA:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0069;
						default:
							goto IL_00D0;
						}
					}
				}
				IL_00D0:
				if (false)
				{
				}
				float num3 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
				float num4 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
				float num5 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
				PdfRGBColor pdfRGBColor = new PdfRGBColor(num3, num4, num5);
				return pdfRGBColor;
			}
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x0009A094 File Offset: 0x00099094
		private PdfNewPage ᜁ()
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				PdfPageBase pdfPageBase;
				PdfNewPage pdfNewPage;
				for (;;)
				{
					pdfPageBase = base.PageWidget;
					int num2 = 10;
					for (;;)
					{
						spr\u2586 spr_u;
						spr\u1C3E spr_u1C3E2;
						switch (num2)
						{
						case 0:
						{
							spr_u = base.CrossTable.ᜍ() as spr\u2586;
							spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
							num2 = 6;
							continue;
						}
						case 1:
							if (spr_u1C3E2 != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_02CD;
						case 2:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("\udf8e", num)))
							{
								num2 = 9;
								continue;
							}
							spr\u1A7C spr_u1A7C = base.CrossTable.ᜃ(spr_u1C3E);
							IEnumerator enumerator = spr_u.Pages.GetEnumerator();
							num2 = 7;
							continue;
						}
						case 3:
						{
							spr\u1C3E spr_u1C3E = base.Dictionary;
							num2 = 4;
							continue;
						}
						case 4:
							goto IL_032A;
						case 5:
							goto IL_0240;
						case 6:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E == null)
							{
								num2 = 3;
								continue;
							}
							goto IL_032A;
						}
						case 7:
							try
							{
								num2 = 12;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 5;
										continue;
									case 2:
									{
										spr\u1A7C spr_u1A7C;
										spr\u1736 spr_u2;
										if (spr\u1A7C.ᜁ(spr_u2.ᜁ(), spr_u1A7C))
										{
											num2 = 11;
											continue;
										}
										int num3;
										num3++;
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_01C7;
										default:
											if (false)
											{
											}
											num2 = 3;
											continue;
										}
										break;
									}
									case 3:
										goto IL_01C7;
									case 4:
									{
										int num3 = 0;
										num2 = 7;
										continue;
									}
									case 5:
										goto IL_01D8;
									case 6:
									{
										int num3;
										spr\u2077 spr_u3;
										if (num3 >= spr_u3.ᜈ())
										{
											num2 = 1;
											continue;
										}
										spr\u1736 spr_u2 = spr_u3.ᜂ(num3) as spr\u1736;
										num2 = 2;
										continue;
									}
									case 7:
										goto IL_00D8;
									case 8:
									{
										spr\u2077 spr_u3;
										if (spr_u3 != null)
										{
											num2 = 4;
											continue;
										}
										break;
									}
									case 9:
										goto IL_0194;
									case 10:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 0;
											continue;
										}
										PdfPageWidget pdfPageWidget = (PdfPageWidget)enumerator.Current;
										spr\u2077 spr_u3 = pdfPageWidget.ᜃ();
										num2 = 8;
										continue;
									}
									case 11:
									{
										PdfPageWidget pdfPageWidget;
										pdfPageBase = pdfPageWidget;
										pdfNewPage = pdfPageBase as PdfNewPage;
										num2 = 9;
										continue;
									}
									}
									IL_00B8:
									num2 = 10;
									continue;
									goto IL_00B8;
									IL_00D8:
									num2 = 6;
									continue;
									IL_01C7:
									goto IL_00D8;
								}
								IL_0194:
								goto IL_0360;
								IL_01D8:
								goto IL_02CD;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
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
											goto IL_0225;
										case 1:
											disposable.Dispose();
											num2 = 2;
											continue;
										case 2:
											goto IL_0223;
										}
										break;
									}
								}
								IL_0223:
								IL_0225:;
							}
							goto IL_0226;
						case 8:
							goto IL_0226;
						case 9:
						{
							spr\u1C3E spr_u1C3E;
							spr\u23E2 spr_u23E = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("\udf8e", num)));
							spr_u1C3E2 = spr_u23E as spr\u1C3E;
							num2 = 1;
							continue;
						}
						case 10:
							if (pdfPageBase == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_02CD;
						}
						break;
						IL_0226:
						pdfPageBase = spr_u.Pages.ᜄ(spr_u1C3E2);
						num2 = 5;
						continue;
						IL_032A:
						num2 = 2;
					}
				}
				IL_0240:
				IL_02CD:
				return pdfPageBase as PdfNewPage;
				IL_0360:
				if (true)
				{
				}
				return pdfNewPage;
			}
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x0009A428 File Offset: 0x00099428
		private new PdfAnnotationFlags ᜀ()
		{
			int num = 13;
			PdfAnnotationFlags pdfAnnotationFlags;
			for (;;)
			{
				IL_0041:
				pdfAnnotationFlags = PdfAnnotationFlags.Default;
				int num2 = 0;
				for (;;)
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
						switch (num2)
						{
						case 0:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("춊", num)))
							{
								goto IL_0066;
							}
							return pdfAnnotationFlags;
						case 1:
						{
							spr\u22BC spr_u22BC = PdfAnnotationWidget.ᜀ(base.Dictionary, this.ᜂ, PdfNamedAction.b("춊", num), false) as spr\u22BC;
							pdfAnnotationFlags = (PdfAnnotationFlags)spr_u22BC.ᜀ();
							num2 = 2;
							continue;
						}
						case 2:
							return pdfAnnotationFlags;
						}
						goto IL_0041;
					}
					IL_0066:
					num2 = 1;
				}
			}
			return pdfAnnotationFlags;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0009A4EC File Offset: 0x000994EC
		internal PdfStyledAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1)
		{
			this.ᜁ = A_0;
			this.ᜂ = A_1;
		}

		// Token: 0x040005F2 RID: 1522
		private new PdfSound ᜀ;

		// Token: 0x040005F3 RID: 1523
		private new spr\u1C3E ᜁ;

		// Token: 0x040005F4 RID: 1524
		private spr\u202B ᜂ;

		// Token: 0x040005F5 RID: 1525
		private string[] \u2593\u0085\u008B\u0096;

		// Token: 0x040005F6 RID: 1526
		private PdfRGBColor ᜃ;

		// Token: 0x040005F7 RID: 1527
		private bool[] \u2460\u008A\u0087\u0087;

		// Token: 0x040005F8 RID: 1528
		private bool \u25D9\u009C\u00A2\u00AD;

		// Token: 0x040005F9 RID: 1529
		private long[] \u2593\u009E\u0099\u0082;

		// Token: 0x040005FA RID: 1530
		private float \u25D8\u00A8\u0093\u009A;

		// Token: 0x040005FB RID: 1531
		private int \u2609\u00A9\u0084\u009A;

		// Token: 0x040005FC RID: 1532
		private string ᜄ;
	}
}
