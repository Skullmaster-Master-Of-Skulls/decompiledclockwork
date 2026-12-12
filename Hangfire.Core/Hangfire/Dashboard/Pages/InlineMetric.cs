using System;
using System.CodeDom.Compiler;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000D5 RID: 213
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class InlineMetric : RazorPage
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0000FBA8 File Offset: 0x0000DDA8
		public InlineMetric(DashboardMetric dashboardMetric)
		{
			this.DashboardMetric = dashboardMetric;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0000FBB8 File Offset: 0x0000DDB8
		public DashboardMetric DashboardMetric { get; }

		// Token: 0x06000584 RID: 1412 RVA: 0x0000FBC0 File Offset: 0x0000DDC0
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			Metric metric = this.DashboardMetric.Func(this);
			string text = ((metric == null) ? "metric-null" : metric.Style.ToClassName());
			string text2 = ((metric != null && metric.Highlighted) ? "highlighted" : null);
			base.WriteLiteral("<span data-metric=\"");
			this.Write(this.DashboardMetric.Name);
			base.WriteLiteral("\" class=\"metric ");
			this.Write(text);
			base.WriteLiteral(" ");
			this.Write(text2);
			base.WriteLiteral("\">");
			this.Write((metric != null) ? metric.Value : null);
			base.WriteLiteral("</span>");
		}
	}
}
