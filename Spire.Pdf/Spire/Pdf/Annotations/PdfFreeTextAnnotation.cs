using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	// Token: 0x020000C2 RID: 194
	public class PdfFreeTextAnnotation : PdfAnnotation
	{
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0009FD4C File Offset: 0x0009ED4C
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x0009FD90 File Offset: 0x0009ED90
		public PdfLineEndingStyle LineEndingStyle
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
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0009FDD4 File Offset: 0x0009EDD4
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x0009FE18 File Offset: 0x0009EE18
		public PdfAnnotationIntent AnnotationIntent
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
				this.ᜂ = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x0009FE5C File Offset: 0x0009EE5C
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x0009FEA0 File Offset: 0x0009EEA0
		public string MarkupText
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

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x0009FEE4 File Offset: 0x0009EEE4
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x0009FF28 File Offset: 0x0009EF28
		public float Opacity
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
				int num = 5;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (value > 1f)
						{
							goto IL_0083;
						}
						goto IL_009A;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0083;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 3:
						goto IL_0098;
					}
					if (value >= 0f)
					{
						num2 = 1;
						continue;
					}
					break;
					IL_0083:
					num2 = 3;
				}
				IL_005F:
				throw new ArgumentException(PdfNamedAction.b("햂\ue484\ueb86\ue088\uef8a권年\uf090ﾒ\ue094\uf296릘\ue89a\uf59c\uf09e풠쾢솤螦쮨캪趬춮풰잲슴튶\udcb8햺鶼达\ue1c0럂\uaac4\ue7c6\uf8c8\ue5ca", num));
				IL_0098:
				goto IL_005F;
				IL_009A:
				this.ᜄ = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0009FFD8 File Offset: 0x0009EFD8
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x000A001C File Offset: 0x0009F01C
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
				return this.ᜅ;
			}
			set
			{
				int num = 5;
				if (value != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000C;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					this.ᜅ = value;
					return;
				}
				IL_000C:
				throw new ArgumentNullException(PdfNamedAction.b("얂\uea84\ue986ﶈ", num));
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x000A0080 File Offset: 0x0009F080
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x000A00C4 File Offset: 0x0009F0C4
		public PointF[] CalloutLines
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x000A0108 File Offset: 0x0009F108
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x000A014C File Offset: 0x0009F14C
		public PdfRGBColor TextMarkupColor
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

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x000A0190 File Offset: 0x0009F190
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x000A01D4 File Offset: 0x0009F1D4
		public PdfRGBColor BorderColor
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

		// Token: 0x0600070A RID: 1802 RVA: 0x000A0218 File Offset: 0x0009F218
		private PdfFreeTextAnnotation()
		{
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000A0244 File Offset: 0x0009F244
		public PdfFreeTextAnnotation(RectangleF rectangle)
			: base(rectangle)
		{
			base.Initialize();
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000A0274 File Offset: 0x0009F274
		protected override void Initialize()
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
			base.Initialize();
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000A02B8 File Offset: 0x0009F2B8
		protected override void Save()
		{
			int num = 15;
			switch (0)
			{
			default:
				for (;;)
				{
					base.Save();
					base.Dictionary.ᜁ(PdfNamedAction.b("\ude8c搜\uf390\ue792\uec94\ue796ﲘ", num), new spr\u2017(PdfNamedAction.b("쮌ﶎ\uf490\uf692솔\uf296\ue198\uef9a", num)));
					spr\u2077 spr_u = new spr\u2077();
					PdfRGBColor color = base.Color;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							float num3 = (float)base.Color.R / 255f;
							float num4 = (float)base.Color.G / 255f;
							float num5 = (float)base.Color.B / 255f;
							spr_u.ᜀ(0, new spr\u22BC(num3));
							spr_u.ᜀ(1, new spr\u22BC(num4));
							spr_u.ᜀ(2, new spr\u22BC(num5));
							num2 = 10;
							continue;
						}
						case 1:
						{
							spr\u2077 spr_u2;
							base.Dictionary.ᜁ(PdfNamedAction.b("캌쎎", num), spr_u2);
							num2 = 5;
							continue;
						}
						case 2:
							goto IL_0380;
						case 3:
							goto IL_011C;
						case 4:
							if (!color.IsEmpty)
							{
								num2 = 0;
								continue;
							}
							goto IL_0147;
						case 5:
							return;
						case 6:
						{
							spr\u2077 spr_u2 = new spr\u2077();
							int num6 = 0;
							num2 = 13;
							continue;
						}
						case 7:
							if (this.ᜆ == null)
							{
								num2 = 14;
								continue;
							}
							goto IL_011C;
						case 8:
						{
							int num6;
							if (num6 >= this.ᜆ.Length)
							{
								num2 = 1;
								continue;
							}
							spr\u2077 spr_u2;
							spr_u2.ᜃ(new spr\u22BC(this.ᜆ[num6].X));
							spr_u2.ᜃ(new spr\u22BC(this.ᜆ[num6].Y));
							num6++;
							num2 = 15;
							continue;
						}
						case 9:
							this.ᜅ = new PdfFont(PdfFontFamily.Helvetica, 12f);
							num2 = 2;
							continue;
						case 10:
							goto IL_0147;
						case 11:
							if (this.ᜆ.Length >= 2)
							{
								num2 = 6;
								continue;
							}
							return;
						case 12:
							goto IL_0274;
						case 13:
							goto IL_0290;
						case 14:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0274;
							default:
								if (false)
								{
								}
								this.ᜆ = new PointF[]
								{
									new PointF(0f, 0f)
								};
								num2 = 3;
								continue;
							}
							break;
						case 15:
							goto IL_0290;
						}
						break;
						IL_011C:
						num2 = 11;
						continue;
						IL_0147:
						base.Dictionary.ᜁ(PdfNamedAction.b("캌", num), spr_u);
						base.Dictionary.ᜀ(PdfNamedAction.b("캌캎", num), this.ᜄ);
						this.ᜃ = PdfNamedAction.b("쮌ﶎ\uf490\uf692떔\ue396ﲘ\ue39a\ue99c뾞삠춢쮤좦\udda8쪪\ud9ac욮\udeb0\uddb2", num);
						base.Dictionary.ᜁ(PdfNamedAction.b("\ud98c", num), new sprᡧ(this.ᜃ));
						base.Dictionary.ᜁ(PdfNamedAction.b("캌\ue08eﾐ\ue792\uf094練\ued98\ue89a", num), new sprᡧ(this.ᜃ));
						base.Dictionary.ᜁ(PdfNamedAction.b("쒌\udb8e", num), new spr\u2017(this.ᜂ.ToString()));
						base.Dictionary.ᜁ(PdfNamedAction.b("소쪎", num), new spr\u2017(this.ᜁ.ToString()));
						Color color2 = global::System.Drawing.Color.FromArgb((int)this.ᜇ.R, (int)this.ᜇ.G, (int)this.ᜇ.B);
						if (true)
						{
						}
						num2 = 12;
						continue;
						IL_0274:
						if (this.Font == null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0380;
						IL_0290:
						num2 = 8;
						continue;
						IL_0380:
						base.Dictionary.ᜁ(PdfNamedAction.b("즌\udc8e", num), new sprᡧ(string.Format(PdfNamedAction.b("\ueb8c\ue08eﾐ\ue792꾔\uec96ꦘ\ue69a붜\ue49e邠\udea2햤펦銨讪캬삮\uddb0\udcb2잴趶슸覺삼", num), this.Font.Name, this.Font.Size, ColorTranslator.ToHtml(color2))));
						string text = string.Format(PdfNamedAction.b("\uf68c뾎\uec90뎒\uee94Ꚗ\ue498뮚\ue69c궞\udca0莢\ud7a4삦覨", num), (float)this.ᜉ.R / 255f, (float)this.ᜉ.G / 255f, (float)this.ᜉ.B / 255f);
						base.Dictionary.ᜁ(PdfNamedAction.b("즌캎", num), new sprᡧ(text));
						num2 = 7;
					}
				}
				return;
			}
		}

		// Token: 0x0400066D RID: 1645
		private new const string ᜀ = "FreeText";

		// Token: 0x0400066E RID: 1646
		private new PdfLineEndingStyle ᜁ;

		// Token: 0x0400066F RID: 1647
		private PdfAnnotationIntent ᜂ;

		// Token: 0x04000670 RID: 1648
		private string ᜃ;

		// Token: 0x04000671 RID: 1649
		private float ᜄ = 0.9f;

		// Token: 0x04000672 RID: 1650
		private PdfFontBase ᜅ;

		// Token: 0x04000673 RID: 1651
		private PointF[] ᜆ;

		// Token: 0x04000674 RID: 1652
		private long[] \u2460\u0093\u0096\u009D;

		// Token: 0x04000675 RID: 1653
		private PdfRGBColor ᜇ;

		// Token: 0x04000676 RID: 1654
		private long \u25D8\u009B\u008E\u0094;

		// Token: 0x04000677 RID: 1655
		private spr\u2414 ᜈ = new spr\u2414();

		// Token: 0x04000678 RID: 1656
		private PdfRGBColor ᜉ;
	}
}
