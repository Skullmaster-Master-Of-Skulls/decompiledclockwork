using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Describes an ellipse shape.
	/// </summary>
	// Token: 0x02000F09 RID: 3849
	public class PdfEllipse : PdfRectangleArea
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x060071FF RID: 29183 RVA: 0x005C6DF0 File Offset: 0x005C5DF0
		public PdfEllipse(float width, float height)
			: this(0f, 0f, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007200 RID: 29184 RVA: 0x005C6E10 File Offset: 0x005C5E10
		public PdfEllipse(PdfPen pen, float width, float height)
			: this(pen, 0f, 0f, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007201 RID: 29185 RVA: 0x005C6E30 File Offset: 0x005C5E30
		public PdfEllipse(PdfBrush brush, float width, float height)
			: this(brush, 0f, 0f, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007202 RID: 29186 RVA: 0x005C6E50 File Offset: 0x005C5E50
		public PdfEllipse(PdfPen pen, PdfBrush brush, float width, float height)
			: this(pen, brush, 0f, 0f, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007203 RID: 29187 RVA: 0x005C6E74 File Offset: 0x005C5E74
		public PdfEllipse(float x, float y, float width, float height)
			: base(x, y, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x06007204 RID: 29188 RVA: 0x005C6E8C File Offset: 0x005C5E8C
		public PdfEllipse(RectangleF rectangle)
			: base(rectangle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007205 RID: 29189 RVA: 0x005C6EA0 File Offset: 0x005C5EA0
		public PdfEllipse(PdfPen pen, float x, float y, float width, float height)
			: base(pen, null, x, y, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x06007206 RID: 29190 RVA: 0x005C6EBC File Offset: 0x005C5EBC
		public PdfEllipse(PdfPen pen, RectangleF rectangle)
			: base(pen, null, rectangle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007207 RID: 29191 RVA: 0x005C6ED4 File Offset: 0x005C5ED4
		public PdfEllipse(PdfBrush brush, float x, float y, float width, float height)
			: base(null, brush, x, y, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x06007208 RID: 29192 RVA: 0x005C6EF0 File Offset: 0x005C5EF0
		public PdfEllipse(PdfBrush brush, RectangleF rectangle)
			: base(null, brush, rectangle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007209 RID: 29193 RVA: 0x005C6F08 File Offset: 0x005C5F08
		public PdfEllipse(PdfPen pen, PdfBrush brush, float x, float y, float width, float height)
			: base(pen, brush, x, y, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x0600720A RID: 29194 RVA: 0x005C6F24 File Offset: 0x005C5F24
		public PdfEllipse(PdfPen pen, PdfBrush brush, RectangleF rectangle)
			: base(pen, brush, rectangle)
		{
		}

		// Token: 0x0600720B RID: 29195 RVA: 0x005C6F3C File Offset: 0x005C5F3C
		protected PdfEllipse()
		{
		}

		/// <summary>
		/// Gets the radius X.
		/// </summary>
		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x0600720C RID: 29196 RVA: 0x005C6F50 File Offset: 0x005C5F50
		public float RadiusX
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
				return base.Width / 2f;
			}
		}

		/// <summary>
		/// Gets the radius Y.
		/// </summary>
		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x0600720D RID: 29197 RVA: 0x005C6F98 File Offset: 0x005C5F98
		public float RadiusY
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
				return base.Height / 2f;
			}
		}

		/// <summary>
		/// Gets the center point.
		/// </summary>
		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x0600720E RID: 29198 RVA: 0x005C6FE0 File Offset: 0x005C5FE0
		public PointF Center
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
				return new PointF(base.X + this.RadiusX, base.Y + this.RadiusY);
			}
		}

		// Token: 0x0600720F RID: 29199 RVA: 0x005C703C File Offset: 0x005C603C
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 9;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (graphics != null)
				{
					graphics.DrawEllipse(this.GetPen(), base.Brush, base.Bounds);
					return;
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue086ﮈ\uea8aﶌ\ue78e\uf890\uf092\ue694", num));
		}
	}
}
