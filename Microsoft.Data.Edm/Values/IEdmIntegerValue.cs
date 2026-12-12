using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents an EDM integer value.
	/// </summary>
	// Token: 0x0200007B RID: 123
	public interface IEdmIntegerValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Gets the definition of this integer value.
		/// </summary>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060001FA RID: 506
		long Value { get; }
	}
}
