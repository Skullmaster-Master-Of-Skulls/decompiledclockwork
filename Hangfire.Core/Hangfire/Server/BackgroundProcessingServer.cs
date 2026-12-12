using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Hangfire.Annotations;
using Hangfire.Logging;
using Hangfire.Storage;

namespace Hangfire.Server
{
	/// <summary>
	/// Responsible for running the given collection background processes.
	/// </summary>
	///
	/// <remarks>
	/// Immediately starts the processes in a background thread.
	/// Responsible for announcing/removing a server, bound to a storage.
	/// Wraps all the processes with a infinite loop and automatic retry.
	/// Executes all the processes in a single context.
	/// Uses timeout in dispose method, waits for all the components, cancel signals shutdown
	/// Contains some required processes and uses storage processes.
	/// Generates unique id.
	/// Properties are still bad.
	/// </remarks>
	// Token: 0x02000076 RID: 118
	public sealed class BackgroundProcessingServer : IBackgroundProcess, IServerProcess, IDisposable
	{
		// Token: 0x060003BF RID: 959 RVA: 0x00009484 File Offset: 0x00007684
		public BackgroundProcessingServer([NotNull] IEnumerable<IBackgroundProcess> processes)
			: this(JobStorage.Current, processes)
		{
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00009494 File Offset: 0x00007694
		public BackgroundProcessingServer([NotNull] IEnumerable<IBackgroundProcess> processes, [NotNull] IDictionary<string, object> properties)
			: this(JobStorage.Current, processes, properties)
		{
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000094A4 File Offset: 0x000076A4
		public BackgroundProcessingServer([NotNull] JobStorage storage, [NotNull] IEnumerable<IBackgroundProcess> processes)
			: this(storage, processes, new Dictionary<string, object>())
		{
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000094B4 File Offset: 0x000076B4
		public BackgroundProcessingServer([NotNull] JobStorage storage, [NotNull] IEnumerable<IBackgroundProcess> processes, [NotNull] IDictionary<string, object> properties)
			: this(storage, processes, properties, new BackgroundProcessingServerOptions())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Server.BackgroundProcessingServer" />
		/// class and immediately starts all the given background processes.
		/// </summary>
		/// <param name="storage"></param>
		/// <param name="processes"></param>
		/// <param name="properties"></param>
		/// <param name="options"></param>
		// Token: 0x060003C3 RID: 963 RVA: 0x000094C4 File Offset: 0x000076C4
		public BackgroundProcessingServer([NotNull] JobStorage storage, [NotNull] IEnumerable<IBackgroundProcess> processes, [NotNull] IDictionary<string, object> properties, [NotNull] BackgroundProcessingServerOptions options)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (processes == null)
			{
				throw new ArgumentNullException("processes");
			}
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this._options = options;
			this._processes.AddRange(this.GetRequiredProcesses());
			this._processes.AddRange(storage.GetComponents());
			this._processes.AddRange(processes);
			BackgroundProcessContext backgroundProcessContext = new BackgroundProcessContext(this.GetGloballyUniqueServerId(), storage, properties, this._cts.Token);
			this._bootstrapTask = BackgroundProcessingServer.WrapProcess(this).CreateTask(backgroundProcessContext);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00009598 File Offset: 0x00007798
		public void SendStop()
		{
			this._cts.Cancel();
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000095A8 File Offset: 0x000077A8
		public void Dispose()
		{
			this.SendStop();
			if (!this._bootstrapTask.Wait(this._options.ShutdownTimeout))
			{
				BackgroundProcessingServer.Logger.Warn("Processing server takes too long to shutdown. Performing ungraceful shutdown.");
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x000095DC File Offset: 0x000077DC
		public override string ToString()
		{
			return base.GetType().Name;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000095EC File Offset: 0x000077EC
		void IBackgroundProcess.Execute(BackgroundProcessContext context)
		{
			using (IStorageConnection connection = context.Storage.GetConnection())
			{
				ServerContext serverContext = BackgroundProcessingServer.GetServerContext(context.Properties);
				connection.AnnounceServer(context.ServerId, serverContext);
			}
			try
			{
				Task.WaitAll((from process in this._processes.Select<IServerProcess, IServerProcess>(new Func<IServerProcess, IServerProcess>(BackgroundProcessingServer.WrapProcess))
					select process.CreateTask(context)).ToArray<Task>());
			}
			finally
			{
				using (IStorageConnection connection2 = context.Storage.GetConnection())
				{
					connection2.RemoveServer(context.ServerId);
				}
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x000096E4 File Offset: 0x000078E4
		private IEnumerable<IBackgroundProcess> GetRequiredProcesses()
		{
			yield return new ServerHeartbeat(this._options.HeartbeatInterval);
			yield return new ServerWatchdog(this._options.ServerCheckInterval, this._options.ServerTimeout);
			yield break;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x000096F4 File Offset: 0x000078F4
		private string GetGloballyUniqueServerId()
		{
			string text;
			if ((text = this._options.ServerName) == null)
			{
				text = Environment.GetEnvironmentVariable("COMPUTERNAME") ?? Environment.GetEnvironmentVariable("HOSTNAME");
			}
			string text2 = text;
			string text3 = Guid.NewGuid().ToString();
			if (!string.IsNullOrWhiteSpace(text2))
			{
				text2 = text2 + ":" + Process.GetCurrentProcess().Id;
			}
			if (string.IsNullOrWhiteSpace(text2))
			{
				return text3;
			}
			return string.Format("{0}:{1}", text2.ToLowerInvariant(), text3);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000978C File Offset: 0x0000798C
		private static IServerProcess WrapProcess(IServerProcess process)
		{
			return new InfiniteLoopProcess(new AutomaticRetryProcess(process));
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000979C File Offset: 0x0000799C
		private static ServerContext GetServerContext(IReadOnlyDictionary<string, object> properties)
		{
			ServerContext serverContext = new ServerContext();
			if (properties.ContainsKey("Queues"))
			{
				string[] array = properties["Queues"] as string[];
				if (array != null)
				{
					serverContext.Queues = array;
				}
			}
			if (properties.ContainsKey("WorkerCount"))
			{
				serverContext.WorkerCount = (int)properties["WorkerCount"];
			}
			return serverContext;
		}

		// Token: 0x04000118 RID: 280
		public static readonly TimeSpan DefaultShutdownTimeout = TimeSpan.FromSeconds(15.0);

		// Token: 0x04000119 RID: 281
		private static readonly ILog Logger = LogProvider.For<BackgroundProcessingServer>();

		// Token: 0x0400011A RID: 282
		private readonly CancellationTokenSource _cts = new CancellationTokenSource();

		// Token: 0x0400011B RID: 283
		private readonly List<IServerProcess> _processes = new List<IServerProcess>();

		// Token: 0x0400011C RID: 284
		private readonly BackgroundProcessingServerOptions _options;

		// Token: 0x0400011D RID: 285
		private readonly Task _bootstrapTask;
	}
}
