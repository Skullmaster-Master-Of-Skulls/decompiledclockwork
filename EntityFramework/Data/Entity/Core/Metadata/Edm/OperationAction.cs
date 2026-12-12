using System;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// Represents the list of possible actions for delete operation
	/// </summary>
	// Token: 0x020004F3 RID: 1267
	public enum OperationAction
	{
		/// <summary>
		/// no action
		/// </summary>
		// Token: 0x040011E9 RID: 4585
		None,
		/// <summary>
		/// Cascade to other ends
		/// </summary>
		// Token: 0x040011EA RID: 4586
		Cascade
	}
}
