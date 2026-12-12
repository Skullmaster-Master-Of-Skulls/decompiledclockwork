using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Hangfire.Annotations;
using Microsoft.Owin;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B4 RID: 180
	internal class DashboardMiddleware : OwinMiddleware
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x0000BCEC File Offset: 0x00009EEC
		public DashboardMiddleware(OwinMiddleware next, string appPath, int statsPollingInterval, [NotNull] JobStorage storage, [NotNull] RouteCollection routes, [NotNull] IEnumerable<IAuthorizationFilter> authorizationFilters)
			: base(next)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (routes == null)
			{
				throw new ArgumentNullException("routes");
			}
			if (authorizationFilters == null)
			{
				throw new ArgumentNullException("authorizationFilters");
			}
			this._appPath = appPath;
			this._statsPollingInterval = statsPollingInterval;
			this._storage = storage;
			this._routes = routes;
			this._authorizationFilters = authorizationFilters;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0000BD60 File Offset: 0x00009F60
		public override Task Invoke(IOwinContext owinContext)
		{
			Tuple<IDashboardDispatcher, Match> tuple = this._routes.FindDispatcher(owinContext.Request.Path.Value);
			if (tuple == null)
			{
				return base.Next.Invoke(owinContext);
			}
			using (IEnumerator<IAuthorizationFilter> enumerator = this._authorizationFilters.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Authorize(owinContext.Environment))
					{
						owinContext.Response.StatusCode = 401;
						return owinContext.Response.WriteAsync("401 Unauthorized");
					}
				}
			}
			OwinDashboardContext owinDashboardContext = new OwinDashboardContext(this._storage, new DashboardOptions
			{
				AppPath = this._appPath,
				StatsPollingInterval = this._statsPollingInterval,
				AuthorizationFilters = this._authorizationFilters
			}, owinContext.Environment);
			return tuple.Item1.Dispatch(owinDashboardContext);
		}

		// Token: 0x0400018F RID: 399
		private readonly string _appPath;

		// Token: 0x04000190 RID: 400
		private readonly int _statsPollingInterval;

		// Token: 0x04000191 RID: 401
		private readonly JobStorage _storage;

		// Token: 0x04000192 RID: 402
		private readonly RouteCollection _routes;

		// Token: 0x04000193 RID: 403
		private readonly IEnumerable<IAuthorizationFilter> _authorizationFilters;
	}
}
