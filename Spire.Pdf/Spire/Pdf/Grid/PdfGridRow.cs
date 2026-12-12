using System;
using System.Collections;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Grid
{
	// Token: 0x0200016E RID: 366
	public class PdfGridRow
	{
		/// <summary>
		/// Gets the cells.
		/// </summary>
		/// <value>The cells.</value>
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x000B6200 File Offset: 0x000B5200
		public PdfGridCellCollection Cells
		{
			get
			{
				int num = 1;
				for (;;)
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
						switch (num)
						{
						case 0:
							this.ᜀ = new PdfGridCellCollection(this);
							goto IL_0068;
						case 2:
							goto IL_0070;
						}
						if (this.ᜀ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0072;
					}
					IL_0068:
					num = 2;
				}
				IL_0070:
				IL_0072:
				return this.ᜀ;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x000B6288 File Offset: 0x000B5288
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x000B62CC File Offset: 0x000B52CC
		internal PdfGrid Grid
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
		/// Gets or sets the row style.
		/// </summary>
		/// <value>The row style.</value>
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x000B6310 File Offset: 0x000B5310
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x000B6394 File Offset: 0x000B5394
		public PdfGridRowStyle Style
		{
			get
			{
				int num = 2;
				for (;;)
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
						switch (num)
						{
						case 0:
							this.ᜂ = new PdfGridRowStyle();
							goto IL_005F;
						case 1:
							goto IL_006F;
						}
						if (this.ᜂ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0071;
					}
					IL_005F:
					if (true)
					{
					}
					num = 1;
				}
				IL_006F:
				IL_0071:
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
		/// Gets or sets the height.
		/// </summary>
		/// <value>The height.</value>
		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x000B63D8 File Offset: 0x000B53D8
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x000B6464 File Offset: 0x000B5464
		public float Height
		{
			get
			{
				int num = 1;
				for (;;)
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
						switch (num)
						{
						case 0:
							goto IL_0075;
						case 2:
							this.ᜃ = this.ᜁ();
							goto IL_006D;
						}
						if (this.ᜃ == -3.4028235E+38f)
						{
							num = 2;
							continue;
						}
						goto IL_0077;
					}
					IL_006D:
					num = 0;
				}
				IL_0075:
				IL_0077:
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

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x000B64A8 File Offset: 0x000B54A8
		internal float Width
		{
			get
			{
				int num = 0;
				for (;;)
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
						switch (num)
						{
						case 1:
							goto IL_0075;
						case 2:
							this.ᜄ = this.ᜀ();
							goto IL_006D;
						}
						if (this.ᜄ == -3.4028235E+38f)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						goto IL_0077;
					}
					IL_006D:
					num = 1;
				}
				IL_0075:
				IL_0077:
				return this.ᜄ;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x000B6534 File Offset: 0x000B5534
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x000B6578 File Offset: 0x000B5578
		internal bool RowSpanExists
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x000B65BC File Offset: 0x000B55BC
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x000B6600 File Offset: 0x000B5600
		internal bool ColumnSpanExists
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x000B6644 File Offset: 0x000B5644
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x000B6688 File Offset: 0x000B5688
		internal float RowBreakHeight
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

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x000B66CC File Offset: 0x000B56CC
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x000B6710 File Offset: 0x000B5710
		internal int RowOverflowIndex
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
				return this.ᜈ;
			}
			set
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
				this.ᜈ = value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x000B6754 File Offset: 0x000B5754
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x000B6798 File Offset: 0x000B5798
		internal PdfLayoutResult NestedGridLayoutResult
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
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜉ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="parentGrid">The parent grid.</param>
		// Token: 0x06000A4E RID: 2638 RVA: 0x000B67DC File Offset: 0x000B57DC
		public PdfGridRow(PdfGrid grid)
		{
			this.ᜁ = grid;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x000B680C File Offset: 0x000B580C
		private float ᜁ()
		{
			switch (0)
			{
			default:
			{
				float num = this.Cells[0].Height;
				IEnumerator enumerator = this.Cells.GetEnumerator();
				try
				{
					int num2 = 10;
					for (;;)
					{
						PdfGridCell pdfGridCell;
						switch (num2)
						{
						case 0:
							goto IL_012D;
						case 1:
							if (!enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							pdfGridCell = (PdfGridCell)enumerator.Current;
							num2 = 6;
							continue;
						case 2:
							goto IL_00D6;
						case 3:
							num2 = 8;
							continue;
						case 4:
							num2 = 0;
							continue;
						case 6:
							if (pdfGridCell.ColumnSpan != 1)
							{
								num2 = 3;
								continue;
							}
							goto IL_0106;
						case 7:
							goto IL_00D6;
						case 8:
							if (pdfGridCell.RowSpan == 1)
							{
								num2 = 9;
								continue;
							}
							num = Math.Min(num, pdfGridCell.Height);
							num2 = 7;
							continue;
						case 9:
							goto IL_0106;
						}
						IL_008B:
						num2 = 1;
						continue;
						goto IL_008B;
						IL_00D6:
						pdfGridCell.Height = num;
						num2 = 5;
						continue;
						IL_0106:
						num = Math.Max(num, pdfGridCell.Height);
						num2 = 2;
					}
					IL_012D:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								disposable.Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0154;
								default:
									if (false)
									{
									}
									num2 = 1;
									continue;
								}
								break;
							case 1:
								goto IL_018D;
							case 2:
								goto IL_0154;
							}
							break;
							IL_0154:
							if (disposable == null)
							{
								goto IL_018F;
							}
							num2 = 0;
						}
					}
					IL_018D:
					IL_018F:;
				}
				if (true)
				{
				}
				return num;
			}
			}
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x000B69D8 File Offset: 0x000B59D8
		private float ᜀ()
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				float num = 0f;
				IEnumerator enumerator = this.Grid.Columns.GetEnumerator();
				try
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_009C;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							PdfGridColumn pdfGridColumn = (PdfGridColumn)enumerator.Current;
							num += pdfGridColumn.Width;
							num2 = 1;
							continue;
						}
						case 4:
							num2 = 0;
							continue;
						}
						IL_0077:
						num2 = 3;
						continue;
						goto IL_0077;
					}
					IL_009C:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00FC;
							case 1:
								goto IL_00C3;
							case 2:
								disposable.Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C3;
								default:
									if (false)
									{
									}
									num2 = 0;
									continue;
								}
								break;
							}
							break;
							IL_00C3:
							if (disposable == null)
							{
								goto IL_00FE;
							}
							num2 = 2;
						}
					}
					IL_00FC:
					IL_00FE:;
				}
				return num;
			}
			}
		}

		/// <summary>
		/// Applies the cell style to all the cells present in a row.
		/// </summary>
		/// <param name="cellStyle">The cell style.</param>
		// Token: 0x06000A51 RID: 2641 RVA: 0x000B6B00 File Offset: 0x000B5B00
		public void ApplyStyle(PdfGridCellStyle cellStyle)
		{
			IEnumerator enumerator = this.Cells.GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						PdfGridCell pdfGridCell = (PdfGridCell)enumerator.Current;
						pdfGridCell.Style = cellStyle;
						num = 4;
						continue;
					}
					case 2:
						num = 3;
						continue;
					case 3:
						goto IL_0073;
					}
					IL_0051:
					num = 0;
					continue;
					goto IL_0051;
				}
				IL_0073:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0098;
						case 1:
							disposable.Dispose();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0098;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 2:
							goto IL_00D7;
						}
						break;
						IL_0098:
						if (disposable == null)
						{
							goto IL_00D9;
						}
						num = 1;
					}
				}
				IL_00D7:
				IL_00D9:;
			}
		}

		// Token: 0x04000ADC RID: 2780
		private byte \u2593\u0084\u0091\u00A0;

		// Token: 0x04000ADD RID: 2781
		private PdfGridCellCollection ᜀ;

		// Token: 0x04000ADE RID: 2782
		private PdfGrid ᜁ;

		// Token: 0x04000ADF RID: 2783
		private PdfGridRowStyle ᜂ;

		// Token: 0x04000AE0 RID: 2784
		private byte[] \u2460\u008D\u008D\u008B;

		// Token: 0x04000AE1 RID: 2785
		private int[] \u2593\u0094\u009F\u0084;

		// Token: 0x04000AE2 RID: 2786
		private float ᜃ = float.MinValue;

		// Token: 0x04000AE3 RID: 2787
		private float ᜄ = float.MinValue;

		// Token: 0x04000AE4 RID: 2788
		private bool ᜅ;

		// Token: 0x04000AE5 RID: 2789
		private bool ᜆ;

		// Token: 0x04000AE6 RID: 2790
		private float ᜇ;

		// Token: 0x04000AE7 RID: 2791
		private int ᜈ;

		// Token: 0x04000AE8 RID: 2792
		private PdfLayoutResult ᜉ;
	}
}
