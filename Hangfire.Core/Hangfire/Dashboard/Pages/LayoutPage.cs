using System;
using System.CodeDom.Compiler;
using System.Globalization;
using System.Reflection;
using Hangfire.Dashboard.Resources;

namespace Hangfire.Dashboard.Pages
{
	// Token: 0x020000DE RID: 222
	[GeneratedCode("RazorGenerator", "2.0.0.0")]
	public class LayoutPage : RazorPage
	{
		// Token: 0x06000599 RID: 1433 RVA: 0x0001238C File Offset: 0x0001058C
		public LayoutPage(string title)
		{
			this.Title = title;
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0001239C File Offset: 0x0001059C
		public string Title { get; }

		// Token: 0x0600059B RID: 1435 RVA: 0x000123A4 File Offset: 0x000105A4
		public override void Execute()
		{
			base.WriteLiteral("\r\n");
			base.WriteLiteral("<!DOCTYPE html>\r\n<html lang=\"");
			this.Write(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
			base.WriteLiteral("\">\r\n<head>\r\n    <title>");
			this.Write(this.Title);
			base.WriteLiteral(" - Hangfire</title>\r\n    <meta http-equiv=\"X-UA-Compatible\" content=\"IE=edge\">\r\n    <meta charset=\"utf-8\">\r\n    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">\r\n");
			Version version = base.GetType().GetTypeInfo().Assembly.GetName().Version;
			base.WriteLiteral("    <link rel=\"stylesheet\" href=\"");
			this.Write(base.Url.To(string.Format("/css{0}{1}{2}", version.Major, version.Minor, version.Build)));
			base.WriteLiteral("\">\n</head>\n    <body>\n        <!-- Wrap all page content here -->\n        <div id=\"wrap\">\n\n            <!-- Fixed navbar -->\n            <div class=\"navbar navbar-default navbar-fixed-top\">\n                <div class=\"container\">\n                    <div class=\"navbar-header\">\n                        <button type=\"button\" class=\"navbar-toggle\" data-toggle=\"collapse\" data-target=\".navbar-collapse\">\n                            <span class=\"icon-bar\"></span>\n                            <span class=\"icon-bar\"></span>\n                            <span class=\"icon-bar\"></span>\n                        </button>\n                        <a class=\"navbar-brand\" href=\"");
			this.Write(base.Url.Home());
			base.WriteLiteral("\">Hangfire Dashboard</a>\r\n                    </div>\r\n                    <div class=\"collapse navbar-collapse\">\r\n                        ");
			this.Write(base.Html.RenderPartial(new Navigation()));
			base.WriteLiteral("\r\n");
			if (base.AppPath != null)
			{
				base.WriteLiteral("                            <ul class=\"nav navbar-nav navbar-right\">\r\n                                <li>\r\n                                    <a href=\"");
				this.Write(base.AppPath);
				base.WriteLiteral("\">\r\n                                        <span class=\"glyphicon glyphicon-log-out\"></span>\r\n                                        ");
				this.Write(Strings.LayoutPage_Back);
				base.WriteLiteral("\r\n                                    </a>\r\n                                </li>\r\n                            </ul>\r\n");
			}
			base.WriteLiteral("                    </div>\r\n                    <!--/.nav-collapse -->\r\n                </div>\r\n            </div>\r\n\r\n            <!-- Begin page content -->\r\n            <div class=\"container\" style=\"margin-bottom: 20px;\">\r\n                ");
			this.Write(this.RenderBody());
			base.WriteLiteral("\n            </div>\n        </div>\n\n        <div id=\"footer\">\n            <div class=\"container\">\n                <ul class=\"list-inline credit\">\n                    <li>\n                        <a href=\"https://www.hangfire.io/\" target=\"_blank\" rel=\"noopener noreferrer\">Hangfire ");
			this.Write(string.Format("{0}.{1}.{2}", version.Major, version.Minor, version.Build));
			base.WriteLiteral("\r\n                        </a>\r\n                    </li>\r\n");
			if (base.DashboardOptions.DisplayStorageConnectionString)
			{
				base.WriteLiteral("                    <li>");
				this.Write(base.Storage);
				base.WriteLiteral("</li>\r\n");
			}
			base.WriteLiteral("                    <li>");
			this.Write(Strings.LayoutPage_Footer_Time);
			base.WriteLiteral(" ");
			this.Write(base.Html.LocalTime(DateTime.UtcNow));
			base.WriteLiteral("</li>\r\n                    <li>");
			this.Write(string.Format(Strings.LayoutPage_Footer_Generatedms, base.GenerationTime.Elapsed.TotalMilliseconds.ToString("N")));
			base.WriteLiteral("</li>\r\n                </ul>\r\n            </div>\r\n        </div>\r\n        \r\n        <div id=\"hangfireConfig\"\r\n             data-pollinterval=\"");
			this.Write(base.DashboardOptions.StatsPollingInterval);
			base.WriteLiteral("\"\r\n             data-pollurl=\"");
			this.Write(base.Url.To("/stats"));
			base.WriteLiteral("\">\r\n        </div>\r\n\r\n        <script src=\"");
			this.Write(base.Url.To(string.Format("/js{0}{1}{2}", version.Major, version.Minor, version.Build)));
			base.WriteLiteral("\"></script>\r\n    </body>\r\n</html>\r\n");
		}
	}
}
