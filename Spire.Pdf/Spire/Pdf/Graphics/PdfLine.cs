using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents a line shape.
	/// </summary>
	// Token: 0x02000EE7 RID: 3815
	public class PdfLine : PdfDrawWidget
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="x1">The x1.</param>
		/// <param name="y1">The y1.</param>
		/// <param name="x2">The x2.</param>
		/// <param name="y2">The y2.</param>
		// Token: 0x06007056 RID: 28758 RVA: 0x005B1ACC File Offset: 0x005B0ACC
		public PdfLine(float x1, float y1, float x2, float y2)
		{
			this.ᜀ = x1;
			this.ᜁ = y1;
			this.ᜂ = x2;
			this.ᜃ = y2;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="point1">The point1.</param>
		/// <param name="point2">The point2.</param>
		// Token: 0x06007057 RID: 28759 RVA: 0x005B1AFC File Offset: 0x005B0AFC
		public PdfLine(PointF point1, PointF point2)
			: this(point1.X, point1.Y, point2.X, point2.Y)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="x1">The x1.</param>
		/// <param name="y1">The y1.</param>
		/// <param name="x2">The x2.</param>
		/// <param name="y2">The y2.</param>
		// Token: 0x06007058 RID: 28760 RVA: 0x005B1B2C File Offset: 0x005B0B2C
		public PdfLine(PdfPen pen, float x1, float y1, float x2, float y2)
			: base(pen)
		{
			this.ᜀ = x1;
			this.ᜁ = y1;
			this.ᜂ = x2;
			this.ᜃ = y2;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="pen">The pen.</param>
		/// <param name="point1">The point1.</param>
		/// <param name="point2">The point2.</param>
		// Token: 0x06007059 RID: 28761 RVA: 0x005B1B60 File Offset: 0x005B0B60
		public PdfLine(PdfPen pen, PointF point1, PointF point2)
			: base(pen)
		{
			this.ᜀ = point1.X;
			this.ᜁ = point1.Y;
			this.ᜂ = point2.X;
			this.ᜃ = point2.Y;
		}

		// Token: 0x0600705A RID: 28762 RVA: 0x005B1BA8 File Offset: 0x005B0BA8
		private PdfLine()
		{
		}

		/// <summary>
		/// Gets or sets the x coordinate of the start point.
		/// </summary>
		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x0600705B RID: 28763 RVA: 0x005B1BBC File Offset: 0x005B0BBC
		// (set) Token: 0x0600705C RID: 28764 RVA: 0x005B1C00 File Offset: 0x005B0C00
		public float X1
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
		/// Gets or sets the y coordinate of the start point.
		/// </summary>
		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x0600705D RID: 28765 RVA: 0x005B1C44 File Offset: 0x005B0C44
		// (set) Token: 0x0600705E RID: 28766 RVA: 0x005B1C88 File Offset: 0x005B0C88
		public float Y1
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
		/// Gets or sets the x coordinate of the end point.
		/// </summary>
		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x0600705F RID: 28767 RVA: 0x005B1CCC File Offset: 0x005B0CCC
		// (set) Token: 0x06007060 RID: 28768 RVA: 0x005B1D10 File Offset: 0x005B0D10
		public float X2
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
		/// Gets or sets the y coordinate of the end point.
		/// </summary>
		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06007061 RID: 28769 RVA: 0x005B1D54 File Offset: 0x005B0D54
		// (set) Token: 0x06007062 RID: 28770 RVA: 0x005B1D98 File Offset: 0x005B0D98
		public float Y2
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

		// Token: 0x06007063 RID: 28771 RVA: 0x005B1DDC File Offset: 0x005B0DDC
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
			float num = Math.Min(this.X1, this.X2);
			float num2 = Math.Max(this.X1, this.X2);
			float num3 = Math.Min(this.Y1, this.Y2);
			float num4 = Math.Max(this.Y1, this.Y2);
			RectangleF rectangleF = new RectangleF(num, num3, num2 - num, num4 - num3);
			return rectangleF;
		}

		// Token: 0x06007064 RID: 28772 RVA: 0x005B1E70 File Offset: 0x005B0E70
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 17;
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
					graphics.DrawLine(this.GetPen(), this.X1, this.Y1, this.X2, this.Y2);
					return;
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue88e\ue390\uf292\ue594ﾖ\uf098\uf89a\uee9c", num));
		}

		// Token: 0x04005D4F RID: 23887
		private new float ᜀ;

		// Token: 0x04005D50 RID: 23888
		private float ᜁ;

		// Token: 0x04005D51 RID: 23889
		private byte \u25D8\u0093\u0097\u00AE;

		// Token: 0x04005D52 RID: 23890
		private string \u2593\u009B\u0082\u008F;

		// Token: 0x04005D53 RID: 23891
		private byte[] \u2593\u009D\u0080\u008B;

		// Token: 0x04005D54 RID: 23892
		private long[] \u2593\u00A3\u0086\u0097;

		// Token: 0x04005D55 RID: 23893
		private float ᜂ;

		// Token: 0x04005D56 RID: 23894
		private float ᜃ;
	}
}
