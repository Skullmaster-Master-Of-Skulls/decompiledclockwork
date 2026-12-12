using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents an EDM datetime with offset value.
	/// </summary>
	// Token: 0x02000045 RID: 69
	public interface IEdmDateTimeOffsetValue : IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Gets the definition of this value.
		/// </summary>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060000F7 RID: 247
		DateTimeOffset Value { get; }
	}
}
