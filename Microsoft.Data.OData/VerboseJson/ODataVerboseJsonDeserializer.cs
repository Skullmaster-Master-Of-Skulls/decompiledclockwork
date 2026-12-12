using System;
using System.Diagnostics;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// Base class for all OData Verbose JSON deserializers.
	/// </summary>
	// Token: 0x020001B8 RID: 440
	internal abstract class ODataVerboseJsonDeserializer : ODataDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonInputContext">The JSON input context to read from.</param>
		// Token: 0x06000DAB RID: 3499 RVA: 0x0002F861 File Offset: 0x0002DA61
		protected ODataVerboseJsonDeserializer(ODataVerboseJsonInputContext jsonInputContext)
			: base(jsonInputContext)
		{
			this.jsonInputContext = jsonInputContext;
		}

		/// <summary>
		/// Returns the <see cref="T:Microsoft.Data.OData.Json.BufferingJsonReader" /> which is to be used to read the content of the message.
		/// </summary>
		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0002F871 File Offset: 0x0002DA71
		internal BufferingJsonReader JsonReader
		{
			get
			{
				return this.jsonInputContext.JsonReader;
			}
		}

		/// <summary>
		/// The Verbose Json input context to use for reading.
		/// </summary>
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0002F87E File Offset: 0x0002DA7E
		protected ODataVerboseJsonInputContext VerboseJsonInputContext
		{
			get
			{
				return this.jsonInputContext;
			}
		}

		/// <summary>
		/// Read the start of the top-level data wrapper in JSON responses.
		/// </summary>
		/// <param name="isReadingNestedPayload">true if we are deserializing a nested payload, e.g. an entry, a feed or a collection within a parameters payload.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: The reader is positioned on the first node of the payload (this can be the first node or the value of the 'd' property node)
		/// </remarks>
		// Token: 0x06000DAE RID: 3502 RVA: 0x0002F886 File Offset: 0x0002DA86
		internal void ReadPayloadStart(bool isReadingNestedPayload)
		{
			this.ReadPayloadStart(isReadingNestedPayload, true);
		}

		/// <summary>
		/// Read the start of the top-level data wrapper in JSON responses.
		/// </summary>
		/// <param name="isReadingNestedPayload">true if we are deserializing a nested payload, e.g. an entry, a feed or a collection within a parameters payload.</param>
		/// <param name="expectResponseWrapper">true if the response "d" wrapper should be in the payload, false otherwise.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: The reader is positioned on the first node of the payload (this can be the first node or the value of the 'd' property node)
		/// </remarks>
		// Token: 0x06000DAF RID: 3503 RVA: 0x0002F890 File Offset: 0x0002DA90
		internal void ReadPayloadStart(bool isReadingNestedPayload, bool expectResponseWrapper)
		{
			if (!isReadingNestedPayload)
			{
				this.JsonReader.Read();
			}
			if (base.ReadingResponse && expectResponseWrapper)
			{
				this.JsonReader.ReadStartObject();
				while (this.JsonReader.NodeType == JsonNodeType.Property)
				{
					string text = this.JsonReader.ReadPropertyName();
					if (string.CompareOrdinal("d", text) == 0)
					{
						break;
					}
					this.JsonReader.SkipValue();
				}
				if (this.JsonReader.NodeType == JsonNodeType.EndObject)
				{
					throw new ODataException(Strings.ODataJsonDeserializer_DataWrapperPropertyNotFound);
				}
			}
		}

		/// <summary>
		/// Reads the end of the top-level data wrapper in JSON responses.
		/// </summary>
		/// <param name="isReadingNestedPayload">true if we are deserializing a nested payload, e.g. an entry, a feed or a collection within a parameters payload.</param>
		/// <remarks>
		/// Pre-Condition:  any node:                when reading response or a nested payload, will fail if find anything else then EndObject.
		///                 JsonNodeType.EndOfInput: otherwise
		/// Post-Condition: JsonNodeType.EndOfInput
		/// </remarks>
		// Token: 0x06000DB0 RID: 3504 RVA: 0x0002F90F File Offset: 0x0002DB0F
		internal void ReadPayloadEnd(bool isReadingNestedPayload)
		{
			this.ReadPayloadEnd(isReadingNestedPayload, true);
		}

		/// <summary>
		/// Reads the end of the top-level data wrapper in JSON responses.
		/// </summary>
		/// <param name="isReadingNestedPayload">true if we are deserializing a nested payload, e.g. an entry, a feed or a collection within a parameters payload.</param>
		/// <param name="expectResponseWrapper">true if the response "d" wrapper should be in the payload, false otherwise.</param>
		/// <remarks>
		/// Pre-Condition:  any node:                when reading response or a nested payload, will fail if find anything else then EndObject.
		///                 JsonNodeType.EndOfInput: otherwise
		/// Post-Condition: JsonNodeType.EndOfInput
		/// </remarks>
		// Token: 0x06000DB1 RID: 3505 RVA: 0x0002F91C File Offset: 0x0002DB1C
		internal void ReadPayloadEnd(bool isReadingNestedPayload, bool expectResponseWrapper)
		{
			if (base.ReadingResponse && expectResponseWrapper)
			{
				while (this.JsonReader.NodeType == JsonNodeType.Property)
				{
					string text = this.JsonReader.ReadPropertyName();
					if (string.CompareOrdinal("d", text) == 0)
					{
						throw new ODataException(Strings.ODataJsonDeserializer_DataWrapperMultipleProperties);
					}
					this.JsonReader.SkipValue();
				}
				this.JsonReader.ReadEndObject();
			}
		}

		/// <summary>
		/// Given a URI from the payload, this method will try to make it absolute, or fail otherwise.
		/// </summary>
		/// <param name="uriFromPayload">The URI string from the payload to process.</param>
		/// <returns>An absolute URI to report.</returns>
		// Token: 0x06000DB2 RID: 3506 RVA: 0x0002F97E File Offset: 0x0002DB7E
		internal Uri ProcessUriFromPayload(string uriFromPayload)
		{
			return this.ProcessUriFromPayload(uriFromPayload, true);
		}

		/// <summary>
		/// Given a URI from the payload, this method will try to make it absolute, or fail otherwise.
		/// </summary>
		/// <param name="uriFromPayload">The URI string from the payload to process.</param>
		/// <param name="requireAbsoluteUri">true if the payload URI needs to be translated into an absolute URI; otherwise false.</param>
		/// <returns>An absolute URI to report.</returns>
		// Token: 0x06000DB3 RID: 3507 RVA: 0x0002F988 File Offset: 0x0002DB88
		internal Uri ProcessUriFromPayload(string uriFromPayload, bool requireAbsoluteUri)
		{
			Uri uri = new Uri(uriFromPayload, UriKind.RelativeOrAbsolute);
			Uri uri2 = this.VerboseJsonInputContext.ResolveUri(base.MessageReaderSettings.BaseUri, uri);
			if (uri2 != null)
			{
				return uri2;
			}
			if (!uri.IsAbsoluteUri)
			{
				if (base.MessageReaderSettings.BaseUri != null)
				{
					uri = UriUtils.UriToAbsoluteUri(base.MessageReaderSettings.BaseUri, uri);
				}
				else if (requireAbsoluteUri)
				{
					throw new ODataException(Strings.ODataJsonDeserializer_RelativeUriUsedWithoutBaseUriSpecified(uriFromPayload));
				}
			}
			return uri;
		}

		/// <summary>
		/// Asserts that the JSON reader is positioned on one of the specified node types.
		/// </summary>
		/// <param name="allowedNodeTypes">The node types which should appear at this point.</param>
		// Token: 0x06000DB4 RID: 3508 RVA: 0x0002F9FF File Offset: 0x0002DBFF
		[Conditional("DEBUG")]
		internal void AssertJsonCondition(params JsonNodeType[] allowedNodeTypes)
		{
		}

		/// <summary>The JSON input context to use for reading.</summary>
		// Token: 0x04000493 RID: 1171
		private readonly ODataVerboseJsonInputContext jsonInputContext;
	}
}
