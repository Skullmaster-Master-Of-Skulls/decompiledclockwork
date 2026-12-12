using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the text area with the ability to span several pages.
	/// </summary>
	// Token: 0x020000D8 RID: 216
	public class PdfTextWidget : PdfLayoutWidget
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000761 RID: 1889 RVA: 0x000A3144 File Offset: 0x000A2144
		public PdfTextWidget()
		{
			this.ᜀ = string.Empty;
			this.ᜁ = string.Empty;
			base..ctor();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The text.</param>
		// Token: 0x06000762 RID: 1890 RVA: 0x000A3170 File Offset: 0x000A2170
		public PdfTextWidget(string text)
		{
			int num = 13;
			this.ᜀ = string.Empty;
			this.ᜁ = string.Empty;
			base..ctor();
			if (text == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﾊ\ue88c\uf78e\ue590", num));
			}
			this.ᜀ = text;
			text = PdfFont.ᜀ(text);
			this.ᜁ = text;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="font">The font.</param>
		// Token: 0x06000763 RID: 1891 RVA: 0x000A31D4 File Offset: 0x000A21D4
		public PdfTextWidget(string text, PdfFontBase font)
		{
			int num = 15;
			this.ᜀ = string.Empty;
			this.ᜁ = string.Empty;
			base..ctor();
			if (text == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("歷\uea8e\ue990\ue792", num));
			}
			if (font == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ueb8c\ue08eﾐ\ue792", num));
			}
			bool flag = false;
			if (font is PdfCjkStandardFont)
			{
				flag = true;
			}
			else if (font is PdfTrueTypeFont && (font as PdfTrueTypeFont).Unicode)
			{
				flag = true;
			}
			if (!flag)
			{
				text = PdfFont.ᜀ(text);
			}
			this.ᜀ = text;
			this.ᜄ = font;
			if (this.ᜄ is PdfFont)
			{
				this.ᜁ = PdfFont.ᜀ(this.ᜀ);
				return;
			}
			this.ᜁ = this.ᜀ;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		// Token: 0x06000764 RID: 1892 RVA: 0x000A32B8 File Offset: 0x000A22B8
		public PdfTextWidget(string text, PdfFontBase font, PdfPen pen)
			: this(text, font)
		{
			this.ᜂ = pen;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06000765 RID: 1893 RVA: 0x000A32D4 File Offset: 0x000A22D4
		public PdfTextWidget(string text, PdfFontBase font, PdfBrush brush)
			: this(text, font)
		{
			this.ᜃ = brush;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="format">The format.</param>
		// Token: 0x06000766 RID: 1894 RVA: 0x000A32F0 File Offset: 0x000A22F0
		public PdfTextWidget(string text, PdfFontBase font, PdfPen pen, PdfBrush brush, PdfStringFormat format)
			: this(text, font, pen)
		{
			this.ᜃ = brush;
			this.ᜅ = format;
		}

		/// <summary>
		/// Gets or sets a value indicating the text that should be printed.
		/// </summary>
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x000A3318 File Offset: 0x000A2318
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x000A335C File Offset: 0x000A235C
		public string Text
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
				int num = 2;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0044;
					case 1:
						if (this.ᜄ != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0046;
					case 2:
						goto IL_00AC;
					case 3:
						goto IL_0046;
					case 4:
						if (this.ᜄ is PdfFont)
						{
							num2 = 3;
							continue;
						}
						this.ᜁ = value;
						num2 = 2;
						continue;
					case 5:
						goto IL_0062;
					case 6:
						num2 = 4;
						continue;
					}
					if (value == null)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AC;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					IL_0046:
					this.ᜁ = PdfFont.ᜀ(value);
					if (true)
					{
					}
					num2 = 5;
				}
				IL_0044:
				throw new ArgumentNullException(PdfNamedAction.b("푿\ue781ﲃ\uf285", num));
				IL_0062:
				IL_00AC:
				this.ᜀ = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x000A346C File Offset: 0x000A246C
		internal string Value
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
		}

		/// <summary>
		/// Gets or sets a pen that will be used to draw the text.
		/// </summary>
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x000A34B0 File Offset: 0x000A24B0
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x000A34F4 File Offset: 0x000A24F4
		public PdfPen Pen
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
		/// Gets or sets the brush that will be used to draw the text.
		/// </summary>
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x000A3538 File Offset: 0x000A2538
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x000A357C File Offset: 0x000A257C
		public PdfBrush Brush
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
		/// Gets or sets a font that will be used to draw the text.
		/// </summary>
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x000A35C0 File Offset: 0x000A25C0
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x000A3604 File Offset: 0x000A2604
		public PdfFontBase Font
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
				int num = 1;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0060;
						default:
							goto IL_007E;
						}
						break;
					case 1:
						if (this.ᜄ is PdfFont)
						{
							num2 = 3;
							continue;
						}
						goto IL_00D5;
					case 2:
						goto IL_004E;
					case 3:
						num2 = 4;
						continue;
					case 4:
						if (this.ᜀ != null)
						{
							goto IL_0060;
						}
						goto IL_00D5;
					}
					if (value == null)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					this.ᜄ = value;
					num2 = 1;
					continue;
					IL_0060:
					num2 = 0;
				}
				IL_004E:
				throw new ArgumentNullException(PdfNamedAction.b("㥾\uee80\ued82\uf184", num));
				IL_007E:
				if (false)
				{
				}
				this.ᜁ = PdfFont.ᜀ(this.ᜀ);
				return;
				IL_00D5:
				this.ᜁ = this.ᜀ;
			}
		}

		/// <summary>
		/// Gets or sets text settings that will be used to draw the text.
		/// </summary>
		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x000A36F4 File Offset: 0x000A26F4
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x000A3738 File Offset: 0x000A2738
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
				return this.ᜅ;
			}
			set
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Draws the text on the page.
		/// </summary>
		/// <param name="page">Current page where the text should be drawn.</param>
		/// <param name="location">Start location on the page.</param>
		/// <param name="format">Lay outing format.</param>
		/// <returns>Lay outing result.</returns>
		// Token: 0x06000772 RID: 1906 RVA: 0x000A377C File Offset: 0x000A277C
		public PdfTextLayoutResult Draw(PdfNewPage page, PointF location, PdfTextLayout format)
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
			RectangleF rectangleF = new RectangleF(location, SizeF.Empty);
			return this.Draw(page, rectangleF, format);
		}

		/// <summary>
		/// Draws the text on the page.
		/// </summary>
		/// <param name="page">Current page where the text should be drawn.</param>
		/// <param name="location">Start location on the page.</param>
		/// <param name="width">Width of the text bounds.</param>
		/// <param name="format">Lay outing format.</param>
		/// <returns>Lay outing result.</returns>
		// Token: 0x06000773 RID: 1907 RVA: 0x000A37D0 File Offset: 0x000A27D0
		public PdfTextLayoutResult Draw(PdfNewPage page, PointF location, float width, PdfTextLayout format)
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
			RectangleF rectangleF = new RectangleF(location.X, location.Y, width, 0f);
			return this.Draw(page, rectangleF, format);
		}

		/// <summary>
		/// Draws the text on the page.
		/// </summary>
		/// <param name="page">Current page where the text should be drawn.</param>
		/// <param name="layoutRectangle">RectangleF structure that specifies the bounds of the text.</param>
		/// <param name="format">Lay outing format.</param>
		/// <returns>Lay outing result.</returns>
		// Token: 0x06000774 RID: 1908 RVA: 0x000A3830 File Offset: 0x000A2830
		public PdfTextLayoutResult Draw(PdfNewPage page, RectangleF layoutRectangle, PdfTextLayout format)
		{
			int num = 17;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0088:
				num2 = 2;
				break;
			default:
				if (false)
				{
				}
				num2 = 0;
				break;
			}
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 1:
					goto IL_005E;
				case 2:
					goto IL_0090;
				}
				if (page != null)
				{
					goto IL_0074;
				}
				num2 = 1;
			}
			IL_005E:
			throw new ArgumentNullException(PdfNamedAction.b("ﾎ\uf090\uf492\uf094", num));
			IL_0074:
			PdfLayoutParams pdfLayoutParams = new PdfLayoutParams();
			pdfLayoutParams.Page = page;
			pdfLayoutParams.Bounds = layoutRectangle;
			goto IL_0088;
			IL_0090:
			pdfLayoutParams.Format = ((format != null) ? format : new PdfTextLayout());
			PdfLayoutResult pdfLayoutResult = this.Layout(pdfLayoutParams);
			return pdfLayoutResult as PdfTextLayoutResult;
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x000A38F0 File Offset: 0x000A28F0
		internal PdfBrush ᜀ()
		{
			while (this.ᜃ == null)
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
					return PdfBrushes.Black;
				}
			}
			return this.ᜃ;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x000A3944 File Offset: 0x000A2944
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 18;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0074;
				case 1:
					goto IL_0046;
				case 2:
					if (this.Font == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A6;
				case 3:
					if (true)
					{
					}
					break;
				}
				if (graphics == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0046:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0048:
				throw new ArgumentNullException(PdfNamedAction.b("횏\ufd91望\ue295뢗蓮ﶛ\uf09d肟첡쮣튥袧좩즫躭\udeaf잱\ud8b3\udab5", num));
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf78f\ue091\uf593\ue695\uf097\uf399ﾛ\ued9d", num));
			}
			IL_0074:
			goto IL_0048;
			IL_00A6:
			graphics.DrawString(this.Value, this.Font, this.Pen, this.ᜀ(), PointF.Empty, this.StringFormat);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000A3A20 File Offset: 0x000A2A20
		protected override PdfLayoutResult Layout(PdfLayoutParams param)
		{
			int num = 8;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_003E;
				case 1:
					if (this.Font == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A6;
				case 2:
					goto IL_006C;
				}
				if (param == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_003E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0040:
				throw new ArgumentNullException(PdfNamedAction.b("삅\ue787\ue489\uf88b꺍\uf38f\uf391望뚕\uf697\uf599\ue89b뺝슟잡蒣좥\udda7용삫", num));
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf685\ue987\uf889\ued8b\ue38d", num));
			}
			IL_006C:
			goto IL_0040;
			IL_00A6:
			sprᤆ sprᤆ = new sprᤆ(this);
			return (PdfTextLayoutResult)sprᤆ.ᜃ(param);
		}

		// Token: 0x04000702 RID: 1794
		private new string ᜀ;

		// Token: 0x04000703 RID: 1795
		private string ᜁ;

		// Token: 0x04000704 RID: 1796
		private PdfPen ᜂ;

		// Token: 0x04000705 RID: 1797
		private float[] \u2593\u00A7\u0094\u0084;

		// Token: 0x04000706 RID: 1798
		private int[] \u25D9\u008C\u0097\u0090;

		// Token: 0x04000707 RID: 1799
		private int[] \u2593\u0088\u00AF\u00A0;

		// Token: 0x04000708 RID: 1800
		private PdfBrush ᜃ;

		// Token: 0x04000709 RID: 1801
		private PdfFontBase ᜄ;

		// Token: 0x0400070A RID: 1802
		private float[] \u2460\u009E\u0087\u007F;

		// Token: 0x0400070B RID: 1803
		private long[] \u25D9ª\u008E\u007F;

		// Token: 0x0400070C RID: 1804
		private long \u25D8\u0091\u009B\u0081;

		// Token: 0x0400070D RID: 1805
		private PdfStringFormat ᜅ;
	}
}
