using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents a simple rectangle that could be drawn and/or filled.
	/// </summary>
	// Token: 0x02000F08 RID: 3848
	public class PdfRectangle : PdfRectangleArea
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x060071F1 RID: 29169 RVA: 0x005C6C18 File Offset: 0x005C5C18
		public PdfRectangle(float width, float height)
			: this(0f, 0f, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x060071F2 RID: 29170 RVA: 0x005C6C38 File Offset: 0x005C5C38
		public PdfRectangle(PdfPen pen, float width, float height)
			: this(pen, 0f, 0f, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x060071F3 RID: 29171 RVA: 0x005C6C58 File Offset: 0x005C5C58
		public PdfRectangle(PdfBrush brush, float width, float height)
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
		// Token: 0x060071F4 RID: 29172 RVA: 0x005C6C78 File Offset: 0x005C5C78
		public PdfRectangle(PdfPen pen, PdfBrush brush, float width, float height)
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
		// Token: 0x060071F5 RID: 29173 RVA: 0x005C6C9C File Offset: 0x005C5C9C
		public PdfRectangle(float x, float y, float width, float height)
			: base(x, y, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x060071F6 RID: 29174 RVA: 0x005C6CB4 File Offset: 0x005C5CB4
		public PdfRectangle(RectangleF rectangle)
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
		// Token: 0x060071F7 RID: 29175 RVA: 0x005C6CC8 File Offset: 0x005C5CC8
		public PdfRectangle(PdfPen pen, float x, float y, float width, float height)
			: base(pen, null, x, y, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x060071F8 RID: 29176 RVA: 0x005C6CE4 File Offset: 0x005C5CE4
		public PdfRectangle(PdfPen pen, RectangleF rectangle)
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
		// Token: 0x060071F9 RID: 29177 RVA: 0x005C6CFC File Offset: 0x005C5CFC
		public PdfRectangle(PdfBrush brush, float x, float y, float width, float height)
			: base(null, brush, x, y, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x060071FA RID: 29178 RVA: 0x005C6D18 File Offset: 0x005C5D18
		public PdfRectangle(PdfBrush brush, RectangleF rectangle)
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
		// Token: 0x060071FB RID: 29179 RVA: 0x005C6D30 File Offset: 0x005C5D30
		public PdfRectangle(PdfPen pen, PdfBrush brush, float x, float y, float width, float height)
			: base(pen, brush, x, y, width, height)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x060071FC RID: 29180 RVA: 0x005C6D4C File Offset: 0x005C5D4C
		public PdfRectangle(PdfPen pen, PdfBrush brush, RectangleF rectangle)
			: base(pen, brush, rectangle)
		{
		}

		// Token: 0x060071FD RID: 29181 RVA: 0x005C6D64 File Offset: 0x005C5D64
		private PdfRectangle()
		{
		}

		// Token: 0x060071FE RID: 29182 RVA: 0x005C6D78 File Offset: 0x005C5D78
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
				if (graphics != null)
				{
					graphics.DrawRectangle(this.GetPen(), base.Brush, base.Bounds);
					return;
				}
				break;
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ued89ﺋ\uef8d\ue08f晴ﶓ\uf595\ueb97", num));
		}
	}
}
