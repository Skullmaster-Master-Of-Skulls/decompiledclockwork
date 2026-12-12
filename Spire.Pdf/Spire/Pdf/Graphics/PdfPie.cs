using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents a pie shape.
	/// </summary>
	// Token: 0x02000F29 RID: 3881
	public class PdfPie : PdfEllipsePart
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600736A RID: 29546 RVA: 0x005D7FA8 File Offset: 0x005D6FA8
		public PdfPie(float width, float height, float startAngle, float sweepAngle)
			: this(0f, 0f, width, height, startAngle, sweepAngle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600736B RID: 29547 RVA: 0x005D7FCA File Offset: 0x005D6FCA
		public PdfPie(PdfPen pen, float width, float height, float startAngle, float sweepAngle)
			: this(pen, 0f, 0f, width, height, startAngle, sweepAngle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600736C RID: 29548 RVA: 0x005D7FE3 File Offset: 0x005D6FE3
		public PdfPie(PdfBrush brush, float width, float height, float startAngle, float sweepAngle)
			: this(brush, 0f, 0f, width, height, startAngle, sweepAngle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600736D RID: 29549 RVA: 0x005D7FFC File Offset: 0x005D6FFC
		public PdfPie(PdfPen pen, PdfBrush brush, float width, float height, float startAngle, float sweepAngle)
			: this(pen, brush, 0f, 0f, width, height, startAngle, sweepAngle)
		{
		}

		// Token: 0x0600736E RID: 29550 RVA: 0x005D8024 File Offset: 0x005D7024
		public PdfPie(float x, float y, float width, float height, float startAngle, float sweepAngle)
			: base(x, y, width, height, startAngle, sweepAngle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600736F RID: 29551 RVA: 0x005D8040 File Offset: 0x005D7040
		public PdfPie(RectangleF rectangle, float startAngle, float sweepAngle)
			: base(rectangle, startAngle, sweepAngle)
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
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007370 RID: 29552 RVA: 0x005D8058 File Offset: 0x005D7058
		public PdfPie(PdfPen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
			: base(pen, null, x, y, width, height, startAngle, sweepAngle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007371 RID: 29553 RVA: 0x005D8078 File Offset: 0x005D7078
		public PdfPie(PdfPen pen, RectangleF rectangle, float startAngle, float sweepAngle)
			: base(pen, null, rectangle, startAngle, sweepAngle)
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
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007372 RID: 29554 RVA: 0x005D8094 File Offset: 0x005D7094
		public PdfPie(PdfBrush brush, float x, float y, float width, float height, float startAngle, float sweepAngle)
			: this(x, y, width, height, startAngle, sweepAngle)
		{
			base.Brush = brush;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007373 RID: 29555 RVA: 0x005D80B8 File Offset: 0x005D70B8
		public PdfPie(PdfBrush brush, RectangleF rectangle, float startAngle, float sweepAngle)
			: this(rectangle, startAngle, sweepAngle)
		{
			base.Brush = brush;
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
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007374 RID: 29556 RVA: 0x005D80D8 File Offset: 0x005D70D8
		public PdfPie(PdfPen pen, PdfBrush brush, float x, float y, float width, float height, float startAngle, float sweepAngle)
			: this(x, y, width, height, startAngle, sweepAngle)
		{
			base.Pen = pen;
			base.Brush = brush;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007375 RID: 29557 RVA: 0x005D8104 File Offset: 0x005D7104
		public PdfPie(PdfPen pen, PdfBrush brush, RectangleF rectangle, float startAngle, float sweepAngle)
			: this(rectangle, startAngle, sweepAngle)
		{
			base.Pen = pen;
			base.Brush = brush;
		}

		// Token: 0x06007376 RID: 29558 RVA: 0x005D812C File Offset: 0x005D712C
		protected PdfPie()
		{
		}

		// Token: 0x06007377 RID: 29559 RVA: 0x005D8140 File Offset: 0x005D7140
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 1;
			if (graphics != null)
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
					graphics.DrawPie(this.GetPen(), base.Brush, base.Bounds, base.StartAngle, base.SweepAngle);
					return;
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\u187e\uf380\ue282\uf584\uef86\ue088\ue88aﺌ", num));
		}
	}
}
