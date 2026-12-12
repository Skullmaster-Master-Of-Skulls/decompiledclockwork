using System;
using Hangfire.Annotations;
using Hangfire.Dashboard;
using Hangfire.Server;
using Owin;

namespace Hangfire
{
	/// <exclude />
	// Token: 0x02000027 RID: 39
	[Obsolete("Please use `GlobalConfiguration` class for configuration, or `IAppBuilder.UseHangfireDashboard` and `IAppBuilder.UseHangfireServer` OWIN extension methods instead. Will be removed in version 2.0.0.")]
	public static class OwinBootstrapper
	{
		/// <summary>
		/// Bootstraps Hangfire components using the given configuration
		/// action and maps Hangfire Dashboard to the app builder pipeline
		/// at the configured path ('/hangfire' by default).
		/// </summary>
		/// <param name="app">The app builder</param>
		/// <param name="configurationAction">Configuration action</param>
		// Token: 0x06000129 RID: 297 RVA: 0x000052B0 File Offset: 0x000034B0
		[Obsolete("Please use `GlobalConfiguration` class for configuration, or `IAppBuilder.UseHangfireDashboard` and `IAppBuilder.UseHangfireServer` OWIN extension methods instead. Will be removed in version 2.0.0.")]
		public static void UseHangfire([NotNull] this IAppBuilder app, [NotNull] Action<IBootstrapperConfiguration> configurationAction)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			if (configurationAction == null)
			{
				throw new ArgumentNullException("configurationAction");
			}
			BootstrapperConfiguration bootstrapperConfiguration = new BootstrapperConfiguration();
			configurationAction(bootstrapperConfiguration);
			if (bootstrapperConfiguration.Activator != null)
			{
				JobActivator.Current = bootstrapperConfiguration.Activator;
			}
			if (bootstrapperConfiguration.Storage != null)
			{
				JobStorage.Current = bootstrapperConfiguration.Storage;
			}
			foreach (object obj in bootstrapperConfiguration.Filters)
			{
				GlobalJobFilters.Filters.Add(obj);
			}
			foreach (Func<BackgroundJobServer> func in bootstrapperConfiguration.Servers)
			{
				app.RunHangfireServer(func());
			}
			app.MapHangfireDashboard(bootstrapperConfiguration.DashboardPath, bootstrapperConfiguration.AppPath, bootstrapperConfiguration.AuthorizationFilters);
		}
	}
}
