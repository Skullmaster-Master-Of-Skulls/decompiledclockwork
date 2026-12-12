using System;
using System.Diagnostics;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000528 RID: 1320
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	internal static class CompModSwitches
	{
		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x000DFF4D File Offset: 0x000DE14D
		public static BooleanSwitch CommonDesignerServices
		{
			get
			{
				if (CompModSwitches.commonDesignerServices == null)
				{
					CompModSwitches.commonDesignerServices = new BooleanSwitch("CommonDesignerServices", "Assert if any common designer service is not found.");
				}
				return CompModSwitches.commonDesignerServices;
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x060031EF RID: 12783 RVA: 0x000DFF75 File Offset: 0x000DE175
		public static TraceSwitch EventLog
		{
			get
			{
				if (CompModSwitches.eventLog == null)
				{
					CompModSwitches.eventLog = new TraceSwitch("EventLog", "Enable tracing for the EventLog component.");
				}
				return CompModSwitches.eventLog;
			}
		}

		// Token: 0x0400293F RID: 10559
		private static volatile BooleanSwitch commonDesignerServices;

		// Token: 0x04002940 RID: 10560
		private static volatile TraceSwitch eventLog;
	}
}
