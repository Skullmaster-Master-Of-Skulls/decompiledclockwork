using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000D2 RID: 210
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class Breadcrumbs : RazorPage
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x0000F674 File Offset: 0x0000D874
		public Breadcrumbs(string title, IDictionary<string, string> items)
		{
			this.Title = title;
			this.Items = items;
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0000F68C File Offset: 0x0000D88C
		public string Title { get; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0000F694 File Offset: 0x0000D894
		public IDictionary<string, string> Items { get; }

		// Token: 0x0600057B RID: 1403 RVA: 0x0000F69C File Offset: 0x0000D89C
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.WriteLiteral("\r\n<ol class=\"breadcrumb\">\r\n    <li><a href=\"");
			this.Write(base.Url.Home());
			base.WriteLiteral("\"><span class=\"glyphicon glyphicon-home\"></span></a></li>\r\n");
			foreach (KeyValuePair<string, string> keyValuePair in this.Items)
			{
				base.WriteLiteral("        <li><a href=\"");
				this.Write(keyValuePair.Value);
				base.WriteLiteral("\">");
				this.Write(keyValuePair.Key);
				base.WriteLiteral("</a></li>\r\n");
			}
			base.WriteLiteral("    <li class=\"active\">");
			this.Write(this.Title);
			base.WriteLiteral("</li>\r\n</ol>");
		}
	}
}
