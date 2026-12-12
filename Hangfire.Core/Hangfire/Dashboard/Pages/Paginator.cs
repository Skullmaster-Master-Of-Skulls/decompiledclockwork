using System;
using System.CodeDom.Compiler;
using Hangfire.Dashboard.Resources;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000E5 RID: 229
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class Paginator : RazorPage
	{
		// Token: 0x060005A8 RID: 1448 RVA: 0x000143AC File Offset: 0x000125AC
		public Paginator(Pager pager)
		{
			this._pager = pager;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x000143BC File Offset: 0x000125BC
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.WriteLiteral("\r\n");
			base.WriteLiteral("<div class=\"btn-toolbar\">\r\n");
			if (this._pager.TotalPageCount > 1)
			{
				base.WriteLiteral("        <div class=\"btn-group paginator\">\r\n");
				foreach (Pager.Item item in this._pager.PagerItems)
				{
					switch (item.Type)
					{
					case Pager.ItemType.Page:
						base.WriteLiteral("                        <a href=\"");
						this.Write(this._pager.PageUrl(item.PageIndex));
						base.WriteLiteral("\" class=\"btn btn-default ");
						this.Write((this._pager.CurrentPage == item.PageIndex) ? "active" : null);
						base.WriteLiteral("\">\r\n                            ");
						this.Write(item.PageIndex);
						base.WriteLiteral("  \r\n                        </a>\r\n");
						break;
					case Pager.ItemType.PrevPage:
						base.WriteLiteral("                        <a href=\"");
						this.Write(this._pager.PageUrl(item.PageIndex));
						base.WriteLiteral("\" class=\"btn btn-default ");
						this.Write(item.Disabled ? "disabled" : null);
						base.WriteLiteral("\">\r\n                            ");
						this.Write(Strings.Paginator_Prev);
						base.WriteLiteral("\r\n                        </a>\r\n");
						break;
					case Pager.ItemType.NextPage:
						base.WriteLiteral("                        <a href=\"");
						this.Write(this._pager.PageUrl(item.PageIndex));
						base.WriteLiteral("\" class=\"btn btn-default ");
						this.Write(item.Disabled ? "disabled" : null);
						base.WriteLiteral("\">\r\n                            ");
						this.Write(Strings.Paginator_Next);
						base.WriteLiteral("\r\n                        </a>\r\n");
						break;
					case Pager.ItemType.MorePage:
						base.WriteLiteral("                        <a href=\"#\" class=\"btn btn-default disabled\">\r\n                            …\r\n                        </a>\r\n");
						break;
					}
				}
				base.WriteLiteral("        </div>\r\n");
				base.WriteLiteral("        <div class=\"btn-toolbar-spacer\"></div>\r\n");
			}
			base.WriteLiteral("\r\n    <div class=\"btn-toolbar-label\">\r\n        ");
			this.Write(Strings.Paginator_TotalItems);
			base.WriteLiteral(": ");
			this.Write(this._pager.TotalRecordCount);
			base.WriteLiteral("\r\n    </div>\r\n</div>\r\n");
		}

		// Token: 0x040001F5 RID: 501
		private readonly Pager _pager;
	}
}
