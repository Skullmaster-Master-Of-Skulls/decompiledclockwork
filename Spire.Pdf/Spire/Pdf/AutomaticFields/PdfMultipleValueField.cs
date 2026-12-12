using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents automatic field which has the same value within the 
	/// </summary>
	// Token: 0x02000EB2 RID: 3762
	public abstract class PdfMultipleValueField : PdfDynamicField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E20 RID: 28192 RVA: 0x00594648 File Offset: 0x00593648
		public PdfMultipleValueField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E21 RID: 28193 RVA: 0x00594668 File Offset: 0x00593668
		public PdfMultipleValueField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E22 RID: 28194 RVA: 0x00594688 File Offset: 0x00593688
		public PdfMultipleValueField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E23 RID: 28195 RVA: 0x005946A8 File Offset: 0x005936A8
		public PdfMultipleValueField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		// Token: 0x06006E24 RID: 28196 RVA: 0x005946C8 File Offset: 0x005936C8
		protected internal override void PerformDraw(PdfCanvas graphics, PointF location, float scalingX, float scalingY)
		{
			switch (0)
			{
			default:
			{
				string value;
				spr\u25E7 spr_u25E;
				for (;;)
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
						base.PerformDraw(graphics, location, scalingX, scalingY);
						value = this.GetValue(graphics);
						break;
					}
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						PdfTemplate pdfTemplate;
						float num2;
						switch (num)
						{
						case 0:
							if (this.ᜀ.ContainsKey(graphics))
							{
								num = 7;
								continue;
							}
							pdfTemplate = new PdfTemplate(base.GetSize());
							this.ᜀ[graphics] = new spr\u25E7(pdfTemplate, value);
							pdfTemplate.Graphics.DrawString(value, base.GetFont(), base.Pen, base.GetBrush(), new RectangleF(PointF.Empty, base.GetSize()), base.StringFormat);
							num2 = 0f;
							num = 2;
							continue;
						case 1:
							return;
						case 2:
							if (base.StringFormat.Alignment == PdfTextAlignment.Right)
							{
								num = 5;
								continue;
							}
							goto IL_017F;
						case 3:
							if (spr_u25E.ᜁ() != value)
							{
								num = 4;
								continue;
							}
							return;
						case 4:
							goto IL_017D;
						case 5:
							num2 = base.GetSize().Width;
							num = 6;
							continue;
						case 6:
							goto IL_017F;
						case 7:
							spr_u25E = this.ᜀ[graphics];
							num = 3;
							continue;
						}
						break;
						IL_017F:
						PointF pointF = new PointF(location.X + base.Location.X - num2, location.Y + base.Location.Y);
						graphics.DrawTemplate(pdfTemplate, pointF, new SizeF(pdfTemplate.Width * scalingX, pdfTemplate.Height * scalingY));
						num = 1;
					}
				}
				IL_017D:
				SizeF size = base.GetSize();
				spr_u25E.ᜀ().Reset(size);
				spr_u25E.ᜀ().Graphics.DrawString(value, base.GetFont(), base.Pen, base.GetBrush(), new RectangleF(PointF.Empty, size), base.StringFormat);
				return;
			}
			}
		}

		// Token: 0x04005BBB RID: 23483
		private byte \u25D9\u00AD\u00A6\u00AC;

		// Token: 0x04005BBC RID: 23484
		private byte[] \u25D8\u0098\u00A9\u0082;

		// Token: 0x04005BBD RID: 23485
		private int \u2609\u0088\u009B\u008E;

		// Token: 0x04005BBE RID: 23486
		private string[] \u2460\u0096\u0096\u0094;

		// Token: 0x04005BBF RID: 23487
		private new Dictionary<PdfCanvas, spr\u25E7> ᜀ = new Dictionary<PdfCanvas, spr\u25E7>();
	}
}
