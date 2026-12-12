using System;
using System.Collections.Generic;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000A9 RID: 169
	public static class OwinDashboardContextExtensions
	{
		// Token: 0x06000498 RID: 1176 RVA: 0x0000B52C File Offset: 0x0000972C
		public static IDictionary<string, object> GetOwinEnvironment([NotNull] this DashboardContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			OwinDashboardContext owinDashboardContext = context as OwinDashboardContext;
			if (owinDashboardContext == null)
			{
				throw new ArgumentException(string.Format("Context argument should be of type `{0}`!", "OwinDashboardContext"), "context");
			}
			return owinDashboardContext.Environment;
		}
	}
}
