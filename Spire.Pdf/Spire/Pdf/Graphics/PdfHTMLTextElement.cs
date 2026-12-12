using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Class that represent HTML text area with the ability to span several pages.
	/// </summary>
	// Token: 0x02000EF0 RID: 3824
	public class PdfHTMLTextElement
	{
		// Token: 0x060070F3 RID: 28915 RVA: 0x005B88AC File Offset: 0x005B78AC
		public PdfHTMLTextElement()
		{
			this.ᜀ = new PdfFont(PdfFontFamily.Helvetica, 3f);
			this.ᜁ = PdfBrushes.Black;
			this.ᜂ = "";
			this.ᜃ = TextAlign.Left;
		}

		// Token: 0x060070F4 RID: 28916 RVA: 0x005B88F0 File Offset: 0x005B78F0
		public PdfHTMLTextElement(string htmlText, PdfFontBase font, PdfBrush brush)
		{
			this.ᜂ = htmlText;
			this.ᜀ = font;
			this.ᜁ = brush;
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x060070F5 RID: 28917 RVA: 0x005B8918 File Offset: 0x005B7918
		// (set) Token: 0x060070F6 RID: 28918 RVA: 0x005B895C File Offset: 0x005B795C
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

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x060070F7 RID: 28919 RVA: 0x005B89A0 File Offset: 0x005B79A0
		// (set) Token: 0x060070F8 RID: 28920 RVA: 0x005B89E4 File Offset: 0x005B79E4
		public PdfBrush Brush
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

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x060070F9 RID: 28921 RVA: 0x005B8A28 File Offset: 0x005B7A28
		// (set) Token: 0x060070FA RID: 28922 RVA: 0x005B8A6C File Offset: 0x005B7A6C
		public string HTMLText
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

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x060070FB RID: 28923 RVA: 0x005B8AB0 File Offset: 0x005B7AB0
		// (set) Token: 0x060070FC RID: 28924 RVA: 0x005B8AF4 File Offset: 0x005B7AF4
		public TextAlign TextAlign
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

		// Token: 0x060070FD RID: 28925 RVA: 0x005B8B38 File Offset: 0x005B7B38
		public PdfLayoutResult Draw(PdfNewPage page, RectangleF layoutRectangle, PdfMetafileLayoutFormat format)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0067;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 2;
					break;
				}
				for (;;)
				{
					IL_0050:
					switch (num2)
					{
					case 0:
						if (layoutRectangle.Height < 0f)
						{
							num2 = 1;
							continue;
						}
						goto IL_00BF;
					case 1:
						goto IL_00A9;
					case 3:
						goto IL_0073;
					}
					goto IL_0067;
				}
				IL_0073:
				throw new ArgumentNullException(PdfNamedAction.b("\uf786\ue888\uec8a\ue88c", num));
				IL_00A9:
				throw new ArgumentNullException(PdfNamedAction.b("\uef86\uec88\ue28a\uea8c\ue78e\ue590", num));
				IL_00BF:
				sprb sprb = new sprb();
				sprb.ᜀ(this.ᜂ, this.ᜀ, this.ᜁ);
				sprb.SelectAll();
				sprb.ᜀ(this.ᜃ);
				sprb.Width = (int)layoutRectangle.Width;
				PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor();
				float num3 = pdfUnitConvertor.ConvertUnits(layoutRectangle.Width, PdfGraphicsUnit.Point, PdfGraphicsUnit.Pixel);
				float num4 = pdfUnitConvertor.ConvertUnits(layoutRectangle.Height, PdfGraphicsUnit.Point, PdfGraphicsUnit.Pixel);
				Image image = sprᦢ.ᜀ(sprb, num3, num4);
				PdfImage pdfImage = PdfImage.FromImage(image);
				sprb.Dispose();
				return pdfImage.Draw(page, new PointF(layoutRectangle.X, layoutRectangle.Y), format);
				IL_0067:
				if (page == null)
				{
					num2 = 3;
					goto IL_0050;
				}
				num2 = 0;
				goto IL_0050;
			}
			}
		}

		// Token: 0x060070FE RID: 28926 RVA: 0x005B8CA0 File Offset: 0x005B7CA0
		public void Draw(PdfCanvas graphics, RectangleF layoutRectangle)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005F;
				default:
					if (false)
					{
					}
					num2 = 3;
					break;
				}
				for (;;)
				{
					IL_0048:
					switch (num2)
					{
					case 0:
						goto IL_006B;
					case 1:
						if (layoutRectangle.Height < 0f)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						goto IL_00BF;
					case 2:
						goto IL_00A9;
					}
					goto IL_005F;
				}
				IL_006B:
				throw new ArgumentNullException(PdfNamedAction.b("\uef87\uf889\ued8bﺍ\uf88fﮑ\uf793\ue595", num));
				IL_00A9:
				throw new ArgumentNullException(PdfNamedAction.b("\ue087\uef89\ue58b\ue98d\uf88f\ue691", num));
				IL_00BF:
				sprb sprb = new sprb();
				sprb.ᜀ(this.ᜂ, this.ᜀ, this.ᜁ);
				sprb.SelectAll();
				sprb.ᜀ(this.ᜃ);
				sprb.Width = (int)layoutRectangle.Width;
				PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor();
				float num3 = pdfUnitConvertor.ConvertUnits(layoutRectangle.Width, PdfGraphicsUnit.Point, PdfGraphicsUnit.Pixel);
				float num4 = pdfUnitConvertor.ConvertUnits(layoutRectangle.Height, PdfGraphicsUnit.Point, PdfGraphicsUnit.Pixel);
				Image image = sprᦢ.ᜀ(sprb, num3, num4);
				PdfImage pdfImage = PdfImage.FromImage(image);
				sprb.Dispose();
				pdfImage.Draw(graphics, new PointF(layoutRectangle.X, layoutRectangle.Y));
				return;
				IL_005F:
				if (graphics == null)
				{
					num2 = 0;
					goto IL_0048;
				}
				num2 = 1;
				goto IL_0048;
			}
			}
		}

		// Token: 0x060070FF RID: 28927 RVA: 0x005B8E04 File Offset: 0x005B7E04
		public PdfLayoutResult Draw(PdfNewPage page, PointF location, float width, PdfMetafileLayoutFormat format)
		{
			int num = 1;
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
				if (page != null)
				{
					sprb sprb = new sprb();
					sprb.ᜀ(this.ᜂ, this.ᜀ, this.ᜁ);
					sprb.SelectAll();
					sprb.ᜀ(this.ᜃ);
					Image image = sprᦢ.ᜀ(sprb.Rtf, width, -1f, PdfImageType.Metafile);
					RectangleF rectangleF = new RectangleF(location, new SizeF(width + 25f, (float)image.Height));
					sprb.Dispose();
					return this.Draw(page, rectangleF, format);
				}
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue080\ue482\ue084", num));
		}

		// Token: 0x06007100 RID: 28928 RVA: 0x005B8ED0 File Offset: 0x005B7ED0
		public void Draw(PdfCanvas graphics, PointF location, float width, float height)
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
			RectangleF rectangleF = new RectangleF(location, new SizeF(width, height));
			this.Draw(graphics, rectangleF);
		}

		// Token: 0x06007101 RID: 28929 RVA: 0x005B8F24 File Offset: 0x005B7F24
		public PdfLayoutResult Draw(PdfNewPage page, PointF location, float width, float height, PdfMetafileLayoutFormat format)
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
			RectangleF rectangleF = new RectangleF(location, new SizeF(width, height));
			return this.Draw(page, rectangleF, format);
		}

		// Token: 0x04005D9C RID: 23964
		private bool \u2609\u00A9\u0081\u0086;

		// Token: 0x04005D9D RID: 23965
		private int \u25D9\u008E\u008A\u008E;

		// Token: 0x04005D9E RID: 23966
		private PdfFontBase ᜀ;

		// Token: 0x04005D9F RID: 23967
		private int[] \u2460\u009B\u0094\u00AB;

		// Token: 0x04005DA0 RID: 23968
		private PdfBrush ᜁ;

		// Token: 0x04005DA1 RID: 23969
		private string ᜂ;

		// Token: 0x04005DA2 RID: 23970
		private byte[] \u2593\u0087\u0084\u00B0;

		// Token: 0x04005DA3 RID: 23971
		private TextAlign ᜃ;
	}
}
