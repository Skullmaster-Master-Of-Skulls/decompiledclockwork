using System;
using System.Collections.Generic;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000A8 RID: 168
	public sealed class OwinDashboardContext : DashboardContext
	{
		// Token: 0x06000496 RID: 1174 RVA: 0x0000B4E8 File Offset: 0x000096E8
		public OwinDashboardContext([NotNull] JobStorage storage, [NotNull] DashboardOptions options, [NotNull] IDictionary<string, object> environment)
			: base(storage, options)
		{
			if (environment == null)
			{
				throw new ArgumentNullException("environment");
			}
			this.Environment = environment;
			base.Request = new OwinDashboardRequest(environment);
			base.Response = new OwinDashboardResponse(environment);
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0000B524 File Offset: 0x00009724
		public IDictionary<string, object> Environment { get; }
	}
}
