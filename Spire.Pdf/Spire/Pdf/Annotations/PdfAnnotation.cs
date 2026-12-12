using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the base class for annotation objects.
	/// </summary>
	// Token: 0x020000AB RID: 171
	public abstract class PdfAnnotation : sprℓ
	{
		/// <summary>
		/// Gets or sets the background of the annotations icon when closed.
		/// The title bar of the annotations pop-up window.
		/// The border of a link annotation.
		/// </summary>
		/// <value>The color.</value>
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0009773C File Offset: 0x0009673C
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x00097780 File Offset: 0x00096780
		public PdfRGBColor Color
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
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					PdfColorSpace pdfColorSpace;
					switch (num2)
					{
					case 0:
						this.ᜀ = value;
						pdfColorSpace = PdfColorSpace.RGB;
						num2 = 1;
						continue;
					case 1:
						if (this.Page != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_004F;
					case 2:
						pdfColorSpace = this.Page.Section.Parent.Document.ColorSpace;
						num2 = 3;
						continue;
					case 3:
						goto IL_004F;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007E;
						default:
							goto IL_009C;
						}
						break;
					}
					if (this.ᜀ != value)
					{
						num2 = 0;
						continue;
					}
					return;
					IL_007E:
					num2 = 5;
					continue;
					IL_004F:
					if (true)
					{
					}
					spr\u2077 spr_u = this.ᜀ.ᜀ(pdfColorSpace);
					this.ᜆ.ᜁ(PdfNamedAction.b("㵽", num), spr_u);
					goto IL_007E;
				}
				IL_009C:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets annotation's border.
		/// </summary>
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00097894 File Offset: 0x00096894
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x00097918 File Offset: 0x00096918
		public PdfAnnotationBorder Border
		{
			get
			{
				int num = 0;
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
						case 1:
							this.ᜁ = new PdfAnnotationBorder();
							if (true)
							{
							}
							num = 2;
							continue;
						case 2:
							goto IL_006F;
						}
						break;
					}
					if (this.ᜁ != null)
					{
						break;
					}
					num = 1;
				}
				IL_006F:
				return this.ᜁ;
			}
			set
			{
				int num = 10;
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
				this.Dictionary.ᜀ(PdfNamedAction.b("쪇\ue589ﺋ\uea8d\uf58f\ue091", num), this.ᜁ);
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00097984 File Offset: 0x00096984
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x000979C8 File Offset: 0x000969C8
		public RectangleF Rectangle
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
						switch (num)
						{
						case 0:
							return;
						case 1:
							this.ᜂ = value;
							num = 0;
							continue;
						}
						break;
					}
					if (!(this.ᜂ != value))
					{
						break;
					}
					num = 1;
				}
			}
		}

		/// <summary>
		/// Gets or sets location of the annotation.
		/// </summary>
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00097A48 File Offset: 0x00096A48
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00097A90 File Offset: 0x00096A90
		public PointF Location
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
				return this.ᜂ.Location;
			}
			set
			{
				int num = 7;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜂ = this.Rectangle;
				this.ᜂ.Location = value;
				this.Dictionary.ᜁ(PdfNamedAction.b("힄\ue286\uea88ﾊ", num), spr\u2077.ᜀ(this.ᜂ));
			}
		}

		/// <summary>
		/// Gets or sets size of the annotation.
		/// </summary>
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00097B10 File Offset: 0x00096B10
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00097B58 File Offset: 0x00096B58
		public SizeF Size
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
				return this.ᜂ.Size;
			}
			set
			{
				int num = 9;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜂ = this.Rectangle;
				this.ᜂ.Size = value;
				this.Dictionary.ᜁ(PdfNamedAction.b("햆\uec88\ue88a歷", num), spr\u2077.ᜀ(this.ᜂ));
			}
		}

		/// <summary>
		/// Gets a page which this annotation is connected to.
		/// </summary>
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00097BD8 File Offset: 0x00096BD8
		public PdfNewPage Page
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
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Gets or sets content of the annotation.
		/// </summary>
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00097C1C File Offset: 0x00096C1C
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x00097C60 File Offset: 0x00096C60
		public string Text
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
				int num = 13;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜄ != value)
						{
							num2 = 1;
							continue;
						}
						return;
					case 1:
						this.ᜄ = value;
						this.Dictionary.ᜂ(PdfNamedAction.b("좊\ue28c\ue18e\ue590\uf692ﮔ\ue396\uea98", num), this.ᜄ);
						num2 = 4;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008E;
						default:
							goto IL_0056;
						}
						break;
					case 4:
						return;
					}
					if (value == null)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					IL_008E:
					num2 = 0;
				}
				IL_0056:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\udf8a\ue88c\uf78e\ue590", num));
			}
		}

		/// <summary>
		/// Gets or sets annotation flags.
		/// </summary>
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00097D40 File Offset: 0x00096D40
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x00097D84 File Offset: 0x00096D84
		public PdfAnnotationFlags Flags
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
				int num = 2;
				int num2 = 0;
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
						case 1:
							return;
						case 2:
							this.ᜅ = value;
							this.ᜆ.ᜀ(PdfNamedAction.b("왿", num), (int)this.ᜅ);
							num2 = 1;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜅ == value)
					{
						break;
					}
					num2 = 2;
				}
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00097E2C File Offset: 0x00096E2C
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x00097E70 File Offset: 0x00096E70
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00097EB4 File Offset: 0x00096EB4
		internal PdfAnnotation()
		{
			this.ᜀ = PdfRGBColor.Empty;
			this.ᜂ = RectangleF.Empty;
			this.ᜄ = string.Empty;
			this.ᜆ = new spr\u1C3E();
			base..ctor();
			this.Initialize();
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00097EFC File Offset: 0x00096EFC
		protected PdfAnnotation(PdfPageBase page, string text)
		{
			int num = 18;
			this.ᜀ = PdfRGBColor.Empty;
			this.ᜂ = RectangleF.Empty;
			this.ᜄ = string.Empty;
			this.ᜆ = new spr\u1C3E();
			base..ctor();
			this.Initialize();
			this.ᜃ = page as PdfNewPage;
			this.ᜄ = text;
			this.ᜆ.ᜁ(PdfNamedAction.b("펏\ufd91望\ue295ﶗ\uf499\ue89b\ued9d", num), new sprᡧ(text));
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00097F7C File Offset: 0x00096F7C
		protected PdfAnnotation(RectangleF bounds)
		{
			this.ᜀ = PdfRGBColor.Empty;
			this.ᜂ = RectangleF.Empty;
			this.ᜄ = string.Empty;
			this.ᜆ = new spr\u1C3E();
			base..ctor();
			this.Initialize();
			this.Rectangle = bounds;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00097FC8 File Offset: 0x00096FC8
		internal PdfAnnotation(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2)
		{
			this.ᜀ = PdfRGBColor.Empty;
			this.ᜂ = RectangleF.Empty;
			this.ᜄ = string.Empty;
			this.ᜆ = new spr\u1C3E();
			base..ctor();
			this.Initialize();
			this.Rectangle = A_2;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00098014 File Offset: 0x00097014
		internal void ᜀ(PdfPageBase A_0)
		{
			int num = 6;
			for (;;)
			{
				for (;;)
				{
					this.ᜃ = A_0 as PdfNewPage;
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
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								this.ᜆ.ᜁ(PdfNamedAction.b("풃", num), new spr\u1736(this.ᜃ));
								num2 = 1;
								continue;
							case 1:
								return;
							case 2:
								if (this.ᜃ != null)
								{
									num2 = 0;
									continue;
								}
								return;
							}
							break;
						}
						break;
					}
					}
				}
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x000980C4 File Offset: 0x000970C4
		internal void ᜀ(PointF A_0)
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
			this.ᜂ.Location = A_0;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0009810C File Offset: 0x0009710C
		internal virtual void ApplyText(string text)
		{
			int num = 4;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜄ = text;
			this.Dictionary.ᜁ(PdfNamedAction.b("솁\ueb83\ue885ﲇ\uef89\ue28b揄\ue38f", num), new sprᡧ(text));
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00098178 File Offset: 0x00097178
		internal void ᜁ(SizeF A_0)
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
			this.ᜂ.Size = A_0;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000981C0 File Offset: 0x000971C0
		protected virtual void Initialize()
		{
			int num = 9;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜆ.ᜁ(new sprỨ(this.ᜀ));
			this.ᜆ.ᜁ(PdfNamedAction.b("펆\uf088ﮊ\ue88c", num), new spr\u2017(PdfNamedAction.b("욆\ue788\ue58a\ue28cﮎ", num)));
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00098248 File Offset: 0x00097248
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0009828C File Offset: 0x0009728C
		protected virtual void Save()
		{
			int num = 4;
			int num2 = 9;
			RectangleF rectangleF;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!base.GetType().ToString().Contains(PdfNamedAction.b("튁\ue083\ue085\udb87\ue589曆\ue08d\uf48f펑望\uf895\uf797\uee99ﶛ\uea9d즟춡쪣", num)))
					{
						num2 = 16;
						continue;
					}
					goto IL_0225;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0165;
					default:
						goto IL_021A;
					}
					break;
				case 2:
					if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_X1A2001)
					{
						num2 = 7;
						continue;
					}
					goto IL_01A3;
				case 3:
					if (this.ᜃ != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_02B1;
				case 4:
					num2 = 0;
					continue;
				case 5:
					if (!base.GetType().ToString().Contains(PdfNamedAction.b("튁\ue083\ue085즇ﺉ\uf88b\uef8d\uf38f晴煉\uf395\uf697\uee99\udd9b\uf09d캟춡킣장\udca7쎩쎫삭", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_0225;
				case 6:
					goto IL_0225;
				case 7:
					goto IL_02AC;
				case 8:
					goto IL_010F;
				case 10:
					if (PdfNewDocument.ᜉ != PdfConformanceLevel.Pdf_A1B)
					{
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					goto IL_00BD;
				case 11:
					if (base.GetType().ToString().Contains(PdfNamedAction.b("튁\ue083\ue085즇\ue989\uf88b\ue78dﾏﲑ햓\uf895\uf697\uf599\ue89bﾝ풟쮡쮣좥", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_01A3;
				case 12:
					if (this.ᜁ != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_010F;
				case 13:
				{
					PdfSection section = this.ᜃ.Section;
					rectangleF.Location = section.ᜀ(this.Page, rectangleF.Location);
					num2 = 1;
					continue;
				}
				case 14:
					this.ᜆ.ᜀ(PdfNamedAction.b("삁\ueb83\uf485\uec87\uef89ﺋ", num), this.ᜁ);
					num2 = 8;
					continue;
				case 15:
					num2 = 2;
					continue;
				case 16:
					num2 = 11;
					continue;
				case 17:
					goto IL_0165;
				}
				if (!base.GetType().ToString().Contains(PdfNamedAction.b("튁\ue083\ue085뮇캉춋\ue08dﺏ\ufd91\ue093\uf795\uec97\uf399\uf39b\uf09d", num)))
				{
					num2 = 17;
					continue;
				}
				goto IL_0225;
				IL_010F:
				rectangleF = new RectangleF(this.ᜂ.X, this.ᜂ.Bottom, this.ᜂ.Width, this.ᜂ.Height);
				num2 = 3;
				continue;
				IL_0165:
				num2 = 5;
				continue;
				IL_01A3:
				num2 = 12;
				continue;
				IL_0225:
				num2 = 10;
			}
			IL_00BD:
			throw new PdfConformanceException(PdfNamedAction.b("횁\uec83\ue385ꢇ黎ﲋ\ueb8d\uf38fﮑ\uf293ﾕﶗﺙ벛ﾝ캟첡쮣튥즧\udea9얫솭\udeaf銱삳쾵좷\udfb9鲻ힽ뎿\ue2c1\uaac3꧅볇\ueac9뿋믍ꃏꋑ믓ꓕ곗뿙룛ﻝ苟鯡쓣뛥곧곩쏫꿭쇯\udff1뛳훵请軹鷻都擿持瘃戅⠇渉挋洍攏缑焓砕気㐙", num));
			IL_021A:
			if (false)
			{
			}
			goto IL_02B1;
			IL_02AC:
			goto IL_00BD;
			IL_02B1:
			this.ᜆ.ᜁ(PdfNamedAction.b("킁\ue183\ue585ﲇ", num), spr\u2077.ᜀ(rectangleF));
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0009856C File Offset: 0x0009756C
		spr\u23E2 sprℓ.Element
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
				return this.ᜆ;
			}
		}

		// Token: 0x040005E1 RID: 1505
		private long \u25D8\u0099\u00A6\u00A6;

		// Token: 0x040005E2 RID: 1506
		private PdfRGBColor ᜀ;

		// Token: 0x040005E3 RID: 1507
		private long[] \u2609\u0080\u00A1\u0086;

		// Token: 0x040005E4 RID: 1508
		private PdfAnnotationBorder ᜁ;

		// Token: 0x040005E5 RID: 1509
		private RectangleF ᜂ;

		// Token: 0x040005E6 RID: 1510
		private PdfNewPage ᜃ;

		// Token: 0x040005E7 RID: 1511
		private string ᜄ;

		// Token: 0x040005E8 RID: 1512
		private bool[] \u2460\u00A2\u0093\u009B;

		// Token: 0x040005E9 RID: 1513
		private PdfAnnotationFlags ᜅ;

		// Token: 0x040005EA RID: 1514
		private spr\u1C3E ᜆ;
	}
}
