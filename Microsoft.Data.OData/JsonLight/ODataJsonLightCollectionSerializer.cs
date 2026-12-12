using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight serializer for collections.
	/// </summary>
	// Token: 0x02000184 RID: 388
	internal sealed class ODataJsonLightCollectionSerializer : ODataJsonLightValueSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightOutputContext">The output context to write to.</param>
		/// <param name="writingTopLevelCollection">true when writing a top-level collection that requires the 'value' wrapper object; otherwise false.</param>
		// Token: 0x06000AEC RID: 2796 RVA: 0x0002490F File Offset: 0x00022B0F
		internal ODataJsonLightCollectionSerializer(ODataJsonLightOutputContext jsonLightOutputContext, bool writingTopLevelCollection)
			: base(jsonLightOutputContext)
		{
			this.writingTopLevelCollection = writingTopLevelCollection;
			this.metadataUriBuilder = jsonLightOutputContext.CreateMetadataUriBuilder();
		}

		/// <summary>
		/// Writes the start of a collection.
		/// </summary>
		/// <param name="collectionStart">The collection start to write.</param>
		/// <param name="itemTypeReference">The item type of the collection or null if no metadata is available.</param>
		// Token: 0x06000AED RID: 2797 RVA: 0x0002492C File Offset: 0x00022B2C
		internal void WriteCollectionStart(ODataCollectionStart collectionStart, IEdmTypeReference itemTypeReference)
		{
			if (this.writingTopLevelCollection)
			{
				base.JsonWriter.StartObjectScope();
				Uri uri;
				if (this.metadataUriBuilder.TryBuildCollectionMetadataUri(collectionStart.SerializationInfo, itemTypeReference, out uri))
				{
					base.WriteMetadataUriProperty(uri);
				}
				base.JsonWriter.WriteValuePropertyName();
			}
			base.JsonWriter.StartArrayScope();
		}

		/// <summary>
		/// Writes the end of a collection.
		/// </summary>
		// Token: 0x06000AEE RID: 2798 RVA: 0x0002497F File Offset: 0x00022B7F
		internal void WriteCollectionEnd()
		{
			base.JsonWriter.EndArrayScope();
			if (this.writingTopLevelCollection)
			{
				base.JsonWriter.EndObjectScope();
			}
		}

		/// <summary>true when writing a top-level collection that requires the 'value' wrapper object; otherwise false.</summary>
		// Token: 0x04000404 RID: 1028
		private readonly bool writingTopLevelCollection;

		/// <summary>The metadata uri builder to use.</summary>
		// Token: 0x04000405 RID: 1029
		private readonly ODataJsonLightMetadataUriBuilder metadataUriBuilder;
	}
}
