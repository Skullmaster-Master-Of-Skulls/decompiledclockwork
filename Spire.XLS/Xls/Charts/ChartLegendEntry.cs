using System;
using System.Collections.Generic;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Charts;

namespace Spire.Xls.Charts
{
	// Token: 0x0200017E RID: 382
	public class ChartLegendEntry : XlsChartLegendEntry
	{
		// Token: 0x06001225 RID: 4645 RVA: 0x000B0A68 File Offset: 0x000AFA68
		internal ChartLegendEntry(spr\u2158 A_0, object A_1, int A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x000B0A80 File Offset: 0x000AFA80
		internal ChartLegendEntry(spr\u2158 A_0, object A_1, int A_2, IList<BiffRecordRaw> A_3, ref int A_4)
			: base(A_0, A_1, A_2, A_3, ref A_4)
		{
		}

		/// <summary>
		/// Returns text area. Read-only.
		/// </summary>
		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x000B0A9C File Offset: 0x000AFA9C
		public new ChartTextArea TextArea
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
				return (ChartTextArea)base.TextArea;
			}
		}
	}
}
