using System;
using System.Drawing;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents an area bound by a rectangle.
	/// </summary>
	// Token: 0x02000F07 RID: 3847
	public abstract class PdfRectangleArea : PdfFillElement
	{
		// Token: 0x060071DF RID: 29151 RVA: 0x005C67E4 File Offset: 0x005C57E4
		protected PdfRectangleArea()
		{
		}

		// Token: 0x060071E0 RID: 29152 RVA: 0x005C67F8 File Offset: 0x005C57F8
		protected PdfRectangleArea(float x, float y, float width, float height)
			: this()
		{
			this.ᜀ = new RectangleF(x, y, width, height);
		}

		// Token: 0x060071E1 RID: 29153 RVA: 0x005C681C File Offset: 0x005C581C
		protected PdfRectangleArea(RectangleF rectangle)
			: this()
		{
			this.ᜀ = rectangle;
		}

		// Token: 0x060071E2 RID: 29154 RVA: 0x005C6838 File Offset: 0x005C5838
		protected PdfRectangleArea(PdfPen pen, PdfBrush brush, float x, float y, float width, float height)
			: base(pen, brush)
		{
			this.ᜀ = new RectangleF(x, y, width, height);
		}

		// Token: 0x060071E3 RID: 29155 RVA: 0x005C6860 File Offset: 0x005C5860
		protected PdfRectangleArea(PdfPen pen, PdfBrush brush, RectangleF rectangle)
			: base(pen, brush)
		{
			this.ᜀ = rectangle;
		}

		/// <summary>
		/// Gets or sets the X co-ordinate of the upper-left corner of this the element.
		/// </summary>
		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060071E4 RID: 29156 RVA: 0x005C687C File Offset: 0x005C587C
		// (set) Token: 0x060071E5 RID: 29157 RVA: 0x005C68C4 File Offset: 0x005C58C4
		public float X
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
				return this.ᜀ.X;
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
				this.ᜀ.X = value;
			}
		}

		/// <summary>
		/// Gets or sets the Y co-ordinate of the upper-left corner of this the element.
		/// </summary>
		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060071E6 RID: 29158 RVA: 0x005C690C File Offset: 0x005C590C
		// (set) Token: 0x060071E7 RID: 29159 RVA: 0x005C6954 File Offset: 0x005C5954
		public float Y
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
				return this.ᜀ.Y;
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
				this.ᜀ.Y = value;
			}
		}

		/// <summary>
		/// Gets or sets the width of this element.
		/// </summary>
		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060071E8 RID: 29160 RVA: 0x005C699C File Offset: 0x005C599C
		// (set) Token: 0x060071E9 RID: 29161 RVA: 0x005C69E4 File Offset: 0x005C59E4
		public float Width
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
				return this.ᜀ.Width;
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
				this.ᜀ.Width = value;
			}
		}

		/// <summary>
		/// Gets or sets the height of this element.
		/// </summary>
		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060071EA RID: 29162 RVA: 0x005C6A2C File Offset: 0x005C5A2C
		// (set) Token: 0x060071EB RID: 29163 RVA: 0x005C6A74 File Offset: 0x005C5A74
		public float Height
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
				return this.ᜀ.Height;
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
				this.ᜀ.Height = value;
			}
		}

		/// <summary>
		/// Gets or sets the size of this element.
		/// </summary>
		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060071EC RID: 29164 RVA: 0x005C6ABC File Offset: 0x005C5ABC
		// (set) Token: 0x060071ED RID: 29165 RVA: 0x005C6B04 File Offset: 0x005C5B04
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
				return this.ᜀ.Size;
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
				this.ᜀ.Size = value;
			}
		}

		/// <summary>
		/// Gets or sets bounds of this element.
		/// </summary>
		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060071EE RID: 29166 RVA: 0x005C6B4C File Offset: 0x005C5B4C
		// (set) Token: 0x060071EF RID: 29167 RVA: 0x005C6B90 File Offset: 0x005C5B90
		public RectangleF Bounds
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

		// Token: 0x060071F0 RID: 29168 RVA: 0x005C6BD4 File Offset: 0x005C5BD4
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
			return this.Bounds;
		}

		// Token: 0x04005E3C RID: 24124
		private string \u2593\u00A4\u007F\u0092;

		// Token: 0x04005E3D RID: 24125
		private new RectangleF ᜀ;
	}
}
