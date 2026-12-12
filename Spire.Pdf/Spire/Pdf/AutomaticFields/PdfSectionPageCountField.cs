using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents automatic field to display number of pages in section.
	/// </summary>
	// Token: 0x02000EB7 RID: 3767
	public class PdfSectionPageCountField : PdfMultipleNumberValueField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E3C RID: 28220 RVA: 0x0059599C File Offset: 0x0059499C
		public PdfSectionPageCountField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E3D RID: 28221 RVA: 0x005959B0 File Offset: 0x005949B0
		public PdfSectionPageCountField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E3E RID: 28222 RVA: 0x005959C4 File Offset: 0x005949C4
		public PdfSectionPageCountField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E3F RID: 28223 RVA: 0x005959DC File Offset: 0x005949DC
		public PdfSectionPageCountField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		// Token: 0x06006E40 RID: 28224 RVA: 0x005959F4 File Offset: 0x005949F4
		protected internal override string GetValue(PdfCanvas graphics)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = null;
					int num2 = 13;
					for (;;)
					{
						int num3;
						int num5;
						switch (num2)
						{
						case 0:
						{
							PdfPageWidget pdfPageWidget = graphics.Page as PdfPageWidget;
							PdfDocumentBase document = pdfPageWidget.Document;
							spr\u1C3E spr_u1C3E = pdfPageWidget.Document.Catalog;
							spr\u1C3E spr_u1C3E2 = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("손\uf292\uf294\uf296\uea98", num))) as spr\u1C3E;
							spr\u2077 spr_u = spr_u1C3E2.ᜈ(PdfNamedAction.b("\uda90朗\uf194\ue496", num)) as spr\u2077;
							num3 = 0;
							num2 = 5;
							continue;
						}
						case 1:
							goto IL_0176;
						case 2:
						{
							spr\u2077 spr_u2;
							int num4 = spr_u2.ᜈ();
							text = spr\u1D47.ᜀ(num4, base.NumberStyle);
							num2 = 11;
							continue;
						}
						case 3:
							return text;
						case 4:
							if (graphics.Page is PdfPageWidget)
							{
								num2 = 0;
								continue;
							}
							return text;
						case 5:
							goto IL_01BD;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_021F;
							default:
							{
								if (false)
								{
								}
								spr\u2077 spr_u2;
								if (num5 >= spr_u2.ᜈ())
								{
									num2 = 14;
									continue;
								}
								spr\u1736 spr_u3 = spr_u2.ᜂ(num5) as spr\u1736;
								PdfPageWidget pdfPageWidget;
								spr\u1C3E spr_u1C3E3 = pdfPageWidget.CrossTable.ᜄ(spr_u3) as spr\u1C3E;
								num2 = 16;
								continue;
							}
							}
							break;
						case 7:
						{
							PdfNewPage pdfNewPage = PdfDynamicField.ᜁ(graphics);
							PdfSection section = pdfNewPage.Section;
							int num6 = section.Count;
							text = spr\u1D47.ᜀ(num6, base.NumberStyle);
							num2 = 3;
							continue;
						}
						case 8:
							return text;
						case 9:
						{
							spr\u2077 spr_u;
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 8;
								continue;
							}
							PdfPageWidget pdfPageWidget;
							new spr\u1736(pdfPageWidget);
							spr\u1736 spr_u4 = spr_u.ᜂ(num3) as spr\u1736;
							spr\u1C3E spr_u1C3E4 = spr_u4.ᜅ() as spr\u1C3E;
							string text2 = spr_u1C3E4.ᜈ(PdfNamedAction.b("얐\uea92\ue594\uf296", num)).ToString();
							num2 = 12;
							continue;
						}
						case 10:
							goto IL_01BD;
						case 11:
							goto IL_0091;
						case 12:
						{
							string text2;
							if (text2 == PdfNamedAction.b("뺐쎒\uf494\uf096ﲘ\ue89a", num))
							{
								num2 = 17;
								continue;
							}
							goto IL_012F;
						}
						case 13:
							if (graphics.Page is PdfNewPage)
							{
								num2 = 7;
								continue;
							}
							num2 = 4;
							continue;
						case 14:
							goto IL_012F;
						case 15:
							goto IL_021F;
						case 16:
						{
							PdfPageWidget pdfPageWidget;
							spr\u1C3E spr_u1C3E3;
							if (spr_u1C3E3.Equals(pdfPageWidget.Dictionary))
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							goto IL_0091;
						}
						case 17:
						{
							PdfPageWidget pdfPageWidget;
							spr\u1C3E spr_u1C3E4;
							spr\u2077 spr_u2 = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E4.ᜈ(PdfNamedAction.b("\uda90朗\uf194\ue496", num))) as spr\u2077;
							num5 = 0;
							num2 = 15;
							continue;
						}
						}
						break;
						IL_0091:
						num5++;
						num2 = 1;
						continue;
						IL_012F:
						num3++;
						num2 = 10;
						continue;
						IL_0176:
						num2 = 6;
						continue;
						IL_021F:
						goto IL_0176;
						IL_01BD:
						num2 = 9;
					}
				}
				return text;
			}
			}
		}
	}
}
