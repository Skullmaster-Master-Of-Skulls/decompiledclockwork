using System;
using System.Text;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Builder class to construct the metadata pointers for the Json Light format for the various payload kinds.
	/// </summary>
	// Token: 0x0200016A RID: 362
	internal abstract class ODataJsonLightMetadataUriBuilder
	{
		/// <summary>
		/// Gets the base URI of the metadata document uri. May be null to indicate that there is no metadata document uri.
		/// </summary>
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000A14 RID: 2580
		internal abstract Uri BaseUri { get; }

		/// <summary>
		/// Creates a metadata uri builder after validating user input.
		/// </summary>
		/// <param name="metadataLevel">The JSON Light metadata level being written.</param>
		/// <param name="writingResponse">if set to <c>true</c> indicates that a response is being written.</param>
		/// <param name="writerSettings">The writer settings.</param>
		/// <param name="model">The Edm model instance.</param>
		/// <returns>The metadata uri builder to use while writing.</returns>
		// Token: 0x06000A15 RID: 2581 RVA: 0x00020FF0 File Offset: 0x0001F1F0
		internal static ODataJsonLightMetadataUriBuilder CreateFromSettings(JsonLightMetadataLevel metadataLevel, bool writingResponse, ODataMessageWriterSettings writerSettings, IEdmModel model)
		{
			if (!metadataLevel.ShouldWriteODataMetadataUri())
			{
				return ODataJsonLightMetadataUriBuilder.NullMetadataUriBuilder.Instance;
			}
			ODataMetadataDocumentUri metadataDocumentUri = writerSettings.MetadataDocumentUri;
			if (metadataDocumentUri != null)
			{
				return ODataJsonLightMetadataUriBuilder.CreateDirectlyFromUri(metadataDocumentUri, model, writingResponse);
			}
			if (writingResponse)
			{
				throw new ODataException(Strings.ODataJsonLightOutputContext_MetadataDocumentUriMissing);
			}
			return ODataJsonLightMetadataUriBuilder.NullMetadataUriBuilder.Instance;
		}

		/// <summary>
		/// Creates a metadata uri builder for the given base metadata document uri.
		/// DEVNOTE: specifically for unit testing.
		/// </summary>
		/// <param name="metadataDocumentUri">The non-null, absolute metadata document URI.</param>
		/// <param name="model">The Edm model instance.</param>
		/// <param name="writingResponse">if set to <c>true</c> indicates that a response is being written.</param>
		/// <returns>A new metadata uri builder.</returns>
		// Token: 0x06000A16 RID: 2582 RVA: 0x00021031 File Offset: 0x0001F231
		internal static ODataJsonLightMetadataUriBuilder CreateDirectlyFromUri(ODataMetadataDocumentUri metadataDocumentUri, IEdmModel model, bool writingResponse)
		{
			return new ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder(metadataDocumentUri, model, writingResponse);
		}

		/// <summary>
		/// Creates the metadata URI for a feed based on the entity set the entries in the feed belong to.
		/// </summary>
		/// <param name="typeContext">The context object to answer basic questions regarding the type of the feed.</param>
		/// <param name="metadataUri">Returns the metadata URI for a feed based on the entity set the entries in the feed belong to.</param>
		/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
		// Token: 0x06000A17 RID: 2583
		internal abstract bool TryBuildFeedMetadataUri(ODataFeedAndEntryTypeContext typeContext, out Uri metadataUri);

		/// <summary>
		/// Creates the metadata URI for an entry based on the entity set it belongs to.
		/// </summary>
		/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry.</param>
		/// <param name="metadataUri">Returns the metadata URI for an entry based on the entity set it belongs to.</param>
		/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
		// Token: 0x06000A18 RID: 2584
		internal abstract bool TryBuildEntryMetadataUri(ODataFeedAndEntryTypeContext typeContext, out Uri metadataUri);

		/// <summary>
		/// Creates the metadata URI for a property based on its value.
		/// </summary>
		/// <param name="property">The property to create the metadata URI for.</param>
		/// <param name="metadataUri">Returns the metadata URI for a property based on its owning type.</param>
		/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
		// Token: 0x06000A19 RID: 2585
		internal abstract bool TryBuildMetadataUriForValue(ODataProperty property, out Uri metadataUri);

		/// <summary>
		/// Creates the metadata URI for an entity reference link.
		/// </summary>
		/// <param name="serializationInfo">Serialization information to generate the metadata uri.</param>
		/// <param name="entitySet">The entity set of the declaring type of the navigation property</param>
		/// <param name="navigationProperty">The navigation property to create the metadata URI for.</param>
		/// <param name="metadataUri">Returns the metadata URI for an entity reference link or a collection of entity reference links.</param>
		/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
		// Token: 0x06000A1A RID: 2586
		internal abstract bool TryBuildEntityReferenceLinkMetadataUri(ODataEntityReferenceLinkSerializationInfo serializationInfo, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty, out Uri metadataUri);

		/// <summary>
		/// Creates the metadata URI for a collection of entity reference links.
		/// </summary>
		/// <param name="serializationInfo">Serialization information to generate the metadata uri.</param>
		/// <param name="entitySet">The entity set of the declaring type of the navigation property</param>
		/// <param name="navigationProperty">The navigation property to create the metadata URI for.</param>
		/// <param name="metadataUri">Returns the metadata URI for an entity reference link or a collection of entity reference links.</param>
		/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
		// Token: 0x06000A1B RID: 2587
		internal abstract bool TryBuildEntityReferenceLinksMetadataUri(ODataEntityReferenceLinksSerializationInfo serializationInfo, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty, out Uri metadataUri);

		/// <summary>
		/// Creates the metadata URI for an operation (function, action, service op) based on its function import.
		/// </summary>
		/// <param name="serializationInfo">Serialization information to generate the metadata uri.</param>
		/// <param name="itemTypeReference">The item type of the collection.</param>
		/// <param name="metadataUri">Returns the metadata URI for an operation (function, action, service op) based on its function import.</param>
		/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
		// Token: 0x06000A1C RID: 2588
		internal abstract bool TryBuildCollectionMetadataUri(ODataCollectionStartSerializationInfo serializationInfo, IEdmTypeReference itemTypeReference, out Uri metadataUri);

		/// <summary>
		/// Creates the metadata URI for the service document.
		/// </summary>
		/// <param name="metadataUri">Returns the metadata URI for the service document.</param>
		/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
		// Token: 0x06000A1D RID: 2589
		internal abstract bool TryBuildServiceDocumentMetadataUri(out Uri metadataUri);

		/// <summary>
		/// Metadata uri builder which uses a user-provided uri and $select clause.
		/// </summary>
		// Token: 0x0200016B RID: 363
		private sealed class DefaultMetadataUriBuilder : ODataJsonLightMetadataUriBuilder
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:Microsoft.Data.OData.JsonLight.ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder" /> class.
			/// </summary>
			/// <param name="metadataDocumentUri">The non-null, absolute metadata document URI.</param>
			/// <param name="model">The Edm model instance.</param>
			/// <param name="writingResponse">if set to <c>true</c> indicates that a response is being written.</param>
			// Token: 0x06000A1F RID: 2591 RVA: 0x00021043 File Offset: 0x0001F243
			internal DefaultMetadataUriBuilder(ODataMetadataDocumentUri metadataDocumentUri, IEdmModel model, bool writingResponse)
			{
				this.metadataDocumentUri = metadataDocumentUri;
				this.model = model;
				this.writingResponse = writingResponse;
			}

			/// <summary>
			/// Gets the base URI of the metadata document uri. May be null to indicate that there is no metadata document uri.
			/// </summary>
			// Token: 0x17000262 RID: 610
			// (get) Token: 0x06000A20 RID: 2592 RVA: 0x00021060 File Offset: 0x0001F260
			internal override Uri BaseUri
			{
				get
				{
					return this.metadataDocumentUri.BaseUri;
				}
			}

			/// <summary>
			/// Creates the metadata URI for a feed based on the entity set the entries in the feed belong to.
			/// </summary>
			/// <param name="typeContext">The context object to answer basic questions regarding the type of the feed.</param>
			/// <param name="metadataUri">Returns the metadata URI for a feed based on the entity set the entries in the feed belong to.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A21 RID: 2593 RVA: 0x0002106D File Offset: 0x0001F26D
			internal override bool TryBuildFeedMetadataUri(ODataFeedAndEntryTypeContext typeContext, out Uri metadataUri)
			{
				metadataUri = ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.CreateFeedOrEntryMetadataUri(this.metadataDocumentUri, this.model, typeContext, false, this.writingResponse);
				return metadataUri != null;
			}

			/// <summary>
			/// Creates the metadata URI for an entry based on the entity set it belongs to.
			/// </summary>
			/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry.</param>
			/// <param name="metadataUri">Returns the metadata URI for an entry based on the entity set it belongs to.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A22 RID: 2594 RVA: 0x00021092 File Offset: 0x0001F292
			internal override bool TryBuildEntryMetadataUri(ODataFeedAndEntryTypeContext typeContext, out Uri metadataUri)
			{
				metadataUri = ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.CreateFeedOrEntryMetadataUri(this.metadataDocumentUri, this.model, typeContext, true, this.writingResponse);
				return metadataUri != null;
			}

			/// <summary>
			/// Creates the metadata URI for a property based on its value.
			/// </summary>
			/// <param name="property">The property to create the metadata URI for.</param>
			/// <param name="metadataUri">Returns the metadata URI for a property based on its owning type.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A23 RID: 2595 RVA: 0x000210B8 File Offset: 0x0001F2B8
			internal override bool TryBuildMetadataUriForValue(ODataProperty property, out Uri metadataUri)
			{
				string metadataUriTypeNameForValue = ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.GetMetadataUriTypeNameForValue(property);
				if (string.IsNullOrEmpty(metadataUriTypeNameForValue))
				{
					throw new ODataException(Strings.WriterValidationUtils_MissingTypeNameWithMetadata);
				}
				metadataUri = ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.CreateTypeMetadataUri(this.metadataDocumentUri, metadataUriTypeNameForValue);
				return metadataUri != null;
			}

			/// <summary>
			/// Creates the metadata URI for an entity reference link.
			/// </summary>
			/// <param name="serializationInfo">Serialization information to generate the metadata uri.</param>
			/// <param name="entitySet">The entity set of the declaring type of the navigation property</param>
			/// <param name="navigationProperty">The navigation property to create the metadata URI for.</param>
			/// <param name="metadataUri">Returns the metadata URI for an entity reference link or a collection of entity reference links.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A24 RID: 2596 RVA: 0x000210F8 File Offset: 0x0001F2F8
			internal override bool TryBuildEntityReferenceLinkMetadataUri(ODataEntityReferenceLinkSerializationInfo serializationInfo, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty, out Uri metadataUri)
			{
				string text = null;
				string text2 = null;
				string text3 = null;
				bool flag = false;
				if (serializationInfo != null)
				{
					text = serializationInfo.SourceEntitySetName;
					text2 = serializationInfo.Typecast;
					text3 = serializationInfo.NavigationPropertyName;
					flag = serializationInfo.IsCollectionNavigationProperty;
				}
				else if (navigationProperty != null)
				{
					text = ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.GetEntitySetName(entitySet, this.model);
					text2 = ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.GetTypecast(entitySet, navigationProperty.DeclaringEntityType());
					text3 = navigationProperty.Name;
					flag = navigationProperty.Type.IsCollection();
				}
				metadataUri = ((text3 == null) ? null : ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.CreateEntityContainerElementMetadataUri(this.metadataDocumentUri, text, text2, text3, flag));
				if (this.writingResponse && metadataUri == null)
				{
					throw new ODataException(Strings.ODataJsonLightMetadataUriBuilder_EntitySetOrNavigationPropertyMissingForTopLevelEntityReferenceLinkResponse);
				}
				return metadataUri != null;
			}

			/// <summary>
			/// Creates the metadata URI for a collection of entity reference links.
			/// </summary>
			/// <param name="serializationInfo">Serialization information to generate the metadata uri.</param>
			/// <param name="entitySet">The entity set of the declaring type of the navigation property</param>
			/// <param name="navigationProperty">The navigation property to create the metadata URI for.</param>
			/// <param name="metadataUri">Returns the metadata URI for an entity reference link or a collection of entity reference links.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A25 RID: 2597 RVA: 0x000211A0 File Offset: 0x0001F3A0
			internal override bool TryBuildEntityReferenceLinksMetadataUri(ODataEntityReferenceLinksSerializationInfo serializationInfo, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty, out Uri metadataUri)
			{
				string text = null;
				string text2 = null;
				string text3 = null;
				if (serializationInfo != null)
				{
					text = serializationInfo.SourceEntitySetName;
					text2 = serializationInfo.Typecast;
					text3 = serializationInfo.NavigationPropertyName;
				}
				else if (navigationProperty != null)
				{
					text = ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.GetEntitySetName(entitySet, this.model);
					text2 = ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.GetTypecast(entitySet, navigationProperty.DeclaringEntityType());
					text3 = navigationProperty.Name;
				}
				metadataUri = ((text3 == null) ? null : ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.CreateEntityContainerElementMetadataUri(this.metadataDocumentUri, text, text2, text3, false));
				if (this.writingResponse && metadataUri == null)
				{
					throw new ODataException(Strings.ODataJsonLightMetadataUriBuilder_EntitySetOrNavigationPropertyMissingForTopLevelEntityReferenceLinksResponse);
				}
				return metadataUri != null;
			}

			/// <summary>
			/// Creates the metadata URI for an operation (function, action, service op) based on its function import.
			/// </summary>
			/// <param name="serializationInfo">Serialization information to generate the metadata uri.</param>
			/// <param name="itemTypeReference">The item type of the collection.</param>
			/// <param name="metadataUri">Returns the metadata URI for an operation (function, action, service op) based on its function import.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A26 RID: 2598 RVA: 0x00021230 File Offset: 0x0001F430
			internal override bool TryBuildCollectionMetadataUri(ODataCollectionStartSerializationInfo serializationInfo, IEdmTypeReference itemTypeReference, out Uri metadataUri)
			{
				string text = null;
				if (serializationInfo != null)
				{
					text = serializationInfo.CollectionTypeName;
				}
				else if (itemTypeReference != null)
				{
					text = EdmLibraryExtensions.GetCollectionTypeName(itemTypeReference.ODataFullName());
				}
				metadataUri = ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.CreateTypeMetadataUri(this.metadataDocumentUri, text);
				if (this.writingResponse && metadataUri == null)
				{
					throw new ODataException(Strings.ODataJsonLightMetadataUriBuilder_TypeNameMissingForTopLevelCollectionWhenWritingResponsePayload);
				}
				return metadataUri != null;
			}

			/// <summary>
			/// Creates the metadata URI for the service document.
			/// </summary>
			/// <param name="metadataUri">Returns the metadata URI for the service document.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A27 RID: 2599 RVA: 0x0002128D File Offset: 0x0001F48D
			internal override bool TryBuildServiceDocumentMetadataUri(out Uri metadataUri)
			{
				metadataUri = this.metadataDocumentUri.BaseUri;
				return true;
			}

			/// <summary>
			/// Gets the metadata URI type name based on the given property.
			/// </summary>
			/// <param name="property">The property.</param>
			/// <returns>The type name for the metadata URI.</returns>
			// Token: 0x06000A28 RID: 2600 RVA: 0x000212A0 File Offset: 0x0001F4A0
			private static string GetMetadataUriTypeNameForValue(ODataProperty property)
			{
				ODataValue odataValue = property.ODataValue;
				if (odataValue.IsNullValue)
				{
					return "Edm.Null";
				}
				SerializationTypeNameAnnotation annotation = odataValue.GetAnnotation<SerializationTypeNameAnnotation>();
				if (annotation != null && !string.IsNullOrEmpty(annotation.TypeName))
				{
					return annotation.TypeName;
				}
				ODataComplexValue odataComplexValue = odataValue as ODataComplexValue;
				if (odataComplexValue != null)
				{
					return odataComplexValue.TypeName;
				}
				ODataCollectionValue odataCollectionValue = odataValue as ODataCollectionValue;
				if (odataCollectionValue != null)
				{
					return odataCollectionValue.TypeName;
				}
				ODataPrimitiveValue odataPrimitiveValue = odataValue as ODataPrimitiveValue;
				if (odataPrimitiveValue == null)
				{
					throw new ODataException(Strings.ODataWriter_StreamPropertiesMustBePropertiesOfODataEntry(property.Name));
				}
				return EdmLibraryExtensions.GetPrimitiveTypeReference(odataPrimitiveValue.Value.GetType()).ODataFullName();
			}

			/// <summary>
			/// Gets the entity set name for the metadata Uri.
			/// </summary>
			/// <param name="entitySet">The entity set in question.</param>
			/// <param name="edmModel">The model instance.</param>
			/// <returns>Returns the entity set name for the metadata Uri.</returns>
			// Token: 0x06000A29 RID: 2601 RVA: 0x00021338 File Offset: 0x0001F538
			private static string GetEntitySetName(IEdmEntitySet entitySet, IEdmModel edmModel)
			{
				if (entitySet == null)
				{
					return null;
				}
				IEdmEntityContainer container = entitySet.Container;
				string text;
				if (edmModel.IsDefaultEntityContainer(container))
				{
					text = entitySet.Name;
				}
				else
				{
					text = string.Concat(new string[] { container.Namespace, ".", container.Name, ".", entitySet.Name });
				}
				return text;
			}

			/// <summary>
			/// Returns the fully qualified name of <paramref name="entityType" /> if it is a derived type of the <paramref name="entitySet" />;
			/// returns null if <paramref name="entityType" /> is the root type of <paramref name="entitySet" />.
			/// </summary>
			/// <param name="entitySet">The entity set in question.</param>
			/// <param name="entityType">The eneity type in question.</param>
			/// <returns>
			/// Returns the fully qualified name of <paramref name="entityType" /> if it is a derived type of the <paramref name="entitySet" />;
			/// returns null if <paramref name="entityType" /> is the root type of <paramref name="entitySet" />.
			/// </returns>
			// Token: 0x06000A2A RID: 2602 RVA: 0x000213A0 File Offset: 0x0001F5A0
			private static string GetTypecast(IEdmEntitySet entitySet, IEdmEntityType entityType)
			{
				if (entitySet == null || entityType == null)
				{
					return null;
				}
				IEdmEntityType elementType = EdmTypeWriterResolver.Instance.GetElementType(entitySet);
				if (elementType.IsEquivalentTo(entityType))
				{
					return null;
				}
				if (!elementType.IsAssignableFrom(entityType))
				{
					throw new ODataException(Strings.ODataJsonLightMetadataUriBuilder_ValidateDerivedType(elementType.FullName(), entityType.FullName()));
				}
				return entityType.ODataFullName();
			}

			/// <summary>
			/// Creates the metadata URI for a type.
			/// </summary>
			/// <param name="metadataDocumentUri">The non-null, absolute metadata document URI.</param>
			/// <param name="fullTypeName">The fully qualified type name to create the metadata URI for.</param>
			/// <returns>Returns the metadata URI for a value based on its type.</returns>
			// Token: 0x06000A2B RID: 2603 RVA: 0x000213F2 File Offset: 0x0001F5F2
			private static Uri CreateTypeMetadataUri(ODataMetadataDocumentUri metadataDocumentUri, string fullTypeName)
			{
				if (fullTypeName != null)
				{
					return new Uri(metadataDocumentUri.BaseUri, '#' + fullTypeName);
				}
				return null;
			}

			/// <summary>
			/// Creates the metadata URI for a feed or entry.
			/// </summary>
			/// <param name="metadataDocumentUri">The non-null, absolute metadata document URI.</param>
			/// <param name="model">The Edm model instance.</param>
			/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry or feed.</param>
			/// <param name="isEntry">true if the metadata URI is built for an entry, false if the metadata URI is built for a feed.</param>
			/// <param name="writingResponse">true if the metadata URI is for a response payload, false if the metadata URI is for a request payload.</param>
			/// <returns>Returns the metadata URI for the feed or entry.</returns>
			// Token: 0x06000A2C RID: 2604 RVA: 0x00021414 File Offset: 0x0001F614
			private static Uri CreateFeedOrEntryMetadataUri(ODataMetadataDocumentUri metadataDocumentUri, IEdmModel model, ODataFeedAndEntryTypeContext typeContext, bool isEntry, bool writingResponse)
			{
				string text = ((typeContext.EntitySetElementTypeName == typeContext.ExpectedEntityTypeName) ? null : typeContext.ExpectedEntityTypeName);
				return ODataJsonLightMetadataUriBuilder.DefaultMetadataUriBuilder.CreateEntityContainerElementMetadataUri(metadataDocumentUri, typeContext.EntitySetName, text, null, isEntry);
			}

			/// <summary>
			/// Creates the metadata URI for an entity set.
			/// </summary>
			/// <param name="metadataDocumentUri">The non-null, absolute metadata document URI.</param>
			/// <param name="entitySetName">The fully qualified entity set name for which to create the metadata URI.</param>
			/// <param name="typecast">The fully qualified entity type name of the entries in the result. This has to be an entity type derived
			///   from the result entity set's base type or null to use its base type.</param>
			/// <param name="navigationPropertyName">Navigation Property name to create a $link metadata uri to, if not null a $link uri will be created</param>
			/// <param name="appendItemSelector">true to append the '@Element" item selector at the end of the metadata URI; otherwise false.</param>
			/// <returns>The metadata URI for the <paramref name="entitySetName" />.</returns>
			// Token: 0x06000A2D RID: 2605 RVA: 0x00021450 File Offset: 0x0001F650
			private static Uri CreateEntityContainerElementMetadataUri(ODataMetadataDocumentUri metadataDocumentUri, string entitySetName, string typecast, string navigationPropertyName, bool appendItemSelector)
			{
				if (entitySetName == null)
				{
					return null;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append('#');
				stringBuilder.Append(entitySetName);
				if (typecast != null)
				{
					stringBuilder.Append('/');
					stringBuilder.Append(typecast);
				}
				if (navigationPropertyName != null)
				{
					stringBuilder.Append('/');
					stringBuilder.Append("$links");
					stringBuilder.Append('/');
					stringBuilder.Append(navigationPropertyName);
				}
				if (appendItemSelector)
				{
					stringBuilder.Append('/');
					stringBuilder.Append("@Element");
				}
				string selectClause = metadataDocumentUri.SelectClause;
				if (selectClause != null)
				{
					stringBuilder.Append('&');
					stringBuilder.Append("$select");
					stringBuilder.Append('=');
					stringBuilder.Append(selectClause);
				}
				return new Uri(metadataDocumentUri.BaseUri, stringBuilder.ToString());
			}

			/// <summary>
			/// The base metadata document uri and $select clause provided by the user.
			/// </summary>
			// Token: 0x040003BA RID: 954
			private readonly ODataMetadataDocumentUri metadataDocumentUri;

			/// <summary>
			/// The Edm model instance.
			/// </summary>
			// Token: 0x040003BB RID: 955
			private readonly IEdmModel model;

			/// <summary>
			/// if set to <c>true</c> indicates that a response is being written.
			/// </summary>
			// Token: 0x040003BC RID: 956
			private readonly bool writingResponse;
		}

		/// <summary>
		/// Metadata uri builder which never actually builds anything. Used for the case where 'nometadata' is explicitly requested in the media type.
		/// </summary>
		// Token: 0x0200016C RID: 364
		private sealed class NullMetadataUriBuilder : ODataJsonLightMetadataUriBuilder
		{
			/// <summary>
			/// Prevents a default instance of the <see cref="T:Microsoft.Data.OData.JsonLight.ODataJsonLightMetadataUriBuilder.NullMetadataUriBuilder" /> class from being created.
			/// </summary>
			// Token: 0x06000A2E RID: 2606 RVA: 0x00021510 File Offset: 0x0001F710
			private NullMetadataUriBuilder()
			{
			}

			/// <summary>
			/// Gets the base URI of the metadata document uri. May be null to indicate that there is no metadata document uri.
			/// </summary>
			// Token: 0x17000263 RID: 611
			// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00021518 File Offset: 0x0001F718
			internal override Uri BaseUri
			{
				get
				{
					return null;
				}
			}

			/// <summary>
			/// Creates the metadata URI for a feed based on the entity set the entries in the feed belong to.
			/// </summary>
			/// <param name="typeContext">The context object to answer basic questions regarding the type of the feed.</param>
			/// <param name="metadataUri">Returns the metadata URI for a feed based on the entity set the entries in the feed belong to.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A30 RID: 2608 RVA: 0x0002151B File Offset: 0x0001F71B
			internal override bool TryBuildFeedMetadataUri(ODataFeedAndEntryTypeContext typeContext, out Uri metadataUri)
			{
				metadataUri = null;
				return false;
			}

			/// <summary>
			/// Creates the metadata URI for an entry based on the entity set it belongs to.
			/// </summary>
			/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry.</param>
			/// <param name="metadataUri">Returns the metadata URI for an entry based on the entity set it belongs to.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A31 RID: 2609 RVA: 0x00021521 File Offset: 0x0001F721
			internal override bool TryBuildEntryMetadataUri(ODataFeedAndEntryTypeContext typeContext, out Uri metadataUri)
			{
				metadataUri = null;
				return false;
			}

			/// <summary>
			/// Creates the metadata URI for a property based on its value.
			/// </summary>
			/// <param name="property">The property to create the metadata URI for.</param>
			/// <param name="metadataUri">Returns the metadata URI for a property based on its owning type.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A32 RID: 2610 RVA: 0x00021527 File Offset: 0x0001F727
			internal override bool TryBuildMetadataUriForValue(ODataProperty property, out Uri metadataUri)
			{
				metadataUri = null;
				return false;
			}

			/// <summary>
			/// Creates the metadata URI for an entity reference link.
			/// </summary>
			/// <param name="serializationInfo">Serialization information to generate the metadata uri.</param>
			/// <param name="entitySet">The entity set of the declaring type of the navigation property</param>
			/// <param name="navigationProperty">The navigation property to create the metadata URI for.</param>
			/// <param name="metadataUri">Returns the metadata URI for an entity reference link or a collection of entity reference links.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A33 RID: 2611 RVA: 0x0002152D File Offset: 0x0001F72D
			internal override bool TryBuildEntityReferenceLinkMetadataUri(ODataEntityReferenceLinkSerializationInfo serializationInfo, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty, out Uri metadataUri)
			{
				metadataUri = null;
				return false;
			}

			/// <summary>
			/// Creates the metadata URI for a collection of entity reference links.
			/// </summary>
			/// <param name="serializationInfo">Serialization information to generate the metadata uri.</param>
			/// <param name="entitySet">The entity set of the declaring type of the navigation property</param>
			/// <param name="navigationProperty">The navigation property to create the metadata URI for.</param>
			/// <param name="metadataUri">Returns the metadata URI for an entity reference link or a collection of entity reference links.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A34 RID: 2612 RVA: 0x00021534 File Offset: 0x0001F734
			internal override bool TryBuildEntityReferenceLinksMetadataUri(ODataEntityReferenceLinksSerializationInfo serializationInfo, IEdmEntitySet entitySet, IEdmNavigationProperty navigationProperty, out Uri metadataUri)
			{
				metadataUri = null;
				return false;
			}

			/// <summary>
			/// Creates the metadata URI for an operation (function, action, service op) based on its function import.
			/// </summary>
			/// <param name="serializationInfo">Serialization information to generate the metadata uri.</param>
			/// <param name="itemTypeReference">The item type of the collection.</param>
			/// <param name="metadataUri">Returns the metadata URI for an operation (function, action, service op) based on its function import.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A35 RID: 2613 RVA: 0x0002153B File Offset: 0x0001F73B
			internal override bool TryBuildCollectionMetadataUri(ODataCollectionStartSerializationInfo serializationInfo, IEdmTypeReference itemTypeReference, out Uri metadataUri)
			{
				metadataUri = null;
				return false;
			}

			/// <summary>
			/// Creates the metadata URI for the service document.
			/// </summary>
			/// <param name="metadataUri">Returns the metadata URI for the service document.</param>
			/// <returns>true if we have successfully built the metadata URI; false otherwise.</returns>
			// Token: 0x06000A36 RID: 2614 RVA: 0x00021541 File Offset: 0x0001F741
			internal override bool TryBuildServiceDocumentMetadataUri(out Uri metadataUri)
			{
				metadataUri = null;
				return false;
			}

			/// <summary>
			/// Singleton instance of <see cref="T:Microsoft.Data.OData.JsonLight.ODataJsonLightMetadataUriBuilder.NullMetadataUriBuilder" />.
			/// </summary>
			// Token: 0x040003BD RID: 957
			internal static readonly ODataJsonLightMetadataUriBuilder.NullMetadataUriBuilder Instance = new ODataJsonLightMetadataUriBuilder.NullMetadataUriBuilder();
		}
	}
}
