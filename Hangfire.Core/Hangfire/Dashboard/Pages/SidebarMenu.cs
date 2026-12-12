using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000D7 RID: 215
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class SidebarMenu : RazorPage
	{
		// Token: 0x06000587 RID: 1415 RVA: 0x000101DC File Offset: 0x0000E3DC
		public SidebarMenu([NotNull] IEnumerable<Func<RazorPage, MenuItem>> items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			this.Items = items;
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x000101FC File Offset: 0x0000E3FC
		public IEnumerable<Func<RazorPage, MenuItem>> Items { get; }

		// Token: 0x06000589 RID: 1417 RVA: 0x00010204 File Offset: 0x0000E404
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			if (this.Items.Any<Func<RazorPage, MenuItem>>())
			{
				base.WriteLiteral("    <div id=\"stats\" class=\"list-group\">\r\n");
				foreach (Func<RazorPage, MenuItem> func in this.Items)
				{
					MenuItem menuItem = func(this);
					base.WriteLiteral("            <a href=\"");
					this.Write(menuItem.Url);
					base.WriteLiteral("\" class=\"list-group-item ");
					this.Write(menuItem.Active ? "active" : null);
					base.WriteLiteral("\">\r\n                ");
					this.Write(menuItem.Text);
					base.WriteLiteral("\r\n                <span class=\"pull-right\">\r\n");
					foreach (DashboardMetric dashboardMetric in menuItem.GetAllMetrics())
					{
						this.Write(base.Html.InlineMetric(dashboardMetric));
					}
					base.WriteLiteral("                </span>\r\n            </a>\r\n");
				}
				base.WriteLiteral("    </div>\r\n");
			}
		}
	}
}
