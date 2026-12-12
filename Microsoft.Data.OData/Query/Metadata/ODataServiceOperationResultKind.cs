using System;

namespace Microsoft.Data.OData.Query.Metadata
{
	/// <summary>
	/// Use this type to describe the kind of results returned by a service
	/// operation.
	/// </summary>
	// Token: 0x020000A3 RID: 163
	internal enum ODataServiceOperationResultKind
	{
		/// <summary>
		/// A single direct value which cannot be further composed.
		/// </summary>
		// Token: 0x04000124 RID: 292
		DirectValue,
		/// <summary>
		/// An enumeration of values which cannot be further composed.
		/// </summary>
		// Token: 0x04000125 RID: 293
		Enumeration,
		/// <summary>
		/// A queryable object which returns multiple elements.
		/// </summary>
		// Token: 0x04000126 RID: 294
		QueryWithMultipleResults,
		/// <summary>
		/// A queryable object which returns a single element.
		/// </summary>
		// Token: 0x04000127 RID: 295
		QueryWithSingleResult,
		/// <summary>
		/// No result return.
		/// </summary>
		// Token: 0x04000128 RID: 296
		Void
	}
}
