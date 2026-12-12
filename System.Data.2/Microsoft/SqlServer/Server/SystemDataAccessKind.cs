using System;

namespace Microsoft.SqlServer.Server
{
	/// <summary>Describes the type of access to system data for a user-defined method or function.</summary>
	// Token: 0x02000059 RID: 89
	[Serializable]
	public enum SystemDataAccessKind
	{
		/// <summary>The method or function does not access system data.</summary>
		// Token: 0x040001AC RID: 428
		None,
		/// <summary>The method or function reads system data.</summary>
		// Token: 0x040001AD RID: 429
		Read
	}
}
