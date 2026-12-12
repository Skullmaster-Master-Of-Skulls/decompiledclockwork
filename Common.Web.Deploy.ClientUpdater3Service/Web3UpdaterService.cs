using System;
using System.ComponentModel;
using System.Configuration;
using System.ServiceProcess;
using System.Threading;
using System.Timers;
using ClockWorkLogger;
using Common.WinServices;
using TechnoPro.Common.ClientManager.Core.IoC;
using TechnoPro.Common.Web.Deploy.ClientUpdater;

namespace TechnoPro.Common.Web.Deploy.ClientUpdater3Service
{
	// Token: 0x02000004 RID: 4
	public class Web3UpdaterService : ServiceBase
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000213A File Offset: 0x0000033A
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002142 File Offset: 0x00000342
		private global::System.Timers.Timer UpdatingScheduleTimer { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000214B File Offset: 0x0000034B
		// (set) Token: 0x06000008 RID: 8 RVA: 0x00002153 File Offset: 0x00000353
		private WebClientUpdaterManager UpdaterManager { get; set; }

		// Token: 0x06000009 RID: 9 RVA: 0x0000215C File Offset: 0x0000035C
		public Web3UpdaterService()
		{
			this.InitializeComponent();
			this.UpdatingScheduleTimer = new global::System.Timers.Timer(Web3UpdaterService.DayInMilliseconds);
			this.UpdatingScheduleTimer.Elapsed += this.UpdatingScheduleTimer_Elapsed;
			UnityClientManagerHelper.Configure(Array.Empty<string>());
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000219C File Offset: 0x0000039C
		protected override void OnStart(string[] args)
		{
			CWLogger.Logger.Info("{0}::Service '{0}' start ...", base.ServiceName);
			string text = ConfigurationManager.AppSettings.Get("WebAppName");
			this.UpdaterManager = new WebClientUpdaterManager(text);
			this.Init();
			WinService.SetRecoveryOptions(base.ServiceName);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000021EB File Offset: 0x000003EB
		protected override void OnStop()
		{
			this.UpdatingScheduleTimer.Enabled = false;
			CWLogger.Logger.Info("{0}:: Service '{0}' stop ...", base.ServiceName);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000220E File Offset: 0x0000040E
		private void Init()
		{
			this.UpdaterManager.Init();
			this.UpdateTimer();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002224 File Offset: 0x00000424
		private void UpdatingScheduleTimer_Elapsed(object sender, ElapsedEventArgs e)
		{
			try
			{
				if (this.UpdaterManager.WaitTimeBeforeCheckingUpdates && !this.UpdaterManager.TestMode)
				{
					int num = new Random().Next(60);
					CWLogger.Logger.Info("Web3UpdatingService::Timer: Waiting {0} minutes before running updates", num);
					Thread.Sleep(TimeSpan.FromMinutes((double)num));
				}
				this.UpdaterManager.Run();
			}
			catch (Exception ex)
			{
				CWLogger.Logger.ErrorException(string.Format("Web3UpdatingService::Running scheduled update failed: {0}", ex.ToString()), ex);
			}
			finally
			{
				this.Init();
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022C4 File Offset: 0x000004C4
		private void UpdateTimer()
		{
			DateTime now = DateTime.Now;
			TimeSpan timeOfDay = now.TimeOfDay;
			this.UpdatingScheduleTimer.Interval = ((timeOfDay > this.UpdaterManager.RunningTime) ? (Web3UpdaterService.DayInMilliseconds - timeOfDay.TotalMilliseconds + this.UpdaterManager.RunningTime.TotalMilliseconds) : (this.UpdaterManager.RunningTime.TotalMilliseconds - timeOfDay.TotalMilliseconds));
			this.UpdatingScheduleTimer.Enabled = true;
			CWLogger.Logger.Info("{0}::Timer: '{1}' Next run will be at {0}", now.AddMilliseconds(this.UpdatingScheduleTimer.Interval), base.ServiceName);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002373 File Offset: 0x00000573
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002392 File Offset: 0x00000592
		private void InitializeComponent()
		{
			this.components = new Container();
			base.ServiceName = "WebClient3UpdaterService";
		}

		// Token: 0x04000005 RID: 5
		private static readonly double DayInMilliseconds = TimeSpan.FromDays(1.0).TotalMilliseconds;

		// Token: 0x04000007 RID: 7
		private IContainer components;
	}
}
