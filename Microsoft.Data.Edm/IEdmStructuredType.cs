using System;
using System.Collections.Generic;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Common base interface for definitions of EDM structured types.
	/// </summary>
	// Token: 0x02000036 RID: 54
	public interface IEdmStructuredType : IEdmType, IEdmElement
	{
		/// <summary>
		/// Gets a value indicating whether this type is abstract.
		/// </summary>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000AB RID: 171
		bool IsAbstract { get; }

		/// <summary>
		/// Gets a value indicating whether this type is open.
		/// </summary>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000AC RID: 172
		bool IsOpen { get; }

		/// <summary>
		/// Gets the base type of this type.
		/// </summary>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000AD RID: 173
		IEdmStructuredType BaseType { get; }

		/// <summary>
		/// Gets the properties declared immediately within this type.
		/// </summary>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000AE RID: 174
		IEnumerable<IEdmProperty> DeclaredProperties { get; }

		/// <summary>
		/// Searches for a structural or navigation property with the given name in this type and all base types and returns null if no such property exists.
		/// </summary>
		/// <param name="name">The name of the property being found.</param>
		/// <returns>The requested property, or null if no such property exists.</returns>
		// Token: 0x060000AF RID: 175
		IEdmProperty FindProperty(string name);
	}
}
