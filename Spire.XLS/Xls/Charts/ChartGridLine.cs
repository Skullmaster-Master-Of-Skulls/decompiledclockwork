using System;
using System.Collections.Generic;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Charts;

namespace Spire.Xls.Charts
{
	// Token: 0x02000194 RID: 404
	public class ChartGridLine : XlsChartGridLine
	{
		// Token: 0x0600141B RID: 5147 RVA: 0x000C1B28 File Offset: 0x000C0B28
		internal ChartGridLine(spr\u2158 A_0, object A_1, AxisLineIdentifierType A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x000C1B40 File Offset: 0x000C0B40
		internal ChartGridLine(spr\u2158 A_0, object A_1, IList<BiffRecordRaw> A_2, ref int A_3)
			: base(A_0, A_1, A_2, ref A_3)
		{
		}

		/// <summary>
		/// Gets line border. Read only.
		/// </summary>
		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x000C1B58 File Offset: 0x000C0B58
		public new ChartBorder Border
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
				return base.Border;
			}
		}
	}
}
