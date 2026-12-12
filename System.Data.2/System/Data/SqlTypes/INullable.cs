using System;

namespace System.Data.SqlTypes
{
	/// <summary>All the <see cref="N:System.Data.SqlTypes" /> objects and structures implement the <see langword="INullable" /> interface.</summary>
	// Token: 0x0200014E RID: 334
	public interface INullable
	{
		/// <summary>Indicates whether a structure is null. This property is read-only.</summary>
		/// <returns>
		///   <see cref="T:System.Data.SqlTypes.SqlBoolean" />
		///   <see langword="true" /> if the value of this object is null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600136E RID: 4974
		bool IsNull { get; }
	}
}
