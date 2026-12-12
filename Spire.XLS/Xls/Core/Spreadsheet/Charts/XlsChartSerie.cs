using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using Spire.Xls.Charts;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet.Charts
{
	// Token: 0x020001A7 RID: 423
	public class XlsChartSerie : XlsObject, IChartSerie, spr\u252A, sprṨ
	{
		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060015B6 RID: 5558 RVA: 0x000CCBF0 File Offset: 0x000CBBF0
		// (remove) Token: 0x060015B7 RID: 5559 RVA: 0x000CCC88 File Offset: 0x000CBC88
		public event XlsEventHandler ValueRangeChanged
		{
			add
			{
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
							if (true)
							{
							}
							if (false)
							{
							}
							XlsEventHandler xlsEventHandler = this.ᜅ;
							int num = 0;
							for (;;)
							{
								XlsEventHandler xlsEventHandler2;
								switch (num)
								{
								case 0:
									goto IL_0049;
								case 1:
									if (xlsEventHandler == xlsEventHandler2)
									{
										num = 2;
										continue;
									}
									goto IL_0049;
								case 2:
									return;
								}
								break;
								IL_0049:
								xlsEventHandler2 = xlsEventHandler;
								XlsEventHandler xlsEventHandler3 = (XlsEventHandler)Delegate.Combine(xlsEventHandler2, value);
								xlsEventHandler = Interlocked.CompareExchange<XlsEventHandler>(ref this.ᜅ, xlsEventHandler3, xlsEventHandler2);
								num = 1;
							}
							break;
						}
						}
					}
				}
			}
			remove
			{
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
							if (true)
							{
							}
							if (false)
							{
							}
							XlsEventHandler xlsEventHandler = this.ᜅ;
							int num = 2;
							for (;;)
							{
								XlsEventHandler xlsEventHandler2;
								switch (num)
								{
								case 0:
									return;
								case 1:
									if (xlsEventHandler == xlsEventHandler2)
									{
										num = 0;
										continue;
									}
									goto IL_0049;
								case 2:
									goto IL_0049;
								}
								break;
								IL_0049:
								xlsEventHandler2 = xlsEventHandler;
								XlsEventHandler xlsEventHandler3 = (XlsEventHandler)Delegate.Remove(xlsEventHandler2, value);
								xlsEventHandler = Interlocked.CompareExchange<XlsEventHandler>(ref this.ᜅ, xlsEventHandler3, xlsEventHandler2);
								num = 1;
							}
							break;
						}
						}
					}
				}
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x000CCD20 File Offset: 0x000CBD20
		internal XlsChartSerie(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜆ();
			this.ᜄ();
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x000CCD80 File Offset: 0x000CBD80
		internal XlsChartSerie(spr\u1DF5 A_0, object A_1, IList<BiffRecordRaw> A_2, ref int A_3)
			: this(A_0, A_1)
		{
			this.ᜃ(A_2, ref A_3);
		}

		/// <summary>
		/// Name of the series.
		/// </summary>
		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x000CCDA0 File Offset: 0x000CBDA0
		// (set) Token: 0x060015BB RID: 5563 RVA: 0x000CCDE4 File Offset: 0x000CBDE4
		public string Name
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
				return this.ᜁ();
			}
			set
			{
				int num = 13;
				int num2 = 7;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (this.ᜏ.ChartTitle.Length == 0)
						{
							num2 = 8;
							continue;
						}
						return;
					case 2:
						if (value[0] == '=')
						{
							num2 = 15;
							continue;
						}
						goto IL_01C3;
					case 3:
						num2 = 12;
						continue;
					case 4:
						goto IL_01C3;
					case 5:
						num2 = 9;
						continue;
					case 6:
						num2 = 23;
						continue;
					case 8:
						goto IL_016B;
					case 9:
						if (this.ᜐ.Count != 1)
						{
							num2 = 14;
							continue;
						}
						goto IL_01A2;
					case 10:
						if (!(text == RecordTableEnumerator.b("ፂⱄ≆", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_01A2;
					case 11:
						goto IL_0148;
					case 12:
						if (text == RecordTableEnumerator.b("\u0742⩄㉆⹈⍊⍌㩎═", num))
						{
							num2 = 11;
							continue;
						}
						return;
					case 13:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0148;
						default:
							if (false)
							{
							}
							if (this.ᜏ.ChartTitle != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_016B;
						}
						break;
					case 14:
						num2 = 10;
						continue;
					case 15:
						this.ᜊ = this.ᜀ();
						num2 = 4;
						continue;
					case 16:
						this.ᜁ(value);
						this.ᜉ = value;
						this.\u1712 = false;
						num2 = 18;
						continue;
					case 17:
						if (!this.\u1712)
						{
							num2 = 5;
							continue;
						}
						return;
					case 18:
						if (value != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_01C3;
					case 19:
						if (!this.ᜏ.Loading)
						{
							num2 = 20;
							continue;
						}
						return;
					case 20:
						num2 = 13;
						continue;
					case 21:
						num2 = 2;
						continue;
					case 22:
						num2 = 1;
						continue;
					case 23:
						if (value.Length > 0)
						{
							num2 = 21;
							continue;
						}
						goto IL_01C3;
					}
					if (this.ᜉ != value)
					{
						num2 = 16;
						continue;
					}
					break;
					IL_016B:
					text = XlsChartFormat.ᜉ(this.ᜏ.ChartType);
					num2 = 17;
					continue;
					IL_01A2:
					this.ᜏ.ChartTitle = this.Name;
					num2 = 0;
					continue;
					IL_0148:
					goto IL_01A2;
					IL_01C3:
					num2 = 19;
				}
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x000CD0B8 File Offset: 0x000CC0B8
		public CellRange NamedRange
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
				this.ᜁ();
				return this.\u171A as CellRange;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x000CD108 File Offset: 0x000CC108
		// (set) Token: 0x060015BE RID: 5566 RVA: 0x000CD14C File Offset: 0x000CC14C
		public IXLSRange Values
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
				int num = 7;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						return;
					case 2:
					{
						this.\u1714.Clear();
						XlsEventArgs e = new XlsEventArgs(this.ᜆ, value, RecordTableEnumerator.b("欼帾ⵀ㙂⁄ᕆ⡈╊⩌⩎", num));
						this.ᜆ = value;
						this.ᜀ(e);
						num2 = 1;
						continue;
					}
					}
					IL_0025:
					if (true)
					{
					}
					if (this.ᜆ == value)
					{
						break;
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
						num2 = 2;
						continue;
					}
					goto IL_0025;
				}
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060015BF RID: 5567 RVA: 0x000CD200 File Offset: 0x000CC200
		// (set) Token: 0x060015C0 RID: 5568 RVA: 0x000CD244 File Offset: 0x000CC244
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
				return this.ᜇ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.\u1715.Clear();
						this.ᜇ = value;
						this.ᜃ();
						num = 2;
						continue;
					case 2:
						return;
					}
					IL_001C:
					if (true)
					{
					}
					if (this.ᜇ == value)
					{
						break;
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
						num = 1;
						continue;
					}
					goto IL_001C;
				}
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060015C1 RID: 5569 RVA: 0x000CD2D0 File Offset: 0x000CC2D0
		// (set) Token: 0x060015C2 RID: 5570 RVA: 0x000CD314 File Offset: 0x000CC314
		public IXLSRange Bubbles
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
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						this.\u1716.Clear();
						this.ᜈ = value;
						this.ᜂ();
						num = 0;
						continue;
					}
					IL_0024:
					if (this.ᜈ == value)
					{
						break;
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
						num = 1;
						continue;
					}
					goto IL_0024;
				}
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060015C3 RID: 5571 RVA: 0x000CD3A0 File Offset: 0x000CC3A0
		// (set) Token: 0x060015C4 RID: 5572 RVA: 0x000CD3E4 File Offset: 0x000CC3E4
		public int RealIndex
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
				return this.Index;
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
				this.Index = value;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060015C5 RID: 5573 RVA: 0x000CD428 File Offset: 0x000CC428
		public IChartDataPoints DataPoints
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.m_dataPoints = new ChartDataPointsCollection((spr\u2158)base.ReservedHandle, this);
						num = 2;
						continue;
					case 2:
						goto IL_0071;
					}
					IL_001C:
					if (true)
					{
					}
					if (this.m_dataPoints != null)
					{
						break;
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
						num = 0;
						continue;
					}
					goto IL_001C;
				}
				IL_0071:
				return this.m_dataPoints;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x000CD4B8 File Offset: 0x000CC4B8
		public IChartSerieDataFormat Format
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
				return this.m_dataPoints.DefaultDataPoint.DataFormat;
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060015C7 RID: 5575 RVA: 0x000CD504 File Offset: 0x000CC504
		// (set) Token: 0x060015C8 RID: 5576 RVA: 0x000CD548 File Offset: 0x000CC548
		public ExcelChartType SerieType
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
				return this.ᜋ();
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
				this.ᜁ(value, false);
			}
		}

		/// <summary>
		/// Indicates whether to use primary axis for series drawing.
		/// </summary>
		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x000CD58C File Offset: 0x000CC58C
		// (set) Token: 0x060015CA RID: 5578 RVA: 0x000CD5D4 File Offset: 0x000CC5D4
		public bool UsePrimaryAxis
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
				XlsChartFormat commonSerieFormat = this.GetCommonSerieFormat();
				return commonSerieFormat.IsPrimaryAxis;
			}
			set
			{
				int num = 17;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0083;
					case 1:
						this.ᜀ(value);
						this.ᜏ.IsManuallyFormatted = true;
						num2 = 0;
						continue;
					case 2:
						if (value != this.UsePrimaryAxis)
						{
							num2 = 1;
							continue;
						}
						goto IL_0083;
					case 3:
						if (value)
						{
							goto IL_0111;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E5;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 4:
						if (!this.ᜐ.ᜈ())
						{
							num2 = 10;
							continue;
						}
						goto IL_0159;
					case 5:
						goto IL_00FB;
					case 6:
						goto IL_0060;
					case 8:
						this.ᜏ.SecondaryParentAxis.ᜁ(true);
						num2 = 9;
						continue;
					case 9:
						goto IL_0111;
					case 10:
						goto IL_00E5;
					}
					if (Array.IndexOf<ExcelChartType>(XlsChart.ᜫ, this.SerieType) == -1)
					{
						num2 = 6;
						continue;
					}
					num2 = 2;
					continue;
					IL_0083:
					num2 = 3;
					continue;
					IL_00E5:
					this.ᜏ.ᜣ();
					num2 = 5;
					continue;
					IL_0111:
					num2 = 4;
				}
				IL_0060:
				throw new NotSupportedException(RecordTableEnumerator.b("ቆ㩈⹊ᵌ㵎㡐㹒㑔╖⁘\u1a5a╜㙞በ䍢٤٦ݨժɬ\u1b6e兰ᅲ\u1074坶\u0a78\u0e7aർ\u0f7e\uee80\uf182\uf184\ue286\ued88ꮊ\ueb8c\ue08e\ue390뎒\ue194ﾖ\uf098\ue89a붜\uec9e쒠톢첤슦覨\udfaa풬\udfae풰", num));
				IL_00FB:
				IL_0159:
				if (true)
				{
				}
			}
		}

		/// <summary>
		/// Represents value as entered directly.
		/// </summary>
		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x000CD744 File Offset: 0x000CC744
		// (set) Token: 0x060015CC RID: 5580 RVA: 0x000CD7D0 File Offset: 0x000CC7D0
		public object[] EnteredDirectlyValues
		{
			get
			{
				int num = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						this.\u1717 = this.ᜁ(this.\u1714);
						num = 1;
						continue;
					case 1:
						goto IL_006C;
					}
					IL_0024:
					if (this.\u1717 != null)
					{
						break;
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
						num = 0;
						continue;
					}
					goto IL_0024;
				}
				IL_006C:
				return this.\u1717;
			}
			set
			{
				int num = 6;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (value.Length == 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_008F;
					case 1:
						goto IL_008D;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008F;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					if (value == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_005C:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("䨻弽ⰿ㝁⅃", num));
				IL_008D:
				goto IL_005C;
				IL_008F:
				bool flag = this.ᜀ(value);
				this.\u1714 = this.ᜀ(flag, value);
				this.\u1717 = value;
			}
		}

		/// <summary>
		/// Represents category values as entered directly.
		/// </summary>
		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060015CD RID: 5581 RVA: 0x000CD88C File Offset: 0x000CC88C
		// (set) Token: 0x060015CE RID: 5582 RVA: 0x000CD918 File Offset: 0x000CC918
		public object[] EnteredDirectlyCategoryLabels
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.\u1718 = this.ᜁ(this.\u1715);
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						goto IL_006C;
					}
					IL_001C:
					if (this.\u1718 != null)
					{
						break;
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
						num = 0;
						continue;
					}
					goto IL_001C;
				}
				IL_006C:
				return this.\u1718;
			}
			set
			{
				int num = 19;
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
							goto IL_008F;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 1:
						goto IL_008D;
					case 2:
						if (true)
						{
						}
						break;
					case 3:
						if (value.Length == 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_008F;
					}
					if (value == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_0064:
				throw new ArgumentNullException(RecordTableEnumerator.b("㽈⩊⅌㩎㑐", num));
				IL_008D:
				goto IL_0064;
				IL_008F:
				bool flag = this.ᜀ(value);
				this.\u1715 = this.ᜀ(flag, value);
				this.\u1718 = value;
			}
		}

		/// <summary>
		/// Represents bubble values as entered directly.
		/// </summary>
		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060015CF RID: 5583 RVA: 0x000CD9D4 File Offset: 0x000CC9D4
		// (set) Token: 0x060015D0 RID: 5584 RVA: 0x000CDA60 File Offset: 0x000CCA60
		public object[] EnteredDirectlyBubbles
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						this.\u1719 = this.ᜁ(this.\u1716);
						num = 2;
						continue;
					case 2:
						goto IL_006C;
					}
					IL_001C:
					if (this.\u1719 != null)
					{
						break;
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
						num = 0;
						continue;
					}
					goto IL_001C;
				}
				IL_006C:
				return this.\u1719;
			}
			set
			{
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0085;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0087;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 3:
						if (value.Length == 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0087;
					}
					if (value == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_005C:
				throw new ArgumentNullException(RecordTableEnumerator.b("䀵夷嘹䤻嬽", num));
				IL_0085:
				goto IL_005C;
				IL_0087:
				if (true)
				{
				}
				this.Bubbles = null;
				bool flag = this.ᜀ(value);
				this.\u1716 = this.ᜀ(flag, value);
				this.\u1719 = value;
			}
		}

		/// <summary>
		/// Represents Y error bars. Read only.
		/// </summary>
		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060015D1 RID: 5585 RVA: 0x000CDB20 File Offset: 0x000CCB20
		public IChartErrorBars ErrorBarsY
		{
			get
			{
				int num = 3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (this.\u171C == null)
					{
						throw new ApplicationException(RecordTableEnumerator.b("永䠺堼Ἶ\u0940≂㙄Ɇ㭈㥊≌㵎ፐ㉒❔\u2456X筚ⵜⵞ\u0e60።dᕦᵨቪ䵬\u1b6eṰ卲ᙴնᱸ\u1a7aॼ\u1a7eꆀ\ue682\uf784\uf586\ue688力권\ued8e\uf090\ue192\ue694릖", num));
					}
					break;
				}
				if (true)
				{
				}
				return this.\u171C;
			}
		}

		/// <summary>
		/// Indicates if serie contains Y error bars.
		/// </summary>
		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x000CDB88 File Offset: 0x000CCB88
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x000CDBD0 File Offset: 0x000CCBD0
		public bool HasErrorBarsY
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
				return this.\u171C != null;
			}
			set
			{
				int num = 14;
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
							goto IL_00F6;
						default:
							goto IL_00A8;
						}
						break;
					case 1:
						if (!this.ᜏ.IsChart3D)
						{
							num2 = 5;
							continue;
						}
						goto IL_005E;
					case 2:
						return;
					case 4:
						num2 = 9;
						continue;
					case 5:
						num2 = 7;
						continue;
					case 6:
						this.\u171C = new spr\u237B((spr\u2158)base.ReservedHandle, this, true);
						num2 = 2;
						continue;
					case 7:
					{
						string text;
						if (Array.IndexOf<string>(XlsChart.DEF_SUPPORT_ERROR_BARS, text) == -1)
						{
							num2 = 10;
							continue;
						}
						num2 = 8;
						continue;
					}
					case 8:
						if (true)
						{
						}
						if (this.\u171C == null)
						{
							num2 = 6;
							continue;
						}
						return;
					case 9:
					{
						if (!value)
						{
							goto IL_00F6;
						}
						string text = XlsChartFormat.ᜉ(this.SerieType);
						num2 = 1;
						continue;
					}
					case 10:
						goto IL_0090;
					}
					if (this.HasErrorBarsY != value)
					{
						num2 = 4;
						continue;
					}
					return;
					IL_00F6:
					num2 = 0;
				}
				IL_005E:
				throw new NotSupportedException(RecordTableEnumerator.b("\u0743㍅㩇㡉⥋⁍\u244f牑❓㍕⩗㍙㥛繝џൡţᕥ٧թᡫ乭\u036fݱѳٵ\u1777ࡹࡻ幽\ud97fꊁ\ue183\uf485慎\ue589ﺋ꺍\uf28f\uf391\ue693\ue595뚗", num));
				IL_0090:
				goto IL_005E;
				IL_00A8:
				if (false)
				{
				}
				this.\u171C = null;
			}
		}

		/// <summary>
		/// Represents X error bars. Read only.
		/// </summary>
		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x000CDD40 File Offset: 0x000CCD40
		public IChartErrorBars ErrorBarsX
		{
			get
			{
				int num = 13;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (this.\u171D == null)
					{
						if (true)
						{
						}
						throw new ApplicationException(RecordTableEnumerator.b("ᙂ㙄≆楈\u034aⱌ㱎ᑐ⅒❔㡖⭘ᥚ㱜ⵞበ㭢䕤ᝦ᭨Ѫᵬ੮Ͱݲ\u0c74坶൸ᑺ嵼᱾\uf380\ue682\ue484\uf386\uec88ꮊ\ue88cﶎ\ue390ﲒ\ue794랖ﮘ漢\uef9c\uec9e辠", num));
					}
					break;
				}
				return this.\u171D;
			}
		}

		/// <summary>
		/// Indicates if serie contains X error bars.
		/// </summary>
		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060015D5 RID: 5589 RVA: 0x000CDDA8 File Offset: 0x000CCDA8
		// (set) Token: 0x060015D6 RID: 5590 RVA: 0x000CDDF0 File Offset: 0x000CCDF0
		public bool HasErrorBarsX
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
			set
			{
				int num = 14;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00F6;
					case 1:
						num2 = 7;
						continue;
					case 2:
						if (this.\u171D == null)
						{
							num2 = 8;
							continue;
						}
						return;
					case 3:
						if (XlsChartFormat.ᜉ(this.SerieType) != RecordTableEnumerator.b("ك㍅⩇⡉⁋⭍", num))
						{
							num2 = 5;
							continue;
						}
						goto IL_0116;
					case 4:
						num2 = 3;
						continue;
					case 5:
						goto IL_00AD;
					case 6:
						goto IL_0114;
					case 7:
						if (!value)
						{
							num2 = 6;
							continue;
						}
						num2 = 10;
						continue;
					case 8:
						this.\u171D = new spr\u237B((spr\u2158)base.ReservedHandle, this, false);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0116;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 9:
						if (true)
						{
						}
						break;
					case 10:
						if (XlsChartFormat.ᜉ(this.SerieType) != RecordTableEnumerator.b("ᝃ╅⥇㹉㡋⭍≏", num))
						{
							num2 = 4;
							continue;
						}
						goto IL_0116;
					}
					if (this.HasErrorBarsX != value)
					{
						num2 = 1;
						continue;
					}
					return;
					IL_0116:
					num2 = 2;
				}
				IL_00AD:
				throw new NotSupportedException(RecordTableEnumerator.b("\u0743㍅㩇㡉⥋⁍\u244f牑❓㍕⩗㍙㥛繝џൡţᕥ٧թᡫ乭\u036fݱѳٵ\u1777ࡹࡻ幽\ud87fꊁ\ue183\uf485慎\ue589ﺋ꺍\uf28f\uf391\ue693\ue595뚗", num));
				IL_00F6:
				return;
				IL_0114:
				this.\u171D = null;
			}
		}

		/// <summary>
		/// Represents serie trend lines collection. Read only.
		/// </summary>
		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060015D7 RID: 5591 RVA: 0x000CDF7C File Offset: 0x000CCF7C
		public IChartTrendLines TrendLines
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
				return this.\u171E;
			}
		}

		/// <summary>
		/// Creates error bar object.
		/// </summary>
		/// <param name="bIsY">If true - on Y axis; otherwise on X axis.</param>
		/// <returns>Return error bar objcet.</returns>
		// Token: 0x060015D8 RID: 5592 RVA: 0x000CDFC0 File Offset: 0x000CCFC0
		public IChartErrorBars ErrorBar(bool bIsY)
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
			return this.ErrorBar(bIsY, ErrorBarIncludeType.Both);
		}

		/// <summary>
		/// Creates error bar object.
		/// </summary>
		/// <param name="bIsY">If true - on Y axis; otherwise on X axis.</param>
		/// <param name="include">Represents include type.</param>
		/// <returns>Return error bar objcet.</returns>
		// Token: 0x060015D9 RID: 5593 RVA: 0x000CE004 File Offset: 0x000CD004
		public IChartErrorBars ErrorBar(bool bIsY, ErrorBarIncludeType include)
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
			return this.ErrorBar(bIsY, include, ErrorBarType.Fixed);
		}

		/// <summary>
		/// Creates error bar object.
		/// </summary>
		/// <param name="bIsY">If true - on Y axis; otherwise on X axis.</param>
		/// <param name="include">Represents include type.</param>
		/// <param name="type">Represents error bar type.</param>
		/// <returns>Return error bar objcet.</returns>
		// Token: 0x060015DA RID: 5594 RVA: 0x000CE048 File Offset: 0x000CD048
		public IChartErrorBars ErrorBar(bool bIsY, ErrorBarIncludeType include, ErrorBarType type)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 2:
					goto IL_0065;
				case 3:
					goto IL_0035;
				}
				if (!bIsY)
				{
					num = 0;
				}
				else
				{
					num = 3;
				}
			}
			IL_0035:
			if (true)
			{
			}
			double num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0065:
				num2 = (double)1;
				break;
			default:
				if (false)
				{
				}
				num2 = (double)10;
				break;
			}
			double num3 = num2;
			return this.ErrorBar(bIsY, include, type, num3);
		}

		/// <summary>
		/// Creates error bar object.
		/// </summary>
		/// <param name="bIsY">If true - on Y axis; otherwise on X axis.</param>
		/// <param name="include">Represents include type.</param>
		/// <param name="type">Represents error bar type.</param>
		/// <param name="numberValue">Represents number value.</param>
		/// <returns>Returns error bar objcet.</returns>
		// Token: 0x060015DB RID: 5595 RVA: 0x000CE0D4 File Offset: 0x000CD0D4
		public IChartErrorBars ErrorBar(bool bIsY, ErrorBarIncludeType include, ErrorBarType type, double numberValue)
		{
			int num = 6;
			int num2 = 3;
			spr\u237B spr_u237B;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.HasErrorBarsY = true;
					spr_u237B = this.\u171C;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007B;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_0045;
				case 2:
					goto IL_0079;
				case 4:
					goto IL_00C9;
				case 5:
					if (bIsY)
					{
						num2 = 0;
						continue;
					}
					this.HasErrorBarsX = true;
					spr_u237B = this.\u171D;
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				if (type == ErrorBarType.Custom)
				{
					num2 = 1;
					continue;
				}
				IL_007B:
				spr_u237B = null;
				num2 = 5;
			}
			IL_0045:
			throw new ArgumentException(RecordTableEnumerator.b("稻儽㈿扁㝃⍅㱇㥉汋ⵍ╏⅑⁓㥕㕗穙⡛❝\u105fݡ䑣፥᭧ཀྵ䱫\u0f6dṯᵱsṵᵷࡹ屻ᅽ\uf67f\ue781\uf683\uea85\ue787\ueb89\ue88b꺍ﶏ\uf791\ue093ﺕ\uf797ﺙ", num));
			IL_0079:
			IL_00C9:
			spr_u237B.ᜀ(type);
			spr_u237B.ᜁ(include);
			spr_u237B.ᜀ(numberValue);
			spr_u237B.ᜁ().UseDefaultFormat = true;
			spr_u237B.ᜁ(true);
			return spr_u237B;
		}

		/// <summary>
		/// Sets custom error bar type.
		/// </summary>
		/// <param name="bIsY">If true - on Y axis; otherwise on X axis.</param>
		/// <param name="plusRange">Represents plus range.</param>
		/// <param name="minusRange">Represents minus range.</param>
		/// <returns>Returns error bar object.</returns>
		// Token: 0x060015DC RID: 5596 RVA: 0x000CE1D8 File Offset: 0x000CD1D8
		public IChartErrorBars ErrorBar(bool bIsY, IXLSRange plusRange, IXLSRange minusRange)
		{
			int num = 11;
			spr\u237B spr_u237B;
			for (;;)
			{
				bool flag = plusRange != null;
				bool flag2 = minusRange != null;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_015A;
					case 1:
						spr_u237B.ᜂ(plusRange);
						num2 = 11;
						continue;
					case 2:
						num2 = 12;
						continue;
					case 3:
						if (!flag)
						{
							num2 = 2;
							continue;
						}
						goto IL_0186;
					case 4:
						goto IL_0120;
					case 5:
						goto IL_011E;
					case 6:
						this.HasErrorBarsY = true;
						spr_u237B = this.\u171C;
						spr_u237B.ᜀ(10.0);
						num2 = 13;
						continue;
					case 7:
						if (flag2)
						{
							if (true)
							{
							}
							num2 = 8;
							continue;
						}
						goto IL_01A6;
					case 8:
						spr_u237B.ᜁ(minusRange);
						num2 = 0;
						continue;
					case 9:
						if (flag)
						{
							num2 = 1;
							continue;
						}
						goto IL_00C3;
					case 10:
						if (bIsY)
						{
							num2 = 6;
							continue;
						}
						goto IL_0085;
					case 11:
						goto IL_00C3;
					case 12:
						if (!flag2)
						{
							num2 = 5;
							continue;
						}
						goto IL_0186;
					case 13:
						goto IL_0120;
					}
					break;
					IL_0085:
					this.HasErrorBarsX = true;
					spr_u237B = this.\u171D;
					spr_u237B.ᜀ(1.0);
					num2 = 4;
					continue;
					IL_00C3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0085;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					IL_0120:
					num2 = 9;
					continue;
					IL_0186:
					spr_u237B = null;
					num2 = 10;
				}
			}
			IL_011E:
			throw new ArgumentException(RecordTableEnumerator.b("ᅀ⽂い㑆楈㥊ⱌⅎ㙐㙒畔㙖㝘㽚絜㉞ࡠ\u0d62\u1064ᑦ䥨ᥪ౬Ůᙰᙲ啴ᙶ\u0b78Ṻ嵼ᅾ\uf480\uef82\ue984Ꞇﮈ\uee8a\ueb8c\uea8e\ue390\uf292ﮔ\uf496ﲘ떚", num));
			IL_015A:
			IL_01A6:
			spr_u237B.ᜁ().UseDefaultFormat = true;
			spr_u237B.ᜁ(true);
			return spr_u237B;
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x000CE3A0 File Offset: 0x000CD3A0
		private void ᜃ(IList<BiffRecordRaw> A_0, ref int A_1)
		{
			int num = 18;
			int num2 = 8;
			for (;;)
			{
				BiffRecordRaw biffRecordRaw;
				switch (num2)
				{
				case 0:
					goto IL_0155;
				case 1:
				{
					TBIFFRecord typeCode;
					if (typeCode > TBIFFRecord.ChartSeriesText)
					{
						num2 = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_016E;
					default:
						if (false)
						{
						}
						num2 = 25;
						continue;
					}
					break;
				}
				case 2:
					goto IL_021D;
				case 3:
				{
					TBIFFRecord typeCode;
					if (typeCode == TBIFFRecord.ChartAI)
					{
						num2 = 19;
						continue;
					}
					goto IL_01E1;
				}
				case 4:
					goto IL_02C8;
				case 5:
					num2 = 16;
					continue;
				case 6:
					goto IL_0155;
				case 7:
				{
					TBIFFRecord typeCode;
					switch (typeCode)
					{
					case TBIFFRecord.ChartLegendxn:
						this.ᜀ(A_0, ref A_1);
						num2 = 14;
						continue;
					case TBIFFRecord.ChartShtprops:
						goto IL_01E1;
					case TBIFFRecord.ChartSertocrt:
						this.ᜁ(A_0, ref A_1);
						num2 = 0;
						continue;
					default:
						num2 = 12;
						continue;
					}
					break;
				}
				case 8:
					if (true)
					{
					}
					break;
				case 9:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.ChartSeriesText)
					{
						num2 = 5;
						continue;
					}
					num2 = 17;
					continue;
				}
				case 10:
					num2 = 9;
					continue;
				case 11:
					goto IL_0119;
				case 12:
					goto IL_016E;
				case 13:
					goto IL_0155;
				case 14:
					goto IL_0155;
				case 15:
					goto IL_01F7;
				case 16:
					goto IL_01E1;
				case 17:
					if (this.ᜐ.Count == 0)
					{
						num2 = 22;
						continue;
					}
					goto IL_0119;
				case 18:
					goto IL_0155;
				case 19:
					this.ᜂ(A_0, ref A_1);
					num2 = 6;
					continue;
				case 20:
				{
					if (biffRecordRaw.TypeCode == TBIFFRecord.End)
					{
						num2 = 2;
						continue;
					}
					TBIFFRecord typeCode = biffRecordRaw.TypeCode;
					num2 = 1;
					continue;
				}
				case 21:
					goto IL_0155;
				case 22:
					this.\u171B = ((spr\u1D35)biffRecordRaw).ᜁ();
					num2 = 11;
					continue;
				case 23:
					if (biffRecordRaw.TypeCode != TBIFFRecord.Begin)
					{
						num2 = 4;
						continue;
					}
					A_1++;
					this.ᜋ.Clear();
					this.m_dataPoints.Clear();
					biffRecordRaw = A_0[A_1];
					num2 = 15;
					continue;
				case 24:
					goto IL_00A2;
				case 25:
					num2 = 27;
					continue;
				case 26:
					goto IL_01F7;
				case 27:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.ChartDataFormat)
					{
						num2 = 10;
						continue;
					}
					XlsChartSerieDataFormat xlsChartSerieDataFormat = new ChartSerieDataFormat((spr\u2158)base.ReservedHandle, this);
					A_1 = xlsChartSerieDataFormat.ᜀ(A_0, A_1);
					xlsChartSerieDataFormat.DataFormat.ᜅ();
					this.ᜀ(xlsChartSerieDataFormat);
					num2 = 21;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 24;
					continue;
				}
				biffRecordRaw = A_0[A_1];
				biffRecordRaw.CheckTypeCode(TBIFFRecord.ChartSeries);
				this.ᜀ((sprḠ)A_0[A_1]);
				A_1++;
				biffRecordRaw = A_0[A_1];
				num2 = 23;
				continue;
				IL_0119:
				A_1++;
				num2 = 13;
				continue;
				IL_0155:
				biffRecordRaw = A_0[A_1];
				num2 = 26;
				continue;
				IL_016E:
				num2 = 3;
				continue;
				IL_01E1:
				A_1++;
				num2 = 18;
				continue;
				IL_01F7:
				num2 = 20;
			}
			IL_00A2:
			throw new ArgumentNullException(RecordTableEnumerator.b("ⱇ⭉㡋⽍", num));
			IL_021D:
			this.ᜐ.TrendIndex++;
			A_1++;
			this.Reparse();
			return;
			IL_02C8:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0a47⽉⭋❍㹏牑♓㍕㭗㕙⹛㩝䁟šգࡥ٧թᡫ乭ቯ\u1771味ၵ\u1777\u0f79ቻ\u1a7d깿", num));
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x000CE76C File Offset: 0x000CD76C
		private void ᜀ(sprḠ A_0)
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
			this.ᜎ = A_0;
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x000CE7B0 File Offset: 0x000CD7B0
		private void ᜂ(IList<BiffRecordRaw> A_0, ref int A_1)
		{
			int num = 3;
			int num2 = 2;
			sprᢀ sprᢀ;
			for (;;)
			{
				BiffRecordRaw biffRecordRaw;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					default:
						if (false)
						{
						}
						this.ᜀ(sprᢀ, A_0, ref A_1);
						num2 = 4;
						continue;
					}
					break;
				case 1:
					if (biffRecordRaw.TypeCode != TBIFFRecord.ChartAI)
					{
						num2 = 3;
						continue;
					}
					sprᢀ = (sprᢀ)biffRecordRaw;
					A_1++;
					goto IL_006E;
				case 3:
					goto IL_00CF;
				case 4:
					goto IL_0101;
				case 5:
					if (sprᢀ.ᜄ() == sprᢀ.LinkIndex.LinkToTitleOrText)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_0153;
				case 6:
					if (this.ᜋ.ContainsKey(sprᢀ.ᜄ()))
					{
						num2 = 7;
						continue;
					}
					num2 = 5;
					continue;
				case 7:
					goto IL_00A1;
				case 8:
					goto IL_0048;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				biffRecordRaw = A_0[A_1];
				num2 = 1;
				continue;
				IL_006E:
				num2 = 6;
			}
			IL_0048:
			throw new ArgumentNullException(RecordTableEnumerator.b("崸娺䤼帾", num));
			IL_00A1:
			throw new ArgumentException(RecordTableEnumerator.b("紸为䴼匾⡀⁂⑄㍆ⱈ⽊浌\u0e4eᡐ獒❔㉖㩘㑚⽜㭞䅠\u0b62Ѥᑦ䥨४\u086c੮ὰ卲፴ᡶ౸ᕺ\u197c兾", num));
			IL_00CF:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("稸区尼䴾㕀ɂ\u0c44杆㭈⹊⹌⁎⍐㝒畔㑖㡘㕚㍜ぞᕠ䍢ݤɦ䥨൪ɬ\u1a6eὰ\u1772孴", num));
			IL_0101:
			IL_0153:
			this.ᜋ.Add(sprᢀ.ᜄ(), sprᢀ);
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x000CE924 File Offset: 0x000CD924
		private void ᜁ(IList<BiffRecordRaw> A_0, ref int A_1)
		{
			int num = 15;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003C;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 != null)
			{
				BiffRecordRaw biffRecordRaw = A_0[A_1];
				biffRecordRaw.CheckTypeCode(TBIFFRecord.ChartSertocrt);
				this.ᜌ = (int)((sprὈ)biffRecordRaw).ᜁ();
				A_1++;
				return;
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("⅄♆㵈⩊", num));
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x000CE9AC File Offset: 0x000CD9AC
		private void ᜀ(sprᢀ A_0, IList<BiffRecordRaw> A_1, ref int A_2)
		{
			int num = 11;
			int num2 = 9;
			for (;;)
			{
				BiffRecordRaw biffRecordRaw;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017F;
					default:
						if (false)
						{
						}
						if (A_0.ᜁ() == sprᢀ.ReferenceType.Worksheet)
						{
							num2 = 3;
							continue;
						}
						return;
					}
					break;
				case 1:
					goto IL_017F;
				case 2:
					if (A_0.ᜁ() == sprᢀ.ReferenceType.NotUsed)
					{
						num2 = 5;
						continue;
					}
					goto IL_005A;
				case 3:
				{
					Ptg[] array = A_0.ᜆ();
					this.ᜉ = RecordTableEnumerator.b("籀", num) + this.ᜍ.FormulaUtil.ᜁ(array);
					this.ᜊ = array;
					this.\u1712 = false;
					num2 = 8;
					continue;
				}
				case 4:
					num2 = 2;
					continue;
				case 5:
					goto IL_0150;
				case 6:
					if (true)
					{
					}
					goto IL_005A;
				case 7:
					if (biffRecordRaw.TypeCode == TBIFFRecord.ChartSeriesText)
					{
						num2 = 1;
						continue;
					}
					goto IL_005A;
				case 8:
					return;
				}
				if (A_0.ᜁ() != sprᢀ.ReferenceType.EnteredDirectly)
				{
					num2 = 4;
					continue;
				}
				goto IL_0150;
				IL_005A:
				num2 = 0;
				continue;
				IL_0150:
				biffRecordRaw = A_1[A_2];
				num2 = 7;
				continue;
				IL_017F:
				this.ᜉ = ((spr\u1D35)biffRecordRaw).ᜁ();
				this.\u171B = this.ᜉ;
				this.\u1712 = false;
				A_2++;
				num2 = 6;
			}
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x000CEB40 File Offset: 0x000CDB40
		private void ᜀ(IList<BiffRecordRaw> A_0, ref int A_1)
		{
			int num = 3;
			int num2 = 4;
			XlsChartLegendEntry xlsChartLegendEntry;
			ChartLegendEntriesColl chartLegendEntriesColl;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					goto IL_003C;
				case 2:
					goto IL_0100;
				case 3:
					goto IL_006C;
				case 5:
					if (xlsChartLegendEntry.LegendEntityIndex != 65535)
					{
						num2 = 0;
						continue;
					}
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					if (true)
					{
					}
					this.ᜏ.HasLegend = true;
					chartLegendEntriesColl = (ChartLegendEntriesColl)this.ᜏ.Legend.LegendEntries;
					xlsChartLegendEntry = new ChartLegendEntry((spr\u2158)base.ReservedHandle, chartLegendEntriesColl, 0);
					xlsChartLegendEntry.ᜀ(A_0, ref A_1);
					num2 = 5;
				}
			}
			IL_003C:
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0100:
				num3 = this.ᜐ.Count;
				goto IL_010D;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("崸娺䤼帾", num));
			}
			IL_006C:
			num3 = xlsChartLegendEntry.LegendEntityIndex;
			IL_010D:
			int num4 = num3;
			chartLegendEntriesColl.Add(num4, xlsChartLegendEntry);
		}

		/// <summary>
		/// Parses error bars.
		/// </summary>
		/// <param name="data">Represents data holder.</param>
		// Token: 0x060015E3 RID: 5603 RVA: 0x000CEC64 File Offset: 0x000CDC64
		public void ParseErrorBars(IList data)
		{
			int num = 14;
			int num2 = 0;
			spr\u237B spr_u237B;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0081;
				case 2:
					for (;;)
					{
						if (true)
						{
						}
						if (spr_u237B.ᜌ())
						{
							break;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00AD;
						}
					}
					num2 = 1;
					continue;
				case 3:
					goto IL_0034;
				}
				if (data == null)
				{
					num2 = 3;
				}
				else
				{
					spr_u237B = new spr\u237B((spr\u2158)base.ReservedHandle, this, data);
					num2 = 2;
				}
			}
			IL_0034:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁃❅㱇⭉", num));
			IL_0081:
			this.ᜀ(spr_u237B, ref this.\u171C);
			return;
			IL_00AD:
			if (false)
			{
			}
			this.ᜀ(spr_u237B, ref this.\u171D);
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x000CED34 File Offset: 0x000CDD34
		private void ᜆ()
		{
			int num = 1;
			object obj;
			for (;;)
			{
				obj = base.FindParent(typeof(XlsWorkbook));
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0085;
					case 1:
						goto IL_0077;
					case 2:
						goto IL_0050;
					case 3:
						goto IL_012A;
					case 4:
						if (obj != null)
						{
							this.ᜏ = (XlsChart)obj;
							obj = base.FindParent(typeof(XlsChartSeries));
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0077;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 5:
						if (obj == null)
						{
							num2 = 2;
							continue;
						}
						this.ᜍ = (XlsWorkbook)obj;
						obj = base.FindParent(typeof(XlsChart));
						num2 = 4;
						continue;
					}
					break;
					IL_0077:
					if (obj != null)
					{
						goto IL_012F;
					}
					num2 = 0;
				}
			}
			IL_0050:
			throw new ArgumentNullException(RecordTableEnumerator.b("朶堸䤺堼儾㕀捂⩄╆⍈⹊⹌㭎煐げ㑔㥖㝘㑚⥜罞\u0360٢䕤Ŧ٨Ṫ\u036c୮彰", num));
			IL_0085:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("朶堸䤺堼儾㕀捂⩄╆⍈⹊⹌㭎煐げ㑔㥖㝘㑚⥜罞\u0360٢䕤Ŧ٨Ṫ\u036c୮彰", num));
			IL_012A:
			throw new ArgumentNullException(RecordTableEnumerator.b("朶堸䤺堼儾㕀捂⩄╆⍈⹊⹌㭎煐げ㑔㥖㝘㑚⥜罞\u0360٢䕤Ŧ٨Ṫ\u036c୮彰", num));
			IL_012F:
			this.ᜐ = (XlsChartSeries)obj;
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x000CEE7C File Offset: 0x000CDE7C
		private void ᜅ()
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
			sprᢀ sprᢀ = (sprᢀ)spr\u175E.ᜀ(TBIFFRecord.ChartAI);
			sprᢀ.ᜀ(sprᢀ.LinkIndex.LinkToTitleOrText);
			sprᢀ.ᜀ(sprᢀ.ReferenceType.NotUsed);
			this.ᜋ.Add(sprᢀ.ᜄ(), sprᢀ);
			sprᢀ = (sprᢀ)sprᢀ.Clone();
			sprᢀ.ᜀ(sprᢀ.LinkIndex.LinkToCategories);
			sprᢀ.ᜀ(sprᢀ.ReferenceType.DefaultCategories);
			this.ᜋ.Add(sprᢀ.ᜄ(), sprᢀ);
			sprᢀ = (sprᢀ)sprᢀ.Clone();
			sprᢀ.ᜀ(sprᢀ.LinkIndex.LinkToValues);
			sprᢀ.ᜀ(sprᢀ.ReferenceType.NotUsed);
			this.ᜋ.Add(sprᢀ.ᜄ(), sprᢀ);
			sprᢀ = (sprᢀ)sprᢀ.Clone();
			sprᢀ.ᜀ(sprᢀ.LinkIndex.LinkToBubbles);
			sprᢀ.ᜀ(sprᢀ.ReferenceType.NotUsed);
			this.ᜋ.Add(sprᢀ.ᜄ(), sprᢀ);
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x000CEF6C File Offset: 0x000CDF6C
		private void ᜄ()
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
			this.ᜅ();
			this.ᜎ = (sprḠ)spr\u175E.ᜀ(TBIFFRecord.ChartSeries);
			XlsChartSerieDataFormat xlsChartSerieDataFormat = new ChartSerieDataFormat((spr\u2158)base.ReservedHandle, this);
			xlsChartSerieDataFormat.DataFormat.ᜂ(ushort.MaxValue);
			this.ᜀ(xlsChartSerieDataFormat);
			this.\u171E = new spr\u2457((spr\u2158)base.ReservedHandle, this);
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x000CF004 File Offset: 0x000CE004
		private void ᜀ(XlsChartSerieDataFormat A_0)
		{
			int num = 14;
			if (A_0 == null)
			{
				for (;;)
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
						goto IL_0036;
					}
				}
				IL_0036:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("⁃❅㱇⭉\u0a4b⅍≏㽑㕓≕", num));
			}
			int num2 = (int)A_0.DataFormat.ᜅ();
			XlsChartDataPoint xlsChartDataPoint = (XlsChartDataPoint)this.DataPoints[num2];
			xlsChartDataPoint.InnerDataFormat = A_0;
			A_0.SetParent(xlsChartDataPoint);
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x000CF090 File Offset: 0x000CE090
		internal spr\u25C6 ᜍ()
		{
			spr\u25C6 spr_u25C;
			for (;;)
			{
				spr_u25C = (spr\u25C6)spr\u175E.ᜀ(TBIFFRecord.Chart3DDataFormat);
				ExcelChartType chartType = this.ᜏ.ChartType;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return spr_u25C;
					case 1:
						return spr_u25C;
					case 2:
						return spr_u25C;
					case 3:
						return spr_u25C;
					case 4:
						num = 1;
						continue;
					case 5:
						switch (chartType)
						{
						case ExcelChartType.CylinderClustered:
						case ExcelChartType.CylinderStacked:
						case ExcelChartType.Cylinder100PercentStacked:
						case ExcelChartType.CylinderBarClustered:
						case ExcelChartType.CylinderBarStacked:
						case ExcelChartType.CylinderBar100PercentStacked:
						case ExcelChartType.Cylinder3DClustered:
							spr_u25C.ᜀ(BaseFormatType.Circle);
							spr_u25C.ᜀ(TopFormatType.Straight);
							num = 7;
							continue;
						case ExcelChartType.ConeClustered:
						case ExcelChartType.ConeStacked:
						case ExcelChartType.ConeBarClustered:
						case ExcelChartType.ConeBarStacked:
						case ExcelChartType.Cone3DClustered:
							spr_u25C.ᜀ(BaseFormatType.Circle);
							spr_u25C.ᜀ(TopFormatType.Sharp);
							num = 2;
							continue;
						case ExcelChartType.Cone100PercentStacked:
						case ExcelChartType.ConeBar100PercentStacked:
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
								spr_u25C.ᜀ(BaseFormatType.Circle);
								spr_u25C.ᜀ(TopFormatType.Trunc);
								num = 3;
								continue;
							}
							break;
						case ExcelChartType.PyramidClustered:
						case ExcelChartType.PyramidStacked:
						case ExcelChartType.PyramidBarClustered:
						case ExcelChartType.PyramidBarStacked:
						case ExcelChartType.Pyramid3DClustered:
							break;
						case ExcelChartType.Pyramid100PercentStacked:
						case ExcelChartType.PyramidBar100PercentStacked:
							spr_u25C.ᜀ(BaseFormatType.Rectangle);
							spr_u25C.ᜀ(TopFormatType.Trunc);
							num = 0;
							continue;
						default:
							num = 4;
							continue;
						}
						spr_u25C.ᜀ(BaseFormatType.Rectangle);
						spr_u25C.ᜀ(TopFormatType.Sharp);
						num = 6;
						continue;
					case 6:
						return spr_u25C;
					case 7:
						return spr_u25C;
					}
					break;
				}
			}
			return spr_u25C;
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x000CF21C File Offset: 0x000CE21C
		private void ᜁ(string A_0)
		{
			int num = 0;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0148;
				case 1:
					num2 = 5;
					continue;
				case 2:
					if (A_0.Length > 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_01A8;
				case 3:
					if (this.\u171A.Row != this.\u171A.LastRow)
					{
						num2 = 1;
						continue;
					}
					goto IL_01A8;
				case 4:
					num2 = 2;
					continue;
				case 5:
					if (this.\u171A.Column != this.\u171A.LastColumn)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_01A8;
				case 6:
					try
					{
						Ptg[] array = this.ᜍ.FormulaUtil.ᜃ(A_0);
						sprỜ sprỜ = (sprỜ)array[0];
						this.\u171A = sprỜ.ᜀ(this.ᜍ, null);
						goto IL_0058;
					}
					catch
					{
						throw new ArgumentException(RecordTableEnumerator.b("缵嘷䰹崻刽⤿♁摃⁅❇㡉⅋㭍㱏㍑瑓╕ⱗ⡙㕛そݟ", num));
					}
					goto IL_0192;
					IL_0058:
					num2 = 3;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C7;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				case 9:
					goto IL_0192;
				case 10:
					if (A_0[0] == '=')
					{
						goto IL_00C7;
					}
					goto IL_01A8;
				}
				if (A_0 != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_01A8;
				IL_00C7:
				num2 = 9;
				continue;
				IL_0192:
				A_0 = A_0.Substring(1);
				num2 = 6;
			}
			IL_0148:
			throw new NotSupportedException(RecordTableEnumerator.b("搵崷尹夻䰽ℿⱁ❃⍅桇❉㥋㵍\u244f牑㙓㍕硗㭙籛ⵝय़ౡ\u0363\u0a65൧䩩ཫ୭ᱯṱ塳噵\u0a77ᕹ\u0b7b剽ꁿ\ued81\uf683ꚅ\ueb87\ue589\ue08bﮍﶏﲑ몓", num));
			IL_01A8:
			this.\u171A = null;
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x000CF3E8 File Offset: 0x000CE3E8
		private void ᜀ(XlsEventArgs A_0)
		{
			for (;;)
			{
				IL_0014:
				this.ᜀ(this.ᜋ[sprᢀ.LinkIndex.LinkToValues], this.ᜆ, sprᢀ.ReferenceType.EnteredDirectly);
				for (;;)
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (this.ᜅ != null)
							{
								num = 2;
								continue;
							}
							return;
						case 1:
							goto IL_005C;
						case 2:
							this.ᜅ(this, A_0);
							num = 1;
							continue;
						}
						goto IL_0014;
					}
					IL_005C:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0072;
					}
				}
			}
			IL_0072:
			if (false)
			{
			}
			if (true)
			{
			}
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x000CF484 File Offset: 0x000CE484
		private void ᜃ()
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
			this.ᜀ(this.ᜋ[sprᢀ.LinkIndex.LinkToCategories], this.ᜇ, sprᢀ.ReferenceType.DefaultCategories);
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x000CF4D8 File Offset: 0x000CE4D8
		private void ᜂ()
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
			this.ᜀ(this.ᜋ[sprᢀ.LinkIndex.LinkToBubbles], this.ᜈ, sprᢀ.ReferenceType.DefaultCategories);
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x000CF52C File Offset: 0x000CE52C
		public XlsChartSerie Clone(object parent, Dictionary<string, string> newNames, Dictionary<int, int> fontIndexes)
		{
			XlsChartSerie xlsChartSerie;
			for (;;)
			{
				xlsChartSerie = new ChartSerie((spr\u2158)base.ReservedHandle, parent);
				xlsChartSerie.\u1712 = this.\u1712;
				xlsChartSerie.m_bIsDisposed = this.m_bIsDisposed;
				xlsChartSerie.ᜋ = new Dictionary<sprᢀ.LinkIndex, sprᢀ>();
				xlsChartSerie.ᜅ();
				IXLSRange ixlsrange = this.GetSerieNameRange();
				int num = 15;
				for (;;)
				{
					switch (num)
					{
					case 0:
						ixlsrange = ((ICombinedRange)this.ᜆ).Clone(xlsChartSerie, newNames, xlsChartSerie.ᜍ);
						xlsChartSerie.Values = ixlsrange;
						num = 16;
						continue;
					case 1:
						xlsChartSerie.\u171C = this.\u171C.ᜀ(xlsChartSerie, newNames);
						num = 21;
						continue;
					case 2:
						xlsChartSerie.\u171A = ((ICombinedRange)this.\u171A).Clone(xlsChartSerie, newNames, xlsChartSerie.ᜍ);
						num = 5;
						continue;
					case 3:
						if (this.m_dataPoints != null)
						{
							num = 12;
							continue;
						}
						goto IL_026B;
					case 4:
						if (this.ᜆ != null)
						{
							num = 0;
							continue;
						}
						goto IL_021F;
					case 5:
						goto IL_01A8;
					case 6:
						if (this.\u171C != null)
						{
							num = 1;
							continue;
						}
						goto IL_039D;
					case 7:
						goto IL_026B;
					case 8:
						xlsChartSerie.CategoryLabels = ((ICombinedRange)this.ᜇ).Clone(xlsChartSerie, newNames, xlsChartSerie.ᜍ);
						num = 18;
						continue;
					case 9:
						goto IL_0185;
					case 10:
						if (this.\u171A != null)
						{
							num = 2;
							continue;
						}
						goto IL_01A8;
					case 11:
						xlsChartSerie.\u171D = this.\u171D.ᜀ(xlsChartSerie, newNames);
						num = 19;
						continue;
					case 12:
						xlsChartSerie.m_dataPoints = (XlsChartDataPointsCollection)this.m_dataPoints.Clone(xlsChartSerie, xlsChartSerie.ᜍ, fontIndexes, newNames);
						num = 7;
						continue;
					case 13:
						xlsChartSerie.\u171A = ((ICombinedRange)this.\u171A).Clone(xlsChartSerie, newNames, xlsChartSerie.ᜍ);
						num = 9;
						continue;
					case 14:
						if (this.\u171D != null)
						{
							num = 11;
							continue;
						}
						goto IL_0245;
					case 15:
						if (ixlsrange != null)
						{
							num = 13;
							continue;
						}
						goto IL_0185;
					case 16:
						goto IL_021F;
					case 17:
						goto IL_0338;
					case 18:
						goto IL_0377;
					case 19:
						goto IL_0245;
					case 20:
						xlsChartSerie.Bubbles = ((ICombinedRange)this.ᜈ).Clone(xlsChartSerie, newNames, xlsChartSerie.ᜍ);
						num = 17;
						continue;
					case 21:
						goto IL_01EC;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0377;
						default:
							if (false)
							{
							}
							if (this.ᜇ != null)
							{
								num = 8;
								continue;
							}
							goto IL_0377;
						}
						break;
					case 23:
						if (this.ᜈ != null)
						{
							num = 20;
							continue;
						}
						goto IL_0338;
					}
					break;
					IL_0185:
					num = 4;
					continue;
					IL_01A8:
					num = 3;
					continue;
					IL_021F:
					num = 23;
					continue;
					IL_0245:
					num = 6;
					continue;
					IL_026B:
					xlsChartSerie.ᜌ = this.ᜌ;
					xlsChartSerie.ᜑ = this.ᜑ;
					xlsChartSerie.ᜎ = (sprḠ)this.ᜎ.Clone();
					xlsChartSerie.ᜉ = this.ᜉ;
					xlsChartSerie.\u171E = this.\u171E.ᜀ(xlsChartSerie, fontIndexes, newNames);
					num = 14;
					continue;
					IL_0338:
					num = 22;
					continue;
					IL_0377:
					num = 10;
				}
			}
			IL_01EC:
			IL_039D:
			if (true)
			{
			}
			return xlsChartSerie;
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x000CF8E0 File Offset: 0x000CE8E0
		private string ᜀ(string A_0)
		{
			int num = 19;
			if (A_0 == null)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002E;
					}
				}
				IL_002E:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("⡈⽊⥌㵎㑐⁒♔", num));
			}
			int num2 = A_0.IndexOf(RecordTableEnumerator.b("湈橊", num));
			return A_0.Substring(1, num2 - 1);
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x000CF95C File Offset: 0x000CE95C
		private void ᜀ(bool A_0)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2 = 25;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					int chartGroup;
					int num6;
					XlsChartFormat commonSerieFormat;
					bool flag;
					switch (num2)
					{
					case 0:
						this.ChartGroup = num3;
						num2 = 21;
						continue;
					case 1:
						if (num4 != num5)
						{
							num2 = 26;
							continue;
						}
						num2 = 9;
						continue;
					case 2:
						num2 = 22;
						continue;
					case 3:
						goto IL_0213;
					case 4:
						num2 = 6;
						continue;
					case 5:
						if (Array.IndexOf<ExcelChartType>(XlsChart.ᜭ, this.SerieType) != -1)
						{
							num2 = 3;
							continue;
						}
						goto IL_0153;
					case 6:
						if (this.ᜐ.Count == 1)
						{
							num2 = 19;
							continue;
						}
						goto IL_028E;
					case 7:
						goto IL_0348;
					case 8:
						num2 = 5;
						continue;
					case 9:
						if (!A_0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0348;
					case 10:
						num6 = chartGroup + 1;
						goto IL_02B8;
					case 11:
						if (A_0)
						{
							num2 = 8;
							continue;
						}
						goto IL_0153;
					case 12:
						if (num4 == 1)
						{
							num2 = 17;
							continue;
						}
						goto IL_019A;
					case 13:
						if (!A_0)
						{
							num2 = 15;
							continue;
						}
						num2 = 24;
						continue;
					case 14:
					{
						ExcelChartType serieType;
						this.SerieType = serieType;
						num2 = 16;
						continue;
					}
					case 15:
						num2 = 10;
						continue;
					case 16:
						goto IL_00EF;
					case 17:
						this.ᜏ.PrimaryParentAxis.ᜆ().Remove(commonSerieFormat);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0295;
						default:
							if (false)
							{
							}
							num2 = 18;
							continue;
						}
						break;
					case 18:
						goto IL_019A;
					case 19:
						goto IL_0289;
					case 20:
					{
						ExcelChartType serieType;
						if (Array.IndexOf<ExcelChartType>(XlsChart.ᜰ, serieType) != -1)
						{
							num2 = 14;
							continue;
						}
						return;
					}
					case 21:
						goto IL_022B;
					case 22:
						if (this.ᜏ.SecondaryFormats.Count == 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_0108;
					case 23:
						if (flag)
						{
							num2 = 0;
							continue;
						}
						return;
					case 24:
						if (true)
						{
						}
						num6 = chartGroup - 1;
						goto IL_02B8;
					case 26:
					{
						ExcelChartType serieType = this.SerieType;
						this.ChartGroup = num3;
						num2 = 12;
						continue;
					}
					}
					if (!A_0)
					{
						num2 = 4;
						continue;
					}
					goto IL_028E;
					IL_0153:
					flag = num4 != 1;
					this.ᜏ.PrimaryParentAxis.ᜆ().ChangeShallowAxis(A_0, chartGroup, flag, num3);
					num2 = 23;
					continue;
					IL_019A:
					num2 = 20;
					continue;
					IL_0295:
					num2 = 13;
					continue;
					IL_028E:
					chartGroup = this.ChartGroup;
					goto IL_0295;
					IL_02B8:
					num3 = num6;
					num4 = this.ᜐ.ᜅ(chartGroup);
					num5 = this.ᜐ.ᜀ(this.SerieType);
					commonSerieFormat = this.GetCommonSerieFormat();
					num2 = 1;
					continue;
					IL_0348:
					num2 = 11;
				}
				IL_00EF:
				return;
				IL_0108:
				throw new ApplicationException(RecordTableEnumerator.b("ц⡈╊橌㭎煐⁒ご⍖祘㡚⡜ⵞ፠٢\u0b64፦䥨ᡪ\u086cᵮᡰᙲ啴Ͷᙸ孺\u0e7c\u1a7e\ue280\uec82\ueb84\ue386\ue888力\uf48c꾎\uf090\ueb92ﲔ\ue496", num));
				IL_0213:
				goto IL_0108;
				IL_022B:
				return;
				IL_0289:
				throw new ArgumentException(RecordTableEnumerator.b("цⅈ⩊⍌⡎㑐獒㑔⽖じ⡚絜㥞`\u0a62।ɦ൨䕪", num));
			}
			}
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x000CFCE0 File Offset: 0x000CECE0
		internal void ᜀ(int A_0, spr\u23A5 A_1)
		{
			int num = 10;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 5;
					continue;
				case 1:
					goto IL_00D0;
				case 2:
					if (this.ᜈ == null)
					{
						num2 = 13;
						continue;
					}
					return;
				case 3:
					num2 = 9;
					continue;
				case 4:
					if (this.ᜆ == null)
					{
						num2 = 6;
						continue;
					}
					return;
				case 5:
					switch (A_0)
					{
					case 1:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 2:
						num2 = 14;
						continue;
					case 3:
						num2 = 2;
						continue;
					default:
						num2 = 11;
						continue;
					}
					break;
				case 6:
					goto IL_00B2;
				case 8:
					goto IL_0084;
				case 9:
					if (A_0 < 1)
					{
						num2 = 10;
						continue;
					}
					goto IL_00B4;
				case 10:
					goto IL_01AD;
				case 11:
					return;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B4;
					default:
						goto IL_015A;
					}
					break;
				case 13:
					this.\u1716.Add(A_1 as BiffRecordRaw);
					num2 = 12;
					continue;
				case 14:
					if (this.ᜇ == null)
					{
						num2 = 8;
						continue;
					}
					return;
				}
				if (A_0 <= 3)
				{
					num2 = 3;
					continue;
				}
				goto IL_0102;
				IL_00B4:
				num2 = 0;
			}
			IL_0084:
			this.\u1715.Add(A_1 as BiffRecordRaw);
			return;
			IL_00B2:
			this.\u1714.Add(A_1 as BiffRecordRaw);
			return;
			IL_00D0:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁❃⥅㩇⹉", num));
			IL_0102:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㌿⭁\u0d43⡅ⱇ⽉㑋", num));
			IL_015A:
			if (false)
			{
			}
			return;
			IL_01AD:
			goto IL_0102;
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x000CFEC8 File Offset: 0x000CEEC8
		internal List<BiffRecordRaw> ᜀ(int A_0)
		{
			int num = 17;
			int num2 = 13;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0074;
				case 1:
				{
					List<BiffRecordRaw> list;
					if (list != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0127;
				}
				case 2:
					goto IL_0074;
				case 3:
					goto IL_010E;
				case 4:
				{
					List<BiffRecordRaw> list;
					if (list.Count <= 0)
					{
						num2 = 9;
						continue;
					}
					return list;
				}
				case 5:
					goto IL_0074;
				case 6:
				{
					if (A_0 < 1)
					{
						num2 = 3;
						continue;
					}
					List<BiffRecordRaw> list = null;
					num2 = 10;
					continue;
				}
				case 7:
					num2 = 8;
					continue;
				case 8:
					goto IL_0074;
				case 9:
					goto IL_00F2;
				case 10:
					switch (A_0)
					{
					case 1:
					{
						List<BiffRecordRaw> list = this.\u1714;
						num2 = 2;
						continue;
					}
					case 2:
					{
						List<BiffRecordRaw> list = this.\u1715;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					}
					case 3:
					{
						List<BiffRecordRaw> list = this.\u1716;
						break;
					}
					default:
						num2 = 7;
						continue;
					}
					num2 = 0;
					continue;
				case 11:
					num2 = 4;
					continue;
				case 12:
					num2 = 6;
					continue;
				case 13:
					if (true)
					{
					}
					break;
				}
				if (A_0 <= 3)
				{
					num2 = 12;
					continue;
				}
				break;
				IL_0074:
				num2 = 1;
			}
			IL_00BC:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㑆⁈Ɋ⍌⭎㑐⭒", num));
			IL_00F2:
			goto IL_0127;
			IL_010E:
			goto IL_00BC;
			IL_0127:
			return null;
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x000D0058 File Offset: 0x000CF058
		internal object[] ᜁ(List<BiffRecordRaw> A_0)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				List<object> list;
				for (;;)
				{
					int num3;
					int count;
					object obj;
					TBIFFRecord typeCode;
					switch (num2)
					{
					case 0:
						goto IL_00B5;
					case 1:
						num2 = 4;
						continue;
					case 2:
						goto IL_0069;
					case 3:
						goto IL_0103;
					case 4:
						goto IL_00B5;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0187;
						default:
						{
							if (false)
							{
							}
							if (num3 >= count)
							{
								num2 = 11;
								continue;
							}
							if (true)
							{
							}
							BiffRecordRaw biffRecordRaw = A_0[num3];
							obj = null;
							typeCode = biffRecordRaw.TypeCode;
							num2 = 10;
							continue;
						}
						}
						break;
					case 7:
						goto IL_0103;
					case 8:
						goto IL_00B0;
					case 9:
						goto IL_00B5;
					case 10:
						goto IL_0187;
					case 11:
						goto IL_013B;
					case 12:
						if (count == 0)
						{
							num2 = 8;
							continue;
						}
						list = new List<object>(count);
						num3 = 0;
						num2 = 7;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					count = A_0.Count;
					num2 = 12;
					continue;
					IL_0187:
					switch (typeCode)
					{
					case TBIFFRecord.Number:
					{
						BiffRecordRaw biffRecordRaw;
						obj = ((spr\u19FF)biffRecordRaw).ᜅ();
						num2 = 0;
						continue;
					}
					case TBIFFRecord.Label:
					{
						BiffRecordRaw biffRecordRaw;
						obj = ((spr\u2170)biffRecordRaw).ᜁ();
						num2 = 9;
						continue;
					}
					default:
						num2 = 1;
						continue;
					}
					IL_00B5:
					list.Add(obj);
					num3++;
					num2 = 3;
					continue;
					IL_0103:
					num2 = 5;
				}
				IL_0069:
				throw new ArgumentNullException(RecordTableEnumerator.b("⍁㙃㑅⥇㍉", num));
				IL_00B0:
				return null;
				IL_013B:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x000D0218 File Offset: 0x000CF218
		private bool ᜀ(object[] A_0)
		{
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					if (num3 >= num4)
					{
						goto IL_0090;
					}
					num2 = 5;
					continue;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0090;
					default:
						goto IL_00CE;
					}
					break;
				case 2:
					goto IL_0044;
				case 3:
					goto IL_0084;
				case 5:
					if (A_0[num3] is string)
					{
						num2 = 1;
						continue;
					}
					num3++;
					num2 = 3;
					continue;
				case 6:
					return true;
				case 7:
					goto IL_0084;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num3 = 0;
				num4 = A_0.Length;
				num2 = 7;
				continue;
				IL_0084:
				num2 = 0;
				continue;
				IL_0090:
				num2 = 6;
			}
			IL_0044:
			throw new ArgumentNullException(RecordTableEnumerator.b("圵䨷䠹崻䜽", num));
			IL_00CE:
			if (false)
			{
			}
			return false;
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x000D0308 File Offset: 0x000CF308
		private List<BiffRecordRaw> ᜀ(bool A_0, object[] A_1)
		{
			int num = 7;
			int num3;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
				{
					int num2 = 8;
					for (;;)
					{
						object obj;
						spr\u23A5 spr_u23A;
						object obj2;
						int num4;
						List<BiffRecordRaw> list;
						switch (num2)
						{
						case 0:
						{
							if (!(obj is IConvertible))
							{
								num2 = 13;
								continue;
							}
							spr\u2170 spr_u;
							spr_u.ᜀ(Convert.ToString(obj));
							spr_u23A = spr_u;
							num2 = 4;
							continue;
						}
						case 1:
							num2 = 7;
							continue;
						case 2:
							if (!(bool)obj)
							{
								num2 = 1;
								continue;
							}
							num2 = 5;
							continue;
						case 3:
							goto IL_02D1;
						case 4:
							goto IL_0278;
						case 5:
							obj2 = RecordTableEnumerator.b("椼派ᑀق", num);
							goto IL_0269;
						case 6:
							num2 = 15;
							continue;
						case 7:
							obj2 = RecordTableEnumerator.b("笼績\u0d40၂D", num);
							goto IL_0269;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								break;
							}
							break;
						case 9:
							goto IL_00CA;
						case 10:
							goto IL_0231;
						case 11:
							if (obj is bool)
							{
								num2 = 6;
								continue;
							}
							goto IL_02AE;
						case 12:
							if (num3 >= num4)
							{
								num2 = 21;
								continue;
							}
							obj = A_1[num3];
							num2 = 14;
							continue;
						case 13:
							goto IL_0393;
						case 14:
							if (obj == null)
							{
								num2 = 17;
								continue;
							}
							num2 = 11;
							continue;
						case 15:
							if (!A_0)
							{
								num2 = 19;
								continue;
							}
							goto IL_02AE;
						case 16:
							goto IL_02D1;
						case 17:
							goto IL_01FB;
						case 18:
						{
							spr\u19FF spr_u19FF = (spr\u19FF)spr\u175E.ᜀ(TBIFFRecord.Number);
							num2 = 24;
							continue;
						}
						case 19:
							num2 = 2;
							continue;
						case 20:
							goto IL_02AE;
						case 21:
							return list;
						case 22:
							goto IL_0278;
						case 23:
						{
							if (A_0)
							{
								num2 = 18;
								continue;
							}
							spr\u2170 spr_u = (spr\u2170)spr\u175E.ᜀ(TBIFFRecord.Label);
							num2 = 0;
							continue;
						}
						case 24:
						{
							if (!(obj is IConvertible))
							{
								num2 = 10;
								continue;
							}
							spr\u19FF spr_u19FF;
							spr_u19FF.ᜀ(Convert.ToDouble(obj));
							spr_u23A = spr_u19FF;
							num2 = 22;
							continue;
						}
						}
						if (A_1 == null)
						{
							num2 = 9;
							continue;
						}
						num4 = A_1.Length;
						list = new List<BiffRecordRaw>();
						num3 = 0;
						num2 = 16;
						continue;
						IL_0269:
						obj = obj2;
						num2 = 20;
						continue;
						IL_0278:
						spr_u23A.ᜄ((int)((ushort)this.Index));
						spr_u23A.ᜃ((int)((ushort)num3));
						list.Add(spr_u23A as BiffRecordRaw);
						num3++;
						num2 = 3;
						continue;
						IL_02AE:
						num2 = 23;
						continue;
						IL_02D1:
						num2 = 12;
					}
					break;
				}
				}
			}
			IL_00CA:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬼帾ⵀ㙂⁄㑆", num));
			IL_01FB:
			throw new ApplicationException(RecordTableEnumerator.b("猼䨾ⵀ⽂敄㕆ⱈⵊ⡌㵎ぐ㵒㙔㉖祘ⵚ㱜㍞ᑠ٢䕤\u0e66ݨ䭪\u1b6c\u0e6eᵰٲ\u1074Ѷ奸\u1a7a\u0f7cൾ\ue080廒ꖄ\ue686ﶈꮊ", num) + num3.ToString() + RecordTableEnumerator.b("ᴼ伾⹀あⱄ㍆⁈⑊⍌", num));
			IL_0231:
			throw new ApplicationException(RecordTableEnumerator.b("缼帾╀捂㍄♆╈㹊⡌潎㡐㵒畔⅖㡘㝚⡜㩞በ䍢Ѥᕦ᭨੪ᑬ佮ၰݲ啴", num) + num3.ToString() + RecordTableEnumerator.b("ᴼ伾⹀あⱄ㍆⁈⑊⍌", num));
			IL_0393:
			throw new ApplicationException(RecordTableEnumerator.b("缼帾╀捂㍄♆╈㹊⡌潎㡐㵒畔⅖㡘㝚⡜㩞በ䍢Ѥᕦ᭨੪ᑬ佮ၰݲ啴", num) + num3.ToString() + RecordTableEnumerator.b("ᴼ伾⹀あⱄ㍆⁈⑊⍌", num));
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x000D06AC File Offset: 0x000CF6AC
		private void ᜀ(List<BiffRecordRaw> A_0)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					int num3;
					int count;
					int index;
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_00C9;
					case 2:
					{
						if (num3 >= count)
						{
							num2 = 0;
							continue;
						}
						spr\u23A5 spr_u23A = (spr\u23A5)A_0[num3];
						spr_u23A.ᜄ((int)((ushort)index));
						num3++;
						num2 = 4;
						continue;
					}
					case 4:
						goto IL_00C9;
					case 5:
						goto IL_004D;
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					index = this.Index;
					num3 = 0;
					count = A_0.Count;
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
						num2 = 1;
						continue;
					}
					IL_00C9:
					num2 = 2;
				}
				IL_004D:
				throw new ArgumentNullException(RecordTableEnumerator.b("⍁㙃㑅⥇㍉ᡋ⅍Տ≑こ㝕ⱗ㽙", num));
			}
			}
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x000D07B0 File Offset: 0x000CF7B0
		private string ᜁ()
		{
			int num = 8;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0071:
				if (this.ᜉ == null)
				{
					goto IL_0147;
				}
				num2 = 10;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					num2 = 4;
					break;
				}
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00CA;
				case 1:
					num2 = 9;
					continue;
				case 2:
					try
					{
						sprỜ sprỜ = (sprỜ)this.ᜊ[0];
						this.\u171A = sprỜ.ᜀ(this.ᜍ, null);
						goto IL_010B;
					}
					catch
					{
						return this.ᜉ = RecordTableEnumerator.b("ᴽሿ\u0741Ƀ杅", num);
					}
					goto IL_0194;
					IL_010B:
					num2 = 6;
					continue;
				case 3:
					if (this.ᜉ.Length != 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0147;
				case 5:
					goto IL_01B7;
				case 6:
					if (this.\u171A == null)
					{
						num2 = 7;
						continue;
					}
					goto IL_012D;
				case 7:
					goto IL_012B;
				case 8:
					if (this.\u171A != null)
					{
						num2 = 5;
						continue;
					}
					this.ᜉ.Substring(1);
					num2 = 2;
					continue;
				case 9:
					if (this.ᜉ[0] != '=')
					{
						num2 = 0;
						continue;
					}
					goto IL_0194;
				case 10:
					num2 = 3;
					continue;
				}
				break;
				IL_0194:
				num2 = 8;
			}
			goto IL_0071;
			IL_00CA:
			goto IL_0147;
			IL_012B:
			return this.ᜉ = RecordTableEnumerator.b("ᴽሿ\u0741Ƀ杅", num);
			IL_012D:
			return this.ᜀ(this.\u171A);
			IL_01B7:
			return this.ᜀ(this.\u171A);
			IL_0147:
			if (true)
			{
			}
			return this.ᜉ;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x000D0994 File Offset: 0x000CF994
		private string ᜀ(IXLSRange A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IL_0017:
					int num2 = 12;
					for (;;)
					{
						int num3;
						int lastColumn;
						int num4;
						switch (num2)
						{
						case 0:
							goto IL_00F9;
						case 1:
							goto IL_011D;
						case 2:
						{
							string value;
							if (value.Length > 0)
							{
								num2 = 13;
								continue;
							}
							goto IL_00A2;
						}
						case 3:
							num3++;
							num2 = 7;
							continue;
						case 4:
							goto IL_008B;
						case 5:
						{
							string value;
							if (value != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_00A2;
						}
						case 6:
							num2 = 14;
							continue;
						case 7:
							goto IL_018D;
						case 8:
						{
							if (num3 > lastColumn)
							{
								num2 = 6;
								continue;
							}
							num4 = A_0.Row;
							int lastRow = A_0.LastRow;
							num2 = 1;
							continue;
						}
						case 9:
							goto IL_011D;
						case 10:
							num2 = 2;
							continue;
						case 11:
						{
							int lastRow;
							if (num4 > lastRow)
							{
								num2 = 3;
								continue;
							}
							string value = A_0[num4, num3].Value;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0017;
							default:
								if (false)
								{
								}
								num2 = 5;
								continue;
							}
							break;
						}
						case 13:
						{
							string value;
							text = text + value + RecordTableEnumerator.b("\u1938", num);
							num2 = 15;
							continue;
						}
						case 14:
							if (!(text == ""))
							{
								num2 = 0;
								continue;
							}
							goto IL_0228;
						case 15:
							goto IL_00A2;
						case 16:
							goto IL_018D;
						}
						if (true)
						{
						}
						if (A_0 == null)
						{
							num2 = 4;
							continue;
						}
						text = "";
						num3 = A_0.Column;
						lastColumn = A_0.LastColumn;
						num2 = 16;
						continue;
						IL_00A2:
						num4++;
						num2 = 9;
						continue;
						IL_011D:
						num2 = 11;
						continue;
						IL_018D:
						num2 = 8;
					}
				}
				IL_008B:
				throw new ArgumentNullException(RecordTableEnumerator.b("䬸娺匼堾⑀", num));
				IL_00F9:
				return text.Substring(0, text.Length - 1);
				IL_0228:
				return "";
			}
			}
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x000D0BD0 File Offset: 0x000CFBD0
		public void SetDefaultName(string defaultName)
		{
			int num = 12;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (true)
					{
					}
					if (defaultName.Length == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0092;
				case 2:
					goto IL_0040;
				case 3:
					IL_0034:
					num2 = 1;
					continue;
				}
				if (defaultName != null)
				{
					num2 = 3;
					continue;
				}
				IL_0040:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0034;
				default:
					goto IL_0056;
				}
			}
			IL_0056:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅁぃ㑅ه⭉⅋⭍", num));
			IL_0092:
			this.ᜉ = defaultName;
			this.\u1712 = true;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x000D0C80 File Offset: 0x000CFC80
		public IXLSRange GetSerieNameRange()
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
			string name = this.Name;
			return this.\u171A;
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x000D0CC8 File Offset: 0x000CFCC8
		internal ExcelChartType ᜋ()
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
			string text = this.ᜎ();
			return (ExcelChartType)Enum.Parse(typeof(ExcelChartType), text, true);
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x000D0D20 File Offset: 0x000CFD20
		internal string ᜇ()
		{
			int num = 4;
			XlsChartFormat commonSerieFormat;
			for (;;)
			{
				XlsChartFormatCollection primaryFormats = this.ᜏ.PrimaryFormats;
				int num2 = 14;
				for (;;)
				{
					TBIFFRecord tbiffrecord;
					switch (num2)
					{
					case 0:
						num2 = 20;
						continue;
					case 1:
						num2 = 17;
						continue;
					case 2:
						goto IL_0210;
					case 3:
						switch (tbiffrecord)
						{
						case TBIFFRecord.ChartRadar:
						case TBIFFRecord.ChartRadarArea:
							goto IL_0178;
						case TBIFFRecord.ChartSurface:
							goto IL_01A6;
						default:
							num2 = 10;
							continue;
						}
						break;
					case 4:
						if (commonSerieFormat.DataFormatOrNull != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0155;
					case 5:
						goto IL_0173;
					case 6:
						goto IL_0279;
					case 7:
						num2 = 13;
						continue;
					case 8:
						if (commonSerieFormat.DoughnutHoleSize == 0)
						{
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						goto IL_0187;
					case 9:
						goto IL_0155;
					case 10:
						num2 = 12;
						continue;
					case 11:
						goto IL_01A1;
					case 12:
						if (tbiffrecord != TBIFFRecord.ChartBoppop)
						{
							num2 = 18;
							continue;
						}
						goto IL_01B5;
					case 13:
						if (!commonSerieFormat.DataFormatOrNull.Is3DBubbles)
						{
							num2 = 9;
							continue;
						}
						goto IL_00FD;
					case 14:
						if (this.ᜏ.Loading)
						{
							num2 = 0;
							continue;
						}
						goto IL_010C;
					case 15:
						if (!commonSerieFormat.IsBubbles)
						{
							num2 = 5;
							continue;
						}
						goto IL_00FD;
					case 16:
						num2 = 3;
						continue;
					case 17:
						if (commonSerieFormat.DataFormatOrNull.SerieFormatOrNull != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_0155;
					case 18:
						num2 = 11;
						continue;
					case 19:
						switch (tbiffrecord)
						{
						case TBIFFRecord.ChartBar:
							goto IL_0248;
						case TBIFFRecord.ChartLine:
							goto IL_01C4;
						case TBIFFRecord.ChartPie:
							num2 = 8;
							continue;
						case TBIFFRecord.ChartArea:
							goto IL_00C8;
						case TBIFFRecord.ChartScatter:
							num2 = 4;
							continue;
						default:
							num2 = 16;
							continue;
						}
						break;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C8;
						default:
							if (false)
							{
							}
							if (primaryFormats.Count == 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_010C;
						}
						break;
					}
					break;
					IL_010C:
					commonSerieFormat = this.GetCommonSerieFormat();
					tbiffrecord = commonSerieFormat.FormatRecordType;
					num2 = 19;
					continue;
					IL_0155:
					num2 = 15;
				}
			}
			IL_00C8:
			return RecordTableEnumerator.b("笹主嬽ℿ", num);
			IL_00FD:
			return RecordTableEnumerator.b("砹䤻尽∿⹁⅃", num);
			IL_0173:
			return RecordTableEnumerator.b("椹弻弽㐿㙁⅃㑅", num);
			IL_0178:
			return RecordTableEnumerator.b("根崻娽ℿぁ", num);
			IL_0187:
			return RecordTableEnumerator.b("縹医䬽✿⩁⩃㍅㱇", num);
			IL_01A1:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("礹崻倽朿㙁摃≅ⵇ㹉⥋ⵍ\u244f牑❓㍕⩗㍙㥛繝ᑟ᭡ᑣ\u0365䙧", num));
			IL_01A6:
			return RecordTableEnumerator.b("椹䤻䰽☿⍁❃⍅", num);
			IL_01B5:
			return RecordTableEnumerator.b("樹唻嬽", num);
			IL_01C4:
			return RecordTableEnumerator.b("瘹唻倽┿", num);
			IL_0210:
			return RecordTableEnumerator.b("礹医刽㔿⽁⩃", num);
			IL_0248:
			return this.ᜇ(commonSerieFormat);
			IL_0279:
			return RecordTableEnumerator.b("樹唻嬽", num);
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x000D1038 File Offset: 0x000D0038
		internal string ᜎ()
		{
			int num = 5;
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
				XlsChartFormat commonSerieFormat;
				for (;;)
				{
					XlsChartFormatCollection primaryFormats = this.ᜏ.PrimaryFormats;
					int num2 = 1;
					for (;;)
					{
						TBIFFRecord tbiffrecord;
						switch (num2)
						{
						case 0:
							switch (tbiffrecord)
							{
							case TBIFFRecord.ChartBar:
								goto IL_0115;
							case TBIFFRecord.ChartLine:
								goto IL_01BD;
							case TBIFFRecord.ChartPie:
								goto IL_0099;
							case TBIFFRecord.ChartArea:
								goto IL_00FB;
							case TBIFFRecord.ChartScatter:
								goto IL_0091;
							default:
								num2 = 7;
								continue;
							}
							break;
						case 1:
							if (this.ᜏ.Loading)
							{
								num2 = 4;
								continue;
							}
							goto IL_00A1;
						case 2:
							switch (tbiffrecord)
							{
							case TBIFFRecord.ChartRadar:
								goto IL_00E7;
							case TBIFFRecord.ChartSurface:
								goto IL_015A;
							case TBIFFRecord.ChartRadarArea:
								goto IL_014D;
							default:
								num2 = 10;
								continue;
							}
							break;
						case 3:
							goto IL_01BB;
						case 4:
							num2 = 6;
							continue;
						case 5:
							num2 = 3;
							continue;
						case 6:
							if (primaryFormats.Count == 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_00A1;
						case 7:
							num2 = 2;
							continue;
						case 8:
							if (tbiffrecord != TBIFFRecord.ChartBoppop)
							{
								if (true)
								{
								}
								num2 = 5;
								continue;
							}
							goto IL_0103;
						case 9:
							goto IL_01AB;
						case 10:
							num2 = 8;
							continue;
						}
						break;
						IL_00A1:
						commonSerieFormat = this.GetCommonSerieFormat();
						tbiffrecord = commonSerieFormat.FormatRecordType;
						num2 = 0;
					}
				}
				IL_0091:
				return this.ᜀ(commonSerieFormat);
				IL_0099:
				return this.ᜆ(commonSerieFormat);
				IL_00E7:
				return this.ᜂ(commonSerieFormat);
				IL_00FB:
				return this.ᜅ(commonSerieFormat);
				IL_0103:
				return this.ᜃ(commonSerieFormat).ToString();
				IL_0115:
				return this.ᜈ(commonSerieFormat);
				IL_015A:
				return this.ᜄ(commonSerieFormat);
				IL_01AB:
				return ExcelChartType.ColumnClustered.ToString();
				IL_01BB:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("砺尼儾晀㝂敄⍆ⱈ㽊⡌ⱎ═獒♔㉖⭘㉚㡜罞ᕠ\u1a62ᕤɦ䝨", num));
				IL_01BD:
				return this.ᜁ(commonSerieFormat);
			}
			}
			IL_014D:
			return ExcelChartType.RadarFilled.ToString();
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x000D1220 File Offset: 0x000D0220
		private string ᜈ(XlsChartFormat A_0)
		{
			int num = 12;
			string text;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_033D:
				text += RecordTableEnumerator.b("獁瑃癅ᡇ⽉㹋ⵍ㕏㱑⁓", num);
				num2 = 27;
				break;
			default:
				if (false)
				{
				}
				num2 = 5;
				break;
			}
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num2)
				{
				case 0:
					goto IL_0249;
				case 1:
					if (text.IndexOf(RecordTableEnumerator.b("Ł⭃⡅ⵇ", num)) == -1)
					{
						num2 = 16;
						continue;
					}
					goto IL_02A5;
				case 2:
					goto IL_026B;
				case 3:
					text += RecordTableEnumerator.b("煁C", num);
					num2 = 32;
					continue;
				case 4:
					if (A_0.ShowAsPercentsBar)
					{
						num2 = 29;
						continue;
					}
					goto IL_00E8;
				case 6:
					num2 = 30;
					continue;
				case 7:
					if (!A_0.RightAngleAxes)
					{
						num2 = 17;
						continue;
					}
					goto IL_024B;
				case 8:
					if (!A_0.IsClustered)
					{
						num2 = 25;
						continue;
					}
					goto IL_03A9;
				case 9:
					goto IL_01CA;
				case 10:
					if (!A_0.StackValuesBar)
					{
						num2 = 3;
						continue;
					}
					goto IL_03A9;
				case 11:
					if (A_0.FormatRecordType != TBIFFRecord.ChartBar)
					{
						num2 = 23;
						continue;
					}
					text = string.Empty;
					text = this.ᜇ(A_0);
					num2 = 1;
					continue;
				case 12:
					text += RecordTableEnumerator.b("ᅁぃ❅⭇ⅉ⥋⩍", num);
					num2 = 9;
					continue;
				case 13:
					if (flag)
					{
						num2 = 34;
						continue;
					}
					goto IL_03A9;
				case 14:
					if (!A_0.IsClustered)
					{
						num2 = 0;
						continue;
					}
					goto IL_024B;
				case 15:
					flag2 = true;
					goto IL_02F3;
				case 16:
					num2 = 19;
					continue;
				case 17:
					num2 = 14;
					continue;
				case 18:
					if (A_0.StackValuesBar)
					{
						num2 = 12;
						continue;
					}
					num2 = 20;
					continue;
				case 19:
					if (text.IndexOf(RecordTableEnumerator.b("Ł㵃⩅ⅇ⑉⡋⭍≏", num)) == -1)
					{
						num2 = 6;
						continue;
					}
					goto IL_02A5;
				case 20:
					if (text == RecordTableEnumerator.b("Ł⭃⩅㵇❉≋", num))
					{
						num2 = 26;
						continue;
					}
					goto IL_024B;
				case 21:
					if (A_0.Is3D)
					{
						num2 = 28;
						continue;
					}
					goto IL_036C;
				case 22:
					goto IL_036C;
				case 23:
					goto IL_03F5;
				case 24:
					num2 = 7;
					continue;
				case 25:
					num2 = 10;
					continue;
				case 26:
					num2 = 33;
					continue;
				case 27:
					goto IL_00E8;
				case 28:
					num2 = 35;
					continue;
				case 29:
					goto IL_03CA;
				case 30:
					flag2 = text.IndexOf(RecordTableEnumerator.b("ቁ㵃㑅⥇❉╋⩍", num)) != -1;
					goto IL_02F3;
				case 31:
					text += RecordTableEnumerator.b("煁C", num);
					num2 = 22;
					continue;
				case 32:
					goto IL_03A9;
				case 33:
					if (A_0.Is3D)
					{
						num2 = 24;
						continue;
					}
					goto IL_024B;
				case 34:
					num2 = 8;
					continue;
				case 35:
					if (!flag)
					{
						num2 = 31;
						continue;
					}
					goto IL_036C;
				case 36:
					goto IL_00E3;
				}
				if (A_0 == null)
				{
					num2 = 36;
					continue;
				}
				num2 = 11;
				continue;
				IL_00E8:
				num2 = 18;
				continue;
				IL_024B:
				text += RecordTableEnumerator.b("Ł⡃㍅㭇㹉⥋㱍㕏㙑", num);
				num2 = 2;
				continue;
				IL_02A5:
				num2 = 15;
				continue;
				IL_02F3:
				flag = flag2;
				num2 = 21;
				continue;
				IL_036C:
				num2 = 13;
				continue;
				IL_03A9:
				num2 = 4;
			}
			IL_00E3:
			throw new ArgumentNullException(RecordTableEnumerator.b("⑁⭃㑅╇⭉㡋", num));
			IL_01CA:
			return text;
			IL_0249:
			return ExcelChartType.Column3D.ToString();
			IL_026B:
			return text;
			IL_03CA:
			goto IL_033D;
			IL_03F5:
			if (true)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("⑁⭃㑅╇⭉㡋", num));
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x000D1680 File Offset: 0x000D0680
		private string ᜇ(XlsChartFormat A_0)
		{
			int num = 10;
			int num2 = 20;
			string text3;
			for (;;)
			{
				string text4;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0365;
				default:
				{
					if (false)
					{
					}
					string text;
					string text2;
					switch (num2)
					{
					case 0:
					{
						XlsChartSerieDataFormat dataFormatOrNull;
						if (dataFormatOrNull.BarTopType != TopFormatType.Straight)
						{
							num2 = 14;
							continue;
						}
						num2 = 31;
						continue;
					}
					case 1:
						text = RecordTableEnumerator.b("\u033fⵁ⩃⍅", num);
						goto IL_01E2;
					case 2:
						if (!A_0.IsHorizontalBar)
						{
							num2 = 13;
							continue;
						}
						num2 = 4;
						continue;
					case 3:
						num2 = 19;
						continue;
					case 4:
						text2 = RecordTableEnumerator.b("ȿ⍁㙃", num);
						goto IL_02B6;
					case 5:
						text3 += RecordTableEnumerator.b("ȿ⍁㙃", num);
						num2 = 10;
						continue;
					case 6:
						num2 = 0;
						continue;
					case 7:
						goto IL_02B4;
					case 8:
						if (A_0.DataFormatOrNull != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_00F9;
					case 9:
						num2 = 15;
						continue;
					case 10:
						goto IL_0226;
					case 11:
					{
						XlsChartSerieDataFormat dataFormatOrNull;
						if (dataFormatOrNull.BarTopType == TopFormatType.Straight)
						{
							num2 = 3;
							continue;
						}
						text3 = RecordTableEnumerator.b("ဿ㭁㙃❅╇⍉⡋", num);
						num2 = 17;
						continue;
					}
					case 12:
						text3 += RecordTableEnumerator.b("ȿ⍁㙃", num);
						num2 = 24;
						continue;
					case 13:
						num2 = 30;
						continue;
					case 14:
						num2 = 1;
						continue;
					case 15:
						text4 = RecordTableEnumerator.b("\u033fⵁ⡃㍅╇⑉", num);
						goto IL_0393;
					case 16:
					{
						XlsChartSerieDataFormat dataFormatOrNull = A_0.DataFormatOrNull;
						num2 = 27;
						continue;
					}
					case 17:
						if (A_0.IsHorizontalBar)
						{
							num2 = 5;
							continue;
						}
						return text3;
					case 18:
						num2 = 29;
						continue;
					case 19:
						if (!A_0.IsHorizontalBar)
						{
							num2 = 9;
							continue;
						}
						num2 = 25;
						continue;
					case 21:
						if (A_0.IsHorizontalBar)
						{
							num2 = 12;
							continue;
						}
						return text3;
					case 22:
						if (A_0.FormatRecordType != TBIFFRecord.ChartBar)
						{
							num2 = 7;
							continue;
						}
						text3 = null;
						num2 = 8;
						continue;
					case 23:
						return text3;
					case 24:
						goto IL_0253;
					case 25:
						goto IL_0365;
					case 26:
						goto IL_00CF;
					case 27:
					{
						XlsChartSerieDataFormat dataFormatOrNull;
						if (dataFormatOrNull.BarType == BaseFormatType.Circle)
						{
							num2 = 6;
							continue;
						}
						num2 = 11;
						continue;
					}
					case 28:
						return text3;
					case 29:
						if (A_0.DataFormatOrNull.Serie3DdDataFormatOrNull != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_00F9;
					case 30:
						text2 = RecordTableEnumerator.b("\u033fⵁ⡃㍅╇⑉", num);
						goto IL_02B6;
					case 31:
						text = RecordTableEnumerator.b("\u033f㭁⡃⽅♇⹉⥋㱍", num);
						goto IL_01E2;
					}
					if (A_0 == null)
					{
						num2 = 26;
						continue;
					}
					num2 = 22;
					continue;
					IL_00F9:
					num2 = 2;
					continue;
					IL_01E2:
					text3 = text;
					num2 = 21;
					continue;
					IL_02B6:
					text3 = text2;
					num2 = 23;
					continue;
				}
				}
				IL_0393:
				text3 = text4;
				num2 = 28;
				continue;
				IL_0365:
				text4 = RecordTableEnumerator.b("ȿ⍁㙃", num);
				goto IL_0393;
			}
			IL_00CF:
			throw new ArgumentNullException(RecordTableEnumerator.b("☿ⵁ㙃⭅⥇㹉", num));
			IL_0226:
			if (true)
			{
			}
			IL_0253:
			return text3;
			IL_02B4:
			throw new ArgumentException(RecordTableEnumerator.b("☿ⵁ㙃⭅⥇㹉", num));
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x000D1A30 File Offset: 0x000D0A30
		private string ᜆ(XlsChartFormat A_0)
		{
			int num = 14;
			int num2 = 2;
			string text;
			for (;;)
			{
				string text2;
				switch (num2)
				{
				case 0:
					text += RecordTableEnumerator.b("Ń㹅㡇♉⍋⩍㕏㙑", num);
					num2 = 5;
					continue;
				case 1:
					num2 = 17;
					continue;
				case 3:
					num2 = 8;
					continue;
				case 4:
					goto IL_01E5;
				case 5:
					goto IL_00FA;
				case 6:
					if (A_0.DoughnutHoleSize == 0)
					{
						num2 = 3;
						continue;
					}
					num2 = 9;
					continue;
				case 7:
					if (A_0.FormatRecordType != TBIFFRecord.ChartPie)
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					num2 = 6;
					continue;
				case 8:
					text2 = RecordTableEnumerator.b("ᑃ⽅ⵇ", num);
					goto IL_012C;
				case 9:
					text2 = RecordTableEnumerator.b("C⥅㵇ⵉ\u244b⁍╏♑", num);
					goto IL_012C;
				case 10:
					goto IL_0187;
				case 11:
					goto IL_0075;
				case 12:
					if (A_0.Is3D)
					{
						num2 = 16;
						continue;
					}
					goto IL_0187;
				case 13:
					if (A_0.DataFormatOrNull != null)
					{
						num2 = 15;
						continue;
					}
					return text;
				case 14:
				{
					XlsChartSerieDataFormat dataFormatOrNull;
					if (dataFormatOrNull.PieFormatOrNull != null)
					{
						num2 = 1;
						continue;
					}
					return text;
				}
				case 15:
				{
					XlsChartSerieDataFormat dataFormatOrNull = A_0.DataFormatOrNull;
					num2 = 14;
					continue;
				}
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return text;
					default:
						if (false)
						{
						}
						text += RecordTableEnumerator.b("睃Ʌ", num);
						num2 = 10;
						continue;
					}
					break;
				case 17:
				{
					XlsChartSerieDataFormat dataFormatOrNull;
					if (dataFormatOrNull.Percent > 0)
					{
						num2 = 0;
						continue;
					}
					return text;
				}
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 7;
				continue;
				IL_012C:
				text = text2;
				num2 = 12;
				continue;
				IL_0187:
				num2 = 13;
			}
			IL_0075:
			throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍", num));
			IL_00FA:
			return text;
			IL_01E5:
			throw new ArgumentException(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍", num));
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x000D1C74 File Offset: 0x000D0C74
		private string ᜅ(XlsChartFormat A_0)
		{
			int num = 11;
			if (true)
			{
			}
			int num2 = 1;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00CB;
				case 2:
					goto IL_007E;
				case 3:
					if (A_0.Is3D)
					{
						num2 = 10;
						continue;
					}
					goto IL_01E1;
				case 4:
					if (A_0.FormatRecordType != TBIFFRecord.ChartArea)
					{
						num2 = 16;
						continue;
					}
					num2 = 3;
					continue;
				case 5:
					goto IL_017B;
				case 6:
					goto IL_0158;
				case 7:
					if (A_0.IsCategoryBrokenDown)
					{
						num2 = 15;
						continue;
					}
					goto IL_00CB;
				case 8:
					if (A_0.IsStacked)
					{
						num2 = 11;
						continue;
					}
					return text;
				case 9:
					if (!A_0.IsStacked)
					{
						num2 = 5;
						continue;
					}
					goto IL_01E1;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				case 11:
					text += RecordTableEnumerator.b("ቀ㝂⑄⑆≈⹊⥌", num);
					num2 = 6;
					continue;
				case 12:
					if (A_0.Is3D)
					{
						num2 = 17;
						continue;
					}
					goto IL_0083;
				case 13:
					if (!A_0.RightAngleAxes)
					{
						num2 = 18;
						continue;
					}
					goto IL_01E1;
				case 14:
					goto IL_0083;
				case 15:
					text += RecordTableEnumerator.b("灀獂畄ᝆⱈ㥊⹌⩎㽐❒", num);
					num2 = 0;
					continue;
				case 16:
					goto IL_0111;
				case 17:
					text += RecordTableEnumerator.b("牀\u0742", num);
					num2 = 14;
					continue;
				case 18:
					num2 = 9;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 4;
				continue;
				IL_0083:
				num2 = 7;
				continue;
				IL_00CB:
				num2 = 8;
				continue;
				IL_01E1:
				text = RecordTableEnumerator.b("@ㅂ⁄♆", num);
				num2 = 12;
			}
			IL_007E:
			throw new ArgumentNullException(RecordTableEnumerator.b("❀ⱂ㝄⩆⡈㽊", num));
			IL_0111:
			throw new ArgumentException(RecordTableEnumerator.b("❀ⱂ㝄⩆⡈㽊", num));
			IL_0158:
			return text;
			IL_017B:
			return ExcelChartType.Area3D.ToString();
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x000D1ED0 File Offset: 0x000D0ED0
		private string ᜄ(XlsChartFormat A_0)
		{
			int num = 14;
			int num2 = 6;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					num2 = 10;
					continue;
				case 1:
					goto IL_00D8;
				case 2:
					if (A_0.FormatRecordType != TBIFFRecord.ChartSurface)
					{
						num2 = 1;
						continue;
					}
					text = RecordTableEnumerator.b("ᝃ㍅㩇ⱉⵋⵍ㕏", num);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A5;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 3:
					text += RecordTableEnumerator.b("\u0a43⥅\u0b47╉⁋⅍≏", num);
					num2 = 8;
					continue;
				case 4:
					if (A_0.Rotation == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0073;
				case 5:
					if (A_0.Perspective == 0)
					{
						goto IL_00A5;
					}
					goto IL_0073;
				case 7:
					goto IL_00DD;
				case 8:
					return text;
				case 9:
					if (!A_0.IsFillSurface)
					{
						num2 = 3;
						continue;
					}
					return text;
				case 10:
					if (A_0.Elevation == 90)
					{
						num2 = 11;
						continue;
					}
					goto IL_0073;
				case 11:
					num2 = 5;
					continue;
				case 12:
					text += RecordTableEnumerator.b("\u0743⥅♇㹉⍋㭍≏", num);
					num2 = 14;
					continue;
				case 13:
					goto IL_006E;
				case 14:
					goto IL_00DD;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 2;
				continue;
				IL_0073:
				text += RecordTableEnumerator.b("睃Ʌ", num);
				num2 = 7;
				continue;
				IL_00A5:
				num2 = 12;
				continue;
				IL_00DD:
				num2 = 9;
			}
			IL_006E:
			throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍", num));
			IL_00D8:
			throw new ArgumentException(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍", num));
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x000D20D0 File Offset: 0x000D10D0
		private ExcelChartType ᜃ(XlsChartFormat A_0)
		{
			int num = 2;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					ChartPieType pieChartType;
					switch (pieChartType)
					{
					case ChartPieType.Normal:
						return ExcelChartType.Pie;
					case ChartPieType.Pie:
						return ExcelChartType.PieOfPie;
					case ChartPieType.Bar:
						return ExcelChartType.PieBar;
					default:
						num2 = 1;
						continue;
					}
					break;
				}
				case 1:
					num2 = 2;
					continue;
				case 2:
					goto IL_0053;
				case 4:
					goto IL_0091;
				case 5:
					goto IL_0046;
				case 6:
				{
					if (A_0.FormatRecordType != TBIFFRecord.ChartBoppop)
					{
						num2 = 4;
						continue;
					}
					ChartPieType pieChartType = A_0.PieChartType;
					num2 = 0;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 5;
				}
				else
				{
					num2 = 6;
				}
			}
			IL_0046:
			throw new ArgumentNullException(RecordTableEnumerator.b("帷唹主匽ℿ㙁", num));
			IL_0053:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00EB:
				throw new ArgumentException(RecordTableEnumerator.b("帷唹主匽ℿ㙁", num));
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ApplicationException(RecordTableEnumerator.b("洷吹圻倽⼿㕁⩃晅㭇⽉㹋❍㕏牑⁓⽕⡗㽙牛", num));
			}
			IL_0091:
			goto IL_00EB;
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x000D21F8 File Offset: 0x000D11F8
		private string ᜂ(XlsChartFormat A_0)
		{
			int num = 15;
			int num2 = 6;
			for (;;)
			{
				XlsChartSerieDataFormat defaultPointFormat;
				switch (num2)
				{
				case 0:
				{
					if (A_0.FormatRecordType != TBIFFRecord.ChartRadar)
					{
						num2 = 11;
						continue;
					}
					string text = RecordTableEnumerator.b("ᝄ♆ⵈ⩊㽌", num);
					num2 = 4;
					continue;
				}
				case 1:
				{
					string text = RecordTableEnumerator.b("ᝄ♆ⵈ⩊㽌", num);
					num2 = 5;
					continue;
				}
				case 2:
				{
					string text;
					return text;
				}
				case 3:
					goto IL_006A;
				case 4:
					if (!A_0.IsMarker)
					{
						goto IL_011F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A1;
					default:
						if (false)
						{
						}
						num2 = 12;
						continue;
					}
					break;
				case 5:
				{
					if (defaultPointFormat.IsMarker)
					{
						num2 = 10;
						continue;
					}
					string text;
					return text;
				}
				case 7:
				{
					if (defaultPointFormat.HasBorder)
					{
						num2 = 1;
						continue;
					}
					string text;
					return text;
				}
				case 8:
					goto IL_011F;
				case 9:
					num2 = 7;
					continue;
				case 10:
				{
					string text;
					text += RecordTableEnumerator.b("ࡄ♆㭈⁊⡌㵎≐", num);
					num2 = 2;
					continue;
				}
				case 11:
					goto IL_00D4;
				case 12:
				{
					string text;
					text += RecordTableEnumerator.b("ࡄ♆㭈⁊⡌㵎≐", num);
					goto IL_00A1;
				}
				case 13:
				{
					if (defaultPointFormat != null)
					{
						num2 = 9;
						continue;
					}
					string text;
					return text;
				}
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
				IL_00A1:
				num2 = 8;
				continue;
				IL_011F:
				defaultPointFormat = ((XlsChartDataPointsCollection)this.DataPoints).DefaultPointFormat;
				num2 = 13;
			}
			IL_006A:
			throw new ArgumentNullException(RecordTableEnumerator.b("⍄⡆㭈♊ⱌ㭎", num));
			IL_00D4:
			throw new ArgumentException(RecordTableEnumerator.b("⍄⡆㭈♊ⱌ㭎", num));
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x000D23E8 File Offset: 0x000D13E8
		private string ᜁ(XlsChartFormat A_0)
		{
			int num = 13;
			int num2 = 6;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					goto IL_01E1;
				case 1:
					num2 = 20;
					continue;
				case 2:
					goto IL_012E;
				case 3:
				{
					bool flag = true;
					num2 = 12;
					continue;
				}
				case 4:
					goto IL_00B4;
				case 5:
					goto IL_02D9;
				case 7:
					goto IL_0178;
				case 8:
					if (!A_0.IsMarker)
					{
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					goto IL_017D;
				case 9:
				{
					bool flag;
					if (flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_01E1;
				}
				case 10:
				{
					bool flag;
					if (!flag)
					{
						num2 = 13;
						continue;
					}
					goto IL_02D9;
				}
				case 11:
					text += RecordTableEnumerator.b("၂ㅄ♆⩈⁊⡌⭎", num);
					goto IL_0219;
				case 12:
					goto IL_02AC;
				case 13:
					num2 = 8;
					continue;
				case 14:
					if (A_0.StackValuesLine)
					{
						num2 = 11;
						continue;
					}
					return text;
				case 15:
					goto IL_019F;
				case 16:
					if (A_0.FormatRecordType != TBIFFRecord.ChartLine)
					{
						num2 = 7;
						continue;
					}
					num2 = 17;
					continue;
				case 17:
				{
					if (A_0.Is3D)
					{
						num2 = 2;
						continue;
					}
					bool flag = false;
					XlsChartSerieDataFormat defaultPointFormat = ((XlsChartDataPointsCollection)this.DataPoints).DefaultPointFormat;
					num2 = 19;
					continue;
				}
				case 18:
					if (A_0.ShowAsPercentsLine)
					{
						num2 = 22;
						continue;
					}
					goto IL_019F;
				case 19:
				{
					XlsChartSerieDataFormat defaultPointFormat;
					if (defaultPointFormat != null)
					{
						num2 = 25;
						continue;
					}
					goto IL_02AC;
				}
				case 20:
				{
					XlsChartSerieDataFormat defaultPointFormat;
					if (defaultPointFormat.IsMarker)
					{
						num2 = 23;
						continue;
					}
					goto IL_01E1;
				}
				case 21:
					return text;
				case 22:
					text += RecordTableEnumerator.b("牂畄睆᥈⹊㽌ⱎ㑐㵒⅔", num);
					num2 = 15;
					continue;
				case 23:
					goto IL_017D;
				case 24:
				{
					XlsChartSerieDataFormat defaultPointFormat;
					if (defaultPointFormat.HasBorder)
					{
						num2 = 3;
						continue;
					}
					goto IL_02AC;
				}
				case 25:
					num2 = 24;
					continue;
				}
				if (!(A_0 == null))
				{
					num2 = 16;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0219;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				IL_017D:
				text += RecordTableEnumerator.b("โ⑄㕆≈⹊㽌㱎", num);
				num2 = 0;
				continue;
				IL_019F:
				num2 = 14;
				continue;
				IL_01E1:
				num2 = 18;
				continue;
				IL_0219:
				num2 = 21;
				continue;
				IL_02AC:
				text = RecordTableEnumerator.b("གⱄ⥆ⱈ", num);
				num2 = 10;
				continue;
				IL_02D9:
				num2 = 9;
			}
			IL_00B4:
			throw new ArgumentNullException(RecordTableEnumerator.b("╂⩄㕆⑈⩊㥌", num));
			IL_012E:
			return ExcelChartType.Line3D.ToString();
			IL_0178:
			throw new ArgumentException(RecordTableEnumerator.b("╂⩄㕆⑈⩊㥌", num));
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x000D26F0 File Offset: 0x000D16F0
		private string ᜀ(XlsChartFormat A_0)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 41;
				string text;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0179;
					case 1:
						goto IL_04AF;
					case 2:
						num2 = 31;
						continue;
					case 3:
						if (A_0.IsSmoothed)
						{
							num2 = 30;
							continue;
						}
						goto IL_0133;
					case 4:
						num2 = 10;
						continue;
					case 5:
						goto IL_045C;
					case 6:
						goto IL_039C;
					case 7:
						goto IL_037C;
					case 8:
					{
						XlsChartSerieDataFormat dataFormatOrNull;
						if (dataFormatOrNull.SerieFormatOrNull != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_040C;
					}
					case 9:
						goto IL_0288;
					case 10:
					{
						XlsChartSerieDataFormat defaultPointFormat;
						if (!defaultPointFormat.HasBorderLine)
						{
							num2 = 1;
							continue;
						}
						goto IL_010D;
					}
					case 11:
					{
						if (A_0.IsBubbles)
						{
							num2 = 35;
							continue;
						}
						XlsChartSerieDataFormat defaultPointFormat = ((XlsChartDataPointsCollection)this.DataPoints).DefaultPointFormat;
						bool hasBorder = defaultPointFormat.HasBorder;
						text = RecordTableEnumerator.b("椹弻弽㐿㙁⅃㑅", num);
						if (true)
						{
						}
						num2 = 13;
						continue;
					}
					case 12:
						goto IL_0461;
					case 13:
					{
						bool hasBorder;
						if (hasBorder)
						{
							num2 = 28;
							continue;
						}
						goto IL_039C;
					}
					case 14:
						goto IL_017E;
					case 15:
					{
						XlsChartSerieDataFormat dataFormatOrNull;
						if (dataFormatOrNull.Is3DBubbles)
						{
							num2 = 0;
							continue;
						}
						goto IL_040C;
					}
					case 16:
						num2 = 15;
						continue;
					case 17:
					{
						XlsChartSerieDataFormat defaultPointFormat;
						if (!defaultPointFormat.IsSmoothed)
						{
							num2 = 6;
							continue;
						}
						goto IL_0217;
					}
					case 18:
						if (A_0.DataFormatOrNull != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_040C;
					case 19:
						text = ExcelChartType.ScatterLine.ToString();
						num2 = 9;
						continue;
					case 20:
					{
						bool hasBorder;
						if (!hasBorder)
						{
							num2 = 2;
							continue;
						}
						goto IL_037C;
					}
					case 21:
						goto IL_037C;
					case 22:
						goto IL_01E4;
					case 23:
					{
						XlsChartSerieDataFormat dataFormatOrNull = A_0.DataFormatOrNull;
						num2 = 8;
						continue;
					}
					case 24:
						num2 = 34;
						continue;
					case 25:
						goto IL_010D;
					case 26:
						if (text == RecordTableEnumerator.b("椹弻弽㐿㙁⅃㑅", num))
						{
							num2 = 19;
							continue;
						}
						return text;
					case 27:
						if (A_0.FormatRecordType != TBIFFRecord.ChartScatter)
						{
							num2 = 5;
							continue;
						}
						num2 = 18;
						continue;
					case 28:
						num2 = 17;
						continue;
					case 29:
					{
						bool hasBorder;
						if (hasBorder)
						{
							num2 = 4;
							continue;
						}
						goto IL_04AF;
					}
					case 30:
						goto IL_0217;
					case 31:
						if (A_0.IsLine)
						{
							num2 = 25;
							continue;
						}
						goto IL_037C;
					case 32:
						goto IL_0108;
					case 33:
						if (A_0.IsMarker)
						{
							num2 = 12;
							continue;
						}
						goto IL_01E4;
					case 34:
					{
						XlsChartSerieDataFormat defaultPointFormat;
						if (!defaultPointFormat.IsMarker)
						{
							num2 = 14;
							continue;
						}
						goto IL_0461;
					}
					case 35:
						goto IL_042F;
					case 36:
					{
						bool hasBorder;
						if (!hasBorder)
						{
							num2 = 39;
							continue;
						}
						goto IL_0133;
					}
					case 37:
						num2 = 33;
						continue;
					case 38:
					{
						bool hasBorder;
						if (!hasBorder)
						{
							num2 = 37;
							continue;
						}
						goto IL_01E4;
					}
					case 39:
						num2 = 3;
						continue;
					case 40:
					{
						bool hasBorder;
						if (hasBorder)
						{
							num2 = 24;
							continue;
						}
						goto IL_017E;
					}
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_019E;
					default:
						if (false)
						{
						}
						if (A_0 == null)
						{
							num2 = 32;
							continue;
						}
						num2 = 27;
						continue;
					}
					IL_010D:
					text += RecordTableEnumerator.b("瘹唻倽┿", num);
					num2 = 7;
					continue;
					IL_0133:
					num2 = 29;
					continue;
					IL_017E:
					num2 = 38;
					continue;
					IL_01E4:
					num2 = 26;
					continue;
					IL_0217:
					text += RecordTableEnumerator.b("椹儻儽⼿㙁ⱃ⍅ⱇى╋⁍㕏", num);
					num2 = 21;
					continue;
					IL_037C:
					num2 = 40;
					continue;
					IL_039C:
					num2 = 36;
					continue;
					IL_040C:
					num2 = 11;
					continue;
					IL_0461:
					text += RecordTableEnumerator.b("眹崻䰽⬿❁㙃㕅", num);
					num2 = 22;
					continue;
					IL_04AF:
					num2 = 20;
				}
				IL_0108:
				throw new ArgumentNullException(RecordTableEnumerator.b("尹医䰽ⴿ⍁ぃ", num));
				IL_0179:
				return ExcelChartType.Bubble3D.ToString();
				IL_019E:
				throw new ArgumentException(RecordTableEnumerator.b("尹医䰽ⴿ⍁ぃ", num));
				IL_0288:
				return text;
				IL_042F:
				return ExcelChartType.Bubble.ToString();
				IL_045C:
				goto IL_019E;
			}
			}
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x000D2BD0 File Offset: 0x000D1BD0
		internal void ᜁ(ExcelChartType A_0, bool A_1)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0041;
				case 1:
					goto IL_0043;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0041;
					default:
						if (false)
						{
						}
						if (this.SerieType != A_0)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				case 4:
					return;
				}
				if (!this.ᜍ.Loading)
				{
					if (true)
					{
					}
					num = 0;
					continue;
				}
				goto IL_0043;
				IL_0041:
				num = 2;
				continue;
				IL_0043:
				this.ᜏ.TypeChanging = true;
				this.ᜀ(A_0, A_1);
				this.\u1713 = A_0;
				this.ᜏ.TypeChanging = false;
				num = 4;
			}
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x000D2C98 File Offset: 0x000D1C98
		private void ᜀ(ExcelChartType A_0, bool A_1)
		{
			int num = 14;
			for (;;)
			{
				this.m_dataPoints.Clear();
				this.ᜏ.HasDataTable = false;
				this.HasErrorBarsX = false;
				this.HasErrorBarsY = false;
				this.\u171E.Clear();
				ExcelChartType chartType = this.ᜏ.ChartType;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜏ.PrimaryParentAxis.ᜄ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_014F;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 14;
							continue;
						}
						break;
					case 1:
						if (this.ᜏ.Series.Count == 1)
						{
							num2 = 11;
							continue;
						}
						num2 = 17;
						continue;
					case 2:
						if (Array.IndexOf<ExcelChartType>(XlsChart.ᜬ, A_0) != -1)
						{
							num2 = 0;
							continue;
						}
						goto IL_02B2;
					case 3:
						num2 = 16;
						continue;
					case 4:
					{
						XlsChartFormat commonSerieFormat;
						if (this.ᜀ(commonSerieFormat, A_0))
						{
							num2 = 7;
							continue;
						}
						num2 = 19;
						continue;
					}
					case 5:
						if (Array.IndexOf<ExcelChartType>(XlsChart.ᜫ, chartType) != -1)
						{
							num2 = 18;
							continue;
						}
						goto IL_0215;
					case 6:
						goto IL_0293;
					case 7:
						return;
					case 8:
						if (chartType == ExcelChartType.Bubble)
						{
							num2 = 20;
							continue;
						}
						num2 = 2;
						continue;
					case 9:
						if (Array.IndexOf<ExcelChartType>(XlsChart.ᜮ, chartType) != -1)
						{
							num2 = 15;
							continue;
						}
						goto IL_014F;
					case 10:
						num2 = 8;
						continue;
					case 11:
						goto IL_0136;
					case 12:
						num2 = 13;
						continue;
					case 13:
						if (A_0 != ExcelChartType.Bubble3D)
						{
							num2 = 3;
							continue;
						}
						goto IL_013B;
					case 14:
						goto IL_01D7;
					case 15:
						goto IL_00C8;
					case 16:
						if (chartType != ExcelChartType.Bubble3D)
						{
							num2 = 10;
							continue;
						}
						goto IL_013B;
					case 17:
					{
						if (Array.IndexOf<ExcelChartType>(XlsChart.ᜫ, A_0) == -1)
						{
							num2 = 6;
							continue;
						}
						XlsChartFormat commonSerieFormat = this.GetCommonSerieFormat();
						num2 = 4;
						continue;
					}
					case 18:
						num2 = 1;
						continue;
					case 19:
						if (A_0 != ExcelChartType.Bubble)
						{
							num2 = 12;
							continue;
						}
						goto IL_013B;
					case 20:
						goto IL_0267;
					}
					break;
					IL_014F:
					num2 = 5;
				}
			}
			IL_00C8:
			this.ᜀ(A_0);
			return;
			IL_0136:
			goto IL_0215;
			IL_013B:
			throw new ArgumentException(RecordTableEnumerator.b("\u0743⹅⥇⑉⭋⭍灏⅑ㅓ\u2455ㅗ㽙籛⩝ᥟቡţ䙥\u0e67୩իɭᕯᙱ婳", num));
			IL_01D7:
			goto IL_02B2;
			IL_0215:
			this.ᜏ.ᜁ(A_0, A_1);
			return;
			IL_0267:
			goto IL_013B;
			IL_0293:
			throw new ArgumentException(RecordTableEnumerator.b("\u0743⹅⥇⑉⭋⭍灏⅑ㅓ\u2455ㅗ㽙籛⩝ᥟቡţ䙥\u0e67୩իɭᕯᙱ婳", num));
			IL_02B2:
			this.ᜁ(A_0);
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x000D2F60 File Offset: 0x000D1F60
		private void ᜁ(ExcelChartType A_0)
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
			this.ᜏ.IsManuallyFormatted = true;
			XlsChartFormat xlsChartFormat = this.ᜏ.PrimaryParentAxis.ᜆ().ᜀ(A_0, this.SerieType, base.ReservedHandle, this.ᜏ, this);
			this.ChartGroup = xlsChartFormat.DrawingZOrder;
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x000D2FE0 File Offset: 0x000D1FE0
		private bool ᜀ(XlsChartFormat A_0, ExcelChartType A_1)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				string text2;
				XlsChartDataPoint xlsChartDataPoint;
				XlsChartSerieDataFormat dataFormatOrNull;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						num2 = 12;
						continue;
					case 1:
						if (text != text2)
						{
							num2 = 2;
							continue;
						}
						goto IL_00F8;
					case 2:
						return false;
					case 3:
						if (text == RecordTableEnumerator.b("ሿ⍁⁃❅㩇", num))
						{
							num2 = 17;
							continue;
						}
						goto IL_01C8;
					case 4:
						goto IL_026D;
					case 5:
						num2 = 9;
						continue;
					case 7:
						num2 = 18;
						continue;
					case 8:
						goto IL_01A2;
					case 9:
					{
						string text3;
						if (!(text3 == RecordTableEnumerator.b("ȿ㝁♃⑅⑇⽉", num)))
						{
							num2 = 11;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F8;
						default:
							goto IL_0225;
						}
						break;
					}
					case 10:
						goto IL_00AB;
					case 11:
						num2 = 14;
						continue;
					case 12:
						if (A_1 != ExcelChartType.RadarFilled)
						{
							num2 = 4;
							continue;
						}
						goto IL_01C8;
					case 13:
						num2 = 8;
						continue;
					case 14:
					{
						string text3;
						if (!(text3 == RecordTableEnumerator.b("\u0c3f⭁⩃⍅", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_0152;
					}
					case 15:
					{
						string text3;
						if ((text3 = text) != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_01A2;
					}
					case 16:
						if (this.SerieType != ExcelChartType.RadarFilled)
						{
							num2 = 0;
							continue;
						}
						goto IL_01C8;
					case 17:
						num2 = 16;
						continue;
					case 18:
					{
						string text3;
						if (!(text3 == RecordTableEnumerator.b("ጿ⅁╃㉅㱇⽉㹋", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_0199;
					}
					case 19:
						if (this.SerieType != A_1)
						{
							num2 = 21;
							continue;
						}
						return true;
					case 20:
						goto IL_0248;
					case 21:
						A_0.ᜂ(A_1, false);
						num2 = 20;
						continue;
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 10;
						continue;
					}
					text = XlsChartFormat.ᜉ(this.SerieType);
					text2 = XlsChartFormat.ᜉ(A_1);
					num2 = 1;
					continue;
					IL_00F8:
					text2 = A_1.ToString();
					xlsChartDataPoint = (XlsChartDataPoint)this.m_dataPoints.DefaultDataPoint;
					dataFormatOrNull = xlsChartDataPoint.DataFormatOrNull;
					num2 = 3;
					continue;
					IL_01A2:
					num2 = 19;
					continue;
					IL_01C8:
					num2 = 15;
				}
				IL_00AB:
				throw new ArgumentNullException(RecordTableEnumerator.b("☿ⵁ㙃⭅⥇㹉", num));
				IL_0152:
				this.ᜀ(A_0, A_1, text2);
				return true;
				IL_0199:
				dataFormatOrNull.ChangeScatterDataFormat(A_1);
				return true;
				IL_0225:
				if (false)
				{
				}
				xlsChartDataPoint.ChangeIntimateBuble(A_1);
				return true;
				IL_0248:
				return true;
				IL_026D:
				dataFormatOrNull.ChangeRadarDataFormat(A_1);
				return true;
			}
			}
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x000D32EC File Offset: 0x000D22EC
		private void ᜀ(XlsChartFormat A_0, ExcelChartType A_1, string A_2)
		{
			int num = 1;
			bool flag = A_2.IndexOf(RecordTableEnumerator.b("稶堸䤺嘼娾㍀あ", num)) != -1;
			if (A_0.IsMarker == flag)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005D;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				IL_005D:
				A_0.ᜂ(A_1, false);
				return;
			}
			Dictionary<ExcelChartType, ExcelChartType> dictionary = new Dictionary<ExcelChartType, ExcelChartType>(7);
			this.ᜀ(dictionary);
			A_0.ᜂ(dictionary[A_1], false);
			XlsChartDataPoint xlsChartDataPoint = (XlsChartDataPoint)this.DataPoints.DefaultDataPoint;
			((XlsChartSerieDataFormat)xlsChartDataPoint.DataFormat).ChangeLineDataFormat(A_1);
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x000D33A0 File Offset: 0x000D23A0
		private void ᜀ(Dictionary<ExcelChartType, ExcelChartType> A_0)
		{
			int num = 13;
			if (true)
			{
			}
			if (A_0 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("⭂⑄㑆ⅈ", num));
			}
			A_0.Add(ExcelChartType.Line, ExcelChartType.LineMarkers);
			A_0.Add(ExcelChartType.LineStacked, ExcelChartType.LineMarkersStacked);
			A_0.Add(ExcelChartType.Line100PercentStacked, ExcelChartType.LineMarkers100PercentStacked);
			A_0.Add(ExcelChartType.LineMarkersStacked, ExcelChartType.LineStacked);
			A_0.Add(ExcelChartType.LineMarkers100PercentStacked, ExcelChartType.Line100PercentStacked);
			A_0.Add(ExcelChartType.LineMarkers, ExcelChartType.Line);
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x000D343C File Offset: 0x000D243C
		private void ᜀ(ExcelChartType A_0)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				XlsChartFormat xlsChartFormat;
				XlsChartFormatCollection xlsChartFormatCollection;
				for (;;)
				{
					xlsChartFormat = this.ᜀ(A_0, this.UsePrimaryAxis, true);
					XlsChartFormat commonSerieFormat = this.GetCommonSerieFormat();
					int drawingZOrder = commonSerieFormat.DrawingZOrder;
					int num2 = 19;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							bool flag;
							if (flag)
							{
								num2 = 15;
								continue;
							}
							goto IL_0319;
						}
						case 1:
						{
							bool flag2;
							if (!flag2)
							{
								xlsChartFormatCollection = this.ᜏ.PrimaryFormats;
								num2 = 16;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_027C;
							default:
								if (false)
								{
								}
								num2 = 9;
								continue;
							}
							break;
						}
						case 2:
							this.ᜏ.PrimaryParentAxis.ᜆ().Remove(commonSerieFormat);
							num2 = 3;
							continue;
						case 3:
							goto IL_014B;
						case 4:
						{
							bool flag2;
							if (flag2)
							{
								num2 = 17;
								continue;
							}
							goto IL_00B3;
						}
						case 5:
							goto IL_011A;
						case 6:
							this.ChartGroup = xlsChartFormat.DrawingZOrder;
							num2 = 12;
							continue;
						case 7:
							goto IL_0269;
						case 8:
							goto IL_0317;
						case 9:
							xlsChartFormatCollection = this.ᜏ.SecondaryFormats;
							this.ᜏ.SecondaryParentAxis.ᜁ(true);
							num2 = 7;
							continue;
						case 10:
							this.ChartGroup = ((this.ChartGroup == 0) ? 1 : 0);
							this.ᜏ.PrimaryParentAxis.ᜆ().Remove(commonSerieFormat);
							num2 = 8;
							continue;
						case 11:
							goto IL_02BB;
						case 12:
							if (this.ᜐ.ᜅ(drawingZOrder) == 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_014B;
						case 13:
							if (this.ᜐ.ᜀ(A_0, this.UsePrimaryAxis) == this.ᜐ.Count)
							{
								num2 = 14;
								continue;
							}
							return;
						case 14:
							this.ᜏ.ChartType = this.SerieType;
							num2 = 5;
							continue;
						case 15:
							num2 = 10;
							continue;
						case 16:
							goto IL_0269;
						case 17:
							num2 = 18;
							continue;
						case 18:
						{
							int count;
							if (count != 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_00B3;
						}
						case 19:
						{
							if (xlsChartFormat != null)
							{
								num2 = 6;
								continue;
							}
							bool flag = this.ᜐ.ᜅ(drawingZOrder) == 1;
							bool flag2 = Array.IndexOf<ExcelChartType>(XlsChart.ᜭ, A_0) != -1;
							int count = this.ᜏ.SecondaryFormats.Count;
							num2 = 4;
							continue;
						}
						}
						break;
						IL_00B3:
						num2 = 1;
						continue;
						IL_014B:
						this.ᜀ(xlsChartFormat, A_0);
						num2 = 13;
						continue;
						IL_027C:
						num2 = 0;
						continue;
						IL_0269:
						xlsChartFormat = new ChartFormat((spr\u2158)base.ReservedHandle, xlsChartFormatCollection);
						goto IL_027C;
					}
				}
				IL_011A:
				if (true)
				{
				}
				return;
				IL_02BB:
				throw new ArgumentException(RecordTableEnumerator.b("Łⱃ❅♇ⵉ⥋湍⍏㝑♓㽕㵗穙⡛❝\u105fݡ䑣e१\u0369k୭ᑯ山", num));
				IL_0317:
				IL_0319:
				xlsChartFormat.ᜂ(A_0, false);
				xlsChartFormat.DrawingZOrder = this.ᜐ.FindOrderByType(A_0);
				xlsChartFormatCollection.Add(xlsChartFormat);
				this.ChartGroup = xlsChartFormat.DrawingZOrder;
				return;
			}
			}
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x000D3794 File Offset: 0x000D2794
		internal XlsChartFormat ᜀ(ExcelChartType A_0, bool A_1, bool A_2)
		{
			switch (0)
			{
			default:
			{
				XlsChartFormat xlsChartFormat;
				for (;;)
				{
					string text = XlsChartFormat.ᜉ(A_0);
					List<int> list = new List<int>(6);
					xlsChartFormat = null;
					int num = 0;
					int count = this.ᜐ.Count;
					int num2 = 12;
					for (;;)
					{
						int chartGroup;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A5;
							default:
							{
								if (false)
								{
								}
								XlsChartSerie xlsChartSerie;
								xlsChartFormat = xlsChartSerie.GetCommonSerieFormat();
								num2 = 5;
								continue;
							}
							}
							break;
						case 1:
							goto IL_007D;
						case 2:
							if (A_2)
							{
								goto IL_00A5;
							}
							return xlsChartFormat;
						case 3:
							goto IL_00E4;
						case 4:
							return xlsChartFormat;
						case 5:
							if (A_2)
							{
								num2 = 8;
								continue;
							}
							goto IL_0093;
						case 6:
						{
							XlsChartSerie xlsChartSerie;
							if (A_1 != xlsChartSerie.UsePrimaryAxis)
							{
								num2 = 11;
								continue;
							}
							return xlsChartFormat;
						}
						case 7:
						{
							XlsChartSerie xlsChartSerie;
							if (text == XlsChartFormat.ᜉ(xlsChartSerie.SerieType))
							{
								num2 = 0;
								continue;
							}
							goto IL_007D;
						}
						case 8:
							num2 = 6;
							continue;
						case 9:
							if (!list.Contains(chartGroup))
							{
								num2 = 10;
								continue;
							}
							goto IL_0151;
						case 10:
							num2 = 7;
							continue;
						case 11:
							goto IL_0093;
						case 12:
							goto IL_00E4;
						case 13:
						{
							if (num >= count)
							{
								num2 = 4;
								continue;
							}
							XlsChartSerie xlsChartSerie = (XlsChartSerie)this.ᜐ[num];
							chartGroup = xlsChartSerie.ChartGroup;
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						case 14:
							goto IL_0151;
						}
						break;
						IL_007D:
						list.Add(chartGroup);
						num2 = 14;
						continue;
						IL_0093:
						num2 = 2;
						continue;
						IL_00A5:
						num2 = 1;
						continue;
						IL_00E4:
						num2 = 13;
						continue;
						IL_0151:
						num++;
						num2 = 3;
					}
				}
				return xlsChartFormat;
			}
			}
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x000D397C File Offset: 0x000D297C
		public void UpdateFormula(int currentIndex, int srcIndex, Rectangle srcRect, int destIndex, Rectangle destRect)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0121;
				case 1:
					if (this.ᜈ != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					goto IL_0053;
				case 4:
				{
					sprᢀ sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToBubbles];
					this.Bubbles = this.ᜀ(sprᢀ, currentIndex, srcIndex, srcRect, destIndex, destRect);
					num = 6;
					continue;
				}
				case 5:
				{
					sprᢀ sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToCategories];
					this.CategoryLabels = this.ᜀ(sprᢀ, currentIndex, srcIndex, srcRect, destIndex, destRect);
					if (true)
					{
					}
					num = 2;
					continue;
				}
				case 6:
					return;
				case 7:
				{
					sprᢀ sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToValues];
					this.Values = this.ᜀ(sprᢀ, currentIndex, srcIndex, srcRect, destIndex, destRect);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0121;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				case 8:
					if (this.ᜇ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0053;
				}
				if (this.ᜆ != null)
				{
					num = 7;
					continue;
				}
				goto IL_0121;
				IL_0053:
				num = 1;
				continue;
				IL_0121:
				num = 8;
			}
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x000D3AD0 File Offset: 0x000D2AD0
		private IXLSRange ᜀ(sprᢀ A_0, int A_1, int A_2, Rectangle A_3, int A_4, Rectangle A_5)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				List<Ptg> list;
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
						switch (num)
						{
						case 1:
						{
							int num2;
							int num3;
							if (num2 >= num3)
							{
								num = 4;
								continue;
							}
							Ptg[] array;
							Ptg ptg = array[num2];
							Ptg[] array2 = this.ᜀ(ptg, A_1, A_2, A_3, A_4, A_5);
							list.AddRange(array2);
							num2++;
							num = 2;
							continue;
						}
						case 2:
							goto IL_00C8;
						case 3:
							goto IL_00C8;
						case 4:
							goto IL_00E4;
						case 5:
							goto IL_0072;
						}
						goto IL_0066;
						IL_00C8:
						num = 1;
						continue;
						IL_0066:
						if (A_0 != null)
						{
							Ptg[] array = A_0.ᜆ();
							list = new List<Ptg>();
							int num2 = 0;
							int num3 = array.Length;
							num = 3;
							continue;
						}
						break;
					}
					num = 5;
				}
				IL_0072:
				return null;
				IL_00E4:
				A_0.ᜀ(list.ToArray());
				return this.ᜀ(A_0);
			}
			}
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x000D3BD8 File Offset: 0x000D2BD8
		private Ptg[] ᜀ(Ptg A_0, int A_1, int A_2, Rectangle A_3, int A_4, Rectangle A_5)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				Rectangle rectangle;
				int num3;
				for (;;)
				{
					spr\u21F8 spr_u21F;
					sprẄ sprẄ;
					switch (num2)
					{
					case 0:
						if (spr_u21F == null)
						{
							num2 = 12;
							continue;
						}
						rectangle = spr_u21F.ᜀ();
						num2 = 14;
						continue;
					case 1:
						goto IL_0131;
					case 2:
						if (num3 != A_2)
						{
							num2 = 16;
							continue;
						}
						goto IL_022D;
					case 3:
						if (sprẄ == null)
						{
							num2 = 11;
							continue;
						}
						num3 = (int)sprẄ.ᜁ();
						num2 = 2;
						continue;
					case 4:
						if (UtilityMethods.ᜀ(A_3, rectangle))
						{
							num2 = 19;
							continue;
						}
						goto IL_02B2;
					case 5:
						num2 = 20;
						continue;
					case 6:
						goto IL_01F3;
					case 7:
						goto IL_01E2;
					case 8:
						goto IL_0098;
					case 9:
						goto IL_0204;
					case 11:
						goto IL_029D;
					case 12:
						goto IL_0252;
					case 13:
						num2 = 4;
						continue;
					case 14:
						if (num3 == A_2)
						{
							num2 = 5;
							continue;
						}
						goto IL_02B2;
					case 15:
						if (num3 == A_4)
						{
							num2 = 23;
							continue;
						}
						goto IL_0326;
					case 16:
						num2 = 6;
						continue;
					case 17:
						if (UtilityMethods.ᜀ(A_5, rectangle))
						{
							num2 = 22;
							continue;
						}
						goto IL_0326;
					case 18:
						if (true)
						{
						}
						if (A_2 == A_4)
						{
							num2 = 13;
							continue;
						}
						goto IL_02B2;
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F3;
						default:
							goto IL_0181;
						}
						break;
					case 20:
						if (A_3.Contains(rectangle))
						{
							num2 = 7;
							continue;
						}
						num2 = 18;
						continue;
					case 21:
						if (A_5.Contains(rectangle))
						{
							num2 = 1;
							continue;
						}
						num2 = 17;
						continue;
					case 22:
						goto IL_01BB;
					case 23:
						num2 = 21;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 8;
						continue;
					}
					sprẄ = A_0 as sprẄ;
					num2 = 3;
					continue;
					IL_01F3:
					if (num3 == A_4)
					{
						num2 = 9;
						continue;
					}
					IL_022D:
					spr_u21F = A_0 as spr\u21F8;
					num2 = 0;
					continue;
					IL_02B2:
					num2 = 15;
				}
				IL_0098:
				throw new ArgumentNullException(RecordTableEnumerator.b("䌶嘸债堼儾", num));
				IL_0131:
				return new Ptg[0];
				IL_0181:
				if (false)
				{
				}
				Ptg ptg = this.ᜁ(A_0, A_2, rectangle, A_3, A_5);
				return new Ptg[] { ptg };
				IL_01BB:
				Ptg ptg2 = this.ᜀ(A_0, num3, rectangle, A_3, A_5);
				return new Ptg[] { ptg2 };
				IL_01E2:
				bool flag;
				return new Ptg[] { A_0.Offset(A_1, -1, -1, A_2, A_3, A_4, A_5, out flag, this.ᜍ) };
				IL_0204:
				return new Ptg[] { A_0 };
				IL_0252:
				return new Ptg[] { A_0 };
				IL_029D:
				return new Ptg[] { A_0 };
				IL_0326:
				return new Ptg[] { A_0 };
			}
			}
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x000D3F1C File Offset: 0x000D2F1C
		private Ptg ᜁ(Ptg A_0, int A_1, Rectangle A_2, Rectangle A_3, Rectangle A_4)
		{
			switch (0)
			{
			default:
			{
				int num3;
				int num5;
				int num6;
				int num7;
				for (;;)
				{
					bool flag = UtilityMethods.ᜀ(A_3, A_2.Left, A_2.Top);
					bool flag2 = UtilityMethods.ᜀ(A_3, A_2.Right, A_2.Bottom);
					if (true)
					{
					}
					int num = 12;
					for (;;)
					{
						int num2;
						int num4;
						switch (num)
						{
						case 0:
							if (num2 == 0)
							{
								num = 8;
								continue;
							}
							goto IL_0329;
						case 1:
							if (A_2.Height == 0)
							{
								goto IL_0183;
							}
							goto IL_0329;
						case 2:
							num = 19;
							continue;
						case 3:
							if (!flag2)
							{
								num = 9;
								continue;
							}
							goto IL_014B;
						case 4:
							if (flag)
							{
								num = 13;
								continue;
							}
							num3 = Math.Min(A_2.Right + num4, A_2.Left);
							num5 = Math.Max(A_2.Right + num4, A_3.Left - 1);
							num = 18;
							continue;
						case 5:
							num = 3;
							continue;
						case 6:
							if (flag)
							{
								num = 14;
								continue;
							}
							num6 = Math.Min(A_2.Bottom + num2, A_2.Top);
							num7 = Math.Max(A_2.Bottom + num2, A_3.Top - 1);
							num = 15;
							continue;
						case 7:
							num = 0;
							continue;
						case 8:
							num = 4;
							continue;
						case 9:
							return A_0;
						case 10:
							if (A_2.Width == 0)
							{
								num = 2;
								continue;
							}
							return A_0;
						case 11:
							goto IL_01D0;
						case 12:
							if (!flag)
							{
								num = 5;
								continue;
							}
							goto IL_014B;
						case 13:
							num3 = Math.Min(A_2.Left + num4, A_3.Right + 1);
							num5 = Math.Max(A_2.Left + num4, A_2.Right);
							num = 16;
							continue;
						case 14:
							num6 = Math.Min(A_2.Top + num2, A_3.Bottom + 1);
							num7 = Math.Max(A_2.Top + num2, A_2.Bottom);
							num = 11;
							continue;
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0183;
							default:
								goto IL_031E;
							}
							break;
						case 16:
							goto IL_03D1;
						case 17:
							num = 6;
							continue;
						case 18:
							goto IL_02A4;
						case 19:
							if (num4 == 0)
							{
								num = 17;
								continue;
							}
							return A_0;
						}
						break;
						IL_014B:
						num4 = A_4.Left - A_3.Left;
						num2 = A_4.Top - A_3.Top;
						num = 1;
						continue;
						IL_0183:
						num = 7;
						continue;
						IL_0329:
						num = 10;
					}
				}
				IL_00E1:
				return FormulaUtil.ᜀ(A_0.TokenCode, new object[] { A_1, A_2.Top, num3, A_2.Bottom, num5, 0, 0 });
				IL_01D0:
				IL_01FE:
				return FormulaUtil.ᜀ(A_0.TokenCode, new object[] { A_1, num6, A_2.Left, num7, A_2.Right, 0, 0 });
				IL_02A4:
				goto IL_00E1;
				IL_031E:
				if (false)
				{
				}
				goto IL_01FE;
				IL_03D1:
				goto IL_00E1;
			}
			}
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x000D4300 File Offset: 0x000D3300
		private Ptg ᜀ(Ptg A_0, int A_1, Rectangle A_2, Rectangle A_3, Rectangle A_4)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				int num3;
				int num4;
				int num5;
				int num6;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num2)
					{
					case 0:
						goto IL_012D;
					case 1:
						if (!flag)
						{
							num2 = 12;
							continue;
						}
						goto IL_01B5;
					case 2:
						num2 = 16;
						continue;
					case 3:
						if (!flag2)
						{
							num2 = 4;
							continue;
						}
						goto IL_01B5;
					case 4:
						goto IL_0179;
					case 5:
						goto IL_0080;
					case 6:
						goto IL_01B0;
					case 8:
						num3 = A_4.Right + 1;
						num2 = 0;
						continue;
					case 9:
						if (A_2.Left == A_2.Right)
						{
							num2 = 10;
							continue;
						}
						num2 = 11;
						continue;
					case 10:
						num2 = 15;
						continue;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0179;
						default:
							if (false)
							{
							}
							if (A_2.Top == A_2.Bottom)
							{
								num2 = 2;
								continue;
							}
							goto IL_0268;
						}
						break;
					case 12:
						return A_0;
					case 13:
						goto IL_0194;
					case 14:
						num4 = A_4.Bottom + 1;
						num2 = 17;
						continue;
					case 15:
						if (flag2)
						{
							if (true)
							{
							}
							num2 = 14;
							continue;
						}
						num5 = A_4.Top - 1;
						num2 = 13;
						continue;
					case 16:
						if (flag2)
						{
							num2 = 8;
							continue;
						}
						num6 = A_4.Left - 1;
						num2 = 6;
						continue;
					case 17:
						goto IL_00EE;
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					flag2 = UtilityMethods.ᜀ(A_4, A_2.Left, A_2.Top);
					flag = UtilityMethods.ᜀ(A_4, A_2.Right, A_2.Bottom);
					num2 = 3;
					continue;
					IL_0179:
					num2 = 1;
					continue;
					IL_01B5:
					num4 = A_2.Top;
					num5 = A_2.Bottom;
					num3 = A_2.Left;
					num6 = A_2.Right;
					num2 = 9;
				}
				IL_0080:
				throw new ArgumentNullException(RecordTableEnumerator.b("㉅❇ⅉ⥋⁍", num));
				IL_00EE:
				IL_012D:
				IL_0194:
				IL_01B0:
				IL_0268:
				return FormulaUtil.ᜀ(A_0.TokenCode, new object[] { A_1, num4, num3, num5, num6, 0, 0 });
			}
			}
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x000D45D4 File Offset: 0x000D35D4
		private void ᜀ(spr\u237B A_0, ref spr\u237B A_1)
		{
			int num = 14;
			int num2 = 20;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 12;
					continue;
				case 1:
					if (A_0.ᜂ() == ErrorBarIncludeType.Minus)
					{
						num2 = 8;
						continue;
					}
					goto IL_01A9;
				case 2:
					goto IL_0218;
				case 3:
					if (A_0.ᜅ() == ErrorBarType.Custom)
					{
						num2 = 0;
						continue;
					}
					A_1.ᜁ(ErrorBarIncludeType.Both);
					num2 = 13;
					continue;
				case 4:
					goto IL_0122;
				case 5:
					if (A_1.ᜂ() == ErrorBarIncludeType.Minus)
					{
						num2 = 4;
						continue;
					}
					return;
				case 6:
					if (A_1.ᜂ() != ErrorBarIncludeType.Plus)
					{
						num2 = 14;
						continue;
					}
					goto IL_01A0;
				case 7:
					goto IL_0083;
				case 8:
					num2 = 6;
					continue;
				case 9:
					goto IL_00AD;
				case 10:
				{
					IXLSRange ixlsrange;
					A_1.ᜂ(ixlsrange);
					num2 = 16;
					continue;
				}
				case 11:
				{
					IXLSRange ixlsrange2;
					A_1.ᜁ(ixlsrange2);
					num2 = 9;
					continue;
				}
				case 12:
				{
					if (A_1.ᜅ() != ErrorBarType.Custom)
					{
						num2 = 2;
						continue;
					}
					IXLSRange ixlsrange = A_0.ᜉ();
					IXLSRange ixlsrange2 = A_0.ᜐ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0218;
					default:
						if (false)
						{
						}
						num2 = 19;
						continue;
					}
					break;
				}
				case 13:
					goto IL_017F;
				case 14:
					goto IL_01A9;
				case 15:
					if (A_0.ᜂ() == ErrorBarIncludeType.Plus)
					{
						num2 = 22;
						continue;
					}
					return;
				case 16:
					goto IL_0140;
				case 17:
				{
					IXLSRange ixlsrange;
					if (ixlsrange != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0140;
				}
				case 18:
					if (A_1 == null)
					{
						num2 = 21;
						continue;
					}
					num2 = 3;
					continue;
				case 19:
				{
					IXLSRange ixlsrange2;
					if (ixlsrange2 != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_00AD;
				}
				case 21:
					goto IL_013E;
				case 22:
					num2 = 5;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 18;
				continue;
				IL_00AD:
				num2 = 17;
				continue;
				IL_0140:
				if (true)
				{
				}
				num2 = 1;
				continue;
				IL_01A9:
				num2 = 15;
			}
			IL_0083:
			throw new ArgumentNullException(RecordTableEnumerator.b("♃❅㩇", num));
			IL_0122:
			goto IL_01A0;
			IL_013E:
			A_1 = A_0;
			return;
			IL_017F:
			return;
			IL_01A0:
			A_1.ᜁ(ErrorBarIncludeType.Both);
			return;
			IL_0218:
			throw new ApplicationException(RecordTableEnumerator.b("\u0743❅♇⑉⍋㩍灏≑㕓\u2455⭗㽙籛㭝\u125fၡ\u0b63ᑥ䡧ࡩ൫ᱭ\u036f山味㉵ᅷᱹ\u1a7b᭽\uf27f\ue781\uea83\uf285ꢇﺉ\uf58bﺍ\uf58f\ue191몓", num));
		}

		/// <summary>
		/// Gets common serie format.
		/// </summary>
		/// <returns>Returns common serie format.</returns>
		// Token: 0x06001614 RID: 5652 RVA: 0x000D4860 File Offset: 0x000D3860
		public XlsChartFormat GetCommonSerieFormat()
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0048;
			}
			if (false)
			{
			}
			if (!this.ᜏ.SecondaryFormats.ContainsIndex(this.ᜌ))
			{
				return this.ᜏ.PrimaryFormats[this.ᜌ];
			}
			IL_0048:
			return this.ᜏ.SecondaryFormats[this.ᜌ];
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x000D48E4 File Offset: 0x000D38E4
		internal void ᜀ(bool[] A_0)
		{
			for (;;)
			{
				Dictionary<sprᢀ.LinkIndex, sprᢀ>.ValueCollection.Enumerator enumerator = this.ᜋ.Values.GetEnumerator();
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0145;
					case 1:
						if (this.\u171E != null)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						this.\u171E.ᜀ(A_0);
						num = 5;
						continue;
					case 3:
						this.\u171C.ᜀ(A_0);
						num = 0;
						continue;
					case 4:
						if (this.\u171D != null)
						{
							num = 6;
							continue;
						}
						goto IL_0067;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0067;
						default:
							goto IL_00BB;
						}
						break;
					case 6:
						this.\u171D.ᜀ(A_0);
						num = 8;
						continue;
					case 7:
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 2:
									num = 4;
									continue;
								case 3:
								{
									if (!enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									sprᢀ sprᢀ = enumerator.Current;
									FormulaUtil.ᜀ(sprᢀ.ᜆ(), A_0);
									num = 0;
									continue;
								}
								case 4:
									goto IL_0135;
								}
								IL_0112:
								num = 3;
								continue;
								goto IL_0112;
							}
							IL_0135:
							goto IL_0184;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0145;
						IL_0184:
						num = 4;
						continue;
					case 8:
						goto IL_0067;
					case 9:
						if (this.\u171C != null)
						{
							num = 3;
							continue;
						}
						goto IL_0145;
					}
					break;
					IL_0067:
					num = 9;
					continue;
					IL_0145:
					num = 1;
				}
			}
			IL_00BB:
			if (true)
			{
			}
			if (false)
			{
			}
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x000D4AA8 File Offset: 0x000D3AA8
		internal void ᜀ(int[] A_0)
		{
			for (;;)
			{
				Dictionary<sprᢀ.LinkIndex, sprᢀ>.ValueCollection.Enumerator enumerator = this.ᜋ.Values.GetEnumerator();
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0162;
					case 1:
						this.\u171D.ᜀ(A_0);
						num = 9;
						continue;
					case 2:
						if (this.\u171E != null)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0152;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									sprᢀ sprᢀ = enumerator.Current;
									Ptg[] array = sprᢀ.ᜆ();
									num = 5;
									continue;
								}
								case 4:
								{
									sprᢀ sprᢀ;
									Ptg[] array;
									sprᢀ.ᜀ(array);
									num = 1;
									continue;
								}
								case 5:
								{
									Ptg[] array;
									if (FormulaUtil.ᜀ(array, A_0))
									{
										num = 4;
										continue;
									}
									break;
								}
								case 6:
									num = 0;
									continue;
								}
								IL_011B:
								num = 2;
								continue;
								goto IL_011B;
							}
							IL_0152:
							goto IL_01A1;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0162;
						IL_01A1:
						if (true)
						{
						}
						num = 7;
						continue;
					case 4:
						this.\u171E.ᜀ(A_0);
						num = 5;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0064;
						default:
							goto IL_00B8;
						}
						break;
					case 6:
						this.\u171C.ᜀ(A_0);
						num = 0;
						continue;
					case 7:
						if (this.\u171D != null)
						{
							num = 1;
							continue;
						}
						goto IL_0064;
					case 8:
						if (this.\u171C != null)
						{
							num = 6;
							continue;
						}
						goto IL_0162;
					case 9:
						goto IL_0064;
					}
					break;
					IL_0064:
					num = 8;
					continue;
					IL_0162:
					num = 2;
				}
			}
			IL_00B8:
			if (false)
			{
			}
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x000D4C94 File Offset: 0x000D3C94
		public void SerializeDataToList(RecordArrayList records)
		{
			int num = 2;
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.\u1714.Count != 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_0247;
				case 1:
					if (this.\u1716.Count != 0)
					{
						goto IL_00A5;
					}
					goto IL_006D;
				case 2:
					if (this.HasErrorBarsX)
					{
						num2 = 3;
						continue;
					}
					goto IL_0272;
				case 3:
					if (true)
					{
					}
					this.\u171D.ᜀ(this.ᜐ.TrendErrorList);
					num2 = 14;
					continue;
				case 4:
					goto IL_0148;
				case 5:
					goto IL_0068;
				case 6:
					this.ᜀ(this.\u1714);
					num2 = 10;
					continue;
				case 7:
					this.ᜀ(this.\u1716);
					num2 = 15;
					continue;
				case 8:
					goto IL_008D;
				case 10:
					goto IL_0247;
				case 11:
					this.ᜀ(this.\u1715);
					num2 = 8;
					continue;
				case 12:
					if (this.\u1715.Count != 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_008D;
				case 13:
					if (this.HasErrorBarsY)
					{
						num2 = 16;
						continue;
					}
					goto IL_0148;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A5;
					default:
						goto IL_01E1;
					}
					break;
				case 15:
					goto IL_006D;
				case 16:
					this.\u171C.ᜀ(this.ᜐ.TrendErrorList);
					num2 = 4;
					continue;
				}
				if (records == null)
				{
					num2 = 5;
					continue;
				}
				this.ᜂ(records);
				records.ᜀ(spr\u175E.ᜀ(TBIFFRecord.Begin));
				this.ᜃ(records);
				this.m_dataPoints.ᜀ(records);
				sprὈ sprὈ = (sprὈ)spr\u175E.ᜀ(TBIFFRecord.ChartSertocrt);
				sprὈ.ᜀ((ushort)this.ChartGroup);
				records.ᜀ(sprὈ);
				this.ᜁ(records);
				records.ᜀ(spr\u175E.ᜀ(TBIFFRecord.End));
				num2 = 0;
				continue;
				IL_006D:
				num2 = 13;
				continue;
				IL_008D:
				num2 = 1;
				continue;
				IL_00A5:
				num2 = 7;
				continue;
				IL_0148:
				num2 = 2;
				continue;
				IL_0247:
				num2 = 12;
			}
			IL_0068:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹弻儽㈿♁㝃", num));
			IL_01E1:
			if (false)
			{
			}
			IL_0272:
			this.\u171E.ᜀ(this.ᜐ.TrendErrorList);
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x000D4F2C File Offset: 0x000D3F2C
		private void ᜃ(RecordArrayList A_0)
		{
			int num = 3;
			int num2 = 13;
			sprᢀ sprᢀ;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.\u1714.Count != 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_016B;
				case 1:
					goto IL_00E6;
				case 2:
					goto IL_01E4;
				case 3:
					if (this.ᜆ != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_01E6;
				case 4:
					if (this.\u1716.Count != 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_0225;
				case 5:
					sprᢀ.ᜀ(null);
					sprᢀ.ᜀ(sprᢀ.ReferenceType.EnteredDirectly);
					num2 = 1;
					continue;
				case 6:
					sprᢀ.ᜀ(null);
					sprᢀ.ᜀ(sprᢀ.ReferenceType.EnteredDirectly);
					num2 = 11;
					continue;
				case 7:
					goto IL_01E6;
				case 8:
					goto IL_005C;
				case 9:
					if (true)
					{
					}
					sprᢀ.ᜀ(null);
					sprᢀ.ᜀ(sprᢀ.ReferenceType.EnteredDirectly);
					num2 = 2;
					continue;
				case 10:
					sprᢀ.ᜁ(2);
					num2 = 7;
					continue;
				case 11:
					goto IL_016B;
				case 12:
					if (this.\u1715.Count != 0)
					{
						goto IL_01B3;
					}
					goto IL_00E6;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				this.ᜀ(A_0);
				sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToValues];
				this.ᜀ(sprᢀ, this.ᜆ, sprᢀ.ReferenceType.EnteredDirectly);
				num2 = 3;
				continue;
				IL_00E6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01B3:
					num2 = 5;
					continue;
				default:
					if (false)
					{
					}
					A_0.ᜀ((BiffRecordRaw)sprᢀ.Clone());
					sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToBubbles];
					this.ᜀ(sprᢀ, this.ᜈ, sprᢀ.ReferenceType.EnteredDirectly);
					num2 = 4;
					continue;
				}
				IL_016B:
				A_0.ᜀ((BiffRecordRaw)sprᢀ.Clone());
				sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToCategories];
				this.ᜀ(sprᢀ, this.ᜇ, sprᢀ.ReferenceType.DefaultCategories);
				num2 = 12;
				continue;
				IL_01E6:
				num2 = 0;
			}
			IL_005C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺帼倾㍀❂㙄", num));
			IL_01E4:
			IL_0225:
			A_0.ᜀ((BiffRecordRaw)sprᢀ.Clone());
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x000D5170 File Offset: 0x000D4170
		private void ᜀ(sprᢀ A_0, IXLSRange A_1, sprᢀ.ReferenceType A_2)
		{
			int num = 19;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DD;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004C;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						if (A_1.GetType() == typeof(XlsRange))
						{
							num2 = 4;
							continue;
						}
						goto IL_00FD;
					}
					break;
				case 2:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					A_0.ᜀ(sprᢀ.ReferenceType.Worksheet);
					goto IL_004C;
				case 4:
					((XlsRange)A_1).ᜀ(this.ᜍ);
					num2 = 0;
					continue;
				case 5:
					goto IL_00FB;
				case 6:
					goto IL_0043;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 2;
				continue;
				IL_004C:
				num2 = 1;
			}
			IL_0043:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊⹌⁎⍐㝒", num));
			IL_00DD:
			goto IL_00FD;
			IL_00FB:
			A_0.ᜀ(A_2);
			A_0.ᜀ(null);
			return;
			IL_00FD:
			A_0.ᜀ(((spr\u1A8B)A_1).ᜀ());
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x000D528C File Offset: 0x000D428C
		private void ᜂ(RecordArrayList A_0)
		{
			int num = 2;
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜎ.ᜁ((this.ᜈ != null) ? ((ushort)this.ᜈ.Count) : 0);
					num2 = 2;
					continue;
				case 1:
					if (this.\u1715.Count == 0)
					{
						num2 = 9;
						continue;
					}
					this.ᜎ.ᜂ((ushort)this.\u1715.Count);
					num2 = 19;
					continue;
				case 2:
					goto IL_02AB;
				case 3:
					goto IL_024A;
				case 4:
					this.ᜎ.ᜁ(sprḠ.DataType.Text);
					num2 = 17;
					continue;
				case 5:
					goto IL_0182;
				case 6:
					goto IL_032D;
				case 7:
					goto IL_024A;
				case 8:
					this.ᜎ.ᜂ(sprḠ.DataType.Text);
					num2 = 3;
					continue;
				case 9:
					num2 = 18;
					continue;
				case 11:
					if (this.\u1716[0] is spr\u2170)
					{
						num2 = 12;
						continue;
					}
					goto IL_032F;
				case 12:
					this.ᜎ.ᜀ(sprḠ.DataType.Text);
					num2 = 6;
					continue;
				case 13:
					this.ᜎ.ᜀ((this.ᜆ != null) ? ((ushort)this.ᜆ.Count) : 0);
					num2 = 5;
					continue;
				case 14:
					if (this.\u1716.Count == 0)
					{
						num2 = 20;
						continue;
					}
					if (true)
					{
					}
					this.ᜎ.ᜁ((ushort)this.\u1716.Count);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02AB;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				case 15:
					goto IL_0080;
				case 16:
					num2 = 13;
					continue;
				case 17:
					goto IL_0182;
				case 18:
					this.ᜎ.ᜂ((this.ᜇ != null) ? ((ushort)this.ᜇ.Count) : this.ᜎ.ᜀ());
					num2 = 7;
					continue;
				case 19:
					if (this.\u1715[0] is spr\u2170)
					{
						num2 = 8;
						continue;
					}
					goto IL_024A;
				case 20:
					num2 = 0;
					continue;
				case 21:
					if (this.\u1714[0] is spr\u2170)
					{
						num2 = 4;
						continue;
					}
					goto IL_0182;
				case 22:
					if (this.\u1714.Count == 0)
					{
						num2 = 16;
						continue;
					}
					this.ᜎ.ᜀ((ushort)this.\u1714.Count);
					num2 = 21;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 15;
					continue;
				}
				this.ᜎ.ᜂ(sprḠ.DataType.Numeric);
				this.ᜎ.ᜁ(sprḠ.DataType.Numeric);
				this.ᜎ.ᜀ(sprḠ.DataType.Numeric);
				num2 = 22;
				continue;
				IL_0182:
				num2 = 1;
				continue;
				IL_024A:
				num2 = 14;
			}
			IL_0080:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹弻儽㈿♁㝃", num));
			IL_02AB:
			IL_032D:
			IL_032F:
			this.ᜈ();
			A_0.ᜀ((BiffRecordRaw)this.ᜎ.Clone());
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x000D55E8 File Offset: 0x000D45E8
		internal void ᜈ()
		{
			int num = 15;
			int num2 = 7;
			for (;;)
			{
				int num3;
				ExcelVersion version;
				int num4;
				switch (num2)
				{
				case 0:
					if (num3 > 32000)
					{
						num2 = 3;
						continue;
					}
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0144;
					default:
						if (false)
						{
						}
						if (version != ExcelVersion.Version97to2003)
						{
							num2 = 13;
							continue;
						}
						goto IL_0086;
					}
					break;
				case 2:
					goto IL_0144;
				case 3:
					goto IL_012D;
				case 4:
					num4 = (int)((ushort)this.ᜇ.Count);
					goto IL_01E1;
				case 5:
					if (this.ᜏ.IsChart3D)
					{
						num2 = 10;
						continue;
					}
					goto IL_010C;
				case 6:
					goto IL_00AB;
				case 8:
					if (version == ExcelVersion.Version2007)
					{
						num2 = 12;
						continue;
					}
					return;
				case 9:
					goto IL_010C;
				case 10:
					num2 = 16;
					continue;
				case 11:
					goto IL_00AB;
				case 12:
					goto IL_0086;
				case 13:
					num2 = 8;
					continue;
				case 14:
					num2 = 15;
					continue;
				case 15:
					num4 = (int)this.ᜎ.ᜀ();
					goto IL_01E1;
				case 16:
					if (num3 <= 4000)
					{
						num2 = 9;
						continue;
					}
					goto IL_0179;
				case 17:
					num2 = 2;
					continue;
				}
				if (true)
				{
				}
				if (this.\u1715.Count == 0)
				{
					num2 = 17;
					continue;
				}
				num3 = this.\u1715.Count;
				num2 = 11;
				continue;
				IL_0086:
				num2 = 5;
				continue;
				IL_00AB:
				version = this.ᜍ.Version;
				num2 = 1;
				continue;
				IL_010C:
				num2 = 0;
				continue;
				IL_0144:
				if (this.ᜇ == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 4;
				continue;
				IL_01E1:
				num3 = num4;
				num2 = 6;
			}
			IL_012D:
			IL_0179:
			throw new ApplicationException(RecordTableEnumerator.b("ᅄ⽆ⱈ歊⁌⹎⥐㩒㡔≖㑘筚㍜⩞ౠŢdᕦ䥨Ѫ୬佮ᕰቲŴᙶ奸\u0b7aቼᙾ\uef80\uf782\uf684Ꞇ\uea88\uea8a\ue38c꾎\uf390\uf692떔\ue296\uea98ﺚ列뾞좠춢薤욦覨쾪첬\udbae킰鎲운튶쮸튺\ud8bc첾\ue1c0ꗂ\uaac4뗆\ue9c8\uaaca\uedcc\ufdce闐\uf3d2뛔뿖룘\ua9da\ua9dc\uffde裠郢엤퓦\udbe8\udbea\uddec\udfee\uddf0폲鏴飶诸\udbfa鳼\udffe㈀䜂┄搆愈樊缌笎ㄐ稒昔㜖ⴘ⬚ⴜ⼞༠眢䨤ܦ尨堪䠬༮尰尲䜴制\u1938强尼䬾\u2040捂㕄⡆⁈╊㥌㱎結獒ⱔ㡖ⱘ筚㍜㩞Ѡݢ䕤ѦŨ੪\u036c\u086eᑰ卲\u1074\u0f76\u1a78Ṻᅼ彾\uf780\ue682\uf784\uf486\ue088\ue48a\ue38c꾎\ue590ﲒ떔솖ﲘ\ue99a\uee9c\uf69e캠춢薤閦馨骪鶬膮", num));
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x000D57E8 File Offset: 0x000D47E8
		[CLSCompliant(false)]
		internal void ᜄ(RecordArrayList A_0)
		{
			int num = 6;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					this.m_dataPoints.ᜁ(A_0);
					num2 = 3;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						if (false)
						{
						}
						if (this.m_dataPoints != null)
						{
							num2 = 1;
							continue;
						}
						return;
					}
					break;
				case 3:
					goto IL_0056;
				case 4:
					goto IL_0038;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0038:
			if (true)
			{
			}
			goto IL_008E;
			IL_0056:
			return;
			IL_008E:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽⌿ⵁ㙃≅㭇", num));
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x000D58A4 File Offset: 0x000D48A4
		private void ᜁ(RecordArrayList A_0)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				ChartLegendEntriesColl chartLegendEntriesColl;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 1:
					{
						int count;
						if (num3 >= count)
						{
							num2 = 11;
							continue;
						}
						num2 = 3;
						continue;
					}
					case 2:
						goto IL_00C4;
					case 3:
						if (chartLegendEntriesColl.Contains(num3))
						{
							num2 = 7;
							continue;
						}
						goto IL_00C4;
					case 4:
					{
						num3 = 0;
						int count = chartLegendEntriesColl.Count;
						num2 = 10;
						continue;
					}
					case 5:
						if (chartLegendEntriesColl.Contains(this.Index))
						{
							num2 = 14;
							continue;
						}
						return;
					case 6:
					{
						if (!this.ᜏ.HasLegend)
						{
							num2 = 8;
							continue;
						}
						string text = XlsChartFormat.ᜉ(this.ᜏ.ChartType);
						chartLegendEntriesColl = (ChartLegendEntriesColl)this.ᜏ.Legend.LegendEntries;
						num2 = 13;
						continue;
					}
					case 7:
					{
						XlsChartLegendEntry xlsChartLegendEntry = (XlsChartLegendEntry)chartLegendEntriesColl[num3];
						xlsChartLegendEntry.ᜀ(A_0);
						num2 = 2;
						continue;
					}
					case 8:
						return;
					case 9:
						goto IL_0079;
					case 10:
						goto IL_0118;
					case 11:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AA;
						}
						goto Block_6;
					case 12:
						goto IL_0118;
					case 13:
					{
						string text;
						if (Array.IndexOf<string>(XlsChart.ᜥ, text) == -1)
						{
							num2 = 16;
							continue;
						}
						num2 = 15;
						continue;
					}
					case 14:
						goto IL_0194;
					case 15:
						goto IL_00AA;
					case 16:
						num2 = 5;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 6;
					continue;
					IL_00AA:
					if (this.Index == 0)
					{
						num2 = 4;
						continue;
					}
					return;
					IL_00C4:
					num3++;
					num2 = 12;
					continue;
					IL_0118:
					num2 = 1;
				}
				IL_0079:
				throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⩈⑊㽌⭎≐", num));
				Block_6:
				if (false)
				{
				}
				return;
				IL_0194:
				XlsChartLegendEntry xlsChartLegendEntry2 = (XlsChartLegendEntry)chartLegendEntriesColl[this.Index];
				xlsChartLegendEntry2.ᜀ(A_0);
				return;
			}
			}
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x000D5AF4 File Offset: 0x000D4AF4
		private void ᜀ(RecordArrayList A_0)
		{
			int num = 8;
			int num2 = 6;
			for (;;)
			{
				string name;
				sprᢀ sprᢀ;
				switch (num2)
				{
				case 0:
				{
					spr\u1D35 spr_u1D;
					spr_u1D.ᜀ((name == null) ? "" : name);
					A_0.ᜀ(spr_u1D);
					num2 = 16;
					continue;
				}
				case 1:
					if (this.\u171A != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_01FE;
				case 2:
					goto IL_01E7;
				case 3:
					if (this.ᜉ != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_021C;
				case 4:
					num2 = 13;
					continue;
				case 5:
					if (this.ᜉ[0] != '=')
					{
						num2 = 14;
						continue;
					}
					this.ᜀ();
					sprᢀ.ᜀ(((spr\u1A8B)this.\u171A).ᜀ());
					sprᢀ.ᜀ(sprᢀ.ReferenceType.Worksheet);
					num2 = 8;
					continue;
				case 7:
					if (true)
					{
					}
					goto IL_021C;
				case 8:
					goto IL_015C;
				case 9:
					num2 = 2;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021C;
					default:
					{
						if (false)
						{
						}
						spr\u1D35 spr_u1D = (spr\u1D35)spr\u175E.ᜀ(TBIFFRecord.ChartSeriesText);
						num2 = 0;
						continue;
					}
					}
					break;
				case 11:
					goto IL_01B1;
				case 12:
					if (!this.\u1712)
					{
						num2 = 10;
						continue;
					}
					return;
				case 13:
					if (this.ᜉ.Length == 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_01B1;
				case 14:
					goto IL_01FE;
				case 15:
					goto IL_015C;
				case 16:
					goto IL_01AC;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				name = this.Name;
				sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToTitleOrText];
				num2 = 3;
				continue;
				IL_015C:
				A_0.ᜀ((BiffRecordRaw)sprᢀ.Clone());
				num2 = 12;
				continue;
				IL_01B1:
				num2 = 5;
				continue;
				IL_01FE:
				sprᢀ.ᜀ(null);
				sprᢀ.ᜀ(sprᢀ.ReferenceType.EnteredDirectly);
				num2 = 15;
				continue;
				IL_021C:
				num2 = 1;
			}
			IL_01AC:
			return;
			IL_01E7:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⅁⭃㑅ⱇ㥉", num));
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x000D5D40 File Offset: 0x000D4D40
		private Ptg[] ᜀ()
		{
			int num = 0;
			Ptg[] array;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 2:
					num = 4;
					continue;
				case 3:
					if (this.ᜉ[0] == '=')
					{
						num = 6;
						continue;
					}
					goto IL_00E3;
				case 4:
					if (this.ᜉ != null)
					{
						num = 1;
						continue;
					}
					goto IL_00E3;
				case 5:
					return array;
				case 6:
				{
					string text = UtilityMethods.ᜀ(this.ᜉ);
					array = this.ᜍ.FormulaUtil.ᜃ(text);
					num = 7;
					continue;
				}
				case 7:
					return array;
				}
				if (this.\u171A == null)
				{
					num = 2;
					continue;
				}
				IL_00E3:
				array = ((spr\u1A8B)this.\u171A).ᜀ();
				num = 5;
			}
			return array;
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06001620 RID: 5664 RVA: 0x000D5E50 File Offset: 0x000D4E50
		// (remove) Token: 0x06001621 RID: 5665 RVA: 0x000D5EE8 File Offset: 0x000D4EE8
		public event XlsEventHandler NameChanged
		{
			add
			{
				for (;;)
				{
					if (true)
					{
					}
					XlsEventHandler xlsEventHandler = this.ᜢ;
					int num = 1;
					for (;;)
					{
						XlsEventHandler xlsEventHandler2;
						switch (num)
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
								goto IL_0049;
							}
							break;
						case 2:
							if (xlsEventHandler == xlsEventHandler2)
							{
								num = 0;
								continue;
							}
							goto IL_0049;
						}
						break;
						IL_0049:
						xlsEventHandler2 = xlsEventHandler;
						XlsEventHandler xlsEventHandler3 = (XlsEventHandler)Delegate.Combine(xlsEventHandler2, value);
						xlsEventHandler = Interlocked.CompareExchange<XlsEventHandler>(ref this.ᜢ, xlsEventHandler3, xlsEventHandler2);
						num = 2;
					}
				}
			}
			remove
			{
				for (;;)
				{
					XlsEventHandler xlsEventHandler = this.ᜢ;
					int num = 0;
					for (;;)
					{
						if (true)
						{
						}
						XlsEventHandler xlsEventHandler2;
						switch (num)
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
								goto IL_0049;
							}
							break;
						case 1:
							if (xlsEventHandler == xlsEventHandler2)
							{
								num = 2;
								continue;
							}
							goto IL_0049;
						case 2:
							return;
						}
						break;
						IL_0049:
						xlsEventHandler2 = xlsEventHandler;
						XlsEventHandler xlsEventHandler3 = (XlsEventHandler)Delegate.Remove(xlsEventHandler2, value);
						xlsEventHandler = Interlocked.CompareExchange<XlsEventHandler>(ref this.ᜢ, xlsEventHandler3, xlsEventHandler2);
						num = 1;
					}
				}
			}
		}

		/// <summary>
		/// Represents index of the series.
		/// </summary>
		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x000D5F80 File Offset: 0x000D4F80
		// (set) Token: 0x06001623 RID: 5667 RVA: 0x000D5FC4 File Offset: 0x000D4FC4
		public int Index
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
				return this.ᜑ;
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
				this.ᜑ = value;
				this.m_dataPoints.UpdateSerieIndex();
			}
		}

		/// <summary>
		/// Number of the series.
		/// </summary>
		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001624 RID: 5668 RVA: 0x000D6014 File Offset: 0x000D5014
		// (set) Token: 0x06001625 RID: 5669 RVA: 0x000D6058 File Offset: 0x000D5058
		public int Number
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
				return this.Index;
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
				this.Index = value;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001626 RID: 5670 RVA: 0x000D609C File Offset: 0x000D509C
		// (set) Token: 0x06001627 RID: 5671 RVA: 0x000D60E0 File Offset: 0x000D50E0
		public int ChartGroup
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

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x000D6124 File Offset: 0x000D5124
		protected internal XlsChart InnerXlsChart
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
				return this.ᜏ;
			}
		}

		/// <summary>
		/// Indicates whether series has default title.
		/// </summary>
		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001629 RID: 5673 RVA: 0x000D6168 File Offset: 0x000D5168
		// (set) Token: 0x0600162A RID: 5674 RVA: 0x000D61AC File Offset: 0x000D51AC
		public bool IsDefaultName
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

		/// <summary>
		/// Returns number of points in the series. Read-only.
		/// </summary>
		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x0600162B RID: 5675 RVA: 0x000D61F0 File Offset: 0x000D51F0
		public int PointNumber
		{
			get
			{
				int num = 17;
				for (;;)
				{
					IL_003D:
					string text = XlsChartFormat.ᜉ(this.ᜏ.ChartType);
					int num2 = 2;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return 65532;
						default:
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								if (this.ᜆ == null)
								{
									num2 = 3;
									continue;
								}
								goto IL_00A5;
							case 1:
								return 65532;
							case 2:
								if (RecordTableEnumerator.b("ᑆ㱈㥊⭌⹎㉐㙒", num) == text)
								{
									num2 = 1;
									continue;
								}
								num2 = 0;
								continue;
							case 3:
								return 0;
							}
							goto IL_003D;
						}
					}
				}
				return 65532;
				IL_00A5:
				if (true)
				{
				}
				return ((ICombinedRange)this.ᜆ).CellsCount;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x000D62BC File Offset: 0x000D52BC
		protected internal XlsWorkbook InnerWorkbook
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
				return this.ᜍ;
			}
		}

		/// <summary>
		/// Returns serie start type. Read-only.
		/// </summary>
		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x000D6300 File Offset: 0x000D5300
		public string StartType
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
				return XlsChartFormat.ᜉ(this.SerieType);
			}
		}

		/// <summary>
		/// Represents not default serie text for first serie. Read only.
		/// </summary>
		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x000D6348 File Offset: 0x000D5348
		public string ParseSerieNotDefaultText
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
				return this.\u171B;
			}
		}

		/// <summary>
		/// Gets parent serie collection. Read - only.
		/// </summary>
		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x000D638C File Offset: 0x000D538C
		public XlsChartSeries ParentSeries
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
				return this.ᜐ;
			}
		}

		/// <summary>
		/// Represents parent chart. Read - only.
		/// </summary>
		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001630 RID: 5680 RVA: 0x000D63D0 File Offset: 0x000D53D0
		public XlsChart ParentChart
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
				return this.ᜏ;
			}
		}

		/// <summary>
		/// Gets parent workbook. Read - only.
		/// </summary>
		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x000D6414 File Offset: 0x000D5414
		internal XlsWorkbook ParentBook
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
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06001632 RID: 5682 RVA: 0x000D6458 File Offset: 0x000D5458
		internal bool IsPie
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
				return XlsChart.GetIsChartPie(this.SerieType);
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x000D64A0 File Offset: 0x000D54A0
		public string NameOrFormula
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜉ[0] == '=')
						{
							num = 5;
							continue;
						}
						goto IL_00D8;
					case 2:
						goto IL_00D6;
					case 3:
						goto IL_0060;
					case 4:
						if (this.ᜊ == null)
						{
							num = 3;
							continue;
						}
						goto IL_00E6;
					case 5:
						num = 4;
						continue;
					case 6:
						num = 7;
						continue;
					case 7:
						if (true)
						{
						}
						if (this.ᜉ.Length > 0)
						{
							num = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E6;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					}
					if (this.ᜉ == null)
					{
						goto IL_00DF;
					}
					num = 6;
				}
				IL_0060:
				goto IL_00D8;
				IL_00D6:
				goto IL_00DF;
				IL_00D8:
				return this.ᜉ;
				IL_00DF:
				return this.ᜉ;
				IL_00E6:
				return '=' + this.ᜍ.FormulaUtil.ᜁ(this.ᜊ);
			}
		}

		/// <summary>
		/// Indicates wheter to invert its colors if the value is negative.
		/// </summary>
		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x000D65B8 File Offset: 0x000D55B8
		// (set) Token: 0x06001635 RID: 5685 RVA: 0x000D65FC File Offset: 0x000D55FC
		public bool? InvertNegaColor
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
				return this.ᜟ;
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
				this.ᜟ = value;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x000D6640 File Offset: 0x000D5640
		// (set) Token: 0x06001637 RID: 5687 RVA: 0x000D6684 File Offset: 0x000D5684
		internal string StrRefFormula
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
				return this.ᜠ;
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
				this.ᜠ = value;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x000D66C8 File Offset: 0x000D56C8
		// (set) Token: 0x06001639 RID: 5689 RVA: 0x000D670C File Offset: 0x000D570C
		internal string NumRefFormula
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
				return this.ᜡ;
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
				this.ᜡ = value;
			}
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x000D6750 File Offset: 0x000D5750
		public void Reparse()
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
			sprᢀ sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToValues];
			this.ᜆ = this.ᜀ(sprᢀ);
			sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToBubbles];
			this.ᜈ = this.ᜀ(sprᢀ);
			sprᢀ = this.ᜋ[sprᢀ.LinkIndex.LinkToCategories];
			this.ᜇ = this.ᜀ(sprᢀ);
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x000D67DC File Offset: 0x000D57DC
		internal IXLSRange ᜀ(sprᢀ A_0)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 20;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
					{
						IXLSRanges ixlsranges;
						if (ixlsranges != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_00BB;
					}
					case 1:
						num2 = 16;
						continue;
					case 2:
					{
						IXLSRange ixlsrange;
						IWorksheet worksheet = ixlsrange.Worksheet;
						num2 = 25;
						continue;
					}
					case 3:
						goto IL_02D9;
					case 4:
					{
						IXLSRange ixlsrange;
						IXLSRanges ixlsranges = ((XlsWorksheet)ixlsrange.Worksheet).ᜮ();
						num2 = 21;
						continue;
					}
					case 5:
						goto IL_01E1;
					case 6:
					{
						IXLSRanges ixlsranges;
						if (ixlsranges != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0208;
					}
					case 7:
						if (A_0.ᜆ() != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0107;
					case 8:
						if (A_0.ᜁ() != sprᢀ.ReferenceType.Worksheet)
						{
							num2 = 11;
							continue;
						}
						goto IL_026A;
					case 9:
						num2 = 26;
						continue;
					case 10:
					{
						IXLSRange ixlsrange;
						if (ixlsrange != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_00BB;
					}
					case 11:
						num2 = 28;
						continue;
					case 12:
						num2 = 6;
						continue;
					case 13:
					{
						Ptg ptg;
						if (ptg is sprỜ)
						{
							num2 = 15;
							continue;
						}
						goto IL_00BB;
					}
					case 14:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 12;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01CA;
						default:
						{
							if (false)
							{
							}
							Ptg ptg = A_0.ᜆ()[num3];
							num2 = 13;
							continue;
						}
						}
						break;
					}
					case 15:
					{
						if (true)
						{
						}
						Ptg ptg;
						IXLSRange ixlsrange = this.ᜀ(ptg);
						num2 = 10;
						continue;
					}
					case 16:
					{
						if (A_0.ᜆ().Length <= 1)
						{
							num2 = 24;
							continue;
						}
						IXLSRanges ixlsranges = null;
						num3 = 0;
						int num4 = A_0.ᜆ().Length;
						num2 = 23;
						continue;
					}
					case 17:
					{
						IXLSRanges ixlsranges;
						if (ixlsranges == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_02FD;
					}
					case 18:
						num2 = 17;
						continue;
					case 19:
					{
						IXLSRanges ixlsranges;
						return ixlsranges;
					}
					case 21:
						goto IL_02FD;
					case 22:
					{
						IXLSRanges ixlsranges;
						IXLSRange ixlsrange;
						((XlsRangesCollection)ixlsranges).Add(ixlsrange);
						num2 = 29;
						continue;
					}
					case 23:
						goto IL_02D9;
					case 24:
						goto IL_0107;
					case 25:
					{
						IWorksheet worksheet;
						if (worksheet != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_02FD;
					}
					case 26:
					{
						IXLSRanges ixlsranges;
						if (ixlsranges.Count != 0)
						{
							num2 = 19;
							continue;
						}
						goto IL_0208;
					}
					case 27:
						goto IL_00B6;
					case 28:
						goto IL_01CA;
					case 29:
						goto IL_00BB;
					}
					if (A_0 == null)
					{
						num2 = 27;
						continue;
					}
					num2 = 7;
					continue;
					IL_00BB:
					num3++;
					num2 = 3;
					continue;
					IL_0107:
					num2 = 8;
					continue;
					IL_01CA:
					if (A_0.ᜆ() != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_035B;
					IL_02D9:
					num2 = 14;
					continue;
					IL_02FD:
					num2 = 0;
				}
				IL_00B6:
				throw new ArgumentNullException(RecordTableEnumerator.b("⁂ⵄ♆㭈㽊\u0c4c♎", num));
				IL_01E1:
				goto IL_026A;
				IL_0208:
				return null;
				IL_026A:
				Ptg ptg2 = A_0.ᜆ()[0];
				return this.ᜀ(ptg2);
				IL_035B:
				return null;
			}
			}
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x000D6B48 File Offset: 0x000D5B48
		private IXLSRange ᜀ(Ptg A_0)
		{
			int num = 2;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.ToString(this.ᜍ.FormulaUtil, 0, 0, false).IndexOf(RecordTableEnumerator.b("\u1b37根礻砽", num)) != -1)
					{
						num2 = 3;
						continue;
					}
					goto IL_0120;
				case 1:
					num2 = 0;
					continue;
				case 2:
					goto IL_00DF;
				case 3:
					goto IL_008D;
				case 4:
					if (!(A_0 is sprỜ))
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_00E1;
				case 6:
					goto IL_004E;
				case 7:
					if (A_0.IsOperation)
					{
						goto IL_0120;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E1;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 4;
				continue;
				IL_00E1:
				num2 = 7;
			}
			IL_004E:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬷伹主䰽┿ⱁぃᙅ㱇ⵉ", num));
			IL_008D:
			return null;
			IL_00DF:
			throw new spr\u2313(RecordTableEnumerator.b("嬷伹主䰽┿ⱁぃᙅ㱇ⵉ", num));
			IL_0120:
			sprỜ sprỜ = (sprỜ)A_0;
			return sprỜ.ᜀ(this.ᜍ, null);
		}

		// Token: 0x04000F42 RID: 3906
		internal const int ᜀ = 65535;

		// Token: 0x04000F43 RID: 3907
		private const int ᜁ = 65532;

		// Token: 0x04000F44 RID: 3908
		internal const int ᜂ = -1;

		// Token: 0x04000F45 RID: 3909
		internal const string ᜃ = "TRUE";

		// Token: 0x04000F46 RID: 3910
		internal const string ᜄ = "FALSE";

		// Token: 0x04000F47 RID: 3911
		private XlsEventHandler ᜅ;

		// Token: 0x04000F48 RID: 3912
		private IXLSRange ᜆ;

		// Token: 0x04000F49 RID: 3913
		private IXLSRange ᜇ;

		// Token: 0x04000F4A RID: 3914
		private IXLSRange ᜈ;

		// Token: 0x04000F4B RID: 3915
		private string ᜉ;

		// Token: 0x04000F4C RID: 3916
		private Ptg[] ᜊ;

		// Token: 0x04000F4D RID: 3917
		private Dictionary<sprᢀ.LinkIndex, sprᢀ> ᜋ = new Dictionary<sprᢀ.LinkIndex, sprᢀ>();

		// Token: 0x04000F4E RID: 3918
		private int ᜌ;

		// Token: 0x04000F4F RID: 3919
		private XlsWorkbook ᜍ;

		// Token: 0x04000F50 RID: 3920
		private sprḠ ᜎ;

		// Token: 0x04000F51 RID: 3921
		private XlsChart ᜏ;

		// Token: 0x04000F52 RID: 3922
		private XlsChartSeries ᜐ;

		// Token: 0x04000F53 RID: 3923
		private int ᜑ;

		// Token: 0x04000F54 RID: 3924
		private bool \u1712 = true;

		// Token: 0x04000F55 RID: 3925
		protected internal XlsChartDataPointsCollection m_dataPoints;

		// Token: 0x04000F56 RID: 3926
		private ExcelChartType \u1713;

		// Token: 0x04000F57 RID: 3927
		private List<BiffRecordRaw> \u1714 = new List<BiffRecordRaw>();

		// Token: 0x04000F58 RID: 3928
		private List<BiffRecordRaw> \u1715 = new List<BiffRecordRaw>();

		// Token: 0x04000F59 RID: 3929
		private List<BiffRecordRaw> \u1716 = new List<BiffRecordRaw>();

		// Token: 0x04000F5A RID: 3930
		private float \u2460\u00AC\u0090ª;

		// Token: 0x04000F5B RID: 3931
		private object[] \u1717;

		// Token: 0x04000F5C RID: 3932
		private object[] \u1718;

		// Token: 0x04000F5D RID: 3933
		private object[] \u1719;

		// Token: 0x04000F5E RID: 3934
		private IXLSRange \u171A;

		// Token: 0x04000F5F RID: 3935
		private string \u171B;

		// Token: 0x04000F60 RID: 3936
		private spr\u237B \u171C;

		// Token: 0x04000F61 RID: 3937
		private spr\u237B \u171D;

		// Token: 0x04000F62 RID: 3938
		private spr\u2457 \u171E;

		// Token: 0x04000F63 RID: 3939
		private bool? ᜟ = null;

		// Token: 0x04000F64 RID: 3940
		private string ᜠ;

		// Token: 0x04000F65 RID: 3941
		private string ᜡ;

		// Token: 0x04000F66 RID: 3942
		private XlsEventHandler ᜢ;
	}
}
