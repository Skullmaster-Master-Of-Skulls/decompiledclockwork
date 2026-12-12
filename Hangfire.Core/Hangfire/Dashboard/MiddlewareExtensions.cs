using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Hangfire.Annotations;
using Microsoft.Owin;
using Microsoft.Owin.Security;

namespace Hangfire.Dashboard
{
	// Token: 0x020000CF RID: 207
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class MiddlewareExtensions
	{
		// Token: 0x06000572 RID: 1394 RVA: 0x0000EE80 File Offset: 0x0000D080
		public static Action<Func<IDictionary<string, object>, Func<Func<IDictionary<string, object>, Task>, Func<IDictionary<string, object>, Task>>>> UseHangfireDashboard([NotNull] this Action<Func<IDictionary<string, object>, Func<Func<IDictionary<string, object>, Task>, Func<IDictionary<string, object>, Task>>>> builder, [NotNull] DashboardOptions options, [NotNull] JobStorage storage, [NotNull] RouteCollection routes)
		{
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (routes == null)
			{
				throw new ArgumentNullException("routes");
			}
			builder((IDictionary<string, object> _) => MiddlewareExtensions.UseHangfireDashboard(options, storage, routes));
			return builder;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0000EF14 File Offset: 0x0000D114
		public static Func<Func<IDictionary<string, object>, Task>, Func<IDictionary<string, object>, Task>> UseHangfireDashboard([NotNull] DashboardOptions options, [NotNull] JobStorage storage, [NotNull] RouteCollection routes)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (routes == null)
			{
				throw new ArgumentNullException("routes");
			}
			return (Func<IDictionary<string, object>, Task> next) => delegate(IDictionary<string, object> env)
			{
				OwinContext owinContext = new OwinContext(env);
				OwinDashboardContext context = new OwinDashboardContext(storage, options, env);
				if (options.AuthorizationFilters != null)
				{
					if (options.AuthorizationFilters.Any<IAuthorizationFilter>((IAuthorizationFilter filter) => !filter.Authorize(owinContext.Environment)))
					{
						return MiddlewareExtensions.Unauthorized(owinContext);
					}
				}
				else if (options.Authorization.Any<IDashboardAuthorizationFilter>((IDashboardAuthorizationFilter filter) => !filter.Authorize(context)))
				{
					return MiddlewareExtensions.Unauthorized(owinContext);
				}
				Tuple<IDashboardDispatcher, Match> tuple = routes.FindDispatcher(owinContext.Request.Path.Value);
				if (tuple == null)
				{
					return next(env);
				}
				context.UriMatch = tuple.Item2;
				return tuple.Item1.Dispatch(context);
			};
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0000EF8C File Offset: 0x0000D18C
		private static Task Unauthorized(IOwinContext owinContext)
		{
			IAuthenticationManager authentication = owinContext.Authentication;
			bool? flag;
			if (authentication == null)
			{
				flag = null;
			}
			else
			{
				ClaimsPrincipal user = authentication.User;
				if (user == null)
				{
					flag = null;
				}
				else
				{
					IIdentity identity = user.Identity;
					flag = ((identity != null) ? new bool?(identity.IsAuthenticated) : null);
				}
			}
			bool? flag2 = flag;
			owinContext.Response.StatusCode = ((flag2 == true) ? 403 : 401);
			return Task.FromResult<int>(0);
		}
	}
}
