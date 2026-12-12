using System;

namespace System.Data.Services.Client
{
	/// <summary>Type of property stored in BindingPropertyInfo.</summary>
	// Token: 0x020000E4 RID: 228
	internal enum BindingPropertyKind
	{
		/// <summary>Property type is a complex type.</summary>
		// Token: 0x04000497 RID: 1175
		BindingPropertyKindComplex,
		/// <summary>Property type is an entity type with keys.</summary>
		// Token: 0x04000498 RID: 1176
		BindingPropertyKindEntity,
		/// <summary>Property is a DataServiceCollection.</summary>
		// Token: 0x04000499 RID: 1177
		BindingPropertyKindDataServiceCollection,
		/// <summary>Property is a collection of primitives or complex types.</summary>
		// Token: 0x0400049A RID: 1178
		BindingPropertyKindPrimitiveOrComplexCollection
	}
}
