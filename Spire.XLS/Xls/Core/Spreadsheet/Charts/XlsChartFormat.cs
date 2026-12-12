using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Xls.Charts;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet.Charts
{
	// Token: 0x020001A9 RID: 425
	public class XlsChartFormat : XlsObject, IChartFormat, ICloneParent
	{
		/// <summary>
		/// Vary color for each data point.
		/// </summary>
		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001642 RID: 5698 RVA: 0x000D6DC4 File Offset: 0x000D5DC4
		// (set) Token: 0x06001643 RID: 5699 RVA: 0x000D6E08 File Offset: 0x000D5E08
		public bool IsVeryColor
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
				return this.IsVaryColor;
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
				this.IsVaryColor = value;
			}
		}

		/// <summary>
		/// Vary color for each data point.
		/// </summary>
		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001644 RID: 5700 RVA: 0x000D6E4C File Offset: 0x000D5E4C
		// (set) Token: 0x06001645 RID: 5701 RVA: 0x000D6E94 File Offset: 0x000D5E94
		public bool IsVaryColor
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
				return this.ChartChartFormatRecord.ᜂ();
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
				this.ChartChartFormatRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// Returns data format. Read-only.
		/// </summary>
		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001646 RID: 5702 RVA: 0x000D6EDC File Offset: 0x000D5EDC
		internal IChartSerieDataFormat SerieDataFormat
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
				return this.DataFormat;
			}
		}

		/// <summary>
		/// Space between bars ( -100 : 100 ).
		/// </summary>
		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001647 RID: 5703 RVA: 0x000D6F20 File Offset: 0x000D5F20
		// (set) Token: 0x06001648 RID: 5704 RVA: 0x000D6F94 File Offset: 0x000D5F94
		public int Overlap
		{
			get
			{
				int num = 5;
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
					if (!this.\u171B.IsChart3D)
					{
						return this.BarRecord.ᜅ();
					}
					break;
				}
				throw new NotSupportedException(RecordTableEnumerator.b("琺䬼娾㍀⽂⑄㝆楈⡊ⱌⅎ㽐㱒⅔睖㭘㹚絜ⱞᑠ።ᕤࡦ᭨Ὢ\u086c୮兰ᕲ\u1a74ն奸䡺\u197c彾\ue280\ueb82\ue484\uf586ﶈꖊ", num));
			}
			set
			{
				int num = 13;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						if (value >= -100)
						{
							num2 = 3;
							continue;
						}
						goto IL_00D5;
					case 2:
						if (true)
						{
						}
						if (value > 100)
						{
							num2 = 6;
							continue;
						}
						goto IL_011D;
					case 3:
						goto IL_005D;
					case 4:
						if (this.\u171B.IsChart3D)
						{
							num2 = 8;
							continue;
						}
						goto IL_007F;
					case 5:
						if (!this.\u171B.ParentWorkbook.Loading)
						{
							num2 = 0;
							continue;
						}
						goto IL_005D;
					case 6:
						goto IL_007D;
					case 8:
						goto IL_00D3;
					case 9:
						num2 = 4;
						continue;
					}
					if (!this.\u171B.ParentWorkbook.Loading)
					{
						num2 = 9;
						continue;
					}
					goto IL_007F;
					IL_005D:
					num2 = 2;
					continue;
					IL_007F:
					num2 = 5;
				}
				IL_007D:
				goto IL_00D5;
				IL_00D3:
				throw new NotSupportedException(RecordTableEnumerator.b("\u0c42㍄≆㭈❊ⱌ㽎煐げ㑔㥖㝘㑚⥜罞\u0360٢䕤ᑦᱨ᭪ᵬnͰݲ\u1074፶奸ᵺቼൾꆀ낂\ue184Ꞇ\uea88\ue38a\uec8cﶎ\ue590붒", num));
				IL_00D5:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㕂⑄⭆㱈⹊", num));
				IL_011D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D5;
				default:
					if (false)
					{
					}
					this.BarRecord.ᜀ(value);
					return;
				}
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001649 RID: 5705 RVA: 0x000D70E8 File Offset: 0x000D60E8
		// (set) Token: 0x0600164A RID: 5706 RVA: 0x000D7150 File Offset: 0x000D6150
		public int GapWidth
		{
			get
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
					if (this.\u1712.TypeCode == TBIFFRecord.ChartBar)
					{
						return (int)this.BarRecord.ᜄ();
					}
					break;
				}
				if (true)
				{
				}
				return (int)this.BoppopRecord.ᜈ();
			}
			set
			{
				int num = 5;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						num2 = 3;
						continue;
					case 2:
						num2 = 7;
						continue;
					case 3:
						if (value >= 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0122;
					case 4:
						goto IL_00B2;
					case 5:
						goto IL_0120;
					case 6:
						goto IL_00D0;
					case 7:
						if (value > 200)
						{
							num2 = 5;
							continue;
						}
						goto IL_0136;
					case 8:
						if (value >= 5)
						{
							num2 = 2;
							continue;
						}
						goto IL_00D2;
					case 9:
						if (value > 500)
						{
							num2 = 6;
							continue;
						}
						goto IL_00A4;
					}
					if (this.\u1712.TypeCode != TBIFFRecord.ChartBar)
					{
						num2 = 8;
						continue;
					}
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
						num2 = 1;
						continue;
					}
					IL_00B2:
					num2 = 9;
				}
				IL_00A4:
				this.BarRecord.ᜀ((ushort)value);
				return;
				IL_00D0:
				goto IL_0122;
				IL_00D2:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("簺尼伾ᙀ⩂⅄㍆ⅈ", num));
				IL_0120:
				goto IL_00D2;
				IL_0122:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("簺尼伾ᙀ⩂⅄㍆ⅈ", num));
				IL_0136:
				this.BoppopRecord.ᜂ((ushort)value);
			}
		}

		/// <summary>
		/// True for horizontal bars (bar chart).
		/// False for vertical bars (column chart).
		/// </summary>
		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x0600164B RID: 5707 RVA: 0x000D72A0 File Offset: 0x000D62A0
		// (set) Token: 0x0600164C RID: 5708 RVA: 0x000D72E8 File Offset: 0x000D62E8
		public bool IsHorizontalBar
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
				return this.BarRecord.ᜆ();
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
				this.BarRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// Stack the displayed values.
		/// </summary>
		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x0600164D RID: 5709 RVA: 0x000D7330 File Offset: 0x000D6330
		// (set) Token: 0x0600164E RID: 5710 RVA: 0x000D7378 File Offset: 0x000D6378
		public bool StackValuesBar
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
				return this.BarRecord.ᜁ();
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
				this.BarRecord.ᜂ(value);
			}
		}

		/// <summary>
		/// Each category is displayed as a percentage.
		/// </summary>
		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x0600164F RID: 5711 RVA: 0x000D73C0 File Offset: 0x000D63C0
		// (set) Token: 0x06001650 RID: 5712 RVA: 0x000D7408 File Offset: 0x000D6408
		public bool ShowAsPercentsBar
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
				return this.BarRecord.ᜂ();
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
				this.BarRecord.ᜃ(value);
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06001651 RID: 5713 RVA: 0x000D7450 File Offset: 0x000D6450
		// (set) Token: 0x06001652 RID: 5714 RVA: 0x000D7498 File Offset: 0x000D6498
		public bool HasShadowBar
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
				return this.BarRecord.ᜀ();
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
				this.BarRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// Stack the displayed values.
		/// </summary>
		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06001653 RID: 5715 RVA: 0x000D74E0 File Offset: 0x000D64E0
		// (set) Token: 0x06001654 RID: 5716 RVA: 0x000D7528 File Offset: 0x000D6528
		public bool StackValuesLine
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
				return this.LineRecord.ᜀ();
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
				this.LineRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// Each category is broken down as a percentage.
		/// </summary>
		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06001655 RID: 5717 RVA: 0x000D7570 File Offset: 0x000D6570
		// (set) Token: 0x06001656 RID: 5718 RVA: 0x000D75B8 File Offset: 0x000D65B8
		public bool ShowAsPercentsLine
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
				return this.LineRecord.ᜁ();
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
				this.LineRecord.ᜂ(value);
			}
		}

		/// <summary>
		/// True if this line has a shadow.
		/// </summary>
		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001657 RID: 5719 RVA: 0x000D7600 File Offset: 0x000D6600
		// (set) Token: 0x06001658 RID: 5720 RVA: 0x000D7648 File Offset: 0x000D6648
		public bool HasShadowLine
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
				return this.LineRecord.ᜂ();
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
				this.LineRecord.ᜀ(value);
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001659 RID: 5721 RVA: 0x000D7690 File Offset: 0x000D6690
		// (set) Token: 0x0600165A RID: 5722 RVA: 0x000D76D8 File Offset: 0x000D66D8
		public int FirstSliceAngle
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
				return (int)this.PieRecord.ᜁ();
			}
			set
			{
				int num = 2;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0079;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						goto IL_0089;
					case 2:
						goto IL_0079;
					case 3:
						num2 = 2;
						continue;
					}
					if (value >= 0)
					{
						num2 = 3;
						continue;
					}
					break;
					IL_0079:
					if (value <= 360)
					{
						goto IL_008B;
					}
					num2 = 1;
				}
				IL_005D:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("欷丹崻䰽㐿\u0341⩃ⅅ⑇⽉", num));
				IL_0089:
				goto IL_005D;
				IL_008B:
				if (true)
				{
				}
				this.PieRecord.ᜂ((ushort)value);
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x0600165B RID: 5723 RVA: 0x000D7788 File Offset: 0x000D6788
		// (set) Token: 0x0600165C RID: 5724 RVA: 0x000D77D0 File Offset: 0x000D67D0
		public int DoughnutHoleSize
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
				return (int)this.PieRecord.ᜆ();
			}
			set
			{
				int num = 9;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E1;
					case 1:
					{
						ExcelChartType chartType = this.\u171B.ChartType;
						num2 = 2;
						continue;
					}
					case 2:
					{
						ExcelChartType chartType;
						if (chartType != ExcelChartType.Doughnut)
						{
							num2 = 4;
							continue;
						}
						goto IL_0137;
					}
					case 3:
						num2 = 9;
						continue;
					case 4:
						goto IL_0081;
					case 6:
					{
						ExcelChartType chartType;
						if (chartType != ExcelChartType.DoughnutExploded)
						{
							num2 = 7;
							continue;
						}
						goto IL_0137;
					}
					case 7:
						goto IL_009C;
					case 8:
						if (!this.\u171B.TypeChanging)
						{
							num2 = 1;
							continue;
						}
						goto IL_0137;
					case 9:
						if (value > 90)
						{
							num2 = 0;
							continue;
						}
						num2 = 8;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0081:
						num2 = 6;
						break;
					default:
						if (false)
						{
						}
						if (value < 10)
						{
							goto IL_00F7;
						}
						if (true)
						{
						}
						num2 = 3;
						break;
					}
				}
				IL_009C:
				throw new NotSupportedException(RecordTableEnumerator.b("笾⹀㙂≄⽆❈㹊㥌ݎ㹐㽒ごіじ⅚㡜罞ɠɢ\u0b64०٨Ὢ䵬൮ᑰ卲ٴɶॸ\u0b7aቼൾ\uf580\ue682\ue184Ꞇ\uef88\ue48aﾌ꾎\ue590ﮒﲔ\ue496릘\uf89a\uf59cﺞ펠힢薤펦킨\udbaa좬膮", num));
				IL_00E1:
				IL_00F7:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("笾⹀ⵂい㍆ň⑊⅌⩎ɐ㩒⽔㉖", num));
				IL_0137:
				this.PieRecord.ᜁ((ushort)value);
			}
		}

		/// <summary>
		/// True if this pie has a shadow.
		/// </summary>
		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x0600165D RID: 5725 RVA: 0x000D7924 File Offset: 0x000D6924
		// (set) Token: 0x0600165E RID: 5726 RVA: 0x000D796C File Offset: 0x000D696C
		public bool HasShadowPie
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
				return this.PieRecord.ᜀ();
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
				this.PieRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// True to show leader lines to data labels.
		/// </summary>
		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x0600165F RID: 5727 RVA: 0x000D79B4 File Offset: 0x000D69B4
		// (set) Token: 0x06001660 RID: 5728 RVA: 0x000D7A0C File Offset: 0x000D6A0C
		public bool IsShowLeaderLines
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
					if (this.\u1712 is spr\u2156)
					{
						return false;
					}
					break;
				}
				return this.PieRecord.ᜅ();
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
				this.PieRecord.ᜀ(value);
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001661 RID: 5729 RVA: 0x000D7A54 File Offset: 0x000D6A54
		// (set) Token: 0x06001662 RID: 5730 RVA: 0x000D7A9C File Offset: 0x000D6A9C
		public int BubbleScale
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
				return (int)this.ScatterRecord.ᜅ();
			}
			set
			{
				int num = 16;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!this.\u171B.TypeChanging)
						{
							num2 = 4;
							continue;
						}
						goto IL_0147;
					case 1:
						goto IL_00E3;
					case 2:
					{
						ExcelChartType chartType;
						if (chartType != ExcelChartType.Bubble)
						{
							num2 = 3;
							continue;
						}
						goto IL_0147;
					}
					case 3:
						goto IL_0080;
					case 4:
					{
						ExcelChartType chartType = this.\u171B.ChartType;
						num2 = 2;
						continue;
					}
					case 6:
					{
						ExcelChartType chartType;
						if (chartType != ExcelChartType.Bubble3D)
						{
							num2 = 7;
							continue;
						}
						goto IL_0147;
					}
					case 7:
						goto IL_009B;
					case 8:
						if (value > 300)
						{
							num2 = 1;
							continue;
						}
						num2 = 0;
						continue;
					case 9:
						num2 = 8;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0080:
						num2 = 6;
						break;
					default:
						if (false)
						{
						}
						if (value < 0)
						{
							goto IL_00F9;
						}
						if (true)
						{
						}
						num2 = 9;
						break;
					}
				}
				IL_009B:
				throw new NotSupportedException(RecordTableEnumerator.b("х㵇⡉⹋≍㕏ő㝓㝕㑗㽙籛㵝şౡ\u0a63॥ᱧ䩩\u0e6b୭偯űųٵࡷᕹ\u0e7b\u0a7d\ue57f\ue681ꒃ\ue085\ue787\uf889겋揄\uf88fﮑ\ue793뚕ﮗ\uf299ﶛ\uec9d풟芡킣\udfa5\ud8a7쾩芫", num));
				IL_00E3:
				IL_00F9:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("х㵇⡉⁋⭍\u034f㭑⹓㍕\u0b57㥙㵛㉝՟", num), RecordTableEnumerator.b("၅⥇♉㥋⭍灏㽑⅓╕ⱗ穙㹛㭝䁟աᙣ\u0365१ṩ५ᱭ偯ٱᱳ\u1775ᙷ婹ٻ᭽\uf27f\ued81ꒃ\ue785\ue687\uee89겋\ue28d\uf58f\ue191\ue793뚕\uec97\uf299ﶛ\uf09d肟醡钣隥蚧", num));
				IL_0147:
				this.ScatterRecord.ᜁ((ushort)value);
			}
		}

		/// <summary>
		/// Returns or sets what the bubble size represents on a bubble chart.
		/// </summary>
		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001663 RID: 5731 RVA: 0x000D7C00 File Offset: 0x000D6C00
		// (set) Token: 0x06001664 RID: 5732 RVA: 0x000D7C48 File Offset: 0x000D6C48
		public BubbleSizeType SizeRepresents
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
				return this.ScatterRecord.ᜇ();
			}
			set
			{
				int num = 5;
				int num2 = 3;
				for (;;)
				{
					ExcelChartType chartType;
					switch (num2)
					{
					case 0:
						goto IL_0067;
					case 1:
						num2 = 0;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0067;
						default:
							if (false)
							{
							}
							if (chartType != ExcelChartType.Bubble)
							{
								num2 = 1;
								continue;
							}
							goto IL_00C0;
						}
						break;
					case 4:
						chartType = this.\u171B.ChartType;
						num2 = 2;
						continue;
					case 5:
						goto IL_0074;
					}
					if (!this.\u171B.TypeChanging)
					{
						num2 = 4;
						continue;
					}
					goto IL_00C0;
					IL_0067:
					if (chartType == ExcelChartType.Bubble3D)
					{
						goto IL_00C0;
					}
					num2 = 5;
				}
				IL_0074:
				if (true)
				{
				}
				throw new NotSupportedException(RecordTableEnumerator.b("栺吼䔾⑀ᅂ⁄㝆㭈⹊㹌⩎㽐❒♔睖㩘㩚㍜ㅞ\u0e60ᝢ䕤զ౨䭪Ṭ\u1a6eŰͲ\u1a74ն൸Ṻ\u197c彾\ue780\uec82\uf784Ꞇﶈ\ue38a\ue48cﲎ놐\uf092ﶔ\uf696\ueb98\uef9a붜\ueb9e\ud8a0펢삤覦", num));
				IL_00C0:
				this.ScatterRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// True if this a bubble series.
		/// </summary>
		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001665 RID: 5733 RVA: 0x000D7D2C File Offset: 0x000D6D2C
		// (set) Token: 0x06001666 RID: 5734 RVA: 0x000D7D74 File Offset: 0x000D6D74
		public bool IsBubbles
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
				return this.ScatterRecord.ᜄ();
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
				this.ScatterRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// True to show negative bubbles.
		/// </summary>
		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001667 RID: 5735 RVA: 0x000D7DBC File Offset: 0x000D6DBC
		// (set) Token: 0x06001668 RID: 5736 RVA: 0x000D7E04 File Offset: 0x000D6E04
		public bool ShowNegativeBubbles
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
				return this.ScatterRecord.ᜁ();
			}
			set
			{
				int num = 11;
				for (;;)
				{
					IL_003D:
					if (true)
					{
					}
					ExcelChartType chartType = this.\u171B.ChartType;
					int num2 = 2;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003D;
						default:
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								num2 = 3;
								continue;
							case 1:
								goto IL_009E;
							case 2:
								if (chartType != ExcelChartType.Bubble)
								{
									num2 = 0;
									continue;
								}
								goto IL_00A0;
							case 3:
								if (chartType != ExcelChartType.Bubble3D)
								{
									num2 = 1;
									continue;
								}
								goto IL_00A0;
							}
							goto IL_003D;
						}
					}
				}
				IL_009E:
				throw new NotSupportedException(RecordTableEnumerator.b("ቀ⭂⩄う\u0748⹊⩌⹎═㩒⍔㉖᭘⹚㽜㵞ൠ٢ᙤ䝦੨੪\u036c佮ὰᱲŴ坶᭸Ṻ嵼౾\uf480\uf382\uf584\ue886ﮈﾊ\ue88c\ueb8e놐\uf592杖\ue596릘\uef9a\uf59c\uf69e튠莢욤쾦좨\ud9aa\ud9ac辮얰쪲어튶鞸閺", num));
				IL_00A0:
				this.ScatterRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// True if bubble series has a shadow.
		/// </summary>
		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001669 RID: 5737 RVA: 0x000D7EC0 File Offset: 0x000D6EC0
		// (set) Token: 0x0600166A RID: 5738 RVA: 0x000D7F08 File Offset: 0x000D6F08
		public bool HasShadowScatter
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
				return this.ScatterRecord.ᜀ();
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
				this.ScatterRecord.ᜂ(value);
			}
		}

		/// <summary>
		/// Series in this group are stacked.
		/// </summary>
		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x0600166B RID: 5739 RVA: 0x000D7F50 File Offset: 0x000D6F50
		// (set) Token: 0x0600166C RID: 5740 RVA: 0x000D7F98 File Offset: 0x000D6F98
		public bool IsStacked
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
				return this.AreaRecord.ᜁ();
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
				this.AreaRecord.ᜃ(value);
			}
		}

		/// <summary>
		/// Each category is broken down as a percentage.
		/// </summary>
		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x0600166D RID: 5741 RVA: 0x000D7FE0 File Offset: 0x000D6FE0
		// (set) Token: 0x0600166E RID: 5742 RVA: 0x000D8028 File Offset: 0x000D7028
		public bool IsCategoryBrokenDown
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
				return this.AreaRecord.ᜂ();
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
				this.AreaRecord.ᜂ(value);
			}
		}

		/// <summary>
		/// This area has a shadow.
		/// </summary>
		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x000D8070 File Offset: 0x000D7070
		// (set) Token: 0x06001670 RID: 5744 RVA: 0x000D80B8 File Offset: 0x000D70B8
		public bool IsAreaShadowed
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
				return this.AreaRecord.ᜃ();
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
				this.AreaRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// True if chart contains color XlsFill for surface.
		/// </summary>
		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001671 RID: 5745 RVA: 0x000D8100 File Offset: 0x000D7100
		// (set) Token: 0x06001672 RID: 5746 RVA: 0x000D8148 File Offset: 0x000D7148
		public bool IsFillSurface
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
				return this.SurfaceRecord.ᜄ();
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
				this.SurfaceRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// True if this surface chart has shading.
		/// </summary>
		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001673 RID: 5747 RVA: 0x000D8190 File Offset: 0x000D7190
		// (set) Token: 0x06001674 RID: 5748 RVA: 0x000D81D8 File Offset: 0x000D71D8
		public bool Is3DPhongShade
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
				return this.SurfaceRecord.ᜀ();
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
				this.SurfaceRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// True if this radar series has a shadow.
		/// </summary>
		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06001675 RID: 5749 RVA: 0x000D8220 File Offset: 0x000D7220
		// (set) Token: 0x06001676 RID: 5750 RVA: 0x000D8268 File Offset: 0x000D7268
		public bool HasShadowRadar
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
				return this.RadarRecord.ᜀ();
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
				this.RadarRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// Indicates whether radar chart has axis labels.
		/// </summary>
		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06001677 RID: 5751 RVA: 0x000D82B0 File Offset: 0x000D72B0
		// (set) Token: 0x06001678 RID: 5752 RVA: 0x000D8318 File Offset: 0x000D7318
		public bool HasRadarAxisLabels
		{
			get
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
					if (this.\u1712.TypeCode != TBIFFRecord.ChartRadarArea)
					{
						return this.RadarAreaRecord.ᜁ();
					}
					break;
				}
				if (true)
				{
				}
				return this.RadarRecord.ᜅ();
			}
			set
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
					if (this.\u1712.TypeCode == TBIFFRecord.ChartRadarArea)
					{
						if (true)
						{
						}
						this.RadarAreaRecord.ᜀ(value);
						return;
					}
					break;
				}
				this.RadarRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// Chart pie type.
		/// </summary>
		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06001679 RID: 5753 RVA: 0x000D8380 File Offset: 0x000D7380
		// (set) Token: 0x0600167A RID: 5754 RVA: 0x000D83C8 File Offset: 0x000D73C8
		public ChartPieType PieChartType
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
				return this.BoppopRecord.ᜆ();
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
				this.BoppopRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// True to use default split value; otherwise False.
		/// </summary>
		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x0600167B RID: 5755 RVA: 0x000D8410 File Offset: 0x000D7410
		// (set) Token: 0x0600167C RID: 5756 RVA: 0x000D8458 File Offset: 0x000D7458
		public bool UseDefaultSplitValue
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
				return this.BoppopRecord.ᜂ();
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
				this.BoppopRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// Returns or sets the way the two sections of either a pie
		/// of pie chart or a bar of pie chart are split.
		/// </summary>
		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x0600167D RID: 5757 RVA: 0x000D84A0 File Offset: 0x000D74A0
		// (set) Token: 0x0600167E RID: 5758 RVA: 0x000D84E8 File Offset: 0x000D74E8
		public SplitType SplitType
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
				return this.BoppopRecord.ᜃ();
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
				this.BoppopRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// Returns or sets the threshold value separating the two sections of either a pie of pie chart or a bar of pie chart.
		/// </summary>
		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x0600167F RID: 5759 RVA: 0x000D8530 File Offset: 0x000D7530
		// (set) Token: 0x06001680 RID: 5760 RVA: 0x000D8578 File Offset: 0x000D7578
		public int SplitValue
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
				return (int)this.BoppopRecord.ᜄ();
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						goto IL_0064;
					case 2:
						if (true)
						{
						}
						this.BoppopRecord.ᜃ((ushort)value);
						num = 3;
						continue;
					case 3:
						goto IL_008D;
					}
					if (this.SplitType == SplitType.Percent)
					{
						num = 2;
					}
					else
					{
						this.BoppopRecord.ᜁ((ushort)value);
						num = 1;
					}
				}
				IL_0064:
				IL_008D:
				this.UseDefaultSplitValue = false;
			}
		}

		/// <summary>
		/// For split = 2, what percentage should go to the other pie / bar.
		/// </summary>
		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06001681 RID: 5761 RVA: 0x000D861C File Offset: 0x000D761C
		// (set) Token: 0x06001682 RID: 5762 RVA: 0x000D8664 File Offset: 0x000D7664
		public int SplitPercent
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
				return (int)this.BoppopRecord.ᜇ();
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
				this.BoppopRecord.ᜃ((ushort)value);
			}
		}

		/// <summary>
		/// Returns or sets the size of the secondary section of either a pie of pie chart or 
		/// a bar of pie chart, as a percentage of the size of the primary pie.
		/// </summary>
		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06001683 RID: 5763 RVA: 0x000D86AC File Offset: 0x000D76AC
		// (set) Token: 0x06001684 RID: 5764 RVA: 0x000D86F4 File Offset: 0x000D76F4
		public int PieSecondSize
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
				return (int)this.BoppopRecord.ᜀ();
			}
			set
			{
				int num = 19;
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
						goto IL_0091;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0081;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 3:
						goto IL_0081;
					}
					if (value >= 5)
					{
						num2 = 0;
						continue;
					}
					break;
					IL_0081:
					if (value <= 200)
					{
						goto IL_0093;
					}
					num2 = 1;
				}
				IL_0065:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("᥈≊⡌ᱎ㑐げ㩔㥖㵘\u085a㑜╞Ѡ", num));
				IL_0091:
				goto IL_0065;
				IL_0093:
				this.BoppopRecord.ᜀ((ushort)value);
			}
		}

		/// <summary>
		/// Space between the first pie and the second.
		/// </summary>
		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06001685 RID: 5765 RVA: 0x000D87A4 File Offset: 0x000D77A4
		// (set) Token: 0x06001686 RID: 5766 RVA: 0x000D87EC File Offset: 0x000D77EC
		public int Gap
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
				return (int)this.BoppopRecord.ᜈ();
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
				this.BoppopRecord.ᜂ((ushort)value);
			}
		}

		/// <summary>
		/// For split = 1, what values should go to the other pie / bar.
		/// </summary>
		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06001687 RID: 5767 RVA: 0x000D8834 File Offset: 0x000D7834
		// (set) Token: 0x06001688 RID: 5768 RVA: 0x000D887C File Offset: 0x000D787C
		public int NumSplitValue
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
				return this.BoppopRecord.ᜅ();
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
				this.BoppopRecord.ᜀ(value);
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x000D88C4 File Offset: 0x000D78C4
		// (set) Token: 0x0600168A RID: 5770 RVA: 0x000D890C File Offset: 0x000D790C
		public bool HasShadowBoppop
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
				return this.BoppopRecord.ᜁ();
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
				this.BoppopRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// If true serie has name.
		/// </summary>
		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x0600168B RID: 5771 RVA: 0x000D8954 File Offset: 0x000D7954
		// (set) Token: 0x0600168C RID: 5772 RVA: 0x000D899C File Offset: 0x000D799C
		public bool IsSeriesName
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
				return this.DataLabelsRecord.ᜂ();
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
				this.DataLabelsRecord.ᜃ(value);
			}
		}

		/// <summary>
		/// If true category has name.
		/// </summary>
		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x0600168D RID: 5773 RVA: 0x000D89E4 File Offset: 0x000D79E4
		// (set) Token: 0x0600168E RID: 5774 RVA: 0x000D8A2C File Offset: 0x000D7A2C
		public bool IsCategoryName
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
				return this.DataLabelsRecord.ᜀ();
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
				this.DataLabelsRecord.ᜄ(value);
			}
		}

		/// <summary>
		/// If true has value.
		/// </summary>
		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x0600168F RID: 5775 RVA: 0x000D8A74 File Offset: 0x000D7A74
		// (set) Token: 0x06001690 RID: 5776 RVA: 0x000D8ABC File Offset: 0x000D7ABC
		public bool HasValue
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
				return this.DataLabelsRecord.ᜄ();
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
				this.DataLabelsRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// If true has percentage.
		/// </summary>
		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001691 RID: 5777 RVA: 0x000D8B04 File Offset: 0x000D7B04
		// (set) Token: 0x06001692 RID: 5778 RVA: 0x000D8B4C File Offset: 0x000D7B4C
		public bool IsPercentage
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
				return this.DataLabelsRecord.ᜆ();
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
				this.DataLabelsRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// If true buble has size.
		/// </summary>
		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001693 RID: 5779 RVA: 0x000D8B94 File Offset: 0x000D7B94
		// (set) Token: 0x06001694 RID: 5780 RVA: 0x000D8BDC File Offset: 0x000D7BDC
		public bool IsBubbleSize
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
				return this.DataLabelsRecord.ᜁ();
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
				this.DataLabelsRecord.ᜂ(value);
			}
		}

		/// <summary>
		/// Gets delimiter length.
		/// </summary>
		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001695 RID: 5781 RVA: 0x000D8C24 File Offset: 0x000D7C24
		public int DelimiterLength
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
				return this.DataLabelsRecord.ᜇ();
			}
		}

		/// <summary>
		/// Gets or sets delimiter.
		/// </summary>
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001696 RID: 5782 RVA: 0x000D8C6C File Offset: 0x000D7C6C
		// (set) Token: 0x06001697 RID: 5783 RVA: 0x000D8CB4 File Offset: 0x000D7CB4
		public string Delimiter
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
				return this.DataLabelsRecord.ᜃ();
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
				this.DataLabelsRecord.ᜀ(value);
			}
		}

		/// <summary>
		/// Drop lines / hi-lo lines:
		/// 0 = drop lines
		/// 1 = hi-lo lines
		/// 2 = series lines (the lines that connect the columns in a stacked column chart)
		/// </summary>
		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06001698 RID: 5784 RVA: 0x000D8CFC File Offset: 0x000D7CFC
		// (set) Token: 0x06001699 RID: 5785 RVA: 0x000D8D98 File Offset: 0x000D7D98
		public DropLineStyleType LineStyle
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_005B;
					case 1:
						if (true)
						{
						}
						this.\u1716 = (spr\u233F)spr\u175E.ᜀ(TBIFFRecord.ChartChartLine);
						num = 0;
						continue;
					}
					IL_001C:
					if (spr\u233F.ᜁ(this.\u1716, null))
					{
						num = 1;
						continue;
					}
					IL_005B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_001C;
					default:
						goto IL_0071;
					}
				}
				IL_0071:
				if (false)
				{
				}
				return this.\u1716.ᜀ();
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.\u1716 = (spr\u233F)spr\u175E.ᜀ(TBIFFRecord.ChartChartLine);
						num = 2;
						continue;
					case 2:
						goto IL_005B;
					}
					IL_001C:
					if (true)
					{
					}
					if (spr\u233F.ᜁ(this.\u1716, null))
					{
						num = 1;
						continue;
					}
					IL_005B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_001C;
					default:
						goto IL_0071;
					}
				}
				IL_0071:
				if (false)
				{
				}
				this.\u1716.ᜀ(value);
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x0600169A RID: 5786 RVA: 0x000D8E34 File Offset: 0x000D7E34
		public IChartDropBar FirstDropBar
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.\u1718 = new ChartDropBar((spr\u2158)base.ReservedHandle, this);
						num = 2;
						continue;
					case 2:
						goto IL_004F;
					}
					IL_001C:
					if (this.\u1718 == null)
					{
						num = 1;
						continue;
					}
					IL_004F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_001C;
					default:
						goto IL_0065;
					}
				}
				IL_0065:
				if (true)
				{
				}
				if (false)
				{
				}
				return this.\u1718;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x0600169B RID: 5787 RVA: 0x000D8EC4 File Offset: 0x000D7EC4
		public IChartDropBar SecondDropBar
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						break;
					case 1:
						goto IL_0057;
					case 2:
						this.\u1719 = new ChartDropBar((spr\u2158)base.ReservedHandle, this);
						num = 1;
						continue;
					}
					IL_0024:
					if (this.\u1719 == null)
					{
						num = 2;
						continue;
					}
					IL_0057:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0024;
					default:
						goto IL_006D;
					}
				}
				IL_006D:
				if (false)
				{
				}
				return this.\u1719;
			}
		}

		/// <summary>
		/// Indicates whether rotation has default value.
		/// </summary>
		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x0600169C RID: 5788 RVA: 0x000D8F54 File Offset: 0x000D7F54
		public bool IsDefaultRotation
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
				return this.Chart3DRecord.ᜆ();
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x0600169D RID: 5789 RVA: 0x000D8F9C File Offset: 0x000D7F9C
		public IChartBorder PieSeriesLine
		{
			get
			{
				int num = 2;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							this.\u171D = new ChartBorder((spr\u2158)base.ReservedHandle, this);
							num2 = 3;
							continue;
						}
						break;
					case 2:
						if (this.\u171D == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00CF;
					case 3:
						goto IL_0099;
					case 4:
						goto IL_0047;
					}
					if (this.\u1712.TypeCode != TBIFFRecord.ChartBoppop)
					{
						num2 = 4;
					}
					else
					{
						num2 = 2;
					}
				}
				IL_0047:
				throw new ArgumentNullException(RecordTableEnumerator.b("样匹夻洽┿ぁⵃ⍅㭇ى╋⁍㕏牑㝓㝕㙗㑙㍛⩝䁟aţ䙥᭧ὩᱫṭὯqs፵ᱷ婹\u1a7bᅽ\uf27fꊁ\uf083\uee85\ued87ꪉ\uef8b\ue68d\uf18f\ue091\ue093뚕\uec97\ue399\uec9bﮝ躟", num));
				IL_0099:
				IL_00CF:
				return this.\u171D;
			}
		}

		/// <summary>
		/// Indicates whether elevation has default value.
		/// </summary>
		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x0600169E RID: 5790 RVA: 0x000D9080 File Offset: 0x000D8080
		public bool IsDefaultElevation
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
				return this.Chart3DRecord.ᜂ();
			}
		}

		/// <summary>
		/// Returns or sets the rotation of the 3-D chart view
		/// (the rotation of the plot area around the z-axis, in degrees).(0 to 360 degrees).
		/// </summary>
		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x0600169F RID: 5791 RVA: 0x000D90C8 File Offset: 0x000D80C8
		// (set) Token: 0x060016A0 RID: 5792 RVA: 0x000D9110 File Offset: 0x000D8110
		public int Rotation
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
				return (int)this.Chart3DRecord.ᜌ();
			}
			set
			{
				int num = 19;
				int num2 = 1;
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
						switch (num2)
						{
						case 0:
							goto IL_0091;
						case 2:
							if (value > 360)
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							goto IL_0093;
						case 3:
							num2 = 2;
							continue;
						}
						if (value < 0)
						{
							goto IL_005D;
						}
						break;
					}
					num2 = 3;
				}
				IL_005D:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ᭈ⑊㥌⹎═㩒㩔㥖", num));
				IL_0091:
				goto IL_005D;
				IL_0093:
				this.Chart3DRecord.ᜄ((ushort)value);
			}
		}

		/// <summary>
		/// Gets or sets the elevation of the 3-D chart view, in degrees (0 to +90 degrees).
		/// </summary>
		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060016A1 RID: 5793 RVA: 0x000D91C0 File Offset: 0x000D81C0
		// (set) Token: 0x060016A2 RID: 5794 RVA: 0x000D9208 File Offset: 0x000D8208
		public int Elevation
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
				return (int)this.Chart3DRecord.ᜃ();
			}
			set
			{
				int num = 15;
				int num2 = 3;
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
						switch (num2)
						{
						case 0:
							goto IL_008F;
						case 1:
							if (true)
							{
							}
							if (value > 90)
							{
								num2 = 0;
								continue;
							}
							goto IL_0091;
						case 2:
							num2 = 1;
							continue;
						}
						if (value < -90)
						{
							goto IL_005E;
						}
						break;
					}
					num2 = 2;
				}
				IL_005E:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("D⭆ⱈ㵊ⱌ㭎㡐㱒㭔", num));
				IL_008F:
				goto IL_005E;
				IL_0091:
				this.Chart3DRecord.ᜀ((short)value);
			}
		}

		/// <summary>
		/// Returns or sets the perspective for the 3-D chart view.( 0 - 100 )
		/// </summary>
		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060016A3 RID: 5795 RVA: 0x000D92B4 File Offset: 0x000D82B4
		// (set) Token: 0x060016A4 RID: 5796 RVA: 0x000D92FC File Offset: 0x000D82FC
		public int Perspective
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
				return (int)this.Chart3DRecord.ᜅ();
			}
			set
			{
				int num = 2;
				int num2 = 1;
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
						switch (num2)
						{
						case 0:
							goto IL_008E;
						case 2:
							num2 = 3;
							continue;
						case 3:
							if (value > 100)
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							goto IL_0090;
						}
						if (value < 0)
						{
							goto IL_005D;
						}
						break;
					}
					num2 = 2;
				}
				IL_005D:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("紷嘹夻䠽ℿ㙁ⵃ⥅♇", num));
				IL_008E:
				goto IL_005D;
				IL_0090:
				this.Chart3DRecord.ᜀ((ushort)value);
			}
		}

		/// <summary>
		/// Returns or sets the height of a 3-D chart as a percentage of the chart width
		/// </summary>
		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060016A5 RID: 5797 RVA: 0x000D93A8 File Offset: 0x000D83A8
		// (set) Token: 0x060016A6 RID: 5798 RVA: 0x000D93F0 File Offset: 0x000D83F0
		public int HeightPercent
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
				return (int)this.Chart3DRecord.ᜀ();
			}
			set
			{
				int num = 1;
				int num2 = 0;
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
						if (true)
						{
						}
						switch (num2)
						{
						case 1:
							num2 = 2;
							continue;
						case 2:
							if (value > 500)
							{
								num2 = 3;
								continue;
							}
							goto IL_0093;
						case 3:
							goto IL_0091;
						}
						if (value < 5)
						{
							goto IL_0065;
						}
						break;
					}
					num2 = 1;
				}
				IL_0065:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("父唸帺䬼帾㕀⩂⩄⥆", num));
				IL_0091:
				goto IL_0065;
				IL_0093:
				this.Chart3DRecord.ᜃ((ushort)value);
			}
		}

		/// <summary>
		/// Returns or sets the depth of a 3-D chart as a percentage of the chart width
		/// (between 20 and 2000 percent).
		/// </summary>
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060016A7 RID: 5799 RVA: 0x000D94A0 File Offset: 0x000D84A0
		// (set) Token: 0x060016A8 RID: 5800 RVA: 0x000D94E8 File Offset: 0x000D84E8
		public int DepthPercent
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
				return (int)this.Chart3DRecord.ᜈ();
			}
			set
			{
				int num = 12;
				int num2 = 3;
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
						switch (num2)
						{
						case 0:
							if (value > 2000)
							{
								num2 = 2;
								continue;
							}
							goto IL_0094;
						case 1:
							num2 = 0;
							continue;
						case 2:
							goto IL_0092;
						}
						if (true)
						{
						}
						if (value < 20)
						{
							goto IL_0066;
						}
						break;
					}
					num2 = 1;
				}
				IL_0066:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ف⅃㙅㱇≉\u1c4b⭍≏ㅑㅓ㡕ⱗ", num));
				IL_0092:
				goto IL_0066;
				IL_0094:
				this.Chart3DRecord.ᜁ((ushort)value);
			}
		}

		/// <summary>
		/// Returns or sets the distance between the data series in a 3-D chart, as a percentage of the marker width.( 0 - 500 )
		/// </summary>
		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060016A9 RID: 5801 RVA: 0x000D9598 File Offset: 0x000D8598
		// (set) Token: 0x060016AA RID: 5802 RVA: 0x000D95E0 File Offset: 0x000D85E0
		public int GapDepth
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
				return (int)this.Chart3DRecord.ᜄ();
			}
			set
			{
				int num = 3;
				int num2 = 3;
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
						switch (num2)
						{
						case 0:
							if (value > 500)
							{
								num2 = 1;
								continue;
							}
							goto IL_0093;
						case 1:
							goto IL_0091;
						case 2:
							num2 = 0;
							continue;
						}
						if (value < 0)
						{
							goto IL_0065;
						}
						break;
					}
					num2 = 2;
				}
				IL_0065:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("縸娺䴼笾⑀㍂ㅄ⽆", num));
				IL_0091:
				goto IL_0065;
				IL_0093:
				this.Chart3DRecord.ᜂ((ushort)value);
			}
		}

		/// <summary>
		/// True if the chart axes are at right angles, independent of chart rotation or elevation.
		/// </summary>
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060016AB RID: 5803 RVA: 0x000D9690 File Offset: 0x000D8690
		// (set) Token: 0x060016AC RID: 5804 RVA: 0x000D96DC File Offset: 0x000D86DC
		public bool RightAngleAxes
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
				return !this.Chart3DRecord.ᜊ();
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
				this.Chart3DRecord.ᜀ(!value);
			}
		}

		/// <summary>
		/// 3D columns are clustered or stacked.
		/// </summary>
		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060016AD RID: 5805 RVA: 0x000D9728 File Offset: 0x000D8728
		// (set) Token: 0x060016AE RID: 5806 RVA: 0x000D9770 File Offset: 0x000D8770
		public bool IsClustered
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
				return this.Chart3DRecord.ᜋ();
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
				this.Chart3DRecord.ᜅ(value);
			}
		}

		/// <summary>
		/// True if Microsoft Excel scales a 3-D chart so that it's closer in size to the equivalent 2-D chart..
		/// </summary>
		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060016AF RID: 5807 RVA: 0x000D97B8 File Offset: 0x000D87B8
		// (set) Token: 0x060016B0 RID: 5808 RVA: 0x000D9800 File Offset: 0x000D8800
		public bool AutoScaling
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
				return this.Chart3DRecord.ᜉ();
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
				this.Chart3DRecord.ᜁ(value);
			}
		}

		/// <summary>
		/// True if gridlines are drawn two-dimensionally on a 3-D chart.
		/// </summary>
		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060016B1 RID: 5809 RVA: 0x000D9848 File Offset: 0x000D8848
		// (set) Token: 0x060016B2 RID: 5810 RVA: 0x000D9890 File Offset: 0x000D8890
		public bool WallsAndGridlines2D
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
				return this.Chart3DRecord.ᜁ();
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
				this.Chart3DRecord.ᜂ(value);
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060016B3 RID: 5811 RVA: 0x000D98D8 File Offset: 0x000D88D8
		private spr\u204B BarRecord
		{
			get
			{
				int num = 13;
				if (this.\u1712.TypeCode != TBIFFRecord.ChartBar)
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
						break;
					}
					throw new NotSupportedException(RecordTableEnumerator.b("ᝂⵄ⹆㩈歊㵌㵎㹐⍒ご╖ⵘ≚絜㙞በ䍢\u0b64ࡦᵨ䭪Ṭ\u1a6eŰᱲݴͶᱸὺ嵼ᙾ\uef80ꎂ\ue684\uf286ﮈ力\ue88c\ue18e\ue590뎒\uf694ﾖ\uf898\ue99a\ue99c뾞햠\udaa2햤슦螨", num));
				}
				return this.\u1712 as spr\u204B;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x060016B4 RID: 5812 RVA: 0x000D9950 File Offset: 0x000D8950
		private sprᯙ LineRecord
		{
			get
			{
				int num = 13;
				if (this.\u1712.TypeCode != TBIFFRecord.ChartLine)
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
						break;
					}
					throw new NotSupportedException(RecordTableEnumerator.b("ᝂⵄ⹆㩈歊㵌㵎㹐⍒ご╖ⵘ≚絜㙞በ䍢\u0b64ࡦᵨ䭪Ṭ\u1a6eŰᱲݴͶᱸὺ嵼ᙾ\uef80ꎂ\ue684\uf286ﮈ力\ue88c\ue18e\ue590뎒\uf694ﾖ\uf898\ue99a\ue99c뾞햠\udaa2햤슦螨", num));
				}
				return this.\u1712 as sprᯙ;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x060016B5 RID: 5813 RVA: 0x000D99C8 File Offset: 0x000D89C8
		private spr\u1B77 PieRecord
		{
			get
			{
				int num = 17;
				if (this.\u1712.TypeCode != TBIFFRecord.ChartPie)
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
						break;
					}
					throw new NotSupportedException(RecordTableEnumerator.b("ፆⅈ≊㹌潎⅐⅒㩔❖㱘⥚⥜♞䅠\u0a62ᙤ䝦ݨѪᥬ佮ɰٲմᡶ\u0b78\u0f7a\u187c᭾ꆀ\uea82\ueb84Ꞇ\uea88ﺊﾌﶎ\uf490ﶒ\ue194랖滛\uf39aﲜ\ued9e햠莢톤\udea6\ud9a8캪莬", num));
				}
				if (true)
				{
				}
				return this.\u1712 as spr\u1B77;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x060016B6 RID: 5814 RVA: 0x000D9A40 File Offset: 0x000D8A40
		private spr\u1AB2 ScatterRecord
		{
			get
			{
				int num = 11;
				if (this.\u1712.TypeCode != TBIFFRecord.ChartScatter)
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
						break;
					}
					throw new NotSupportedException(RecordTableEnumerator.b("ᕀ⭂ⱄ㑆楈㭊㽌⁎⅐㙒❔⍖⁘筚㑜ⱞ䅠\u0d62\u0a64፦䥨ᡪᡬὮṰŲŴቶᵸ孺ᑼᅾꆀ\ue082\uf084\uf586ﮈ\uee8a\ue38cﮎ놐\uf092ﶔ\uf696\ueb98\uef9a붜\ueb9e\ud8a0펢삤覦", num));
				}
				return this.\u1712 as spr\u1AB2;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x060016B7 RID: 5815 RVA: 0x000D9AB8 File Offset: 0x000D8AB8
		private spr\u1D5A AreaRecord
		{
			get
			{
				int num = 3;
				if (this.\u1712.TypeCode != TBIFFRecord.ChartArea)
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
						break;
					}
					if (true)
					{
					}
					throw new NotSupportedException(RecordTableEnumerator.b("洸区吼䰾慀㍂㝄⡆㥈⹊㽌㭎⡐獒㱔\u2456祘㕚㉜⭞䅠\u1062\u1064ᝦ٨ᥪᥬ੮ᕰ卲ᱴ\u1976奸\u187aࡼൾ\uf380\ue682\ueb84\uf386ꦈ\ue88a\ue58c\uee8e\ue390\ue792떔\ue396\ue098\ueb9a\uf89c놞", num));
				}
				return this.\u1712 as spr\u1D5A;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x060016B8 RID: 5816 RVA: 0x000D9B30 File Offset: 0x000D8B30
		private sprᨺ SurfaceRecord
		{
			get
			{
				int num = 6;
				if (this.\u1712.TypeCode != TBIFFRecord.ChartSurface)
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
						break;
					}
					if (true)
					{
					}
					throw new NotSupportedException(RecordTableEnumerator.b("栻嘽⤿ㅁ摃㙅㩇╉㱋⭍≏♑ⵓ癕ㅗ⥙籛そཟᙡ䑣ᕥᵧ\u1a69\u036bᱭѯ\u1771\u1073噵ᅷᑹ屻ᵽ\uf57f\uf081\uf683\ue385\ue687ﺉ겋\ued8d\uf88f\uf391\ue693\ue295뢗\uee99\ue59b\uee9d얟財", num));
				}
				return this.\u1712 as sprᨺ;
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x060016B9 RID: 5817 RVA: 0x000D9BA8 File Offset: 0x000D8BA8
		private sprẨ RadarRecord
		{
			get
			{
				int num = 0;
				if (this.\u1712.TypeCode != TBIFFRecord.ChartRadar)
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
						break;
					}
					throw new NotSupportedException(RecordTableEnumerator.b("戵倷匹伻ḽ〿ぁ⭃㙅ⵇ㡉㡋㝍灏㭑❓癕㙗㕙⡛繝\u135fᝡᑣ॥\u1a67ṩ५੭偯\u1b71\u1a73噵᭷\u0f79\u0e7b౽\ue57f\uec81\uf083ꚅ\ueb87\ue289\ued8bﲍ\ue48f늑\ue093\uef95\ue897ﾙ늛", num));
				}
				return this.\u1712 as sprẨ;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x000D9C20 File Offset: 0x000D8C20
		private sprᶗ RadarAreaRecord
		{
			get
			{
				int num = 1;
				if (this.\u1712.TypeCode != TBIFFRecord.ChartRadarArea)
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
						break;
					}
					throw new NotSupportedException(RecordTableEnumerator.b("挶儸刺丼Ἶㅀㅂ⩄㝆ⱈ㥊㥌㙎煐㩒♔睖㝘㑚⥜罞በᙢᕤࡦ᭨Ὢ\u086c୮兰\u1a72᭴坶\u1a78\u0e7a\u0f7cൾ\ue480\ued82\uf184Ꞇ\uea88\ue38a\uec8cﶎ\ue590뎒\ue194\uee96\ue998ﺚ뎜", num));
				}
				if (true)
				{
				}
				return this.\u1712 as sprᶗ;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x060016BB RID: 5819 RVA: 0x000D9C98 File Offset: 0x000D8C98
		private spr\u2156 BoppopRecord
		{
			get
			{
				int num = 7;
				if (this.\u1712.TypeCode != TBIFFRecord.ChartBoppop)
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
						break;
					}
					if (true)
					{
					}
					throw new NotSupportedException(RecordTableEnumerator.b("椼圾⡀あ敄㝆㭈⑊㵌⩎⍐❒ⱔ睖じ⡚絜ㅞ\u0e60ᝢ䕤ᑦᱨ᭪ɬᵮհᙲᅴ坶ၸᕺ嵼᱾\uf480\uf182\uf784\ue286\ue788ﾊ권\uec8e戀\uf292\ue794\ue396릘\uef9a\ue49c\uef9e쒠趢", num));
				}
				return this.\u1712 as spr\u2156;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x060016BC RID: 5820 RVA: 0x000D9D10 File Offset: 0x000D8D10
		private sprᨻ DataLabelsRecord
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0053;
					case 2:
						this.\u1715 = (sprᨻ)spr\u175E.ᜀ(TBIFFRecord.ChartDataLabels);
						num = 1;
						continue;
					}
					IL_001C:
					if (sprᨻ.ᜁ(this.\u1715, null))
					{
						num = 2;
						continue;
					}
					IL_0053:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_001C;
					default:
						goto IL_0069;
					}
				}
				IL_0069:
				if (true)
				{
				}
				if (false)
				{
				}
				return this.\u1715;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060016BD RID: 5821 RVA: 0x000D9DA4 File Offset: 0x000D8DA4
		private XlsChartSerieDataFormat DataFormat
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.\u1717 = new ChartSerieDataFormat((spr\u2158)base.ReservedHandle, this);
						num = 2;
						continue;
					case 2:
						if (true)
						{
						}
						goto IL_0057;
					}
					IL_001C:
					if (this.\u1717 == null)
					{
						num = 0;
						continue;
					}
					IL_0057:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_001C;
					default:
						goto IL_006D;
					}
				}
				IL_006D:
				if (false)
				{
				}
				return this.\u1717;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x000D9E34 File Offset: 0x000D8E34
		private spr᪘ ChartChartFormatRecord
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0055;
					case 1:
						this.ᜑ = (spr᪘)spr\u175E.ᜀ(TBIFFRecord.ChartChartFormat);
						num = 0;
						continue;
					}
					IL_001C:
					if (true)
					{
					}
					if (this.ᜑ == null)
					{
						num = 1;
						continue;
					}
					IL_0055:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_001C;
					default:
						goto IL_006B;
					}
				}
				IL_006B:
				if (false)
				{
				}
				return this.ᜑ;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060016BF RID: 5823 RVA: 0x000D9EC4 File Offset: 0x000D8EC4
		private spr\u2272 Chart3DRecord
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.\u1713 = (spr\u2272)spr\u175E.ᜀ(TBIFFRecord.Chart3D);
						num = 2;
						continue;
					case 1:
						if (true)
						{
						}
						break;
					case 2:
						goto IL_005B;
					}
					IL_0024:
					if (spr\u2272.ᜁ(this.\u1713, null))
					{
						num = 0;
						continue;
					}
					IL_005B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0024;
					default:
						goto IL_0071;
					}
				}
				IL_0071:
				if (false)
				{
				}
				return this.\u1713;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060016C0 RID: 5824 RVA: 0x000D9F58 File Offset: 0x000D8F58
		public bool IsPrimaryAxis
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
				return this.\u171C.ᜁ();
			}
		}

		/// <summary>
		/// If true - format contains chart chart line record. Read-only.
		/// </summary>
		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060016C1 RID: 5825 RVA: 0x000D9FA0 File Offset: 0x000D8FA0
		public bool IsChartChartLine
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
				return spr\u233F.ᜀ(this.\u1716, null);
			}
		}

		/// <summary>
		/// If true - format contains series line. Read-only.
		/// </summary>
		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060016C2 RID: 5826 RVA: 0x000D9FE8 File Offset: 0x000D8FE8
		public bool IsChartLineFormat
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
				return this.\u171D != null;
			}
		}

		/// <summary>
		/// If true - format contains drop bar record. Read-only.
		/// </summary>
		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060016C3 RID: 5827 RVA: 0x000DA030 File Offset: 0x000D9030
		public bool IsDropBar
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
				return this.\u1718 != null;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060016C4 RID: 5828 RVA: 0x000DA078 File Offset: 0x000D9078
		internal BiffRecordRaw SerieFormat
		{
			get
			{
				int num = 0;
				if (this.\u1712 == null)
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
						break;
					}
					throw new ArgumentNullException(RecordTableEnumerator.b("嬵朷䤹夻䰽⤿❁Ƀ⥅㩇❉ⵋ㩍", num));
				}
				return this.\u1712;
			}
		}

		/// <summary>
		/// Drawing order (0 = bottom of the z-order).
		/// </summary>
		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x000DA0E0 File Offset: 0x000D90E0
		// (set) Token: 0x060016C6 RID: 5830 RVA: 0x000DA128 File Offset: 0x000D9128
		public int DrawingZOrder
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
				return (int)this.ChartChartFormatRecord.ᜆ();
			}
			set
			{
				for (;;)
				{
					int num = (int)this.ChartChartFormatRecord.ᜆ();
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ChartChartFormatRecord.ᜀ((ushort)value);
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0028;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 1:
							goto IL_0028;
						case 2:
							return;
						}
						break;
						IL_0028:
						if (num == value)
						{
							return;
						}
						num2 = 0;
					}
				}
			}
		}

		/// <summary>
		/// Represents type code of major format record type. Read-only.
		/// </summary>
		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060016C7 RID: 5831 RVA: 0x000DA1B0 File Offset: 0x000D91B0
		internal TBIFFRecord FormatRecordType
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
				return this.\u1712.TypeCode;
			}
		}

		/// <summary>
		/// If true - serie 3D; otherwise serie 2D. Read-only.
		/// </summary>
		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060016C8 RID: 5832 RVA: 0x000DA1F8 File Offset: 0x000D91F8
		public bool Is3D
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
				return spr\u2272.ᜀ(this.\u1713, null);
			}
		}

		/// <summary>
		/// Returns dataformat or null; Read-only.
		/// </summary>
		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060016C9 RID: 5833 RVA: 0x000DA240 File Offset: 0x000D9240
		public XlsChartSerieDataFormat DataFormatOrNull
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
				return this.\u1717;
			}
		}

		/// <summary>
		/// If true - format has marker; otherwise false. Read-only.
		/// </summary>
		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060016CA RID: 5834 RVA: 0x000DA284 File Offset: 0x000D9284
		public bool IsMarker
		{
			get
			{
				if (this.\u1717 != null)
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
						return this.\u1717.IsMarker;
					}
				}
				return true;
			}
		}

		/// <summary>
		/// If true - format has line; otherwise false. Read-only.
		/// </summary>
		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x000DA2D8 File Offset: 0x000D92D8
		public bool IsLine
		{
			get
			{
				if (this.\u1717 != null)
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
						return this.\u1717.HasBorderLine;
					}
				}
				return true;
			}
		}

		/// <summary>
		/// If true - format has smothed line; otherwise false. Read-only.
		/// </summary>
		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060016CC RID: 5836 RVA: 0x000DA32C File Offset: 0x000D932C
		public bool IsSmoothed
		{
			get
			{
				if (this.\u1717 != null)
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
						return this.\u1717.IsSmoothed;
					}
				}
				return false;
			}
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x000DA380 File Offset: 0x000D9380
		internal XlsChartFormat(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.\u1715();
			this.ᜑ = (spr᪘)spr\u175E.ᜀ(TBIFFRecord.ChartChartFormat);
			this.\u1712 = spr\u175E.ᜀ(TBIFFRecord.ChartBar);
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x000DA3C0 File Offset: 0x000D93C0
		internal void \u1715()
		{
			int num = 10;
			this.\u171C = (sprᾹ)base.FindParent(typeof(sprᾹ));
			if (this.\u171C == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("ဿ⍁㙃⍅♇㹉汋⅍㉏㡑ㅓ㕕ⱗ穙㽛㽝\u0e5fౡ\u0b63ብ䡧ࡩ५乭ᙯᵱųᡵᱷ呹", num));
				}
			}
			this.\u171B = this.\u171C.ᜅ;
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x000DA450 File Offset: 0x000D9450
		internal void ᜀ(IList<BiffRecordRaw> A_0, ref int A_1)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 28;
				for (;;)
				{
					int num3;
					int num4;
					BiffRecordRaw biffRecordRaw;
					switch (num2)
					{
					case 0:
					{
						TBIFFRecord typeCode;
						switch (typeCode)
						{
						case (TBIFFRecord)2128:
						case TBIFFRecord.ChartWrapper:
						case (TBIFFRecord)2130:
						case (TBIFFRecord)2131:
						case TBIFFRecord.ChartBegDispUnit:
						case TBIFFRecord.ChartEndDispUnit:
							goto IL_0604;
						default:
							num2 = 6;
							continue;
						}
						break;
					}
					case 1:
						goto IL_0604;
					case 2:
						num2 = 9;
						continue;
					case 3:
					{
						TBIFFRecord typeCode;
						if (typeCode != TBIFFRecord.ChartBoppop)
						{
							num2 = 17;
							continue;
						}
						goto IL_05EC;
					}
					case 4:
						goto IL_01E9;
					case 5:
					{
						TBIFFRecord typeCode;
						if (typeCode <= TBIFFRecord.ChartLineFormat)
						{
							num2 = 26;
							continue;
						}
						num2 = 23;
						continue;
					}
					case 6:
						num2 = 30;
						continue;
					case 7:
						goto IL_0604;
					case 8:
						goto IL_0604;
					case 9:
					{
						TBIFFRecord typeCode;
						switch (typeCode)
						{
						case TBIFFRecord.Begin:
							A_1 = BiffRecordRaw.SkipBeginEndBlock(A_0, A_1) - 1;
							num2 = 1;
							continue;
						case TBIFFRecord.End:
							num3--;
							num2 = 19;
							continue;
						default:
							num2 = 31;
							continue;
						}
						break;
					}
					case 10:
					{
						if (num4 > 1)
						{
							num2 = 20;
							continue;
						}
						XlsChartDropBar xlsChartDropBar = new ChartDropBar((spr\u2158)base.ReservedHandle, this);
						xlsChartDropBar.ᜀ(A_0, ref A_1);
						num2 = 18;
						continue;
					}
					case 11:
						goto IL_0604;
					case 12:
					{
						TBIFFRecord typeCode;
						switch (typeCode)
						{
						case TBIFFRecord.ChartLegend:
							this.\u171B.ᜊ(A_0, ref A_1);
							A_1--;
							num2 = 24;
							continue;
						case TBIFFRecord.ChartSeriesList:
							this.\u171A = (spr\u2274)biffRecordRaw;
							num2 = 41;
							continue;
						case TBIFFRecord.ChartBar:
						case TBIFFRecord.ChartLine:
						case TBIFFRecord.ChartPie:
						case TBIFFRecord.ChartArea:
						case TBIFFRecord.ChartScatter:
							goto IL_05EC;
						case TBIFFRecord.ChartChartLine:
							this.\u1716 = (spr\u233F)biffRecordRaw;
							num2 = 4;
							continue;
						case TBIFFRecord.ChartAxis:
						case TBIFFRecord.ChartTick:
						case TBIFFRecord.ChartValueRange:
						case TBIFFRecord.ChartCatserRange:
						case TBIFFRecord.ChartAxisLineFormat:
							goto IL_0604;
						case TBIFFRecord.ChartFormatLink:
							this.\u1714 = (spr\u1CE1)biffRecordRaw;
							num2 = 22;
							continue;
						default:
							num2 = 2;
							continue;
						}
						break;
					}
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E9;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 14:
						goto IL_0604;
					case 15:
						goto IL_02AC;
					case 16:
					{
						XlsChartDropBar xlsChartDropBar;
						this.\u1718 = xlsChartDropBar;
						num2 = 40;
						continue;
					}
					case 17:
						num2 = 14;
						continue;
					case 18:
					{
						if (num4 == 0)
						{
							num2 = 16;
							continue;
						}
						XlsChartDropBar xlsChartDropBar;
						this.\u1719 = xlsChartDropBar;
						num2 = 29;
						continue;
					}
					case 19:
						goto IL_0604;
					case 20:
						goto IL_03B5;
					case 21:
						num2 = 3;
						continue;
					case 22:
						goto IL_0604;
					case 23:
					{
						TBIFFRecord typeCode;
						if (typeCode <= TBIFFRecord.End)
						{
							num2 = 42;
							continue;
						}
						num2 = 37;
						continue;
					}
					case 24:
						goto IL_0604;
					case 25:
						goto IL_02AC;
					case 26:
						num2 = 0;
						continue;
					case 27:
					{
						TBIFFRecord typeCode;
						switch (typeCode)
						{
						case TBIFFRecord.ChartDataFormat:
							this.\u1717 = new ChartSerieDataFormat((spr\u2158)base.ReservedHandle, this);
							A_1 = this.\u1717.ᜀ(A_0, A_1) - 1;
							num2 = 11;
							continue;
						case TBIFFRecord.ChartLineFormat:
							this.\u171D = new ChartBorder((spr\u2158)base.ReservedHandle, this, (spr\u22F3)biffRecordRaw);
							num2 = 7;
							continue;
						default:
							num2 = 13;
							continue;
						}
						break;
					}
					case 29:
						goto IL_0381;
					case 30:
					{
						TBIFFRecord typeCode;
						switch (typeCode)
						{
						case (TBIFFRecord)2154:
							goto IL_0604;
						case TBIFFRecord.ChartDataLabels:
							this.\u1715 = (sprᨻ)biffRecordRaw;
							num2 = 36;
							continue;
						default:
							num2 = 33;
							continue;
						}
						break;
					}
					case 31:
						num2 = 32;
						continue;
					case 32:
						goto IL_0604;
					case 33:
						num2 = 27;
						continue;
					case 34:
						goto IL_00FA;
					case 35:
					{
						if (num3 == 0)
						{
							num2 = 38;
							continue;
						}
						biffRecordRaw = A_0[A_1];
						TBIFFRecord typeCode = biffRecordRaw.TypeCode;
						num2 = 5;
						continue;
					}
					case 36:
						goto IL_0604;
					case 37:
					{
						TBIFFRecord typeCode;
						switch (typeCode)
						{
						case TBIFFRecord.Chart3D:
							this.\u1713 = (spr\u2272)biffRecordRaw;
							num2 = 44;
							continue;
						case (TBIFFRecord)4155:
						case TBIFFRecord.ChartPicf:
							goto IL_0604;
						case TBIFFRecord.ChartDropBar:
							num2 = 10;
							continue;
						case TBIFFRecord.ChartRadar:
						case TBIFFRecord.ChartSurface:
						case TBIFFRecord.ChartRadarArea:
							goto IL_05EC;
						default:
							num2 = 21;
							continue;
						}
						break;
					}
					case 38:
						return;
					case 39:
						goto IL_0604;
					case 40:
						goto IL_0381;
					case 41:
						goto IL_0604;
					case 42:
						num2 = 12;
						continue;
					case 43:
						goto IL_0604;
					case 44:
						goto IL_0604;
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 34;
						continue;
					}
					biffRecordRaw = A_0[A_1];
					biffRecordRaw.CheckTypeCode(TBIFFRecord.ChartChartFormat);
					this.ᜑ = (spr᪘)A_0[A_1];
					A_1++;
					biffRecordRaw = A_0[A_1];
					biffRecordRaw.CheckTypeCode(TBIFFRecord.Begin);
					A_1++;
					num3 = 1;
					num4 = 0;
					num2 = 15;
					continue;
					IL_02AC:
					num2 = 35;
					continue;
					IL_0381:
					num4++;
					num2 = 39;
					continue;
					IL_05EC:
					this.\u1712 = biffRecordRaw;
					num2 = 43;
					continue;
					IL_0604:
					A_1++;
					num2 = 25;
					continue;
					IL_01E9:
					goto IL_0604;
				}
				IL_00FA:
				throw new ArgumentNullException(RecordTableEnumerator.b("❂⑄㍆⡈", num));
				IL_03B5:
				throw new spr\u2313(RecordTableEnumerator.b("\u0742い㝆╈≊⹌⹎═㙒ㅔ睖㩘㍚㱜ⵞᕠ䍢Ťᕦ٨᭪䵬൮ၰŲ啴ᕶᱸ孺᭼ၾ\uf480\ued82\ue184ꦆ", num));
			}
			}
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x000DAA8C File Offset: 0x000D9A8C
		public void SerializeDataToList(RecordArrayList records)
		{
			int num = 13;
			int num2 = 22;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					records.ᜀ((BiffRecordRaw)this.\u1714.Clone());
					num2 = 14;
					continue;
				case 1:
					goto IL_0268;
				case 2:
					records.ᜀ((spr\u2272)this.\u1713.Clone());
					num2 = 1;
					continue;
				case 3:
					goto IL_0263;
				case 4:
					if (sprᨻ.ᜀ(this.\u1715, null))
					{
						num2 = 9;
						continue;
					}
					goto IL_0404;
				case 5:
					if (spr\u2272.ᜀ(this.\u1713, null))
					{
						num2 = 2;
						continue;
					}
					goto IL_0268;
				case 6:
					if (spr\u233F.ᜀ(this.\u1716, null))
					{
						num2 = 21;
						continue;
					}
					goto IL_018C;
				case 7:
					if (this.\u1714 != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_029F;
				case 8:
					if (this.\u1719 != null)
					{
						num2 = 31;
						continue;
					}
					goto IL_0327;
				case 9:
					records.ᜀ((sprᨻ)this.\u1715.Clone());
					num2 = 3;
					continue;
				case 10:
					goto IL_00D9;
				case 11:
					goto IL_00AD;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03E8;
					default:
						if (false)
						{
						}
						goto IL_01FC;
					}
					break;
				case 13:
					this.\u171B.ᜋ(records);
					num2 = 25;
					continue;
				case 14:
					goto IL_029F;
				case 15:
					goto IL_0327;
				case 16:
					if (this.\u1717 != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_01B7;
				case 17:
					if (this.\u1718 != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_00D9;
				case 18:
					this.\u1717.SerializeDataToList(records);
					num2 = 23;
					continue;
				case 19:
					this.\u171D.ᜀ(records);
					num2 = 24;
					continue;
				case 20:
					if (this.\u171D != null)
					{
						if (true)
						{
						}
						num2 = 19;
						continue;
					}
					goto IL_0142;
				case 21:
					records.ᜀ((BiffRecordRaw)this.\u1716.Clone());
					num2 = 30;
					continue;
				case 23:
					goto IL_01B7;
				case 24:
					goto IL_0142;
				case 25:
					goto IL_0353;
				case 26:
					records.ᜀ((BiffRecordRaw)this.\u171A.Clone());
					num2 = 12;
					continue;
				case 27:
					if (spr\u2274.ᜀ(this.\u171A, null))
					{
						num2 = 26;
						continue;
					}
					goto IL_01FC;
				case 28:
					this.\u1718.SerializeDataToList(records);
					num2 = 10;
					continue;
				case 29:
					if (this.DrawingZOrder == 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_0353;
				case 30:
					goto IL_018C;
				case 31:
					goto IL_03E8;
				}
				if (records == null)
				{
					num2 = 11;
					continue;
				}
				records.ᜀ((BiffRecordRaw)this.ᜑ.Clone());
				records.ᜀ(spr\u175E.ᜀ(TBIFFRecord.Begin));
				records.ᜀ((BiffRecordRaw)this.\u1712.Clone());
				num2 = 7;
				continue;
				IL_00D9:
				num2 = 8;
				continue;
				IL_0142:
				num2 = 16;
				continue;
				IL_018C:
				num2 = 20;
				continue;
				IL_01B7:
				num2 = 4;
				continue;
				IL_01FC:
				num2 = 5;
				continue;
				IL_0268:
				num2 = 29;
				continue;
				IL_029F:
				num2 = 27;
				continue;
				IL_0327:
				num2 = 6;
				continue;
				IL_0353:
				num2 = 17;
				continue;
				IL_03E8:
				this.\u1719.SerializeDataToList(records);
				num2 = 15;
			}
			IL_00AD:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄⑆♈㥊⥌㱎", num));
			IL_0263:
			IL_0404:
			records.ᜀ(spr\u175E.ᜀ(TBIFFRecord.End));
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x000DAEB0 File Offset: 0x000D9EB0
		internal static string ᜉ(ExcelChartType A_0)
		{
			int num = 18;
			int num2 = 22;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					if (text.StartsWith(RecordTableEnumerator.b("\u0947㡉⥋⽍", num)))
					{
						num2 = 30;
						continue;
					}
					goto IL_03F6;
				case 1:
					goto IL_0527;
				case 2:
					if (text.StartsWith(RecordTableEnumerator.b("\u0b47㍉⁋❍㹏㙑ㅓ\u2455", num)))
					{
						num2 = 16;
						continue;
					}
					goto IL_0193;
				case 3:
					if (text.StartsWith(RecordTableEnumerator.b("\u0a47⭉㹋", num)))
					{
						num2 = 33;
						continue;
					}
					goto IL_031F;
				case 4:
					text = RecordTableEnumerator.b("ч⍉≋⭍", num);
					num2 = 31;
					continue;
				case 5:
					goto IL_045B;
				case 6:
					if (text.StartsWith(RecordTableEnumerator.b("ч⍉≋⭍", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_026A;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F6;
					default:
						if (false)
						{
						}
						text = RecordTableEnumerator.b("ᭇ㽉㹋⡍ㅏㅑㅓ", num);
						num2 = 5;
						continue;
					}
					break;
				case 8:
					if (text.StartsWith(RecordTableEnumerator.b("ᡇ㍉㹋⽍㵏㭑こ", num)))
					{
						num2 = 34;
						continue;
					}
					goto IL_05D9;
				case 9:
					goto IL_00F0;
				case 10:
					if (text.StartsWith(RecordTableEnumerator.b("\u0b47╉≋⭍", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_029E;
				case 11:
					text = RecordTableEnumerator.b("\u0b47╉≋⭍", num);
					num2 = 29;
					continue;
				case 12:
					goto IL_031F;
				case 13:
					goto IL_00EB;
				case 14:
					goto IL_0124;
				case 15:
					text = RecordTableEnumerator.b("\u0b47╉⁋㭍㵏㱑", num);
					num2 = 27;
					continue;
				case 16:
					text = RecordTableEnumerator.b("\u0b47㍉⁋❍㹏㙑ㅓ\u2455", num);
					num2 = 45;
					continue;
				case 17:
					if (text.StartsWith(RecordTableEnumerator.b("ᭇ㹉⍋ⵍ㭏", num)))
					{
						num2 = 38;
						continue;
					}
					goto IL_03C2;
				case 18:
					if (text.StartsWith(RecordTableEnumerator.b("ᭇ㽉㹋⡍ㅏㅑㅓ", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_045B;
				case 19:
					text = RecordTableEnumerator.b("\u0b47╉⅋ⱍ㥏㱑㕓≕ㅗ㕙㉛", num);
					num2 = 43;
					continue;
				case 20:
					text = RecordTableEnumerator.b("\u0c47╉㥋⥍㡏㱑⅓≕", num);
					num2 = 1;
					continue;
				case 21:
					if (true)
					{
					}
					goto IL_05D9;
				case 23:
					if (text.StartsWith(RecordTableEnumerator.b("\u0b47╉⅋ⱍ㥏㱑㕓≕ㅗ㕙㉛", num)))
					{
						num2 = 19;
						continue;
					}
					return text;
				case 24:
					text = RecordTableEnumerator.b("ᡇ⍉⥋", num);
					num2 = 39;
					continue;
				case 25:
					if (text.StartsWith(RecordTableEnumerator.b("ᭇ⥉ⵋ㩍\u244f㝑♓", num)))
					{
						num2 = 42;
						continue;
					}
					goto IL_042A;
				case 26:
					goto IL_03F6;
				case 27:
					goto IL_01C7;
				case 28:
					text = RecordTableEnumerator.b("\u0a47㽉⹋ⱍ㱏㝑", num);
					num2 = 9;
					continue;
				case 29:
					goto IL_029E;
				case 30:
					text = RecordTableEnumerator.b("\u0947㡉⥋⽍", num);
					num2 = 26;
					continue;
				case 31:
					goto IL_026A;
				case 32:
					if (text.StartsWith(RecordTableEnumerator.b("ᩇ⭉⡋⽍≏", num)))
					{
						num2 = 40;
						continue;
					}
					goto IL_0124;
				case 33:
					goto IL_01F6;
				case 34:
					text = RecordTableEnumerator.b("ᡇ㍉㹋⽍㵏㭑こ", num);
					num2 = 21;
					continue;
				case 35:
					goto IL_042A;
				case 36:
					goto IL_03C2;
				case 37:
					if (text.StartsWith(RecordTableEnumerator.b("ᡇ⍉⥋", num)))
					{
						num2 = 24;
						continue;
					}
					goto IL_036F;
				case 38:
					text = RecordTableEnumerator.b("ᭇ㹉⍋ⵍ㭏", num);
					num2 = 36;
					continue;
				case 39:
					goto IL_036F;
				case 40:
					text = RecordTableEnumerator.b("ᩇ⭉⡋⽍≏", num);
					num2 = 14;
					continue;
				case 41:
					if (text.StartsWith(RecordTableEnumerator.b("\u0a47㽉⹋ⱍ㱏㝑", num)))
					{
						num2 = 28;
						continue;
					}
					goto IL_00F0;
				case 42:
					text = RecordTableEnumerator.b("ᭇ⥉ⵋ㩍\u244f㝑♓", num);
					num2 = 35;
					continue;
				case 43:
					return text;
				case 44:
					if (text.StartsWith(RecordTableEnumerator.b("\u0b47╉⁋㭍㵏㱑", num)))
					{
						num2 = 15;
						continue;
					}
					goto IL_01C7;
				case 45:
					goto IL_0193;
				case 46:
					if (text.StartsWith(RecordTableEnumerator.b("\u0c47╉㥋⥍㡏㱑⅓≕", num)))
					{
						num2 = 20;
						continue;
					}
					goto IL_0527;
				}
				if (A_0 == ExcelChartType.PieOfPie)
				{
					num2 = 13;
					continue;
				}
				text = A_0.ToString();
				num2 = 44;
				continue;
				IL_00F0:
				num2 = 17;
				continue;
				IL_0124:
				num2 = 18;
				continue;
				IL_0193:
				num2 = 10;
				continue;
				IL_01C7:
				num2 = 3;
				continue;
				IL_01F6:
				text = RecordTableEnumerator.b("\u0a47⭉㹋", num);
				num2 = 12;
				continue;
				IL_026A:
				num2 = 37;
				continue;
				IL_029E:
				num2 = 8;
				continue;
				IL_031F:
				num2 = 6;
				continue;
				IL_036F:
				num2 = 25;
				continue;
				IL_03C2:
				num2 = 2;
				continue;
				IL_03F6:
				num2 = 46;
				continue;
				IL_042A:
				num2 = 0;
				continue;
				IL_045B:
				num2 = 41;
				continue;
				IL_0527:
				num2 = 32;
				continue;
				IL_05D9:
				num2 = 23;
			}
			IL_00EB:
			return RecordTableEnumerator.b("ᡇ⍉⥋", num);
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x000DB4C8 File Offset: 0x000DA4C8
		internal void ᜃ(ExcelChartType A_0, bool A_1)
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
			this.ᜂ(A_0, A_1);
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x000DB50C File Offset: 0x000DA50C
		private void ᜁ()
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
			this.\u1713 = null;
			this.\u1716 = null;
			this.\u171D = null;
			this.\u1717 = null;
			this.\u1715 = null;
			this.\u1718 = null;
			this.\u1719 = null;
			this.\u171A = null;
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x000DB580 File Offset: 0x000DA580
		private void ᜀ()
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
			ExcelChartType destinationType = this.\u171B.DestinationType;
			this.\u171B.DestinationType = ExcelChartType.Line;
			this.\u1712 = spr\u175E.ᜀ(TBIFFRecord.ChartLine);
			this.\u171D = new ChartBorder((spr\u2158)base.ReservedHandle, this);
			this.\u171D.Weight = ChartLineWeightType.Hairline;
			this.\u171D.KnownColor = (ExcelColors)79;
			this.LineStyle = DropLineStyleType.HiLow;
			IChartBorder lineProperties = this.SerieDataFormat.LineProperties;
			lineProperties.Weight = ChartLineWeightType.Hairline;
			lineProperties.Pattern = ChartLinePatternType.None;
			lineProperties.KnownColor = (ExcelColors)79;
			this.\u1717.SeriesNumber = 65533;
			this.\u1717.MarkerStyle = ChartMarkerType.None;
			this.\u1717.MarkerForegroundKnownColor = (ExcelColors)77;
			this.\u1717.MarkerBackgroundKnownColor = (ExcelColors)77;
			this.\u1717.IsAutoMarker = false;
			this.\u171B.PrimaryCategoryAxis.AxisBetweenCategories = true;
			IChartGridLine majorGridLines = this.\u171B.PrimaryValueAxis.MajorGridLines;
			this.\u171B.DestinationType = destinationType;
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x000DB6B8 File Offset: 0x000DA6B8
		internal void \u1713()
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
			ExcelChartType destinationType = this.\u171B.DestinationType;
			this.\u171B.DestinationType = ExcelChartType.Line;
			this.ᜀ();
			XlsChartDataPoint xlsChartDataPoint = (XlsChartDataPoint)this.\u171B.Series[2].DataPoints.DefaultDataPoint;
			xlsChartDataPoint.ChangeChartStockHigh_Low_CloseType();
			this.\u171B.DestinationType = destinationType;
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x000DB748 File Offset: 0x000DA748
		internal void ᜏ()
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
			this.ᜀ();
			this.FirstDropBar.GapWidth = 150;
			IChartBorder lineProperties = this.\u1718.LineProperties;
			lineProperties.Pattern = ChartLinePatternType.Solid;
			lineProperties.Weight = ChartLineWeightType.Hairline;
			IChartInterior chartInterior = this.\u1718.Interior;
			chartInterior.Pattern = ExcelPatternType.Solid;
			chartInterior.BackgroundKnownColor = (ExcelColors)79;
			chartInterior.ForegroundKnownColor = ExcelColors.WhiteCustom;
			chartInterior.BackgroundKnownColor = ExcelColors.Color0;
			this.\u1719 = this.\u1718.Clone(this);
			chartInterior = this.\u1719.Interior;
			chartInterior.ForegroundKnownColor = ExcelColors.Color0;
			chartInterior.BackgroundKnownColor = ExcelColors.WhiteCustom;
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x000DB810 File Offset: 0x000DA810
		internal void \u1712()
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
			this.\u1712 = spr\u175E.ᜀ(TBIFFRecord.ChartBar);
			this.IsVaryColor = false;
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x000DB864 File Offset: 0x000DA864
		internal void \u1716()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ();
					ushort[] array = new ushort[] { 1, 2, 3, 4 };
					this.\u171A = (spr\u2274)spr\u175E.ᜀ(TBIFFRecord.ChartSeriesList);
					this.\u171A.ᜀ(array);
					this.\u171B.SecondaryParentAxis.ᜁ(true);
					int num = 1;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_012F;
						case 1:
							goto IL_012F;
						case 2:
							if (num == 3)
							{
								num2 = 5;
								continue;
							}
							goto IL_008D;
						case 3:
							return;
						case 4:
							goto IL_008D;
						case 5:
						{
							for (;;)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_00B8;
								}
							}
							IL_00B8:
							if (false)
							{
							}
							XlsChartSerie xlsChartSerie;
							XlsChartDataPoint xlsChartDataPoint = (XlsChartDataPoint)xlsChartSerie.DataPoints.DefaultDataPoint;
							xlsChartDataPoint.ChangeChartStockVolume_High_Low_CloseType();
							num2 = 4;
							continue;
						}
						case 6:
						{
							if (num >= 4)
							{
								if (true)
								{
								}
								num2 = 3;
								continue;
							}
							XlsChartSerie xlsChartSerie = (XlsChartSerie)this.\u171B.Series[num];
							xlsChartSerie.ChartGroup = 1;
							num2 = 2;
							continue;
						}
						}
						break;
						IL_008D:
						num++;
						num2 = 0;
						continue;
						IL_012F:
						num2 = 6;
					}
				}
				return;
			}
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x000DB9C8 File Offset: 0x000DA9C8
		internal void \u1717()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜏ();
					this.FirstDropBar.GapWidth = 100;
					this.SecondDropBar.GapWidth = 100;
					IChartInterior interior = this.\u1718.Interior;
					interior.ForegroundKnownColor = ExcelColors.WhiteCustom;
					interior.BackgroundKnownColor = ExcelColors.Color0;
					ExcelChartType destinationType = this.\u171B.DestinationType;
					this.\u171B.DestinationType = ExcelChartType.Line;
					((XlsChartSerieDataFormat)this.SerieDataFormat).SeriesNumber = 65533;
					this.\u171B.DestinationType = destinationType;
					this.SecondDropBar.Interior.BackgroundColor = Color.FromArgb(0, 255, 255, 255);
					this.\u171A = (spr\u2274)spr\u175E.ᜀ(TBIFFRecord.ChartSeriesList);
					ushort[] array = new ushort[] { 1, 2, 3, 4, 5 };
					this.\u171A.ᜀ(array);
					int num = 1;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return;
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
								goto IL_010C;
							}
							break;
						case 2:
							if (true)
							{
							}
							goto IL_010C;
						case 3:
						{
							if (num >= 5)
							{
								num2 = 0;
								continue;
							}
							XlsChartSerie xlsChartSerie = (XlsChartSerie)this.\u171B.Series[num];
							xlsChartSerie.ChartGroup = 1;
							num++;
							num2 = 1;
							continue;
						}
						}
						break;
						IL_010C:
						num2 = 3;
					}
				}
				return;
			}
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x000DBB58 File Offset: 0x000DAB58
		internal void ᜂ(ExcelChartType A_0, bool A_1)
		{
			int num = 6;
			if (true)
			{
			}
			for (;;)
			{
				int num2 = 3;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						goto IL_0318;
					case 1:
						num2 = 15;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_027B;
						default:
							if (false)
							{
							}
							this.\u171B.PrimaryCategoryAxis.AxisBetweenCategories = !(text == RecordTableEnumerator.b("紻䰽┿⍁", num)) && !(text == RecordTableEnumerator.b("漻䬽㈿⑁╃╅ⵇ", num));
							num2 = 5;
							continue;
						}
						break;
					case 3:
						switch (A_0)
						{
						case ExcelChartType.ColumnClustered:
						case ExcelChartType.Column3DClustered:
						case ExcelChartType.Column3D:
						case ExcelChartType.BarClustered:
						case ExcelChartType.Bar3DClustered:
							this.ᜆ(A_0);
							num2 = 6;
							continue;
						case ExcelChartType.ColumnStacked:
						case ExcelChartType.Column100PercentStacked:
						case ExcelChartType.Column3DStacked:
						case ExcelChartType.Column3D100PercentStacked:
						case ExcelChartType.BarStacked:
						case ExcelChartType.Bar100PercentStacked:
						case ExcelChartType.Bar3DStacked:
						case ExcelChartType.Bar3D100PercentStacked:
							this.ᜅ(A_0);
							num2 = 10;
							continue;
						case ExcelChartType.Line:
						case ExcelChartType.LineStacked:
						case ExcelChartType.Line100PercentStacked:
						case ExcelChartType.LineMarkers:
						case ExcelChartType.LineMarkersStacked:
						case ExcelChartType.LineMarkers100PercentStacked:
						case ExcelChartType.Line3D:
							this.ᜄ(A_0);
							num2 = 7;
							continue;
						case ExcelChartType.Pie:
						case ExcelChartType.Pie3D:
						case ExcelChartType.PieOfPie:
						case ExcelChartType.PieExploded:
						case ExcelChartType.Pie3DExploded:
						case ExcelChartType.PieBar:
							this.ᜃ(A_0);
							num2 = 9;
							continue;
						case ExcelChartType.ScatterMarkers:
						case ExcelChartType.ScatterSmoothedLineMarkers:
						case ExcelChartType.ScatterSmoothedLine:
						case ExcelChartType.ScatterLineMarkers:
						case ExcelChartType.ScatterLine:
							this.ᜁ(A_0);
							num2 = 4;
							continue;
						case ExcelChartType.Area:
						case ExcelChartType.AreaStacked:
						case ExcelChartType.Area100PercentStacked:
						case ExcelChartType.Area3D:
						case ExcelChartType.Area3DStacked:
						case ExcelChartType.Area3D100PercentStacked:
							this.ᜂ(A_0);
							num2 = 0;
							continue;
						case ExcelChartType.Doughnut:
						case ExcelChartType.DoughnutExploded:
							this.ᜈ(A_0);
							num2 = 11;
							continue;
						case ExcelChartType.Radar:
						case ExcelChartType.RadarMarkers:
						case ExcelChartType.RadarFilled:
							this.ᜇ(A_0);
							num2 = 16;
							continue;
						case ExcelChartType.Surface3D:
						case ExcelChartType.Surface3DNoColor:
						case ExcelChartType.SurfaceContour:
						case ExcelChartType.SurfaceContourNoColor:
							this.ᜀ(A_0, A_1);
							num2 = 14;
							continue;
						case ExcelChartType.Bubble:
						case ExcelChartType.Bubble3D:
							this.ᜁ(A_0, A_1);
							num2 = 17;
							continue;
						case ExcelChartType.StockHighLowClose:
						case ExcelChartType.StockOpenHighLowClose:
						case ExcelChartType.StockVolumeHighLowClose:
						case ExcelChartType.StockVolumeOpenHighLowClose:
							goto IL_02D3;
						case ExcelChartType.CylinderClustered:
						case ExcelChartType.CylinderStacked:
						case ExcelChartType.Cylinder100PercentStacked:
						case ExcelChartType.CylinderBarClustered:
						case ExcelChartType.CylinderBarStacked:
						case ExcelChartType.CylinderBar100PercentStacked:
						case ExcelChartType.Cylinder3DClustered:
						case ExcelChartType.ConeClustered:
						case ExcelChartType.ConeStacked:
						case ExcelChartType.Cone100PercentStacked:
						case ExcelChartType.ConeBarClustered:
						case ExcelChartType.ConeBarStacked:
						case ExcelChartType.ConeBar100PercentStacked:
						case ExcelChartType.Cone3DClustered:
						case ExcelChartType.PyramidClustered:
						case ExcelChartType.PyramidStacked:
						case ExcelChartType.Pyramid100PercentStacked:
						case ExcelChartType.PyramidBarClustered:
						case ExcelChartType.PyramidBarStacked:
						case ExcelChartType.PyramidBar100PercentStacked:
						case ExcelChartType.Pyramid3DClustered:
							this.ᜀ(A_0);
							num2 = 13;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 4:
						goto IL_0318;
					case 5:
						return;
					case 6:
						goto IL_0318;
					case 7:
						goto IL_0318;
					case 8:
						if (!this.\u171B.ParentWorkbook.Loading)
						{
							num2 = 12;
							continue;
						}
						return;
					case 9:
						goto IL_0318;
					case 10:
						goto IL_0318;
					case 11:
						goto IL_027B;
					case 12:
						num2 = 2;
						continue;
					case 13:
						goto IL_0318;
					case 14:
						goto IL_0318;
					case 15:
						goto IL_025D;
					case 16:
						goto IL_0318;
					case 17:
						goto IL_0318;
					}
					break;
					IL_0318:
					text = XlsChartFormat.ᜉ(A_0);
					num2 = 8;
					continue;
					IL_027B:
					goto IL_0318;
				}
			}
			IL_025D:
			IL_02D3:
			throw new NotSupportedException(RecordTableEnumerator.b("缻嘽ℿⱁ⍃⍅桇㥉⥋㱍㥏㝑瑓≕⅗⩙㥛繝\u065f\u0361\u0d63\u0a65൧\u0e69䉫", num));
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x000DBED8 File Offset: 0x000DAED8
		private void ᜈ(ExcelChartType A_0)
		{
			for (;;)
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0074:
					if (true)
					{
					}
					this.SerieDataFormat.Percent = 25;
					num = 1;
					break;
				default:
					if (false)
					{
					}
					this.ᜁ();
					this.\u1712 = (spr\u1B77)spr\u175E.ᜀ(TBIFFRecord.ChartPie);
					this.ᜑ.ᜀ(true);
					this.DoughnutHoleSize = 50;
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0074;
					case 1:
						return;
					case 2:
						if (A_0 == ExcelChartType.DoughnutExploded)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x000DBF88 File Offset: 0x000DAF88
		private void ᜁ(ExcelChartType A_0, bool A_1)
		{
			int num = 11;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					this.ᜀ(this.\u171B.Series);
					num2 = 7;
					continue;
				case 2:
					if (!A_1)
					{
						num2 = 1;
						continue;
					}
					return;
				case 3:
					goto IL_0114;
				case 4:
					if (true)
					{
					}
					num2 = 9;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					case 1:
						goto IL_00E8;
					default:
						goto IL_00E8;
					}
					IL_0154:
					num2 = 8;
					continue;
					IL_00E8:
					if (false)
					{
					}
					this.SerieDataFormat.Is3DBubbles = true;
					goto IL_0154;
				case 6:
					if (A_0 == ExcelChartType.Bubble3D)
					{
						num2 = 5;
						continue;
					}
					goto IL_0061;
				case 7:
					return;
				case 8:
					goto IL_0061;
				case 9:
					if (!A_1)
					{
						num2 = 3;
						continue;
					}
					goto IL_007C;
				}
				if (this.\u171B.Series.Count < 2)
				{
					num2 = 4;
					continue;
				}
				goto IL_007C;
				IL_0061:
				num2 = 2;
				continue;
				IL_007C:
				this.ᜁ();
				this.\u1712 = (spr\u1AB2)spr\u175E.ᜀ(TBIFFRecord.ChartScatter);
				this.SizeRepresents = BubbleSizeType.Area;
				this.BubbleScale = 100;
				this.IsBubbles = true;
				num2 = 6;
			}
			IL_0114:
			throw new ArgumentException(RecordTableEnumerator.b("ɀ⭂⑄⥆⹈⹊浌ⱎ㥐㉒❔⍖祘⽚\u245c⽞Ѡ䍢\u0364٦hݪ\u086c୮彰", num));
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x000DC0FC File Offset: 0x000DB0FC
		private void ᜀ(IChartSeries A_0)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 8;
				for (;;)
				{
					int num3;
					XlsChartSeries xlsChartSeries;
					int count;
					int num4;
					object[] array;
					int num6;
					int num7;
					switch (num2)
					{
					case 0:
						goto IL_009A;
					case 1:
					{
						if (num3 >= xlsChartSeries.Count - 1)
						{
							num2 = 9;
							continue;
						}
						XlsChartSerie xlsChartSerie = (XlsChartSerie)xlsChartSeries[num3];
						IChartSerie chartSerie = xlsChartSeries[num3 + 1];
						xlsChartSerie.Bubbles = chartSerie.Values;
						xlsChartSerie.Index = num3;
						xlsChartSerie.Number = num3;
						xlsChartSeries.RemoveAt(num3 + 1);
						num3--;
						num3 += 2;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0130;
						default:
							if (false)
							{
							}
							num2 = 11;
							continue;
						}
						break;
					}
					case 2:
						num2 = 15;
						continue;
					case 3:
						if (count % 2 != 0)
						{
							num2 = 16;
							continue;
						}
						return;
					case 4:
					{
						IXLSRange values;
						num4 = Math.Max(values.LastRow - values.Row + 1, values.LastColumn - values.Column + 1);
						goto IL_020E;
					}
					case 5:
						return;
					case 6:
					{
						int num5 = xlsChartSeries.Count - 1;
						XlsChartSerie xlsChartSerie2 = (XlsChartSerie)xlsChartSeries[xlsChartSeries.Count - 1];
						xlsChartSerie2.EnteredDirectlyBubbles = array;
						xlsChartSerie2.Index = num5;
						xlsChartSerie2.Number = num5;
						num2 = 5;
						continue;
					}
					case 7:
						goto IL_0084;
					case 9:
						goto IL_0130;
					case 10:
					{
						IChartSerie chartSerie2;
						if (chartSerie2.Values == null)
						{
							num2 = 2;
							continue;
						}
						num2 = 4;
						continue;
					}
					case 11:
						goto IL_009A;
					case 12:
						if (num6 >= num7)
						{
							num2 = 6;
							continue;
						}
						array[num6] = 0;
						num6++;
						num2 = 14;
						continue;
					case 13:
						goto IL_0297;
					case 14:
						goto IL_0297;
					case 15:
					{
						IChartSerie chartSerie2;
						num4 = chartSerie2.EnteredDirectlyValues.Length;
						goto IL_020E;
					}
					case 16:
					{
						IChartSerie chartSerie2 = xlsChartSeries[0];
						IXLSRange values = chartSerie2.Values;
						num2 = 10;
						continue;
					}
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 7;
						continue;
					}
					xlsChartSeries = (XlsChartSeries)A_0;
					count = this.\u171B.Series.Count;
					num3 = 0;
					num2 = 0;
					continue;
					IL_009A:
					num2 = 1;
					continue;
					IL_0130:
					num2 = 3;
					continue;
					IL_020E:
					num7 = num4;
					array = new object[num7];
					num6 = 0;
					num2 = 13;
					continue;
					IL_0297:
					num2 = 12;
				}
				IL_0084:
				throw new ArgumentNullException(RecordTableEnumerator.b("あ⁄㕆⁈⹊㹌", num));
			}
			}
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x000DC3C8 File Offset: 0x000DB3C8
		private void ᜀ(ExcelChartType A_0, bool A_1)
		{
			int num = 8;
			int num2 = 12;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00FA;
				case 1:
					num2 = 6;
					continue;
				case 2:
					num2 = 9;
					continue;
				case 3:
					if (A_0 != ExcelChartType.Surface3D)
					{
						num2 = 11;
						continue;
					}
					goto IL_00AA;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0067;
					default:
						if (false)
						{
						}
						if (A_0 != ExcelChartType.SurfaceContourNoColor)
						{
							num2 = 1;
							continue;
						}
						goto IL_00D2;
					}
					break;
				case 5:
					if (A_0 == ExcelChartType.SurfaceContour)
					{
						num2 = 7;
						continue;
					}
					goto IL_0074;
				case 6:
					if (A_0 == ExcelChartType.SurfaceContour)
					{
						num2 = 13;
						continue;
					}
					return;
				case 7:
					goto IL_00AA;
				case 8:
					goto IL_0120;
				case 9:
					if (true)
					{
					}
					if (!A_1)
					{
						num2 = 8;
						continue;
					}
					goto IL_016C;
				case 10:
					goto IL_0074;
				case 11:
					num2 = 5;
					continue;
				case 13:
					goto IL_00D2;
				}
				goto IL_0051;
				IL_0067:
				num2 = 2;
				continue;
				IL_0051:
				if (this.\u171B.Series.Count < 2)
				{
					goto IL_0067;
				}
				goto IL_016C;
				IL_0074:
				num2 = 4;
				continue;
				IL_00AA:
				this.IsFillSurface = true;
				num2 = 10;
				continue;
				IL_00D2:
				this.Rotation = 0;
				this.Elevation = 90;
				this.Perspective = 0;
				this.IsVaryColor = false;
				num2 = 0;
				continue;
				IL_016C:
				this.ᜁ();
				this.\u1712 = (sprᨺ)spr\u175E.ᜀ(TBIFFRecord.ChartSurface);
				this.RightAngleAxes = false;
				num2 = 3;
			}
			IL_00FA:
			return;
			IL_0120:
			throw new ArgumentException(RecordTableEnumerator.b("紽⠿⍁㙃㉅桇㥉\u244b⅍╏㹑こ癕㩗㽙籛㵝ཟౡ\u1063ݥŧѩ䱫\u036dὯqᅳ噵౷ቹᵻၽꁿ낁ꒃ\uf585\ued87\uf889\ue58b\ueb8d\ue38f벑", num));
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x000DC584 File Offset: 0x000DB584
		private void ᜇ(ExcelChartType A_0)
		{
			for (;;)
			{
				this.ᜁ();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (A_0 == ExcelChartType.RadarFilled)
						{
							num = 3;
							continue;
						}
						if (true)
						{
						}
						sprẨ sprẨ = (sprẨ)spr\u175E.ᜀ(TBIFFRecord.ChartRadar);
						sprẨ.ᜀ(true);
						this.\u1712 = sprẨ;
						num = 2;
						continue;
					}
					case 1:
						goto IL_0082;
					case 2:
						if (A_0 == ExcelChartType.Radar)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						goto IL_0037;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CA;
						default:
							if (false)
							{
							}
							this.HasRadarAxisLabels = true;
							((XlsChartSerieDataFormat)this.SerieDataFormat).ChangeRadarDataFormat(A_0);
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0037:
			goto IL_00CA;
			IL_0082:
			return;
			IL_00CA:
			sprᶗ sprᶗ = (sprᶗ)spr\u175E.ᜀ(TBIFFRecord.ChartRadarArea);
			sprᶗ.ᜀ(true);
			this.\u1712 = sprᶗ;
			this.IsCategoryName = true;
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x000DC684 File Offset: 0x000DB684
		private void ᜆ(ExcelChartType A_0)
		{
			int num = 1;
			for (;;)
			{
				this.ᜁ();
				this.\u1712 = (spr\u204B)spr\u175E.ᜀ(TBIFFRecord.ChartBar);
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						num2 = 2;
						continue;
					case 2:
						if (A_0 == ExcelChartType.Bar3DClustered)
						{
							num2 = 3;
							continue;
						}
						goto IL_00B1;
					case 3:
						goto IL_0104;
					case 4:
					{
						if (A_0 == ExcelChartType.Column3D)
						{
							num2 = 8;
							continue;
						}
						string text = A_0.ToString();
						num2 = 7;
						continue;
					}
					case 5:
						goto IL_00B1;
					case 6:
						if (A_0 != ExcelChartType.Column3DClustered)
						{
							num2 = 1;
							continue;
						}
						goto IL_0122;
					case 7:
					{
						string text;
						if (text.StartsWith(RecordTableEnumerator.b("甶堸䤺", num)))
						{
							num2 = 9;
							continue;
						}
						return;
					}
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0104;
						default:
							goto IL_00E1;
						}
						break;
					case 9:
						this.IsHorizontalBar = true;
						num2 = 0;
						continue;
					}
					break;
					IL_00B1:
					num2 = 4;
					continue;
					IL_0122:
					this.IsClustered = true;
					num2 = 5;
					continue;
					IL_0104:
					if (true)
					{
					}
					goto IL_0122;
				}
			}
			IL_00E1:
			if (false)
			{
			}
			this.RightAngleAxes = false;
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x000DC7D4 File Offset: 0x000DB7D4
		private void ᜅ(ExcelChartType A_0)
		{
			for (;;)
			{
				this.ᜆ(A_0);
				this.StackValuesBar = true;
				this.BarRecord.ᜀ(-65436);
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						if (A_0 != ExcelChartType.Column100PercentStacked)
						{
							num = 0;
							continue;
						}
						goto IL_00E5;
					case 2:
						if (A_0 == ExcelChartType.Bar100PercentStacked)
						{
							num = 3;
							continue;
						}
						num = 6;
						continue;
					case 3:
						goto IL_00C5;
					case 4:
						return;
					case 5:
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
					case 6:
						switch (A_0)
						{
						case ExcelChartType.Column3DStacked:
							goto IL_00C7;
						case ExcelChartType.Column3D100PercentStacked:
							goto IL_0119;
						default:
							num = 5;
							continue;
						}
						break;
					case 7:
						switch (A_0)
						{
						case ExcelChartType.Bar3DStacked:
							goto IL_00C7;
						case ExcelChartType.Bar3D100PercentStacked:
							goto IL_0119;
						default:
							num = 4;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_00C5:
			goto IL_00E5;
			IL_00C7:
			if (true)
			{
			}
			this.\u1713 = (spr\u2272)spr\u175E.ᜀ(TBIFFRecord.Chart3D);
			return;
			IL_00E5:
			this.ShowAsPercentsBar = true;
			return;
			IL_0119:
			this.\u1713 = (spr\u2272)spr\u175E.ᜀ(TBIFFRecord.Chart3D);
			this.ShowAsPercentsBar = true;
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x000DC918 File Offset: 0x000DB918
		private void ᜄ(ExcelChartType A_0)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C5:
				num = 4;
				break;
			default:
				if (false)
				{
				}
				num = 21;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜁ();
					num = 25;
					continue;
				case 1:
					goto IL_0128;
				case 2:
					goto IL_0281;
				case 3:
					if (A_0 == ExcelChartType.Line3D)
					{
						num = 11;
						continue;
					}
					num = 9;
					continue;
				case 4:
					if (A_0 != ExcelChartType.Line)
					{
						num = 24;
						continue;
					}
					goto IL_0128;
				case 5:
					goto IL_021E;
				case 6:
					return;
				case 7:
					if (A_0 != ExcelChartType.LineMarkers100PercentStacked)
					{
						num = 23;
						continue;
					}
					goto IL_02A1;
				case 8:
					num = 13;
					continue;
				case 9:
					if (A_0 != ExcelChartType.LineMarkersStacked)
					{
						num = 8;
						continue;
					}
					goto IL_01B8;
				case 10:
					if (A_0 == ExcelChartType.Line100PercentStacked)
					{
						num = 1;
						continue;
					}
					goto IL_0198;
				case 11:
					goto IL_0123;
				case 12:
					if (A_0 == ExcelChartType.Area3D)
					{
						num = 22;
						continue;
					}
					return;
				case 13:
					if (A_0 == ExcelChartType.LineStacked)
					{
						num = 17;
						continue;
					}
					goto IL_0281;
				case 14:
					if (A_0 == ExcelChartType.LineMarkers)
					{
						num = 6;
						continue;
					}
					num = 3;
					continue;
				case 15:
					if (A_0 != ExcelChartType.LineStacked)
					{
						num = 18;
						continue;
					}
					goto IL_0128;
				case 16:
					goto IL_02BA;
				case 17:
					goto IL_01B8;
				case 18:
					num = 10;
					continue;
				case 19:
					goto IL_0198;
				case 20:
					goto IL_02A1;
				case 22:
					this.RightAngleAxes = false;
					num = 5;
					continue;
				case 23:
					num = 26;
					continue;
				case 24:
					num = 15;
					continue;
				case 25:
					goto IL_0146;
				case 26:
					if (A_0 == ExcelChartType.Line100PercentStacked)
					{
						num = 20;
						continue;
					}
					goto IL_00C5;
				}
				if (true)
				{
				}
				if (!this.\u171B.ParentWorkbook.Loading)
				{
					num = 0;
					continue;
				}
				goto IL_0146;
				IL_0128:
				((XlsChartSerieDataFormat)this.SerieDataFormat).ChangeLineDataFormat(A_0);
				num = 19;
				continue;
				IL_0146:
				this.\u1712 = (sprᯙ)spr\u175E.ᜀ(TBIFFRecord.ChartLine);
				num = 14;
				continue;
				IL_0198:
				num = 12;
				continue;
				IL_01B8:
				this.StackValuesLine = true;
				num = 2;
				continue;
				IL_0281:
				num = 7;
				continue;
				IL_02A1:
				this.StackValuesLine = true;
				this.ShowAsPercentsLine = true;
				num = 16;
			}
			IL_0123:
			this.\u1713 = (spr\u2272)spr\u175E.ᜀ(TBIFFRecord.Chart3D);
			this.RightAngleAxes = false;
			return;
			IL_021E:
			return;
			IL_02BA:
			goto IL_00C5;
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x000DCBE4 File Offset: 0x000DBBE4
		private void ᜃ(ExcelChartType A_0)
		{
			for (;;)
			{
				this.ᜁ();
				this.IsVaryColor = true;
				this.\u1712 = (spr\u1B77)spr\u175E.ᜀ(TBIFFRecord.ChartPie);
				int num = 13;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0 == ExcelChartType.PieOfPie)
						{
							num = 15;
							continue;
						}
						return;
					case 1:
						num = 8;
						continue;
					case 2:
						num = 4;
						continue;
					case 3:
						if (A_0 != ExcelChartType.PieExploded)
						{
							num = 2;
							continue;
						}
						goto IL_00B5;
					case 4:
						if (A_0 == ExcelChartType.Pie3DExploded)
						{
							num = 7;
							continue;
						}
						goto IL_01AF;
					case 5:
						this.PieChartType = ChartPieType.Pie;
						goto IL_01D9;
					case 6:
						num = 0;
						continue;
					case 7:
						goto IL_00B5;
					case 8:
						if (A_0 != ExcelChartType.Pie3DExploded)
						{
							goto IL_0206;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01D9;
						default:
							if (false)
							{
							}
							num = 16;
							continue;
						}
						break;
					case 9:
						if (A_0 != ExcelChartType.PieBar)
						{
							num = 6;
							continue;
						}
						goto IL_00F7;
					case 10:
						goto IL_0206;
					case 11:
						if (A_0 == ExcelChartType.PieOfPie)
						{
							num = 5;
							continue;
						}
						return;
					case 12:
						return;
					case 13:
						if (A_0 != ExcelChartType.Pie3D)
						{
							num = 1;
							continue;
						}
						goto IL_00D2;
					case 14:
						goto IL_01AF;
					case 15:
						goto IL_00F7;
					case 16:
						goto IL_00D2;
					}
					break;
					IL_00B5:
					this.SerieDataFormat.Percent = 25;
					num = 14;
					continue;
					IL_00D2:
					this.\u1713 = (spr\u2272)spr\u175E.ᜀ(TBIFFRecord.Chart3D);
					num = 10;
					continue;
					IL_00F7:
					if (true)
					{
					}
					this.\u1712 = (spr\u2156)spr\u175E.ᜀ(TBIFFRecord.ChartBoppop);
					this.UseDefaultSplitValue = true;
					this.PieChartType = ChartPieType.Bar;
					this.PieSecondSize = 75;
					this.Gap = 100;
					this.LineStyle = DropLineStyleType.Series;
					this.\u171D = new ChartBorder((spr\u2158)base.ReservedHandle, this);
					num = 11;
					continue;
					IL_01AF:
					num = 9;
					continue;
					IL_01D9:
					num = 12;
					continue;
					IL_0206:
					num = 3;
				}
			}
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x000DCE18 File Offset: 0x000DBE18
		private void ᜂ(ExcelChartType A_0)
		{
			for (;;)
			{
				this.ᜁ();
				this.\u1712 = (spr\u1D5A)spr\u175E.ᜀ(TBIFFRecord.ChartArea);
				int num = 16;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						num = 11;
						continue;
					case 1:
						return;
					case 2:
						goto IL_015E;
					case 3:
						num = 12;
						continue;
					case 4:
						if (A_0 == ExcelChartType.Area3D100PercentStacked)
						{
							goto IL_0102;
						}
						return;
					case 5:
						if (A_0 != ExcelChartType.AreaStacked)
						{
							num = 0;
							continue;
						}
						goto IL_012C;
					case 6:
						num = 15;
						continue;
					case 7:
						goto IL_012C;
					case 8:
						goto IL_008F;
					case 9:
						goto IL_0143;
					case 10:
						if (A_0 != ExcelChartType.Area100PercentStacked)
						{
							num = 14;
							continue;
						}
						goto IL_0143;
					case 11:
						if (A_0 == ExcelChartType.Area3DStacked)
						{
							num = 7;
							continue;
						}
						goto IL_008F;
					case 12:
						if (A_0 == ExcelChartType.Area3D100PercentStacked)
						{
							num = 13;
							continue;
						}
						goto IL_015E;
					case 13:
						goto IL_017E;
					case 14:
						num = 4;
						continue;
					case 15:
						if (A_0 != ExcelChartType.Area3DStacked)
						{
							num = 3;
							continue;
						}
						goto IL_017E;
					case 16:
						if (A_0 != ExcelChartType.Area3D)
						{
							num = 6;
							continue;
						}
						goto IL_017E;
					}
					break;
					IL_008F:
					num = 10;
					continue;
					IL_0102:
					num = 9;
					continue;
					IL_017E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0102;
					}
					if (false)
					{
					}
					this.\u1713 = (spr\u2272)spr\u175E.ᜀ(TBIFFRecord.Chart3D);
					num = 2;
					continue;
					IL_012C:
					this.IsStacked = true;
					num = 8;
					continue;
					IL_0143:
					this.IsStacked = true;
					this.IsCategoryBrokenDown = true;
					num = 1;
					continue;
					IL_015E:
					num = 5;
				}
			}
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x000DCFEC File Offset: 0x000DBFEC
		private void ᜁ(ExcelChartType A_0)
		{
			for (;;)
			{
				this.ᜁ();
				this.\u1712 = (spr\u1AB2)spr\u175E.ᜀ(TBIFFRecord.ChartScatter);
				this.SizeRepresents = BubbleSizeType.Area;
				this.BubbleScale = 100;
				if (A_0 == ExcelChartType.ScatterLineMarkers)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0048;
				}
			}
			return;
			IL_0048:
			if (false)
			{
			}
			if (true)
			{
			}
			((XlsChartSerieDataFormat)this.SerieDataFormat).ChangeScatterDataFormat(A_0);
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x000DD06C File Offset: 0x000DC06C
		private void ᜀ(ExcelChartType A_0)
		{
			int num = 8;
			BaseFormatType baseFormatType;
			TopFormatType topFormatType;
			for (;;)
			{
				switch (0)
				{
				default:
					for (;;)
					{
						int num2 = 10;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_01D9;
							case 1:
								goto IL_01D9;
							case 2:
								num2 = 0;
								continue;
							case 3:
								num2 = 9;
								continue;
							case 4:
								goto IL_01D9;
							case 5:
								goto IL_01D9;
							case 6:
								goto IL_01D9;
							case 7:
								goto IL_01D9;
							case 8:
								goto IL_01D4;
							case 9:
								goto IL_00EF;
							case 10:
								switch (A_0)
								{
								case ExcelChartType.CylinderClustered:
								case ExcelChartType.ConeClustered:
								case ExcelChartType.PyramidClustered:
									this.ᜆ(ExcelChartType.Column3DClustered);
									num2 = 5;
									continue;
								case ExcelChartType.CylinderStacked:
								case ExcelChartType.ConeStacked:
								case ExcelChartType.PyramidStacked:
									this.ᜅ(ExcelChartType.Column3DStacked);
									num2 = 4;
									continue;
								case ExcelChartType.Cylinder100PercentStacked:
								case ExcelChartType.Cone100PercentStacked:
								case ExcelChartType.Pyramid100PercentStacked:
									this.ᜅ(ExcelChartType.Column3D100PercentStacked);
									num2 = 6;
									continue;
								case ExcelChartType.CylinderBarClustered:
								case ExcelChartType.ConeBarClustered:
								case ExcelChartType.PyramidBarClustered:
									this.ᜆ(ExcelChartType.Bar3DClustered);
									num2 = 7;
									continue;
								case ExcelChartType.CylinderBarStacked:
								case ExcelChartType.ConeBarStacked:
								case ExcelChartType.PyramidBarStacked:
									this.ᜅ(ExcelChartType.Bar3DStacked);
									num2 = 14;
									continue;
								case ExcelChartType.CylinderBar100PercentStacked:
								case ExcelChartType.ConeBar100PercentStacked:
								case ExcelChartType.PyramidBar100PercentStacked:
									this.ᜅ(ExcelChartType.Bar3D100PercentStacked);
									if (true)
									{
									}
									num2 = 13;
									continue;
								case ExcelChartType.Cylinder3DClustered:
								case ExcelChartType.Cone3DClustered:
								case ExcelChartType.Pyramid3DClustered:
									this.ᜆ(ExcelChartType.Column3D);
									num2 = 1;
									continue;
								default:
									num2 = 2;
									continue;
								}
								break;
							case 11:
								switch (A_0)
								{
								case ExcelChartType.CylinderClustered:
								case ExcelChartType.CylinderStacked:
								case ExcelChartType.Cylinder100PercentStacked:
								case ExcelChartType.CylinderBarClustered:
								case ExcelChartType.CylinderBarStacked:
								case ExcelChartType.CylinderBar100PercentStacked:
								case ExcelChartType.Cylinder3DClustered:
									baseFormatType = BaseFormatType.Circle;
									topFormatType = TopFormatType.Straight;
									num2 = 8;
									continue;
								case ExcelChartType.ConeClustered:
								case ExcelChartType.ConeStacked:
								case ExcelChartType.Cone100PercentStacked:
								case ExcelChartType.ConeBarClustered:
								case ExcelChartType.ConeBarStacked:
								case ExcelChartType.ConeBar100PercentStacked:
								case ExcelChartType.Cone3DClustered:
									baseFormatType = BaseFormatType.Circle;
									topFormatType = TopFormatType.Sharp;
									num2 = 15;
									continue;
								case ExcelChartType.PyramidClustered:
								case ExcelChartType.PyramidStacked:
								case ExcelChartType.Pyramid100PercentStacked:
								case ExcelChartType.PyramidBarClustered:
								case ExcelChartType.PyramidBarStacked:
								case ExcelChartType.PyramidBar100PercentStacked:
								case ExcelChartType.Pyramid3DClustered:
									baseFormatType = BaseFormatType.Rectangle;
									topFormatType = TopFormatType.Sharp;
									num2 = 12;
									continue;
								default:
									num2 = 3;
									continue;
								}
								break;
							case 12:
								goto IL_014D;
							case 13:
								goto IL_01D9;
							case 14:
								goto IL_01D9;
							case 15:
								goto IL_0178;
							}
							break;
							IL_01D9:
							num2 = 11;
						}
					}
					IL_00EF:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0105;
					}
					break;
				}
			}
			IL_0105:
			if (false)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("䨽㤿㉁⅃", num));
			IL_014D:
			IL_0178:
			IL_01D4:
			this.\u171B.Series.ᜀ(baseFormatType, topFormatType);
			this.SerieDataFormat.BarType = baseFormatType;
			this.SerieDataFormat.BarTopType = topFormatType;
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x000DD33C File Offset: 0x000DC33C
		public object Clone(object parent)
		{
			XlsChartFormat xlsChartFormat;
			for (;;)
			{
				xlsChartFormat = (XlsChartFormat)base.MemberwiseClone();
				xlsChartFormat.SetParent(parent);
				xlsChartFormat.\u1715();
				xlsChartFormat.ᜑ = (spr᪘)spr\u1CD3.ᜀ(this.ᜑ);
				xlsChartFormat.\u1712 = (BiffRecordRaw)spr\u1CD3.ᜀ(this.\u1712);
				xlsChartFormat.\u1713 = (spr\u2272)spr\u1CD3.ᜀ(this.\u1713);
				xlsChartFormat.\u1714 = (spr\u1CE1)spr\u1CD3.ᜀ(this.\u1714);
				xlsChartFormat.\u1715 = (sprᨻ)spr\u1CD3.ᜀ(this.\u1715);
				xlsChartFormat.\u1716 = (spr\u233F)spr\u1CD3.ᜀ(this.\u1716);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_01E5;
					case 1:
						xlsChartFormat.\u1717 = this.\u1717.Clone(xlsChartFormat);
						num = 9;
						continue;
					case 2:
						if (this.\u1717 != null)
						{
							num = 1;
							continue;
						}
						return xlsChartFormat;
					case 3:
						goto IL_00E0;
					case 4:
						xlsChartFormat.\u1719 = this.\u1719.Clone(xlsChartFormat);
						num = 0;
						continue;
					case 5:
						goto IL_0122;
					case 6:
						if (this.\u1718 != null)
						{
							num = 11;
							continue;
						}
						goto IL_0122;
					case 7:
						if (true)
						{
						}
						xlsChartFormat.\u171D = this.\u171D.Clone(xlsChartFormat);
						num = 8;
						continue;
					case 8:
						goto IL_0145;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E0;
						default:
							goto IL_01B1;
						}
						break;
					case 10:
						if (this.\u1719 != null)
						{
							num = 4;
							continue;
						}
						goto IL_01E5;
					case 11:
						xlsChartFormat.\u1718 = this.\u1718.Clone(xlsChartFormat);
						num = 5;
						continue;
					}
					break;
					IL_00E0:
					if (this.\u171D != null)
					{
						num = 7;
						continue;
					}
					goto IL_0145;
					IL_0122:
					num = 10;
					continue;
					IL_0145:
					xlsChartFormat.\u171A = (spr\u2274)spr\u1CD3.ᜀ(this.\u171A);
					num = 6;
					continue;
					IL_01E5:
					num = 2;
				}
			}
			IL_01B1:
			if (false)
			{
			}
			return xlsChartFormat;
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x000DD574 File Offset: 0x000DC574
		public static bool operator ==(XlsChartFormat format1, XlsChartFormat format2)
		{
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
				{
					int num = 17;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (spr\u2274.ᜁ(format1.\u171A, format2.\u171A))
							{
								num = 7;
								continue;
							}
							return false;
						case 1:
							if (format1.ᜑ.ᜀ(format2.ᜑ))
							{
								num = 6;
								continue;
							}
							return false;
						case 2:
							return true;
						case 3:
						{
							if (format1.\u1712.TypeCode != format2.\u1712.TypeCode)
							{
								num = 4;
								continue;
							}
							int storeSize = format1.\u1712.GetStoreSize(ExcelVersion.Version97to2003);
							int storeSize2 = format1.\u1712.GetStoreSize(ExcelVersion.Version97to2003);
							num = 10;
							continue;
						}
						case 4:
							return false;
						case 5:
							if (true)
							{
							}
							num = 1;
							continue;
						case 6:
							num = 14;
							continue;
						case 7:
							num = 9;
							continue;
						case 8:
							num = 18;
							continue;
						case 9:
							if (spr\u233F.ᜁ(format1.\u1716, format2.\u1716))
							{
								num = 13;
								continue;
							}
							return false;
						case 10:
						{
							int storeSize;
							int storeSize2;
							if (storeSize != storeSize2)
							{
								num = 20;
								continue;
							}
							spr\u24E5 spr_u24E = new spr\u24E5(new byte[storeSize]);
							format1.\u1712.InfillInternalData(spr_u24E, 0, ExcelVersion.Version97to2003);
							spr\u24E5 spr_u24E2 = new spr\u24E5(new byte[storeSize2]);
							format2.\u1712.InfillInternalData(spr_u24E2, 0, ExcelVersion.Version97to2003);
							num = 12;
							continue;
						}
						case 11:
							if (!object.Equals(format1, null))
							{
								num = 19;
								continue;
							}
							return false;
						case 12:
						{
							spr\u24E5 spr_u24E;
							spr\u24E5 spr_u24E2;
							if (BiffRecordRaw.CompareArrays(spr_u24E.ᜅ(), spr_u24E2.ᜅ()))
							{
								num = 5;
								continue;
							}
							return false;
						}
						case 13:
							goto IL_0203;
						case 14:
							if (!spr\u2272.ᜁ(format1.\u1713, format2.\u1713))
							{
								return false;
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
								num = 21;
								continue;
							}
							break;
						case 15:
							if (object.Equals(format2, null))
							{
								num = 16;
								continue;
							}
							num = 3;
							continue;
						case 16:
							goto IL_01D0;
						case 18:
							if (object.Equals(format2, null))
							{
								num = 2;
								continue;
							}
							goto IL_00CB;
						case 19:
							num = 15;
							continue;
						case 20:
							return false;
						case 21:
							num = 0;
							continue;
						}
						if (object.Equals(format1, null))
						{
							num = 8;
							continue;
						}
						IL_00CB:
						num = 11;
					}
					break;
				}
				}
			}
			IL_01D0:
			return false;
			IL_0203:
			return sprᨻ.ᜁ(format1.\u1715, format2.\u1715);
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x000DD874 File Offset: 0x000DC874
		public static bool operator !=(XlsChartFormat format1, XlsChartFormat format2)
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
			return !(format1 == format2);
		}

		// Token: 0x04000F67 RID: 3943
		internal const int ᜀ = -65436;

		// Token: 0x04000F68 RID: 3944
		private const int ᜁ = 65533;

		// Token: 0x04000F69 RID: 3945
		internal const string ᜂ = "Column";

		// Token: 0x04000F6A RID: 3946
		private long[] \u2460\u0080\u008A\u00A8;

		// Token: 0x04000F6B RID: 3947
		internal const string ᜃ = "Bar";

		// Token: 0x04000F6C RID: 3948
		internal const string ᜄ = "Line";

		// Token: 0x04000F6D RID: 3949
		internal const string ᜅ = "Pie";

		// Token: 0x04000F6E RID: 3950
		internal const string ᜆ = "Scatter";

		// Token: 0x04000F6F RID: 3951
		internal const string ᜇ = "Area";

		// Token: 0x04000F70 RID: 3952
		internal const string ᜈ = "Doughnut";

		// Token: 0x04000F71 RID: 3953
		internal const string ᜉ = "Radar";

		// Token: 0x04000F72 RID: 3954
		internal const string ᜊ = "Surface";

		// Token: 0x04000F73 RID: 3955
		internal const string ᜋ = "Bubble";

		// Token: 0x04000F74 RID: 3956
		internal const string ᜌ = "Stock";

		// Token: 0x04000F75 RID: 3957
		internal const string ᜍ = "Cylinder";

		// Token: 0x04000F76 RID: 3958
		internal const string ᜎ = "Cone";

		// Token: 0x04000F77 RID: 3959
		private string[] \u2609\u0081\u0094\u00A8;

		// Token: 0x04000F78 RID: 3960
		internal const string ᜏ = "Pyramid";

		// Token: 0x04000F79 RID: 3961
		internal const string ᜐ = "Combination";

		// Token: 0x04000F7A RID: 3962
		private spr᪘ ᜑ;

		// Token: 0x04000F7B RID: 3963
		private BiffRecordRaw \u1712;

		// Token: 0x04000F7C RID: 3964
		private spr\u2272 \u1713;

		// Token: 0x04000F7D RID: 3965
		private spr\u1CE1 \u1714;

		// Token: 0x04000F7E RID: 3966
		private sprᨻ \u1715;

		// Token: 0x04000F7F RID: 3967
		private spr\u233F \u1716;

		// Token: 0x04000F80 RID: 3968
		private XlsChartSerieDataFormat \u1717;

		// Token: 0x04000F81 RID: 3969
		private XlsChartDropBar \u1718;

		// Token: 0x04000F82 RID: 3970
		private XlsChartDropBar \u1719;

		// Token: 0x04000F83 RID: 3971
		private spr\u2274 \u171A;

		// Token: 0x04000F84 RID: 3972
		private XlsChart \u171B;

		// Token: 0x04000F85 RID: 3973
		private sprᾹ \u171C;

		// Token: 0x04000F86 RID: 3974
		private XlsChartBorder \u171D;
	}
}
