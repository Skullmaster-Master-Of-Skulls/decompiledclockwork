using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B8 RID: 184
	[Obsolete("Use the `DashboardContext` class instead. Will be removed in 2.0.0.")]
	public class RequestDispatcherContext
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x0000C088 File Offset: 0x0000A288
		public RequestDispatcherContext(string appPath, int statsPollingInterval, [NotNull] JobStorage jobStorage, [NotNull] IDictionary<string, object> owinEnvironment, [NotNull] Match uriMatch)
		{
			if (jobStorage == null)
			{
				throw new ArgumentNullException("jobStorage");
			}
			if (owinEnvironment == null)
			{
				throw new ArgumentNullException("owinEnvironment");
			}
			if (uriMatch == null)
			{
				throw new ArgumentNullException("uriMatch");
			}
			this.AppPath = appPath;
			this.StatsPollingInterval = statsPollingInterval;
			this.JobStorage = jobStorage;
			this.OwinEnvironment = owinEnvironment;
			this.UriMatch = uriMatch;
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0000C0FC File Offset: 0x0000A2FC
		public string AppPath { get; }

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0000C104 File Offset: 0x0000A304
		public int StatsPollingInterval { get; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0000C10C File Offset: 0x0000A30C
		public JobStorage JobStorage { get; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0000C114 File Offset: 0x0000A314
		public IDictionary<string, object> OwinEnvironment { get; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0000C11C File Offset: 0x0000A31C
		public Match UriMatch { get; }

		// Token: 0x060004D2 RID: 1234 RVA: 0x0000C124 File Offset: 0x0000A324
		public static RequestDispatcherContext FromDashboardContext([NotNull] DashboardContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			OwinDashboardContext owinDashboardContext = context as OwinDashboardContext;
			if (owinDashboardContext == null)
			{
				throw new NotSupportedException(string.Format("context must be of type '{0}'", "OwinDashboardContext"));
			}
			return new RequestDispatcherContext(owinDashboardContext.Options.AppPath, owinDashboardContext.Options.StatsPollingInterval, owinDashboardContext.Storage, owinDashboardContext.Environment, owinDashboardContext.UriMatch);
		}
	}
}
