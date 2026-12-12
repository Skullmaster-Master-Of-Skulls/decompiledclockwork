using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Class responsible for logic specific to the JSON Light full metadata level (indicated by "odata=fullmetadata" in the media type).
	/// </summary>
	/// <remarks>
	/// The general rule-of-thumb for full-metadata payloads is that they include all "odata.*" annotations that would be included in minimal metadata mode,
	/// plus any "odata.*" annotations that could be computed client-side if we the client had a model.
	/// </remarks>
	// Token: 0x0200010D RID: 269
	internal sealed class JsonFullMetadataLevel : JsonLightMetadataLevel
	{
		/// <summary>
		/// Constructs a new <see cref="T:Microsoft.Data.OData.JsonLight.JsonFullMetadataLevel" />.
		/// </summary>
		/// <param name="metadataDocumentUri">The metadata document uri from the writer settings.</param>
		/// <param name="model">The Edm model.</param>
		// Token: 0x06000745 RID: 1861 RVA: 0x00018DC4 File Offset: 0x00016FC4
		internal JsonFullMetadataLevel(Uri metadataDocumentUri, IEdmModel model)
		{
			this.metadataDocumentUri = metadataDocumentUri;
			this.model = model;
		}

		/// <summary>
		/// Returns the metadata document URI which has been validated to be non-null.
		/// </summary>
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x00018DDA File Offset: 0x00016FDA
		private Uri NonNullMetadataDocumentUri
		{
			get
			{
				if (this.metadataDocumentUri == null)
				{
					throw new ODataException(Strings.ODataJsonLightOutputContext_MetadataDocumentUriMissing);
				}
				return this.metadataDocumentUri;
			}
		}

		/// <summary>
		/// Returns the oracle to use when determing the type name to write for entries and values.
		/// </summary>
		/// <param name="autoComputePayloadMetadataInJson">
		/// If true, the type name to write according to full metadata rules. 
		/// If false, the type name writing according to minimal metadata rules.
		/// This is for backwards compatibility.
		/// </param>
		/// <returns>An oracle that can be queried to determine the type name to write.</returns>
		// Token: 0x06000747 RID: 1863 RVA: 0x00018DFB File Offset: 0x00016FFB
		internal override JsonLightTypeNameOracle GetTypeNameOracle(bool autoComputePayloadMetadataInJson)
		{
			if (autoComputePayloadMetadataInJson)
			{
				return new JsonFullMetadataTypeNameOracle();
			}
			return new JsonMinimalMetadataTypeNameOracle();
		}

		/// <summary>
		/// Indicates whether the "odata.metadata" URI should be written based on the current metadata level.
		/// </summary>
		/// <returns>true if the metadata URI should be written, false otherwise.</returns>
		// Token: 0x06000748 RID: 1864 RVA: 0x00018E0B File Offset: 0x0001700B
		internal override bool ShouldWriteODataMetadataUri()
		{
			return true;
		}

		/// <summary>
		/// Creates the metadata builder for the given entry. If such a builder is set, asking for payload
		/// metadata properties (like EditLink) of the entry may return a value computed by convention, 
		/// depending on the metadata level and whether the user manually set an edit link or not.
		/// </summary>
		/// <param name="entry">The entry to create the metadata builder for.</param>
		/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry or feed.</param>
		/// <param name="serializationInfo">The serialization info for the entry.</param>
		/// <param name="actualEntityType">The entity type of the entry.</param>
		/// <param name="selectedProperties">The selected properties of this scope.</param>
		/// <param name="isResponse">true if the entity metadata builder to create should be for a response payload; false for a request.</param>
		/// <param name="keyAsSegment">true if keys should go in seperate segments in auto-generated URIs, false if they should go in parentheses.
		/// A null value means the user hasn't specified a preference and we should look for an annotation in the entity container, if available.</param>
		/// <returns>The created metadata builder.</returns>
		// Token: 0x06000749 RID: 1865 RVA: 0x00018E10 File Offset: 0x00017010
		internal override ODataEntityMetadataBuilder CreateEntityMetadataBuilder(ODataEntry entry, IODataFeedAndEntryTypeContext typeContext, ODataFeedAndEntrySerializationInfo serializationInfo, IEdmEntityType actualEntityType, SelectedPropertiesNode selectedProperties, bool isResponse, bool? keyAsSegment)
		{
			IODataMetadataContext iodataMetadataContext = new ODataMetadataContext(isResponse, this.model, this.NonNullMetadataDocumentUri);
			UrlConvention urlConvention = UrlConvention.ForUserSettingAndTypeContext(keyAsSegment, typeContext);
			ODataConventionalUriBuilder odataConventionalUriBuilder = new ODataConventionalUriBuilder(iodataMetadataContext.ServiceBaseUri, urlConvention);
			IODataEntryMetadataContext iodataEntryMetadataContext = ODataEntryMetadataContext.Create(entry, typeContext, serializationInfo, actualEntityType, iodataMetadataContext, selectedProperties);
			return new ODataConventionalEntityMetadataBuilder(iodataEntryMetadataContext, iodataMetadataContext, odataConventionalUriBuilder);
		}

		/// <summary>
		/// Injects the appropriate metadata builder based on the metadata level.
		/// </summary>
		/// <param name="entry">The entry to inject the builder.</param>
		/// <param name="builder">The metadata builder to inject.</param>
		// Token: 0x0600074A RID: 1866 RVA: 0x00018E60 File Offset: 0x00017060
		internal override void InjectMetadataBuilder(ODataEntry entry, ODataEntityMetadataBuilder builder)
		{
			entry.MetadataBuilder = builder;
			ODataStreamReferenceValue nonComputedMediaResource = entry.NonComputedMediaResource;
			if (nonComputedMediaResource != null)
			{
				nonComputedMediaResource.SetMetadataBuilder(builder, null);
			}
			if (entry.NonComputedProperties != null)
			{
				foreach (ODataProperty odataProperty in entry.NonComputedProperties)
				{
					ODataStreamReferenceValue odataStreamReferenceValue = odataProperty.ODataValue as ODataStreamReferenceValue;
					if (odataStreamReferenceValue != null)
					{
						odataStreamReferenceValue.SetMetadataBuilder(builder, odataProperty.Name);
					}
				}
			}
			IEnumerable<ODataOperation> enumerable = ODataUtilsInternal.ConcatEnumerables<ODataOperation>(entry.NonComputedActions, entry.NonComputedFunctions);
			if (enumerable != null)
			{
				foreach (ODataOperation odataOperation in enumerable)
				{
					odataOperation.SetMetadataBuilder(builder, this.NonNullMetadataDocumentUri);
				}
			}
		}

		/// <summary>
		/// The Edm model.
		/// </summary>
		// Token: 0x040002C2 RID: 706
		private readonly IEdmModel model;

		/// <summary>
		/// The metadata document uri from the writer settings.
		/// </summary>
		// Token: 0x040002C3 RID: 707
		private readonly Uri metadataDocumentUri;
	}
}
