using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Keyword enum values related to the URI query syntax
	/// such as $metadata, $count, $value, etc.
	/// </summary>
	// Token: 0x020000AF RID: 175
	internal enum KeywordKind
	{
		/// <summary>A segment name in a URI that indicates metadata is being requested.</summary>
		// Token: 0x0400015C RID: 348
		Metadata,
		/// <summary>A segment name in a URI that indicates a plain primitive value is being requested.</summary>
		// Token: 0x0400015D RID: 349
		Value,
		/// <summary>A segment name in a URI that indicates batch is being requested.</summary>
		// Token: 0x0400015E RID: 350
		Batch,
		/// <summary>A segment name in a URI that indicates that this is an entity reference link operation.</summary>
		// Token: 0x0400015F RID: 351
		Links,
		/// <summary>A segment name in a URI that indicates that this is a count operation.</summary>
		// Token: 0x04000160 RID: 352
		Count
	}
}
