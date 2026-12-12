using System;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// Kind of collection (applied to Properties)
	/// </summary>
	// Token: 0x02000355 RID: 853
	public enum CollectionKind
	{
		/// <summary>
		/// Property is not a Collection
		/// </summary>
		// Token: 0x04000A6D RID: 2669
		None,
		/// <summary>
		/// Collection has Bag semantics( unordered and duplicates ok)
		/// </summary>
		// Token: 0x04000A6E RID: 2670
		Bag,
		/// <summary>
		/// Collection has List semantics
		/// (Order is deterministic and duplicates ok)
		/// </summary>
		// Token: 0x04000A6F RID: 2671
		List
	}
}
