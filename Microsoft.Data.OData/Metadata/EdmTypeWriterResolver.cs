using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Responsible for resolving the element type of an entity set with writer semantics.
	/// </summary>
	// Token: 0x0200014A RID: 330
	internal sealed class EdmTypeWriterResolver : EdmTypeResolver
	{
		/// <summary>
		/// Private constructor to ensure all access goes through the singleton Instance.
		/// </summary>
		// Token: 0x060008DF RID: 2271 RVA: 0x0001C7B7 File Offset: 0x0001A9B7
		private EdmTypeWriterResolver()
		{
		}

		/// <summary>Returns the element type of the given entity set.</summary>
		/// <param name="entitySet">The entity set to get the element type of.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> representing the element type of the <paramref name="entitySet" />.</returns>
		// Token: 0x060008E0 RID: 2272 RVA: 0x0001C7BF File Offset: 0x0001A9BF
		internal override IEdmEntityType GetElementType(IEdmEntitySet entitySet)
		{
			if (entitySet != null)
			{
				return entitySet.ElementType;
			}
			return null;
		}

		/// <summary>
		/// Returns the return type of the given function import.
		/// </summary>
		/// <param name="functionImport">The function import to get the return type from.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmType" /> representing the return type fo the <paramref name="functionImport" />.</returns>
		// Token: 0x060008E1 RID: 2273 RVA: 0x0001C7CC File Offset: 0x0001A9CC
		internal override IEdmTypeReference GetReturnType(IEdmFunctionImport functionImport)
		{
			if (functionImport != null)
			{
				return functionImport.ReturnType;
			}
			return null;
		}

		/// <summary>
		/// Returns the return type of the given function import group.
		/// </summary>
		/// <param name="functionImportGroup">The function import group to get the return type from.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmType" /> representing the return type fo the <paramref name="functionImportGroup" />.</returns>
		// Token: 0x060008E2 RID: 2274 RVA: 0x0001C7D9 File Offset: 0x0001A9D9
		internal override IEdmTypeReference GetReturnType(IEnumerable<IEdmFunctionImport> functionImportGroup)
		{
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EdmTypeWriterResolver_GetReturnTypeForFunctionImportGroup));
		}

		/// <summary>
		/// Gets the function parameter type for write.
		/// </summary>
		/// <param name="functionParameter">The function parameter to resolve the type for.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> representing the type on the function parameter; or null if no such type could be found.</returns>
		// Token: 0x060008E3 RID: 2275 RVA: 0x0001C7EC File Offset: 0x0001A9EC
		internal override IEdmTypeReference GetParameterType(IEdmFunctionParameter functionParameter)
		{
			if (functionParameter != null)
			{
				return functionParameter.Type;
			}
			return null;
		}

		/// <summary>
		/// Singleton instance of the resolver.
		/// </summary>
		// Token: 0x04000357 RID: 855
		internal static EdmTypeWriterResolver Instance = new EdmTypeWriterResolver();
	}
}
