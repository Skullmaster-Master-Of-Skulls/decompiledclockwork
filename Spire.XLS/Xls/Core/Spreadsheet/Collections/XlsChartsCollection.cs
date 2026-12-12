using System;
using System.Collections.Generic;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Security;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x0200001D RID: 29
	public class XlsChartsCollection : CollectionExtended<IChart>, ICharts
	{
		// Token: 0x06000238 RID: 568 RVA: 0x00013F24 File Offset: 0x00012F24
		internal XlsChartsCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜀ();
			this.ᜂ.Objects.TabSheetMoved += this.ᜀ;
		}

		// Token: 0x170000E9 RID: 233
		public IChart this[string name]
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
				return this.ᜁ[name];
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00013FB4 File Offset: 0x00012FB4
		public IChart Add()
		{
			int num = 0;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.Add(new ChartSheet((spr\u2158)base.ReservedHandle, this)
			{
				Name = CollectionExtended<IChart>.GenerateDefaultName(base.List, RecordTableEnumerator.b("电倷嬹主䨽", num))
			});
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00014030 File Offset: 0x00013030
		public IChart Add(string name)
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
			return this.Add(new ChartSheet((spr\u2158)base.ReservedHandle, this)
			{
				Name = name
			});
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0001408C File Offset: 0x0001308C
		public IChart Remove(string name)
		{
			int num = 12;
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
						goto IL_00A6;
					default:
						goto IL_008C;
					}
					break;
				case 2:
					goto IL_00A6;
				case 3:
					if (this.ᜂ.ObjectCount == 1)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_0044;
				}
				if (this.ᜁ.ContainsKey(name))
				{
					num2 = 2;
					continue;
				}
				goto IL_00D4;
				IL_00A6:
				num2 = 3;
			}
			IL_0044:
			IChart chart = this.ᜁ[name];
			base.Remove(chart);
			this.ᜂ.Objects.RemoveAt(((spr\u252A)chart).get_RealIndex());
			return chart;
			IL_008C:
			if (false)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("แ╃㕅㱇橉㭋⅍≏㥑❓㹕㵗㽙⡛繝\u035f\u0361\u0a63ࡥݧṩ䱫౭ᕯ剱ٳ፵ᕷᕹ\u0a7b᭽\ue47fꊁ\ue283\uf485\ue787\ue789겋揄\uf88f\uf791뒓\ue195\uf797\ue899\uf79bﲝ쾟춡쾣袥", num));
			IL_00D4:
			return null;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00014178 File Offset: 0x00013178
		public new IChart Add(IChart chartToAdd)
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
			this.AddInternal(chartToAdd);
			this.ᜂ.Objects.ᜀ((spr\u252A)chartToAdd);
			return chartToAdd;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x000141D4 File Offset: 0x000131D4
		internal new IChart ᜀ(sprἛ A_0)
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
			return this.ᜀ(A_0, ExcelParseOptions.Default, false, null, null);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0001421C File Offset: 0x0001321C
		internal new IChart ᜀ(sprἛ A_0, ExcelParseOptions A_1, bool A_2, Dictionary<int, int> A_3, IDecryptor A_4)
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
			XlsChart xlsChart = new XlsChart((spr\u2158)base.ReservedHandle, this, A_0, A_1, A_2, A_3, A_4);
			return this.Add(xlsChart);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00014278 File Offset: 0x00013278
		private new void ᜀ()
		{
			int num = 9;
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
				object obj = base.FindParent(typeof(XlsWorkbook));
				if (obj != null)
				{
					this.ᜂ = (XlsWorkbook)obj;
					return;
				}
				break;
			}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("漾\u2040ㅂ⁄⥆㵈歊≌ⵎ㭐㙒㙔⍖祘㡚㱜ㅞའ\u0c62ᅤ䝦୨\u0e6a䵬८Ṱٲ᭴፶坸", num));
		}

		/// <summary>
		/// Moves worksheet of collection source to destination.
		/// </summary>
		/// <param name="oldIndex">Old index.</param>
		/// <param name="newIndex">New index.</param>
		// Token: 0x06000241 RID: 577 RVA: 0x000142F4 File Offset: 0x000132F4
		public void Move(int oldIndex, int newIndex)
		{
			int num = 4;
			int num2 = 9;
			for (;;)
			{
				int count;
				switch (num2)
				{
				case 0:
					goto IL_00BE;
				case 1:
					return;
				case 2:
					if (oldIndex >= count)
					{
						num2 = 3;
						continue;
					}
					num2 = 7;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BE;
					default:
						goto IL_010D;
					}
					break;
				case 4:
					if (newIndex >= count)
					{
						num2 = 6;
						continue;
					}
					goto IL_0122;
				case 5:
					num2 = 2;
					continue;
				case 6:
					goto IL_00D8;
				case 7:
					if (true)
					{
					}
					if (newIndex >= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A9;
				case 8:
					if (oldIndex >= 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_006D;
				}
				if (oldIndex == newIndex)
				{
					num2 = 1;
					continue;
				}
				count = base.InnerList.Count;
				num2 = 8;
				continue;
				IL_00BE:
				num2 = 4;
			}
			return;
			IL_006D:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唹倻娽\u093fⱁ⁃⍅ぇ", num));
			IL_00A9:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("吹夻䤽\u093fⱁ⁃⍅ぇ", num));
			IL_00D8:
			goto IL_00A9;
			IL_010D:
			if (false)
			{
			}
			goto IL_006D;
			IL_0122:
			XlsChart xlsChart = base[oldIndex] as XlsChart;
			base.InnerList.RemoveAt(oldIndex);
			base.InnerList.Insert(newIndex, xlsChart);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0001444C File Offset: 0x0001344C
		private new void ᜀ(object A_0, XlsEventArgs A_1)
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
			CollectionExtended<IChart>.ChangeName(this.ᜁ, A_1);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00014494 File Offset: 0x00013494
		protected override void OnClear()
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
			base.OnClear();
			this.ᜁ.Clear();
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000144E0 File Offset: 0x000134E0
		private new void ᜀ(XlsChart A_0, int A_1)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					int realIndex;
					int num3;
					int num4;
					ITabSheet tabSheet;
					int num5;
					ITabSheets tabSheets;
					switch (num2)
					{
					case 1:
						num3 = realIndex - 1;
						num4 = -1;
						num2 = 9;
						continue;
					case 2:
						if (A_1 < realIndex)
						{
							goto IL_01B9;
						}
						goto IL_0195;
					case 3:
						goto IL_01C7;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B9;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_00A3;
						}
						break;
					case 5:
					{
						ITabSheet tabSheet2;
						tabSheet = tabSheet2;
						num2 = 14;
						continue;
					}
					case 6:
						goto IL_00F2;
					case 7:
						goto IL_0190;
					case 8:
						num3 = realIndex + 1;
						num4 = 1;
						num2 = 4;
						continue;
					case 9:
						goto IL_00A3;
					case 10:
						goto IL_008A;
					case 11:
					{
						XlsChart xlsChart = (XlsChart)tabSheet;
						int index = A_0.Index;
						int index2 = xlsChart.Index;
						this.ᜀ(index, index2);
						num2 = 7;
						continue;
					}
					case 12:
					{
						if (num5 > A_1)
						{
							num2 = 6;
							continue;
						}
						ITabSheet tabSheet2 = tabSheets[num5];
						num2 = 17;
						continue;
					}
					case 13:
						if (tabSheet != null)
						{
							num2 = 11;
							continue;
						}
						return;
					case 14:
						goto IL_00F2;
					case 15:
						if (A_1 > realIndex)
						{
							num2 = 8;
							continue;
						}
						num2 = 2;
						continue;
					case 16:
						goto IL_01C7;
					case 17:
					{
						ITabSheet tabSheet2;
						if (tabSheet2 is XlsChart)
						{
							num2 = 5;
							continue;
						}
						num5 += num4;
						num2 = 3;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 10;
						continue;
					}
					realIndex = A_0.RealIndex;
					num4 = 0;
					num3 = -1;
					tabSheets = this.ᜂ.TabSheets;
					num2 = 15;
					continue;
					IL_00A3:
					tabSheet = null;
					num5 = num3;
					num2 = 16;
					continue;
					IL_00F2:
					num2 = 13;
					continue;
					IL_01B9:
					num2 = 1;
					continue;
					IL_01C7:
					num2 = 12;
				}
				IL_008A:
				throw new ArgumentNullException(RecordTableEnumerator.b("弻嘽ℿぁぃ", num));
				IL_0190:
				return;
				IL_0195:
				throw new NotImplementedException(RecordTableEnumerator.b("缻嘽ℿぁぃ晅㽇⭉㽋⁍睏♑瑓㭕㝗ⱙ㥛㩝䁟\u0361\u1063䙥१٩k", num));
			}
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00014738 File Offset: 0x00013738
		private new void ᜀ(int A_0, int A_1)
		{
			int num = 2;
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
				default:
				{
					int num2 = 4;
					for (;;)
					{
						int count;
						switch (num2)
						{
						case 0:
							num2 = 2;
							continue;
						case 1:
							goto IL_01C4;
						case 2:
							if (A_0 >= count)
							{
								num2 = 1;
								continue;
							}
							num2 = 13;
							continue;
						case 3:
							goto IL_010A;
						case 5:
							goto IL_0175;
						case 6:
						{
							if (A_1 >= count)
							{
								num2 = 3;
								continue;
							}
							if (true)
							{
							}
							XlsChart xlsChart = base[A_0] as XlsChart;
							base.InnerList.RemoveAt(A_0);
							base.InnerList.Insert(A_1, xlsChart);
							int num3 = Math.Min(A_1, A_0);
							int num4 = Math.Max(A_1, A_0);
							int num5 = num3;
							num2 = 5;
							continue;
						}
						case 7:
							return;
						case 8:
							num2 = 6;
							continue;
						case 9:
						{
							int num4;
							int num5;
							if (num5 > num4)
							{
								num2 = 7;
								continue;
							}
							XlsChart xlsChart = base[num5] as XlsChart;
							xlsChart.Index = num5;
							num5++;
							num2 = 12;
							continue;
						}
						case 10:
							return;
						case 11:
							if (A_0 >= 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_0194;
						case 12:
							goto IL_0175;
						case 13:
							if (A_1 >= 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_0161;
						}
						if (A_0 == A_1)
						{
							num2 = 10;
							continue;
						}
						count = base.InnerList.Count;
						num2 = 11;
						continue;
						IL_0175:
						num2 = 9;
					}
					IL_010A:
					IL_0161:
					throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷琹夻䤽\u093fⱁ⁃⍅ぇ", num));
					IL_0194:
					throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷甹倻娽\u093fⱁ⁃⍅ぇ", num));
					IL_01C4:
					goto IL_0194;
				}
				}
				break;
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0001492C File Offset: 0x0001392C
		public void AddInternal(IChart chartToAdd)
		{
			int num = 4;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 1:
					if (chartToAdd.Name != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00C3;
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
						if (chartToAdd.Name.Length == 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_00EF;
					}
					break;
				case 3:
					goto IL_0040;
				case 4:
					goto IL_00ED;
				case 6:
					goto IL_00C3;
				}
				if (chartToAdd == null)
				{
					num2 = 3;
					continue;
				}
				IL_008F:
				num2 = 1;
				continue;
				IL_00C3:
				chartToAdd.Name = CollectionExtended<IChart>.GenerateDefaultName(base.List, RecordTableEnumerator.b("礹吻弽㈿㙁", num));
				num2 = 4;
			}
			IL_0040:
			throw new ArgumentNullException(RecordTableEnumerator.b("夹吻弽㈿㙁၃⥅\u0947⹉⡋", num));
			IL_00ED:
			IL_00EF:
			this.ᜁ.Add(chartToAdd.Name, chartToAdd);
			XlsChart xlsChart = chartToAdd as XlsChart;
			xlsChart.Index = base.Count;
			xlsChart.NameChanged += this.ᜀ;
			base.Add(chartToAdd);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00014A68 File Offset: 0x00013A68
		private new void ᜀ(object A_0, TabSheetMovedEventArgs A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					ITabSheets tabSheets = (ITabSheets)A_0;
					int newIndex = A_1.NewIndex;
					XlsChart xlsChart = tabSheets[newIndex] as XlsChart;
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
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								int oldIndex = A_1.OldIndex;
								this.ᜀ(xlsChart, oldIndex);
								num = 1;
								continue;
							}
							case 1:
								return;
							case 2:
								if (xlsChart != null)
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						break;
					}
					}
				}
				return;
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00014B18 File Offset: 0x00013B18
		internal new void ᜀ(IChart A_0)
		{
			int num = 1;
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003A;
			}
			if (false)
			{
			}
			if (A_0 != null)
			{
				XlsChart xlsChart = (A_0 as XlsChart).Clone(null, this, null);
				xlsChart.\u1739();
				xlsChart.Name = CollectionExtended<object>.GenerateDefaultName(this.ᜂ.Objects, A_0.Name);
				xlsChart.ᜠ = null;
				this.ᜂ.InnerCharts.Add(xlsChart);
				return;
			}
			IL_003A:
			throw new ArgumentNullException(RecordTableEnumerator.b("吶儸娺似䬾ᕀⱂل⡆㥈㉊", num));
		}

		// Token: 0x04000063 RID: 99
		internal new const string ᜀ = "Chart";

		// Token: 0x04000064 RID: 100
		private string[] \u2460\u0092\u009E\u008B;

		// Token: 0x04000065 RID: 101
		private new Dictionary<string, IChart> ᜁ = new Dictionary<string, IChart>(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x04000066 RID: 102
		private long[] \u25D8\u0095\u0090\u00A6;

		// Token: 0x04000067 RID: 103
		private byte \u2460\u00A7\u008D\u009F;

		// Token: 0x04000068 RID: 104
		private long \u2460\u00A6\u008E\u00A5;

		// Token: 0x04000069 RID: 105
		private float \u2460\u009C\u00A4\u0082;

		// Token: 0x0400006A RID: 106
		private new XlsWorkbook ᜂ;
	}
}
