using System;

namespace System.Net.NetworkInformation
{
	/// <summary>Specifies permission to access information about network interfaces and traffic statistics.</summary>
	// Token: 0x020002E0 RID: 736
	[Flags]
	public enum NetworkInformationAccess
	{
		/// <summary>No access to network information.</summary>
		// Token: 0x04001A39 RID: 6713
		None = 0,
		/// <summary>Read access to network information.</summary>
		// Token: 0x04001A3A RID: 6714
		Read = 1,
		/// <summary>Ping access to network information.</summary>
		// Token: 0x04001A3B RID: 6715
		Ping = 4
	}
}
