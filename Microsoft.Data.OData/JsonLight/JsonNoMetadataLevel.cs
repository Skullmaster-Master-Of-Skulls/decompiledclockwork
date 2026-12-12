using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Class responsible for logic specific to the JSON Light no metadata level (indicated by "odata=nometadata" in the media type).
	/// </summary>
	/// <remarks>
	/// The general rule-of-thumb for no-metadata payloads is that they omit any "odata.*" annotations, 
	/// except for odata.nextlink and odata.count, since the client would get a inaccurate representation of the data available if they were left out.
	/// </remarks>
	// Token: 0x02000112 RID: 274
	internal sealed class JsonNoMetadataLevel : JsonLightMetadataLevel
	{
		/// <summary>
		/// Returns the oracle to use when determing the type name to write for entries and values.
		/// </summary>
		/// <param name="autoComputePayloadMetadataInJson">
		/// If true, the type name to write according to full metadata rules. 
		/// If false, the type name writing according to minimal metadata rules.
		/// This is for backwards compatibility.
		/// </param>
		/// <returns>An oracle that can be queried to determine the type name to write.</returns>
		// Token: 0x06000759 RID: 1881 RVA: 0x00019077 File Offset: 0x00017277
		internal override JsonLightTypeNameOracle GetTypeNameOracle(bool autoComputePayloadMetadataInJson)
		{
			if (autoComputePayloadMetadataInJson)
			{
				return new JsonNoMetadataTypeNameOracle();
			}
			return new JsonMinimalMetadataTypeNameOracle();
		}

		/// <summary>
		/// Indicates whether the "odata.metadata" URI should be written based on the current metadata level.
		/// </summary>
		/// <returns>true if the metadata URI should be written, false otherwise.</returns>
		// Token: 0x0600075A RID: 1882 RVA: 0x00019087 File Offset: 0x00017287
		internal override bool ShouldWriteODataMetadataUri()
		{
			return false;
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
		// Token: 0x0600075B RID: 1883 RVA: 0x0001908A File Offset: 0x0001728A
		internal override ODataEntityMetadataBuilder CreateEntityMetadataBuilder(ODataEntry entry, IODataFeedAndEntryTypeContext typeContext, ODataFeedAndEntrySerializationInfo serializationInfo, IEdmEntityType actualEntityType, SelectedPropertiesNode selectedProperties, bool isResponse, bool? keyAsSegment)
		{
			return ODataEntityMetadataBuilder.Null;
		}

		/// <summary>
		/// Injects the appropriate metadata builder based on the metadata level.
		/// </summary>
		/// <param name="entry">The entry to inject the builder.</param>
		/// <param name="builder">The metadata builder to inject.</param>
		// Token: 0x0600075C RID: 1884 RVA: 0x00019091 File Offset: 0x00017291
		internal override void InjectMetadataBuilder(ODataEntry entry, ODataEntityMetadataBuilder builder)
		{
			entry.MetadataBuilder = builder;
		}
	}
}
