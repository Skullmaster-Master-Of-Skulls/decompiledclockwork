using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded pop up annotation class.
	/// </summary>
	// Token: 0x020000B8 RID: 184
	public class PdfPopupAnnotationWidget : PdfStyledAnnotationWidget
	{
		/// <summary>
		/// Gets or sets the open option of the popup annotation.
		/// </summary>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x0009CEF0 File Offset: 0x0009BEF0
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x0009CF34 File Offset: 0x0009BF34
		public bool Open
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
				this.ᜁ = value;
				base.Dictionary.ᜀ(PdfNamedAction.b("속\ue08f\uf791望", num), this.ᜁ);
			}
		}

		/// <summary>
		/// Gets or sets the icon of the annotation.
		/// </summary>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x0009CFA0 File Offset: 0x0009BFA0
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x0009CFE4 File Offset: 0x0009BFE4
		public PdfPopupIcon Icon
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
				int num = 17;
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
				base.Dictionary.ᜀ(PdfNamedAction.b("솎\uf090ﺒ\uf094", num), this.ᜂ.ToString());
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0009D058 File Offset: 0x0009C058
		internal PdfPopupAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
		{
			int num = 5;
			base..ctor(A_0, A_1);
			if (A_3 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf782\ue084ﾆﶈ", num));
			}
			base.Dictionary = A_0;
			this.ᜀ = A_1;
			base.Text = A_3;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0009D0A8 File Offset: 0x0009C0A8
		private bool ᜁ()
		{
			int num = 14;
			bool flag;
			for (;;)
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					flag = false;
					num2 = 2;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (true)
						{
						}
						spr\u1DD5 spr_u1DD = base.Dictionary.ᜈ(PdfNamedAction.b("쎋ﺍ\uf58fﲑ", num)) as spr\u1DD5;
						flag = spr_u1DD.ᜃ();
						num2 = 1;
						continue;
					}
					case 1:
						return flag;
					case 2:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("쎋ﺍ\uf58fﲑ", num)))
						{
							num2 = 0;
							continue;
						}
						return flag;
					}
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0009D164 File Offset: 0x0009C164
		private new PdfPopupIcon ᜀ()
		{
			int num = 4;
			PdfPopupIcon pdfPopupIcon;
			for (;;)
			{
				int num2;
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
					pdfPopupIcon = PdfPopupIcon.NewParagraph;
					num2 = 2;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u2017 spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("첁\ue583\ueb85\ued87", num)) as spr\u2017;
						pdfPopupIcon = this.ᜀ(spr_u.ᜅ().ToString());
						num2 = 1;
						continue;
					}
					case 1:
						return pdfPopupIcon;
					case 2:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("첁\ue583\ueb85\ued87", num)))
						{
							num2 = 0;
							continue;
						}
						return pdfPopupIcon;
					}
					break;
				}
			}
			return pdfPopupIcon;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0009D22C File Offset: 0x0009C22C
		private new PdfPopupIcon ᜀ(string A_0)
		{
			int num = 5;
			PdfPopupIcon pdfPopupIcon;
			for (;;)
			{
				pdfPopupIcon = PdfPopupIcon.NewParagraph;
				int num2 = 16;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return pdfPopupIcon;
					case 1:
						return pdfPopupIcon;
					case 2:
						return pdfPopupIcon;
					case 3:
						return pdfPopupIcon;
					case 4:
						return pdfPopupIcon;
					case 5:
						num2 = 7;
						continue;
					case 6:
						num2 = 12;
						continue;
					case 7:
						if (spr᱅.៥ == null)
						{
							num2 = 13;
							continue;
						}
						goto IL_0095;
					case 8:
						return pdfPopupIcon;
					case 9:
					{
						int num3;
						if (spr᱅.៥.TryGetValue(A_0, out num3))
						{
							num2 = 6;
							continue;
						}
						return pdfPopupIcon;
					}
					case 10:
						num2 = 11;
						continue;
					case 11:
						return pdfPopupIcon;
					case 12:
					{
						int num3;
						switch (num3)
						{
						case 0:
							pdfPopupIcon = PdfPopupIcon.Note;
							num2 = 14;
							continue;
						case 1:
							pdfPopupIcon = PdfPopupIcon.Comment;
							num2 = 0;
							continue;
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
								pdfPopupIcon = PdfPopupIcon.Help;
								num2 = 3;
								continue;
							}
							break;
						case 3:
							pdfPopupIcon = PdfPopupIcon.Insert;
							num2 = 1;
							continue;
						case 4:
							break;
						case 5:
							pdfPopupIcon = PdfPopupIcon.NewParagraph;
							num2 = 8;
							continue;
						case 6:
							pdfPopupIcon = PdfPopupIcon.Paragraph;
							num2 = 4;
							continue;
						default:
							num2 = 10;
							continue;
						}
						pdfPopupIcon = PdfPopupIcon.Key;
						num2 = 2;
						continue;
					}
					case 13:
						spr᱅.៥ = new Dictionary<string, int>(7)
						{
							{
								PdfNamedAction.b("춂\uea84\uf386\uec88", num),
								0
							},
							{
								PdfNamedAction.b("삂\uea84\uea86\ue488\uee8a\ue38cﮎ", num),
								1
							},
							{
								PdfNamedAction.b("쮂\ue084\ueb86麗", num),
								2
							},
							{
								PdfNamedAction.b("쪂\ueb84\uf486\uec88力歷", num),
								3
							},
							{
								PdfNamedAction.b("좂\ue084ﺆ", num),
								4
							},
							{
								PdfNamedAction.b("춂\ue084\uf086\ud988\uea8aﾌ\uee8e\uf690\ue192\uf494\ue796\uf198", num),
								5
							},
							{
								PdfNamedAction.b("펂\ue484\uf586\ue888\uec8aﾌ\uee8e\ue190ﮒ", num),
								6
							}
						};
						num2 = 15;
						continue;
					case 14:
						return pdfPopupIcon;
					case 15:
						goto IL_0095;
					case 16:
						if (A_0 != null)
						{
							num2 = 5;
							continue;
						}
						return pdfPopupIcon;
					}
					break;
					IL_0095:
					if (true)
					{
					}
					num2 = 9;
				}
			}
			return pdfPopupIcon;
		}

		// Token: 0x0400062B RID: 1579
		private float \u2460\u00B0\u009E\u008C;

		// Token: 0x0400062C RID: 1580
		private long[] \u25D9\u009F\u0099\u0091;

		// Token: 0x0400062D RID: 1581
		private long \u25D9\u0099\u00B0\u0096;

		// Token: 0x0400062E RID: 1582
		private bool \u2609\u00A9\u00A1\u0094;

		// Token: 0x0400062F RID: 1583
		private new spr\u202B ᜀ;

		// Token: 0x04000630 RID: 1584
		private long[] \u2593\u00AE\u008D\u0096;

		// Token: 0x04000631 RID: 1585
		private new bool ᜁ;

		// Token: 0x04000632 RID: 1586
		private PdfPopupIcon ᜂ;
	}
}
