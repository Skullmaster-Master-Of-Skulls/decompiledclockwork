using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm.Values
{
	/// <summary>
	/// Represents an EDM structured value.
	/// </summary>
	// Token: 0x0200012A RID: 298
	public interface IEdmStructuredValue : IEdmValue, IEdmElement
	{
		/// <summary>
		/// Gets the property values of this structured value.
		/// </summary>
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060005C6 RID: 1478
		IEnumerable<IEdmPropertyValue> PropertyValues { get; }

		/// <summary>
		/// Finds the value corresponding to the provided property name.
		/// </summary>
		/// <param name="propertyName">Property to find the value of.</param>
		/// <returns>The found property, or null if no property was found.</returns>
		// Token: 0x060005C7 RID: 1479
		IEdmPropertyValue FindPropertyValue(string propertyName);
	}
}
