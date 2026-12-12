using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents automatic field which has the same value 
	/// in the whole document.
	/// </summary>
	// Token: 0x02000EB3 RID: 3763
	public abstract class PdfSingleValueField : PdfDynamicField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E25 RID: 28197 RVA: 0x00594904 File Offset: 0x00593904
		public PdfSingleValueField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E26 RID: 28198 RVA: 0x00594930 File Offset: 0x00593930
		public PdfSingleValueField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E27 RID: 28199 RVA: 0x0059495C File Offset: 0x0059395C
		public PdfSingleValueField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E28 RID: 28200 RVA: 0x00594988 File Offset: 0x00593988
		public PdfSingleValueField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		// Token: 0x06006E29 RID: 28201 RVA: 0x005949B4 File Offset: 0x005939B4
		protected internal override void PerformDraw(PdfCanvas graphics, PointF location, float scalingX, float scalingY)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				spr\u25E7 spr_u25E;
				spr\u25E7 spr_u25E2;
				string value2;
				spr\u25E7 spr_u25E3;
				string value3;
				PdfDocumentBase document;
				spr\u2586 spr_u3;
				for (;;)
				{
					switch (num)
					{
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0138;
						default:
							goto IL_07D2;
						}
						break;
					case 2:
						if (!this.ᜁ.Contains(graphics))
						{
							num = 9;
							continue;
						}
						return;
					case 3:
					{
						SizeF size = base.GetSize();
						spr_u25E.ᜀ().Reset(size);
						string value;
						spr_u25E.ᜀ().Graphics.DrawString(value, base.GetFont(), base.Pen, base.GetBrush(), new RectangleF(PointF.Empty, size), base.StringFormat);
						num = 7;
						continue;
					}
					case 4:
					{
						spr\u2586 spr_u;
						if (this.ᜀ.ContainsKey(spr_u))
						{
							num = 27;
							continue;
						}
						PdfTemplate pdfTemplate = new PdfTemplate(base.GetSize());
						string value;
						this.ᜀ[spr_u] = new spr\u25E7(pdfTemplate, value);
						pdfTemplate.Graphics.DrawString(value, base.GetFont(), base.Pen, base.GetBrush(), new RectangleF(PointF.Empty, base.GetSize()), base.StringFormat);
						PointF pointF = new PointF(location.X + base.Location.X, location.Y + base.Location.Y);
						graphics.DrawTemplate(pdfTemplate, pointF, new SizeF(pdfTemplate.Width * scalingX, pdfTemplate.Height * scalingY));
						this.ᜁ.Add(graphics);
						num = 16;
						continue;
					}
					case 5:
						if (spr_u25E2.ᜁ() != value2)
						{
							num = 13;
							continue;
						}
						goto IL_0336;
					case 6:
					{
						SizeF size2 = base.GetSize();
						spr_u25E3.ᜀ().Reset(size2);
						spr_u25E3.ᜀ().Graphics.DrawString(value3, base.GetFont(), base.Pen, base.GetBrush(), new RectangleF(PointF.Empty, size2), base.StringFormat);
						num = 20;
						continue;
					}
					case 7:
						goto IL_0364;
					case 8:
						if (!this.ᜁ.Contains(graphics))
						{
							num = 11;
							continue;
						}
						return;
					case 9:
						goto IL_035F;
					case 10:
						spr_u25E3 = this.ᜀ[document];
						num = 23;
						continue;
					case 11:
						goto IL_038D;
					case 12:
					{
						base.PerformDraw(graphics, location, scalingX, scalingY);
						PdfPageWidget pdfPageWidget = PdfDynamicField.ᜀ(graphics);
						spr\u2586 spr_u = pdfPageWidget.Document as spr\u2586;
						string value = this.GetValue(graphics);
						num = 4;
						continue;
					}
					case 13:
						goto IL_0138;
					case 14:
						if (!this.ᜁ.Contains(graphics))
						{
							num = 1;
							continue;
						}
						return;
					case 15:
					{
						string value;
						if (spr_u25E.ᜁ() != value)
						{
							num = 3;
							continue;
						}
						goto IL_0364;
					}
					case 16:
						goto IL_0464;
					case 17:
					{
						base.PerformDraw(graphics, location, scalingX, scalingY);
						PdfNewPage pdfNewPage = PdfDynamicField.ᜁ(graphics);
						num = 26;
						continue;
					}
					case 18:
					{
						spr\u2586 spr_u2;
						if (this.ᜀ.ContainsKey(spr_u2))
						{
							num = 25;
							continue;
						}
						goto IL_0702;
					}
					case 19:
					{
						PdfNewPage pdfNewPage;
						spr_u3 = pdfNewPage.Section.ᜎ as spr\u2586;
						base.PerformDraw(graphics, location, scalingX, scalingY);
						PdfDynamicField.ᜁ(graphics);
						spr\u2586 spr_u2 = pdfNewPage.Section.ᜎ as spr\u2586;
						value2 = this.GetValue(graphics);
						num = 18;
						continue;
					}
					case 20:
						goto IL_010A;
					case 21:
						if (this.ᜀ.ContainsKey(document))
						{
							num = 10;
							continue;
						}
						goto IL_0645;
					case 22:
						if (graphics.Page is PdfPageWidget)
						{
							num = 12;
							continue;
						}
						return;
					case 23:
						if (spr_u25E3.ᜁ() != value3)
						{
							num = 6;
							continue;
						}
						goto IL_010A;
					case 24:
						goto IL_0336;
					case 25:
						if (true)
						{
						}
						spr_u25E2 = this.ᜀ[spr_u3];
						num = 5;
						continue;
					case 26:
					{
						PdfNewPage pdfNewPage;
						if (pdfNewPage.Section.ᜎ is spr\u2586)
						{
							num = 19;
							continue;
						}
						document = pdfNewPage.Document;
						value3 = this.GetValue(graphics);
						num = 21;
						continue;
					}
					case 27:
					{
						spr\u2586 spr_u;
						spr_u25E = this.ᜀ[spr_u];
						num = 15;
						continue;
					}
					}
					if (graphics.Page is PdfNewPage)
					{
						num = 17;
						continue;
					}
					num = 22;
					continue;
					IL_010A:
					num = 14;
					continue;
					IL_0138:
					SizeF size3 = base.GetSize();
					spr_u25E2.ᜀ().Reset(size3);
					spr_u25E2.ᜀ().Graphics.DrawString(value2, base.GetFont(), base.Pen, base.GetBrush(), new RectangleF(PointF.Empty, size3), base.StringFormat);
					num = 24;
					continue;
					IL_0336:
					num = 2;
					continue;
					IL_0364:
					num = 8;
				}
				IL_035F:
				PointF pointF2 = new PointF(location.X + base.Location.X, location.Y + base.Location.Y);
				graphics.DrawTemplate(spr_u25E2.ᜀ(), pointF2, new SizeF(spr_u25E2.ᜀ().Width * scalingX, spr_u25E2.ᜀ().Height * scalingY));
				this.ᜁ.Add(graphics);
				return;
				IL_038D:
				PointF pointF3 = new PointF(location.X + base.Location.X, location.Y + base.Location.Y);
				graphics.DrawTemplate(spr_u25E.ᜀ(), pointF3, new SizeF(spr_u25E.ᜀ().Width * scalingX, spr_u25E.ᜀ().Height * scalingY));
				this.ᜁ.Add(graphics);
				return;
				IL_0464:
				return;
				IL_0645:
				PdfTemplate pdfTemplate2 = new PdfTemplate(base.GetSize());
				this.ᜀ[document] = new spr\u25E7(pdfTemplate2, value3);
				pdfTemplate2.Graphics.DrawString(value3, base.GetFont(), base.Pen, base.GetBrush(), new RectangleF(PointF.Empty, base.GetSize()), base.StringFormat);
				PointF pointF4 = new PointF(location.X + base.Location.X, location.Y + base.Location.Y);
				graphics.DrawTemplate(pdfTemplate2, pointF4, new SizeF(pdfTemplate2.Width * scalingX, pdfTemplate2.Height * scalingY));
				this.ᜁ.Add(graphics);
				return;
				IL_0702:
				PdfTemplate pdfTemplate3 = new PdfTemplate(base.GetSize());
				this.ᜀ[spr_u3] = new spr\u25E7(pdfTemplate3, value2);
				pdfTemplate3.Graphics.DrawString(value2, base.GetFont(), base.Pen, base.GetBrush(), new RectangleF(PointF.Empty, base.GetSize()), base.StringFormat);
				PointF pointF5 = new PointF(location.X + base.Location.X, location.Y + base.Location.Y);
				graphics.DrawTemplate(pdfTemplate3, pointF5, new SizeF(pdfTemplate3.Width * scalingX, pdfTemplate3.Height * scalingY));
				this.ᜁ.Add(graphics);
				return;
				IL_07D2:
				if (false)
				{
				}
				PointF pointF6 = new PointF(location.X + base.Location.X, location.Y + base.Location.Y);
				graphics.DrawTemplate(spr_u25E3.ᜀ(), pointF6, new SizeF(spr_u25E3.ᜀ().Width * scalingX, spr_u25E3.ᜀ().Height * scalingY));
				this.ᜁ.Add(graphics);
				return;
			}
			}
		}

		// Token: 0x04005BC0 RID: 23488
		private float \u2609\u0098\u00A0\u008B;

		// Token: 0x04005BC1 RID: 23489
		private int[] \u2593\u00A1\u009F\u0095;

		// Token: 0x04005BC2 RID: 23490
		private new Dictionary<PdfDocumentBase, spr\u25E7> ᜀ = new Dictionary<PdfDocumentBase, spr\u25E7>();

		// Token: 0x04005BC3 RID: 23491
		private int[] \u25D9\u0098\u0089\u008D;

		// Token: 0x04005BC4 RID: 23492
		private byte \u2460\u00AE\u0092\u00AD;

		// Token: 0x04005BC5 RID: 23493
		private new List<PdfCanvas> ᜁ = new List<PdfCanvas>();
	}
}
