using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Threading;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	/// <summary>Represents a process host.</summary>
	// Token: 0x020007E1 RID: 2017
	public sealed class ProcessHost : MarshalByRefObject, IProcessHost, IProcessHostLite, ICustomRuntimeManager, IAdphManager, IPphManager, IProcessHostIdleAndHealthCheck, IProcessSuspendListener, IApplicationPreloadManager
	{
		// Token: 0x17001B80 RID: 7040
		// (get) Token: 0x0600604D RID: 24653 RVA: 0x0014C344 File Offset: 0x0014A544
		private ProtocolsSection ProtocolsConfig
		{
			get
			{
				if (this._protocolsConfig == null)
				{
					lock (this)
					{
						if (this._protocolsConfig == null)
						{
							if (HttpConfigurationSystem.IsSet)
							{
								this._protocolsConfig = RuntimeConfig.GetRootWebConfig().Protocols;
							}
							else
							{
								Configuration configuration = WebConfigurationManager.OpenWebConfiguration(null);
								this._protocolsConfig = (ProtocolsSection)configuration.GetSection("system.web/protocols");
							}
						}
					}
				}
				return this._protocolsConfig;
			}
		}

		// Token: 0x0600604E RID: 24654 RVA: 0x0014C3C8 File Offset: 0x0014A5C8
		private ProcessHost(IProcessHostSupportFunctions functions)
		{
			try
			{
				this._functions = functions;
				HostingEnvironment.SupportFunctions = functions;
				this._appManager = ApplicationManager.GetApplicationManager();
				int num = (int)Misc.GetAspNetRegValue(null, "MaxPreloadConcurrency", 0);
				if (num > 0)
				{
					this._preloadingThrottle = new Semaphore(num, num);
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Cant_Create_Process_Host") });
				}
				throw;
			}
		}

		// Token: 0x0600604F RID: 24655 RVA: 0x0014C480 File Offset: 0x0014A680
		private Type ValidateAndGetType(ProtocolElement element, string typeName, Type assignableType, string elementPropertyName)
		{
			Type type;
			try
			{
				type = Type.GetType(typeName, true);
			}
			catch (Exception ex)
			{
				string text = string.Empty;
				int num = 0;
				if (element != null && element.ElementInformation != null)
				{
					PropertyInformation propertyInformation = element.ElementInformation.Properties[elementPropertyName];
					if (propertyInformation != null)
					{
						text = propertyInformation.Source;
						num = propertyInformation.LineNumber;
					}
				}
				throw new ConfigurationErrorsException(ex.Message, ex, text, num);
			}
			ConfigUtil.CheckAssignableType(assignableType, type, element, elementPropertyName);
			return type;
		}

		// Token: 0x06006050 RID: 24656 RVA: 0x0014C500 File Offset: 0x0014A700
		private Type GetAppDomainProtocolHandlerType(string protocolId)
		{
			Type type = null;
			try
			{
				ProtocolElement protocolElement = this.ProtocolsConfig.Protocols[protocolId];
				if (protocolElement == null)
				{
					throw new ArgumentException(SR.GetString("Unknown_protocol_id", new object[] { protocolId }));
				}
				type = this.ValidateAndGetType(protocolElement, protocolElement.AppDomainHandlerType, typeof(AppDomainProtocolHandler), "AppDomainHandlerType");
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Invalid_AppDomain_Prot_Type") });
				}
			}
			return type;
		}

		/// <summary>Gives the process host an infinite lifetime by preventing a lease from being created.</summary>
		/// <returns>Returns a <see langword="null" /> value to indicate that the lease never expires. </returns>
		// Token: 0x06006051 RID: 24657 RVA: 0x0000298D File Offset: 0x00000B8D
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06006052 RID: 24658 RVA: 0x0014C5A8 File Offset: 0x0014A7A8
		internal static ProcessHost GetProcessHost(IProcessHostSupportFunctions functions)
		{
			if (ProcessHost._theProcessHost == null)
			{
				object processHostStaticLock = ProcessHost._processHostStaticLock;
				lock (processHostStaticLock)
				{
					if (ProcessHost._theProcessHost == null)
					{
						ProcessHost._theProcessHost = new ProcessHost(functions);
					}
				}
			}
			return ProcessHost._theProcessHost;
		}

		// Token: 0x17001B81 RID: 7041
		// (get) Token: 0x06006053 RID: 24659 RVA: 0x0014C600 File Offset: 0x0014A800
		internal static ProcessHost DefaultHost
		{
			get
			{
				return ProcessHost._theProcessHost;
			}
		}

		// Token: 0x17001B82 RID: 7042
		// (get) Token: 0x06006054 RID: 24660 RVA: 0x0014C607 File Offset: 0x0014A807
		internal IProcessHostSupportFunctions SupportFunctions
		{
			get
			{
				return this._functions;
			}
		}

		/// <summary>Starts a process protocol listener channel.</summary>
		/// <param name="protocolId">The protocol ID.</param>
		/// <param name="listenerChannelCallback">The protocol listener channel callback.</param>
		// Token: 0x06006055 RID: 24661 RVA: 0x0014C610 File Offset: 0x0014A810
		public void StartProcessProtocolListenerChannel(string protocolId, IListenerChannelCallback listenerChannelCallback)
		{
			try
			{
				if (protocolId == null)
				{
					throw new ArgumentNullException("protocolId");
				}
				ProtocolElement protocolElement = this.ProtocolsConfig.Protocols[protocolId];
				if (protocolElement == null)
				{
					throw new ArgumentException(SR.GetString("Unknown_protocol_id", new object[] { protocolId }));
				}
				ProcessProtocolHandler processProtocolHandler = null;
				Type type = this.ValidateAndGetType(protocolElement, protocolElement.ProcessHandlerType, typeof(ProcessProtocolHandler), "ProcessHandlerType");
				lock (this)
				{
					processProtocolHandler = this._protocolHandlers[protocolId] as ProcessProtocolHandler;
					if (processProtocolHandler == null)
					{
						processProtocolHandler = (ProcessProtocolHandler)Activator.CreateInstance(type);
						this._protocolHandlers[protocolId] = processProtocolHandler;
					}
				}
				if (processProtocolHandler != null)
				{
					processProtocolHandler.StartListenerChannel(listenerChannelCallback, this);
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Invalid_Process_Prot_Type") });
				}
				throw;
			}
		}

		/// <summary>Stops a protocol listener channel.</summary>
		/// <param name="protocolId">The protocol ID.</param>
		/// <param name="listenerChannelId">The protocol listener channel callback.</param>
		/// <param name="immediate">Whether to stop the protocol listener channel immediately.</param>
		// Token: 0x06006056 RID: 24662 RVA: 0x0014C72C File Offset: 0x0014A92C
		public void StopProcessProtocolListenerChannel(string protocolId, int listenerChannelId, bool immediate)
		{
			try
			{
				if (protocolId == null)
				{
					throw new ArgumentNullException("protocolId");
				}
				ProcessProtocolHandler processProtocolHandler = null;
				lock (this)
				{
					processProtocolHandler = this._protocolHandlers[protocolId] as ProcessProtocolHandler;
				}
				if (processProtocolHandler != null)
				{
					processProtocolHandler.StopListenerChannel(listenerChannelId, immediate);
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_Stop_Listener_Channel") });
				}
				throw;
			}
		}

		/// <summary>Stops a process protocol.</summary>
		/// <param name="protocolId">The protocol ID.</param>
		/// <param name="immediate">Whether to stop the protocol immediately.</param>
		// Token: 0x06006057 RID: 24663 RVA: 0x0014C7DC File Offset: 0x0014A9DC
		public void StopProcessProtocol(string protocolId, bool immediate)
		{
			try
			{
				if (protocolId == null)
				{
					throw new ArgumentNullException("protocolId");
				}
				ProcessProtocolHandler processProtocolHandler = null;
				lock (this)
				{
					processProtocolHandler = this._protocolHandlers[protocolId] as ProcessProtocolHandler;
					if (processProtocolHandler != null)
					{
						this._protocolHandlers.Remove(protocolId);
					}
				}
				if (processProtocolHandler != null)
				{
					processProtocolHandler.StopProtocol(immediate);
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_Stop_Process_Prot") });
				}
				throw;
			}
		}

		/// <summary>Starts an application domain protocol listener channel.</summary>
		/// <param name="appId">The application ID.</param>
		/// <param name="protocolId">The protocol ID.</param>
		/// <param name="listenerChannelCallback">The protocol listener channel callback.</param>
		// Token: 0x06006058 RID: 24664 RVA: 0x0014C898 File Offset: 0x0014AA98
		public void StartAppDomainProtocolListenerChannel(string appId, string protocolId, IListenerChannelCallback listenerChannelCallback)
		{
			try
			{
				if (appId == null)
				{
					throw new ArgumentNullException("appId");
				}
				if (protocolId == null)
				{
					throw new ArgumentNullException("protocolId");
				}
				ISAPIApplicationHost isapiapplicationHost = this.CreateAppHost(appId, null);
				Type appDomainProtocolHandlerType = this.GetAppDomainProtocolHandlerType(protocolId);
				LockableAppDomainContext lockableAppDomainContext = this._appManager.GetLockableAppDomainContext(appId);
				LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
				lock (lockableAppDomainContext2)
				{
					HostingEnvironmentParameters hostingEnvironmentParameters = new HostingEnvironmentParameters();
					hostingEnvironmentParameters.HostingFlags = HostingEnvironmentFlags.ThrowHostingInitErrors;
					this.PreloadApplicationIfRequired(appId, isapiapplicationHost, hostingEnvironmentParameters, lockableAppDomainContext);
					AppDomainProtocolHandler appDomainProtocolHandler = (AppDomainProtocolHandler)this._appManager.CreateObjectInternal(appId, appDomainProtocolHandlerType, isapiapplicationHost, false, hostingEnvironmentParameters);
					ListenerAdapterDispatchShim listenerAdapterDispatchShim = (ListenerAdapterDispatchShim)this._appManager.CreateObjectInternal(appId, typeof(ListenerAdapterDispatchShim), isapiapplicationHost, false, hostingEnvironmentParameters);
					if (listenerAdapterDispatchShim == null)
					{
						throw new HttpException(SR.GetString("Failure_Create_Listener_Shim"));
					}
					listenerAdapterDispatchShim.StartListenerChannel(appDomainProtocolHandler, listenerChannelCallback);
					((IRegisteredObject)listenerAdapterDispatchShim).Stop(true);
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_Start_AppDomain_Listener") });
				}
				throw;
			}
		}

		/// <summary>Stops an application domain protocol listener channel.</summary>
		/// <param name="appId">The application ID</param>
		/// <param name="protocolId">The protocol ID.</param>
		/// <param name="listenerChannelId">The protocol listener channel ID.</param>
		/// <param name="immediate">Whether to stop the protocol listener channel immediately.</param>
		// Token: 0x06006059 RID: 24665 RVA: 0x0014C9D4 File Offset: 0x0014ABD4
		public void StopAppDomainProtocolListenerChannel(string appId, string protocolId, int listenerChannelId, bool immediate)
		{
			try
			{
				if (appId == null)
				{
					throw new ArgumentNullException("appId");
				}
				if (protocolId == null)
				{
					throw new ArgumentNullException("protocolId");
				}
				Type appDomainProtocolHandlerType = this.GetAppDomainProtocolHandlerType(protocolId);
				AppDomainProtocolHandler appDomainProtocolHandler = null;
				LockableAppDomainContext lockableAppDomainContext = this._appManager.GetLockableAppDomainContext(appId);
				LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
				lock (lockableAppDomainContext2)
				{
					appDomainProtocolHandler = (AppDomainProtocolHandler)this._appManager.GetObject(appId, appDomainProtocolHandlerType);
				}
				if (appDomainProtocolHandler != null)
				{
					appDomainProtocolHandler.StopListenerChannel(listenerChannelId, immediate);
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_Stop_AppDomain_Listener") });
				}
				throw;
			}
		}

		/// <summary>Stops an application domain protocol listener channel.</summary>
		/// <param name="appId">The application ID.</param>
		/// <param name="protocolId">The protocol ID.</param>
		/// <param name="immediate">Whether to stop the protocol immediately.</param>
		// Token: 0x0600605A RID: 24666 RVA: 0x0014CAAC File Offset: 0x0014ACAC
		public void StopAppDomainProtocol(string appId, string protocolId, bool immediate)
		{
			try
			{
				if (appId == null)
				{
					throw new ArgumentNullException("appId");
				}
				if (protocolId == null)
				{
					throw new ArgumentNullException("protocolId");
				}
				Type appDomainProtocolHandlerType = this.GetAppDomainProtocolHandlerType(protocolId);
				AppDomainProtocolHandler appDomainProtocolHandler = null;
				LockableAppDomainContext lockableAppDomainContext = this._appManager.GetLockableAppDomainContext(appId);
				LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
				lock (lockableAppDomainContext2)
				{
					appDomainProtocolHandler = (AppDomainProtocolHandler)this._appManager.GetObject(appId, appDomainProtocolHandlerType);
				}
				if (appDomainProtocolHandler != null)
				{
					appDomainProtocolHandler.StopProtocol(immediate);
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_Stop_AppDomain_Protocol") });
				}
				throw;
			}
		}

		/// <summary>Starts the specified application.</summary>
		/// <param name="appId">The application ID.</param>
		/// <param name="appPath">The virtual path to the application.</param>
		/// <param name="runtimeInterface">A runtime manager interface.</param>
		// Token: 0x0600605B RID: 24667 RVA: 0x0014CB80 File Offset: 0x0014AD80
		public void StartApplication(string appId, string appPath, out object runtimeInterface)
		{
			try
			{
				if (appId == null)
				{
					throw new ArgumentNullException("appId");
				}
				if (appPath == null)
				{
					throw new ArgumentNullException("appPath");
				}
				runtimeInterface = null;
				PipelineRuntime pipelineRuntime = null;
				if (appPath[0] == '.')
				{
					FileInfo fileInfo = new FileInfo(appPath);
					appPath = fileInfo.FullName;
				}
				if (!StringUtil.StringEndsWith(appPath, '\\'))
				{
					appPath += "\\";
				}
				IApplicationHost applicationHost = this.CreateAppHost(appId, appPath);
				LockableAppDomainContext lockableAppDomainContext = this._appManager.GetLockableAppDomainContext(appId);
				LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
				lock (lockableAppDomainContext2)
				{
					this._appManager.RemoveFromTableIfRuntimeExists(appId, typeof(PipelineRuntime));
					this.PreloadApplicationIfRequired(appId, applicationHost, null, lockableAppDomainContext);
					try
					{
						pipelineRuntime = (PipelineRuntime)this._appManager.CreateObjectInternal(appId, typeof(PipelineRuntime), applicationHost, true, null);
					}
					catch (AppDomainUnloadedException)
					{
					}
					if (pipelineRuntime != null)
					{
						pipelineRuntime.SetThisAppDomainsIsapiAppId(appId);
						pipelineRuntime.StartProcessing();
						runtimeInterface = new ObjectHandle(pipelineRuntime);
					}
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_Start_Integrated_App") });
				}
				throw;
			}
		}

		/// <summary>Shuts down the specified application.</summary>
		/// <param name="appId">The unique identifier of the application to shut down.</param>
		// Token: 0x0600605C RID: 24668 RVA: 0x0014CCD8 File Offset: 0x0014AED8
		public void ShutdownApplication(string appId)
		{
			try
			{
				this._appManager.ShutdownApplication(appId);
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_Stop_Integrated_App") });
				}
				throw;
			}
		}

		/// <summary>Unloads the process host. </summary>
		// Token: 0x0600605D RID: 24669 RVA: 0x0014CD40 File Offset: 0x0014AF40
		public void Shutdown()
		{
			try
			{
				ArrayList arrayList = new ArrayList();
				lock (this)
				{
					foreach (object obj in this._protocolHandlers)
					{
						arrayList.Add(((DictionaryEntry)obj).Value);
					}
					this._protocolHandlers = new Hashtable();
				}
				foreach (object obj2 in arrayList)
				{
					ProcessProtocolHandler processProtocolHandler = (ProcessProtocolHandler)obj2;
					processProtocolHandler.StopProtocol(true);
				}
				this._appManager.ShutdownAll();
				while (Marshal.ReleaseComObject(this._functions) != 0)
				{
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[]
					{
						SR.GetString("Failure_Shutdown_ProcessHost"),
						ex.ToString()
					});
				}
				throw;
			}
		}

		// Token: 0x0600605E RID: 24670 RVA: 0x0014CE9C File Offset: 0x0014B09C
		IProcessResumeCallback IProcessSuspendListener.Suspend()
		{
			object resumeState = this._appManager.SuspendAllApplications();
			Action customRuntimeResumeCallback = this._customRuntimeManager.SuspendAllCustomRuntimes();
			IProcessResumeCallback processResumeCallback = new ProcessHost.SimpleProcessResumeCallbackDispatcher(delegate
			{
				this._appManager.ResumeAllApplications(resumeState);
				if (customRuntimeResumeCallback != null)
				{
					customRuntimeResumeCallback();
				}
			});
			GC.Collect();
			return processResumeCallback;
		}

		// Token: 0x0600605F RID: 24671 RVA: 0x0014CEF0 File Offset: 0x0014B0F0
		ICustomRuntimeRegistrationToken ICustomRuntimeManager.Register(ICustomRuntime customRuntime)
		{
			return this._customRuntimeManager.Register(customRuntime);
		}

		/// <summary>Provides access to an enumerable set of application domains. </summary>
		/// <param name="appDomainInfoEnum">Information about the application domains.</param>
		// Token: 0x06006060 RID: 24672 RVA: 0x0014CF00 File Offset: 0x0014B100
		public void EnumerateAppDomains(out IAppDomainInfoEnum appDomainInfoEnum)
		{
			try
			{
				ApplicationManager applicationManager = ApplicationManager.GetApplicationManager();
				AppDomainInfo[] appDomainInfos = applicationManager.GetAppDomainInfos();
				appDomainInfoEnum = new AppDomainInfoEnum(appDomainInfos);
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_AppDomain_Enum") });
				}
				throw;
			}
		}

		/// <summary>Gets the state of a process.</summary>
		/// <returns>
		///     <see langword="true" /> if the process host is idle; otherwise, <see langword="false" />.</returns>
		// Token: 0x06006061 RID: 24673 RVA: 0x0014CF70 File Offset: 0x0014B170
		public bool IsIdle()
		{
			bool flag = false;
			try
			{
				flag = this._appManager.IsIdle();
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_PMH_Idle") });
				}
				throw;
			}
			return flag;
		}

		/// <summary>Pings a process.</summary>
		/// <param name="callback">The callback to handle the ping response.</param>
		// Token: 0x06006062 RID: 24674 RVA: 0x0014CFD8 File Offset: 0x0014B1D8
		public void Ping(IProcessPingCallback callback)
		{
			try
			{
				if (callback != null)
				{
					this._appManager.Ping(callback);
				}
			}
			catch (Exception ex)
			{
				using (new ProcessImpersonationContext())
				{
					Misc.ReportUnhandledException(ex, new string[] { SR.GetString("Failure_PMH_Ping") });
				}
				throw;
			}
		}

		// Token: 0x06006063 RID: 24675 RVA: 0x0014D040 File Offset: 0x0014B240
		private ISAPIApplicationHost CreateAppHost(string appId, string appPath)
		{
			if (string.IsNullOrEmpty(appPath))
			{
				string text;
				string text2;
				string text3;
				string text4;
				this._functions.GetApplicationProperties(appId, out text, out text2, out text3, out text4);
				if (!StringUtil.StringEndsWith(text2, '\\'))
				{
					text2 += "\\";
				}
				appPath = text2;
			}
			return new ISAPIApplicationHost(appId, appPath, false, this._functions, null);
		}

		/// <summary>Creates a type that calls IIS 7.0 to get information that is required in order to preload an application.</summary>
		/// <param name="applicationPreloadUtil">The handle to an unmanaged interface in IIS 7.0 that ASP.NET calls to get information. </param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.Hosting.IApplicationPreloadUtil" /> instance that contains information for preloading the application is not <see langword="null" />. </exception>
		// Token: 0x06006064 RID: 24676 RVA: 0x0014D093 File Offset: 0x0014B293
		public void SetApplicationPreloadUtil(IApplicationPreloadUtil applicationPreloadUtil)
		{
			if (this._preloadUtil != null)
			{
				throw new InvalidOperationException(SR.GetString("Failure_ApplicationPreloadUtil_Already_Set"));
			}
			this._preloadUtil = applicationPreloadUtil;
		}

		/// <summary>Notifies ASP.NET that a particular application that is running on IIS 7.0 is configured to be preloaded.</summary>
		/// <param name="context">The application context. </param>
		/// <param name="appId">The unique ID of the application.</param>
		/// <param name="enabled">
		///       <see langword="true" /> to indicate the application should be preloaded; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Web.Hosting.IApplicationPreloadUtil" /> instance that contains information for preloading the application is <see langword="null" /> or empty.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="appId" /> is <see langword="null" /> or empty. </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="enabled" /> is set to <see langword="true" /> and the process host was not previously passed an <see cref="T:System.Web.Hosting.IApplicationPreloadUtil" /> interface to its <see cref="M:System.Web.Hosting.IApplicationPreloadManager.SetApplicationPreloadUtil(System.Web.Hosting.IApplicationPreloadUtil)" /> method</exception>
		// Token: 0x06006065 RID: 24677 RVA: 0x0014D0B4 File Offset: 0x0014B2B4
		public void SetApplicationPreloadState(string context, string appId, bool enabled)
		{
			if (string.IsNullOrEmpty(context))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("context");
			}
			if (string.IsNullOrEmpty(appId))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("appId");
			}
			if (enabled && this._preloadUtil == null)
			{
				throw new ArgumentException(SR.GetString("Invalid_Enabled_Preload_Parameter"), "enabled");
			}
			LockableAppDomainContext lockableAppDomainContext = this._appManager.GetLockableAppDomainContext(appId);
			LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
			lock (lockableAppDomainContext2)
			{
				lockableAppDomainContext.PreloadContext = context;
				if (enabled)
				{
					this.PreloadApplicationIfRequired(appId, null, null, lockableAppDomainContext);
				}
			}
		}

		// Token: 0x06006066 RID: 24678 RVA: 0x0014D150 File Offset: 0x0014B350
		internal static void PreloadApplicationIfNotShuttingdown(string appId, LockableAppDomainContext ac)
		{
			if (ProcessHost.DefaultHost != null && !UnsafeIISMethods.MgdIsAppPoolShuttingDown())
			{
				ThreadPool.QueueUserWorkItem(delegate(object o)
				{
					LockableAppDomainContext ac2 = ac;
					lock (ac2)
					{
						try
						{
							ProcessHost.DefaultHost.PreloadApplicationIfRequired(appId, null, null, ac);
						}
						catch (Exception ex)
						{
							ProcessHost.DefaultHost.ReportApplicationPreloadFailureWithAssert(ac.PreloadContext, -2147467259, Misc.FormatExceptionMessage(ex, new string[] { SR.GetString("Failure_Preload_Application_Initialization") }));
						}
					}
				});
			}
		}

		// Token: 0x06006067 RID: 24679 RVA: 0x0014D194 File Offset: 0x0014B394
		internal void PreloadApplicationIfRequired(string appId, IApplicationHost appHostParameter, HostingEnvironmentParameters hostingParameters, LockableAppDomainContext ac)
		{
			if (this._preloadUtil == null || ac.PreloadContext == null || ac.HostEnv != null)
			{
				return;
			}
			bool flag;
			string text;
			string[] array;
			this.GetApplicationPreloadInfoWithAssert(ac.PreloadContext, out flag, out text, out array);
			if (!flag || string.IsNullOrEmpty(text))
			{
				return;
			}
			if (this._preloadingThrottle != null)
			{
				this._preloadingThrottle.WaitOne();
			}
			try
			{
				IApplicationHost applicationHost;
				if (appHostParameter != null)
				{
					applicationHost = appHostParameter;
				}
				else
				{
					IApplicationHost applicationHost2 = this.CreateAppHost(appId, null);
					applicationHost = applicationHost2;
				}
				IApplicationHost applicationHost3 = applicationHost;
				PreloadHost preloadHost = (PreloadHost)this._appManager.CreateObjectInternal(appId, typeof(PreloadHost), applicationHost3, true, hostingParameters);
				Exception ex = preloadHost.InitializationException;
				if (ProcessHost.GetInnerMostException(ex) is IOException)
				{
					try
					{
						ac.RetryingPreload = true;
						ac.HostEnv.InitiateShutdownInternal();
					}
					finally
					{
						ac.RetryingPreload = false;
					}
					IApplicationHost applicationHost4;
					if (appHostParameter != null)
					{
						applicationHost4 = appHostParameter;
					}
					else
					{
						IApplicationHost applicationHost2 = this.CreateAppHost(appId, null);
						applicationHost4 = applicationHost2;
					}
					applicationHost3 = applicationHost4;
					preloadHost = (PreloadHost)this._appManager.CreateObjectInternal(appId, typeof(PreloadHost), applicationHost3, true, hostingParameters);
					ex = preloadHost.InitializationException;
				}
				if (ex != null)
				{
					this.ReportApplicationPreloadFailureWithAssert(ac.PreloadContext, -2147467259, Misc.FormatExceptionMessage(ex, new string[] { SR.GetString("Failure_Preload_Application_Initialization") }));
					throw ex;
				}
				try
				{
					preloadHost.CreateIProcessHostPreloadClientInstanceAndCallPreload(text, array);
				}
				catch (Exception ex2)
				{
					this.ReportApplicationPreloadFailureWithAssert(ac.PreloadContext, -2147467259, Misc.FormatExceptionMessage(ex2, new string[] { SR.GetString("Failure_Calling_Preload_Provider") }).ToString());
					throw;
				}
			}
			finally
			{
				if (this._preloadingThrottle != null)
				{
					this._preloadingThrottle.Release();
				}
			}
		}

		// Token: 0x06006068 RID: 24680 RVA: 0x0014D36C File Offset: 0x0014B56C
		private static Exception GetInnerMostException(Exception e)
		{
			if (e == null)
			{
				return null;
			}
			while (e.InnerException != null)
			{
				e = e.InnerException;
			}
			return e;
		}

		// Token: 0x06006069 RID: 24681 RVA: 0x0014D384 File Offset: 0x0014B584
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private void GetApplicationPreloadInfoWithAssert(string context, out bool enabled, out string startupObjType, out string[] parametersForStartupObj)
		{
			this._preloadUtil.GetApplicationPreloadInfo(context, out enabled, out startupObjType, out parametersForStartupObj);
		}

		// Token: 0x0600606A RID: 24682 RVA: 0x0014D396 File Offset: 0x0014B596
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private void ReportApplicationPreloadFailureWithAssert(string context, int errorCode, string errorMessage)
		{
			this._preloadUtil.ReportApplicationPreloadFailure(context, errorCode, errorMessage);
		}

		// Token: 0x0600606B RID: 24683 RVA: 0x0014D3A8 File Offset: 0x0014B5A8
		internal static ExceptionDispatchInfo GetExistingCustomLoaderFailureAndClear(string appId)
		{
			KeyValuePair<string, ExceptionDispatchInfo> customLoaderStartupError = ProcessHost._customLoaderStartupError;
			if (string.Equals(customLoaderStartupError.Key, appId, StringComparison.OrdinalIgnoreCase))
			{
				ProcessHost._customLoaderStartupError = default(KeyValuePair<string, ExceptionDispatchInfo>);
				return customLoaderStartupError.Value;
			}
			return null;
		}

		// Token: 0x0600606C RID: 24684 RVA: 0x0014D3DF File Offset: 0x0014B5DF
		private static void SetCustomLoaderFailure(string appId, ExceptionDispatchInfo error)
		{
			ProcessHost._customLoaderStartupError = new KeyValuePair<string, ExceptionDispatchInfo>(appId, error);
		}

		// Token: 0x0600606D RID: 24685 RVA: 0x0014D3F0 File Offset: 0x0014B5F0
		IObjectHandle IProcessHostLite.GetCustomLoader(string appId, string appConfigPath, out IProcessHostSupportFunctions supportFunctions, out AppDomain newlyCreatedAppDomain)
		{
			supportFunctions = null;
			newlyCreatedAppDomain = null;
			ProcessHost.CustomLoaderHelperFunctions customLoaderHelperFunctions = new ProcessHost.CustomLoaderHelperFunctions(this._functions, appId);
			string appVirtualPath = customLoaderHelperFunctions.AppVirtualPath;
			IObjectHandle objectHandle;
			try
			{
				string text = customLoaderHelperFunctions.MapPath("bin/AspNet.Loader.dll");
				if (!File.Exists(text))
				{
					objectHandle = null;
				}
				else
				{
					string appPhysicalPath = customLoaderHelperFunctions.AppPhysicalPath;
					string text2 = customLoaderHelperFunctions.MapPath("Web.config");
					bool flag = File.Exists(text2);
					supportFunctions = this._functions;
					objectHandle = CustomLoaderHelper.GetCustomLoader(customLoaderHelperFunctions, appConfigPath, flag ? text2 : null, text, out newlyCreatedAppDomain);
				}
			}
			catch (Exception ex)
			{
				ProcessHost.SetCustomLoaderFailure(appId, ExceptionDispatchInfo.Capture(ex));
				objectHandle = null;
			}
			return objectHandle;
		}

		// Token: 0x0600606E RID: 24686 RVA: 0x0014D494 File Offset: 0x0014B694
		void IProcessHostLite.ReportCustomLoaderError(string appId, int hr, AppDomain newlyCreatedAppDomain)
		{
			try
			{
				try
				{
					Marshal.ThrowExceptionForHR(hr);
				}
				finally
				{
					AppDomain.Unload(newlyCreatedAppDomain);
				}
			}
			catch (Exception ex)
			{
				ProcessHost.SetCustomLoaderFailure(appId, ExceptionDispatchInfo.Capture(ex));
			}
		}

		// Token: 0x0600606F RID: 24687 RVA: 0x0014D4E0 File Offset: 0x0014B6E0
		string IProcessHostLite.GetFullExceptionMessage(int hr, IntPtr pErrorInfo)
		{
			Exception exceptionForHR = Marshal.GetExceptionForHR(hr, (pErrorInfo != IntPtr.Zero) ? pErrorInfo : ((IntPtr)(-1)));
			if (exceptionForHR != null)
			{
				return exceptionForHR.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0400324B RID: 12875
		private static object _processHostStaticLock = new object();

		// Token: 0x0400324C RID: 12876
		private static ProcessHost _theProcessHost;

		// Token: 0x0400324D RID: 12877
		[ThreadStatic]
		private static KeyValuePair<string, ExceptionDispatchInfo> _customLoaderStartupError;

		// Token: 0x0400324E RID: 12878
		private readonly CustomRuntimeManager _customRuntimeManager = new CustomRuntimeManager();

		// Token: 0x0400324F RID: 12879
		private IProcessHostSupportFunctions _functions;

		// Token: 0x04003250 RID: 12880
		private ApplicationManager _appManager;

		// Token: 0x04003251 RID: 12881
		private ProtocolsSection _protocolsConfig;

		// Token: 0x04003252 RID: 12882
		private Hashtable _protocolHandlers = new Hashtable();

		// Token: 0x04003253 RID: 12883
		private IApplicationPreloadUtil _preloadUtil;

		// Token: 0x04003254 RID: 12884
		private Semaphore _preloadingThrottle;

		// Token: 0x02000A64 RID: 2660
		private sealed class SimpleProcessResumeCallbackDispatcher : IProcessResumeCallback
		{
			// Token: 0x06006EF3 RID: 28403 RVA: 0x0018AF7B File Offset: 0x0018917B
			public SimpleProcessResumeCallbackDispatcher(Action callback)
			{
				this._callback = callback;
			}

			// Token: 0x06006EF4 RID: 28404 RVA: 0x0018AF8A File Offset: 0x0018918A
			public void Resume()
			{
				this._callback();
			}

			// Token: 0x04003B88 RID: 15240
			private readonly Action _callback;
		}

		// Token: 0x02000A65 RID: 2661
		private sealed class CustomLoaderHelperFunctions : ICustomLoaderHelperFunctions
		{
			// Token: 0x06006EF5 RID: 28405 RVA: 0x0018AF98 File Offset: 0x00189198
			internal CustomLoaderHelperFunctions(IProcessHostSupportFunctions supportFunctions, string appId)
			{
				this._supportFunctions = supportFunctions;
				string text;
				string text2;
				string text3;
				string text4;
				this._supportFunctions.GetApplicationProperties(appId, out text, out text2, out text3, out text4);
				this.AppId = appId;
				this.AppVirtualPath = text;
				this.AppPhysicalPath = text2;
			}

			// Token: 0x17001E40 RID: 7744
			// (get) Token: 0x06006EF6 RID: 28406 RVA: 0x0018AFDB File Offset: 0x001891DB
			// (set) Token: 0x06006EF7 RID: 28407 RVA: 0x0018AFE3 File Offset: 0x001891E3
			public string AppId { get; private set; }

			// Token: 0x17001E41 RID: 7745
			// (get) Token: 0x06006EF8 RID: 28408 RVA: 0x0018AFEC File Offset: 0x001891EC
			// (set) Token: 0x06006EF9 RID: 28409 RVA: 0x0018AFF4 File Offset: 0x001891F4
			public string AppPhysicalPath { get; private set; }

			// Token: 0x17001E42 RID: 7746
			// (get) Token: 0x06006EFA RID: 28410 RVA: 0x0018AFFD File Offset: 0x001891FD
			// (set) Token: 0x06006EFB RID: 28411 RVA: 0x0018B005 File Offset: 0x00189205
			public string AppVirtualPath { get; private set; }

			// Token: 0x17001E43 RID: 7747
			// (get) Token: 0x06006EFC RID: 28412 RVA: 0x0018B00E File Offset: 0x0018920E
			public bool? CustomLoaderIsEnabled
			{
				get
				{
					return ProcessHost.CustomLoaderHelperFunctions._isEnabled;
				}
			}

			// Token: 0x06006EFD RID: 28413 RVA: 0x0018B018 File Offset: 0x00189218
			private static bool? GetIsEnabledValueFromRegistry()
			{
				bool? flag = null;
				try
				{
					int num = (int)Misc.GetAspNetRegValue(null, "CustomLoaderEnabled", -1);
					if (num == 1)
					{
						flag = new bool?(true);
					}
					else if (num == 0)
					{
						flag = new bool?(false);
					}
				}
				catch
				{
				}
				return flag;
			}

			// Token: 0x06006EFE RID: 28414 RVA: 0x0018B074 File Offset: 0x00189274
			public string GetTrustLevel(string appConfigMetabasePath)
			{
				object obj;
				int num = UnsafeIISMethods.MgdGetConfigProperty(appConfigMetabasePath, "system.web/trust", "level", out obj);
				Marshal.ThrowExceptionForHR(num);
				return (string)obj;
			}

			// Token: 0x06006EFF RID: 28415 RVA: 0x0018B0A0 File Offset: 0x001892A0
			public string MapPath(string relativePath)
			{
				return this._supportFunctions.MapPathInternal(this.AppId, this.AppVirtualPath, relativePath);
			}

			// Token: 0x04003B89 RID: 15241
			private static readonly bool? _isEnabled = ProcessHost.CustomLoaderHelperFunctions.GetIsEnabledValueFromRegistry();

			// Token: 0x04003B8A RID: 15242
			private readonly IProcessHostSupportFunctions _supportFunctions;
		}
	}
}
