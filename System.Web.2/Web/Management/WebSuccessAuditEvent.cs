using System;
using System.Security.Permissions;

namespace System.Web.Management
{
	// Token: 0x020002F2 RID: 754
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WebSuccessAuditEvent : WebAuditEvent
	{
		// Token: 0x060025C3 RID: 9667 RVA: 0x000A1F63 File Offset: 0x000A0F63
		protected internal WebSuccessAuditEvent(string message, object eventSource, int eventCode)
			: base(message, eventSource, eventCode)
		{
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x000A1F6E File Offset: 0x000A0F6E
		protected internal WebSuccessAuditEvent(string message, object eventSource, int eventCode, int eventDetailCode)
			: base(message, eventSource, eventCode, eventDetailCode)
		{
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x000A1F7B File Offset: 0x000A0F7B
		internal WebSuccessAuditEvent()
		{
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x000A1F83 File Offset: 0x000A0F83
		protected internal override void IncrementPerfCounters()
		{
			base.IncrementPerfCounters();
			PerfCounters.IncrementCounter(AppPerfCounter.AUDIT_SUCCESS);
			PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.GLOBAL_AUDIT_SUCCESS);
		}
	}
}
