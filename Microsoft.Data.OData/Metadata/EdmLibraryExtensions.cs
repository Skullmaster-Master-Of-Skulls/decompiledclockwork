using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Spatial;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Class with code that will eventually live in EdmLib.
	/// </summary>
	/// <remarks>This class should go away completely when the EdmLib integration is fully done.</remarks>
	// Token: 0x02000202 RID: 514
	internal static class EdmLibraryExtensions
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		// Token: 0x06000F94 RID: 3988 RVA: 0x00038110 File Offset: 0x00036310
		static EdmLibraryExtensions()
		{
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(bool), EdmLibraryExtensions.BooleanTypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(byte), EdmLibraryExtensions.ByteTypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(DateTime), EdmLibraryExtensions.DateTimeTypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(decimal), EdmLibraryExtensions.DecimalTypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(double), EdmLibraryExtensions.DoubleTypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(short), EdmLibraryExtensions.Int16TypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(int), EdmLibraryExtensions.Int32TypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(long), EdmLibraryExtensions.Int64TypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(sbyte), EdmLibraryExtensions.SByteTypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(string), EdmLibraryExtensions.StringTypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(float), EdmLibraryExtensions.SingleTypeReference);
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(DateTimeOffset), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.DateTimeOffset), false));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(Guid), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Guid), false));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(TimeSpan), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Time), false));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(byte[]), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Binary), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(Stream), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Stream), false));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(bool?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Boolean), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(byte?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Byte), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(DateTime?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.DateTime), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(DateTimeOffset?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.DateTimeOffset), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(decimal?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Decimal), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(double?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Double), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(short?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int16), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(int?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int32), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(long?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int64), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(sbyte?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.SByte), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(float?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Single), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(Guid?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Guid), true));
			EdmLibraryExtensions.PrimitiveTypeReferenceMap.Add(typeof(TimeSpan?), EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Time), true));
		}

		/// <summary>
		/// A method that determines whether a given model is a user model or one of the built-in core models
		/// that can only used for primitive type resolution.
		/// </summary>
		/// <param name="model">The model to check.</param>
		/// <returns>true if the <paramref name="model" /> is a user model; otherwise false.</returns>
		// Token: 0x06000F95 RID: 3989 RVA: 0x000385D9 File Offset: 0x000367D9
		internal static bool IsUserModel(this IEdmModel model)
		{
			return !(model is EdmCoreModel);
		}

		/// <summary>
		/// Checks whether the provided <paramref name="clrType" /> is a supported primitive type.
		/// </summary>
		/// <param name="clrType">The CLR type to check.</param>
		/// <returns>true if the <paramref name="clrType" /> is a supported primitive type; otherwise false.</returns>
		// Token: 0x06000F96 RID: 3990 RVA: 0x000385E8 File Offset: 0x000367E8
		internal static bool IsPrimitiveType(Type clrType)
		{
			switch (PlatformHelper.GetTypeCode(clrType))
			{
			case TypeCode.Boolean:
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.Int32:
			case TypeCode.Int64:
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
			case TypeCode.DateTime:
			case TypeCode.String:
				return true;
			}
			return EdmLibraryExtensions.PrimitiveTypeReferenceMap.ContainsKey(clrType) || typeof(ISpatial).IsAssignableFrom(clrType);
		}

		/// <summary>
		/// Returns all the entity types in a model.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> to get the entity types for (must not be null).</param>
		/// <returns>An enumerable of all <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> instances in the <paramref name="model" />.</returns>
		// Token: 0x06000F97 RID: 3991 RVA: 0x00038668 File Offset: 0x00036868
		internal static IEnumerable<IEdmEntityType> EntityTypes(this IEdmModel model)
		{
			IEnumerable<IEdmSchemaElement> schemaElements = model.SchemaElements;
			if (schemaElements != null)
			{
				return schemaElements.OfType<IEdmEntityType>();
			}
			return null;
		}

		/// <summary>
		/// Creates a collection value type for the specified <paramref name="itemTypeReference" />.
		/// </summary>
		/// <param name="itemTypeReference">The <see cref="T:Microsoft.Data.Edm.IEdmPrimitiveTypeReference" /> for the item type.</param>
		/// <returns>The created <see cref="T:Microsoft.Data.Edm.IEdmCollectionTypeReference" />.</returns>
		// Token: 0x06000F98 RID: 3992 RVA: 0x00038688 File Offset: 0x00036888
		internal static IEdmCollectionTypeReference ToCollectionTypeReference(this IEdmPrimitiveTypeReference itemTypeReference)
		{
			IEdmCollectionType edmCollectionType = new EdmCollectionType(itemTypeReference);
			return (IEdmCollectionTypeReference)edmCollectionType.ToTypeReference();
		}

		/// <summary>
		/// Creates a collection type for the specified <paramref name="itemTypeReference" />.
		/// </summary>
		/// <param name="itemTypeReference">The <see cref="T:Microsoft.Data.Edm.IEdmComplexTypeReference" /> for the item type.</param>
		/// <returns>The created <see cref="T:Microsoft.Data.Edm.IEdmCollectionTypeReference" />.</returns>
		// Token: 0x06000F99 RID: 3993 RVA: 0x000386A8 File Offset: 0x000368A8
		internal static IEdmCollectionTypeReference ToCollectionTypeReference(this IEdmComplexTypeReference itemTypeReference)
		{
			IEdmCollectionType edmCollectionType = new EdmCollectionType(itemTypeReference);
			return (IEdmCollectionTypeReference)edmCollectionType.ToTypeReference();
		}

		/// <summary>
		/// Checks if the <paramref name="baseType" /> type reference is assignable from the <paramref name="subtype" /> type reference.
		/// In other words, if <paramref name="subtype" /> is a subtype of <paramref name="baseType" /> or not.
		/// </summary>
		/// <param name="baseType">Type of the base type.</param>
		/// <param name="subtype">Type of the sub type.</param>
		/// <returns>true, if the <paramref name="baseType" /> is assignable to <paramref name="subtype" />. Otherwise returns false.</returns>
		/// <remarks>Note that this method only checks the type definition for assignability; it does not consider nullability
		/// or any other facets of the type reference.</remarks>
		// Token: 0x06000F9A RID: 3994 RVA: 0x000386C7 File Offset: 0x000368C7
		internal static bool IsAssignableFrom(this IEdmTypeReference baseType, IEdmTypeReference subtype)
		{
			return baseType.Definition.IsAssignableFrom(subtype.Definition);
		}

		/// <summary>
		/// Checks if the <paramref name="baseType" /> type is assignable from the <paramref name="subtype" /> type.
		/// In other words, if <paramref name="subtype" /> is a subtype of <paramref name="baseType" /> or not.
		/// </summary>
		/// <param name="baseType">Type of the base type.</param>
		/// <param name="subtype">Type of the sub type.</param>
		/// <returns>true, if the <paramref name="baseType" /> is assignable to <paramref name="subtype" />. Otherwise returns false.</returns>
		// Token: 0x06000F9B RID: 3995 RVA: 0x000386DC File Offset: 0x000368DC
		internal static bool IsAssignableFrom(this IEdmType baseType, IEdmType subtype)
		{
			EdmTypeKind typeKind = baseType.TypeKind;
			EdmTypeKind typeKind2 = subtype.TypeKind;
			if (typeKind != typeKind2)
			{
				return false;
			}
			switch (typeKind)
			{
			case EdmTypeKind.Primitive:
				return ((IEdmPrimitiveType)baseType).IsAssignableFrom((IEdmPrimitiveType)subtype);
			case EdmTypeKind.Entity:
			case EdmTypeKind.Complex:
				return ((IEdmStructuredType)baseType).IsAssignableFrom((IEdmStructuredType)subtype);
			case EdmTypeKind.Collection:
				return ((IEdmCollectionType)baseType).ElementType.Definition.IsAssignableFrom(((IEdmCollectionType)subtype).ElementType.Definition);
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_IsAssignableFrom_Type));
		}

		/// <summary>
		/// Checks if the <paramref name="firstType" /> structured type and the <paramref name="secondType" /> structured type
		/// have a common base type.
		/// In other words, if <paramref name="secondType" /> is a subtype of <paramref name="firstType" /> or not.
		/// </summary>
		/// <param name="firstType">Type of the base type.</param>
		/// <param name="secondType">Type of the sub type.</param>
		/// <returns>The common base type or null if no common base type exists.</returns>
		// Token: 0x06000F9C RID: 3996 RVA: 0x00038778 File Offset: 0x00036978
		internal static IEdmStructuredType GetCommonBaseType(this IEdmStructuredType firstType, IEdmStructuredType secondType)
		{
			if (firstType.IsEquivalentTo(secondType))
			{
				return firstType;
			}
			for (IEdmStructuredType edmStructuredType = firstType; edmStructuredType != null; edmStructuredType = edmStructuredType.BaseType)
			{
				if (edmStructuredType.IsAssignableFrom(secondType))
				{
					return edmStructuredType;
				}
			}
			for (IEdmStructuredType edmStructuredType = secondType; edmStructuredType != null; edmStructuredType = edmStructuredType.BaseType)
			{
				if (edmStructuredType.IsAssignableFrom(firstType))
				{
					return edmStructuredType;
				}
			}
			return null;
		}

		/// <summary>
		/// Checks if the <paramref name="firstType" /> primitive type and the <paramref name="secondType" /> primitive type
		/// have a common base type.
		/// In other words, if <paramref name="secondType" /> is a subtype of <paramref name="firstType" /> or not.
		/// </summary>
		/// <param name="firstType">Type of the base type.</param>
		/// <param name="secondType">Type of the sub type.</param>
		/// <returns>The common base type or null if no common base type exists.</returns>
		// Token: 0x06000F9D RID: 3997 RVA: 0x000387C4 File Offset: 0x000369C4
		internal static IEdmPrimitiveType GetCommonBaseType(this IEdmPrimitiveType firstType, IEdmPrimitiveType secondType)
		{
			if (firstType.IsEquivalentTo(secondType))
			{
				return firstType;
			}
			for (IEdmPrimitiveType edmPrimitiveType = firstType; edmPrimitiveType != null; edmPrimitiveType = edmPrimitiveType.BaseType())
			{
				if (edmPrimitiveType.IsAssignableFrom(secondType))
				{
					return edmPrimitiveType;
				}
			}
			for (IEdmPrimitiveType edmPrimitiveType = secondType; edmPrimitiveType != null; edmPrimitiveType = edmPrimitiveType.BaseType())
			{
				if (edmPrimitiveType.IsAssignableFrom(firstType))
				{
					return edmPrimitiveType;
				}
			}
			return null;
		}

		/// <summary>
		/// Returns the base type of a primitive type.
		/// </summary>
		/// <param name="type">The <see cref="T:Microsoft.Data.Edm.IEdmPrimitiveType" /> to get the base type for.</param>
		/// <returns>The base type of the <paramref name="type" /> or null if no base type exists.</returns>
		// Token: 0x06000F9E RID: 3998 RVA: 0x00038810 File Offset: 0x00036A10
		internal static IEdmPrimitiveType BaseType(this IEdmPrimitiveType type)
		{
			switch (type.PrimitiveKind)
			{
			case EdmPrimitiveTypeKind.None:
			case EdmPrimitiveTypeKind.Binary:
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
			case EdmPrimitiveTypeKind.String:
			case EdmPrimitiveTypeKind.Stream:
			case EdmPrimitiveTypeKind.Time:
			case EdmPrimitiveTypeKind.Geography:
			case EdmPrimitiveTypeKind.Geometry:
				return null;
			case EdmPrimitiveTypeKind.GeographyPoint:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geography);
			case EdmPrimitiveTypeKind.GeographyLineString:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geography);
			case EdmPrimitiveTypeKind.GeographyPolygon:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geography);
			case EdmPrimitiveTypeKind.GeographyCollection:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geography);
			case EdmPrimitiveTypeKind.GeographyMultiPolygon:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyCollection);
			case EdmPrimitiveTypeKind.GeographyMultiLineString:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyCollection);
			case EdmPrimitiveTypeKind.GeographyMultiPoint:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyCollection);
			case EdmPrimitiveTypeKind.GeometryPoint:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geometry);
			case EdmPrimitiveTypeKind.GeometryLineString:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geometry);
			case EdmPrimitiveTypeKind.GeometryPolygon:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geometry);
			case EdmPrimitiveTypeKind.GeometryCollection:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geometry);
			case EdmPrimitiveTypeKind.GeometryMultiPolygon:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryCollection);
			case EdmPrimitiveTypeKind.GeometryMultiLineString:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryCollection);
			case EdmPrimitiveTypeKind.GeometryMultiPoint:
				return EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryCollection);
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_BaseType));
			}
		}

		/// <summary>
		/// Casts an <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to a <see cref="T:Microsoft.Data.Edm.IEdmComplexTypeReference" /> or returns null if this is not supported.
		/// </summary>
		/// <param name="typeReference">The type reference to convert.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmComplexTypeReference" /> instance or null if the <paramref name="typeReference" /> cannot be converted.</returns>
		// Token: 0x06000F9F RID: 3999 RVA: 0x0003897B File Offset: 0x00036B7B
		internal static IEdmComplexTypeReference AsComplexOrNull(this IEdmTypeReference typeReference)
		{
			if (typeReference == null)
			{
				return null;
			}
			if (typeReference.TypeKind() != EdmTypeKind.Complex)
			{
				return null;
			}
			return typeReference.AsComplex();
		}

		/// <summary>
		/// Casts an <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to a <see cref="T:Microsoft.Data.Edm.IEdmCollectionTypeReference" /> or returns null if this is not supported.
		/// </summary>
		/// <param name="typeReference">The type reference to convert.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmCollectionTypeReference" /> instance or null if the <paramref name="typeReference" /> cannot be converted.</returns>
		// Token: 0x06000FA0 RID: 4000 RVA: 0x00038994 File Offset: 0x00036B94
		internal static IEdmCollectionTypeReference AsCollectionOrNull(this IEdmTypeReference typeReference)
		{
			if (typeReference == null)
			{
				return null;
			}
			if (typeReference.TypeKind() != EdmTypeKind.Collection)
			{
				return null;
			}
			IEdmCollectionTypeReference edmCollectionTypeReference = typeReference.AsCollection();
			if (!edmCollectionTypeReference.IsNonEntityCollectionType())
			{
				return null;
			}
			return edmCollectionTypeReference;
		}

		/// <summary>
		/// Resolves the name of a primitive type.
		/// </summary>
		/// <param name="typeName">The name of the type to resolve.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmType" /> representing the type specified by the <paramref name="typeName" />;
		/// or null if no such type could be found.</returns>
		// Token: 0x06000FA1 RID: 4001 RVA: 0x000389C3 File Offset: 0x00036BC3
		internal static IEdmSchemaType ResolvePrimitiveTypeName(string typeName)
		{
			return EdmCoreModel.Instance.FindDeclaredType(typeName);
		}

		/// <summary>
		/// Get the <see cref="T:Microsoft.Data.Edm.IEdmEntityTypeReference" /> of the item type of the <paramref name="typeReference" />.
		/// </summary>
		/// <param name="typeReference">The collection type to get the item type for.</param>
		/// <returns>The item type of the <paramref name="typeReference" />.</returns>
		// Token: 0x06000FA2 RID: 4002 RVA: 0x000389D0 File Offset: 0x00036BD0
		internal static IEdmTypeReference GetCollectionItemType(this IEdmTypeReference typeReference)
		{
			IEdmCollectionTypeReference edmCollectionTypeReference = typeReference.AsCollectionOrNull();
			if (edmCollectionTypeReference != null)
			{
				return edmCollectionTypeReference.ElementType();
			}
			return null;
		}

		/// <summary>
		/// Returns the IEdmCollectionType implementation with the given IEdmType as element type.
		/// </summary>
		/// <param name="itemType">IEdmType instance which is the element type.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmCollectionType" /> instance using the <paramref name="itemType" /> as Collection item type.</returns>
		// Token: 0x06000FA3 RID: 4003 RVA: 0x000389F0 File Offset: 0x00036BF0
		internal static IEdmCollectionType GetCollectionType(IEdmType itemType)
		{
			IEdmTypeReference edmTypeReference = itemType.ToTypeReference();
			return EdmLibraryExtensions.GetCollectionType(edmTypeReference);
		}

		/// <summary>
		/// Returns the IEdmCollectionType implementation with the given IEdmTypeReference as element type.
		/// </summary>
		/// <param name="itemTypeReference">IEdmTypeReference instance which is the element type.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmCollectionType" /> instance using the <paramref name="itemTypeReference" /> as Collection item type.</returns>
		// Token: 0x06000FA4 RID: 4004 RVA: 0x00038A0A File Offset: 0x00036C0A
		internal static IEdmCollectionType GetCollectionType(IEdmTypeReference itemTypeReference)
		{
			if (!itemTypeReference.IsODataPrimitiveTypeKind() && !itemTypeReference.IsODataComplexTypeKind())
			{
				throw new ODataException(Strings.EdmLibraryExtensions_CollectionItemCanBeOnlyPrimitiveOrComplex);
			}
			return new EdmCollectionType(itemTypeReference);
		}

		/// <summary>
		/// Checks whether a type reference is a Geography type.
		/// </summary>
		/// <param name="typeReference">The <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to check.</param>
		/// <returns>true if the <paramref name="typeReference" /> is a Geography type; otherwise false.</returns>
		// Token: 0x06000FA5 RID: 4005 RVA: 0x00038A30 File Offset: 0x00036C30
		internal static bool IsGeographyType(this IEdmTypeReference typeReference)
		{
			IEdmPrimitiveTypeReference edmPrimitiveTypeReference = typeReference.AsPrimitiveOrNull();
			if (edmPrimitiveTypeReference == null)
			{
				return false;
			}
			switch (edmPrimitiveTypeReference.PrimitiveKind())
			{
			case EdmPrimitiveTypeKind.Geography:
			case EdmPrimitiveTypeKind.GeographyPoint:
			case EdmPrimitiveTypeKind.GeographyLineString:
			case EdmPrimitiveTypeKind.GeographyPolygon:
			case EdmPrimitiveTypeKind.GeographyCollection:
			case EdmPrimitiveTypeKind.GeographyMultiPolygon:
			case EdmPrimitiveTypeKind.GeographyMultiLineString:
			case EdmPrimitiveTypeKind.GeographyMultiPoint:
				return true;
			default:
				return false;
			}
		}

		/// <summary>
		/// Checks whether a type reference is a Geometry type.
		/// </summary>
		/// <param name="typeReference">The <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> to check.</param>
		/// <returns>true if the <paramref name="typeReference" /> is a Geometry type; otherwise false.</returns>
		// Token: 0x06000FA6 RID: 4006 RVA: 0x00038A80 File Offset: 0x00036C80
		internal static bool IsGeometryType(this IEdmTypeReference typeReference)
		{
			IEdmPrimitiveTypeReference edmPrimitiveTypeReference = typeReference.AsPrimitiveOrNull();
			if (edmPrimitiveTypeReference == null)
			{
				return false;
			}
			switch (edmPrimitiveTypeReference.PrimitiveKind())
			{
			case EdmPrimitiveTypeKind.Geometry:
			case EdmPrimitiveTypeKind.GeometryPoint:
			case EdmPrimitiveTypeKind.GeometryLineString:
			case EdmPrimitiveTypeKind.GeometryPolygon:
			case EdmPrimitiveTypeKind.GeometryCollection:
			case EdmPrimitiveTypeKind.GeometryMultiPolygon:
			case EdmPrimitiveTypeKind.GeometryMultiLineString:
			case EdmPrimitiveTypeKind.GeometryMultiPoint:
				return true;
			default:
				return false;
			}
		}

		/// <summary>
		/// Returns CollectionValue item type name or null if the provided type name is not a collectionValue.
		/// </summary>
		/// <param name="typeName">CollectionValue type name read from payload.</param>
		/// <returns>CollectionValue element type name or null if not a collectionValue.</returns>
		// Token: 0x06000FA7 RID: 4007 RVA: 0x00038ACE File Offset: 0x00036CCE
		internal static string GetCollectionItemTypeName(string typeName)
		{
			return EdmLibraryExtensions.GetCollectionItemTypeName(typeName, false);
		}

		/// <summary>
		/// Gets the name of a function import group.
		/// </summary>
		/// <param name="functionImportGroup">The function import group in question.</param>
		/// <returns>The name of the function import group.</returns>
		// Token: 0x06000FA8 RID: 4008 RVA: 0x00038AD8 File Offset: 0x00036CD8
		internal static string FunctionImportGroupName(this IEnumerable<IEdmFunctionImport> functionImportGroup)
		{
			return functionImportGroup.First<IEdmFunctionImport>().Name;
		}

		/// <summary>
		/// Gets the full name of a function import group.
		/// </summary>
		/// <param name="functionImportGroup">The function import group in question.</param>
		/// <returns>The full name of the function import group.</returns>
		// Token: 0x06000FA9 RID: 4009 RVA: 0x00038AF4 File Offset: 0x00036CF4
		internal static string FunctionImportGroupFullName(this IEnumerable<IEdmFunctionImport> functionImportGroup)
		{
			return functionImportGroup.First<IEdmFunctionImport>().FullName();
		}

		/// <summary>
		/// Name of the function import with parameters.
		/// </summary>
		/// <param name="functionImport">Function import in question.</param>
		/// <returns>Name of the function import with parameters.</returns>
		// Token: 0x06000FAA RID: 4010 RVA: 0x00038B0E File Offset: 0x00036D0E
		internal static string NameWithParameters(this IEdmFunctionImport functionImport)
		{
			return functionImport.Name + functionImport.ParameterTypesToString();
		}

		/// <summary>
		/// Full name of the function import with parameters.
		/// </summary>
		/// <param name="functionImport">Function import in question.</param>
		/// <returns>Full name of the function import with parameters.</returns>
		// Token: 0x06000FAB RID: 4011 RVA: 0x00038B21 File Offset: 0x00036D21
		internal static string FullNameWithParameters(this IEdmFunctionImport functionImport)
		{
			return functionImport.FullName() + functionImport.ParameterTypesToString();
		}

		/// <summary>
		/// Determines whether operations bound to this type must be qualified with the operation they belong to when appearing in a $select clause.
		/// </summary>
		/// <param name="entityType">The entity type the operations are bound to.</param>
		/// <returns>True if the operations must be container qualified, otherwise false.</returns>
		// Token: 0x06000FAC RID: 4012 RVA: 0x00038B34 File Offset: 0x00036D34
		internal static bool OperationsBoundToEntityTypeMustBeContainerQualified(this IEdmEntityType entityType)
		{
			return entityType.IsOpen;
		}

		/// <summary>
		/// Gets the full name of the definition referred to by the type reference.
		/// </summary>
		/// <param name="typeReference">The type reference to get the full name for.</param>
		/// <returns>The full name of this <paramref name="typeReference" />.</returns>
		/// <remarks>
		/// Note that this method is different from the EdmLib FullName extension method in that it also returns
		/// names for collection types. For EdmLib, collection types are functions and thus don't have a full name.
		/// The name/string they use in CSDL is just shorthand for them.
		/// </remarks>
		// Token: 0x06000FAD RID: 4013 RVA: 0x00038B3C File Offset: 0x00036D3C
		internal static string ODataFullName(this IEdmTypeReference typeReference)
		{
			return typeReference.Definition.ODataFullName();
		}

		/// <summary>
		/// Gets the full name of the type.
		/// </summary>
		/// <param name="type">The type to get the full name for.</param>
		/// <returns>The full name of the <paramref name="type" />.</returns>
		/// <remarks>
		/// Note that this method is different from the EdmLib FullName extension method in that it also returns
		/// names for collection types. For EdmLib, collection types are functions and thus don't have a full name.
		/// The name/string they use in CSDL is just shorthand for them.
		/// </remarks>
		// Token: 0x06000FAE RID: 4014 RVA: 0x00038B4C File Offset: 0x00036D4C
		internal static string ODataFullName(this IEdmType type)
		{
			IEdmCollectionType edmCollectionType = type as IEdmCollectionType;
			if (edmCollectionType != null)
			{
				string text = edmCollectionType.ElementType.ODataFullName();
				if (text == null)
				{
					return null;
				}
				return EdmLibraryExtensions.GetCollectionTypeName(text);
			}
			else
			{
				IEdmSchemaElement edmSchemaElement = type as IEdmSchemaElement;
				if (edmSchemaElement == null)
				{
					return null;
				}
				return edmSchemaElement.FullName();
			}
		}

		/// <summary>
		/// Clones the specified type reference.
		/// </summary>
		/// <param name="typeReference">The type reference to clone.</param>
		/// <param name="nullable">true to make the cloned type reference nullable; false to make it non-nullable.</param>
		/// <returns>The cloned <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> instance.</returns>
		// Token: 0x06000FAF RID: 4015 RVA: 0x00038B90 File Offset: 0x00036D90
		internal static IEdmTypeReference Clone(this IEdmTypeReference typeReference, bool nullable)
		{
			if (typeReference == null)
			{
				return null;
			}
			switch (typeReference.TypeKind())
			{
			case EdmTypeKind.Primitive:
			{
				EdmPrimitiveTypeKind edmPrimitiveTypeKind = typeReference.PrimitiveKind();
				IEdmPrimitiveType edmPrimitiveType = (IEdmPrimitiveType)typeReference.Definition;
				switch (edmPrimitiveTypeKind)
				{
				case EdmPrimitiveTypeKind.Binary:
				{
					IEdmBinaryTypeReference edmBinaryTypeReference = (IEdmBinaryTypeReference)typeReference;
					return new EdmBinaryTypeReference(edmPrimitiveType, nullable, edmBinaryTypeReference.IsUnbounded, edmBinaryTypeReference.MaxLength, edmBinaryTypeReference.IsFixedLength);
				}
				case EdmPrimitiveTypeKind.Boolean:
				case EdmPrimitiveTypeKind.Byte:
				case EdmPrimitiveTypeKind.Double:
				case EdmPrimitiveTypeKind.Guid:
				case EdmPrimitiveTypeKind.Int16:
				case EdmPrimitiveTypeKind.Int32:
				case EdmPrimitiveTypeKind.Int64:
				case EdmPrimitiveTypeKind.SByte:
				case EdmPrimitiveTypeKind.Single:
				case EdmPrimitiveTypeKind.Stream:
					return new EdmPrimitiveTypeReference(edmPrimitiveType, nullable);
				case EdmPrimitiveTypeKind.DateTime:
				case EdmPrimitiveTypeKind.DateTimeOffset:
				case EdmPrimitiveTypeKind.Time:
				{
					IEdmTemporalTypeReference edmTemporalTypeReference = (IEdmTemporalTypeReference)typeReference;
					return new EdmTemporalTypeReference(edmPrimitiveType, nullable, edmTemporalTypeReference.Precision);
				}
				case EdmPrimitiveTypeKind.Decimal:
				{
					IEdmDecimalTypeReference edmDecimalTypeReference = (IEdmDecimalTypeReference)typeReference;
					return new EdmDecimalTypeReference(edmPrimitiveType, nullable, edmDecimalTypeReference.Precision, edmDecimalTypeReference.Scale);
				}
				case EdmPrimitiveTypeKind.String:
				{
					IEdmStringTypeReference edmStringTypeReference = (IEdmStringTypeReference)typeReference;
					return new EdmStringTypeReference(edmPrimitiveType, nullable, edmStringTypeReference.IsUnbounded, edmStringTypeReference.MaxLength, edmStringTypeReference.IsFixedLength, edmStringTypeReference.IsUnicode, edmStringTypeReference.Collation);
				}
				case EdmPrimitiveTypeKind.Geography:
				case EdmPrimitiveTypeKind.GeographyPoint:
				case EdmPrimitiveTypeKind.GeographyLineString:
				case EdmPrimitiveTypeKind.GeographyPolygon:
				case EdmPrimitiveTypeKind.GeographyCollection:
				case EdmPrimitiveTypeKind.GeographyMultiPolygon:
				case EdmPrimitiveTypeKind.GeographyMultiLineString:
				case EdmPrimitiveTypeKind.GeographyMultiPoint:
				case EdmPrimitiveTypeKind.Geometry:
				case EdmPrimitiveTypeKind.GeometryPoint:
				case EdmPrimitiveTypeKind.GeometryLineString:
				case EdmPrimitiveTypeKind.GeometryPolygon:
				case EdmPrimitiveTypeKind.GeometryCollection:
				case EdmPrimitiveTypeKind.GeometryMultiPolygon:
				case EdmPrimitiveTypeKind.GeometryMultiLineString:
				case EdmPrimitiveTypeKind.GeometryMultiPoint:
				{
					IEdmSpatialTypeReference edmSpatialTypeReference = (IEdmSpatialTypeReference)typeReference;
					return new EdmSpatialTypeReference(edmPrimitiveType, nullable, edmSpatialTypeReference.SpatialReferenceIdentifier);
				}
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_Clone_PrimitiveTypeKind));
				}
				break;
			}
			case EdmTypeKind.Entity:
				return new EdmEntityTypeReference((IEdmEntityType)typeReference.Definition, nullable);
			case EdmTypeKind.Complex:
				return new EdmComplexTypeReference((IEdmComplexType)typeReference.Definition, nullable);
			case EdmTypeKind.Row:
				return new EdmRowTypeReference((IEdmRowType)typeReference.Definition, nullable);
			case EdmTypeKind.Collection:
				return new EdmCollectionTypeReference((IEdmCollectionType)typeReference.Definition, nullable);
			case EdmTypeKind.EntityReference:
				return new EdmEntityReferenceTypeReference((IEdmEntityReferenceType)typeReference.Definition, nullable);
			case EdmTypeKind.Enum:
				return new EdmEnumTypeReference((IEdmEnumType)typeReference.Definition, nullable);
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_Clone_TypeKind));
		}

		/// <summary>
		/// Gets the multiplicity of a navigation property.
		/// </summary>
		/// <param name="property">Reference to the calling object.</param>
		/// <returns>The multiplicity of the navigation property in question.</returns>
		/// <remarks>This has been added to EdmLib, but EdmLib won't be released for a while.
		/// If you need to use this functionality before we release EdmLib, then use this method. Change your calls
		/// to use the real method whenever we release EdmLib again.</remarks>
		// Token: 0x06000FB0 RID: 4016 RVA: 0x00038DB4 File Offset: 0x00036FB4
		internal static EdmMultiplicity TargetMultiplicityTemporary(this IEdmNavigationProperty property)
		{
			IEdmTypeReference type = property.Type;
			if (type.IsCollection())
			{
				return EdmMultiplicity.Many;
			}
			if (!type.IsNullable)
			{
				return EdmMultiplicity.One;
			}
			return EdmMultiplicity.ZeroOrOne;
		}

		/// <summary>
		/// Checks if the <paramref name="baseType" /> is assignable to <paramref name="subtype" />.
		/// In other words, if <paramref name="subtype" /> is a subtype of <paramref name="baseType" /> or not.
		/// </summary>
		/// <param name="baseType">Type of the base type.</param>
		/// <param name="subtype">Type of the sub type.</param>
		/// <returns>true, if the <paramref name="baseType" /> is assignable to <paramref name="subtype" />. Otherwise returns false.</returns>
		// Token: 0x06000FB1 RID: 4017 RVA: 0x00038DE0 File Offset: 0x00036FE0
		internal static bool IsAssignableFrom(this IEdmStructuredType baseType, IEdmStructuredType subtype)
		{
			if (baseType.TypeKind != subtype.TypeKind)
			{
				return false;
			}
			if (!baseType.IsODataEntityTypeKind() && !baseType.IsODataComplexTypeKind())
			{
				return false;
			}
			for (IEdmStructuredType edmStructuredType = subtype; edmStructuredType != null; edmStructuredType = edmStructuredType.BaseType)
			{
				if (edmStructuredType.IsEquivalentTo(baseType))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Checks if the primitive type is a geography or geometry type.
		/// </summary>
		/// <param name="primitiveType">The type to check.</param>
		/// <returns>true, if the <paramref name="primitiveType" /> is a geography or geometry type.</returns>
		// Token: 0x06000FB2 RID: 4018 RVA: 0x00038E2C File Offset: 0x0003702C
		internal static bool IsSpatialType(this IEdmPrimitiveType primitiveType)
		{
			switch (primitiveType.PrimitiveKind)
			{
			case EdmPrimitiveTypeKind.Geography:
			case EdmPrimitiveTypeKind.GeographyPoint:
			case EdmPrimitiveTypeKind.GeographyLineString:
			case EdmPrimitiveTypeKind.GeographyPolygon:
			case EdmPrimitiveTypeKind.GeographyCollection:
			case EdmPrimitiveTypeKind.GeographyMultiPolygon:
			case EdmPrimitiveTypeKind.GeographyMultiLineString:
			case EdmPrimitiveTypeKind.GeographyMultiPoint:
			case EdmPrimitiveTypeKind.Geometry:
			case EdmPrimitiveTypeKind.GeometryPoint:
			case EdmPrimitiveTypeKind.GeometryLineString:
			case EdmPrimitiveTypeKind.GeometryPolygon:
			case EdmPrimitiveTypeKind.GeometryCollection:
			case EdmPrimitiveTypeKind.GeometryMultiPolygon:
			case EdmPrimitiveTypeKind.GeometryMultiLineString:
			case EdmPrimitiveTypeKind.GeometryMultiPoint:
				return true;
			}
			return false;
		}

		/// <summary>
		/// Checks if the <paramref name="baseType" /> primitive type is assignable to <paramref name="subtype" /> primitive type.
		/// In other words, if <paramref name="subtype" /> is a subtype of <paramref name="baseType" /> or not.
		/// </summary>
		/// <param name="baseType">Type of the base type.</param>
		/// <param name="subtype">Type of the sub type.</param>
		/// <returns>true, if the <paramref name="baseType" /> is assignable to <paramref name="subtype" />. Otherwise returns false.</returns>
		// Token: 0x06000FB3 RID: 4019 RVA: 0x00038ED0 File Offset: 0x000370D0
		internal static bool IsAssignableFrom(this IEdmPrimitiveType baseType, IEdmPrimitiveType subtype)
		{
			if (baseType.IsEquivalentTo(subtype))
			{
				return true;
			}
			if (!baseType.IsSpatialType() || !subtype.IsSpatialType())
			{
				return false;
			}
			EdmPrimitiveTypeKind primitiveKind = baseType.PrimitiveKind;
			EdmPrimitiveTypeKind primitiveKind2 = subtype.PrimitiveKind;
			switch (primitiveKind)
			{
			case EdmPrimitiveTypeKind.Geography:
				return primitiveKind2 == EdmPrimitiveTypeKind.Geography || primitiveKind2 == EdmPrimitiveTypeKind.GeographyCollection || primitiveKind2 == EdmPrimitiveTypeKind.GeographyLineString || primitiveKind2 == EdmPrimitiveTypeKind.GeographyMultiLineString || primitiveKind2 == EdmPrimitiveTypeKind.GeographyMultiPoint || primitiveKind2 == EdmPrimitiveTypeKind.GeographyMultiPolygon || primitiveKind2 == EdmPrimitiveTypeKind.GeographyPoint || primitiveKind2 == EdmPrimitiveTypeKind.GeographyPolygon;
			case EdmPrimitiveTypeKind.GeographyPoint:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeographyPoint;
			case EdmPrimitiveTypeKind.GeographyLineString:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeographyLineString;
			case EdmPrimitiveTypeKind.GeographyPolygon:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeographyPolygon;
			case EdmPrimitiveTypeKind.GeographyCollection:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeographyCollection || primitiveKind2 == EdmPrimitiveTypeKind.GeographyMultiLineString || primitiveKind2 == EdmPrimitiveTypeKind.GeographyMultiPoint || primitiveKind2 == EdmPrimitiveTypeKind.GeographyMultiPolygon;
			case EdmPrimitiveTypeKind.GeographyMultiPolygon:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeographyMultiPolygon;
			case EdmPrimitiveTypeKind.GeographyMultiLineString:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeographyMultiLineString;
			case EdmPrimitiveTypeKind.GeographyMultiPoint:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeographyMultiPoint;
			case EdmPrimitiveTypeKind.Geometry:
				return primitiveKind2 == EdmPrimitiveTypeKind.Geometry || primitiveKind2 == EdmPrimitiveTypeKind.GeometryCollection || primitiveKind2 == EdmPrimitiveTypeKind.GeometryLineString || primitiveKind2 == EdmPrimitiveTypeKind.GeometryMultiLineString || primitiveKind2 == EdmPrimitiveTypeKind.GeometryMultiPoint || primitiveKind2 == EdmPrimitiveTypeKind.GeometryMultiPolygon || primitiveKind2 == EdmPrimitiveTypeKind.GeometryPoint || primitiveKind2 == EdmPrimitiveTypeKind.GeometryPolygon;
			case EdmPrimitiveTypeKind.GeometryPoint:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeometryPoint;
			case EdmPrimitiveTypeKind.GeometryLineString:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeometryLineString;
			case EdmPrimitiveTypeKind.GeometryPolygon:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeometryPolygon;
			case EdmPrimitiveTypeKind.GeometryCollection:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeometryCollection || primitiveKind2 == EdmPrimitiveTypeKind.GeometryMultiLineString || primitiveKind2 == EdmPrimitiveTypeKind.GeometryMultiPoint || primitiveKind2 == EdmPrimitiveTypeKind.GeometryMultiPolygon;
			case EdmPrimitiveTypeKind.GeometryMultiPolygon:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeometryMultiPolygon;
			case EdmPrimitiveTypeKind.GeometryMultiLineString:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeometryMultiLineString;
			case EdmPrimitiveTypeKind.GeometryMultiPoint:
				return primitiveKind2 == EdmPrimitiveTypeKind.GeometryMultiPoint;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_IsAssignableFrom_Primitive));
			}
		}

		/// <summary>
		/// Returns the primitive CLR type for the specified primitive type reference.
		/// </summary>
		/// <param name="primitiveTypeReference">The primitive type to resolve.</param>
		/// <returns>The CLR type for the primitive type reference.</returns>
		// Token: 0x06000FB4 RID: 4020 RVA: 0x00039034 File Offset: 0x00037234
		internal static Type GetPrimitiveClrType(IEdmPrimitiveTypeReference primitiveTypeReference)
		{
			return EdmLibraryExtensions.GetPrimitiveClrType(primitiveTypeReference.PrimitiveDefinition(), primitiveTypeReference.IsNullable);
		}

		/// <summary>
		/// Turns a <see cref="T:Microsoft.Data.Edm.IEdmType" /> into the corresponding non-nullable <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" />.
		/// </summary>
		/// <param name="type">The type to convert.</param>
		/// <returns>A non-nullable type reference for the <paramref name="type" />.</returns>
		// Token: 0x06000FB5 RID: 4021 RVA: 0x00039047 File Offset: 0x00037247
		internal static IEdmTypeReference ToTypeReference(this IEdmType type)
		{
			return type.ToTypeReference(false);
		}

		/// <summary>
		/// Determines whether the provided <paramref name="type" /> is an open type.
		/// </summary>
		/// <param name="type">The type to check.</param>
		/// <returns>true if the <paramref name="type" /> is an open type; otherwise false.</returns>
		// Token: 0x06000FB6 RID: 4022 RVA: 0x00039050 File Offset: 0x00037250
		internal static bool IsOpenType(this IEdmType type)
		{
			IEdmStructuredType edmStructuredType = type as IEdmStructuredType;
			return edmStructuredType != null && edmStructuredType.IsOpen;
		}

		/// <summary>
		/// Determines whether the provided <paramref name="type" /> is a stream.
		/// </summary>
		/// <param name="type">The type to check.</param>
		/// <returns>true if the <paramref name="type" /> represents a stream; otherwise false.</returns>
		// Token: 0x06000FB7 RID: 4023 RVA: 0x00039070 File Offset: 0x00037270
		internal static bool IsStream(this IEdmType type)
		{
			IEdmPrimitiveType edmPrimitiveType = type as IEdmPrimitiveType;
			return edmPrimitiveType != null && edmPrimitiveType.PrimitiveKind == EdmPrimitiveTypeKind.Stream;
		}

		/// <summary>
		/// Checks whether the specified <paramref name="property" /> is defined for the type <paramref name="type" />.
		/// </summary>
		/// <param name="type">The type to check the properties on.</param>
		/// <param name="property">The property to check for.</param>
		/// <returns>true if the <paramref name="property" /> is defined for the <paramref name="type" />; otherwise false.</returns>
		// Token: 0x06000FB8 RID: 4024 RVA: 0x000390BC File Offset: 0x000372BC
		internal static bool ContainsProperty(this IEdmType type, IEdmProperty property)
		{
			IEdmComplexType edmComplexType = type as IEdmComplexType;
			if (edmComplexType != null)
			{
				return edmComplexType.Properties().Any<IEdmProperty>((IEdmProperty p) => p == property);
			}
			IEdmEntityType edmEntityType = type as IEdmEntityType;
			if (edmEntityType == null)
			{
				return false;
			}
			if (!edmEntityType.Properties().Any<IEdmProperty>((IEdmProperty p) => p == property))
			{
				return edmEntityType.NavigationProperties().Any<IEdmNavigationProperty>((IEdmNavigationProperty p) => p == property);
			}
			return true;
		}

		/// <summary>
		/// Checks whether the specified <paramref name="property" /> is defined for the type <paramref name="typeReference" />.
		/// </summary>
		/// <param name="typeReference">The type to check the properties on.</param>
		/// <param name="property">The property to check for.</param>
		/// <returns>true if the <paramref name="property" /> is defined for the <paramref name="typeReference" />; otherwise false.</returns>
		// Token: 0x06000FB9 RID: 4025 RVA: 0x00039154 File Offset: 0x00037354
		internal static bool ContainsProperty(this IEdmTypeReference typeReference, IEdmProperty property)
		{
			IEdmStructuredTypeReference edmStructuredTypeReference = typeReference.AsStructuredOrNull();
			return edmStructuredTypeReference != null && edmStructuredTypeReference.Definition.ContainsProperty(property);
		}

		/// <summary>
		/// Returns the fully qualified name of an entity container element.
		/// </summary>
		/// <param name="containerElement">The container element to get the full name for.</param>
		/// <returns>The full name of the owning entity container, slash, name of the container element.</returns>
		// Token: 0x06000FBA RID: 4026 RVA: 0x00039179 File Offset: 0x00037379
		internal static string FullName(this IEdmEntityContainerElement containerElement)
		{
			return containerElement.Container.Name + "." + containerElement.Name;
		}

		/// <summary>
		/// Returns the primitive type reference for the given Clr type.
		/// </summary>
		/// <param name="clrType">The Clr type to resolve.</param>
		/// <returns>The primitive type reference for the given Clr type.</returns>
		// Token: 0x06000FBB RID: 4027 RVA: 0x00039198 File Offset: 0x00037398
		internal static IEdmPrimitiveTypeReference GetPrimitiveTypeReference(Type clrType)
		{
			switch (PlatformHelper.GetTypeCode(clrType))
			{
			case TypeCode.Boolean:
				return EdmLibraryExtensions.BooleanTypeReference;
			case TypeCode.SByte:
				return EdmLibraryExtensions.SByteTypeReference;
			case TypeCode.Byte:
				return EdmLibraryExtensions.ByteTypeReference;
			case TypeCode.Int16:
				return EdmLibraryExtensions.Int16TypeReference;
			case TypeCode.Int32:
				return EdmLibraryExtensions.Int32TypeReference;
			case TypeCode.Int64:
				return EdmLibraryExtensions.Int64TypeReference;
			case TypeCode.Single:
				return EdmLibraryExtensions.SingleTypeReference;
			case TypeCode.Double:
				return EdmLibraryExtensions.DoubleTypeReference;
			case TypeCode.Decimal:
				return EdmLibraryExtensions.DecimalTypeReference;
			case TypeCode.DateTime:
				return EdmLibraryExtensions.DateTimeTypeReference;
			case TypeCode.String:
				return EdmLibraryExtensions.StringTypeReference;
			}
			IEdmPrimitiveTypeReference edmPrimitiveTypeReference;
			if (EdmLibraryExtensions.PrimitiveTypeReferenceMap.TryGetValue(clrType, out edmPrimitiveTypeReference))
			{
				return edmPrimitiveTypeReference;
			}
			IEdmPrimitiveType edmPrimitiveType = null;
			if (typeof(GeographyPoint).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyPoint);
			}
			else if (typeof(GeographyLineString).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyLineString);
			}
			else if (typeof(GeographyPolygon).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyPolygon);
			}
			else if (typeof(GeographyMultiPoint).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyMultiPoint);
			}
			else if (typeof(GeographyMultiLineString).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyMultiLineString);
			}
			else if (typeof(GeographyMultiPolygon).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyMultiPolygon);
			}
			else if (typeof(GeographyCollection).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeographyCollection);
			}
			else if (typeof(Geography).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geography);
			}
			else if (typeof(GeometryPoint).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryPoint);
			}
			else if (typeof(GeometryLineString).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryLineString);
			}
			else if (typeof(GeometryPolygon).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryPolygon);
			}
			else if (typeof(GeometryMultiPoint).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryMultiPoint);
			}
			else if (typeof(GeometryMultiLineString).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryMultiLineString);
			}
			else if (typeof(GeometryMultiPolygon).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryMultiPolygon);
			}
			else if (typeof(GeometryCollection).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.GeometryCollection);
			}
			else if (typeof(Geometry).IsAssignableFrom(clrType))
			{
				edmPrimitiveType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Geometry);
			}
			if (edmPrimitiveType == null)
			{
				return null;
			}
			return EdmLibraryExtensions.ToTypeReference(edmPrimitiveType, true);
		}

		/// <summary>
		/// Turns a <see cref="T:Microsoft.Data.Edm.IEdmType" /> into the corresponding <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" />.
		/// </summary>
		/// <param name="type">The type to convert.</param>
		/// <param name="nullable">true if the returned type reference should be nullable; otherwise false.</param>
		/// <returns>A type reference for the <paramref name="type" />.</returns>
		// Token: 0x06000FBC RID: 4028 RVA: 0x0003948C File Offset: 0x0003768C
		internal static IEdmTypeReference ToTypeReference(this IEdmType type, bool nullable)
		{
			if (type == null)
			{
				return null;
			}
			switch (type.TypeKind)
			{
			case EdmTypeKind.Primitive:
				return EdmLibraryExtensions.ToTypeReference((IEdmPrimitiveType)type, nullable);
			case EdmTypeKind.Entity:
				return new EdmEntityTypeReference((IEdmEntityType)type, nullable);
			case EdmTypeKind.Complex:
				return new EdmComplexTypeReference((IEdmComplexType)type, nullable);
			case EdmTypeKind.Row:
				return new EdmRowTypeReference((IEdmRowType)type, nullable);
			case EdmTypeKind.Collection:
				return new EdmCollectionTypeReference((IEdmCollectionType)type, nullable);
			case EdmTypeKind.EntityReference:
				return new EdmEntityReferenceTypeReference((IEdmEntityReferenceType)type, nullable);
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_ToTypeReference));
		}

		/// <summary>
		/// Creates the EDM type name for a collection of the specified item type name. E.g. Collection(Edm.String)
		/// </summary>
		/// <param name="itemTypeName">Type name of the items in the collection.</param>
		/// <returns>Type name for a collection of the specified item type name.</returns>
		// Token: 0x06000FBD RID: 4029 RVA: 0x00039528 File Offset: 0x00037728
		internal static string GetCollectionTypeName(string itemTypeName)
		{
			return string.Format(CultureInfo.InvariantCulture, "Collection({0})", new object[] { itemTypeName });
		}

		/// <summary>
		/// Finds the entity set with the specified container and name.
		/// </summary>
		/// <param name="model">The model to find the entity set in.</param>
		/// <param name="containerQualifiedEntitySetName">The container qualified name of the entity set.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> with the specified name or null if no such entity set exists.</returns>
		// Token: 0x06000FBE RID: 4030 RVA: 0x0003957A File Offset: 0x0003777A
		internal static IEdmEntitySet ResolveEntitySet(this IEdmModel model, string containerQualifiedEntitySetName)
		{
			return EdmLibraryExtensions.ResolveContainerQualifiedElementName(model, containerQualifiedEntitySetName, delegate(IEdmEntityContainer container, string entitySetName)
			{
				IEdmEntitySet edmEntitySet = container.FindEntitySet(entitySetName);
				if (edmEntitySet != null)
				{
					return new IEdmEntitySet[] { edmEntitySet };
				}
				return Enumerable.Empty<IEdmEntityContainerElement>();
			}).Cast<IEdmEntitySet>().SingleOrDefault<IEdmEntitySet>();
		}

		/// <summary>
		/// Finds the function import group with the specified container and name. If the name contains the function parameters, this
		/// method will return the function import with matching parameters.
		/// </summary>
		/// <param name="model">The model to find the function import in.</param>
		/// <param name="containerQualifiedFunctionImportName">The container qualified name of the function import.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> group with the specified name or null if no such function import exists.</returns>
		// Token: 0x06000FBF RID: 4031 RVA: 0x000395AA File Offset: 0x000377AA
		internal static IEnumerable<IEdmFunctionImport> ResolveFunctionImports(this IEdmModel model, string containerQualifiedFunctionImportName)
		{
			return model.ResolveFunctionImports(containerQualifiedFunctionImportName, true);
		}

		/// <summary>
		/// Finds the function import group with the specified container and name. If the name contains the function parameters, this
		/// method will return the function import with matching parameters.
		/// </summary>
		/// <param name="model">The model to find the function import in.</param>
		/// <param name="containerQualifiedFunctionImportName">The container qualified name of the function import. May contain parameter type names, e.g. Function1(P1Type,P2Type) only if <paramref name="allowParameterTypeNames" /> is true.</param>
		/// <param name="allowParameterTypeNames">Whether parameter type names are allowed to appear in the function import name to resolve.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> group with the specified name or null if no such function import exists.</returns>
		// Token: 0x06000FC0 RID: 4032 RVA: 0x000395D0 File Offset: 0x000377D0
		internal static IEnumerable<IEdmFunctionImport> ResolveFunctionImports(this IEdmModel model, string containerQualifiedFunctionImportName, bool allowParameterTypeNames)
		{
			return EdmLibraryExtensions.ResolveContainerQualifiedElementName(model, containerQualifiedFunctionImportName, (IEdmEntityContainer container, string functionImportName) => container.ResolveFunctionImports(functionImportName, allowParameterTypeNames).Cast<IEdmEntityContainerElement>()).Cast<IEdmFunctionImport>();
		}

		/// <summary>
		/// Resolves a function import or function import group.
		/// </summary>
		/// <param name="container">The entity container.</param>
		/// <param name="functionImportName">The function import name to resolve. May contain parameter type names, e.g. Function1(P1Type,P2Type)</param>
		/// <returns>The resolved function import or function import group.</returns>
		// Token: 0x06000FC1 RID: 4033 RVA: 0x00039602 File Offset: 0x00037802
		internal static IEnumerable<IEdmFunctionImport> ResolveFunctionImports(this IEdmEntityContainer container, string functionImportName)
		{
			return container.ResolveFunctionImports(functionImportName, true);
		}

		/// <summary>
		/// Resolves a function import or function import group.
		/// </summary>
		/// <param name="container">The entity container.</param>
		/// <param name="functionImportName">The function import name to resolve. May contain parameter type names, e.g. Function1(P1Type,P2Type) only if <paramref name="allowParameterTypeNames" /> is true.</param>
		/// <param name="allowParameterTypeNames">Whether parameter type names are allowed to appear in the function import name to resolve.</param>
		/// <returns>The resolved function import or function import group.</returns>
		// Token: 0x06000FC2 RID: 4034 RVA: 0x00039628 File Offset: 0x00037828
		internal static IEnumerable<IEdmFunctionImport> ResolveFunctionImports(this IEdmEntityContainer container, string functionImportName, bool allowParameterTypeNames)
		{
			if (string.IsNullOrEmpty(functionImportName))
			{
				return Enumerable.Empty<IEdmFunctionImport>();
			}
			int num = functionImportName.IndexOf('(');
			string text;
			if (num > 0)
			{
				if (!allowParameterTypeNames)
				{
					return Enumerable.Empty<IEdmFunctionImport>();
				}
				text = functionImportName.Substring(0, num);
			}
			else
			{
				text = functionImportName;
			}
			IEnumerable<IEdmFunctionImport> enumerable = container.FindFunctionImports(text);
			if (num > 0)
			{
				return enumerable.Where<IEdmFunctionImport>((IEdmFunctionImport f) => f.NameWithParameters().Equals(functionImportName, StringComparison.Ordinal));
			}
			return enumerable;
		}

		/// <summary>
		/// Finds all function imports with the given name which are bindable to an instance of the giving binding type or a more derived type.
		/// </summary>
		/// <param name="model">The model to find the function import in.</param>
		/// <param name="bindingType">The binding entity type.</param>
		/// <param name="functionImportName">The name of the function imports to find. May be qualified with an entity container name.</param>
		/// <returns>The function imports that match the search criteria.</returns>
		// Token: 0x06000FC3 RID: 4035 RVA: 0x000396F8 File Offset: 0x000378F8
		internal static IEnumerable<IEdmFunctionImport> FindFunctionImportsByBindingParameterTypeHierarchy(this IEdmModel model, IEdmEntityType bindingType, string functionImportName)
		{
			return from f in model.ResolveFunctionImports(functionImportName, false)
				where f.IsBindable && f.Parameters.Any<IEdmFunctionParameter>() && f.Parameters.First<IEdmFunctionParameter>().Type.Definition.IsOrInheritsFrom(bindingType)
				select f;
		}

		/// <summary>
		/// Finds all function imports with the given name which are bindable to an instance of the giving binding type or a more derived type.
		/// </summary>
		/// <param name="model">The model to find the function import in.</param>
		/// <param name="bindingType">The binding entity type.</param>
		/// <param name="functionImportName">The name of the function imports to find. May be qualified with an entity container name.</param>
		/// <returns>The function imports that match the search criteria.</returns>
		// Token: 0x06000FC4 RID: 4036 RVA: 0x00039790 File Offset: 0x00037990
		internal static IEnumerable<IEdmFunctionImport> FindFunctionImportsBySpecificBindingParameterType(this IEdmModel model, IEdmType bindingType, string functionImportName)
		{
			if (bindingType != null)
			{
				return from f in model.ResolveFunctionImports(functionImportName, false)
					where f.IsBindable && f.Parameters.Any<IEdmFunctionParameter>() && f.Parameters.First<IEdmFunctionParameter>().Type.Definition.ODataFullName() == bindingType.ODataFullName()
					select f;
			}
			return from f in model.ResolveFunctionImports(functionImportName, false)
				where !f.IsBindable
				select f;
		}

		/// <summary>
		/// Returns the primitive CLR type for the specified primitive type reference.
		/// </summary>
		/// <param name="primitiveType">The primitive type to resolve.</param>
		/// <param name="isNullable">Whether the returned type should be a nullable variant or not.</param>
		/// <returns>The CLR type for the primitive type reference.</returns>
		// Token: 0x06000FC5 RID: 4037 RVA: 0x00039800 File Offset: 0x00037A00
		internal static Type GetPrimitiveClrType(IEdmPrimitiveType primitiveType, bool isNullable)
		{
			switch (primitiveType.PrimitiveKind)
			{
			case EdmPrimitiveTypeKind.Binary:
				return typeof(byte[]);
			case EdmPrimitiveTypeKind.Boolean:
				if (!isNullable)
				{
					return typeof(bool);
				}
				return typeof(bool?);
			case EdmPrimitiveTypeKind.Byte:
				if (!isNullable)
				{
					return typeof(byte);
				}
				return typeof(byte?);
			case EdmPrimitiveTypeKind.DateTime:
				if (!isNullable)
				{
					return typeof(DateTime);
				}
				return typeof(DateTime?);
			case EdmPrimitiveTypeKind.DateTimeOffset:
				if (!isNullable)
				{
					return typeof(DateTimeOffset);
				}
				return typeof(DateTimeOffset?);
			case EdmPrimitiveTypeKind.Decimal:
				if (!isNullable)
				{
					return typeof(decimal);
				}
				return typeof(decimal?);
			case EdmPrimitiveTypeKind.Double:
				if (!isNullable)
				{
					return typeof(double);
				}
				return typeof(double?);
			case EdmPrimitiveTypeKind.Guid:
				if (!isNullable)
				{
					return typeof(Guid);
				}
				return typeof(Guid?);
			case EdmPrimitiveTypeKind.Int16:
				if (!isNullable)
				{
					return typeof(short);
				}
				return typeof(short?);
			case EdmPrimitiveTypeKind.Int32:
				if (!isNullable)
				{
					return typeof(int);
				}
				return typeof(int?);
			case EdmPrimitiveTypeKind.Int64:
				if (!isNullable)
				{
					return typeof(long);
				}
				return typeof(long?);
			case EdmPrimitiveTypeKind.SByte:
				if (!isNullable)
				{
					return typeof(sbyte);
				}
				return typeof(sbyte?);
			case EdmPrimitiveTypeKind.Single:
				if (!isNullable)
				{
					return typeof(float);
				}
				return typeof(float?);
			case EdmPrimitiveTypeKind.String:
				return typeof(string);
			case EdmPrimitiveTypeKind.Stream:
				return typeof(Stream);
			case EdmPrimitiveTypeKind.Time:
				if (!isNullable)
				{
					return typeof(TimeSpan);
				}
				return typeof(TimeSpan?);
			case EdmPrimitiveTypeKind.Geography:
				return typeof(Geography);
			case EdmPrimitiveTypeKind.GeographyPoint:
				return typeof(GeographyPoint);
			case EdmPrimitiveTypeKind.GeographyLineString:
				return typeof(GeographyLineString);
			case EdmPrimitiveTypeKind.GeographyPolygon:
				return typeof(GeographyPolygon);
			case EdmPrimitiveTypeKind.GeographyCollection:
				return typeof(GeographyCollection);
			case EdmPrimitiveTypeKind.GeographyMultiPolygon:
				return typeof(GeographyMultiPolygon);
			case EdmPrimitiveTypeKind.GeographyMultiLineString:
				return typeof(GeographyMultiLineString);
			case EdmPrimitiveTypeKind.GeographyMultiPoint:
				return typeof(GeographyMultiPoint);
			case EdmPrimitiveTypeKind.Geometry:
				return typeof(Geometry);
			case EdmPrimitiveTypeKind.GeometryPoint:
				return typeof(GeometryPoint);
			case EdmPrimitiveTypeKind.GeometryLineString:
				return typeof(GeometryLineString);
			case EdmPrimitiveTypeKind.GeometryPolygon:
				return typeof(GeometryPolygon);
			case EdmPrimitiveTypeKind.GeometryCollection:
				return typeof(GeometryCollection);
			case EdmPrimitiveTypeKind.GeometryMultiPolygon:
				return typeof(GeometryMultiPolygon);
			case EdmPrimitiveTypeKind.GeometryMultiLineString:
				return typeof(GeometryMultiLineString);
			case EdmPrimitiveTypeKind.GeometryMultiPoint:
				return typeof(GeometryMultiPoint);
			default:
				return null;
			}
		}

		/// <summary>
		/// Returns Collection item type name or null if the provided type name is not a collection.
		/// </summary>
		/// <param name="typeName">Collection type name.</param>
		/// <param name="isNested">Whether it is a nested (recursive) call.</param>
		/// <returns>Collection element type name or null if not a collection.</returns>
		/// <remarks>
		/// The following rules are used for collection type names:
		/// - it has to start with "Collection(" and end with ")" - trailing and leading whitespaces make the type not to be recognized as collection.
		/// - there is to be no characters (including whitespaces) between "Collection" and "(" - otherwise it won't berecognized as collection
		/// - collection item type name has to be a non-empty string - i.e. "Collection()" won't be recognized as collection
		/// - nested collection - e.g. "Collection(Collection(Edm.Int32))" - are not supported - we will throw
		/// Note the following are examples of valid type names which are not collection:
		/// - "Collection()"
		/// - " Collection(Edm.Int32)"
		/// - "Collection (Edm.Int32)"
		/// - "Collection("
		/// </remarks>
		// Token: 0x06000FC6 RID: 4038 RVA: 0x00039AB8 File Offset: 0x00037CB8
		private static string GetCollectionItemTypeName(string typeName, bool isNested)
		{
			int length = "Collection".Length;
			if (typeName == null || !typeName.StartsWith("Collection(", StringComparison.Ordinal) || typeName[typeName.Length - 1] != ')' || typeName.Length == length + 2)
			{
				return null;
			}
			if (isNested)
			{
				throw new ODataException(Strings.ValidationUtils_NestedCollectionsAreNotSupported);
			}
			string text = typeName.Substring(length + 1, typeName.Length - (length + 2));
			EdmLibraryExtensions.GetCollectionItemTypeName(text, true);
			return text;
		}

		/// <summary>
		/// Gets the function import parameter types in string.
		/// </summary>
		/// <param name="functionImport">Function import in question.</param>
		/// <returns>Comma separated function import parameter types enclosed in parantheses.</returns>
		// Token: 0x06000FC7 RID: 4039 RVA: 0x00039B38 File Offset: 0x00037D38
		private static string ParameterTypesToString(this IEdmFunctionImport functionImport)
		{
			return '(' + string.Join(",", functionImport.Parameters.Select<IEdmFunctionParameter, string>((IEdmFunctionParameter p) => p.Type.ODataFullName()).ToArray<string>()) + ')';
		}

		/// <summary>
		/// Gets a reference to a primitive kind definition of the appropriate kind.
		/// </summary>
		/// <param name="primitiveType">Primitive type to create a reference for.</param>
		/// <param name="nullable">Flag specifying if the referenced type should be nullable per default.</param>
		/// <returns>A new primitive type reference.</returns>
		// Token: 0x06000FC8 RID: 4040 RVA: 0x00039B90 File Offset: 0x00037D90
		private static EdmPrimitiveTypeReference ToTypeReference(IEdmPrimitiveType primitiveType, bool nullable)
		{
			switch (primitiveType.PrimitiveKind)
			{
			case EdmPrimitiveTypeKind.Binary:
				return new EdmBinaryTypeReference(primitiveType, nullable);
			case EdmPrimitiveTypeKind.Boolean:
			case EdmPrimitiveTypeKind.Byte:
			case EdmPrimitiveTypeKind.Double:
			case EdmPrimitiveTypeKind.Guid:
			case EdmPrimitiveTypeKind.Int16:
			case EdmPrimitiveTypeKind.Int32:
			case EdmPrimitiveTypeKind.Int64:
			case EdmPrimitiveTypeKind.SByte:
			case EdmPrimitiveTypeKind.Single:
			case EdmPrimitiveTypeKind.Stream:
				return new EdmPrimitiveTypeReference(primitiveType, nullable);
			case EdmPrimitiveTypeKind.DateTime:
			case EdmPrimitiveTypeKind.DateTimeOffset:
			case EdmPrimitiveTypeKind.Time:
				return new EdmTemporalTypeReference(primitiveType, nullable);
			case EdmPrimitiveTypeKind.Decimal:
				return new EdmDecimalTypeReference(primitiveType, nullable);
			case EdmPrimitiveTypeKind.String:
				return new EdmStringTypeReference(primitiveType, nullable);
			case EdmPrimitiveTypeKind.Geography:
			case EdmPrimitiveTypeKind.GeographyPoint:
			case EdmPrimitiveTypeKind.GeographyLineString:
			case EdmPrimitiveTypeKind.GeographyPolygon:
			case EdmPrimitiveTypeKind.GeographyCollection:
			case EdmPrimitiveTypeKind.GeographyMultiPolygon:
			case EdmPrimitiveTypeKind.GeographyMultiLineString:
			case EdmPrimitiveTypeKind.GeographyMultiPoint:
			case EdmPrimitiveTypeKind.Geometry:
			case EdmPrimitiveTypeKind.GeometryPoint:
			case EdmPrimitiveTypeKind.GeometryLineString:
			case EdmPrimitiveTypeKind.GeometryPolygon:
			case EdmPrimitiveTypeKind.GeometryCollection:
			case EdmPrimitiveTypeKind.GeometryMultiPolygon:
			case EdmPrimitiveTypeKind.GeometryMultiLineString:
			case EdmPrimitiveTypeKind.GeometryMultiPoint:
				return new EdmSpatialTypeReference(primitiveType, nullable);
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodesCommon.EdmLibraryExtensions_PrimitiveTypeReference));
			}
		}

		/// <summary>
		/// Gets the single entity container or the default one if there are multiple containers.
		/// </summary>
		/// <param name="model">Model to find entity containers in.</param>
		/// <param name="foundContainer">Single container that was found.</param>
		/// <returns>Entity Container found in the model</returns>
		// Token: 0x06000FC9 RID: 4041 RVA: 0x00039C70 File Offset: 0x00037E70
		private static bool TryGetSingleOrDefaultEntityContainer(this IEdmModel model, out IEdmEntityContainer foundContainer)
		{
			IEdmEntityContainer[] array = model.EntityContainers().ToArray<IEdmEntityContainer>();
			foundContainer = null;
			if (array.Length > 1)
			{
				IEdmEntityContainer edmEntityContainer = array.SingleOrDefault<IEdmEntityContainer>(new Func<IEdmEntityContainer, bool>(model.IsDefaultEntityContainer));
				if (edmEntityContainer != null)
				{
					foundContainer = edmEntityContainer;
				}
			}
			else if (array.Length == 1)
			{
				foundContainer = array[0];
			}
			return foundContainer != null;
		}

		/// <summary>
		/// Finds the container elements with the specified container and name.
		/// </summary>
		/// <param name="model">The model to find the element in.</param>
		/// <param name="containerQualifiedElementName">The container qualified name of the elements.</param>
		/// <param name="resolver">The resolver method to resolve the elements.</param>
		/// <returns>The enumeration of <see cref="T:Microsoft.Data.Edm.IEdmEntityContainerElement" /> with the specified name or null if no such element exists.</returns>
		// Token: 0x06000FCA RID: 4042 RVA: 0x00039CC0 File Offset: 0x00037EC0
		private static IEnumerable<IEdmEntityContainerElement> ResolveContainerQualifiedElementName(IEdmModel model, string containerQualifiedElementName, Func<IEdmEntityContainer, string, IEnumerable<IEdmEntityContainerElement>> resolver)
		{
			if (string.IsNullOrEmpty(containerQualifiedElementName))
			{
				return Enumerable.Empty<IEdmEntityContainerElement>();
			}
			IEdmEntityContainer edmEntityContainer = null;
			string text;
			if (containerQualifiedElementName.IndexOf('.') < 0)
			{
				if (!model.TryGetSingleOrDefaultEntityContainer(out edmEntityContainer))
				{
					return Enumerable.Empty<IEdmEntityContainerElement>();
				}
				text = containerQualifiedElementName;
			}
			else
			{
				int num = containerQualifiedElementName.IndexOf('(');
				string text2 = ((num < 0) ? containerQualifiedElementName : containerQualifiedElementName.Substring(0, num));
				int num2 = text2.LastIndexOf('.');
				if (num2 < 0)
				{
					return Enumerable.Empty<IEdmEntityContainerElement>();
				}
				string text3 = containerQualifiedElementName.Substring(0, num2);
				text = containerQualifiedElementName.Substring(num2 + 1);
				if (string.IsNullOrEmpty(text3) || string.IsNullOrEmpty(text))
				{
					return Enumerable.Empty<IEdmEntityContainerElement>();
				}
				edmEntityContainer = model.FindEntityContainer(text3);
				if (edmEntityContainer == null)
				{
					return Enumerable.Empty<IEdmEntityContainerElement>();
				}
			}
			return resolver(edmEntityContainer, text);
		}

		/// <summary>The qualifier to turn a type name into a Collection type name.</summary>
		// Token: 0x04000589 RID: 1417
		private const string CollectionTypeQualifier = "Collection";

		/// <summary>Format string to describe a Collection of a given type.</summary>
		// Token: 0x0400058A RID: 1418
		private const string CollectionTypeFormat = "Collection({0})";

		/// <summary>
		/// Map of CLR primitive type to EDM primitive type reference. Doesn't include spatial types since they need assignability and not equality.
		/// </summary>
		// Token: 0x0400058B RID: 1419
		private static readonly Dictionary<Type, IEdmPrimitiveTypeReference> PrimitiveTypeReferenceMap = new Dictionary<Type, IEdmPrimitiveTypeReference>(EqualityComparer<Type>.Default);

		/// <summary>Type reference for Edm.Boolean.</summary>
		// Token: 0x0400058C RID: 1420
		private static readonly EdmPrimitiveTypeReference BooleanTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Boolean), false);

		/// <summary>Type reference for Edm.Byte.</summary>
		// Token: 0x0400058D RID: 1421
		private static readonly EdmPrimitiveTypeReference ByteTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Byte), false);

		/// <summary>Type reference for Edm.DateTime.</summary>
		// Token: 0x0400058E RID: 1422
		private static readonly EdmPrimitiveTypeReference DateTimeTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.DateTime), false);

		/// <summary>Type reference for Edm.Decimal.</summary>
		// Token: 0x0400058F RID: 1423
		private static readonly EdmPrimitiveTypeReference DecimalTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Decimal), false);

		/// <summary>Type reference for Edm.Double.</summary>
		// Token: 0x04000590 RID: 1424
		private static readonly EdmPrimitiveTypeReference DoubleTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Double), false);

		/// <summary>Type reference for Edm.Int16.</summary>
		// Token: 0x04000591 RID: 1425
		private static readonly EdmPrimitiveTypeReference Int16TypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int16), false);

		/// <summary>Type reference for Edm.Int32.</summary>
		// Token: 0x04000592 RID: 1426
		private static readonly EdmPrimitiveTypeReference Int32TypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int32), false);

		/// <summary>Type reference for Edm.Int64.</summary>
		// Token: 0x04000593 RID: 1427
		private static readonly EdmPrimitiveTypeReference Int64TypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int64), false);

		/// <summary>Type reference for Edm.SByte.</summary>
		// Token: 0x04000594 RID: 1428
		private static readonly EdmPrimitiveTypeReference SByteTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.SByte), false);

		/// <summary>Type reference for Edm.String.</summary>
		// Token: 0x04000595 RID: 1429
		private static readonly EdmPrimitiveTypeReference StringTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.String), true);

		/// <summary>Type reference for Edm.Float.</summary>
		// Token: 0x04000596 RID: 1430
		private static readonly EdmPrimitiveTypeReference SingleTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Single), false);
	}
}
