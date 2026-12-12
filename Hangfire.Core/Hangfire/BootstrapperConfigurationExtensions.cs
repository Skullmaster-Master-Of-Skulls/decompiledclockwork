using System;

namespace Hangfire
{
	/// <exclude />
	// Token: 0x02000031 RID: 49
	[Obsolete("Please use `AppBuilderExtensions` class instead. Will be removed in version 2.0.0.")]
	public static class BootstrapperConfigurationExtensions
	{
		/// <summary>
		/// Tells bootstrapper to start a job server with default options
		/// on application start and stop it automatically on application
		/// shutdown request. Global job storage is used.
		/// </summary>
		/// <param name="configuration">Configuration</param>
		// Token: 0x06000189 RID: 393 RVA: 0x00006190 File Offset: 0x00004390
		[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void UseServer(this IBootstrapperConfiguration configuration)
		{
			configuration.UseServer(() => new BackgroundJobServer());
		}

		/// <summary>
		/// Tells bootstrapper to start a job server with the given
		/// amount of workers on application start and stop it automatically
		/// on application shutdown request. Global job storage is used.
		/// </summary>
		/// <param name="configuration">Configuration</param>
		/// <param name="workerCount">Worker count</param>
		// Token: 0x0600018A RID: 394 RVA: 0x000061BC File Offset: 0x000043BC
		[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void UseServer(this IBootstrapperConfiguration configuration, int workerCount)
		{
			BackgroundJobServerOptions options = new BackgroundJobServerOptions
			{
				WorkerCount = workerCount
			};
			configuration.UseServer(() => new BackgroundJobServer(options));
		}

		/// <summary>
		/// Tells bootstrapper to start a job server with the given
		/// queues array on application start and stop it automatically
		/// on application shutdown request. Global job storage is used.
		/// </summary>
		/// <param name="configuration">Configuration</param>
		/// <param name="queues">Queues to listen</param>
		// Token: 0x0600018B RID: 395 RVA: 0x000061F8 File Offset: 0x000043F8
		[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void UseServer(this IBootstrapperConfiguration configuration, params string[] queues)
		{
			BackgroundJobServerOptions options = new BackgroundJobServerOptions
			{
				Queues = queues
			};
			configuration.UseServer(() => new BackgroundJobServer(options));
		}

		/// <summary>
		/// Tells bootstrapper to start a job server with the given
		/// queues array and specified amount of workers on application
		/// start and stop it automatically on application shutdown request.
		/// Global job storage is used.
		/// </summary>
		/// <param name="configuration">Configuration</param>
		/// <param name="workerCount">Worker count</param>
		/// <param name="queues">Queues to listen</param>
		// Token: 0x0600018C RID: 396 RVA: 0x00006234 File Offset: 0x00004434
		[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void UseServer(this IBootstrapperConfiguration configuration, int workerCount, params string[] queues)
		{
			BackgroundJobServerOptions options = new BackgroundJobServerOptions
			{
				WorkerCount = workerCount,
				Queues = queues
			};
			configuration.UseServer(() => new BackgroundJobServer(options));
		}

		/// <summary>
		/// Tells bootstrapper to start a job server with the given
		/// options on application start and stop it automatically
		/// on application shutdown request. Global job storage is used.
		/// </summary>
		/// <param name="configuration">Configuration</param>
		/// <param name="options">Job server options</param>
		// Token: 0x0600018D RID: 397 RVA: 0x00006278 File Offset: 0x00004478
		[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void UseServer(this IBootstrapperConfiguration configuration, BackgroundJobServerOptions options)
		{
			configuration.UseServer(() => new BackgroundJobServer(options));
		}

		/// <summary>
		/// Tells bootstrapper to start a job server, that uses
		/// the given job storage, on application start and stop
		/// it automatically on application shutdown request.
		/// </summary>
		/// <param name="configuration">Configuration</param>
		/// <param name="storage">Job storage to use</param>
		// Token: 0x0600018E RID: 398 RVA: 0x000062A8 File Offset: 0x000044A8
		[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void UseServer(this IBootstrapperConfiguration configuration, JobStorage storage)
		{
			configuration.UseServer(() => new BackgroundJobServer(new BackgroundJobServerOptions(), storage));
		}

		/// <summary>
		/// Tells bootstrapper to start a job server with the given
		/// options that use the specified storage (not the global one) on
		/// application start and stop it automatically on application
		/// shutdown request.
		/// </summary>
		/// <param name="configuration">Configuration</param>
		/// <param name="storage">Job storage to use</param>
		/// <param name="options">Job server options</param>
		// Token: 0x0600018F RID: 399 RVA: 0x000062D8 File Offset: 0x000044D8
		[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void UseServer(this IBootstrapperConfiguration configuration, JobStorage storage, BackgroundJobServerOptions options)
		{
			configuration.UseServer(() => new BackgroundJobServer(options, storage));
		}
	}
}
