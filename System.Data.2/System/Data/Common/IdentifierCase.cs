using System;

namespace System.Data.Common
{
	/// <summary>Specifies how identifiers are treated by the data source when searching the system catalog.</summary>
	// Token: 0x02000303 RID: 771
	public enum IdentifierCase
	{
		/// <summary>The data source has ambiguous rules regarding identifier case and cannot discern this information.</summary>
		// Token: 0x04001D61 RID: 7521
		Unknown,
		/// <summary>The data source ignores identifier case when searching the system catalog. The identifiers "ab" and "AB" will match.</summary>
		// Token: 0x04001D62 RID: 7522
		Insensitive,
		/// <summary>The data source distinguishes identifier case when searching the system catalog. The identifiers "ab" and "AB" will not match.</summary>
		// Token: 0x04001D63 RID: 7523
		Sensitive
	}
}
