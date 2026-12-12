using System;
using System.Collections.Generic;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Base class for all OData JsonLight serializers.
	/// </summary>
	// Token: 0x02000145 RID: 325
	internal class ODataJsonLightSerializer : ODataSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightOutputContext">The output context to write to.</param>
		// Token: 0x060008B8 RID: 2232 RVA: 0x0001C0A8 File Offset: 0x0001A2A8
		internal ODataJsonLightSerializer(ODataJsonLightOutputContext jsonLightOutputContext)
			: base(jsonLightOutputContext)
		{
			this.jsonLightOutputContext = jsonLightOutputContext;
			this.instanceAnnotationWriter = new SimpleLazy<JsonLightInstanceAnnotationWriter>(() => new JsonLightInstanceAnnotationWriter(new ODataJsonLightValueSerializer(jsonLightOutputContext), jsonLightOutputContext.TypeNameOracle));
		}

		/// <summary>
		/// Returns the <see cref="T:Microsoft.Data.OData.JsonLight.ODataJsonLightOutputContext" /> which is to be used to write the content of the message.
		/// </summary>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x0001C0F8 File Offset: 0x0001A2F8
		internal ODataJsonLightOutputContext JsonLightOutputContext
		{
			get
			{
				return this.jsonLightOutputContext;
			}
		}

		/// <summary>
		/// Returns the <see cref="P:Microsoft.Data.OData.JsonLight.ODataJsonLightSerializer.JsonWriter" /> which is to be used to write the content of the message.
		/// </summary>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x0001C100 File Offset: 0x0001A300
		internal IJsonWriter JsonWriter
		{
			get
			{
				return this.jsonLightOutputContext.JsonWriter;
			}
		}

		/// <summary>
		/// Instance annotation writer.
		/// </summary>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0001C10D File Offset: 0x0001A30D
		internal JsonLightInstanceAnnotationWriter InstanceAnnotationWriter
		{
			get
			{
				return this.instanceAnnotationWriter.Value;
			}
		}

		/// <summary>
		/// Writes the start of the entire JSON payload.
		/// </summary>
		// Token: 0x060008BC RID: 2236 RVA: 0x0001C11A File Offset: 0x0001A31A
		internal void WritePayloadStart()
		{
			ODataJsonWriterUtils.StartJsonPaddingIfRequired(this.JsonWriter, base.MessageWriterSettings);
		}

		/// <summary>
		/// Writes the end of the entire JSON payload.
		/// </summary>
		// Token: 0x060008BD RID: 2237 RVA: 0x0001C12D File Offset: 0x0001A32D
		internal void WritePayloadEnd()
		{
			ODataJsonWriterUtils.EndJsonPaddingIfRequired(this.JsonWriter, base.MessageWriterSettings);
		}

		/// <summary>
		/// Writes the metadata URI property and the specified value into the payload.
		/// </summary>
		/// <param name="metadataUri">The metadata URI to write.</param>
		// Token: 0x060008BE RID: 2238 RVA: 0x0001C140 File Offset: 0x0001A340
		internal void WriteMetadataUriProperty(Uri metadataUri)
		{
			this.JsonWriter.WriteName("odata.metadata");
			this.JsonWriter.WritePrimitiveValue(metadataUri.AbsoluteUri, base.Version);
			this.allowRelativeUri = true;
		}

		/// <summary>
		/// Helper method to write the data wrapper around a JSON payload.
		/// </summary>
		/// <param name="payloadWriterAction">The action that writes the actual JSON payload that is being wrapped.</param>
		// Token: 0x060008BF RID: 2239 RVA: 0x0001C170 File Offset: 0x0001A370
		internal void WriteTopLevelPayload(Action payloadWriterAction)
		{
			this.WritePayloadStart();
			payloadWriterAction();
			this.WritePayloadEnd();
		}

		/// <summary>
		/// Write a top-level error message.
		/// </summary>
		/// <param name="error">The error instance to write.</param>
		/// <param name="includeDebugInformation">A flag indicating whether error details should be written (in debug mode only) or not.</param>
		// Token: 0x060008C0 RID: 2240 RVA: 0x0001C1E8 File Offset: 0x0001A3E8
		internal void WriteTopLevelError(ODataError error, bool includeDebugInformation)
		{
			this.WriteTopLevelPayload(delegate
			{
				ODataJsonWriterUtils.WriteError(this.JsonLightOutputContext.JsonWriter, new Action<IEnumerable<ODataInstanceAnnotation>>(this.InstanceAnnotationWriter.WriteInstanceAnnotations), error, includeDebugInformation, this.MessageWriterSettings.MessageQuotas.MaxNestingDepth, true);
			});
		}

		/// <summary>
		/// Returns the string representation of the URI
		/// </summary>
		/// <param name="uri">The uri to process.</param>
		/// <returns>Returns the string representation of the URI.</returns>
		// Token: 0x060008C1 RID: 2241 RVA: 0x0001C224 File Offset: 0x0001A424
		internal string UriToString(Uri uri)
		{
			ODataMetadataDocumentUri metadataDocumentUri = this.jsonLightOutputContext.MessageWriterSettings.MetadataDocumentUri;
			Uri uri2 = ((metadataDocumentUri == null) ? null : metadataDocumentUri.BaseUri);
			Uri uri3;
			if (this.jsonLightOutputContext.UrlResolver != null)
			{
				uri3 = this.jsonLightOutputContext.UrlResolver.ResolveUrl(uri2, uri);
				if (uri3 != null)
				{
					return UriUtilsCommon.UriToString(uri3);
				}
			}
			uri3 = uri;
			if (!uri3.IsAbsoluteUri)
			{
				if (!this.allowRelativeUri)
				{
					if (uri2 == null)
					{
						throw new ODataException(Strings.ODataJsonLightSerializer_RelativeUriUsedWithoutMetadataDocumentUriOrMetadata(UriUtilsCommon.UriToString(uri3)));
					}
					uri3 = UriUtils.UriToAbsoluteUri(uri2, uri);
				}
				else
				{
					uri3 = UriUtils.EnsureEscapedRelativeUri(uri3);
				}
			}
			return UriUtilsCommon.UriToString(uri3);
		}

		/// <summary>
		/// The JsonLight output context to write to.
		/// </summary>
		// Token: 0x0400034F RID: 847
		private readonly ODataJsonLightOutputContext jsonLightOutputContext;

		/// <summary>
		/// Instance annotation writer.
		/// </summary>
		// Token: 0x04000350 RID: 848
		private readonly SimpleLazy<JsonLightInstanceAnnotationWriter> instanceAnnotationWriter;

		/// <summary>
		/// Set to true when odata.metadata is writen; set to false otherwise.
		/// When value is false, all URIs writen to the payload must be absolute.
		/// </summary>
		// Token: 0x04000351 RID: 849
		private bool allowRelativeUri;
	}
}
