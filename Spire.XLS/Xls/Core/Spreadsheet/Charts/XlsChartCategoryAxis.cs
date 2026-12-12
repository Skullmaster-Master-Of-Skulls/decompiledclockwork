using System;
using System.Collections.Generic;
using Spire.Xls.Charts;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet.Charts
{
	// Token: 0x020001AD RID: 429
	public class XlsChartCategoryAxis : XlsChartValueAxis, IChartCategoryAxis
	{
		// Token: 0x0600170F RID: 5903 RVA: 0x000DEB7C File Offset: 0x000DDB7C
		internal XlsChartCategoryAxis(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			base.AxisId = (base.IsPrimary ? 59983360 : 62908672);
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x000DEBD4 File Offset: 0x000DDBD4
		internal XlsChartCategoryAxis(spr\u1DF5 A_0, object A_1, AxisType A_2)
			: this(A_0, A_1, A_2, true)
		{
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x000DEBEC File Offset: 0x000DDBEC
		internal XlsChartCategoryAxis(spr\u1DF5 A_0, object A_1, AxisType A_2, bool A_3)
			: base(A_0, A_1, A_2, A_3)
		{
			base.AxisId = (base.IsPrimary ? 59983360 : 62908672);
			if (!base.IsPrimary)
			{
				base.Visible = false;
			}
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x000DEC5C File Offset: 0x000DDC5C
		internal XlsChartCategoryAxis(spr\u1DF5 A_0, object A_1, IList<BiffRecordRaw> A_2, ref int A_3)
			: this(A_0, A_1, A_2, ref A_3, true)
		{
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x000DEC78 File Offset: 0x000DDC78
		internal XlsChartCategoryAxis(spr\u1DF5 A_0, object A_1, IList<BiffRecordRaw> A_2, ref int A_3, bool A_4)
			: base(A_0, A_1, A_2, ref A_3, A_4)
		{
			base.AxisId = (base.IsPrimary ? 59983360 : 62908672);
		}

		/// <summary>
		/// Value axis crosses at the far right category.
		/// </summary>
		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x000DECD4 File Offset: 0x000DDCD4
		// (set) Token: 0x06001715 RID: 5909 RVA: 0x000DED18 File Offset: 0x000DDD18
		public override bool IsMaxCross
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
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0085;
					case 2:
						base.IsMaxCross = value;
						num = 0;
						continue;
					case 3:
						goto IL_0074;
					}
					if (this.IsChartBubbleOrScatter)
					{
						if (true)
						{
						}
						num = 2;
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
							this.ᜄ.ᜁ(value);
							num = 3;
							break;
						}
					}
				}
				IL_0074:
				IL_0085:
				this.ᜈ = value;
			}
		}

		/// <summary>
		/// Represents the point on the axis another axis crosses it.
		/// </summary>
		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001716 RID: 5910 RVA: 0x000DEDB4 File Offset: 0x000DDDB4
		// (set) Token: 0x06001717 RID: 5911 RVA: 0x000DEE0C File Offset: 0x000DDE0C
		public double CrossingPoint
		{
			get
			{
				if (!this.IsChartBubbleOrScatter)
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
						return (double)this.ᜄ.ᜄ();
					}
				}
				return base.CrossesAt;
			}
			set
			{
				int num = 19;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0075;
					case 1:
						if (value < 1.0)
						{
							goto IL_004B;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0075;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						num2 = 0;
						continue;
					case 3:
						if (!base.ParentWorkbook.Loading)
						{
							num2 = 5;
							continue;
						}
						goto IL_00FC;
					case 4:
						goto IL_004B;
					case 5:
						goto IL_006B;
					case 6:
						goto IL_0049;
					}
					if (this.IsChartBubbleOrScatter)
					{
						num2 = 6;
						continue;
					}
					num2 = 1;
					continue;
					IL_004B:
					num2 = 3;
					continue;
					IL_0075:
					if (value <= 31999.0)
					{
						goto IL_00FC;
					}
					num2 = 4;
				}
				IL_0049:
				base.CrossesAt = value;
				return;
				IL_006B:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0f48⑊㽌潎㉐♒❔╖㱘㕚⥜罞ɠ\u0b62Ѥᕦᵨ䭪ᥬ᙮Űᙲ啴Ŷᡸ\u177aᑼ᭾ꆀ\ued82\uf084\uea86\ueb88\uee8aﾌ꾎ﲐ\ue692\ue694\ue396릘連\uf89c뾞쎠욢톤킦첨캪쎬辮肰鎲솴\ud8b6馸袺貼蚾\uf8c0", num));
				IL_00FC:
				this.ᜄ.ᜁ((ushort)value);
				this.IsAutoCross = false;
			}
		}

		/// <summary>
		/// Frequency of labels.
		/// </summary>
		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x000DEF2C File Offset: 0x000DDF2C
		// (set) Token: 0x06001719 RID: 5913 RVA: 0x000DEF70 File Offset: 0x000DDF70
		public int LabelFrequency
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
				return this.TickLabelSpacing;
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
				this.TickLabelSpacing = value;
			}
		}

		/// <summary>
		/// Represents the number of categories or series between tick-mark labels.
		/// </summary>
		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x0600171A RID: 5914 RVA: 0x000DEFB4 File Offset: 0x000DDFB4
		// (set) Token: 0x0600171B RID: 5915 RVA: 0x000DEFFC File Offset: 0x000DDFFC
		public int TickLabelSpacing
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
				return (int)this.ᜄ.ᜃ();
			}
			set
			{
				int num = 15;
				if (value < 0)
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
						throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ᅄ⹆⩈⁊Ō⹎㍐㙒㥔і⥘㩚㹜㙞འѢ", num), RecordTableEnumerator.b("ᅄ⹆⩈⁊Ō⹎㍐㙒㥔і⥘㩚㹜㙞འѢ䕤Ѧࡨժ\u036cnհ卲\u1774ቶ奸\u177a\u187c౾\uf280ꎂ\uf184\uef86\ue888\ue58a권뾎", num));
					}
				}
				this.ᜄ.ᜂ((ushort)value);
				base.AutoTickLabelSpacing = false;
			}
		}

		/// <summary>
		/// Frequency of tick marks.
		/// </summary>
		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x0600171C RID: 5916 RVA: 0x000DF07C File Offset: 0x000DE07C
		// (set) Token: 0x0600171D RID: 5917 RVA: 0x000DF0C0 File Offset: 0x000DE0C0
		public int TickMarksFrequency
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
				return this.TickMarkSpacing;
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
				this.TickMarkSpacing = value;
				base.AutoTickMarkSpacing = false;
			}
		}

		/// <summary>
		/// Represents the number of categories or series between tick marks.
		/// </summary>
		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x0600171E RID: 5918 RVA: 0x000DF10C File Offset: 0x000DE10C
		// (set) Token: 0x0600171F RID: 5919 RVA: 0x000DF154 File Offset: 0x000DE154
		public int TickMarkSpacing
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
				return (int)this.ᜄ.ᜅ();
			}
			set
			{
				int num = 19;
				if (value < 0)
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
						throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㽈⩊⅌㩎㑐", num), RecordTableEnumerator.b("Ὀ⩊⅌㩎㑐獒㙔㙖㝘㕚㉜⭞䅠Ţd䝦ը\u0e6aṬᱮ兰ݲᵴᙶ\u1778孺䵼", num));
					}
				}
				base.AutoTickMarkSpacing = false;
				this.ᜄ.ᜀ((ushort)value);
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001720 RID: 5920 RVA: 0x000DF1D4 File Offset: 0x000DE1D4
		protected override ObjectTextLinkType TextLinkType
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
				return ObjectTextLinkType.XAxis;
			}
		}

		/// <summary>
		/// True if the value axis crosses the category axis between categories
		/// </summary>
		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x000DF210 File Offset: 0x000DE210
		// (set) Token: 0x06001722 RID: 5922 RVA: 0x000DF258 File Offset: 0x000DE258
		public bool AxisBetweenCategories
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
				return this.CatserRecord.ᜂ();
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
				this.CatserRecord.ᜂ(value);
			}
		}

		/// <summary>
		/// Categories in reverse order.
		/// </summary>
		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06001723 RID: 5923 RVA: 0x000DF2A0 File Offset: 0x000DE2A0
		// (set) Token: 0x06001724 RID: 5924 RVA: 0x000DF2F8 File Offset: 0x000DE2F8
		public override bool IsReverseOrder
		{
			get
			{
				if (true)
				{
				}
				if (this.IsChartBubbleOrScatter)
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
						return base.IsReverseOrder;
					}
				}
				return this.CatserRecord.ᜀ();
			}
			set
			{
				if (this.IsChartBubbleOrScatter)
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
						base.IsReverseOrder = value;
						return;
					}
				}
				this.CatserRecord.ᜀ(value);
				base.IsReverseOrder = value;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001725 RID: 5925 RVA: 0x000DF358 File Offset: 0x000DE358
		// (set) Token: 0x06001726 RID: 5926 RVA: 0x000DF3AC File Offset: 0x000DE3AC
		public IXLSRange CategoryLabels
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
				return base.ParentXlsChart.Series[0].CategoryLabels;
			}
			set
			{
				for (;;)
				{
					XlsChartSeries xlsChartSeries = base.ParentXlsChart.Series;
					int num = 0;
					int count = xlsChartSeries.Count;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0037;
						case 1:
							goto IL_0071;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (num >= count)
								{
									num2 = 1;
									continue;
								}
								xlsChartSeries[num].CategoryLabels = value;
								num++;
								num2 = 0;
								continue;
							}
							break;
						case 3:
							goto IL_0037;
						}
						break;
						IL_0037:
						num2 = 2;
					}
				}
				IL_0071:
				if (true)
				{
				}
			}
		}

		/// <summary>
		/// Entered directly category labels for the chart.
		/// </summary>
		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x000DF454 File Offset: 0x000DE454
		// (set) Token: 0x06001728 RID: 5928 RVA: 0x000DF4A8 File Offset: 0x000DE4A8
		public object[] EnteredDirectlyCategoryLabels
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
				return base.ParentXlsChart.Series[0].EnteredDirectlyCategoryLabels;
			}
			set
			{
				for (;;)
				{
					XlsChartSeries xlsChartSeries = base.ParentXlsChart.Series;
					int num = 0;
					int count = xlsChartSeries.Count;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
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
								if (num >= count)
								{
									num2 = 1;
									continue;
								}
								xlsChartSeries[num].EnteredDirectlyCategoryLabels = value;
								num++;
								num2 = 3;
								continue;
							}
							break;
						case 1:
							return;
						case 2:
							goto IL_0037;
						case 3:
							goto IL_0037;
						}
						break;
						IL_0037:
						num2 = 0;
					}
				}
			}
		}

		/// <summary>
		/// Represents axis category type.
		/// </summary>
		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001729 RID: 5929 RVA: 0x000DF550 File Offset: 0x000DE550
		// (set) Token: 0x0600172A RID: 5930 RVA: 0x000DF594 File Offset: 0x000DE594
		public CategoryType CategoryType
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
				return this.ᜆ;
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
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Represents distance between the labels and axis line.
		/// The value can be from 0 through 1000.
		/// </summary>
		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x000DF5D8 File Offset: 0x000DE5D8
		// (set) Token: 0x0600172C RID: 5932 RVA: 0x000DF61C File Offset: 0x000DE61C
		public int Offset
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
				return this.ᜇ;
			}
			set
			{
				int num = 12;
				int num2 = 3;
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
							if (false)
							{
							}
							if (value > 1000)
							{
								num2 = 2;
								continue;
							}
							goto IL_0081;
						}
						break;
					case 1:
						num2 = 0;
						continue;
					case 2:
						goto IL_007F;
					}
					if (value < 0)
					{
						break;
					}
					num2 = 1;
				}
				IL_0037:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ᙁⱃ⍅桇㱉ⵋ≍╏㝑瑓㕕㥗㑙籛㱝՟䉡ɣᑥݧݩ䱫幭偯ٱᱳѵ\u1777\u0f79᭻ᙽꁿ뎁뒃뚅뢇ꒉ", num));
				IL_007F:
				goto IL_0037;
				IL_0081:
				if (true)
				{
				}
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Represents base unit for the specified category axis.
		/// </summary>
		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x000DF6C4 File Offset: 0x000DE6C4
		// (set) Token: 0x0600172E RID: 5934 RVA: 0x000DF710 File Offset: 0x000DE710
		public ChartBaseUnitType BaseUnit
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
				this.ᜂ();
				return this.ᜅ.ᜅ();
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
				this.ᜂ();
				this.ᜅ.ᜁ(value);
				this.ᜅ.ᜀ(false);
			}
		}

		/// <summary>
		/// True if use automatic base units for the specified category axis.
		/// </summary>
		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x000DF76C File Offset: 0x000DE76C
		// (set) Token: 0x06001730 RID: 5936 RVA: 0x000DF7B8 File Offset: 0x000DE7B8
		public bool BaseUnitIsAuto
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
				this.ᜂ();
				return this.ᜅ.ᜎ();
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
				this.ᜂ();
				this.ᜅ.ᜀ(value);
			}
		}

		/// <summary>
		/// Automatic major selected.
		/// </summary>
		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x000DF808 File Offset: 0x000DE808
		// (set) Token: 0x06001732 RID: 5938 RVA: 0x000DF8A4 File Offset: 0x000DE8A4
		public override bool IsAutoMajor
		{
			get
			{
				int num = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_0054;
					case 2:
						goto IL_0038;
					case 3:
						if (this.IsCategoryType)
						{
							num = 0;
							continue;
						}
						goto IL_0079;
					}
					if (this.IsChartBubbleOrScatter)
					{
						num = 2;
					}
					else
					{
						num = 3;
					}
				}
				IL_0038:
				goto IL_0072;
				IL_0054:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0072:
					return base.IsAutoMajor;
				default:
					if (false)
					{
					}
					return true;
				}
				IL_0079:
				return this.ᜅ.ᜏ();
			}
			set
			{
				int num = 4;
				int num2 = 9;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0011;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							if (value != this.IsAutoMajor)
							{
								num2 = 10;
								continue;
							}
							goto IL_0159;
						case 2:
							num2 = 7;
							continue;
						case 3:
							if (!base.ParentWorkbook.Loading)
							{
								num2 = 2;
								continue;
							}
							goto IL_0159;
						case 4:
							num2 = 6;
							continue;
						case 5:
							num2 = 3;
							continue;
						case 6:
							if (!base.ParentWorkbook.IsCreated)
							{
								num2 = 0;
								continue;
							}
							goto IL_0159;
						case 7:
							if (!base.ParentWorkbook.IsLoaded)
							{
								num2 = 4;
								continue;
							}
							goto IL_0159;
						case 8:
							num2 = 11;
							continue;
						case 9:
							goto IL_0011;
						case 10:
							goto IL_00AB;
						case 11:
							if (!this.IsCategoryType)
							{
								num2 = 5;
								continue;
							}
							goto IL_0159;
						}
						break;
					}
					IL_0077:
					if (!this.IsChartBubbleOrScatter)
					{
						num2 = 8;
						continue;
					}
					goto IL_0159;
					IL_0011:
					if (true)
					{
					}
					goto IL_0077;
				}
				IL_00AB:
				throw new NotSupportedException(RecordTableEnumerator.b("渹吻圽㌿扁㑃㑅❇㩉⥋㱍\u244f⭑瑓㽕⭗穙㉛ㅝᑟ䉡ᝣ፥ᡧ\u1a69\u036bᱭѯ\u1771\u1073噵ṷᕹ\u0e7b幽\uf47f\uea81\ue183ꚅ\ueb87ﾉﺋﲍ\uf58fﲑ\ue093뚕ﮗ\uf299ﶛ\uec9d풟芡킣\udfa5\ud8a7쾩", num));
				IL_0159:
				base.IsAutoMajor = value;
				this.ᜅ.ᜆ(value);
			}
		}

		/// <summary>
		/// Automatic minor selected.
		/// </summary>
		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06001733 RID: 5939 RVA: 0x000DFA20 File Offset: 0x000DEA20
		// (set) Token: 0x06001734 RID: 5940 RVA: 0x000DFABC File Offset: 0x000DEABC
		public override bool IsAutoMinor
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_004C;
					case 2:
						if (this.IsCategoryType)
						{
							num = 1;
							continue;
						}
						goto IL_0079;
					case 3:
						goto IL_0030;
					}
					if (this.IsChartBubbleOrScatter)
					{
						num = 3;
					}
					else
					{
						num = 2;
					}
				}
				IL_0030:
				goto IL_0072;
				IL_004C:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0072:
					return base.IsAutoMinor;
				default:
					if (false)
					{
					}
					return true;
				}
				IL_0079:
				return this.ᜅ.ᜆ();
			}
			set
			{
				int num = 10;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!base.ParentWorkbook.IsLoaded)
						{
							num2 = 6;
							continue;
						}
						goto IL_0123;
					case 1:
						num2 = 8;
						continue;
					case 2:
						num2 = 0;
						continue;
					case 3:
						goto IL_008C;
					case 4:
						goto IL_00A3;
					case 5:
						if (!this.IsCategoryType)
						{
							num2 = 1;
							continue;
						}
						goto IL_0123;
					case 6:
						num2 = 3;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008C;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 8:
						if (!base.ParentWorkbook.Loading)
						{
							num2 = 2;
							continue;
						}
						goto IL_0123;
					}
					if (!this.IsChartBubbleOrScatter)
					{
						num2 = 7;
						continue;
					}
					goto IL_0123;
					IL_008C:
					if (value == this.IsAutoMinor)
					{
						goto IL_0123;
					}
					num2 = 4;
				}
				IL_00A3:
				throw new NotSupportedException(RecordTableEnumerator.b("ᐿ⩁ⵃ㕅桇㩉㹋⅍⁏㝑♓≕⅗穙㕛ⵝ䁟ౡ\u0b63ብ䡧ᥩᥫṭoᵱٳɵᵷṹ屻\u187d\uef7f\uf081ꒃ\uf285\ue087\uef89겋\ued8d\ue58f\ue091\ue693\uf395\uf697\uee99벛ﶝ좟쎡횣튥袧\udea9햫\udead햯", num));
				IL_0123:
				base.IsAutoMinor = value;
				this.ᜅ.ᜇ(value);
			}
		}

		/// <summary>
		/// Automatic category crossing point selected.
		/// </summary>
		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x000DFC00 File Offset: 0x000DEC00
		// (set) Token: 0x06001736 RID: 5942 RVA: 0x000DFC58 File Offset: 0x000DEC58
		public override bool IsAutoCross
		{
			get
			{
				if (this.IsChartBubbleOrScatter)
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
						return base.IsAutoCross;
					}
				}
				return this.ᜅ.ᜈ();
			}
			set
			{
				for (;;)
				{
					base.IsAutoCross = value;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return;
						case 1:
							if (!this.IsChartBubbleOrScatter)
							{
								num = 2;
								continue;
							}
							return;
						case 2:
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
								this.ᜅ.ᜂ(value);
								base.IsAutoCross = value;
								break;
							}
							num = 0;
							continue;
						}
						break;
					}
				}
			}
		}

		/// <summary>
		/// Automatic maximum selected.
		/// </summary>
		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x000DFCE8 File Offset: 0x000DECE8
		// (set) Token: 0x06001738 RID: 5944 RVA: 0x000DFD84 File Offset: 0x000DED84
		public override bool IsAutoMax
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.IsCategoryType)
						{
							num = 2;
							continue;
						}
						goto IL_0079;
					case 2:
						goto IL_0054;
					case 3:
						goto IL_0038;
					}
					if (true)
					{
					}
					if (this.IsChartBubbleOrScatter)
					{
						num = 3;
					}
					else
					{
						num = 0;
					}
				}
				IL_0038:
				goto IL_0072;
				IL_0054:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0072:
					return base.IsAutoMax;
				default:
					if (false)
					{
					}
					return true;
				}
				IL_0079:
				return this.ᜅ.ᜐ();
			}
			set
			{
				int num = 15;
				for (;;)
				{
					base.SetAutoMax(false, value);
					this.ᜅ.ᜅ(value);
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							if (!this.IsCategoryType)
							{
								return;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A2;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 2:
							if (!this.IsChartBubbleOrScatter)
							{
								num2 = 0;
								continue;
							}
							return;
						case 3:
							goto IL_00A2;
						}
						break;
					}
				}
				IL_00A2:
				if (true)
				{
				}
				throw new NotSupportedException(RecordTableEnumerator.b("ᅄ⽆⁈㡊浌㽎⍐㱒╔㉖⭘⽚\u245c罞ࡠ\u1062䕤०٨Ὢ䵬ᱮѰͲմᡶ\u0b78\u0f7a\u187c᭾ꆀ\ue582\uea84\uf586ꦈﾊ\ue58c\uea8e놐\uf092\ue094\ue596\ueb98ﺚ\uf39c\ueb9e膠삢춤욦\udba8\udfaa趬\udbae좰쎲킴", num));
			}
		}

		/// <summary>
		/// Automatic minimum selected.
		/// </summary>
		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x000DFE40 File Offset: 0x000DEE40
		// (set) Token: 0x0600173A RID: 5946 RVA: 0x000DFEDC File Offset: 0x000DEEDC
		public override bool IsAutoMin
		{
			get
			{
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0038;
					case 2:
						goto IL_0054;
					case 3:
						if (this.IsCategoryType)
						{
							num = 2;
							continue;
						}
						goto IL_0079;
					}
					if (this.IsChartBubbleOrScatter)
					{
						num = 0;
					}
					else
					{
						num = 3;
					}
				}
				IL_0038:
				goto IL_0072;
				IL_0054:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0072:
					return base.IsAutoMin;
				default:
					if (false)
					{
					}
					return true;
				}
				IL_0079:
				return this.ᜅ.ᜄ();
			}
			set
			{
				int num = 0;
				for (;;)
				{
					base.SetAutoMin(false, value);
					this.ᜅ.ᜁ(value);
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A2;
						case 1:
							if (true)
							{
							}
							if (!this.IsChartBubbleOrScatter)
							{
								num2 = 3;
								continue;
							}
							return;
						case 2:
							if (!this.IsCategoryType)
							{
								return;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A2;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 3:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				IL_00A2:
				throw new NotSupportedException(RecordTableEnumerator.b("戵倷匹伻ḽ〿ぁ⭃㙅ⵇ㡉㡋㝍灏㭑❓癕㙗㕙⡛繝\u135fᝡᑣᙥݧᡩᡫ୭ᑯ剱ታ\u1975\u0a77婹ࡻᙽ\ue57fꊁ\ue783\uf385慎\uf889\ue98b\ue08d\ue48f늑\uf793ﺕ聯\ue899\ue89b뺝풟\udba1풣쎥", num));
			}
		}

		/// <summary>
		/// Value of major increment.
		/// </summary>
		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x000DFF98 File Offset: 0x000DEF98
		// (set) Token: 0x0600173C RID: 5948 RVA: 0x000E0050 File Offset: 0x000DF050
		public override double MajorUnit
		{
			get
			{
				int num = 11;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0039;
					case 1:
						if (this.IsCategoryType)
						{
							num2 = 2;
							continue;
						}
						goto IL_0094;
					case 2:
						goto IL_0067;
					}
					if (this.IsChartBubbleOrScatter)
					{
						num2 = 0;
					}
					else
					{
						num2 = 1;
					}
				}
				IL_0039:
				goto IL_0085;
				IL_0067:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0085:
					if (true)
					{
					}
					return base.MajorUnit;
				default:
					if (false)
					{
					}
					throw new NotSupportedException(RecordTableEnumerator.b("ᕀ⭂ⱄ㑆楈㭊㽌⁎⅐㙒❔⍖⁘筚㑜ⱞ䅠\u0d62\u0a64፦䥨ᡪᡬὮŰᱲݴͶᱸὺ嵼\u197e\uee80\uf182ꖄ\uf386\ue188\uee8a권\uec8e\ue490\ue192\ue794\uf296\uf798\uef9a붜ﲞ즠슢\ud7a4펦覨\udfaa풬\udfae풰", num));
				}
				IL_0094:
				return (double)this.ᜅ.ᜁ();
			}
			set
			{
				int num = 6;
				int num2 = 7;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0087;
					case 1:
						if (!this.IsAutoMajor)
						{
							num2 = 8;
							continue;
						}
						goto IL_0163;
					case 2:
						if (value >= 1.0)
						{
							num2 = 6;
							continue;
						}
						goto IL_0103;
					case 3:
						if (this.IsCategoryType)
						{
							num2 = 9;
							continue;
						}
						num2 = 2;
						continue;
					case 4:
						if (value > this.MajorUnit)
						{
							num2 = 11;
							continue;
						}
						goto IL_0163;
					case 5:
						goto IL_0126;
					case 6:
						num2 = 1;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E5;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 8:
						num2 = 4;
						continue;
					case 9:
						goto IL_00E5;
					case 10:
						if (!base.ParentWorkbook.Loading)
						{
							num2 = 5;
							continue;
						}
						goto IL_0163;
					case 11:
						goto IL_0103;
					}
					if (this.IsChartBubbleOrScatter)
					{
						num2 = 0;
						continue;
					}
					num2 = 3;
					continue;
					IL_0103:
					num2 = 10;
				}
				IL_0087:
				base.MajorUnit = value;
				return;
				IL_00E5:
				throw new NotSupportedException(RecordTableEnumerator.b("栻嘽⤿ㅁ摃㙅㩇╉㱋⭍≏♑ⵓ癕ㅗ⥙籛そཟᙡ䑣ᕥᵧ\u1a69ᱫŭɯٱᅳት塷ᱹ፻౽ꁿ\uf681\uec83\ue385ꢇ\ue989曆ﲍ\ue28f\uf791望\ue295뢗蓮\uf49bﾝ튟횡蒣튥톧\udaa9즫", num));
				IL_0126:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("焻弽⨿ⵁ㙃ፅ♇⍉㡋", num));
				IL_0163:
				this.ᜅ.ᜀ((ushort)value);
				this.ᜅ.ᜆ(false);
			}
		}

		/// <summary>
		/// Value of minor increment.
		/// </summary>
		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x000E01DC File Offset: 0x000DF1DC
		// (set) Token: 0x0600173E RID: 5950 RVA: 0x000E0294 File Offset: 0x000DF294
		public override double MinorUnit
		{
			get
			{
				int num = 17;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_006F;
					case 2:
						if (true)
						{
						}
						if (this.IsCategoryType)
						{
							num2 = 0;
							continue;
						}
						goto IL_0094;
					case 3:
						goto IL_0039;
					}
					if (this.IsChartBubbleOrScatter)
					{
						num2 = 3;
					}
					else
					{
						num2 = 2;
					}
				}
				IL_0039:
				goto IL_008D;
				IL_006F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_008D:
					return base.MinorUnit;
				default:
					if (false)
					{
					}
					throw new NotSupportedException(RecordTableEnumerator.b("ፆⅈ≊㹌潎⅐⅒㩔❖㱘⥚⥜♞䅠\u0a62ᙤ䝦ݨѪᥬ佮ɰٲմݶᙸॺॼ\u1a7e\ue580ꎂ\ue384\ue886ﮈꮊ歷\ue78e\uf490뎒\uf694\ue296\ueb98\ue99a\uf89c\uf19e햠莢욤쾦좨\ud9aa\ud9ac辮얰쪲어튶", num));
				}
				IL_0094:
				return (double)this.ᜅ.ᜍ();
			}
			set
			{
				int num = 18;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.IsCategoryType)
						{
							num2 = 6;
							continue;
						}
						num2 = 5;
						continue;
					case 1:
						num2 = 7;
						continue;
					case 2:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 3:
						goto IL_0077;
					case 4:
						if (!this.IsAutoMajor)
						{
							num2 = 1;
							continue;
						}
						goto IL_012D;
					case 5:
						if (value >= 1.0)
						{
							num2 = 2;
							continue;
						}
						goto IL_00DC;
					case 6:
						goto IL_00DA;
					case 7:
						if (value > this.MajorUnit)
						{
							goto IL_010C;
						}
						goto IL_012D;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010C;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 9:
						goto IL_0117;
					}
					if (this.IsChartBubbleOrScatter)
					{
						num2 = 3;
						continue;
					}
					num2 = 0;
					continue;
					IL_010C:
					num2 = 9;
				}
				IL_0077:
				base.MinorUnit = value;
				return;
				IL_00DA:
				throw new NotSupportedException(RecordTableEnumerator.b("᱇≉╋㵍灏≑♓㥕⡗㽙⹛⩝ᥟ䉡\u0d63ᕥ䡧ѩ\u036b\u1a6d偯űųٵࡷᕹ\u0e7b\u0a7d\ue57f\ue681ꒃ\ue085\ue787\uf889겋揄\uf88f\uf791뒓\uf595\ued97\ue899\uee9bﮝ캟횡蒣얥삧쮩\udeab\udaad邯욱춳욵\uddb7", num));
				IL_00DC:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("Շ⍉≋⅍≏ݑ㩓㽕ⱗ", num));
				IL_0117:
				goto IL_00DC;
				IL_012D:
				this.ᜅ.ᜁ((ushort)value);
				this.ᜅ.ᜇ(false);
			}
		}

		/// <summary>
		/// Represens the major unit scale value for the category axis
		///  when the CategoryType property is set to TimeScale.
		/// </summary>
		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x0600173F RID: 5951 RVA: 0x000E03E8 File Offset: 0x000DF3E8
		// (set) Token: 0x06001740 RID: 5952 RVA: 0x000E0434 File Offset: 0x000DF434
		public ChartBaseUnitType MajorUnitScale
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
				this.ᜂ();
				return this.ᜅ.ᜌ();
			}
			set
			{
				int num = 9;
				for (;;)
				{
					this.ᜂ();
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0095;
						case 1:
							if (!this.IsAutoMinor)
							{
								num2 = 3;
								continue;
							}
							goto IL_0097;
						case 2:
							if (value >= this.MinorUnitScale)
							{
								goto IL_0097;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0095;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 3:
							num2 = 2;
							continue;
						}
						break;
					}
				}
				IL_0095:
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("款⥀⩂㙄杆㥈㥊≌㽎㑐⅒⅔⹖祘㉚⹜罞འ\u0c62ᅤ䝦\u1a68ṪᵬὮṰŲŴቶᵸ孺᭼ၾ\uf380ꎂ\uf184\uef86\uec88ꮊ\uee8c搜\ue390\ue192\uf094練\ued98뮚ﺜ\uf79e삠톢톤螦\udda8튪\uddac쪮", num));
				IL_0097:
				this.ᜅ.ᜂ(value);
			}
		}

		/// <summary>
		/// Represens the minor unit scale value for the category axis
		///  when the CategoryType property is set to TimeScale.
		/// </summary>
		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001741 RID: 5953 RVA: 0x000E04F0 File Offset: 0x000DF4F0
		// (set) Token: 0x06001742 RID: 5954 RVA: 0x000E053C File Offset: 0x000DF53C
		public ChartBaseUnitType MinorUnitScale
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
				this.ᜂ();
				return this.ᜅ.ᜂ();
			}
			set
			{
				int num = 16;
				for (;;)
				{
					this.ᜂ();
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							if (this.MajorUnitScale >= value)
							{
								goto IL_0097;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0095;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 2:
							if (!this.IsAutoMajor)
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							goto IL_0097;
						case 3:
							goto IL_0095;
						}
						break;
					}
				}
				IL_0095:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ቅ⁇⍉㽋湍⁏⁑㭓♕㵗⡙⡛❝䁟ୡᝣ䙥٧թᡫ乭\u036fݱѳٵ\u1777ࡹࡻ᭽\ue47fꊁ\ue283\ue985慎ꪉ\uf88b\ue68d\uf58f늑\uf793\ue395\uea97\ue899鍊\uf09d풟芡잣캥즧\ud8a9\ud8ab躭쒯쮱쒳펵", num));
				IL_0097:
				this.ᜅ.ᜀ(value);
			}
		}

		/// <param name="record">Represents data to parse.</param>
		// Token: 0x06001743 RID: 5955 RVA: 0x000E05F8 File Offset: 0x000DF5F8
		internal override void ParseData(BiffRecordRaw record, IList<BiffRecordRaw> data, ref int iPos)
		{
			int num = 3;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0056;
				case 1:
					goto IL_00BB;
				case 2:
					goto IL_0120;
				case 3:
				{
					TBIFFRecord typeCode;
					switch (typeCode)
					{
					case TBIFFRecord.ChartValueRange:
					case TBIFFRecord.ChartCatserRange:
						goto IL_0125;
					default:
						num2 = 8;
						continue;
					}
					break;
				}
				case 4:
				{
					if (data == null)
					{
						num2 = 1;
						continue;
					}
					TBIFFRecord typeCode = record.TypeCode;
					num2 = 5;
					continue;
				}
				case 5:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.ChartAxisOffset)
					{
						num2 = 9;
						continue;
					}
					goto IL_00C0;
				}
				case 6:
				{
					TBIFFRecord typeCode;
					if (typeCode == TBIFFRecord.ChartAxcext)
					{
						num2 = 2;
						continue;
					}
					goto IL_016E;
				}
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 9:
					num2 = 3;
					continue;
				}
				IL_0041:
				if (record == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 4;
				continue;
				goto IL_0041;
			}
			IL_0056:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺帼倾㍀❂", num));
			IL_00BB:
			throw new ArgumentNullException(RecordTableEnumerator.b("崸娺䤼帾", num));
			IL_00C0:
			this.ᜇ = ((spr\u201D)record).ᜁ();
			return;
			IL_0120:
			this.ᜅ = (sprᮔ)record;
			this.ᜀ(this.ᜅ);
			return;
			IL_0125:
			this.ParseMaxCross(record);
			return;
			IL_016E:
			base.ParseData(record, data, ref iPos);
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x000E077C File Offset: 0x000DF77C
		internal override void ParseMaxCross(BiffRecordRaw record)
		{
			int num = 13;
			int num2 = 1;
			for (;;)
			{
				TBIFFRecord typeCode;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 2:
					switch (typeCode)
					{
					case TBIFFRecord.ChartValueRange:
						goto IL_006D;
					case TBIFFRecord.ChartCatserRange:
						goto IL_003A;
					default:
						num2 = 0;
						continue;
					}
					break;
				case 3:
					goto IL_0038;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					}
					goto Block_3;
				}
				if (record == null)
				{
					num2 = 3;
					continue;
				}
				typeCode = record.TypeCode;
				IL_0081:
				num2 = 2;
			}
			IL_0038:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄⑆♈㥊⥌", num));
			IL_003A:
			this.ᜄ = (spr\u248C)record;
			return;
			IL_006D:
			base.ChartValueRange = (spr\u21D5)record;
			return;
			Block_3:
			if (false)
			{
			}
			throw new ApplicationException(RecordTableEnumerator.b("ᙂ⭄ⱆ❈⑊㩌ⅎ煐⅒ご㑖㙘⥚㥜罞ᕠ\u1a62ᕤɦ", num));
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x000E086C File Offset: 0x000DF86C
		internal override void ParseWallsOrFloor(IList<BiffRecordRaw> data, ref int iPos)
		{
			int num = 2;
			if (data == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("尷嬹䠻弽", num));
				}
			}
			base.ParentXlsChart.Walls = new ChartWallOrFloor((spr\u2158)base.ReservedHandle, base.ParentXlsChart, true, data, ref iPos);
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x000E08F0 File Offset: 0x000DF8F0
		private void ᜀ(sprᮔ A_0)
		{
			int num = 14;
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_005E;
				case 2:
					goto IL_00A9;
				case 3:
					goto IL_0040;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005E;
					default:
						goto IL_0086;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
				IL_005E:
				if (A_0.ᜊ())
				{
					num2 = 4;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0040:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⭇╉㹋⩍", num));
			IL_0086:
			if (false)
			{
			}
			this.ᜆ = CategoryType.Automatic;
			return;
			IL_00A9:
			this.ᜆ = (A_0.ᜋ() ? CategoryType.Time : CategoryType.Category);
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x000E09BC File Offset: 0x000DF9BC
		[CLSCompliant(false)]
		internal override void SerializeDataToList(RecordArrayList records)
		{
			int num = 2;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_005F;
				case 2:
					if (this.IsChartBubbleOrScatter)
					{
						num2 = 0;
						continue;
					}
					goto IL_0091;
				case 3:
					goto IL_0034;
				}
				if (records == null)
				{
					num2 = 3;
				}
				else
				{
					if (true)
					{
					}
					num2 = 2;
				}
			}
			IL_0034:
			goto IL_007D;
			IL_005F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007D:
				throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹弻儽㈿♁㝃", num));
			default:
				if (false)
				{
				}
				base.ᜀ(records, spr\u2426.ChartAxisType.CategoryAxis);
				return;
			}
			IL_0091:
			this.ᜁ(records);
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x000E0A6C File Offset: 0x000DFA6C
		private void ᜁ(RecordArrayList A_0)
		{
			int num = 15;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (base.IsPrimary)
					{
						num2 = 2;
						continue;
					}
					goto IL_01CE;
				case 1:
					goto IL_010D;
				case 2:
					base.ᜄ(A_0);
					this.SerializeWallsOrFloor(A_0);
					num2 = 1;
					continue;
				case 3:
				{
					spr\u201D spr_u201D = (spr\u201D)spr\u175E.ᜀ(TBIFFRecord.ChartAxisOffset);
					spr_u201D.ᜀ(this.Offset);
					A_0.ᜀ(spr_u201D);
					num2 = 6;
					continue;
				}
				case 4:
					if (this.ᜇ != 100)
					{
						num2 = 3;
						continue;
					}
					goto IL_0077;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008C;
					default:
						goto IL_006F;
					}
					break;
				case 6:
					goto IL_0077;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				spr\u2426 spr_u = (spr\u2426)spr\u175E.ᜀ(TBIFFRecord.ChartAxis);
				spr_u.ᜀ(spr\u2426.ChartAxisType.CategoryAxis);
				A_0.ᜀ(spr_u);
				A_0.ᜀ(spr\u175E.ᜀ(TBIFFRecord.Begin));
				A_0.ᜀ((BiffRecordRaw)this.ᜄ.Clone());
				this.ᜀ(A_0);
				base.ᜂ(A_0);
				sprᱬ sprᱬ = new sprᱬ();
				sprᱬ.ᜀ(2134);
				sprᱬ.ᜀ = new byte[]
				{
					86, 8, 0, 0, 100, 0, 2, 0, 236, 43,
					0, 0
				};
				sprᱬ.Length = sprᱬ.ᜀ.Length;
				A_0.ᜀ(sprᱬ);
				num2 = 4;
				continue;
				IL_008C:
				num2 = 0;
				continue;
				IL_0077:
				base.ᜆ(A_0);
				base.ᜃ(A_0);
				base.ᜅ(A_0);
				goto IL_008C;
			}
			IL_006F:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⩈⑊㽌⭎≐", num));
			IL_010D:
			IL_01CE:
			A_0.ᜀ(spr\u175E.ᜀ(TBIFFRecord.End));
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x000E0C58 File Offset: 0x000DFC58
		internal override void SerializeWallsOrFloor(RecordArrayList records)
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
			base.ParentXlsChart.ᜌ(records);
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x000E0CA0 File Offset: 0x000DFCA0
		private void ᜀ(RecordArrayList A_0)
		{
			int num = 16;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A7;
				case 2:
					goto IL_0034;
				case 3:
					goto IL_0078;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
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
					num2 = 3;
					continue;
				}
				IL_0078:
				this.ᜅ.ᜄ(this.ᜆ == CategoryType.Automatic);
				if (true)
				{
				}
				num2 = 0;
			}
			IL_0034:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⥉⍋㱍㑏⅑", num));
			IL_00A7:
			this.ᜅ.ᜃ(this.ᜆ == CategoryType.Time);
			A_0.ᜀ(this.ᜅ);
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x000E0D80 File Offset: 0x000DFD80
		protected override void InitializeVariables()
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
			this.ᜄ = (spr\u248C)spr\u175E.ᜀ(TBIFFRecord.ChartCatserRange);
			base.ChartValueRange = (spr\u21D5)spr\u175E.ᜀ(TBIFFRecord.ChartValueRange);
			base.InitializeVariables();
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x000E0DEC File Offset: 0x000DFDEC
		protected override bool CheckValueRangeRecord(bool throwException)
		{
			int num = 4;
			for (;;)
			{
				bool flag = this.IsChartBubbleOrScatter;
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
						goto IL_0095;
					case 2:
						if (throwException)
						{
							num2 = 0;
							continue;
						}
						return flag;
					case 3:
						if (flag)
						{
							return flag;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0095:
			throw new NotSupportedException(RecordTableEnumerator.b("渹吻圽㌿扁㑃㑅❇㩉⥋㱍\u244f⭑瑓㽕⭗穙㉛ㅝᑟ䉡ᝣ፥ᡧ\u1a69\u036bᱭѯ\u1771\u1073噵ṷᕹ\u0e7b幽\uf47f\uea81\ue183ꚅ\ueb87ﾉﺋﲍ\uf58fﲑ\ue093뚕ﮗ\uf299ﶛ\uec9d풟芡킣\udfa5\ud8a7쾩", num));
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x000E0E94 File Offset: 0x000DFE94
		public override XlsChartAxis Clone(object parent, Dictionary<int, int> dicFontIndexes, Dictionary<string, string> dicNewSheetNames)
		{
			if (true)
			{
			}
			XlsChartCategoryAxis xlsChartCategoryAxis;
			for (;;)
			{
				xlsChartCategoryAxis = (XlsChartCategoryAxis)base.Clone(parent, dicFontIndexes, dicNewSheetNames);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004F;
						default:
							if (false)
							{
							}
							xlsChartCategoryAxis.ᜅ = (sprᮔ)this.ᜅ.Clone();
							num = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0090;
					case 2:
						return xlsChartCategoryAxis;
					case 3:
						if (this.ᜄ != null)
						{
							num = 5;
							continue;
						}
						goto IL_0090;
					case 4:
						if (this.ᜅ != null)
						{
							num = 0;
							continue;
						}
						return xlsChartCategoryAxis;
					case 5:
						goto IL_004F;
					}
					break;
					IL_004F:
					xlsChartCategoryAxis.ᜄ = (spr\u248C)this.ᜄ.Clone();
					num = 1;
					continue;
					IL_0090:
					num = 4;
				}
			}
			return xlsChartCategoryAxis;
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x000E0F80 File Offset: 0x000DFF80
		private string ᜃ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					XlsChartSeries xlsChartSeries = base.ParentXlsChart.Series;
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0060;
						case 1:
							goto IL_00D9;
						case 2:
							goto IL_00C6;
						case 3:
						{
							string startType;
							string startType2;
							if (startType != startType2)
							{
								num = 2;
								continue;
							}
							int num2;
							num2++;
							num = 1;
							continue;
						}
						case 4:
						{
							string startType2;
							return startType2;
						}
						case 5:
						{
							int num2;
							int count;
							if (num2 >= count)
							{
								num = 4;
								continue;
							}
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
								XlsChartSerie xlsChartSerie = (XlsChartSerie)xlsChartSeries[num2];
								string startType = xlsChartSerie.StartType;
								num = 3;
								continue;
							}
							}
							break;
						}
						case 6:
						{
							if (xlsChartSeries.Count == 0)
							{
								num = 0;
								continue;
							}
							string startType2 = (xlsChartSeries[0] as XlsChartSerie).StartType;
							int num2 = 1;
							int count = xlsChartSeries.Count;
							if (true)
							{
							}
							num = 7;
							continue;
						}
						case 7:
							goto IL_00D9;
						}
						break;
						IL_00D9:
						num = 5;
					}
				}
				IL_0060:
				return XlsChartFormat.ᜉ(base.ParentXlsChart.ChartType);
				IL_00C6:
				return XlsChartFormat.ᜉ(ExcelChartType.CombinationChart);
			}
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x000E10CC File Offset: 0x000E00CC
		private void ᜂ()
		{
			int num = 11;
			int num2 = 1;
			for (;;)
			{
				IL_0013:
				switch (num2)
				{
				case 0:
					goto IL_0098;
				case 2:
					while (this.IsChartBubbleOrScatter)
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
							num2 = 0;
							goto IL_0013;
						}
					}
					return;
				case 3:
					num2 = 2;
					continue;
				}
				if (this.IsCategoryType)
				{
					break;
				}
				num2 = 3;
			}
			IL_003B:
			throw new NotSupportedException(RecordTableEnumerator.b("ɀ㙂㝄㕆ⱈ╊㥌潎㉐㭒㑔╖ⵘ筚㥜ぞѠ\u1062\u0b64ࡦᵨ䭪Ṭ\u1a6eŰͲ\u1a74ն൸孺ॼ\u177e\ue880\uf082ꖄ\uf786ﮈ\ue48aﶌ\uea8e\ue390\ue792\uec94릖", num));
			IL_0098:
			goto IL_003B;
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001750 RID: 5968 RVA: 0x000E1174 File Offset: 0x000E0174
		private spr\u248C CatserRecord
		{
			get
			{
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0079;
					case 1:
						goto IL_005C;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005C;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					}
					if (this.ᜄ == null)
					{
						num = 1;
						continue;
					}
					break;
					IL_005C:
					this.ᜄ = (spr\u248C)spr\u175E.ᜀ(TBIFFRecord.ChartCatserRange);
					num = 0;
				}
				IL_0079:
				return this.ᜄ;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001751 RID: 5969 RVA: 0x000E1204 File Offset: 0x000E0204
		internal bool IsChartBubbleOrScatter
		{
			get
			{
				int num = 2;
				string text = this.ᜃ();
				if (!(text == RecordTableEnumerator.b("稷伹帻尽ⰿ❁", num)))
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
					return text == RecordTableEnumerator.b("欷夹崻䨽㐿❁㙃", num);
				}
				return true;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001752 RID: 5970 RVA: 0x000E1280 File Offset: 0x000E0280
		private bool IsCategoryType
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
				return this.ᜆ == CategoryType.Category;
			}
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x000E12C4 File Offset: 0x000E02C4
		// Note: this type is marked as 'beforefieldinit'.
		static XlsChartCategoryAxis()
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
			XlsChartCategoryAxis.ᜃ = new DateTime(1900, 1, 1);
		}

		// Token: 0x04000F90 RID: 3984
		private new const string ᜀ = "This property is not supported for the current chart type";

		// Token: 0x04000F91 RID: 3985
		private new const int ᜁ = 100;

		// Token: 0x04000F92 RID: 3986
		private byte \u25D8\u0087\u008D\u0086;

		// Token: 0x04000F93 RID: 3987
		private bool \u2609\u00A1\u008A\u0094;

		// Token: 0x04000F94 RID: 3988
		private new const int ᜂ = 12;

		// Token: 0x04000F95 RID: 3989
		private new static readonly DateTime ᜃ;

		// Token: 0x04000F96 RID: 3990
		private new spr\u248C ᜄ;

		// Token: 0x04000F97 RID: 3991
		private new sprᮔ ᜅ = (sprᮔ)spr\u175E.ᜀ(TBIFFRecord.ChartAxcext);

		// Token: 0x04000F98 RID: 3992
		private new CategoryType ᜆ = CategoryType.Automatic;

		// Token: 0x04000F99 RID: 3993
		private new int ᜇ = 100;

		// Token: 0x04000F9A RID: 3994
		private bool \u25D9\u00A3\u0084\u0098;

		// Token: 0x04000F9B RID: 3995
		private bool ᜈ;
	}
}
