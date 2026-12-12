using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents an EDM decimal value.
	/// </summary>
	// Token: 0x02000075 RID: 117
	public interface IEdmDecimalValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Gets the definition of this decimal value.
		/// </summary>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060001E0 RID: 480
		decimal Value { get; }
	}
}
