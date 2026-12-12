using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the way values are compared in search filters.
	/// </summary>
	// Token: 0x020001EE RID: 494
	public enum ComparisonMode
	{
		/// <summary>
		/// The comparison is exact.
		/// </summary>
		// Token: 0x04000D60 RID: 3424
		Exact,
		/// <summary>
		/// The comparison ignores casing.
		/// </summary>
		// Token: 0x04000D61 RID: 3425
		IgnoreCase,
		/// <summary>
		/// The comparison ignores spacing characters.
		/// </summary>
		// Token: 0x04000D62 RID: 3426
		IgnoreNonSpacingCharacters,
		/// <summary>
		/// The comparison ignores casing and spacing characters.
		/// </summary>
		// Token: 0x04000D63 RID: 3427
		IgnoreCaseAndNonSpacingCharacters
	}
}
