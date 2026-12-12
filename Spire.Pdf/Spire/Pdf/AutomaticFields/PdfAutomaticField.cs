using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents a fields which is calculated before the document saves.
	/// </summary>
	// Token: 0x02000EAF RID: 3759
	public abstract class PdfAutomaticField : PdfGraphicsWidget
	{
		// Token: 0x06006DFC RID: 28156 RVA: 0x00593B68 File Offset: 0x00592B68
		protected PdfAutomaticField()
		{
		}

		// Token: 0x06006DFD RID: 28157 RVA: 0x00593B94 File Offset: 0x00592B94
		protected PdfAutomaticField(PdfFontBase font)
		{
			this.Font = font;
		}

		// Token: 0x06006DFE RID: 28158 RVA: 0x00593BC4 File Offset: 0x00592BC4
		protected PdfAutomaticField(PdfFontBase font, PdfBrush brush)
		{
			this.Font = font;
			this.Brush = brush;
		}

		// Token: 0x06006DFF RID: 28159 RVA: 0x00593BFC File Offset: 0x00592BFC
		protected PdfAutomaticField(PdfFontBase font, RectangleF bounds)
		{
			this.Font = font;
			this.Bounds = bounds;
		}

		/// <summary>
		/// Gets or sets the bounds of the field.
		/// </summary>
		/// <value>The bounds value.</value>
		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06006E00 RID: 28160 RVA: 0x00593C34 File Offset: 0x00592C34
		// (set) Token: 0x06006E01 RID: 28161 RVA: 0x00593C78 File Offset: 0x00592C78
		public RectangleF Bounds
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
		/// Gets or sets the size of the field.
		/// </summary>
		/// <value>The size of the field.</value>
		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06006E02 RID: 28162 RVA: 0x00593CBC File Offset: 0x00592CBC
		// (set) Token: 0x06006E03 RID: 28163 RVA: 0x00593D04 File Offset: 0x00592D04
		public SizeF Size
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
		/// Gets or sets the location of the field.
		/// </summary>
		/// <value>The location.</value>
		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06006E04 RID: 28164 RVA: 0x00593D4C File Offset: 0x00592D4C
		// (set) Token: 0x06006E05 RID: 28165 RVA: 0x00593D94 File Offset: 0x00592D94
		public PointF Location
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
				return this.ᜀ.Location;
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
				this.ᜀ.Location = value;
			}
		}

		/// <summary>
		/// Gets or sets the font.
		/// </summary>
		/// <value>The font.</value>
		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06006E06 RID: 28166 RVA: 0x00593DDC File Offset: 0x00592DDC
		// (set) Token: 0x06006E07 RID: 28167 RVA: 0x00593E20 File Offset: 0x00592E20
		public PdfFontBase Font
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
			set
			{
				int num = 6;
				if (value != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000E;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					this.ᜁ = value;
					return;
				}
				IL_000E:
				throw new ArgumentNullException(PdfNamedAction.b("슃\ue985\ue687ﺉ", num));
			}
		}

		/// <summary>
		/// Gets or sets the brush.
		/// </summary>
		/// <value>The brush.</value>
		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06006E08 RID: 28168 RVA: 0x00593E84 File Offset: 0x00592E84
		// (set) Token: 0x06006E09 RID: 28169 RVA: 0x00593EC8 File Offset: 0x00592EC8
		public PdfBrush Brush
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
				int num = 19;
				if (value != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000E;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					this.ᜂ = value;
					return;
				}
				IL_000E:
				throw new ArgumentNullException(PdfNamedAction.b("펐\ue192\ue094\ue496\uf198", num));
			}
		}

		/// <summary>
		/// Gets or sets the pen.
		/// </summary>
		/// <value>The pen.</value>
		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06006E0A RID: 28170 RVA: 0x00593F2C File Offset: 0x00592F2C
		// (set) Token: 0x06006E0B RID: 28171 RVA: 0x00593F70 File Offset: 0x00592F70
		public PdfPen Pen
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
		/// Gets or sets the string format.
		/// </summary>
		/// <value>The string format.</value>
		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06006E0C RID: 28172 RVA: 0x00593FB4 File Offset: 0x00592FB4
		// (set) Token: 0x06006E0D RID: 28173 RVA: 0x00593FF8 File Offset: 0x00592FF8
		public PdfStringFormat StringFormat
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
				return this.ᜄ;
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
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Draws an element on the Graphics.
		/// </summary>
		/// <param name="graphics">Graphics context where the element should be printed.</param>
		/// <param name="x">X co-ordinate of the element.</param>
		/// <param name="y">Y co-ordinate of the element.</param>
		/// <exclude />
		// Token: 0x06006E0E RID: 28174 RVA: 0x0059403C File Offset: 0x0059303C
		public override void Draw(PdfCanvas graphics, float x, float y)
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
			base.Draw(graphics, x, y);
			graphics.AutomaticFields.ᜀ(new spr\u23F9(this, new PointF(x, y)));
		}

		// Token: 0x06006E0F RID: 28175
		protected internal abstract string GetValue(PdfCanvas graphics);

		// Token: 0x06006E10 RID: 28176 RVA: 0x0059409C File Offset: 0x0059309C
		protected internal virtual void PerformDraw(PdfCanvas graphics, PointF location, float scalingX, float scalingY)
		{
			for (;;)
			{
				RectangleF bounds = this.Bounds;
				int num = 4;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
					{
						RectangleF bounds2 = this.Bounds;
						num = 1;
						continue;
					}
					case 1:
					{
						RectangleF bounds2;
						if (bounds2.Width == 0f)
						{
							goto IL_00BA;
						}
						return;
					}
					case 2:
						return;
					case 3:
						goto IL_0067;
					case 4:
						if (bounds.Height == 0f)
						{
							goto IL_0067;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BA;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					break;
					IL_0067:
					string value = this.GetValue(graphics);
					this.ᜅ = this.GetFont().MeasureString(value, this.Size, this.StringFormat);
					num = 2;
					continue;
					IL_00BA:
					num = 3;
				}
			}
		}

		// Token: 0x06006E11 RID: 28177 RVA: 0x0059417C File Offset: 0x0059317C
		protected SizeF GetSize()
		{
			for (;;)
			{
				RectangleF bounds = this.Bounds;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_009C;
					case 1:
					{
						if (true)
						{
						}
						RectangleF bounds2;
						if (bounds2.Width == 0f)
						{
							num = 0;
							continue;
						}
						goto IL_009E;
					}
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0031;
						default:
						{
							if (false)
							{
							}
							RectangleF bounds2 = this.Bounds;
							num = 1;
							continue;
						}
						}
						break;
					case 3:
						goto IL_0031;
					}
					break;
					IL_0031:
					if (bounds.Height == 0f)
					{
						goto IL_0049;
					}
					num = 2;
				}
			}
			IL_0049:
			return this.ᜅ;
			IL_009C:
			goto IL_0049;
			IL_009E:
			return this.Size;
		}

		// Token: 0x06006E12 RID: 28178 RVA: 0x00594230 File Offset: 0x00593230
		protected override void DrawInternal(PdfCanvas graphics)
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

		// Token: 0x06006E13 RID: 28179 RVA: 0x0059426C File Offset: 0x0059326C
		protected PdfBrush GetBrush()
		{
			if (this.ᜂ == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_000A;
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return PdfBrushes.Black;
			}
			IL_000A:
			return this.ᜂ;
		}

		// Token: 0x06006E14 RID: 28180 RVA: 0x005942C0 File Offset: 0x005932C0
		protected PdfFontBase GetFont()
		{
			if (this.ᜁ != null)
			{
				if (true)
				{
				}
			}
			else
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
					return PdfNewDocument.DefaultFont;
				}
			}
			return this.ᜁ;
		}

		// Token: 0x04005BB3 RID: 23475
		private RectangleF ᜀ = RectangleF.Empty;

		// Token: 0x04005BB4 RID: 23476
		private float[] \u2609\u008B\u009A\u0098;

		// Token: 0x04005BB5 RID: 23477
		private float[] \u25D8\u0087\u00A5\u00A8;

		// Token: 0x04005BB6 RID: 23478
		private PdfFontBase ᜁ;

		// Token: 0x04005BB7 RID: 23479
		private PdfBrush ᜂ;

		// Token: 0x04005BB8 RID: 23480
		private PdfPen ᜃ;

		// Token: 0x04005BB9 RID: 23481
		private PdfStringFormat ᜄ;

		// Token: 0x04005BBA RID: 23482
		private SizeF ᜅ = SizeF.Empty;
	}
}
