using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents a lazily computed value.
	/// </summary>
	// Token: 0x020000C6 RID: 198
	public interface IEdmDelayedValue
	{
		/// <summary>
		/// Gets the data stored in this value.
		/// </summary>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000408 RID: 1032
		IEdmValue Value { get; }
	}
}
