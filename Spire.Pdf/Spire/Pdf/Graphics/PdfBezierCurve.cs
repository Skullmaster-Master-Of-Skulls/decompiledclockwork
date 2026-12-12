using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Implements Bezier curve shape.
	/// </summary>
	// Token: 0x02000F27 RID: 3879
	public class PdfBezierCurve : PdfDrawWidget
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="startPoint">The start point.</param>
		/// <param name="firstControlPoint">The first control point.</param>
		/// <param name="secondControlPoint">The second control point.</param>
		/// <param name="endPoint">The end point.</param>
		// Token: 0x06007356 RID: 29526 RVA: 0x005D7958 File Offset: 0x005D6958
		public PdfBezierCurve(PointF startPoint, PointF firstControlPoint, PointF secondControlPoint, PointF endPoint)
		{
			this.ᜀ = startPoint;
			this.ᜁ = firstControlPoint;
			this.ᜂ = secondControlPoint;
			this.ᜃ = endPoint;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="startPointX">The start point X.</param>
		/// <param name="startPointY">The start point Y.</param>
		/// <param name="firstControlPointX">The first control point X.</param>
		/// <param name="firstControlPointY">The first control point Y.</param>
		/// <param name="secondControlPointX">The second control point X.</param>
		/// <param name="secondControlPointY">The second control point Y.</param>
		/// <param name="endPointX">The end point X.</param>
		/// <param name="endPointY">The end point Y.</param>
		// Token: 0x06007357 RID: 29527 RVA: 0x005D79B4 File Offset: 0x005D69B4
		public PdfBezierCurve(float startPointX, float startPointY, float firstControlPointX, float firstControlPointY, float secondControlPointX, float secondControlPointY, float endPointX, float endPointY)
		{
			this.ᜀ.X = startPointX;
			this.ᜀ.Y = startPointY;
			this.ᜁ.X = firstControlPointX;
			this.ᜁ.Y = firstControlPointY;
			this.ᜂ.X = secondControlPointX;
			this.ᜂ.Y = secondControlPointY;
			this.ᜃ.X = endPointX;
			this.ᜃ.Y = endPointY;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="startPoint">The start point.</param>
		/// <param name="firstControlPoint">The first control point.</param>
		/// <param name="secondControlPoint">The second control point.</param>
		/// <param name="endPoint">The end point.</param>
		// Token: 0x06007358 RID: 29528 RVA: 0x005D7A58 File Offset: 0x005D6A58
		public PdfBezierCurve(PdfPen pen, PointF startPoint, PointF firstControlPoint, PointF secondControlPoint, PointF endPoint)
			: base(pen)
		{
			this.ᜀ = startPoint;
			this.ᜁ = firstControlPoint;
			this.ᜂ = secondControlPoint;
			this.ᜃ = endPoint;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="startPointX">The start point X.</param>
		/// <param name="startPointY">The start point Y.</param>
		/// <param name="firstControlPointX">The first control point X.</param>
		/// <param name="firstControlPointY">The first control point Y.</param>
		/// <param name="secondControlPointX">The second control point X.</param>
		/// <param name="secondControlPointY">The second control point Y.</param>
		/// <param name="endPointX">The end point X.</param>
		/// <param name="endPointY">The end point Y.</param>
		// Token: 0x06007359 RID: 29529 RVA: 0x005D7AB8 File Offset: 0x005D6AB8
		public PdfBezierCurve(PdfPen pen, float startPointX, float startPointY, float firstControlPointX, float firstControlPointY, float secondControlPointX, float secondControlPointY, float endPointX, float endPointY)
			: base(pen)
		{
			this.ᜀ.X = startPointX;
			this.ᜀ.Y = startPointY;
			this.ᜁ.X = firstControlPointX;
			this.ᜁ.Y = firstControlPointY;
			this.ᜂ.X = secondControlPointX;
			this.ᜂ.Y = secondControlPointY;
			this.ᜃ.X = endPointX;
			this.ᜃ.Y = endPointY;
		}

		// Token: 0x0600735A RID: 29530 RVA: 0x005D7B60 File Offset: 0x005D6B60
		protected PdfBezierCurve()
		{
		}

		/// <summary>
		/// Gets or sets the start point.
		/// </summary>
		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x0600735B RID: 29531 RVA: 0x005D7BA0 File Offset: 0x005D6BA0
		// (set) Token: 0x0600735C RID: 29532 RVA: 0x005D7BE4 File Offset: 0x005D6BE4
		public PointF StartPoint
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
		/// Gets or sets the first control point.
		/// </summary>
		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x0600735D RID: 29533 RVA: 0x005D7C28 File Offset: 0x005D6C28
		// (set) Token: 0x0600735E RID: 29534 RVA: 0x005D7C6C File Offset: 0x005D6C6C
		public PointF FirstControlPoint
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

		/// <summary>
		/// Gets or sets the second control point.
		/// </summary>
		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x0600735F RID: 29535 RVA: 0x005D7CB0 File Offset: 0x005D6CB0
		// (set) Token: 0x06007360 RID: 29536 RVA: 0x005D7CF4 File Offset: 0x005D6CF4
		public PointF SecondControlPoint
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

		/// <summary>
		/// Gets or sets the end point.
		/// </summary>
		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06007361 RID: 29537 RVA: 0x005D7D38 File Offset: 0x005D6D38
		// (set) Token: 0x06007362 RID: 29538 RVA: 0x005D7D7C File Offset: 0x005D6D7C
		public PointF EndPoint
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

		// Token: 0x06007363 RID: 29539 RVA: 0x005D7DC0 File Offset: 0x005D6DC0
		protected override RectangleF GetBoundsInternal()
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
			throw new NotImplementedException();
		}

		// Token: 0x06007364 RID: 29540 RVA: 0x005D7E00 File Offset: 0x005D6E00
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 2;
			if (graphics != null)
			{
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
					graphics.DrawBezier(this.GetPen(), this.StartPoint, this.FirstControlPoint, this.SecondControlPoint, this.EndPoint);
					return;
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue77f\uf081\ue583\uf685\ue087\ue389\uef8bﶍ", num));
		}

		// Token: 0x04005EF1 RID: 24305
		private byte \u25D9\u0089\u0098\u0082;

		// Token: 0x04005EF2 RID: 24306
		private byte \u2593\u009D\u00AC\u00A9;

		// Token: 0x04005EF3 RID: 24307
		private int \u2593\u009E\u0082\u00A4;

		// Token: 0x04005EF4 RID: 24308
		private new PointF ᜀ = PointF.Empty;

		// Token: 0x04005EF5 RID: 24309
		private int[] \u25D8\u00AE\u0083\u009D;

		// Token: 0x04005EF6 RID: 24310
		private PointF ᜁ = PointF.Empty;

		// Token: 0x04005EF7 RID: 24311
		private PointF ᜂ = PointF.Empty;

		// Token: 0x04005EF8 RID: 24312
		private PointF ᜃ = PointF.Empty;
	}
}
