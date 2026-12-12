using System;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Server;

namespace Hangfire
{
	// Token: 0x02000017 RID: 23
	public class BackgroundJobServerOptions
	{
		// Token: 0x060000AF RID: 175 RVA: 0x000042B8 File Offset: 0x000024B8
		public BackgroundJobServerOptions()
		{
			this.WorkerCount = Math.Min(Environment.ProcessorCount * 5, 20);
			this.Queues = new string[] { "default" };
			this.ShutdownTimeout = BackgroundProcessingServer.DefaultShutdownTimeout;
			this.SchedulePollingInterval = DelayedJobScheduler.DefaultPollingDelay;
			this.HeartbeatInterval = ServerHeartbeat.DefaultHeartbeatInterval;
			this.ServerTimeout = ServerWatchdog.DefaultServerTimeout;
			this.ServerCheckInterval = ServerWatchdog.DefaultCheckInterval;
			this.FilterProvider = null;
			this.Activator = null;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000433C File Offset: 0x0000253C
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00004344 File Offset: 0x00002544
		public string ServerName { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00004350 File Offset: 0x00002550
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00004358 File Offset: 0x00002558
		public int WorkerCount
		{
			get
			{
				return this._workerCount;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value", "WorkerCount property value should be positive.");
				}
				this._workerCount = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00004378 File Offset: 0x00002578
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00004380 File Offset: 0x00002580
		public string[] Queues
		{
			get
			{
				return this._queues;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (value.Length == 0)
				{
					throw new ArgumentException("You should specify at least one queue to listen.", "value");
				}
				this._queues = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000043B4 File Offset: 0x000025B4
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x000043BC File Offset: 0x000025BC
		public TimeSpan ShutdownTimeout { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000043C8 File Offset: 0x000025C8
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x000043D0 File Offset: 0x000025D0
		public TimeSpan SchedulePollingInterval { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000043DC File Offset: 0x000025DC
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000043E4 File Offset: 0x000025E4
		public TimeSpan HeartbeatInterval { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000043F0 File Offset: 0x000025F0
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000043F8 File Offset: 0x000025F8
		public TimeSpan ServerTimeout { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00004404 File Offset: 0x00002604
		// (set) Token: 0x060000BF RID: 191 RVA: 0x0000440C File Offset: 0x0000260C
		public TimeSpan ServerCheckInterval { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00004418 File Offset: 0x00002618
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00004420 File Offset: 0x00002620
		[Obsolete("Please use `ServerTimeout` or `ServerCheckInterval` options instead. Will be removed in 2.0.0.")]
		public ServerWatchdogOptions ServerWatchdogOptions { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x0000442C File Offset: 0x0000262C
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00004434 File Offset: 0x00002634
		[CanBeNull]
		public IJobFilterProvider FilterProvider { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004440 File Offset: 0x00002640
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00004448 File Offset: 0x00002648
		[CanBeNull]
		public JobActivator Activator { get; set; }

		// Token: 0x0400003B RID: 59
		private const int MaxDefaultWorkerCount = 20;

		// Token: 0x0400003C RID: 60
		private int _workerCount;

		// Token: 0x0400003D RID: 61
		private string[] _queues;
	}
}
