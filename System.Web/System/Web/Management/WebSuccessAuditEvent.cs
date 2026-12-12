using System;

namespace System.Web.Management
{
	/// <summary>Provides information about successful security events.</summary>
	// Token: 0x02000197 RID: 407
	public class WebSuccessAuditEvent : WebAuditEvent
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebSuccessAuditEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event.</param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		// Token: 0x060015AD RID: 5549 RVA: 0x00042A74 File Offset: 0x00040C74
		protected internal WebSuccessAuditEvent(string message, object eventSource, int eventCode)
			: base(message, eventSource, eventCode)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.WebSuccessAuditEvent" /> class using the supplied parameters.</summary>
		/// <param name="message">The event description. </param>
		/// <param name="eventSource">The object that is the source of the event. </param>
		/// <param name="eventCode">The code associated with the event. When you implement a custom event, the event code must be greater than <see cref="F:System.Web.Management.WebEventCodes.WebExtendedBase" />.</param>
		/// <param name="eventDetailCode">The <see cref="T:System.Web.Management.WebEventCodes" /> value that specifies the detailed identifier for the event.</param>
		// Token: 0x060015AE RID: 5550 RVA: 0x00042A7F File Offset: 0x00040C7F
		protected internal WebSuccessAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00042A8C File Offset: 0x00040C8C
		internal WebSuccessAuditEvent()
		{
		}

		/// <summary>Increments the Audit Success Events Raised performance counter.</summary>
		// Token: 0x060015B0 RID: 5552 RVA: 0x00042CA7 File Offset: 0x00040EA7
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.AUDIT_SUCCESS);
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.GLOBAL_AUDIT_SUCCESS);
		}
	}
}
