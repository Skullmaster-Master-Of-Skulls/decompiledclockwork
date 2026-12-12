using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.Remoting;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x02000286 RID: 646
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ApplicationManager : MarshalByRefObject
	{
		// Token: 0x06002123 RID: 8483 RVA: 0x0009148C File Offset: 0x0009048C
		internal ApplicationManager()
		{
			this._onRespondToPingWaitCallback = new WaitCallback(this.OnRespondToPingWaitCallback);
			AppDomain.CurrentDomain.UnhandledException += ApplicationManager.OnUnhandledException;
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x000914E2 File Offset: 0x000904E2
		internal static void RecordFatalException(Exception e)
		{
			ApplicationManager.RecordFatalException(AppDomain.CurrentDomain, e);
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x000914F0 File Offset: 0x000904F0
		internal static void RecordFatalException(AppDomain appDomain, Exception e)
		{
			if (Interlocked.CompareExchange<Exception>(ref ApplicationManager._fatalException, e, null) == null)
			{
				Misc.WriteUnhandledExceptionToEventLog(appDomain, e);
			}
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x00091514 File Offset: 0x00090514
		private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs eventArgs)
		{
			if (!eventArgs.IsTerminating)
			{
				return;
			}
			Exception ex = eventArgs.ExceptionObject as Exception;
			if (ex == null)
			{
				return;
			}
			AppDomain appDomain = sender as AppDomain;
			if (appDomain == null)
			{
				return;
			}
			ApplicationManager.RecordFatalException(appDomain, ex);
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x0009154C File Offset: 0x0009054C
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x00091550 File Offset: 0x00090550
		public static ApplicationManager GetApplicationManager()
		{
			if (ApplicationManager._theAppManager == null)
			{
				lock (ApplicationManager._applicationManagerStaticLock)
				{
					if (ApplicationManager._theAppManager == null)
					{
						if (HostingEnvironment.IsHosted)
						{
							ApplicationManager._theAppManager = HostingEnvironment.GetApplicationManager();
						}
						if (ApplicationManager._theAppManager == null)
						{
							ApplicationManager._theAppManager = new ApplicationManager();
						}
					}
				}
			}
			return ApplicationManager._theAppManager;
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x000915B8 File Offset: 0x000905B8
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public void Open()
		{
			Interlocked.Increment(ref this._openCount);
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x000915C6 File Offset: 0x000905C6
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public void Close()
		{
			if (Interlocked.Decrement(ref this._openCount) > 0)
			{
				return;
			}
			this.ShutdownAll();
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000915E0 File Offset: 0x000905E0
		private string CreateSimpleAppID(VirtualPath virtualPath, string physicalPath, string siteName)
		{
			string text = virtualPath.VirtualPathString + physicalPath;
			if (!string.IsNullOrEmpty(siteName))
			{
				text += siteName;
			}
			return text.GetHashCode().ToString("x", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x00091624 File Offset: 0x00090624
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public IRegisteredObject CreateObject(IApplicationHost appHost, Type type)
		{
			if (appHost == null)
			{
				throw new ArgumentNullException("appHost");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			string text = this.CreateSimpleAppID(VirtualPath.Create(appHost.GetVirtualPath()), appHost.GetPhysicalPath(), appHost.GetSiteName());
			return this.CreateObjectInternal(text, type, appHost, false);
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x00091675 File Offset: 0x00090675
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public IRegisteredObject CreateObject(string appId, Type type, string virtualPath, string physicalPath, bool failIfExists)
		{
			return this.CreateObject(appId, type, virtualPath, physicalPath, failIfExists, false);
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x00091688 File Offset: 0x00090688
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public IRegisteredObject CreateObject(string appId, Type type, string virtualPath, string physicalPath, bool failIfExists, bool throwOnError)
		{
			if (appId == null)
			{
				throw new ArgumentNullException("appId");
			}
			SimpleApplicationHost simpleApplicationHost = new SimpleApplicationHost(VirtualPath.CreateAbsolute(virtualPath), physicalPath);
			HostingEnvironmentParameters hostingEnvironmentParameters = null;
			if (throwOnError)
			{
				hostingEnvironmentParameters = new HostingEnvironmentParameters();
				hostingEnvironmentParameters.HostingFlags = HostingEnvironmentFlags.ThrowHostingInitErrors;
			}
			return this.CreateObjectInternal(appId, type, simpleApplicationHost, failIfExists, hostingEnvironmentParameters);
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x000916D0 File Offset: 0x000906D0
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		internal IRegisteredObject CreateObjectInternal(string appId, Type type, IApplicationHost appHost, bool failIfExists)
		{
			if (appId == null)
			{
				throw new ArgumentNullException("appId");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (appHost == null)
			{
				throw new ArgumentNullException("appHost");
			}
			return this.CreateObjectInternal(appId, type, appHost, failIfExists, null);
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x00091708 File Offset: 0x00090708
		internal IRegisteredObject CreateObjectInternal(string appId, Type type, IApplicationHost appHost, bool failIfExists, HostingEnvironmentParameters hostingParameters)
		{
			if (!typeof(IRegisteredObject).IsAssignableFrom(type))
			{
				throw new ArgumentException(SR.GetString("Not_IRegisteredObject", new object[] { type.FullName }), "type");
			}
			HostingEnvironment appDomainWithHostingEnvironment = this.GetAppDomainWithHostingEnvironment(appId, appHost, hostingParameters);
			ObjectHandle objectHandle = appDomainWithHostingEnvironment.CreateWellKnownObjectInstance(type, failIfExists);
			if (objectHandle == null)
			{
				return null;
			}
			return objectHandle.Unwrap() as IRegisteredObject;
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x00091772 File Offset: 0x00090772
		internal IRegisteredObject CreateObjectWithDefaultAppHostAndAppId(string physicalPath, string virtualPath, Type type, out string appId)
		{
			return this.CreateObjectWithDefaultAppHostAndAppId(physicalPath, VirtualPath.CreateNonRelative(virtualPath), type, out appId);
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x00091784 File Offset: 0x00090784
		internal IRegisteredObject CreateObjectWithDefaultAppHostAndAppId(string physicalPath, VirtualPath virtualPath, Type type, out string appId)
		{
			return this.CreateObjectWithDefaultAppHostAndAppId(physicalPath, virtualPath, type, false, new HostingEnvironmentParameters
			{
				HostingFlags = HostingEnvironmentFlags.DontCallAppInitialize
			}, out appId);
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x000917AC File Offset: 0x000907AC
		internal IRegisteredObject CreateObjectWithDefaultAppHostAndAppId(string physicalPath, VirtualPath virtualPath, Type type, bool failIfExists, HostingEnvironmentParameters hostingParameters, out string appId)
		{
			IApplicationHost applicationHost;
			if (physicalPath == null)
			{
				HttpRuntime.ForceStaticInit();
				ISAPIApplicationHost isapiapplicationHost = new ISAPIApplicationHost(virtualPath.VirtualPathString, null, true);
				applicationHost = isapiapplicationHost;
				appId = isapiapplicationHost.AppId;
				virtualPath = VirtualPath.Create(applicationHost.GetVirtualPath());
				physicalPath = FileUtil.FixUpPhysicalDirectory(applicationHost.GetPhysicalPath());
			}
			else
			{
				appId = this.CreateSimpleAppID(virtualPath, physicalPath, null);
				applicationHost = new SimpleApplicationHost(virtualPath, physicalPath);
			}
			string precompilationTargetPhysicalDirectory = hostingParameters.PrecompilationTargetPhysicalDirectory;
			if (precompilationTargetPhysicalDirectory != null)
			{
				BuildManager.VerifyUnrelatedSourceAndDest(physicalPath, precompilationTargetPhysicalDirectory);
				if (hostingParameters.ClientBuildManagerParameter != null && (hostingParameters.ClientBuildManagerParameter.PrecompilationFlags & PrecompilationFlags.Updatable) == PrecompilationFlags.Default)
				{
					appId += "_precompile";
				}
				else
				{
					appId += "_precompile_u";
				}
			}
			return this.CreateObjectInternal(appId, type, applicationHost, failIfExists, hostingParameters);
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x00091868 File Offset: 0x00090868
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public IRegisteredObject GetObject(string appId, Type type)
		{
			if (appId == null)
			{
				throw new ArgumentNullException("appId");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			HostingEnvironment hostingEnvironment = this.FindAppDomainWithHostingEnvironment(appId);
			if (hostingEnvironment == null)
			{
				return null;
			}
			ObjectHandle objectHandle = hostingEnvironment.FindWellKnownObject(type);
			if (objectHandle == null)
			{
				return null;
			}
			return objectHandle.Unwrap() as IRegisteredObject;
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x000918B8 File Offset: 0x000908B8
		internal void RemoveFromTableIfRuntimeExists(string appId, Type runtimeType)
		{
			if (appId == null)
			{
				throw new ArgumentNullException("appId");
			}
			if (runtimeType == null)
			{
				throw new ArgumentNullException("runtimeType");
			}
			HostingEnvironment hostingEnvironment = this.FindAppDomainWithHostingEnvironment(appId);
			if (hostingEnvironment == null)
			{
				return;
			}
			ObjectHandle objectHandle = hostingEnvironment.FindWellKnownObject(runtimeType);
			if (objectHandle != null)
			{
				this.HostingEnvironmentShutdownInitiated(appId, hostingEnvironment);
			}
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x00091900 File Offset: 0x00090900
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public void StopObject(string appId, Type type)
		{
			if (appId == null)
			{
				throw new ArgumentNullException("appId");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			HostingEnvironment hostingEnvironment = this.FindAppDomainWithHostingEnvironment(appId);
			if (hostingEnvironment != null)
			{
				hostingEnvironment.StopWellKnownObject(type);
			}
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x0009193C File Offset: 0x0009093C
		public bool IsIdle()
		{
			lock (this)
			{
				foreach (object obj in this._appDomains)
				{
					if (!((HostingEnvironment)((DictionaryEntry)obj).Value).IsIdle())
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x000919D0 File Offset: 0x000909D0
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public void ShutdownApplication(string appId)
		{
			if (appId == null)
			{
				throw new ArgumentNullException("appId");
			}
			HostingEnvironment hostingEnvironment = this.FindAppDomainWithHostingEnvironment(appId);
			if (hostingEnvironment != null)
			{
				hostingEnvironment.InitiateShutdownInternal();
			}
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x000919FC File Offset: 0x000909FC
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public void ShutdownAll()
		{
			this._shutdownInProgress = true;
			lock (this)
			{
				foreach (object obj in this._appDomains)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					this._appDomainsShutdowdIds.Append(string.Concat(new object[]
					{
						"SA:",
						dictionaryEntry.Key,
						":",
						DateTime.UtcNow.ToShortTimeString(),
						";"
					}));
					((HostingEnvironment)dictionaryEntry.Value).InitiateShutdownInternal();
				}
				this._appDomains = new Hashtable();
			}
			int num = 0;
			while (this._activeHostingEnvCount > 0 && num < 3000)
			{
				Thread.Sleep(100);
				num++;
			}
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x00091B04 File Offset: 0x00090B04
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public ApplicationInfo[] GetRunningApplications()
		{
			ArrayList arrayList = new ArrayList();
			lock (this)
			{
				foreach (object obj in this._appDomains)
				{
					arrayList.Add(((HostingEnvironment)((DictionaryEntry)obj).Value).GetApplicationInfo());
				}
			}
			int count = arrayList.Count;
			ApplicationInfo[] array = new ApplicationInfo[count];
			if (count > 0)
			{
				arrayList.CopyTo(array);
			}
			return array;
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x00091BB4 File Offset: 0x00090BB4
		internal AppDomainInfo[] GetAppDomainInfos()
		{
			ArrayList arrayList = new ArrayList();
			lock (this)
			{
				foreach (object obj in this._appDomains)
				{
					HostingEnvironment hostingEnvironment = (HostingEnvironment)((DictionaryEntry)obj).Value;
					IApplicationHost internalApplicationHost = hostingEnvironment.InternalApplicationHost;
					ApplicationInfo applicationInfo = hostingEnvironment.GetApplicationInfo();
					int num;
					if (internalApplicationHost != null)
					{
						try
						{
							num = int.Parse(internalApplicationHost.GetSiteID(), CultureInfo.InvariantCulture);
							goto IL_006A;
						}
						catch
						{
							num = 0;
							goto IL_006A;
						}
						goto IL_0067;
					}
					goto IL_0067;
					IL_006A:
					AppDomainInfo appDomainInfo = new AppDomainInfo(applicationInfo.ID, applicationInfo.VirtualPath, applicationInfo.PhysicalPath, num, hostingEnvironment.GetIdleValue());
					arrayList.Add(appDomainInfo);
					continue;
					IL_0067:
					num = 0;
					goto IL_006A;
				}
			}
			return (AppDomainInfo[])arrayList.ToArray(typeof(AppDomainInfo));
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x00091CBC File Offset: 0x00090CBC
		internal void Ping(IProcessPingCallback callback)
		{
			if (callback == null || this._pendingPingCallback != null)
			{
				return;
			}
			if (Interlocked.CompareExchange(ref this._pendingPingCallback, callback, null) == null)
			{
				ThreadPool.QueueUserWorkItem(this._onRespondToPingWaitCallback);
			}
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x00091CE5 File Offset: 0x00090CE5
		internal void OnRespondToPingWaitCallback(object state)
		{
			this.RespondToPingIfNeeded();
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x00091CF0 File Offset: 0x00090CF0
		internal void RespondToPingIfNeeded()
		{
			IProcessPingCallback processPingCallback = this._pendingPingCallback as IProcessPingCallback;
			if (processPingCallback != null && Interlocked.CompareExchange(ref this._pendingPingCallback, null, processPingCallback) == processPingCallback)
			{
				processPingCallback.Respond();
			}
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x00091D22 File Offset: 0x00090D22
		internal void HostingEnvironmentActivated(string appId)
		{
			Interlocked.Increment(ref this._activeHostingEnvCount);
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x00091D30 File Offset: 0x00090D30
		internal void HostingEnvironmentShutdownComplete(string appId, IApplicationHost appHost)
		{
			try
			{
				if (appHost != null)
				{
					MarshalByRefObject marshalByRefObject = appHost as MarshalByRefObject;
					if (marshalByRefObject != null)
					{
						RemotingServices.Disconnect(marshalByRefObject);
					}
				}
			}
			finally
			{
				Interlocked.Decrement(ref this._activeHostingEnvCount);
			}
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x00091D70 File Offset: 0x00090D70
		internal void HostingEnvironmentShutdownInitiated(string appId, HostingEnvironment env)
		{
			if (!this._shutdownInProgress)
			{
				lock (this)
				{
					if (!env.HasBeenRemovedFromAppManagerTable)
					{
						env.HasBeenRemovedFromAppManagerTable = true;
						this._appDomainsShutdowdIds.Append(string.Concat(new string[]
						{
							"SI:",
							appId,
							":",
							DateTime.UtcNow.ToShortTimeString(),
							";"
						}));
						this._appDomains.Remove(appId);
					}
				}
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x00091E08 File Offset: 0x00090E08
		internal int AppDomainsCount
		{
			get
			{
				int num = 0;
				lock (this)
				{
					num = this._appDomains.Count;
				}
				return num;
			}
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x00091E48 File Offset: 0x00090E48
		internal void ReduceAppDomainsCount(int limit)
		{
			while (this._appDomains.Count >= limit && !this._shutdownInProgress)
			{
				HostingEnvironment hostingEnvironment = null;
				lock (this)
				{
					foreach (object obj in this._appDomains)
					{
						HostingEnvironment hostingEnvironment2 = (HostingEnvironment)((DictionaryEntry)obj).Value;
						if (hostingEnvironment == null || hostingEnvironment2.LruScore < hostingEnvironment.LruScore)
						{
							hostingEnvironment = hostingEnvironment2;
						}
					}
				}
				if (hostingEnvironment == null)
				{
					return;
				}
				hostingEnvironment.InitiateShutdownInternal();
			}
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x00091F08 File Offset: 0x00090F08
		internal ObjectHandle CreateInstanceInNewWorkerAppDomain(Type type, string appId, VirtualPath virtualPath, string physicalPath)
		{
			IApplicationHost applicationHost = new SimpleApplicationHost(virtualPath, physicalPath);
			HostingEnvironment hostingEnvironment = this.CreateAppDomainWithHostingEnvironmentAndReportErrors(appId, applicationHost, new HostingEnvironmentParameters
			{
				HostingFlags = HostingEnvironmentFlags.HideFromAppManager
			});
			return hostingEnvironment.CreateInstance(type);
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x00091F3C File Offset: 0x00090F3C
		private HostingEnvironment FindAppDomainWithHostingEnvironment(string appId)
		{
			HostingEnvironment hostingEnvironment = null;
			lock (this)
			{
				hostingEnvironment = this._appDomains[appId] as HostingEnvironment;
			}
			return hostingEnvironment;
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x00091F80 File Offset: 0x00090F80
		private HostingEnvironment GetAppDomainWithHostingEnvironment(string appId, IApplicationHost appHost, HostingEnvironmentParameters hostingParameters)
		{
			HostingEnvironment hostingEnvironment = null;
			lock (this)
			{
				hostingEnvironment = this._appDomains[appId] as HostingEnvironment;
				if (hostingEnvironment != null)
				{
					try
					{
						hostingEnvironment.IsUnloaded();
					}
					catch (AppDomainUnloadedException)
					{
						hostingEnvironment = null;
						this._appDomainsShutdowdIds.Append(string.Concat(new string[]
						{
							"Un:",
							appId,
							":",
							DateTime.UtcNow.ToShortTimeString(),
							";"
						}));
					}
				}
				if (hostingEnvironment == null)
				{
					hostingEnvironment = this.CreateAppDomainWithHostingEnvironmentAndReportErrors(appId, appHost, hostingParameters);
					this._appDomains[appId] = hostingEnvironment;
				}
			}
			return hostingEnvironment;
		}

		// Token: 0x06002147 RID: 8519 RVA: 0x00092040 File Offset: 0x00091040
		private HostingEnvironment CreateAppDomainWithHostingEnvironmentAndReportErrors(string appId, IApplicationHost appHost, HostingEnvironmentParameters hostingParameters)
		{
			HostingEnvironment hostingEnvironment;
			try
			{
				hostingEnvironment = this.CreateAppDomainWithHostingEnvironment(appId, appHost, hostingParameters);
			}
			catch (Exception ex)
			{
				Misc.ReportUnhandledException(ex, new string[]
				{
					SR.GetString("Failed_to_initialize_AppDomain"),
					appId
				});
				throw;
			}
			return hostingEnvironment;
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x0009208C File Offset: 0x0009108C
		private HostingEnvironment CreateAppDomainWithHostingEnvironment(string appId, IApplicationHost appHost, HostingEnvironmentParameters hostingParameters)
		{
			string text = appHost.GetPhysicalPath();
			if (!StringUtil.StringEndsWith(text, Path.DirectorySeparatorChar))
			{
				text += Path.DirectorySeparatorChar;
			}
			string text2 = ApplicationManager.ConstructAppDomainId(appId);
			string text3 = StringUtil.GetStringHashCode(appId.ToLower(CultureInfo.InvariantCulture) + text.ToLower(CultureInfo.InvariantCulture)).ToString("x", CultureInfo.InvariantCulture);
			VirtualPath virtualPath = VirtualPath.Create(appHost.GetVirtualPath());
			IDictionary dictionary = new Hashtable(20);
			AppDomainSetup appDomainSetup = new AppDomainSetup();
			ApplicationManager.PopulateDomainBindings(text2, appId, text3, text, virtualPath, appDomainSetup, dictionary);
			AppDomain appDomain = null;
			Exception ex = null;
			try
			{
				appDomain = AppDomain.CreateDomain(text2, ApplicationManager.GetDefaultDomainIdentity(), appDomainSetup);
				foreach (object obj in dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					appDomain.SetData((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			if (appDomain == null)
			{
				throw new SystemException(SR.GetString("Cannot_create_AppDomain"), ex);
			}
			Type typeFromHandle = typeof(HostingEnvironment);
			string fullName = typeFromHandle.Module.Assembly.FullName;
			string fullName2 = typeFromHandle.FullName;
			ObjectHandle objectHandle = null;
			ImpersonationContext impersonationContext = null;
			IntPtr intPtr = IntPtr.Zero;
			int num = 10;
			int i = 0;
			while (i < num)
			{
				try
				{
					intPtr = appHost.GetConfigToken();
					break;
				}
				catch (InvalidOperationException)
				{
					i++;
					Thread.Sleep(250);
				}
			}
			if (intPtr != IntPtr.Zero)
			{
				try
				{
					impersonationContext = new ImpersonationContext(intPtr);
				}
				catch
				{
				}
				finally
				{
					UnsafeNativeMethods.CloseHandle(intPtr);
				}
			}
			try
			{
				objectHandle = appDomain.CreateInstance(fullName, fullName2);
			}
			finally
			{
				if (impersonationContext != null)
				{
					impersonationContext.Undo();
				}
				if (objectHandle == null)
				{
					AppDomain.Unload(appDomain);
				}
			}
			HostingEnvironment hostingEnvironment = ((objectHandle != null) ? (objectHandle.Unwrap() as HostingEnvironment) : null);
			if (hostingEnvironment == null)
			{
				throw new SystemException(SR.GetString("Cannot_create_HostEnv"));
			}
			bool wasLaunchedFromDevelopmentEnvironment = ApplicationManager.EnvironmentInfo.WasLaunchedFromDevelopmentEnvironment;
			IConfigMapPathFactory configMapPathFactory = appHost.GetConfigMapPathFactory();
			hostingEnvironment.Initialize(this, appHost, configMapPathFactory, hostingParameters);
			if (wasLaunchedFromDevelopmentEnvironment)
			{
				appDomain.DoCallBack(new CrossAppDomainDelegate(ApplicationManager.SetAppDomainAdditionalData));
			}
			return hostingEnvironment;
		}

		// Token: 0x06002149 RID: 8521 RVA: 0x00092308 File Offset: 0x00091308
		private static void SetAppDomainAdditionalData()
		{
			try
			{
				CachedPathData machinePathData = CachedPathData.GetMachinePathData();
				if (machinePathData != null && machinePathData.ConfigRecord != null)
				{
					DeploymentSection deploymentSection = machinePathData.ConfigRecord.GetSection("system.web/deployment") as DeploymentSection;
					if (deploymentSection != null && !deploymentSection.Retail)
					{
						AppDomain.CurrentDomain.SetData(".devEnvironment", true);
						AppDomain.CurrentDomain.SetData("ALLOW_LOCALDB_IN_PARTIAL_TRUST", true);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x00092388 File Offset: 0x00091388
		private static void PopulateDomainBindings(string domainId, string appId, string appName, string appPath, VirtualPath appVPath, AppDomainSetup setup, IDictionary dict)
		{
			setup.PrivateBinPathProbe = "*";
			setup.ShadowCopyFiles = "true";
			setup.ApplicationBase = appPath;
			setup.ApplicationName = appName;
			setup.ConfigurationFile = "web.config";
			setup.DisallowCodeDownload = true;
			dict.Add(".appDomain", "*");
			dict.Add(".appId", appId);
			dict.Add(".appPath", appPath);
			dict.Add(".appVPath", appVPath.VirtualPathString);
			dict.Add(".domainId", domainId);
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x0009241C File Offset: 0x0009141C
		private static Evidence GetDefaultDomainIdentity()
		{
			Evidence evidence = new Evidence();
			bool flag = false;
			bool flag2 = false;
			IEnumerator enumerator = AppDomain.CurrentDomain.Evidence.GetHostEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is Zone)
				{
					flag = true;
				}
				if (enumerator.Current is Url)
				{
					flag2 = true;
				}
				evidence.AddHost(enumerator.Current);
			}
			enumerator = AppDomain.CurrentDomain.Evidence.GetAssemblyEnumerator();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				evidence.AddAssembly(obj);
			}
			if (!flag)
			{
				evidence.AddHost(new Zone(SecurityZone.MyComputer));
			}
			if (!flag2)
			{
				evidence.AddHost(new Url("ms-internal-microsoft-asp-net-webhost-20"));
			}
			return evidence;
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x000924C0 File Offset: 0x000914C0
		private static string ConstructAppDomainId(string id)
		{
			int num = 0;
			lock (ApplicationManager.s_domainCountLock)
			{
				num = ++ApplicationManager.s_domainCount;
			}
			return string.Concat(new string[]
			{
				id,
				"-",
				num.ToString(NumberFormatInfo.InvariantInfo),
				"-",
				DateTime.UtcNow.ToFileTime().ToString()
			});
		}

		// Token: 0x04001AF3 RID: 6899
		private static object _applicationManagerStaticLock = new object();

		// Token: 0x04001AF4 RID: 6900
		private int _openCount;

		// Token: 0x04001AF5 RID: 6901
		private bool _shutdownInProgress;

		// Token: 0x04001AF6 RID: 6902
		private Hashtable _appDomains = new Hashtable(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04001AF7 RID: 6903
		private int _activeHostingEnvCount;

		// Token: 0x04001AF8 RID: 6904
		private object _pendingPingCallback;

		// Token: 0x04001AF9 RID: 6905
		private WaitCallback _onRespondToPingWaitCallback;

		// Token: 0x04001AFA RID: 6906
		private static ApplicationManager _theAppManager;

		// Token: 0x04001AFB RID: 6907
		private StringBuilder _appDomainsShutdowdIds = new StringBuilder();

		// Token: 0x04001AFC RID: 6908
		private static Exception _fatalException = null;

		// Token: 0x04001AFD RID: 6909
		private static int s_domainCount = 0;

		// Token: 0x04001AFE RID: 6910
		private static object s_domainCountLock = new object();

		// Token: 0x02000287 RID: 647
		private static class EnvironmentInfo
		{
			// Token: 0x0600214E RID: 8526 RVA: 0x00092570 File Offset: 0x00091570
			private static bool GetWasLaunchedFromDevelopmentEnvironmentValue()
			{
				bool flag;
				try
				{
					string environmentVariable = Environment.GetEnvironmentVariable("DEV_ENVIRONMENT", EnvironmentVariableTarget.Process);
					flag = string.Equals(environmentVariable, "1", StringComparison.Ordinal);
				}
				catch
				{
					flag = false;
				}
				return flag;
			}

			// Token: 0x04001AFF RID: 6911
			public static readonly bool WasLaunchedFromDevelopmentEnvironment = ApplicationManager.EnvironmentInfo.GetWasLaunchedFromDevelopmentEnvironmentValue();
		}
	}
}
