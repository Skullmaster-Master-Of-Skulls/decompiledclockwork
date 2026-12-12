using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Class with utility methods for dealing with OData metadata that are shared with the OData.Query project.
	/// </summary>
	// Token: 0x020001FC RID: 508
	internal static class MetadataUtilsCommon
	{
		/// <summary>
		/// Checks whether a type reference refers to an OData primitive type (i.e., a primitive, non-stream type).
		/// </summary>
		/// <param name="typeReference">The (non-null) <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to check.</param>
		/// <returns>true if the <paramref name="typeReference" /> is an OData primitive type reference; otherwise false.</returns>
		// Token: 0x06000F75 RID: 3957 RVA: 0x00037AF6 File Offset: 0x00035CF6
		internal static bool IsODataPrimitiveTypeKind(this IEdmTypeReference typeReference)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
			return typeReference.Definition.IsODataPrimitiveTypeKind();
		}

		/// <summary>
		/// Checks whether a type refers to an OData primitive type (i.e., a primitive, non-stream type).
		/// </summary>
		/// <param name="type">The (non-null) <see cref="T:Microsoft.Data.Edm.IEdmType" /> to check.</param>
		/// <returns>true if the <paramref name="type" /> is an OData primitive type; otherwise false.</returns>
		// Token: 0x06000F76 RID: 3958 RVA: 0x00037B20 File Offset: 0x00035D20
		internal static bool IsODataPrimitiveTypeKind(this IEdmType type)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
			EdmTypeKind typeKind = type.TypeKind;
			return typeKind == EdmTypeKind.Primitive && !type.IsStream();
		}

		/// <summary>
		/// Checks whether a type reference refers to an OData complex type.
		/// </summary>
		/// <param name="typeReference">The (non-null) <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to check.</param>
		/// <returns>true if the <paramref name="typeReference" /> is an OData complex type reference; otherwise false.</returns>
		// Token: 0x06000F77 RID: 3959 RVA: 0x00037B4E File Offset: 0x00035D4E
		internal static bool IsODataComplexTypeKind(this IEdmTypeReference typeReference)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
			return typeReference.Definition.IsODataComplexTypeKind();
		}

		/// <summary>
		/// Checks whether a type refers to an OData complex type.
		/// </summary>
		/// <param name="type">The (non-null) <see cref="T:Microsoft.Data.Edm.IEdmType" /> to check.</param>
		/// <returns>true if the <paramref name="type" /> is an OData complex type; otherwise false.</returns>
		// Token: 0x06000F78 RID: 3960 RVA: 0x00037B76 File Offset: 0x00035D76
		internal static bool IsODataComplexTypeKind(this IEdmType type)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
			return type.TypeKind == EdmTypeKind.Complex;
		}

		/// <summary>
		/// Checks whether a type reference refers to an OData entity type.
		/// </summary>
		/// <param name="typeReference">The (non-null) <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to check.</param>
		/// <returns>true if the <paramref name="typeReference" /> is an OData entity type reference; otherwise false.</returns>
		// Token: 0x06000F79 RID: 3961 RVA: 0x00037B8C File Offset: 0x00035D8C
		internal static bool IsODataEntityTypeKind(this IEdmTypeReference typeReference)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
			return typeReference.Definition.IsODataEntityTypeKind();
		}

		/// <summary>
		/// Checks whether a type refers to an OData entity type.
		/// </summary>
		/// <param name="type">The (non-null) <see cref="T:Microsoft.Data.Edm.IEdmType" /> to check.</param>
		/// <returns>true if the <paramref name="type" /> is an OData entity type; otherwise false.</returns>
		// Token: 0x06000F7A RID: 3962 RVA: 0x00037BB4 File Offset: 0x00035DB4
		internal static bool IsODataEntityTypeKind(this IEdmType type)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
			return type.TypeKind == EdmTypeKind.Entity;
		}

		/// <summary>
		/// Checks whether a type reference is considered a value type in OData.
		/// </summary>
		/// <param name="typeReference">The <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to check.</param>
		/// <returns>true if the <paramref name="typeReference" /> is considered a value type; otherwise false.</returns>
		/// <remarks>
		/// The notion of value type in the OData space is driven by the IDSMP requirements where 
		/// Clr types denote the primitive types.
		/// </remarks>
		// Token: 0x06000F7B RID: 3963 RVA: 0x00037BCC File Offset: 0x00035DCC
		internal static bool IsODataValueType(this IEdmTypeReference typeReference)
		{
			IEdmPrimitiveTypeReference edmPrimitiveTypeReference = typeReference.AsPrimitiveOrNull();
			if (edmPrimitiveTypeReference == null)
			{
				return false;
			}
			switch (edmPrimitiveTypeReference.PrimitiveKind())
			{
			case EdmPrimitiveTypeKind.Boolean:
			case EdmPrimitiveTypeKind.Byte:
			case EdmPrimitiveTypeKind.DateTime:
			case EdmPrimitiveTypeKind.DateTimeOffset:
			case EdmPrimitiveTypeKind.Decimal:
			case EdmPrimitiveTypeKind.Double:
			case EdmPrimitiveTypeKind.Guid:
			case EdmPrimitiveTypeKind.Int16:
			case EdmPrimitiveTypeKind.Int32:
			case EdmPrimitiveTypeKind.Int64:
			case EdmPrimitiveTypeKind.SByte:
			case EdmPrimitiveTypeKind.Single:
			case EdmPrimitiveTypeKind.Time:
				return true;
			}
			return false;
		}

		/// <summary>
		/// Checks whether a type reference refers to a OData collection value type of non-entity elements.
		/// </summary>
		/// <param name="typeReference">The (non-null) <see cref="T:Microsoft.Data.Edm.IEdmType" /> to check.</param>
		/// <returns>true if the <paramref name="typeReference" /> is a non-entity OData collection value type; otherwise false.</returns>
		// Token: 0x06000F7C RID: 3964 RVA: 0x00037C35 File Offset: 0x00035E35
		internal static bool IsNonEntityCollectionType(this IEdmTypeReference typeReference)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
			return typeReference.Definition.IsNonEntityCollectionType();
		}

		/// <summary>
		/// Checks whether a type refers to a OData collection value type of non-entity elements.
		/// </summary>
		/// <param name="type">The (non-null) <see cref="T:Microsoft.Data.Edm.IEdmType" /> to check.</param>
		/// <returns>true if the <paramref name="type" /> is a non-entity OData collection value type; otherwise false.</returns>
		// Token: 0x06000F7D RID: 3965 RVA: 0x00037C60 File Offset: 0x00035E60
		internal static bool IsNonEntityCollectionType(this IEdmType type)
		{
			IEdmCollectionType edmCollectionType = type as IEdmCollectionType;
			return edmCollectionType != null && (edmCollectionType.ElementType == null || edmCollectionType.ElementType.TypeKind() != EdmTypeKind.Entity);
		}

		/// <summary>
		/// Casts an <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to a <see cref="T:Microsoft.Data.Edm.IEdmPrimitiveTypeReference" /> or returns null if this is not supported.
		/// </summary>
		/// <param name="typeReference">The type reference to convert.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmPrimitiveTypeReference" /> instance or null if the <paramref name="typeReference" /> cannot be converted.</returns>
		// Token: 0x06000F7E RID: 3966 RVA: 0x00037C90 File Offset: 0x00035E90
		internal static IEdmPrimitiveTypeReference AsPrimitiveOrNull(this IEdmTypeReference typeReference)
		{
			if (typeReference == null)
			{
				return null;
			}
			if (typeReference.TypeKind() != EdmTypeKind.Primitive)
			{
				return null;
			}
			return typeReference.AsPrimitive();
		}

		/// <summary>
		/// Casts an <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to a <see cref="T:Microsoft.Data.Edm.IEdmEntityTypeReference" /> or returns null if this is not supported.
		/// </summary>
		/// <param name="typeReference">The type reference to convert.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmComplexTypeReference" /> instance or null if the <paramref name="typeReference" /> cannot be converted.</returns>
		// Token: 0x06000F7F RID: 3967 RVA: 0x00037CA8 File Offset: 0x00035EA8
		internal static IEdmEntityTypeReference AsEntityOrNull(this IEdmTypeReference typeReference)
		{
			if (typeReference == null)
			{
				return null;
			}
			if (typeReference.TypeKind() != EdmTypeKind.Entity)
			{
				return null;
			}
			return typeReference.AsEntity();
		}

		/// <summary>
		/// Casts an <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to a <see cref="T:Microsoft.Data.Edm.IEdmStructuredTypeReference" /> or returns null if this is not supported.
		/// </summary>
		/// <param name="typeReference">The type reference to convert.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmStructuredTypeReference" /> instance or null if the <paramref name="typeReference" /> cannot be converted.</returns>
		// Token: 0x06000F80 RID: 3968 RVA: 0x00037CC0 File Offset: 0x00035EC0
		internal static IEdmStructuredTypeReference AsStructuredOrNull(this IEdmTypeReference typeReference)
		{
			if (typeReference == null)
			{
				return null;
			}
			if (!typeReference.IsStructured())
			{
				return null;
			}
			return typeReference.AsStructured();
		}

		/// <summary>
		/// Determines if a <paramref name="sourcePrimitiveType" /> is convertibale according to OData rules to the
		/// <paramref name="targetPrimitiveType" />.
		/// </summary>
		/// <param name="sourcePrimitiveType">The type which is to be converted.</param>
		/// <param name="targetPrimitiveType">The type to which we want to convert.</param>
		/// <returns>true if the source type is convertible to the target type; otherwise false.</returns>
		// Token: 0x06000F81 RID: 3969 RVA: 0x00037CD8 File Offset: 0x00035ED8
		internal static bool CanConvertPrimitiveTypeTo(IEdmPrimitiveType sourcePrimitiveType, IEdmPrimitiveType targetPrimitiveType)
		{
			EdmPrimitiveTypeKind primitiveKind = sourcePrimitiveType.PrimitiveKind;
			EdmPrimitiveTypeKind primitiveKind2 = targetPrimitiveType.PrimitiveKind;
			switch (primitiveKind)
			{
			case EdmPrimitiveTypeKind.Byte:
				switch (primitiveKind2)
				{
				case EdmPrimitiveTypeKind.Byte:
				case EdmPrimitiveTypeKind.Decimal:
				case EdmPrimitiveTypeKind.Double:
				case EdmPrimitiveTypeKind.Int16:
				case EdmPrimitiveTypeKind.Int32:
				case EdmPrimitiveTypeKind.Int64:
				case EdmPrimitiveTypeKind.Single:
					return true;
				case EdmPrimitiveTypeKind.DateTime:
				case EdmPrimitiveTypeKind.DateTimeOffset:
				case EdmPrimitiveTypeKind.Guid:
				case EdmPrimitiveTypeKind.SByte:
					return false;
				default:
					return false;
				}
				break;
			case EdmPrimitiveTypeKind.Int16:
				switch (primitiveKind2)
				{
				case EdmPrimitiveTypeKind.Decimal:
				case EdmPrimitiveTypeKind.Double:
				case EdmPrimitiveTypeKind.Int16:
				case EdmPrimitiveTypeKind.Int32:
				case EdmPrimitiveTypeKind.Int64:
				case EdmPrimitiveTypeKind.Single:
					return true;
				case EdmPrimitiveTypeKind.Guid:
				case EdmPrimitiveTypeKind.SByte:
					return false;
				default:
					return false;
				}
				break;
			case EdmPrimitiveTypeKind.Int32:
				switch (primitiveKind2)
				{
				case EdmPrimitiveTypeKind.Decimal:
				case EdmPrimitiveTypeKind.Double:
				case EdmPrimitiveTypeKind.Int32:
				case EdmPrimitiveTypeKind.Int64:
				case EdmPrimitiveTypeKind.Single:
					return true;
				case EdmPrimitiveTypeKind.Guid:
				case EdmPrimitiveTypeKind.Int16:
				case EdmPrimitiveTypeKind.SByte:
					return false;
				default:
					return false;
				}
				break;
			case EdmPrimitiveTypeKind.Int64:
			{
				EdmPrimitiveTypeKind edmPrimitiveTypeKind = primitiveKind2;
				switch (edmPrimitiveTypeKind)
				{
				case EdmPrimitiveTypeKind.Decimal:
				case EdmPrimitiveTypeKind.Double:
					break;
				default:
					switch (edmPrimitiveTypeKind)
					{
					case EdmPrimitiveTypeKind.Int64:
					case EdmPrimitiveTypeKind.Single:
						break;
					case EdmPrimitiveTypeKind.SByte:
						return false;
					default:
						return false;
					}
					break;
				}
				return true;
			}
			case EdmPrimitiveTypeKind.SByte:
				switch (primitiveKind2)
				{
				case EdmPrimitiveTypeKind.Decimal:
				case EdmPrimitiveTypeKind.Double:
				case EdmPrimitiveTypeKind.Int16:
				case EdmPrimitiveTypeKind.Int32:
				case EdmPrimitiveTypeKind.Int64:
				case EdmPrimitiveTypeKind.SByte:
				case EdmPrimitiveTypeKind.Single:
					return true;
				case EdmPrimitiveTypeKind.Guid:
					return false;
				default:
					return false;
				}
				break;
			case EdmPrimitiveTypeKind.Single:
			{
				EdmPrimitiveTypeKind edmPrimitiveTypeKind2 = primitiveKind2;
				if (edmPrimitiveTypeKind2 == EdmPrimitiveTypeKind.Double || edmPrimitiveTypeKind2 == EdmPrimitiveTypeKind.Single)
				{
					return true;
				}
				return false;
			}
			}
			return primitiveKind == primitiveKind2 || targetPrimitiveType.IsAssignableFrom(sourcePrimitiveType);
		}
	}
}
