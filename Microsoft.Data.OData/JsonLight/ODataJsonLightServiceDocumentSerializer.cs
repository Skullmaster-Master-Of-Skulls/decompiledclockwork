using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight serializer for service documents.
	/// </summary>
	// Token: 0x020001A3 RID: 419
	internal sealed class ODataJsonLightServiceDocumentSerializer : ODataJsonLightSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightOutputContext">The output context to write to.</param>
		// Token: 0x06000CC2 RID: 3266 RVA: 0x0002C6AF File Offset: 0x0002A8AF
		internal ODataJsonLightServiceDocumentSerializer(ODataJsonLightOutputContext jsonLightOutputContext)
			: base(jsonLightOutputContext)
		{
			this.metadataUriBuilder = jsonLightOutputContext.CreateMetadataUriBuilder();
		}

		/// <summary>
		/// Writes a service document in JsonLight format.
		/// </summary>
		/// <param name="defaultWorkspace">The default workspace to write in the service document.</param>
		// Token: 0x06000CC3 RID: 3267 RVA: 0x0002C834 File Offset: 0x0002AA34
		internal void WriteServiceDocument(ODataWorkspace defaultWorkspace)
		{
			IEnumerable<ODataResourceCollectionInfo> collections = defaultWorkspace.Collections;
			base.WriteTopLevelPayload(delegate
			{
				this.JsonWriter.StartObjectScope();
				Uri uri;
				if (this.metadataUriBuilder.TryBuildServiceDocumentMetadataUri(out uri))
				{
					this.WriteMetadataUriProperty(uri);
				}
				this.JsonWriter.WriteValuePropertyName();
				this.JsonWriter.StartArrayScope();
				if (collections != null)
				{
					foreach (ODataResourceCollectionInfo odataResourceCollectionInfo in collections)
					{
						ValidationUtils.ValidateResourceCollectionInfo(odataResourceCollectionInfo);
						if (string.IsNullOrEmpty(odataResourceCollectionInfo.Name))
						{
							throw new ODataException(Strings.ODataJsonLightServiceDocumentSerializer_ResourceCollectionMustSpecifyName);
						}
						this.JsonWriter.StartObjectScope();
						this.JsonWriter.WriteName("name");
						this.JsonWriter.WriteValue(odataResourceCollectionInfo.Name);
						this.JsonWriter.WriteName("url");
						this.JsonWriter.WriteValue(this.UriToString(odataResourceCollectionInfo.Url));
						this.JsonWriter.EndObjectScope();
					}
				}
				this.JsonWriter.EndArrayScope();
				this.JsonWriter.EndObjectScope();
			});
		}

		/// <summary>The metadata uri builder to use.</summary>
		// Token: 0x04000450 RID: 1104
		private readonly ODataJsonLightMetadataUriBuilder metadataUriBuilder;
	}
}
