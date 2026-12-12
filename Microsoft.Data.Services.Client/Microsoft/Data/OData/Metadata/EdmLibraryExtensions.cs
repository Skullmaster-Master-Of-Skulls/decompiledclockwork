using System;
using System.Collections.Generic;
using System.Data.Services.Client;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Class with code that will eventually live in EdmLib.
	/// </summary>
	/// <remarks>This class should go away completely when the EdmLib integration is fully done.</remarks>
	// Token: 0x0200001D RID: 29
	internal static class EdmLibraryExtensions
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		// Token: 0x060000A3 RID: 163 RVA: 0x00004440 File Offset: 0x00002640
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
		/// Returns the fully qualified name of an entity container element.
		/// </summary>
		/// <param name="containerElement">The container element to get the full name for.</param>
		/// <returns>The full name of the owning entity container, slash, name of the container element.</returns>
		// Token: 0x060000A4 RID: 164 RVA: 0x00004909 File Offset: 0x00002B09
		internal static string FullName(this IEdmEntityContainerElement containerElement)
		{
			return containerElement.Container.Name + "." + containerElement.Name;
		}

		/// <summary>
		/// Turns a <see cref="T:Microsoft.Data.Edm.IEdmType" /> into the corresponding <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" />.
		/// </summary>
		/// <param name="type">The type to convert.</param>
		/// <param name="nullable">true if the returned type reference should be nullable; otherwise false.</param>
		/// <returns>A type reference for the <paramref name="type" />.</returns>
		// Token: 0x060000A5 RID: 165 RVA: 0x00004928 File Offset: 0x00002B28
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
		// Token: 0x060000A6 RID: 166 RVA: 0x000049C4 File Offset: 0x00002BC4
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
		// Token: 0x060000A7 RID: 167 RVA: 0x00004A16 File Offset: 0x00002C16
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
		/// Gets a reference to a primitive kind definition of the appropriate kind.
		/// </summary>
		/// <param name="primitiveType">Primitive type to create a reference for.</param>
		/// <param name="nullable">Flag specifying if the referenced type should be nullable per default.</param>
		/// <returns>A new primitive type reference.</returns>
		// Token: 0x060000A8 RID: 168 RVA: 0x00004A48 File Offset: 0x00002C48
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
		// Token: 0x060000A9 RID: 169 RVA: 0x00004B28 File Offset: 0x00002D28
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
		// Token: 0x060000AA RID: 170 RVA: 0x00004B78 File Offset: 0x00002D78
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
		// Token: 0x04000181 RID: 385
		private const string CollectionTypeQualifier = "Collection";

		/// <summary>Format string to describe a Collection of a given type.</summary>
		// Token: 0x04000182 RID: 386
		private const string CollectionTypeFormat = "Collection({0})";

		/// <summary>
		/// Map of CLR primitive type to EDM primitive type reference. Doesn't include spatial types since they need assignability and not equality.
		/// </summary>
		// Token: 0x04000183 RID: 387
		private static readonly Dictionary<Type, IEdmPrimitiveTypeReference> PrimitiveTypeReferenceMap = new Dictionary<Type, IEdmPrimitiveTypeReference>(EqualityComparer<Type>.Default);

		/// <summary>Type reference for Edm.Boolean.</summary>
		// Token: 0x04000184 RID: 388
		private static readonly EdmPrimitiveTypeReference BooleanTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Boolean), false);

		/// <summary>Type reference for Edm.Byte.</summary>
		// Token: 0x04000185 RID: 389
		private static readonly EdmPrimitiveTypeReference ByteTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Byte), false);

		/// <summary>Type reference for Edm.DateTime.</summary>
		// Token: 0x04000186 RID: 390
		private static readonly EdmPrimitiveTypeReference DateTimeTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.DateTime), false);

		/// <summary>Type reference for Edm.Decimal.</summary>
		// Token: 0x04000187 RID: 391
		private static readonly EdmPrimitiveTypeReference DecimalTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Decimal), false);

		/// <summary>Type reference for Edm.Double.</summary>
		// Token: 0x04000188 RID: 392
		private static readonly EdmPrimitiveTypeReference DoubleTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Double), false);

		/// <summary>Type reference for Edm.Int16.</summary>
		// Token: 0x04000189 RID: 393
		private static readonly EdmPrimitiveTypeReference Int16TypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int16), false);

		/// <summary>Type reference for Edm.Int32.</summary>
		// Token: 0x0400018A RID: 394
		private static readonly EdmPrimitiveTypeReference Int32TypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int32), false);

		/// <summary>Type reference for Edm.Int64.</summary>
		// Token: 0x0400018B RID: 395
		private static readonly EdmPrimitiveTypeReference Int64TypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Int64), false);

		/// <summary>Type reference for Edm.SByte.</summary>
		// Token: 0x0400018C RID: 396
		private static readonly EdmPrimitiveTypeReference SByteTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.SByte), false);

		/// <summary>Type reference for Edm.String.</summary>
		// Token: 0x0400018D RID: 397
		private static readonly EdmPrimitiveTypeReference StringTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.String), true);

		/// <summary>Type reference for Edm.Float.</summary>
		// Token: 0x0400018E RID: 398
		private static readonly EdmPrimitiveTypeReference SingleTypeReference = EdmLibraryExtensions.ToTypeReference(EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.Single), false);
	}
}
