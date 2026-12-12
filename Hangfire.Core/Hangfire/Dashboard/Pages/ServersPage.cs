using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Dashboard.Resources;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000E3 RID: 227
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	internal class ServersPage : RazorPage
	{
		// Token: 0x060005A4 RID: 1444 RVA: 0x00013CAC File Offset: 0x00011EAC
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.Layout = new LayoutPage(Strings.ServersPage_Title);
			IList<ServerDto> list = base.Storage.GetMonitoringApi().Servers();
			base.WriteLiteral("\r\n<div class=\"row\">\r\n    <div class=\"col-md-12\">\r\n        <h1 class=\"page-header\">");
			this.Write(Strings.ServersPage_Title);
			base.WriteLiteral("</h1>\r\n\r\n");
			if (list.Count == 0)
			{
				base.WriteLiteral("            <div class=\"alert alert-warning\">\r\n                ");
				this.Write(Strings.ServersPage_NoServers);
				base.WriteLiteral("\r\n            </div>\r\n");
			}
			else
			{
				base.WriteLiteral("            <div class=\"table-responsive\">\r\n                <table class=\"table\">\r\n                    <thead>\r\n                        <tr>\r\n                            <th>");
				this.Write(Strings.ServersPage_Table_Name);
				base.WriteLiteral("</th>\r\n                            <th>");
				this.Write(Strings.ServersPage_Table_Workers);
				base.WriteLiteral("</th>\r\n                            <th>");
				this.Write(Strings.ServersPage_Table_Queues);
				base.WriteLiteral("</th>\r\n                            <th>");
				this.Write(Strings.ServersPage_Table_Started);
				base.WriteLiteral("</th>\r\n                            <th>");
				this.Write(Strings.ServersPage_Table_Heartbeat);
				base.WriteLiteral("</th>\r\n                        </tr>\r\n                    </thead>\r\n                    <tbody>\r\n");
				foreach (ServerDto serverDto in list)
				{
					base.WriteLiteral("                            <tr>\r\n                                <td>");
					this.Write(base.Html.ServerId(serverDto.Name));
					base.WriteLiteral("</td>\r\n                                <td>");
					this.Write(serverDto.WorkersCount);
					base.WriteLiteral("</td>\r\n                                <td>");
					this.Write(base.Html.Raw(string.Join<NonEscapedString>(", ", serverDto.Queues.Select<string, NonEscapedString>(new Func<string, NonEscapedString>(base.Html.QueueLabel)))));
					base.WriteLiteral("</td>\r\n                                <td>");
					this.Write(base.Html.RelativeTime(serverDto.StartedAt));
					base.WriteLiteral("</td>\r\n                                <td>\r\n");
					if (serverDto.Heartbeat != null)
					{
						this.Write(base.Html.RelativeTime(serverDto.Heartbeat.Value));
					}
					base.WriteLiteral("                                </td>\r\n                            </tr>\r\n");
				}
				base.WriteLiteral("                    </tbody>\r\n                </table>\r\n            </div>\r\n");
			}
			base.WriteLiteral("    </div>\r\n</div>");
		}
	}
}
