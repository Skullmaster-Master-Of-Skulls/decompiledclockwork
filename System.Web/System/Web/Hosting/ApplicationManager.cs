using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Provider;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.Util;

namespace System.Web.Hosting
{
	/// <summary>Manages ASP.NET application domains for an ASP.NET hosting application.</summary>
	// Token: 0x020007A6 RID: 1958
	public sealed class ApplicationManager : MarshalByRefObject
	{
		// Token: 0x06005CC4 RID: 23748 RVA: 0x00140745 File Offset: 0x0013E945
		internal ApplicationManager()
		{
			this._onRespondToPingWaitCallback = new WaitCallback(this.OnRespondToPingWaitCallback);
			AppDomain.CurrentDomain.UnhandledException += ApplicationManager.OnUnhandledException;
		}

		// Token: 0x17001B16 RID: 6934
		// (get) Token: 0x06005CC5 RID: 23749 RVA: 0x00140785 File Offset: 0x0013E985
		internal bool ShutdownInProgress
		{
			get
			{
				return this._shutdownInProgress;
			}
		}

		// Token: 0x17001B17 RID: 6935
		// (get) Token: 0x06005CC6 RID: 23750 RVA: 0x0014078D File Offset: 0x0013E98D
		// (set) Token: 0x06005CC7 RID: 23751 RVA: 0x00140795 File Offset: 0x0013E995
		private bool FatalExceptionRecorded
		{
			get
			{
				return this._fatalExceptionRecorded;
			}
			set
			{
				this._fatalExceptionRecorded = value;
			}
		}

		// Token: 0x06005CC8 RID: 23752 RVA: 0x0014079E File Offset: 0x0013E99E
		internal static void RecordFatalException(Exception e)
		{
			ApplicationManager.RecordFatalException(AppDomain.CurrentDomain, e);
		}

		// Token: 0x06005CC9 RID: 23753 RVA: 0x001407AC File Offset: 0x0013E9AC
		internal static void RecordFatalException(AppDomain appDomain, Exception e)
		{
			if (Interlocked.CompareExchange<Exception>(ref ApplicationManager._fatalException, e, null) == null)
			{
				Misc.WriteUnhandledExceptionToEventLog(appDomain, e);
			}
		}

		// Token: 0x06005CCA RID: 23754 RVA: 0x001407D0 File Offset: 0x0013E9D0
		internal static void OnUnhandledException(object sender, UnhandledExceptionEventArgs eventArgs)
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
			ApplicationManager applicationManager = ApplicationManager.GetApplicationManager();
			if (AppDomain.CurrentDomain.IsDefaultAppDomain() && applicationManager.FatalExceptionRecorded)
			{
				return;
			}
			applicationManager.FatalExceptionRecorded = true;
			ApplicationManager.RecordFatalException(appDomain, ex);
		}

		/// <summary>Gives the application domain an infinite lifetime by preventing a lease from being created.</summary>
		/// <returns>Always <see langword="null" />.</returns>
		// Token: 0x06005CCB RID: 23755 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		/// <summary>Returns the single instance of the <see cref="T:System.Web.Hosting.ApplicationManager" /> object associated with this ASP.NET host process.</summary>
		/// <returns>The single instance of the <see cref="T:System.Web.Hosting.ApplicationManager" /> object associated with the ASP.NET host process that is running.</returns>
		// Token: 0x06005CCC RID: 23756 RVA: 0x0014082C File Offset: 0x0013EA2C
		public static ApplicationManager GetApplicationManager()
		{
			if (ApplicationManager._theAppManager == null)
			{
				object applicationManagerStaticLock = ApplicationManager._applicationManagerStaticLock;
				lock (applicationManagerStaticLock)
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

		/// <summary>Makes a thread-safe increment to the user reference count of the application manager instance.</summary>
		// Token: 0x06005CCD RID: 23757 RVA: 0x0014089C File Offset: 0x0013EA9C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public void Open()
		{
			Interlocked.Increment(ref this._openCount);
		}

		/// <summary>Shuts down all application domains.</summary>
		// Token: 0x06005CCE RID: 23758 RVA: 0x001408AA File Offset: 0x0013EAAA
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public void Close()
		{
			if (Interlocked.Decrement(ref this._openCount) > 0)
			{
				return;
			}
			this.ShutdownAll();
		}

		// Token: 0x06005CCF RID: 23759 RVA: 0x001408C4 File Offset: 0x0013EAC4
		private string CreateSimpleAppID(VirtualPath virtualPath, string physicalPath, string siteName)
		{
			string text = virtualPath.VirtualPathString + physicalPath;
			if (!string.IsNullOrEmpty(siteName))
			{
				text += siteName;
			}
			return text.GetHashCode().ToString("x", CultureInfo.InvariantCulture);
		}

		/// <summary>Creates an object for the specified application domain, based on type.</summary>
		/// <param name="appHost">An <see cref="T:System.Web.Hosting.IApplicationHost" /> object.</param>
		/// <param name="type">The type of the object to create.</param>
		/// <returns>A new object of the type specified in <paramref name="type" />.</returns>
		/// <exception cref="T:System.ArgumentException">A physical path for the application does not exist.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="appHost" /> is <see langword="null" />.- or -
		///         <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x06005CD0 RID: 23760 RVA: 0x00140908 File Offset: 0x0013EB08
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
			string text = this.CreateSimpleAppID(appHost);
			return this.CreateObjectInternal(text, type, appHost, false);
		}

		/// <summary>Creates an object for the specified application domain based on type, virtual and physical paths, and a Boolean value indicating failure behavior when an object of the specified type already exists.</summary>
		/// <param name="appId">The unique identifier for the application that owns the object.</param>
		/// <param name="type">The type of the object to create.</param>
		/// <param name="virtualPath">The virtual path to the application.</param>
		/// <param name="physicalPath">The physical path to the application.</param>
		/// <param name="failIfExists">
		///       <see langword="true" /> to throw an exception if an object of the specified type is currently registered; <see langword="false" /> to return the existing registered object of the specified type.</param>
		/// <returns>A new object of the specified <paramref name="type" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="physicalPath" /> is <see langword="null" />- or -
		///         <paramref name="physicalPath" /> is not a valid application path.- or -
		///         <paramref name="type" /> does not implement the <see cref="T:System.Web.Hosting.IRegisteredObject" /> interface.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="appID" /> is <see langword="null" />.- or -
		///         <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="failIfExists" /> is <see langword="true" /> and an object of the specified type is already registered.</exception>
		// Token: 0x06005CD1 RID: 23761 RVA: 0x00140949 File Offset: 0x0013EB49
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		public IRegisteredObject CreateObject(string appId, Type type, string virtualPath, string physicalPath, bool failIfExists)
		{
			return this.CreateObject(appId, type, virtualPath, physicalPath, failIfExists, false);
		}

		/// <summary>Creates an object for the specified application domain based on type, virtual and physical paths, a Boolean value indicating failure behavior when an object of the specified type already exists, and a Boolean value indicating whether hosting initialization error exceptions are thrown.</summary>
		/// <param name="appId">The unique identifier for the application that owns the object.</param>
		/// <param name="type">The type of the object to create.</param>
		/// <param name="virtualPath">The virtual path to the application.</param>
		/// <param name="physicalPath">The physical path to the application.</param>
		/// <param name="failIfExists">
		///       <see langword="true" /> to throw an exception if an object of the specified type is currently registered; <see langword="false" /> to return the existing registered object of the specified type.</param>
		/// <param name="throwOnError">
		///       <see langword="true" /> to throw exceptions for hosting initialization errors; <see langword="false" /> to not throw hosting initialization exceptions.</param>
		/// <returns>A new object of the specified <paramref name="type" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="physicalPath" /> is <see langword="null" />- or -
		///         <paramref name="physicalPath" /> is not a valid application path.- or -
		///         <paramref name="type" /> does not implement the <see cref="T:System.Web.Hosting.IRegisteredObject" /> interface.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="appID" /> is <see langword="null" />.- or -
		///         <paramref name="type" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="failIfExists" /> is <see langword="true" /> and an object of the specified type is already registered.</exception>
		// Token: 0x06005CD2 RID: 23762 RVA: 0x0014095C File Offset: 0x0013EB5C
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

		// Token: 0x06005CD3 RID: 23763 RVA: 0x001409A4 File Offset: 0x0013EBA4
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

		// Token: 0x06005CD4 RID: 23764 RVA: 0x001409E4 File Offset: 0x0013EBE4
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal IRegisteredObject CreateObjectInternal(string appId, Type type, IApplicationHost appHost, bool failIfExists, HostingEnvironmentParameters hostingParameters)
		{
			if (!typeof(IRegisteredObject).IsAssignableFrom(type))
			{
				throw new ArgumentException(SR.GetString("Not_IRegisteredObject", new object[] { type.FullName }), "type");
			}
			HostingEnvironment appDomainWithHostingEnvironment = this.GetAppDomainWithHostingEnvironment(appId, appHost, hostingParameters);
			ObjectHandle objectHandle = appDomainWithHostingEnvironment.CreateWellKnownObjectInstance(type.AssemblyQualifiedName, failIfExists);
			if (objectHandle == null)
			{
				return null;
			}
			return objectHandle.Unwrap() as IRegisteredObject;
		}

		// Token: 0x06005CD5 RID: 23765 RVA: 0x00140A51 File Offset: 0x0013EC51
		internal IRegisteredObject CreateObjectWithDefaultAppHostAndAppId(string physicalPath, string virtualPath, Type type, out string appId, out IApplicationHost appHost)
		{
			return this.CreateObjectWithDefaultAppHostAndAppId(physicalPath, VirtualPath.CreateNonRelative(virtualPath), type, out appId, out appHost);
		}

		// Token: 0x06005CD6 RID: 23766 RVA: 0x00140A68 File Offset: 0x0013EC68
		internal IRegisteredObject CreateObjectWithDefaultAppHostAndAppId(string physicalPath, VirtualPath virtualPath, Type type, out string appId, out IApplicationHost appHost)
		{
			return this.CreateObjectWithDefaultAppHostAndAppId(physicalPath, virtualPath, type, false, new HostingEnvironmentParameters
			{
				HostingFlags = HostingEnvironmentFlags.DontCallAppInitialize
			}, out appId, out appHost);
		}

		// Token: 0x06005CD7 RID: 23767 RVA: 0x00140A94 File Offset: 0x0013EC94
		internal IRegisteredObject CreateObjectWithDefaultAppHostAndAppId(string physicalPath, VirtualPath virtualPath, Type type, bool failIfExists, HostingEnvironmentParameters hostingParameters, out string appId, out IApplicationHost appHost)
		{
			if (physicalPath == null)
			{
				HttpRuntime.ForceStaticInit();
				ISAPIApplicationHost isapiapplicationHost = new ISAPIApplicationHost(virtualPath.VirtualPathString, null, true, null, hostingParameters.IISExpressVersion);
				appHost = isapiapplicationHost;
				appId = isapiapplicationHost.AppId;
				virtualPath = VirtualPath.Create(appHost.GetVirtualPath());
				physicalPath = FileUtil.FixUpPhysicalDirectory(appHost.GetPhysicalPath());
			}
			else
			{
				appId = this.CreateSimpleAppID(virtualPath, physicalPath, null);
				appHost = new SimpleApplicationHost(virtualPath, physicalPath);
			}
			string precompilationTargetPhysicalDirectory = hostingParameters.PrecompilationTargetPhysicalDirectory;
			if (precompilationTargetPhysicalDirectory != null)
			{
				if (hostingParameters.ClientBuildManagerParameter != null && (hostingParameters.ClientBuildManagerParameter.PrecompilationFlags & PrecompilationFlags.Updatable) == PrecompilationFlags.Default)
				{
					appId += "_precompile";
				}
				else
				{
					appId += "_precompile_u";
				}
			}
			return this.CreateObjectInternal(appId, type, appHost, failIfExists, hostingParameters);
		}

		/// <summary>Returns the registered object of the specified type from the specified application.</summary>
		/// <param name="appId">The unique identifier for the application that owns the object.</param>
		/// <param name="type">The type of the object to return.</param>
		/// <returns>The registered object of the specified type; or <see langword="null" /> if the type has not been registered through a call to the <see cref="M:System.Web.Hosting.ApplicationManager.CreateObject(System.String,System.Type,System.String,System.String,System.Boolean)" /> method.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="appId" /> is <see langword="null" />.—or—
		///         <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x06005CD8 RID: 23768 RVA: 0x00140B5C File Offset: 0x0013ED5C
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
			LockableAppDomainContext lockableAppDomainContext = this.GetLockableAppDomainContext(appId);
			LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
			IRegisteredObject registeredObject;
			lock (lockableAppDomainContext2)
			{
				HostingEnvironment hostEnv = lockableAppDomainContext.HostEnv;
				if (hostEnv == null)
				{
					registeredObject = null;
				}
				else
				{
					ObjectHandle objectHandle = hostEnv.FindWellKnownObject(type.AssemblyQualifiedName);
					registeredObject = ((objectHandle != null) ? (objectHandle.Unwrap() as IRegisteredObject) : null);
				}
			}
			return registeredObject;
		}

