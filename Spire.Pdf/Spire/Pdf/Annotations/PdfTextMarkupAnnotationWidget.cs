using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded text markup annotation class.
	/// </summary>
	// Token: 0x020000DA RID: 218
	public class PdfTextMarkupAnnotationWidget : PdfStyledAnnotationWidget
	{
		/// <summary>
		/// Gets or sets the annotation Type.
		/// </summary>
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x000A3EF8 File Offset: 0x000A2EF8
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x000A3F3C File Offset: 0x000A2F3C
		public PdfTextMarkupAnnotationType TextMarkupAnnotationType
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
				int num = 1;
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
				base.Dictionary.ᜀ(PdfNamedAction.b("Ȿ\uf480\ue182\uf184ﺆ麗\uee8a", num), this.ᜂ.ToString());
			}
		}

		/// <summary>
		/// Gets or sets the color.
		/// </summary>
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x000A3FB0 File Offset: 0x000A2FB0
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x000A3FF4 File Offset: 0x000A2FF4
		public PdfRGBColor TextMarkupColor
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
			set
			{
				int num = 8;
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
				this.ᜃ = value;
				spr_u.ᜀ(0, new spr\u22BC((float)this.ᜃ.R / 255f));
				spr_u.ᜀ(1, new spr\u22BC((float)this.ᜃ.G / 255f));
				spr_u.ᜀ(2, new spr\u22BC((float)this.ᜃ.B / 255f));
				base.Dictionary.ᜁ(PdfNamedAction.b("얅", num), spr_u);
			}
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000A40BC File Offset: 0x000A30BC
		internal PdfTextMarkupAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2)
			: base(A_0, A_1)
		{
			this.ᜁ = A_0;
			this.ᜀ = A_1;
		}

		/// <summary>
		/// Sets the name of the field.
		/// </summary>
		/// <param name="name">New name of the field.</param>
		// Token: 0x06000789 RID: 1929 RVA: 0x000A40E0 File Offset: 0x000A30E0
		public void SetTitleText(string text)
		{
			int num = 3;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0043;
				case 2:
					goto IL_00FE;
				case 3:
					if (base.Text != text)
					{
						num2 = 5;
						continue;
					}
					return;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FE;
					default:
						goto IL_00D9;
					}
					break;
				case 5:
					new sprᡧ(text);
					base.Dictionary.ᜂ(PdfNamedAction.b("햀", num), text);
					base.Changed = true;
					num2 = 4;
					continue;
				case 6:
					goto IL_0119;
				}
				if (text == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 2;
				continue;
				IL_00FE:
				if (text == string.Empty)
				{
					num2 = 6;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0043:
			throw new ArgumentNullException(PdfNamedAction.b("\uf580\ue682ﶄ\uf386", num));
			IL_00D9:
			if (true)
			{
			}
			if (false)
			{
			}
			return;
			IL_0119:
			throw new ArgumentException(PdfNamedAction.b("햀\ueb82\ue084Ꞇﶈ\uee8a\uf58cﮎ놐\uf092\uf494練릘\uf59a\uf29c\ueb9e膠솢삤螦첨욪\uddac\udbae좰", num));
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x000A420C File Offset: 0x000A320C
		private PdfTextMarkupAnnotationType ᜁ()
		{
			int num = 9;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u2017 spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("풆ﲈ\ue98a歷\uf68e\ue190\uf692", num)) as spr\u2017;
			string text = spr_u.ᜅ().ToString();
			return this.ᜀ(text);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000A4284 File Offset: 0x000A3284
		private new PdfTextMarkupAnnotationType ᜀ(string A_0)
		{
			int num = 5;
			PdfTextMarkupAnnotationType pdfTextMarkupAnnotationType;
			for (;;)
			{
				IL_0069:
				pdfTextMarkupAnnotationType = PdfTextMarkupAnnotationType.Highlight;
				int num2 = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return pdfTextMarkupAnnotationType;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							return pdfTextMarkupAnnotationType;
						case 1:
							return pdfTextMarkupAnnotationType;
						case 2:
							if (!(A_0 == PdfNamedAction.b("킂\uf184\uf586\ue088\ue08a\ue88c삎\ue490\ue792", num)))
							{
								num2 = 14;
								continue;
							}
							pdfTextMarkupAnnotationType = PdfTextMarkupAnnotationType.StrikeOut;
							num2 = 4;
							continue;
						case 3:
							if (A_0 != null)
							{
								num2 = 5;
								continue;
							}
							return pdfTextMarkupAnnotationType;
						case 4:
							return pdfTextMarkupAnnotationType;
						case 5:
							num2 = 7;
							continue;
						case 6:
							return pdfTextMarkupAnnotationType;
						case 7:
							if (!(A_0 == PdfNamedAction.b("쮂\uec84\ue086\ue188\ue78a\ue48c\ue88e戀\ue792", num)))
							{
								num2 = 13;
								continue;
							}
							pdfTextMarkupAnnotationType = PdfTextMarkupAnnotationType.Highlight;
							num2 = 0;
							continue;
						case 8:
							return pdfTextMarkupAnnotationType;
						case 9:
							if (!(A_0 == PdfNamedAction.b("횂\ueb84\ue386\uec88力\ue18c\ue68eﾐ\uf692", num)))
							{
								num2 = 10;
								continue;
							}
							pdfTextMarkupAnnotationType = PdfTextMarkupAnnotationType.Underline;
							num2 = 8;
							continue;
						case 10:
							num2 = 6;
							continue;
						case 11:
							if (!(A_0 == PdfNamedAction.b("킂\uf484\uf286\ue088\uec8a\uea8c\ue38e\ue890", num)))
							{
								num2 = 12;
								continue;
							}
							pdfTextMarkupAnnotationType = PdfTextMarkupAnnotationType.Squiggly;
							if (true)
							{
							}
							num2 = 1;
							continue;
						case 12:
							num2 = 2;
							continue;
						case 13:
							num2 = 11;
							continue;
						case 14:
							num2 = 9;
							continue;
						}
						goto IL_0069;
					}
				}
			}
			return pdfTextMarkupAnnotationType;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x000A443C File Offset: 0x000A343C
		private new PdfRGBColor ᜀ()
		{
			int num = 10;
			PdfRGBColor empty;
			spr\u2077 spr_u;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
					for (;;)
					{
						PdfColorSpace pdfColorSpace = PdfColorSpace.RGB;
						empty = PdfRGBColor.Empty;
						spr_u = null;
						int num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00CF;
							case 1:
								goto IL_00A2;
							case 2:
								if (true)
								{
								}
								spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("쮇", num)) as spr\u2077;
								num2 = 0;
								continue;
							case 3:
								if (!base.Dictionary.ᜆ(PdfNamedAction.b("쮇", num)))
								{
									spr_u = empty.ᜀ(pdfColorSpace);
									num2 = 1;
									continue;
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
							}
							break;
						}
					}
					break;
				}
			}
			IL_00A2:
			IL_00CF:
			float num3 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
			float num4 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
			float num5 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
			empty = new PdfRGBColor(num3, num4, num5);
			return empty;
		}

		// Token: 0x04000713 RID: 1811
		private new spr\u202B ᜀ;

		// Token: 0x04000714 RID: 1812
		private string[] \u2593\u0099\u0093\u00A4;

		// Token: 0x04000715 RID: 1813
		private bool[] \u25D9\u0089\u00A7\u0081;

		// Token: 0x04000716 RID: 1814
		private int[] \u25D8\u009F\u00B0\u0093;

		// Token: 0x04000717 RID: 1815
		private new spr\u1C3E ᜁ;

		// Token: 0x04000718 RID: 1816
		private PdfTextMarkupAnnotationType ᜂ;

		// Token: 0x04000719 RID: 1817
		private PdfRGBColor ᜃ;
	}
}
