using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the class for text web link annotation.
	/// </summary>
	// Token: 0x020000D7 RID: 215
	public class PdfTextWebLink : PdfTextWidget
	{
		/// <summary>
		/// Gets or sets the Url address.
		/// </summary>
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x000A2E1C File Offset: 0x000A1E1C
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x000A2E60 File Offset: 0x000A1E60
		public string Url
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
				int num = 15;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (value.Length == 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_00A6;
					case 2:
						goto IL_0058;
					case 3:
						goto IL_0090;
					}
					if (value == null)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0092;
						default:
							if (false)
							{
							}
							num2 = 2;
							break;
						}
					}
					else
					{
						num2 = 1;
					}
				}
				IL_0058:
				goto IL_0092;
				IL_0090:
				throw new ArgumentException(PdfNamedAction.b("\ud88cﶎ\ufd90뎒뢔랖\uea98\uef9a\uef9c\uf69e쾠쒢薤쒦좨얪趬솮\udeb0잲閴햶\udcb8鮺\ud8bc튾뇀럂별", num));
				IL_0092:
				throw new ArgumentNullException(PdfNamedAction.b("\uf88cﶎ\ufd90", num));
				IL_00A6:
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Draws a Text Web Link on the Page
		/// </summary>
		/// <param name="page">The page where the annotation should be placed.</param>
		/// <param name="location">The location of the annotation.</param>
		/// <returns>Pdf Layout result</returns>
		// Token: 0x0600075F RID: 1887 RVA: 0x000A2F30 File Offset: 0x000A1F30
		public PdfLayoutResult DrawTextWebLink(PdfNewPage page, PointF location)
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
			SizeF sizeF = base.Font.MeasureString(base.Value);
			RectangleF rectangleF = new RectangleF(location, sizeF);
			this.ᜁ = new PdfUriAnnotation(rectangleF, this.Url);
			this.ᜁ.Border = new PdfAnnotationBorder(0f, 0f, 0f);
			page.Annotations.Add(this.ᜁ);
			return base.Draw(page, location);
		}

		/// <summary>
		/// Draw a Text Web Link on the Graphics
		/// </summary>
		/// <param name="g">The  object specifies where annotation should be placed..</param>
		/// <param name="location">The location of the annotation.</param>
		// Token: 0x06000760 RID: 1888 RVA: 0x000A2FD4 File Offset: 0x000A1FD4
		public void DrawTextWebLink(PdfCanvas graphics, PointF location)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (graphics.Page is PdfPageWidget)
				{
					if (true)
					{
					}
					SizeF sizeF = base.Font.MeasureString(base.Value);
					RectangleF rectangleF = new RectangleF(new PointF(location.X, graphics.Page.Size.Height - (location.Y + 40f)), sizeF);
					this.ᜁ = new PdfUriAnnotation(rectangleF, this.Url);
					this.ᜁ.Border = new PdfAnnotationBorder(0f, 0f, 0f);
					graphics.Page.AnnotationsWidget.Add(this.ᜁ);
					base.Draw(graphics, location);
					return;
				}
				break;
			}
			PdfNewPage pdfNewPage = new PdfNewPage();
			pdfNewPage.ᜄ = graphics.Page.ᜄ;
			SizeF sizeF2 = base.Font.MeasureString(base.Value);
			RectangleF rectangleF2 = new RectangleF(location, sizeF2);
			this.ᜁ = new PdfUriAnnotation(rectangleF2, this.Url);
			this.ᜁ.Border = new PdfAnnotationBorder(0f, 0f, 0f);
			pdfNewPage = graphics.Page as PdfNewPage;
			pdfNewPage.Annotations.Add(this.ᜁ);
			base.Draw(graphics, location);
		}

		// Token: 0x040006FA RID: 1786
		private byte \u25D9\u00AD\u00A3\u00A8;

		// Token: 0x040006FB RID: 1787
		private string \u25D8ª\u0093\u0089;

		// Token: 0x040006FC RID: 1788
		private long \u25D8\u008D\u00AD\u0092;

		// Token: 0x040006FD RID: 1789
		private bool[] \u2593\u00AB\u0080\u009E;

		// Token: 0x040006FE RID: 1790
		private float[] \u2593\u0087\u0091\u00B0;

		// Token: 0x040006FF RID: 1791
		private byte \u25D9\u0087\u009A\u008F;

		// Token: 0x04000700 RID: 1792
		private new string ᜀ;

		// Token: 0x04000701 RID: 1793
		private PdfUriAnnotation ᜁ;
	}
}
