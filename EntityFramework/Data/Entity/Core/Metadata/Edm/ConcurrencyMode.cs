using System;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// The concurrency mode for properties.
	/// </summary>
	// Token: 0x02000359 RID: 857
	public enum ConcurrencyMode
	{
		/// <summary>
		/// Default concurrency mode: the property is never validated
		/// at write time
		/// </summary>
		// Token: 0x04000A76 RID: 2678
		None,
		/// <summary>
		/// Fixed concurrency mode: the property is always validated at
		/// write time
		/// </summary>
		// Token: 0x04000A77 RID: 2679
		Fixed
	}
}
