using System;
using System.Threading;
using System.Threading.Tasks;
using Hangfire.Annotations;
using Hangfire.Logging;

namespace Hangfire.Server
{
	// Token: 0x02000075 RID: 117
	internal static class ServerProcessExtensions
	{
		// Token: 0x060003BA RID: 954 RVA: 0x00009280 File Offset: 0x00007480
		public static void Execute(this IServerProcess process, BackgroundProcessContext context)
		{
			if (!(process is IServerComponent) && !(process is IBackgroundProcess))
			{
				throw new ArgumentOutOfRangeException("process", "Long-running process must be of type IServerComponent or IBackgroundProcess.");
			}
			IBackgroundProcess backgroundProcess = process as IBackgroundProcess;
			if (backgroundProcess != null)
			{
				backgroundProcess.Execute(context);
				return;
			}
			((IServerComponent)process).Execute(context.CancellationToken);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000092E0 File Offset: 0x000074E0
		public static Task CreateTask([NotNull] this IServerProcess process, BackgroundProcessContext context)
		{
			if (process == null)
			{
				throw new ArgumentNullException("process");
			}
			if (!(process is IServerComponent) && !(process is IBackgroundProcess))
			{
				throw new ArgumentOutOfRangeException("process", "Long-running process must be of type IServerComponent or IBackgroundProcess.");
			}
			return Task.Factory.StartNew(delegate
			{
				ServerProcessExtensions.RunProcess(process, context);
			}, TaskCreationOptions.LongRunning);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00009364 File Offset: 0x00007564
		public static Type GetProcessType([NotNull] this IServerProcess process)
		{
			if (process == null)
			{
				throw new ArgumentNullException("process");
			}
			IServerProcess serverProcess = process;
			while (serverProcess is IBackgroundProcessWrapper)
			{
				serverProcess = ((IBackgroundProcessWrapper)serverProcess).InnerProcess;
			}
			return serverProcess.GetType();
		}

		// Token: 0x060003BD RID: 957 RVA: 0x000093A8 File Offset: 0x000075A8
		private static void RunProcess(IServerProcess process, BackgroundProcessContext context)
		{
			ServerProcessExtensions.TrySetThreadName(process.ToString());
			ILog logger = LogProvider.GetLogger(process.GetProcessType());
			logger.Debug(string.Format("Background process '{0}' started.", process));
			try
			{
				process.Execute(context);
			}
			catch (Exception ex)
			{
				if (ex is OperationCanceledException && context.IsShutdownRequested)
				{
					logger.Trace(string.Format("Background process '{0}' was stopped due to a shutdown request.", process));
				}
				else
				{
					logger.FatalException(string.Format("Fatal error occurred during execution of '{0}' process. It will be stopped. See the exception for details.", process), ex);
				}
			}
			logger.Debug(string.Format("Background process '{0}' stopped.", process));
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00009450 File Offset: 0x00007650
		private static void TrySetThreadName(string name)
		{
			try
			{
				Thread.CurrentThread.Name = name;
			}
			catch (InvalidOperationException)
			{
			}
		}
	}
}
