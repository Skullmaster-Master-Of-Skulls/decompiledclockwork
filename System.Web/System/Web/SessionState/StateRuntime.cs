using System;
using System.Security.Permissions;
using System.Web.Configuration;

namespace System.Web.SessionState
{
	/// <summary>Manages session data stored in the ASP.NET state service. This class cannot be inherited.</summary>
	// Token: 0x02000138 RID: 312
	[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	public sealed class StateRuntime : IStateRuntime
	{
		// Token: 0x060012B6 RID: 4790 RVA: 0x0003578C File Offset: 0x0003398C
		static StateRuntime()
		{
			WebConfigurationFileMap webConfigurationFileMap = new WebConfigurationFileMap();
			UserMapPath userMapPath = new UserMapPath(webConfigurationFileMap);
			HttpConfigurationSystem.EnsureInit(userMapPath, false, true);
			StateApplication stateApplication = new StateApplication();
			HttpApplicationFactory.SetCustomApplication(stateApplication);
			PerfCounters.OpenStateCounters();
			StateRuntime.ResetStateServerCounters();
		}

		/// <summary>Stops the processing of session data stored in the ASP.NET state server.</summary>
		// Token: 0x060012B8 RID: 4792 RVA: 0x000357C4 File Offset: 0x000339C4
		public void StopProcessing()
		{
			StateRuntime.ResetStateServerCounters();
			HttpRuntime.Close();
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x000357D0 File Offset: 0x000339D0
		private static void ResetStateServerCounters()
		{
			PerfCounters.SetStateServiceCounter(StateServicePerfCounter.STATE_SERVICE_SESSIONS_TOTAL, 0);
			PerfCounters.SetStateServiceCounter(StateServicePerfCounter.STATE_SERVICE_SESSIONS_ACTIVE, 0);
			PerfCounters.SetStateServiceCounter(StateServicePerfCounter.STATE_SERVICE_SESSIONS_TIMED_OUT, 0);
			PerfCounters.SetStateServiceCounter(StateServicePerfCounter.STATE_SERVICE_SESSIONS_ABANDONED, 0);
		}

		/// <summary>Used by the ASP.NET state server to process session data.</summary>
		/// <param name="tracker">An <see cref="T:System.IntPtr" /> pointer to an object stored in the unmanaged ASP.NET state server.</param>
		/// <param name="verb">The action to take on the object.</param>
		/// <param name="uri">An identifier for the session.</param>
		/// <param name="exclusive">The type of access to objects in the store.</param>
		/// <param name="timeout">The number of minutes the session data is stored.</param>
		/// <param name="lockCookieExists">A value that indicates whether the lock cookie exists in the original request from the ASP.NET Web server to the ASP.NET state server.</param>
		/// <param name="lockCookie">The owner of the lock on the session state.</param>
		/// <param name="contentLength">The length, in bytes, of the data stored for the session.</param>
		/// <param name="content">An <see cref="T:System.IntPtr" /> pointer to the content stored for the session in the unmanaged ASP.NET state server.</param>
		// Token: 0x060012BA RID: 4794 RVA: 0x000357F4 File Offset: 0x000339F4
		public void ProcessRequest(IntPtr tracker, int verb, string uri, int exclusive, int timeout, int lockCookieExists, int lockCookie, int contentLength, IntPtr content)
		{
			this.ProcessRequest(tracker, verb, uri, exclusive, 0, timeout, lockCookieExists, lockCookie, contentLength, content);
		}

		/// <summary>Used by the ASP.NET state server to process session data.</summary>
		/// <param name="tracker">An <see cref="T:System.IntPtr" /> pointer to an object stored in the unmanaged ASP.NET state server.</param>
		/// <param name="verb">The action to take on the object.</param>
		/// <param name="uri">An identifier for the session.</param>
		/// <param name="exclusive">The type of access to objects in the store.</param>
		/// <param name="extraFlags">A value that indicates whether the current session is an uninitialized, cookieless session.</param>
		/// <param name="timeout">The number of minutes the session data is stored.</param>
		/// <param name="lockCookieExists">A value that indicates whether the lock cookie exists in the original request from the ASP.NET Web server to the ASP.NET state server.</param>
		/// <param name="lockCookie">The owner of the lock on the session state.</param>
		/// <param name="contentLength">The length, in bytes, of the data stored for the session.</param>
		/// <param name="content">An <see cref="T:System.IntPtr" /> pointer to the content stored for the session in the unmanaged ASP.NET state server.</param>
		// Token: 0x060012BB RID: 4795 RVA: 0x00035818 File Offset: 0x00033A18
		public void ProcessRequest(IntPtr tracker, int verb, string uri, int exclusive, int extraFlags, int timeout, int lockCookieExists, int lockCookie, int contentLength, IntPtr content)
		{
			StateHttpWorkerRequest stateHttpWorkerRequest = new StateHttpWorkerRequest(tracker, (UnsafeNativeMethods.StateProtocolVerb)verb, uri, (UnsafeNativeMethods.StateProtocolExclusive)exclusive, extraFlags, timeout, lockCookieExists, lockCookie, contentLength, content);
			HttpRuntime.ProcessRequest(stateHttpWorkerRequest);
		}
	}
}
