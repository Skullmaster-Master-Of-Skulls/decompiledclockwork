using System;
using Hangfire.Dashboard;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x0200003C RID: 60
	internal static class UrlHelperExtensions
	{
		// Token: 0x06000166 RID: 358 RVA: 0x0000A5DC File Offset: 0x000087DC
		public static string BatchDetails(this UrlHelper url, string batchId)
		{
			return url.To("/batches/" + batchId);
		}
	}
}
