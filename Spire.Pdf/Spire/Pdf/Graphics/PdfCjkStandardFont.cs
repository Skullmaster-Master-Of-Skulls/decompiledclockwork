using System;
using System.Threading;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the standard CJK fonts.
	/// </summary>
	// Token: 0x02000F20 RID: 3872
	public class PdfCjkStandardFont : PdfFontBase
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="fontFamily">The font family.</param>
		/// <param name="size">The size.</param>
		/// <param name="style">The style.</param>
		// Token: 0x06007305 RID: 29445 RVA: 0x005D3F40 File Offset: 0x005D2F40
		public PdfCjkStandardFont(PdfCjkFontFamily fontFamily, float size, PdfFontStyle style)
			: base(size, style)
		{
			this.ᜁ = fontFamily;
			this.ᜀ();
			this.ᜃ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="fontFamily">The font family.</param>
		/// <param name="size">The size.</param>
		// Token: 0x06007306 RID: 29446 RVA: 0x005D3F68 File Offset: 0x005D2F68
		public PdfCjkStandardFont(PdfCjkFontFamily fontFamily, float size)
			: this(fontFamily, size, PdfFontStyle.Regular)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="prototype">The prototype.</param>
		/// <param name="size">The size.</param>
		// Token: 0x06007307 RID: 29447 RVA: 0x005D3F80 File Offset: 0x005D2F80
		public PdfCjkStandardFont(PdfCjkStandardFont prototype, float size)
			: this(prototype.FontFamily, size, prototype.Style)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="prototype">The prototype.</param>
		/// <param name="size">The size.</param>
		/// <param name="style">The style.</param>
		// Token: 0x06007308 RID: 29448 RVA: 0x005D3FA0 File Offset: 0x005D2FA0
		public PdfCjkStandardFont(PdfCjkStandardFont prototype, float size, PdfFontStyle style)
			: this(prototype.FontFamily, size, style)
		{
		}

		/// <summary>
		/// Gets the font family.
		/// </summary>
		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06007309 RID: 29449 RVA: 0x005D3FBC File Offset: 0x005D2FBC
		public PdfCjkFontFamily FontFamily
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

		// Token: 0x0600730A RID: 29450 RVA: 0x005D4000 File Offset: 0x005D3000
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
					PdfCjkStandardFont pdfCjkStandardFont = font as PdfCjkStandardFont;
					int num = 3;
					for (;;)
					{
						bool flag3;
						switch (num)
						{
						case 0:
							return flag;
						case 1:
						{
							bool flag2;
							if (flag2)
							{
								num = 4;
								continue;
							}
							num = 2;
							continue;
						}
						case 2:
							flag3 = false;
							goto IL_00DD;
						case 3:
							if (pdfCjkStandardFont != null)
							{
								num = 6;
								continue;
							}
							return flag;
						case 4:
							goto IL_006A;
						case 5:
						{
							bool flag4;
							flag3 = flag4;
							goto IL_00DD;
						}
						case 6:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_006A;
							default:
							{
								if (false)
								{
								}
								bool flag2 = this.FontFamily == pdfCjkStandardFont.FontFamily;
								bool flag4 = (base.Style & ~(PdfFontStyle.Underline | PdfFontStyle.Strikeout)) == (pdfCjkStandardFont.Style & ~(PdfFontStyle.Underline | PdfFontStyle.Strikeout));
								num = 1;
								continue;
							}
							}
							break;
						}
						break;
						IL_006A:
						num = 5;
						continue;
						IL_00DD:
						flag = flag3;
						num = 0;
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x0600730B RID: 29451 RVA: 0x005D40FC File Offset: 0x005D30FC
		protected internal override float GetCharWidth(char charCode, PdfStringFormat format)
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
			float num = this.ᜀ(charCode, format);
			float num2 = base.Metrics.ᜃ(format);
			return num * (0.001f * num2);
		}

		// Token: 0x0600730C RID: 29452 RVA: 0x005D4158 File Offset: 0x005D3158
		protected internal override float GetLineWidth(string line, PdfStringFormat format)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				float num5;
				for (;;)
				{
					int num3;
					int length;
					switch (num2)
					{
					case 0:
						goto IL_004D;
					case 1:
						goto IL_00CC;
					case 3:
						goto IL_00F3;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AA;
						default:
							if (false)
							{
							}
							goto IL_00CC;
						}
						break;
					case 5:
					{
						if (true)
						{
						}
						if (num3 >= length)
						{
							num2 = 3;
							continue;
						}
						char c = line[num3];
						float num4 = this.ᜀ(c, format);
						num5 += num4;
						num3++;
						num2 = 4;
						continue;
					}
					}
					if (line == null)
					{
						num2 = 0;
						continue;
					}
					num5 = 0f;
					num3 = 0;
					length = line.Length;
					IL_00AA:
					num2 = 1;
					continue;
					IL_00CC:
					num2 = 5;
				}
				IL_004D:
				throw new ArgumentNullException(PdfNamedAction.b("\ue08b\ue78dﺏ\uf791", num));
				IL_00F3:
				float num6 = base.Metrics.ᜃ(format);
				num5 *= 0.001f * num6;
				num5 = base.ApplyFormatSettings(line, format, num5);
				return num5;
			}
			}
		}

		// Token: 0x0600730D RID: 29453 RVA: 0x005D4280 File Offset: 0x005D3280
		private void ᜃ()
		{
			switch (0)
			{
			default:
			{
				object s_syncObject;
				Monitor.Enter(s_syncObject = PdfFontBase.s_syncObject);
				try
				{
					for (;;)
					{
						spr\u24C6 spr_u24C = PdfNewDocument.Cache.ᜃ(this);
						spr\u23E2 spr_u23E = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								sprᦂ sprᦂ = spr\u2446.ᜇ(this.ᜁ, base.Style, base.Size);
								base.Metrics = sprᦂ;
								spr_u23E = this.ᜂ();
								num = 2;
								continue;
							}
							case 1:
								goto IL_00EC;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00F3;
								default:
									if (false)
									{
									}
									goto IL_00EC;
								}
								break;
							case 3:
								goto IL_00FF;
							case 4:
							{
								if (spr_u24C == null)
								{
									num = 0;
									continue;
								}
								spr_u23E = spr_u24C.ᜀ();
								sprᦂ sprᦂ2 = ((PdfFontBase)spr_u24C).Metrics;
								sprᦂ2 = (sprᦂ)sprᦂ2.ᜀ();
								sprᦂ2.ᜅ = base.Size;
								base.Metrics = sprᦂ2;
								num = 1;
								continue;
							}
							}
							break;
							IL_00F3:
							num = 3;
							continue;
							IL_00EC:
							((spr\u24C6)this).ᜀ(spr_u23E);
							goto IL_00F3;
						}
					}
					IL_00FF:;
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(s_syncObject);
				}
				return;
			}
			}
		}

		// Token: 0x0600730E RID: 29454 RVA: 0x005D43B8 File Offset: 0x005D33B8
		private spr\u1C3E ᜂ()
		{
			int num = 6;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u1C3E spr_u1C3E = new spr\u1C3E();
			spr_u1C3E.ᜀ(PdfNamedAction.b("킃ﾅ\uf887\uef89", num), new spr\u2017(PdfNamedAction.b("슃\ue985\ue687ﺉ", num)));
			spr_u1C3E.ᜀ(PdfNamedAction.b("힃\uf385\uea87ﺉ\uf58bﺍ\uf58f", num), new spr\u2017(PdfNamedAction.b("킃ﾅ\uf887\uef89벋", num)));
			spr_u1C3E.ᜀ(PdfNamedAction.b("욃\ue785ﮇ\uef89쪋\ue18dﺏ\ue691", num), new spr\u2017(base.Metrics.ᜄ));
			spr_u1C3E.ᜀ(PdfNamedAction.b("솃\ue885\ueb87\ue589\ue88b\ue78dﺏ\uf591", num), PdfCjkStandardFont.ᜀ(this.ᜁ));
			spr_u1C3E.ᜀ(PdfNamedAction.b("삃\ue385ﮇ\ue989\ue98b\ue08d\uf48f\uf391望\ue295\ude97\uf599\uf29b\uea9d펟", num), this.ᜁ());
			return spr_u1C3E;
		}

		// Token: 0x0600730F RID: 29455 RVA: 0x005D44B0 File Offset: 0x005D34B0
		private spr\u2077 ᜁ()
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
			spr\u2077 spr_u = new spr\u2077();
			sprᲘ sprᲘ = new sprᲘ(this.ᜁ, base.Style, base.Metrics);
			spr_u.ᜃ(sprᲘ);
			return spr_u;
		}

		// Token: 0x06007310 RID: 29456 RVA: 0x005D4514 File Offset: 0x005D3514
		private new static spr\u2017 ᜀ(PdfCjkFontFamily A_0)
		{
			int num = 8;
			string text;
			for (;;)
			{
				text = PdfNamedAction.b("펅\ue687\ue189\ue28b\ue18d\ue78fﲑ", num);
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00DF;
					case 1:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E1;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 2:
						goto IL_0143;
					case 3:
						goto IL_00B3;
					case 4:
						goto IL_0094;
					case 5:
						goto IL_011D;
					case 6:
						switch (A_0)
						{
						case PdfCjkFontFamily.HeiseiKakuGothicW5:
						case PdfCjkFontFamily.HeiseiMinchoW3:
							text = PdfNamedAction.b("펅\ue687\ue389욋잍쎏뾑솓햕쮗ꢙ놛횝", num);
							num2 = 3;
							continue;
						case PdfCjkFontFamily.HanyangSystemsGothicMedium:
						case PdfCjkFontFamily.HanyangSystemsShinMyeongJoMedium:
							text = PdfNamedAction.b("펅\ue687\ue389잋\udd8d붏작힓얕ꪗ랙풛", num);
							num2 = 5;
							continue;
						case PdfCjkFontFamily.MonotypeHeiMedium:
						case PdfCjkFontFamily.MonotypeSungLight:
							text = PdfNamedAction.b("펅\ue687\ue389쾋삍쎏뾑솓햕쮗ꢙ놛횝", num);
							num2 = 2;
							continue;
						case PdfCjkFontFamily.SinoTypeSongLight:
							text = PdfNamedAction.b("펅\ue687\ue389쮋첍붏작힓얕ꪗ랙풛", num);
							num2 = 4;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0094:
			IL_00B3:
			goto IL_0145;
			IL_00DF:
			IL_00E1:
			throw new ArgumentException(PdfNamedAction.b("펅\ue687黎曆ﺍ\ue08f\ufd91\ue693\ue295ﶗﺙ벛\uf89d쾟첡킣蚥캧쮩쾫쮭麯", num), PdfNamedAction.b("\ue085\ue787\ue489\uf88b좍\uf18fﾑﶓ歹\ue197", num));
			IL_011D:
			IL_0143:
			IL_0145:
			return new spr\u2017(text);
		}

		// Token: 0x06007311 RID: 29457 RVA: 0x005D4670 File Offset: 0x005D3670
		private new void ᜀ()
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
			PdfFontStyle style = base.Style;
			base.SetStyle(style);
		}

		// Token: 0x06007312 RID: 29458 RVA: 0x005D46BC File Offset: 0x005D36BC
		private new float ᜀ(char A_0, PdfStringFormat A_1)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				for (;;)
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 2;
							continue;
						case 1:
							if (A_0 >= '\0')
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
									num = 3;
									continue;
								}
							}
							num = 0;
							continue;
						case 2:
							goto IL_008A;
						case 3:
							goto IL_007E;
						}
						break;
					}
				}
				IL_007E:
				int num2 = (int)A_0;
				goto IL_008D;
				IL_008A:
				num2 = 0;
				IL_008D:
				int num3 = num2;
				sprᦂ sprᦂ = base.Metrics;
				spr\u254D spr_u254D = sprᦂ.ᜁ();
				return (float)spr_u254D.ᜀ(num3);
			}
			}
		}

		// Token: 0x04005EC1 RID: 24257
		private string \u2609\u00AB\u0095\u0080;

		// Token: 0x04005EC2 RID: 24258
		private bool \u2593\u0081\u00AC\u0091;

		// Token: 0x04005EC3 RID: 24259
		private new const int ᜀ = 32;

		// Token: 0x04005EC4 RID: 24260
		private byte[] \u2609\u0087\u00B0\u008D;

		// Token: 0x04005EC5 RID: 24261
		private long[] \u25D9\u0091\u00A2\u00A2;

		// Token: 0x04005EC6 RID: 24262
		private byte \u25D9\u008D\u009F\u00A7;

		// Token: 0x04005EC7 RID: 24263
		private PdfCjkFontFamily ᜁ;
	}
}
