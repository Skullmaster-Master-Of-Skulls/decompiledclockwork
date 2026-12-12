using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// An enumeration that lists the internal errors that are shared between the OData library and the query library.
	/// </summary>
	// Token: 0x0200001E RID: 30
	internal enum InternalErrorCodesCommon
	{
		/// <summary>Unreachable codepath in EdmLibraryExtensions.ToTypeReference (unsupported type kind).</summary>
		// Token: 0x04000191 RID: 401
		EdmLibraryExtensions_ToTypeReference,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.ToClrType (unsupported type kind).</summary>
		// Token: 0x04000192 RID: 402
		EdmLibraryExtensions_ToClrType,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.PrimitiveTypeReference (unsupported primitive type kind).</summary>
		// Token: 0x04000193 RID: 403
		EdmLibraryExtensions_PrimitiveTypeReference,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.IsAssignableFrom(IEdmPrimitiveType, IEdmPrimitiveType).</summary>
		// Token: 0x04000194 RID: 404
		EdmLibraryExtensions_IsAssignableFrom_Primitive,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.IsAssignableFrom(IEdmType, IEdmType).</summary>
		// Token: 0x04000195 RID: 405
		EdmLibraryExtensions_IsAssignableFrom_Type,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.BaseType.</summary>
		// Token: 0x04000196 RID: 406
		EdmLibraryExtensions_BaseType,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.Clone for unexpected type kind.</summary>
		// Token: 0x04000197 RID: 407
		EdmLibraryExtensions_Clone_TypeKind,
		/// <summary>Unreachable codepath in EdmLibraryExtensions.Clone for unexpected primitive type kind.</summary>
		// Token: 0x04000198 RID: 408
		EdmLibraryExtensions_Clone_PrimitiveTypeKind
	}
}
