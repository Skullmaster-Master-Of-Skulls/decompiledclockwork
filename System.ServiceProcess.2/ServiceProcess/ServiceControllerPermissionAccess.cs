using System;

namespace System.ServiceProcess
{
	/// <summary>Defines access levels used by <see cref="T:System.ServiceProcess.ServiceController" /> permission classes.</summary>
	// Token: 0x02000012 RID: 18
	[Flags]
	public enum ServiceControllerPermissionAccess
	{
		/// <summary>The <see cref="T:System.ServiceProcess.ServiceController" /> has no permissions.</summary>
		// Token: 0x04000183 RID: 387
		None = 0,
		/// <summary>The <see cref="T:System.ServiceProcess.ServiceController" /> can connect to, but not control, existing services.</summary>
		// Token: 0x04000184 RID: 388
		Browse = 2,
		/// <summary>The <see cref="T:System.ServiceProcess.ServiceController" /> can connect to and control existing services.</summary>
		// Token: 0x04000185 RID: 389
		Control = 6
	}
}
