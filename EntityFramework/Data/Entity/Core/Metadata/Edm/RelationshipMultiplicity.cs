using System;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// Represents the multiplicity information about the end of a relationship type
	/// </summary>
	// Token: 0x020004FD RID: 1277
	public enum RelationshipMultiplicity
	{
		/// <summary>
		/// Lower Bound is Zero and Upper Bound is One
		/// </summary>
		// Token: 0x04001227 RID: 4647
		ZeroOrOne,
		/// <summary>
		/// Both lower bound and upper bound is one
		/// </summary>
		// Token: 0x04001228 RID: 4648
		One,
		/// <summary>
		/// Lower bound is zero and upper bound is null
		/// </summary>
		// Token: 0x04001229 RID: 4649
		Many
	}
}
