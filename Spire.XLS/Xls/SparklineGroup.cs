using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls
{
	// Token: 0x0200015E RID: 350
	public class SparklineGroup : List<ISparklines>, ISparklineGroup
	{
		/// <summary>
		/// Indicates whether to show the sparkline horizontal axis. The horizontal axis appears if the sparkline has data that crosses the zero axis.
		/// </summary>
		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x0009E404 File Offset: 0x0009D404
		// (set) Token: 0x06000F99 RID: 3993 RVA: 0x0009E448 File Offset: 0x0009D448
		public bool ShowHorizontalAxis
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
		/// Indicates whether to show data in hidden rows and columns.
		/// </summary>
		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x0009E48C File Offset: 0x0009D48C
		// (set) Token: 0x06000F9B RID: 3995 RVA: 0x0009E4D0 File Offset: 0x0009D4D0
		public bool IsDisplayHidden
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

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x0009E514 File Offset: 0x0009D514
		// (set) Token: 0x06000F9D RID: 3997 RVA: 0x0009E558 File Offset: 0x0009D558
		public bool PlotRightToLeft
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
		/// Indicates whether to highlight the first point of data in the sparkline group. 
		/// </summary>
		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x0009E59C File Offset: 0x0009D59C
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x0009E5E0 File Offset: 0x0009D5E0
		public bool ShowFirstPoint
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
		/// Indicates whether to highlight the last point of data in the sparkline group. 
		/// </summary>
		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x0009E624 File Offset: 0x0009D624
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x0009E668 File Offset: 0x0009D668
		public bool ShowLastPoint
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Indicates whether to highlight the lowest points of data in the sparkline group.
		/// </summary>
		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x0009E6AC File Offset: 0x0009D6AC
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x0009E6F0 File Offset: 0x0009D6F0
		public bool ShowLowPoint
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
				return this.ᜅ;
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

		/// <summary>
		///             Indicates whether to highlight the highest points of data in the sparkline group. 
		/// </summary>
		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0009E734 File Offset: 0x0009D734
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x0009E778 File Offset: 0x0009D778
		public bool ShowHighPoint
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

		/// <summary>
		/// Indicates whether to highlight the negative values on the sparkline group with a different color or marker.
		/// </summary>
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x0009E7BC File Offset: 0x0009D7BC
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x0009E800 File Offset: 0x0009D800
		public bool ShowNegativePoint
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Indicates whether to highlight each point in each line sparkline in the sparkline group.  
		/// </summary>
		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x0009E844 File Offset: 0x0009D844
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x0009E888 File Offset: 0x0009D888
		public bool ShowMarkers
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
				int num = 10;
				int num2 = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_009B;
					case 1:
						num2 = 3;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006A;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 3:
						if (!this.\u1718.Loading)
						{
							num2 = 0;
							continue;
						}
						goto IL_009D;
					}
					if (this.\u1715 == SparklineType.Line)
					{
						goto IL_009D;
					}
					num2 = 1;
				}
				IL_006A:
				throw new NotSupportedException(RecordTableEnumerator.b("ᐿ⩁⅃晅ᭇ㩉ⵋ㱍㭏㹑㵓㡕㵗穙⡛❝\u105fݡ䑣ե१ѩ䱫mὯٱ味ᑵᵷ婹\u0f7b\u0b7d\uf07f\uf281\ueb83\uf485ﲇ\uef89\ue88bꂍ", num));
				IL_009B:
				goto IL_006A;
				IL_009D:
				this.ᜈ = value;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000FAA RID: 4010 RVA: 0x0009E93C File Offset: 0x0009D93C
		// (set) Token: 0x06000FAB RID: 4011 RVA: 0x0009E9C0 File Offset: 0x0009D9C0
		internal spr\u20BB VerticalAxisMaximum
		{
			get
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
							this.\u1713 = new spr\u2307();
							num = 2;
							continue;
						case 2:
							goto IL_0067;
						}
						if (this.\u1713 != null)
						{
							goto IL_0069;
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
							num = 1;
							break;
						}
					}
				}
				IL_0067:
				IL_0069:
				if (true)
				{
				}
				return this.\u1713;
			}
			set
			{
				for (;;)
				{
					IL_0000:
					int num = 1;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							return;
						case 2:
							this.\u1713 = value;
							num = 0;
							continue;
						}
						if (value == null)
						{
							return;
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
			}
		}

		/// <summary>
		/// Gets and sets the custom maximum value for the vertical axis. 
		/// </summary>
		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000FAC RID: 4012 RVA: 0x0009EA38 File Offset: 0x0009DA38
		// (set) Token: 0x06000FAD RID: 4013 RVA: 0x0009EA80 File Offset: 0x0009DA80
		public double VerticalAxisMaxValue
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
				return this.VerticalAxisMaximum.ᜀ();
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
				this.VerticalAxisMaximum.ᜀ(value);
			}
		}

		/// <summary>
		/// Represents the vertical axis maximum value type. 
		/// </summary>
		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000FAE RID: 4014 RVA: 0x0009EAC8 File Offset: 0x0009DAC8
		// (set) Token: 0x06000FAF RID: 4015 RVA: 0x0009EB10 File Offset: 0x0009DB10
		public SpartlineVerticalAxisType VerticalAxisMaxType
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
				return this.VerticalAxisMaximum.ᜁ();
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
				this.VerticalAxisMaximum.ᜀ(value);
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x0009EB58 File Offset: 0x0009DB58
		// (set) Token: 0x06000FB1 RID: 4017 RVA: 0x0009EBDC File Offset: 0x0009DBDC
		internal spr\u20BB VerticalAxisMinimum
		{
			get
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
							goto IL_0067;
						case 2:
							this.\u1714 = new spr\u2307();
							num = 1;
							continue;
						}
						if (this.\u1714 != null)
						{
							goto IL_0069;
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
				IL_0067:
				IL_0069:
				if (true)
				{
				}
				return this.\u1714;
			}
			set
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
							this.\u1714 = value;
							num = 1;
							continue;
						case 1:
							goto IL_005E;
						}
						if (value == null)
						{
							return;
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
				if (true)
				{
				}
			}
		}

		/// <summary>
		/// Gets and sets the custom minimum value for the vertical axis. 
		/// </summary>
		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x0009EC54 File Offset: 0x0009DC54
		// (set) Token: 0x06000FB3 RID: 4019 RVA: 0x0009EC9C File Offset: 0x0009DC9C
		public double VerticalAxisMinValue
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
				return this.VerticalAxisMinimum.ᜀ();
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
				this.VerticalAxisMinimum.ᜀ(value);
			}
		}

		/// <summary>
		/// Represents the vertical axis minimum value type. 
		/// </summary>
		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x0009ECE4 File Offset: 0x0009DCE4
		// (set) Token: 0x06000FB5 RID: 4021 RVA: 0x0009ED2C File Offset: 0x0009DD2C
		public SpartlineVerticalAxisType VerticalAxisMinValueType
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
				return this.VerticalAxisMinimum.ᜁ();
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
				this.VerticalAxisMinimum.ᜀ(value);
			}
		}

		/// <summary>
		/// Indicates the sparkline type of the sparkline group.
		/// </summary>
		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x0009ED74 File Offset: 0x0009DD74
		// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x0009EDB8 File Offset: 0x0009DDB8
		public SparklineType SparklineType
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
				return this.\u1715;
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
				this.\u1715 = value;
			}
		}

		/// <summary>
		/// Indicates wheter represents the horizontal axis type as Dateaxis.
		/// </summary>
		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0009EDFC File Offset: 0x0009DDFC
		// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x0009EE40 File Offset: 0x0009DE40
		public bool IsHorizontalDateAxis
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

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x0009EE84 File Offset: 0x0009DE84
		// (set) Token: 0x06000FBB RID: 4027 RVA: 0x0009EEC8 File Offset: 0x0009DEC8
		public SparklineEmptyCells EmptyCellsType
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
				return this.\u1716;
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
				this.\u1716 = value;
			}
		}

		/// <summary>
		/// Represents the range that contains the date values for the sparkline data.
		/// </summary>
		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000FBC RID: 4028 RVA: 0x0009EF0C File Offset: 0x0009DF0C
		// (set) Token: 0x06000FBD RID: 4029 RVA: 0x0009EF50 File Offset: 0x0009DF50
		public CellRange HorizontalDateAxisRange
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
				return this.\u1717;
			}
			set
			{
				int num = 3;
				if (true)
				{
				}
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_009B:
					if (value.Columns.Length == 1)
					{
						goto IL_00D3;
					}
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (value.Rows.Length != 1)
						{
							num2 = 5;
							continue;
						}
						goto IL_00D3;
					case 2:
						goto IL_00AE;
					case 3:
						goto IL_009B;
					case 4:
						num2 = 1;
						continue;
					case 5:
						num2 = 3;
						continue;
					}
					if (!this.IsHorizontalDateAxis)
					{
						break;
					}
					num2 = 4;
				}
				IL_0067:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("紸娺䤼帾ፀ≂⭄⁆ⱈ", num), RecordTableEnumerator.b("洸区堼Ἶ≀♂⥄⭆㩈歊ⱌ㵎㑐獒㭔㡖ⵘ筚㑜ㅞ䅠ᝢ\u0d64ɦ䥨ᡪ౬ɮᑰ卲ᙴᡶᕸ\u0e7aၼᅾꆀ\uec82\uf784Ꞇﮈ\ue48a戴ꆎ", num));
				IL_00AE:
				goto IL_0067;
				IL_00D3:
				this.\u1717 = value;
			}
		}

		/// <summary>
		/// Gets and sets the color of the horizontal axis in the sparkline group.
		/// </summary>
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000FBE RID: 4030 RVA: 0x0009F038 File Offset: 0x0009E038
		// (set) Token: 0x06000FBF RID: 4031 RVA: 0x0009F07C File Offset: 0x0009E07C
		public Color HorizontalAxisColor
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
				for (;;)
				{
					IL_0000:
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_0068;
						case 2:
							this.ShowHorizontalAxis = true;
							num = 1;
							continue;
						}
						if (this.\u1718.Loading)
						{
							goto IL_0072;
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
				IL_0068:
				if (true)
				{
				}
				IL_0072:
				this.ᜊ = value;
			}
		}

		/// <summary>
		/// Gets and sets the color of the first point of data in the sparkline group. 
		/// </summary>
		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x0009F104 File Offset: 0x0009E104
		// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x0009F148 File Offset: 0x0009E148
		public Color FirstPointColor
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
				for (;;)
				{
					IL_0000:
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.ShowFirstPoint = true;
							num = 2;
							continue;
						case 2:
							goto IL_0070;
						}
						if (this.\u1718.Loading)
						{
							goto IL_0072;
						}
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
							num = 0;
							break;
						}
					}
				}
				IL_0070:
				IL_0072:
				this.ᜋ = value;
			}
		}

		/// <summary>
		/// Gets and sets the color of the highest points of data in the sparkline group. 
		/// </summary>
		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x0009F1D0 File Offset: 0x0009E1D0
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x0009F214 File Offset: 0x0009E214
		public Color HighPointColor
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
				for (;;)
				{
					IL_0000:
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_0070;
						case 2:
							this.ShowHighPoint = true;
							num = 1;
							continue;
						}
						if (this.\u1718.Loading)
						{
							goto IL_0072;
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
							if (true)
							{
							}
							num = 2;
							break;
						}
					}
				}
				IL_0070:
				IL_0072:
				this.ᜌ = value;
			}
		}

		/// <summary>
		/// Gets and sets the color of the last point of data in the sparkline group.
		/// </summary>
		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x0009F29C File Offset: 0x0009E29C
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x0009F2E0 File Offset: 0x0009E2E0
		public Color LastPointColor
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
				return this.ᜍ;
			}
			set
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
							this.ShowLastPoint = true;
							num = 1;
							continue;
						case 1:
							goto IL_0070;
						}
						if (this.\u1718.Loading)
						{
							goto IL_0072;
						}
						if (true)
						{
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
				IL_0070:
				IL_0072:
				this.ᜍ = value;
			}
		}

		/// <summary>
		/// Gets and sets the line weight in each line sparkline in the sparkline group, in the unit of points. 
		/// </summary>
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x0009F368 File Offset: 0x0009E368
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x0009F3AC File Offset: 0x0009E3AC
		public double LineWeight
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
				return this.ᜎ;
			}
			set
			{
				int num = 6;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_009F:
					if (this.SparklineType == SparklineType.Line)
					{
						goto IL_00D6;
					}
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B0;
					case 2:
						goto IL_009F;
					case 3:
						if (value > 1584.0)
						{
							num2 = 5;
							continue;
						}
						goto IL_00D6;
					case 4:
						num2 = 3;
						continue;
					case 5:
						goto IL_0097;
					}
					if (value >= 0.0)
					{
						num2 = 4;
						continue;
					}
					IL_0097:
					num2 = 2;
				}
				IL_00B0:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("瀻圽⸿❁ፃ⍅ⅇⵉ\u244b㩍", num), RecordTableEnumerator.b("栻嘽┿扁ቃ❅⑇㽉⥋㵍灏⅑㱓㥕ⵗ㙙㡛繝ɟݡ䑣ѥ൧ṩ\u1b6b୭ᕯᱱ味䙵塷᭹ቻ\u1a7dꁿ뎁놃뺅벇", num));
				IL_00D6:
				this.ᜎ = value;
			}
		}

		/// <summary>
		/// Gets and sets the color of the lowest points of data in the sparkline group.
		/// </summary>
		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x0009F498 File Offset: 0x0009E498
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x0009F4DC File Offset: 0x0009E4DC
		public Color LowPointColor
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
				return this.ᜏ;
			}
			set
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
							if (true)
							{
							}
							this.ShowLowPoint = true;
							num = 1;
							continue;
						case 1:
							goto IL_0070;
						}
						if (this.\u1718.Loading)
						{
							goto IL_0072;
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
				IL_0070:
				IL_0072:
				this.ᜏ = value;
			}
		}

		/// <summary>
		///             Gets and sets the color of points in each line sparkline in the sparkline group.
		/// </summary>
		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x0009F564 File Offset: 0x0009E564
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x0009F5A8 File Offset: 0x0009E5A8
		public Color MarkersColor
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
				return this.ᜐ;
			}
			set
			{
				int num = 11;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						if (!this.\u1718.Loading)
						{
							goto IL_0081;
						}
						goto IL_00E2;
					case 1:
						goto IL_00CC;
					case 2:
						this.ShowMarkers = true;
						num2 = 5;
						continue;
					case 3:
						if (!this.\u1718.Loading)
						{
							num2 = 1;
							continue;
						}
						goto IL_0064;
					case 4:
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
					case 5:
						goto IL_00E0;
					case 6:
						num2 = 3;
						continue;
					}
					if (this.SparklineType != SparklineType.Line)
					{
						num2 = 6;
						continue;
					}
					IL_0064:
					num2 = 0;
					continue;
					IL_0081:
					num2 = 2;
				}
				IL_00CC:
				throw new NotSupportedException(RecordTableEnumerator.b("ࡀ㝂敄⹆㩈歊⍌⁎═獒♔≖⥘⭚㉜ⵞᕠ٢Ť䝦ཨѪὬ佮հ\u1b72\u1074坶㩸\u0e7a\u0f7cൾ\ue480\ued82\uf184Ꞇ\uda88ﮊ\uec8cﶎ敖ﾒﲔ練ﲘ쾚\ue49c\uef9e쒠", num));
				IL_00E0:
				IL_00E2:
				this.ᜐ = value;
			}
		}

		/// <summary>
		/// Gets and sets the color of the negative values on the sparkline group.
		/// </summary>
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x0009F6A0 File Offset: 0x0009E6A0
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x0009F6E4 File Offset: 0x0009E6E4
		public Color NegativePointColor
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
				return this.ᜑ;
			}
			set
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
							goto IL_0068;
						case 1:
							this.ShowNegativePoint = true;
							num = 0;
							continue;
						}
						if (this.\u1718.Loading)
						{
							goto IL_006A;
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
							num = 1;
							break;
						}
					}
				}
				IL_0068:
				IL_006A:
				if (true)
				{
				}
				this.ᜑ = value;
			}
		}

		/// <summary>
		/// Gets and sets the color of the sparklines in the sparkline group. 
		/// </summary>
		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x0009F76C File Offset: 0x0009E76C
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x0009F7B0 File Offset: 0x0009E7B0
		public Color SparklineColor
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
				return this.\u1712;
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
				this.\u1712 = value;
			}
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0009F7F4 File Offset: 0x0009E7F4
		internal SparklineGroup(XlsWorkbook A_0)
		{
			int num = 5;
			this.ᜊ = spr\u1D39.ᜀ;
			this.ᜋ = spr\u1D39.ᜀ;
			this.ᜌ = spr\u1D39.ᜀ;
			this.ᜍ = spr\u1D39.ᜀ;
			this.ᜎ = 0.75;
			this.ᜏ = spr\u1D39.ᜀ;
			this.ᜐ = spr\u1D39.ᜀ;
			this.ᜑ = spr\u1D39.ᜀ;
			this.\u1712 = spr\u1D39.ᜀ;
			this.\u1715 = SparklineType.Line;
			this.\u1716 = SparklineEmptyCells.Zero;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("夺刼倾⩀", num));
			}
			this.\u1718 = A_0;
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0009F8A8 File Offset: 0x0009E8A8
		public SparklineCollection Add()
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
			SparklineCollection sparklineCollection = new SparklineCollection();
			sparklineCollection.ᜀ = this;
			base.Add(sparklineCollection);
			return sparklineCollection;
		}

		// Token: 0x04000DAB RID: 3499
		private bool ᜀ;

		// Token: 0x04000DAC RID: 3500
		private bool ᜁ;

		// Token: 0x04000DAD RID: 3501
		private bool ᜂ;

		// Token: 0x04000DAE RID: 3502
		private bool ᜃ;

		// Token: 0x04000DAF RID: 3503
		private bool ᜄ;

		// Token: 0x04000DB0 RID: 3504
		private bool ᜅ;

		// Token: 0x04000DB1 RID: 3505
		private bool ᜆ;

		// Token: 0x04000DB2 RID: 3506
		private bool ᜇ;

		// Token: 0x04000DB3 RID: 3507
		private bool ᜈ;

		// Token: 0x04000DB4 RID: 3508
		private bool ᜉ;

		// Token: 0x04000DB5 RID: 3509
		private Color ᜊ;

		// Token: 0x04000DB6 RID: 3510
		private Color ᜋ;

		// Token: 0x04000DB7 RID: 3511
		private Color ᜌ;

		// Token: 0x04000DB8 RID: 3512
		private Color ᜍ;

		// Token: 0x04000DB9 RID: 3513
		private double ᜎ;

		// Token: 0x04000DBA RID: 3514
		private Color ᜏ;

		// Token: 0x04000DBB RID: 3515
		private Color ᜐ;

		// Token: 0x04000DBC RID: 3516
		private long[] \u2593\u0085\u00AF\u00AF;

		// Token: 0x04000DBD RID: 3517
		private Color ᜑ;

		// Token: 0x04000DBE RID: 3518
		private Color \u1712;

		// Token: 0x04000DBF RID: 3519
		private spr\u20BB \u1713;

		// Token: 0x04000DC0 RID: 3520
		private spr\u20BB \u1714;

		// Token: 0x04000DC1 RID: 3521
		private SparklineType \u1715;

		// Token: 0x04000DC2 RID: 3522
		private SparklineEmptyCells \u1716;

		// Token: 0x04000DC3 RID: 3523
		private CellRange \u1717;

		// Token: 0x04000DC4 RID: 3524
		private XlsWorkbook \u1718;
	}
}
