using System;

namespace System.ServiceProcess
{
	/// <summary>Indicates the system's power status.</summary>
	// Token: 0x0200000C RID: 12
	public enum PowerBroadcastStatus
	{
		/// <summary>Battery power is low.</summary>
		// Token: 0x0400014B RID: 331
		BatteryLow = 9,
		/// <summary>An Advanced Power Management (APM) BIOS signaled an APM OEM event.</summary>
		// Token: 0x0400014C RID: 332
		OemEvent = 11,
		/// <summary>A change in the power status of the computer is detected, such as a switch from battery power to A/C. The system also broadcasts this event when remaining battery power slips below the threshold specified by the user or if the battery power changes by a specified percentage.</summary>
		// Token: 0x0400014D RID: 333
		PowerStatusChange = 10,
		/// <summary>The system has requested permission to suspend the computer. An application that grants permission should carry out preparations for the suspension before returning.</summary>
		// Token: 0x0400014E RID: 334
		QuerySuspend = 0,
		/// <summary>The system was denied permission to suspend the computer. This status is broadcast if any application or driver denied a previous <see langword="QuerySuspend" /> status.</summary>
		// Token: 0x0400014F RID: 335
		QuerySuspendFailed = 2,
		/// <summary>The computer has woken up automatically to handle an event.</summary>
		// Token: 0x04000150 RID: 336
		ResumeAutomatic = 18,
		/// <summary>The system has resumed operation after a critical suspension caused by a failing battery.</summary>
		// Token: 0x04000151 RID: 337
		ResumeCritical = 6,
		/// <summary>The system has resumed operation after being suspended.</summary>
		// Token: 0x04000152 RID: 338
		ResumeSuspend,
		/// <summary>The computer is about to enter a suspended state. This event is typically broadcast when all applications and installable drivers have returned <see langword="true" /> to a previous <see langword="QuerySuspend" /> state.</summary>
		// Token: 0x04000153 RID: 339
		Suspend = 4
	}
}
