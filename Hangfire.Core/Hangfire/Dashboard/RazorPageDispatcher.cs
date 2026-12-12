using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Hangfire.Dashboard
{
	// Token: 0x020000CA RID: 202
	internal class RazorPageDispatcher : IDashboardDispatcher
	{
		// Token: 0x0600055D RID: 1373 RVA: 0x0000EC60 File Offset: 0x0000CE60
		public RazorPageDispatcher(Func<Match, RazorPage> pageFunc)
		{
			this._pageFunc = pageFunc;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0000EC70 File Offset: 0x0000CE70
		public Task Dispatch(DashboardContext context)
		{
			context.Response.ContentType = "text/html";
			RazorPage razorPage = this._pageFunc(context.UriMatch);
			razorPage.Assign(context);
			return context.Response.WriteAsync(razorPage.ToString());
		}

		// Token: 0x040001DD RID: 477
		private readonly Func<Match, RazorPage> _pageFunc;
	}
}
