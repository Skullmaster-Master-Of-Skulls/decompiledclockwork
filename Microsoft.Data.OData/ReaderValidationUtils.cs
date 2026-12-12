using System;
using System.Text;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.JsonLight;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods for validating OData content when reading.
	/// </summary>
	// Token: 0x02000244 RID: 580
	internal static class ReaderValidationUtils
	{
		/// <summary>
		/// Validates that message reader settings are correct.
		/// </summary>
		/// <param name="messageReaderSettings">The message reader settings to validate.</param>
		/// <param name="readingResponse">true if the settings were specified when reading a response, false when reading a request.</param>
		// Token: 0x06001287 RID: 4743 RVA: 0x00045BA8 File Offset: 0x00043DA8
		internal static void ValidateMessageReaderSettings(ODataMessageReaderSettings messageReaderSettings, bool readingResponse)
		{
			if (messageReaderSettings.BaseUri != null && !messageReaderSettings.BaseUri.IsAbsoluteUri)
			{
				throw new ODataException(Strings.ReaderValidationUtils_MessageReaderSettingsBaseUriMustBeNullOrAbsolute(UriUtilsCommon.UriToString(messageReaderSettings.BaseUri)));
			}
			if (!readingResponse && messageReaderSettings.UndeclaredPropertyBehaviorKinds != ODataUndeclaredPropertyBehaviorKinds.None)
			{
				throw new ODataException(Strings.ReaderValidationUtils_UndeclaredPropertyBehaviorKindSpecifiedOnRequest);
			}
			if (!string.IsNullOrEmpty(messageReaderSettings.ReaderBehavior.ODataTypeScheme) && !string.Equals(messageReaderSettings.ReaderBehavior.ODataTypeScheme, "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme"))
			{
				ODataVersionChecker.CheckCustomTypeScheme(messageReaderSettings.MaxProtocolVersion);
			}
			if (!string.IsNullOrEmpty(messageReaderSettings.ReaderBehavior.ODataNamespace) && !string.Equals(messageReaderSettings.ReaderBehavior.ODataNamespace, "http://schemas.microsoft.com/ado/2007/08/dataservices"))
			{
				ODataVersionChecker.CheckCustomDataNamespace(messageReaderSettings.MaxProtocolVersion);
			}
		}

		/// <summary>
		/// Validates an entity reference link.
		/// </summary>
		/// <param name="link">The entity reference link to check.</param>
		// Token: 0x06001288 RID: 4744 RVA: 0x00045C64 File Offset: 0x00043E64
		internal static void ValidateEntityReferenceLink(ODataEntityReferenceLink link)
		{
			if (link.Url == null)
			{
				throw new ODataException(Strings.ReaderValidationUtils_EntityReferenceLinkMissingUri);
			}
		}

		/// <summary>
		/// Validates a stream reference property.
		/// </summary>
		/// <param name="streamProperty">The stream property to check.</param>
		/// <param name="structuredType">The owning type of the stream property or null if no metadata is available.</param>
		/// <param name="streamEdmProperty">The stream property defined by the model.</param>
		/// <param name="messageReaderSettings">The message reader settings being used.</param>
		// Token: 0x06001289 RID: 4745 RVA: 0x00045C7F File Offset: 0x00043E7F
		internal static void ValidateStreamReferenceProperty(ODataProperty streamProperty, IEdmStructuredType structuredType, IEdmProperty streamEdmProperty, ODataMessageReaderSettings messageReaderSettings)
		{
			ValidationUtils.ValidateStreamReferenceProperty(streamProperty, streamEdmProperty);
			if (structuredType != null && structuredType.IsOpen && streamEdmProperty == null && !messageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty))
			{
				ValidationUtils.ValidateOpenPropertyValue(streamProperty.Name, streamProperty.Value, messageReaderSettings.UndeclaredPropertyBehaviorKinds);
			}
		}

		/// <summary>
		/// Validate a null value.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> used to read the payload.</param>
		/// <param name="expectedTypeReference">The expected type of the null value.</param>
		/// <param name="messageReaderSettings">The message reader settings.</param>
		/// <param name="validateNullValue">true to validate the the null value; false to only check whether the type is supported.</param>
		/// <param name="version">The version used to read the payload.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		// Token: 0x0600128A RID: 4746 RVA: 0x00045CB6 File Offset: 0x00043EB6
		internal static void ValidateNullValue(IEdmModel model, IEdmTypeReference expectedTypeReference, ODataMessageReaderSettings messageReaderSettings, bool validateNullValue, ODataVersion version, string propertyName)
		{
			if (expectedTypeReference != null)
			{
				ReaderValidationUtils.ValidateTypeSupported(expectedTypeReference, version);
				if (!messageReaderSettings.DisablePrimitiveTypeConversion || expectedTypeReference.TypeKind() != EdmTypeKind.Primitive)
				{
					ReaderValidationUtils.ValidateNullValueAllowed(expectedTypeReference, validateNullValue, model, propertyName);
				}
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataEntry" /> to ensure all required information is specified and valid.
		/// </summary>
		/// <param name="entry">The entry to validate.</param>
		// Token: 0x0600128B RID: 4747 RVA: 0x00045CDE File Offset: 0x00043EDE
		internal static void ValidateEntry(ODataEntry entry)
		{
		}

		/// <summary>
		/// Finds a defined property from the model if one is available.
		/// The structured type can be null if no metadata is available.
		/// </summary>
		/// <param name="propertyName">The name of the property to find.</param>
		/// <param name="owningStructuredType">The owning type of the property with name <paramref name="propertyName" /> 
		/// or null if no metadata is available.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> instance representing the property with name <paramref name="propertyName" /> 
		/// or null if no metadata is available.</returns>
		// Token: 0x0600128C RID: 4748 RVA: 0x00045CE0 File Offset: 0x00043EE0
		internal static IEdmProperty FindDefinedProperty(string propertyName, IEdmStructuredType owningStructuredType)
		{
			if (owningStructuredType == null)
			{
				return null;
			}
			return owningStructuredType.FindProperty(propertyName);
		}

		/// <summary>
		/// Validates that a property with the specified name exists on a given structured type.
		/// The structured type can be null if no metadata is available.
		/// </summary>
		/// <param name="propertyName">The name of the property to validate.</param>
		/// <param name="owningStructuredType">The owning type of the property with name <paramref name="propertyName" /> 
		/// or null if no metadata is available.</param>
		/// <param name="messageReaderSettings">The message reader settings being used.</param>
		/// <param name="ignoreProperty">true if the property should be completely ignored and not parsed/reported, in this case the return value is null.
		/// false if the property should be parsed and reported as usual.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> instance representing the property with name <paramref name="propertyName" /> 
		/// or null if no metadata is available.</returns>
		// Token: 0x0600128D RID: 4749 RVA: 0x00045CFC File Offset: 0x00043EFC
		internal static IEdmProperty ValidateValuePropertyDefined(string propertyName, IEdmStructuredType owningStructuredType, ODataMessageReaderSettings messageReaderSettings, out bool ignoreProperty)
		{
			ignoreProperty = false;
			if (owningStructuredType == null)
			{
				return null;
			}
			IEdmProperty edmProperty = ReaderValidationUtils.FindDefinedProperty(propertyName, owningStructuredType);
			if (edmProperty == null && !owningStructuredType.IsOpen)
			{
				if (messageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty))
				{
					ignoreProperty = true;
				}
				else if (!messageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
				{
					throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, owningStructuredType.ODataFullName()));
				}
			}
			return edmProperty;
		}

		/// <summary>
		/// Validates that the expected property name matches the property name read from the payload.
		/// </summary>
		/// <param name="expectedPropertyName">The expected property name.</param>
		/// <param name="payloadPropertyName">The property name read from the payload.</param>
		// Token: 0x0600128E RID: 4750 RVA: 0x00045D4E File Offset: 0x00043F4E
		internal static void ValidateExpectedPropertyName(string expectedPropertyName, string payloadPropertyName)
		{
			if (expectedPropertyName != null && string.CompareOrdinal(expectedPropertyName, payloadPropertyName) != 0)
			{
				throw new ODataException(Strings.ReaderValidationUtils_NonMatchingPropertyNames(payloadPropertyName, expectedPropertyName));
			}
		}

		/// <summary>
		/// Validates that a property with the specified name exists on a given structured type.
		/// The structured type can be null if no metadata is available.
		/// </summary>
		/// <param name="propertyName">The name of the property to validate.</param>
		/// <param name="owningStructuredType">The owning type of the property with name <paramref name="propertyName" /> 
		/// or null if no metadata is available.</param>
		/// <param name="messageReaderSettings">The message reader settings being used.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> instance representing the property with name <paramref name="propertyName" /> 
		/// or null if no metadata is available.</returns>
		// Token: 0x0600128F RID: 4751 RVA: 0x00045D6C File Offset: 0x00043F6C
		internal static IEdmProperty ValidateLinkPropertyDefined(string propertyName, IEdmStructuredType owningStructuredType, ODataMessageReaderSettings messageReaderSettings)
		{
			if (owningStructuredType == null)
			{
				return null;
			}
			IEdmProperty edmProperty = ReaderValidationUtils.FindDefinedProperty(propertyName, owningStructuredType);
			if (edmProperty == null && !owningStructuredType.IsOpen && !messageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty))
			{
				throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, owningStructuredType.ODataFullName()));
			}
			return edmProperty;
		}

		/// <summary>
		/// Validates that a navigation property with the specified name exists on a given entity type.
		/// The entity type can be null if no metadata is available.
		/// </summary>
		/// <param name="propertyName">The name of the property to validate.</param>
		/// <param name="owningEntityType">The owning entity type or null if no metadata is available.</param>
		/// <param name="messageReaderSettings">The message reader settings being used.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmNavigationProperty" /> instance representing the navigation property with name <paramref name="propertyName" />
		/// or null if no metadata is available.</returns>
		// Token: 0x06001290 RID: 4752 RVA: 0x00045DB0 File Offset: 0x00043FB0
		internal static IEdmNavigationProperty ValidateNavigationPropertyDefined(string propertyName, IEdmEntityType owningEntityType, ODataMessageReaderSettings messageReaderSettings)
		{
			if (owningEntityType == null)
			{
				return null;
			}
			IEdmProperty edmProperty = ReaderValidationUtils.ValidateLinkPropertyDefined(propertyName, owningEntityType, messageReaderSettings);
			if (edmProperty == null)
			{
				if (owningEntityType.IsOpen && !messageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.ReportUndeclaredLinkProperty))
				{
					throw new ODataException(Strings.ValidationUtils_OpenNavigationProperty(propertyName, owningEntityType.ODataFullName()));
				}
			}
			else if (edmProperty.PropertyKind != EdmPropertyKind.Navigation)
			{
				throw new ODataException(Strings.ValidationUtils_NavigationPropertyExpected(propertyName, owningEntityType.ODataFullName(), edmProperty.PropertyKind.ToString()));
			}
			return (IEdmNavigationProperty)edmProperty;
		}

		/// <summary>
		/// Creates an exception used when primitive type conversion fails.
		/// </summary>
		/// <param name="targetTypeReference">The target type reference to which the conversion failed.</param>
		/// <param name="innerException">Possible inner exception with more information about the failure.</param>
		/// <returns>The exception object to throw.</returns>
		// Token: 0x06001291 RID: 4753 RVA: 0x00045E22 File Offset: 0x00044022
		internal static ODataException GetPrimitiveTypeConversionException(IEdmPrimitiveTypeReference targetTypeReference, Exception innerException)
		{
			return new ODataException(Strings.ReaderValidationUtils_CannotConvertPrimitiveValue(targetTypeReference.ODataFullName()), innerException);
		}

		/// <summary>
		/// Resolved the payload type name to the type.
		/// </summary>
		/// <param name="model">The model to use for the resolution.</param>
		/// <param name="expectedTypeReference">The expected type reference, or null if no expected type is available.</param>
		/// <param name="payloadTypeName">The payload type name to resolve.</param>
		/// <param name="expectedTypeKind">The default payload type kind, this is used when the resolution is not possible,
		/// but the type name is not empty. (Should be either Complex or Entity).</param>
		/// <param name="readerBehavior">Reader behavior to use for compatibility.</param>
		/// <param name="version">The version of the payload being read.</param>
		/// <param name="payloadTypeKind">This is set to the detected payload type kind, or None if the type was not specified.</param>
		/// <returns>The resolved type. This may be null if either no user-specified model is specified, or the type name is not recognized by the model.</returns>
		/// <remarks>The method detects the payload kind even if the model does not recognize the type. It figures out primitive and collection types always,
		/// and uses the <paramref name="expectedTypeKind" /> for the rest.</remarks>
		// Token: 0x06001292 RID: 4754 RVA: 0x00045E38 File Offset: 0x00044038
		internal static IEdmType ResolvePayloadTypeName(IEdmModel model, IEdmTypeReference expectedTypeReference, string payloadTypeName, EdmTypeKind expectedTypeKind, ODataReaderBehavior readerBehavior, ODataVersion version, out EdmTypeKind payloadTypeKind)
		{
			if (payloadTypeName == null)
			{
				payloadTypeKind = EdmTypeKind.None;
				return null;
			}
			if (payloadTypeName.Length == 0)
			{
				payloadTypeKind = expectedTypeKind;
				return null;
			}
			IEdmType edmType = MetadataUtils.ResolveTypeNameForRead(model, (expectedTypeReference == null) ? null : expectedTypeReference.Definition, payloadTypeName, readerBehavior, version, out payloadTypeKind);
			if (payloadTypeKind == EdmTypeKind.None)
			{
				payloadTypeKind = expectedTypeKind;
			}
			return edmType;
		}

		/// <summary>
		/// Resolves and validates the payload type against the expected type and returns the target type.
		/// </summary>
		/// <param name="expectedTypeKind">The expected type kind for the value.</param>
		/// <param name="defaultPrimitivePayloadType">The default payload type if none is specified in the payload;
		/// for ATOM this is Edm.String, for JSON it is null since there is no payload type name for primitive types in the payload.</param>
		/// <param name="expectedTypeReference">The expected type reference, or null if no expected type is available.</param>
		/// <param name="payloadTypeName">The payload type name, or null if no payload type was specified.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="messageReaderSettings">The message reader settings to use.</param>
		/// <param name="version">The version of the payload being read.</param>
		/// <param name="typeKindPeekedFromPayloadFunc">A func to compute the type kind from the payload shape if it could not be determined from the expected type or the payload type.</param>
		/// <param name="targetTypeKind">The target type kind to be used to read the payload.</param>
		/// <param name="serializationTypeNameAnnotation">Potentially non-null instance of an annotation to put on the value reported from the reader.</param>
		/// <returns>
		/// The target type reference to use for parsing the value.
		/// If there is no user specified model, this will return null.
		/// If there is a user specified model, this method never returns null.
		/// </returns>
		/// <remarks>
		/// This method cannot be used for primitive type resolution. Primitive type resolution is format dependent and format specific methods should be used instead.
		/// </remarks>
		// Token: 0x06001293 RID: 4755 RVA: 0x00045E80 File Offset: 0x00044080
		internal static IEdmTypeReference ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind expectedTypeKind, IEdmType defaultPrimitivePayloadType, IEdmTypeReference expectedTypeReference, string payloadTypeName, IEdmModel model, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, Func<EdmTypeKind> typeKindPeekedFromPayloadFunc, out EdmTypeKind targetTypeKind, out SerializationTypeNameAnnotation serializationTypeNameAnnotation)
		{
			serializationTypeNameAnnotation = null;
			EdmTypeKind edmTypeKind;
			IEdmType edmType = ReaderValidationUtils.ResolvePayloadTypeName(model, expectedTypeReference, payloadTypeName, EdmTypeKind.Complex, messageReaderSettings.ReaderBehavior, version, out edmTypeKind);
			targetTypeKind = ReaderValidationUtils.ComputeTargetTypeKind(expectedTypeReference, expectedTypeKind == EdmTypeKind.Entity, payloadTypeName, edmTypeKind, messageReaderSettings, typeKindPeekedFromPayloadFunc);
			IEdmTypeReference edmTypeReference;
			if (targetTypeKind == EdmTypeKind.Primitive)
			{
				edmTypeReference = ReaderValidationUtils.ResolveAndValidatePrimitiveTargetType(expectedTypeReference, edmTypeKind, edmType, payloadTypeName, defaultPrimitivePayloadType, model, messageReaderSettings, version);
			}
			else
			{
				edmTypeReference = ReaderValidationUtils.ResolveAndValidateNonPrimitiveTargetType(targetTypeKind, expectedTypeReference, edmTypeKind, edmType, payloadTypeName, model, messageReaderSettings, version);
				if (edmTypeReference != null)
				{
					serializationTypeNameAnnotation = ReaderValidationUtils.CreateSerializationTypeNameAnnotation(payloadTypeName, edmTypeReference);
				}
			}
			if (expectedTypeKind != EdmTypeKind.None && edmTypeReference != null)
			{
				ValidationUtils.ValidateTypeKind(targetTypeKind, expectedTypeKind, payloadTypeName);
			}
			return edmTypeReference;
		}

		/// <summary>
		/// Resolves the primitive payload type versus the expected type and validates that such combination is allowed.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference, if any.</param>
		/// <param name="payloadTypeKind">The kind of the payload type, or None if the detection was not possible.</param>
		/// <param name="payloadType">The resolved payload type, or null if no payload type was specified.</param>
		/// <param name="payloadTypeName">The name of the payload type, or null if no payload type was specified.</param>
		/// <param name="defaultPayloadType">The default payload type if none is specified in the payload;
		/// for ATOM this is Edm.String, for JSON it is null since there is no payload type name for primitive types in the payload.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="messageReaderSettings">The message reader settings to use.</param>
		/// <param name="version">The version of the payload being read.</param>
		/// <returns>The target type reference to use for parsing the value. This method never returns null.</returns>
		// Token: 0x06001294 RID: 4756 RVA: 0x00045F04 File Offset: 0x00044104
		internal static IEdmTypeReference ResolveAndValidatePrimitiveTargetType(IEdmTypeReference expectedTypeReference, EdmTypeKind payloadTypeKind, IEdmType payloadType, string payloadTypeName, IEdmType defaultPayloadType, IEdmModel model, ODataMessageReaderSettings messageReaderSettings, ODataVersion version)
		{
			bool flag = messageReaderSettings.ReaderBehavior.TypeResolver != null && payloadType != null;
			if (expectedTypeReference != null && !flag)
			{
				ReaderValidationUtils.ValidateTypeSupported(expectedTypeReference, version);
			}
			if (payloadTypeKind != EdmTypeKind.None && (messageReaderSettings.DisablePrimitiveTypeConversion || !messageReaderSettings.DisableStrictMetadataValidation))
			{
				ValidationUtils.ValidateTypeKind(payloadTypeKind, EdmTypeKind.Primitive, payloadTypeName);
			}
			if (!model.IsUserModel())
			{
				return MetadataUtils.GetNullablePayloadTypeReference(payloadType ?? defaultPayloadType);
			}
			if (expectedTypeReference == null || flag || messageReaderSettings.DisablePrimitiveTypeConversion)
			{
				return MetadataUtils.GetNullablePayloadTypeReference(payloadType ?? defaultPayloadType);
			}
			if (messageReaderSettings.DisableStrictMetadataValidation)
			{
				return expectedTypeReference;
			}
			if (payloadType != null && !MetadataUtilsCommon.CanConvertPrimitiveTypeTo((IEdmPrimitiveType)payloadType, (IEdmPrimitiveType)expectedTypeReference.Definition))
			{
				throw new ODataException(Strings.ValidationUtils_IncompatibleType(payloadTypeName, expectedTypeReference.ODataFullName()));
			}
			return expectedTypeReference;
		}

		/// <summary>
		/// Resolves the payload type versus the expected type and validates that such combination is allowed.
		/// </summary>
		/// <param name="expectedTypeKind">The expected type kind for the value.</param>
		/// <param name="expectedTypeReference">The expected type reference, or null if no expected type is available.</param>
		/// <param name="payloadTypeKind">The payload type kind, this may be the one from the type itself, or one detected without resolving the type.</param>
		/// <param name="payloadType">The payload type, or null if the payload type was not specified, or it didn't resolve against the model.</param>
		/// <param name="payloadTypeName">The payload type name, or null if no payload type was specified.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="messageReaderSettings">The message reader settings to use.</param>
		/// <param name="version">The version of the payload being read.</param>
		/// <returns>
		/// The target type reference to use for parsing the value.
		/// If there is no user specified model, this will return null.
		/// If there is a user specified model, this method never returns null.
		/// </returns>
		/// <remarks>
		/// This method cannot be used for primitive type resolution. Primitive type resolution is format dependent and format specific methods should be used instead.
		/// </remarks>
		// Token: 0x06001295 RID: 4757 RVA: 0x00045FC0 File Offset: 0x000441C0
		internal static IEdmTypeReference ResolveAndValidateNonPrimitiveTargetType(EdmTypeKind expectedTypeKind, IEdmTypeReference expectedTypeReference, EdmTypeKind payloadTypeKind, IEdmType payloadType, string payloadTypeName, IEdmModel model, ODataMessageReaderSettings messageReaderSettings, ODataVersion version)
		{
			bool flag = messageReaderSettings.ReaderBehavior.TypeResolver != null && payloadType != null;
			if (!flag)
			{
				ReaderValidationUtils.ValidateTypeSupported(expectedTypeReference, version);
				if (model.IsUserModel() && (expectedTypeReference == null || !messageReaderSettings.DisableStrictMetadataValidation))
				{
					ReaderValidationUtils.VerifyPayloadTypeDefined(payloadTypeName, payloadType);
				}
			}
			else
			{
				ReaderValidationUtils.ValidateTypeSupported((payloadType == null) ? null : payloadType.ToTypeReference(true), version);
			}
			if (payloadTypeKind != EdmTypeKind.None && (!messageReaderSettings.DisableStrictMetadataValidation || expectedTypeReference == null))
			{
				ValidationUtils.ValidateTypeKind(payloadTypeKind, expectedTypeKind, payloadTypeName);
			}
			if (!model.IsUserModel())
			{
				return null;
			}
			if (expectedTypeReference == null || flag)
			{
				return ReaderValidationUtils.ResolveAndValidateTargetTypeWithNoExpectedType(expectedTypeKind, payloadType, messageReaderSettings.UndeclaredPropertyBehaviorKinds);
			}
			if (messageReaderSettings.DisableStrictMetadataValidation)
			{
				return ReaderValidationUtils.ResolveAndValidateTargetTypeStrictValidationDisabled(expectedTypeKind, expectedTypeReference, payloadType);
			}
			return ReaderValidationUtils.ResolveAndValidateTargetTypeStrictValidationEnabled(expectedTypeKind, expectedTypeReference, payloadType);
		}

		/// <summary>
		/// Validates that the specified encoding is supported in batch/changeset envelopes (headers, boundaries, preamble, etc.).
		/// </summary>
		/// <param name="encoding">The <see cref="T:System.Text.Encoding" /> to check.</param>
		// Token: 0x06001296 RID: 4758 RVA: 0x00046076 File Offset: 0x00044276
		internal static void ValidateEncodingSupportedInBatch(Encoding encoding)
		{
			if (!encoding.IsSingleByte && Encoding.UTF8.CodePage != encoding.CodePage)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_MultiByteEncodingsNotSupported(encoding.WebName));
			}
		}

		/// <summary>
		/// Validates whether the specified type reference is supported in the current version.
		/// </summary>
		/// <param name="typeReference">The type reference to check.</param>
		/// <param name="version">The version currently used.</param>
		// Token: 0x06001297 RID: 4759 RVA: 0x000460A3 File Offset: 0x000442A3
		internal static void ValidateTypeSupported(IEdmTypeReference typeReference, ODataVersion version)
		{
			if (typeReference != null)
			{
				if (typeReference.IsNonEntityCollectionType())
				{
					ODataVersionChecker.CheckCollectionValue(version);
					return;
				}
				if (typeReference.IsSpatial())
				{
					ODataVersionChecker.CheckSpatialValue(version);
				}
			}
		}

		/// <summary>
		/// Validates that the parsed metadata URI from the payload is consistent with the expected
		/// entity set and entity type when reading a feed or entry payload. This method updates 
		/// the <paramref name="scope" /> if the metadata URI specifies more derived information.
		/// </summary>
		/// <param name="metadataUriParseResult">The parse result of the metadata URI from the payload.</param>
		/// <param name="scope">The top-level scope representing the reader state.</param>
		// Token: 0x06001298 RID: 4760 RVA: 0x000460C8 File Offset: 0x000442C8
		internal static void ValidateFeedOrEntryMetadataUri(ODataJsonLightMetadataUriParseResult metadataUriParseResult, ODataReaderCore.Scope scope)
		{
			if (scope.EntitySet == null)
			{
				scope.EntitySet = metadataUriParseResult.EntitySet;
			}
			else if (string.CompareOrdinal(scope.EntitySet.FullName(), metadataUriParseResult.EntitySet.FullName()) != 0)
			{
				throw new ODataException(Strings.ReaderValidationUtils_MetadataUriValidationInvalidExpectedEntitySet(UriUtilsCommon.UriToString(metadataUriParseResult.MetadataUri), metadataUriParseResult.EntitySet.FullName(), scope.EntitySet.FullName()));
			}
			IEdmEntityType edmEntityType = (IEdmEntityType)metadataUriParseResult.EdmType;
			if (scope.EntityType == null)
			{
				scope.EntityType = edmEntityType;
				return;
			}
			if (scope.EntityType.IsAssignableFrom(edmEntityType))
			{
				scope.EntityType = edmEntityType;
				return;
			}
			if (!edmEntityType.IsAssignableFrom(scope.EntityType))
			{
				throw new ODataException(Strings.ReaderValidationUtils_MetadataUriValidationInvalidExpectedEntityType(UriUtilsCommon.UriToString(metadataUriParseResult.MetadataUri), metadataUriParseResult.EdmType.ODataFullName(), scope.EntityType.FullName()));
			}
		}

		/// <summary>
		/// Validates that the parsed metadata URI from the payload is consistent with the expected
		/// navigation property.
		/// </summary>
		/// <param name="metadataUriParseResult">The parse result of the metadata URI from the payload.</param>
		/// <param name="navigationProperty">The expected navigation property.</param>
		/// <remarks>This method is used to validate metadata URIs for both singleton entity reference links
		/// and collections of entity reference links.</remarks>
		// Token: 0x06001299 RID: 4761 RVA: 0x000461A0 File Offset: 0x000443A0
		internal static void ValidateEntityReferenceLinkMetadataUri(ODataJsonLightMetadataUriParseResult metadataUriParseResult, IEdmNavigationProperty navigationProperty)
		{
			if (navigationProperty == null)
			{
				return;
			}
			IEdmNavigationProperty navigationProperty2 = metadataUriParseResult.NavigationProperty;
			if (string.CompareOrdinal(navigationProperty.Name, navigationProperty2.Name) != 0)
			{
				throw new ODataException(Strings.ReaderValidationUtils_MetadataUriValidationNonMatchingPropertyNames(UriUtilsCommon.UriToString(metadataUriParseResult.MetadataUri), navigationProperty2.Name, navigationProperty2.DeclaringEntityType().FullName(), navigationProperty.Name));
			}
			if (!navigationProperty.DeclaringType.IsEquivalentTo(navigationProperty2.DeclaringType))
			{
				throw new ODataException(Strings.ReaderValidationUtils_MetadataUriValidationNonMatchingDeclaringTypes(UriUtilsCommon.UriToString(metadataUriParseResult.MetadataUri), navigationProperty2.Name, navigationProperty2.DeclaringEntityType().FullName(), navigationProperty.DeclaringEntityType().FullName()));
			}
		}

		/// <summary>
		/// Validates that the parsed metadata URI from the payload is consistent with the expected
		/// collection item type when reading collection payloads.
		/// </summary>
		/// <param name="metadataUriParseResult">The parse result of the metadata URI from the payload.</param>
		/// <param name="expectedItemTypeReference">The expected item type of the collection items.</param>
		/// <returns>The actual item type of the collection items.</returns>
		// Token: 0x0600129A RID: 4762 RVA: 0x00046240 File Offset: 0x00044440
		internal static IEdmTypeReference ValidateCollectionMetadataUriAndGetPayloadItemTypeReference(ODataJsonLightMetadataUriParseResult metadataUriParseResult, IEdmTypeReference expectedItemTypeReference)
		{
			if (metadataUriParseResult == null)
			{
				return expectedItemTypeReference;
			}
			IEdmCollectionType edmCollectionType = (IEdmCollectionType)metadataUriParseResult.EdmType;
			if (expectedItemTypeReference != null && !expectedItemTypeReference.IsAssignableFrom(edmCollectionType.ElementType))
			{
				throw new ODataException(Strings.ReaderValidationUtils_MetadataUriDoesNotReferTypeAssignableToExpectedType(UriUtilsCommon.UriToString(metadataUriParseResult.MetadataUri), edmCollectionType.ElementType.ODataFullName(), expectedItemTypeReference.ODataFullName()));
			}
			return edmCollectionType.ElementType;
		}

		/// <summary>
		/// Validates that the property in an operation (an action or a function) is valid.
		/// </summary>
		/// <param name="propertyValue">The value of the property.</param>
		/// <param name="propertyName">The name of the property (used for error reporting).</param>
		/// <param name="metadata">The metadata value for the operation (used for error reporting).</param>
		/// <param name="operationsHeader">The header for the operation, either 'actions' or 'functions'.</param>
		// Token: 0x0600129B RID: 4763 RVA: 0x0004629C File Offset: 0x0004449C
		internal static void ValidateOperationProperty(object propertyValue, string propertyName, string metadata, string operationsHeader)
		{
			if (propertyValue == null)
			{
				throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_OperationPropertyCannotBeNull(propertyName, metadata, operationsHeader));
			}
		}

		/// <summary>
		/// Resolves the payload type if there's no expected type.
		/// </summary>
		/// <param name="expectedTypeKind">The expected type kind for the value.</param>
		/// <param name="payloadType">The payload type, or null if the payload type was not specified, or it didn't resolve against the model.</param>
		/// <param name="undeclaredPropertyBehaviorKinds">Value of UndeclaredPropertyBehaviorKinds in message settings.</param>
		/// <returns>The target type reference to use for parsing the value.</returns>
		// Token: 0x0600129C RID: 4764 RVA: 0x000462B0 File Offset: 0x000444B0
		private static IEdmTypeReference ResolveAndValidateTargetTypeWithNoExpectedType(EdmTypeKind expectedTypeKind, IEdmType payloadType, ODataUndeclaredPropertyBehaviorKinds undeclaredPropertyBehaviorKinds)
		{
			if (payloadType != null)
			{
				return payloadType.ToTypeReference(true);
			}
			if (expectedTypeKind == EdmTypeKind.Entity)
			{
				throw new ODataException(Strings.ReaderValidationUtils_EntryWithoutType);
			}
			if (undeclaredPropertyBehaviorKinds.HasFlag(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) || undeclaredPropertyBehaviorKinds.HasFlag(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
			{
				return null;
			}
			throw new ODataException(Strings.ReaderValidationUtils_ValueWithoutType);
		}

		/// <summary>
		/// Resolves the payload type versus the expected type and validates that such combination is allowed when the strict validation is disabled.
		/// </summary>
		/// <param name="expectedTypeKind">The expected type kind for the value.</param>
		/// <param name="expectedTypeReference">The expected type reference, or null if no expected type is available.</param>
		/// <param name="payloadType">The payload type, or null if the payload type was not specified, or it didn't resolve against the model.</param>
		/// <returns>The target type reference to use for parsing the value.</returns>
		// Token: 0x0600129D RID: 4765 RVA: 0x00046314 File Offset: 0x00044514
		private static IEdmTypeReference ResolveAndValidateTargetTypeStrictValidationDisabled(EdmTypeKind expectedTypeKind, IEdmTypeReference expectedTypeReference, IEdmType payloadType)
		{
			switch (expectedTypeKind)
			{
			case EdmTypeKind.Entity:
				if (payloadType != null && expectedTypeKind == payloadType.TypeKind && expectedTypeReference.AsEntity().EntityDefinition().IsAssignableFrom((IEdmEntityType)payloadType))
				{
					return payloadType.ToTypeReference(true);
				}
				return expectedTypeReference;
			case EdmTypeKind.Complex:
				if (payloadType != null && expectedTypeKind == payloadType.TypeKind)
				{
					ReaderValidationUtils.VerifyComplexType(expectedTypeReference, payloadType, false);
					return expectedTypeReference;
				}
				return expectedTypeReference;
			case EdmTypeKind.Collection:
				if (payloadType != null && expectedTypeKind == payloadType.TypeKind)
				{
					ReaderValidationUtils.VerifyCollectionComplexItemType(expectedTypeReference, payloadType);
					return expectedTypeReference;
				}
				return expectedTypeReference;
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ReaderValidationUtils_ResolveAndValidateTypeName_Strict_TypeKind));
		}

		/// <summary>
		/// Resolves the payload type versus the expected type and validates that such combination is allowed when strict validation is enabled.
		/// </summary>
		/// <param name="expectedTypeKind">The expected type kind for the value.</param>
		/// <param name="expectedTypeReference">The expected type reference, or null if no expected type is available.</param>
		/// <param name="payloadType">The payload type, or null if the payload type was not specified, or it didn't resolve against the model.</param>
		/// <returns>The target type reference to use for parsing the value.</returns>
		// Token: 0x0600129E RID: 4766 RVA: 0x000463AC File Offset: 0x000445AC
		private static IEdmTypeReference ResolveAndValidateTargetTypeStrictValidationEnabled(EdmTypeKind expectedTypeKind, IEdmTypeReference expectedTypeReference, IEdmType payloadType)
		{
			switch (expectedTypeKind)
			{
			case EdmTypeKind.Entity:
				if (payloadType != null)
				{
					IEdmTypeReference edmTypeReference = payloadType.ToTypeReference(true);
					ValidationUtils.ValidateEntityTypeIsAssignable((IEdmEntityTypeReference)expectedTypeReference, (IEdmEntityTypeReference)edmTypeReference);
					return edmTypeReference;
				}
				return expectedTypeReference;
			case EdmTypeKind.Complex:
				if (payloadType != null)
				{
					ReaderValidationUtils.VerifyComplexType(expectedTypeReference, payloadType, true);
					return expectedTypeReference;
				}
				return expectedTypeReference;
			case EdmTypeKind.Collection:
				if (payloadType != null && string.CompareOrdinal(payloadType.ODataFullName(), expectedTypeReference.ODataFullName()) != 0)
				{
					ReaderValidationUtils.VerifyCollectionComplexItemType(expectedTypeReference, payloadType);
					throw new ODataException(Strings.ValidationUtils_IncompatibleType(payloadType.ODataFullName(), expectedTypeReference.ODataFullName()));
				}
				return expectedTypeReference;
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ReaderValidationUtils_ResolveAndValidateTypeName_Strict_TypeKind));
		}

		/// <summary>
		/// Verifies that payload type is defined if the payload type name is present.
		/// </summary>
		/// <param name="payloadTypeName">The type name from the payload.</param>
		/// <param name="payloadType">The resolved type from the model.</param>
		// Token: 0x0600129F RID: 4767 RVA: 0x00046447 File Offset: 0x00044647
		private static void VerifyPayloadTypeDefined(string payloadTypeName, IEdmType payloadType)
		{
			if (payloadTypeName != null && payloadType == null)
			{
				throw new ODataException(Strings.ValidationUtils_UnrecognizedTypeName(payloadTypeName));
			}
		}

		/// <summary>
		/// Verifies that complex type is valid against the expected type.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference.</param>
		/// <param name="payloadType">The payload type.</param>
		/// <param name="failIfNotRelated">true if the method should fail if the <paramref name="payloadType" /> doesn't match the <paramref name="expectedTypeReference" />;
		/// false if the method should just return in that case.</param>
		/// <remarks>
		/// The method verifies that the <paramref name="payloadType" /> is not a derived complex type of the <paramref name="expectedTypeReference" />
		/// and always fails in that case.
		/// </remarks>
		// Token: 0x060012A0 RID: 4768 RVA: 0x0004645C File Offset: 0x0004465C
		private static void VerifyComplexType(IEdmTypeReference expectedTypeReference, IEdmType payloadType, bool failIfNotRelated)
		{
			IEdmStructuredType edmStructuredType = expectedTypeReference.AsStructured().StructuredDefinition();
			IEdmStructuredType edmStructuredType2 = (IEdmStructuredType)payloadType;
			if (!edmStructuredType.IsEquivalentTo(edmStructuredType2))
			{
				if (edmStructuredType.IsAssignableFrom(edmStructuredType2))
				{
					throw new ODataException(Strings.ReaderValidationUtils_DerivedComplexTypesAreNotAllowed(edmStructuredType.ODataFullName(), edmStructuredType2.ODataFullName()));
				}
				if (failIfNotRelated)
				{
					throw new ODataException(Strings.ValidationUtils_IncompatibleType(edmStructuredType2.ODataFullName(), edmStructuredType.ODataFullName()));
				}
			}
		}

		/// <summary>
		/// Verifies that in case of collection types, the item type is valid.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference.</param>
		/// <param name="payloadType">The payload type.</param>
		/// <remarks>
		/// This method verifies that item type is not a derived complex type, we want to explicitly disallow that case for possible future enablement.
		/// </remarks>
		// Token: 0x060012A1 RID: 4769 RVA: 0x000464C0 File Offset: 0x000446C0
		private static void VerifyCollectionComplexItemType(IEdmTypeReference expectedTypeReference, IEdmType payloadType)
		{
			IEdmCollectionTypeReference edmCollectionTypeReference = ValidationUtils.ValidateCollectionType(expectedTypeReference);
			IEdmTypeReference collectionItemType = edmCollectionTypeReference.GetCollectionItemType();
			if (collectionItemType != null && collectionItemType.IsODataComplexTypeKind())
			{
				IEdmCollectionTypeReference edmCollectionTypeReference2 = ValidationUtils.ValidateCollectionType(payloadType.ToTypeReference());
				IEdmTypeReference collectionItemType2 = edmCollectionTypeReference2.GetCollectionItemType();
				if (collectionItemType2 != null && collectionItemType2.IsODataComplexTypeKind())
				{
					ReaderValidationUtils.VerifyComplexType(collectionItemType, collectionItemType2.Definition, false);
				}
			}
		}

		/// <summary>
		/// Conditionally creates the annotation to put on the read value in order to retain the type name from the payload.
		/// </summary>
		/// <param name="payloadTypeName">The payload type name.</param>
		/// <param name="targetTypeReference">The type reference into which we're going to parse.</param>
		/// <returns>The annotation to report to the reader for adding on the read value.</returns>
		// Token: 0x060012A2 RID: 4770 RVA: 0x00046514 File Offset: 0x00044714
		private static SerializationTypeNameAnnotation CreateSerializationTypeNameAnnotation(string payloadTypeName, IEdmTypeReference targetTypeReference)
		{
			if (payloadTypeName != null && string.CompareOrdinal(payloadTypeName, targetTypeReference.ODataFullName()) != 0)
			{
				return new SerializationTypeNameAnnotation
				{
					TypeName = payloadTypeName
				};
			}
			if (payloadTypeName == null)
			{
				return new SerializationTypeNameAnnotation
				{
					TypeName = null
				};
			}
			return null;
		}

		/// <summary>
		/// Computes the type kind to be used to read the payload from the expected type, the payload type and
		/// possibly the payload shape.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference used to read the payload value.</param>
		/// <param name="forEntityValue">true when resolving a type name for an entity value; false for a non-entity value.</param>
		/// <param name="payloadTypeName">The type name read from the payload.</param>
		/// <param name="payloadTypeKind">The type kind of the payload value.</param>
		/// <param name="messageReaderSettings">The message reader settings.</param>
		/// <param name="typeKindFromPayloadFunc">A func to determine the type kind of the value by analyzing the payload data.</param>
		/// <returns>The type kind to be used to read the payload.</returns>
		// Token: 0x060012A3 RID: 4771 RVA: 0x00046554 File Offset: 0x00044754
		private static EdmTypeKind ComputeTargetTypeKind(IEdmTypeReference expectedTypeReference, bool forEntityValue, string payloadTypeName, EdmTypeKind payloadTypeKind, ODataMessageReaderSettings messageReaderSettings, Func<EdmTypeKind> typeKindFromPayloadFunc)
		{
			bool flag = messageReaderSettings.ReaderBehavior.TypeResolver != null && payloadTypeKind != EdmTypeKind.None;
			EdmTypeKind edmTypeKind = EdmTypeKind.None;
			if (!flag)
			{
				edmTypeKind = ReaderValidationUtils.GetExpectedTypeKind(expectedTypeReference, messageReaderSettings);
			}
			EdmTypeKind edmTypeKind2;
			if (edmTypeKind != EdmTypeKind.None)
			{
				edmTypeKind2 = edmTypeKind;
			}
			else if (payloadTypeKind != EdmTypeKind.None)
			{
				if (!forEntityValue)
				{
					ValidationUtils.ValidateValueTypeKind(payloadTypeKind, payloadTypeName);
				}
				edmTypeKind2 = payloadTypeKind;
			}
			else
			{
				edmTypeKind2 = typeKindFromPayloadFunc();
			}
			if (ReaderValidationUtils.ShouldValidatePayloadTypeKind(messageReaderSettings, expectedTypeReference, payloadTypeKind))
			{
				ValidationUtils.ValidateTypeKind(edmTypeKind2, expectedTypeReference.TypeKind(), payloadTypeName);
			}
			return edmTypeKind2;
		}

		/// <summary>
		/// Gets the expected type kind based on the given <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" />, or EdmTypeKind.None if no specific type should be expected.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference.</param>
		/// <param name="messageReaderSettings">The message reader settings.</param>
		/// <returns>The expected type kind based on the settings and type reference, or EdmTypeKind.None if no specific type should be expected.</returns>
		// Token: 0x060012A4 RID: 4772 RVA: 0x000465C4 File Offset: 0x000447C4
		private static EdmTypeKind GetExpectedTypeKind(IEdmTypeReference expectedTypeReference, ODataMessageReaderSettings messageReaderSettings)
		{
			IEdmType definition;
			if (expectedTypeReference == null || (definition = expectedTypeReference.Definition) == null)
			{
				return EdmTypeKind.None;
			}
			EdmTypeKind typeKind = definition.TypeKind;
			if (messageReaderSettings.DisablePrimitiveTypeConversion && typeKind == EdmTypeKind.Primitive && !definition.IsStream())
			{
				return EdmTypeKind.None;
			}
			return typeKind;
		}

		/// <summary>
		/// Determines if the expect value type and the current settings mandate us to validate type kinds of payload values.
		/// </summary>
		/// <param name="messageReaderSettings">The message reader settings.</param>
		/// <param name="expectedValueTypeReference">The expected type reference for the value infered from the model.</param>
		/// <param name="payloadTypeKind">The type kind of the payload value.</param>
		/// <returns>true if the payload value kind must be verified, false otherwise.</returns>
		/// <remarks>This method deals with the strict versus lax behavior, as well as with the behavior when primitive type conversion is disabled.</remarks>
		// Token: 0x060012A5 RID: 4773 RVA: 0x00046600 File Offset: 0x00044800
		private static bool ShouldValidatePayloadTypeKind(ODataMessageReaderSettings messageReaderSettings, IEdmTypeReference expectedValueTypeReference, EdmTypeKind payloadTypeKind)
		{
			bool flag = messageReaderSettings.ReaderBehavior.TypeResolver != null && payloadTypeKind != EdmTypeKind.None;
			return expectedValueTypeReference != null && (!messageReaderSettings.DisableStrictMetadataValidation || flag || (expectedValueTypeReference.IsODataPrimitiveTypeKind() && messageReaderSettings.DisablePrimitiveTypeConversion));
		}

		/// <summary>
		/// Validates that the specified <paramref name="expectedValueTypeReference" /> allows null values.
		/// </summary>
		/// <param name="expectedValueTypeReference">The expected type for the value, or null if no such type is available.</param>
		/// <param name="validateNullValue">true to validate the null value; otherwise false.</param>
		/// <param name="model">The model to use to get the data service version.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		// Token: 0x060012A6 RID: 4774 RVA: 0x00046648 File Offset: 0x00044848
		private static void ValidateNullValueAllowed(IEdmTypeReference expectedValueTypeReference, bool validateNullValue, IEdmModel model, string propertyName)
		{
			if (validateNullValue && expectedValueTypeReference != null)
			{
				if (expectedValueTypeReference.IsODataPrimitiveTypeKind())
				{
					if (!expectedValueTypeReference.IsNullable)
					{
						ReaderValidationUtils.ThrowNullValueForNonNullableTypeException(expectedValueTypeReference, propertyName);
						return;
					}
				}
				else
				{
					if (expectedValueTypeReference.IsNonEntityCollectionType())
					{
						ReaderValidationUtils.ThrowNullValueForNonNullableTypeException(expectedValueTypeReference, propertyName);
						return;
					}
					if (expectedValueTypeReference.IsODataComplexTypeKind() && ValidationUtils.ShouldValidateComplexPropertyNullValue(model))
					{
						IEdmComplexTypeReference edmComplexTypeReference = expectedValueTypeReference.AsComplex();
						if (!edmComplexTypeReference.IsNullable)
						{
							ReaderValidationUtils.ThrowNullValueForNonNullableTypeException(expectedValueTypeReference, propertyName);
						}
					}
				}
			}
		}

		/// <summary>
		/// Create and throw exception that a null value was found when the expected type is non-nullable.
		/// </summary>
		/// <param name="expectedValueTypeReference">The expected type for this value.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable.</param>
		// Token: 0x060012A7 RID: 4775 RVA: 0x000466A9 File Offset: 0x000448A9
		private static void ThrowNullValueForNonNullableTypeException(IEdmTypeReference expectedValueTypeReference, string propertyName)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ODataException(Strings.ReaderValidationUtils_NullValueForNonNullableType(expectedValueTypeReference.ODataFullName()));
			}
			throw new ODataException(Strings.ReaderValidationUtils_NullNamedValueForNonNullableType(propertyName, expectedValueTypeReference.ODataFullName()));
		}
	}
}
