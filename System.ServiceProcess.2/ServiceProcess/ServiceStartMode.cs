using System;

namespace System.ServiceProcess
{
	/// <summary>Indicates the start mode of the service.</summary>
	// Token: 0x0200001A RID: 26
	public enum ServiceStartMode
	{
		/// <summary>Indicates that the service is started only manually, by a user (using the Service Control Manager) or by an application.</summary>
		// Token: 0x040001A7 RID: 423
		Manual = 3,
		/// <summary>Indicates that the service is to be started (or was started) by the operating system, at system start-up. If an automatically started service depends on a manually started service, the manually started service is also started automatically at system startup.</summary>
		// Token: 0x040001A8 RID: 424
		Automatic = 2,
		/// <summary>Indicates that the service is disabled, so that it cannot be started by a user or application.</summary>
		// Token: 0x040001A9 RID: 425
		Disabled = 4,
		/// <summary>Indicates that the service is a device driver started by the system loader. This value is valid only for device drivers.</summary>
		// Token: 0x040001AA RID: 426
		Boot = 0,
		/// <summary>Indicates that the service is a device driver started by the <see langword="IOInitSystem" /> function. This value is valid only for device drivers.</summary>
		// Token: 0x040001AB RID: 427
		System
	}
}
