using System;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents total page count automatic field.
	/// </summary>
	// Token: 0x02000EBA RID: 3770
	public class PdfPageCountField : PdfSingleValueField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E53 RID: 28243 RVA: 0x005965C8 File Offset: 0x005955C8
		public PdfPageCountField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E54 RID: 28244 RVA: 0x005965E4 File Offset: 0x005955E4
		public PdfPageCountField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E55 RID: 28245 RVA: 0x00596600 File Offset: 0x00595600
		public PdfPageCountField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E56 RID: 28246 RVA: 0x0059661C File Offset: 0x0059561C
		public PdfPageCountField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		/// <summary>
		/// Gets or sets the number style.
		/// </summary>
		/// <value>The number style.</value>
		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06006E57 RID: 28247 RVA: 0x00596638 File Offset: 0x00595638
		// (set) Token: 0x06006E58 RID: 28248 RVA: 0x0059667C File Offset: 0x0059567C
		public PdfNumberStyle NumberStyle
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		// Token: 0x06006E59 RID: 28249 RVA: 0x005966C0 File Offset: 0x005956C0
		protected internal override string GetValue(PdfCanvas graphics)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IL_0057:
					text = null;
					int num = 3;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return text;
						default:
							if (false)
							{
							}
							switch (num)
							{
							case 0:
								return text;
							case 1:
							{
								PdfNewPage pdfNewPage = PdfDynamicField.ᜁ(graphics);
								num = 6;
								continue;
							}
							case 2:
								return text;
							case 3:
								if (graphics.Page is PdfNewPage)
								{
									num = 1;
									continue;
								}
								num = 4;
								continue;
							case 4:
								if (graphics.Page is PdfPageWidget)
								{
									num = 7;
									continue;
								}
								return text;
							case 5:
								return text;
							case 6:
							{
								PdfNewPage pdfNewPage;
								if (pdfNewPage.Section.ᜎ is spr\u2586)
								{
									num = 8;
									continue;
								}
								PdfDocumentBase pdfDocumentBase = pdfNewPage.Section.Parent.Document;
								int count = pdfDocumentBase.Pages.Count;
								text = spr\u1D47.ᜀ(count, this.NumberStyle);
								num = 2;
								continue;
							}
							case 7:
							{
								PdfPageWidget pdfPageWidget = PdfDynamicField.ᜀ(graphics);
								spr\u2586 spr_u = pdfPageWidget.Document as spr\u2586;
								int count2 = spr_u.Pages.Count;
								text = spr\u1D47.ᜀ(count2, this.NumberStyle);
								if (true)
								{
								}
								num = 5;
								continue;
							}
							case 8:
							{
								PdfNewPage pdfNewPage;
								PdfDocumentBase ᜎ = pdfNewPage.Section.ᜎ;
								text = (pdfNewPage.Section.ᜎ as spr\u2586).Pages.Count.ToString();
								num = 0;
								continue;
							}
							}
							goto IL_0057;
						}
					}
				}
				return text;
			}
			}
		}

		// Token: 0x04005BD7 RID: 23511
		private float \u25D8\u0098\u008E\u0089;

		// Token: 0x04005BD8 RID: 23512
		private new PdfNumberStyle ᜀ = PdfNumberStyle.Numeric;
	}
}
