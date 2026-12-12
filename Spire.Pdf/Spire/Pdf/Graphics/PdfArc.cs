using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents an arc shape.
	/// </summary>
	/// <remarks>It ignores brush setting.</remarks>
	// Token: 0x02000F0B RID: 3851
	public class PdfArc : PdfEllipsePart
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007219 RID: 29209 RVA: 0x005C7278 File Offset: 0x005C6278
		public PdfArc(float width, float height, float startAngle, float sweepAngle)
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
		// Token: 0x0600721A RID: 29210 RVA: 0x005C729A File Offset: 0x005C629A
		public PdfArc(PdfPen pen, float width, float height, float startAngle, float sweepAngle)
			: this(pen, 0f, 0f, width, height, startAngle, sweepAngle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600721B RID: 29211 RVA: 0x005C72B4 File Offset: 0x005C62B4
		public PdfArc(float x, float y, float width, float height, float startAngle, float sweepAngle)
			: base(x, y, width, height, startAngle, sweepAngle)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600721C RID: 29212 RVA: 0x005C72D0 File Offset: 0x005C62D0
		public PdfArc(RectangleF rectangle, float startAngle, float sweepAngle)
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
		// Token: 0x0600721D RID: 29213 RVA: 0x005C72E8 File Offset: 0x005C62E8
		public PdfArc(PdfPen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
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
		// Token: 0x0600721E RID: 29214 RVA: 0x005C7308 File Offset: 0x005C6308
		public PdfArc(PdfPen pen, RectangleF rectangle, float startAngle, float sweepAngle)
			: base(pen, null, rectangle, startAngle, sweepAngle)
		{
		}

		// Token: 0x0600721F RID: 29215 RVA: 0x005C7324 File Offset: 0x005C6324
		protected PdfArc()
		{
		}

		// Token: 0x06007220 RID: 29216 RVA: 0x005C7338 File Offset: 0x005C6338
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 12;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (graphics == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\ued89ﺋ\uef8d\ue08f晴ﶓ\uf595\ueb97", num));
				}
				break;
			}
			graphics.DrawArc(this.GetPen(), base.Bounds, base.StartAngle, base.SweepAngle);
		}
	}
}
