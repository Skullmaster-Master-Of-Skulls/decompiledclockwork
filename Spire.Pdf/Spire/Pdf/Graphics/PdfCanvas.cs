using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;
using Spire.Pdf.ColorSpace;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// The class representing a graphics context of the objects.
	/// It's used for performing simple graphics operations.
	/// </summary>
	// Token: 0x02000EF2 RID: 3826
	public sealed class PdfCanvas
	{
		/// <summary>
		/// Gets the size of the canvas.
		/// </summary>
		/// <remarks>Usually, this value is equal to the size of the object this graphics belongs to.</remarks>
		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06007110 RID: 28944 RVA: 0x005B9D4C File Offset: 0x005B8D4C
		public SizeF Size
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
		}

		/// <summary>
		/// Gets the size of the canvas reduced by margins and page templates.
		/// </summary>
		/// <remarks>It indicates a size of the canvas reduced by margins and template dimensions.
		/// This value doesn't change when any custom clip is set.</remarks>
		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06007111 RID: 28945 RVA: 0x005B9D90 File Offset: 0x005B8D90
		public SizeF ClientSize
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
				return this.ᜄ.Size;
			}
		}

		/// <summary>
		/// Gets or sets the current color space.
		/// </summary>
		/// <remarks>The value change of this property has impact on the objects
		/// which will be drawn after the change.</remarks>
		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06007112 RID: 28946 RVA: 0x005B9DD8 File Offset: 0x005B8DD8
		// (set) Token: 0x06007113 RID: 28947 RVA: 0x005B9E1C File Offset: 0x005B8E1C
		public PdfColorSpace ColorSpace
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
				return this.ᜉ;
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
				this.ᜉ = value;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06007114 RID: 28948 RVA: 0x005B9E60 File Offset: 0x005B8E60
		internal sprℂ StreamWriter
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
				return this.ᜁ;
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06007115 RID: 28949 RVA: 0x005B9EA4 File Offset: 0x005B8EA4
		// (set) Token: 0x06007116 RID: 28950 RVA: 0x005B9F28 File Offset: 0x005B8F28
		internal spr᱄ Matrix
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.ᜍ = new spr᱄();
							num = 2;
							continue;
						case 1:
							if (true)
							{
							}
							break;
						case 2:
							goto IL_006F;
						}
						if (this.ᜍ != null)
						{
							break;
						}
						num = 0;
					}
					break;
				}
				}
				IL_006F:
				return this.ᜍ;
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
				this.ᜍ = value;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06007117 RID: 28951 RVA: 0x005B9F6C File Offset: 0x005B8F6C
		internal PdfPageLayer Layer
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
				return this.\u1714;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06007118 RID: 28952 RVA: 0x005B9FB0 File Offset: 0x005B8FB0
		internal PdfPageBase Page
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
				return this.\u1714.Page;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06007119 RID: 28953 RVA: 0x005B9FF8 File Offset: 0x005B8FF8
		internal spr\u2154 AutomaticFields
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.\u1715 = new spr\u2154();
							if (true)
							{
							}
							num = 2;
							continue;
						case 2:
							goto IL_006F;
						}
						if (this.\u1715 != null)
						{
							break;
						}
						num = 0;
					}
					break;
				}
				}
				IL_006F:
				return this.\u1715;
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x0600711A RID: 28954 RVA: 0x005BA07C File Offset: 0x005B907C
		internal PdfStringLayoutResult StringLayoutResult
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.\u1716;
			}
		}

		// Token: 0x0600711B RID: 28955 RVA: 0x005BA0C0 File Offset: 0x005B90C0
		internal PdfCanvas(SizeF A_0, PdfCanvas.ᜀ A_1, sprℂ A_2)
		{
			int num = 5;
			this.ᜑ = 100f;
			base..ctor();
			if (A_2 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf482\uf784\uee86ﶈ\uee8aﾌ", num));
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf182\ue084\uf486\ue688ﺊﾌ\uec8e\uf490\ue092", num));
			}
			this.ᜁ = A_2;
			this.ᜂ = A_1;
			this.ᜃ = A_0;
			this.ᜄ();
		}

		// Token: 0x0600711C RID: 28956 RVA: 0x005BA134 File Offset: 0x005B9134
		internal PdfCanvas(SizeF A_0, PdfCanvas.ᜀ A_1, sprᩏ A_2)
			: this(A_0, A_1, new sprℂ(A_2))
		{
		}

		/// <summary>
		/// Draws a line.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="point1">The point1.</param>
		/// <param name="point2">The point2.</param>
		// Token: 0x0600711D RID: 28957 RVA: 0x005BA150 File Offset: 0x005B9150
		public void DrawLine(PdfPen pen, PointF point1, PointF point2)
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
			this.DrawLine(pen, point1.X, point1.Y, point2.X, point2.Y);
		}

		/// <summary>
		/// Draws a line.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="x1">The x1.</param>
		/// <param name="y1">The y1.</param>
		/// <param name="x2">The x2.</param>
		/// <param name="y2">The y2.</param>
		// Token: 0x0600711E RID: 28958 RVA: 0x005BA1B0 File Offset: 0x005B91B0
		public void DrawLine(PdfPen pen, float x1, float y1, float x2, float y2)
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ(pen, null, null);
			this.ᜀ(pen, x1, y1, x2, y2);
			this.ᜀ(pen, x2, y2, x1, y1);
			sprℂ sprℂ = this.StreamWriter;
			sprℂ.ᜄ(x1, y1);
			sprℂ.ᜁ(x2, y2);
			sprℂ.ᜄ();
			this.ᜂ().ᜀ(PdfNamedAction.b("큿욁슃", num));
		}

		/// <summary>
		/// Draws a rectangle.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x0600711F RID: 28959 RVA: 0x005BA254 File Offset: 0x005B9254
		public void DrawRectangle(PdfPen pen, RectangleF rectangle)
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
			this.DrawRectangle(pen, null, rectangle);
		}

		/// <summary>
		/// Draws a rectangle.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007120 RID: 28960 RVA: 0x005BA298 File Offset: 0x005B9298
		public void DrawRectangle(PdfPen pen, float x, float y, float width, float height)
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
			this.DrawRectangle(pen, null, x, y, width, height);
		}

		/// <summary>
		/// Draws a rectangle.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x06007121 RID: 28961 RVA: 0x005BA2E4 File Offset: 0x005B92E4
		public void DrawRectangle(PdfBrush brush, RectangleF rectangle)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.DrawRectangle(null, brush, rectangle);
		}

		/// <summary>
		/// Draws a rectangle.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007122 RID: 28962 RVA: 0x005BA328 File Offset: 0x005B9328
		public void DrawRectangle(PdfBrush brush, float x, float y, float width, float height)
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
			this.DrawRectangle(null, brush, x, y, width, height);
		}

		/// <summary>
		/// Draws a rectangle.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x06007123 RID: 28963 RVA: 0x005BA374 File Offset: 0x005B9374
		public void DrawRectangle(PdfPen pen, PdfBrush brush, RectangleF rectangle)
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
			this.DrawRectangle(pen, brush, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
		}

		/// <summary>
		/// Draws a rectangle.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007124 RID: 28964 RVA: 0x005BA3D4 File Offset: 0x005B93D4
		public void DrawRectangle(PdfPen pen, PdfBrush brush, float x, float y, float width, float height)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (brush is PdfGradientBrush)
					{
						num = 8;
						continue;
					}
					goto IL_0126;
				case 1:
					goto IL_0126;
				case 2:
				{
					PdfRGBColor color = (brush as PdfSolidBrush).Color;
					num = 3;
					continue;
				}
				case 3:
				{
					PdfRGBColor color;
					if (color.IsEmpty)
					{
						num = 9;
						continue;
					}
					goto IL_0149;
				}
				case 5:
					this.ᜊ = false;
					(brush as PdfTilingBrush).Graphics.ColorSpace = this.ColorSpace;
					num = 7;
					continue;
				case 6:
					goto IL_00F7;
				case 7:
					goto IL_0126;
				case 8:
					this.ᜊ = false;
					(brush as PdfGradientBrush).ColorSpace = this.ColorSpace;
					num = 1;
					continue;
				case 9:
					brush = null;
					num = 6;
					continue;
				case 10:
					if (brush is PdfSolidBrush)
					{
						num = 2;
						continue;
					}
					goto IL_0149;
				}
				if (brush is PdfTilingBrush)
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
						num = 5;
						continue;
					}
				}
				num = 0;
				continue;
				IL_0126:
				num = 10;
			}
			IL_00F7:
			IL_0149:
			if (true)
			{
			}
			this.ᜀ(pen, brush, null);
			this.StreamWriter.ᜀ(x, y, width, height);
			this.ᜀ(pen, brush, false);
		}

		/// <summary>
		/// Draws an ellipse.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x06007125 RID: 28965 RVA: 0x005BA558 File Offset: 0x005B9558
		public void DrawEllipse(PdfPen pen, RectangleF rectangle)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.DrawEllipse(pen, null, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
		}

		/// <summary>
		/// Draws an ellipse.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007126 RID: 28966 RVA: 0x005BA5B8 File Offset: 0x005B95B8
		public void DrawEllipse(PdfPen pen, float x, float y, float width, float height)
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
			this.DrawEllipse(pen, null, x, y, width, height);
		}

		/// <summary>
		/// Draws an ellipse.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x06007127 RID: 28967 RVA: 0x005BA604 File Offset: 0x005B9604
		public void DrawEllipse(PdfBrush brush, RectangleF rectangle)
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
			this.DrawEllipse(null, brush, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
		}

		/// <summary>
		/// Draws an ellipse.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007128 RID: 28968 RVA: 0x005BA664 File Offset: 0x005B9664
		public void DrawEllipse(PdfBrush brush, float x, float y, float width, float height)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.DrawEllipse(null, brush, x, y, width, height);
		}

		/// <summary>
		/// Draws an ellipse.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x06007129 RID: 28969 RVA: 0x005BA6B0 File Offset: 0x005B96B0
		public void DrawEllipse(PdfPen pen, PdfBrush brush, RectangleF rectangle)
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
			this.DrawEllipse(pen, brush, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
		}

		/// <summary>
		/// Draws an ellipse.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x0600712A RID: 28970 RVA: 0x005BA710 File Offset: 0x005B9710
		public void DrawEllipse(PdfPen pen, PdfBrush brush, float x, float y, float width, float height)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						this.ᜊ = true;
						(brush as PdfTilingBrush).Graphics.ColorSpace = this.ColorSpace;
						break;
					}
					num = 2;
					continue;
				case 2:
					goto IL_006F;
				}
				if (!(brush is PdfTilingBrush))
				{
					break;
				}
				num = 1;
			}
			IL_006F:
			if (true)
			{
			}
			this.ᜀ(pen, brush, null);
			this.ᜀ(x, y, x + width, y + height, 0f, 360f);
			this.ᜀ(pen, brush, true);
		}

		/// <summary>
		/// Draws an arc.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600712B RID: 28971 RVA: 0x005BA7D0 File Offset: 0x005B97D0
		public void DrawArc(PdfPen pen, RectangleF rectangle, float startAngle, float sweepAngle)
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
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle, startAngle, sweepAngle);
			PointF[] pathPoints = graphicsPath.PathPoints;
			byte[] pathTypes = graphicsPath.PathTypes;
			PdfPath pdfPath = new PdfPath(pen, pathPoints, pathTypes);
			this.DrawPath(pen, pdfPath);
			graphicsPath.Dispose();
		}

		/// <summary>
		/// Draws an arc.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600712C RID: 28972 RVA: 0x005BA840 File Offset: 0x005B9840
		public void DrawArc(PdfPen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						this.ᜀ(pen, null, null);
						this.ᜀ(x, y, x + width, y + height, startAngle, sweepAngle);
						this.ᜀ(pen, null, false);
						break;
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				if (true)
				{
				}
				if (sweepAngle == 0f)
				{
					break;
				}
				num = 0;
			}
		}

		/// <summary>
		/// Draws a pie.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600712D RID: 28973 RVA: 0x005BA8DC File Offset: 0x005B98DC
		public void DrawPie(PdfPen pen, RectangleF rectangle, float startAngle, float sweepAngle)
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
			this.DrawPie(pen, null, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws a pie.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600712E RID: 28974 RVA: 0x005BA940 File Offset: 0x005B9940
		public void DrawPie(PdfPen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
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
			this.DrawPie(pen, null, x, y, width, height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws a pie.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x0600712F RID: 28975 RVA: 0x005BA990 File Offset: 0x005B9990
		public void DrawPie(PdfBrush brush, RectangleF rectangle, float startAngle, float sweepAngle)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddPie(new Rectangle((int)rectangle.X, (int)rectangle.Y, (int)rectangle.Width, (int)rectangle.Height), startAngle, sweepAngle);
			PointF[] pathPoints = graphicsPath.PathPoints;
			byte[] pathTypes = graphicsPath.PathTypes;
			PdfPath pdfPath = new PdfPath(pathPoints, pathTypes);
			this.DrawPath(brush, pdfPath);
			graphicsPath.Dispose();
		}

		/// <summary>
		/// Draws a pie.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007130 RID: 28976 RVA: 0x005BAA24 File Offset: 0x005B9A24
		public void DrawPie(PdfBrush brush, float x, float y, float width, float height, float startAngle, float sweepAngle)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.DrawPie(null, brush, x, y, width, height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws a pie.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007131 RID: 28977 RVA: 0x005BAA74 File Offset: 0x005B9A74
		public void DrawPie(PdfPen pen, PdfBrush brush, RectangleF rectangle, float startAngle, float sweepAngle)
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
			this.DrawPie(pen, brush, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws a pie.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06007132 RID: 28978 RVA: 0x005BAAD8 File Offset: 0x005B9AD8
		public void DrawPie(PdfPen pen, PdfBrush brush, float x, float y, float width, float height, float startAngle, float sweepAngle)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 2:
					goto IL_00D3;
				case 3:
					goto IL_00D3;
				case 5:
					this.ᜊ = false;
					(brush as PdfTilingBrush).Graphics.ColorSpace = this.ColorSpace;
					num = 2;
					continue;
				case 6:
					goto IL_009E;
				case 7:
					if (brush is PdfTilingBrush)
					{
						num = 5;
						continue;
					}
					num = 6;
					continue;
				case 8:
					this.ᜊ = false;
					(brush as PdfGradientBrush).ColorSpace = this.ColorSpace;
					num = 3;
					continue;
				}
				if (sweepAngle != 0f)
				{
					num = 1;
					continue;
				}
				break;
				IL_009E:
				if (brush is PdfGradientBrush)
				{
					num = 8;
					continue;
				}
				IL_00D3:
				this.ᜀ(pen, brush, null);
				this.ᜀ(x, y, x + width, y + height, startAngle, sweepAngle);
				this.ᜁ.ᜁ(x + width / 2f, y + height / 2f);
				this.ᜀ(pen, brush, true);
				num = 0;
			}
		}

		/// <summary>
		/// Draws a polygon.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="points">The points.</param>
		// Token: 0x06007133 RID: 28979 RVA: 0x005BAC44 File Offset: 0x005B9C44
		public void DrawPolygon(PdfPen pen, PointF[] points)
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
			this.DrawPolygon(pen, null, points);
		}

		/// <summary>
		/// Draws a polygon.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="points">The points.</param>
		// Token: 0x06007134 RID: 28980 RVA: 0x005BAC88 File Offset: 0x005B9C88
		public void DrawPolygon(PdfBrush brush, PointF[] points)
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
			this.DrawPolygon(null, brush, points);
		}

		/// <summary>
		/// Draws a polygon.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="points">The points.</param>
		// Token: 0x06007135 RID: 28981 RVA: 0x005BACCC File Offset: 0x005B9CCC
		public void DrawPolygon(PdfPen pen, PdfBrush brush, PointF[] points)
		{
			int num = 5;
			for (;;)
			{
				int num3;
				switch (num)
				{
				case 0:
					goto IL_00D1;
				case 1:
					if (true)
					{
					}
					this.ᜊ = false;
					(brush as PdfTilingBrush).Graphics.ColorSpace = this.ColorSpace;
					num = 10;
					continue;
				case 2:
					goto IL_0128;
				case 3:
				{
					int num2;
					if (num2 >= num3)
					{
						num = 0;
						continue;
					}
					this.ᜁ.ᜁ(points[num2]);
					num2++;
					num = 4;
					continue;
				}
				case 4:
					goto IL_00B7;
				case 6:
					if (brush is PdfGradientBrush)
					{
						num = 11;
						continue;
					}
					goto IL_0128;
				case 7:
					return;
				case 8:
					goto IL_00B7;
				case 9:
				{
					if (num3 <= 0)
					{
						num = 7;
						continue;
					}
					this.ᜀ(pen, brush, null);
					this.ᜁ.ᜄ(points[0]);
					int num2 = 1;
					num = 8;
					continue;
				}
				case 10:
					goto IL_0128;
				case 11:
					this.ᜊ = false;
					(brush as PdfGradientBrush).ColorSpace = this.ColorSpace;
					num = 2;
					continue;
				}
				if (brush is PdfTilingBrush)
				{
					num = 1;
					continue;
				}
				num = 6;
				continue;
				IL_00B7:
				num = 3;
				continue;
				IL_0128:
				num3 = points.Length;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 9;
					break;
				}
			}
			IL_00D1:
			this.ᜀ(pen, brush, true);
		}

		/// <summary>
		/// Draws a bezier curve.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="startPoint">The start point.</param>
		/// <param name="firstControlPoint">The first control point.</param>
		/// <param name="secondControlPoint">The second control point.</param>
		/// <param name="endPoint">The end point.</param>
		// Token: 0x06007136 RID: 28982 RVA: 0x005BAE74 File Offset: 0x005B9E74
		public void DrawBezier(PdfPen pen, PointF startPoint, PointF firstControlPoint, PointF secondControlPoint, PointF endPoint)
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
			this.DrawBezier(pen, startPoint.X, startPoint.Y, firstControlPoint.X, firstControlPoint.Y, secondControlPoint.X, secondControlPoint.Y, endPoint.X, endPoint.Y);
		}

		/// <summary>
		/// Draws a bezier curve.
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
		// Token: 0x06007137 RID: 28983 RVA: 0x005BAEF0 File Offset: 0x005B9EF0
		public void DrawBezier(PdfPen pen, float startPointX, float startPointY, float firstControlPointX, float firstControlPointY, float secondControlPointX, float secondControlPointY, float endPointX, float endPointY)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ(pen, null, null);
			this.ᜀ(pen, secondControlPointX, secondControlPointY, endPointX, endPointY);
			this.ᜀ(pen, firstControlPointX, firstControlPointY, secondControlPointX, startPointY);
			sprℂ sprℂ = this.StreamWriter;
			sprℂ.ᜄ(startPointX, startPointY);
			sprℂ.ᜀ(firstControlPointX, firstControlPointY, secondControlPointX, secondControlPointY, endPointX, endPointY);
			sprℂ.ᜄ();
		}

		/// <summary>
		/// Draws a path.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="path">The path.</param>
		// Token: 0x06007138 RID: 28984 RVA: 0x005BAF78 File Offset: 0x005B9F78
		public void DrawPath(PdfPen pen, PdfPath path)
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
			this.DrawPath(pen, null, path);
		}

		/// <summary>
		/// Draws a path.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="path">The path.</param>
		// Token: 0x06007139 RID: 28985 RVA: 0x005BAFBC File Offset: 0x005B9FBC
		public void DrawPath(PdfBrush brush, PdfPath path)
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
			this.DrawPath(null, brush, path);
		}

		/// <summary>
		/// Draws a path.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="path">The path.</param>
		// Token: 0x0600713A RID: 28986 RVA: 0x005BB000 File Offset: 0x005BA000
		public void DrawPath(PdfPen pen, PdfBrush brush, PdfPath path)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00CC;
				case 2:
					goto IL_0062;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006C;
					}
					if (false)
					{
					}
					this.ᜊ = false;
					(brush as PdfTilingBrush).Graphics.ColorSpace = this.ColorSpace;
					num = 0;
					continue;
				case 4:
					this.ᜊ = false;
					(brush as PdfGradientBrush).ColorSpace = this.ColorSpace;
					num = 2;
					continue;
				case 5:
					goto IL_006C;
				}
				if (true)
				{
				}
				if (brush is PdfTilingBrush)
				{
					num = 3;
					continue;
				}
				num = 5;
				continue;
				IL_006C:
				if (!(brush is PdfGradientBrush))
				{
					break;
				}
				num = 4;
			}
			IL_0062:
			IL_00CC:
			this.ᜀ(pen, brush, null);
			this.ᜀ(path);
			this.ᜀ(pen, brush, path.FillMode, false);
		}

		/// <summary>
		/// Draws an image.
		/// </summary>
		/// <param name="image">The image.</param>
		/// <param name="point">The point.</param>
		// Token: 0x0600713B RID: 28987 RVA: 0x005BB0FC File Offset: 0x005BA0FC
		public void DrawImage(PdfImage image, PointF point)
		{
			int num = 2;
			if (image == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\ue97f\uef81\ue583\ue185\ued87", num));
				}
			}
			this.DrawImage(image, point.X, point.Y);
		}

		/// <summary>
		/// Draws an image.
		/// </summary>
		/// <param name="image">The image.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		// Token: 0x0600713C RID: 28988 RVA: 0x005BB170 File Offset: 0x005BA170
		public void DrawImage(PdfImage image, float x, float y)
		{
			int num = 0;
			if (image == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\u177d\ued7f\ue381\ue383\ue385", num));
				}
			}
			SizeF physicalDimension = image.PhysicalDimension;
			this.DrawImage(image, x, y, physicalDimension.Width, physicalDimension.Height);
		}

		/// <summary>
		/// Draws an image.
		/// </summary>
		/// <param name="image">The image.</param>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x0600713D RID: 28989 RVA: 0x005BB1EC File Offset: 0x005BA1EC
		public void DrawImage(PdfImage image, RectangleF rectangle)
		{
			int num = 3;
			if (image == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\ue880\uee82\ue484\ue086\uec88", num));
				}
			}
			this.DrawImage(image, rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
		}

		/// <summary>
		/// Draws an image.
		/// </summary>
		/// <param name="image">The image.</param>
		/// <param name="point">The point.</param>
		/// <param name="size">The size.</param>
		// Token: 0x0600713E RID: 28990 RVA: 0x005BB26C File Offset: 0x005BA26C
		public void DrawImage(PdfImage image, PointF point, SizeF size)
		{
			int num = 11;
			if (image == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\ue088\ue68a\uec8c\ue88e\uf490", num));
				}
			}
			this.DrawImage(image, point.X, point.Y, size.Width, size.Height);
		}

		/// <summary>
		/// Draws an image,recommending monochrome image.
		/// </summary>
		/// <param name="image">The image.</param>
		/// <param name="compressionQuality">The image compresson quality.</param>
		/// <param name="point">The point.</param>
		/// <param name="size">The size.</param>
		// Token: 0x0600713F RID: 28991 RVA: 0x005BB2EC File Offset: 0x005BA2EC
		public void DrawImage(PdfImage image, int compressionQuality, PointF point, SizeF size)
		{
			int num = 0;
			if (image == null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				}
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\u177d\ued7f\ue381\ue383\ue385", num));
			}
			IL_0050:
			this.DrawImage(image, compressionQuality, point.X, point.Y, size.Width, size.Height);
		}

		/// <summary>
		/// Draws an image.
		/// </summary>
		/// <param name="image">The image.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007140 RID: 28992 RVA: 0x005BB370 File Offset: 0x005BA370
		public void DrawImage(PdfImage image, float x, float y, float width, float height)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				spr᱄ spr᱄;
				PdfGraphicsState pdfGraphicsState;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0101;
					case 2:
						goto IL_0101;
					case 3:
					{
						IL_00D1:
						float num3 = width / (float)image.Width;
						float num4 = height / (float)image.Height;
						this.ᜁ(num3, num4, spr᱄);
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					case 4:
						if (image.InternalImage is Metafile)
						{
							num2 = 3;
							continue;
						}
						this.ᜁ(width, height, spr᱄);
						num2 = 2;
						continue;
					case 5:
						goto IL_0057;
					}
					if (image == null)
					{
						num2 = 5;
						continue;
					}
					image.Save();
					pdfGraphicsState = this.Save();
					spr᱄ = new spr᱄();
					this.ᜂ(x, y + height, spr᱄);
					num2 = 4;
					continue;
					IL_0101:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D1;
					default:
						goto IL_0117;
					}
				}
				IL_0057:
				throw new ArgumentNullException(PdfNamedAction.b("\uec84\uea86\ue888\uec8a\ue88c", num));
				IL_0117:
				if (false)
				{
				}
				this.ᜁ.ᜁ(spr᱄);
				spr\u25C9 spr_u25C = this.ᜂ();
				spr\u2017 spr_u = spr_u25C.ᜀ(image);
				this.ᜁ.ᜁ(spr_u);
				this.Restore(pdfGraphicsState);
				this.ᜂ().ᜀ(PdfNamedAction.b("첄\uea86\ue888\uec8a\ue88c춎", num));
				this.ᜂ().ᜀ(PdfNamedAction.b("첄\uea86\ue888\uec8a\ue88c첎", num));
				this.ᜂ().ᜀ(PdfNamedAction.b("첄\uea86\ue888\uec8a\ue88c욎", num));
				this.ᜂ().ᜀ(PdfNamedAction.b("톄\ue286\uf188ﾊ", num));
				return;
			}
			}
		}

		/// <summary>
		/// Draws an image,recommending monochrome image
		/// </summary>
		/// <param name="image">The image.</param>
		/// <param name="compressionQuality">The image compresson quality.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06007141 RID: 28993 RVA: 0x005BB54C File Offset: 0x005BA54C
		public void DrawImage(PdfImage image, int compressionQuality, float x, float y, float width, float height)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				spr᱄ spr᱄;
				PdfGraphicsState pdfGraphicsState;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_005F;
					case 1:
						if (image.InternalImage is Metafile)
						{
							num2 = 2;
							continue;
						}
						this.ᜁ(width, height, spr᱄);
						num2 = 5;
						continue;
					case 2:
					{
						IL_00D8:
						float num3 = width / (float)image.Width;
						float num4 = height / (float)image.Height;
						this.ᜁ(num3, num4, spr᱄);
						num2 = 4;
						continue;
					}
					case 4:
						goto IL_0108;
					case 5:
						goto IL_0108;
					}
					if (true)
					{
					}
					if (image == null)
					{
						num2 = 0;
						continue;
					}
					(image as PdfBitmap).Save(compressionQuality);
					pdfGraphicsState = this.Save();
					spr᱄ = new spr᱄();
					this.ᜂ(x, y + height, spr᱄);
					num2 = 1;
					continue;
					IL_0108:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D8;
					default:
						goto IL_011E;
					}
				}
				IL_005F:
				throw new ArgumentNullException(PdfNamedAction.b("\ue880\uee82\ue484\ue086\uec88", num));
				IL_011E:
				if (false)
				{
				}
				this.ᜁ.ᜁ(spr᱄);
				spr\u25C9 spr_u25C = this.ᜂ();
				spr\u2017 spr_u = spr_u25C.ᜀ(image);
				this.ᜁ.ᜁ(spr_u);
				this.Restore(pdfGraphicsState);
				this.ᜂ().ᜀ(PdfNamedAction.b("좀\uee82\ue484\ue086\uec88즊", num));
				this.ᜂ().ᜀ(PdfNamedAction.b("좀\uee82\ue484\ue086\uec88좊", num));
				this.ᜂ().ᜀ(PdfNamedAction.b("좀\uee82\ue484\ue086\uec88슊", num));
				this.ᜂ().ᜀ(PdfNamedAction.b("햀\ue682ﶄ\uf386", num));
				return;
			}
			}
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="point">The location point.</param>
		// Token: 0x06007142 RID: 28994 RVA: 0x005BB72C File Offset: 0x005BA72C
		public void DrawString(string s, PdfFontBase font, PdfBrush brush, PointF point)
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
			this.DrawString(s, font, brush, point, null);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="point">The point.</param>
		/// <param name="format">The text string format.</param>
		// Token: 0x06007143 RID: 28995 RVA: 0x005BB774 File Offset: 0x005BA774
		public void DrawString(string s, PdfFontBase font, PdfBrush brush, PointF point, PdfStringFormat format)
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
			this.DrawString(s, font, brush, point.X, point.Y, format);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		// Token: 0x06007144 RID: 28996 RVA: 0x005BB7C8 File Offset: 0x005BA7C8
		public void DrawString(string s, PdfFontBase font, PdfBrush brush, float x, float y)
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
			this.DrawString(s, font, brush, x, y, null);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="format">The text string format.</param>
		// Token: 0x06007145 RID: 28997 RVA: 0x005BB811 File Offset: 0x005BA811
		public void DrawString(string s, PdfFontBase font, PdfBrush brush, float x, float y, PdfStringFormat format)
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
			this.DrawString(s, font, null, brush, x, y, format);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="point">The location point.</param>
		// Token: 0x06007146 RID: 28998 RVA: 0x005BB854 File Offset: 0x005BA854
		public void DrawString(string s, PdfFontBase font, PdfPen pen, PointF point)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.DrawString(s, font, pen, point, null);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="point">The point.</param>
		/// <param name="format">The text string format.</param>
		// Token: 0x06007147 RID: 28999 RVA: 0x005BB89C File Offset: 0x005BA89C
		public void DrawString(string s, PdfFontBase font, PdfPen pen, PointF point, PdfStringFormat format)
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
			this.DrawString(s, font, pen, point.X, point.Y, format);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		// Token: 0x06007148 RID: 29000 RVA: 0x005BB8F0 File Offset: 0x005BA8F0
		public void DrawString(string s, PdfFontBase font, PdfPen pen, float x, float y)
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
			this.DrawString(s, font, pen, x, y, null);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="format">The text string format.</param>
		// Token: 0x06007149 RID: 29001 RVA: 0x005BB939 File Offset: 0x005BA939
		public void DrawString(string s, PdfFontBase font, PdfPen pen, float x, float y, PdfStringFormat format)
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
			this.DrawString(s, font, pen, null, x, y, format);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="point">The location point.</param>
		// Token: 0x0600714A RID: 29002 RVA: 0x005BB97C File Offset: 0x005BA97C
		public void DrawString(string s, PdfFontBase font, PdfPen pen, PdfBrush brush, PointF point)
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
			this.DrawString(s, font, pen, brush, point, null);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="point">The point.</param>
		/// <param name="format">The text string format.</param>
		// Token: 0x0600714B RID: 29003 RVA: 0x005BB9C8 File Offset: 0x005BA9C8
		public void DrawString(string s, PdfFontBase font, PdfPen pen, PdfBrush brush, PointF point, PdfStringFormat format)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.DrawString(s, font, pen, brush, point.X, point.Y, format);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="format">The text string format.</param>
		// Token: 0x0600714C RID: 29004 RVA: 0x005BBA20 File Offset: 0x005BAA20
		public void DrawString(string s, PdfFontBase font, PdfPen pen, PdfBrush brush, float x, float y, PdfStringFormat format)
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
			RectangleF rectangleF = new RectangleF(x, y, 0f, 0f);
			this.DrawString(s, font, pen, brush, rectangleF, format);
		}

		/// <summary>
		/// Draws the specified text string at the specified location
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		// Token: 0x0600714D RID: 29005 RVA: 0x005BBA7E File Offset: 0x005BAA7E
		public void DrawString(string s, PdfFontBase font, PdfPen pen, PdfBrush brush, float x, float y)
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
			this.DrawString(s, font, pen, brush, x, y, null);
		}

		/// <summary>
		/// Draws the specified text string at the specified location and size
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="layoutRectangle">RectangleF structure that specifies the bounds of the drawn text.</param>
		// Token: 0x0600714E RID: 29006 RVA: 0x005BBAC0 File Offset: 0x005BAAC0
		public void DrawString(string s, PdfFontBase font, PdfBrush brush, RectangleF layoutRectangle)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.DrawString(s, font, brush, layoutRectangle, null);
		}

		/// <summary>
		/// Draws the specified text string at the specified location and size
		/// with the specified Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="layoutRectangle">RectangleF structure that specifies the bounds of the drawn text.</param>
		/// <param name="format">The text string format.</param>
		// Token: 0x0600714F RID: 29007 RVA: 0x005BBB08 File Offset: 0x005BAB08
		public void DrawString(string s, PdfFontBase font, PdfBrush brush, RectangleF layoutRectangle, PdfStringFormat format)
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
			this.DrawString(s, font, null, brush, layoutRectangle, format);
		}

		/// <summary>
		/// Draws the specified text string at the specified location and size
		/// with the specified Pen and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="layoutRectangle">RectangleF structure that specifies the bounds of the drawn text.</param>
		// Token: 0x06007150 RID: 29008 RVA: 0x005BBB54 File Offset: 0x005BAB54
		public void DrawString(string s, PdfFontBase font, PdfPen pen, RectangleF layoutRectangle)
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
			this.DrawString(s, font, pen, layoutRectangle, null);
		}

		/// <summary>
		/// Draws the specified text string at the specified location and size
		/// with the specified Pen and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="layoutRectangle">RectangleF structure that specifies the bounds of the drawn text.</param>
		/// <param name="format">The text string format.</param>
		// Token: 0x06007151 RID: 29009 RVA: 0x005BBB9C File Offset: 0x005BAB9C
		public void DrawString(string s, PdfFontBase font, PdfPen pen, RectangleF layoutRectangle, PdfStringFormat format)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.DrawString(s, font, pen, null, layoutRectangle, format);
		}

		/// <summary>
		/// Draws the specified text string at the specified location and size
		/// with the specified Pen, Brush and Font objects. 
		/// </summary>
		/// <param name="s">The text string.</param>
		/// <param name="font">The font.</param>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="layoutRectangle">RectangleF structure that specifies the bounds of the drawn text.</param>
		/// <param name="format">The text string format.</param>
		// Token: 0x06007152 RID: 29010 RVA: 0x005BBBE8 File Offset: 0x005BABE8
		public void DrawString(string s, PdfFontBase font, PdfPen pen, PdfBrush brush, RectangleF layoutRectangle, PdfStringFormat format)
		{
			int num = 7;
			int num2 = 7;
			PdfStringLayoutResult pdfStringLayoutResult;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					RectangleF rectangleF = this.ᜀ(pdfStringLayoutResult.ActualSize, layoutRectangle.X, layoutRectangle.Y, format);
					num2 = 10;
					continue;
				}
				case 1:
					goto IL_005D;
				case 2:
				{
					if (font == null)
					{
						num2 = 11;
						continue;
					}
					if (true)
					{
					}
					s = PdfCanvas.ᜀ(font, s);
					PdfStringLayouter pdfStringLayouter = new PdfStringLayouter();
					pdfStringLayoutResult = pdfStringLayouter.Layout(s, font, format, layoutRectangle.Size);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C6;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				case 3:
				{
					RectangleF rectangleF;
					layoutRectangle.X = rectangleF.X;
					layoutRectangle.Width = rectangleF.Width;
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_01C6;
				case 5:
					goto IL_0058;
				case 6:
					goto IL_0157;
				case 8:
				{
					RectangleF rectangleF;
					layoutRectangle.Y = rectangleF.Y;
					layoutRectangle.Height = rectangleF.Height;
					num2 = 6;
					continue;
				}
				case 9:
					if (layoutRectangle.Height <= 0f)
					{
						num2 = 8;
						continue;
					}
					goto IL_0157;
				case 10:
					if (layoutRectangle.Width <= 0f)
					{
						num2 = 3;
						continue;
					}
					goto IL_005D;
				case 11:
					goto IL_00E9;
				case 12:
					goto IL_0171;
				}
				if (s == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 2;
				continue;
				IL_005D:
				num2 = 9;
				continue;
				IL_0157:
				this.ᜀ(pdfStringLayoutResult, font, pen, brush, layoutRectangle, format);
				num2 = 12;
				continue;
				IL_01C6:
				if (pdfStringLayoutResult.Empty)
				{
					goto IL_01F5;
				}
				num2 = 0;
			}
			IL_0058:
			throw new ArgumentNullException(PdfNamedAction.b("\uf684", num));
			IL_00E9:
			throw new ArgumentNullException(PdfNamedAction.b("\ue384\ue886\ue788ﾊ", num));
			IL_0171:
			IL_01F5:
			this.ᜂ().ᜀ(PdfNamedAction.b("톄\ue286\uf188ﾊ", num));
			this.\u1716 = pdfStringLayoutResult;
		}

		/// <summary>
		/// Translates the coordinates by specified coordinates.
		/// </summary>
		/// <param name="offsetX">The X value by which to translate
		/// coordinate system.</param>
		/// <param name="offsetY">The Y value by which to translate
		/// coordinate system.</param>
		/// <property name="flag" value="Finished" />
		// Token: 0x06007153 RID: 29011 RVA: 0x005BBE10 File Offset: 0x005BAE10
		public void TranslateTransform(float offsetX, float offsetY)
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
			spr᱄ spr᱄ = new spr᱄();
			this.ᜂ(offsetX, offsetY, spr᱄);
			this.ᜁ.ᜁ(spr᱄);
			this.Matrix.ᜀ(spr᱄);
		}

		/// <summary>
		/// Scales the coordinates by specified coordinates.
		/// </summary>
		/// <param name="scaleX">The value by which to scale coordinate
		/// system in the X axis direction.</param>
		/// <param name="scaleY">The value by which to scale coordinate
		/// system in the Y axis direction.</param>
		/// <property name="flag" value="Finished" />
		// Token: 0x06007154 RID: 29012 RVA: 0x005BBE74 File Offset: 0x005BAE74
		public void ScaleTransform(float scaleX, float scaleY)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			spr᱄ spr᱄ = new spr᱄();
			this.ᜁ(scaleX, scaleY, spr᱄);
			this.ᜁ.ᜁ(spr᱄);
			this.Matrix.ᜀ(spr᱄);
		}

		/// <summary>
		/// Rotates the coordinate system in counterclockwise direction.
		/// </summary>
		/// <param name="angle">The angle of the rotation (in degrees).</param>
		/// <property name="flag" value="Finished" />
		// Token: 0x06007155 RID: 29013 RVA: 0x005BBED8 File Offset: 0x005BAED8
		public void RotateTransform(float angle)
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
			spr᱄ spr᱄ = new spr᱄();
			this.ᜀ(angle, spr᱄);
			this.ᜁ.ᜁ(spr᱄);
			this.Matrix.ᜀ(spr᱄);
		}

		/// <summary>
		/// Skews the coordinate system axes.
		/// </summary>
		/// <param name="angleX">Skews the X axis by this angle (in
		/// degrees).</param>
		/// <param name="angleY">Skews the Y axis by this angle (in
		/// degrees).</param>
		/// <property name="flag" value="Finished" />
		// Token: 0x06007156 RID: 29014 RVA: 0x005BBF3C File Offset: 0x005BAF3C
		public void SkewTransform(float angleX, float angleY)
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
			spr᱄ spr᱄ = new spr᱄();
			this.ᜀ(angleX, angleY, spr᱄);
			this.ᜁ.ᜁ(spr᱄);
			this.Matrix.ᜀ(spr᱄);
		}

		// Token: 0x06007157 RID: 29015 RVA: 0x005BBFA0 File Offset: 0x005BAFA0
		internal void ᜁ(spr᱄ A_0)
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
			this.ᜁ.ᜁ(A_0);
		}

		/// <summary>
		/// Draws a template using its original size, at the specified location.
		/// </summary>
		/// <param name="template"> object.</param>
		/// <param name="location">Location of the template.</param>
		// Token: 0x06007158 RID: 29016 RVA: 0x005BBFE8 File Offset: 0x005BAFE8
		public void DrawTemplate(PdfTemplate template, PointF location)
		{
			int num = 3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003C;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			if (template != null)
			{
				this.DrawTemplate(template, location, template.Size);
				return;
			}
			IL_003C:
			throw new ArgumentNullException(PdfNamedAction.b("\uf580\ue682\ue884\uf786\ue588\uea8a歷\uea8e", num));
		}

		/// <summary>
		/// Draws a template at the specified location and size.
		/// </summary>
		/// <param name="template"> object.</param>
		/// <param name="location">Location of the template.</param>
		/// <param name="size">Size of the template.</param>
		// Token: 0x06007159 RID: 29017 RVA: 0x005BC054 File Offset: 0x005BB054
		public void DrawTemplate(PdfTemplate template, PointF location, SizeF size)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 32;
				for (;;)
				{
					float num3;
					bool flag2;
					PdfCanvas graphics;
					float num8;
					spr᱄ spr᱄;
					float num9;
					float num10;
					PointF origin2;
					bool flag3;
					switch (num2)
					{
					case 0:
						goto IL_0320;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0198;
						default:
							goto IL_0128;
						}
						break;
					case 2:
					{
						bool flag = true;
						num2 = 44;
						continue;
					}
					case 3:
						flag2 = num3 != 1f;
						goto IL_02CD;
					case 4:
						goto IL_04AC;
					case 5:
						if (graphics != null)
						{
							goto IL_0198;
						}
						goto IL_09CE;
					case 6:
						goto IL_0144;
					case 7:
						goto IL_02F6;
					case 8:
						if (this.Page.Dictionary.ᜆ(PdfNamedAction.b("썿\uf081\ueb83\uf685쪇\ue589\uf48b", num)))
						{
							num2 = 18;
							continue;
						}
						goto IL_04AC;
					case 9:
						if (template.Width <= 0f)
						{
							num2 = 40;
							continue;
						}
						num2 = 23;
						continue;
					case 10:
					{
						IEnumerator enumerator = graphics.AutomaticFields.GetEnumerator();
						num2 = 45;
						continue;
					}
					case 11:
						goto IL_02F6;
					case 12:
						if (this.Page.Dictionary.ᜆ(PdfNamedAction.b("쵿\ue781\ue083\uef85\ue987좉\ue38b\uf68d", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_04AC;
					case 13:
					{
						spr\u2077 spr_u = this.Page.Dictionary.ᜈ(PdfNamedAction.b("썿\uf081\ueb83\uf685쪇\ue589\uf48b", num)) as spr\u2077;
						spr\u2077 spr_u2 = this.Page.Dictionary.ᜈ(PdfNamedAction.b("쵿\ue781\ue083\uef85\ue987좉\ue38b\uf68d", num)) as spr\u2077;
						float num4 = (spr_u2.ᜂ(0) as spr\u22BC).ᜂ();
						float num5 = (spr_u2.ᜂ(1) as spr\u22BC).ᜂ();
						float num6 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
						float num7 = (spr_u.ᜂ(3) as spr\u22BC).ᜂ();
						num2 = 14;
						continue;
					}
					case 14:
					{
						float num6;
						if (num6 > 0f)
						{
							num2 = 25;
							continue;
						}
						goto IL_04AC;
					}
					case 15:
						goto IL_099E;
					case 16:
					{
						PointF origin;
						if (origin.Y < 0f)
						{
							num2 = 0;
							continue;
						}
						goto IL_099E;
					}
					case 17:
						if (true)
						{
						}
						num2 = 8;
						continue;
					case 18:
						goto IL_083B;
					case 19:
						goto IL_02F6;
					case 20:
						num2 = 24;
						continue;
					case 21:
						if (this.\u1714 != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_04AC;
					case 22:
					{
						PointF origin = this.Page.Origin;
						num2 = 16;
						continue;
					}
					case 23:
						num8 = size.Width / template.Width;
						goto IL_04E3;
					case 24:
					{
						float num5;
						if (num5 < 0f)
						{
							num2 = 37;
							continue;
						}
						goto IL_04AC;
					}
					case 25:
						num2 = 41;
						continue;
					case 26:
						if (this.\u1714 != null)
						{
							num2 = 36;
							continue;
						}
						this.ᜂ(location.X, location.Y + size.Height, spr᱄);
						num2 = 11;
						continue;
					case 27:
						if (this.Page.Dictionary.ᜆ(PdfNamedAction.b("쵿\ue781\ue083\uef85\ue987좉\ue38b\uf68d", num)))
						{
							num2 = 30;
							continue;
						}
						goto IL_08C3;
					case 28:
						if (num9 == 1f)
						{
							num2 = 34;
							continue;
						}
						num2 = 51;
						continue;
					case 29:
						if (this.Page.Dictionary.ᜆ(PdfNamedAction.b("썿\uf081\ueb83\uf685쪇\ue589\uf48b", num)))
						{
							num2 = 50;
							continue;
						}
						goto IL_08C3;
					case 30:
					{
						spr\u2077 spr_u3 = this.Page.Dictionary.ᜈ(PdfNamedAction.b("썿\uf081\ueb83\uf685쪇\ue589\uf48b", num)) as spr\u2077;
						spr\u2077 spr_u4 = this.Page.Dictionary.ᜈ(PdfNamedAction.b("쵿\ue781\ue083\uef85\ue987좉\ue38b\uf68d", num)) as spr\u2077;
						num2 = 31;
						continue;
					}
					case 31:
					{
						spr\u2077 spr_u3;
						spr\u2077 spr_u4;
						if (spr_u3.ᜃ() == spr_u4.ᜃ())
						{
							num2 = 2;
							continue;
						}
						goto IL_08C3;
					}
					case 33:
						num2 = 35;
						continue;
					case 34:
						num2 = 3;
						continue;
					case 35:
						num10 = 1f;
						goto IL_0225;
					case 36:
					{
						bool flag = false;
						num2 = 29;
						continue;
					}
					case 37:
					{
						float num6;
						float num7;
						this.TranslateTransform(num6, -num7);
						location.X = -num6;
						location.Y = num7;
						num2 = 4;
						continue;
					}
					case 38:
						if (origin2.X >= 0f)
						{
							num2 = 22;
							continue;
						}
						goto IL_0320;
					case 39:
						num2 = 43;
						continue;
					case 40:
						num2 = 46;
						continue;
					case 41:
					{
						float num7;
						if (num7 > 0f)
						{
							num2 = 39;
							continue;
						}
						goto IL_04AC;
					}
					case 42:
						this.ᜁ(num9, num3, spr᱄);
						num2 = 6;
						continue;
					case 43:
					{
						float num4;
						if (num4 < 0f)
						{
							num2 = 20;
							continue;
						}
						goto IL_04AC;
					}
					case 44:
						goto IL_08C3;
					case 45:
						try
						{
							num2 = 9;
							for (;;)
							{
								float num11;
								float num12;
								spr\u23F9 spr_u23F;
								PointF pointF;
								SizeF size3;
								switch (num2)
								{
								case 0:
									num11 = 0f;
									goto IL_0708;
								case 1:
									num11 = size.Width / template.Size.Width;
									goto IL_0708;
								case 2:
									num2 = 4;
									continue;
								case 4:
									num12 = size.Height / template.Size.Height;
									goto IL_06A5;
								case 5:
								{
									SizeF size2;
									if (size2.Width != 0f)
									{
										num2 = 6;
										continue;
									}
									num2 = 0;
									continue;
								}
								case 6:
									num2 = 1;
									continue;
								case 7:
									num2 = 10;
									continue;
								case 8:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 7;
										continue;
									}
									spr_u23F = (spr\u23F9)enumerator.Current;
									pointF = new PointF(spr_u23F.ᜀ().X + location.X, spr_u23F.ᜀ().Y + location.Y);
									SizeF size2 = template.Size;
									num2 = 5;
									continue;
								}
								case 10:
									goto IL_07ED;
								case 11:
									if (size3.Height != 0f)
									{
										num2 = 2;
										continue;
									}
									num2 = 12;
									continue;
								case 12:
									num12 = 0f;
									goto IL_06A5;
								}
								goto IL_065B;
								IL_06A5:
								float num13 = num12;
								float num14;
								this.AutomaticFields.ᜀ(new spr\u23F9(spr_u23F.ᜂ(), pointF, num14, num13));
								this.Page.Dictionary.\u1718();
								num2 = 3;
								continue;
								IL_0708:
								num14 = num11;
								size3 = template.Size;
								num2 = 11;
								continue;
								IL_0740:
								num2 = 8;
								continue;
								IL_065B:
								goto IL_0740;
							}
							IL_07ED:
							goto IL_09CE;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_083A;
									case 1:
										goto IL_0838;
									case 2:
										disposable.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_0838:
							IL_083A:;
						}
						goto IL_083B;
					case 46:
						num8 = 1f;
						goto IL_04E3;
					case 47:
					{
						bool flag;
						if (flag)
						{
							num2 = 15;
							continue;
						}
						this.ᜂ(location.X, location.Y + 0f, spr᱄);
						num2 = 19;
						continue;
					}
					case 48:
						if (flag3)
						{
							num2 = 42;
							continue;
						}
						goto IL_0144;
					case 49:
						if (template.Height <= 0f)
						{
							num2 = 33;
							continue;
						}
						num2 = 52;
						continue;
					case 50:
						num2 = 27;
						continue;
					case 51:
						flag2 = true;
						goto IL_02CD;
					case 52:
						num10 = size.Height / template.Height;
						goto IL_0225;
					}
					if (template == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 9;
					continue;
					IL_0144:
					this.ᜁ.ᜁ(spr᱄);
					spr\u25C9 spr_u25C = this.ᜂ();
					spr\u2017 spr_u5 = spr_u25C.ᜀ(template);
					this.ᜁ.ᜁ(spr_u5);
					PdfGraphicsState pdfGraphicsState;
					this.Restore(pdfGraphicsState);
					graphics = template.Graphics;
					num2 = 5;
					continue;
					IL_0198:
					num2 = 10;
					continue;
					IL_0225:
					num3 = num10;
					num2 = 28;
					continue;
					IL_02CD:
					flag3 = flag2;
					num2 = 21;
					continue;
					IL_02F6:
					num2 = 48;
					continue;
					IL_0320:
					num2 = 47;
					continue;
					IL_04AC:
					pdfGraphicsState = this.Save();
					spr᱄ = new spr᱄();
					num2 = 26;
					continue;
					IL_04E3:
					num9 = num8;
					num2 = 49;
					continue;
					IL_083B:
					num2 = 12;
					continue;
					IL_08C3:
					origin2 = this.Page.Origin;
					num2 = 38;
					continue;
					IL_099E:
					this.ᜂ(location.X, location.Y + size.Height, spr᱄);
					num2 = 7;
				}
				IL_0128:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf47f\ue781\ue983\uf685\ue487\ueb89\uf88b\ueb8d", num));
				IL_09CE:
				this.ᜂ().ᜀ(PdfNamedAction.b("쥿\uef81\ue583\ue185\ued87좉", num));
				this.ᜂ().ᜀ(PdfNamedAction.b("쥿\uef81\ue583\ue185\ued87즉", num));
				this.ᜂ().ᜀ(PdfNamedAction.b("쥿\uef81\ue583\ue185\ued87쎉", num));
				this.ᜂ().ᜀ(PdfNamedAction.b("푿\ue781ﲃ\uf285", num));
				return;
			}
			}
		}

		/// <summary>
		/// Flashes this instance.
		/// </summary>
		// Token: 0x0600715A RID: 29018 RVA: 0x005BCAC4 File Offset: 0x005BBAC4
		public void Flush()
		{
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜁ.ᜏ();
					this.ᜅ = false;
					num = 2;
					continue;
				case 2:
					goto IL_005C;
				}
				if (this.ᜅ)
				{
					num = 0;
					continue;
				}
				IL_005C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0072;
				}
			}
			IL_0072:
			if (false)
			{
			}
		}

		/// <summary>
		/// Saves the current state of this Graphics and identifies the saved state with a GraphicsState.
		/// </summary>
		/// <returns>This method returns a GraphicsState that represents the saved state of this Graphics. </returns>
		/// <remarks>This method works similar to  method.</remarks>
		// Token: 0x0600715B RID: 29019 RVA: 0x005BCB4C File Offset: 0x005BBB4C
		public PdfGraphicsState Save()
		{
			PdfGraphicsState pdfGraphicsState;
			for (;;)
			{
				pdfGraphicsState = new PdfGraphicsState(this, this.Matrix.ᜀ());
				pdfGraphicsState.Brush = this.ᜇ;
				pdfGraphicsState.Pen = this.ᜆ;
				pdfGraphicsState.Font = this.ᜈ;
				pdfGraphicsState.ColorSpace = this.ᜉ;
				pdfGraphicsState.CharacterSpacing = this.ᜏ;
				pdfGraphicsState.WordSpacing = this.ᜐ;
				pdfGraphicsState.TextScaling = this.ᜑ;
				pdfGraphicsState.TextRenderingMode = this.ᜎ;
				this.ᜌ.Push(pdfGraphicsState);
				int num = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						if (this.ᜅ)
						{
							num = 2;
							continue;
						}
						goto IL_00D9;
					case 1:
						goto IL_00D9;
					case 2:
						IL_00B8:
						this.ᜁ.ᜏ();
						this.ᜅ = false;
						num = 1;
						continue;
					}
					break;
					IL_00D9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B8;
					default:
						goto IL_00F9;
					}
				}
			}
			IL_00F9:
			if (false)
			{
			}
			this.ᜁ.ᜎ();
			return pdfGraphicsState;
		}

		/// <summary>
		/// Restores the last state of this Graphics.
		/// </summary>
		// Token: 0x0600715C RID: 29020 RVA: 0x005BCC64 File Offset: 0x005BBC64
		public void Restore()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜃ();
					num = 1;
					continue;
				case 1:
					goto IL_004F;
				}
				if (this.ᜌ.Count > 0)
				{
					num = 0;
					continue;
				}
				IL_004F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0065;
				}
			}
			IL_0065:
			if (false)
			{
			}
			if (true)
			{
			}
		}

		/// <summary>
		/// Restores the state of this Graphics to the state represented by a GraphicsState.
		/// </summary>
		/// <param name="state">GraphicsState that represents the state to which to restore this Graphics.</param>
		/// <remarks>This method works similar to  method.</remarks>
		// Token: 0x0600715D RID: 29021 RVA: 0x005BCCE4 File Offset: 0x005BBCE4
		public void Restore(PdfGraphicsState state)
		{
			int num = 17;
			int num2 = 4;
			for (;;)
			{
				if (true)
				{
				}
				PdfGraphicsState pdfGraphicsState;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_007A;
					case 1:
						if (state.Graphics != this)
						{
							num2 = 9;
							continue;
						}
						num2 = 6;
						continue;
					case 2:
						return;
					case 3:
						return;
					case 5:
						if (pdfGraphicsState == state)
						{
							num2 = 3;
							continue;
						}
						goto IL_007F;
					case 6:
						if (this.ᜌ.Contains(state))
						{
							num2 = 7;
							continue;
						}
						return;
					case 7:
						goto IL_007F;
					case 8:
						if (this.ᜌ.Count == 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_00EE;
					case 9:
						goto IL_00EC;
					}
					if (state == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
					IL_007F:
					num2 = 8;
					continue;
				}
				IL_00EE:
				pdfGraphicsState = this.ᜃ();
				num2 = 5;
			}
			IL_007A:
			throw new ArgumentNullException(PdfNamedAction.b("ﲎ\ue590\uf292\ue194\uf296", num));
			IL_00EC:
			throw new ArgumentException(PdfNamedAction.b("\udd8e\uf490\ue092\ue194\uf896\ueb98ﺚ붜\uec9e햠슢톤슦覨춪첬욮\uddb0횲톴", num), PdfNamedAction.b("ﲎ\ue590\uf292\ue194\uf296", num));
		}

		/// <summary>
		/// Modifying the current clipping path by intersecting it with the current path.
		/// </summary>
		/// <param name="rectangle">Clip rectangle.</param>
		// Token: 0x0600715E RID: 29022 RVA: 0x005BCE3C File Offset: 0x005BBE3C
		public void SetClip(RectangleF rectangle)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.SetClip(rectangle, PdfFillMode.Winding);
		}

		/// <summary>
		/// Modifying the current clipping path by intersecting it with the current path.
		/// </summary>
		/// <param name="rectangle">Clip rectangle.</param>
		/// <param name="mode">The fill mode to determine which regions lie inside the clipping	path.</param>
		// Token: 0x0600715F RID: 29023 RVA: 0x005BCE80 File Offset: 0x005BBE80
		public void SetClip(RectangleF rectangle, PdfFillMode mode)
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
			this.ᜁ.ᜀ(rectangle);
			this.ᜁ.ᜁ(mode == PdfFillMode.Alternate);
		}

		/// <summary>
		/// Modifying the current clipping path by intersecting it with the current path.
		/// </summary>
		/// <param name="path">Clip path.</param>
		// Token: 0x06007160 RID: 29024 RVA: 0x005BCED8 File Offset: 0x005BBED8
		public void SetClip(PdfPath path)
		{
			int num = 17;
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
				if (path == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("ﾎ\uf090\ue792ﶔ", num));
				}
				break;
			}
			this.SetClip(path, path.FillMode);
		}

		/// <summary>
		/// Modifying the current clipping path by intersecting it with the current path.
		/// </summary>
		/// <param name="path">Clip path.</param>
		/// <param name="mode">The fill mode to determine which regions lie inside the clipping	path.</param>
		// Token: 0x06007161 RID: 29025 RVA: 0x005BCF44 File Offset: 0x005BBF44
		public void SetClip(PdfPath path, PdfFillMode mode)
		{
			int num = 14;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				if (path == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("ﲋ\uef8d\ue48f晴", num));
				}
				break;
			}
			this.ᜀ(path);
			this.ᜁ.ᜁ(mode == PdfFillMode.Alternate);
		}

		/// <summary>
		/// Sets the transparency.
		/// </summary>
		/// <param name="alpha">The alpha value for both pen
		/// and brush operations.</param>
		// Token: 0x06007162 RID: 29026 RVA: 0x005BCFB8 File Offset: 0x005BBFB8
		public void SetTransparency(float alpha)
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
			this.SetTransparency(alpha, alpha, PdfBlendMode.Normal);
		}

		/// <summary>
		/// Sets the transparency.
		/// </summary>
		/// <param name="alphaPen">The alpha value for pen operations.</param>
		/// <param name="alphaBrush">The alpha value for brush operations.</param>
		// Token: 0x06007163 RID: 29027 RVA: 0x005BCFFC File Offset: 0x005BBFFC
		public void SetTransparency(float alphaPen, float alphaBrush)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.SetTransparency(alphaPen, alphaBrush, PdfBlendMode.Normal);
		}

		/// <summary>
		/// Sets the transparency.
		/// </summary>
		/// <param name="alphaPen">The alpha value for pen operations.</param>
		/// <param name="alphaBrush">The alpha value for brush operations.</param>
		/// <param name="blendMode">The blend mode.</param>
		// Token: 0x06007164 RID: 29028 RVA: 0x005BD040 File Offset: 0x005BC040
		public void SetTransparency(float alphaPen, float alphaBrush, PdfBlendMode blendMode)
		{
			switch (0)
			{
			default:
			{
				int num = 3;
				spr\u2083 spr_u;
				for (;;)
				{
					PdfCanvas.ᜁ ᜁ;
					switch (num)
					{
					case 0:
						goto IL_00FB;
					case 1:
						if (this.\u1712.ContainsKey(ᜁ))
						{
							num = 5;
							continue;
						}
						goto IL_0088;
					case 2:
						if (true)
						{
						}
						this.\u1712 = new Dictionary<PdfCanvas.ᜁ, spr\u2083>();
						num = 7;
						continue;
					case 4:
						goto IL_0088;
					case 5:
						spr_u = this.\u1712[ᜁ];
						num = 4;
						continue;
					case 6:
						if (spr_u == null)
						{
							num = 8;
							continue;
						}
						goto IL_0137;
					case 7:
						goto IL_00FD;
					case 8:
						goto IL_00A3;
					}
					if (this.\u1712 != null)
					{
						goto IL_00FD;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A3;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					IL_0088:
					num = 6;
					continue;
					IL_00A3:
					spr_u = new spr\u2083(alphaPen, alphaBrush, blendMode);
					this.\u1712[ᜁ] = spr_u;
					num = 0;
					continue;
					IL_00FD:
					spr_u = null;
					ᜁ = new PdfCanvas.ᜁ(alphaPen, alphaBrush, blendMode);
					num = 1;
				}
				IL_00FB:
				IL_0137:
				spr\u25C9 spr_u25C = this.ᜂ();
				spr\u2017 spr_u2 = spr_u25C.ᜀ(spr_u);
				sprℂ sprℂ = this.StreamWriter;
				sprℂ.ᜀ(spr_u2);
				return;
			}
			}
		}

		// Token: 0x06007165 RID: 29029 RVA: 0x005BD1A8 File Offset: 0x005BC1A8
		internal static string ᜀ(PdfFontBase A_0, string A_1)
		{
			if (true)
			{
			}
			for (;;)
			{
				PdfTrueTypeFont pdfTrueTypeFont = A_0 as PdfTrueTypeFont;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return A_1;
					case 1:
						if (!pdfTrueTypeFont.Unicode)
						{
							num = 2;
							continue;
						}
						return A_1;
					case 2:
						goto IL_0069;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							break;
						}
						num = 6;
						continue;
					case 4:
						num = 1;
						continue;
					case 5:
						if (!(A_0 is PdfFont))
						{
							num = 3;
							continue;
						}
						goto IL_0069;
					case 6:
						if (pdfTrueTypeFont != null)
						{
							num = 4;
							continue;
						}
						return A_1;
					}
					break;
					IL_0069:
					A_1 = PdfFont.ᜀ(A_1);
					num = 0;
				}
			}
			return A_1;
		}

		// Token: 0x06007166 RID: 29030 RVA: 0x005BD274 File Offset: 0x005BC274
		private void ᜄ()
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜅ = false;
			this.ᜆ = null;
			this.ᜇ = null;
			this.ᜈ = null;
			this.ᜉ = PdfColorSpace.RGB;
			this.ᜊ = false;
			this.ᜍ = null;
			this.ᜎ = (TextRenderingMode)(-1);
			this.ᜏ = -1f;
			this.ᜐ = -1f;
			this.ᜑ = -100f;
			this.\u1712 = null;
			this.\u1713 = null;
			this.ᜄ = new RectangleF(PointF.Empty, this.Size);
			this.ᜌ = new Stack<PdfGraphicsState>();
			this.ᜂ().ᜀ(PdfNamedAction.b("\ud887캉쪋", num));
		}

		// Token: 0x06007167 RID: 29031 RVA: 0x005BD360 File Offset: 0x005BC360
		internal void ᜀ(PdfPageLayer A_0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				if (true)
				{
				}
				this.\u1714 = A_0;
				PdfNewPage pdfNewPage = A_0.Page as PdfNewPage;
				if (pdfNewPage != null)
				{
					pdfNewPage.BeginSave += this.ᜀ;
					return;
				}
				break;
			}
			}
			PdfPageWidget pdfPageWidget = A_0.Page as PdfPageWidget;
			pdfPageWidget.BeginSave += this.ᜀ;
		}

		// Token: 0x06007168 RID: 29032 RVA: 0x005BD3E4 File Offset: 0x005BC3E4
		private void ᜀ(object A_0, EventArgs A_1)
		{
			int num = 1;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					goto IL_00FB;
				case 2:
					try
					{
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								num = 3;
								continue;
							case 2:
								goto IL_0062;
							case 3:
								goto IL_00B8;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								spr\u23F9 spr_u23F = (spr\u23F9)enumerator.Current;
								spr_u23F.ᜂ().PerformDraw(this, spr_u23F.ᜀ(), spr_u23F.ᜁ(), spr_u23F.ᜃ());
								num = 2;
								continue;
							}
							}
							goto IL_0058;
							IL_0062:
							num = 4;
							continue;
							IL_0058:
							if (true)
							{
							}
							goto IL_0062;
						}
						IL_00B8:
						goto IL_0117;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (disposable != null)
									{
										num = 2;
										continue;
									}
									goto IL_00FA;
								case 1:
									goto IL_00F8;
								case 2:
									disposable.Dispose();
									num = 1;
									continue;
								}
								break;
							}
						}
						IL_00F8:
						IL_00FA:;
					}
					goto IL_00FB;
				}
				if (this.\u1715 != null)
				{
					num = 0;
					continue;
				}
				goto IL_0117;
				IL_00FB:
				enumerator = this.\u1715.GetEnumerator();
				num = 2;
				continue;
				IL_0117:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_012D;
				}
			}
			IL_012D:
			if (false)
			{
			}
		}

		// Token: 0x06007169 RID: 29033 RVA: 0x005BD540 File Offset: 0x005BC540
		internal static float ᜀ(float A_0)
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
			return -A_0;
		}

		// Token: 0x0600716A RID: 29034 RVA: 0x005BD580 File Offset: 0x005BC580
		internal void ᜄ(string A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜁ.ᜂ(A_0);
		}

		// Token: 0x0600716B RID: 29035 RVA: 0x005BD5C8 File Offset: 0x005BC5C8
		internal void ᜀ(SizeF A_0)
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
			this.ᜃ = A_0;
			this.ᜁ.ᜅ();
			this.ᜄ();
			this.ᜆ();
		}

		// Token: 0x0600716C RID: 29036 RVA: 0x005BD624 File Offset: 0x005BC624
		private PdfGraphicsState ᜃ()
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
			PdfGraphicsState pdfGraphicsState = this.ᜌ.Pop();
			this.ᜍ = pdfGraphicsState.Matrix;
			this.ᜇ = pdfGraphicsState.Brush;
			this.ᜆ = pdfGraphicsState.Pen;
			this.ᜈ = pdfGraphicsState.Font;
			this.ᜉ = pdfGraphicsState.ColorSpace;
			this.ᜏ = pdfGraphicsState.CharacterSpacing;
			this.ᜐ = pdfGraphicsState.WordSpacing;
			this.ᜑ = pdfGraphicsState.TextScaling;
			this.ᜎ = pdfGraphicsState.TextRenderingMode;
			this.ᜁ.ᜏ();
			return pdfGraphicsState;
		}

		// Token: 0x0600716D RID: 29037 RVA: 0x005BD6E4 File Offset: 0x005BC6E4
		private void ᜀ(PdfPen A_0, PdfBrush A_1, PdfFontBase A_2)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜁ(A_0, A_1, A_2, null);
		}

		// Token: 0x0600716E RID: 29038 RVA: 0x005BD72C File Offset: 0x005BC72C
		private void ᜁ(PdfPen A_0, PdfBrush A_1, PdfFontBase A_2, PdfStringFormat A_3)
		{
			int num = 2;
			int num2 = 5;
			bool flag;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_02B2;
				case 1:
					this.ColorSpace = (this.\u1714.Page as PdfPageWidget).Document.ColorSpace;
					this.ᜉ = (this.\u1714.Page as PdfPageWidget).Document.ColorSpace;
					num2 = 22;
					continue;
				case 2:
					if (this.ᜅ)
					{
						num2 = 44;
						continue;
					}
					goto IL_0399;
				case 3:
					if (this.\u1714.Page is PdfNewPage)
					{
						num2 = 25;
						continue;
					}
					goto IL_08F1;
				case 4:
					num2 = 3;
					continue;
				case 6:
					goto IL_09CC;
				case 7:
					if (this.\u1714.Page is PdfPageWidget)
					{
						num2 = 33;
						continue;
					}
					goto IL_09CC;
				case 8:
					if (this.\u1714.Page is PdfPageWidget)
					{
						num2 = 28;
						continue;
					}
					goto IL_04CA;
				case 9:
					goto IL_02B2;
				case 10:
					goto IL_05C0;
				case 11:
					num2 = 66;
					continue;
				case 12:
					num2 = 20;
					continue;
				case 13:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush != null)
					{
						num2 = 64;
						continue;
					}
					num2 = 53;
					continue;
				}
				case 14:
					goto IL_09CC;
				case 15:
					goto IL_04CA;
				case 16:
					if (this.\u1714 != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_04CA;
				case 17:
					if (A_1 is PdfTilingBrush)
					{
						num2 = 21;
						continue;
					}
					goto IL_0843;
				case 18:
				{
					PdfSolidBrush pdfSolidBrush;
					this.ᜀ(pdfSolidBrush.Colorspaces.ColorSpace);
					num2 = 67;
					continue;
				}
				case 19:
					if (flag)
					{
						num2 = 59;
						continue;
					}
					goto IL_09E8;
				case 20:
					if ((this.\u1714.Page as PdfNewPage).Section.ParentDocument.GetType().Name != PdfNamedAction.b("큿\ue681\ue283횅\ue987\ued89\ue98b\ud98d憐\uf691\uf393\uf395\uec97", num))
					{
						num2 = 68;
						continue;
					}
					goto IL_06B5;
				case 21:
					this.ᜊ = false;
					(A_1 as PdfTilingBrush).Graphics.ColorSpace = this.ColorSpace;
					num2 = 63;
					continue;
				case 22:
					goto IL_0784;
				case 23:
					if (this.\u1714 != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_05C0;
				case 24:
					if (this.\u1714 != null)
					{
						num2 = 57;
						continue;
					}
					goto IL_09CC;
				case 25:
					num2 = 30;
					continue;
				case 26:
					if (A_0.Colorspaces != null)
					{
						num2 = 32;
						continue;
					}
					num2 = 24;
					continue;
				case 27:
					if (A_1 != null)
					{
						num2 = 42;
						continue;
					}
					num2 = 55;
					continue;
				case 28:
					this.ColorSpace = (this.\u1714.Page as PdfPageWidget).Document.ColorSpace;
					this.ᜉ = (this.\u1714.Page as PdfPageWidget).Document.ColorSpace;
					num2 = 15;
					continue;
				case 29:
					if (this.\u1714.Page is PdfNewPage)
					{
						num2 = 52;
						continue;
					}
					goto IL_0282;
				case 30:
					if ((this.\u1714.Page as PdfNewPage).Section.ParentDocument.GetType().Name != PdfNamedAction.b("큿\ue681\ue283횅\ue987\ued89\ue98b\ud98d憐\uf691\uf393\uf395\uec97", num))
					{
						num2 = 51;
						continue;
					}
					goto IL_08F1;
				case 31:
					num2 = 58;
					continue;
				case 32:
					this.ᜀ(A_0.Colorspaces.ColorSpace);
					num2 = 69;
					continue;
				case 33:
					this.ColorSpace = (this.\u1714.Page as PdfPageWidget).Document.ColorSpace;
					this.ᜉ = (this.\u1714.Page as PdfPageWidget).Document.ColorSpace;
					num2 = 6;
					continue;
				case 34:
					goto IL_0399;
				case 35:
					goto IL_05C0;
				case 36:
					goto IL_0784;
				case 37:
					num2 = 26;
					continue;
				case 38:
					this.ColorSpace = (this.\u1714.Page as PdfNewPage).Document.ColorSpace;
					this.ᜉ = (this.\u1714.Page as PdfNewPage).Document.ColorSpace;
					num2 = 14;
					continue;
				case 39:
					goto IL_03B6;
				case 40:
					this.ColorSpace = (this.\u1714.Page as PdfPageWidget).Document.ColorSpace;
					this.ᜉ = (this.\u1714.Page as PdfPageWidget).Document.ColorSpace;
					num2 = 10;
					continue;
				case 41:
					if (this.\u1714.Page is PdfPageWidget)
					{
						num2 = 40;
						continue;
					}
					goto IL_05C0;
				case 42:
				{
					PdfSolidBrush pdfSolidBrush = A_1 as PdfSolidBrush;
					num2 = 13;
					continue;
				}
				case 43:
					if (this.\u1714.Page is PdfPageWidget)
					{
						num2 = 1;
						continue;
					}
					goto IL_0784;
				case 44:
					this.ᜁ.ᜏ();
					num2 = 34;
					continue;
				case 45:
					if ((this.\u1714.Page as PdfNewPage).Section.ParentDocument.GetType().Name != PdfNamedAction.b("큿\ue681\ue283횅\ue987\ued89\ue98b\ud98d憐\uf691\uf393\uf395\uec97", num))
					{
						num2 = 38;
						continue;
					}
					goto IL_0282;
				case 46:
					goto IL_04CA;
				case 47:
				{
					PdfSolidBrush pdfSolidBrush;
					if (pdfSolidBrush.Colorspaces != null)
					{
						num2 = 18;
						continue;
					}
					num2 = 23;
					continue;
				}
				case 48:
					num2 = 54;
					continue;
				case 49:
					this.ᜊ = false;
					(A_1 as PdfGradientBrush).ColorSpace = this.ColorSpace;
					num2 = 61;
					continue;
				case 50:
					if ((this.\u1714.Page as PdfNewPage).Section.ParentDocument.GetType().Name != PdfNamedAction.b("큿\ue681\ue283횅\ue987\ued89\ue98b\ud98d憐\uf691\uf393\uf395\uec97", num))
					{
						num2 = 65;
						continue;
					}
					goto IL_0560;
				case 51:
					this.ColorSpace = (this.\u1714.Page as PdfNewPage).Document.ColorSpace;
					this.ᜉ = (this.\u1714.Page as PdfNewPage).Document.ColorSpace;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02F9;
					default:
						if (false)
						{
						}
						num2 = 46;
						continue;
					}
					break;
				case 52:
					num2 = 45;
					continue;
				case 53:
					if (this.\u1714 != null)
					{
						num2 = 31;
						continue;
					}
					goto IL_0784;
				case 54:
					if (A_0 != null)
					{
						num2 = 37;
						continue;
					}
					num2 = 16;
					continue;
				case 55:
					if (A_0 != null)
					{
						num2 = 48;
						continue;
					}
					goto IL_02B2;
				case 56:
					goto IL_02B2;
				case 57:
					num2 = 29;
					continue;
				case 58:
					if (this.\u1714.Page is PdfNewPage)
					{
						num2 = 60;
						continue;
					}
					goto IL_0560;
				case 59:
					num2 = 2;
					continue;
				case 60:
					num2 = 50;
					continue;
				case 61:
					goto IL_073B;
				case 62:
					goto IL_02B2;
				case 63:
					goto IL_0843;
				case 64:
					num2 = 47;
					continue;
				case 65:
					this.ColorSpace = (this.\u1714.Page as PdfNewPage).Document.ColorSpace;
					this.ᜉ = (this.\u1714.Page as PdfNewPage).Document.ColorSpace;
					num2 = 36;
					continue;
				case 66:
					if (this.\u1714.Page is PdfNewPage)
					{
						num2 = 12;
						continue;
					}
					goto IL_06B5;
				case 67:
					goto IL_02B2;
				case 68:
					if (true)
					{
					}
					goto IL_02F9;
				case 69:
					goto IL_02B2;
				}
				if (A_1 is PdfGradientBrush)
				{
					num2 = 49;
					continue;
				}
				goto IL_073B;
				IL_0282:
				num2 = 7;
				continue;
				IL_02B2:
				num2 = 19;
				continue;
				IL_02F9:
				this.ColorSpace = (this.\u1714.Page as PdfNewPage).Document.ColorSpace;
				this.ᜉ = (this.\u1714.Page as PdfNewPage).Document.ColorSpace;
				num2 = 35;
				continue;
				IL_0399:
				this.ᜁ.ᜎ();
				this.ᜅ = true;
				num2 = 39;
				continue;
				IL_04CA:
				this.ᜀ(this.ᜉ);
				num2 = 9;
				continue;
				IL_0560:
				num2 = 43;
				continue;
				IL_05C0:
				this.ᜀ(this.ᜉ);
				num2 = 0;
				continue;
				IL_06B5:
				num2 = 41;
				continue;
				IL_073B:
				num2 = 17;
				continue;
				IL_0784:
				this.ᜀ(this.ᜉ);
				num2 = 62;
				continue;
				IL_0843:
				flag = false;
				num2 = 27;
				continue;
				IL_08F1:
				num2 = 8;
				continue;
				IL_09CC:
				this.ᜀ(this.ᜉ);
				num2 = 56;
			}
			IL_03B6:
			IL_09E8:
			this.ᜀ(A_0, flag);
			this.ᜀ(A_1, flag);
			this.ᜀ(A_2, A_3, flag);
		}

		// Token: 0x0600716F RID: 29039 RVA: 0x005BE13C File Offset: 0x005BD13C
		private void ᜀ(PdfFontBase A_0, PdfStringFormat A_1, bool A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 4;
				for (;;)
				{
					PdfSubSuperScript pdfSubSuperScript;
					PdfSubSuperScript pdfSubSuperScript2;
					PdfSubSuperScript pdfSubSuperScript3;
					PdfSubSuperScript pdfSubSuperScript4;
					switch (num)
					{
					case 0:
						num = 14;
						continue;
					case 1:
						pdfSubSuperScript = this.\u1713.SubSuperScript;
						goto IL_011D;
					case 2:
						pdfSubSuperScript2 = PdfSubSuperScript.None;
						goto IL_0195;
					case 3:
						num = 11;
						continue;
					case 5:
						if (A_0 == this.ᜈ)
						{
							num = 0;
							continue;
						}
						goto IL_013E;
					case 6:
						pdfSubSuperScript2 = A_1.SubSuperScript;
						goto IL_0195;
					case 7:
						num = 2;
						continue;
					case 8:
						if (this.\u1713 == null)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						num = 1;
						continue;
					case 9:
						num = 12;
						continue;
					case 10:
						if (!A_2)
						{
							num = 15;
							continue;
						}
						goto IL_013E;
					case 11:
						pdfSubSuperScript = PdfSubSuperScript.None;
						goto IL_011D;
					case 12:
						if (A_1 != null)
						{
							num = 6;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 7;
							continue;
						}
						break;
					case 13:
						return;
					case 14:
						if (pdfSubSuperScript3 != pdfSubSuperScript4)
						{
							num = 16;
							continue;
						}
						return;
					case 15:
						num = 5;
						continue;
					case 16:
						goto IL_013E;
					}
					if (A_0 != null)
					{
						num = 9;
						continue;
					}
					break;
					IL_011D:
					pdfSubSuperScript4 = pdfSubSuperScript;
					num = 10;
					continue;
					IL_013E:
					spr\u25C9 spr_u25C = this.ᜂ();
					spr\u2017 spr_u = spr_u25C.ᜀ(A_0);
					this.ᜈ = A_0;
					this.\u1713 = A_1;
					float num2 = A_0.Metrics.ᜃ(A_1);
					this.ᜁ.ᜀ(A_0, spr_u, num2);
					num = 13;
					continue;
					IL_0195:
					pdfSubSuperScript3 = pdfSubSuperScript2;
					num = 8;
				}
				return;
			}
			}
		}

		// Token: 0x06007170 RID: 29040 RVA: 0x005BE334 File Offset: 0x005BD334
		private void ᜀ(PdfColorSpaces A_0)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0042:
				if (A_0 == null)
				{
					return;
				}
				if (true)
				{
				}
				num = 1;
				break;
			case 1:
				goto IL_0020;
			default:
				goto IL_0020;
			}
			for (;;)
			{
				IL_0030:
				switch (num)
				{
				case 1:
				{
					spr\u25C9 spr_u25C = this.ᜂ();
					spr\u2017 spr_u = spr_u25C.ᜀ(A_0);
					this.ᜁ.ᜀ(A_0, spr_u);
					num = 2;
					continue;
				}
				case 2:
					goto IL_0080;
				}
				break;
			}
			goto IL_0042;
			IL_0080:
			return;
			IL_0020:
			if (false)
			{
			}
			num = 0;
			goto IL_0030;
		}

		// Token: 0x06007171 RID: 29041 RVA: 0x005BE3C4 File Offset: 0x005BD3C4
		private void ᜀ(PdfBrush A_0, bool A_1)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 62;
				PdfBrush pdfBrush;
				for (;;)
				{
					PdfSolidBrush pdfSolidBrush;
					PdfGradientBrush pdfGradientBrush;
					spr᱄ spr᱄2;
					switch (num2)
					{
					case 0:
						if (pdfSolidBrush.Colorspaces is PdfICCColor)
						{
							num2 = 14;
							continue;
						}
						num2 = 45;
						continue;
					case 1:
					{
						bool flag = true;
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 3;
						continue;
					}
					case 2:
						return;
					case 3:
						goto IL_079D;
					case 4:
						num2 = 52;
						continue;
					case 5:
						goto IL_079D;
					case 6:
					{
						if (pdfSolidBrush.Colorspaces != null)
						{
							num2 = 16;
							continue;
						}
						bool flag2 = pdfBrush.MonitorChanges(this.ᜇ, this.ᜁ, this.ᜂ, A_1, this.ColorSpace);
						num2 = 44;
						continue;
					}
					case 7:
					{
						bool flag3;
						if (flag3)
						{
							num2 = 11;
							continue;
						}
						num2 = 57;
						continue;
					}
					case 8:
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 41;
						continue;
					case 9:
						if (pdfSolidBrush.Colorspaces is PdfCalGrayColor)
						{
							num2 = 25;
							continue;
						}
						num2 = 0;
						continue;
					case 10:
						goto IL_02CC;
					case 11:
					{
						bool flag4 = pdfBrush.MonitorChanges(this.ᜇ, this.ᜁ, this.ᜂ, A_1, this.ColorSpace, true, true);
						num2 = 10;
						continue;
					}
					case 12:
						goto IL_079D;
					case 13:
					{
						spr᱄ spr᱄;
						if (spr᱄ != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_06C3;
					}
					case 14:
					{
						bool flag3 = true;
						PdfICCColor pdfICCColor = pdfSolidBrush.Colorspaces as PdfICCColor;
						num2 = 47;
						continue;
					}
					case 15:
					{
						PdfICCColor pdfICCColor;
						PdfDeviceColorSpace pdfDeviceColorSpace = pdfICCColor.ColorSpaces.AlternateColorSpace as PdfDeviceColorSpace;
						string text = pdfDeviceColorSpace.DeviceColorSpaceType.ToString();
						num2 = 35;
						continue;
					}
					case 16:
						num2 = 55;
						continue;
					case 17:
						goto IL_01F2;
					case 18:
						if (pdfGradientBrush != null)
						{
							num2 = 38;
							continue;
						}
						goto IL_01F2;
					case 19:
						if (pdfSolidBrush.Colorspaces is PdfKnownColor)
						{
							num2 = 1;
							continue;
						}
						goto IL_079D;
					case 20:
					{
						if (pdfSolidBrush != null)
						{
							num2 = 31;
							continue;
						}
						bool flag5 = pdfBrush.MonitorChanges(this.ᜇ, this.ᜁ, this.ᜂ, A_1, this.ColorSpace);
						num2 = 49;
						continue;
					}
					case 21:
						if (true)
						{
						}
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 5;
						continue;
					case 22:
						goto IL_02CC;
					case 23:
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 40;
						continue;
					case 24:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012E;
						default:
						{
							if (false)
							{
							}
							spr᱄ spr᱄;
							spr᱄.ᜀ(spr᱄2);
							spr᱄2 = spr᱄;
							num2 = 36;
							continue;
						}
						}
						break;
					case 25:
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 53;
						continue;
					case 26:
					{
						bool flag3 = false;
						bool flag = false;
						pdfBrush = A_0.Clone();
						pdfGradientBrush = pdfBrush as PdfGradientBrush;
						num2 = 18;
						continue;
					}
					case 27:
						goto IL_0278;
					case 28:
					{
						bool flag4 = pdfBrush.MonitorChanges(this.ᜇ, this.ᜁ, this.ᜂ, A_1, this.ColorSpace, true, true, true);
						num2 = 22;
						continue;
					}
					case 29:
						this.ᜇ = pdfBrush;
						num2 = 2;
						continue;
					case 30:
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 32;
						continue;
					case 31:
						num2 = 6;
						continue;
					case 32:
						goto IL_079D;
					case 33:
						goto IL_079D;
					case 34:
					{
						string text;
						if (text == PdfNamedAction.b("펏\udf91춓\udd95", num))
						{
							num2 = 54;
							continue;
						}
						goto IL_079D;
					}
					case 35:
					{
						string text;
						if (text == PdfNamedAction.b("슏햑횓", num))
						{
							num2 = 23;
							continue;
						}
						num2 = 58;
						continue;
					}
					case 36:
						goto IL_06C3;
					case 37:
						goto IL_079D;
					case 38:
					{
						spr᱄ spr᱄ = pdfGradientBrush.Matrix;
						spr᱄2 = this.Matrix.ᜀ();
						num2 = 13;
						continue;
					}
					case 39:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfDeviceColorSpace)
						{
							num2 = 15;
							continue;
						}
						goto IL_079D;
					}
					case 40:
						goto IL_079D;
					case 41:
						goto IL_079D;
					case 42:
					{
						bool flag4;
						if (flag4)
						{
							num2 = 50;
							continue;
						}
						return;
					}
					case 43:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfCalRGBColorSpace)
						{
							num2 = 30;
							continue;
						}
						num2 = 46;
						continue;
					}
					case 44:
					{
						bool flag2;
						if (flag2)
						{
							num2 = 27;
							continue;
						}
						return;
					}
					case 45:
						if (pdfSolidBrush.Colorspaces is PdfSeparationColor)
						{
							num2 = 61;
							continue;
						}
						num2 = 19;
						continue;
					case 46:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfLabColorSpace)
						{
							num2 = 60;
							continue;
						}
						num2 = 39;
						continue;
					}
					case 47:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace != null)
						{
							num2 = 4;
							continue;
						}
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 37;
						continue;
					}
					case 48:
						goto IL_02CC;
					case 49:
					{
						bool flag5;
						if (flag5)
						{
							num2 = 29;
							continue;
						}
						return;
					}
					case 50:
						goto IL_02EB;
					case 51:
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 56;
						continue;
					case 52:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfCalGrayColorSpace)
						{
							num2 = 51;
							continue;
						}
						num2 = 43;
						continue;
					}
					case 53:
						goto IL_079D;
					case 54:
						this.ColorSpace = PdfColorSpace.CMYK;
						num2 = 33;
						continue;
					case 55:
						if (pdfSolidBrush.Colorspaces is PdfCalRGBColor)
						{
							num2 = 8;
							continue;
						}
						num2 = 9;
						continue;
					case 56:
						goto IL_079D;
					case 57:
					{
						bool flag;
						if (flag)
						{
							num2 = 28;
							continue;
						}
						bool flag4 = pdfBrush.MonitorChanges(this.ᜇ, this.ᜁ, this.ᜂ, A_1, this.ColorSpace, true);
						num2 = 48;
						continue;
					}
					case 58:
					{
						string text;
						if (text == PdfNamedAction.b("힏\ue091\uf593\uef95쮗蓮ﶛ\uf29d얟", num))
						{
							num2 = 21;
							continue;
						}
						num2 = 34;
						continue;
					}
					case 59:
						goto IL_079D;
					case 60:
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 12;
						continue;
					case 61:
					{
						bool flag3 = true;
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 59;
						continue;
					}
					}
					goto IL_0128;
					IL_012E:
					num2 = 26;
					continue;
					IL_0128:
					if (A_0 != null)
					{
						goto IL_012E;
					}
					return;
					IL_01F2:
					pdfSolidBrush = A_0 as PdfSolidBrush;
					num2 = 20;
					continue;
					IL_02CC:
					num2 = 42;
					continue;
					IL_06C3:
					pdfGradientBrush.Matrix = spr᱄2;
					num2 = 17;
					continue;
					IL_079D:
					num2 = 7;
				}
				IL_0278:
				this.ᜇ = pdfBrush;
				return;
				IL_02EB:
				this.ᜇ = pdfBrush;
				return;
			}
			}
		}

		// Token: 0x06007172 RID: 29042 RVA: 0x005BEBA8 File Offset: 0x005BDBA8
		private void ᜂ()
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (true)
					{
					}
					this.ᜁ.ᜃ(PdfNamedAction.b("㩽\ue57f\uf481\ued83\ue585\ued87\ud889쮋첍", num), true);
					this.ᜁ.ᜃ(PdfNamedAction.b("㩽\ue57f\uf481\ued83\ue585\ued87\ud889쮋첍", num), false);
					this.ᜊ = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 2:
					return;
				}
				if (this.ᜊ)
				{
					break;
				}
				num2 = 1;
			}
		}

		// Token: 0x06007173 RID: 29043 RVA: 0x005BEC68 File Offset: 0x005BDC68
		private void ᜀ(PdfColorSpace A_0)
		{
			int num = 4;
			for (;;)
			{
				this.ᜂ();
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 2;
						continue;
					case 1:
						goto IL_00A1;
					case 2:
						if (this.ᜉ != PdfColorSpace.GrayScale)
						{
							num2 = 3;
							continue;
						}
						this.ᜁ.ᜃ(PdfNamedAction.b("욁\ue183\uf085\ue187\ue989\ue98b즍\ue28f\uf391\ued93", num), true);
						this.ᜁ.ᜃ(PdfNamedAction.b("욁\ue183\uf085\ue187\ue989\ue98b즍\ue28f\uf391\ued93", num), false);
						this.ᜊ = true;
						num2 = 1;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0144;
						}
						break;
					case 4:
						if (!this.ᜊ)
						{
							num2 = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
			IL_00A1:
			return;
			IL_0144:
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜁ.ᜃ(PdfNamedAction.b("욁\ue183\uf085\ue187\ue989\ue98b", num) + this.ᜉ.ToString(), true);
			this.ᜁ.ᜃ(PdfNamedAction.b("욁\ue183\uf085\ue187\ue989\ue98b", num) + this.ᜉ.ToString(), false);
			this.ᜊ = true;
		}

		// Token: 0x06007174 RID: 29044 RVA: 0x005BEDCC File Offset: 0x005BDDCC
		private void ᜀ(PdfPen A_0, bool A_1)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 42;
				for (;;)
				{
					bool flag;
					bool flag3;
					switch (num2)
					{
					case 0:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfLabColorSpace)
						{
							num2 = 27;
							continue;
						}
						num2 = 41;
						continue;
					}
					case 1:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfCalGrayColorSpace)
						{
							num2 = 47;
							continue;
						}
						num2 = 16;
						continue;
					}
					case 2:
						num2 = 28;
						continue;
					case 3:
						if (A_0.Colorspaces is PdfICCColor)
						{
							num2 = 31;
							continue;
						}
						num2 = 17;
						continue;
					case 4:
					{
						string text;
						if (text == PdfNamedAction.b("캌슎좐\ud892", num))
						{
							num2 = 32;
							continue;
						}
						goto IL_068C;
					}
					case 5:
						num2 = 44;
						continue;
					case 6:
					{
						if (flag)
						{
							num2 = 49;
							continue;
						}
						bool flag2 = A_0.ᜀ(this.ᜆ, this.ᜁ, this.ᜂ, A_1, this.ColorSpace, this.Matrix.ᜀ(), true);
						num2 = 43;
						continue;
					}
					case 7:
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 24;
						continue;
					case 8:
						if (true)
						{
						}
						goto IL_068C;
					case 9:
					{
						bool flag2;
						if (flag2)
						{
							num2 = 25;
							continue;
						}
						return;
					}
					case 10:
						num2 = 1;
						continue;
					case 11:
						if (A_0.Colorspaces is PdfCalGrayColor)
						{
							num2 = 45;
							continue;
						}
						num2 = 3;
						continue;
					case 12:
						goto IL_011A;
					case 13:
						goto IL_068C;
					case 14:
						flag3 = true;
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 8;
						continue;
					case 15:
						goto IL_068C;
					case 16:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfCalRGBColorSpace)
						{
							num2 = 51;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 17:
						if (A_0.Colorspaces is PdfSeparationColor)
						{
							num2 = 14;
							continue;
						}
						num2 = 33;
						continue;
					case 18:
					{
						PdfICCColor pdfICCColor;
						PdfDeviceColorSpace pdfDeviceColorSpace = pdfICCColor.ColorSpaces.AlternateColorSpace as PdfDeviceColorSpace;
						string text = pdfDeviceColorSpace.DeviceColorSpaceType.ToString();
						num2 = 26;
						continue;
					}
					case 19:
					{
						string text;
						if (text == PdfNamedAction.b("쪌ﶎ\uf090\uea92요\uf496\uf898\uf79a\uf89c", num))
						{
							num2 = 39;
							continue;
						}
						num2 = 4;
						continue;
					}
					case 20:
						return;
					case 21:
						goto IL_0656;
					case 22:
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 13;
						continue;
					case 23:
						if (A_0.Colorspaces != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_068C;
					case 24:
						goto IL_068C;
					case 25:
						this.ᜆ = A_0.Clone();
						num2 = 20;
						continue;
					case 26:
					{
						string text;
						if (text == PdfNamedAction.b("\udf8c좎펐", num))
						{
							num2 = 7;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011A;
						default:
							if (false)
							{
							}
							num2 = 19;
							continue;
						}
						break;
					}
					case 27:
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 35;
						continue;
					case 28:
						if (A_0.Colorspaces is PdfCalRGBColor)
						{
							num2 = 22;
							continue;
						}
						num2 = 11;
						continue;
					case 29:
						goto IL_0656;
					case 30:
						goto IL_068C;
					case 31:
					{
						flag3 = true;
						PdfICCColor pdfICCColor = A_0.Colorspaces as PdfICCColor;
						num2 = 48;
						continue;
					}
					case 32:
						this.ColorSpace = PdfColorSpace.CMYK;
						num2 = 15;
						continue;
					case 33:
						if (A_0.Colorspaces is PdfKnownColor)
						{
							num2 = 50;
							continue;
						}
						goto IL_068C;
					case 34:
						goto IL_068C;
					case 35:
						goto IL_068C;
					case 36:
						if (!flag3)
						{
							num2 = 5;
							continue;
						}
						goto IL_02C4;
					case 37:
						goto IL_068C;
					case 38:
					{
						bool flag2 = A_0.ᜀ(this.ᜆ, this.ᜁ, this.ᜂ, A_1, this.ColorSpace, this.Matrix.ᜀ());
						num2 = 29;
						continue;
					}
					case 39:
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 40;
						continue;
					case 40:
						goto IL_068C;
					case 41:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfDeviceColorSpace)
						{
							num2 = 18;
							continue;
						}
						goto IL_068C;
					}
					case 43:
						goto IL_0656;
					case 44:
						if (!flag)
						{
							num2 = 38;
							continue;
						}
						goto IL_02C4;
					case 45:
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 52;
						continue;
					case 46:
						goto IL_068C;
					case 47:
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 34;
						continue;
					case 48:
					{
						PdfICCColor pdfICCColor;
						if (pdfICCColor.ColorSpaces.AlternateColorSpace != null)
						{
							num2 = 10;
							continue;
						}
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 30;
						continue;
					}
					case 49:
					{
						bool flag2 = A_0.ᜀ(this.ᜆ, this.ᜁ, this.ᜂ, A_1, this.ColorSpace, this.Matrix.ᜀ(), true);
						num2 = 21;
						continue;
					}
					case 50:
						flag = true;
						this.ColorSpace = PdfColorSpace.GrayScale;
						num2 = 46;
						continue;
					case 51:
						this.ColorSpace = PdfColorSpace.RGB;
						num2 = 37;
						continue;
					case 52:
						goto IL_068C;
					case 53:
						num2 = 23;
						continue;
					case 54:
						if (A_0 != null)
						{
							num2 = 53;
							continue;
						}
						goto IL_068C;
					}
					if (A_0 != null)
					{
						num2 = 12;
						continue;
					}
					break;
					IL_011A:
					flag3 = false;
					flag = false;
					num2 = 54;
					continue;
					IL_02C4:
					num2 = 6;
					continue;
					IL_0656:
					num2 = 9;
					continue;
					IL_068C:
					num2 = 36;
				}
				return;
			}
			}
		}

		// Token: 0x06007175 RID: 29045 RVA: 0x005BF488 File Offset: 0x005BE488
		private void ᜀ(PdfPen A_0, float A_1, float A_2, float A_3, float A_4)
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
		}

		// Token: 0x06007176 RID: 29046 RVA: 0x005BF4C4 File Offset: 0x005BE4C4
		private void ᜀ(PdfPen A_0, PdfBrush A_1, bool A_2)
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
			this.ᜀ(A_0, A_1, PdfFillMode.Winding, A_2);
		}

		// Token: 0x06007177 RID: 29047 RVA: 0x005BF50C File Offset: 0x005BE50C
		private void ᜀ(PdfPen A_0, PdfBrush A_1, PdfFillMode A_2, bool A_3)
		{
			int num = 14;
			bool flag3;
			for (;;)
			{
				bool flag = A_0 != null;
				bool flag2 = A_1 != null;
				flag3 = A_2 == PdfFillMode.Alternate;
				int num2 = 13;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (flag)
						{
							num2 = 2;
							continue;
						}
						num2 = 12;
						continue;
					case 1:
						num2 = 6;
						continue;
					case 2:
						num2 = 4;
						continue;
					case 3:
						num2 = 7;
						continue;
					case 4:
						if (A_3)
						{
							num2 = 8;
							continue;
						}
						goto IL_0089;
					case 5:
						num2 = 16;
						continue;
					case 6:
						if (flag2)
						{
							num2 = 5;
							continue;
						}
						goto IL_0184;
					case 7:
						if (!flag2)
						{
							num2 = 14;
							continue;
						}
						goto IL_01DB;
					case 8:
						goto IL_00AF;
					case 9:
						if (A_3)
						{
							num2 = 11;
							continue;
						}
						goto IL_0114;
					case 10:
						goto IL_00FE;
					case 11:
						goto IL_00E2;
					case 12:
						if (flag2)
						{
							num2 = 17;
							continue;
						}
						goto IL_01FC;
					case 13:
						if (flag)
						{
							num2 = 1;
							continue;
						}
						goto IL_0184;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EF;
						default:
							goto IL_0137;
						}
						break;
					case 15:
						if (!flag)
						{
							num2 = 3;
							continue;
						}
						goto IL_01DB;
					case 16:
						goto IL_00EF;
					case 17:
						num2 = 9;
						continue;
					}
					break;
					IL_00EF:
					if (A_3)
					{
						num2 = 10;
						continue;
					}
					goto IL_0149;
					IL_0184:
					num2 = 15;
					continue;
					IL_01DB:
					num2 = 0;
				}
			}
			IL_0089:
			this.StreamWriter.ᜄ();
			return;
			IL_00AF:
			this.StreamWriter.ᜀ();
			return;
			IL_00E2:
			this.StreamWriter.ᜀ(flag3);
			return;
			IL_00FE:
			if (true)
			{
			}
			this.StreamWriter.ᜂ(flag3);
			return;
			IL_0114:
			this.StreamWriter.ᜃ(flag3);
			return;
			IL_0137:
			if (false)
			{
			}
			this.StreamWriter.ᜋ();
			return;
			IL_0149:
			this.StreamWriter.ᜄ(flag3);
			return;
			IL_01FC:
			throw new PdfException(PdfNamedAction.b("얋\ue08d\ue48f\uf791\ue693\uf895聯\uf699벛\udd9d\uec9f\uf0a1蒣쎥\udaa7\ud8a9쎫\udcad麯", num));
		}

		// Token: 0x06007178 RID: 29048 RVA: 0x005BF728 File Offset: 0x005BE728
		internal static List<float[]> ᜁ(float A_0, float A_1, float A_2, float A_3, float A_4, float A_5)
		{
			switch (0)
			{
			default:
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_02D9:
					num = 13;
					break;
				default:
					if (false)
					{
					}
					num = 17;
					break;
				}
				List<float[]> list;
				int num4;
				float num6;
				for (;;)
				{
					if (true)
					{
					}
					int num3;
					float num12;
					float num13;
					float num14;
					float num15;
					float num16;
					switch (num)
					{
					case 0:
					{
						float num2 = A_1;
						A_1 = A_3;
						A_3 = num2;
						num = 16;
						continue;
					}
					case 1:
						return list;
					case 2:
					{
						if (num3 >= num4)
						{
							num = 1;
							continue;
						}
						float num5 = (float)((double)(A_4 + (float)num3 * num6) * 3.141592653589793 / 180.0);
						float num7 = (float)((double)(A_4 + (float)(num3 + 1) * num6) * 3.141592653589793 / 180.0);
						float num8 = (float)Math.Cos((double)num5);
						float num9 = (float)Math.Cos((double)num7);
						float num10 = (float)Math.Sin((double)num5);
						float num11 = (float)Math.Sin((double)num7);
						num = 14;
						continue;
					}
					case 3:
					{
						float num8;
						float num9;
						float num10;
						float num11;
						list.Add(new float[]
						{
							num12 + num13 * num8,
							num14 - num15 * num10,
							num12 + num13 * (num8 - num16 * num10),
							num14 - num15 * (num10 + num16 * num8),
							num12 + num13 * (num9 + num16 * num11),
							num14 - num15 * (num11 - num16 * num9),
							num12 + num13 * num9,
							num14 - num15 * num11
						});
						num = 8;
						continue;
					}
					case 4:
						if (A_3 > A_1)
						{
							num = 0;
							continue;
						}
						goto IL_03D3;
					case 5:
						goto IL_01F8;
					case 6:
						goto IL_02AF;
					case 7:
						goto IL_013B;
					case 8:
						goto IL_01E1;
					case 9:
						if (Math.Abs(A_5) <= 90f)
						{
							num = 15;
							continue;
						}
						num4 = (int)Math.Ceiling((double)(Math.Abs(A_5) / 90f));
						num6 = A_5 / (float)num4;
						num = 7;
						continue;
					case 10:
						goto IL_01E1;
					case 11:
					{
						float num17 = A_0;
						A_0 = A_2;
						A_2 = num17;
						num = 5;
						continue;
					}
					case 12:
						goto IL_02AF;
					case 13:
						goto IL_013B;
					case 14:
					{
						if (num6 > 0f)
						{
							num = 3;
							continue;
						}
						float num8;
						float num9;
						float num10;
						float num11;
						list.Add(new float[]
						{
							num12 + num13 * num8,
							num14 - num15 * num10,
							num12 + num13 * (num8 + num16 * num10),
							num14 - num15 * (num10 - num16 * num8),
							num12 + num13 * (num9 - num16 * num11),
							num14 - num15 * (num11 + num16 * num9),
							num12 + num13 * num9,
							num14 - num15 * num11
						});
						num = 10;
						continue;
					}
					case 15:
						goto IL_03F9;
					case 16:
						goto IL_03D3;
					}
					if (A_0 > A_2)
					{
						num = 11;
						continue;
					}
					goto IL_01F8;
					IL_013B:
					num12 = (A_0 + A_2) / 2f;
					num14 = (A_1 + A_3) / 2f;
					num13 = (A_2 - A_0) / 2f;
					num15 = (A_3 - A_1) / 2f;
					float num18 = (float)((double)num6 * 3.141592653589793 / 360.0);
					num16 = (float)Math.Abs(1.3333333333333333 * (1.0 - Math.Cos((double)num18)) / Math.Sin((double)num18));
					list = new List<float[]>();
					num3 = 0;
					num = 6;
					continue;
					IL_01E1:
					num3++;
					num = 12;
					continue;
					IL_01F8:
					num = 4;
					continue;
					IL_02AF:
					num = 2;
					continue;
					IL_03D3:
					num = 9;
				}
				return list;
				IL_03F9:
				num6 = A_5;
				num4 = 1;
				goto IL_02D9;
			}
			}
		}

		// Token: 0x06007179 RID: 29049 RVA: 0x005BFB38 File Offset: 0x005BEB38
		private void ᜀ(float A_0, float A_1, float A_2, float A_3, float A_4, float A_5)
		{
			for (;;)
			{
				List<float[]> list = PdfCanvas.ᜁ(A_0, A_1, A_2, A_3, A_4, A_5);
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_00D6;
					case 2:
						goto IL_00D6;
					case 3:
					{
						int num2;
						if (num2 >= list.Count)
						{
							goto IL_00ED;
						}
						float[] array = list[num2];
						this.ᜁ.ᜀ(array[2], array[3], array[4], array[5], array[6], array[7]);
						num2++;
						num = 1;
						continue;
					}
					case 4:
					{
						if (true)
						{
						}
						if (list.Count == 0)
						{
							num = 0;
							continue;
						}
						float[] array = list[0];
						this.ᜁ.ᜄ(array[0], array[1]);
						int num2 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00ED;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					}
					case 5:
						return;
					}
					break;
					IL_00D6:
					num = 3;
					continue;
					IL_00ED:
					num = 5;
				}
			}
		}

		// Token: 0x0600717A RID: 29050 RVA: 0x005BFC40 File Offset: 0x005BEC40
		private void ᜀ(PdfPath A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			PointF[] pathPoints = A_0.PathPoints;
			byte[] pathTypes = A_0.PathTypes;
			this.ᜀ(pathPoints, pathTypes);
		}

		// Token: 0x0600717B RID: 29051 RVA: 0x005BFC94 File Offset: 0x005BEC94
		private void ᜀ(PointF[] A_0, byte[] A_1, ref int A_2, out PointF A_3, out PointF A_4)
		{
			int num = 12;
			for (;;)
			{
				A_2++;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0077;
					case 1:
						if ((A_1[A_2] & 15) == 3)
						{
							num2 = 2;
							continue;
						}
						goto IL_0046;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0077;
						}
						goto Block_3;
					case 3:
						if ((A_1[A_2] & 15) == 3)
						{
							num2 = 0;
							continue;
						}
						goto IL_00D9;
					}
					break;
					IL_0077:
					A_3 = A_0[A_2];
					A_2++;
					num2 = 1;
				}
			}
			IL_0046:
			throw new ArgumentException(PdfNamedAction.b("잉\ued8b\ue28d\uf68f\ufd91\ue693ﮕ\uf197\uf499ﮛ뺝킟쎡킣캥蚧", num));
			Block_3:
			if (false)
			{
			}
			if (true)
			{
			}
			A_4 = A_0[A_2];
			return;
			IL_00D9:
			throw new ArgumentException(PdfNamedAction.b("잉\ued8b\ue28d\uf68f\ufd91\ue693ﮕ\uf197\uf499ﮛ뺝킟쎡킣캥蚧", num));
		}

		// Token: 0x0600717C RID: 29052 RVA: 0x005BFD90 File Offset: 0x005BED90
		private void ᜀ(PointF[] A_0, byte[] A_1)
		{
			int num = 19;
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					int num2 = 0;
					int num3 = A_0.Length;
					int num4 = 2;
					for (;;)
					{
						byte b;
						switch (num4)
						{
						case 0:
							goto IL_0199;
						case 1:
							goto IL_0135;
						case 2:
							goto IL_00AA;
						case 3:
							goto IL_00AA;
						case 4:
							num4 = 6;
							continue;
						case 5:
							goto IL_0135;
						case 6:
							goto IL_00A8;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0199;
							default:
								goto IL_00DF;
							}
							break;
						case 8:
						{
							if (num2 >= num3)
							{
								num4 = 7;
								continue;
							}
							b = A_1[num2];
							PointF pointF = A_0[num2];
							PathPointType pathPointType = (PathPointType)(b & 15);
							num4 = 9;
							continue;
						}
						case 9:
						{
							PathPointType pathPointType;
							switch (pathPointType)
							{
							case PathPointType.Start:
							{
								PointF pointF;
								this.ᜁ.ᜄ(pointF);
								num4 = 0;
								continue;
							}
							case PathPointType.Line:
							{
								PointF pointF;
								this.ᜁ.ᜁ(pointF);
								num4 = 5;
								continue;
							}
							case (PathPointType)2:
								goto IL_006E;
							case PathPointType.Bezier:
							{
								PointF pointF2;
								PointF pointF3;
								this.ᜀ(A_0, A_1, ref num2, out pointF2, out pointF3);
								PointF pointF;
								this.ᜁ.ᜀ(pointF, pointF2, pointF3);
								num4 = 1;
								continue;
							}
							default:
								num4 = 4;
								continue;
							}
							break;
						}
						}
						break;
						IL_00AA:
						num4 = 8;
						continue;
						IL_0135:
						b = A_1[num2];
						this.ᜀ(b);
						num2++;
						num4 = 3;
						continue;
						IL_0199:
						goto IL_0135;
					}
				}
				IL_006E:
				throw new ArithmeticException(PdfNamedAction.b("\ud890ﶒ\uf694\uf896\ueb98\ue99a\uf89cﲞ햠莢햤욦\udda8쎪趬즮\udeb0솲\ud8b4횶춸튺튼톾\uefc0", num));
				IL_00A8:
				goto IL_006E;
				IL_00DF:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x0600717D RID: 29053 RVA: 0x005BFF38 File Offset: 0x005BEF38
		private void ᜀ(byte A_0)
		{
			for (;;)
			{
				IL_0000:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ.ᜈ();
						num = 1;
						continue;
					case 1:
						goto IL_006D;
					}
					if ((A_0 & 128) != 128)
					{
						goto IL_006F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 0;
						break;
					}
				}
			}
			IL_006D:
			IL_006F:
			if (true)
			{
			}
		}

		// Token: 0x0600717E RID: 29054 RVA: 0x005BFFBC File Offset: 0x005BEFBC
		private TextRenderingMode ᜀ(PdfPen A_0, PdfBrush A_1, PdfStringFormat A_2)
		{
			TextRenderingMode textRenderingMode;
			for (;;)
			{
				textRenderingMode = TextRenderingMode.None;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						num = 2;
						continue;
					case 1:
						textRenderingMode |= TextRenderingMode.ClipFlag;
						num = 14;
						continue;
					case 2:
						if (A_1 != null)
						{
							num = 8;
							continue;
						}
						goto IL_0142;
					case 3:
						if (A_0 != null)
						{
							num = 0;
							continue;
						}
						goto IL_0142;
					case 4:
						textRenderingMode = TextRenderingMode.Fill;
						num = 12;
						continue;
					case 5:
						textRenderingMode = TextRenderingMode.Stroke;
						num = 10;
						continue;
					case 6:
						if (A_2.ClipPath)
						{
							num = 1;
							continue;
						}
						return textRenderingMode;
					case 7:
						if (A_2 != null)
						{
							num = 13;
							continue;
						}
						return textRenderingMode;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return textRenderingMode;
						default:
							if (false)
							{
							}
							textRenderingMode = TextRenderingMode.FillStroke;
							num = 9;
							continue;
						}
						break;
					case 9:
						goto IL_0062;
					case 10:
						goto IL_0062;
					case 11:
						if (A_1 != null)
						{
							num = 4;
							continue;
						}
						goto IL_0062;
					case 12:
						goto IL_0062;
					case 13:
						num = 6;
						continue;
					case 14:
						return textRenderingMode;
					case 15:
						if (A_0 != null)
						{
							num = 5;
							continue;
						}
						num = 11;
						continue;
					}
					break;
					IL_0062:
					num = 7;
					continue;
					IL_0142:
					num = 15;
				}
			}
			return textRenderingMode;
		}

		// Token: 0x0600717F RID: 29055 RVA: 0x005C012C File Offset: 0x005BF12C
		internal void ᜂ(float A_0, float A_1, float A_2, float A_3, float A_4, float A_5)
		{
			int num = 9;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			RectangleF rectangleF = new RectangleF(A_2, A_3, this.Size.Width - A_2 - A_4, this.Size.Height - A_3 - A_5);
			this.ᜄ = rectangleF;
			this.ᜁ.ᜂ(PdfNamedAction.b("쒆\ue588\ue28aﶌ꾎ﲐ\uf292\ue794\uf096\uf098\uf59a\uee9c놞", num));
			this.ᜁ.ᜀ(rectangleF);
			this.ᜁ.ᜈ();
			this.ᜁ.ᜁ(false);
			this.ᜁ.ᜂ(PdfNamedAction.b("펆ﮈ\uea8a\ue38cﲎ\ufd90\uf292\ue194\uf296릘\uf89a\uf29c늞캠톢솤캦잨쪪\ud9ac쪮醰삲체쒶춸\udeba킼醾", num));
			this.TranslateTransform(A_0, A_1);
		}

		// Token: 0x06007180 RID: 29056 RVA: 0x005C0208 File Offset: 0x005BF208
		internal void ᜁ(RectangleF A_0)
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜄ = A_0;
			this.ᜁ.ᜂ(PdfNamedAction.b("썿\uee81\ued83\uf685ꢇ\ue789\ued8bﲍ\uf78fﮑ望\ue595뚗", num));
			this.ᜁ.ᜀ(A_0);
			this.ᜁ.ᜈ();
			this.ᜁ.ᜁ(false);
			this.ᜁ.ᜂ(PdfNamedAction.b("푿\uf081\ue583\ue885ﮇ\ue689\ued8b揄\uf58f늑\uf793秊떗\uf599\uee9b瞧즟첡얣튥춧誩\udfab\ud7ad쎯욱톳\udbb5隷", num));
			this.TranslateTransform(A_0.X, A_0.Y);
		}

		// Token: 0x06007181 RID: 29057 RVA: 0x005C02BC File Offset: 0x005BF2BC
		internal void ᜆ()
		{
			int num = 4;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜁ.ᜂ(PdfNamedAction.b("솁\uec83\ue785\ue687\ued89\ue98b꺍\uf38f\ufd91릓秊\uea97ﺙ\uf59b\uf09d솟횡솣蚥\udba7펩\udfab\udaad햯\udfb1钳습ힷ骹킻\udbbdꚿ뛁\uebc3닅Ꟈ뫉\ue2cb", num));
			this.TranslateTransform(0f, PdfCanvas.ᜀ(this.Size.Height));
		}

		// Token: 0x06007182 RID: 29058 RVA: 0x005C0338 File Offset: 0x005BF338
		internal void ᜀ(PdfPageBase A_0)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A2:
					num2 = 6;
					break;
				default:
					if (false)
					{
					}
					goto IL_0064;
				}
				bool flag;
				for (;;)
				{
					IL_0035:
					switch (num2)
					{
					case 0:
						goto IL_00AE;
					case 1:
					{
						spr\u2077 spr_u = A_0.Dictionary.ᜈ(PdfNamedAction.b("솁\uf683\ue985\uf887좉\ue38b\uf68d", num)) as spr\u2077;
						spr\u2077 spr_u2 = A_0.Dictionary.ᜈ(PdfNamedAction.b("쾁\ue183\ue285\ue187\ueb89캋\ue18d\ue88f", num)) as spr\u2077;
						num2 = 5;
						continue;
					}
					case 2:
						goto IL_00A2;
					case 3:
						flag = true;
						num2 = 0;
						continue;
					case 4:
						this.ᜁ.ᜂ(PdfNamedAction.b("솁\uec83\ue785\ue687\ued89\ue98b꺍\uf38f\ufd91릓秊\uea97ﺙ\uf59b\uf09d솟횡솣蚥\udba7펩\udfab\udaad햯\udfb1钳습ힷ骹킻\udbbdꚿ뛁\uebc3닅Ꟈ뫉\ue2cb", num));
						this.TranslateTransform(0f, PdfCanvas.ᜀ(this.Size.Height));
						num2 = 8;
						continue;
					case 5:
					{
						spr\u2077 spr_u;
						spr\u2077 spr_u2;
						if (spr_u.ᜃ() == spr_u2.ᜃ())
						{
							num2 = 3;
							continue;
						}
						goto IL_00AE;
					}
					case 6:
						if (A_0.Dictionary.ᜆ(PdfNamedAction.b("쾁\ue183\ue285\ue187\ueb89캋\ue18d\ue88f", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_00AE;
					case 7:
						if (A_0.Dictionary.ᜆ(PdfNamedAction.b("솁\uf683\ue985\uf887좉\ue38b\uf68d", num)))
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						goto IL_00AE;
					case 8:
						return;
					case 9:
						if (flag)
						{
							num2 = 4;
							continue;
						}
						return;
					}
					goto IL_0064;
					IL_00AE:
					num2 = 9;
				}
				return;
				IL_0064:
				A_0.Dictionary;
				flag = false;
				num2 = 7;
				goto IL_0035;
			}
			}
		}

		// Token: 0x06007183 RID: 29059 RVA: 0x005C0510 File Offset: 0x005BF510
		private void ᜁ()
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
			spr᱄ spr᱄ = new spr᱄();
			spr᱄.ᜀ(0f, this.Size.Height);
			spr᱄.ᜂ(1f, -1f);
			this.ᜁ.ᜁ(spr᱄);
		}

		// Token: 0x06007184 RID: 29060 RVA: 0x005C0588 File Offset: 0x005BF588
		private void ᜀ()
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
			spr᱄ spr᱄ = new spr᱄();
			spr᱄.ᜀ(this.Size.Width, 0f);
			spr᱄.ᜂ(-1f, 1f);
			this.ᜁ.ᜁ(spr᱄);
		}

		// Token: 0x06007185 RID: 29061 RVA: 0x005C0600 File Offset: 0x005BF600
		private spr᱄ ᜂ(float A_0, float A_1, spr᱄ A_2)
		{
			for (;;)
			{
				IL_0000:
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						A_2 = new spr᱄();
						num = 2;
						continue;
					case 2:
						goto IL_0066;
					}
					if (true)
					{
					}
					if (A_2 != null)
					{
						goto IL_0068;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 0;
						break;
					}
				}
			}
			IL_0066:
			IL_0068:
			A_2.ᜀ(A_0, PdfCanvas.ᜀ(A_1));
			return A_2;
		}

		// Token: 0x06007186 RID: 29062 RVA: 0x005C0684 File Offset: 0x005BF684
		private spr᱄ ᜁ(float A_0, float A_1, spr᱄ A_2)
		{
			for (;;)
			{
				IL_0000:
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0066;
					case 2:
						if (true)
						{
						}
						A_2 = new spr᱄();
						num = 1;
						continue;
					}
					if (A_2 != null)
					{
						goto IL_0068;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 2;
						break;
					}
				}
			}
			IL_0066:
			IL_0068:
			A_2.ᜂ(A_0, A_1);
			return A_2;
		}

		// Token: 0x06007187 RID: 29063 RVA: 0x005C0704 File Offset: 0x005BF704
		private spr᱄ ᜀ(float A_0, spr᱄ A_1)
		{
			for (;;)
			{
				IL_0000:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						A_1 = new spr᱄();
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						goto IL_0066;
					}
					if (A_1 != null)
					{
						goto IL_0068;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 0;
						break;
					}
				}
			}
			IL_0066:
			IL_0068:
			A_1.ᜂ(PdfCanvas.ᜀ(A_0));
			return A_1;
		}

		// Token: 0x06007188 RID: 29064 RVA: 0x005C0788 File Offset: 0x005BF788
		private spr᱄ ᜀ(float A_0, PointF A_1, spr᱄ A_2)
		{
			for (;;)
			{
				IL_0000:
				int num = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 1:
						goto IL_0066;
					case 2:
						A_2 = new spr᱄();
						num = 1;
						continue;
					}
					if (A_2 != null)
					{
						goto IL_0068;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 2;
						break;
					}
				}
			}
			IL_0066:
			IL_0068:
			A_2.ᜀ(PdfCanvas.ᜀ(A_0), A_1);
			return A_2;
		}

		// Token: 0x06007189 RID: 29065 RVA: 0x005C080C File Offset: 0x005BF80C
		private spr᱄ ᜀ(float A_0, float A_1, spr᱄ A_2)
		{
			for (;;)
			{
				IL_0000:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						A_2 = new spr᱄();
						num = 1;
						continue;
					case 1:
						goto IL_005E;
					}
					if (A_2 != null)
					{
						goto IL_0060;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 0;
						break;
					}
				}
			}
			IL_005E:
			IL_0060:
			if (true)
			{
			}
			A_2.ᜃ(PdfCanvas.ᜀ(A_0), PdfCanvas.ᜀ(A_1));
			return A_2;
		}

		// Token: 0x0600718A RID: 29066 RVA: 0x005C0894 File Offset: 0x005BF894
		private void ᜂ(LineInfo A_0, RectangleF A_1, PdfFontBase A_2, PdfStringFormat A_3)
		{
			int num = 4;
			while (A_2 == null)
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
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\ue481\ueb83\ue885ﲇ", num));
				}
			}
			this.ᜁ(A_0, A_1.Width, A_3);
			string text = A_0.Text;
			byte[] array = this.ᜃ(text);
			this.ᜁ.ᜂ(array, false);
		}

		// Token: 0x0600718B RID: 29067 RVA: 0x005C0920 File Offset: 0x005BF920
		private byte[] ᜃ(string A_0)
		{
			int num = 8;
			while (A_0 == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\uea85\ue187\ue489\ue98b", num));
				}
			}
			if (true)
			{
			}
			byte[] array = sprᡧ.ᜀ(A_0, false);
			return sprᡧ.ᜀ(array);
		}

		// Token: 0x0600718C RID: 29068 RVA: 0x005C0990 File Offset: 0x005BF990
		private void ᜁ(LineInfo A_0, RectangleF A_1, PdfFontBase A_2, PdfStringFormat A_3)
		{
			int num = 11;
			while (A_2 == null)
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
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\uef88\ue48a\ue38cﮎ", num));
				}
			}
			this.ᜁ(A_0, A_1.Width, A_3);
			string text = A_0.Text;
			sprᡧ sprᡧ = this.ᜂ(text);
			this.ᜁ.ᜃ(sprᡧ);
		}

		// Token: 0x0600718D RID: 29069 RVA: 0x005C0A1C File Offset: 0x005BFA1C
		private sprᡧ ᜂ(string A_0)
		{
			int num = 10;
			while (A_0 == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("ﲇ\ue589\ue78b\ueb8dﺏ", num));
				}
			}
			sprᡧ sprᡧ = new sprᡧ(A_0);
			sprᡧ.ᜀ(sprᡧ.ForceEncoding.ASCII);
			return sprᡧ;
		}

		// Token: 0x0600718E RID: 29070 RVA: 0x005C0A88 File Offset: 0x005BFA88
		private void ᜀ(LineInfo A_0, RectangleF A_1, PdfFontBase A_2, PdfStringFormat A_3)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 24;
				string text;
				PdfTrueTypeFont pdfTrueTypeFont;
				string[] array;
				string[] array2;
				float num3;
				for (;;)
				{
					bool flag;
					bool flag2;
					bool flag3;
					bool flag4;
					bool flag5;
					bool flag6;
					switch (num2)
					{
					case 0:
						if (A_3 != null)
						{
							num2 = 17;
							continue;
						}
						num2 = 1;
						continue;
					case 1:
						flag = false;
						goto IL_01AE;
					case 2:
						goto IL_0136;
					case 3:
						array = sprᳪ.ᜄ(text, pdfTrueTypeFont, flag2, flag3);
						num2 = 8;
						continue;
					case 4:
						flag4 = A_3.Alignment == PdfTextAlignment.Justify;
						goto IL_01E6;
					case 5:
						goto IL_02EB;
					case 6:
						flag5 = A_3.RightToLeft;
						goto IL_0114;
					case 7:
						flag4 = false;
						goto IL_01E6;
					case 8:
						goto IL_0308;
					case 9:
						if (flag6)
						{
							num2 = 21;
							continue;
						}
						num2 = 11;
						continue;
					case 10:
						if (A_3 != null)
						{
							num2 = 13;
							continue;
						}
						num2 = 7;
						continue;
					case 11:
						if (flag3)
						{
							num2 = 12;
							continue;
						}
						goto IL_030D;
					case 12:
						goto IL_023B;
					case 13:
						num2 = 18;
						continue;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0136;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 15:
						flag4 = true;
						goto IL_01E6;
					case 16:
						flag5 = false;
						goto IL_0114;
					case 17:
						num2 = 23;
						continue;
					case 18:
						if (A_3.WordSpacing == 0f)
						{
							num2 = 2;
							continue;
						}
						num2 = 15;
						continue;
					case 19:
						if (A_3 != null)
						{
							num2 = 14;
							continue;
						}
						num2 = 16;
						continue;
					case 20:
						if (array2.Length > 1)
						{
							num2 = 3;
							continue;
						}
						array = new string[] { text };
						num2 = 5;
						continue;
					case 21:
						num2 = 0;
						continue;
					case 22:
						goto IL_009C;
					case 23:
						flag = A_3.Alignment == PdfTextAlignment.Right;
						goto IL_01AE;
					}
					if (A_2 == null)
					{
						num2 = 22;
						continue;
					}
					text = A_0.Text;
					float width = A_0.Width;
					num2 = 19;
					continue;
					IL_0114:
					flag6 = flag5;
					num2 = 10;
					continue;
					IL_0136:
					num2 = 4;
					continue;
					IL_01AE:
					flag2 = flag;
					array2 = sprᳪ.ᜅ(text, pdfTrueTypeFont, flag2, flag3);
					array = null;
					num2 = 20;
					continue;
					IL_01E6:
					flag3 = flag4;
					pdfTrueTypeFont = A_2 as PdfTrueTypeFont;
					num3 = this.ᜁ(A_0, A_1.Width, A_3);
					num2 = 9;
				}
				IL_009C:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ueb8c\ue08eﾐ\ue792", num));
				IL_0104:
				this.ᜀ(array2, array, A_2, A_3, num3);
				return;
				IL_023B:
				string[] array3 = null;
				string[] array4 = this.ᜀ(text, pdfTrueTypeFont, out array3);
				this.ᜀ(array4, array3, A_2, A_3, num3);
				return;
				IL_02EB:
				IL_0308:
				goto IL_0104;
				IL_030D:
				string text2 = this.ᜀ(text, pdfTrueTypeFont);
				sprᡧ sprᡧ = this.ᜁ(text2);
				this.ᜁ.ᜃ(sprᡧ);
				return;
			}
			}
		}

		// Token: 0x0600718F RID: 29071 RVA: 0x005C0DC4 File Offset: 0x005BFDC4
		private sprᡧ ᜁ(string A_0)
		{
			int num = 5;
			while (A_0 == null)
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
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\uf782\uea84\uec86\uec88\ue58a", num));
				}
			}
			sprᡧ sprᡧ = new sprᡧ(A_0);
			sprᡧ.ᜃ(true);
			sprᡧ.ᜀ(sprᡧ.ForceEncoding.ASCII);
			return sprᡧ;
		}

		// Token: 0x06007190 RID: 29072 RVA: 0x005C0E38 File Offset: 0x005BFE38
		private string[] ᜀ(string A_0, PdfTrueTypeFont A_1, out string[] A_2)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AC;
					case 1:
					{
						string[] array;
						return array;
					}
					case 3:
						goto IL_00AC;
					case 4:
					{
						if (A_1 == null)
						{
							num2 = 6;
							continue;
						}
						A_2 = A_0.Split(null);
						string[] array = new string[A_2.Length];
						int num3 = 0;
						int num4 = A_2.Length;
						num2 = 3;
						continue;
					}
					case 5:
						goto IL_005F;
					case 6:
						goto IL_00ED;
					case 7:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 1;
							continue;
						}
						string text = A_2[num3];
						string text2 = this.ᜀ(text, A_1);
						string[] array;
						array[num3] = text2;
						num3++;
						num2 = 0;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 4;
					continue;
					IL_00AC:
					if (true)
					{
					}
					num2 = 7;
				}
				IL_005F:
				throw new ArgumentNullException(PdfNamedAction.b("\ufd90朗ﮔ\uf296", num));
				IL_00ED:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005F;
				default:
					if (false)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("\ue590\ue792\uf394톖\uf698\uf59a\ue99c", num));
				}
				break;
			}
			}
		}

		// Token: 0x06007191 RID: 29073 RVA: 0x005C0F80 File Offset: 0x005BFF80
		private string ᜀ(string A_0, PdfTrueTypeFont A_1)
		{
			int num = 4;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						goto IL_005D;
					}
					goto IL_0097;
				case 1:
					goto IL_0065;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005D;
					default:
						goto IL_007D;
					}
					break;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
				IL_005D:
				num2 = 1;
			}
			IL_0065:
			throw new ArgumentNullException(PdfNamedAction.b("\uf681\uf083\ue085캇\ue589\ue28b揄", num));
			IL_007D:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf681\ue183ﺅﲇ", num));
			IL_0097:
			spr\u1F9D spr_u1F9D = (A_1.InternalFont as spr\u203D).\u1715();
			A_1.ᜀ(A_0);
			string text = spr_u1F9D.ᜂ(A_0);
			byte[] array = sprᡧ.ᜀ(text, false);
			return sprᡧ.ᜂ(array);
		}

		// Token: 0x06007192 RID: 29074 RVA: 0x005C1060 File Offset: 0x005C0060
		private void ᜀ(string[] A_0, string[] A_1, PdfFontBase A_2, PdfStringFormat A_3, float A_4)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_04C7;
					case 2:
						goto IL_0051;
					case 3:
					{
						if (A_2 == null)
						{
							num2 = 0;
							continue;
						}
						this.ᜁ.ᜁ();
						float num3 = 0f;
						float num4 = 0f;
						float num5 = 0f;
						float num6 = 0f;
						num2 = 5;
						continue;
					}
					case 4:
						if (A_1 == null)
						{
							num2 = 6;
							continue;
						}
						goto IL_04A9;
					case 5:
						if (true)
						{
						}
						try
						{
							num2 = 0;
							for (;;)
							{
								int num7;
								int num8;
								float num10;
								float num11;
								float num12;
								float num13;
								switch (num2)
								{
								case 1:
									if (A_3 == null)
									{
										num2 = 26;
										continue;
									}
									num2 = 17;
									continue;
								case 2:
								{
									if (num7 >= num8)
									{
										num2 = 8;
										continue;
									}
									string text = A_0[num7];
									string text2 = A_1[num7];
									float num9 = 0f;
									num2 = 25;
									continue;
								}
								case 3:
									goto IL_024B;
								case 4:
								{
									float num5 = A_3.FirstLineIndent;
									float num6 = A_3.ParagraphIndent;
									A_3.FirstLineIndent = 0f;
									A_3.ParagraphIndent = 0f;
									num2 = 3;
									continue;
								}
								case 5:
									if (num7 != num8 - 1)
									{
										num2 = 9;
										continue;
									}
									goto IL_0179;
								case 6:
								{
									string text2;
									float num9;
									num9 += A_2.MeasureString(text2, A_3).Width;
									num9 += num10;
									string text;
									sprᡧ sprᡧ = this.ᜁ(text);
									this.ᜁ.ᜂ(sprᡧ);
									num2 = 20;
									continue;
								}
								case 7:
									goto IL_018D;
								case 8:
									num2 = 28;
									continue;
								case 9:
								{
									float num9;
									float num3 = num9 + num11;
									float num4;
									num4 += num3;
									num2 = 29;
									continue;
								}
								case 10:
									goto IL_0299;
								case 11:
								{
									float num4;
									this.ᜁ.ᜂ(-num4, 0f);
									num2 = 15;
									continue;
								}
								case 12:
									goto IL_018D;
								case 13:
									num12 = A_3.WordSpacing;
									goto IL_02E8;
								case 14:
									if (A_3 != null)
									{
										num2 = 23;
										continue;
									}
									goto IL_02C0;
								case 15:
									goto IL_0433;
								case 16:
								{
									string text2;
									if (text2.Length > 0)
									{
										num2 = 6;
										continue;
									}
									goto IL_03AD;
								}
								case 17:
									num13 = A_3.CharacterSpacing;
									goto IL_0374;
								case 18:
									num12 = 0f;
									goto IL_02E8;
								case 19:
									num13 = 0f;
									goto IL_0374;
								case 20:
									goto IL_03AD;
								case 21:
									if (A_4 != 0f)
									{
										num2 = 24;
										continue;
									}
									num2 = 13;
									continue;
								case 22:
									goto IL_043F;
								case 23:
									num2 = 21;
									continue;
								case 24:
									goto IL_02C0;
								case 25:
								{
									float num3;
									if (num3 != 0f)
									{
										num2 = 27;
										continue;
									}
									goto IL_0299;
								}
								case 26:
									num2 = 19;
									continue;
								case 27:
								{
									float num3;
									this.ᜁ.ᜂ(num3, 0f);
									num2 = 10;
									continue;
								}
								case 28:
								{
									float num4;
									if (num4 > 0f)
									{
										num2 = 11;
										continue;
									}
									goto IL_0433;
								}
								case 29:
									goto IL_0179;
								}
								if (A_3 != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_024B;
								IL_0179:
								num7++;
								num2 = 12;
								continue;
								IL_018D:
								num2 = 2;
								continue;
								IL_024B:
								num11 = A_2.GetCharWidth(' ', A_3) + A_4;
								num2 = 1;
								continue;
								IL_0299:
								num2 = 16;
								continue;
								IL_02C0:
								num2 = 18;
								continue;
								IL_02E8:
								float num14 = num12;
								num11 += num10 + num14;
								num7 = 0;
								num8 = A_0.Length;
								num2 = 7;
								continue;
								IL_0374:
								num10 = num13;
								num2 = 14;
								continue;
								IL_03AD:
								num2 = 5;
								continue;
								IL_0433:
								num2 = 22;
							}
							IL_043F:
							return;
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_04A6;
								case 2:
								{
									float num5;
									A_3.FirstLineIndent = num5;
									float num6;
									A_3.ParagraphIndent = num6;
									num2 = 0;
									continue;
								}
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (A_3 == null)
									{
										goto IL_04A8;
									}
									break;
								}
								num2 = 2;
							}
							IL_04A6:
							IL_04A8:;
						}
						goto IL_04A9;
					case 6:
						goto IL_00BB;
					}
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
					IL_04A9:
					num2 = 3;
				}
				IL_0051:
				throw new ArgumentNullException(PdfNamedAction.b("\ue485\ue487\ue589\uef8b\ue58d\ue38f", num));
				IL_00BB:
				throw new ArgumentNullException(PdfNamedAction.b("\uf185\ue787\uf889\ue88bﶍ", num));
				IL_04C7:
				throw new ArgumentNullException(PdfNamedAction.b("\ue085\ue787\ue489\uf88b", num));
			}
			}
		}

		// Token: 0x06007193 RID: 29075 RVA: 0x005C1574 File Offset: 0x005C0574
		private string[] ᜀ(string A_0)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				List<string> list;
				for (;;)
				{
					Regex regex = new Regex(PdfNamedAction.b("╽\ude7f辁躃\udb85ꊇ", num));
					MatchCollection matchCollection = regex.Matches(A_0);
					int count = matchCollection.Count;
					list = new List<string>();
					bool flag = true;
					int num2 = 0;
					int num3 = 9;
					for (;;)
					{
						string value;
						switch (num3)
						{
						case 0:
							goto IL_0160;
						case 1:
							if (!flag)
							{
								num3 = 3;
								continue;
							}
							goto IL_0177;
						case 2:
							goto IL_0160;
						case 3:
							flag = true;
							num3 = 0;
							continue;
						case 4:
							if (value == string.Empty)
							{
								num3 = 8;
								continue;
							}
							goto IL_0177;
						case 5:
							flag = false;
							num3 = 6;
							continue;
						case 6:
							goto IL_008E;
						case 7:
							if (value != string.Empty)
							{
								num3 = 5;
								continue;
							}
							goto IL_008E;
						case 8:
							if (true)
							{
							}
							num3 = 1;
							continue;
						case 9:
							goto IL_008C;
						case 10:
							goto IL_0101;
						case 11:
							if (num2 >= count)
							{
								num3 = 10;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008C;
							default:
							{
								if (false)
								{
								}
								Match match = matchCollection[num2];
								value = match.Value;
								num3 = 4;
								continue;
							}
							}
							break;
						case 12:
							goto IL_00E4;
						}
						break;
						IL_008E:
						list.Add(value);
						num3 = 2;
						continue;
						IL_00E4:
						num3 = 11;
						continue;
						IL_008C:
						goto IL_00E4;
						IL_0160:
						num2++;
						num3 = 12;
						continue;
						IL_0177:
						num3 = 7;
					}
				}
				IL_0101:
				return list.ToArray();
			}
			}
		}

		// Token: 0x06007194 RID: 29076 RVA: 0x005C1748 File Offset: 0x005C0748
		private void ᜀ(PdfFontBase A_0, PdfPen A_1, PdfBrush A_2, PdfStringFormat A_3)
		{
			int num = 17;
			int num2 = 8;
			for (;;)
			{
				float num3;
				float num4;
				float num5;
				TextRenderingMode textRenderingMode;
				float num6;
				switch (num2)
				{
				case 0:
					goto IL_0148;
				case 1:
					num3 = 0f;
					goto IL_02CD;
				case 2:
					this.ᜊ = false;
					(A_2 as PdfGradientBrush).ColorSpace = this.ColorSpace;
					num2 = 15;
					continue;
				case 3:
					num4 = A_3.WordSpacing;
					goto IL_0169;
				case 4:
					num2 = 14;
					continue;
				case 5:
					if (num5 != this.ᜏ)
					{
						num2 = 13;
						continue;
					}
					goto IL_014D;
				case 6:
					goto IL_018E;
				case 7:
					num3 = A_3.CharacterSpacing;
					goto IL_02CD;
				case 9:
					if (A_2 is PdfTilingBrush)
					{
						num2 = 0;
						continue;
					}
					num2 = 18;
					continue;
				case 10:
					goto IL_020A;
				case 11:
					goto IL_014D;
				case 12:
					if (true)
					{
					}
					this.ᜁ.ᜀ(textRenderingMode);
					this.ᜎ = textRenderingMode;
					num2 = 6;
					continue;
				case 13:
					this.ᜁ.ᜀ(num5);
					this.ᜏ = num5;
					num2 = 11;
					continue;
				case 14:
					num4 = 0f;
					goto IL_0169;
				case 15:
					goto IL_020A;
				case 16:
					return;
				case 17:
					goto IL_008B;
				case 18:
					if (A_2 is PdfGradientBrush)
					{
						num2 = 2;
						continue;
					}
					goto IL_020A;
				case 19:
					num2 = 1;
					continue;
				case 20:
					this.ᜁ.ᜂ(num6);
					this.ᜐ = num6;
					num2 = 16;
					continue;
				case 21:
					if (A_3 == null)
					{
						num2 = 19;
						continue;
					}
					num2 = 7;
					continue;
				case 22:
					if (num6 != this.ᜐ)
					{
						num2 = 20;
						continue;
					}
					return;
				case 23:
					if (A_3 == null)
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0148;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 24:
					if (textRenderingMode != this.ᜎ)
					{
						num2 = 12;
						continue;
					}
					goto IL_018E;
				}
				if (A_0 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 9;
				continue;
				IL_0148:
				this.ᜊ = false;
				(A_2 as PdfTilingBrush).Graphics.ColorSpace = this.ColorSpace;
				num2 = 10;
				continue;
				IL_014D:
				num2 = 23;
				continue;
				IL_0169:
				num6 = num4;
				num2 = 22;
				continue;
				IL_018E:
				num2 = 21;
				continue;
				IL_020A:
				this.ᜁ(A_1, A_2, A_0, A_3);
				this.ᜁ.ᜍ();
				textRenderingMode = this.ᜀ(A_1, A_2, A_3);
				num2 = 24;
				continue;
				IL_02CD:
				num5 = num3;
				num2 = 5;
			}
			IL_008B:
			throw new ArgumentNullException(PdfNamedAction.b("\ue98eﺐﶒ\ue194", num));
		}

		// Token: 0x06007195 RID: 29077 RVA: 0x005C1A4C File Offset: 0x005C0A4C
		private float ᜀ(float A_0, float A_1, PdfStringFormat A_2)
		{
			float num;
			for (;;)
			{
				for (;;)
				{
					num = 0f;
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_2.Alignment != PdfTextAlignment.Left)
							{
								num2 = 8;
								continue;
							}
							return num;
						case 1:
							return num;
						case 2:
							return num;
						case 3:
							num2 = 0;
							continue;
						case 4:
							num2 = 10;
							continue;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								if (false)
								{
								}
								PdfTextAlignment alignment;
								switch (alignment)
								{
								case PdfTextAlignment.Center:
									num = (A_1 - A_0) / 2f;
									num2 = 2;
									continue;
								case PdfTextAlignment.Right:
									num = A_1 - A_0;
									num2 = 6;
									continue;
								default:
									num2 = 9;
									continue;
								}
								break;
							}
							}
							break;
						case 6:
							return num;
						case 7:
							if (A_1 >= 0f)
							{
								num2 = 4;
								continue;
							}
							return num;
						case 8:
						{
							PdfTextAlignment alignment = A_2.Alignment;
							num2 = 5;
							continue;
						}
						case 9:
							num2 = 1;
							continue;
						case 10:
							if (true)
							{
							}
							if (A_2 != null)
							{
								num2 = 3;
								continue;
							}
							return num;
						}
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x06007196 RID: 29078 RVA: 0x005C1B80 File Offset: 0x005C0B80
		internal float ᜁ(float A_0, float A_1, PdfStringFormat A_2)
		{
			float num;
			for (;;)
			{
				for (;;)
				{
					num = 0f;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_2.LineAlignment != PdfVerticalAlignment.Top)
							{
								num2 = 5;
								continue;
							}
							return num;
						case 1:
							if (A_1 >= 0f)
							{
								if (true)
								{
								}
								num2 = 6;
								continue;
							}
							return num;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								if (false)
								{
								}
								PdfVerticalAlignment lineAlignment;
								switch (lineAlignment)
								{
								case PdfVerticalAlignment.Middle:
									num = (A_1 - A_0) / 2f;
									num2 = 8;
									continue;
								case PdfVerticalAlignment.Bottom:
									num = A_1 - A_0;
									num2 = 4;
									continue;
								default:
									num2 = 9;
									continue;
								}
								break;
							}
							}
							break;
						case 3:
							if (A_2 != null)
							{
								num2 = 10;
								continue;
							}
							return num;
						case 4:
							return num;
						case 5:
						{
							PdfVerticalAlignment lineAlignment = A_2.LineAlignment;
							num2 = 2;
							continue;
						}
						case 6:
							num2 = 3;
							continue;
						case 7:
							return num;
						case 8:
							return num;
						case 9:
							num2 = 7;
							continue;
						case 10:
							num2 = 0;
							continue;
						}
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x06007197 RID: 29079 RVA: 0x005C1CB8 File Offset: 0x005C0CB8
		private float ᜁ(LineInfo A_0, float A_1, PdfStringFormat A_2)
		{
			switch (0)
			{
			default:
			{
				float num3;
				for (;;)
				{
					string text = A_0.Text;
					float num = A_0.Width;
					bool flag = this.ᜀ(A_0, A_1, A_2);
					int num2 = 14;
					for (;;)
					{
						bool flag2;
						bool flag3;
						int num4;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0074;
							default:
								if (false)
								{
								}
								goto IL_0144;
							}
							break;
						case 1:
							return num3;
						case 2:
							if (flag)
							{
								num2 = 3;
								continue;
							}
							num2 = 10;
							continue;
						case 3:
							num2 = 9;
							continue;
						case 4:
							if (true)
							{
							}
							num2 = 13;
							continue;
						case 5:
							num2 = 11;
							continue;
						case 6:
							flag2 = false;
							goto IL_01AA;
						case 7:
							this.ᜁ.ᜂ(0f);
							num2 = 8;
							continue;
						case 8:
							return num3;
						case 9:
							if (flag3)
							{
								num2 = 12;
								continue;
							}
							goto IL_0144;
						case 10:
							if (A_2 != null)
							{
								num2 = 5;
								continue;
							}
							return num3;
						case 11:
							if (A_2.Alignment == PdfTextAlignment.Justify)
							{
								num2 = 7;
								continue;
							}
							return num3;
						case 12:
							num -= (float)num4 * A_2.WordSpacing;
							num2 = 0;
							continue;
						case 13:
							flag2 = A_2.WordSpacing != 0f;
							goto IL_01AA;
						case 14:
							goto IL_0074;
						}
						break;
						IL_0074:
						if (A_2 != null)
						{
							num2 = 4;
							continue;
						}
						num2 = 6;
						continue;
						IL_0144:
						float num5 = A_1 - num;
						num3 = num5 / (float)num4;
						this.ᜁ.ᜂ(num3);
						num2 = 1;
						continue;
						IL_01AA:
						flag3 = flag2;
						char[] array = spr\u1D58.ᜄ;
						num4 = spr\u1D58.ᜀ(text, array);
						num3 = 0f;
						num2 = 2;
					}
				}
				return num3;
			}
			}
		}

		// Token: 0x06007198 RID: 29080 RVA: 0x005C1EAC File Offset: 0x005C0EAC
		private bool ᜀ(LineInfo A_0, float A_1, PdfStringFormat A_2)
		{
			switch (0)
			{
			default:
			{
				bool flag7;
				for (;;)
				{
					string text = A_0.Text;
					float width = A_0.Width;
					int num = 18;
					for (;;)
					{
						bool flag;
						bool flag2;
						bool flag3;
						bool flag4;
						bool flag5;
						int num2;
						bool flag6;
						switch (num)
						{
						case 0:
							if (flag)
							{
								num = 16;
								continue;
							}
							goto IL_0160;
						case 1:
							flag2 = width < A_1;
							goto IL_0129;
						case 2:
							flag3 = false;
							goto IL_01BA;
						case 3:
							flag3 = text[0] != ' ';
							goto IL_01BA;
						case 4:
							if (flag4)
							{
								num = 17;
								continue;
							}
							goto IL_0160;
						case 5:
							goto IL_016C;
						case 6:
							flag2 = false;
							goto IL_0129;
						case 7:
							flag5 = A_2.Alignment == PdfTextAlignment.Justify;
							goto IL_0181;
						case 8:
							num = 7;
							continue;
						case 9:
							if (true)
							{
							}
							num = 0;
							continue;
						case 10:
							if (num2 > 0)
							{
								num = 19;
								continue;
							}
							num = 2;
							continue;
						case 11:
							flag5 = false;
							goto IL_0181;
						case 12:
							num = 1;
							continue;
						case 13:
							if (A_1 >= 0f)
							{
								num = 12;
								continue;
							}
							num = 6;
							continue;
						case 14:
							if (flag6)
							{
								num = 9;
								continue;
							}
							goto IL_0160;
						case 15:
							goto IL_01B6;
						case 16:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011A;
							default:
								if (false)
								{
								}
								num = 4;
								continue;
							}
							break;
						case 17:
							goto IL_011A;
						case 18:
							if (A_2 != null)
							{
								num = 8;
								continue;
							}
							num = 11;
							continue;
						case 19:
							num = 3;
							continue;
						}
						break;
						IL_011A:
						num = 15;
						continue;
						IL_0129:
						flag = flag2;
						char[] array = spr\u1D58.ᜄ;
						num2 = spr\u1D58.ᜀ(text, array);
						num = 10;
						continue;
						IL_0160:
						num = 5;
						continue;
						IL_0181:
						flag6 = flag5;
						num = 13;
						continue;
						IL_01BA:
						flag4 = flag3;
						flag7 = (A_0.LineType & LineType.LayoutBreak) > LineType.None;
						num = 14;
					}
				}
				IL_016C:
				return false;
				IL_01B6:
				return flag7;
			}
			}
		}

		// Token: 0x06007199 RID: 29081 RVA: 0x005C20EC File Offset: 0x005C10EC
		private bool ᜀ(ref RectangleF A_0)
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
			return true;
		}

		// Token: 0x0600719A RID: 29082 RVA: 0x005C212C File Offset: 0x005C112C
		internal RectangleF ᜀ(SizeF A_0, float A_1, float A_2, PdfStringFormat A_3)
		{
			RectangleF rectangleF;
			for (;;)
			{
				rectangleF = new RectangleF(A_1, A_2, A_0.Width, A_0.Width);
				int num = 6;
				for (;;)
				{
					PdfTextAlignment alignment;
					PdfVerticalAlignment lineAlignment;
					switch (num)
					{
					case 0:
						goto IL_008D;
					case 1:
						if (true)
						{
						}
						num = 4;
						continue;
					case 2:
						switch (alignment)
						{
						case PdfTextAlignment.Center:
							rectangleF.X -= rectangleF.Width / 2f;
							num = 5;
							continue;
						case PdfTextAlignment.Right:
							rectangleF.X -= rectangleF.Width;
							num = 0;
							continue;
						default:
							num = 3;
							continue;
						}
						break;
					case 3:
						num = 9;
						continue;
					case 4:
						return rectangleF;
					case 5:
						goto IL_008D;
					case 6:
						if (A_3 != null)
						{
							num = 7;
							continue;
						}
						return rectangleF;
					case 7:
						goto IL_0070;
					case 8:
						return rectangleF;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0070;
						default:
							if (false)
							{
							}
							goto IL_008D;
						}
						break;
					case 10:
						return rectangleF;
					case 11:
						switch (lineAlignment)
						{
						case PdfVerticalAlignment.Middle:
							rectangleF.Y -= rectangleF.Height / 2f;
							num = 10;
							continue;
						case PdfVerticalAlignment.Bottom:
							rectangleF.Y -= rectangleF.Height;
							num = 8;
							continue;
						default:
							num = 1;
							continue;
						}
						break;
					}
					break;
					IL_0070:
					alignment = A_3.Alignment;
					num = 2;
					continue;
					IL_008D:
					lineAlignment = A_3.LineAlignment;
					num = 11;
				}
			}
			return rectangleF;
		}

		// Token: 0x0600719B RID: 29083 RVA: 0x005C22F0 File Offset: 0x005C12F0
		private void ᜀ(PdfPen A_0, PdfBrush A_1, PdfStringLayoutResult A_2, PdfFontBase A_3, RectangleF A_4, PdfStringFormat A_5)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 22;
				for (;;)
				{
					PdfPen pdfPen;
					float num6;
					float num8;
					float num9;
					float num11;
					int num12;
					int num13;
					LineInfo[] lines;
					float num14;
					switch (num2)
					{
					case 0:
						goto IL_0367;
					case 1:
						num2 = 15;
						continue;
					case 2:
					{
						LineInfo lineInfo;
						if (this.ᜀ(lineInfo, A_4.Width, A_5))
						{
							num2 = 5;
							continue;
						}
						num2 = 20;
						continue;
					}
					case 3:
						if (A_3.Strikeout)
						{
							num2 = 13;
							continue;
						}
						goto IL_0367;
					case 4:
						if (A_3.Strikeout)
						{
							num2 = 21;
							continue;
						}
						return;
					case 5:
						num2 = 11;
						continue;
					case 6:
						if (A_3 == null)
						{
							num2 = 25;
							continue;
						}
						num2 = 14;
						continue;
					case 7:
						goto IL_0277;
					case 8:
					{
						float num3;
						float num4;
						num3 += ((!this.ᜀ(A_5)) ? num4 : 0f);
						float num5 = A_4.X + num3;
						num2 = 2;
						continue;
					}
					case 9:
						if (pdfPen != null)
						{
							num2 = 29;
							continue;
						}
						return;
					case 10:
						goto IL_0341;
					case 11:
					{
						float num4;
						float num5;
						num6 = num5 + A_4.Width - num4;
						goto IL_020C;
					}
					case 12:
					{
						float num7 = num8;
						float num5;
						this.DrawLine(pdfPen, num5, num7, num9, num7);
						num8 += A_2.LineHeight;
						num2 = 10;
						continue;
					}
					case 13:
					{
						float num10 = num11;
						float num5;
						this.DrawLine(pdfPen, num5, num10, num9, num10);
						num11 += A_2.LineHeight;
						num2 = 0;
						continue;
					}
					case 14:
						if (!A_3.Underline)
						{
							num2 = 16;
							continue;
						}
						goto IL_0465;
					case 15:
						if (A_5.SubSuperScript == PdfSubSuperScript.SubScript)
						{
							num2 = 28;
							continue;
						}
						goto IL_0277;
					case 16:
						num2 = 4;
						continue;
					case 17:
						goto IL_03E9;
					case 18:
						goto IL_040A;
					case 19:
						goto IL_03E9;
					case 20:
					{
						float num4;
						float num5;
						float width;
						num6 = num5 + width - num4;
						goto IL_020C;
					}
					case 21:
						goto IL_0465;
					case 23:
						if (A_3.Underline)
						{
							num2 = 12;
							continue;
						}
						goto IL_0341;
					case 24:
					{
						if (num12 >= num13)
						{
							num2 = 18;
							continue;
						}
						LineInfo lineInfo = lines[num12];
						string text = lineInfo.Text;
						float width = lineInfo.Width;
						float num3 = this.ᜀ(width, A_4.Width, A_5);
						float num4 = this.ᜀ(lineInfo, A_5, A_4, num12 == 0);
						num2 = 8;
						continue;
					}
					case 25:
						goto IL_0460;
					case 26:
						goto IL_00B6;
					case 27:
						if (A_5 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0277;
					case 28:
						num14 += A_3.Height - A_3.Metrics.ᜂ(A_5);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02EE;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 29:
						num14 = this.ᜁ(A_2.ActualSize.Height, A_4.Height, A_5);
						num2 = 27;
						continue;
					}
					if (A_2 == null)
					{
						num2 = 26;
						continue;
					}
					num2 = 6;
					continue;
					IL_020C:
					num9 = num6;
					num2 = 23;
					continue;
					IL_02EE:
					num2 = 19;
					continue;
					IL_0277:
					float num15 = A_3.Metrics.ᜁ(A_5);
					num8 = A_4.Y + num14 + A_3.Metrics.ᜀ(A_5) + num15 + 1.5f * pdfPen.Width;
					num11 = A_4.Y + num14 + A_3.Metrics.ᜂ(A_5) / 2f + 1.5f * pdfPen.Width;
					lines = A_2.Lines;
					num12 = 0;
					num13 = A_2.LineCount;
					goto IL_02EE;
					IL_0341:
					num2 = 3;
					continue;
					IL_0367:
					num12++;
					num2 = 17;
					continue;
					IL_03E9:
					num2 = 24;
					continue;
					IL_0465:
					pdfPen = this.ᜀ(A_0, A_1, A_3, A_5);
					num2 = 9;
				}
				IL_00B6:
				throw new ArgumentNullException(PdfNamedAction.b("ﺋ\ueb8d\ue38f\ue791\uf893\ue295", num));
				IL_040A:
				if (true)
				{
				}
				return;
				IL_0460:
				throw new ArgumentNullException(PdfNamedAction.b("\uea8b\ue18dﺏ\ue691", num));
			}
			}
		}

		// Token: 0x0600719C RID: 29084 RVA: 0x005C2794 File Offset: 0x005C1794
		private PdfPen ᜀ(PdfPen A_0, PdfBrush A_1, PdfFontBase A_2, PdfStringFormat A_3)
		{
			int num = 5;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (A_1 != null)
					{
						num2 = 4;
						continue;
					}
					PdfPen pdfPen;
					return pdfPen;
				}
				case 1:
				{
					PdfPen pdfPen;
					return pdfPen;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						PdfPen pdfPen;
						return pdfPen;
					}
					default:
						if (false)
						{
						}
						if (A_0 != null)
						{
							num2 = 3;
							continue;
						}
						num2 = 0;
						continue;
					}
					break;
				case 3:
				{
					float num3;
					PdfPen pdfPen = new PdfPen(A_0.Color, num3);
					num2 = 1;
					continue;
				}
				case 4:
				{
					float num3;
					PdfPen pdfPen = new PdfPen(A_1, num3);
					num2 = 5;
					continue;
				}
				case 5:
				{
					PdfPen pdfPen;
					return pdfPen;
				}
				case 7:
					goto IL_004C;
				}
				if (A_2 == null)
				{
					if (true)
					{
					}
					num2 = 7;
				}
				else
				{
					float num3 = A_2.Metrics.ᜃ(A_3) / 20f;
					PdfPen pdfPen = null;
					num2 = 2;
				}
			}
			IL_004C:
			throw new ArgumentNullException(PdfNamedAction.b("\ue582\uea84\ue986ﶈ", num));
		}

		// Token: 0x0600719D RID: 29085 RVA: 0x005C28A8 File Offset: 0x005C18A8
		private void ᜀ(PdfStringLayoutResult A_0, PdfFontBase A_1, PdfStringFormat A_2, RectangleF A_3)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 13;
				for (;;)
				{
					if (true)
					{
					}
					bool flag;
					bool flag2;
					int num5;
					int num6;
					LineInfo[] lines;
					switch (num2)
					{
					case 0:
					{
						float num3;
						float num4;
						num3 += ((!this.ᜀ(A_2)) ? num4 : 0f);
						num2 = 4;
						continue;
					}
					case 1:
					{
						float num3;
						this.ᜁ.ᜂ(num3, 0f);
						num2 = 30;
						continue;
					}
					case 2:
					{
						LineInfo lineInfo;
						this.ᜀ(lineInfo, A_3, A_1, A_2);
						num2 = 12;
						continue;
					}
					case 3:
						goto IL_0227;
					case 4:
					{
						float num3;
						if (num3 != 0f)
						{
							num2 = 1;
							continue;
						}
						goto IL_01A3;
					}
					case 5:
					{
						if (flag)
						{
							num2 = 2;
							continue;
						}
						LineInfo lineInfo;
						this.ᜁ(lineInfo, A_3, A_1, A_2);
						num2 = 19;
						continue;
					}
					case 6:
						flag2 = false;
						goto IL_018A;
					case 7:
						goto IL_01EB;
					case 8:
						if (A_1 is PdfCjkStandardFont)
						{
							num2 = 20;
							continue;
						}
						num2 = 5;
						continue;
					case 9:
					{
						PdfTrueTypeFont pdfTrueTypeFont;
						if (pdfTrueTypeFont != null)
						{
							num2 = 10;
							continue;
						}
						num2 = 6;
						continue;
					}
					case 10:
						goto IL_0111;
					case 11:
						num2 = 14;
						continue;
					case 12:
						goto IL_0274;
					case 14:
						goto IL_03CD;
					case 15:
						goto IL_01EB;
					case 16:
						goto IL_01E6;
					case 17:
						if (num5 < num6)
						{
							LineInfo lineInfo = lines[num5];
							string text = lineInfo.Text;
							float width = lineInfo.Width;
							num2 = 27;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0111;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 18:
					{
						float num3;
						if (num3 != 0f)
						{
							num2 = 25;
							continue;
						}
						goto IL_034B;
					}
					case 19:
						goto IL_0274;
					case 20:
					{
						LineInfo lineInfo;
						this.ᜂ(lineInfo, A_3, A_1, A_2);
						num2 = 28;
						continue;
					}
					case 21:
					{
						if (A_1 == null)
						{
							num2 = 16;
							continue;
						}
						lines = A_0.Lines;
						PdfTrueTypeFont pdfTrueTypeFont = A_1 as PdfTrueTypeFont;
						num2 = 9;
						continue;
					}
					case 22:
						num2 = 29;
						continue;
					case 23:
						goto IL_0148;
					case 24:
						goto IL_034B;
					case 25:
					{
						float num3;
						this.ᜁ.ᜂ(-num3, 0f);
						num2 = 31;
						continue;
					}
					case 26:
					{
						PdfTrueTypeFont pdfTrueTypeFont;
						flag2 = pdfTrueTypeFont.Unicode;
						goto IL_018A;
					}
					case 27:
					{
						string text;
						if (text != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_0148;
					}
					case 28:
						goto IL_0274;
					case 29:
					{
						string text;
						if (text.Length == 0)
						{
							num2 = 23;
							continue;
						}
						float width;
						float num3 = this.ᜀ(width, A_3.Width, A_2);
						LineInfo lineInfo;
						float num4 = this.ᜀ(lineInfo, A_2, A_3, num5 == 0);
						num2 = 0;
						continue;
					}
					case 30:
						goto IL_01A3;
					case 31:
						goto IL_034B;
					}
					if (A_0 == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 21;
					continue;
					IL_0111:
					num2 = 26;
					continue;
					IL_0148:
					this.ᜁ.ᜁ();
					num2 = 24;
					continue;
					IL_018A:
					flag = flag2;
					num5 = 0;
					num6 = lines.Length;
					num2 = 15;
					continue;
					IL_01A3:
					num2 = 8;
					continue;
					IL_01EB:
					num2 = 17;
					continue;
					IL_0274:
					num2 = 18;
					continue;
					IL_034B:
					num5++;
					num2 = 7;
				}
				IL_01E6:
				throw new ArgumentNullException(PdfNamedAction.b("\uf68f\ufd91望\ue295", num));
				IL_0227:
				this.ᜂ().ᜀ(PdfNamedAction.b("쒏\uf791\uec93\ue295", num));
				return;
				IL_03CD:
				throw new ArgumentNullException(PdfNamedAction.b("\ue28f\uf791\ue793\ue395\uf497\uee99", num));
			}
			}
		}

		// Token: 0x0600719E RID: 29086 RVA: 0x005C2CC0 File Offset: 0x005C1CC0
		internal void ᜀ(PdfStringLayoutResult A_0, PdfFontBase A_1, PdfPen A_2, PdfBrush A_3, RectangleF A_4, PdfStringFormat A_5)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 53;
				for (;;)
				{
					bool flag;
					float num3;
					float num4;
					bool flag2;
					float num5;
					bool flag4;
					bool flag3;
					bool flag5;
					bool flag6;
					bool flag7;
					float num6;
					float num7;
					bool flag8;
					float num8;
					RectangleF rectangleF;
					PdfGraphicsState pdfGraphicsState;
					switch (num2)
					{
					case 0:
						goto IL_0381;
					case 1:
						flag = !A_5.LineLimit;
						goto IL_0767;
					case 2:
						goto IL_0573;
					case 3:
						num2 = 43;
						continue;
					case 4:
						num3 = 100f;
						goto IL_0254;
					case 5:
						if (num4 != 0f)
						{
							num2 = 28;
							continue;
						}
						goto IL_0381;
					case 6:
						num2 = 15;
						continue;
					case 7:
						num2 = 16;
						continue;
					case 8:
						flag2 = A_5.SubSuperScript == PdfSubSuperScript.SubScript;
						goto IL_02B2;
					case 9:
						this.ᜁ.ᜂ(0f, -(num4 - A_0.LineHeight));
						num2 = 35;
						continue;
					case 10:
						num2 = 1;
						continue;
					case 11:
						this.ᜁ.ᜆ(num5);
						num2 = 34;
						continue;
					case 12:
						flag3 = flag4;
						goto IL_0451;
					case 13:
						goto IL_0573;
					case 14:
						if (flag5)
						{
							num2 = 61;
							continue;
						}
						goto IL_06B8;
					case 15:
						if (A_5.LineSpacing != 0f)
						{
							num2 = 63;
							continue;
						}
						goto IL_0143;
					case 16:
						flag6 = !A_5.NoClip;
						goto IL_065D;
					case 17:
						if (A_1 == null)
						{
							num2 = 32;
							continue;
						}
						num2 = 33;
						continue;
					case 18:
						if (flag7)
						{
							num2 = 22;
							continue;
						}
						num2 = 48;
						continue;
					case 19:
						if (A_5 == null)
						{
							num2 = 36;
							continue;
						}
						num2 = 59;
						continue;
					case 20:
						return;
					case 21:
						num6 = A_1.Height;
						goto IL_01DD;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_040B;
						default:
							if (false)
							{
							}
							num2 = 12;
							continue;
						}
						break;
					case 23:
						flag2 = false;
						goto IL_02B2;
					case 24:
						this.ᜁ.ᜈ(num7);
						this.ᜑ = num7;
						num2 = 30;
						continue;
					case 25:
						num6 = A_5.LineSpacing;
						goto IL_01DD;
					case 26:
						if (A_5 != null)
						{
							num2 = 7;
							continue;
						}
						num2 = 41;
						continue;
					case 27:
						if (num4 != 0f)
						{
							num2 = 9;
							continue;
						}
						goto IL_0620;
					case 28:
						this.ᜁ.ᜂ(0f, num4);
						num2 = 0;
						continue;
					case 29:
						if (!flag8)
						{
							num2 = 56;
							continue;
						}
						num2 = 31;
						continue;
					case 30:
						goto IL_0200;
					case 31:
						num8 = num5 - (A_1.Height + A_1.Metrics.ᜄ(A_5));
						goto IL_06E8;
					case 32:
						goto IL_033C;
					case 33:
						goto IL_040B;
					case 34:
						goto IL_02D8;
					case 35:
						goto IL_0620;
					case 36:
						num2 = 4;
						continue;
					case 37:
						if (flag5)
						{
							num2 = 40;
							continue;
						}
						return;
					case 38:
						rectangleF.Y += A_4.Height - rectangleF.Height;
						num2 = 13;
						continue;
					case 39:
						rectangleF.Width = A_4.Width;
						num2 = 51;
						continue;
					case 40:
						this.Restore(pdfGraphicsState);
						num2 = 20;
						continue;
					case 41:
						flag6 = true;
						goto IL_065D;
					case 42:
						num8 = num5 - A_1.Metrics.ᜀ(A_5);
						goto IL_06E8;
					case 43:
						if (A_5 != null)
						{
							num2 = 10;
							continue;
						}
						num2 = 62;
						continue;
					case 44:
						if (num7 != this.ᜑ)
						{
							num2 = 24;
							continue;
						}
						goto IL_0200;
					case 45:
						rectangleF.Y += (A_4.Height - rectangleF.Height) / 2f;
						num2 = 2;
						continue;
					case 46:
						if (A_5 != null)
						{
							num2 = 57;
							continue;
						}
						num2 = 23;
						continue;
					case 47:
						if (A_5 != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0143;
					case 48:
						flag3 = false;
						goto IL_0451;
					case 49:
						goto IL_013E;
					case 50:
						goto IL_06B8;
					case 51:
						goto IL_07A0;
					case 52:
						goto IL_02D8;
					case 54:
						if (A_5.LineAlignment == PdfVerticalAlignment.Bottom)
						{
							num2 = 38;
							continue;
						}
						goto IL_0573;
					case 55:
						if (num5 > A_1.Size)
						{
							num2 = 11;
							continue;
						}
						this.ᜁ.ᜆ(A_1.Size + A_1.Size / A_1.Height);
						num2 = 52;
						continue;
					case 56:
						num2 = 42;
						continue;
					case 57:
						num2 = 8;
						continue;
					case 58:
						if (A_5.LineAlignment == PdfVerticalAlignment.Middle)
						{
							num2 = 45;
							continue;
						}
						num2 = 54;
						continue;
					case 59:
						num3 = A_5.HorizontalScalingFactor;
						goto IL_0254;
					case 60:
						if (A_4.Width > 0f)
						{
							num2 = 39;
							continue;
						}
						goto IL_07A0;
					case 61:
						pdfGraphicsState = this.Save();
						rectangleF = new RectangleF(A_4.Location, A_0.ActualSize);
						num2 = 60;
						continue;
					case 62:
						flag = false;
						goto IL_0767;
					case 63:
						num2 = 25;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 49;
						continue;
					}
					num2 = 17;
					continue;
					IL_0143:
					num2 = 21;
					continue;
					IL_01DD:
					num5 = num6;
					num2 = 46;
					continue;
					IL_0200:
					num2 = 47;
					continue;
					IL_0254:
					num7 = num3;
					num2 = 44;
					continue;
					IL_02B2:
					flag8 = flag2;
					num2 = 29;
					continue;
					IL_02D8:
					num4 = this.ᜁ(A_0.ActualSize.Height, A_4.Height, A_5);
					num2 = 5;
					continue;
					IL_0381:
					this.ᜀ(A_0, A_1, A_5, A_4);
					num2 = 27;
					continue;
					IL_040B:
					if (!A_0.Empty)
					{
						num2 = 3;
						continue;
					}
					return;
					IL_0451:
					flag5 = flag3;
					pdfGraphicsState = null;
					num2 = 14;
					continue;
					IL_0573:
					this.SetClip(rectangleF);
					num2 = 50;
					continue;
					IL_0620:
					this.ᜁ.ᜂ();
					this.ᜀ(A_2, A_3, A_0, A_1, A_4, A_5);
					num2 = 37;
					continue;
					IL_065D:
					flag4 = flag6;
					num2 = 18;
					continue;
					IL_06B8:
					this.ᜀ(A_1, A_2, A_3, A_5);
					num2 = 19;
					continue;
					IL_06E8:
					float num9 = num8;
					float num10 = A_1.Metrics.ᜁ(A_5);
					this.ᜁ.ᜂ(A_4.X, A_4.Y - num9 + num10);
					num2 = 55;
					continue;
					IL_0767:
					flag7 = flag;
					num2 = 26;
					continue;
					IL_07A0:
					num2 = 58;
				}
				IL_013E:
				throw new ArgumentNullException(PdfNamedAction.b("\uf380\ue682\uf684\uf286\ue588ﾊ", num));
				IL_033C:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue780\uec82\ueb84\uf386", num));
			}
			}
		}

		// Token: 0x0600719F RID: 29087 RVA: 0x005C3498 File Offset: 0x005C2498
		private float ᜀ(LineInfo A_0, PdfStringFormat A_1, RectangleF A_2, bool A_3)
		{
			float num;
			for (;;)
			{
				num = 0f;
				bool flag = (A_0.LineType & LineType.FirstParagraphLine) > LineType.None;
				int num2 = 11;
				for (;;)
				{
					float num3;
					float num4;
					switch (num2)
					{
					case 0:
						num2 = 6;
						continue;
					case 1:
						num3 = A_1.ParagraphIndent;
						goto IL_0119;
					case 2:
						if (!A_3)
						{
							num2 = 9;
							continue;
						}
						num2 = 3;
						continue;
					case 3:
						num3 = A_1.FirstLineIndent;
						goto IL_0119;
					case 4:
						if (A_2.Width <= 0f)
						{
							num2 = 0;
							continue;
						}
						num2 = 7;
						continue;
					case 5:
						if (flag)
						{
							num2 = 12;
							continue;
						}
						return num;
					case 6:
						num4 = num;
						goto IL_0140;
					case 7:
						num4 = Math.Min(A_2.Width, num);
						goto IL_0140;
					case 8:
						return num;
					case 9:
						goto IL_0094;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0094;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 11:
						if (A_1 != null)
						{
							num2 = 10;
							continue;
						}
						return num;
					case 12:
						num2 = 2;
						continue;
					}
					break;
					IL_0094:
					num2 = 1;
					continue;
					IL_0119:
					num = num3;
					num2 = 4;
					continue;
					IL_0140:
					num = num4;
					num2 = 8;
				}
			}
			return num;
		}

		// Token: 0x060071A0 RID: 29088 RVA: 0x005C35F4 File Offset: 0x005C25F4
		private bool ᜀ(PdfStringFormat A_0)
		{
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0059;
				case 1:
					goto IL_0063;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					}
					if (false)
					{
					}
					break;
				case 3:
					goto IL_006E;
				}
				if (A_0 != null)
				{
					num = 0;
					continue;
				}
				num = 1;
				continue;
				IL_0059:
				num = 3;
			}
			IL_0063:
			return false;
			IL_006E:
			return A_0.RightToLeft;
		}

		// Token: 0x060071A1 RID: 29089 RVA: 0x005C367C File Offset: 0x005C267C
		internal RectangleF ᜀ(int A_0, PdfStringLayoutResult A_1, PdfFontBase A_2, RectangleF A_3, PdfStringFormat A_4)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				for (;;)
				{
					float num4;
					float num3;
					RectangleF empty;
					float num6;
					float num7;
					switch (num2)
					{
					case 0:
						num2 = 15;
						continue;
					case 1:
						goto IL_0075;
					case 2:
						num2 = 10;
						continue;
					case 3:
						num3 = A_3.Width - num4;
						goto IL_01F4;
					case 4:
						goto IL_00A9;
					case 5:
						if (A_2 == null)
						{
							num2 = 4;
							continue;
						}
						empty = RectangleF.Empty;
						num2 = 6;
						continue;
					case 6:
						if (!A_1.Empty)
						{
							num2 = 0;
							continue;
						}
						return empty;
					case 8:
						return empty;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0179;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 10:
						if (A_0 >= 0)
						{
							num2 = 14;
							continue;
						}
						return empty;
					case 11:
					{
						float width;
						num3 = width - num4;
						goto IL_01F4;
					}
					case 12:
					{
						LineInfo lineInfo;
						if (this.ᜀ(lineInfo, A_3.Width, A_4))
						{
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						num2 = 11;
						continue;
					}
					case 13:
						goto IL_0179;
					case 14:
					{
						LineInfo lineInfo = A_1.Lines[A_0];
						float num5 = this.ᜁ(A_1.ActualSize.Height, A_3.Height, A_4);
						num6 = num5 + A_3.Y + A_1.LineHeight * (float)A_0;
						float width = lineInfo.Width;
						num7 = this.ᜀ(width, A_3.Width, A_4);
						num4 = this.ᜀ(lineInfo, A_4, A_3, A_0 == 0);
						num2 = 13;
						continue;
					}
					case 15:
						if (A_0 < A_1.LineCount)
						{
							num2 = 2;
							continue;
						}
						return empty;
					}
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 5;
					continue;
					IL_0179:
					num7 += ((!this.ᜀ(A_4)) ? num4 : 0f);
					float num8 = A_3.X + num7;
					num2 = 12;
					continue;
					IL_01F4:
					float num9 = num3;
					float lineHeight = A_1.LineHeight;
					empty = new RectangleF(num8, num6, num9, lineHeight);
					num2 = 8;
				}
				IL_0075:
				throw new ArgumentNullException(PdfNamedAction.b("\uf889\ue98bﶍ\ue58fﺑ\ue093", num));
				IL_00A9:
				throw new ArgumentNullException(PdfNamedAction.b("\uec89\ue38b\ue08d\ue48f", num));
			}
			}
		}

		// Token: 0x060071A2 RID: 29090 RVA: 0x005C391C File Offset: 0x005C291C
		internal void ᜀ(RectangleF A_0)
		{
			int num = 2;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			sprᩏ sprᩏ = this.ᜁ.ᜇ();
			sprᩏ.ᜀ(PdfNamedAction.b("쉿삁\ueb83ﺅ", num), spr\u2077.ᜀ(A_0));
		}

		// Token: 0x04005DA9 RID: 23977
		private const int ᜀ = 15;

		// Token: 0x04005DAA RID: 23978
		private sprℂ ᜁ;

		// Token: 0x04005DAB RID: 23979
		private PdfCanvas.ᜀ ᜂ;

		// Token: 0x04005DAC RID: 23980
		private SizeF ᜃ;

		// Token: 0x04005DAD RID: 23981
		private RectangleF ᜄ;

		// Token: 0x04005DAE RID: 23982
		internal bool ᜅ;

		// Token: 0x04005DAF RID: 23983
		private PdfPen ᜆ;

		// Token: 0x04005DB0 RID: 23984
		private PdfBrush ᜇ;

		// Token: 0x04005DB1 RID: 23985
		private PdfFontBase ᜈ;

		// Token: 0x04005DB2 RID: 23986
		private PdfColorSpace ᜉ;

		// Token: 0x04005DB3 RID: 23987
		private bool ᜊ;

		// Token: 0x04005DB4 RID: 23988
		private bool ᜋ;

		// Token: 0x04005DB5 RID: 23989
		private Stack<PdfGraphicsState> ᜌ;

		// Token: 0x04005DB6 RID: 23990
		private spr᱄ ᜍ;

		// Token: 0x04005DB7 RID: 23991
		private TextRenderingMode ᜎ;

		// Token: 0x04005DB8 RID: 23992
		private float ᜏ;

		// Token: 0x04005DB9 RID: 23993
		private float ᜐ;

		// Token: 0x04005DBA RID: 23994
		private float ᜑ;

		// Token: 0x04005DBB RID: 23995
		private Dictionary<PdfCanvas.ᜁ, spr\u2083> \u1712;

		// Token: 0x04005DBC RID: 23996
		private PdfStringFormat \u1713;

		// Token: 0x04005DBD RID: 23997
		private PdfPageLayer \u1714;

		// Token: 0x04005DBE RID: 23998
		private spr\u2154 \u1715;

		// Token: 0x04005DBF RID: 23999
		private PdfStringLayoutResult \u1716;

		// Token: 0x02000EF3 RID: 3827
		// (Invoke) Token: 0x060071A4 RID: 29092
		internal delegate spr\u25C9 ᜀ();

		// Token: 0x02000EF4 RID: 3828
		private struct ᜁ
		{
			// Token: 0x060071A7 RID: 29095 RVA: 0x005C3988 File Offset: 0x005C2988
			internal ᜁ(float A_0, float A_1, PdfBlendMode A_2)
			{
				this.ᜀ = A_0;
				this.ᜁ = A_1;
				this.ᜂ = A_2;
			}

			// Token: 0x060071A8 RID: 29096 RVA: 0x005C39AC File Offset: 0x005C29AC
			public bool ᜀ(object A_0)
			{
				bool flag;
				for (;;)
				{
					flag = false;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							if (A_0 != null)
							{
								num = 2;
								continue;
							}
							return flag;
						case 1:
							if (A_0 is PdfCanvas.ᜁ)
							{
								num = 3;
								continue;
							}
							return flag;
						case 2:
							goto IL_003C;
						case 3:
						{
							PdfCanvas.ᜁ ᜁ = (PdfCanvas.ᜁ)A_0;
							flag = true;
							flag &= this.ᜁ == ᜁ.ᜁ;
							flag &= this.ᜀ == ᜁ.ᜀ;
							flag &= this.ᜂ == ᜁ.ᜂ;
							num = 4;
							continue;
						}
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003C;
							default:
								goto IL_009E;
							}
							break;
						}
						break;
						IL_003C:
						num = 1;
					}
				}
				IL_009E:
				if (false)
				{
				}
				return flag;
			}

			// Token: 0x060071A9 RID: 29097 RVA: 0x005C3A90 File Offset: 0x005C2A90
			public int ᜀ()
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
				return base.GetHashCode();
			}

			// Token: 0x04005DC0 RID: 24000
			internal float ᜀ;

			// Token: 0x04005DC1 RID: 24001
			internal float ᜁ;

			// Token: 0x04005DC2 RID: 24002
			internal PdfBlendMode ᜂ;
		}
	}
}
