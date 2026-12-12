using System;
using System.Collections.Generic;
using System.Linq;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B6 RID: 182
	public class MenuItem
	{
		// Token: 0x060004C1 RID: 1217 RVA: 0x0000BF38 File Offset: 0x0000A138
		public MenuItem(string text, string url)
		{
			this.Text = text;
			this.Url = url;
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0000BF50 File Offset: 0x0000A150
		public string Text { get; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0000BF58 File Offset: 0x0000A158
		public string Url { get; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0000BF60 File Offset: 0x0000A160
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x0000BF68 File Offset: 0x0000A168
		public bool Active { get; set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0000BF74 File Offset: 0x0000A174
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x0000BF7C File Offset: 0x0000A17C
		public DashboardMetric Metric { get; set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0000BF88 File Offset: 0x0000A188
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0000BF90 File Offset: 0x0000A190
		public DashboardMetric[] Metrics { get; set; }

		// Token: 0x060004CA RID: 1226 RVA: 0x0000BF9C File Offset: 0x0000A19C
		public IEnumerable<DashboardMetric> GetAllMetrics()
		{
			List<DashboardMetric> list = new List<DashboardMetric> { this.Metric };
			if (this.Metrics != null)
			{
				list.AddRange(this.Metrics);
			}
			return list.Where<DashboardMetric>((DashboardMetric x) => x != null).ToList<DashboardMetric>();
		}
	}
}
