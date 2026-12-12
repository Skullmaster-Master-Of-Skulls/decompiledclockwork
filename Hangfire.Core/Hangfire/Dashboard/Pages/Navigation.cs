using System;
using System.CodeDom.Compiler;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000D8 RID: 216
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class Navigation : RazorPage
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x00010348 File Offset: 0x0000E548
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			if (NavigationMenu.Items.Count > 0)
			{
				base.WriteLiteral("    <ul class=\"nav navbar-nav\">\r\n");
				foreach (Func<RazorPage, MenuItem> func in NavigationMenu.Items)
				{
					MenuItem menuItem = func(this);
					if (menuItem != null)
					{
						base.WriteLiteral("            <li class=\"");
						this.Write(menuItem.Active ? "active" : null);
						base.WriteLiteral("\">\r\n                <a href=\"");
						this.Write(menuItem.Url);
						base.WriteLiteral("\">\r\n                    ");
						this.Write(menuItem.Text);
						base.WriteLiteral("\r\n\r\n");
						foreach (DashboardMetric dashboardMetric in menuItem.GetAllMetrics())
						{
							this.Write(base.Html.InlineMetric(dashboardMetric));
						}
						base.WriteLiteral("                </a>\r\n            </li>\r\n");
					}
				}
				base.WriteLiteral("    </ul>\r\n");
			}
		}
	}
}
