using System;

namespace System.ServiceProcess
{
	/// <summary>Represents the type of the service.</summary>
	// Token: 0x0200001B RID: 27
	[Flags]
	public enum ServiceType
	{
		/// <summary>A service for a hardware device that requires its own driver.</summary>
		// Token: 0x040001AD RID: 429
		Adapter = 4,
		/// <summary>A file system driver, which is also a Kernel device driver.</summary>
		// Token: 0x040001AE RID: 430
		FileSystemDriver = 2,
		/// <summary>A service that can communicate with the desktop.</summary>
		// Token: 0x040001AF RID: 431
		InteractiveProcess = 256,
		/// <summary>A Kernel device driver such as a hard disk or other low-level hardware device driver.</summary>
		// Token: 0x040001B0 RID: 432
		KernelDriver = 1,
		/// <summary>A file system driver used during startup to determine the file systems present on the system.</summary>
		// Token: 0x040001B1 RID: 433
		RecognizerDriver = 8,
		/// <summary>A Win32 program that can be started by the Service Controller and that obeys the service control protocol. This type of Win32 service runs in a process by itself.</summary>
		// Token: 0x040001B2 RID: 434
		Win32OwnProcess = 16,
		/// <summary>A Win32 service that can share a process with other Win32 services.</summary>
		// Token: 0x040001B3 RID: 435
		Win32ShareProcess = 32
	}
}
