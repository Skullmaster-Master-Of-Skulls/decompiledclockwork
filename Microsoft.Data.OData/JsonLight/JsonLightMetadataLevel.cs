using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Class responsible for logic that varies based on the JSON Light metadata level. 
	/// </summary>
	// Token: 0x0200010C RID: 268
	internal abstract class JsonLightMetadataLevel
	{
		/// <summary>
		/// Creates the appropriate metadata level based on the media type being written.
		/// </summary>
		/// <param name="mediaType">The full media type being written. This media type must have a type/subtype of "application/json" 
		/// and should not imply verbose json (by including "odata=verbose" as a parameter).</param>
		/// <param name="metadataDocumentUri">The metadata document uri from the writer settings.</param>
		/// <param name="model">The edm model.</param>
		/// <param name="writingResponse">true if we are writing a response, false otherwise.</param>
		/// <returns>The JSON Light metadata level being written.</returns>
		// Token: 0x0600073F RID: 1855 RVA: 0x00018CF4 File Offset: 0x00016EF4
		internal static JsonLightMetadataLevel Create(MediaType mediaType, Uri metadataDocumentUri, IEdmModel model, bool writingResponse)
		{
			if (writingResponse && mediaType.Parameters != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair in mediaType.Parameters)
				{
					if (HttpUtils.CompareMediaTypeParameterNames(keyValuePair.Key, "odata"))
					{
						if (string.Compare(keyValuePair.Value, "minimalmetadata", StringComparison.OrdinalIgnoreCase) == 0)
						{
							return new JsonMinimalMetadataLevel();
						}
						if (string.Compare(keyValuePair.Value, "fullmetadata", StringComparison.OrdinalIgnoreCase) == 0)
						{
							return new JsonFullMetadataLevel(metadataDocumentUri, model);
						}
						if (string.Compare(keyValuePair.Value, "nometadata", StringComparison.OrdinalIgnoreCase) == 0)
						{
							return new JsonNoMetadataLevel();
						}
					}
				}
			}
			return new JsonMinimalMetadataLevel();
		}

		/// <summary>
		/// Returns the oracle to use when determing the type name to write for entries and values.
		/// </summary>
		/// <param name="autoComputePayloadMetadataInJson">
		/// If true, the type name to write will vary based on the metadata level. 
		/// If false, the type name writing rules will always match minimal metadata, 
		/// regardless of the actual metadata level being written. 
		/// This is for backwards compatibility.
		/// </param>
		/// <returns>An oracle that can be queried to determine the type name to write.</returns>
		// Token: 0x06000740 RID: 1856
		internal abstract JsonLightTypeNameOracle GetTypeNameOracle(bool autoComputePayloadMetadataInJson);

		/// <summary>
		/// Indicates whether the "odata.metadata" URI should be written based on the current metadata level.
		/// </summary>
		/// <returns>true if the metadata URI should be written, false otherwise.</returns>
		// Token: 0x06000741 RID: 1857
		internal abstract bool ShouldWriteODataMetadataUri();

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
		// Token: 0x06000742 RID: 1858
		internal abstract ODataEntityMetadataBuilder CreateEntityMetadataBuilder(ODataEntry entry, IODataFeedAndEntryTypeContext typeContext, ODataFeedAndEntrySerializationInfo serializationInfo, IEdmEntityType actualEntityType, SelectedPropertiesNode selectedProperties, bool isResponse, bool? keyAsSegment);

		/// <summary>
		/// Injects the appropriate metadata builder based on the metadata level.
		/// </summary>
		/// <param name="entry">The entry to inject the builder.</param>
		/// <param name="builder">The metadata builder to inject.</param>
		// Token: 0x06000743 RID: 1859
		internal abstract void InjectMetadataBuilder(ODataEntry entry, ODataEntityMetadataBuilder builder);
	}
}
