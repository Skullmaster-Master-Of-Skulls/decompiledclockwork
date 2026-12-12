using System;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B2 RID: 178
	public class DashboardMetric
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x0000B9A4 File Offset: 0x00009BA4
		public DashboardMetric(string name, Func<RazorPage, Metric> func)
			: this(name, name, func)
		{
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0000B9B0 File Offset: 0x00009BB0
		public DashboardMetric(string name, string title, Func<RazorPage, Metric> func)
		{
			this.Name = name;
			this.Title = title;
			this.Func = func;
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0000B9D0 File Offset: 0x00009BD0
		public string Name { get; }

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0000B9D8 File Offset: 0x00009BD8
		public Func<RazorPage, Metric> Func { get; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000B9E0 File Offset: 0x00009BE0
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x0000B9E8 File Offset: 0x00009BE8
		public string Title { get; set; }
	}
}
