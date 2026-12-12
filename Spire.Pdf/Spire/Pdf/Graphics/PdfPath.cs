using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Implements graphics path, which is a sequence of primitive graphics elements.
	/// </summary>
	// Token: 0x02000EDA RID: 3802
	public class PdfPath : PdfFillElement
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006EFE RID: 28414 RVA: 0x005A297C File Offset: 0x005A197C
		public PdfPath()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="points">The points.</param>
		/// <param name="pathTypes">The path types.</param>
		// Token: 0x06006EFF RID: 28415 RVA: 0x005A2998 File Offset: 0x005A1998
		public PdfPath(PointF[] points, byte[] pathTypes)
		{
			this.AddPath(points, pathTypes);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		// Token: 0x06006F00 RID: 28416 RVA: 0x005A29BC File Offset: 0x005A19BC
		public PdfPath(PdfPen pen)
			: base(pen)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006F01 RID: 28417 RVA: 0x005A29D8 File Offset: 0x005A19D8
		public PdfPath(PdfBrush brush)
			: base(brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="fillMode">The fill mode.</param>
		// Token: 0x06006F02 RID: 28418 RVA: 0x005A29F4 File Offset: 0x005A19F4
		public PdfPath(PdfBrush brush, PdfFillMode fillMode)
			: this(brush)
		{
			this.FillMode = fillMode;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="points">The points.</param>
		/// <param name="pathTypes">The path types.</param>
		// Token: 0x06006F03 RID: 28419 RVA: 0x005A2A10 File Offset: 0x005A1A10
		public PdfPath(PdfPen pen, PointF[] points, byte[] pathTypes)
			: base(pen)
		{
			this.AddPath(points, pathTypes);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="fillMode">The fill mode.</param>
		/// <param name="points">The points.</param>
		/// <param name="pathTypes">The path types.</param>
		// Token: 0x06006F04 RID: 28420 RVA: 0x005A2A34 File Offset: 0x005A1A34
		public PdfPath(PdfBrush brush, PdfFillMode fillMode, PointF[] points, byte[] pathTypes)
			: base(brush)
		{
			this.AddPath(points, pathTypes);
			this.FillMode = fillMode;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="fillMode">The fill mode.</param>
		// Token: 0x06006F05 RID: 28421 RVA: 0x005A2A60 File Offset: 0x005A1A60
		public PdfPath(PdfPen pen, PdfBrush brush, PdfFillMode fillMode)
			: base(pen, brush)
		{
			this.FillMode = fillMode;
		}

		/// <summary>
		/// Gets or sets the fill mode.
		/// </summary>
		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06006F06 RID: 28422 RVA: 0x005A2A84 File Offset: 0x005A1A84
		// (set) Token: 0x06006F07 RID: 28423 RVA: 0x005A2AC8 File Offset: 0x005A1AC8
		public PdfFillMode FillMode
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

		/// <summary>
		/// Gets the path points.
		/// </summary>
		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06006F08 RID: 28424 RVA: 0x005A2B0C File Offset: 0x005A1B0C
		public PointF[] PathPoints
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
				return this.Points.ToArray();
			}
		}

		/// <summary>
		/// Gets the path point types.
		/// </summary>
		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06006F09 RID: 28425 RVA: 0x005A2B54 File Offset: 0x005A1B54
		public byte[] PathTypes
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
				return this.Types.ToArray();
			}
		}

		/// <summary>
		/// Gets the point count.
		/// </summary>
		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06006F0A RID: 28426 RVA: 0x005A2B9C File Offset: 0x005A1B9C
		public int PointCount
		{
			get
			{
				int num;
				for (;;)
				{
					num = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num;
					default:
					{
						if (false)
						{
						}
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (this.ᜀ != null)
								{
									num2 = 1;
									continue;
								}
								return num;
							case 1:
								if (true)
								{
								}
								num = this.ᜀ.Count;
								num2 = 2;
								continue;
							case 2:
								return num;
							}
							break;
						}
						break;
					}
					}
				}
				return num;
			}
		}

		/// <summary>
		/// Gets the last point.
		/// </summary>
		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06006F0B RID: 28427 RVA: 0x005A2C20 File Offset: 0x005A1C20
		public PointF LastPoint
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
				return this.GetLastPoint();
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06006F0C RID: 28428 RVA: 0x005A2C64 File Offset: 0x005A1C64
		internal List<PointF> Points
		{
			get
			{
				for (;;)
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.ᜀ = new List<PointF>();
							num = 2;
							continue;
						case 2:
							goto IL_0049;
						}
						if (true)
						{
						}
						if (this.ᜀ != null)
						{
							break;
						}
						num = 0;
					}
					IL_004B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0061;
					}
					IL_0049:
					goto IL_004B;
				}
				IL_0061:
				if (false)
				{
				}
				return this.ᜀ;
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06006F0D RID: 28429 RVA: 0x005A2CE8 File Offset: 0x005A1CE8
		internal List<byte> Types
		{
			get
			{
				for (;;)
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.ᜁ = new List<byte>();
							if (true)
							{
							}
							num = 2;
							continue;
						case 2:
							goto IL_0049;
						}
						if (this.ᜁ != null)
						{
							break;
						}
						num = 0;
					}
					IL_004B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0061;
					}
					IL_0049:
					goto IL_004B;
				}
				IL_0061:
				if (false)
				{
				}
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Adds an arc.
		/// </summary>
		/// <param name="rectangle">The boundaries of the arc.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06006F0E RID: 28430 RVA: 0x005A2D6C File Offset: 0x005A1D6C
		public void AddArc(RectangleF rectangle, float startAngle, float sweepAngle)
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
			this.AddArc(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Adds an arc.
		/// </summary>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06006F0F RID: 28431 RVA: 0x005A2DCC File Offset: 0x005A1DCC
		public void AddArc(float x, float y, float width, float height, float startAngle, float sweepAngle)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					List<float[]> list = PdfCanvas.ᜁ(x, y, x + width, y + height, startAngle, sweepAngle);
					List<float> list2 = new List<float>(8);
					int num = 0;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							goto IL_004E;
						case 2:
							goto IL_0057;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0057;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								goto IL_004E;
							}
							break;
						}
						break;
						IL_004E:
						num2 = 2;
						continue;
						IL_0057:
						if (num >= list.Count)
						{
							num2 = 0;
						}
						else
						{
							float[] array = list[num];
							list2.Clear();
							list2.AddRange(array);
							this.ᜀ(list2, PathPointType.Bezier);
							num++;
							num2 = 3;
						}
					}
				}
				return;
			}
		}

		/// <summary>
		/// Adds a bezier curve.
		/// </summary>
		/// <param name="startPoint">The start point.</param>
		/// <param name="firstControlPoint">The first control point.</param>
		/// <param name="secondControlPoint">The second control point.</param>
		/// <param name="endPoint">The end point.</param>
		// Token: 0x06006F10 RID: 28432 RVA: 0x005A2EA4 File Offset: 0x005A1EA4
		public void AddBezier(PointF startPoint, PointF firstControlPoint, PointF secondControlPoint, PointF endPoint)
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
			this.AddBezier(startPoint.X, startPoint.Y, firstControlPoint.X, firstControlPoint.Y, secondControlPoint.X, secondControlPoint.Y, endPoint.X, endPoint.Y);
		}

		/// <summary>
		/// Adds a bezier curve.
		/// </summary>
		/// <param name="startPointX">The start point X.</param>
		/// <param name="startPointY">The start point Y.</param>
		/// <param name="firstControlPointX">The first control point X.</param>
		/// <param name="firstControlPointY">The first control point Y.</param>
		/// <param name="secondControlPointX">The second control point X.</param>
		/// <param name="secondControlPointY">The second control point Y.</param>
		/// <param name="endPointX">The end point X.</param>
		/// <param name="endPointY">The end point Y.</param>
		// Token: 0x06006F11 RID: 28433 RVA: 0x005A2F20 File Offset: 0x005A1F20
		public void AddBezier(float startPointX, float startPointY, float firstControlPointX, float firstControlPointY, float secondControlPointX, float secondControlPointY, float endPointX, float endPointY)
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
			this.ᜀ(new List<float>(8) { startPointX, startPointY, firstControlPointX, firstControlPointY, secondControlPointX, secondControlPointY, endPointX, endPointY }, PathPointType.Bezier);
		}

		/// <summary>
		/// Adds an ellipse.
		/// </summary>
		/// <param name="rectangle">The boundaries of the ellipse.</param>
		// Token: 0x06006F12 RID: 28434 RVA: 0x005A2FA8 File Offset: 0x005A1FA8
		public void AddEllipse(RectangleF rectangle)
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
			this.AddEllipse(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
		}

		/// <summary>
		/// Adds an ellipse.
		/// </summary>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06006F13 RID: 28435 RVA: 0x005A3008 File Offset: 0x005A2008
		public void AddEllipse(float x, float y, float width, float height)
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
			this.StartFigure();
			this.AddArc(x, y, width, height, 0f, 360f);
			this.CloseFigure();
		}

		/// <summary>
		/// Adds a line.
		/// </summary>
		/// <param name="point1">The point1.</param>
		/// <param name="point2">The point2.</param>
		// Token: 0x06006F14 RID: 28436 RVA: 0x005A3064 File Offset: 0x005A2064
		public void AddLine(PointF point1, PointF point2)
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
			this.AddLine(point1.X, point1.Y, point2.X, point2.Y);
		}

		/// <summary>
		/// Adds a line.
		/// </summary>
		/// <param name="x1">The x1.</param>
		/// <param name="y1">The y1.</param>
		/// <param name="x2">The x2.</param>
		/// <param name="y2">The y2.</param>
		// Token: 0x06006F15 RID: 28437 RVA: 0x005A30C4 File Offset: 0x005A20C4
		public void AddLine(float x1, float y1, float x2, float y2)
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
			this.ᜀ(new List<float>(4) { x1, y1, x2, y2 }, PathPointType.Line);
		}

		/// <summary>
		/// Appends the path specified to this one.
		/// </summary>
		/// <param name="path">The path, which should be appended.</param>
		// Token: 0x06006F16 RID: 28438 RVA: 0x005A312C File Offset: 0x005A212C
		public void AddPath(PdfPath path)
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
			this.AddPath(path.PathPoints, path.PathTypes);
		}

		/// <summary>
		/// Appends the path specified by the points and their types to this one.
		/// </summary>
		/// <param name="pathPoints">The points.</param>
		/// <param name="pathTypes">The path point types.</param>
		// Token: 0x06006F17 RID: 28439 RVA: 0x005A317C File Offset: 0x005A217C
		public void AddPath(PointF[] pathPoints, byte[] pathTypes)
		{
			int num = 15;
			int num2 = 1;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0060;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0062;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					if (num3 != pathTypes.Length)
					{
						num2 = 3;
						continue;
					}
					goto IL_00DF;
				case 3:
					goto IL_007C;
				case 4:
					if (pathTypes == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0062;
				case 5:
					goto IL_00D3;
				}
				if (pathPoints == null)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				num2 = 4;
				continue;
				IL_0062:
				num3 = pathPoints.Length;
				num2 = 2;
			}
			IL_0060:
			throw new ArgumentNullException(PdfNamedAction.b("ﶌ\uee8e\ue590ﮒ얔\uf896\uf098\uf59a\ue99c\uec9e", num));
			IL_007C:
			throw new ArgumentException(PdfNamedAction.b("\ud98c\ue78e\uf490뎒\uf494\ue596ﺘ\uee9a\uf09c爵쾠힢薤욦\udba8\ud9aa첬횮슰鎲운\udfb6횸캺톼\udbbe\ue1c0ꇂꃄ\ue7c6ꛈ귊\uedcc\uaaceꃐꛒ듔믖律럚룜뇞蛠韢跤짦", num));
			IL_00D3:
			throw new ArgumentNullException(PdfNamedAction.b("ﶌ\uee8e\ue590ﮒ솔\uee96\ue998ﺚ\uee9c", num));
			IL_00DF:
			this.Points.AddRange(pathPoints);
			this.Types.AddRange(pathTypes);
		}

		/// <summary>
		/// Appends the pie to this path.
		/// </summary>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06006F18 RID: 28440 RVA: 0x005A3280 File Offset: 0x005A2280
		public void AddPie(RectangleF rectangle, float startAngle, float sweepAngle)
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
			this.AddPie(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Appends the pie to this path.
		/// </summary>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <param name="startAngle">The start angle.</param>
		/// <param name="sweepAngle">The sweep angle.</param>
		// Token: 0x06006F19 RID: 28441 RVA: 0x005A32E0 File Offset: 0x005A22E0
		public void AddPie(float x, float y, float width, float height, float startAngle, float sweepAngle)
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
			this.StartFigure();
			this.AddArc(x, y, width, height, startAngle, sweepAngle);
			this.ᜀ(new PointF(x + width / 2f, y + height / 2f), PathPointType.Line);
			this.CloseFigure();
		}

		/// <summary>
		/// Append the closed polygon to this path.
		/// </summary>
		/// <param name="points">The points of the polygon.</param>
		// Token: 0x06006F1A RID: 28442 RVA: 0x005A3358 File Offset: 0x005A2358
		public void AddPolygon(PointF[] points)
		{
			switch (0)
			{
			default:
			{
				List<float> list;
				for (;;)
				{
					int num = points.Length * 2;
					list = new List<float>(num);
					this.StartFigure();
					int num2 = 0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_004A;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0053;
							default:
								if (false)
								{
								}
								goto IL_004A;
							}
							break;
						case 2:
							goto IL_0063;
						case 3:
							goto IL_0053;
						}
						break;
						IL_004A:
						num3 = 3;
						continue;
						IL_0053:
						if (num2 >= points.Length)
						{
							num3 = 2;
						}
						else
						{
							if (true)
							{
							}
							PointF pointF = points[num2];
							list.Add(pointF.X);
							list.Add(pointF.Y);
							num2++;
							num3 = 1;
						}
					}
				}
				IL_0063:
				this.ᜀ(list, PathPointType.Line);
				this.CloseFigure();
				return;
			}
			}
		}

		/// <summary>
		/// Appends the rectangle to this path.
		/// </summary>
		/// <param name="rectangle">The rectangle.</param>
		// Token: 0x06006F1B RID: 28443 RVA: 0x005A3448 File Offset: 0x005A2448
		public void AddRectangle(RectangleF rectangle)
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
			this.AddRectangle(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
		}

		/// <summary>
		/// Appends the rectangle to this path.
		/// </summary>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06006F1C RID: 28444 RVA: 0x005A34A8 File Offset: 0x005A24A8
		public void AddRectangle(float x, float y, float width, float height)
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
			List<float> list = new List<float>();
			this.StartFigure();
			list.Add(x);
			list.Add(y);
			list.Add(x + width);
			list.Add(y);
			list.Add(x + width);
			list.Add(y + height);
			list.Add(x);
			list.Add(y + height);
			this.ᜀ(list, PathPointType.Line);
			this.CloseFigure();
		}

		/// <summary>
		/// Starts a new figure.
		/// </summary>
		/// <remarks>The next added primitive will start a new figure.</remarks>
		// Token: 0x06006F1D RID: 28445 RVA: 0x005A3540 File Offset: 0x005A2540
		public void StartFigure()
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
			this.ᜂ = true;
		}

		/// <summary>
		/// Closes the last figure.
		/// </summary>
		// Token: 0x06006F1E RID: 28446 RVA: 0x005A3584 File Offset: 0x005A2584
		public void CloseFigure()
		{
			for (;;)
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.ᜀ(this.PointCount - 1);
						num = 2;
						continue;
					case 2:
						goto IL_0045;
					}
					if (this.PointCount <= 0)
					{
						break;
					}
					num = 1;
				}
				IL_0047:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_005D;
				}
				IL_0045:
				goto IL_0047;
			}
			IL_005D:
			if (false)
			{
			}
			if (true)
			{
			}
			this.StartFigure();
		}

		/// <summary>
		/// Closes all non-closed figures.
		/// </summary>
		// Token: 0x06006F1F RID: 28447 RVA: 0x005A360C File Offset: 0x005A260C
		public void CloseAllFigures()
		{
			for (;;)
			{
				int num = 0;
				int count = this.ᜁ.Count;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_004E;
					case 1:
						return;
					case 2:
						num2 = 4;
						continue;
					case 3:
						this.ᜀ(num - 1);
						num2 = 0;
						continue;
					case 4:
					{
						if (true)
						{
						}
						PathPointType pathPointType;
						if (pathPointType == PathPointType.Start)
						{
							num2 = 3;
							continue;
						}
						goto IL_004E;
					}
					case 5:
						goto IL_00B3;
					case 6:
						if (num < count)
						{
							PathPointType pathPointType = (PathPointType)this.Types[num];
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 7;
								continue;
							}
						}
						num2 = 1;
						continue;
					case 7:
						if (num != 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_004E;
					case 8:
						goto IL_00B3;
					}
					break;
					IL_004E:
					num++;
					num2 = 5;
					continue;
					IL_00B3:
					num2 = 6;
				}
			}
		}

		/// <summary>
		/// Gets the last point.
		/// </summary>
		/// <returns>The last point.</returns>
		// Token: 0x06006F20 RID: 28448 RVA: 0x005A3714 File Offset: 0x005A2714
		public PointF GetLastPoint()
		{
			PointF pointF;
			for (;;)
			{
				pointF = PointF.Empty;
				int pointCount = this.PointCount;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜀ != null)
						{
							num = 1;
							continue;
						}
						return pointF;
					case 1:
						pointF = this.ᜀ[pointCount - 1];
						num = 4;
						continue;
					case 2:
						goto IL_003B;
					case 3:
						num = 0;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003B;
						default:
							goto IL_007E;
						}
						break;
					}
					break;
					IL_003B:
					if (true)
					{
					}
					if (pointCount <= 0)
					{
						return pointF;
					}
					num = 3;
				}
			}
			IL_007E:
			if (false)
			{
			}
			return pointF;
		}

		// Token: 0x06006F21 RID: 28449 RVA: 0x005A37C8 File Offset: 0x005A27C8
		protected override RectangleF GetBoundsInternal()
		{
			switch (0)
			{
			default:
			{
				PointF empty;
				PointF empty2;
				for (;;)
				{
					empty = PointF.Empty;
					empty2 = PointF.Empty;
					PointF[] pathPoints = this.PathPoints;
					int num = 0;
					int num2 = pathPoints.Length;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_004C;
						case 1:
							goto IL_0063;
						case 2:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0055;
							default:
								if (false)
								{
								}
								goto IL_004C;
							}
							break;
						case 3:
							goto IL_0055;
						}
						break;
						IL_004C:
						num3 = 3;
						continue;
						IL_0055:
						if (num >= num2)
						{
							num3 = 1;
						}
						else
						{
							PointF pointF = pathPoints[num];
							empty.X = Math.Min(pointF.X, empty.X);
							empty.Y = Math.Min(pointF.Y, empty.Y);
							empty2.X = Math.Max(pointF.X, empty.X);
							empty2.Y = Math.Max(pointF.Y, empty.Y);
							num++;
							num3 = 2;
						}
					}
				}
				IL_0063:
				RectangleF rectangleF = new RectangleF(empty.X, empty.Y, empty2.X - empty.X, empty2.Y - empty.Y);
				return rectangleF;
			}
			}
		}

		// Token: 0x06006F22 RID: 28450 RVA: 0x005A392C File Offset: 0x005A292C
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 10;
			while (graphics != null)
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
					graphics.DrawPath(this.GetPen(), base.Brush, this);
					return;
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uef87\uf889\ued8bﺍ\uf88fﮑ\uf793\ue595", num));
		}

		// Token: 0x06006F23 RID: 28451 RVA: 0x005A399C File Offset: 0x005A299C
		private void ᜀ(List<float> A_0, PathPointType A_1)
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
			this.ᜀ(A_0, A_1, 0, A_0.Count);
		}

		// Token: 0x06006F24 RID: 28452 RVA: 0x005A39E8 File Offset: 0x005A29E8
		private void ᜀ(List<float> A_0, PathPointType A_1, int A_2, int A_3)
		{
			for (;;)
			{
				IL_0044:
				if (true)
				{
				}
				int num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00EC:
					goto IL_0139;
				default:
					if (false)
					{
					}
					num = A_2;
					num2 = 5;
					break;
				}
				for (;;)
				{
					IL_0002:
					PointF pointF;
					switch (num2)
					{
					case 0:
						goto IL_00EC;
					case 1:
						num2 = 4;
						continue;
					case 2:
						if (this.ᜂ)
						{
							num2 = 9;
							continue;
						}
						num2 = 12;
						continue;
					case 3:
						if (num >= A_3)
						{
							num2 = 6;
							continue;
						}
						pointF = new PointF(A_0[num], A_0[num + 1]);
						num2 = 11;
						continue;
					case 4:
						if (this.PointCount > 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_0156;
					case 5:
						goto IL_0072;
					case 6:
						return;
					case 7:
						this.ᜀ(pointF, PathPointType.Line);
						num2 = 14;
						continue;
					case 8:
						goto IL_00D9;
					case 9:
						goto IL_0156;
					case 10:
						num2 = 2;
						continue;
					case 11:
						if (num == A_2)
						{
							num2 = 1;
							continue;
						}
						this.ᜀ(pointF, A_1);
						num2 = 13;
						continue;
					case 12:
						if (pointF != this.LastPoint)
						{
							num2 = 7;
							continue;
						}
						goto IL_00D9;
					case 13:
						goto IL_00D9;
					case 14:
						goto IL_00D9;
					}
					goto IL_0044;
					IL_00D9:
					num++;
					num++;
					num2 = 0;
					continue;
					IL_0156:
					this.ᜀ(pointF, PathPointType.Start);
					this.ᜂ = false;
					num2 = 8;
				}
				IL_0072:
				IL_0139:
				num2 = 3;
				goto IL_0002;
			}
		}

		// Token: 0x06006F25 RID: 28453 RVA: 0x005A3B98 File Offset: 0x005A2B98
		private void ᜀ(PointF A_0, PathPointType A_1)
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
			this.Points.Add(A_0);
			this.Types.Add((byte)A_1);
		}

		// Token: 0x06006F26 RID: 28454 RVA: 0x005A3BEC File Offset: 0x005A2BEC
		private void ᜀ(int A_0)
		{
			if (A_0 < 0)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003A;
				}
				if (false)
				{
				}
				throw new IndexOutOfRangeException();
			}
			IL_003A:
			PathPointType pathPointType = (PathPointType)this.Types[A_0];
			pathPointType |= PathPointType.CloseSubpath;
			this.Types[A_0] = (byte)pathPointType;
		}

		// Token: 0x04005CFA RID: 23802
		private new List<PointF> ᜀ;

		// Token: 0x04005CFB RID: 23803
		private float[] \u2609\u00A4\u00AB\u00AD;

		// Token: 0x04005CFC RID: 23804
		private List<byte> ᜁ;

		// Token: 0x04005CFD RID: 23805
		private bool ᜂ = true;

		// Token: 0x04005CFE RID: 23806
		private PdfFillMode ᜃ;
	}
}
