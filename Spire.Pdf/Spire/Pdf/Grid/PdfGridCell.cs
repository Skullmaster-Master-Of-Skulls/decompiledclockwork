using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Grid
{
	// Token: 0x02000175 RID: 373
	public class PdfGridCell
	{
		/// <summary>
		/// Gets or sets the width.
		/// </summary>
		/// <value>The width.</value>
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x000B97FC File Offset: 0x000B87FC
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x000B9890 File Offset: 0x000B8890
		public float Width
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0075;
					case 1:
						this.ᜀ = this.ᜆ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜀ != -3.4028235E+38f)
					{
						break;
					}
					num = 1;
				}
				IL_0075:
				return (float)Math.Round((double)this.ᜀ, 4);
			}
			internal set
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
		/// Gets the height.
		/// </summary>
		/// <value>The height.</value>
		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x000B98D4 File Offset: 0x000B88D4
		// (set) Token: 0x06000A91 RID: 2705 RVA: 0x000B9960 File Offset: 0x000B8960
		public float Height
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0075;
					case 1:
						this.ᜁ = this.ᜊ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					if (this.ᜁ != -3.4028235E+38f)
					{
						break;
					}
					num = 1;
				}
				IL_0075:
				return this.ᜁ;
			}
			internal set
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
		/// Gets or sets the row span.
		/// </summary>
		/// <value>The row span.</value>
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x000B99A4 File Offset: 0x000B89A4
		// (set) Token: 0x06000A93 RID: 2707 RVA: 0x000B99E8 File Offset: 0x000B89E8
		public int RowSpan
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
				int num = 17;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (value > 1)
						{
							num2 = 4;
							continue;
						}
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009D;
						default:
							goto IL_007E;
						}
						break;
					case 3:
						goto IL_0039;
					case 4:
						goto IL_009D;
					}
					if (value < 1)
					{
						num2 = 3;
						continue;
					}
					num2 = 0;
					continue;
					IL_009D:
					this.ᜂ = value;
					this.Row.RowSpanExists = true;
					num2 = 2;
				}
				IL_0039:
				if (true)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("욎ﾐ\ue592\uf494ﮖ\uf098ﾚ붜\uec9e토슢쮤螦\udaa8\udbaa좬첮\ud8b0햲\udcb4튶\uddb8鞺鶼튾듀냂뇄\ue7c6ꯈ껊\uedcc꣎ꏐ뛒듔ꏖ볘\ua9da\ufddcꯞ觠苢诤쟦蛨駪췬諮胰蛲铴鯶\ud9f8迺鋼\udffe\u3000", num));
				IL_007E:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets the column span.
		/// </summary>
		/// <value>The column span.</value>
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x000B9AA8 File Offset: 0x000B8AA8
		// (set) Token: 0x06000A95 RID: 2709 RVA: 0x000B9AEC File Offset: 0x000B8AEC
		public int ColumnSpan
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
				int num = 19;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (value > 1)
						{
							num2 = 4;
							continue;
						}
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009D;
						default:
							goto IL_0076;
						}
						break;
					case 3:
						goto IL_0039;
					case 4:
						goto IL_009D;
					}
					if (value < 1)
					{
						num2 = 3;
						continue;
					}
					num2 = 1;
					continue;
					IL_009D:
					this.ᜃ = value;
					this.Row.ColumnSpanExists = true;
					num2 = 2;
				}
				IL_0039:
				throw new ArgumentException(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞튠펢쒤즦覨\ud8aa\uddac쪮튰\udab2펴\udeb6\udcb8\udfba醼龾곀뛂뛄돆\ue9c8꧊\ua8cc\uefce뛐ꇒ냔뛖귘뻚꿜\uffde闠询蓤触짨蓪鿬쿮铰苲胴零闸\udbfa觼郾℀㈂", num));
				IL_0076:
				if (true)
				{
				}
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets the cell style.
		/// </summary>
		/// <value>The cell style.</value>
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x000B9BAC File Offset: 0x000B8BAC
		// (set) Token: 0x06000A97 RID: 2711 RVA: 0x000B9C30 File Offset: 0x000B8C30
		public PdfGridCellStyle Style
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006F;
					case 1:
						this.ᜅ = new PdfGridCellStyle();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜅ != null)
					{
						break;
					}
					num = 1;
				}
				IL_006F:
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

		/// <summary>
		/// Gets or sets the value.
		/// </summary>
		/// <value>The value.</value>
		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x000B9C74 File Offset: 0x000B8C74
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x000B9CB8 File Offset: 0x000B8CB8
		public object Value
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
				for (;;)
				{
					this.ᜆ = value;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return;
						case 1:
							goto IL_0023;
						case 2:
							(this.ᜆ as PdfGrid).Style.AllowHorizontalOverflow = false;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0023;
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
						IL_0023:
						if (true)
						{
						}
						if (!(this.ᜆ is PdfGrid))
						{
							return;
						}
						num = 2;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets the string format.
		/// </summary>
		/// <value>The string format.</value>
		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x000B9D50 File Offset: 0x000B8D50
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x000B9DD4 File Offset: 0x000B8DD4
		public PdfStringFormat StringFormat
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_006F;
					case 2:
						this.ᜇ = new PdfStringFormat();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜇ != null)
					{
						break;
					}
					num = 2;
				}
				IL_006F:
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

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x000B9E18 File Offset: 0x000B8E18
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x000B9E5C File Offset: 0x000B8E5C
		internal PdfGridRow Row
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜄ = value;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x000B9EA0 File Offset: 0x000B8EA0
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x000B9EE4 File Offset: 0x000B8EE4
		internal bool IsCellMergeContinue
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

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x000B9F28 File Offset: 0x000B8F28
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x000B9F6C File Offset: 0x000B8F6C
		internal bool IsCellMergeStart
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

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x000B9FB0 File Offset: 0x000B8FB0
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x000B9FF4 File Offset: 0x000B8FF4
		internal bool IsRowMergeStart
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

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x000BA038 File Offset: 0x000B9038
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x000BA07C File Offset: 0x000B907C
		internal bool IsRowMergeContinue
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

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x000BA0C0 File Offset: 0x000B90C0
		internal PdfGridCell NextCell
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
				return this.ᜅ();
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x000BA104 File Offset: 0x000B9104
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x000BA148 File Offset: 0x000B9148
		internal string RemainingString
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

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x000BA18C File Offset: 0x000B918C
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x000BA1D0 File Offset: 0x000B91D0
		internal bool FinishedDrawingCell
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
				return this.ᜌ;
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
				this.ᜌ = value;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x000BA214 File Offset: 0x000B9214
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x000BA258 File Offset: 0x000B9258
		internal PdfGridImagePosition ImagePosition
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
				return this.ᜎ;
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
				this.ᜎ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000AAD RID: 2733 RVA: 0x000BA29C File Offset: 0x000B929C
		public PdfGridCell()
		{
			this.ᜂ = 1;
			this.ᜃ = 1;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="row">The row.</param>
		// Token: 0x06000AAE RID: 2734 RVA: 0x000BA2E4 File Offset: 0x000B92E4
		public PdfGridCell(PdfGridRow row)
			: this()
		{
			this.ᜄ = row;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x000BA300 File Offset: 0x000B9300
		internal PdfStringLayoutResult ᜀ(PdfCanvas A_0, RectangleF A_1, bool A_2)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				PdfStringLayoutResult pdfStringLayoutResult;
				for (;;)
				{
					pdfStringLayoutResult = null;
					int num2 = 8;
					for (;;)
					{
						PdfFontBase pdfFontBase;
						PdfPen pdfPen;
						PdfBrush pdfBrush;
						RectangleF rectangleF;
						string text;
						switch (num2)
						{
						case 0:
							if (this.ᜌ)
							{
								num2 = 51;
								continue;
							}
							A_0.DrawString(this.ᜍ, pdfFontBase, pdfPen, pdfBrush, rectangleF, this.StringFormat);
							num2 = 2;
							continue;
						case 1:
							rectangleF.Height -= rectangleF.Y;
							A_1.Height -= A_1.Y;
							num2 = 19;
							continue;
						case 2:
							goto IL_01FE;
						case 3:
							num2 = 44;
							continue;
						case 4:
							goto IL_02CC;
						case 5:
							if (this.ᜋ)
							{
								num2 = 29;
								continue;
							}
							goto IL_03CF;
						case 6:
							num2 = 50;
							continue;
						case 7:
							if (!(this.ᜍ == string.Empty))
							{
								num2 = 28;
								continue;
							}
							num2 = 42;
							continue;
						case 8:
							if (A_2)
							{
								num2 = 34;
								continue;
							}
							goto IL_01BB;
						case 9:
							if (!this.ᜉ)
							{
								num2 = 24;
								continue;
							}
							goto IL_017C;
						case 10:
							num2 = 27;
							continue;
						case 11:
						{
							PdfLayoutResult pdfLayoutResult;
							this.Row.NestedGridLayoutResult = pdfLayoutResult;
							num2 = 46;
							continue;
						}
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_031D;
							default:
								if (false)
								{
								}
								this.ᜃ = 1;
								num2 = 48;
								continue;
							}
							break;
						case 13:
						{
							int num3;
							int num4;
							if (num3 > num4 + this.ᜃ)
							{
								num2 = 12;
								continue;
							}
							this.Row.Cells[num3].IsCellMergeContinue = false;
							this.Row.Cells[num3].IsRowMergeContinue = false;
							num3++;
							num2 = 20;
							continue;
						}
						case 14:
							if (this.Row.RowOverflowIndex > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_0356;
						case 15:
							if (rectangleF.Height >= A_0.ClientSize.Height)
							{
								num2 = 30;
								continue;
							}
							goto IL_0145;
						case 16:
							if (this.Style.Borders != null)
							{
								num2 = 31;
								continue;
							}
							return pdfStringLayoutResult;
						case 17:
							goto IL_03AA;
						case 18:
							goto IL_01FE;
						case 19:
							goto IL_0145;
						case 20:
							goto IL_05A1;
						case 21:
						{
							SizeF sizeF;
							if (sizeF.Width > rectangleF.Size.Width)
							{
								num2 = 26;
								continue;
							}
							PdfGrid pdfGrid = this.ᜆ as PdfGrid;
							pdfGrid.IsChildGrid = true;
							pdfGrid.ParentCell = this;
							spr\u1A62 spr_u1A = new spr\u1A62(pdfGrid);
							PdfGridLayoutFormat pdfGridLayoutFormat = new PdfGridLayoutFormat();
							pdfGridLayoutFormat.Layout = PdfLayoutType.Paginate;
							PdfLayoutParams pdfLayoutParams = new PdfLayoutParams();
							pdfLayoutParams.Page = A_0.Page;
							pdfLayoutParams.Bounds = rectangleF;
							pdfLayoutParams.Format = pdfGridLayoutFormat;
							PdfLayoutResult pdfLayoutResult = spr_u1A.ᜃ(pdfLayoutParams);
							num2 = 40;
							continue;
						}
						case 22:
							goto IL_0356;
						case 23:
						{
							SizeF sizeF = (this.ᜆ as PdfGrid).Size;
							num2 = 21;
							continue;
						}
						case 24:
							num2 = 5;
							continue;
						case 25:
							goto IL_05A1;
						case 26:
							goto IL_025C;
						case 27:
							if (this.Row.Grid.Style.AllowHorizontalOverflow)
							{
								goto IL_031D;
							}
							return pdfStringLayoutResult;
						case 28:
							num2 = 33;
							continue;
						case 29:
							goto IL_017C;
						case 30:
							num2 = 37;
							continue;
						case 31:
							this.ᜁ(ref A_0, A_1);
							num2 = 4;
							continue;
						case 32:
							if (!(this.ᜆ is string))
							{
								num2 = 45;
								continue;
							}
							goto IL_03AA;
						case 33:
							text = (string)this.ᜆ;
							goto IL_028F;
						case 34:
						{
							int num4 = this.Row.Cells.IndexOf(this);
							int num3 = num4 + 1;
							num2 = 25;
							continue;
						}
						case 35:
							if (this.Row.RowOverflowIndex == 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_03CF;
						case 36:
							num2 = 14;
							continue;
						case 37:
							if (this.Row.Grid.AllowCrossPages)
							{
								num2 = 1;
								continue;
							}
							rectangleF.Height = A_0.ClientSize.Height;
							A_1.Height = A_0.ClientSize.Height;
							num2 = 43;
							continue;
						case 38:
							if (this.ᜉ)
							{
								num2 = 10;
								continue;
							}
							return pdfStringLayoutResult;
						case 39:
							if (this.ᜍ != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_069E;
						case 40:
						{
							PdfLayoutResult pdfLayoutResult;
							PdfLayoutParams pdfLayoutParams;
							if (pdfLayoutParams.Page != pdfLayoutResult.Page)
							{
								num2 = 11;
								continue;
							}
							goto IL_069E;
						}
						case 41:
							if (this.ᜆ is PdfGrid)
							{
								num2 = 23;
								continue;
							}
							num2 = 32;
							continue;
						case 42:
							text = this.ᜍ;
							goto IL_028F;
						case 43:
							goto IL_0145;
						case 44:
							if (this.Row.Cells.IndexOf(this) == this.Row.RowOverflowIndex + 1)
							{
								num2 = 22;
								continue;
							}
							return pdfStringLayoutResult;
						case 45:
							num2 = 39;
							continue;
						case 46:
							goto IL_069E;
						case 47:
							goto IL_069E;
						case 48:
							goto IL_01BB;
						case 49:
							goto IL_04F6;
						case 50:
							if (true)
							{
							}
							if (this.ᜉ)
							{
								num2 = 49;
								continue;
							}
							goto IL_03CF;
						case 51:
							num2 = 7;
							continue;
						}
						break;
						IL_0145:
						rectangleF = this.ᜀ(rectangleF);
						num2 = 41;
						continue;
						IL_017C:
						num2 = 38;
						continue;
						IL_01BB:
						num2 = 9;
						continue;
						IL_01FE:
						pdfStringLayoutResult = A_0.StringLayoutResult;
						num2 = 47;
						continue;
						IL_028F:
						string text2 = text;
						A_0.DrawString(text2, pdfFontBase, pdfPen, pdfBrush, rectangleF, this.StringFormat);
						num2 = 18;
						continue;
						IL_031D:
						num2 = 36;
						continue;
						IL_0356:
						num2 = 35;
						continue;
						IL_03AA:
						num2 = 0;
						continue;
						IL_03CF:
						A_1 = this.ᜁ(A_1);
						this.ᜀ(ref A_0, A_1);
						pdfPen = this.ᜂ();
						pdfBrush = this.ᜃ();
						pdfFontBase = this.ᜄ();
						rectangleF = A_1;
						num2 = 15;
						continue;
						IL_05A1:
						num2 = 13;
						continue;
						IL_069E:
						num2 = 16;
					}
				}
				IL_025C:
				throw new PdfException(PdfNamedAction.b("슀\ue282\ueb84ꂆﶈꮊ\ue98cﶎ\uf090\ue492떔\uf896\uf798ﺚ붜\uf09e펠莢좤좦\udba8캪趬욮\udfb0\uddb2킴얶馸\udcba쾼횾ꗀ냂\ue9c4\ue7c6ꟈ\ua4ca\uedcc\uaace뿐볒ꃔ냖뇘ﯚ껜꿞胠胢胤쟦裨鷪賬蛮鷰鋲韴鯶鳸\udbfa鯼郾猀⌂氄猆✈", num));
				IL_02CC:
				return pdfStringLayoutResult;
				IL_04F6:
				return pdfStringLayoutResult;
			}
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x000BAA50 File Offset: 0x000B9A50
		private float ᜆ()
		{
			switch (0)
			{
			default:
			{
				float num;
				for (;;)
				{
					num = 0f;
					PdfStringLayouter pdfStringLayouter = new PdfStringLayouter();
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							PdfStringLayoutResult pdfStringLayoutResult = pdfStringLayouter.Layout((string)this.ᜆ, this.ᜄ(), this.StringFormat, new SizeF(float.MaxValue, float.MaxValue));
							num += pdfStringLayoutResult.ActualSize.Width;
							num += (this.Style.Borders.Left.Width + this.Style.Borders.Right.Width) * 2f;
							num2 = 5;
							continue;
						}
						case 1:
							if (true)
							{
							}
							if (this.ᜆ is string)
							{
								num2 = 0;
								continue;
							}
							num2 = 4;
							continue;
						case 2:
							goto IL_00A6;
						case 3:
							for (;;)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_007A;
								}
							}
							IL_007A:
							if (false)
							{
							}
							num = (this.ᜆ as PdfGrid).Size.Width;
							num2 = 2;
							continue;
						case 4:
							if (this.ᜆ is PdfGrid)
							{
								num2 = 3;
								continue;
							}
							goto IL_015F;
						case 5:
							goto IL_015D;
						}
						break;
					}
				}
				IL_00A6:
				IL_015D:
				IL_015F:
				num += this.Row.Grid.Style.CellPadding.Left + this.Row.Grid.Style.CellPadding.Right;
				return num + this.Row.Grid.Style.CellSpacing;
			}
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000BAC10 File Offset: 0x000B9C10
		internal float ᜊ()
		{
			switch (0)
			{
			default:
			{
				float num2;
				for (;;)
				{
					IL_006F:
					float num = this.ᜀ();
					num -= this.ᜄ.Grid.Style.CellPadding.Right + this.ᜄ.Grid.Style.CellPadding.Left;
					num -= this.Style.Borders.Left.Width + this.Style.Borders.Right.Width;
					num2 = 0f;
					PdfStringLayouter pdfStringLayouter = new PdfStringLayouter();
					int num3 = 8;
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
							string text;
							switch (num3)
							{
							case 0:
								if (this.ᜆ is PdfGrid)
								{
									num3 = 13;
									continue;
								}
								goto IL_02B9;
							case 1:
								if (string.IsNullOrEmpty(this.ᜍ))
								{
									goto IL_02AB;
								}
								num3 = 12;
								continue;
							case 2:
								goto IL_01AE;
							case 3:
								num3 = 7;
								continue;
							case 4:
								goto IL_0274;
							case 5:
								if (true)
								{
								}
								num3 = 1;
								continue;
							case 6:
								goto IL_0115;
							case 7:
								if (this.ᜍ != null)
								{
									num3 = 2;
									continue;
								}
								num3 = 0;
								continue;
							case 8:
								if (!(this.ᜆ is string))
								{
									num3 = 3;
									continue;
								}
								goto IL_01AE;
							case 9:
								num3 = 10;
								continue;
							case 10:
								text = (string)this.ᜆ;
								goto IL_023C;
							case 11:
								if (!this.ᜌ)
								{
									num3 = 5;
									continue;
								}
								goto IL_0115;
							case 12:
								text = this.ᜍ;
								goto IL_023C;
							case 13:
								num2 = (this.ᜆ as PdfGrid).Size.Height;
								num3 = 4;
								continue;
							case 14:
								goto IL_0188;
							}
							goto IL_006F;
							IL_0115:
							string text2;
							PdfStringLayoutResult pdfStringLayoutResult = pdfStringLayouter.Layout(text2, this.ᜄ(), this.StringFormat, new SizeF(num, float.MaxValue));
							num2 += pdfStringLayoutResult.ActualSize.Height;
							num2 += (this.Style.Borders.Top.Width + this.Style.Borders.Bottom.Width) * 2f;
							num3 = 14;
							continue;
							IL_01AE:
							text2 = (string)this.ᜆ;
							num3 = 11;
							continue;
							IL_023C:
							text2 = text;
							num3 = 6;
							continue;
						}
						}
						IL_02AB:
						num3 = 9;
					}
				}
				IL_0188:
				IL_0274:
				IL_02B9:
				num2 += this.Row.Grid.Style.CellPadding.Top + this.Row.Grid.Style.CellPadding.Bottom;
				return num2 + this.Row.Grid.Style.CellSpacing;
			}
			}
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000BAF28 File Offset: 0x000B9F28
		private RectangleF ᜁ(RectangleF A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					float cellSpacing = this.Row.Grid.Style.CellSpacing;
					int num = 13;
					for (;;)
					{
						int num3;
						int num4;
						int num5;
						float num6;
						int num7;
						int num8;
						float num9;
						int num10;
						int num11;
						switch (num)
						{
						case 0:
							goto IL_0294;
						case 1:
							goto IL_0437;
						case 2:
						{
							int num2;
							if (this.Row.Grid.Rows[num2].Cells[num3].ᜉ)
							{
								num = 46;
								continue;
							}
							goto IL_02DF;
						}
						case 3:
							if (this.Row.RowOverflowIndex > 0)
							{
								num = 25;
								continue;
							}
							goto IL_04A4;
						case 4:
							if (num4 == 1)
							{
								num = 20;
								continue;
							}
							goto IL_056C;
						case 5:
							goto IL_03F1;
						case 6:
							goto IL_0604;
						case 7:
							if (this.ᜉ)
							{
								num = 10;
								continue;
							}
							goto IL_02DF;
						case 8:
							goto IL_02BB;
						case 9:
							goto IL_0212;
						case 10:
						{
							int num2 = num5 + 1;
							num = 34;
							continue;
						}
						case 11:
							num6 -= this.Row.Grid.Style.CellSpacing;
							A_0.Width = num6;
							num = 40;
							continue;
						case 12:
							goto IL_02DF;
						case 13:
							if (cellSpacing > 0f)
							{
								num = 21;
								continue;
							}
							goto IL_05BF;
						case 14:
							if (num7 == 1)
							{
								num = 16;
								continue;
							}
							goto IL_02DF;
						case 15:
							if (this.RowSpan <= 1)
							{
								num = 29;
								continue;
							}
							goto IL_0212;
						case 16:
							num = 7;
							continue;
						case 17:
							if (this.Row.RowSpanExists)
							{
								num = 9;
								continue;
							}
							return A_0;
						case 18:
							goto IL_056C;
						case 19:
							if (num3 == this.Row.RowOverflowIndex + 1)
							{
								num = 26;
								continue;
							}
							goto IL_04A4;
						case 20:
							num = 27;
							continue;
						case 21:
							A_0 = new RectangleF(A_0.X + cellSpacing, A_0.Y + cellSpacing, A_0.Width - cellSpacing, A_0.Height - cellSpacing);
							num = 35;
							continue;
						case 22:
							if (true)
							{
							}
							goto IL_0174;
						case 23:
							goto IL_01A9;
						case 24:
							return A_0;
						case 25:
							num = 19;
							continue;
						case 26:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03F1;
							default:
								if (false)
								{
								}
								num = 33;
								continue;
							}
							break;
						case 27:
							if (this.ᜉ)
							{
								num = 5;
								continue;
							}
							goto IL_056C;
						case 28:
							if (num8 >= this.Row.Grid.Columns.Count)
							{
								num = 18;
								continue;
							}
							num = 41;
							continue;
						case 29:
							num = 17;
							continue;
						case 30:
							goto IL_0437;
						case 31:
							if (this.ColumnSpan <= 1)
							{
								num = 42;
								continue;
							}
							goto IL_0174;
						case 32:
						{
							int num2;
							if (num2 >= this.Row.Grid.Rows.Count)
							{
								num = 12;
								continue;
							}
							num = 2;
							continue;
						}
						case 33:
							if (this.ᜉ)
							{
								num = 22;
								continue;
							}
							goto IL_04A4;
						case 34:
							goto IL_01A9;
						case 35:
							goto IL_05BF;
						case 36:
							num9 -= this.Row.Grid.Style.CellSpacing;
							A_0.Height = num9;
							num = 24;
							continue;
						case 37:
							goto IL_0294;
						case 38:
							num4++;
							num8++;
							num = 30;
							continue;
						case 39:
							num4 = this.Row.RowOverflowIndex - num3 + 1;
							num = 8;
							continue;
						case 40:
							goto IL_04A4;
						case 41:
							if (this.Row.Cells[num8].ᜉ)
							{
								num = 38;
								continue;
							}
							goto IL_056C;
						case 42:
							num = 3;
							continue;
						case 43:
							if (num10 >= num3 + num4)
							{
								num = 11;
								continue;
							}
							num6 += this.Row.Grid.Columns[num10].Width;
							num10++;
							num = 0;
							continue;
						case 44:
							if (num3 < this.Row.RowOverflowIndex)
							{
								num = 39;
								continue;
							}
							goto IL_02BB;
						case 45:
							if (num11 >= num5 + num7)
							{
								num = 36;
								continue;
							}
							num9 += this.Row.Grid.Rows[num11].Height;
							num11++;
							num = 6;
							continue;
						case 46:
						{
							num7++;
							int num2;
							num2++;
							num = 23;
							continue;
						}
						case 47:
							goto IL_0604;
						}
						break;
						IL_0174:
						num4 = this.ColumnSpan;
						num = 44;
						continue;
						IL_01A9:
						num = 32;
						continue;
						IL_0212:
						num7 = this.RowSpan;
						num5 = this.Row.Grid.Rows.IndexOf(this.Row);
						num = 14;
						continue;
						IL_0294:
						num = 43;
						continue;
						IL_02BB:
						num = 4;
						continue;
						IL_02DF:
						num9 = 0f;
						num11 = num5;
						num = 47;
						continue;
						IL_03F1:
						num8 = num3 + 1;
						num = 1;
						continue;
						IL_0437:
						num = 28;
						continue;
						IL_04A4:
						num = 15;
						continue;
						IL_056C:
						num6 = 0f;
						num10 = num3;
						num = 37;
						continue;
						IL_05BF:
						num3 = this.Row.Cells.IndexOf(this);
						num = 31;
						continue;
						IL_0604:
						num = 45;
					}
				}
				return A_0;
			}
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x000BB590 File Offset: 0x000BA590
		private RectangleF ᜀ(RectangleF A_0)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return A_0;
				case 1:
				{
					SizeF sizeF = (this.ᜆ as PdfGrid).Size;
					A_0.Width -= this.ᜄ.Grid.Style.CellPadding.Right + this.ᜄ.Grid.Style.CellPadding.Left;
					A_0.Height -= this.ᜄ.Grid.Style.CellPadding.Bottom + this.ᜄ.Grid.Style.CellPadding.Top;
					A_0.X += this.ᜄ.Grid.Style.CellPadding.Left + (A_0.Width - sizeF.Width) / 2f;
					A_0.Y += this.ᜄ.Grid.Style.CellPadding.Top + (A_0.Height - sizeF.Height) / 2f;
					num = 0;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0125;
					default:
						goto IL_0146;
					}
					break;
				}
				if (true)
				{
				}
				if (this.ᜆ is PdfGrid)
				{
					num = 1;
					continue;
				}
				A_0.X += this.ᜄ.Grid.Style.CellPadding.Left;
				A_0.Y += this.ᜄ.Grid.Style.CellPadding.Top;
				A_0.Width -= this.ᜄ.Grid.Style.CellPadding.Right + this.ᜄ.Grid.Style.CellPadding.Left;
				A_0.Height -= this.ᜄ.Grid.Style.CellPadding.Bottom + this.ᜄ.Grid.Style.CellPadding.Top;
				IL_0125:
				num = 2;
			}
			IL_0146:
			if (false)
			{
			}
			return A_0;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x000BB814 File Offset: 0x000BA814
		internal void ᜁ(ref PdfCanvas A_0, RectangleF A_1)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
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
						if (!this.Style.Borders.IsAll)
						{
							goto IL_017D;
						}
						break;
					}
					num = 2;
					continue;
				case 1:
					A_1.X += this.Style.Borders.Left.Width;
					A_1.Y += this.Style.Borders.Top.Width;
					A_1.Width -= this.Style.Borders.Right.Width;
					A_1.Height -= this.Style.Borders.Bottom.Width;
					num = 4;
					continue;
				case 2:
					goto IL_00DC;
				case 4:
					goto IL_008D;
				}
				if (this.Row.Grid.Style.BorderOverlapStyle == PdfBorderOverlapStyle.Inside)
				{
					num = 1;
					continue;
				}
				IL_008D:
				num = 0;
			}
			IL_00DC:
			this.ᜀ(ref A_0, this.ᜅ.Borders.Left);
			A_0.DrawRectangle(this.ᜅ.Borders.Left, A_1);
			A_0.Restore();
			return;
			IL_017D:
			PointF location = new PointF(A_1.X, A_1.Y + A_1.Height);
			PointF location2 = A_1.Location;
			PdfPen pdfPen = this.ᜅ.Borders.Left;
			this.ᜀ(ref A_0, pdfPen);
			A_0.DrawLine(pdfPen, location, location2);
			A_0.Restore();
			location = new PointF(A_1.X + A_1.Width, A_1.Y);
			location2 = new PointF(A_1.X + A_1.Width, A_1.Y + A_1.Height);
			pdfPen = this.ᜅ.Borders.Right;
			this.ᜀ(ref A_0, pdfPen);
			A_0.DrawLine(pdfPen, location, location2);
			A_0.Restore();
			location = A_1.Location;
			location2 = new PointF(A_1.X + A_1.Width, A_1.Y);
			pdfPen = this.ᜅ.Borders.Top;
			this.ᜀ(ref A_0, pdfPen);
			A_0.DrawLine(pdfPen, location, location2);
			A_0.Restore();
			location = new PointF(A_1.X + A_1.Width, A_1.Y + A_1.Height);
			location2 = new PointF(A_1.X, A_1.Y + A_1.Height);
			pdfPen = this.ᜅ.Borders.Bottom;
			this.ᜀ(ref A_0, pdfPen);
			A_0.DrawLine(pdfPen, location, location2);
			A_0.Restore();
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x000BBB14 File Offset: 0x000BAB14
		private void ᜀ(ref PdfCanvas A_0, PdfPen A_1)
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
			float num = (float)A_1.Color.A / 255f;
			A_0.Save();
			A_0.SetTransparency(num);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x000BBB78 File Offset: 0x000BAB78
		private PdfGridCell ᜅ()
		{
			int num = this.ᜄ.Cells.IndexOf(this);
			if (num + 1 > this.ᜄ.Cells.Count)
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
					return null;
				}
			}
			if (true)
			{
			}
			return this.ᜄ.Cells[num + 1];
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x000BBBF4 File Offset: 0x000BABF4
		private void ᜀ(ref PdfCanvas A_0, RectangleF A_1)
		{
			switch (0)
			{
			default:
			{
				PdfImage backgroundImage;
				float width;
				float height;
				float num5;
				float num6;
				for (;;)
				{
					PdfBrush pdfBrush = this.ᜁ();
					int num = 17;
					for (;;)
					{
						float num3;
						Bitmap bitmap;
						Bitmap bitmap2;
						MemoryStream memoryStream;
						float num4;
						Bitmap bitmap3;
						Bitmap bitmap4;
						MemoryStream memoryStream2;
						Bitmap bitmap5;
						MemoryStream memoryStream3;
						Bitmap bitmap6;
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							num = 8;
							continue;
						case 1:
						{
							PdfUnitConvertor pdfUnitConvertor;
							float num2 = pdfUnitConvertor.ConvertToPixels(A_1.Bottom - num3, PdfGraphicsUnit.Point);
							Rectangle rectangle = new Rectangle(0, 0, backgroundImage.Width, (int)num2);
							bitmap = new Bitmap(backgroundImage.InternalImage, new Size(backgroundImage.Width, backgroundImage.Height));
							bitmap2 = bitmap.Clone(rectangle, bitmap.PixelFormat);
							memoryStream = new MemoryStream();
							num = 45;
							continue;
						}
						case 2:
							goto IL_02B3;
						case 3:
							goto IL_0204;
						case 4:
							goto IL_09DE;
						case 5:
							if (backgroundImage.InternalImage is Metafile)
							{
								num = 42;
								continue;
							}
							bitmap2.Save(memoryStream, ImageFormat.Jpeg);
							num = 20;
							continue;
						case 6:
							goto IL_0223;
						case 7:
							if (num4 >= A_1.Right)
							{
								num = 29;
								continue;
							}
							num = 30;
							continue;
						case 8:
							if (num3 + backgroundImage.PhysicalDimension.Height > A_1.Bottom)
							{
								num = 18;
								continue;
							}
							goto IL_070D;
						case 9:
							num = 23;
							continue;
						case 10:
							goto IL_08D0;
						case 11:
							if (this.ᜎ == PdfGridImagePosition.Stretch)
							{
								num = 37;
								continue;
							}
							num = 25;
							continue;
						case 12:
							goto IL_0663;
						case 13:
							if (!Image.IsAlphaPixelFormat(backgroundImage.InternalImage.PixelFormat))
							{
								num = 9;
								continue;
							}
							goto IL_0775;
						case 14:
							width = A_1.Width;
							height = A_1.Height;
							num5 = backgroundImage.PhysicalDimension.Width;
							num6 = backgroundImage.PhysicalDimension.Height;
							num = 51;
							continue;
						case 15:
							goto IL_02F6;
						case 16:
							if (!Image.IsAlphaPixelFormat(backgroundImage.InternalImage.PixelFormat))
							{
								num = 27;
								continue;
							}
							goto IL_0204;
						case 17:
							if (pdfBrush != null)
							{
								num = 33;
								continue;
							}
							goto IL_0748;
						case 18:
						{
							PdfUnitConvertor pdfUnitConvertor;
							float num7 = pdfUnitConvertor.ConvertToPixels(A_1.Right - num4, PdfGraphicsUnit.Point);
							float num2 = pdfUnitConvertor.ConvertToPixels(A_1.Bottom - num3, PdfGraphicsUnit.Point);
							Rectangle rectangle2 = new Rectangle(0, 0, (int)num7, (int)num2);
							bitmap3 = new Bitmap(backgroundImage.InternalImage, new Size(backgroundImage.Width, backgroundImage.Height));
							bitmap4 = bitmap3.Clone(rectangle2, bitmap3.PixelFormat);
							memoryStream2 = new MemoryStream();
							num = 13;
							continue;
						}
						case 19:
							if (A_1.Height >= (float)backgroundImage.Height)
							{
								num = 26;
								continue;
							}
							goto IL_01FA;
						case 20:
							goto IL_02B3;
						case 21:
							goto IL_0223;
						case 22:
							goto IL_0248;
						case 23:
							if (backgroundImage.InternalImage is Metafile)
							{
								num = 49;
								continue;
							}
							bitmap4.Save(memoryStream2, ImageFormat.Jpeg);
							num = 22;
							continue;
						case 24:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06AA;
							default:
							{
								if (false)
								{
								}
								if (num3 >= A_1.Bottom)
								{
									num = 35;
									continue;
								}
								float x;
								num4 = x;
								num = 32;
								continue;
							}
							}
							break;
						case 25:
							if (this.ᜎ == PdfGridImagePosition.Center)
							{
								num = 50;
								continue;
							}
							num = 54;
							continue;
						case 26:
							num = 47;
							continue;
						case 27:
							num = 34;
							continue;
						case 28:
							goto IL_087D;
						case 29:
							num3 += backgroundImage.PhysicalDimension.Height;
							num = 15;
							continue;
						case 30:
							if (num4 + backgroundImage.PhysicalDimension.Width > A_1.Right)
							{
								num = 0;
								continue;
							}
							goto IL_070D;
						case 31:
							goto IL_0223;
						case 32:
							goto IL_087D;
						case 33:
							A_0.Save();
							A_0.DrawRectangle(pdfBrush, A_1);
							A_0.Restore();
							num = 46;
							continue;
						case 34:
							if (backgroundImage.InternalImage is Metafile)
							{
								num = 3;
								continue;
							}
							bitmap5.Save(memoryStream3, ImageFormat.Jpeg);
							num = 4;
							continue;
						case 35:
							goto IL_0338;
						case 36:
							if (num3 + backgroundImage.PhysicalDimension.Height > A_1.Bottom)
							{
								num = 1;
								continue;
							}
							A_0.DrawImage(backgroundImage, new PointF(num4, num3));
							num = 6;
							continue;
						case 37:
							goto IL_0708;
						case 38:
							if (height > width)
							{
								goto IL_06AA;
							}
							return;
						case 39:
							goto IL_09DE;
						case 40:
							num = 5;
							continue;
						case 41:
							goto IL_0248;
						case 42:
							goto IL_01DB;
						case 43:
							goto IL_0223;
						case 44:
							goto IL_02F6;
						case 45:
							if (!Image.IsAlphaPixelFormat(backgroundImage.InternalImage.PixelFormat))
							{
								num = 40;
								continue;
							}
							goto IL_01DB;
						case 46:
							goto IL_0748;
						case 47:
							if (A_1.Width < (float)backgroundImage.Width)
							{
								num = 10;
								continue;
							}
							num = 11;
							continue;
						case 48:
							goto IL_06B6;
						case 49:
							goto IL_0775;
						case 50:
							goto IL_03A9;
						case 51:
							if (height <= width)
							{
								num = 12;
								continue;
							}
							num = 38;
							continue;
						case 52:
							if (num4 + backgroundImage.PhysicalDimension.Width > A_1.Right)
							{
								num = 53;
								continue;
							}
							num = 36;
							continue;
						case 53:
						{
							PdfUnitConvertor pdfUnitConvertor;
							float num7 = pdfUnitConvertor.ConvertToPixels(A_1.Right - num4, PdfGraphicsUnit.Point);
							Rectangle rectangle3 = new Rectangle(0, 0, (int)num7, backgroundImage.Height);
							bitmap6 = new Bitmap(backgroundImage.InternalImage, new Size(backgroundImage.Width, backgroundImage.Height));
							bitmap5 = bitmap6.Clone(rectangle3, bitmap6.PixelFormat);
							memoryStream3 = new MemoryStream();
							num = 16;
							continue;
						}
						case 54:
							if (this.ᜎ == PdfGridImagePosition.Fit)
							{
								num = 14;
								continue;
							}
							num = 58;
							continue;
						case 55:
						{
							float x = A_1.X;
							float y = A_1.Y;
							num4 = x;
							num3 = y;
							float width2 = A_1.Width;
							PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor();
							num = 44;
							continue;
						}
						case 56:
							backgroundImage = this.Style.BackgroundImage;
							num = 19;
							continue;
						case 57:
							if (this.Style.BackgroundImage != null)
							{
								num = 56;
								continue;
							}
							return;
						case 58:
							if (this.ᜎ == PdfGridImagePosition.Tile)
							{
								num = 55;
								continue;
							}
							return;
						}
						break;
						IL_01DB:
						bitmap2.Save(memoryStream, ImageFormat.Png);
						num = 2;
						continue;
						IL_0204:
						bitmap5.Save(memoryStream3, ImageFormat.Png);
						num = 39;
						continue;
						IL_0223:
						num4 += backgroundImage.PhysicalDimension.Width;
						num = 28;
						continue;
						IL_0248:
						PdfBitmap pdfBitmap = new PdfBitmap(memoryStream2);
						A_0.DrawImage(pdfBitmap, num4, num3);
						memoryStream2.Dispose();
						bitmap3.Dispose();
						bitmap4.Dispose();
						pdfBitmap.Dispose();
						num = 31;
						continue;
						IL_02B3:
						PdfBitmap pdfBitmap2 = new PdfBitmap(memoryStream);
						A_0.DrawImage(pdfBitmap2, num4, num3);
						memoryStream.Dispose();
						bitmap.Dispose();
						bitmap2.Dispose();
						pdfBitmap2.Dispose();
						num = 21;
						continue;
						IL_02F6:
						num = 24;
						continue;
						IL_06AA:
						num = 48;
						continue;
						IL_070D:
						num = 52;
						continue;
						IL_0748:
						num = 57;
						continue;
						IL_0775:
						bitmap4.Save(memoryStream2, ImageFormat.Png);
						num = 41;
						continue;
						IL_087D:
						num = 7;
						continue;
						IL_09DE:
						PdfBitmap pdfBitmap3 = new PdfBitmap(memoryStream3);
						A_0.DrawImage(pdfBitmap3, num4, num3);
						memoryStream3.Dispose();
						bitmap6.Dispose();
						bitmap5.Dispose();
						pdfBitmap3.Dispose();
						num = 43;
					}
				}
				IL_01FA:
				A_0.DrawImage(backgroundImage, A_1);
				return;
				IL_0338:
				return;
				IL_03A9:
				float num8 = A_1.X + A_1.Width / 2f;
				float num9 = A_1.Y + A_1.Height / 2f;
				float num10 = num8 - (float)(backgroundImage.Width / 2);
				float num11 = num9 - (float)(backgroundImage.Height / 2);
				A_0.DrawImage(backgroundImage, num10, num11, (float)backgroundImage.Width, (float)backgroundImage.Height);
				return;
				IL_0663:
				float num12 = A_1.Y;
				float num13 = height / num6;
				num6 = height;
				num5 *= num13;
				float num14 = A_1.X + (A_1.Width - num5) / 2f;
				A_0.DrawImage(backgroundImage, num14, num12, num5, num6);
				return;
				IL_06B6:
				num14 = A_1.X;
				num13 = width / num5;
				num5 = width;
				num6 *= num13;
				num12 = A_1.Y + (A_1.Height - num6) / 2f;
				A_0.DrawImage(backgroundImage, num14, num12, num5, num6);
				return;
				IL_0708:
				A_0.DrawImage(this.Style.BackgroundImage, A_1);
				return;
				IL_08D0:
				goto IL_01FA;
			}
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x000BC624 File Offset: 0x000BB624
		private PdfFontBase ᜄ()
		{
			int num = 3;
			PdfFontBase pdfFontBase;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if ((pdfFontBase = this.Row.Grid.Style.Font) == null)
					{
						num = 2;
						continue;
					}
					return pdfFontBase;
				case 1:
					if ((pdfFontBase = this.Row.Style.Font) == null)
					{
						num = 0;
						continue;
					}
					return pdfFontBase;
				case 2:
					goto IL_00AB;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AB;
				default:
					if (false)
					{
					}
					if ((pdfFontBase = this.Style.Font) != null)
					{
						return pdfFontBase;
					}
					num = 1;
					break;
				}
			}
			IL_00AB:
			pdfFontBase = PdfNewDocument.DefaultFont;
			return pdfFontBase;
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x000BC6E4 File Offset: 0x000BB6E4
		private PdfBrush ᜃ()
		{
			int num = 2;
			PdfBrush pdfBrush;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if ((pdfBrush = this.Row.Grid.Style.TextBrush) == null)
					{
						num = 1;
						continue;
					}
					return pdfBrush;
				case 1:
					goto IL_00AB;
				case 3:
					if (true)
					{
					}
					if ((pdfBrush = this.Row.Style.TextBrush) == null)
					{
						num = 0;
						continue;
					}
					return pdfBrush;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AB;
				default:
					if (false)
					{
					}
					if ((pdfBrush = this.Style.TextBrush) != null)
					{
						return pdfBrush;
					}
					num = 3;
					break;
				}
			}
			IL_00AB:
			pdfBrush = PdfBrushes.Black;
			return pdfBrush;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x000BC7A4 File Offset: 0x000BB7A4
		private PdfPen ᜂ()
		{
			int num = 1;
			PdfPen pdfPen;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0081;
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
						break;
					}
					break;
				case 2:
					if ((pdfPen = this.Row.Style.TextPen) == null)
					{
						num = 0;
						continue;
					}
					return pdfPen;
				}
				goto IL_0042;
				IL_0053:
				if (true)
				{
				}
				num = 2;
				continue;
				IL_0042:
				if ((pdfPen = this.Style.TextPen) == null)
				{
					goto IL_0053;
				}
				return pdfPen;
			}
			IL_0081:
			pdfPen = this.Row.Grid.Style.TextPen;
			return pdfPen;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x000BC84C File Offset: 0x000BB84C
		private PdfBrush ᜁ()
		{
			int num = 0;
			PdfBrush pdfBrush;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if ((pdfBrush = this.Row.Style.BackgroundBrush) != null)
					{
						return pdfBrush;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_0081;
				}
				if ((pdfBrush = this.Style.BackgroundBrush) != null)
				{
					return pdfBrush;
				}
				num = 1;
			}
			IL_0081:
			pdfBrush = this.Row.Grid.Style.BackgroundBrush;
			return pdfBrush;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x000BC8F4 File Offset: 0x000BB8F4
		private float ᜀ()
		{
			switch (0)
			{
			default:
			{
				float num3;
				for (;;)
				{
					IL_0031:
					int num;
					int num2;
					int columnSpan;
					int num4;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0081:
						num = 2;
						break;
					default:
						if (false)
						{
						}
						num2 = this.Row.Cells.IndexOf(this);
						columnSpan = this.ColumnSpan;
						num3 = 0f;
						num4 = 0;
						if (true)
						{
						}
						num = 3;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00CC;
						case 1:
							return num3;
						case 2:
							if (num4 >= columnSpan)
							{
								num = 1;
								continue;
							}
							num3 += this.Row.Grid.Columns[num2 + num4].Width;
							num4++;
							num = 0;
							continue;
						case 3:
							goto IL_007F;
						}
						goto IL_0031;
					}
					IL_007F:
					IL_00CC:
					goto IL_0081;
				}
				return num3;
			}
			}
		}

		// Token: 0x04000B05 RID: 2821
		private float ᜀ = float.MinValue;

		// Token: 0x04000B06 RID: 2822
		private bool[] \u25D8\u00AC\u0097\u009E;

		// Token: 0x04000B07 RID: 2823
		private float ᜁ = float.MinValue;

		// Token: 0x04000B08 RID: 2824
		private int ᜂ;

		// Token: 0x04000B09 RID: 2825
		private int ᜃ;

		// Token: 0x04000B0A RID: 2826
		private float[] \u2460\u0098\u00A7\u00A9;

		// Token: 0x04000B0B RID: 2827
		private PdfGridRow ᜄ;

		// Token: 0x04000B0C RID: 2828
		private bool[] \u25D8\u0080\u0091\u0094;

		// Token: 0x04000B0D RID: 2829
		private long[] \u2593\u00A1\u0096\u0080;

		// Token: 0x04000B0E RID: 2830
		private PdfGridCellStyle ᜅ;

		// Token: 0x04000B0F RID: 2831
		private object ᜆ;

		// Token: 0x04000B10 RID: 2832
		private PdfStringFormat ᜇ;

		// Token: 0x04000B11 RID: 2833
		private bool ᜈ;

		// Token: 0x04000B12 RID: 2834
		private bool ᜉ;

		// Token: 0x04000B13 RID: 2835
		private bool ᜊ;

		// Token: 0x04000B14 RID: 2836
		private bool ᜋ;

		// Token: 0x04000B15 RID: 2837
		private int[] \u25D9\u0082\u009E\u008F;

		// Token: 0x04000B16 RID: 2838
		private bool ᜌ = true;

		// Token: 0x04000B17 RID: 2839
		private string ᜍ;

		// Token: 0x04000B18 RID: 2840
		private PdfGridImagePosition ᜎ = PdfGridImagePosition.Stretch;
	}
}
