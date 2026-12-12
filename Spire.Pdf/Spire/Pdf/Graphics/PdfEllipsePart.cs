using System;
using System.Drawing;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// The base class of arc and pie shapes.
	/// </summary>
	// Token: 0x02000F0A RID: 3850
	public abstract class PdfEllipsePart : PdfRectangleArea
	{
		/// <summary>
		/// Gets or sets the start angle.
		/// </summary>
		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06007210 RID: 29200 RVA: 0x005C70B4 File Offset: 0x005C60B4
		// (set) Token: 0x06007211 RID: 29201 RVA: 0x005C70F8 File Offset: 0x005C60F8
		public float StartAngle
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

		/// <summary>
		/// Gets or sets the sweep angle.
		/// </summary>
		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06007212 RID: 29202 RVA: 0x005C713C File Offset: 0x005C613C
		// (set) Token: 0x06007213 RID: 29203 RVA: 0x005C7180 File Offset: 0x005C6180
		public float SweepAngle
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

		// Token: 0x06007214 RID: 29204 RVA: 0x005C71C4 File Offset: 0x005C61C4
		protected PdfEllipsePart()
		{
		}

		// Token: 0x06007215 RID: 29205 RVA: 0x005C71D8 File Offset: 0x005C61D8
		protected PdfEllipsePart(float x, float y, float width, float height, float startAngle, float sweepAngle)
			: base(x, y, width, height)
		{
			this.ᜀ = startAngle;
			this.ᜁ = sweepAngle;
		}

		// Token: 0x06007216 RID: 29206 RVA: 0x005C7200 File Offset: 0x005C6200
		protected PdfEllipsePart(RectangleF rectangle, float startAngle, float sweepAngle)
			: base(rectangle)
		{
			this.ᜀ = startAngle;
			this.ᜁ = sweepAngle;
		}

		// Token: 0x06007217 RID: 29207 RVA: 0x005C7224 File Offset: 0x005C6224
		protected PdfEllipsePart(PdfPen pen, PdfBrush brush, float x, float y, float width, float height, float startAngle, float sweepAngle)
			: base(pen, brush, x, y, width, height)
		{
			this.ᜀ = startAngle;
			this.ᜁ = sweepAngle;
		}

		// Token: 0x06007218 RID: 29208 RVA: 0x005C7250 File Offset: 0x005C6250
		protected PdfEllipsePart(PdfPen pen, PdfBrush brush, RectangleF rectangle, float startAngle, float sweepAngle)
			: base(pen, brush, rectangle)
		{
			this.ᜀ = startAngle;
			this.ᜁ = sweepAngle;
		}

		// Token: 0x04005E3E RID: 24126
		private bool \u2593\u00A0\u00AD\u0085;

		// Token: 0x04005E3F RID: 24127
		private new float ᜀ;

		// Token: 0x04005E40 RID: 24128
		private float ᜁ;
	}
}
