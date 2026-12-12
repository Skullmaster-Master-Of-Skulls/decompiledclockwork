using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents information about cell style.
	/// </summary>
	// Token: 0x0200010B RID: 267
	public class PdfCellStyle
	{
		/// <summary>
		/// Gets or sets the font.
		/// </summary>
		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x000AC954 File Offset: 0x000AB954
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x000AC9D8 File Offset: 0x000AB9D8
		public PdfFontBase Font
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0065;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0065;
						default:
							if (false)
							{
							}
							this.ᜀ = PdfNewDocument.DefaultFont;
							num = 0;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜀ != null)
					{
						break;
					}
					num = 1;
				}
				IL_0065:
				return this.ᜀ;
			}
			set
			{
				int num = 12;
				if (value == null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						throw new ArgumentNullException(PdfNamedAction.b("첉\ue38b\ue08d\ue48f", num));
					}
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets or sets the string format of the cell text.
		/// </summary>
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x000ACA3C File Offset: 0x000ABA3C
		// (set) Token: 0x060008D5 RID: 2261 RVA: 0x000ACA80 File Offset: 0x000ABA80
		public PdfStringFormat StringFormat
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
				return this.ᜁ;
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the font which will be used to draw text outlines.
		/// </summary>
		/// <remarks>It should be null for default text representation.</remarks>
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x000ACAC4 File Offset: 0x000ABAC4
		// (set) Token: 0x060008D7 RID: 2263 RVA: 0x000ACB08 File Offset: 0x000ABB08
		public PdfPen TextPen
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
			}
		}

		/// <summary>
		/// Gets or sets the brush which will be used to draw font.
		/// </summary>
		/// <remarks>This brush will be used to fill glyphs interior, which is the default.</remarks>
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x000ACB4C File Offset: 0x000ABB4C
		// (set) Token: 0x060008D9 RID: 2265 RVA: 0x000ACB90 File Offset: 0x000ABB90
		public PdfBrush TextBrush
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
				return this.ᜃ;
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets or sets the pen with which the border will be drawn.
		/// </summary>
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x000ACBD4 File Offset: 0x000ABBD4
		// (set) Token: 0x060008DB RID: 2267 RVA: 0x000ACC18 File Offset: 0x000ABC18
		public PdfPen BorderPen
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
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets or sets the brush with which the background will be drawn.
		/// </summary>
		/// <remarks>It's null by default.</remarks>
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x000ACC5C File Offset: 0x000ABC5C
		// (set) Token: 0x060008DD RID: 2269 RVA: 0x000ACCA0 File Offset: 0x000ABCA0
		public PdfBrush BackgroundBrush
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060008DE RID: 2270 RVA: 0x000ACCE4 File Offset: 0x000ABCE4
		public PdfCellStyle()
		{
			this.ᜃ = PdfBrushes.Black;
			this.ᜄ = PdfPens.Black;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="fontBrush">The font brush.</param>
		/// <param name="borderPen">The border pen.</param>
		// Token: 0x060008DF RID: 2271 RVA: 0x000ACD10 File Offset: 0x000ABD10
		public PdfCellStyle(PdfFontBase font, PdfBrush fontBrush, PdfPen borderPen)
		{
			int num = 11;
			base..ctor();
			if (font == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uef88\ue48a\ue38cﮎ", num));
			}
			if (fontBrush == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uef88\ue48a\ue38cﮎ펐\ue192\ue094\ue496\uf198", num));
			}
			if (borderPen == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ueb88\ue48aﾌ\ueb8e\uf490\ue192얔\uf296\uf798", num));
			}
			this.ᜀ = font;
			this.ᜃ = fontBrush;
			this.ᜄ = borderPen;
		}

		// Token: 0x04000856 RID: 2134
		private PdfFontBase ᜀ;

		// Token: 0x04000857 RID: 2135
		private PdfStringFormat ᜁ;

		// Token: 0x04000858 RID: 2136
		private PdfPen ᜂ;

		// Token: 0x04000859 RID: 2137
		private string[] \u25D9\u009C\u0080\u0089;

		// Token: 0x0400085A RID: 2138
		private float[] \u25D9\u0091\u00A7\u00A7;

		// Token: 0x0400085B RID: 2139
		private float[] \u2460\u0085\u008C\u009A;

		// Token: 0x0400085C RID: 2140
		private PdfBrush ᜃ;

		// Token: 0x0400085D RID: 2141
		private long[] \u2609\u0085ª\u009F;

		// Token: 0x0400085E RID: 2142
		private PdfPen ᜄ;

		// Token: 0x0400085F RID: 2143
		private PdfBrush ᜅ;
	}
}
