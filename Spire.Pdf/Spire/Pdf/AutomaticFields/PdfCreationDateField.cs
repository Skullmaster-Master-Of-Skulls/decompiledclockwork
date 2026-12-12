using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents class to display creation date of the document.
	/// </summary>
	// Token: 0x02000EB4 RID: 3764
	public class PdfCreationDateField : PdfSingleValueField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E2A RID: 28202 RVA: 0x0059520C File Offset: 0x0059420C
		public PdfCreationDateField()
		{
			int num = 10;
			this.ᜀ = PdfNamedAction.b("\uec87\uee89ꮋꆍ랏\udf91\ud993놕랗붙\ue59b\ue79d\ud99f\udba1", num);
			base..ctor();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E2B RID: 28203 RVA: 0x0059523C File Offset: 0x0059423C
		public PdfCreationDateField(PdfFontBase font)
		{
			int num = 3;
			this.ᜀ = PdfNamedAction.b("\ue580\ue782ꊄꢆ꺈욊삌ꢎ뺐뒒\uec94\uee96\ue098\ue29a", num);
			base..ctor(font);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E2C RID: 28204 RVA: 0x00595270 File Offset: 0x00594270
		public PdfCreationDateField(PdfFontBase font, PdfBrush brush)
		{
			int num = 14;
			this.ᜀ = PdfNamedAction.b("\ue88b\uea8d랏붑뎓\udb95햗붙뎛릝\ud99f\udba1\udda3\udfa5", num);
			base..ctor(font, brush);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A object that specifies the font attributes (the family name, the size, and the style of the font) to use. </param>
		/// <param name="bounds">Specifies the location and size of the field.</param>
		// Token: 0x06006E2D RID: 28205 RVA: 0x005952A4 File Offset: 0x005942A4
		public PdfCreationDateField(PdfFontBase font, RectangleF bounds)
		{
			int num = 16;
			this.ᜀ = PdfNamedAction.b("\uea8d\uf48f떑뮓놕햗힙뮛놝螟\udba1\udda3\udfa5톧", num);
			base..ctor(font, bounds);
		}

		/// <summary>
		/// Gets or sets the format string.
		/// </summary>
		/// <value>The format string.</value>
		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06006E2E RID: 28206 RVA: 0x005952D8 File Offset: 0x005942D8
		// (set) Token: 0x06006E2F RID: 28207 RVA: 0x0059531C File Offset: 0x0059431C
		public string DateFormatString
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

		// Token: 0x06006E30 RID: 28208 RVA: 0x00595360 File Offset: 0x00594360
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
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							PdfNewPage pdfNewPage = PdfDynamicField.ᜁ(graphics);
							num = 5;
							continue;
						}
						case 1:
							if (graphics.Page is PdfPageWidget)
							{
								num = 3;
								continue;
							}
							return text;
						case 2:
						{
							PdfNewPage pdfNewPage;
							spr\u2586 spr_u = pdfNewPage.Section.ᜎ as spr\u2586;
							text = spr_u.DocumentInformation.CreationDate.ToString(this.ᜀ);
							num = 8;
							continue;
						}
						case 3:
							goto IL_0080;
						case 4:
							if (graphics.Page is PdfNewPage)
							{
								num = 0;
								continue;
							}
							num = 1;
							continue;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0080;
							default:
							{
								if (false)
								{
								}
								PdfNewPage pdfNewPage;
								if (pdfNewPage.Section.ᜎ is spr\u2586)
								{
									num = 2;
									continue;
								}
								PdfDocumentBase document = pdfNewPage.Document;
								text = document.DocumentInformation.CreationDate.ToString(this.ᜀ);
								num = 7;
								continue;
							}
							}
							break;
						case 6:
							return text;
						case 7:
							return text;
						case 8:
							return text;
						}
						break;
						IL_0080:
						PdfPageWidget pdfPageWidget = PdfDynamicField.ᜀ(graphics);
						spr\u2586 spr_u2 = pdfPageWidget.Document as spr\u2586;
						text = spr_u2.DocumentInformation.CreationDate.ToString(this.ᜀ);
						if (true)
						{
						}
						num = 6;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x04005BC6 RID: 23494
		private float \u2593\u008A\u0095\u008B;

		// Token: 0x04005BC7 RID: 23495
		private string \u2593\u009E\u008A\u00A6;

		// Token: 0x04005BC8 RID: 23496
		private byte \u25D8\u008B\u0099\u00A0;

		// Token: 0x04005BC9 RID: 23497
		private float \u25D8\u0081\u0082\u00A7;

		// Token: 0x04005BCA RID: 23498
		private float \u25D9\u0099\u0089\u0080;

		// Token: 0x04005BCB RID: 23499
		private new string ᜀ;
	}
}