		/// <summary>Gets the application domain of the specified application.</summary>
		/// <param name="appId">The unique identifier for the application.</param>
		/// <returns>The application domain of the application.</returns>
		// Token: 0x06005CD9 RID: 23769 RVA: 0x00140BF0 File Offset: 0x0013EDF0
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public AppDomain GetAppDomain(string appId)
		{
			if (appId == null)
			{
				throw new ArgumentNullException("appId");
			}
			LockableAppDomainContext lockableAppDomainContext = this.GetLockableAppDomainContext(appId);
			LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
			AppDomain appDomain;
			lock (lockableAppDomainContext2)
			{
				HostingEnvironment hostEnv = lockableAppDomainContext.HostEnv;
				if (hostEnv == null)
				{
					appDomain = null;
				}
				else
				{
					appDomain = hostEnv.HostedAppDomain;
				}
			}
			return appDomain;
		}

		/// <summary>Gets the application domain of an application using the specified host.</summary>
		/// <param name="appHost">The host to get the application domain for.</param>
		/// <returns>The application domain of the application.</returns>
		// Token: 0x06005CDA RID: 23770 RVA: 0x00140C54 File Offset: 0x0013EE54
		public AppDomain GetAppDomain(IApplicationHost appHost)
		{
			if (appHost == null)
			{
				throw new ArgumentNullException("appHost");
			}
			string text = this.CreateSimpleAppID(appHost);
			return this.GetAppDomain(text);
		}

		// Token: 0x06005CDB RID: 23771 RVA: 0x00140C7E File Offset: 0x0013EE7E
		internal AppDomain GetDefaultAppDomain()
		{
			return AppDomain.CurrentDomain;
		}

		// Token: 0x06005CDC RID: 23772 RVA: 0x00140C85 File Offset: 0x0013EE85
		private string CreateSimpleAppID(IApplicationHost appHost)
		{
			if (appHost == null)
			{
				throw new ArgumentNullException("appHost");
			}
			return this.CreateSimpleAppID(VirtualPath.Create(appHost.GetVirtualPath()), appHost.GetPhysicalPath(), appHost.GetSiteName());
		}

