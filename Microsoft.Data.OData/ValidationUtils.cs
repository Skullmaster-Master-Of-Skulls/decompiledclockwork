using System;
using System.Globalization;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Csdl;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods for validating OData content (applicable for readers and writers).
	/// </summary>
	// Token: 0x02000258 RID: 600
	internal static class ValidationUtils
	{
		/// <summary>
		/// Validates that an open property value is supported.
		/// </summary>
		/// <param name="propertyName">The name of the open property.</param>
		/// <param name="value">The value of the open property.</param>
		/// <param name="undeclaredPropertyBehaviorKinds">Value of UndeclaredPropertyBehaviorKinds in message settings.</param>
		// Token: 0x060013B3 RID: 5043 RVA: 0x0004A40C File Offset: 0x0004860C
		internal static void ValidateOpenPropertyValue(string propertyName, object value, ODataUndeclaredPropertyBehaviorKinds undeclaredPropertyBehaviorKinds)
		{
			bool flag = !undeclaredPropertyBehaviorKinds.HasFlag(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) && !undeclaredPropertyBehaviorKinds.HasFlag(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty);
			if (flag && value is ODataCollectionValue)
			{
				throw new ODataException(Strings.ValidationUtils_OpenCollectionProperty(propertyName));
			}
			if (value is ODataStreamReferenceValue)
			{
				throw new ODataException(Strings.ValidationUtils_OpenStreamProperty(propertyName));
			}
		}

		/// <summary>
		/// Validates a type kind for a value type.
		/// </summary>
		/// <param name="typeKind">The type kind.</param>
		/// <param name="typeName">The name of the type (used for error reporting only).</param>
		// Token: 0x060013B4 RID: 5044 RVA: 0x0004A46F File Offset: 0x0004866F
		internal static void ValidateValueTypeKind(EdmTypeKind typeKind, string typeName)
		{
			if (typeKind != EdmTypeKind.Primitive && typeKind != EdmTypeKind.Complex && typeKind != EdmTypeKind.Collection)
			{
				throw new ODataException(Strings.ValidationUtils_IncorrectValueTypeKind(typeName, typeKind.ToString()));
			}
		}

		/// <summary>
		/// Validates that <paramref name="collectionTypeName" /> is a valid type name for a collection and returns its item type name.
		/// </summary>
		/// <param name="collectionTypeName">The name of the collection type.</param>
		/// <returns>The item type name for the <paramref name="collectionTypeName" />.</returns>
		// Token: 0x060013B5 RID: 5045 RVA: 0x0004A494 File Offset: 0x00048694
		internal static string ValidateCollectionTypeName(string collectionTypeName)
		{
			string collectionItemTypeName = EdmLibraryExtensions.GetCollectionItemTypeName(collectionTypeName);
			if (collectionItemTypeName == null)
			{
				throw new ODataException(Strings.ValidationUtils_InvalidCollectionTypeName(collectionTypeName));
			}
			return collectionItemTypeName;
		}

		/// <summary>
		/// Validates that the <paramref name="payloadEntityTypeReference" /> is assignable to the <paramref name="expectedEntityTypeReference" />
		/// and fails if it's not.
		/// </summary>
		/// <param name="expectedEntityTypeReference">The expected entity type reference, the base type of the entities expected.</param>
		/// <param name="payloadEntityTypeReference">The payload entity type reference to validate.</param>
		// Token: 0x060013B6 RID: 5046 RVA: 0x0004A4B8 File Offset: 0x000486B8
		internal static void ValidateEntityTypeIsAssignable(IEdmEntityTypeReference expectedEntityTypeReference, IEdmEntityTypeReference payloadEntityTypeReference)
		{
			if (!expectedEntityTypeReference.EntityDefinition().IsAssignableFrom(payloadEntityTypeReference.EntityDefinition()))
			{
				throw new ODataException(Strings.ValidationUtils_EntryTypeNotAssignableToExpectedType(payloadEntityTypeReference.ODataFullName(), expectedEntityTypeReference.ODataFullName()));
			}
		}

		/// <summary>
		/// Validates that the <paramref name="typeReference" /> represents a collection type.
		/// </summary>
		/// <param name="typeReference">The type reference to validate.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmCollectionTypeReference" /> instance representing the collection passed as <paramref name="typeReference" />.</returns>
		// Token: 0x060013B7 RID: 5047 RVA: 0x0004A4E4 File Offset: 0x000486E4
		internal static IEdmCollectionTypeReference ValidateCollectionType(IEdmTypeReference typeReference)
		{
			IEdmCollectionTypeReference edmCollectionTypeReference = typeReference.AsCollectionOrNull();
			if (edmCollectionTypeReference != null && !typeReference.IsNonEntityCollectionType())
			{
				throw new ODataException(Strings.ValidationUtils_InvalidCollectionTypeReference(typeReference.TypeKind()));
			}
			return edmCollectionTypeReference;
		}

		/// <summary>
		/// Validates an item of a collection to ensure it is not of collection and stream reference types.
		/// </summary>
		/// <param name="item">The collection item.</param>
		/// <param name="isStreamable">True if the items in the collection are streamable, false otherwise.</param>
		// Token: 0x060013B8 RID: 5048 RVA: 0x0004A51A File Offset: 0x0004871A
		internal static void ValidateCollectionItem(object item, bool isStreamable)
		{
			if (!isStreamable && item == null)
			{
				throw new ODataException(Strings.ValidationUtils_NonStreamingCollectionElementsMustNotBeNull);
			}
			if (item is ODataCollectionValue)
			{
				throw new ODataException(Strings.ValidationUtils_NestedCollectionsAreNotSupported);
			}
			if (item is ODataStreamReferenceValue)
			{
				throw new ODataException(Strings.ValidationUtils_StreamReferenceValuesNotSupportedInCollections);
			}
		}

		/// <summary>
		/// Validates a null collection item against the expected type.
		/// </summary>
		/// <param name="expectedItemType">The expected item type or null if no expected item type exists.</param>
		/// <param name="writerBehavior">The <see cref="T:Microsoft.Data.OData.ODataWriterBehavior" /> instance controlling the behavior of the writer.</param>
		// Token: 0x060013B9 RID: 5049 RVA: 0x0004A553 File Offset: 0x00048753
		internal static void ValidateNullCollectionItem(IEdmTypeReference expectedItemType, ODataWriterBehavior writerBehavior)
		{
			if (expectedItemType != null && expectedItemType.IsODataPrimitiveTypeKind() && !expectedItemType.IsNullable && !writerBehavior.AllowNullValuesForNonNullablePrimitiveTypes)
			{
				throw new ODataException(Strings.ValidationUtils_NullCollectionItemForNonNullableType(expectedItemType.ODataFullName()));
			}
		}

		/// <summary>
		/// Validates a stream reference property to ensure it's not null and its name if correct.
		/// </summary>
		/// <param name="streamProperty">The stream reference property to validate.</param>
		/// <param name="edmProperty">Property metadata to validate against.</param>
		// Token: 0x060013BA RID: 5050 RVA: 0x0004A581 File Offset: 0x00048781
		internal static void ValidateStreamReferenceProperty(ODataProperty streamProperty, IEdmProperty edmProperty)
		{
			if (edmProperty != null && !edmProperty.Type.IsStream())
			{
				throw new ODataException(Strings.ValidationUtils_MismatchPropertyKindForStreamProperty(streamProperty.Name));
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataAssociationLink" /> to ensure it's not null.
		/// </summary>
		/// <param name="associationLink">The association link to ensure it's not null.</param>
		// Token: 0x060013BB RID: 5051 RVA: 0x0004A5A4 File Offset: 0x000487A4
		internal static void ValidateAssociationLinkNotNull(ODataAssociationLink associationLink)
		{
			if (associationLink == null)
			{
				throw new ODataException(Strings.ValidationUtils_EnumerableContainsANullItem("ODataEntry.AssociationLinks"));
			}
		}

		/// <summary>
		/// Validates the name for an association link.
		/// </summary>
		/// <param name="associationLinkName">The name of the association link to validate.</param>
		// Token: 0x060013BC RID: 5052 RVA: 0x0004A5B9 File Offset: 0x000487B9
		internal static void ValidateAssociationLinkName(string associationLinkName)
		{
			if (string.IsNullOrEmpty(associationLinkName))
			{
				throw new ODataException(Strings.ValidationUtils_AssociationLinkMustSpecifyName);
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataAssociationLink" /> to ensure all required information is specified and valid.
		/// </summary>
		/// <param name="associationLink">The association link to validate.</param>
		// Token: 0x060013BD RID: 5053 RVA: 0x0004A5CE File Offset: 0x000487CE
		internal static void ValidateAssociationLink(ODataAssociationLink associationLink)
		{
			ValidationUtils.ValidateAssociationLinkName(associationLink.Name);
			if (associationLink.Url == null)
			{
				throw new ODataException(Strings.ValidationUtils_AssociationLinkMustSpecifyUrl);
			}
		}

		/// <summary>
		/// Increases the given recursion depth, and then verifies that it doesn't exceed the recursion depth limit.
		/// </summary>
		/// <param name="recursionDepth">The current depth of the payload element hierarchy.</param>
		/// <param name="maxDepth">The maximum allowed recursion depth.</param>
		// Token: 0x060013BE RID: 5054 RVA: 0x0004A5F4 File Offset: 0x000487F4
		internal static void IncreaseAndValidateRecursionDepth(ref int recursionDepth, int maxDepth)
		{
			recursionDepth++;
			if (recursionDepth > maxDepth)
			{
				throw new ODataException(Strings.ValidationUtils_RecursionDepthLimitReached(maxDepth));
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataOperation" /> to ensure it's not null.
		/// </summary>
		/// <param name="operation">The operation to ensure it's not null.</param>
		/// <param name="isAction">Whether <paramref name="operation" /> is an <see cref="T:Microsoft.Data.OData.ODataAction" />.</param>
		// Token: 0x060013BF RID: 5055 RVA: 0x0004A614 File Offset: 0x00048814
		internal static void ValidateOperationNotNull(ODataOperation operation, bool isAction)
		{
			if (operation == null)
			{
				string text = (isAction ? "ODataEntry.Actions" : "ODataEntry.Functions");
				throw new ODataException(Strings.ValidationUtils_EnumerableContainsANullItem(text));
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataOperation" /> to ensure its metadata is specified and valid.
		/// </summary>
		/// <param name="operation">The operation to validate.</param>
		// Token: 0x060013C0 RID: 5056 RVA: 0x0004A640 File Offset: 0x00048840
		internal static void ValidateOperationMetadataNotNull(ODataOperation operation)
		{
			if (operation.Metadata == null)
			{
				throw new ODataException(Strings.ValidationUtils_ActionsAndFunctionsMustSpecifyMetadata(operation.GetType().Name));
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataOperation" /> to ensure its target is specified and valid.
		/// </summary>
		/// <param name="operation">The operation to validate.</param>
		// Token: 0x060013C1 RID: 5057 RVA: 0x0004A666 File Offset: 0x00048866
		internal static void ValidateOperationTargetNotNull(ODataOperation operation)
		{
			if (operation.Target == null)
			{
				throw new ODataException(Strings.ValidationUtils_ActionsAndFunctionsMustSpecifyTarget(operation.GetType().Name));
			}
		}

		/// <summary>
		/// Validates that the specified <paramref name="entry" /> is a valid entry as per the specified type.
		/// </summary>
		/// <param name="entry">The entry to validate.</param>
		/// <param name="entityType">Optional entity type to validate the entry against.</param>
		/// <param name="model">Model containing the entity type.</param>
		/// <param name="validateMediaResource">true if the validation of the default MediaResource should be done; false otherwise.</param>
		/// <remarks>If the <paramref name="entityType" /> is available only entry-level tests are performed, properties and such are not validated.</remarks>
		// Token: 0x060013C2 RID: 5058 RVA: 0x0004A68C File Offset: 0x0004888C
		internal static void ValidateEntryMetadataResource(ODataEntry entry, IEdmEntityType entityType, IEdmModel model, bool validateMediaResource)
		{
			if (entityType != null && validateMediaResource)
			{
				bool flag = model.HasDefaultStream(entityType);
				if (entry.MediaResource == null)
				{
					if (flag)
					{
						throw new ODataException(Strings.ValidationUtils_EntryWithoutMediaResourceAndMLEType(entityType.ODataFullName()));
					}
				}
				else if (!flag)
				{
					throw new ODataException(Strings.ValidationUtils_EntryWithMediaResourceAndNonMLEType(entityType.ODataFullName()));
				}
			}
		}

		/// <summary>
		/// Validates that a given primitive value is of the expected (primitive) type.
		/// </summary>
		/// <param name="value">The value to check.</param>
		/// <param name="expectedTypeReference">The expected type for the value.</param>
		// Token: 0x060013C3 RID: 5059 RVA: 0x0004A6D8 File Offset: 0x000488D8
		internal static void ValidateIsExpectedPrimitiveType(object value, IEdmTypeReference expectedTypeReference)
		{
			Type type = value.GetType();
			IEdmPrimitiveTypeReference primitiveTypeReference = EdmLibraryExtensions.GetPrimitiveTypeReference(type);
			ValidationUtils.ValidateIsExpectedPrimitiveType(value, primitiveTypeReference, expectedTypeReference);
		}

		/// <summary>
		/// Validates that a given primitive value is of the expected (primitive) type.
		/// </summary>
		/// <param name="value">The value to check.</param>
		/// <param name="valuePrimitiveTypeReference">The primitive type reference for the value - some callers have this already, so we save the lookup here.</param>
		/// <param name="expectedTypeReference">The expected type for the value.</param>
		/// <remarks>
		/// Some callers have the primitive type reference already resolved (from the value type)
		/// so this method is an optimized version to not lookup the primitive type reference again.
		/// </remarks>
		// Token: 0x060013C4 RID: 5060 RVA: 0x0004A6FB File Offset: 0x000488FB
		internal static void ValidateIsExpectedPrimitiveType(object value, IEdmPrimitiveTypeReference valuePrimitiveTypeReference, IEdmTypeReference expectedTypeReference)
		{
			if (valuePrimitiveTypeReference == null)
			{
				throw new ODataException(Strings.ValidationUtils_UnsupportedPrimitiveType(value.GetType().FullName));
			}
			if (!expectedTypeReference.IsODataPrimitiveTypeKind())
			{
				throw new ODataException(Strings.ValidationUtils_NonPrimitiveTypeForPrimitiveValue(expectedTypeReference.ODataFullName()));
			}
			ValidationUtils.ValidateMetadataPrimitiveType(expectedTypeReference, valuePrimitiveTypeReference);
		}

		/// <summary>
		/// Validates that the expected primitive type matches the actual primitive type.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type.</param>
		/// <param name="typeReferenceFromValue">The actual type.</param>
		// Token: 0x060013C5 RID: 5061 RVA: 0x0004A738 File Offset: 0x00048938
		internal static void ValidateMetadataPrimitiveType(IEdmTypeReference expectedTypeReference, IEdmTypeReference typeReferenceFromValue)
		{
			IEdmPrimitiveType edmPrimitiveType = (IEdmPrimitiveType)expectedTypeReference.Definition;
			IEdmPrimitiveType edmPrimitiveType2 = (IEdmPrimitiveType)typeReferenceFromValue.Definition;
			bool flag = expectedTypeReference.IsNullable == typeReferenceFromValue.IsNullable || (expectedTypeReference.IsNullable && !typeReferenceFromValue.IsNullable) || !typeReferenceFromValue.IsODataValueType();
			bool flag2 = edmPrimitiveType.IsAssignableFrom(edmPrimitiveType2);
			if (!flag || !flag2)
			{
				throw new ODataException(Strings.ValidationUtils_IncompatiblePrimitiveItemType(typeReferenceFromValue.ODataFullName(), typeReferenceFromValue.IsNullable, expectedTypeReference.ODataFullName(), expectedTypeReference.IsNullable));
			}
		}

		/// <summary>
		/// Validates a resource collection.
		/// </summary>
		/// <param name="collectionInfo">The resource collection to validate.</param>
		// Token: 0x060013C6 RID: 5062 RVA: 0x0004A7C3 File Offset: 0x000489C3
		internal static void ValidateResourceCollectionInfo(ODataResourceCollectionInfo collectionInfo)
		{
			if (collectionInfo == null)
			{
				throw new ODataException(Strings.ValidationUtils_WorkspaceCollectionsMustNotContainNullItem);
			}
			if (collectionInfo.Url == null)
			{
				throw new ODataException(Strings.ValidationUtils_ResourceCollectionMustSpecifyUrl);
			}
		}

		/// <summary>
		/// Validates a resource collection Url.
		/// </summary>
		/// <param name="collectionInfoUrl">The resource collection url to validate.</param>
		// Token: 0x060013C7 RID: 5063 RVA: 0x0004A7EC File Offset: 0x000489EC
		internal static void ValidateResourceCollectionInfoUrl(string collectionInfoUrl)
		{
			if (collectionInfoUrl == null)
			{
				throw new ODataException(Strings.ValidationUtils_ResourceCollectionUrlMustNotBeNull);
			}
		}

		/// <summary>
		/// Validates that the observed type kind is the expected type kind.
		/// </summary>
		/// <param name="actualTypeKind">The actual type kind to compare.</param>
		/// <param name="expectedTypeKind">The expected type kind to compare against.</param>
		/// <param name="typeName">The name of the type to use in the error.</param>
		// Token: 0x060013C8 RID: 5064 RVA: 0x0004A7FC File Offset: 0x000489FC
		internal static void ValidateTypeKind(EdmTypeKind actualTypeKind, EdmTypeKind expectedTypeKind, string typeName)
		{
			if (actualTypeKind == expectedTypeKind)
			{
				return;
			}
			if (typeName == null)
			{
				throw new ODataException(Strings.ValidationUtils_IncorrectTypeKindNoTypeName(actualTypeKind.ToString(), expectedTypeKind.ToString()));
			}
			throw new ODataException(Strings.ValidationUtils_IncorrectTypeKind(typeName, expectedTypeKind.ToString(), actualTypeKind.ToString()));
		}

		/// <summary>
		/// Validates that a boundary delimiter is valid (non-null, less than 70 chars, only valid chars, etc.)
		/// </summary>
		/// <param name="boundary">The boundary delimiter to test.</param>
		// Token: 0x060013C9 RID: 5065 RVA: 0x0004A853 File Offset: 0x00048A53
		internal static void ValidateBoundaryString(string boundary)
		{
			if (boundary == null || boundary.Length == 0 || boundary.Length > 70)
			{
				throw new ODataException(Strings.ValidationUtils_InvalidBatchBoundaryDelimiterLength(boundary, 70));
			}
		}

		/// <summary>
		/// Null validation of complex properties will be skipped if edm version is less than v3 and data service version exists.
		/// In such cases, the provider decides what should be done if a null value is stored on a non-nullable complex property.
		/// </summary>
		/// <param name="model">The model containing the complex property.</param>
		/// <returns>True if complex property should be validated for null values.</returns>
		// Token: 0x060013CA RID: 5066 RVA: 0x0004A880 File Offset: 0x00048A80
		internal static bool ShouldValidateComplexPropertyNullValue(IEdmModel model)
		{
			Version edmVersion = model.GetEdmVersion();
			Version dataServiceVersion = model.GetDataServiceVersion();
			return !(edmVersion != null) || !(dataServiceVersion != null) || !(edmVersion < ODataVersion.V3.ToDataServiceVersion());
		}

		/// <summary>
		/// Validates that a property name is valid in OData.
		/// </summary>
		/// <param name="propertyName">The property name to validate.</param>
		/// <returns>true if the property name is valid, otherwise false.</returns>
		// Token: 0x060013CB RID: 5067 RVA: 0x0004A8BE File Offset: 0x00048ABE
		internal static bool IsValidPropertyName(string propertyName)
		{
			return propertyName.IndexOfAny(ValidationUtils.InvalidCharactersInPropertyNames) < 0;
		}

		/// <summary>
		/// Validates a property name to check whether it contains reserved characters.
		/// </summary>
		/// <param name="propertyName">The property name to check.</param>
		// Token: 0x060013CC RID: 5068 RVA: 0x0004A900 File Offset: 0x00048B00
		internal static void ValidatePropertyName(string propertyName)
		{
			if (!ValidationUtils.IsValidPropertyName(propertyName))
			{
				string text = string.Join(", ", ValidationUtils.InvalidCharactersInPropertyNames.Select<char, string>((char c) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[] { c })).ToArray<string>());
				throw new ODataException(Strings.ValidationUtils_PropertiesMustNotContainReservedChars(propertyName, text));
			}
		}

		/// <summary>
		/// Validates that the total number of entity property mapping attributes on the base entity type and the current
		/// entity type does not exceed the specified security limit.
		/// </summary>
		/// <param name="baseCache">The EPM cache of the base entity type or null if no base entity type exists.</param>
		/// <param name="mappings">The EPM collection of the current entity type.</param>
		/// <param name="maxMappingCount">The maximum number of mappings allowed for an entity type (on the type itself and all its base types).</param>
		/// <returns>The total number of entity property mappings for the current entity type.</returns>
		// Token: 0x060013CD RID: 5069 RVA: 0x0004A95C File Offset: 0x00048B5C
		internal static int ValidateTotalEntityPropertyMappingCount(ODataEntityPropertyMappingCache baseCache, ODataEntityPropertyMappingCollection mappings, int maxMappingCount)
		{
			int num = ((baseCache == null) ? 0 : baseCache.TotalMappingCount);
			int num2 = ((mappings == null) ? 0 : mappings.Count);
			int num3 = num + num2;
			if (num3 > maxMappingCount)
			{
				throw new ODataException(Strings.ValidationUtils_MaxNumberOfEntityPropertyMappingsExceeded(num3, maxMappingCount));
			}
			return num3;
		}

		/// <summary>Maximum batch boundary length supported (not includeding leading CRLF or '-').</summary>
		// Token: 0x04000707 RID: 1799
		private const int MaxBoundaryLength = 70;

		/// <summary>The set of characters that are invalid in property names.</summary>
		/// <remarks>Keep this array in sync with MetadataProviderUtils.InvalidCharactersInPropertyNames in Astoria.</remarks>
		// Token: 0x04000708 RID: 1800
		internal static readonly char[] InvalidCharactersInPropertyNames = new char[] { ':', '.', '@' };
	}
}
