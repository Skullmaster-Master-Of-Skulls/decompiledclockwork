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

namespace TechnoPro.Common.Web.Deploy.ClientUpdaterService
{
	// Token: 0x02000003 RID: 3
	public class WebUpdaterService : ServiceBase
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002126 File Offset: 0x00000326
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000212E File Offset: 0x0000032E
		private global::System.Timers.Timer UpdatingScheduleTimer { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002137 File Offset: 0x00000337
		// (set) Token: 0x06000007 RID: 7 RVA: 0x0000213F File Offset: 0x0000033F
		private WebClientUpdaterManager UpdaterManager { get; set; }

		// Token: 0x06000008 RID: 8 RVA: 0x00002148 File Offset: 0x00000348
		public WebUpdaterService()
		{
			this.InitializeComponent();
			this.UpdatingScheduleTimer = new global::System.Timers.Timer(WebUpdaterService.DayInMilliseconds);
			this.UpdatingScheduleTimer.Elapsed += this.UpdatingScheduleTimer_Elapsed;
			UnityClientManagerHelper.Configure(Array.Empty<string>());
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002188 File Offset: 0x00000388
		protected override void OnStart(string[] args)
		{
			CWLogger.Logger.Info("{0}::Service '{0}' start ...", base.ServiceName);
			string text = ConfigurationManager.AppSettings.Get("WebAppName");
			this.UpdaterManager = new WebClientUpdaterManager(text);
			this.Init();
			WinService.SetRecoveryOptions(base.ServiceName);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000021D7 File Offset: 0x000003D7
		protected override void OnStop()
		{
			this.UpdatingScheduleTimer.Enabled = false;
			CWLogger.Logger.Info("{0}:: Service '{0}' stop ...", base.ServiceName);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000021FA File Offset: 0x000003FA
		private void Init()
		{
			this.UpdaterManager.Init();
			this.UpdateTimer();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002210 File Offset: 0x00000410
		private void UpdatingScheduleTimer_Elapsed(object sender, ElapsedEventArgs e)
		{
			try
			{
				if (this.UpdaterManager.WaitTimeBeforeCheckingUpdates && !this.UpdaterManager.TestMode)
				{
					int num = new Random().Next(60);
					CWLogger.Logger.Info("WebUpdatingService::Timer: Waiting {0} minutes before running updates", num);
					Thread.Sleep(TimeSpan.FromMinutes((double)num));
				}
				this.UpdaterManager.Run();
			}
			catch (Exception ex)
			{
				CWLogger.Logger.ErrorException(string.Format("WebUpdatingService::Running scheduled update failed: {0}", ex.ToString()), ex);
			}
			finally
			{
				this.Init();
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022B0 File Offset: 0x000004B0
		private void UpdateTimer()
		{
			DateTime now = DateTime.Now;
			TimeSpan timeOfDay = now.TimeOfDay;
			this.UpdatingScheduleTimer.Interval = ((timeOfDay > this.UpdaterManager.RunningTime) ? (WebUpdaterService.DayInMilliseconds - timeOfDay.TotalMilliseconds + this.UpdaterManager.RunningTime.TotalMilliseconds) : (this.UpdaterManager.RunningTime.TotalMilliseconds - timeOfDay.TotalMilliseconds));
			this.UpdatingScheduleTimer.Enabled = true;
			CWLogger.Logger.Info("{0}::Timer: '{1}' Next run will be at {0}", now.AddMilliseconds(this.UpdatingScheduleTimer.Interval), base.ServiceName);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000235F File Offset: 0x0000055F
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000237E File Offset: 0x0000057E
		private void InitializeComponent()
		{
			this.components = new Container();
			base.ServiceName = "WebClientUpdaterService";
		}

		// Token: 0x04000005 RID: 5
		private static readonly double DayInMilliseconds = TimeSpan.FromDays(1.0).TotalMilliseconds;

		// Token: 0x04000007 RID: 7
		private IContainer components;
	}
}
