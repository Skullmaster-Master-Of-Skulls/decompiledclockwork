using System;
using System.Collections.Generic;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B9 RID: 185
	[Obsolete("Please use `IDashboardAuthorizationFilter` instead. Will be removed in 2.0.0.")]
	public interface IAuthorizationFilter
	{
		// Token: 0x060004D3 RID: 1235
		bool Authorize([NotNull] IDictionary<string, object> owinEnvironment);
	}
}
