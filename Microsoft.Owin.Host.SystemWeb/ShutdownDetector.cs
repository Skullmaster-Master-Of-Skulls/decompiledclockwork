using System;
using System.Reflection;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x02000034 RID: 52
	internal class ShutdownDetector : IRegisteredObject, IDisposable
	{
		// Token: 0x0600023A RID: 570 RVA: 0x0000C403 File Offset: 0x0000A603
		public ShutdownDetector()
		{
			this._cts = new CancellationTokenSource();
			this._trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.ShutdownDetector");
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000C426 File Offset: 0x0000A626
		internal CancellationToken Token
		{
			get
			{
				return this._cts.Token;
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000C434 File Offset: 0x0000A634
		internal void Initialize()
		{
			try
			{
				HostingEnvironment.RegisterObject(this);
				if (HttpRuntime.UsingIntegratedPipeline && !this.RegisterForStopListeningEvent() && UnsafeIISMethods.CanDetectAppDomainRestart)
				{
					this._checkAppPoolTimer = new Timer(new TimerCallback(this.CheckForAppDomainRestart), null, TimeSpan.FromSeconds(10.0), TimeSpan.FromSeconds(10.0));
				}
			}
			catch (Exception ex)
			{
				this._trace.WriteError(Resources.Trace_ShutdownDetectionSetupException, ex);
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000C4B8 File Offset: 0x0000A6B8
		private bool RegisterForStopListeningEvent()
		{
			EventInfo @event = typeof(HostingEnvironment).GetEvent("StopListening");
			if (@event == null)
			{
				return false;
			}
			@event.AddEventHandler(null, new EventHandler(this.StopListening));
			return true;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000C4F9 File Offset: 0x0000A6F9
		private void StopListening(object sender, EventArgs e)
		{
			this.Cancel();
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000C501 File Offset: 0x0000A701
		private void CheckForAppDomainRestart(object state)
		{
			if (UnsafeIISMethods.RequestedAppDomainRestart)
			{
				this.Cancel();
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000C510 File Offset: 0x0000A710
		public void Stop(bool immediate)
		{
			this.Cancel();
			HostingEnvironment.UnregisterObject(this);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000C520 File Offset: 0x0000A720
		private void Cancel()
		{
			if (this._checkAppPoolTimer != null)
			{
				this._checkAppPoolTimer.Dispose();
			}
			try
			{
				this._cts.Cancel(false);
			}
			catch (ObjectDisposedException)
			{
			}
			catch (AggregateException ex)
			{
				this._trace.WriteError(Resources.Trace_ShutdownException, ex);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000C584 File Offset: 0x0000A784
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000C58D File Offset: 0x0000A78D
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._cts.Dispose();
				if (this._checkAppPoolTimer != null)
				{
					this._checkAppPoolTimer.Dispose();
				}
			}
		}

		// Token: 0x040000DD RID: 221
		private const string TraceName = "Microsoft.Owin.Host.SystemWeb.ShutdownDetector";

		// Token: 0x040000DE RID: 222
		private readonly CancellationTokenSource _cts;

		// Token: 0x040000DF RID: 223
		private readonly ITrace _trace;

		// Token: 0x040000E0 RID: 224
		private IDisposable _checkAppPoolTimer;
	}
}
