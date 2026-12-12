using System;
using System.CodeDom.Compiler;
using Hangfire.Dashboard.Resources;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000E6 RID: 230
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class PerPageSelector : RazorPage
	{
		// Token: 0x060005AA RID: 1450 RVA: 0x00014640 File Offset: 0x00012840
		public PerPageSelector(Pager pager)
		{
			this._pager = pager;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00014650 File Offset: 0x00012850
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.WriteLiteral("\r\n    <div class=\"btn-group pull-right paginator\">\r\n");
			foreach (int num in new int[] { 10, 20, 50, 100, 500 })
			{
				base.WriteLiteral("            <a class=\"btn btn-sm btn-default ");
				this.Write((num == this._pager.RecordsPerPage) ? "active" : null);
				base.WriteLiteral("\" \r\n                   href=\"");
				this.Write(this._pager.RecordsPerPageUrl(num));
				base.WriteLiteral("\">");
				this.Write(num);
				base.WriteLiteral("</a>    \r\n");
			}
			base.WriteLiteral("    </div>\r\n    <div class=\"btn-toolbar-spacer pull-right\"></div>\r\n    <div class=\"btn-toolbar-label btn-toolbar-label-sm pull-right\">\r\n        ");
			this.Write(Strings.PerPageSelector_ItemsPerPage);
			base.WriteLiteral(":\r\n    </div>\r\n");
		}

		// Token: 0x040001F6 RID: 502
		private readonly Pager _pager;
	}
}
