using System;

namespace System.ServiceProcess
{
	/// <summary>Indicates the current state of the service.</summary>
	// Token: 0x02000016 RID: 22
	public enum ServiceControllerStatus
	{
		/// <summary>The service continue is pending. This corresponds to the Win32 <see langword="SERVICE_CONTINUE_PENDING" /> constant, which is defined as 0x00000005.</summary>
		// Token: 0x0400018E RID: 398
		ContinuePending = 5,
		/// <summary>The service is paused. This corresponds to the Win32 <see langword="SERVICE_PAUSED" /> constant, which is defined as 0x00000007.</summary>
		// Token: 0x0400018F RID: 399
		Paused = 7,
		/// <summary>The service pause is pending. This corresponds to the Win32 <see langword="SERVICE_PAUSE_PENDING" /> constant, which is defined as 0x00000006.</summary>
		// Token: 0x04000190 RID: 400
		PausePending = 6,
		/// <summary>The service is running. This corresponds to the Win32 <see langword="SERVICE_RUNNING" /> constant, which is defined as 0x00000004.</summary>
		// Token: 0x04000191 RID: 401
		Running = 4,
		/// <summary>The service is starting. This corresponds to the Win32 <see langword="SERVICE_START_PENDING" /> constant, which is defined as 0x00000002.</summary>
		// Token: 0x04000192 RID: 402
		StartPending = 2,
		/// <summary>The service is not running. This corresponds to the Win32 <see langword="SERVICE_STOPPED" /> constant, which is defined as 0x00000001.</summary>
		// Token: 0x04000193 RID: 403
		Stopped = 1,
		/// <summary>The service is stopping. This corresponds to the Win32 <see langword="SERVICE_STOP_PENDING" /> constant, which is defined as 0x00000003.</summary>
		// Token: 0x04000194 RID: 404
		StopPending = 3
	}
}
