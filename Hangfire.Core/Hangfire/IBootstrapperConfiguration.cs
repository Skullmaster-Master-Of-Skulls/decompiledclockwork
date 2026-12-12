using System;
using Hangfire.Dashboard;

namespace Hangfire
{
	/// <exclude />
	/// <summary>
	/// Represents a configuration class for Hangfire components that
	/// is used by the <see cref="T:Hangfire.OwinBootstrapper" /> class.
	/// </summary>
	// Token: 0x02000024 RID: 36
	[Obsolete("Please use `GlobalConfiguration` class instead. Will be removed in version 2.0.0.")]
	public interface IBootstrapperConfiguration
	{
		/// <summary>
		/// Tells bootstrapper to pass the given collection of filters
		/// to the dashboard middleware to authorize dashboard requests. 
		/// Previous calls to this method are ignored. Empty array 
		/// enables access for all users.
		/// </summary>
		/// <param name="filters">Authorization filters</param>
		// Token: 0x06000121 RID: 289
		[Obsolete("Please use `IAppBuilder.UseHangfireDashboard(\"/hangfire\", new DashboardOptions { AuthorizationFilters = filters })` OWIN extension method instead. Will be removed in version 2.0.0.")]
		void UseAuthorizationFilters(params IAuthorizationFilter[] filters);

		/// <summary>
		/// Tells bootstrapper to register the given job filter globally.
		/// </summary>
		/// <param name="filter">Job filter instance</param>
		// Token: 0x06000122 RID: 290
		[Obsolete("Please use `GlobalConfiguration.UseFilter` instead. Will be removed in version 2.0.0.")]
		void UseFilter(object filter);

		/// <summary>
		/// Tells bootstrapper to map the dashboard middleware to the
		/// given path in the OWIN pipeline. 
		/// </summary>
		/// <param name="path">Dashboard path, '/hangfire' by default</param>
		// Token: 0x06000123 RID: 291
		[Obsolete("Please use `IAppBuilder.UseHangfireDashboard(string pathMatch)` OWIN extension method instead. Will be removed in version 2.0.0.")]
		void UseDashboardPath(string path);

		/// <summary>
		/// Tells bootstrapper to use the given path on Back To Site link in the dashboard.
		/// </summary>
		/// <param name="path">Back To Site path, '/' by default</param>
		// Token: 0x06000124 RID: 292
		[Obsolete("Please use `IAppBuilder.UseHangfireDashboard(\"/hangfire\", new DashboardOptions { AppPath = path })` OWIN extension method instead. Will be removed in version 2.0.0.")]
		void UseAppPath(string path);

		/// <summary>
		/// Tells bootstrapper to register the given instance of the
		/// <see cref="T:Hangfire.JobStorage" /> class globally.
		/// </summary>
		/// <param name="storage">Job storage</param>
		// Token: 0x06000125 RID: 293
		[Obsolete("Please use `GlobalConfiguration.UseStorage` instead. Will be removed in version 2.0.0.")]
		void UseStorage(JobStorage storage);

		/// <summary>
		/// Tells bootstrapper to register the given instance of the
		/// <see cref="T:Hangfire.JobActivator" /> class globally.
		/// </summary>
		/// <param name="activator">Job storage</param>
		// Token: 0x06000126 RID: 294
		[Obsolete("Please use `GlobalConfiguration.UseActivator` instead. Will be removed in version 2.0.0.")]
		void UseActivator(JobActivator activator);

		/// <summary>
		/// Tells bootstrapper to start the given job server on application
		/// start, and stop it automatically on application shutdown request.
		/// </summary>
		/// <param name="server">Job server</param>
		// Token: 0x06000127 RID: 295
		[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
		void UseServer(Func<BackgroundJobServer> server);
	}
}
