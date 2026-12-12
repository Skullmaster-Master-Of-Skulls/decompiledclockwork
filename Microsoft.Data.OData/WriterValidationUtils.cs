using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods for validating OData content when writing.
	/// </summary>
	// Token: 0x02000249 RID: 585
	internal static class WriterValidationUtils
	{
		/// <summary>
		/// Validates that message writer settings are correct.
		/// </summary>
		/// <param name="messageWriterSettings">The message writer settings to validate.</param>
		/// <param name="writingResponse">True if we are writing a response.</param>
		// Token: 0x060012B5 RID: 4789 RVA: 0x000467A4 File Offset: 0x000449A4
		internal static void ValidateMessageWriterSettings(ODataMessageWriterSettings messageWriterSettings, bool writingResponse)
		{
			if (messageWriterSettings.BaseUri != null && !messageWriterSettings.BaseUri.IsAbsoluteUri)
			{
				throw new ODataException(Strings.WriterValidationUtils_MessageWriterSettingsBaseUriMustBeNullOrAbsolute(UriUtilsCommon.UriToString(messageWriterSettings.BaseUri)));
			}
			if (messageWriterSettings.HasJsonPaddingFunction() && !writingResponse)
			{
				throw new ODataException(Strings.WriterValidationUtils_MessageWriterSettingsJsonPaddingOnRequestMessage);
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataProperty" /> for not being null.
		/// </summary>
		/// <param name="property">The property to validate for not being null.</param>
		// Token: 0x060012B6 RID: 4790 RVA: 0x000467F8 File Offset: 0x000449F8
		internal static void ValidatePropertyNotNull(ODataProperty property)
		{
			if (property == null)
			{
				throw new ODataException(Strings.WriterValidationUtils_PropertyMustNotBeNull);
			}
		}

		/// <summary>
		/// Validates a property name to ensure all required information is specified.
		/// </summary>
		/// <param name="propertyName">The property name to validate..</param>
		// Token: 0x060012B7 RID: 4791 RVA: 0x00046808 File Offset: 0x00044A08
		internal static void ValidatePropertyName(string propertyName)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ODataException(Strings.WriterValidationUtils_PropertiesMustHaveNonEmptyName);
			}
			ValidationUtils.ValidatePropertyName(propertyName);
		}

		/// <summary>
		/// Validates that a property with the specified name exists on a given structured type.
		/// The structured type can be null if no metadata is available.
		/// </summary>
		/// <param name="propertyName">The name of the property to validate.</param>
		/// <param name="owningStructuredType">The owning type of the property with name <paramref name="propertyName" />
		/// or null if no metadata is available.</param>
		/// <param name="undeclaredPropertyBehaviorKinds">Value of UndeclaredPropertyBehaviorKinds in message settings.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> instance representing the property with name <paramref name="propertyName" /> 
		/// or null if no metadata is available.</returns>
		// Token: 0x060012B8 RID: 4792 RVA: 0x00046824 File Offset: 0x00044A24
		internal static IEdmProperty ValidatePropertyDefined(string propertyName, IEdmStructuredType owningStructuredType, ODataUndeclaredPropertyBehaviorKinds undeclaredPropertyBehaviorKinds)
		{
			if (owningStructuredType == null)
			{
				return null;
			}
			bool flag = !undeclaredPropertyBehaviorKinds.HasFlag(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) && !undeclaredPropertyBehaviorKinds.HasFlag(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty);
			IEdmProperty edmProperty = owningStructuredType.FindProperty(propertyName);
			if (flag && !owningStructuredType.IsOpen && edmProperty == null)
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
		/// <param name="undeclaredPropertyBehaviorKinds">Value of UndeclaredPropertyBehaviorKinds in message settings.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> instance representing the navigation property with name <paramref name="propertyName" />
		/// or null if no metadata is available.</returns>
		// Token: 0x060012B9 RID: 4793 RVA: 0x0004688C File Offset: 0x00044A8C
		internal static IEdmNavigationProperty ValidateNavigationPropertyDefined(string propertyName, IEdmEntityType owningEntityType, ODataUndeclaredPropertyBehaviorKinds undeclaredPropertyBehaviorKinds)
		{
			if (owningEntityType == null)
			{
				return null;
			}
			IEdmProperty edmProperty = WriterValidationUtils.ValidatePropertyDefined(propertyName, owningEntityType, undeclaredPropertyBehaviorKinds);
			if (edmProperty == null)
			{
				bool flag = !undeclaredPropertyBehaviorKinds.HasFlag(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) && !undeclaredPropertyBehaviorKinds.HasFlag(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty);
				throw new ODataException(Strings.ValidationUtils_OpenNavigationProperty(propertyName, owningEntityType.ODataFullName()));
			}
			if (edmProperty.PropertyKind != EdmPropertyKind.Navigation)
			{
				throw new ODataException(Strings.ValidationUtils_NavigationPropertyExpected(propertyName, owningEntityType.ODataFullName(), edmProperty.PropertyKind.ToString()));
			}
			return (IEdmNavigationProperty)edmProperty;
		}

		/// <summary>
		/// Validates an entry in an expanded link to make sure the entity types match.
		/// </summary>
		/// <param name="entryEntityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> of the entry.</param>
		/// <param name="parentNavigationPropertyType">The type of the parent navigation property.</param>
		// Token: 0x060012BA RID: 4794 RVA: 0x0004691A File Offset: 0x00044B1A
		internal static void ValidateEntryInExpandedLink(IEdmEntityType entryEntityType, IEdmEntityType parentNavigationPropertyType)
		{
			if (parentNavigationPropertyType == null)
			{
				return;
			}
			if (!parentNavigationPropertyType.IsAssignableFrom(entryEntityType))
			{
				throw new ODataException(Strings.WriterValidationUtils_EntryTypeInExpandedLinkNotCompatibleWithNavigationPropertyType(entryEntityType.ODataFullName(), parentNavigationPropertyType.ODataFullName()));
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataAssociationLink" /> to ensure all required information is specified and valid.
		/// </summary>
		/// <param name="associationLink">The association link to validate.</param>
		/// <param name="version">The version of the OData protocol used for checking.</param>
		/// <param name="writingResponse">true if we are writing a response; otherwise false.</param>
		// Token: 0x060012BB RID: 4795 RVA: 0x00046940 File Offset: 0x00044B40
		internal static void ValidateAssociationLink(ODataAssociationLink associationLink, ODataVersion version, bool writingResponse)
		{
			ODataVersionChecker.CheckAssociationLinks(version);
			if (!writingResponse)
			{
				throw new ODataException(Strings.WriterValidationUtils_AssociationLinkInRequest(associationLink.Name));
			}
			ValidationUtils.ValidateAssociationLink(associationLink);
		}

		/// <summary>
		/// Validates that an <see cref="T:Microsoft.Data.OData.ODataOperation" /> can be written.
		/// </summary>
		/// <param name="operation">The operation (an action or a function) to validate.</param>
		/// <param name="writingResponse">true if writing a response; otherwise false.</param>
		// Token: 0x060012BC RID: 4796 RVA: 0x00046962 File Offset: 0x00044B62
		internal static void ValidateCanWriteOperation(ODataOperation operation, bool writingResponse)
		{
			if (!writingResponse)
			{
				throw new ODataException(Strings.WriterValidationUtils_OperationInRequest(operation.Metadata));
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataFeed" /> to ensure all required information is specified and valid on the WriteEnd call.
		/// </summary>
		/// <param name="feed">The feed to validate.</param>
		/// <param name="writingRequest">Flag indicating whether the feed is written as part of a request or a response.</param>
		/// <param name="version">The version of the OData protocol used for checking.</param>
		// Token: 0x060012BD RID: 4797 RVA: 0x00046978 File Offset: 0x00044B78
		internal static void ValidateFeedAtEnd(ODataFeed feed, bool writingRequest, ODataVersion version)
		{
			if (feed.NextPageLink != null)
			{
				if (writingRequest)
				{
					throw new ODataException(Strings.WriterValidationUtils_NextPageLinkInRequest);
				}
				ODataVersionChecker.CheckNextLink(version);
			}
			if (feed.DeltaLink != null)
			{
				ODataVersionChecker.CheckDeltaLink(version);
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataEntry" /> to ensure all required information is specified and valid on WriteStart call.
		/// </summary>
		/// <param name="entry">The entry to validate.</param>
		// Token: 0x060012BE RID: 4798 RVA: 0x000469B0 File Offset: 0x00044BB0
		internal static void ValidateEntryAtStart(ODataEntry entry)
		{
			WriterValidationUtils.ValidateEntryId(entry.Id);
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataEntry" /> to ensure all required information is specified and valid on WriteEnd call.
		/// </summary>
		/// <param name="entry">The entry to validate.</param>
		// Token: 0x060012BF RID: 4799 RVA: 0x000469BD File Offset: 0x00044BBD
		internal static void ValidateEntryAtEnd(ODataEntry entry)
		{
			WriterValidationUtils.ValidateEntryId(entry.Id);
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataStreamReferenceValue" /> to ensure all required information is specified and valid.
		/// </summary>
		/// <param name="streamReference">The stream reference to validate.</param>
		/// <param name="isDefaultStream">true if <paramref name="streamReference" /> is the default stream for an entity; false if it is a named stream property value.</param>
		// Token: 0x060012C0 RID: 4800 RVA: 0x000469CC File Offset: 0x00044BCC
		internal static void ValidateStreamReferenceValue(ODataStreamReferenceValue streamReference, bool isDefaultStream)
		{
			if (streamReference.ContentType != null && streamReference.ContentType.Length == 0)
			{
				throw new ODataException(Strings.WriterValidationUtils_StreamReferenceValueEmptyContentType);
			}
			if (isDefaultStream && streamReference.ReadLink == null && streamReference.ContentType != null)
			{
				throw new ODataException(Strings.WriterValidationUtils_DefaultStreamWithContentTypeWithoutReadLink);
			}
			if (isDefaultStream && streamReference.ReadLink != null && streamReference.ContentType == null)
			{
				throw new ODataException(Strings.WriterValidationUtils_DefaultStreamWithReadLinkWithoutContentType);
			}
			if (streamReference.EditLink == null && streamReference.ReadLink == null && !isDefaultStream)
			{
				throw new ODataException(Strings.WriterValidationUtils_StreamReferenceValueMustHaveEditLinkOrReadLink);
			}
			if (streamReference.EditLink == null && streamReference.ETag != null)
			{
				throw new ODataException(Strings.WriterValidationUtils_StreamReferenceValueMustHaveEditLinkToHaveETag);
			}
		}

		/// <summary>
		/// Validates a named stream property to ensure it's not null and it's name if correct.
		/// </summary>
		/// <param name="streamProperty">The stream reference property to validate.</param>
		/// <param name="edmProperty">Property metadata to validate against.</param>
		/// <param name="version">The version of the OData protocol used for checking.</param>
		/// <param name="writingResponse">true when writing a response; otherwise false.</param>
		/// <remarks>This does NOT validate the value of the stream property, just the property itself.</remarks>
		// Token: 0x060012C1 RID: 4801 RVA: 0x00046A8C File Offset: 0x00044C8C
		internal static void ValidateStreamReferenceProperty(ODataProperty streamProperty, IEdmProperty edmProperty, ODataVersion version, bool writingResponse)
		{
			ODataVersionChecker.CheckStreamReferenceProperty(version);
			ValidationUtils.ValidateStreamReferenceProperty(streamProperty, edmProperty);
			if (!writingResponse)
			{
				throw new ODataException(Strings.WriterValidationUtils_StreamPropertyInRequest(streamProperty.Name));
			}
		}

		/// <summary>
		/// Validates that the specified <paramref name="entityReferenceLink" /> is not null.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to validate.</param>
		/// <remarks>This should be called only for entity reference links inside the ODataEntityReferenceLinks.Links collection.</remarks>
		// Token: 0x060012C2 RID: 4802 RVA: 0x00046AAF File Offset: 0x00044CAF
		internal static void ValidateEntityReferenceLinkNotNull(ODataEntityReferenceLink entityReferenceLink)
		{
			if (entityReferenceLink == null)
			{
				throw new ODataException(Strings.WriterValidationUtils_EntityReferenceLinksLinkMustNotBeNull);
			}
		}

		/// <summary>
		/// Validates an entity reference link instance.
		/// </summary>
		/// <param name="entityReferenceLink">The entity reference link to validate.</param>
		// Token: 0x060012C3 RID: 4803 RVA: 0x00046ABF File Offset: 0x00044CBF
		internal static void ValidateEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink)
		{
			if (entityReferenceLink.Url == null)
			{
				throw new ODataException(Strings.WriterValidationUtils_EntityReferenceLinkUrlMustNotBeNull);
			}
		}

		/// <summary>
		/// Validates an <see cref="T:Microsoft.Data.OData.ODataNavigationLink" /> to ensure all required information is specified and valid.
		/// </summary>
		/// <param name="navigationLink">The navigation link to validate.</param>
		/// <param name="declaringEntityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> declaring the navigation property; or null if metadata is not available.</param>
		/// <param name="expandedPayloadKind">The <see cref="T:Microsoft.Data.OData.ODataPayloadKind" /> of the expanded content of this navigation link or null for deferred links.</param>
		/// <param name="undeclaredPropertyBehaviorKinds">Value of UndeclaredPropertyBehaviorKinds in message settings.</param>
		/// <returns>The type of the navigation property for this navigation link; or null if no <paramref name="declaringEntityType" /> was specified.</returns>
		// Token: 0x060012C4 RID: 4804 RVA: 0x00046ADC File Offset: 0x00044CDC
		internal static IEdmNavigationProperty ValidateNavigationLink(ODataNavigationLink navigationLink, IEdmEntityType declaringEntityType, ODataPayloadKind? expandedPayloadKind, ODataUndeclaredPropertyBehaviorKinds undeclaredPropertyBehaviorKinds)
		{
			if (string.IsNullOrEmpty(navigationLink.Name))
			{
				throw new ODataException(Strings.ValidationUtils_LinkMustSpecifyName);
			}
			bool flag = expandedPayloadKind == ODataPayloadKind.EntityReferenceLink;
			bool flag2 = expandedPayloadKind == ODataPayloadKind.Feed;
			Func<object, string> func = null;
			if (!flag && navigationLink.IsCollection != null && expandedPayloadKind != null && flag2 != navigationLink.IsCollection.Value)
			{
				func = ((expandedPayloadKind.Value == ODataPayloadKind.Feed) ? new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkIsCollectionFalseWithFeedContent) : new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkIsCollectionTrueWithEntryContent));
			}
			IEdmNavigationProperty edmNavigationProperty = null;
			if (func == null && declaringEntityType != null)
			{
				edmNavigationProperty = WriterValidationUtils.ValidateNavigationPropertyDefined(navigationLink.Name, declaringEntityType, undeclaredPropertyBehaviorKinds);
				bool flag3 = edmNavigationProperty.Type.TypeKind() == EdmTypeKind.Collection;
				if (navigationLink.IsCollection != null && flag3 != navigationLink.IsCollection && (!(navigationLink.IsCollection == false) || !flag))
				{
					func = (flag3 ? new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkIsCollectionFalseWithFeedMetadata) : new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkIsCollectionTrueWithEntryMetadata));
				}
				if (!flag && expandedPayloadKind != null && flag3 != flag2)
				{
					func = (flag3 ? new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkWithEntryPayloadAndFeedMetadata) : new Func<object, string>(Strings.WriterValidationUtils_ExpandedLinkWithFeedPayloadAndEntryMetadata));
				}
			}
			if (func != null)
			{
				string text = ((navigationLink.Url == null) ? "null" : UriUtilsCommon.UriToString(navigationLink.Url));
				throw new ODataException(func(text));
			}
			return edmNavigationProperty;
		}

		/// <summary>
		/// Validates that the specified navigation link has a Url.
		/// </summary>
		/// <param name="navigationLink">The navigation link to validate.</param>
		// Token: 0x060012C5 RID: 4805 RVA: 0x00046C8B File Offset: 0x00044E8B
		internal static void ValidateNavigationLinkUrlPresent(ODataNavigationLink navigationLink)
		{
			if (navigationLink.Url == null)
			{
				throw new ODataException(Strings.WriterValidationUtils_NavigationLinkMustSpecifyUrl(navigationLink.Name));
			}
		}

		/// <summary>
		/// Validates that the sepcified navigation link has cardinality, that is it has the IsCollection value set.
		/// </summary>
		/// <param name="navigationLink">The navigation link to validate.</param>
		// Token: 0x060012C6 RID: 4806 RVA: 0x00046CAC File Offset: 0x00044EAC
		internal static void ValidateNavigationLinkHasCardinality(ODataNavigationLink navigationLink)
		{
			if (navigationLink.IsCollection == null)
			{
				throw new ODataException(Strings.WriterValidationUtils_NavigationLinkMustSpecifyIsCollection(navigationLink.Name));
			}
		}

		/// <summary>
		/// Validates that the expected property allows null value.
		/// </summary>
		/// <param name="expectedPropertyTypeReference">The expected property type or null if we don't have any.</param>
		/// <param name="propertyName">The name of the property.</param>
		/// <param name="writerBehavior">The <see cref="T:Microsoft.Data.OData.ODataWriterBehavior" /> instance controlling the behavior of the writer.</param>
		/// <param name="model">The model to use to get the data service version.</param>
		// Token: 0x060012C7 RID: 4807 RVA: 0x00046CDC File Offset: 0x00044EDC
		internal static void ValidateNullPropertyValue(IEdmTypeReference expectedPropertyTypeReference, string propertyName, ODataWriterBehavior writerBehavior, IEdmModel model)
		{
			if (expectedPropertyTypeReference != null)
			{
				if (expectedPropertyTypeReference.IsNonEntityCollectionType())
				{
					throw new ODataException(Strings.WriterValidationUtils_CollectionPropertiesMustNotHaveNullValue(propertyName));
				}
				if (expectedPropertyTypeReference.IsODataPrimitiveTypeKind())
				{
					if (!expectedPropertyTypeReference.IsNullable && !writerBehavior.AllowNullValuesForNonNullablePrimitiveTypes)
					{
						throw new ODataException(Strings.WriterValidationUtils_NonNullablePropertiesMustNotHaveNullValue(propertyName, expectedPropertyTypeReference.ODataFullName()));
					}
				}
				else
				{
					if (expectedPropertyTypeReference.IsStream())
					{
						throw new ODataException(Strings.WriterValidationUtils_StreamPropertiesMustNotHaveNullValue(propertyName));
					}
					if (expectedPropertyTypeReference.IsODataComplexTypeKind() && ValidationUtils.ShouldValidateComplexPropertyNullValue(model))
					{
						IEdmComplexTypeReference edmComplexTypeReference = expectedPropertyTypeReference.AsComplex();
						if (!edmComplexTypeReference.IsNullable)
						{
							throw new ODataException(Strings.WriterValidationUtils_NonNullablePropertiesMustNotHaveNullValue(propertyName, expectedPropertyTypeReference.ODataFullName()));
						}
					}
				}
			}
		}

		/// <summary>
		/// Validates the value of the Id property on an entry.
		/// </summary>
		/// <param name="id">The id value for an entry to validate.</param>
		// Token: 0x060012C8 RID: 4808 RVA: 0x00046D72 File Offset: 0x00044F72
		private static void ValidateEntryId(string id)
		{
			if (id != null && id.Length == 0)
			{
				throw new ODataException(Strings.WriterValidationUtils_EntriesMustHaveNonEmptyId);
			}
		}
	}
}
