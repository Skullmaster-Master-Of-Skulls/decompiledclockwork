using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Set of helpers and extensions to make it easier to convert the semantic path parser
	/// to using <see cref="T:Microsoft.Data.Edm.IEdmType" /> and the related classes.
	/// </summary>
	// Token: 0x02000053 RID: 83
	internal static class PathParserModelUtils
	{
		/// <summary>
		/// Returns whether the given type is a structural type that is open.
		/// </summary>
		/// <param name="edmType">The type to check.</param>
		/// <returns>Whether the type is both structural and open.</returns>
		// Token: 0x06000227 RID: 551 RVA: 0x00008348 File Offset: 0x00006548
		internal static bool IsOpenType(this IEdmType edmType)
		{
			IEdmStructuredType edmStructuredType = edmType as IEdmStructuredType;
			if (edmStructuredType != null)
			{
				PathParserModelUtils.ThrowIfOpenComplexType(edmType);
				return edmStructuredType.IsOpen;
			}
			IEdmCollectionType edmCollectionType = edmType as IEdmCollectionType;
			return edmCollectionType != null && edmCollectionType.ElementType.Definition.IsOpenType();
		}

		/// <summary>
		/// Returns whether or not the type is an entity or entity collection type.
		/// </summary>
		/// <param name="edmType">The type to check.</param>
		/// <returns>Whether or not the type is an entity or entity collection type.</returns>
		// Token: 0x06000228 RID: 552 RVA: 0x00008388 File Offset: 0x00006588
		internal static bool IsEntityOrEntityCollectionType(this IEdmType edmType)
		{
			IEdmEntityType edmEntityType;
			return edmType.IsEntityOrEntityCollectionType(out edmEntityType);
		}

		/// <summary>
		/// Returns whether or not the type is an entity or entity collection type.
		/// </summary>
		/// <param name="edmType">The type to check.</param>
		/// <param name="entityType">The entity type. If the given type was a collection, this will be the element type.</param>
		/// <returns>Whether or not the type is an entity or entity collection type.</returns>
		// Token: 0x06000229 RID: 553 RVA: 0x000083A0 File Offset: 0x000065A0
		internal static bool IsEntityOrEntityCollectionType(this IEdmType edmType, out IEdmEntityType entityType)
		{
			if (edmType.TypeKind == EdmTypeKind.Entity)
			{
				entityType = (IEdmEntityType)edmType;
				return true;
			}
			if (edmType.TypeKind != EdmTypeKind.Collection)
			{
				entityType = null;
				return false;
			}
			entityType = ((IEdmCollectionType)edmType).ElementType.Definition as IEdmEntityType;
			return entityType != null;
		}

		/// <summary>
		/// Gets the target entity set for the given function import.
		/// </summary>
		/// <param name="functionImport">The function import.</param>
		/// <param name="sourceEntitySet">The source entity set.</param>
		/// <param name="model">The model.</param>
		/// <returns>The target entity set of the function import or null if it could not be determined.</returns>
		// Token: 0x0600022A RID: 554 RVA: 0x000083F0 File Offset: 0x000065F0
		internal static IEdmEntitySet GetTargetEntitySet(this IEdmFunctionImport functionImport, IEdmEntitySet sourceEntitySet, IEdmModel model)
		{
			IEdmEntitySet edmEntitySet;
			if (functionImport.TryGetStaticEntitySet(out edmEntitySet))
			{
				return edmEntitySet;
			}
			if (sourceEntitySet == null)
			{
				return null;
			}
			IEdmFunctionParameter edmFunctionParameter;
			IEnumerable<IEdmNavigationProperty> enumerable;
			if (functionImport.IsBindable && functionImport.Parameters.Any<IEdmFunctionParameter>() && functionImport.TryGetRelativeEntitySetPath(model, out edmFunctionParameter, out enumerable))
			{
				ExceptionUtil.ThrowSyntaxErrorIfNotValid(edmFunctionParameter == functionImport.Parameters.First<IEdmFunctionParameter>());
				edmEntitySet = sourceEntitySet;
				foreach (IEdmNavigationProperty edmNavigationProperty in enumerable)
				{
					edmEntitySet = edmEntitySet.FindNavigationTarget(edmNavigationProperty);
					if (edmEntitySet == null)
					{
						return null;
					}
				}
				return edmEntitySet;
			}
			return null;
		}

		/// <summary>
		/// Throws an exception if the given type is an open complex type.
		/// </summary>
		/// <param name="edmType">The type to check.</param>
		// Token: 0x0600022B RID: 555 RVA: 0x00008494 File Offset: 0x00006694
		private static void ThrowIfOpenComplexType(IEdmType edmType)
		{
			if (edmType.TypeKind == EdmTypeKind.Complex)
			{
				IEdmComplexType edmComplexType = (IEdmComplexType)edmType;
				if (edmComplexType.IsOpen)
				{
					throw new InvalidOperationException(Strings.ResourceType_ComplexTypeCannotBeOpen(edmComplexType.FullName()));
				}
			}
		}
	}
}
