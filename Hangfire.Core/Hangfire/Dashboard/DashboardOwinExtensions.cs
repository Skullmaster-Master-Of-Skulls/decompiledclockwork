using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Microsoft.Owin.Infrastructure;
using Owin;

namespace Hangfire.Dashboard
{
	/// <exclude />
	// Token: 0x020000BB RID: 187
	[Obsolete("Please use `IAppBuilder.UseHangfireDashboard` OWIN extension method instead. Will be removed in version 2.0.0.")]
	public static class DashboardOwinExtensions
	{
		/// <summary>
		/// Maps dashboard to the app builder pipeline at "/hangfire"
		/// with authorization filter that blocks all remote requests
		/// and <see cref="P:Hangfire.JobStorage.Current" /> storage instance.
		/// </summary>
		/// <param name="app">The app builder</param>
		// Token: 0x060004D7 RID: 1239 RVA: 0x0000C2AC File Offset: 0x0000A4AC
		[Obsolete("Please use `IAppBuilder.UseHangfireDashboard` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void MapHangfireDashboard(this IAppBuilder app)
		{
			app.MapHangfireDashboard(DashboardOwinExtensions.DefaultDashboardPath, DashboardOwinExtensions.DefaultAppPath);
		}

		/// <summary>
		/// Maps dashboard to the app builder pipeline at the specified
		/// path with authorization filter that blocks all remote requests
		/// and <see cref="P:Hangfire.JobStorage.Current" /> storage instance.
		/// </summary>
		/// <param name="app">The app builder</param>
		/// <param name="dashboardPath">The path to map dashboard</param>
		// Token: 0x060004D8 RID: 1240 RVA: 0x0000C2C0 File Offset: 0x0000A4C0
		[Obsolete("Please use `IAppBuilder.UseHangfireDashboard` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void MapHangfireDashboard(this IAppBuilder app, string dashboardPath)
		{
			app.MapHangfireDashboard(dashboardPath, DashboardOwinExtensions.DefaultAppPath, DashboardOwinExtensions.DefaultAuthorizationFilters);
		}

		/// <summary>
		/// Maps dashboard to the app builder pipeline at the specified
		/// path with authorization filter that blocks all remote requests
		/// and <see cref="P:Hangfire.JobStorage.Current" /> storage instance.
		/// </summary>
		/// <param name="app">The app builder</param>
		/// <param name="dashboardPath">The path to map dashboard</param>
		/// <param name="appPath">The application path on Back To Site link. Pass null in order to hide the Back To Site link.</param>
		// Token: 0x060004D9 RID: 1241 RVA: 0x0000C2D4 File Offset: 0x0000A4D4
		[Obsolete("Please use `IAppBuilder.UseHangfireDashboard` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void MapHangfireDashboard(this IAppBuilder app, string dashboardPath, string appPath)
		{
			app.MapHangfireDashboard(dashboardPath, appPath, DashboardOwinExtensions.DefaultAuthorizationFilters);
		}

		/// <summary>
		/// Maps dashboard to the app builder pipeline at the specified
		/// path with given authorization filters that apply to any request
		/// and <see cref="P:Hangfire.JobStorage.Current" /> storage instance.
		/// </summary>
		/// <param name="app">The app builder</param>
		/// <param name="dashboardPath">The path to map dashboard</param>
		/// <param name="appPath">The application path on Back To Site link</param>
		/// <param name="authorizationFilters">Array of authorization filters</param>
		// Token: 0x060004DA RID: 1242 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
		[Obsolete("Please use `IAppBuilder.UseHangfireDashboard` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void MapHangfireDashboard(this IAppBuilder app, string dashboardPath, string appPath, IEnumerable<IAuthorizationFilter> authorizationFilters)
		{
			app.MapHangfireDashboard(dashboardPath, appPath, authorizationFilters, JobStorage.Current);
		}

		/// <summary>
		/// Maps dashboard to the app builder pipeline at the specified path
		/// with given authorization filters that apply to any request and
		/// storage instance that is used to query the information.
		/// </summary>
		/// <param name="app">The app builder</param>
		/// <param name="dashboardPath">The path to map dashboard</param>
		/// <param name="appPath">The application path on Back To Site link</param>
		/// <param name="authorizationFilters">Array of authorization filters</param>
		/// <param name="storage">The storage instance</param>
		// Token: 0x060004DB RID: 1243 RVA: 0x0000C2F4 File Offset: 0x0000A4F4
		[Obsolete("Please use `IAppBuilder.UseHangfireDashboard` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void MapHangfireDashboard([NotNull] this IAppBuilder app, string dashboardPath, string appPath, IEnumerable<IAuthorizationFilter> authorizationFilters, JobStorage storage)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			SignatureConversions.AddConversions(app);
			app.Map(dashboardPath, delegate(IAppBuilder subApp)
			{
				subApp.Use<DashboardMiddleware>(new object[]
				{
					appPath,
					storage,
					DashboardRoutes.Routes,
					authorizationFilters
				});
			});
		}

		// Token: 0x040001A0 RID: 416
		internal static readonly IAuthorizationFilter[] DefaultAuthorizationFilters = new IAuthorizationFilter[]
		{
			new LocalRequestsOnlyAuthorizationFilter()
		};

		// Token: 0x040001A1 RID: 417
		internal static readonly string DefaultDashboardPath = "/hangfire";

		// Token: 0x040001A2 RID: 418
		internal static readonly string DefaultAppPath = "/";
	}
}
