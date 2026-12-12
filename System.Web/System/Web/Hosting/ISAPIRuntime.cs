using System;
using System.Security.Permissions;
using System.Threading;
using System.Web.Management;
using System.Web.Util;

namespace System.Web.Hosting
{
	/// <summary>Manages <see cref="T:System.Web.HttpWorkerRequest" /> objects in the .NET Framework. This class cannot be inherited.</summary>
	// Token: 0x020007C0 RID: 1984
	public sealed class ISAPIRuntime : MarshalByRefObject, IISAPIRuntime, IISAPIRuntime2, IRegisteredObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Hosting.ISAPIRuntime" /> class. </summary>
		// Token: 0x06005F0D RID: 24333 RVA: 0x00047478 File Offset: 0x00045678
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public ISAPIRuntime()
		{
			HostingEnvironment.RegisterObject(this);
		}

		/// <summary>Gives the <see cref="T:System.Web.Hosting.ISAPIRuntime" /> object an infinite lifetime by preventing a lease from being created. </summary>
		/// <returns>
		///     <see langword="null" /> to prevent a lease from being created.</returns>
		// Token: 0x06005F0E RID: 24334 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object InitializeLifetimeService()
		{
			return null;
		}

		/// <summary>Starts processing all items in the worker process pipeline.</summary>
		// Token: 0x06005F0F RID: 24335 RVA: 0x00006164 File Offset: 0x00004364
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		public void StartProcessing()
		{
		}

		// Token: 0x06005F10 RID: 24336 RVA: 0x0014809F File Offset: 0x0014629F
		void IISAPIRuntime2.StartProcessing()
		{
			this.StartProcessing();
		}

		/// <summary>Stops processing the items in the worker process pipeline.</summary>
		// Token: 0x06005F11 RID: 24337 RVA: 0x0004763F File Offset: 0x0004583F
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		public void StopProcessing()
		{
			HostingEnvironment.UnregisterObject(this);
		}

		// Token: 0x06005F12 RID: 24338 RVA: 0x001480A7 File Offset: 0x001462A7
		void IISAPIRuntime2.StopProcessing()
		{
			this.StopProcessing();
		}

		/// <summary>Creates a new <see cref="T:System.Web.HttpWorkerRequest" /> object to process the current request.</summary>
		/// <param name="ecb">An ISAPI extension control block.</param>
		/// <param name="iWRType">0 to create an out-of-process request; otherwise, an in-process request is created.</param>
		/// <returns>0 if <see cref="T:System.Web.HttpWorkerRequest" /> was created successfully; otherwise, 1.</returns>
		// Token: 0x06005F13 RID: 24339 RVA: 0x001480B0 File Offset: 0x001462B0
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		public int ProcessRequest(IntPtr ecb, int iWRType)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (iWRType == 2)
			{
				intPtr = ecb;
				ecb = UnsafeNativeMethods.GetEcb(intPtr);
			}
			ISAPIWorkerRequest isapiworkerRequest = null;
			int num;
			try
			{
				bool flag = iWRType == 1;
				isapiworkerRequest = ISAPIWorkerRequest.CreateWorkerRequest(ecb, flag);
				isapiworkerRequest.Initialize();
				string appPathTranslated = isapiworkerRequest.GetAppPathTranslated();
				string appDomainAppPathInternal = HttpRuntime.AppDomainAppPathInternal;
				if (appDomainAppPathInternal == null || StringUtil.EqualsIgnoreCase(appPathTranslated, appDomainAppPathInternal))
				{
					HttpRuntime.ProcessRequestNoDemand(isapiworkerRequest);
					num = 0;
				}
				else
				{
					HttpRuntime.ShutdownAppDomain(ApplicationShutdownReason.PhysicalApplicationPathChanged, SR.GetString("Hosting_Phys_Path_Changed", new object[] { appDomainAppPathInternal, appPathTranslated }));
					num = 1;
				}
			}
			catch (Exception ex)
			{
				try
				{
					WebBaseEvent.RaiseRuntimeError(ex, this);
				}
				catch
				{
				}
				if (isapiworkerRequest == null || !(isapiworkerRequest.Ecb == IntPtr.Zero))
				{
					throw;
				}
				if (intPtr != IntPtr.Zero)
				{
					UnsafeNativeMethods.SetDoneWithSessionCalled(intPtr);
				}
				if (ex is ThreadAbortException)
				{
					Thread.ResetAbort();
				}
				num = 0;
			}
			return num;
		}

		// Token: 0x06005F14 RID: 24340 RVA: 0x001481A0 File Offset: 0x001463A0
		int IISAPIRuntime2.ProcessRequest(IntPtr ecb, int iWRType)
		{
			return this.ProcessRequest(ecb, iWRType);
		}

		/// <summary>Forces garbage collection.</summary>
		// Token: 0x06005F15 RID: 24341 RVA: 0x001481AC File Offset: 0x001463AC
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		public void DoGCCollect()
		{
			for (int i = 10; i > 0; i--)
			{
				GC.Collect();
			}
		}

		// Token: 0x06005F16 RID: 24342 RVA: 0x001481CB File Offset: 0x001463CB
		void IISAPIRuntime2.DoGCCollect()
		{
			this.DoGCCollect();
		}

		/// <summary>Requests a registered object to unregister.</summary>
		/// <param name="immediate">
		///       <see langword="true" /> to indicate that the registered object should unregister from the hosting environment before returning; otherwise, <see langword="false" />.</param>
		// Token: 0x06005F17 RID: 24343 RVA: 0x001481D3 File Offset: 0x001463D3
		void IRegisteredObject.Stop(bool immediate)
		{
			ISAPIRuntime.RemoveThisAppDomainFromUnmanagedTable();
			HostingEnvironment.UnregisterObject(this);
		}

		// Token: 0x06005F18 RID: 24344 RVA: 0x001481E0 File Offset: 0x001463E0
		internal static void RemoveThisAppDomainFromUnmanagedTable()
		{
			if (Interlocked.Exchange(ref ISAPIRuntime._isThisAppDomainRemovedFromUnmanagedTable, 1) != 0)
			{
				return;
			}
			try
			{
				string appDomainAppId = HttpRuntime.AppDomainAppId;
				if (appDomainAppId != null)
				{
					UnsafeNativeMethods.AppDomainRestart(appDomainAppId);
				}
				HttpRuntime.AddAppDomainTraceMessage(SR.GetString("App_Domain_Restart"));
			}
			catch
			{
			}
		}

		// Token: 0x0400318E RID: 12686
		private const int WORKER_REQUEST_TYPE_IN_PROC = 0;

		// Token: 0x0400318F RID: 12687
		private const int WORKER_REQUEST_TYPE_OOP = 1;

		// Token: 0x04003190 RID: 12688
		private const int WORKER_REQUEST_TYPE_IN_PROC_VERSION_2 = 2;

		// Token: 0x04003191 RID: 12689
		private static int _isThisAppDomainRemovedFromUnmanagedTable;
	}
}
