using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Atom metadata description for a collection (in a workspace).
	/// </summary>
	// Token: 0x0200026C RID: 620
	public sealed class AtomResourceCollectionMetadata
	{
		/// <summary>Gets or sets the title of the collection.</summary>
		/// <returns>The title of the collection.</returns>
		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x0004C8E1 File Offset: 0x0004AAE1
		// (set) Token: 0x06001474 RID: 5236 RVA: 0x0004C8E9 File Offset: 0x0004AAE9
		public AtomTextConstruct Title { get; set; }

		/// <summary>Gets or sets the accept range of media types for this collection.</summary>
		/// <returns>The accept range of media types for this collection.</returns>
		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x0004C8F2 File Offset: 0x0004AAF2
		// (set) Token: 0x06001476 RID: 5238 RVA: 0x0004C8FA File Offset: 0x0004AAFA
		public string Accept { get; set; }

		/// <summary>Gets or sets the categories for this collection.</summary>
		/// <returns>The categories for this collection.</returns>
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x0004C903 File Offset: 0x0004AB03
		// (set) Token: 0x06001478 RID: 5240 RVA: 0x0004C90B File Offset: 0x0004AB0B
		public AtomCategoriesMetadata Categories { get; set; }
	}
}
