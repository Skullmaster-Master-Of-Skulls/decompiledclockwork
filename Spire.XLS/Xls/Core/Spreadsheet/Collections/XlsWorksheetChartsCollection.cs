using System;
using Spire.Xls.Core.Spreadsheet.Shapes;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x02000033 RID: 51
	public class XlsWorksheetChartsCollection : CollectionExtended<object>, IChartShapes
	{
		// Token: 0x060003A2 RID: 930 RVA: 0x00020D74 File Offset: 0x0001FD74
		internal XlsWorksheetChartsCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜀ();
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00020D90 File Offset: 0x0001FD90
		protected internal IChart AddChart()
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
			IChart chart = this.ᜀ.Shapes.Add();
			base.InnerList.Add(chart);
			return chart;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00020DEC File Offset: 0x0001FDEC
		protected internal IChartShape InnerAddChart(IChartShape chart)
		{
			int num = 18;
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
				if (chart == null)
				{
					throw new ArgumentNullException(RecordTableEnumerator.b("⭇≉ⵋ㱍\u244f", num));
				}
				break;
			}
			base.InnerList.Add(chart);
			return chart;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00020E58 File Offset: 0x0001FE58
		private new void ᜀ()
		{
			int num = 9;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				this.ᜀ = base.FindParent(typeof(XlsWorksheetBase), true) as XlsWorksheetBase;
				if (this.ᜀ == null)
				{
					if (true)
					{
					}
					throw new ArgumentNullException(RecordTableEnumerator.b("漾\u2040ㅂ⁄⥆㵈歊≌ⵎ㭐㙒㙔⍖祘㡚㱜ㅞའ\u0c62ᅤ䝦୨\u0e6a䵬८Ṱٲ᭴፶坸", num));
				}
				break;
			}
		}

		// Token: 0x1700013D RID: 317
		public IChartShape this[int index]
		{
			get
			{
				int num = 12;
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
							goto IL_0097;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						num2 = 3;
						continue;
					case 2:
						goto IL_0097;
					case 3:
						if (index >= base.InnerList.Count)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						goto IL_0099;
					}
					if (index < 0)
					{
						break;
					}
					num2 = 1;
				}
				IL_0053:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭁⩃≅ⵇ㉉", num));
				IL_0097:
				goto IL_0053;
				IL_0099:
				return base.InnerList[index] as IChartShape;
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00020F90 File Offset: 0x0001FF90
		protected internal IChartShape Add()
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
			IChartShape chartShape = this.ᜀ.Shapes.Add();
			return this.InnerAddChart(chartShape);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00020FE4 File Offset: 0x0001FFE4
		public new void RemoveAt(int index)
		{
			int num = 15;
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (index >= base.Count)
					{
						num2 = 2;
						continue;
					}
					goto IL_0094;
				case 2:
					goto IL_0092;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0092;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (index < 0)
				{
					break;
				}
				num2 = 0;
			}
			IL_005B:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⱄ⥆ⵈ⹊㕌", num));
			IL_0092:
			goto IL_005B;
			IL_0094:
			IChartShape chartShape = base.InnerList[index] as IChartShape;
			base.InnerList.RemoveAt(index);
			chartShape.Remove();
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000210AC File Offset: 0x000200AC
		protected internal IChartShape AddChart(IChartShape chart)
		{
			int num = 11;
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
				if (chart == null)
				{
					throw new ArgumentNullException(RecordTableEnumerator.b("≀⭂⑄㕆㵈", num));
				}
				break;
			}
			this.InnerAddChart(chart);
			this.ᜀ.InnerShapes.AddShape((XlsShape)chart);
			return chart;
		}

		// Token: 0x0400009E RID: 158
		private byte \u25D8\u0096\u0094\u0090;

		// Token: 0x0400009F RID: 159
		private new XlsWorksheetBase ᜀ;
	}
}
