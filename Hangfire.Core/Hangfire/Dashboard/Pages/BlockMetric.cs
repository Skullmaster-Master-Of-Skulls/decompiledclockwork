using System;
using System.CodeDom.Compiler;
using Hangfire.Dashboard.Resources;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000D3 RID: 211
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class BlockMetric : RazorPage
	{
		// Token: 0x0600057C RID: 1404 RVA: 0x0000F77C File Offset: 0x0000D97C
		public BlockMetric(DashboardMetric dashboardMetric)
		{
			this.DashboardMetric = dashboardMetric;
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0000F78C File Offset: 0x0000D98C
		public DashboardMetric DashboardMetric { get; }

		// Token: 0x0600057E RID: 1406 RVA: 0x0000F794 File Offset: 0x0000D994
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			Metric metric = this.DashboardMetric.Func(this);
			string text = ((metric == null) ? "metric-null" : metric.Style.ToClassName());
			string text2 = ((metric != null && metric.Highlighted) ? "highlighted" : null);
			base.WriteLiteral("<div class=\"metric ");
			this.Write(text);
			base.WriteLiteral(" ");
			this.Write(text2);
			base.WriteLiteral("\">\r\n    <div class=\"metric-body\" data-metric=\"");
			this.Write(this.DashboardMetric.Name);
			base.WriteLiteral("\">\r\n        ");
			this.Write((metric != null) ? metric.Value : null);
			base.WriteLiteral("\r\n    </div>\r\n    <div class=\"metric-description\">\r\n        ");
			this.Write(Strings.ResourceManager.GetString(this.DashboardMetric.Title) ?? this.DashboardMetric.Title);
			base.WriteLiteral("\r\n    </div>\r\n</div>");
		}
	}
}
