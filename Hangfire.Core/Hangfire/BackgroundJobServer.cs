using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.Logging;
using Hangfire.Server;
using Hangfire.States;

namespace Hangfire
{
	// Token: 0x02000016 RID: 22
	public class BackgroundJobServer : IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.BackgroundJobServer" /> class
		/// with default options and <see cref="P:Hangfire.JobStorage.Current" /> storage.
		/// </summary>
		// Token: 0x060000A2 RID: 162 RVA: 0x00003EE0 File Offset: 0x000020E0
		public BackgroundJobServer()
			: this(new BackgroundJobServerOptions())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.BackgroundJobServer" /> class
		/// with default options and the given storage.
		/// </summary>
		/// <param name="storage">The storage</param>
		// Token: 0x060000A3 RID: 163 RVA: 0x00003EF0 File Offset: 0x000020F0
		public BackgroundJobServer([NotNull] JobStorage storage)
			: this(new BackgroundJobServerOptions(), storage)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.BackgroundJobServer" /> class
		/// with the given options and <see cref="P:Hangfire.JobStorage.Current" /> storage.
		/// </summary>
		/// <param name="options">Server options</param>
		// Token: 0x060000A4 RID: 164 RVA: 0x00003F00 File Offset: 0x00002100
		public BackgroundJobServer([NotNull] BackgroundJobServerOptions options)
			: this(options, JobStorage.Current)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.BackgroundJobServer" /> class
		/// with the specified options and the given storage.
		/// </summary>
		/// <param name="options">Server options</param>
		/// <param name="storage">The storage</param>
		// Token: 0x060000A5 RID: 165 RVA: 0x00003F10 File Offset: 0x00002110
		public BackgroundJobServer([NotNull] BackgroundJobServerOptions options, [NotNull] JobStorage storage)
			: this(options, storage, Enumerable.Empty<IBackgroundProcess>())
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003F20 File Offset: 0x00002120
		public BackgroundJobServer([NotNull] BackgroundJobServerOptions options, [NotNull] JobStorage storage, [NotNull] IEnumerable<IBackgroundProcess> additionalProcesses)
			: this(options, storage, additionalProcesses, options.FilterProvider ?? JobFilterProviders.Providers, options.Activator ?? JobActivator.Current, null, null, null)
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00003F64 File Offset: 0x00002164
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public BackgroundJobServer([NotNull] BackgroundJobServerOptions options, [NotNull] JobStorage storage, [NotNull] IEnumerable<IBackgroundProcess> additionalProcesses, [NotNull] IJobFilterProvider filterProvider, [NotNull] JobActivator activator, [CanBeNull] IBackgroundJobFactory factory, [CanBeNull] IBackgroundJobPerformer performer, [CanBeNull] IBackgroundJobStateChanger stateChanger)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (additionalProcesses == null)
			{
				throw new ArgumentNullException("additionalProcesses");
			}
			if (filterProvider == null)
			{
				throw new ArgumentNullException("filterProvider");
			}
			if (activator == null)
			{
				throw new ArgumentNullException("activator");
			}
			this._options = options;
			List<IBackgroundProcess> list = new List<IBackgroundProcess>();
			list.AddRange(this.GetRequiredProcesses(filterProvider, activator, factory, performer, stateChanger));
			list.AddRange(additionalProcesses);
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "Queues", options.Queues },
				{ "WorkerCount", options.WorkerCount }
			};
			BackgroundJobServer.Logger.Info("Starting Hangfire Server");
			BackgroundJobServer.Logger.Info(string.Format("Using job storage: '{0}'", storage));
			storage.WriteOptionsToLog(BackgroundJobServer.Logger);
			BackgroundJobServer.Logger.Info("Using the following options for Hangfire Server:");
			BackgroundJobServer.Logger.Info(string.Format("    Worker count: {0}", options.WorkerCount));
			BackgroundJobServer.Logger.Info(string.Format("    Listening queues: {0}", string.Join(", ", options.Queues.Select<string, string>((string x) => "'" + x + "'"))));
			BackgroundJobServer.Logger.Info(string.Format("    Shutdown timeout: {0}", options.ShutdownTimeout));
			BackgroundJobServer.Logger.Info(string.Format("    Schedule polling interval: {0}", options.SchedulePollingInterval));
			this._processingServer = new BackgroundProcessingServer(storage, list, dictionary, this.GetProcessingServerOptions());
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004124 File Offset: 0x00002324
		public void SendStop()
		{
			BackgroundJobServer.Logger.Debug("Hangfire Server is stopping...");
			this._processingServer.SendStop();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004140 File Offset: 0x00002340
		public void Dispose()
		{
			this._processingServer.Dispose();
			BackgroundJobServer.Logger.Info("Hangfire Server stopped.");
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000415C File Offset: 0x0000235C
		private IEnumerable<IBackgroundProcess> GetRequiredProcesses([NotNull] IJobFilterProvider filterProvider, [NotNull] JobActivator activator, [CanBeNull] IBackgroundJobFactory factory, [CanBeNull] IBackgroundJobPerformer performer, [CanBeNull] IBackgroundJobStateChanger stateChanger)
		{
			List<IBackgroundProcess> list = new List<IBackgroundProcess>();
			factory = factory ?? new BackgroundJobFactory(filterProvider);
			performer = performer ?? new BackgroundJobPerformer(filterProvider, activator);
			stateChanger = stateChanger ?? new BackgroundJobStateChanger(filterProvider);
			for (int i = 0; i < this._options.WorkerCount; i++)
			{
				list.Add(new Worker(this._options.Queues, performer, stateChanger));
			}
			list.Add(new DelayedJobScheduler(this._options.SchedulePollingInterval, stateChanger));
			list.Add(new RecurringJobScheduler(factory));
			return list;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004200 File Offset: 0x00002400
		private BackgroundProcessingServerOptions GetProcessingServerOptions()
		{
			BackgroundProcessingServerOptions backgroundProcessingServerOptions = new BackgroundProcessingServerOptions();
			backgroundProcessingServerOptions.ShutdownTimeout = this._options.ShutdownTimeout;
			backgroundProcessingServerOptions.HeartbeatInterval = this._options.HeartbeatInterval;
			ServerWatchdogOptions serverWatchdogOptions = this._options.ServerWatchdogOptions;
			backgroundProcessingServerOptions.ServerCheckInterval = ((serverWatchdogOptions != null) ? serverWatchdogOptions.CheckInterval : this._options.ServerCheckInterval);
			ServerWatchdogOptions serverWatchdogOptions2 = this._options.ServerWatchdogOptions;
			backgroundProcessingServerOptions.ServerTimeout = ((serverWatchdogOptions2 != null) ? serverWatchdogOptions2.ServerTimeout : this._options.ServerTimeout);
			backgroundProcessingServerOptions.ServerName = this._options.ServerName;
			return backgroundProcessingServerOptions;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000042A4 File Offset: 0x000024A4
		[Obsolete("This method is a stub. There is no need to call the `Start` method. Will be removed in version 2.0.0.")]
		public void Start()
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000042A8 File Offset: 0x000024A8
		[Obsolete("This method is a stub. Please call the `Dispose` method instead. Will be removed in version 2.0.0.")]
		public void Stop()
		{
		}

		// Token: 0x04000038 RID: 56
		private static readonly ILog Logger = LogProvider.For<BackgroundJobServer>();

		// Token: 0x04000039 RID: 57
		private readonly BackgroundJobServerOptions _options;

		// Token: 0x0400003A RID: 58
		private readonly BackgroundProcessingServer _processingServer;
	}
}
