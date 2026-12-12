using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class to validate and resolve the type name to be serialized.
	/// </summary>
	// Token: 0x020000E4 RID: 228
	internal class TypeNameOracle
	{
		/// <summary>
		/// Validates a type name to ensure that it's not an empty string and resolves it against the provided <paramref name="model" />.
		/// </summary>
		/// <param name="model">The model to use.</param>
		/// <param name="typeName">The type name to validate.</param>
		/// <param name="expectedTypeKind">The expected type kind for the given type name.</param>
		/// <returns>The type with the given name and kind if a user model was available, otherwise null.</returns>
		// Token: 0x0600058D RID: 1421 RVA: 0x000139E4 File Offset: 0x00011BE4
		internal static IEdmType ResolveAndValidateTypeName(IEdmModel model, string typeName, EdmTypeKind expectedTypeKind)
		{
			if (typeName == null)
			{
				if (model.IsUserModel())
				{
					throw new ODataException(Strings.WriterValidationUtils_MissingTypeNameWithMetadata);
				}
				return null;
			}
			else
			{
				if (typeName.Length == 0)
				{
					throw new ODataException(Strings.ValidationUtils_TypeNameMustNotBeEmpty);
				}
				if (!model.IsUserModel())
				{
					return null;
				}
				IEdmType edmType = MetadataUtils.ResolveTypeNameForWrite(model, typeName);
				if (edmType == null)
				{
					throw new ODataException(Strings.ValidationUtils_UnrecognizedTypeName(typeName));
				}
				ValidationUtils.ValidateTypeKind(edmType.TypeKind, expectedTypeKind, edmType.ODataFullName());
				return edmType;
			}
		}

		/// <summary>
		/// Resolves and validates the Edm type for the given <paramref name="value" />.
		/// </summary>
		/// <param name="model">The model to use.</param>
		/// <param name="typeReferenceFromMetadata">The type inferred from the model or null if the model is not a user model.</param>
		/// <param name="value">The value in question to resolve the type for.</param>
		/// <param name="isOpenProperty">true if the type name belongs to an open property, false otherwise.</param>
		/// <returns>A type for the <paramref name="value" /> or null if no metadata is available.</returns>
		// Token: 0x0600058E RID: 1422 RVA: 0x00013A50 File Offset: 0x00011C50
		internal static IEdmTypeReference ResolveAndValidateTypeNameForValue(IEdmModel model, IEdmTypeReference typeReferenceFromMetadata, ODataValue value, bool isOpenProperty)
		{
			ODataPrimitiveValue odataPrimitiveValue = value as ODataPrimitiveValue;
			if (odataPrimitiveValue != null)
			{
				return EdmLibraryExtensions.GetPrimitiveTypeReference(odataPrimitiveValue.Value.GetType());
			}
			ODataComplexValue odataComplexValue = value as ODataComplexValue;
			if (odataComplexValue != null)
			{
				return TypeNameOracle.ResolveAndValidateTypeFromNameAndMetadata(model, typeReferenceFromMetadata, odataComplexValue.TypeName, EdmTypeKind.Complex, isOpenProperty);
			}
			ODataCollectionValue odataCollectionValue = (ODataCollectionValue)value;
			return TypeNameOracle.ResolveAndValidateTypeFromNameAndMetadata(model, typeReferenceFromMetadata, odataCollectionValue.TypeName, EdmTypeKind.Collection, isOpenProperty);
		}

		/// <summary>
		/// Gets the type name from the given <paramref name="value" />.
		/// </summary>
		/// <param name="value">The value to get the type name from. This can be an ODataPrimitiveValue, an ODataComplexValue, an ODataCollectionValue or a Clr primitive object.</param>
		/// <returns>The type name for the given <paramref name="value" />.</returns>
		// Token: 0x0600058F RID: 1423 RVA: 0x00013AA8 File Offset: 0x00011CA8
		protected static string GetTypeNameFromValue(object value)
		{
			ODataPrimitiveValue odataPrimitiveValue = value as ODataPrimitiveValue;
			if (odataPrimitiveValue != null)
			{
				return EdmLibraryExtensions.GetPrimitiveTypeReference(odataPrimitiveValue.Value.GetType()).ODataFullName();
			}
			ODataComplexValue odataComplexValue = value as ODataComplexValue;
			if (odataComplexValue != null)
			{
				return odataComplexValue.TypeName;
			}
			ODataCollectionValue odataCollectionValue = value as ODataCollectionValue;
			if (odataCollectionValue != null)
			{
				return odataCollectionValue.TypeName;
			}
			IEdmPrimitiveTypeReference primitiveTypeReference = EdmLibraryExtensions.GetPrimitiveTypeReference(value.GetType());
			if (primitiveTypeReference == null)
			{
				throw new ODataException(Strings.ValidationUtils_UnsupportedPrimitiveType(value.GetType().FullName));
			}
			return primitiveTypeReference.ODataFullName();
		}

		/// <summary>
		/// Resolve a type name against the provided <paramref name="model" />. If not payload type name is specified,
		/// derive the type from the model type (if available).
		/// </summary>
		/// <param name="model">The model to use.</param>
		/// <param name="typeReferenceFromMetadata">The type inferred from the model or null if the model is not a user model.</param>
		/// <param name="typeName">The type name to be resolved.</param>
		/// <param name="typeKindFromValue">The expected type kind of the resolved type.</param>
		/// <param name="isOpenPropertyType">True if the type name belongs to an open property.</param>
		/// <returns>A type for the <paramref name="typeName" /> or null if no type name is specified and no metadata is available.</returns>
		// Token: 0x06000590 RID: 1424 RVA: 0x00013B24 File Offset: 0x00011D24
		private static IEdmTypeReference ResolveAndValidateTypeFromNameAndMetadata(IEdmModel model, IEdmTypeReference typeReferenceFromMetadata, string typeName, EdmTypeKind typeKindFromValue, bool isOpenPropertyType)
		{
			if (typeName == null && model.IsUserModel() && isOpenPropertyType)
			{
				throw new ODataException(Strings.WriterValidationUtils_MissingTypeNameWithMetadata);
			}
			IEdmType edmType = ((typeName == null) ? null : TypeNameOracle.ResolveAndValidateTypeName(model, typeName, typeKindFromValue));
			if (typeReferenceFromMetadata != null)
			{
				ValidationUtils.ValidateTypeKind(typeKindFromValue, typeReferenceFromMetadata.TypeKind(), (edmType == null) ? null : edmType.ODataFullName());
			}
			IEdmTypeReference edmTypeReference = TypeNameOracle.ValidateMetadataType(typeReferenceFromMetadata, (edmType == null) ? null : edmType.ToTypeReference());
			if (typeKindFromValue == EdmTypeKind.Collection && edmTypeReference != null)
			{
				edmTypeReference = ValidationUtils.ValidateCollectionType(edmTypeReference);
			}
			return edmTypeReference;
		}

		/// <summary>
		/// Validates that the (optional) <paramref name="typeReferenceFromMetadata" /> is the same as the (optional) <paramref name="typeReferenceFromValue" />.
		/// </summary>
		/// <param name="typeReferenceFromMetadata">The (optional) type from the metadata definition (the expected type).</param>
		/// <param name="typeReferenceFromValue">The (optional) type from the value (the actual type).</param>
		/// <returns>The type as derived from the <paramref name="typeReferenceFromMetadata" /> and/or <paramref name="typeReferenceFromValue" />.</returns>
		// Token: 0x06000591 RID: 1425 RVA: 0x00013B98 File Offset: 0x00011D98
		private static IEdmTypeReference ValidateMetadataType(IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue)
		{
			if (typeReferenceFromMetadata == null)
			{
				return typeReferenceFromValue;
			}
			if (typeReferenceFromValue == null)
			{
				return typeReferenceFromMetadata;
			}
			if (typeReferenceFromValue.IsODataPrimitiveTypeKind())
			{
				ValidationUtils.ValidateMetadataPrimitiveType(typeReferenceFromMetadata, typeReferenceFromValue);
			}
			else if (typeReferenceFromMetadata.IsEntity())
			{
				ValidationUtils.ValidateEntityTypeIsAssignable((IEdmEntityTypeReference)typeReferenceFromMetadata, (IEdmEntityTypeReference)typeReferenceFromValue);
			}
			else if (typeReferenceFromMetadata.ODataFullName() != typeReferenceFromValue.ODataFullName())
			{
				throw new ODataException(Strings.ValidationUtils_IncompatibleType(typeReferenceFromValue.ODataFullName(), typeReferenceFromMetadata.ODataFullName()));
			}
			return typeReferenceFromValue;
		}
	}
}
