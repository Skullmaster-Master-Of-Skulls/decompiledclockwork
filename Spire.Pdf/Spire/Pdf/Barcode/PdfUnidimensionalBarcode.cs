using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents the Base class for all the Single dimensional barcodes
	/// </summary>
	// Token: 0x02000D76 RID: 3446
	public abstract class PdfUnidimensionalBarcode : PdfBarcode
	{
		/// <summary>
		/// Initializes the new instance of 
		/// </summary>
		// Token: 0x06006728 RID: 26408 RVA: 0x00533B0C File Offset: 0x00532B0C
		public PdfUnidimensionalBarcode()
		{
			this.ᜃ = '\0';
			this.ᜄ = '\0';
			this.ᜉ = 1f;
			this.ᜊ = 5f;
			this.ᜂ = new PdfFont(PdfFontFamily.Helvetica, 8f);
			this.ᜁ = TextLocation.Bottom;
			this.ᜋ = PdfBarcodeTextAlignment.Center;
			this.ᜌ = true;
			this.ᜈ = false;
		}

		/// <summary>
		/// Gets or sets the Text font.
		/// </summary>
		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06006729 RID: 26409 RVA: 0x00533B88 File Offset: 0x00532B88
		// (set) Token: 0x0600672A RID: 26410 RVA: 0x00533BCC File Offset: 0x00532BCC
		public PdfFontBase Font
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets the text display location. 
		/// </summary>
		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x0600672B RID: 26411 RVA: 0x00533C10 File Offset: 0x00532C10
		// (set) Token: 0x0600672C RID: 26412 RVA: 0x00533C54 File Offset: 0x00532C54
		public TextLocation TextDisplayLocation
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
				return this.ᜁ;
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// </summary>
		/// <remarks>The Default value is false.</remarks>
		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x0600672D RID: 26413 RVA: 0x00533C98 File Offset: 0x00532C98
		// (set) Token: 0x0600672E RID: 26414 RVA: 0x00533CDC File Offset: 0x00532CDC
		public bool ShowCheckDigit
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to enable to check digit calculation in the generated barcode or not.
		/// </summary>
		/// <remarks>The Default value is True.</remarks>
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x0600672F RID: 26415 RVA: 0x00533D20 File Offset: 0x00532D20
		// (set) Token: 0x06006730 RID: 26416 RVA: 0x00533D64 File Offset: 0x00532D64
		public bool EnableCheckDigit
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
				return this.ᜈ;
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
				this.ᜈ = value;
			}
		}

		/// <summary>
		/// Gets or sets the gap between the barcode and the displayed text.
		/// </summary>
		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06006731 RID: 26417 RVA: 0x00533DA8 File Offset: 0x00532DA8
		// (set) Token: 0x06006732 RID: 26418 RVA: 0x00533DEC File Offset: 0x00532DEC
		public float BarcodeToTextGapHeight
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
				return this.ᜊ;
			}
			set
			{
				int num = 4;
				while (value >= 0f)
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
						this.ᜊ = value;
						return;
					}
				}
				throw new PdfBarcodeException(PdfNamedAction.b("횁\ue183ﺅﲇꪉ\uf88b\ue18d낏\uf091\uf593\ue495ﮗ\uf599\uf89bﮝ肟얡얣횥袧즩춫삭\udeaf\uddb1삳隵\udab7\udfb9鲻킽ꖿꗁꗃ닅ꇇ볉꧋\ue0cd", num));
			}
		}

		/// <summary>
		/// Gets or sets the alignment of the text displayed on the barcode.
		/// </summary>
		/// <remarks>Default value is Center.</remarks>
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06006733 RID: 26419 RVA: 0x00533E58 File Offset: 0x00532E58
		// (set) Token: 0x06006734 RID: 26420 RVA: 0x00533E9C File Offset: 0x00532E9C
		public PdfBarcodeTextAlignment TextAlignment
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
				return this.ᜋ;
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
				this.ᜋ = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [encode start stop symbols].
		/// </summary>
		/// <value>
		/// <c>true</c> if [encode start stop symbols]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06006735 RID: 26421 RVA: 0x00533EE0 File Offset: 0x00532EE0
		// (set) Token: 0x06006736 RID: 26422 RVA: 0x00533F24 File Offset: 0x00532F24
		public bool EncodeStartStopSymbols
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
				return this.ᜌ;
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
				this.ᜌ = value;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06006737 RID: 26423 RVA: 0x00533F68 File Offset: 0x00532F68
		// (set) Token: 0x06006738 RID: 26424 RVA: 0x00533FAC File Offset: 0x00532FAC
		internal Hashtable BarcodeSymbols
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
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06006739 RID: 26425 RVA: 0x00533FF0 File Offset: 0x00532FF0
		// (set) Token: 0x0600673A RID: 26426 RVA: 0x00534034 File Offset: 0x00533034
		internal char StartSymbol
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
				return this.ᜃ;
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
				this.ᜃ = value;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x0600673B RID: 26427 RVA: 0x00534078 File Offset: 0x00533078
		// (set) Token: 0x0600673C RID: 26428 RVA: 0x005340BC File Offset: 0x005330BC
		internal char StopSymbol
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
				this.ᜄ = value;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x0600673D RID: 26429 RVA: 0x00534100 File Offset: 0x00533100
		// (set) Token: 0x0600673E RID: 26430 RVA: 0x00534144 File Offset: 0x00533144
		internal string ValidatorExpression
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
				this.ᜅ = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x0600673F RID: 26431 RVA: 0x00534188 File Offset: 0x00533188
		// (set) Token: 0x06006740 RID: 26432 RVA: 0x005341CC File Offset: 0x005331CC
		internal float IntercharacterGap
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
				return this.ᜉ;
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
				this.ᜉ = value;
			}
		}

		/// <summary>
		/// Draws the barcode on the  at the specified location.
		/// </summary>
		/// <param name="page">The pdf page.</param>
		/// <param name="location">The barcode location.</param>
		// Token: 0x06006741 RID: 26433 RVA: 0x00534210 File Offset: 0x00533210
		public virtual void Draw(PdfPageBase page, PointF location)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = base.Text;
					int num2 = 42;
					for (;;)
					{
						float num3;
						float num4;
						RectangleF rectangleF;
						float num5;
						string text2;
						float num6;
						SizeF sizeF;
						float num7;
						int num10;
						string text3;
						int num11;
						string text4;
						switch (num2)
						{
						case 0:
							if (this.ᜋ == PdfBarcodeTextAlignment.Left)
							{
								num2 = 28;
								continue;
							}
							num2 = 12;
							continue;
						case 1:
						{
							base.Text = base.Text.Trim(new char[] { this.ᜃ });
							base.Text = base.Text.Trim(new char[] { this.ᜄ });
							PdfStringFormat pdfStringFormat = new PdfStringFormat((PdfTextAlignment)this.ᜋ);
							Color color = Color.FromArgb((int)base.TextColor.A, (int)base.TextColor.R, (int)base.TextColor.G, (int)base.TextColor.B);
							PdfBrush pdfBrush = new PdfSolidBrush(color);
							num2 = 0;
							continue;
						}
						case 2:
							goto IL_0A60;
						case 3:
							if (this.ᜄ != '\0')
							{
								num2 = 11;
								continue;
							}
							goto IL_0197;
						case 4:
							goto IL_05A5;
						case 5:
							num2 = 31;
							continue;
						case 6:
							goto IL_0A60;
						case 7:
							if (this.ᜁ == TextLocation.Top)
							{
								num2 = 8;
								continue;
							}
							num3 = location.Y + base.QuietZone.Top;
							num2 = 27;
							continue;
						case 8:
							num3 = location.Y;
							num2 = 38;
							continue;
						case 9:
							if (this.ᜁ == TextLocation.Bottom)
							{
								num2 = 10;
								continue;
							}
							goto IL_0B26;
						case 10:
							num4 += this.ᜊ + 10f;
							rectangleF = new RectangleF(location, new SizeF(num5, num4));
							num2 = 34;
							continue;
						case 11:
							text2 = this.ᜃ.ToString() + text2 + this.ᜄ.ToString();
							num2 = 46;
							continue;
						case 12:
							if (this.ᜋ == PdfBarcodeTextAlignment.Right)
							{
								num2 = 40;
								continue;
							}
							goto IL_046A;
						case 13:
							goto IL_0134;
						case 14:
							if (text2.Length == 0)
							{
								num2 = 51;
								continue;
							}
							num2 = 21;
							continue;
						case 15:
							goto IL_05A5;
						case 16:
							goto IL_05A0;
						case 17:
							if (this.ᜁ == TextLocation.Top)
							{
								num2 = 53;
								continue;
							}
							goto IL_0A37;
						case 18:
						{
							RectangleF rectangleF2 = new RectangleF(new PointF(num6, location.Y + base.QuietZone.Top - this.ᜊ - sizeF.Height), new SizeF(num7, sizeF.Height));
							PdfStringFormat pdfStringFormat;
							PdfBrush pdfBrush;
							page.Canvas.DrawString(base.Text, this.Font, pdfBrush, rectangleF2, pdfStringFormat);
							num2 = 52;
							continue;
						}
						case 19:
							num2 = 3;
							continue;
						case 20:
							if (true)
							{
							}
							try
							{
								num2 = 3;
								for (;;)
								{
									int num8;
									switch (num2)
									{
									case 0:
										num6 += this.IntercharacterGap;
										num2 = 1;
										continue;
									case 2:
									{
										IDictionaryEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 10;
											continue;
										}
										DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
										spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
										num2 = 5;
										continue;
									}
									case 4:
									{
										spr\u24FC spr_u24FC;
										byte[] array = spr_u24FC.ᜁ();
										num8 = 0;
										num2 = 15;
										continue;
									}
									case 5:
									{
										spr\u24FC spr_u24FC;
										char c;
										if (spr_u24FC.ᜀ() == c)
										{
											num2 = 4;
											continue;
										}
										break;
									}
									case 6:
									{
										if (num8 % 2 == 0)
										{
											num2 = 11;
											continue;
										}
										float num9;
										num6 += num9;
										num2 = 9;
										continue;
									}
									case 7:
									{
										byte[] array;
										if (num8 >= array.Length)
										{
											num2 = 12;
											continue;
										}
										float num9 = (float)array[num8] * base.NarrowBarWidth;
										RectangleF rectangleF3 = new RectangleF(num6, num3, num9, base.BarHeight);
										num2 = 6;
										continue;
									}
									case 8:
										goto IL_0312;
									case 9:
										goto IL_03AD;
									case 10:
										num2 = 14;
										continue;
									case 11:
									{
										RectangleF rectangleF3;
										num6 += this.PaintRectangle(page, rectangleF3);
										num2 = 13;
										continue;
									}
									case 12:
										num2 = 16;
										continue;
									case 13:
										goto IL_03AD;
									case 14:
										goto IL_0400;
									case 15:
										goto IL_0312;
									case 16:
									{
										byte[] array;
										if (array.Length % 2 != 0)
										{
											num2 = 0;
											continue;
										}
										break;
									}
									}
									goto IL_0285;
									IL_0312:
									num2 = 7;
									continue;
									IL_0387:
									num2 = 2;
									continue;
									IL_0285:
									goto IL_0387;
									IL_03AD:
									num8++;
									num2 = 8;
								}
								IL_0400:
								goto IL_0B7F;
							}
							finally
							{
								for (;;)
								{
									IDictionaryEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num2 = 1;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_0469;
											default:
												if (false)
												{
												}
												disposable.Dispose();
												num2 = 2;
												continue;
											}
											break;
										case 1:
											if (disposable != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_0469;
										case 2:
											goto IL_0467;
										}
										break;
									}
								}
								IL_0467:
								IL_0469:;
							}
							goto IL_046A;
							IL_0B7F:
							num10++;
							num2 = 54;
							continue;
						case 21:
							if (this.ᜌ)
							{
								num2 = 5;
								continue;
							}
							goto IL_0197;
						case 22:
							num2 = 14;
							continue;
						case 23:
							goto IL_084D;
						case 24:
							goto IL_06FF;
						case 25:
						{
							if (this.ᜁ == TextLocation.Top)
							{
								num2 = 18;
								continue;
							}
							RectangleF rectangleF4 = default(RectangleF);
							rectangleF4 = new RectangleF(new PointF(num6, location.Y + base.QuietZone.Top + this.ᜊ + base.BarHeight), new SizeF(num7, sizeF.Height));
							PdfStringFormat pdfStringFormat;
							PdfBrush pdfBrush;
							page.Canvas.DrawString(base.Text, this.Font, pdfBrush, rectangleF4, pdfStringFormat);
							num2 = 16;
							continue;
						}
						case 26:
							goto IL_012F;
						case 27:
							goto IL_0797;
						case 28:
							num6 = rectangleF.Left + base.QuietZone.Left;
							num7 = rectangleF.Width;
							num2 = 50;
							continue;
						case 29:
							if (this.ᜁ != TextLocation.None)
							{
								num2 = 1;
								continue;
							}
							goto IL_0B96;
						case 30:
							num5 -= this.ᜉ * (float)text2.Length;
							num2 = 35;
							continue;
						case 31:
							if (this.ᜃ != '\0')
							{
								num2 = 19;
								continue;
							}
							goto IL_0197;
						case 32:
							num5 -= this.ᜉ * (float)(base.ExtendedText.Length - base.Text.Length);
							num2 = 15;
							continue;
						case 33:
							if (base.ExtendedText.Length > 0)
							{
								num2 = 32;
								continue;
							}
							num5 -= this.ᜉ;
							num2 = 4;
							continue;
						case 34:
							goto IL_0B26;
						case 35:
							goto IL_05A5;
						case 36:
						{
							if (num10 >= text3.Length)
							{
								num2 = 39;
								continue;
							}
							char c = text3[num10];
							IDictionaryEnumerator enumerator = this.BarcodeSymbols.GetEnumerator();
							num2 = 20;
							continue;
						}
						case 37:
							if (!this.continuous)
							{
								num2 = 30;
								continue;
							}
							num2 = 33;
							continue;
						case 38:
							goto IL_0797;
						case 39:
							num2 = 29;
							continue;
						case 40:
							num6 = rectangleF.Left;
							num7 = rectangleF.Width - base.QuietZone.Right;
							num2 = 6;
							continue;
						case 41:
							goto IL_084D;
						case 42:
							if (!this.Validate(base.Text))
							{
								num2 = 26;
								continue;
							}
							text2 = this.GetTextToEncode();
							num6 = 0f;
							num7 = 0f;
							num3 = 0f;
							num2 = 49;
							continue;
						case 43:
							goto IL_0A37;
						case 44:
							num2 = 37;
							continue;
						case 45:
							if (this.ᜁ == TextLocation.None)
							{
								num2 = 47;
								continue;
							}
							goto IL_0134;
						case 46:
							goto IL_0197;
						case 47:
							rectangleF = new RectangleF(location, new SizeF(num5, num4));
							num2 = 13;
							continue;
						case 48:
						{
							if (num11 >= text4.Length)
							{
								num2 = 44;
								continue;
							}
							char c2 = text4[num11];
							num5 += this.GetCharWidth(c2) + this.ᜉ;
							num11++;
							num2 = 23;
							continue;
						}
						case 49:
							if (text2 != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_0A86;
						case 50:
							goto IL_0A60;
						case 51:
							goto IL_0ABD;
						case 52:
							goto IL_0B24;
						case 53:
						{
							PointF pointF = location;
							location.Y += this.ᜊ + 10f;
							num4 += this.ᜊ + 10f;
							rectangleF = new RectangleF(pointF, new SizeF(num5, num4));
							num2 = 43;
							continue;
						}
						case 54:
							goto IL_06FF;
						}
						break;
						IL_0134:
						PdfBrush pdfBrush2;
						page.Canvas.DrawRectangle(pdfBrush2, rectangleF);
						base.Bounds = rectangleF;
						num6 = base.QuietZone.Left + rectangleF.Left;
						num3 = 0f + rectangleF.Top;
						num2 = 7;
						continue;
						IL_0197:
						sizeF = this.Font.MeasureString(base.Text);
						num5 = base.QuietZone.Left + base.QuietZone.Right;
						text4 = text2;
						num11 = 0;
						num2 = 41;
						continue;
						IL_046A:
						num6 = rectangleF.Left + base.QuietZone.Left;
						num7 = rectangleF.Width - (base.QuietZone.Right + base.QuietZone.Left);
						num2 = 2;
						continue;
						IL_05A5:
						num4 = base.QuietZone.Top + base.QuietZone.Bottom + base.BarHeight;
						Color color2 = Color.FromArgb((int)base.BackColor.A, (int)base.BackColor.R, (int)base.BackColor.G, (int)base.BackColor.B);
						pdfBrush2 = new PdfSolidBrush(color2);
						rectangleF = default(RectangleF);
						num2 = 17;
						continue;
						IL_06FF:
						num2 = 36;
						continue;
						IL_0797:
						text3 = text2;
						num10 = 0;
						num2 = 24;
						continue;
						IL_084D:
						num2 = 48;
						continue;
						IL_0A37:
						num2 = 9;
						continue;
						IL_0A60:
						num2 = 25;
						continue;
						IL_0B26:
						num2 = 45;
					}
				}
				IL_012F:
				throw new PdfBarcodeException(PdfNamedAction.b("즉\ue48b\uef8d\ue28f\uf391\uf793\ue295ﶗ\ue899\uef9b뺝쾟쒡蒣\ue4a5즧\ud8a9쾫솭풯ힱ钳\ue2b5\uddb7승좻麽ꎿꏁ\uaac3\ue6c5ꛇꗉ룋\ueecd닏럑\uf4d3ꗕ귗\uaad9곛뇝鋟雡臣若죧裩闫컭蓯髱鷳藵\ud8f7飹鷻賽揿洁怃挅⠇礉簋欍猏笑爓缕笗笙栛眝伟䰡ਣ", num));
				IL_05A0:
				goto IL_0B96;
				IL_0A86:
				throw new PdfBarcodeException(PdfNamedAction.b("좉\ued8bﲍ\uf38f\ufd91\uf093\uf395뢗캙鍊\ue69d풟芡잣장욧쒩쎫\udaad邯킱톳隵횷쾹킻튽\ue0bf귁뛃\ue6c5귇Ꟊ볋뫍ꧏﳑ", num));
				IL_0ABD:
				goto IL_0A86;
				IL_0B24:
				IL_0B96:
				base.Text = text;
				return;
			}
			}
		}

		/// <summary>
		/// Exports the barcode as image.
		/// <returns>The barcode image.</returns>
		/// </summary>
		// Token: 0x06006742 RID: 26434 RVA: 0x00534DD8 File Offset: 0x00533DD8
		public Image ToImage()
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				string text;
				PdfBarcodeQuietZones quietZone;
				Bitmap bitmap;
				for (;;)
				{
					PointF empty = PointF.Empty;
					text = base.Text;
					this.isCheckDigitAdded = false;
					quietZone = base.QuietZone;
					int num2 = 3;
					for (;;)
					{
						RectangleF rectangleF;
						float num3;
						float num4;
						float num5;
						float num6;
						int num7;
						string text2;
						string text3;
						float num8;
						Graphics graphics;
						Font font;
						SolidBrush solidBrush;
						char c;
						IDictionaryEnumerator enumerator;
						SizeF sizeF;
						int num11;
						string text4;
						switch (num2)
						{
						case 0:
							goto IL_0217;
						case 1:
							if (this.StartSymbol != '\0')
							{
								num2 = 22;
								continue;
							}
							goto IL_02C9;
						case 2:
							goto IL_0B7A;
						case 3:
							if (!this.Validate(base.Text))
							{
								num2 = 21;
								continue;
							}
							num2 = 61;
							continue;
						case 4:
							if (true)
							{
							}
							num3 = rectangleF.Left;
							num4 = rectangleF.Width - base.QuietZone.Right;
							num2 = 40;
							continue;
						case 5:
							goto IL_0C32;
						case 6:
							base.NarrowBarWidth = 1f;
							num2 = 30;
							continue;
						case 7:
						{
							base.Text = base.Text.Trim(new char[] { this.ᜃ });
							base.Text = base.Text.Trim(new char[] { this.ᜄ });
							StringFormat stringFormat = new StringFormat();
							stringFormat.LineAlignment = StringAlignment.Center;
							num2 = 60;
							continue;
						}
						case 8:
							num2 = 19;
							continue;
						case 9:
						{
							PointF pointF = empty;
							empty.Y += this.BarcodeToTextGapHeight + 10f;
							num5 += this.BarcodeToTextGapHeight + 10f;
							rectangleF = new RectangleF(pointF, new SizeF(num6, num5));
							num2 = 14;
							continue;
						}
						case 10:
							goto IL_0449;
						case 11:
						{
							StringFormat stringFormat;
							stringFormat.Alignment = StringAlignment.Near;
							num2 = 29;
							continue;
						}
						case 12:
						{
							StringFormat stringFormat;
							stringFormat.Alignment = StringAlignment.Far;
							num2 = 46;
							continue;
						}
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06DA;
							default:
								if (false)
								{
								}
								goto IL_0389;
							}
							break;
						case 14:
							goto IL_0605;
						case 15:
							if (num7 >= text2.Length)
							{
								num2 = 36;
								continue;
							}
							goto IL_06DA;
						case 16:
							goto IL_0605;
						case 17:
							goto IL_0C98;
						case 18:
							if (text3 != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0219;
						case 19:
							if (text3.Length == 0)
							{
								num2 = 0;
								continue;
							}
							num2 = 57;
							continue;
						case 20:
							if (this.TextDisplayLocation == TextLocation.None)
							{
								num2 = 39;
								continue;
							}
							goto IL_04BB;
						case 21:
							goto IL_0168;
						case 22:
							num2 = 56;
							continue;
						case 23:
							if (this.TextDisplayLocation == TextLocation.Top)
							{
								num2 = 32;
								continue;
							}
							num8 = empty.Y + base.QuietZone.Top;
							num2 = 53;
							continue;
						case 24:
							goto IL_0449;
						case 25:
							goto IL_02C9;
						case 26:
							goto IL_04BB;
						case 27:
							if (this.TextAlignment == PdfBarcodeTextAlignment.Left)
							{
								num2 = 44;
								continue;
							}
							num2 = 51;
							continue;
						case 28:
							num5 += this.BarcodeToTextGapHeight + 10f;
							rectangleF = new RectangleF(empty, new SizeF(num6, num5));
							num2 = 16;
							continue;
						case 29:
							goto IL_0A65;
						case 30:
							goto IL_01BE;
						case 31:
							goto IL_0605;
						case 32:
							num8 = empty.Y + base.QuietZone.Top;
							num2 = 59;
							continue;
						case 33:
							if (this.TextDisplayLocation == TextLocation.Top)
							{
								num2 = 9;
								continue;
							}
							num2 = 62;
							continue;
						case 34:
						{
							RectangleF rectangleF2;
							rectangleF2.Y = ((rectangleF2.Y < 0f) ? 0f : rectangleF2.Y);
							StringFormat stringFormat;
							graphics.DrawString(base.Text, font, solidBrush, rectangleF2, stringFormat);
							num2 = 5;
							continue;
						}
						case 35:
							try
							{
								num2 = 4;
								for (;;)
								{
									int num9;
									switch (num2)
									{
									case 0:
									{
										byte[] array;
										if (array.Length % 2 != 0)
										{
											num2 = 7;
											continue;
										}
										break;
									}
									case 1:
										goto IL_07E3;
									case 2:
									{
										RectangleF rectangleF3;
										num3 += this.ᜀ(ref graphics, rectangleF3);
										num2 = 14;
										continue;
									}
									case 3:
									{
										spr\u24FC spr_u24FC;
										byte[] array = spr_u24FC.ᜁ();
										num9 = 0;
										num2 = 8;
										continue;
									}
									case 5:
									{
										byte[] array;
										if (num9 >= array.Length)
										{
											num2 = 6;
											continue;
										}
										float num10 = (float)array[num9] * base.NarrowBarWidth;
										RectangleF rectangleF3 = new RectangleF(num3, num8, num10, base.BarHeight);
										num2 = 13;
										continue;
									}
									case 6:
										num2 = 0;
										continue;
									case 7:
										num3 += this.IntercharacterGap;
										num2 = 11;
										continue;
									case 8:
										goto IL_07E3;
									case 9:
										num2 = 15;
										continue;
									case 10:
									{
										spr\u24FC spr_u24FC;
										if (spr_u24FC.ᜀ() == c)
										{
											num2 = 3;
											continue;
										}
										break;
									}
									case 12:
										goto IL_075B;
									case 13:
									{
										if (num9 % 2 == 0)
										{
											num2 = 2;
											continue;
										}
										float num10;
										num3 += num10;
										num2 = 12;
										continue;
									}
									case 14:
										goto IL_075B;
									case 15:
										goto IL_08D9;
									case 16:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 9;
											continue;
										}
										DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
										spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
										num2 = 10;
										continue;
									}
									}
									goto IL_0756;
									IL_075B:
									num9++;
									num2 = 1;
									continue;
									IL_07E3:
									num2 = 5;
									continue;
									IL_086A:
									num2 = 16;
									continue;
									IL_0756:
									goto IL_086A;
								}
								IL_08D9:;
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
												num2 = 2;
												continue;
											}
											goto IL_0923;
										case 1:
											goto IL_0921;
										case 2:
											disposable.Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								IL_0921:
								IL_0923:;
							}
							num7++;
							num2 = 47;
							continue;
						case 36:
							num2 = 42;
							continue;
						case 37:
							goto IL_0389;
						case 38:
						{
							RectangleF rectangleF2 = new RectangleF(new PointF(num3, empty.Y + base.QuietZone.Top - this.ᜊ - sizeF.Height), new SizeF(num4, sizeF.Height));
							num2 = 34;
							continue;
						}
						case 39:
							num5 -= sizeF.Height + this.BarcodeToTextGapHeight;
							num2 = 26;
							continue;
						case 40:
							goto IL_0B7A;
						case 41:
							goto IL_0B7A;
						case 42:
							if (this.TextDisplayLocation != TextLocation.None)
							{
								num2 = 7;
								continue;
							}
							goto IL_0C9A;
						case 43:
						{
							if (num11 >= text4.Length)
							{
								num2 = 45;
								continue;
							}
							char c2 = text4[num11];
							num6 += this.GetCharWidth(c2) + this.ᜉ;
							num11++;
							num2 = 13;
							continue;
						}
						case 44:
							num3 = rectangleF.Left + base.QuietZone.Left;
							num4 = rectangleF.Width;
							num2 = 41;
							continue;
						case 45:
							num2 = 58;
							continue;
						case 46:
							goto IL_0A65;
						case 47:
							goto IL_0938;
						case 48:
							goto IL_0A65;
						case 49:
							num2 = 1;
							continue;
						case 50:
							num6 -= this.ᜉ * (float)text3.Length;
							num2 = 24;
							continue;
						case 51:
							if (this.TextAlignment == PdfBarcodeTextAlignment.Right)
							{
								num2 = 4;
								continue;
							}
							num3 = rectangleF.Left + base.QuietZone.Left;
							num4 = rectangleF.Width - (base.QuietZone.Right + base.QuietZone.Left);
							num2 = 2;
							continue;
						case 52:
							text3 = this.StartSymbol.ToString() + text3 + this.StopSymbol.ToString();
							num2 = 25;
							continue;
						case 53:
							goto IL_06C3;
						case 54:
						{
							if (this.TextAlignment == PdfBarcodeTextAlignment.Right)
							{
								num2 = 12;
								continue;
							}
							StringFormat stringFormat;
							stringFormat.Alignment = StringAlignment.Center;
							num2 = 48;
							continue;
						}
						case 55:
							goto IL_0938;
						case 56:
							if (this.StopSymbol != '\0')
							{
								num2 = 52;
								continue;
							}
							goto IL_02C9;
						case 57:
							if (this.EncodeStartStopSymbols)
							{
								num2 = 49;
								continue;
							}
							goto IL_02C9;
						case 58:
							if (!this.continuous)
							{
								num2 = 50;
								continue;
							}
							num2 = 64;
							continue;
						case 59:
							goto IL_06C3;
						case 60:
							if (this.TextAlignment == PdfBarcodeTextAlignment.Left)
							{
								num2 = 11;
								continue;
							}
							num2 = 54;
							continue;
						case 61:
							if (base.NarrowBarWidth < 1f)
							{
								num2 = 6;
								continue;
							}
							goto IL_01BE;
						case 62:
							if (this.TextDisplayLocation == TextLocation.Bottom)
							{
								num2 = 28;
								continue;
							}
							rectangleF = new RectangleF(empty, new SizeF(num6, num5));
							num2 = 31;
							continue;
						case 63:
						{
							if (this.ᜁ == TextLocation.Top)
							{
								num2 = 38;
								continue;
							}
							RectangleF rectangleF4 = new RectangleF(new PointF(num3, empty.Y + base.QuietZone.Bottom + this.BarcodeToTextGapHeight + base.BarHeight - 2f), new SizeF(num4, sizeF.Height));
							StringFormat stringFormat;
							graphics.DrawString(base.Text, font, solidBrush, rectangleF4, stringFormat);
							num2 = 17;
							continue;
						}
						case 64:
							num6 -= ((base.ExtendedText.Length > 0) ? (this.ᜉ * (float)(base.ExtendedText.Length - base.Text.Length)) : this.ᜉ);
							num2 = 10;
							continue;
						}
						break;
						IL_01BE:
						text3 = this.GetTextToEncode();
						num3 = 0f;
						num4 = 0f;
						num8 = 0f;
						num2 = 18;
						continue;
						IL_02C9:
						font = new Font(this.Font.Name.ToString(), this.Font.Size);
						sizeF = this.Font.MeasureString(base.Text);
						sizeF.Height = (float)font.Height;
						num6 = base.QuietZone.Left + base.QuietZone.Right;
						text4 = text3;
						num11 = 0;
						num2 = 37;
						continue;
						IL_0389:
						num2 = 43;
						continue;
						IL_0449:
						num5 = base.QuietZone.Top + base.QuietZone.Bottom + base.BarHeight + sizeF.Height + this.BarcodeToTextGapHeight;
						num2 = 20;
						continue;
						IL_04BB:
						Color color = Color.FromArgb(base.BackColor.ToArgb());
						new PdfSolidBrush(color);
						bitmap = new Bitmap((int)num6, (int)num5, PixelFormat.Format32bppRgb);
						graphics = Graphics.FromImage(bitmap);
						graphics.FillRectangle(Brushes.White, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
						rectangleF = default(RectangleF);
						num2 = 33;
						continue;
						IL_0605:
						Color.FromArgb(base.BackColor.ToArgb());
						Brush brush = new SolidBrush(color);
						graphics.FillRectangle(brush, rectangleF);
						base.Bounds = rectangleF;
						num3 = base.QuietZone.Left + rectangleF.Left;
						num8 = 0f + rectangleF.Top;
						num2 = 23;
						continue;
						IL_06C3:
						text2 = text3;
						num7 = 0;
						num2 = 55;
						continue;
						IL_06DA:
						c = text2[num7];
						enumerator = this.BarcodeSymbols.GetEnumerator();
						num2 = 35;
						continue;
						IL_0938:
						num2 = 15;
						continue;
						IL_0A65:
						Color color2 = Color.FromArgb(base.TextColor.ToArgb());
						solidBrush = new SolidBrush(color2);
						num2 = 27;
						continue;
						IL_0B7A:
						num2 = 63;
					}
				}
				IL_0168:
				throw new PdfBarcodeException(PdfNamedAction.b("㵽\ue87f\ue381\uf683\ue785\ueb87ﺉ\ue98bﲍ\ue38f늑ﮓ\uf095뢗\ud899ﶛ\uec9d쎟춡삣쎥袧ﺩ즫횭쒯銱ힳힵ횷骹튻톽뒿\ue2c1ꛃꏅ\ue8c7막맋뻍ꃏ뷑ꛓꋕ뷗뻙ﳛ볝駟싡郣軥臧駩쳫賭釯胱音駵鳷鿹\udcfb跽烿朁會漅渇按漋漍搏笑笓砕㘗", num));
				IL_0217:
				IL_0219:
				throw new PdfBarcodeException(PdfNamedAction.b("㱽\ue17f\uf081\ue783\ue985\uec87\uef89겋\uda8d\uf58f\uea91\ue093뚕ﮗﮙ\uf29b\uf09d쾟횡蒣쒥춧誩슫\udbad\udcaf\udeb1钳\ud9b5쪷骹\ud9bb펽낿뛁뷃\ue8c5", num));
				IL_0C32:
				IL_0C98:
				IL_0C9A:
				base.QuietZone = quietZone;
				base.Text = text;
				return bitmap;
			}
			}
		}

		// Token: 0x06006743 RID: 26435 RVA: 0x00535AAC File Offset: 0x00534AAC
		protected internal override bool Validate(string data)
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
			this.ᜆ = new Regex(this.ᜅ, RegexOptions.Compiled);
			return this.ᜆ.Match(data).Success;
		}

		// Token: 0x06006744 RID: 26436 RVA: 0x00535B0C File Offset: 0x00534B0C
		protected internal override SizeF GetSize()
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
			float num = this.ᜀ();
			float num2 = this.ᜂ();
			return new SizeF(num2, num);
		}

		// Token: 0x06006745 RID: 26437 RVA: 0x00535B5C File Offset: 0x00534B5C
		private float ᜂ()
		{
			int num = 1;
			switch (0)
			{
			default:
				for (;;)
				{
					string text = base.Text;
					int num2 = 17;
					for (;;)
					{
						string text3;
						int num7;
						string text4;
						float num8;
						switch (num2)
						{
						case 0:
						{
							float num3 = 0f;
							string text2 = text3;
							int num4 = 0;
							num2 = 3;
							continue;
						}
						case 1:
						{
							try
							{
								num2 = 11;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0242;
									case 1:
									{
										int num5;
										byte[] array;
										if (num5 >= array.Length)
										{
											num2 = 8;
											continue;
										}
										float num6 = (float)array[num5] * base.NarrowBarWidth;
										float num3;
										num3 += num6;
										num5++;
										num2 = 0;
										continue;
									}
									case 3:
									{
										IDictionaryEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 4;
											continue;
										}
										DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
										spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
										num2 = 10;
										continue;
									}
									case 4:
										num2 = 6;
										continue;
									case 5:
										goto IL_0242;
									case 6:
										goto IL_0348;
									case 7:
									{
										byte[] array;
										if (array.Length % 2 != 0)
										{
											goto IL_032B;
										}
										break;
									}
									case 8:
										num2 = 7;
										continue;
									case 9:
									{
										float num3;
										num3 += this.IntercharacterGap;
										num2 = 2;
										continue;
									}
									case 10:
									{
										spr\u24FC spr_u24FC;
										char c;
										if (spr_u24FC.ᜀ() == c)
										{
											num2 = 12;
											continue;
										}
										break;
									}
									case 12:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_032B;
										default:
										{
											if (false)
											{
											}
											spr\u24FC spr_u24FC;
											byte[] array = spr_u24FC.ᜁ();
											int num5 = 0;
											num2 = 5;
											continue;
										}
										}
										break;
									}
									goto IL_0216;
									IL_0242:
									num2 = 1;
									continue;
									IL_02F4:
									num2 = 3;
									continue;
									IL_0216:
									goto IL_02F4;
									IL_032B:
									num2 = 9;
								}
								IL_0348:
								goto IL_0177;
							}
							finally
							{
								for (;;)
								{
									IDictionaryEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											disposable.Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_0393;
										case 2:
											if (disposable != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_0395;
										}
										break;
									}
								}
								IL_0393:
								IL_0395:;
							}
							goto IL_0396;
							IL_0177:
							int num4;
							num4++;
							num2 = 11;
							continue;
						}
						case 2:
							num2 = 16;
							continue;
						case 3:
							goto IL_0396;
						case 4:
							goto IL_014C;
						case 5:
							if (text3.Length == 0)
							{
								num2 = 21;
								continue;
							}
							num2 = 6;
							continue;
						case 6:
							if (this.ᜌ)
							{
								num2 = 14;
								continue;
							}
							goto IL_00CE;
						case 7:
							goto IL_014C;
						case 8:
						{
							float num3;
							return num3;
						}
						case 9:
							if (this.ᜄ != '\0')
							{
								num2 = 10;
								continue;
							}
							goto IL_00CE;
						case 10:
							text3 = this.ᜃ.ToString() + text3 + this.ᜄ.ToString();
							num2 = 23;
							continue;
						case 11:
							goto IL_0396;
						case 12:
						{
							string text2;
							int num4;
							if (num4 >= text2.Length)
							{
								num2 = 8;
								continue;
							}
							char c = text2[num4];
							IDictionaryEnumerator enumerator = this.BarcodeSymbols.GetEnumerator();
							num2 = 1;
							continue;
						}
						case 13:
							num2 = 9;
							continue;
						case 14:
							if (true)
							{
							}
							num2 = 15;
							continue;
						case 15:
							if (this.ᜃ != '\0')
							{
								num2 = 13;
								continue;
							}
							goto IL_00CE;
						case 16:
							if (this.isCheckDigitAdded)
							{
								num2 = 22;
								continue;
							}
							goto IL_040E;
						case 17:
							if (this.EnableCheckDigit)
							{
								num2 = 2;
								continue;
							}
							goto IL_040E;
						case 18:
							goto IL_040E;
						case 19:
							num2 = 5;
							continue;
						case 20:
							if (text3 != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_01BC;
						case 21:
							goto IL_012F;
						case 22:
							this.isCheckDigitAdded = false;
							num2 = 18;
							continue;
						case 23:
							goto IL_00CE;
						case 24:
						{
							if (num7 >= text4.Length)
							{
								num2 = 0;
								continue;
							}
							char c2 = text4[num7];
							num8 += this.GetCharWidth(c2) + this.ᜉ;
							num7++;
							num2 = 7;
							continue;
						}
						}
						break;
						IL_00CE:
						this.Font.MeasureString(base.Text);
						num8 = base.QuietZone.Left + base.QuietZone.Right;
						text4 = text3;
						num7 = 0;
						num2 = 4;
						continue;
						IL_014C:
						num2 = 24;
						continue;
						IL_0396:
						num2 = 12;
						continue;
						IL_040E:
						text3 = this.GetTextToEncode();
						this.isCheckDigitAdded = false;
						base.ExtendedText = "";
						base.Text = text;
						num2 = 20;
					}
				}
				IL_012F:
				IL_01BC:
				throw new PdfBarcodeException(PdfNamedAction.b("㵾\ue080\uf182\ue684\ue886\ued88\uee8a권\udb8e\uf490\ueb92\ue194랖滛漢\uf39c\uf19e캠힢薤얦첨讪쎬\udaae\uddb0\udfb2閴\ud8b6쮸鮺\ud8bc튾뇀럂별\ue9c6", num));
			}
		}

		// Token: 0x06006746 RID: 26438 RVA: 0x00536098 File Offset: 0x00535098
		protected internal virtual char[] CalculateCheckDigit()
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
			return null;
		}

		// Token: 0x06006747 RID: 26439 RVA: 0x005360D4 File Offset: 0x005350D4
		protected float GetCharWidth(char c)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				float num = 0f;
				IDictionaryEnumerator enumerator = this.BarcodeSymbols.GetEnumerator();
				float num4;
				try
				{
					int num2 = 13;
					for (;;)
					{
						int num3;
						byte[] array;
						switch (num2)
						{
						case 0:
						{
							spr\u24FC spr_u24FC;
							if (spr_u24FC.ᜀ() == c)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00FA;
								default:
									if (false)
									{
									}
									num2 = 6;
									continue;
								}
							}
							break;
						}
						case 1:
							num2 = 4;
							continue;
						case 2:
							if (num3 >= array.Length)
							{
								num2 = 5;
								continue;
							}
							num2 = 10;
							continue;
						case 3:
							goto IL_01FB;
						case 4:
							if (array.Length % 2 != 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_00B8;
						case 5:
							num4 = num;
							num2 = 9;
							continue;
						case 6:
						{
							spr\u24FC spr_u24FC;
							array = spr_u24FC.ᜁ();
							num3 = 0;
							num2 = 14;
							continue;
						}
						case 7:
							goto IL_00B8;
						case 8:
							this.continuous = true;
							num2 = 7;
							continue;
						case 9:
							goto IL_009B;
						case 10:
							if (!this.check)
							{
								num2 = 1;
								continue;
							}
							goto IL_00B8;
						case 11:
							num2 = 3;
							continue;
						case 12:
							goto IL_018B;
						case 14:
							goto IL_018B;
						case 15:
						{
							if (!enumerator.MoveNext())
							{
								goto IL_00FA;
							}
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							spr\u24FC spr_u24FC = (spr\u24FC)dictionaryEntry.Value;
							num2 = 0;
							continue;
						}
						}
						goto IL_008D;
						IL_00B8:
						num += (float)array[num3] * base.NarrowBarWidth;
						this.check = true;
						num3++;
						num2 = 12;
						continue;
						IL_00E5:
						num2 = 15;
						continue;
						IL_008D:
						goto IL_00E5;
						IL_00FA:
						num2 = 11;
						continue;
						IL_018B:
						num2 = 2;
					}
					IL_009B:
					return num4;
					IL_01FB:
					goto IL_0035;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								disposable.Dispose();
								num2 = 1;
								continue;
							case 1:
								goto IL_0246;
							case 2:
								if (disposable != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0248;
							}
							break;
						}
					}
					IL_0246:
					IL_0248:;
				}
				return num4;
				IL_0035:
				return 0f;
			}
			}
		}

		// Token: 0x06006748 RID: 26440 RVA: 0x00536348 File Offset: 0x00535348
		protected virtual string GetTextToEncode()
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 17;
				string text;
				for (;;)
				{
					string text2;
					switch (num2)
					{
					case 0:
						goto IL_045D;
					case 1:
						num2 = 13;
						continue;
					case 2:
					{
						char[] array;
						if (text[text.Length - 1] != array[array.Length - 1])
						{
							num2 = 26;
							continue;
						}
						goto IL_0509;
					}
					case 3:
					{
						char[] array;
						if (array[array.Length - 1] != '\0')
						{
							num2 = 25;
							continue;
						}
						goto IL_0133;
					}
					case 4:
						goto IL_05E9;
					case 5:
					{
						char[] array;
						if (array != null)
						{
							num2 = 30;
							continue;
						}
						return text;
					}
					case 6:
					{
						text = base.Text;
						char[] array;
						char[] array2 = array;
						int num3 = 0;
						num2 = 4;
						continue;
					}
					case 7:
						if (!this.isCheckDigitAdded)
						{
							num2 = 51;
							continue;
						}
						return text;
					case 8:
						goto IL_05E9;
					case 9:
						goto IL_011D;
					case 10:
					{
						char[] array;
						char[] array3 = array;
						int num4 = 0;
						num2 = 44;
						continue;
					}
					case 11:
						if (!base.ExtendedText.Equals(string.Empty))
						{
							num2 = 41;
							continue;
						}
						goto IL_01B3;
					case 12:
						num2 = 3;
						continue;
					case 13:
						if (!this.isCheckDigitAdded)
						{
							num2 = 10;
							continue;
						}
						goto IL_042D;
					case 14:
					{
						char[] array;
						char[] array4 = array;
						int num5 = 0;
						num2 = 36;
						continue;
					}
					case 15:
					{
						char[] array;
						if (array[array.Length - 1] != '\0')
						{
							num2 = 1;
							continue;
						}
						goto IL_042D;
					}
					case 16:
						num2 = 34;
						continue;
					case 18:
					{
						char[] array;
						if (array.Length == 0)
						{
							num2 = 21;
							continue;
						}
						num2 = 46;
						continue;
					}
					case 19:
					{
						char[] array4;
						int num5;
						if (num5 >= array4.Length)
						{
							num2 = 35;
							continue;
						}
						char c = array4[num5];
						base.Text += c.ToString();
						num5++;
						num2 = 48;
						continue;
					}
					case 20:
					{
						int num6;
						char[] array5;
						if (num6 >= array5.Length)
						{
							num2 = 52;
							continue;
						}
						char c2 = array5[num6];
						text += c2.ToString();
						num6++;
						num2 = 39;
						continue;
					}
					case 21:
						goto IL_017B;
					case 22:
						goto IL_045D;
					case 23:
					{
						char[] array3;
						int num4;
						if (num4 >= array3.Length)
						{
							num2 = 29;
							continue;
						}
						char c3 = array3[num4];
						text += c3.ToString();
						num4++;
						num2 = 31;
						continue;
					}
					case 24:
						text2 = base.Text.Trim(new char[] { '*' });
						goto IL_0388;
					case 25:
						num2 = 42;
						continue;
					case 26:
					{
						char[] array;
						char[] array6 = array;
						int num7 = 0;
						num2 = 0;
						continue;
					}
					case 27:
						goto IL_0509;
					case 28:
					{
						if (base.ExtendedText.Equals(string.Empty))
						{
							num2 = 6;
							continue;
						}
						text = base.ExtendedText;
						char[] array;
						char[] array5 = array;
						int num6 = 0;
						num2 = 49;
						continue;
					}
					case 29:
						goto IL_042D;
					case 30:
						num2 = 18;
						continue;
					case 31:
						goto IL_040B;
					case 32:
						if (this.ShowCheckDigit)
						{
							num2 = 14;
							continue;
						}
						goto IL_0636;
					case 33:
						if (true)
						{
						}
						if (this.ShowCheckDigit)
						{
							num2 = 12;
							continue;
						}
						goto IL_0133;
					case 34:
						goto IL_0133;
					case 35:
						goto IL_0634;
					case 36:
						goto IL_0611;
					case 37:
						text2 = base.ExtendedText.Trim(new char[] { '*' });
						goto IL_0388;
					case 38:
						num2 = 15;
						continue;
					case 39:
						goto IL_02CC;
					case 40:
						num2 = 2;
						continue;
					case 41:
						num2 = 37;
						continue;
					case 42:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B3;
						default:
							if (false)
							{
							}
							if (!this.isCheckDigitAdded)
							{
								num2 = 40;
								continue;
							}
							goto IL_0133;
						}
						break;
					case 43:
					{
						char[] array2;
						int num3;
						if (num3 >= array2.Length)
						{
							num2 = 16;
							continue;
						}
						char c4 = array2[num3];
						text += c4.ToString();
						num3++;
						num2 = 8;
						continue;
					}
					case 44:
						goto IL_040B;
					case 45:
					{
						if (!this.EnableCheckDigit)
						{
							num2 = 47;
							continue;
						}
						char[] array = this.CalculateCheckDigit();
						num2 = 5;
						continue;
					}
					case 46:
						if (this.EnableCheckDigit)
						{
							num2 = 38;
							continue;
						}
						goto IL_042D;
					case 47:
						return text;
					case 48:
						goto IL_0611;
					case 49:
						goto IL_02CC;
					case 50:
					{
						char[] array6;
						int num7;
						if (num7 >= array6.Length)
						{
							num2 = 27;
							continue;
						}
						char c5 = array6[num7];
						text += c5.ToString();
						num7++;
						num2 = 22;
						continue;
					}
					case 51:
						num2 = 45;
						continue;
					case 52:
						goto IL_0133;
					}
					if (!this.Validate(base.Text))
					{
						num2 = 9;
						continue;
					}
					num2 = 11;
					continue;
					IL_0133:
					num2 = 32;
					continue;
					IL_01B3:
					num2 = 24;
					continue;
					IL_02CC:
					num2 = 20;
					continue;
					IL_0388:
					text = text2;
					num2 = 7;
					continue;
					IL_040B:
					num2 = 23;
					continue;
					IL_042D:
					num2 = 33;
					continue;
					IL_045D:
					num2 = 50;
					continue;
					IL_0509:
					this.isCheckDigitAdded = true;
					num2 = 28;
					continue;
					IL_05E9:
					num2 = 43;
					continue;
					IL_0611:
					num2 = 19;
				}
				IL_011D:
				throw new PdfBarcodeException(PdfNamedAction.b("얅\ue087\ueb89ﺋ\uef8d\uf38f\ue691\uf193\ue495\ueb97몙\uf39b\uf89d肟\ue0a1얣풥쮧얩좫쮭邯\ue6b1톳캵첷骹\udfbb\udfbd꺿\ue2c1\uaac3꧅볇\ueac9껋ꯍ\uf0cfꇑꇓꛕ꣗뗙껛ꫝ藟蛡쓣蓥釧쫩飫蛭駯臱퓳铵駷裹鿻釽擿朁␃甅砇漉漋服瘏笑眓眕気猙猛瀝ฟ", num));
				IL_017B:
				return text;
				IL_0634:
				IL_0636:
				this.isCheckDigitAdded = true;
				return text;
			}
			}
		}

		// Token: 0x06006749 RID: 26441 RVA: 0x00536994 File Offset: 0x00535994
		protected virtual float PaintRectangle(PdfPageBase page, RectangleF barRect)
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
			Color color = Color.FromArgb((int)base.BarColor.A, (int)base.BarColor.R, (int)base.BarColor.G, (int)base.BarColor.B);
			PdfBrush pdfBrush = new PdfSolidBrush(color);
			page.Canvas.DrawRectangle(pdfBrush, barRect);
			return barRect.Width;
		}

		// Token: 0x0600674A RID: 26442 RVA: 0x00536A30 File Offset: 0x00535A30
		private float ᜁ()
		{
			switch (0)
			{
			default:
			{
				float num;
				for (;;)
				{
					num = base.QuietZone.Left + base.QuietZone.Right;
					string text = base.Text;
					int num2 = 0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_011F;
						case 1:
							goto IL_0140;
						case 2:
						{
							if (num2 >= text.Length)
							{
								num3 = 1;
								continue;
							}
							char c = text[num2];
							num += this.GetCharWidth(c) + this.ᜉ;
							num2++;
							num3 = 7;
							continue;
						}
						case 3:
							if (true)
							{
							}
							if (this.continuous)
							{
								num3 = 5;
								continue;
							}
							num -= this.ᜉ;
							num3 = 6;
							continue;
						case 4:
							return num;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0140;
							default:
								if (false)
								{
								}
								num -= this.ᜉ * (float)base.Text.Length;
								num3 = 4;
								continue;
							}
							break;
						case 6:
							return num;
						case 7:
							goto IL_011F;
						}
						break;
						IL_011F:
						num3 = 2;
						continue;
						IL_0140:
						num3 = 3;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x0600674B RID: 26443 RVA: 0x00536B84 File Offset: 0x00535B84
		private float ᜀ()
		{
			float num;
			for (;;)
			{
				num = base.QuietZone.Top + base.QuietZone.Bottom + base.BarHeight;
				SizeF sizeF = this.Font.MeasureString(base.Text);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						IL_00A2:
						if (this.ᜁ == TextLocation.Top)
						{
							num2 = 3;
							continue;
						}
						goto IL_00B8;
					case 1:
						num2 = 0;
						continue;
					case 2:
						if (this.ᜁ != TextLocation.Bottom)
						{
							num2 = 1;
							continue;
						}
						goto IL_0072;
					case 3:
						goto IL_0072;
					case 4:
						if (true)
						{
						}
						goto IL_00B8;
					}
					break;
					IL_0072:
					num += sizeF.Height + 10f;
					num2 = 4;
					continue;
					IL_00B8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A2;
					default:
						goto IL_00CE;
					}
				}
			}
			IL_00CE:
			if (false)
			{
			}
			return num;
		}

		// Token: 0x0600674C RID: 26444 RVA: 0x00536C68 File Offset: 0x00535C68
		private float ᜀ(ref Graphics A_0, RectangleF A_1)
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
			Color color = Color.FromArgb(base.BarColor.ToArgb());
			SolidBrush solidBrush = new SolidBrush(color);
			A_0.FillRectangle(solidBrush, A_1);
			return A_1.Width;
		}

		// Token: 0x04004F00 RID: 20224
		protected bool isCheckDigitAdded;

		// Token: 0x04004F01 RID: 20225
		protected bool continuous;

		// Token: 0x04004F02 RID: 20226
		protected bool check;

		// Token: 0x04004F03 RID: 20227
		private Hashtable ᜀ = new Hashtable();

		// Token: 0x04004F04 RID: 20228
		private TextLocation ᜁ;

		// Token: 0x04004F05 RID: 20229
		private float[] \u25D8\u00AB\u0081\u009D;

		// Token: 0x04004F06 RID: 20230
		private bool \u2593\u0081\u0098\u00A0;

		// Token: 0x04004F07 RID: 20231
		private PdfFontBase ᜂ;

		// Token: 0x04004F08 RID: 20232
		private long \u2609\u00A2\u009E\u0094;

		// Token: 0x04004F09 RID: 20233
		private char ᜃ;

		// Token: 0x04004F0A RID: 20234
		private char ᜄ;

		// Token: 0x04004F0B RID: 20235
		private long \u2609\u0097\u00AF\u00A1;

		// Token: 0x04004F0C RID: 20236
		private string ᜅ = string.Empty;

		// Token: 0x04004F0D RID: 20237
		private Regex ᜆ;

		// Token: 0x04004F0E RID: 20238
		private bool ᜇ;

		// Token: 0x04004F0F RID: 20239
		private bool ᜈ;

		// Token: 0x04004F10 RID: 20240
		private float ᜉ;

		// Token: 0x04004F11 RID: 20241
		private float ᜊ;

		// Token: 0x04004F12 RID: 20242
		private float[] \u2460\u00A6\u00AD\u0090;

		// Token: 0x04004F13 RID: 20243
		private PdfBarcodeTextAlignment ᜋ;

		// Token: 0x04004F14 RID: 20244
		private bool ᜌ;
	}
}
