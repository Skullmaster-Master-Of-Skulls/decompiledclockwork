using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents an EDM boolean value.
	/// </summary>
	// Token: 0x02000069 RID: 105
	public interface IEdmBooleanValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Gets a value indicating whether the value of this boolean value is true or false.
		/// </summary>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001B4 RID: 436
		bool Value { get; }
	}
}
