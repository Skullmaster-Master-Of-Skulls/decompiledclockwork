using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents an EDM integer value.
	/// </summary>
	// Token: 0x02000051 RID: 81
	public interface IEdmGuidValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Gets the definition of this guid value.
		/// </summary>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000136 RID: 310
		Guid Value { get; }
	}
}
