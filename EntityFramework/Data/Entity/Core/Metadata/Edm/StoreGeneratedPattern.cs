using System;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// The pattern for Server Generated Properties.
	/// </summary>
	// Token: 0x02000393 RID: 915
	public enum StoreGeneratedPattern
	{
		/// <summary>
		/// Not a Server Generated Property. This is the default.
		/// </summary>
		// Token: 0x04000BB7 RID: 2999
		None,
		/// <summary>
		/// A value is generated on INSERT, and remains unchanged on update.
		/// </summary>
		// Token: 0x04000BB8 RID: 3000
		Identity,
		/// <summary>
		/// A value is generated on both INSERT and UPDATE.
		/// </summary>
		// Token: 0x04000BB9 RID: 3001
		Computed
	}
}
