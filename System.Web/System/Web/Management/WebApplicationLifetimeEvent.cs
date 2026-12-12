using System;

namespace System.Web.Management
{
	/// <summary>Represents a significant event in the lifetime of an application.</summary>
	// Token: 0x0200018E RID: 398
	public class WebApplicationLifetimeEvent : WebManagementEvent
	{
		/// <summary>Initializes the <see cref="T:System.Web.Management.WebApplicationLifetimeEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The message associated with the event. </param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		// Token: 0x06001566 RID: 5478 RVA: 0x00041F7B File Offset: 0x0004017B
		protected internal WebApplicationLifetimeEvent(string message, object eventSource, int eventCode)
			: base(message, eventSource, eventCode)
		{
		}

		/// <summary>Initializes the <see cref="T:System.Web.Management.WebApplicationLifetimeEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The message associated with the event.</param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event. </param>
		// Token: 0x06001567 RID: 5479 RVA: 0x00041F86 File Offset: 0x00040186
		protected internal WebApplicationLifetimeEvent(string message, object eventSource, int eventCode, int eventDetailCode)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x00041F07 File Offset: 0x00040107
		internal WebApplicationLifetimeEvent()
		{
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x00041F94 File Offset: 0x00040194
		internal static int DetailCodeFromShutdownReason(ApplicationShutdownReason reason)
		{
			switch (reason)
			{
			case ApplicationShutdownReason.HostingEnvironment:
				return 50002;
			case ApplicationShutdownReason.ChangeInGlobalAsax:
				return 50003;
			case ApplicationShutdownReason.ConfigurationChange:
				return 50004;
			case ApplicationShutdownReason.UnloadAppDomainCalled:
				return 50005;
			case ApplicationShutdownReason.ChangeInSecurityPolicyFile:
				return 50006;
			case ApplicationShutdownReason.BinDirChangeOrDirectoryRename:
				return 50007;
			case ApplicationShutdownReason.BrowsersDirChangeOrDirectoryRename:
				return 50008;
			case ApplicationShutdownReason.CodeDirChangeOrDirectoryRename:
				return 50009;
			case ApplicationShutdownReason.ResourcesDirChangeOrDirectoryRename:
				return 50010;
			case ApplicationShutdownReason.IdleTimeout:
				return 50011;
			case ApplicationShutdownReason.PhysicalApplicationPathChanged:
				return 50012;
			case ApplicationShutdownReason.HttpRuntimeClose:
				return 50013;
			case ApplicationShutdownReason.InitializationError:
				return 50014;
			case ApplicationShutdownReason.MaxRecompilationsReached:
				return 50015;
			case ApplicationShutdownReason.BuildManagerChange:
				return 50017;
			default:
				return 50001;
			}
		}

		/// <summary>Used internally to increment performance counters.</summary>
		// Token: 0x0600156A RID: 5482 RVA: 0x00042046 File Offset: 0x00040246
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.EVENTS_APP);
		}
	}
}
