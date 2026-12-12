using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// The enum of property kinds.
	/// </summary>
	// Token: 0x0200011E RID: 286
	public enum ODataPropertyKind
	{
		/// <summary>
		/// Unspecified property kind or if the property is not a key property, an etag property or an open property.
		/// </summary>
		// Token: 0x040002E1 RID: 737
		Unspecified,
		/// <summary>
		/// The property is a key property.
		/// </summary>
		// Token: 0x040002E2 RID: 738
		Key,
		/// <summary>
		/// The property is an etag property
		/// </summary>
		// Token: 0x040002E3 RID: 739
		ETag,
		/// <summary>
		/// The property is an open property
		/// </summary>
		// Token: 0x040002E4 RID: 740
		Open
	}
}
