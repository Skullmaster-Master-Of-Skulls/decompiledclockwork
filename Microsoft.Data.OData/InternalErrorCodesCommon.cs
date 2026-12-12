using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// An enumeration that lists the internal errors that are shared between the OData library and the query library.
	/// </summary>
	// Token: 0x020001BD RID: 445
	internal enum InternalErrorCodesCommon
	{
		/// <summary>Unreachable codepath in EdmLibraryExtensions.ToTypeReference (unsupported type kind).</summary>
		// Token: 0x040004A2 RID: 1186
		EdmLibraryExtensions_ToTypeReference,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.ToClrType (unsupported type kind).</summary>
		// Token: 0x040004A3 RID: 1187
		EdmLibraryExtensions_ToClrType,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.PrimitiveTypeReference (unsupported primitive type kind).</summary>
		// Token: 0x040004A4 RID: 1188
		EdmLibraryExtensions_PrimitiveTypeReference,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.IsAssignableFrom(IEdmPrimitiveType, IEdmPrimitiveType).</summary>
		// Token: 0x040004A5 RID: 1189
		EdmLibraryExtensions_IsAssignableFrom_Primitive,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.IsAssignableFrom(IEdmType, IEdmType).</summary>
		// Token: 0x040004A6 RID: 1190
		EdmLibraryExtensions_IsAssignableFrom_Type,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.BaseType.</summary>
		// Token: 0x040004A7 RID: 1191
		EdmLibraryExtensions_BaseType,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.Clone for unexpected type kind.</summary>
		// Token: 0x040004A8 RID: 1192
		EdmLibraryExtensions_Clone_TypeKind,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.Clone for unexpected primitive type kind.</summary>
		// Token: 0x040004A9 RID: 1193
		EdmLibraryExtensions_Clone_PrimitiveTypeKind
	}
}
