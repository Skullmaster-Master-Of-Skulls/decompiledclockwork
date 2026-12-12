using System;

namespace System.Web.Management
{
	/// <summary>Provides information about security failures. </summary>
	// Token: 0x02000194 RID: 404
	public class WebFailureAuditEvent : WebAuditEvent
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebFailureAuditEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		// Token: 0x0600159C RID: 5532 RVA: 0x00042A74 File Offset: 0x00040C74
		protected internal WebFailureAuditEvent(string message, object eventSource, int eventCode)
			: base(message, eventSource, eventCode)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebFailureAuditEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event. </param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event.</param>
		// Token: 0x0600159D RID: 5533 RVA: 0x00042A7F File Offset: 0x00040C7F
		protected internal WebFailureAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x00042A8C File Offset: 0x00040C8C
		internal WebFailureAuditEvent()
		{
		}

		/// <summary>Increments the Audit Failure Events Raised performance counter.</summary>
		// Token: 0x0600159F RID: 5535 RVA: 0x00042A94 File Offset: 0x00040C94
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.AUDIT_FAIL);
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.GLOBAL_AUDIT_FAIL);
		}
	}
}
