using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents automatic field which value can be evaluated in the moment of creation.
	/// </summary>
	// Token: 0x02000EBB RID: 3771
	public abstract class PdfStaticField : PdfAutomaticField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E5A RID: 28250 RVA: 0x00596870 File Offset: 0x00595870
		public PdfStaticField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E5B RID: 28251 RVA: 0x00596890 File Offset: 0x00595890
		public PdfStaticField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E5C RID: 28252 RVA: 0x005968B0 File Offset: 0x005958B0
		public PdfStaticField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E5D RID: 28253 RVA: 0x005968D0 File Offset: 0x005958D0
		public PdfStaticField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		// Token: 0x06006E5E RID: 28254 RVA: 0x005968F0 File Offset: 0x005958F0
		protected internal override void PerformDraw(PdfCanvas graphics, PointF location, float scalingX, float scalingY)
		{
			switch (0)
			{
			default:
			{
				string value;
				PointF pointF;
				for (;;)
				{
					IL_002B:
					base.PerformDraw(graphics, location, scalingX, scalingY);
					value = this.GetValue(graphics);
					pointF = new PointF(location.X + base.Location.X, location.Y + base.Location.Y);
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (!this.ᜁ.Contains(graphics))
							{
								num = 4;
								continue;
							}
							return;
						case 1:
							return;
						case 2:
							if (true)
							{
							}
							if (this.ᜀ == null)
							{
								num = 3;
								continue;
							}
							num = 0;
							continue;
						case 3:
							goto IL_0099;
						case 4:
							graphics.DrawTemplate(this.ᜀ, pointF, new SizeF(this.ᜀ.Width * scalingX, this.ᜀ.Height * scalingY));
							this.ᜁ.Add(graphics);
							num = 1;
							continue;
						}
						goto IL_002B;
					}
					IL_0099:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00AF;
					}
				}
				IL_00AF:
				if (false)
				{
				}
				this.ᜀ = new PdfTemplate(base.GetSize());
				this.ᜀ.Graphics.DrawString(value, base.GetFont(), base.Pen, base.GetBrush(), new RectangleF(PointF.Empty, base.GetSize()), base.StringFormat);
				graphics.DrawTemplate(this.ᜀ, pointF, new SizeF(this.ᜀ.Width * scalingX, this.ᜀ.Height * scalingY));
				this.ᜁ.Add(graphics);
				return;
			}
			}
		}

		// Token: 0x04005BD9 RID: 23513
		private PdfTemplate ᜀ;

		// Token: 0x04005BDA RID: 23514
		private string[] \u25D8\u0082\u0090\u009F;

		// Token: 0x04005BDB RID: 23515
		private byte[] \u2593\u00A3\u00A7\u00A7;

		// Token: 0x04005BDC RID: 23516
		private List<PdfCanvas> ᜁ = new List<PdfCanvas>();
	}
}
