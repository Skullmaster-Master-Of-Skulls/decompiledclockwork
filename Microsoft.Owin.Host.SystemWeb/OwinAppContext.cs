using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Routing;
using Microsoft.Owin.Builder;
using Microsoft.Owin.Host.SystemWeb.CallEnvironment;
using Microsoft.Owin.Host.SystemWeb.DataProtection;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;
using Microsoft.Owin.Logging;
using Owin;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x02000026 RID: 38
	internal class OwinAppContext
	{
		// Token: 0x060001AB RID: 427 RVA: 0x0000AD84 File Offset: 0x00008F84
		public OwinAppContext()
		{
			this._trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.OwinAppContext");
			this.AppName = HostingEnvironment.SiteName + HostingEnvironment.ApplicationID;
			if (string.IsNullOrWhiteSpace(this.AppName))
			{
				this.AppName = Guid.NewGuid().ToString();
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001AC RID: 428 RVA: 0x0000ADE2 File Offset: 0x00008FE2
		// (set) Token: 0x060001AD RID: 429 RVA: 0x0000ADEA File Offset: 0x00008FEA
		internal IDictionary<string, object> Capabilities { get; private set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000ADF3 File Offset: 0x00008FF3
		// (set) Token: 0x060001AF RID: 431 RVA: 0x0000ADFB File Offset: 0x00008FFB
		internal bool WebSocketSupport { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000AE04 File Offset: 0x00009004
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x0000AE0C File Offset: 0x0000900C
		internal Func<IDictionary<string, object>, Task> AppFunc { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000AE15 File Offset: 0x00009015
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x0000AE1D File Offset: 0x0000901D
		internal string AppName { get; private set; }

		// Token: 0x060001B4 RID: 436 RVA: 0x0000AE28 File Offset: 0x00009028
		internal void Initialize(Action<IAppBuilder> startup)
		{
			this.Capabilities = new ConcurrentDictionary<string, object>();
			AppBuilder appBuilder = new AppBuilder();
			appBuilder.Properties["owin.Version"] = "1.0";
			appBuilder.Properties["host.TraceOutput"] = TraceTextWriter.Instance;
			appBuilder.Properties["host.AppName"] = this.AppName;
			appBuilder.Properties["host.OnAppDisposing"] = OwinApplication.ShutdownToken;
			appBuilder.Properties["host.ReferencedAssemblies"] = new ReferencedAssembliesWrapper();
			appBuilder.Properties["server.Capabilities"] = this.Capabilities;
			appBuilder.Properties["security.DataProtectionProvider"] = new MachineKeyDataProtectionProvider().ToOwinFunction();
			appBuilder.SetLoggerFactory(new DiagnosticsLoggerFactory());
			this.Capabilities["sendfile.Version"] = "1.0";
			CompilationSection compilationSection = (CompilationSection)ConfigurationManager.GetSection("system.web/compilation");
			bool debug = compilationSection.Debug;
			if (debug)
			{
				appBuilder.Properties["host.AppMode"] = "development";
			}
			this.DetectWebSocketSupportStageOne();
			try
			{
				startup(appBuilder);
			}
			catch (Exception ex)
			{
				this._trace.WriteError(Resources.Trace_EntryPointException, ex);
				throw;
			}
			this.AppFunc = (Func<IDictionary<string, object>, Task>)appBuilder.Build(typeof(Func<IDictionary<string, object>, Task>));
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000AF84 File Offset: 0x00009184
		public OwinCallContext CreateCallContext(RequestContext requestContext, string requestPathBase, string requestPath, AsyncCallback callback, object extraData)
		{
			this.DetectWebSocketSupportStageTwo(requestContext);
			return new OwinCallContext(this, requestContext, requestPathBase, requestPath, callback, extraData);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000AF9C File Offset: 0x0000919C
		private void DetectWebSocketSupportStageOne()
		{
			if (HttpRuntime.IISVersion != null && HttpRuntime.IISVersion.Major >= 8)
			{
				this.WebSocketSupport = true;
				this.Capabilities["websocket.Version"] = "1.0";
				return;
			}
			this._trace.Write(TraceEventType.Information, Resources.Trace_WebSocketsSupportNotDetected, new object[0]);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000B094 File Offset: 0x00009294
		private void DetectWebSocketSupportStageTwo(RequestContext requestContext)
		{
			object obj = null;
			if (this.WebSocketSupport)
			{
				LazyInitializer.EnsureInitialized<object>(ref obj, ref this._detectWebSocketSupportStageTwoExecuted, ref this._detectWebSocketSupportStageTwoLock, delegate
				{
					string text = requestContext.HttpContext.Request.ServerVariables["WEBSOCKET_VERSION"];
					if (string.IsNullOrEmpty(text))
					{
						this.Capabilities.Remove("websocket.Version");
						this.WebSocketSupport = false;
						this._trace.Write(TraceEventType.Information, Resources.Trace_WebSocketsSupportNotDetected, new object[0]);
					}
					else
					{
						this._trace.Write(TraceEventType.Information, Resources.Trace_WebSocketsSupportDetected, new object[0]);
					}
					return null;
				});
			}
		}

		// Token: 0x040000B3 RID: 179
		private const string TraceName = "Microsoft.Owin.Host.SystemWeb.OwinAppContext";

		// Token: 0x040000B4 RID: 180
		private readonly ITrace _trace;

		// Token: 0x040000B5 RID: 181
		private bool _detectWebSocketSupportStageTwoExecuted;

		// Token: 0x040000B6 RID: 182
		private object _detectWebSocketSupportStageTwoLock;
	}
}
