using System;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents a value of an EDM property.
	/// </summary>
	// Token: 0x020000C8 RID: 200
	public interface IEdmPropertyValue : IEdmDelayedValue
	{
		/// <summary>
		/// Gets the name of the property this value is associated with.
		/// </summary>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600040C RID: 1036
		string Name { get; }
	}
}
