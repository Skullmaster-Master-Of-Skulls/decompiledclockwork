using System;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Describes the type of access to user data for a user-defined method or function.</summary>
	// Token: 0x02000058 RID: 88
	[Serializable]
	public enum DataAccessKind
	{
		/// <summary>The method or function does not access user data.</summary>
		// Token: 0x040001A9 RID: 425
		None,
		/// <summary>The method or function reads user data.</summary>
		// Token: 0x040001AA RID: 426
		Read
	}
}
