using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents automatic field to display page number within a section.
	/// </summary>
	// Token: 0x02000EB6 RID: 3766
	public class PdfSectionPageNumberField : PdfMultipleNumberValueField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E37 RID: 28215 RVA: 0x005955FC File Offset: 0x005945FC
		public PdfSectionPageNumberField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E38 RID: 28216 RVA: 0x00595610 File Offset: 0x00594610
		public PdfSectionPageNumberField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E39 RID: 28217 RVA: 0x00595624 File Offset: 0x00594624
		public PdfSectionPageNumberField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E3A RID: 28218 RVA: 0x0059563C File Offset: 0x0059463C
		public PdfSectionPageNumberField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		// Token: 0x06006E3B RID: 28219 RVA: 0x00595654 File Offset: 0x00594654
		protected internal override string GetValue(PdfCanvas graphics)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return text;
					default:
					{
						if (false)
						{
						}
						text = null;
						int num2 = 4;
						for (;;)
						{
							int num4;
							int num5;
							switch (num2)
							{
							case 0:
								goto IL_01B7;
							case 1:
								goto IL_01B7;
							case 2:
							{
								spr\u1736 spr_u;
								spr\u1736 spr_u2;
								if (spr_u.ᜅ().Equals(spr_u2.ᜅ()))
								{
									num2 = 5;
									continue;
								}
								goto IL_00B7;
							}
							case 3:
								goto IL_018F;
							case 4:
								if (graphics.Page is PdfNewPage)
								{
									num2 = 16;
									continue;
								}
								num2 = 10;
								continue;
							case 5:
							{
								int num3 = num4 + 1;
								text = spr\u1D47.ᜀ(num3, base.NumberStyle);
								num2 = 14;
								continue;
							}
							case 6:
							{
								PdfPageWidget pdfPageWidget;
								spr\u1C3E spr_u1C3E;
								spr\u2077 spr_u3 = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("솉\ue58b\uea8d\ue38f", num))) as spr\u2077;
								num4 = 0;
								num2 = 3;
								continue;
							}
							case 7:
								return text;
							case 8:
								return text;
							case 9:
							{
								PdfPageWidget pdfPageWidget = graphics.Page as PdfPageWidget;
								PdfDocumentBase document = pdfPageWidget.Document;
								spr\u1C3E spr_u1C3E2 = pdfPageWidget.Document.Catalog;
								spr\u1C3E spr_u1C3E3 = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E2.ᜈ(PdfNamedAction.b("\uda89\ued8b\ue98d\uf58f\ue191", num))) as spr\u1C3E;
								spr\u2077 spr_u4 = spr_u1C3E3.ᜈ(PdfNamedAction.b("솉\ue58b\uea8d\ue38f", num)) as spr\u2077;
								num5 = 0;
								num2 = 1;
								continue;
							}
							case 10:
								if (graphics.Page is PdfPageWidget)
								{
									num2 = 9;
									continue;
								}
								return text;
							case 11:
							{
								spr\u2077 spr_u3;
								if (num4 >= spr_u3.ᜈ())
								{
									num2 = 15;
									continue;
								}
								if (true)
								{
								}
								spr\u1736 spr_u2 = spr_u3.ᜂ(num4) as spr\u1736;
								num2 = 2;
								continue;
							}
							case 12:
							{
								spr\u2077 spr_u4;
								if (num5 >= spr_u4.ᜈ())
								{
									num2 = 7;
									continue;
								}
								PdfPageWidget pdfPageWidget;
								spr\u1736 spr_u = new spr\u1736(pdfPageWidget);
								spr\u1736 spr_u5 = spr_u4.ᜂ(num5) as spr\u1736;
								spr\u1C3E spr_u1C3E = spr_u5.ᜅ() as spr\u1C3E;
								string text2 = spr_u1C3E.ᜈ(PdfNamedAction.b("\ude89\uf58bﺍ\uf58f", num)).ToString();
								num2 = 13;
								continue;
							}
							case 13:
							{
								string text2;
								if (text2 == PdfNamedAction.b("ꖉ\udc8b\uef8d\uf78f\uf791\ue793", num))
								{
									num2 = 6;
									continue;
								}
								goto IL_0145;
							}
							case 14:
								goto IL_00B7;
							case 15:
								goto IL_0145;
							case 16:
							{
								PdfNewPage pdfNewPage = PdfDynamicField.ᜁ(graphics);
								PdfSection section = pdfNewPage.Section;
								int num6 = section.ᜃ(pdfNewPage) + 1;
								text = spr\u1D47.ᜀ(num6, base.NumberStyle);
								num2 = 8;
								continue;
							}
							case 17:
								goto IL_018F;
							}
							break;
							IL_00B7:
							num4++;
							num2 = 17;
							continue;
							IL_0145:
							num5++;
							num2 = 0;
							continue;
							IL_018F:
							num2 = 11;
							continue;
							IL_01B7:
							num2 = 12;
						}
						break;
					}
					}
				}
				return text;
			}
			}
		}
	}
}
