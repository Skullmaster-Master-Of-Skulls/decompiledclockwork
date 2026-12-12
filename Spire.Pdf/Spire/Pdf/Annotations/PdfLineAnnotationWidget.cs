using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded line annotation class.
	/// </summary>
	// Token: 0x020000DB RID: 219
	public class PdfLineAnnotationWidget : PdfStyledAnnotationWidget
	{
		/// <summary>
		/// Gets or sets the back color of the annotation.
		/// </summary>
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x000A456C File Offset: 0x000A356C
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x000A45B0 File Offset: 0x000A35B0
		public PdfRGBColor BackColor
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
				return this.ᜅ();
			}
			set
			{
				int num = 2;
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
				this.ᜁ = value;
				spr_u.ᜀ(0, new spr\u22BC((float)this.ᜁ.R / 255f));
				spr_u.ᜀ(1, new spr\u22BC((float)this.ᜁ.G / 255f));
				spr_u.ᜀ(2, new spr\u22BC((float)this.ᜁ.B / 255f));
				base.Dictionary.ᜁ(PdfNamedAction.b("썿", num), spr_u);
			}
		}

		/// <summary>
		/// Gets or sets the begin line style of the annotation.
		/// </summary>
		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x000A4678 File Offset: 0x000A3678
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x000A46BC File Offset: 0x000A36BC
		public PdfLineEndingStyle BeginLineStyle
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
				return this.ᜀ(0);
			}
			set
			{
				int num = 15;
				spr\u2077 spr_u;
				for (;;)
				{
					spr_u = this.ᜆ();
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (spr_u == null)
							{
								num2 = 2;
								continue;
							}
							spr_u.ᜁ(0);
							num2 = 3;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0058;
							default:
								goto IL_0088;
							}
							break;
						case 2:
							goto IL_0058;
						case 3:
							goto IL_0056;
						}
						break;
						IL_0058:
						spr_u.ᜀ(1, new spr\u2017(PdfLineEndingStyle.Square));
						num2 = 1;
					}
				}
				IL_0056:
				goto IL_0098;
				IL_0088:
				if (true)
				{
				}
				if (false)
				{
				}
				IL_0098:
				spr_u.ᜀ(0, new spr\u2017(this.ᜃ(value.ToString())));
				base.Dictionary.ᜁ(PdfNamedAction.b("소쪎", num), spr_u);
			}
		}

		/// <summary>
		/// Gets or sets the caption type of the annotation.
		/// </summary>
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x000A47A0 File Offset: 0x000A37A0
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x000A47E4 File Offset: 0x000A37E4
		public PdfLineCaptionType CaptionType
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
				return this.ᜄ();
			}
			set
			{
				int num = 16;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				base.Dictionary.ᜁ(PdfNamedAction.b("춍삏", num), new spr\u2017(this.ᜂ(value.ToString())));
			}
		}

		/// <summary>
		/// Gets or sets the end line style of the annotation.
		/// </summary>
		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x000A485C File Offset: 0x000A385C
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x000A48A0 File Offset: 0x000A38A0
		public PdfLineEndingStyle EndLineStyle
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
				return this.ᜀ(1);
			}
			set
			{
				int num = 7;
				spr\u2077 spr_u;
				for (;;)
				{
					spr_u = this.ᜆ();
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (spr_u == null)
							{
								num2 = 1;
								continue;
							}
							spr_u.ᜁ(1);
							num2 = 2;
							continue;
						case 1:
							goto IL_0058;
						case 2:
							goto IL_0056;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0058;
							default:
								goto IL_0090;
							}
							break;
						}
						break;
						IL_0058:
						if (true)
						{
						}
						spr_u.ᜀ(0, new spr\u2017(PdfLineEndingStyle.Square));
						num2 = 3;
					}
				}
				IL_0056:
				goto IL_0098;
				IL_0090:
				if (false)
				{
				}
				IL_0098:
				spr_u.ᜀ(1, new spr\u2017(this.ᜃ(value.ToString())));
				base.Dictionary.ᜁ(PdfNamedAction.b("즄슆", num), spr_u);
			}
		}

		/// <summary>
		/// Gets or sets the inner line color of the annotation.
		/// </summary>
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x000A4984 File Offset: 0x000A3984
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x000A49C8 File Offset: 0x000A39C8
		public PdfRGBColor InnerLineColor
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
				return this.ᜅ();
			}
			set
			{
				int num = 15;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				spr\u2077 spr_u = new spr\u2077();
				this.ᜁ = value;
				spr_u.ᜀ(0, new spr\u22BC((float)this.ᜁ.R / 255f));
				spr_u.ᜀ(1, new spr\u22BC((float)this.ᜁ.G / 255f));
				spr_u.ᜀ(2, new spr\u22BC((float)this.ᜁ.B / 255f));
				base.Dictionary.ᜁ(PdfNamedAction.b("쒌첎", num), spr_u);
			}
		}

		/// <summary>
		/// Gets or sets the leader line of the annotation.
		/// </summary>
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x000A4A90 File Offset: 0x000A3A90
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x000A4AD4 File Offset: 0x000A3AD4
		public int LeaderLine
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
				return this.ᜂ();
			}
			set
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
				base.Dictionary.ᜀ(PdfNamedAction.b("좃쪅", num), value);
			}
		}

		/// <summary>
		/// Gets or sets the leader ext of the annotation.
		/// </summary>
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x000A4B34 File Offset: 0x000A3B34
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x000A4B78 File Offset: 0x000A3B78
		public int LeaderExt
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
				return this.ᜁ();
			}
			set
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
				base.Dictionary.ᜀ(PdfNamedAction.b("춀쾂삄", num), value);
			}
		}

		/// <summary>
		/// Gets the line border of the annotation.
		/// </summary>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x000A4BD8 File Offset: 0x000A3BD8
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x000A4C1C File Offset: 0x000A3C1C
		public LineBorder LineBorder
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
				int num = 13;
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜂ = value;
				base.Dictionary.ᜀ(PdfNamedAction.b("즊\ude8c", num), this.ᜂ);
			}
		}

		/// <summary>
		/// Gets or sets the line caption of the annotation.
		/// </summary>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x000A4C88 File Offset: 0x000A3C88
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x000A4CCC File Offset: 0x000A3CCC
		public bool LineCaption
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
				return this.ᜃ();
			}
			set
			{
				int num = 15;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				base.Dictionary.ᜀ(PdfNamedAction.b("캌\uee8e\ue190", num), value);
			}
		}

		/// <summary>
		/// Gets or sets the line intent of the annotation.
		/// </summary>
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x000A4D2C File Offset: 0x000A3D2C
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x000A4D70 File Offset: 0x000A3D70
		public PdfLineIntent LineIntent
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
				return this.ᜇ();
			}
			set
			{
				int num = 15;
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				base.Dictionary.ᜀ(PdfNamedAction.b("쒌\udb8e", num), value.ToString());
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x000A4DD8 File Offset: 0x000A3DD8
		internal PdfLineAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
		{
			int num = 8;
			base..ctor(A_0, A_1);
			if (A_3 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf285\ued87\uf289\uf88b", num));
			}
			base.Dictionary = A_0;
			this.ᜀ = A_1;
			base.Text = A_3;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x000A4E28 File Offset: 0x000A3E28
		private PdfLineIntent ᜇ()
		{
			int num = 19;
			PdfLineIntent pdfLineIntent;
			for (;;)
			{
				IL_001D:
				pdfLineIntent = PdfLineIntent.LineArrow;
				for (;;)
				{
					IL_001F:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u2017 spr_u = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("\ud890잒", num))) as spr\u2017;
							pdfLineIntent = this.ᜀ(spr_u.ᜅ().ToString());
							num2 = 2;
							continue;
						}
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001F;
							default:
								if (false)
								{
								}
								if (base.Dictionary.ᜆ(PdfNamedAction.b("\ud890잒", num)))
								{
									if (true)
									{
									}
									num2 = 0;
									continue;
								}
								return pdfLineIntent;
							}
							break;
						case 2:
							return pdfLineIntent;
						}
						goto IL_001D;
					}
				}
			}
			return pdfLineIntent;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x000A4EFC File Offset: 0x000A3EFC
		private spr\u2077 ᜆ()
		{
			int num = 3;
			spr\u2077 spr_u;
			for (;;)
			{
				IL_001D:
				spr_u = null;
				for (;;)
				{
					IL_001F:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001F;
							default:
								if (false)
								{
								}
								if (base.Dictionary.ᜆ(PdfNamedAction.b("춀욂", num)))
								{
									num2 = 1;
									continue;
								}
								return spr_u;
							}
							break;
						case 1:
							spr_u = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("춀욂", num))) as spr\u2077;
							if (true)
							{
							}
							num2 = 2;
							continue;
						case 2:
							return spr_u;
						}
						goto IL_001D;
					}
				}
			}
			return spr_u;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x000A4FBC File Offset: 0x000A3FBC
		private new PdfLineEndingStyle ᜀ(int A_0)
		{
			PdfLineEndingStyle pdfLineEndingStyle;
			for (;;)
			{
				IL_001C:
				pdfLineEndingStyle = PdfLineEndingStyle.Square;
				spr\u2077 spr_u = this.ᜆ();
				for (;;)
				{
					IL_0025:
					int num = 2;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
						{
							spr\u2017 spr_u2 = spr_u.ᜂ(A_0) as spr\u2017;
							pdfLineEndingStyle = this.ᜃ(spr_u2.ᜅ());
							num = 1;
							continue;
						}
						case 1:
							return pdfLineEndingStyle;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0025;
							default:
								if (false)
								{
								}
								if (spr_u != null)
								{
									num = 0;
									continue;
								}
								return pdfLineEndingStyle;
							}
							break;
						}
						goto IL_001C;
					}
				}
			}
			return pdfLineEndingStyle;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x000A5050 File Offset: 0x000A4050
		private PdfLineEndingStyle ᜃ(string A_0)
		{
			int num = 16;
			PdfLineEndingStyle pdfLineEndingStyle;
			for (;;)
			{
				pdfLineEndingStyle = PdfLineEndingStyle.None;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr᱅.ᮄ == null)
						{
							num2 = 13;
							continue;
						}
						goto IL_00A1;
					case 1:
					{
						int num3;
						if (spr᱅.ᮄ.TryGetValue(A_0, out num3))
						{
							num2 = 5;
							continue;
						}
						return pdfLineEndingStyle;
					}
					case 2:
						goto IL_00A1;
					case 3:
						goto IL_01F3;
					case 4:
						num2 = 0;
						continue;
					case 5:
						num2 = 18;
						continue;
					case 6:
						goto IL_0292;
					case 7:
						if (A_0 != null)
						{
							num2 = 4;
							continue;
						}
						return pdfLineEndingStyle;
					case 8:
						return pdfLineEndingStyle;
					case 9:
						goto IL_01E0;
					case 10:
						goto IL_0205;
					case 11:
						goto IL_009C;
					case 12:
						return pdfLineEndingStyle;
					case 13:
						spr᱅.ᮄ = new Dictionary<string, int>(10)
						{
							{
								PdfNamedAction.b("\udd8d\ue18f\ue791\uf593\ue495ﶗ", num),
								0
							},
							{
								PdfNamedAction.b("춍憐\ue091\uf793歹ﶗ", num),
								1
							},
							{
								PdfNamedAction.b("쪍憐\uf391煉秊\uf697ﺙ", num),
								2
							},
							{
								PdfNamedAction.b("속\ue08f\uf791望힕\uea97\ue899\uf39b\ue99d", num),
								3
							},
							{
								PdfNamedAction.b("춍ﲏ\ufd91\ue793\uf395ﲗ\udb99\uee9b\uec9d쾟햡", num),
								4
							},
							{
								PdfNamedAction.b("삍ﾏﲑ\uf193", num),
								5
							},
							{
								PdfNamedAction.b("\udc8d\udf8f\ue291\uf193\uf895\ud997\ue899\uee9b\uf19d힟", num),
								6
							},
							{
								PdfNamedAction.b("첍\ue58f\ue691\ue093", num),
								7
							},
							{
								PdfNamedAction.b("\udc8d펏ﺑﮓ\ue595ﶗﺙ\udd9b\uec9d튟춡펣", num),
								8
							},
							{
								PdfNamedAction.b("\udd8dﲏ\uf391\ue793ﺕ", num),
								9
							}
						};
						num2 = 2;
						continue;
					case 14:
						goto IL_0283;
					case 15:
						num2 = 8;
						continue;
					case 16:
						return pdfLineEndingStyle;
					case 17:
						goto IL_00DD;
					case 18:
					{
						int num3;
						switch (num3)
						{
						case 0:
							pdfLineEndingStyle = PdfLineEndingStyle.Square;
							num2 = 12;
							continue;
						case 1:
							pdfLineEndingStyle = PdfLineEndingStyle.Circle;
							num2 = 10;
							continue;
						case 2:
							pdfLineEndingStyle = PdfLineEndingStyle.Diamond;
							num2 = 16;
							continue;
						case 3:
							pdfLineEndingStyle = PdfLineEndingStyle.OpenArrow;
							num2 = 11;
							continue;
						case 4:
							pdfLineEndingStyle = PdfLineEndingStyle.ClosedArrow;
							num2 = 9;
							continue;
						case 5:
							pdfLineEndingStyle = PdfLineEndingStyle.None;
							num2 = 19;
							continue;
						case 6:
							pdfLineEndingStyle = PdfLineEndingStyle.ROpenArrow;
							num2 = 6;
							continue;
						case 7:
							pdfLineEndingStyle = PdfLineEndingStyle.Butt;
							num2 = 17;
							continue;
						case 8:
							pdfLineEndingStyle = PdfLineEndingStyle.RClosedArrow;
							num2 = 14;
							continue;
						case 9:
							pdfLineEndingStyle = PdfLineEndingStyle.Slash;
							num2 = 3;
							continue;
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return pdfLineEndingStyle;
							default:
								if (false)
								{
								}
								num2 = 15;
								continue;
							}
							break;
						}
						break;
					}
					case 19:
						goto IL_008A;
					}
					break;
					IL_00A1:
					num2 = 1;
				}
			}
			IL_008A:
			IL_009C:
			IL_00DD:
			IL_01E0:
			IL_01F3:
			IL_0205:
			IL_0283:
			return pdfLineEndingStyle;
			IL_0292:
			if (true)
			{
			}
			return pdfLineEndingStyle;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000A534C File Offset: 0x000A434C
		private PdfRGBColor ᜅ()
		{
			int num = 18;
			PdfRGBColor empty;
			spr\u2077 spr_u;
			for (;;)
			{
				switch (0)
				{
				default:
					for (;;)
					{
						PdfColorSpace pdfColorSpace = PdfColorSpace.RGB;
						empty = PdfRGBColor.Empty;
						spr_u = null;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_007B;
							case 1:
								spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("펏", num)) as spr\u2077;
								num2 = 3;
								continue;
							case 2:
								if (base.Dictionary.ᜆ(PdfNamedAction.b("펏", num)))
								{
									num2 = 1;
									continue;
								}
								spr_u = empty.ᜀ(pdfColorSpace);
								num2 = 0;
								continue;
							case 3:
								goto IL_00CE;
							}
							break;
						}
					}
					IL_007B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_009B;
					}
					break;
				}
			}
			IL_009B:
			if (false)
			{
			}
			IL_00CE:
			if (true)
			{
			}
			float num3 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
			float num4 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
			float num5 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
			empty = new PdfRGBColor(num3, num4, num5);
			return empty;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x000A5478 File Offset: 0x000A4478
		private PdfLineCaptionType ᜄ()
		{
			int num = 9;
			PdfLineCaptionType pdfLineCaptionType;
			for (;;)
			{
				IL_001D:
				pdfLineCaptionType = PdfLineCaptionType.Inline;
				for (;;)
				{
					IL_001F:
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u2017 spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("쒆\ud988", num)) as spr\u2017;
							pdfLineCaptionType = this.ᜂ(spr_u.ᜅ().ToString());
							num2 = 1;
							continue;
						}
						case 1:
							goto IL_00AE;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001F;
							default:
								if (false)
								{
								}
								if (base.Dictionary.ᜆ(PdfNamedAction.b("쒆\ud988", num)))
								{
									num2 = 0;
									continue;
								}
								return pdfLineCaptionType;
							}
							break;
						}
						goto IL_001D;
					}
				}
			}
			IL_00AE:
			if (true)
			{
			}
			return pdfLineCaptionType;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x000A5540 File Offset: 0x000A4540
		private PdfLineCaptionType ᜂ(string A_0)
		{
			int num = 15;
			PdfLineCaptionType pdfLineCaptionType;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				for (;;)
				{
					if (true)
					{
					}
					pdfLineCaptionType = PdfLineCaptionType.Inline;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_0 == PdfNamedAction.b("쒌\ue18e\ufd90朗ﮔ\uf296", num))
							{
								num2 = 1;
								continue;
							}
							pdfLineCaptionType = PdfLineCaptionType.Top;
							num2 = 2;
							continue;
						case 1:
							pdfLineCaptionType = PdfLineCaptionType.Inline;
							num2 = 3;
							continue;
						case 2:
							return pdfLineCaptionType;
						case 3:
							goto IL_008F;
						}
						break;
					}
				}
				IL_008F:
				break;
			}
			return pdfLineCaptionType;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x000A55E0 File Offset: 0x000A45E0
		private bool ᜃ()
		{
			int num = 9;
			bool flag;
			for (;;)
			{
				IL_001D:
				flag = false;
				for (;;)
				{
					IL_001F:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001F;
							default:
								if (false)
								{
								}
								if (base.Dictionary.ᜆ(PdfNamedAction.b("쒆\ue888ﮊ", num)))
								{
									num2 = 1;
									continue;
								}
								return flag;
							}
							break;
						case 1:
						{
							if (true)
							{
							}
							spr\u1DD5 spr_u1DD = base.Dictionary.ᜈ(PdfNamedAction.b("쒆\ue888ﮊ", num)) as spr\u1DD5;
							flag = spr_u1DD.ᜃ();
							num2 = 2;
							continue;
						}
						case 2:
							return flag;
						}
						goto IL_001D;
					}
				}
			}
			return flag;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x000A569C File Offset: 0x000A469C
		private int ᜂ()
		{
			int num = 0;
			int num2;
			for (;;)
			{
				IL_001D:
				num2 = 0;
				for (;;)
				{
					IL_001F:
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							return num2;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001F;
							default:
								if (false)
								{
								}
								if (base.Dictionary.ᜆ(PdfNamedAction.b("㉽챿", num)))
								{
									num3 = 2;
									continue;
								}
								return num2;
							}
							break;
						case 2:
						{
							spr\u22BC spr_u22BC = base.Dictionary.ᜈ(PdfNamedAction.b("㉽챿", num)) as spr\u22BC;
							num2 = spr_u22BC.ᜀ();
							if (true)
							{
							}
							num3 = 0;
							continue;
						}
						}
						goto IL_001D;
					}
				}
			}
			return num2;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x000A5758 File Offset: 0x000A4758
		private int ᜁ()
		{
			int num = 10;
			int num2;
			for (;;)
			{
				IL_001D:
				if (true)
				{
				}
				num2 = 0;
				for (;;)
				{
					IL_0027:
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0027;
							default:
								if (false)
								{
								}
								if (base.Dictionary.ᜆ(PdfNamedAction.b("쒇욉즋", num)))
								{
									num3 = 1;
									continue;
								}
								return num2;
							}
							break;
						case 1:
						{
							spr\u22BC spr_u22BC = base.Dictionary.ᜈ(PdfNamedAction.b("쒇욉즋", num)) as spr\u22BC;
							num2 = spr_u22BC.ᜀ();
							num3 = 2;
							continue;
						}
						case 2:
							return num2;
						}
						goto IL_001D;
					}
				}
			}
			return num2;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x000A5814 File Offset: 0x000A4814
		private new LineBorder ᜀ()
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_009D:
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					goto IL_0070;
				}
				LineBorder lineBorder;
				for (;;)
				{
					IL_003D:
					switch (num2)
					{
					case 0:
						goto IL_00DB;
					case 1:
					{
						spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("삁힃", num))) as spr\u1C3E;
						num2 = 7;
						continue;
					}
					case 2:
						goto IL_00A8;
					case 3:
					{
						spr\u1C3E spr_u1C3E;
						spr\u2077 spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("욁", num)) as spr\u2077;
						int num3 = (spr_u.ᜂ(0) as spr\u22BC).ᜀ();
						spr_u.ᜆ();
						spr_u.ᜀ(0, new spr\u22BC(num3));
						spr_u.ᜀ(1, new spr\u22BC(num3));
						lineBorder.DashArray = num3;
						num2 = 6;
						continue;
					}
					case 4:
					{
						spr\u1C3E spr_u1C3E;
						spr\u2017 spr_u2 = spr_u1C3E.ᜈ(PdfNamedAction.b("톁", num)) as spr\u2017;
						lineBorder.BorderStyle = this.ᜁ(spr_u2.ᜅ().ToString());
						num2 = 2;
						continue;
					}
					case 5:
					{
						spr\u1C3E spr_u1C3E;
						lineBorder.BorderWidth = (spr_u1C3E.ᜈ(PdfNamedAction.b("햁", num)) as spr\u22BC).ᜀ();
						num2 = 0;
						continue;
					}
					case 6:
						return lineBorder;
					case 7:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("햁", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_00DB;
					}
					case 8:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("욁", num)))
						{
							num2 = 3;
							continue;
						}
						return lineBorder;
					}
					case 9:
						goto IL_007F;
					case 10:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("톁", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_00A8;
					}
					}
					goto IL_0070;
					IL_00A8:
					num2 = 8;
					continue;
					IL_00DB:
					num2 = 10;
				}
				IL_007F:
				if (base.Dictionary.ᜆ(PdfNamedAction.b("삁힃", num)))
				{
					goto IL_009D;
				}
				return lineBorder;
				IL_0070:
				lineBorder = new LineBorder();
				num2 = 9;
				goto IL_003D;
			}
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000A5A74 File Offset: 0x000A4A74
		private PdfBorderStyle ᜁ(string A_0)
		{
			int num = 14;
			PdfBorderStyle pdfBorderStyle;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return pdfBorderStyle;
				default:
				{
					if (false)
					{
					}
					pdfBorderStyle = PdfBorderStyle.Solid;
					int num2 = 11;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							if (!(A_0 == PdfNamedAction.b("좋", num)))
							{
								num2 = 15;
								continue;
							}
							pdfBorderStyle = PdfBorderStyle.Dashed;
							num2 = 10;
							continue;
						case 2:
							return pdfBorderStyle;
						case 3:
							if (!(A_0 == PdfNamedAction.b("캋", num)))
							{
								num2 = 16;
								continue;
							}
							pdfBorderStyle = PdfBorderStyle.Beveled;
							num2 = 2;
							continue;
						case 4:
							if (!(A_0 == PdfNamedAction.b("얋", num)))
							{
								num2 = 9;
								continue;
							}
							pdfBorderStyle = PdfBorderStyle.Inset;
							num2 = 5;
							continue;
						case 5:
							return pdfBorderStyle;
						case 6:
							num2 = 12;
							continue;
						case 7:
							if (!(A_0 == PdfNamedAction.b("\ud98b", num)))
							{
								num2 = 14;
								continue;
							}
							pdfBorderStyle = PdfBorderStyle.Underline;
							if (true)
							{
							}
							num2 = 8;
							continue;
						case 8:
							return pdfBorderStyle;
						case 9:
							num2 = 7;
							continue;
						case 10:
							return pdfBorderStyle;
						case 11:
							if (A_0 != null)
							{
								num2 = 6;
								continue;
							}
							return pdfBorderStyle;
						case 12:
							if (!(A_0 == PdfNamedAction.b("\udf8b", num)))
							{
								num2 = 0;
								continue;
							}
							pdfBorderStyle = PdfBorderStyle.Solid;
							num2 = 13;
							continue;
						case 13:
							return pdfBorderStyle;
						case 14:
							num2 = 17;
							continue;
						case 15:
							num2 = 3;
							continue;
						case 16:
							num2 = 4;
							continue;
						case 17:
							return pdfBorderStyle;
						}
						break;
					}
					break;
				}
				}
			}
			return pdfBorderStyle;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000A5C88 File Offset: 0x000A4C88
		private new PdfLineIntent ᜀ(string A_0)
		{
			int num = 3;
			PdfLineIntent pdfLineIntent;
			for (;;)
			{
				IL_0035:
				pdfLineIntent = PdfLineIntent.LineArrow;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00C8:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 5;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return pdfLineIntent;
					case 1:
						return pdfLineIntent;
					case 2:
						return pdfLineIntent;
					case 3:
						if (!(A_0 == PdfNamedAction.b("춀\uea82\ueb84\ue286좈力ﾌ\ue08e\ue690", num)))
						{
							num2 = 4;
							continue;
						}
						pdfLineIntent = PdfLineIntent.LineArrow;
						num2 = 0;
						continue;
					case 4:
						num2 = 6;
						continue;
					case 5:
						if (A_0 != null)
						{
							num2 = 7;
							continue;
						}
						return pdfLineIntent;
					case 6:
						if (!(A_0 == PdfNamedAction.b("춀\uea82\ueb84\ue286춈\ue28a\ue08c\uea8eﾐ\ue092ﲔ\uf896\uf798", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_00C6;
					case 7:
						num2 = 3;
						continue;
					case 8:
						num2 = 1;
						continue;
					}
					goto IL_0035;
				}
				IL_00C6:
				pdfLineIntent = PdfLineIntent.LineDimension;
				goto IL_00C8;
			}
			return pdfLineIntent;
		}

		// Token: 0x0400071A RID: 1818
		private byte \u2593\u009D\u0084\u0096;

		// Token: 0x0400071B RID: 1819
		private int[] \u2460\u009F\u0098\u0096;

		// Token: 0x0400071C RID: 1820
		private new spr\u202B ᜀ;

		// Token: 0x0400071D RID: 1821
		private byte[] \u25D9\u0091\u009B\u00AB;

		// Token: 0x0400071E RID: 1822
		private new PdfRGBColor ᜁ;

		// Token: 0x0400071F RID: 1823
		private int \u2460\u0087\u00A3\u008D;

		// Token: 0x04000720 RID: 1824
		private string[] \u2460\u0099\u008E\u0092;

		// Token: 0x04000721 RID: 1825
		private LineBorder ᜂ;
	}
}
