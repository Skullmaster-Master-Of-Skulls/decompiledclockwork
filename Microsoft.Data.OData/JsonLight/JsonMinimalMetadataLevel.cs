using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Evaluation;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Class responsible for logic specific to the JSON Light minimal metadata level (indicated by "odata=minimalmetadata" in the media type, or lack of an "odata" parameter in a v3 and above request).
	/// </summary>
	/// <remarks>
	/// The general rule-of-thumb for minimal-metadata payloads is that they include all "odata.*" annotations that can't be computed client-side, assuming the client has the server model available
	/// as well as the ability to compute missing payload metadata based on the standard conventions.
	/// </remarks>
	// Token: 0x02000110 RID: 272
	internal sealed class JsonMinimalMetadataLevel : JsonLightMetadataLevel
	{
		/// <summary>
		/// Returns the oracle to use when determing the type name to write for entries and values.
		/// </summary>
		/// <param name="autoComputePayloadMetadataInJson">Not used in this implementation of the abstract method.</param>
		/// <returns>An oracle that can be queried to determine the type name to write.</returns>
		// Token: 0x06000751 RID: 1873 RVA: 0x00018FBC File Offset: 0x000171BC
		internal override JsonLightTypeNameOracle GetTypeNameOracle(bool autoComputePayloadMetadataInJson)
		{
			return new JsonMinimalMetadataTypeNameOracle();
		}

		/// <summary>
		/// Indicates whether the "odata.metadata" URI should be written based on the current metadata level.
		/// </summary>
		/// <returns>true if the metadata URI should be written, false otherwise.</returns>
		// Token: 0x06000752 RID: 1874 RVA: 0x00018FC3 File Offset: 0x000171C3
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
		// Token: 0x06000753 RID: 1875 RVA: 0x00018FC6 File Offset: 0x000171C6
		internal override ODataEntityMetadataBuilder CreateEntityMetadataBuilder(ODataEntry entry, IODataFeedAndEntryTypeContext typeContext, ODataFeedAndEntrySerializationInfo serializationInfo, IEdmEntityType actualEntityType, SelectedPropertiesNode selectedProperties, bool isResponse, bool? keyAsSegment)
		{
			return null;
		}

		/// <summary>
		/// Injects the appropriate metadata builder based on the metadata level.
		/// </summary>
		/// <param name="entry">The entry to inject the builder.</param>
		/// <param name="builder">The metadata builder to inject.</param>
		// Token: 0x06000754 RID: 1876 RVA: 0x00018FC9 File Offset: 0x000171C9
		internal override void InjectMetadataBuilder(ODataEntry entry, ODataEntityMetadataBuilder builder)
		{
		}
	}
}
