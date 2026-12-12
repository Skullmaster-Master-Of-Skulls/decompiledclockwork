using System;
using System.Reflection;
using System.Threading;
using System.Web;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x0200003B RID: 59
	internal class DisconnectWatcher : IDisposable
	{
		// Token: 0x06000262 RID: 610 RVA: 0x0000CE75 File Offset: 0x0000B075
		internal DisconnectWatcher(HttpResponseBase httpResponse)
		{
			this._httpResponse = httpResponse;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000CE84 File Offset: 0x0000B084
		internal CancellationToken BindDisconnectNotification()
		{
			if (DisconnectWatcher.IsClientDisconnectedTokenAvailable && DisconnectWatcher.IsSystemWebVersion451OrGreater)
			{
				return this._httpResponse.ClientDisconnectedToken;
			}
			this._callCancelledSource = new CancellationTokenSource();
			this._connectionCheckTimer = new Timer(DisconnectWatcher.ConnectionTimerCallback, this, TimeSpan.FromSeconds(10.0), TimeSpan.FromSeconds(10.0));
			return this._callCancelledSource.Token;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000CEEE File Offset: 0x0000B0EE
		public void Dispose()
		{
			this.UnbindDisconnectNotification();
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000CEF6 File Offset: 0x0000B0F6
		private void UnbindDisconnectNotification()
		{
			if (this._callCancelledSource != null)
			{
				this._callCancelledSource.Dispose();
			}
			if (this._connectionCheckTimer != null)
			{
				this._connectionCheckTimer.Dispose();
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000CF20 File Offset: 0x0000B120
		private static void CheckIsClientConnected(object obj)
		{
			DisconnectWatcher disconnectWatcher = (DisconnectWatcher)obj;
			if (!disconnectWatcher._httpResponse.IsClientConnected)
			{
				disconnectWatcher._connectionCheckTimer.Dispose();
				DisconnectWatcher.SetDisconnected(disconnectWatcher);
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000CF54 File Offset: 0x0000B154
		private static void SetDisconnected(object obj)
		{
			DisconnectWatcher disconnectWatcher = (DisconnectWatcher)obj;
			CancellationTokenSource callCancelledSource = disconnectWatcher._callCancelledSource;
			if (callCancelledSource == null)
			{
				return;
			}
			try
			{
				callCancelledSource.Cancel(false);
			}
			catch (ObjectDisposedException)
			{
			}
			catch (AggregateException ex)
			{
				DisconnectWatcher.Trace.WriteError(Resources.Trace_RequestDisconnectCallbackExceptions, ex);
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000CFB0 File Offset: 0x0000B1B0
		internal void OnFaulted()
		{
			DisconnectWatcher.SetDisconnected(this);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CFB8 File Offset: 0x0000B1B8
		private static bool CheckIsClientDisconnectedTokenAvailable()
		{
			Version version = new Version(7, 5);
			Version iisversion = HttpRuntime.IISVersion;
			return iisversion != null && iisversion >= version && HttpRuntime.UsingIntegratedPipeline;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000CFEC File Offset: 0x0000B1EC
		private static bool CheckIsSystemWebVersion451OrGreater()
		{
			Assembly assembly = typeof(HttpContextBase).Assembly;
			return assembly.GetType("System.Web.AspNetEventSource") != null;
		}

		// Token: 0x040000F7 RID: 247
		private const string TraceName = "Microsoft.Owin.Host.SystemWeb.DisconnectWatcher";

		// Token: 0x040000F8 RID: 248
		private static readonly ITrace Trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.DisconnectWatcher");

		// Token: 0x040000F9 RID: 249
		private static readonly TimerCallback ConnectionTimerCallback = new TimerCallback(DisconnectWatcher.CheckIsClientConnected);

		// Token: 0x040000FA RID: 250
		private static readonly bool IsSystemWebVersion451OrGreater = DisconnectWatcher.CheckIsSystemWebVersion451OrGreater();

		// Token: 0x040000FB RID: 251
		private static readonly bool IsClientDisconnectedTokenAvailable = DisconnectWatcher.CheckIsClientDisconnectedTokenAvailable();

		// Token: 0x040000FC RID: 252
		private readonly HttpResponseBase _httpResponse;

		// Token: 0x040000FD RID: 253
		private CancellationTokenSource _callCancelledSource;

		// Token: 0x040000FE RID: 254
		private IDisposable _connectionCheckTimer;
	}
}
