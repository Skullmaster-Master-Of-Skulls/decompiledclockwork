using System;
using Hangfire.Annotations;
using Hangfire.Logging;

namespace Hangfire.Server
{
	// Token: 0x02000077 RID: 119
	internal class AutomaticRetryProcess : IBackgroundProcessWrapper, IBackgroundProcess, IServerProcess
	{
		// Token: 0x060003CD RID: 973 RVA: 0x00009828 File Offset: 0x00007A28
		public AutomaticRetryProcess([NotNull] IServerProcess innerProcess)
		{
			if (innerProcess == null)
			{
				throw new ArgumentNullException("innerProcess");
			}
			this._innerProcess = innerProcess;
			this._logger = LogProvider.GetLogger(this._innerProcess.GetProcessType());
			this.MaxRetryAttempts = int.MaxValue;
			this.MaxAttemptDelay = AutomaticRetryProcess.DefaultMaxAttemptDelay;
			this.DelayCallback = new Func<int, TimeSpan>(this.GetBackOffMultiplier);
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00009898 File Offset: 0x00007A98
		// (set) Token: 0x060003CF RID: 975 RVA: 0x000098A0 File Offset: 0x00007AA0
		public int MaxRetryAttempts { get; set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x000098AC File Offset: 0x00007AAC
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x000098B4 File Offset: 0x00007AB4
		public TimeSpan MaxAttemptDelay { get; set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x000098C0 File Offset: 0x00007AC0
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x000098C8 File Offset: 0x00007AC8
		public Func<int, TimeSpan> DelayCallback { get; set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x000098D4 File Offset: 0x00007AD4
		public IServerProcess InnerProcess
		{
			get
			{
				return this._innerProcess;
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x000098DC File Offset: 0x00007ADC
		public void Execute(BackgroundProcessContext context)
		{
			int i;
			int j;
			for (i = 0; i <= this.MaxRetryAttempts; i = j + 1)
			{
				try
				{
					this._innerProcess.Execute(context);
					break;
				}
				catch (Exception ex)
				{
					if (ex is OperationCanceledException && context.IsShutdownRequested)
					{
						throw;
					}
					if (i >= this.MaxRetryAttempts - 1)
					{
						throw;
					}
					TimeSpan nextTry = this.DelayCallback(i);
					LogLevel logLevel = AutomaticRetryProcess.GetLogLevel(i);
					this._logger.Log(logLevel, () => string.Format("Error occurred during execution of '{0}' process. Execution will be retried (attempt #{1}) in {2} seconds.", this._innerProcess, i + 1, nextTry), ex);
					context.Wait(nextTry);
					if (context.IsShutdownRequested)
					{
						break;
					}
				}
				j = i;
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000099F0 File Offset: 0x00007BF0
		private static LogLevel GetLogLevel(int i)
		{
			switch (i)
			{
			case 0:
				return LogLevel.Debug;
			case 1:
				return LogLevel.Info;
			case 2:
				return LogLevel.Warn;
			default:
				return LogLevel.Error;
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00009A10 File Offset: 0x00007C10
		public override string ToString()
		{
			return this._innerProcess.ToString();
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00009A20 File Offset: 0x00007C20
		private TimeSpan GetBackOffMultiplier(int retryAttemptNumber)
		{
			return TimeSpan.FromSeconds(Math.Min((double)new Random(Guid.NewGuid().GetHashCode()).Next((int)Math.Pow((double)retryAttemptNumber, 2.0), (int)Math.Pow((double)(retryAttemptNumber + 1), 2.0) + 1), this.MaxAttemptDelay.TotalSeconds));
		}

		// Token: 0x0400011E RID: 286
		private static readonly TimeSpan DefaultMaxAttemptDelay = TimeSpan.FromMinutes(5.0);

		// Token: 0x0400011F RID: 287
		private const int DefaultMaxRetryAttempts = 2147483647;

		// Token: 0x04000120 RID: 288
		private readonly IServerProcess _innerProcess;

		// Token: 0x04000121 RID: 289
		private readonly ILog _logger;
	}
}
