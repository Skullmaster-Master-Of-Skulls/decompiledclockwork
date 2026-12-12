using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Xls.Charts;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet.Charts
{
	// Token: 0x02000181 RID: 385
	public class XlsChartSeries : CollectionExtended<IChartSerie>, IChartSeries, ICloneParent, IList<IChartSerie>
	{
		// Token: 0x06001242 RID: 4674 RVA: 0x000B1854 File Offset: 0x000B0854
		internal XlsChartSeries(spr\u1DF5 A_0, object A_1)
		{
			int num = 5;
			this.ᜁ = new List<IRecordStorage>();
			this.ᜂ = new List<IRecordStorage>();
			this.ᜅ = new List<IChartSerie>();
			base..ctor(A_0, A_1);
			this.m_chart = (XlsChart)base.FindParent(typeof(XlsChart));
			if (this.m_chart == null)
			{
				throw new ApplicationException(RecordTableEnumerator.b("欺尼䴾⑀ⵂㅄ杆♈⥊❌⩎㉐❒畔㑖㡘㕚㍜ぞᕠ䍢ݤɦ䥨൪ɬ\u1a6eὰ\u1772孴", num));
			}
		}

		// Token: 0x1700066F RID: 1647
		protected internal IChartSerie this[int index]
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
				return base.List[index];
			}
		}

		// Token: 0x17000670 RID: 1648
		protected internal IChartSerie this[string name]
		{
			get
			{
				IChartSerie chartSerie;
				for (;;)
				{
					int num = 0;
					int count = base.Count;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0089:
						if (chartSerie.Name == name)
						{
							num2 = 4;
						}
						else
						{
							num++;
							num2 = 3;
						}
						break;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 2;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= count)
							{
								num2 = 1;
								continue;
							}
							chartSerie = base.List[num];
							num2 = 5;
							continue;
						case 1:
							goto IL_00BE;
						case 2:
							goto IL_00A4;
						case 3:
							goto IL_00A4;
						case 4:
							return chartSerie;
						case 5:
							goto IL_0089;
						}
						break;
						IL_00A4:
						num2 = 0;
					}
				}
				return chartSerie;
				IL_00BE:
				return null;
			}
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x000B19E4 File Offset: 0x000B09E4
		protected internal IChartSerie Add()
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
			ChartSerie chartSerie = new ChartSerie((spr\u2158)base.ReservedHandle, this);
			chartSerie.SetDefaultName(this.ᜀ());
			chartSerie.IsDefaultName = true;
			return this.Add(chartSerie);
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x000B1A4C File Offset: 0x000B0A4C
		protected internal IChartSerie Add(string name)
		{
			ChartSerie chartSerie;
			for (;;)
			{
				chartSerie = new ChartSerie((spr\u2158)base.ReservedHandle, this);
				chartSerie.Name = name;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.m_chart.ChartTitle = name;
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						goto IL_0091;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (this.m_chart.ChartTitle == null)
							{
								num = 0;
								continue;
							}
							goto IL_0093;
						}
						break;
					}
					break;
				}
			}
			IL_0091:
			IL_0093:
			return this.Add(chartSerie);
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x000B1AF4 File Offset: 0x000B0AF4
		protected internal IChartSerie Add(ExcelChartType serieType)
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
			XlsChartSerie xlsChartSerie = (XlsChartSerie)this.Add();
			xlsChartSerie.ᜁ(serieType, true);
			return xlsChartSerie;
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x000B1B44 File Offset: 0x000B0B44
		protected internal IChartSerie Add(string name, ExcelChartType serieType)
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
			IChartSerie chartSerie = this.Add(name);
			this.IsSerieCreating = true;
			chartSerie.SerieType = serieType;
			this.IsSerieCreating = false;
			return chartSerie;
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x000B1BA0 File Offset: 0x000B0BA0
		public new void RemoveAt(int index)
		{
			int num = 12;
			switch (0)
			{
			default:
				for (;;)
				{
					int count = base.List.Count;
					int num2 = 1;
					for (;;)
					{
						bool flag;
						bool flag2;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B2;
							default:
								if (false)
								{
								}
								this.m_chart.ᜣ();
								num2 = 7;
								continue;
							}
							break;
						case 1:
							if (index >= 0)
							{
								num2 = 14;
								continue;
							}
							goto IL_0214;
						case 2:
							if (this.m_chart.HasLegend)
							{
								num2 = 13;
								continue;
							}
							goto IL_0135;
						case 3:
							flag = false;
							goto IL_01D7;
						case 4:
							num2 = 6;
							continue;
						case 5:
							if (flag2)
							{
								num2 = 12;
								continue;
							}
							goto IL_019F;
						case 6:
							flag = count != 1;
							goto IL_01D7;
						case 7:
							goto IL_019A;
						case 8:
						{
							if (index >= count)
							{
								num2 = 16;
								continue;
							}
							if (true)
							{
							}
							XlsChartSerie xlsChartSerie = (XlsChartSerie)this[index];
							num2 = 2;
							continue;
						}
						case 9:
							goto IL_0135;
						case 10:
						{
							XlsChartSerie xlsChartSerie;
							if (this.ᜅ(xlsChartSerie.ChartGroup) == 0)
							{
								num2 = 4;
								continue;
							}
							num2 = 3;
							continue;
						}
						case 11:
							goto IL_01B2;
						case 12:
						{
							XlsChartSerie xlsChartSerie;
							this.m_chart.RemoveFormat(xlsChartSerie.GetCommonSerieFormat());
							num2 = 15;
							continue;
						}
						case 13:
						{
							ChartLegendEntriesColl chartLegendEntriesColl = (ChartLegendEntriesColl)this.m_chart.Legend.LegendEntries;
							chartLegendEntriesColl.Remove(index);
							num2 = 9;
							continue;
						}
						case 14:
							num2 = 8;
							continue;
						case 15:
							goto IL_019F;
						case 16:
							goto IL_00C9;
						}
						break;
						IL_0135:
						base.RemoveAt(index);
						num2 = 10;
						continue;
						IL_019F:
						this.UpdateSerieIndexAfterRemove(index);
						num2 = 11;
						continue;
						IL_01B2:
						if (!this.ᜈ())
						{
							num2 = 0;
							continue;
						}
						return;
						IL_01D7:
						flag2 = flag;
						num2 = 5;
					}
				}
				IL_00C9:
				goto IL_0214;
				IL_019A:
				return;
				IL_0214:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭁⩃≅ⵇ㉉", num));
			}
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x000B1DD8 File Offset: 0x000B0DD8
		public void Remove(string serieName)
		{
			int num = 13;
			int num2 = 0;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 1:
					goto IL_004B;
				case 2:
					goto IL_00A1;
				case 3:
				{
					XlsChartSerie xlsChartSerie;
					if (xlsChartSerie.Name == serieName)
					{
						num2 = 4;
						continue;
					}
					goto IL_004D;
				}
				case 4:
				{
					XlsChartSerie xlsChartSerie;
					this.RemoveAt(xlsChartSerie.Index);
					num3--;
					num4--;
					num2 = 5;
					continue;
				}
				case 5:
					goto IL_004D;
				case 6:
				{
					if (num3 >= num4)
					{
						if (true)
						{
						}
						num2 = 7;
						continue;
					}
					XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[num3];
					num2 = 3;
					continue;
				}
				case 7:
					return;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008D;
					default:
						if (false)
						{
						}
						goto IL_00A1;
					}
					break;
				}
				if (serieName == null)
				{
					num2 = 1;
					continue;
				}
				num3 = 0;
				num4 = base.Count;
				num2 = 8;
				continue;
				IL_004D:
				num3++;
				num2 = 2;
				continue;
				IL_00A1:
				num2 = 6;
			}
			IL_004B:
			IL_008D:
			throw new ArgumentException(RecordTableEnumerator.b("あ⁄㕆⁈⹊\u034c⹎㱐㙒", num));
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x000B1F0C File Offset: 0x000B0F0C
		internal new void ᜀ(IList<BiffRecordRaw> A_0, ref int A_1)
		{
			int num = 14;
			int num2 = 7;
			for (;;)
			{
				spr\u23A5 spr_u23A;
				BiffRecordRaw biffRecordRaw;
				switch (num2)
				{
				case 0:
					goto IL_0061;
				case 1:
				{
					int num3;
					this.ᜀ(num3, spr_u23A);
					num2 = 0;
					continue;
				}
				case 2:
					if (biffRecordRaw.TypeCode != TBIFFRecord.Blank)
					{
						num2 = 10;
						continue;
					}
					goto IL_0088;
				case 3:
					goto IL_00F3;
				case 4:
					if (biffRecordRaw.TypeCode != TBIFFRecord.Number)
					{
						num2 = 8;
						continue;
					}
					goto IL_0088;
				case 5:
					goto IL_005C;
				case 6:
					if (biffRecordRaw.TypeCode != TBIFFRecord.Label)
					{
						num2 = 9;
						continue;
					}
					goto IL_0088;
				case 8:
					if (true)
					{
					}
					num2 = 6;
					continue;
				case 9:
					num2 = 2;
					continue;
				case 10:
					return;
				case 11:
				{
					if (biffRecordRaw.TypeCode != TBIFFRecord.ChartSiIndex)
					{
						num2 = 3;
						continue;
					}
					int num3 = (int)((spr\u220C)biffRecordRaw).ᜁ();
					A_1++;
					biffRecordRaw = A_0[A_1];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num2 = 12;
						continue;
					}
					break;
				}
				case 12:
					goto IL_0061;
				case 13:
					if (spr_u23A.ᜅ() < base.Count)
					{
						num2 = 1;
						continue;
					}
					goto IL_0061;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				biffRecordRaw = A_0[A_1];
				num2 = 11;
				continue;
				IL_0061:
				num2 = 4;
				continue;
				IL_0088:
				spr_u23A = (spr\u23A5)biffRecordRaw;
				A_1++;
				biffRecordRaw = A_0[A_1];
				num2 = 13;
			}
			IL_005C:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁃❅㱇⭉", num));
			IL_00F3:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0743⹅⥇㡉㡋ᵍ㥏᭑㩓㉕㵗≙籛ⱝ՟š\u0b63ᑥ౧䩩ཫ\u0f6dṯᱱ\u1b73ɵ塷\u1879\u197b幽\ue67f\ued81\uf183\ue885\uec87ꒉ", num));
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x000B20F4 File Offset: 0x000B10F4
		public void SerializeDataToList(RecordArrayList records)
		{
			int num = 14;
			int num2 = 2;
			for (;;)
			{
				IEnumerator<IChartSerie> enumerator;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					try
					{
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_00A7;
							case 3:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 4;
									continue;
								}
								XlsChartSerie xlsChartSerie = (XlsChartSerie)enumerator.Current;
								xlsChartSerie.SerializeDataToList(records);
								num2 = 2;
								continue;
							}
							case 4:
								num2 = 1;
								continue;
							}
							IL_0085:
							num2 = 3;
							continue;
							goto IL_0085;
						}
						IL_00A7:
						goto IL_0168;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00FF;
							case 1:
								enumerator.Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0101;
								default:
									if (false)
									{
									}
									num2 = 0;
									continue;
								}
								break;
							}
							if (enumerator == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_00FF:
						IL_0101:;
					}
					goto IL_0102;
				case 1:
					goto IL_0033;
				}
				if (records == null)
				{
					num2 = 1;
					continue;
				}
				IL_0102:
				this.ᜁ.Clear();
				this.ᜂ.Clear();
				this.ᜃ = base.Count;
				this.ᜄ = base.Count;
				enumerator = base.List.GetEnumerator();
				num2 = 0;
			}
			IL_0033:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⭇╉㹋⩍⍏", num));
			IL_0168:
			records.ᜀ(this.ᜁ);
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x000B2288 File Offset: 0x000B1288
		[CLSCompliant(false)]
		internal new void ᜀ(RecordArrayList A_0)
		{
			int num = 2;
			int num2 = 4;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00D0;
					}
					break;
				case 1:
					goto IL_009E;
				case 2:
				{
					if (num3 >= count)
					{
						num2 = 0;
						continue;
					}
					XlsChartSerie xlsChartSerie = (XlsChartSerie)base.InnerList[num3];
					xlsChartSerie.ᜄ(A_0);
					num3++;
					num2 = 1;
					continue;
				}
				case 3:
					goto IL_004E;
				case 4:
					if (true)
					{
					}
					break;
				case 5:
					goto IL_009E;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num3 = 0;
				count = base.Count;
				num2 = 5;
				continue;
				IL_009E:
				num2 = 2;
			}
			IL_004E:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹弻儽㈿♁㝃", num));
			IL_00D0:
			if (false)
			{
			}
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x000B236C File Offset: 0x000B136C
		public IChartSerie Add(XlsChartSerie serieToAdd)
		{
			int num = 5;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					serieToAdd.SetDefaultName(this.ᜀ());
					num2 = 7;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						if (false)
						{
						}
						if (serieToAdd.IsDefaultName)
						{
							num2 = 0;
							continue;
						}
						goto IL_010B;
					}
					break;
				case 3:
					goto IL_0055;
				case 4:
					goto IL_0057;
				case 5:
					return serieToAdd;
				case 6:
					return serieToAdd;
				case 7:
					goto IL_010B;
				case 8:
					if (!this.m_chart.ParentWorkbook.Loading)
					{
						num2 = 4;
						continue;
					}
					this.ᜅ.Add(serieToAdd);
					num2 = 5;
					continue;
				}
				if (serieToAdd == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 2;
				continue;
				IL_0057:
				serieToAdd.Number = serieToAdd.Index;
				this.ᜅ.Clear();
				num2 = 6;
				continue;
				IL_010B:
				base.Add(serieToAdd);
				serieToAdd.Index = base.List.Count - 1;
				num2 = 8;
			}
			IL_0055:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺堼䴾⡀♂ᅄ⡆ࡈ⽊⥌", num));
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x000B24D0 File Offset: 0x000B14D0
		protected override void OnClear()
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
			base.OnClear();
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x000B2514 File Offset: 0x000B1514
		public XlsChartSeries Clone(object parent, Dictionary<string, string> hashNewNames, Dictionary<int, int> fontIndexes)
		{
			switch (0)
			{
			default:
			{
				XlsChartSeries xlsChartSeries;
				for (;;)
				{
					IL_004B:
					xlsChartSeries = new ChartSeries((spr\u2158)base.ReservedHandle, parent);
					int num = 0;
					int count = base.InnerList.Count;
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
							if (true)
							{
							}
							switch (num2)
							{
							case 0:
								return xlsChartSeries;
							case 1:
							{
								if (num >= count)
								{
									goto IL_0083;
								}
								XlsChartSerie xlsChartSerie = base.InnerList[num] as XlsChartSerie;
								XlsChartSerie xlsChartSerie2 = xlsChartSerie.Clone(xlsChartSeries, hashNewNames, fontIndexes);
								xlsChartSeries.Add(xlsChartSerie2);
								num++;
								num2 = 2;
								continue;
							}
							case 2:
								goto IL_0076;
							case 3:
								goto IL_0076;
							}
							goto IL_004B;
							IL_0076:
							num2 = 1;
							continue;
						}
						IL_0083:
						num2 = 0;
					}
				}
				return xlsChartSeries;
			}
			}
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x000B25F4 File Offset: 0x000B15F4
		public override object Clone(object parent)
		{
			switch (0)
			{
			default:
			{
				XlsChartSeries xlsChartSeries;
				for (;;)
				{
					IL_0043:
					xlsChartSeries = new ChartSeries((spr\u2158)base.ReservedHandle, parent);
					List<IChartSerie> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					if (true)
					{
					}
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
								return xlsChartSeries;
							case 1:
								goto IL_0078;
							case 2:
							{
								if (num >= count)
								{
									goto IL_0085;
								}
								XlsChartSerie xlsChartSerie = innerList[num] as XlsChartSerie;
								XlsChartSerie xlsChartSerie2 = xlsChartSerie.Clone(xlsChartSeries, null, null);
								xlsChartSeries.Add(xlsChartSerie2);
								num++;
								num2 = 3;
								continue;
							}
							case 3:
								goto IL_0078;
							}
							goto IL_0043;
							IL_0078:
							num2 = 2;
							continue;
						}
						IL_0085:
						num2 = 0;
					}
				}
				return xlsChartSeries;
			}
			}
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x000B26D4 File Offset: 0x000B16D4
		internal int ᜅ(int A_0)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 0;
				int count = base.List.Count;
				int num3 = 5;
				for (;;)
				{
					if (true)
					{
					}
					switch (num3)
					{
					case 0:
						return num;
					case 1:
						if (((XlsChartSerie)base.List[num2]).ChartGroup == A_0)
						{
							num3 = 6;
							continue;
						}
						goto IL_0046;
					case 2:
						goto IL_0046;
					case 3:
						if (num2 >= count)
						{
							num3 = 0;
							continue;
						}
						num3 = 1;
						continue;
					case 4:
						goto IL_00B9;
					case 5:
						goto IL_00B9;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B9;
						default:
							if (false)
							{
							}
							num++;
							num3 = 2;
							continue;
						}
						break;
					}
					break;
					IL_0046:
					num2++;
					num3 = 4;
					continue;
					IL_00B9:
					num3 = 3;
				}
			}
			return num;
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x000B27B8 File Offset: 0x000B17B8
		internal new List<XlsChartSerie> ᜂ(int A_0)
		{
			switch (0)
			{
			default:
			{
				List<XlsChartSerie> list;
				for (;;)
				{
					IL_0033:
					list = new List<XlsChartSerie>();
					int num = 0;
					int count = base.List.Count;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_006E:
						num++;
						num2 = 3;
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
						case 0:
							goto IL_00CE;
						case 1:
						{
							if (num >= count)
							{
								num2 = 6;
								continue;
							}
							XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[num];
							num2 = 4;
							continue;
						}
						case 2:
						{
							XlsChartSerie xlsChartSerie;
							list.Add(xlsChartSerie);
							num2 = 5;
							continue;
						}
						case 3:
							goto IL_00CE;
						case 4:
						{
							XlsChartSerie xlsChartSerie;
							if (xlsChartSerie.ChartGroup == A_0)
							{
								num2 = 2;
								continue;
							}
							goto IL_006E;
						}
						case 5:
							goto IL_008D;
						case 6:
							return list;
						}
						goto IL_0033;
						IL_00CE:
						if (true)
						{
						}
						num2 = 1;
					}
					IL_008D:
					goto IL_006E;
				}
				return list;
			}
			}
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x000B28BC File Offset: 0x000B18BC
		internal new int ᜀ(ExcelChartType A_0, bool A_1)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					num = 0;
					int num2 = 0;
					int count = base.List.Count;
					int num3 = 8;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							XlsChartSerie xlsChartSerie;
							if (xlsChartSerie.UsePrimaryAxis == A_1)
							{
								num3 = 5;
								continue;
							}
							goto IL_0060;
						}
						case 1:
						{
							XlsChartSerie xlsChartSerie;
							if (xlsChartSerie.SerieType == A_0)
							{
								num3 = 2;
								continue;
							}
							goto IL_0060;
						}
						case 2:
							num3 = 0;
							continue;
						case 3:
							goto IL_00BB;
						case 4:
						{
							if (num2 >= count)
							{
								num3 = 7;
								continue;
							}
							XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[num2];
							num3 = 1;
							continue;
						}
						case 5:
							if (true)
							{
							}
							num++;
							num3 = 6;
							continue;
						case 6:
							goto IL_0060;
						case 7:
							return num;
						case 8:
							goto IL_00BB;
						}
						break;
						IL_0060:
						num2++;
						num3 = 3;
						continue;
						IL_00BB:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0060;
						default:
							if (false)
							{
							}
							num3 = 4;
							break;
						}
					}
				}
				return num;
			}
			}
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x000B29E8 File Offset: 0x000B19E8
		internal new int ᜀ(ExcelChartType A_0)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					for (;;)
					{
						string text = XlsChartFormat.ᜉ(A_0);
						num = 0;
						int num2 = 0;
						int count = base.List.Count;
						int num3 = 0;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_00CE;
							case 1:
								goto IL_00EA;
							case 2:
								if (num2 >= count)
								{
									num3 = 1;
									continue;
								}
								num3 = 4;
								continue;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num++;
									num3 = 5;
									continue;
								}
								break;
							case 4:
								if (((XlsChartSerie)base.List[num2]).StartType == text)
								{
									num3 = 3;
									continue;
								}
								goto IL_005F;
							case 5:
								goto IL_005F;
							case 6:
								goto IL_00CE;
							}
							break;
							IL_005F:
							num2++;
							num3 = 6;
							continue;
							IL_00CE:
							num3 = 2;
						}
					}
				}
				IL_00EA:
				if (true)
				{
				}
				return num;
			}
			}
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x000B2AEC File Offset: 0x000B1AEC
		internal void ᜉ()
		{
			for (;;)
			{
				if (true)
				{
				}
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_002C;
					case 2:
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						}
						if (false)
						{
						}
						if (num >= base.Count)
						{
							num2 = 0;
							continue;
						}
						XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[num];
						xlsChartSerie.ChartGroup = 0;
						((XlsChartDataPointsCollection)xlsChartSerie.DataPoints).Clear();
						num++;
						num2 = 1;
						continue;
					}
					case 3:
						goto IL_002C;
					}
					break;
					IL_002C:
					num2 = 2;
				}
			}
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x000B2BA0 File Offset: 0x000B1BA0
		public int FindOrderByType(ExcelChartType type)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num4;
				for (;;)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					Dictionary<int, object> dictionary2 = new Dictionary<int, object>(5);
					int num2 = 0;
					int num3 = 3;
					for (;;)
					{
						int num5;
						switch (num3)
						{
						case 0:
							return num4;
						case 1:
						{
							string text;
							if (dictionary.ContainsKey(text))
							{
								num3 = 15;
								continue;
							}
							goto IL_00FE;
						}
						case 2:
						{
							int chartGroup;
							if (!dictionary2.ContainsKey(chartGroup))
							{
								num3 = 11;
								continue;
							}
							goto IL_01BB;
						}
						case 3:
							goto IL_01D0;
						case 4:
							goto IL_01D0;
						case 5:
						{
							string text2 = XlsChartFormat.ᜉ(type);
							num4 = 0;
							num5 = 0;
							int num6 = XlsChart.ᜯ.Length;
							goto IL_01AD;
						}
						case 6:
						{
							if (true)
							{
							}
							int num6;
							if (num5 >= num6)
							{
								num3 = 12;
								continue;
							}
							string text = XlsChart.ᜯ[num5];
							num3 = 7;
							continue;
						}
						case 7:
						{
							string text;
							string text2;
							if (text2 == text)
							{
								num3 = 0;
								continue;
							}
							num3 = 1;
							continue;
						}
						case 8:
							goto IL_01BB;
						case 9:
							goto IL_0169;
						case 10:
							goto IL_00FE;
						case 11:
						{
							int chartGroup;
							dictionary2.Add(chartGroup, null);
							XlsChartSerie xlsChartSerie;
							string text2 = XlsChartFormat.ᜉ(xlsChartSerie.SerieType);
							dictionary[text2] = null;
							num3 = 8;
							continue;
						}
						case 12:
							goto IL_0192;
						case 13:
							goto IL_0169;
						case 14:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01AD;
							default:
							{
								if (false)
								{
								}
								if (num2 >= base.Count)
								{
									num3 = 5;
									continue;
								}
								XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[num2];
								int chartGroup = xlsChartSerie.ChartGroup;
								num3 = 2;
								continue;
							}
							}
							break;
						case 15:
							num4++;
							num3 = 10;
							continue;
						}
						break;
						IL_00FE:
						num5++;
						num3 = 13;
						continue;
						IL_0169:
						num3 = 6;
						continue;
						IL_01AD:
						num3 = 9;
						continue;
						IL_01BB:
						num2++;
						num3 = 4;
						continue;
						IL_01D0:
						num3 = 14;
					}
				}
				return num4;
				IL_0192:
				throw new ApplicationException(RecordTableEnumerator.b("猻䰽\u243f❁㙃晅⭇⭉≋⁍㽏♑瑓㑕㵗穙㩛ㅝᕟౡc䡥", num));
			}
			}
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x000B2DE0 File Offset: 0x000B1DE0
		internal new void ᜀ(BaseFormatType A_0, TopFormatType A_1)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0024;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							if (false)
							{
							}
							if (num >= base.Count)
							{
								num2 = 3;
								continue;
							}
							IChartSerieDataFormat dataFormat = ((XlsChartSerie)base.List[num]).DataPoints.DefaultDataPoint.DataFormat;
							dataFormat.BarType = A_0;
							dataFormat.BarTopType = A_1;
							num++;
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						}
						break;
					case 2:
						goto IL_0024;
					case 3:
						return;
					}
					break;
					IL_0024:
					num2 = 1;
				}
			}
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x000B2EA0 File Offset: 0x000B1EA0
		private new void ᜀ(int A_0, spr\u23A5 A_1)
		{
			int num = 4;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 5;
					continue;
				case 1:
					goto IL_0076;
				case 2:
					if (A_1 != null)
					{
						goto IL_00C6;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A5;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					if (true)
					{
					}
					break;
				case 4:
					goto IL_00B0;
				case 5:
					if (A_0 < 1)
					{
						goto IL_00A5;
					}
					num2 = 2;
					continue;
				}
				if (A_0 <= 3)
				{
					num2 = 0;
					continue;
				}
				goto IL_0078;
				IL_00A5:
				num2 = 4;
			}
			IL_0076:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻崽⼿ぁ⁃", num));
			IL_0078:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䤹唻眽⸿♁⅃㹅", num));
			IL_00B0:
			goto IL_0078;
			IL_00C6:
			XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[A_1.ᜅ()];
			xlsChartSerie.ᜀ(A_0, A_1);
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x000B2F94 File Offset: 0x000B1F94
		internal List<BiffRecordRaw> ᜄ(int A_0)
		{
			int num = 18;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00AA:
				num2 = 17;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					num2 = 8;
					break;
				}
				break;
			}
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
				{
					List<BiffRecordRaw> list;
					return list;
				}
				case 1:
					goto IL_01EB;
				case 2:
					goto IL_01B0;
				case 3:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 16;
						continue;
					}
					List<List<BiffRecordRaw>> list3;
					List<BiffRecordRaw> list2 = list3[num3];
					num2 = 18;
					continue;
				}
				case 4:
				{
					int num4 = 0;
					num2 = 6;
					continue;
				}
				case 5:
				{
					List<List<BiffRecordRaw>> list3;
					if (list3 == null)
					{
						num2 = 13;
						continue;
					}
					if (true)
					{
					}
					int num5 = list3[0].Count;
					int num6 = 1;
					int count2 = list3.Count;
					num2 = 2;
					continue;
				}
				case 6:
					goto IL_018B;
				case 7:
				{
					List<BiffRecordRaw> list;
					List<BiffRecordRaw> list2;
					int num4;
					list.Add(list2[num4]);
					num2 = 1;
					continue;
				}
				case 9:
				{
					int num6;
					int count2;
					if (num6 >= count2)
					{
						num2 = 4;
						continue;
					}
					List<List<BiffRecordRaw>> list3;
					int num5 = Math.Max(num5, list3[num6].Count);
					num6++;
					num2 = 20;
					continue;
				}
				case 10:
					goto IL_0122;
				case 11:
				{
					int num4;
					int num5;
					if (num4 >= num5)
					{
						num2 = 0;
						continue;
					}
					num3 = 0;
					List<List<BiffRecordRaw>> list3;
					int count = list3.Count;
					num2 = 10;
					continue;
				}
				case 12:
					goto IL_0122;
				case 13:
					goto IL_011D;
				case 14:
					goto IL_018B;
				case 15:
					goto IL_024E;
				case 16:
				{
					int num4;
					num4++;
					num2 = 14;
					continue;
				}
				case 17:
					num2 = 19;
					continue;
				case 18:
				{
					List<BiffRecordRaw> list2;
					int num4;
					if (list2.Count > num4)
					{
						num2 = 7;
						continue;
					}
					goto IL_01EB;
				}
				case 19:
				{
					if (A_0 < 1)
					{
						num2 = 15;
						continue;
					}
					List<BiffRecordRaw> list = new List<BiffRecordRaw>();
					List<List<BiffRecordRaw>> list3 = this.ᜀ(A_0);
					num2 = 5;
					continue;
				}
				case 20:
					goto IL_01B0;
				}
				break;
				IL_0122:
				num2 = 3;
				continue;
				IL_018B:
				num2 = 11;
				continue;
				IL_01B0:
				num2 = 9;
				continue;
				IL_01EB:
				num3++;
				num2 = 12;
			}
			if (A_0 <= 3)
			{
				goto IL_00AA;
			}
			goto IL_0145;
			IL_011D:
			return null;
			IL_0145:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("Ň⑉⡋⭍⡏", num));
			IL_024E:
			goto IL_0145;
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x000B3234 File Offset: 0x000B2234
		private new List<List<BiffRecordRaw>> ᜀ(int A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					List<List<BiffRecordRaw>> list = new List<List<BiffRecordRaw>>();
					int num = 0;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (num >= base.Count)
							{
								num2 = 2;
								continue;
							}
							XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[num];
							List<BiffRecordRaw> list2 = xlsChartSerie.ᜀ(A_0);
							num2 = 5;
							continue;
						}
						case 1:
							goto IL_00F1;
						case 2:
							if (true)
							{
							}
							num2 = 8;
							continue;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00F1;
							default:
								goto IL_00D6;
							}
							break;
						case 4:
							goto IL_00F6;
						case 5:
						{
							List<BiffRecordRaw> list2;
							if (list2 != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0070;
						}
						case 6:
							goto IL_00F6;
						case 7:
						{
							List<BiffRecordRaw> list2;
							list.Add(list2);
							num2 = 1;
							continue;
						}
						case 8:
							if (list.Count == 0)
							{
								num2 = 3;
								continue;
							}
							return list;
						}
						break;
						IL_0070:
						num++;
						num2 = 4;
						continue;
						IL_00F1:
						goto IL_0070;
						IL_00F6:
						num2 = 0;
					}
				}
				IL_00D6:
				if (false)
				{
				}
				return null;
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x000B336C File Offset: 0x000B236C
		protected internal void UpdateSerieIndexAfterRemove(int index)
		{
			int num = 9;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (index > base.List.Count)
					{
						num2 = 4;
						continue;
					}
					int num3 = index;
					int count = base.List.Count;
					num2 = 3;
					continue;
				}
				case 1:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[num3];
					xlsChartSerie.Index--;
					num3++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				}
				case 2:
					goto IL_0104;
				case 3:
					goto IL_00DF;
				case 4:
					goto IL_00DD;
				case 5:
					num2 = 0;
					continue;
				case 6:
					goto IL_00DF;
				}
				if (index >= 0)
				{
					num2 = 5;
					continue;
				}
				break;
				IL_00DF:
				num2 = 1;
			}
			IL_00DD:
			goto IL_0106;
			IL_0104:
			return;
			IL_0106:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嘾⽀❂⁄㽆", num));
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x000B3494 File Offset: 0x000B2494
		public ExcelChartType GetTypeByOrder(int order)
		{
			int num = 18;
			XlsChartSerie xlsChartSerie;
			for (;;)
			{
				int num2 = 0;
				int count = base.Count;
				int num3 = 5;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_006C;
					case 1:
						goto IL_00A6;
					case 2:
						if (num2 >= count)
						{
							num3 = 3;
							continue;
						}
						xlsChartSerie = (XlsChartSerie)base.List[num2];
						num3 = 4;
						continue;
					case 3:
						goto IL_00CC;
					case 4:
						if (xlsChartSerie.ChartGroup == order)
						{
							num3 = 1;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006C;
						default:
							if (false)
							{
							}
							num2++;
							num3 = 0;
							continue;
						}
						break;
					case 5:
						goto IL_00A8;
					}
					break;
					IL_00A8:
					num3 = 2;
					continue;
					IL_006C:
					goto IL_00A8;
				}
			}
			IL_00A6:
			return xlsChartSerie.SerieType;
			IL_00CC:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0747㡉⡋⭍≏", num));
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x000B3584 File Offset: 0x000B2584
		internal new void ᜀ(XlsChartSerieDataFormat A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					}
					if (false)
					{
					}
					int num = 0;
					int count = base.List.Count;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (num >= count)
							{
								num2 = 1;
								continue;
							}
							XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[num];
							XlsChartDataPointsCollection xlsChartDataPointsCollection = (XlsChartDataPointsCollection)xlsChartSerie.DataPoints;
							xlsChartDataPointsCollection.ClearDataFormats(A_0);
							num++;
							num2 = 3;
							continue;
						}
						case 1:
							goto IL_007C;
						case 2:
							goto IL_0066;
						case 3:
							goto IL_0066;
						}
						break;
						IL_0066:
						num2 = 0;
					}
				}
				IL_007C:
				if (true)
				{
				}
				return;
			}
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x000B3650 File Offset: 0x000B2650
		internal new string ᜀ()
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return CollectionExtended<IChartSerie>.GenerateDefaultName(base.List, RecordTableEnumerator.b("攵崷䠹唻嬽", num));
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x000B36B0 File Offset: 0x000B26B0
		internal string ᜆ(int A_0)
		{
			int num = 13;
			IList<IChartSerie> list;
			for (;;)
			{
				int count = base.List.Count;
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						list = base.List;
						num2 = 2;
						continue;
					case 1:
					{
						if (A_0 == base.List.Count)
						{
							num2 = 0;
							continue;
						}
						list = new List<IChartSerie>(A_0);
						int num3 = 0;
						num2 = 4;
						continue;
					}
					case 2:
						goto IL_0089;
					case 3:
						goto IL_00D8;
					case 4:
						goto IL_00A2;
					case 5:
						goto IL_00A2;
					case 6:
						num2 = 7;
						continue;
					case 7:
						if (A_0 < 0)
						{
							num2 = 8;
							continue;
						}
						num2 = 1;
						continue;
					case 8:
						goto IL_00F4;
					case 9:
					{
						int num3;
						if (num3 < A_0)
						{
							list.Add(base.List[num3]);
							num3++;
							num2 = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D8;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 10:
						if (true)
						{
						}
						if (A_0 <= count)
						{
							num2 = 6;
							continue;
						}
						goto IL_008E;
					}
					break;
					IL_00A2:
					num2 = 9;
				}
			}
			IL_0089:
			goto IL_0152;
			IL_008E:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩂ᙄ≆㭈≊⡌\u064e㽐㝒ご⽖", num));
			IL_00D8:
			goto IL_0152;
			IL_00F4:
			goto IL_008E;
			IL_0152:
			return CollectionExtended<IChartSerie>.GenerateDefaultName(list, RecordTableEnumerator.b("၂⁄㕆⁈⹊", num));
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x000B3824 File Offset: 0x000B2824
		public void UpdateFormula(int currentIndex, int srcIndex, Rectangle srcRect, int destIndex, Rectangle destRect)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (false)
						{
						}
						List<IChartSerie> innerList = base.InnerList;
						int num = 0;
						int count = innerList.Count;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								if (num >= count)
								{
									num2 = 1;
									continue;
								}
								XlsChartSerie xlsChartSerie = (XlsChartSerie)innerList[num];
								xlsChartSerie.UpdateFormula(currentIndex, srcIndex, srcRect, destIndex, destRect);
								num++;
								num2 = 3;
								continue;
							}
							case 1:
								return;
							case 2:
								goto IL_0070;
							case 3:
								goto IL_0070;
							}
							break;
							IL_0070:
							num2 = 0;
						}
						break;
					}
					}
				}
				return;
			}
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x000B38E8 File Offset: 0x000B28E8
		public int GetLegendEntryOffset(int iSerIndex)
		{
			int num = 2;
			int num2 = 1;
			int num4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E2;
				case 2:
					goto IL_0068;
				case 3:
				{
					int num3;
					if (num3 >= iSerIndex)
					{
						num2 = 0;
						continue;
					}
					XlsChartSerie xlsChartSerie = (XlsChartSerie)base.List[num3];
					num4 += xlsChartSerie.TrendLines.Count;
					num3++;
					num2 = 5;
					continue;
				}
				case 4:
					goto IL_00C8;
				case 5:
					goto IL_00C8;
				}
				if (iSerIndex < base.Count)
				{
					num4 = 0;
					int num3 = 0;
					if (true)
					{
					}
					num2 = 4;
					continue;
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
					num2 = 2;
					continue;
				}
				IL_00C8:
				num2 = 3;
			}
			IL_0068:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷椹夻䰽\u093fⱁ⁃⍅ぇ", num));
			IL_00E2:
			return num4 + base.Count;
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x000B39E4 File Offset: 0x000B29E4
		public void AssignTrendDataLabel(XlsChartTextArea area)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				sprᴌ sprᴌ;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_016B;
					case 1:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num2 = 10;
							continue;
						}
						IChartSerie chartSerie = base.List[num3];
						IChartTrendLines trendLines = chartSerie.TrendLines;
						int num4 = 0;
						int count2 = trendLines.Count;
						num2 = 3;
						continue;
					}
					case 2:
					{
						if (sprᴌ.ᜊ() == (int)area.ObjectLink.ᜁ())
						{
							num2 = 0;
							continue;
						}
						int num4;
						num4++;
						num2 = 7;
						continue;
					}
					case 3:
						goto IL_008B;
					case 5:
						goto IL_0081;
					case 6:
					{
						int num3;
						num3++;
						num2 = 8;
						continue;
					}
					case 7:
						goto IL_008B;
					case 8:
						goto IL_0112;
					case 9:
						goto IL_0112;
					case 10:
						return;
					case 11:
					{
						int num4;
						int count2;
						if (num4 >= count2)
						{
							num2 = 6;
							continue;
						}
						IChartTrendLines trendLines;
						sprᴌ = (sprᴌ)trendLines[num4];
						num2 = 2;
						continue;
					}
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
					{
						if (false)
						{
						}
						if (area == null)
						{
							num2 = 5;
							continue;
						}
						int num3 = 0;
						int count = base.Count;
						num2 = 9;
						continue;
					}
					}
					IL_008B:
					num2 = 11;
					continue;
					IL_0112:
					num2 = 1;
				}
				IL_0081:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("❅㩇⽉ⵋ", num));
				IL_016B:
				sprᴌ.ᜀ(area);
				return;
			}
			}
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x000B3B94 File Offset: 0x000B2B94
		internal void ᜄ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					}
					if (false)
					{
					}
					int num = 0;
					int count = base.Count;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							goto IL_0069;
						case 2:
						{
							if (num >= count)
							{
								num2 = 0;
								continue;
							}
							IChartSerie chartSerie = base.List[num];
							IChartTrendLines trendLines = chartSerie.TrendLines;
							chartSerie.HasErrorBarsX = false;
							chartSerie.HasErrorBarsY = false;
							trendLines.Clear();
							num++;
							num2 = 1;
							continue;
						}
						case 3:
							if (true)
							{
							}
							goto IL_0069;
						}
						break;
						IL_0069:
						num2 = 2;
					}
				}
				return;
			}
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x000B3C5C File Offset: 0x000B2C5C
		internal new void ᜀ(Dictionary<int, int> A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int count = base.Count;
					int num = 10;
					for (;;)
					{
						List<IChartSerie> innerList;
						int num5;
						SortedList<int, XlsChartSerie> sortedList;
						int num6;
						switch (num)
						{
						case 0:
							goto IL_01B4;
						case 1:
						{
							int num2;
							int num3;
							if (A_0.TryGetValue(num2, out num3))
							{
								num = 11;
								continue;
							}
							goto IL_0113;
						}
						case 2:
						{
							int num4;
							if (num4 >= count)
							{
								num = 6;
								continue;
							}
							IList<XlsChartSerie> values;
							XlsChartSerie xlsChartSerie = values[num4];
							innerList[num4] = xlsChartSerie;
							int num2 = xlsChartSerie.Index;
							Dictionary<int, int> dictionary;
							dictionary[num4] = num2;
							xlsChartSerie.Index = num4;
							num4++;
							num = 7;
							continue;
						}
						case 3:
							goto IL_0113;
						case 4:
						{
							if (num5 >= count)
							{
								num = 9;
								continue;
							}
							Dictionary<int, int> dictionary;
							int num2 = dictionary[num5];
							num = 1;
							continue;
						}
						case 5:
							goto IL_00F2;
						case 6:
							num5 = 0;
							num = 0;
							continue;
						case 7:
							goto IL_01D9;
						case 8:
							if (true)
							{
							}
							num = 18;
							continue;
						case 9:
							return;
						case 10:
							if (count > 1)
							{
								num = 20;
								continue;
							}
							return;
						case 11:
						{
							XlsChartAxis xlsChartAxis = this.m_chart.PrimaryCategoryAxis as XlsChartAxis;
							XlsChartAxis xlsChartAxis2 = this.m_chart.PrimaryValueAxis as XlsChartAxis;
							num = 12;
							continue;
						}
						case 12:
						{
							int num3;
							XlsChartAxis xlsChartAxis;
							if (num3 != xlsChartAxis.AxisId)
							{
								num = 8;
								continue;
							}
							goto IL_0113;
						}
						case 13:
						{
							XlsChartSerie xlsChartSerie2 = (XlsChartSerie)innerList[num5];
							xlsChartSerie2.UsePrimaryAxis = false;
							num = 3;
							continue;
						}
						case 14:
						{
							IList<XlsChartSerie> values = sortedList.Values;
							Dictionary<int, int> dictionary = new Dictionary<int, int>();
							int num4 = 0;
							num = 19;
							continue;
						}
						case 15:
							goto IL_00FE;
						case 16:
							goto IL_00F2;
						case 17:
							goto IL_01B4;
						case 18:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00FE;
							default:
							{
								if (false)
								{
								}
								int num3;
								XlsChartAxis xlsChartAxis2;
								if (num3 != xlsChartAxis2.AxisId)
								{
									num = 13;
									continue;
								}
								goto IL_0113;
							}
							}
							break;
						case 19:
							goto IL_01D9;
						case 20:
							innerList = base.InnerList;
							sortedList = new SortedList<int, XlsChartSerie>();
							num6 = 0;
							num = 16;
							continue;
						}
						break;
						IL_00F2:
						num = 15;
						continue;
						IL_00FE:
						if (num6 >= count)
						{
							num = 14;
							continue;
						}
						XlsChartSerie xlsChartSerie3 = (XlsChartSerie)innerList[num6];
						int index = xlsChartSerie3.Index;
						sortedList.Add(index, xlsChartSerie3);
						num6++;
						num = 5;
						continue;
						IL_0113:
						num5++;
						num = 17;
						continue;
						IL_01B4:
						num = 4;
						continue;
						IL_01D9:
						num = 2;
					}
				}
				return;
			}
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x000B3F50 File Offset: 0x000B2F50
		internal new void ᜀ(bool[] A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (false)
						{
						}
						List<IChartSerie> innerList = base.InnerList;
						int num = 0;
						int count = base.Count;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0070;
							case 1:
								goto IL_0070;
							case 2:
								return;
							case 3:
							{
								if (num >= count)
								{
									num2 = 2;
									continue;
								}
								XlsChartSerie xlsChartSerie = (XlsChartSerie)innerList[num];
								xlsChartSerie.ᜀ(A_0);
								num++;
								num2 = 1;
								continue;
							}
							}
							break;
							IL_0070:
							num2 = 3;
						}
						break;
					}
					}
				}
				return;
			}
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x000B400C File Offset: 0x000B300C
		internal new void ᜀ(int[] A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					}
					if (false)
					{
					}
					List<IChartSerie> innerList = base.InnerList;
					int num = 0;
					int count = base.Count;
					if (true)
					{
					}
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
						{
							if (num >= count)
							{
								num2 = 0;
								continue;
							}
							XlsChartSerie xlsChartSerie = (XlsChartSerie)innerList[num];
							xlsChartSerie.ᜀ(A_0);
							num++;
							num2 = 3;
							continue;
						}
						case 2:
							goto IL_0070;
						case 3:
							goto IL_0070;
						}
						break;
						IL_0070:
						num2 = 1;
					}
				}
				return;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x000B40C8 File Offset: 0x000B30C8
		internal List<IChartSerie> AdditionOrder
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
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x000B410C File Offset: 0x000B310C
		internal bool ᜈ()
		{
			for (;;)
			{
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return false;
					case 1:
						if (!this[num].UsePrimaryAxis)
						{
							num2 = 2;
							continue;
						}
						num++;
						num2 = 4;
						continue;
					case 2:
						return true;
					case 3:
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
							goto IL_008D;
						}
						break;
					case 4:
						goto IL_008D;
					case 5:
						if (num >= base.Count)
						{
							num2 = 0;
							continue;
						}
						num2 = 1;
						continue;
					}
					break;
					IL_008D:
					num2 = 5;
				}
			}
			return true;
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x000B41C8 File Offset: 0x000B31C8
		internal IList<IRecordStorage> TrendErrorList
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
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x000B420C File Offset: 0x000B320C
		// (set) Token: 0x0600126C RID: 4716 RVA: 0x000B4250 File Offset: 0x000B3250
		internal int TrendErrorBarIndex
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

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x000B4294 File Offset: 0x000B3294
		internal IList<IRecordStorage> TrendLabels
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
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x000B42D8 File Offset: 0x000B32D8
		// (set) Token: 0x0600126F RID: 4719 RVA: 0x000B431C File Offset: 0x000B331C
		internal int TrendIndex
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

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x000B4360 File Offset: 0x000B3360
		// (set) Token: 0x06001271 RID: 4721 RVA: 0x000B43A4 File Offset: 0x000B33A4
		internal bool IsSerieCreating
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

		// Token: 0x04000E53 RID: 3667
		private string \u2593\u0088\u0098\u00AE;

		// Token: 0x04000E54 RID: 3668
		internal new const string ᜀ = "Serie";

		// Token: 0x04000E55 RID: 3669
		protected internal XlsChart m_chart;

		// Token: 0x04000E56 RID: 3670
		private new IList<IRecordStorage> ᜁ;

		// Token: 0x04000E57 RID: 3671
		private new IList<IRecordStorage> ᜂ;

		// Token: 0x04000E58 RID: 3672
		private float[] \u25D8\u007F\u008B\u0090;

		// Token: 0x04000E59 RID: 3673
		private int ᜃ;

		// Token: 0x04000E5A RID: 3674
		private int ᜄ;

		// Token: 0x04000E5B RID: 3675
		private List<IChartSerie> ᜅ;

		// Token: 0x04000E5C RID: 3676
		private bool[] \u2609\u0088\u0084\u0097;

		// Token: 0x04000E5D RID: 3677
		private long[] \u2593\u009B\u00A3\u00AE;

		// Token: 0x04000E5E RID: 3678
		private byte[] \u25D9ª\u009B\u008A;

		// Token: 0x04000E5F RID: 3679
		private bool[] \u2460\u00A2\u00A2\u008D;

		// Token: 0x04000E60 RID: 3680
		private bool ᜆ;
	}
}
