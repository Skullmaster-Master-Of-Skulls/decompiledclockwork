using System;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents page number field.
	/// </summary>
	// Token: 0x02000EBE RID: 3774
	public class PdfPageNumberField : PdfMultipleNumberValueField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E6B RID: 28267 RVA: 0x00596DCC File Offset: 0x00595DCC
		public PdfPageNumberField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E6C RID: 28268 RVA: 0x00596DE0 File Offset: 0x00595DE0
		public PdfPageNumberField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E6D RID: 28269 RVA: 0x00596DF4 File Offset: 0x00595DF4
		public PdfPageNumberField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E6E RID: 28270 RVA: 0x00596E0C File Offset: 0x00595E0C
		public PdfPageNumberField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		// Token: 0x06006E6F RID: 28271 RVA: 0x00596E24 File Offset: 0x00595E24
		protected internal override string GetValue(PdfCanvas graphics)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = null;
					int num = 11;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							text = (num2 + 1).ToString();
							num = 3;
							continue;
						case 1:
							goto IL_01F0;
						case 2:
						{
							PdfPageWidget pdfPageWidget = PdfDynamicField.ᜀ(graphics);
							text = this.InternalLoadedGetValue(pdfPageWidget);
							num = 17;
							continue;
						}
						case 3:
							goto IL_00A3;
						case 4:
						{
							PdfNewPage pdfNewPage;
							if (pdfNewPage.Section.ᜎ is spr\u2586)
							{
								num = 7;
								continue;
							}
							text = this.InternalGetValue(pdfNewPage);
							num = 5;
							continue;
						}
						case 5:
							return text;
						case 6:
						{
							PdfNewPage pdfNewPage2;
							if (pdfNewPage2.Dictionary.Equals(graphics.Page.Dictionary))
							{
								num = 0;
								continue;
							}
							goto IL_00A3;
						}
						case 7:
						{
							PdfNewPage pdfNewPage;
							spr\u2586 spr_u = pdfNewPage.Section.ᜎ as spr\u2586;
							int count = (pdfNewPage.Section.ᜎ as spr\u2586).Pages.Count;
							num2 = 0;
							if (true)
							{
							}
							num = 8;
							continue;
						}
						case 8:
							goto IL_01F0;
						case 9:
							return text;
						case 10:
						{
							spr\u2586 spr_u;
							PdfNewPage pdfNewPage2 = spr_u.Pages[num2] as PdfNewPage;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_006A;
							default:
								if (false)
								{
								}
								num = 6;
								continue;
							}
							break;
						}
						case 11:
							goto IL_006A;
						case 12:
						{
							PdfNewPage pdfNewPage = PdfDynamicField.ᜁ(graphics);
							num = 4;
							continue;
						}
						case 13:
						{
							int count;
							if (num2 >= count)
							{
								num = 15;
								continue;
							}
							num = 16;
							continue;
						}
						case 14:
							if (graphics.Page is PdfPageWidget)
							{
								num = 2;
								continue;
							}
							return text;
						case 15:
							num = 9;
							continue;
						case 16:
						{
							spr\u2586 spr_u;
							if (spr_u.Pages[num2] is PdfNewPage)
							{
								num = 10;
								continue;
							}
							goto IL_00A3;
						}
						case 17:
							return text;
						}
						break;
						IL_006A:
						if (graphics.Page is PdfNewPage)
						{
							num = 12;
							continue;
						}
						num = 14;
						continue;
						IL_00A3:
						num2++;
						num = 1;
						continue;
						IL_01F0:
						num = 13;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06006E70 RID: 28272 RVA: 0x005970B0 File Offset: 0x005960B0
		protected string InternalGetValue(PdfNewPage page)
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
			PdfDocumentBase pdfDocumentBase = page.Section.Parent.Document;
			int num = pdfDocumentBase.Pages.IndexOf(page) + 1;
			return spr\u1D47.ᜀ(num, base.NumberStyle);
		}

		// Token: 0x06006E71 RID: 28273 RVA: 0x00597118 File Offset: 0x00596118
		protected string InternalLoadedGetValue(PdfPageWidget pageWidget)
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
			spr\u2586 spr_u = pageWidget.Document as spr\u2586;
			int num = spr_u.Pages.IndexOf(pageWidget) + 1;
			return spr\u1D47.ᜀ(num, base.NumberStyle);
		}
	}
}
