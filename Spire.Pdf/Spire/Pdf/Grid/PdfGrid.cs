using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Grid
{
	// Token: 0x02000172 RID: 370
	public class PdfGrid : PdfLayoutWidget
	{
		/// <summary>
		/// Gets the headers.
		/// </summary>
		/// <value>The headers.</value>
		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x000B7958 File Offset: 0x000B6958
		public PdfGridHeaderCollection Headers
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ = new PdfGridHeaderCollection(this);
						num = 1;
						continue;
					case 1:
						goto IL_004A;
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
				IL_004A:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004A;
				default:
					if (false)
					{
					}
					return this.ᜀ;
				}
			}
		}

		/// <summary>
		/// Gets the rows.
		/// </summary>
		/// <value>The rows.</value>
		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x000B79E0 File Offset: 0x000B69E0
		public PdfGridRowCollection Rows
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ = new PdfGridRowCollection(this);
						num = 1;
						continue;
					case 1:
						goto IL_004A;
					}
					if (true)
					{
					}
					if (this.ᜁ != null)
					{
						break;
					}
					num = 0;
				}
				IL_004A:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004A;
				default:
					if (false)
					{
					}
					return this.ᜁ;
				}
			}
		}

		/// <summary>
		/// Gets or sets the data source.
		/// </summary>
		/// <value>The data source.</value>
		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x000B7A68 File Offset: 0x000B6A68
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x000B7AAC File Offset: 0x000B6AAC
		public object DataSource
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
				return this.ᜂ;
			}
			set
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
							return;
						case 2:
							num = 3;
							continue;
						case 3:
							if (value != this.ᜂ)
							{
								num = 4;
								continue;
							}
							return;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								this.ᜂ = value;
								this.Columns.ᜂ();
								this.ᜂ();
								num = 0;
								continue;
							}
							break;
						}
						if (value == null)
						{
							return;
						}
						num = 2;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the data member.
		/// </summary>
		/// <value>The data member.</value>
		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x000B7B58 File Offset: 0x000B6B58
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x000B7B9C File Offset: 0x000B6B9C
		public string DataMember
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
				for (;;)
				{
					IL_0000:
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 1:
							return;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								goto IL_0043;
							}
							break;
						case 3:
							if (this.ᜃ != value)
							{
								num = 2;
								continue;
							}
							return;
						}
						if (value == null)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						IL_0043:
						this.ᜃ = value;
						this.ᜂ();
						num = 1;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the style.
		/// </summary>
		/// <value>The style.</value>
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x000B7C40 File Offset: 0x000B6C40
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x000B7CC4 File Offset: 0x000B6CC4
		public PdfGridStyle Style
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0049;
					case 2:
						this.ᜅ = new PdfGridStyle();
						num = 1;
						continue;
					}
					if (true)
					{
					}
					if (this.ᜅ != null)
					{
						break;
					}
					num = 2;
				}
				IL_0049:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0049;
				default:
					if (false)
					{
					}
					return this.ᜅ;
				}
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
				this.ᜅ = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x000B7D08 File Offset: 0x000B6D08
		internal PdfGridRow LastRow
		{
			get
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
					if (this.Rows.Count > 0)
					{
						return this.Rows[this.Rows.Count - 1];
					}
					break;
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the columns.
		/// </summary>
		/// <value>The columns.</value>
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x000B7D70 File Offset: 0x000B6D70
		public PdfGridColumnCollection Columns
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜆ = new PdfGridColumnCollection(this);
						num = 1;
						continue;
					case 1:
						goto IL_0042;
					}
					if (this.ᜆ != null)
					{
						break;
					}
					num = 0;
				}
				IL_0042:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0042;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					return this.ᜆ;
				}
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [repeat header].
		/// </summary>
		/// <value><c>true</c> if [repeat header]; otherwise, <c>false</c>.</value>
		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x000B7DF8 File Offset: 0x000B6DF8
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x000B7E3C File Offset: 0x000B6E3C
		public bool RepeatHeader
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
				return this.ᜇ;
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
				this.ᜇ = value;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x000B7E80 File Offset: 0x000B6E80
		internal SizeF Size
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜈ = this.ᜃ();
						num = 1;
						continue;
					case 1:
						goto IL_0054;
					}
					if (true)
					{
					}
					if (!(this.ᜈ == SizeF.Empty))
					{
						break;
					}
					num = 0;
				}
				IL_0054:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0054;
				default:
					if (false)
					{
					}
					return this.ᜈ;
				}
			}
		}

		/// <summary>
		/// Gets or sets whether to cross a page.
		/// </summary>
		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x000B7F10 File Offset: 0x000B6F10
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x000B7F54 File Offset: 0x000B6F54
		public bool AllowCrossPages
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
				return this.ᜉ;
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
				this.ᜉ = value;
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x000B7F98 File Offset: 0x000B6F98
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x000B7FDC File Offset: 0x000B6FDC
		internal bool IsChildGrid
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
				return this.ᜊ;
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
				this.ᜊ = value;
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x000B8020 File Offset: 0x000B7020
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x000B8064 File Offset: 0x000B7064
		internal PdfGridCell ParentCell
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
				return this.ᜋ;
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
				this.ᜋ = value;
			}
		}

		/// <summary>
		/// Draws the specified graphics.
		/// </summary>
		/// <param name="graphics">The graphics.</param>
		/// <param name="location">The location.</param>
		/// <param name="width">The width.</param>
		// Token: 0x06000A77 RID: 2679 RVA: 0x000B80D0 File Offset: 0x000B70D0
		public void Draw(PdfCanvas graphics, PointF location, float width)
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
			this.Draw(graphics, location.X, location.Y, width);
		}

		/// <summary>
		/// Draws the specified graphics.
		/// </summary>
		/// <param name="graphics">The graphics.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		// Token: 0x06000A78 RID: 2680 RVA: 0x000B8124 File Offset: 0x000B7124
		public void Draw(PdfCanvas graphics, float x, float y, float width)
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
			RectangleF rectangleF = new RectangleF(x, y, width, 0f);
			this.Draw(graphics, rectangleF);
		}

		/// <summary>
		/// Draws the specified graphics.
		/// </summary>
		/// <param name="graphics">The graphics.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06000A79 RID: 2681 RVA: 0x000B8178 File Offset: 0x000B7178
		public void Draw(PdfCanvas graphics, RectangleF bounds)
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
			this.ᜄ();
			spr\u1A62 spr_u1A = new spr\u1A62(this);
			spr_u1A.ᜀ(graphics, bounds);
		}

		/// <summary>
		/// Draws the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="location">The location.</param>
		/// <returns></returns>
		// Token: 0x06000A7A RID: 2682 RVA: 0x000B81C8 File Offset: 0x000B71C8
		public PdfGridLayoutResult Draw(PdfNewPage page, PointF location)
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
			PdfLayoutResult pdfLayoutResult = base.Draw(page, location);
			return (PdfGridLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="location">The location.</param>
		/// <param name="format">The format.</param>
		/// <returns></returns>
		// Token: 0x06000A7B RID: 2683 RVA: 0x000B8214 File Offset: 0x000B7214
		public PdfGridLayoutResult Draw(PdfNewPage page, PointF location, PdfGridLayoutFormat format)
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
			PdfLayoutResult pdfLayoutResult = base.Draw(page, location, format);
			return (PdfGridLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="bounds">The bounds.</param>
		/// <returns></returns>
		// Token: 0x06000A7C RID: 2684 RVA: 0x000B8260 File Offset: 0x000B7260
		public PdfGridLayoutResult Draw(PdfNewPage page, RectangleF bounds)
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
			PdfLayoutResult pdfLayoutResult = base.Draw(page, bounds);
			return (PdfGridLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="bounds">The bounds.</param>
		/// <param name="format">The format.</param>
		/// <returns></returns>
		// Token: 0x06000A7D RID: 2685 RVA: 0x000B82AC File Offset: 0x000B72AC
		public PdfGridLayoutResult Draw(PdfNewPage page, RectangleF bounds, PdfGridLayoutFormat format)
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
			PdfLayoutResult pdfLayoutResult = base.Draw(page, bounds, format);
			return (PdfGridLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <returns></returns>
		// Token: 0x06000A7E RID: 2686 RVA: 0x000B82F8 File Offset: 0x000B72F8
		public PdfGridLayoutResult Draw(PdfNewPage page, float x, float y)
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
			PdfLayoutResult pdfLayoutResult = base.Draw(page, x, y);
			return (PdfGridLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="format">The format.</param>
		/// <returns></returns>
		// Token: 0x06000A7F RID: 2687 RVA: 0x000B8344 File Offset: 0x000B7344
		public PdfGridLayoutResult Draw(PdfNewPage page, float x, float y, PdfGridLayoutFormat format)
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
			PdfLayoutResult pdfLayoutResult = base.Draw(page, x, y, format);
			return (PdfGridLayoutResult)pdfLayoutResult;
		}

		/// <summary>
		/// Draws the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <returns></returns>
		// Token: 0x06000A80 RID: 2688 RVA: 0x000B8394 File Offset: 0x000B7394
		public PdfGridLayoutResult Draw(PdfNewPage page, float x, float y, float width)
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
			return this.Draw(page, x, y, width, null);
		}

		/// <summary>
		/// Draws the specified page.
		/// </summary>
		/// <param name="page">The page.</param>
		/// <param name="x">The x.</param>
		/// <param name="y">The y.</param>
		/// <param name="width">The width.</param>
		/// <param name="format">The format.</param>
		/// <returns></returns>
		// Token: 0x06000A81 RID: 2689 RVA: 0x000B83DC File Offset: 0x000B73DC
		public PdfGridLayoutResult Draw(PdfNewPage page, float x, float y, float width, PdfGridLayoutFormat format)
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
			RectangleF rectangleF = new RectangleF(x, y, width + x, 0f);
			PdfLayoutResult pdfLayoutResult = base.Draw(page, rectangleF, format);
			return (PdfGridLayoutResult)pdfLayoutResult;
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x000B843C File Offset: 0x000B743C
		protected override PdfLayoutResult Layout(PdfLayoutParams param)
		{
			int num = 13;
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
				if (param.Bounds.Width < 0f)
				{
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\udc8a\ue48c\ueb8e\ue590ﮒ", num));
				}
				break;
			}
			this.ᜄ();
			spr\u1A62 spr_u1A = new spr\u1A62(this);
			return (PdfGridLayoutResult)spr_u1A.ᜃ(param);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x000B84C8 File Offset: 0x000B74C8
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
			this.ᜄ();
			spr\u1A62 spr_u1A = new spr\u1A62(this);
			spr_u1A.ᜀ(graphics, PointF.Empty);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x000B851C File Offset: 0x000B751C
		private void ᜄ()
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num4;
				int num6;
				for (;;)
				{
					int num2 = 1;
					int num3 = 0;
					num4 = 0;
					int count = this.Rows.Count;
					int num5 = 23;
					for (;;)
					{
						switch (num5)
						{
						case 0:
						{
							PdfGridCell pdfGridCell;
							PdfGridRow pdfGridRow;
							if (pdfGridCell.ColumnSpan + num6 > pdfGridRow.Cells.Count)
							{
								num5 = 51;
								continue;
							}
							num5 = 1;
							continue;
						}
						case 1:
						{
							PdfGridCell pdfGridCell;
							if (pdfGridCell.RowSpan + num4 > this.Rows.Count)
							{
								num5 = 22;
								continue;
							}
							num5 = 37;
							continue;
						}
						case 2:
						{
							int num7;
							if (num7 <= 1)
							{
								num5 = 3;
								continue;
							}
							int num8;
							num8++;
							PdfGridRow pdfGridRow;
							pdfGridRow.Cells[num8].IsCellMergeContinue = true;
							num7--;
							num5 = 34;
							continue;
						}
						case 3:
						{
							int num8 = num6;
							PdfGridCell pdfGridCell;
							int num7 = pdfGridCell.ColumnSpan;
							num5 = 47;
							continue;
						}
						case 4:
						{
							PdfGridCell pdfGridCell;
							int num7 = pdfGridCell.ColumnSpan;
							num2 = pdfGridCell.RowSpan;
							int num8 = num6;
							num3 = num4;
							pdfGridCell.IsCellMergeStart = true;
							pdfGridCell.IsRowMergeStart = true;
							num5 = 29;
							continue;
						}
						case 5:
							goto IL_022E;
						case 6:
							goto IL_0208;
						case 7:
						{
							PdfGridCell pdfGridCell;
							if (pdfGridCell.ColumnSpan > 1)
							{
								num5 = 9;
								continue;
							}
							goto IL_03D5;
						}
						case 8:
						{
							PdfGridCell pdfGridCell;
							if (pdfGridCell.RowSpan > 1)
							{
								num5 = 28;
								continue;
							}
							goto IL_065F;
						}
						case 9:
							num5 = 53;
							continue;
						case 10:
						{
							int num7;
							if (num7 <= 1)
							{
								num5 = 44;
								continue;
							}
							int num8;
							num8++;
							this.Rows[num3].Cells[num8].IsCellMergeContinue = true;
							num7--;
							num5 = 16;
							continue;
						}
						case 11:
							num5 = 24;
							continue;
						case 12:
							goto IL_0208;
						case 13:
						{
							int num7;
							if (num7 <= 1)
							{
								num5 = 40;
								continue;
							}
							int num8;
							num8++;
							PdfGridRow pdfGridRow;
							pdfGridRow.Cells[num8].IsCellMergeContinue = true;
							num7--;
							num5 = 33;
							continue;
						}
						case 14:
						{
							PdfGridCell pdfGridCell;
							if (!pdfGridCell.IsCellMergeContinue)
							{
								num5 = 20;
								continue;
							}
							goto IL_065F;
						}
						case 15:
							num5 = 38;
							continue;
						case 16:
							goto IL_063E;
						case 17:
						{
							PdfGridCell pdfGridCell;
							if (!pdfGridCell.IsRowMergeContinue)
							{
								num5 = 11;
								continue;
							}
							goto IL_065F;
						}
						case 18:
							if (num2 <= 1)
							{
								num5 = 48;
								continue;
							}
							num3++;
							this.Rows[num3].Cells[num6].IsRowMergeContinue = true;
							num2--;
							num5 = 31;
							continue;
						case 19:
						{
							PdfGridCell pdfGridCell;
							num2 = pdfGridCell.RowSpan;
							num3 = num4;
							goto IL_01A1;
						}
						case 20:
							num5 = 17;
							continue;
						case 21:
							goto IL_0279;
						case 22:
							goto IL_0191;
						case 23:
							goto IL_02A5;
						case 24:
						{
							PdfGridCell pdfGridCell;
							if (pdfGridCell.ColumnSpan <= 1)
							{
								num5 = 42;
								continue;
							}
							goto IL_033F;
						}
						case 25:
							return;
						case 26:
						{
							int count2;
							if (num6 >= count2)
							{
								num5 = 45;
								continue;
							}
							PdfGridRow pdfGridRow;
							PdfGridCell pdfGridCell = pdfGridRow.Cells[num6];
							num5 = 14;
							continue;
						}
						case 27:
							goto IL_065F;
						case 28:
							goto IL_033F;
						case 29:
							goto IL_0452;
						case 30:
							goto IL_02A5;
						case 31:
							goto IL_063E;
						case 32:
						{
							PdfGridCell pdfGridCell;
							int num7 = pdfGridCell.ColumnSpan;
							int num8 = num6;
							pdfGridCell.IsCellMergeStart = true;
							num5 = 52;
							continue;
						}
						case 33:
							goto IL_012A;
						case 34:
							goto IL_0452;
						case 35:
						{
							if (num4 >= count)
							{
								num5 = 25;
								continue;
							}
							PdfGridRow pdfGridRow = this.Rows[num4];
							num6 = 0;
							int count2 = pdfGridRow.Cells.Count;
							num5 = 12;
							continue;
						}
						case 36:
						{
							PdfGridCell pdfGridCell;
							if (pdfGridCell.ColumnSpan == 1)
							{
								num5 = 49;
								continue;
							}
							goto IL_065F;
						}
						case 37:
						{
							PdfGridCell pdfGridCell;
							if (pdfGridCell.ColumnSpan > 1)
							{
								num5 = 15;
								continue;
							}
							goto IL_05B7;
						}
						case 38:
						{
							PdfGridCell pdfGridCell;
							if (pdfGridCell.RowSpan > 1)
							{
								num5 = 4;
								continue;
							}
							goto IL_05B7;
						}
						case 39:
							if (num2 <= 1)
							{
								num5 = 43;
								continue;
							}
							num3++;
							this.Rows[num3].Cells[num6].IsRowMergeContinue = true;
							num2--;
							num5 = 41;
							continue;
						case 40:
							num5 = 46;
							continue;
						case 41:
							goto IL_0279;
						case 42:
							num5 = 8;
							continue;
						case 43:
							goto IL_065F;
						case 44:
						{
							PdfGridCell pdfGridCell;
							int num7 = pdfGridCell.ColumnSpan;
							int num8 = num6;
							num5 = 5;
							continue;
						}
						case 45:
							num4++;
							num5 = 30;
							continue;
						case 46:
							goto IL_065F;
						case 47:
							goto IL_022E;
						case 48:
							num5 = 27;
							continue;
						case 49:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01A1;
							default:
								if (false)
								{
								}
								num5 = 50;
								continue;
							}
							break;
						case 50:
						{
							PdfGridCell pdfGridCell;
							if (pdfGridCell.RowSpan > 1)
							{
								num5 = 19;
								continue;
							}
							goto IL_065F;
						}
						case 51:
							goto IL_0372;
						case 52:
							goto IL_012A;
						case 53:
						{
							PdfGridCell pdfGridCell;
							if (pdfGridCell.RowSpan == 1)
							{
								num5 = 32;
								continue;
							}
							goto IL_03D5;
						}
						}
						break;
						IL_012A:
						num5 = 13;
						continue;
						IL_01A1:
						num5 = 21;
						continue;
						IL_0208:
						num5 = 26;
						continue;
						IL_022E:
						num5 = 18;
						continue;
						IL_0279:
						if (true)
						{
						}
						num5 = 39;
						continue;
						IL_02A5:
						num5 = 35;
						continue;
						IL_033F:
						num5 = 0;
						continue;
						IL_03D5:
						num5 = 36;
						continue;
						IL_0452:
						num5 = 2;
						continue;
						IL_05B7:
						num5 = 7;
						continue;
						IL_063E:
						num5 = 10;
						continue;
						IL_065F:
						num6++;
						num5 = 6;
					}
				}
				IL_0191:
				throw new ArgumentException(string.Format(PdfNamedAction.b("\ud98fﲑ\ue293\uf795\uf497\uf399\uf89b뺝펟튡얣좥袧\ud9a9\udcab쮭펯\udbb1튳\udfb5\uddb7\udeb9鲻\udfbd뒿\ue2c1뛃꧅뿇\ueac9럋ﻍ귏\uf2d1럓맕듗꿙뇛냝샟駡헣鯥", num), num6.ToString(), num4.ToString()));
				IL_0372:
				throw new ArgumentException(string.Format(PdfNamedAction.b("\ud98fﲑ\ue293\uf795\uf497\uf399\uf89b뺝펟튡얣좥袧\ud9a9\udcab쮭펯\udbb1튳\udfb5\uddb7\udeb9鲻\udfbd뒿\ue2c1뛃꧅뿇\ueac9럋ﻍ귏\uf2d1럓맕듗꿙뇛냝샟駡헣鯥", num), num6.ToString(), num4.ToString()));
			}
			}
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x000B8C0C File Offset: 0x000B7C0C
		private SizeF ᜃ()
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
				switch (0)
				{
				}
				break;
			}
			float num = 0f;
			float num2 = this.Columns.Width;
			IEnumerator enumerator = this.Headers.GetEnumerator();
			try
			{
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 1;
						continue;
					case 1:
						goto IL_015E;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num3 = 0;
							continue;
						}
						PdfGridRow pdfGridRow = (PdfGridRow)enumerator.Current;
						num += pdfGridRow.Height;
						num3 = 4;
						continue;
					}
					}
					IL_0117:
					num3 = 2;
					continue;
					goto IL_0117;
				}
				IL_015E:
				goto IL_00DD;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_01A9;
						case 1:
							if (disposable != null)
							{
								num3 = 2;
								continue;
							}
							goto IL_01AB;
						case 2:
							disposable.Dispose();
							num3 = 0;
							continue;
						}
						break;
					}
				}
				IL_01A9:
				IL_01AB:;
			}
			goto IL_01AC;
			for (;;)
			{
				IL_00DD:
				using (List<PdfGridRow>.Enumerator enumerator2 = this.Rows.GetEnumerator())
				{
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 2:
							num3 = 4;
							continue;
						case 3:
						{
							if (!enumerator2.MoveNext())
							{
								if (true)
								{
								}
								num3 = 2;
								continue;
							}
							PdfGridRow pdfGridRow2 = enumerator2.Current;
							num += pdfGridRow2.Height;
							num3 = 0;
							continue;
						}
						case 4:
							goto IL_00CA;
						}
						IL_0080:
						num3 = 3;
						continue;
						goto IL_0080;
					}
					IL_00CA:
					break;
				}
			}
			IL_01AC:
			return new SizeF(num2, num);
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x000B8DE8 File Offset: 0x000B7DE8
		private void ᜂ()
		{
			switch (0)
			{
			default:
			{
				spr\u2314 spr_u;
				for (;;)
				{
					for (;;)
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
							Array array = this.ᜂ as Array;
							DataSet dataSet = this.ᜂ as DataSet;
							DataColumn dataColumn = this.ᜂ as DataColumn;
							DataTable dataTable = this.ᜂ as DataTable;
							DataView dataView = this.ᜂ as DataView;
							spr_u = null;
							if (true)
							{
							}
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (array != null)
									{
										num = 9;
										continue;
									}
									num = 3;
									continue;
								case 1:
									spr_u = new spr\u2314(dataView);
									num = 8;
									continue;
								case 2:
									goto IL_019B;
								case 3:
									if (dataColumn != null)
									{
										num = 11;
										continue;
									}
									num = 14;
									continue;
								case 4:
									goto IL_0102;
								case 5:
									spr_u = new spr\u2314(dataSet, this.ᜃ);
									num = 2;
									continue;
								case 6:
									if (dataSet != null)
									{
										num = 5;
										continue;
									}
									goto IL_01DD;
								case 7:
									if (dataView != null)
									{
										num = 1;
										continue;
									}
									num = 6;
									continue;
								case 8:
									goto IL_00E9;
								case 9:
									spr_u = new spr\u2314(array);
									num = 10;
									continue;
								case 10:
									goto IL_015E;
								case 11:
									spr_u = new spr\u2314(dataColumn);
									num = 13;
									continue;
								case 12:
									spr_u = new spr\u2314(dataTable);
									num = 4;
									continue;
								case 13:
									goto IL_01DB;
								case 14:
									if (dataTable != null)
									{
										num = 12;
										continue;
									}
									num = 7;
									continue;
								}
								break;
							}
							break;
						}
						}
					}
				}
				IL_00E9:
				IL_0102:
				IL_015E:
				IL_019B:
				IL_01DB:
				IL_01DD:
				this.ᜄ = spr_u;
				this.ᜀ();
				this.ᜁ();
				return;
			}
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x000B8FE8 File Offset: 0x000B7FE8
		private void ᜁ()
		{
			switch (0)
			{
			default:
			{
				int num = 9;
				for (;;)
				{
					int num2;
					int num3;
					PdfGridRow pdfGridRow;
					string[] array;
					int num4;
					switch (num)
					{
					case 0:
						goto IL_006B;
					case 1:
						if (num2 < this.ᜄ.ᜈ())
						{
							this.Columns.Add(new PdfGridColumn(this));
							num2++;
							num = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0093;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 2:
						goto IL_0183;
					case 3:
					{
						if (num3 >= this.ᜄ.ᜈ())
						{
							num = 13;
							continue;
						}
						PdfGridCell pdfGridCell = new PdfGridCell(pdfGridRow);
						pdfGridCell.Value = array[num3];
						pdfGridRow.Cells.ᜀ(pdfGridCell);
						num3++;
						num = 7;
						continue;
					}
					case 4:
						return;
					case 5:
						goto IL_013B;
					case 6:
						if (true)
						{
						}
						num4 = 0;
						this.Rows.Clear();
						num = 12;
						continue;
					case 7:
						goto IL_0183;
					case 8:
						if (num4 >= this.ᜄ.ᜄ())
						{
							num = 0;
							continue;
						}
						goto IL_0093;
					case 10:
						goto IL_0103;
					case 11:
						goto IL_013B;
					case 12:
						goto IL_0103;
					case 13:
						this.Rows.Add(pdfGridRow);
						num = 10;
						continue;
					}
					if (this.ᜄ != null)
					{
						num = 6;
						continue;
					}
					IL_006B:
					num2 = 0;
					num = 11;
					continue;
					IL_0093:
					pdfGridRow = new PdfGridRow(this);
					array = this.ᜄ.ᜀ(ref num4);
					num3 = 0;
					num = 2;
					continue;
					IL_0103:
					num = 8;
					continue;
					IL_013B:
					num = 1;
					continue;
					IL_0183:
					num = 3;
				}
				return;
			}
			}
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x000B91D4 File Offset: 0x000B81D4
		private void ᜀ()
		{
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00E8:
				num = 3;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_005D;
				}
				break;
			}
			string[] array;
			PdfGridRow pdfGridRow;
			for (;;)
			{
				IL_003E:
				switch (num)
				{
				case 0:
				{
					if (array == null)
					{
						num = 1;
						continue;
					}
					pdfGridRow = new PdfGridRow(this);
					int num2 = 0;
					num = 5;
					continue;
				}
				case 1:
					return;
				case 2:
					goto IL_00CE;
				case 3:
					goto IL_00F4;
				case 4:
				{
					int num2;
					if (num2 >= this.ᜄ.ᜈ())
					{
						goto IL_00E8;
					}
					PdfGridCell pdfGridCell = new PdfGridCell(pdfGridRow);
					pdfGridCell.Value = array[num2];
					pdfGridRow.Cells.ᜀ(pdfGridCell);
					num2++;
					num = 2;
					continue;
				}
				case 5:
					goto IL_00CE;
				}
				goto IL_005D;
				IL_00CE:
				num = 4;
			}
			return;
			IL_00F4:
			this.Headers.ᜀ(pdfGridRow);
			return;
			IL_005D:
			this.Headers.Clear();
			array = this.ᜄ.ᜇ();
			num = 0;
			goto IL_003E;
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000B92E4 File Offset: 0x000B82E4
		internal void ᜈ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					float[] array = new float[this.Columns.Count];
					float num = 0f;
					int num2 = 16;
					for (;;)
					{
						int num6;
						int num7;
						int count5;
						switch (num2)
						{
						case 0:
						{
							int num3;
							int count;
							if (num3 >= count)
							{
								num2 = 19;
								continue;
							}
							int num4;
							num = Math.Max(num, this.Headers[num3].Cells[num4].Width);
							num3++;
							num2 = 5;
							continue;
						}
						case 1:
							goto IL_00E6;
						case 2:
						{
							int num5;
							int count2;
							if (num5 >= count2)
							{
								num2 = 13;
								continue;
							}
							num = Math.Max(array[num6], Math.Max(num, this.Rows[num5].Cells[num6].Width));
							num = Math.Max(this.Columns[num6].Width, num);
							num5++;
							num2 = 20;
							continue;
						}
						case 3:
							goto IL_025D;
						case 4:
						{
							int num4 = 0;
							int count3 = this.Headers[0].Cells.Count;
							num2 = 3;
							continue;
						}
						case 5:
							goto IL_0128;
						case 6:
							goto IL_023A;
						case 7:
							return;
						case 8:
							goto IL_00C0;
						case 9:
							goto IL_025D;
						case 10:
						{
							int count4;
							if (num7 >= count4)
							{
								num2 = 7;
								continue;
							}
							num2 = 12;
							continue;
						}
						case 11:
						{
							int num4;
							int count3;
							if (num4 >= count3)
							{
								num2 = 22;
								continue;
							}
							int num3 = 0;
							int count = this.Headers.Count;
							num2 = 15;
							continue;
						}
						case 12:
							if (this.Columns[num7].Width < 0f)
							{
								num2 = 18;
								continue;
							}
							goto IL_01B9;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01BF;
							default:
								if (false)
								{
								}
								array[num6] = num;
								num = 0f;
								num6++;
								num2 = 8;
								continue;
							}
							break;
						case 14:
						{
							if (num6 >= count5)
							{
								num2 = 23;
								continue;
							}
							int num5 = 0;
							int count2 = this.Rows.Count;
							num2 = 1;
							continue;
						}
						case 15:
							goto IL_0128;
						case 16:
							if (this.Headers.Count > 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_02E0;
						case 17:
							goto IL_01B9;
						case 18:
							if (true)
							{
							}
							this.Columns[num7].Width = array[num7];
							num2 = 17;
							continue;
						case 19:
						{
							int num4;
							array[num4] = num;
							num4++;
							num2 = 9;
							continue;
						}
						case 20:
							goto IL_00E6;
						case 21:
							goto IL_023A;
						case 22:
							goto IL_02E0;
						case 23:
						{
							num7 = 0;
							int count4 = this.Columns.Count;
							num2 = 21;
							continue;
						}
						case 24:
							goto IL_00C0;
						}
						break;
						IL_00C0:
						num2 = 14;
						continue;
						IL_00E6:
						num2 = 2;
						continue;
						IL_0128:
						num2 = 0;
						continue;
						IL_01BF:
						num2 = 6;
						continue;
						IL_01B9:
						num7++;
						goto IL_01BF;
						IL_023A:
						num2 = 10;
						continue;
						IL_025D:
						num2 = 11;
						continue;
						IL_02E0:
						num6 = 0;
						count5 = this.Columns.Count;
						num2 = 24;
					}
				}
				return;
			}
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x000B967C File Offset: 0x000B867C
		internal void ᜀ(RectangleF A_0)
		{
			for (;;)
			{
				float[] array = this.Columns.ᜀ(A_0.Width - A_0.X);
				int num = 0;
				int count = this.Columns.Count;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.Columns[num].Width < 0f)
						{
							num2 = 2;
							continue;
						}
						goto IL_0057;
					case 1:
						if (num >= count)
						{
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						num2 = 0;
						continue;
					case 2:
						this.Columns[num].Width = array[num];
						num2 = 4;
						continue;
					case 3:
						goto IL_00BD;
					case 4:
						goto IL_0057;
					case 5:
						goto IL_00BD;
					case 6:
						return;
					}
					break;
					IL_0057:
					num++;
					num2 = 3;
					continue;
					IL_00BD:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 1;
						break;
					}
				}
			}
		}

		// Token: 0x04000AF3 RID: 2803
		private new PdfGridHeaderCollection ᜀ;

		// Token: 0x04000AF4 RID: 2804
		private PdfGridRowCollection ᜁ;

		// Token: 0x04000AF5 RID: 2805
		private object ᜂ;

		// Token: 0x04000AF6 RID: 2806
		private string ᜃ;

		// Token: 0x04000AF7 RID: 2807
		private spr\u2314 ᜄ;

		// Token: 0x04000AF8 RID: 2808
		private int[] \u25D8\u0097\u0085\u0090;

		// Token: 0x04000AF9 RID: 2809
		private PdfGridStyle ᜅ;

		// Token: 0x04000AFA RID: 2810
		private PdfGridColumnCollection ᜆ;

		// Token: 0x04000AFB RID: 2811
		private bool ᜇ;

		// Token: 0x04000AFC RID: 2812
		private SizeF ᜈ = SizeF.Empty;

		// Token: 0x04000AFD RID: 2813
		private bool ᜉ = true;

		// Token: 0x04000AFE RID: 2814
		private bool ᜊ;

		// Token: 0x04000AFF RID: 2815
		private PdfGridCell ᜋ;
	}
}