		// Token: 0x06005CDD RID: 23773 RVA: 0x00140CB4 File Offset: 0x0013EEB4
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
			LockableAppDomainContext lockableAppDomainContext = this.GetLockableAppDomainContext(appId);
			LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
			lock (lockableAppDomainContext2)
			{
				HostingEnvironment hostEnv = lockableAppDomainContext.HostEnv;
				if (hostEnv != null)
				{
					ObjectHandle objectHandle = hostEnv.FindWellKnownObject(runtimeType.AssemblyQualifiedName);
					if (objectHandle != null)
					{
						this.HostingEnvironmentShutdownInitiated(appId, hostEnv);
					}
				}
			}
		}

		/// <summary>Removes the specified object from the list of registered objects in an application. If the object to be removed is the last remaining object in the list of registered objects in an application, the application is unloaded.</summary>
		/// <param name="appId">The unique identifier for the application that owns the object.</param>
		/// <param name="type">The type of the object to unload.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="appId" /> is <see langword="null" />.- or -
		///         <paramref name="type" /> is <see langword="null" />.</exception>
		// Token: 0x06005CDE RID: 23774 RVA: 0x00140D3C File Offset: 0x0013EF3C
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
			LockableAppDomainContext lockableAppDomainContext = this.GetLockableAppDomainContext(appId);
			LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
			lock (lockableAppDomainContext2)
			{
				HostingEnvironment hostEnv = lockableAppDomainContext.HostEnv;
				if (hostEnv != null)
				{
					hostEnv.StopWellKnownObject(type.AssemblyQualifiedName);
				}
			}
		}

		/// <summary>Returns a value indicating whether all applications hosted by the process are idle and not processing requests.</summary>
		/// <returns>
		///     <see langword="true" /> if all applications in the process are idle; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005CDF RID: 23775 RVA: 0x00140DB4 File Offset: 0x0013EFB4
		public bool IsIdle()
		{
			Dictionary<string, LockableAppDomainContext> dictionary = this.CloneAppDomainsCollection();
			foreach (LockableAppDomainContext lockableAppDomainContext in dictionary.Values)
			{
				LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
				lock (lockableAppDomainContext2)
				{
					HostingEnvironment hostEnv = lockableAppDomainContext.HostEnv;
					if (hostEnv != null && !hostEnv.IsIdle())
					{
						return false;
					}
				}
			}
			return true;
		}

		/// <summary>Unloads the specified application.</summary>
		/// <param name="appId">The unique identifier of the application to unload.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="appId" /> is <see langword="null" />.</exception>
		// Token: 0x06005CE0 RID: 23776 RVA: 0x00140E54 File Offset: 0x0013F054
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public void ShutdownApplication(string appId)
		{
			if (appId == null)
			{
				throw new ArgumentNullException("appId");
			}
			LockableAppDomainContext lockableAppDomainContext = this.GetLockableAppDomainContext(appId);
			LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
			lock (lockableAppDomainContext2)
			{
				if (lockableAppDomainContext.HostEnv != null)
				{
					lockableAppDomainContext.HostEnv.InitiateShutdownInternal();
				}
			}
		}

		/// <summary>Unloads all application resources.</summary>
		// Token: 0x06005CE1 RID: 23777 RVA: 0x00140EB4 File Offset: 0x0013F0B4
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public void ShutdownAll()
		{
			this._shutdownInProgress = true;
			Dictionary<string, LockableAppDomainContext> dictionary = null;
			lock (this)
			{
				dictionary = this._appDomains;
				this._appDomains = new Dictionary<string, LockableAppDomainContext>(StringComparer.OrdinalIgnoreCase);
			}
			foreach (KeyValuePair<string, LockableAppDomainContext> keyValuePair in dictionary)
			{
				LockableAppDomainContext value = keyValuePair.Value;
				LockableAppDomainContext lockableAppDomainContext = value;
				lock (lockableAppDomainContext)
				{
					HostingEnvironment hostEnv = value.HostEnv;
					if (hostEnv != null)
					{
						hostEnv.InitiateShutdownInternal();
					}
				}
			}
			int num = 0;
			while (this._activeHostingEnvCount > 0 && num < 3000)
			{
				Thread.Sleep(100);
				num++;
			}
		}

		/// <summary>Returns a snapshot of running applications.</summary>
		/// <returns>An array of <see cref="T:System.Web.Hosting.ApplicationInfo" /> objects that contain information about the applications managed by this <see cref="T:System.Web.Hosting.ApplicationManager" /> instance.</returns>
		// Token: 0x06005CE2 RID: 23778 RVA: 0x00140FAC File Offset: 0x0013F1AC
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public ApplicationInfo[] GetRunningApplications()
		{
			ArrayList arrayList = new ArrayList();
			Dictionary<string, LockableAppDomainContext> dictionary = this.CloneAppDomainsCollection();
			foreach (LockableAppDomainContext lockableAppDomainContext in dictionary.Values)
			{
				LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
				lock (lockableAppDomainContext2)
				{
					HostingEnvironment hostEnv = lockableAppDomainContext.HostEnv;
					if (hostEnv != null)
					{
						arrayList.Add(hostEnv.GetApplicationInfo());
					}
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

		// Token: 0x06005CE3 RID: 23779 RVA: 0x00141068 File Offset: 0x0013F268
		internal AppDomainInfo[] GetAppDomainInfos()
		{
			ArrayList arrayList = new ArrayList();
			Dictionary<string, LockableAppDomainContext> dictionary = this.CloneAppDomainsCollection();
			foreach (LockableAppDomainContext lockableAppDomainContext in dictionary.Values)
			{
				LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
				lock (lockableAppDomainContext2)
				{
					HostingEnvironment hostEnv = lockableAppDomainContext.HostEnv;
					if (hostEnv != null)
					{
						IApplicationHost internalApplicationHost = hostEnv.InternalApplicationHost;
						ApplicationInfo applicationInfo = hostEnv.GetApplicationInfo();
						int num = 0;
						if (internalApplicationHost != null)
						{
							try
							{
								num = int.Parse(internalApplicationHost.GetSiteID(), CultureInfo.InvariantCulture);
							}
							catch
							{
							}
						}
						AppDomainInfo appDomainInfo = new AppDomainInfo(applicationInfo.ID, applicationInfo.VirtualPath, applicationInfo.PhysicalPath, num, hostEnv.GetIdleValue());
						arrayList.Add(appDomainInfo);
					}
				}
			}
			return (AppDomainInfo[])arrayList.ToArray(typeof(AppDomainInfo));
		}

		// Token: 0x06005CE4 RID: 23780 RVA: 0x00141180 File Offset: 0x0013F380
		internal object SuspendAllApplications()
		{
			LockableAppDomainContext[] array;
			lock (this)
			{
				array = this._appDomains.Values.ToArray<LockableAppDomainContext>();
			}
			return Task.WhenAll<ApplicationManager.ApplicationResumeStateContainer>(array.Select<LockableAppDomainContext, Task<ApplicationManager.ApplicationResumeStateContainer>>(new Func<LockableAppDomainContext, Task<ApplicationManager.ApplicationResumeStateContainer>>(ApplicationManager.CreateSuspendTask))).Result;
		}

		// Token: 0x06005CE5 RID: 23781 RVA: 0x001411E4 File Offset: 0x0013F3E4
		private static Task<ApplicationManager.ApplicationResumeStateContainer> CreateSuspendTask(LockableAppDomainContext appDomainContext)
		{
			if (appDomainContext == null)
			{
				return ApplicationManager._dummyCompletedSuspendTask;
			}
			HostingEnvironment hostEnv;
			lock (appDomainContext)
			{
				hostEnv = appDomainContext.HostEnv;
			}
			if (hostEnv == null)
			{
				return ApplicationManager._dummyCompletedSuspendTask;
			}
			TaskCompletionSource<ApplicationManager.ApplicationResumeStateContainer> tcs = new TaskCompletionSource<ApplicationManager.ApplicationResumeStateContainer>();
			ThreadPool.UnsafeQueueUserWorkItem(delegate(object _)
			{
				IntPtr intPtr;
				try
				{
					intPtr = hostEnv.SuspendApplication();
				}
				catch (AppDomainUnloadedException)
				{
					tcs.TrySetResult(null);
					return;
				}
				tcs.TrySetResult(new ApplicationManager.ApplicationResumeStateContainer(hostEnv, intPtr));
			}, null);
			return tcs.Task;
		}

		// Token: 0x06005CE6 RID: 23782 RVA: 0x0014126C File Offset: 0x0013F46C
		internal void ResumeAllApplications(object state)
		{
			foreach (ApplicationManager.ApplicationResumeStateContainer applicationResumeStateContainer in (ApplicationManager.ApplicationResumeStateContainer[])state)
			{
				if (applicationResumeStateContainer != null)
				{
					applicationResumeStateContainer.Resume();
				}
			}
		}

		// Token: 0x06005CE7 RID: 23783 RVA: 0x0014129B File Offset: 0x0013F49B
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

		// Token: 0x06005CE8 RID: 23784 RVA: 0x001412C4 File Offset: 0x0013F4C4
		internal void OnRespondToPingWaitCallback(object state)
		{
			this.RespondToPingIfNeeded();
		}

		// Token: 0x06005CE9 RID: 23785 RVA: 0x001412CC File Offset: 0x0013F4CC
		internal void RespondToPingIfNeeded()
		{
			IProcessPingCallback processPingCallback = this._pendingPingCallback as IProcessPingCallback;
			if (processPingCallback != null && Interlocked.CompareExchange(ref this._pendingPingCallback, null, processPingCallback) == processPingCallback)
			{
				processPingCallback.Respond();
			}
		}

		// Token: 0x06005CEA RID: 23786 RVA: 0x00141300 File Offset: 0x0013F500
		internal int GetNonRandomizedStringComparerHashCode(string s, bool ignoreCase)
		{
			StringComparer stringComparer = (ignoreCase ? StringComparer.InvariantCultureIgnoreCase : StringComparer.InvariantCulture);
			return stringComparer.GetHashCode(s);
		}

		// Token: 0x06005CEB RID: 23787 RVA: 0x00141324 File Offset: 0x0013F524
		internal void HostingEnvironmentActivated()
		{
			int num = Interlocked.Increment(ref this._activeHostingEnvCount);
		}

		// Token: 0x06005CEC RID: 23788 RVA: 0x00141340 File Offset: 0x0013F540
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

		// Token: 0x06005CED RID: 23789 RVA: 0x00141380 File Offset: 0x0013F580
		internal void HostingEnvironmentShutdownInitiated(string appId, HostingEnvironment env)
		{
			if (!this._shutdownInProgress)
			{
				LockableAppDomainContext lockableAppDomainContext = this.GetLockableAppDomainContext(appId);
				LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
				lock (lockableAppDomainContext2)
				{
					if (!env.HasBeenRemovedFromAppManagerTable)
					{
						env.HasBeenRemovedFromAppManagerTable = true;
						lockableAppDomainContext.HostEnv = null;
						Interlocked.Decrement(ref this._accessibleHostingEnvCount);
						if (lockableAppDomainContext.PreloadContext != null && !lockableAppDomainContext.RetryingPreload)
						{
							ProcessHost.PreloadApplicationIfNotShuttingdown(appId, lockableAppDomainContext);
						}
					}
				}
			}
		}

		// Token: 0x17001B18 RID: 6936
		// (get) Token: 0x06005CEE RID: 23790 RVA: 0x00141400 File Offset: 0x0013F600
		internal int AppDomainsCount
		{
			get
			{
				return this._accessibleHostingEnvCount;
			}
		}

		// Token: 0x06005CEF RID: 23791 RVA: 0x00141408 File Offset: 0x0013F608
		internal void ReduceAppDomainsCount(int limit)
		{
			Dictionary<string, LockableAppDomainContext> dictionary = this.CloneAppDomainsCollection();
			while (this._accessibleHostingEnvCount >= limit && !this._shutdownInProgress)
			{
				LockableAppDomainContext lockableAppDomainContext = null;
				int num = 0;
				foreach (LockableAppDomainContext lockableAppDomainContext2 in dictionary.Values)
				{
					HostingEnvironment hostingEnvironment = lockableAppDomainContext2.HostEnv;
					if (hostingEnvironment != null)
					{
						LockableAppDomainContext lockableAppDomainContext3 = lockableAppDomainContext2;
						lock (lockableAppDomainContext3)
						{
							hostingEnvironment = lockableAppDomainContext2.HostEnv;
							if (hostingEnvironment != null)
							{
								int lruScore = hostingEnvironment.LruScore;
								if (lockableAppDomainContext == null || lockableAppDomainContext.HostEnv == null || lruScore < num)
								{
									num = lruScore;
									lockableAppDomainContext = lockableAppDomainContext2;
								}
							}
						}
					}
				}
				if (lockableAppDomainContext == null)
				{
					break;
				}
				LockableAppDomainContext lockableAppDomainContext4 = lockableAppDomainContext;
				lock (lockableAppDomainContext4)
				{
					if (lockableAppDomainContext.HostEnv != null)
					{
						lockableAppDomainContext.HostEnv.InitiateShutdownInternal();
					}
				}
			}
		}

		// Token: 0x06005CF0 RID: 23792 RVA: 0x00141520 File Offset: 0x0013F720
		internal ObjectHandle CreateInstanceInNewWorkerAppDomain(Type type, string appId, VirtualPath virtualPath, string physicalPath)
		{
			IApplicationHost applicationHost = new SimpleApplicationHost(virtualPath, physicalPath);
			HostingEnvironment hostingEnvironment = this.CreateAppDomainWithHostingEnvironmentAndReportErrors(appId, applicationHost, new HostingEnvironmentParameters
			{
				HostingFlags = HostingEnvironmentFlags.HideFromAppManager
			});
			return hostingEnvironment.CreateInstance(type.AssemblyQualifiedName);
		}

		// Token: 0x06005CF1 RID: 23793 RVA: 0x0014155C File Offset: 0x0013F75C
		private HostingEnvironment GetAppDomainWithHostingEnvironment(string appId, IApplicationHost appHost, HostingEnvironmentParameters hostingParameters)
		{
			LockableAppDomainContext lockableAppDomainContext = this.GetLockableAppDomainContext(appId);
			LockableAppDomainContext lockableAppDomainContext2 = lockableAppDomainContext;
			HostingEnvironment hostingEnvironment2;
			lock (lockableAppDomainContext2)
			{
				HostingEnvironment hostingEnvironment = lockableAppDomainContext.HostEnv;
				if (hostingEnvironment != null)
				{
					try
					{
						hostingEnvironment.IsUnloaded();
					}
					catch (AppDomainUnloadedException)
					{
						hostingEnvironment = null;
					}
				}
				if (hostingEnvironment == null)
				{
					hostingEnvironment = this.CreateAppDomainWithHostingEnvironmentAndReportErrors(appId, appHost, hostingParameters);
					lockableAppDomainContext.HostEnv = hostingEnvironment;
					Interlocked.Increment(ref this._accessibleHostingEnvCount);
				}
				hostingEnvironment2 = hostingEnvironment;
			}
			return hostingEnvironment2;
		}

		// Token: 0x06005CF2 RID: 23794 RVA: 0x001415E4 File Offset: 0x0013F7E4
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

		// Token: 0x06005CF3 RID: 23795 RVA: 0x00141630 File Offset: 0x0013F830
		private HostingEnvironment CreateAppDomainWithHostingEnvironment(string appId, IApplicationHost appHost, HostingEnvironmentParameters hostingParameters)
		{
			string text = appHost.GetPhysicalPath();
			if (!StringUtil.StringEndsWith(text, Path.DirectorySeparatorChar))
			{
				text += Path.DirectorySeparatorChar.ToString();
			}
			string text2 = ApplicationManager.ConstructAppDomainId(appId);
			string text3 = StringUtil.GetStringHashCode(appId.ToLower(CultureInfo.InvariantCulture) + text.ToLower(CultureInfo.InvariantCulture)).ToString("x", CultureInfo.InvariantCulture);
			VirtualPath virtualPath = VirtualPath.Create(appHost.GetVirtualPath());
			IDictionary dictionary = new Hashtable(20);
			AppDomainSetup appDomainSetup = new AppDomainSetup();
			ApplicationManager.AppDomainSwitches appDomainSwitches = new ApplicationManager.AppDomainSwitches();
			ApplicationManager.PopulateDomainBindings(text2, appId, text3, text, virtualPath, appDomainSetup, dictionary);
			AppDomain appDomain = null;
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			Exception ex = null;
			string siteID = appHost.GetSiteID();
			string virtualPathStringNoTrailingSlash = virtualPath.VirtualPathStringNoTrailingSlash;
			bool flag = false;
			Configuration configuration = null;
			PolicyLevel policyLevel = null;
			PermissionSet permissionSet = null;
			List<StrongName> list = new List<StrongName>();
			string[] array = new string[] { "System.Web, PublicKey=002400000480000094000000060200000024000052534131000400000100010007d1fa57c4aed9f0a32e84aa0faefd0de9e8fd6aec8f87fb03766c834c99921eb23be79ad9d5dcc1dd9ad236132102900b723cf980957fc4e177108fc607774f29e8320e92ea05ece4e821c0a5efe8f1645c4c0c93c1ab99285d622caa652c1dfad63d745d6f2de5f17e5eaf0fc4963d261c8a12436518206dc093344d5ad293", "System.Web.Extensions, PublicKey=0024000004800000940000000602000000240000525341310004000001000100b5fc90e7027f67871e773a8fde8938c81dd402ba65b9201d60593e96c492651e889cc13f1415ebb53fac1131ae0bd333c5ee6021672d9718ea31a8aebd0da0072f25d87dba6fc90ffd598ed4da35e44c398c454307e8e33b8426143daec9f596836f97c8f74750e5975c64e2189f45def46b2a2b1247adc3652bf5c308055da9", "System.Web.Abstractions, PublicKey=0024000004800000940000000602000000240000525341310004000001000100b5fc90e7027f67871e773a8fde8938c81dd402ba65b9201d60593e96c492651e889cc13f1415ebb53fac1131ae0bd333c5ee6021672d9718ea31a8aebd0da0072f25d87dba6fc90ffd598ed4da35e44c398c454307e8e33b8426143daec9f596836f97c8f74750e5975c64e2189f45def46b2a2b1247adc3652bf5c308055da9", "System.Web.Routing, PublicKey=0024000004800000940000000602000000240000525341310004000001000100b5fc90e7027f67871e773a8fde8938c81dd402ba65b9201d60593e96c492651e889cc13f1415ebb53fac1131ae0bd333c5ee6021672d9718ea31a8aebd0da0072f25d87dba6fc90ffd598ed4da35e44c398c454307e8e33b8426143daec9f596836f97c8f74750e5975c64e2189f45def46b2a2b1247adc3652bf5c308055da9", "System.Web.DynamicData, PublicKey=0024000004800000940000000602000000240000525341310004000001000100b5fc90e7027f67871e773a8fde8938c81dd402ba65b9201d60593e96c492651e889cc13f1415ebb53fac1131ae0bd333c5ee6021672d9718ea31a8aebd0da0072f25d87dba6fc90ffd598ed4da35e44c398c454307e8e33b8426143daec9f596836f97c8f74750e5975c64e2189f45def46b2a2b1247adc3652bf5c308055da9", "System.Web.DataVisualization, PublicKey=0024000004800000940000000602000000240000525341310004000001000100b5fc90e7027f67871e773a8fde8938c81dd402ba65b9201d60593e96c492651e889cc13f1415ebb53fac1131ae0bd333c5ee6021672d9718ea31a8aebd0da0072f25d87dba6fc90ffd598ed4da35e44c398c454307e8e33b8426143daec9f596836f97c8f74750e5975c64e2189f45def46b2a2b1247adc3652bf5c308055da9", "System.Web.ApplicationServices, PublicKey=0024000004800000940000000602000000240000525341310004000001000100b5fc90e7027f67871e773a8fde8938c81dd402ba65b9201d60593e96c492651e889cc13f1415ebb53fac1131ae0bd333c5ee6021672d9718ea31a8aebd0da0072f25d87dba6fc90ffd598ed4da35e44c398c454307e8e33b8426143daec9f596836f97c8f74750e5975c64e2189f45def46b2a2b1247adc3652bf5c308055da9" };
			Exception ex2 = null;
			ImpersonationContext impersonationContext = null;
			IntPtr intPtr = IntPtr.Zero;
			if (hostingParameters != null)
			{
				HostingEnvironmentFlags hostingFlags = hostingParameters.HostingFlags;
				if ((hostingFlags & HostingEnvironmentFlags.ClientBuildManager) != HostingEnvironmentFlags.Default)
				{
					flag = true;
					appDomainSetup.LoaderOptimization = LoaderOptimization.MultiDomainHost;
				}
			}
			try
			{
				bool flag2 = false;
				bool flag3 = false;
				AppDomain.CurrentDomain.SetData("ConfigurationBuilders.IgnoreLoadFailure", true);
				intPtr = appHost.GetConfigToken();
				if (intPtr != IntPtr.Zero)
				{
					impersonationContext = new ImpersonationContext(intPtr);
				}
				try
				{
					ExceptionDispatchInfo existingCustomLoaderFailureAndClear = ProcessHost.GetExistingCustomLoaderFailureAndClear(appId);
					if (existingCustomLoaderFailureAndClear != null)
					{
						existingCustomLoaderFailureAndClear.Throw();
					}
					if (ApplicationManager.EnvironmentInfo.IsStringHashCodeRandomizationDetected)
					{
						throw new ConfigurationErrorsException(SR.GetString("Require_stable_string_hash_codes"));
					}
					bool flag4 = false;
					if (flag && hostingParameters.IISExpressVersion != null)
					{
						permissionSet = new PermissionSet(PermissionState.Unrestricted);
						appDomainSetup.PartialTrustVisibleAssemblies = array;
						configuration = ApplicationManager.GetAppConfigIISExpress(siteID, virtualPathStringNoTrailingSlash, hostingParameters.IISExpressVersion);
						flag4 = true;
					}
					else if (appHost is ISAPIApplicationHost)
					{
						string text4 = "f" + siteID + virtualPath.VirtualPathString;
						MapPathCacheInfo mapPathCacheInfo = (MapPathCacheInfo)HttpRuntime.Cache.InternalCache.Remove(text4);
						configuration = WebConfigurationManager.OpenWebConfiguration(virtualPathStringNoTrailingSlash, siteID);
					}
					else
					{
						configuration = ApplicationManager.GetAppConfigGeneric(appHost, siteID, virtualPathStringNoTrailingSlash, virtualPath, text);
					}
					HttpRuntimeSection httpRuntimeSection = (HttpRuntimeSection)configuration.GetSection("system.web/httpRuntime");
					if (httpRuntimeSection == null)
					{
						throw new ConfigurationErrorsException(SR.GetString("Config_section_not_present", new object[] { "httpRuntime" }));
					}
					FrameworkName targetFrameworkName = httpRuntimeSection.GetTargetFrameworkName();
					if (targetFrameworkName != null)
					{
						dictionary2["ASPNET_TARGETFRAMEWORK"] = targetFrameworkName;
					}
					if (!flag4)
					{
						if (httpRuntimeSection.DefaultRegexMatchTimeout != TimeSpan.Zero)
						{
							dictionary2["REGEX_DEFAULT_MATCH_TIMEOUT"] = httpRuntimeSection.DefaultRegexMatchTimeout;
						}
						if (targetFrameworkName != null)
						{
							appDomainSetup.TargetFrameworkName = targetFrameworkName.ToString();
						}
						AppSettingsSection appSettings = configuration.AppSettings;
						KeyValueConfigurationElement keyValueConfigurationElement = appSettings.Settings["aspnet:UseTaskFriendlySynchronizationContext"];
						if (keyValueConfigurationElement == null || !bool.TryParse(keyValueConfigurationElement.Value, out flag2))
						{
							flag2 = new BinaryCompatibility(targetFrameworkName).TargetsAtLeastFramework45;
						}
						KeyValueConfigurationElement keyValueConfigurationElement2 = appSettings.Settings["aspnet:UseRandomizedStringHashAlgorithm"];
						bool flag5 = false;
						if (keyValueConfigurationElement2 != null && bool.TryParse(keyValueConfigurationElement2.Value, out flag5))
						{
							appDomainSwitches.UseRandomizedStringHashAlgorithm = flag5;
						}
						Dictionary<string, bool> dictionary3 = null;
						foreach (object obj in appSettings.Settings)
						{
							KeyValueConfigurationElement keyValueConfigurationElement3 = (KeyValueConfigurationElement)obj;
							bool flag6;
							if (keyValueConfigurationElement3.Key != null && keyValueConfigurationElement3.Key.Length > "AppContext.SetSwitch:".Length && keyValueConfigurationElement3.Key.StartsWith("AppContext.SetSwitch:", StringComparison.OrdinalIgnoreCase) && bool.TryParse(keyValueConfigurationElement3.Value, out flag6))
							{
								if (dictionary3 == null)
								{
									dictionary3 = new Dictionary<string, bool>();
								}
								dictionary3[keyValueConfigurationElement3.Key.Substring("AppContext.SetSwitch:".Length)] = flag6;
							}
						}
						if (dictionary3 != null && dictionary3.Count > 0)
						{
							if (hostingParameters == null)
							{
								hostingParameters = new HostingEnvironmentParameters();
							}
							hostingParameters.ClrQuirksSwitches = dictionary3.ToArray<KeyValuePair<string, bool>>();
						}
						if (httpRuntimeSection.FcnMode != FcnMode.NotSet)
						{
							if (hostingParameters == null)
							{
								hostingParameters = new HostingEnvironmentParameters();
							}
							hostingParameters.FcnMode = httpRuntimeSection.FcnMode;
						}
						KeyValueConfigurationElement keyValueConfigurationElement4 = appSettings.Settings["aspnet:DisableFcnDaclRead"];
						if (keyValueConfigurationElement4 != null)
						{
							bool flag7;
							bool.TryParse(keyValueConfigurationElement4.Value, out flag7);
							if (flag7)
							{
								if (hostingParameters == null)
								{
									hostingParameters = new HostingEnvironmentParameters();
								}
								hostingParameters.FcnSkipReadAndCacheDacls = true;
							}
						}
						CacheSection cacheSection = (CacheSection)configuration.GetSection("system.web/caching/cache");
						if (cacheSection != null && cacheSection.DefaultProvider != null && !string.IsNullOrWhiteSpace(cacheSection.DefaultProvider))
						{
							ProviderSettingsCollection providers = cacheSection.Providers;
							if (providers == null || providers.Count < 1)
							{
								throw new ProviderException(SR.GetString("Def_provider_not_found"));
							}
							ProviderSettings providerSettings = providers[cacheSection.DefaultProvider];
							if (providerSettings == null)
							{
								throw new ProviderException(SR.GetString("Def_provider_not_found"));
							}
							NameValueCollection parameters = providerSettings.Parameters;
							parameters["name"] = providerSettings.Name;
							parameters["type"] = providerSettings.Type;
							dictionary2[".defaultObjectCacheProvider"] = parameters;
						}
						DeploymentSection deploymentSection = (DeploymentSection)configuration.GetSection("system.web/deployment");
						bool flag8 = false;
						if (deploymentSection != null && !deploymentSection.Retail && ApplicationManager.EnvironmentInfo.WasLaunchedFromDevelopmentEnvironment)
						{
							dictionary2[".devEnvironment"] = true;
							flag8 = true;
							dictionary2["ALLOW_LOCALDB_IN_PARTIAL_TRUST"] = true;
						}
						TrustSection trustSection = (TrustSection)configuration.GetSection("system.web/trust");
						if (trustSection == null || string.IsNullOrEmpty(trustSection.Level))
						{
							throw new ConfigurationErrorsException(SR.GetString("Config_section_not_present", new object[] { "trust" }));
						}
						appDomainSwitches.UseLegacyCas = trustSection.LegacyCasModel;
						if (flag)
						{
							permissionSet = new PermissionSet(PermissionState.Unrestricted);
							appDomainSetup.PartialTrustVisibleAssemblies = array;
						}
						else
						{
							if (!appDomainSwitches.UseLegacyCas)
							{
								if (trustSection.Level == "Full")
								{
									permissionSet = new PermissionSet(PermissionState.Unrestricted);
									appDomainSetup.PartialTrustVisibleAssemblies = array;
								}
								else
								{
									SecurityPolicySection securityPolicySection = (SecurityPolicySection)configuration.GetSection("system.web/securityPolicy");
									CompilationSection compilationSection = (CompilationSection)configuration.GetSection("system.web/compilation");
									FullTrustAssembliesSection fullTrustAssembliesSection = (FullTrustAssembliesSection)configuration.GetSection("system.web/fullTrustAssemblies");
									policyLevel = ApplicationManager.GetPartialTrustPolicyLevel(trustSection, securityPolicySection, compilationSection, text, virtualPath, flag8);
									permissionSet = policyLevel.GetNamedPermissionSet(trustSection.PermissionSetName);
									if (permissionSet == null)
									{
										throw new ConfigurationErrorsException(SR.GetString("Permission_set_not_found", new object[] { trustSection.PermissionSetName }));
									}
									if (fullTrustAssembliesSection != null)
									{
										FullTrustAssemblyCollection fullTrustAssemblies = fullTrustAssembliesSection.FullTrustAssemblies;
										if (fullTrustAssemblies != null)
										{
											list.AddRange(from FullTrustAssembly fta in fullTrustAssemblies
												select ApplicationManager.CreateStrongName(fta.AssemblyName, fta.Version, fta.PublicKey));
										}
									}
									if (list.Contains(ApplicationManager._mwiV1StrongName))
									{
										list.AddRange(ApplicationManager.CreateFutureMicrosoftWebInfrastructureStrongNames());
									}
									flag3 = true;
								}
							}
							if (trustSection.Level != "Full")
							{
								PartialTrustVisibleAssembliesSection partialTrustVisibleAssembliesSection = (PartialTrustVisibleAssembliesSection)configuration.GetSection("system.web/partialTrustVisibleAssemblies");
								string[] array2 = null;
								if (partialTrustVisibleAssembliesSection != null)
								{
									PartialTrustVisibleAssemblyCollection partialTrustVisibleAssemblies = partialTrustVisibleAssembliesSection.PartialTrustVisibleAssemblies;
									if (partialTrustVisibleAssemblies != null && partialTrustVisibleAssemblies.Count != 0)
									{
										array2 = new string[partialTrustVisibleAssemblies.Count + array.Length];
										for (int i = 0; i < partialTrustVisibleAssemblies.Count; i++)
										{
											array2[i] = partialTrustVisibleAssemblies[i].AssemblyName + ", PublicKey=" + ApplicationManager.NormalizePublicKeyBlob(partialTrustVisibleAssemblies[i].PublicKey);
										}
										array.CopyTo(array2, partialTrustVisibleAssemblies.Count);
									}
								}
								if (array2 == null)
								{
									array2 = array;
								}
								appDomainSetup.PartialTrustVisibleAssemblies = array2;
							}
						}
					}
				}
				catch (Exception ex3)
				{
					ex2 = ex3;
					permissionSet = new PermissionSet(PermissionState.Unrestricted);
				}
				Type aspNetAppDomainManagerType = ApplicationManager.AspNetAppDomainManager.GetAspNetAppDomainManagerType(flag2, flag3);
				if (aspNetAppDomainManagerType != null)
				{
					appDomainSetup.AppDomainManagerType = aspNetAppDomainManagerType.FullName;
					appDomainSetup.AppDomainManagerAssembly = aspNetAppDomainManagerType.Assembly.FullName;
				}
				appDomainSwitches.Apply(appDomainSetup);
				try
				{
					if (appDomainSwitches.UseLegacyCas)
					{
						appDomain = AppDomain.CreateDomain(text2, ApplicationManager.GetDefaultDomainIdentity(), appDomainSetup);
					}
					else
					{
						appDomain = AppDomain.CreateDomain(text2, ApplicationManager.GetDefaultDomainIdentity(), appDomainSetup, permissionSet, list.ToArray());
					}
					foreach (object obj2 in dictionary)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
						appDomain.SetData((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
					}
					foreach (KeyValuePair<string, object> keyValuePair in dictionary2)
					{
						appDomain.SetData(keyValuePair.Key, keyValuePair.Value);
					}
				}
				catch (Exception ex4)
				{
					ex = ex4;
				}
			}
			finally
			{
				if (impersonationContext != null)
				{
					impersonationContext.Undo();
					impersonationContext = null;
				}
				if (intPtr != IntPtr.Zero)
				{
					UnsafeNativeMethods.CloseHandle(intPtr);
					intPtr = IntPtr.Zero;
				}
			}
			if (appDomain == null)
			{
				throw new SystemException(SR.GetString("Cannot_create_AppDomain"), ex);
			}
			Type typeFromHandle = typeof(HostingEnvironment);
			string fullName = typeFromHandle.Module.Assembly.FullName;
			string fullName2 = typeFromHandle.FullName;
			ObjectHandle objectHandle = null;
			ImpersonationContext impersonationContext2 = null;
			IntPtr intPtr2 = IntPtr.Zero;
			int num = 10;
			int j = 0;
			while (j < num)
			{
				try
				{
					intPtr2 = appHost.GetConfigToken();
					break;
				}
				catch (InvalidOperationException)
				{
					j++;
					Thread.Sleep(250);
				}
			}
			if (intPtr2 != IntPtr.Zero)
			{
				try
				{
					impersonationContext2 = new ImpersonationContext(intPtr2);
				}
				catch
				{
				}
				finally
				{
					UnsafeNativeMethods.CloseHandle(intPtr2);
				}
			}
			try
			{
				objectHandle = Activator.CreateInstance(appDomain, fullName, fullName2);
			}
			finally
			{
				if (impersonationContext2 != null)
				{
					impersonationContext2.Undo();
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
			IConfigMapPathFactory configMapPathFactory = appHost.GetConfigMapPathFactory();
			if (ex2 == null)
			{
				hostingEnvironment.Initialize(this, appHost, configMapPathFactory, hostingParameters, policyLevel);
			}
			else
			{
				hostingEnvironment.Initialize(this, appHost, configMapPathFactory, hostingParameters, policyLevel, ex2);
			}
			return hostingEnvironment;
		}

		// Token: 0x06005CF4 RID: 23796 RVA: 0x00142154 File Offset: 0x00140354
		private static string NormalizePublicKeyBlob(string publicKey)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < publicKey.Length; i++)
			{
				if (!char.IsWhiteSpace(publicKey[i]))
				{
					stringBuilder.Append(publicKey[i]);
				}
			}
			publicKey = stringBuilder.ToString();
			return publicKey;
		}

		// Token: 0x06005CF5 RID: 23797 RVA: 0x001421A0 File Offset: 0x001403A0
		private static StrongName CreateStrongName(string assemblyName, string version, string publicKeyString)
		{
			publicKeyString = ApplicationManager.NormalizePublicKeyBlob(publicKeyString);
			int num = publicKeyString.Length / 2;
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = byte.Parse(publicKeyString.Substring(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			}
			StrongNamePublicKeyBlob strongNamePublicKeyBlob = new StrongNamePublicKeyBlob(array);
			return new StrongName(strongNamePublicKeyBlob, assemblyName, new Version(version));
		}

		// Token: 0x06005CF6 RID: 23798 RVA: 0x0014220D File Offset: 0x0014040D
		private static StrongName GetMicrosoftWebInfrastructureV1StrongName()
		{
			return ApplicationManager.CreateStrongName("Microsoft.Web.Infrastructure", "1.0.0.0", "0024000004800000940000000602000000240000525341310004000001000100B5FC90E7027F67871E773A8FDE8938C81DD402BA65B9201D60593E96C492651E889CC13F1415EBB53FAC1131AE0BD333C5EE6021672D9718EA31A8AEBD0DA0072F25D87DBA6FC90FFD598ED4DA35E44C398C454307E8E33B8426143DAEC9F596836F97C8F74750E5975C64E2189F45DEF46B2A2B1247ADC3652BF5C308055DA9");
		}

		// Token: 0x06005CF7 RID: 23799 RVA: 0x00142223 File Offset: 0x00140423
		private static IEnumerable<StrongName> CreateFutureMicrosoftWebInfrastructureStrongNames()
		{
			string asmName = ApplicationManager._mwiV1StrongName.Name;
			StrongNamePublicKeyBlob publicKey = ApplicationManager._mwiV1StrongName.PublicKey;
			int num;
			for (int i = 2; i <= 10; i = num + 1)
			{
				yield return new StrongName(publicKey, asmName, new Version(i, 0, 0, 0));
				num = i;
			}
			yield break;
		}

		// Token: 0x06005CF8 RID: 23800 RVA: 0x0014222C File Offset: 0x0014042C
		private static PolicyLevel GetPartialTrustPolicyLevel(TrustSection trustSection, SecurityPolicySection securityPolicySection, CompilationSection compilationSection, string physicalPath, VirtualPath virtualPath, bool isDevEnvironment)
		{
			if (securityPolicySection == null || securityPolicySection.TrustLevels[trustSection.Level] == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Unable_to_get_policy_file", new object[] { trustSection.Level }), string.Empty, 0);
			}
			string policyFileExpanded = securityPolicySection.TrustLevels[trustSection.Level].PolicyFileExpanded;
			if (policyFileExpanded == null || !FileUtil.FileExists(policyFileExpanded))
			{
				throw new HttpException(SR.GetString("Unable_to_get_policy_file", new object[] { trustSection.Level }));
			}
			PolicyLevel policyLevel = null;
			string text = FileUtil.RemoveTrailingDirectoryBackSlash(physicalPath);
			string text2 = HttpRuntime.MakeFileUrl(text);
			string text3 = null;
			string text4 = null;
			string text5 = null;
			int num = 0;
			if (compilationSection != null && !string.IsNullOrEmpty(compilationSection.TempDirectory))
			{
				text3 = compilationSection.TempDirectory;
				compilationSection.GetTempDirectoryErrorInfo(out text4, out text5, out num);
			}
			if (text3 != null)
			{
				text3 = text3.Trim();
				if (!Path.IsPathRooted(text3))
				{
					text3 = null;
				}
				else
				{
					try
					{
						text3 = new DirectoryInfo(text3).FullName;
					}
					catch
					{
						text3 = null;
					}
				}
				if (text3 == null)
				{
					throw new ConfigurationErrorsException(SR.GetString("Invalid_temp_directory", new object[] { text4 }), text5, num);
				}
				try
				{
					Directory.CreateDirectory(text3);
					goto IL_0150;
				}
				catch (Exception ex)
				{
					throw new ConfigurationErrorsException(SR.GetString("Invalid_temp_directory", new object[] { text4 }), ex, text5, num);
				}
			}
			text3 = Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "Temporary ASP.NET Files");
			IL_0150:
			if (!Util.HasWriteAccessToDirectory(text3))
			{
				if (!Environment.UserInteractive)
				{
					throw new HttpException(SR.GetString("No_codegen_access", new object[]
					{
						Util.GetCurrentAccountName(),
						text3
					}));
				}
				text3 = Path.GetTempPath();
				text3 = Path.Combine(text3, "Temporary ASP.NET Files");
			}
			string text6 = AppManagerAppDomainFactory.ConstructSimpleAppName(VirtualPath.GetVirtualPathStringNoTrailingSlash(virtualPath), isDevEnvironment);
			string text7 = Path.Combine(text3, text6);
			text7 = FileUtil.RemoveTrailingDirectoryBackSlash(text7);
			string text8 = HttpRuntime.MakeFileUrl(text7);
			string text9 = trustSection.OriginUrl;
			FileStream fileStream = new FileStream(policyFileExpanded, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8);
			string text10 = streamReader.ReadToEnd();
			streamReader.Close();
			text10 = text10.Replace("$AppDir$", text);
			text10 = text10.Replace("$AppDirUrl$", text2);
			text10 = text10.Replace("$CodeGen$", text8);
			if (text9 == null)
			{
				text9 = string.Empty;
			}
			text10 = text10.Replace("$OriginHost$", text9);
			string text11 = null;
			if (text10.IndexOf("$Gac$", StringComparison.Ordinal) != -1)
			{
				text11 = HttpRuntime.GetGacLocation();
				if (text11 != null)
				{
					text11 = HttpRuntime.MakeFileUrl(text11);
				}
				if (text11 == null)
				{
					text11 = string.Empty;
				}
				text10 = text10.Replace("$Gac$", text11);
			}
			policyLevel = SecurityManager.LoadPolicyLevelFromString(text10, PolicyLevelType.AppDomain);
			if (policyLevel == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Unable_to_get_policy_file", new object[] { trustSection.Level }));
			}
			if (text11 != null)
			{
				CodeGroup rootCodeGroup = policyLevel.RootCodeGroup;
				bool flag = false;
				foreach (object obj in rootCodeGroup.Children)
				{
					CodeGroup codeGroup = (CodeGroup)obj;
					if (codeGroup.MembershipCondition is GacMembershipCondition)
					{
						flag = true;
						break;
					}
				}
				if (!flag && rootCodeGroup is FirstMatchCodeGroup)
				{
					FirstMatchCodeGroup firstMatchCodeGroup = (FirstMatchCodeGroup)rootCodeGroup;
					if (firstMatchCodeGroup.MembershipCondition is AllMembershipCondition && firstMatchCodeGroup.PermissionSetName == "Nothing")
					{
						PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
						CodeGroup codeGroup2 = new UnionCodeGroup(new GacMembershipCondition(), new PolicyStatement(permissionSet));
						CodeGroup codeGroup3 = new FirstMatchCodeGroup(rootCodeGroup.MembershipCondition, rootCodeGroup.PolicyStatement);
						foreach (object obj2 in rootCodeGroup.Children)
						{
							CodeGroup codeGroup4 = (CodeGroup)obj2;
							if (codeGroup4 is UnionCodeGroup && codeGroup4.MembershipCondition is UrlMembershipCondition && codeGroup4.PolicyStatement.PermissionSet.IsUnrestricted() && codeGroup2 != null)
							{
								codeGroup3.AddChild(codeGroup2);
								codeGroup2 = null;
							}
							codeGroup3.AddChild(codeGroup4);
						}
						policyLevel.RootCodeGroup = codeGroup3;
					}
				}
			}
			return policyLevel;
		}

		// Token: 0x06005CF9 RID: 23801 RVA: 0x00142678 File Offset: 0x00140878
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

		// Token: 0x06005CFA RID: 23802 RVA: 0x0014270C File Offset: 0x0014090C
		private static Evidence GetDefaultDomainIdentity()
		{
			Evidence evidence = AppDomain.CurrentDomain.Evidence;
			bool flag = evidence.GetHostEvidence<Zone>() != null;
			bool flag2 = evidence.GetHostEvidence<Url>() != null;
			if (!flag)
			{
				evidence.AddHostEvidence<Zone>(new Zone(SecurityZone.MyComputer));
			}
			if (!flag2)
			{
				evidence.AddHostEvidence<Url>(new Url("ms-internal-microsoft-asp-net-webhost-20"));
			}
			return evidence;
		}

		// Token: 0x06005CFB RID: 23803 RVA: 0x0014275C File Offset: 0x0014095C
		private static string ConstructAppDomainId(string id)
		{
			int num = 0;
			object obj = ApplicationManager.s_domainCountLock;
			lock (obj)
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

		// Token: 0x06005CFC RID: 23804 RVA: 0x001427EC File Offset: 0x001409EC
		internal LockableAppDomainContext GetLockableAppDomainContext(string appId)
		{
			LockableAppDomainContext lockableAppDomainContext2;
			lock (this)
			{
				LockableAppDomainContext lockableAppDomainContext;
				if (!this._appDomains.TryGetValue(appId, out lockableAppDomainContext))
				{
					lockableAppDomainContext = new LockableAppDomainContext();
					this._appDomains.Add(appId, lockableAppDomainContext);
				}
				lockableAppDomainContext2 = lockableAppDomainContext;
			}
			return lockableAppDomainContext2;
		}

		// Token: 0x06005CFD RID: 23805 RVA: 0x00142848 File Offset: 0x00140A48
		private Dictionary<string, LockableAppDomainContext> CloneAppDomainsCollection()
		{
			Dictionary<string, LockableAppDomainContext> dictionary;
			lock (this)
			{
				dictionary = new Dictionary<string, LockableAppDomainContext>(this._appDomains, StringComparer.OrdinalIgnoreCase);
			}
			return dictionary;
		}

		// Token: 0x06005CFE RID: 23806 RVA: 0x00142890 File Offset: 0x00140A90
		private static Configuration GetAppConfigCommon(IConfigMapPath configMapPath, string siteID, string appSegment)
		{
			WebConfigurationFileMap webConfigurationFileMap = new WebConfigurationFileMap();
			string text = null;
			string text2 = null;
			string text3 = "/";
			configMapPath.GetPathConfigFilename(siteID, text3, out text, out text2);
			if (text != null)
			{
				webConfigurationFileMap.VirtualDirectories.Add(text3, new VirtualDirectoryMapping(Path.GetFullPath(text), true));
			}
			string[] array = appSegment.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text4 in array)
			{
				text3 += text4;
				configMapPath.GetPathConfigFilename(siteID, text3, out text, out text2);
				if (text != null)
				{
					webConfigurationFileMap.VirtualDirectories.Add(text3, new VirtualDirectoryMapping(Path.GetFullPath(text), true));
				}
				text3 += "/";
			}
			return WebConfigurationManager.OpenMappedWebConfiguration(webConfigurationFileMap, appSegment, siteID);
		}

		// Token: 0x06005CFF RID: 23807 RVA: 0x0014294C File Offset: 0x00140B4C
		private static Configuration GetAppConfigGeneric(IApplicationHost appHost, string siteID, string appSegment, VirtualPath virtualPath, string physicalPath)
		{
			WebConfigurationFileMap webConfigurationFileMap = new WebConfigurationFileMap();
			IConfigMapPathFactory configMapPathFactory = appHost.GetConfigMapPathFactory();
			IConfigMapPath configMapPath = configMapPathFactory.Create(virtualPath.VirtualPathString, physicalPath);
			return ApplicationManager.GetAppConfigCommon(configMapPath, siteID, appSegment);
		}

		// Token: 0x06005D00 RID: 23808 RVA: 0x00142980 File Offset: 0x00140B80
		private static Configuration GetAppConfigIISExpress(string siteID, string appSegment, string iisExpressVersion)
		{
			ExpressServerConfig expressServerConfig = (ExpressServerConfig)ServerConfig.GetDefaultDomainInstance(iisExpressVersion);
			return ApplicationManager.GetAppConfigCommon(expressServerConfig, siteID, appSegment);
		}

		// Token: 0x040030DA RID: 12506
		private const string _clrQuirkAppSettingsAppContextPrefix = "AppContext.SetSwitch:";

		// Token: 0x040030DB RID: 12507
		private const string _regexMatchTimeoutKey = "REGEX_DEFAULT_MATCH_TIMEOUT";

		// Token: 0x040030DC RID: 12508
		private const string _configBuildersIgnoreLoadFailuresSwitch = "ConfigurationBuilders.IgnoreLoadFailure";

		// Token: 0x040030DD RID: 12509
		private static readonly StrongName _mwiV1StrongName = ApplicationManager.GetMicrosoftWebInfrastructureV1StrongName();

		// Token: 0x040030DE RID: 12510
		private static object _applicationManagerStaticLock = new object();

		// Token: 0x040030DF RID: 12511
		private int _openCount;

		// Token: 0x040030E0 RID: 12512
		private bool _shutdownInProgress;

		// Token: 0x040030E1 RID: 12513
		private Dictionary<string, LockableAppDomainContext> _appDomains = new Dictionary<string, LockableAppDomainContext>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040030E2 RID: 12514
		private int _accessibleHostingEnvCount;

		// Token: 0x040030E3 RID: 12515
		private int _activeHostingEnvCount;

		// Token: 0x040030E4 RID: 12516
		private object _pendingPingCallback;

		// Token: 0x040030E5 RID: 12517
		private WaitCallback _onRespondToPingWaitCallback;

		// Token: 0x040030E6 RID: 12518
		private bool _fatalExceptionRecorded;

		// Token: 0x040030E7 RID: 12519
		private static ApplicationManager _theAppManager;

		// Token: 0x040030E8 RID: 12520
		private static Exception _fatalException = null;

		// Token: 0x040030E9 RID: 12521
		private static Task<ApplicationManager.ApplicationResumeStateContainer> _dummyCompletedSuspendTask = Task.FromResult<ApplicationManager.ApplicationResumeStateContainer>(null);

		// Token: 0x040030EA RID: 12522
		private static int s_domainCount = 0;

		// Token: 0x040030EB RID: 12523
		private static object s_domainCountLock = new object();

		// Token: 0x02000A55 RID: 2645
		private sealed class ApplicationResumeStateContainer
		{
			// Token: 0x06006ECA RID: 28362 RVA: 0x0018AB1D File Offset: 0x00188D1D
			internal ApplicationResumeStateContainer(HostingEnvironment hostEnv, IntPtr resumeState)
			{
				this._hostEnv = hostEnv;
				this._resumeState = resumeState;
			}

			// Token: 0x06006ECB RID: 28363 RVA: 0x0018AB33 File Offset: 0x00188D33
			internal void Resume()
			{
				ThreadPool.UnsafeQueueUserWorkItem(ApplicationManager.ApplicationResumeStateContainer._tpCallback, this);
			}

			// Token: 0x06006ECC RID: 28364 RVA: 0x0018AB44 File Offset: 0x00188D44
			private static void ResumeCallback(object state)
			{
				ApplicationManager.ApplicationResumeStateContainer applicationResumeStateContainer = (ApplicationManager.ApplicationResumeStateContainer)state;
				try
				{
					applicationResumeStateContainer._hostEnv.ResumeApplication(applicationResumeStateContainer._resumeState);
				}
				catch (AppDomainUnloadedException)
				{
				}
			}

			// Token: 0x04003B6A RID: 15210
			private static readonly WaitCallback _tpCallback = new WaitCallback(ApplicationManager.ApplicationResumeStateContainer.ResumeCallback);

			// Token: 0x04003B6B RID: 15211
			private readonly HostingEnvironment _hostEnv;

			// Token: 0x04003B6C RID: 15212
			private readonly IntPtr _resumeState;
		}

		// Token: 0x02000A56 RID: 2646
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		private static class AspNetAppDomainManager
		{
			// Token: 0x06006ECE RID: 28366 RVA: 0x0018AB94 File Offset: 0x00188D94
			internal static Type GetAspNetAppDomainManagerType(bool overrideHostExecutionContextManager, bool overrideHostSecurityManager)
			{
				if (!overrideHostExecutionContextManager && !overrideHostSecurityManager)
				{
					return null;
				}
				Type typeFromHandle = typeof(ApplicationManager.AspNetAppDomainManager.AspNetAppDomainManagerImpl<, >);
				return typeFromHandle.MakeGenericType(new Type[]
				{
					overrideHostExecutionContextManager ? typeof(AspNetHostExecutionContextManager) : typeof(object),
					overrideHostSecurityManager ? typeof(ApplicationManager.AspNetAppDomainManager.AspNetHostSecurityManager) : typeof(object)
				});
			}

			// Token: 0x02000A98 RID: 2712
			private sealed class AspNetAppDomainManagerImpl<THostExecutionContextManager, THostSecurityManager> : AppDomainManager where THostExecutionContextManager : class, new() where THostSecurityManager : class, new()
			{
				// Token: 0x17001E51 RID: 7761
				// (get) Token: 0x06006F6F RID: 28527 RVA: 0x0018C99F File Offset: 0x0018AB9F
				public override HostExecutionContextManager HostExecutionContextManager
				{
					get
					{
						return this._hostExecutionContextManager ?? base.HostExecutionContextManager;
					}
				}

				// Token: 0x17001E52 RID: 7762
				// (get) Token: 0x06006F70 RID: 28528 RVA: 0x0018C9B1 File Offset: 0x0018ABB1
				public override HostSecurityManager HostSecurityManager
				{
					get
					{
						return this._hostSecurityManager ?? base.HostSecurityManager;
					}
				}

				// Token: 0x06006F71 RID: 28529 RVA: 0x0018C9C4 File Offset: 0x0018ABC4
				private static HostExecutionContextManager CreateHostExecutionContextManager()
				{
					object obj = new THostExecutionContextManager();
					return obj as HostExecutionContextManager;
				}

				// Token: 0x06006F72 RID: 28530 RVA: 0x0018C9E4 File Offset: 0x0018ABE4
				private static HostSecurityManager CreateHostSecurityManager()
				{
					object obj = new THostSecurityManager();
					return obj as HostSecurityManager;
				}

				// Token: 0x04003C0A RID: 15370
				private readonly HostExecutionContextManager _hostExecutionContextManager = ApplicationManager.AspNetAppDomainManager.AspNetAppDomainManagerImpl<THostExecutionContextManager, THostSecurityManager>.CreateHostExecutionContextManager();

				// Token: 0x04003C0B RID: 15371
				private readonly HostSecurityManager _hostSecurityManager = ApplicationManager.AspNetAppDomainManager.AspNetAppDomainManagerImpl<THostExecutionContextManager, THostSecurityManager>.CreateHostSecurityManager();
			}

			// Token: 0x02000A99 RID: 2713
			private sealed class AspNetHostSecurityManager : HostSecurityManager
			{
				// Token: 0x17001E53 RID: 7763
				// (get) Token: 0x06006F74 RID: 28532 RVA: 0x0018CA20 File Offset: 0x0018AC20
				public override HostSecurityManagerOptions Flags
				{
					get
					{
						return HostSecurityManagerOptions.HostResolvePolicy;
					}
				}

				// Token: 0x06006F75 RID: 28533 RVA: 0x0018CA24 File Offset: 0x0018AC24
				[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.SerializationFormatter)]
				public override PermissionSet ResolvePolicy(Evidence evidence)
				{
					if (base.ResolvePolicy(evidence).IsUnrestricted())
					{
						return this.FullTrust;
					}
					if (!string.IsNullOrEmpty(HttpRuntime.HostSecurityPolicyResolverType) && this.hostSecurityPolicyResolver == null)
					{
						this.hostSecurityPolicyResolver = Activator.CreateInstance(Type.GetType(HttpRuntime.HostSecurityPolicyResolverType)) as HostSecurityPolicyResolver;
					}
					if (this.hostSecurityPolicyResolver != null)
					{
						switch (this.hostSecurityPolicyResolver.ResolvePolicy(evidence))
						{
						case HostSecurityPolicyResults.FullTrust:
							return this.FullTrust;
						case HostSecurityPolicyResults.AppDomainTrust:
							return HttpRuntime.NamedPermissionSet;
						case HostSecurityPolicyResults.Nothing:
							return this.Nothing;
						}
					}
					if (HttpRuntime.PolicyLevel == null || HttpRuntime.PolicyLevel.Resolve(evidence).PermissionSet.IsUnrestricted())
					{
						return this.FullTrust;
					}
					if (HttpRuntime.PolicyLevel.Resolve(evidence).PermissionSet.Equals(this.Nothing))
					{
						return this.Nothing;
					}
					return HttpRuntime.NamedPermissionSet;
				}

				// Token: 0x04003C0C RID: 15372
				private PermissionSet Nothing = new PermissionSet(PermissionState.None);

				// Token: 0x04003C0D RID: 15373
				private PermissionSet FullTrust = new PermissionSet(PermissionState.Unrestricted);

				// Token: 0x04003C0E RID: 15374
				private HostSecurityPolicyResolver hostSecurityPolicyResolver;
			}
		}

		// Token: 0x02000A57 RID: 2647
		private sealed class AppDomainSwitches
		{
			// Token: 0x06006ECF RID: 28367 RVA: 0x0018ABFC File Offset: 0x00188DFC
			public void Apply(AppDomainSetup setup)
			{
				List<string> list = new List<string>();
				if (this.UseLegacyCas)
				{
					list.Add("NetFx40_LegacySecurityPolicy");
				}
				if (this.UseRandomizedStringHashAlgorithm)
				{
					list.Add("UseRandomizedStringHashAlgorithm");
				}
				if (list.Count > 0)
				{
					setup.SetCompatibilitySwitches(list);
				}
			}

			// Token: 0x04003B6D RID: 15213
			public bool UseLegacyCas;

			// Token: 0x04003B6E RID: 15214
			public bool UseRandomizedStringHashAlgorithm;
		}

		// Token: 0x02000A58 RID: 2648
		private static class EnvironmentInfo
		{
			// Token: 0x06006ED1 RID: 28369 RVA: 0x0018AC45 File Offset: 0x00188E45
			private static bool GetIsStringHashCodeRandomizationDetected()
			{
				return StringComparer.InvariantCultureIgnoreCase.GetHashCode("The quick brown fox jumps over the lazy dog.") != 1883137582;
			}

			// Token: 0x06006ED2 RID: 28370 RVA: 0x0018AC60 File Offset: 0x00188E60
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

			// Token: 0x04003B6F RID: 15215
			public static readonly bool IsStringHashCodeRandomizationDetected = ApplicationManager.EnvironmentInfo.GetIsStringHashCodeRandomizationDetected();

			// Token: 0x04003B70 RID: 15216
			public static readonly bool WasLaunchedFromDevelopmentEnvironment = ApplicationManager.EnvironmentInfo.GetWasLaunchedFromDevelopmentEnvironmentValue();
		}
	}
}
