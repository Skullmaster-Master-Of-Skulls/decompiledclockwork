using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents an EDM enumeration type value.
	/// </summary>
	// Token: 0x02000126 RID: 294
	public interface IEdmEnumValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Gets the underlying type value of the enumeration type.
		/// </summary>
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060005C2 RID: 1474
		IEdmPrimitiveValue Value { get; }
	}
}
