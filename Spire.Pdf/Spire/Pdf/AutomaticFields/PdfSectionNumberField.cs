using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents automatic field to display
	/// </summary>
	// Token: 0x02000EB8 RID: 3768
	public class PdfSectionNumberField : PdfMultipleNumberValueField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E41 RID: 28225 RVA: 0x00595D4C File Offset: 0x00594D4C
		public PdfSectionNumberField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E42 RID: 28226 RVA: 0x00595D60 File Offset: 0x00594D60
		public PdfSectionNumberField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E43 RID: 28227 RVA: 0x00595D74 File Offset: 0x00594D74
		public PdfSectionNumberField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E44 RID: 28228 RVA: 0x00595D8C File Offset: 0x00594D8C
		public PdfSectionNumberField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		// Token: 0x06006E45 RID: 28229 RVA: 0x00595DA4 File Offset: 0x00594DA4
		protected internal override string GetValue(PdfCanvas graphics)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = null;
					int num2 = 1;
					for (;;)
					{
						int num3;
						PdfNewPage pdfNewPage;
						int num4;
						switch (num2)
						{
						case 0:
						{
							spr\u2077 spr_u;
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 2;
								continue;
							}
							spr\u1736 spr_u2 = spr_u.ᜂ(num3) as spr\u1736;
							num2 = 10;
							continue;
						}
						case 1:
							if (graphics.Page is PdfNewPage)
							{
								num2 = 18;
								continue;
							}
							num2 = 11;
							continue;
						case 2:
							return text;
						case 3:
							goto IL_0361;
						case 4:
							goto IL_0303;
						case 5:
						{
							spr\u1736 spr_u3 = pdfNewPage.Dictionary.ᜈ(PdfNamedAction.b("큿\ue381\uf683\ue385\ue687ﺉ", num)) as spr\u1736;
							spr\u1C3E spr_u1C3E = pdfNewPage.Section.ᜎ.CrossTable.ᜄ(spr_u3) as spr\u1C3E;
							spr\u2586 spr_u4 = pdfNewPage.Section.ᜎ as spr\u2586;
							spr\u1C3E spr_u1C3E2 = spr_u4.Catalog;
							spr\u1C3E spr_u1C3E3 = spr_u4.CrossTable.ᜄ(spr_u1C3E2.ᜈ(PdfNamedAction.b("큿\ue381\ue383\ue385ﮇ", num))) as spr\u1C3E;
							spr\u2077 spr_u5 = spr_u1C3E3.ᜈ(PdfNamedAction.b("쭿\ueb81\ue083\uf585", num)) as spr\u2077;
							num4 = 0;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03BB;
							default:
								if (false)
								{
								}
								num2 = 16;
								continue;
							}
							break;
						}
						case 6:
						{
							if (pdfNewPage.Section.ᜎ is spr\u2586)
							{
								num2 = 5;
								continue;
							}
							PdfDocumentBase document = pdfNewPage.Document;
							int num5 = document.Sections.IndexOf(pdfNewPage.Section) + 1;
							text = spr\u1D47.ᜀ(num5, base.NumberStyle);
							num2 = 8;
							continue;
						}
						case 7:
						{
							int num6 = num3 + 1;
							text = spr\u1D47.ᜀ(num6, base.NumberStyle);
							num2 = 3;
							continue;
						}
						case 8:
							return text;
						case 9:
						{
							PdfPageWidget pdfPageWidget = graphics.Page as PdfPageWidget;
							PdfDocumentBase document2 = pdfPageWidget.Document;
							spr\u1C3E spr_u1C3E4 = pdfPageWidget.Document.Catalog;
							spr\u1C3E spr_u1C3E5 = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E4.ᜈ(PdfNamedAction.b("큿\ue381\ue383\ue385ﮇ", num))) as spr\u1C3E;
							spr\u2077 spr_u = spr_u1C3E5.ᜈ(PdfNamedAction.b("쭿\ueb81\ue083\uf585", num)) as spr\u2077;
							spr\u1C3E spr_u1C3E6 = pdfPageWidget.Dictionary;
							spr\u1736 spr_u6 = spr_u1C3E6.ᜈ(PdfNamedAction.b("큿\ue381\uf683\ue385\ue687ﺉ", num)) as spr\u1736;
							int num7 = (int)spr_u6.ᜁ().ᜀ;
							num3 = 0;
							num2 = 17;
							continue;
						}
						case 10:
						{
							spr\u1736 spr_u2;
							if (spr\u1A7C.ᜀ(spr_u2.ᜁ(), null))
							{
								num2 = 20;
								continue;
							}
							goto IL_0361;
						}
						case 11:
							if (graphics.Page is PdfPageWidget)
							{
								num2 = 9;
								continue;
							}
							return text;
						case 12:
							goto IL_0403;
						case 13:
						{
							spr\u2077 spr_u5;
							if (num4 >= spr_u5.ᜈ())
							{
								num2 = 22;
								continue;
							}
							spr\u1736 spr_u7 = spr_u5.ᜂ(num4) as spr\u1736;
							spr\u1C3E spr_u1C3E7 = spr_u7.ᜅ() as spr\u1C3E;
							num2 = 19;
							continue;
						}
						case 14:
							goto IL_03A7;
						case 15:
							return text;
						case 16:
							goto IL_0403;
						case 17:
							goto IL_0303;
						case 18:
							goto IL_03BB;
						case 19:
						{
							if (true)
							{
							}
							spr\u1C3E spr_u1C3E;
							spr\u1C3E spr_u1C3E7;
							if (spr_u1C3E7.Equals(spr_u1C3E))
							{
								num2 = 21;
								continue;
							}
							goto IL_03A7;
						}
						case 20:
						{
							spr\u1736 spr_u2;
							int num8 = (int)spr_u2.ᜁ().ᜀ;
							num2 = 23;
							continue;
						}
						case 21:
						{
							int num9 = num4 + 1;
							text = spr\u1D47.ᜀ(num9, base.NumberStyle);
							num2 = 14;
							continue;
						}
						case 22:
							num2 = 15;
							continue;
						case 23:
						{
							int num7;
							int num8;
							if (num8 == num7)
							{
								num2 = 7;
								continue;
							}
							goto IL_0361;
						}
						}
						break;
						IL_0303:
						num2 = 0;
						continue;
						IL_0361:
						num3++;
						num2 = 4;
						continue;
						IL_03A7:
						num4++;
						num2 = 12;
						continue;
						IL_03BB:
						pdfNewPage = graphics.Page as PdfNewPage;
						num2 = 6;
						continue;
						IL_0403:
						num2 = 13;
					}
				}
				return text;
			}
			}
		}
	}
}
