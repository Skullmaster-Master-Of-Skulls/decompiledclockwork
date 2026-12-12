using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Enumerates the EDM property concurrency modes.
	/// </summary>
	// Token: 0x020001B8 RID: 440
	public enum EdmConcurrencyMode
	{
		/// <summary>
		/// Denotes a property that should be used for optimistic concurrency checks.
		/// </summary>
		// Token: 0x040004E3 RID: 1251
		None,
		/// <summary>
		/// Denotes a property that should not be used for optimistic concurrency checks.
		/// </summary>
		// Token: 0x040004E4 RID: 1252
		Fixed
	}
}
