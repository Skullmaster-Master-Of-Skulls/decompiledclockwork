using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Security.AntiXss.CodeCharts
{
	// Token: 0x0200061D RID: 1565
	internal static class CodeChartHelper
	{
		// Token: 0x06004E1F RID: 19999 RVA: 0x00110BEC File Offset: 0x0010EDEC
		internal static IEnumerable<int> GetRange(int min, int max, Func<int, bool> exclusionFilter)
		{
			IEnumerable<int> enumerable = Enumerable.Range(min, max - min + 1);
			if (exclusionFilter != null)
			{
				enumerable = enumerable.Where<int>((int i) => !exclusionFilter(i));
			}
			return enumerable;
		}

		// Token: 0x06004E20 RID: 20000 RVA: 0x00110C2E File Offset: 0x0010EE2E
		internal static IEnumerable<int> GetRange(int min, int max)
		{
			return CodeChartHelper.GetRange(min, max, null);
		}
	}
}
