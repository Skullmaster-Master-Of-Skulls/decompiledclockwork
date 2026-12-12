using System;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represent automatic field which contains document's author name.
	/// </summary>
	// Token: 0x02000EBC RID: 3772
	public class PdfDocumentAuthorField : PdfSingleValueField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E5F RID: 28255 RVA: 0x00596AB8 File Offset: 0x00595AB8
		public PdfDocumentAuthorField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E60 RID: 28256 RVA: 0x00596ACC File Offset: 0x00595ACC
		public PdfDocumentAuthorField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E61 RID: 28257 RVA: 0x00596AE0 File Offset: 0x00595AE0
		public PdfDocumentAuthorField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E62 RID: 28258 RVA: 0x00596AF8 File Offset: 0x00595AF8
		public PdfDocumentAuthorField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		// Token: 0x06006E63 RID: 28259 RVA: 0x00596B10 File Offset: 0x00595B10
		protected internal override string GetValue(PdfCanvas graphics)
		{
			string text;
			for (;;)
			{
				text = null;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return text;
					case 1:
						goto IL_00B6;
					case 2:
						if (graphics.Page is PdfPageWidget)
						{
							num = 4;
							continue;
						}
						return text;
					case 3:
						if (graphics.Page is PdfNewPage)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						num = 2;
						continue;
					case 4:
					{
						PdfPageWidget pdfPageWidget = PdfDynamicField.ᜀ(graphics);
						text = pdfPageWidget.Document.DocumentInformation.Author;
						num = 5;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B6;
						default:
							goto IL_0089;
						}
						break;
					}
					break;
					IL_00B6:
					PdfNewPage pdfNewPage = PdfDynamicField.ᜁ(graphics);
					text = pdfNewPage.Document.DocumentInformation.Author;
					num = 0;
				}
			}
			IL_0089:
			if (false)
			{
			}
			return text;
		}
	}
}
