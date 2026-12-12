using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents a set of points connected with lines, could be drawn and filled.
	/// </summary>
	// Token: 0x02000F0C RID: 3852
	public class PdfPolygon : PdfFillElement
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="points">The points.</param>
		// Token: 0x06007221 RID: 29217 RVA: 0x005C73B4 File Offset: 0x005C63B4
		public PdfPolygon(PointF[] points)
		{
			int num = 1;
			base..ctor();
			if (points == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\uee80\uea82\ueb84\uf386愈", num));
			}
			this.Points = points;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="points">The points.</param>
		// Token: 0x06007222 RID: 29218 RVA: 0x005C73F0 File Offset: 0x005C63F0
		public PdfPolygon(PdfPen pen, PointF[] points)
		{
			int num = 5;
			base..ctor(pen);
			if (points == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf382\uea84\uee86\ue788ﾊﺌ", num));
			}
			this.Points = points;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="points">The points.</param>
		// Token: 0x06007223 RID: 29219 RVA: 0x005C7430 File Offset: 0x005C6430
		public PdfPolygon(PdfBrush brush, PointF[] points)
		{
			int num = 7;
			base..ctor(brush);
			if (points == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue886\ue088\ue58a歷ﲎ", num));
			}
			this.Points = points;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="brush">The brush.</param>
		/// <param name="points">The points.</param>
		// Token: 0x06007224 RID: 29220 RVA: 0x005C7470 File Offset: 0x005C6470
		public PdfPolygon(PdfPen pen, PdfBrush brush, PointF[] points)
		{
			int num = 10;
			base..ctor(pen, brush);
			if (points == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf887\ue589\ue58b\ue08d\ue48f\ue191", num));
			}
			this.Points = points;
		}

		// Token: 0x06007225 RID: 29221 RVA: 0x005C74B0 File Offset: 0x005C64B0
		protected PdfPolygon()
		{
			this.ᜀ = new List<PointF>();
		}

		/// <summary>
		/// Gets or sets the points of the polygon.
		/// </summary>
		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06007226 RID: 29222 RVA: 0x005C74D0 File Offset: 0x005C64D0
		// (set) Token: 0x06007227 RID: 29223 RVA: 0x005C755C File Offset: 0x005C655C
		public PointF[] Points
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0055;
					case 2:
						this.ᜀ = new List<PointF>();
						goto IL_004B;
					}
					if (true)
					{
					}
					if (this.ᜀ == null)
					{
						num = 2;
						continue;
					}
					goto IL_0055;
					IL_004B:
					num = 0;
					continue;
					IL_0055:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004B;
					default:
						goto IL_006B;
					}
				}
				IL_006B:
				if (false)
				{
				}
				return this.ᜀ.ToArray();
			}
			set
			{
				int num = 8;
				for (;;)
				{
					IL_0009:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ᜀ = new List<PointF>();
							num2 = 3;
							continue;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								if (this.ᜀ == null)
								{
									num2 = 0;
									continue;
								}
								goto IL_00AE;
							}
							break;
						case 3:
							goto IL_0055;
						case 4:
							goto IL_0038;
						}
						if (value == null)
						{
							num2 = 4;
						}
						else
						{
							num2 = 2;
						}
					}
				}
				IL_0038:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("횅\ue787\ue389\ue28b揄\ue38f", num));
				IL_0055:
				IL_00AE:
				this.ᜀ.Clear();
				this.ᜀ.AddRange(value);
			}
		}

		/// <summary>
		/// Gets a number of the points in the polygon.
		/// </summary>
		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06007228 RID: 29224 RVA: 0x005C7630 File Offset: 0x005C6630
		public int Count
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
				return this.Points.Length;
			}
		}

		/// <summary>
		/// Adds a point to the polygon.
		/// </summary>
		/// <param name="point">The last point of the polygon.</param>
		// Token: 0x06007229 RID: 29225 RVA: 0x005C7674 File Offset: 0x005C6674
		public void AddPoint(PointF point)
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
			this.ᜀ.Add(point);
		}

		// Token: 0x0600722A RID: 29226 RVA: 0x005C76BC File Offset: 0x005C66BC
		protected override RectangleF GetBoundsInternal()
		{
			switch (0)
			{
			default:
			{
				RectangleF empty;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_005F:
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							goto IL_0084;
						case 1:
						{
							int num2;
							PointF[] points;
							if (num2 >= points.Length)
							{
								num = 2;
								continue;
							}
							PointF pointF = points[num2];
							float num3 = Math.Min(num3, pointF.X);
							float num4 = Math.Max(num4, pointF.X);
							float num5 = Math.Min(num5, pointF.Y);
							float num6 = Math.Max(num6, pointF.Y);
							num2++;
							num = 0;
							continue;
						}
						case 2:
						{
							float num3;
							float num4;
							float num5;
							float num6;
							empty = new RectangleF(num3, num5, num4 - num3, num6 - num5);
							num = 3;
							continue;
						}
						case 3:
							return empty;
						case 4:
						{
							PointF[] points = this.Points;
							float num3 = points[0].X;
							float num4 = points[0].X;
							float num5 = points[0].Y;
							float num6 = points[0].Y;
							int num2 = 1;
							num = 5;
							continue;
						}
						case 5:
							goto IL_0084;
						case 6:
							if (this.Points.Length > 0)
							{
								num = 4;
								continue;
							}
							return empty;
						}
						goto IL_0059;
						IL_0084:
						num = 1;
					}
					return empty;
				}
				default:
					if (false)
					{
					}
					break;
				}
				IL_0059:
				empty = RectangleF.Empty;
				goto IL_005F;
			}
			}
		}

		// Token: 0x0600722B RID: 29227 RVA: 0x005C7848 File Offset: 0x005C6848
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 15;
			while (graphics == null)
			{
				if (true)
				{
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
					throw new ArgumentNullException(PdfNamedAction.b("\uea8cﶎ\uf090\ue392ﶔﺖ滛\ue89a", num));
				}
			}
			graphics.DrawPolygon(this.GetPen(), base.Brush, this.Points);
		}

		// Token: 0x04005E41 RID: 24129
		private bool \u2593\u00A5\u00A0\u0098;

		// Token: 0x04005E42 RID: 24130
		private byte[] \u2593\u009D\u0082\u0088;

		// Token: 0x04005E43 RID: 24131
		private bool[] \u25D8\u00A3\u00A4\u008B;

		// Token: 0x04005E44 RID: 24132
		private byte \u25D9\u0087\u00A7\u009C;

		// Token: 0x04005E45 RID: 24133
		private new List<PointF> ᜀ;
	}
}
