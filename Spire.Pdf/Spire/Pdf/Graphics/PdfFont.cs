using System;
using System.Text;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents one of the 14 standard PDF fonts.
	/// </summary>
	// Token: 0x02000F2D RID: 3885
	public class PdfFont : PdfFontBase
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="fontFamily">The font family.</param>
		/// <param name="size">The size.</param>
		// Token: 0x060073AE RID: 29614 RVA: 0x005D9144 File Offset: 0x005D8144
		public PdfFont(PdfFontFamily fontFamily, float size)
			: this(fontFamily, size, PdfFontStyle.Regular)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="fontFamily">The font family.</param>
		/// <param name="size">The size.</param>
		/// <param name="style">The style.</param>
		// Token: 0x060073AF RID: 29615 RVA: 0x005D915C File Offset: 0x005D815C
		public PdfFont(PdfFontFamily fontFamily, float size, PdfFontStyle style)
			: base(size, style)
		{
			this.ᜁ = fontFamily;
			this.ᜀ();
			this.ᜂ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="prototype">The prototype.</param>
		/// <param name="size">The size.</param>
		// Token: 0x060073B0 RID: 29616 RVA: 0x005D9184 File Offset: 0x005D8184
		public PdfFont(PdfFont prototype, float size)
			: this(prototype.FontFamily, size, prototype.Style)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="prototype">The prototype.</param>
		/// <param name="size">The size.</param>
		/// <param name="style">The style.</param>
		// Token: 0x060073B1 RID: 29617 RVA: 0x005D91A4 File Offset: 0x005D81A4
		public PdfFont(PdfFont prototype, float size, PdfFontStyle style)
			: this(prototype.FontFamily, size, style)
		{
		}

		/// <summary>
		/// Gets the FontFamily.
		/// </summary>
		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x060073B2 RID: 29618 RVA: 0x005D91C0 File Offset: 0x005D81C0
		public PdfFontFamily FontFamily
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

		// Token: 0x060073B3 RID: 29619 RVA: 0x005D9204 File Offset: 0x005D8204
		protected internal override float GetCharWidth(char charCode, PdfStringFormat format)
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
			float num = this.ᜀ(charCode, format);
			float num2 = base.Metrics.ᜃ(format);
			return num * (0.001f * num2);
		}

		// Token: 0x060073B4 RID: 29620 RVA: 0x005D9260 File Offset: 0x005D8260
		protected internal override float GetLineWidth(string line, PdfStringFormat format)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				float num5;
				for (;;)
				{
					int num3;
					int length;
					switch (num2)
					{
					case 0:
						goto IL_00F8;
					case 1:
					{
						if (num3 >= length)
						{
							num2 = 0;
							continue;
						}
						char c = line[num3];
						float num4 = this.ᜀ(c, format);
						num5 += num4;
						num3++;
						num2 = 5;
						continue;
					}
					case 2:
						goto IL_00D4;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009B;
						default:
							goto IL_006D;
						}
						break;
					case 5:
						goto IL_00D4;
					}
					if (line == null)
					{
						num2 = 3;
						continue;
					}
					IL_009B:
					num5 = 0f;
					line = PdfFont.ᜀ(line);
					num3 = 0;
					length = line.Length;
					num2 = 2;
					continue;
					IL_00D4:
					if (true)
					{
					}
					num2 = 1;
				}
				IL_006D:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("ﲏﮑ望\uf395", num));
				IL_00F8:
				float num6 = base.Metrics.ᜃ(format);
				num5 *= 0.001f * num6;
				num5 = base.ApplyFormatSettings(line, format, num5);
				return num5;
			}
			}
		}

		// Token: 0x060073B5 RID: 29621 RVA: 0x005D938C File Offset: 0x005D838C
		protected override bool EqualsToFont(PdfFontBase font)
		{
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					flag = false;
					PdfFont pdfFont = font as PdfFont;
					int num = 1;
					for (;;)
					{
						bool flag2;
						switch (num)
						{
						case 0:
							flag2 = false;
							goto IL_00D5;
						case 1:
							if (pdfFont != null)
							{
								num = 4;
								continue;
							}
							return flag;
						case 2:
							return flag;
						case 3:
						{
							bool flag3;
							flag2 = flag3;
							goto IL_00D5;
						}
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D3;
							default:
							{
								if (false)
								{
								}
								bool flag4 = this.FontFamily == pdfFont.FontFamily;
								bool flag3 = (base.Style & ~(PdfFontStyle.Underline | PdfFontStyle.Strikeout)) == (pdfFont.Style & ~(PdfFontStyle.Underline | PdfFontStyle.Strikeout));
								num = 6;
								continue;
							}
							}
							break;
						case 5:
							goto IL_00D3;
						case 6:
						{
							bool flag4;
							if (flag4)
							{
								num = 5;
								continue;
							}
							num = 0;
							continue;
						}
						}
						break;
						IL_00D3:
						num = 3;
						continue;
						IL_00D5:
						flag = flag2;
						if (true)
						{
						}
						num = 2;
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x060073B6 RID: 29622 RVA: 0x005D9488 File Offset: 0x005D8488
		private void ᜂ()
		{
			int num = 9;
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
					{
						if (true)
						{
						}
						if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_X1A2001)
						{
							num2 = 2;
							continue;
						}
						object s_syncObject;
						Monitor.Enter(s_syncObject = PdfFontBase.s_syncObject);
						num2 = 3;
						continue;
					}
					case 1:
						goto IL_0051;
					case 2:
						goto IL_01A2;
					case 3:
						goto IL_01BD;
					}
					if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_A1B)
					{
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_0051:
				throw new PdfConformanceException(PdfNamedAction.b("욆\ue588\ue78a권ﮎ戀\uf692떔\uf196\uf698\uf59a\ue99c\uec9e膠캢키풦\udda8讪쾬쪮醰횲\ud8b4햶\udcb8\udfba\ud9bc\udabeꗀ\ue3c2계꧆\ue9c8鯊觌觎ﻐ鋒\ue4d4𥳐鯘ﯚ맜냞苠離裤苦蟨鿪쏬", num));
				IL_0148:
				throw new PdfConformanceException(PdfNamedAction.b("욆\ue588\ue78a권ﮎ戀\uf692떔\uf196\uf698\uf59a\ue99c\uec9e膠캢키풦\udda8讪쾬쪮醰횲\ud8b4햶\udcb8\udfba\ud9bc\udabeꗀ\ue3c2계꧆\ue9c8鯊觌觎ﻐ诒\ue4d4雖律뿚닜볞铠転胤触鷨엪", num));
				IL_01A2:
				goto IL_0148;
				IL_01BD:
				try
				{
					for (;;)
					{
						spr\u24C6 spr_u24C;
						spr\u23E2 spr_u23E;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00A9:
							num2 = 0;
							break;
						default:
							if (false)
							{
							}
							spr_u24C = PdfNewDocument.Cache.ᜃ(this);
							spr_u23E = null;
							num2 = 4;
							break;
						}
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								sprᦂ sprᦂ = sprὼ.ᜅ(this.ᜁ, base.Style, base.Size);
								base.Metrics = sprᦂ;
								spr_u23E = this.ᜁ();
								num2 = 1;
								continue;
							}
							case 1:
								goto IL_0128;
							case 2:
								goto IL_0128;
							case 3:
								goto IL_013B;
							case 4:
							{
								if (spr_u24C == null)
								{
									goto IL_00A9;
								}
								spr_u23E = spr_u24C.ᜀ();
								sprᦂ sprᦂ2 = ((PdfFontBase)spr_u24C).Metrics;
								sprᦂ2 = (sprᦂ)sprᦂ2.ᜀ();
								sprᦂ2.ᜅ = base.Size;
								base.Metrics = sprᦂ2;
								num2 = 2;
								continue;
							}
							}
							break;
							IL_0128:
							((spr\u24C6)this).ᜀ(spr_u23E);
							num2 = 3;
						}
					}
					IL_013B:
					return;
				}
				finally
				{
					object s_syncObject;
					Monitor.Exit(s_syncObject);
				}
				goto IL_0148;
			}
			}
		}

		// Token: 0x060073B7 RID: 29623 RVA: 0x005D9668 File Offset: 0x005D8668
		private spr\u1C3E ᜁ()
		{
			int num = 12;
			spr\u1C3E spr_u1C3E;
			for (;;)
			{
				spr_u1C3E = new spr\u1C3E();
				spr_u1C3E.ᜀ(PdfNamedAction.b("\ude89\uf58bﺍ\uf58f", num), new spr\u2017(PdfNamedAction.b("첉\ue38b\ue08d\ue48f", num)));
				spr_u1C3E.ᜀ(PdfNamedAction.b("\ud989曆\uec8d\ue48f\ueb91\ue493\uf395", num), new spr\u2017(PdfNamedAction.b("\ude89\uf58bﺍ\uf58fꎑ", num)));
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 6;
						continue;
					case 1:
						if (base.Metrics.ᜂ != null)
						{
							goto IL_00A4;
						}
						spr_u1C3E.ᜀ(PdfNamedAction.b("좉\ued8bﶍ\uf58f풑ﮓ\uf895\uec97", num), new spr\u2017(base.Metrics.ᜄ));
						num2 = 5;
						continue;
					case 2:
						goto IL_00E7;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A4;
						default:
							if (false)
							{
							}
							if (this.FontFamily != PdfFontFamily.Symbol)
							{
								num2 = 0;
								continue;
							}
							return spr_u1C3E;
						}
						break;
					case 4:
					{
						string text = FontEncoding.WinAnsiEncoding.ToString();
						spr_u1C3E.ᜀ(PdfNamedAction.b("쾉\ue28b\ued8dﾏ\uf691ﶓ\uf895ﾗ", num), new spr\u2017(text));
						num2 = 8;
						continue;
					}
					case 5:
						goto IL_00E7;
					case 6:
						if (true)
						{
						}
						if (this.FontFamily != PdfFontFamily.ZapfDingbats)
						{
							num2 = 4;
							continue;
						}
						return spr_u1C3E;
					case 7:
						spr_u1C3E.ᜀ(PdfNamedAction.b("좉\ued8bﶍ\uf58f풑ﮓ\uf895\uec97", num), new spr\u2017(base.Metrics.ᜂ));
						num2 = 2;
						continue;
					case 8:
						return spr_u1C3E;
					}
					break;
					IL_00A4:
					num2 = 7;
					continue;
					IL_00E7:
					num2 = 3;
				}
			}
			return spr_u1C3E;
		}

		// Token: 0x060073B8 RID: 29624 RVA: 0x005D9838 File Offset: 0x005D8838
		private new void ᜀ()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.FontFamily == PdfFontFamily.ZapfDingbats)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					goto IL_003F;
				case 3:
					return;
				case 4:
					num = 0;
					continue;
				}
				if (this.FontFamily != PdfFontFamily.Symbol)
				{
					if (true)
					{
					}
					num = 4;
					continue;
				}
				IL_003F:
				PdfFontStyle pdfFontStyle = base.Style;
				pdfFontStyle &= ~(PdfFontStyle.Bold | PdfFontStyle.Italic);
				base.SetStyle(pdfFontStyle);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				}
				if (false)
				{
				}
				num = 3;
			}
		}

		// Token: 0x060073B9 RID: 29625 RVA: 0x005D98E8 File Offset: 0x005D88E8
		private new float ᜀ(char A_0, PdfStringFormat A_1)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					IL_004B:
					num = (int)(A_0 - ' ');
					int num2 = 5;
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
								num2 = 1;
								continue;
							case 1:
								if (num == 128)
								{
									num2 = 2;
									continue;
								}
								num2 = 3;
								continue;
							case 2:
								goto IL_008C;
							case 3:
								goto IL_0077;
							case 4:
								goto IL_0098;
							case 5:
								goto IL_005F;
							}
							goto IL_004B;
						}
						IL_005F:
						if (num >= 0)
						{
							num2 = 0;
							continue;
						}
						IL_008C:
						num2 = 4;
					}
				}
				IL_0077:
				if (true)
				{
				}
				int num3 = num;
				goto IL_00BD;
				IL_0098:
				num3 = 0;
				IL_00BD:
				num = num3;
				sprᦂ sprᦂ = base.Metrics;
				spr\u254D spr_u254D = sprᦂ.ᜁ();
				return (float)spr_u254D.ᜀ(num);
			}
			}
		}

		// Token: 0x060073BA RID: 29626 RVA: 0x005D99CC File Offset: 0x005D89CC
		internal new static string ᜀ(string A_0)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				char[] array;
				for (;;)
				{
					int num3;
					int num4;
					byte[] array2;
					switch (num2)
					{
					case 0:
						goto IL_0055;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009B;
						default:
							if (false)
							{
							}
							if (num3 >= num4)
							{
								num2 = 3;
								continue;
							}
							array[num3] = (char)array2[num3];
							num3++;
							num2 = 5;
							continue;
						}
						break;
					case 3:
						goto IL_0103;
					case 4:
						goto IL_00BD;
					case 5:
						goto IL_00BD;
					}
					if (A_0 == null)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					byte[] bytes = Encoding.Unicode.GetBytes(A_0);
					array2 = Encoding.Convert(Encoding.Unicode, Encoding.Default, bytes);
					num4 = array2.Length;
					array = new char[num4];
					num3 = 0;
					IL_009B:
					num2 = 4;
					continue;
					IL_00BD:
					num2 = 1;
				}
				IL_0055:
				throw new ArgumentNullException(PdfNamedAction.b("\uf782\ue084ﾆﶈ", num));
				IL_0103:
				return new string(array);
			}
			}
		}

		// Token: 0x04005F26 RID: 24358
		private new const int ᜀ = 32;

		// Token: 0x04005F27 RID: 24359
		private float[] \u25D8\u00A6\u008E\u0081;

		// Token: 0x04005F28 RID: 24360
		private byte[] \u2609\u0090\u0093\u00A4;

		// Token: 0x04005F29 RID: 24361
		private float[] \u25D9\u00A0\u008B\u00AF;

		// Token: 0x04005F2A RID: 24362
		private bool[] \u2593\u00A4\u0087\u007F;

		// Token: 0x04005F2B RID: 24363
		private byte \u2593\u0095\u00A0\u007F;

		// Token: 0x04005F2C RID: 24364
		private PdfFontFamily ᜁ;
	}
}
