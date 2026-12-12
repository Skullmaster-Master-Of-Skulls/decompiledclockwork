using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Atom;
using Microsoft.Data.OData.JsonLight;
using Microsoft.Data.OData.VerboseJson;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Representation of an OData format.
	/// </summary>
	// Token: 0x020000F8 RID: 248
	public abstract class ODataFormat
	{
		/// <summary>Specifies the ATOM format; we also use this for all Xml based formats (if ATOM can't be used).</summary>
		/// <returns>The ATOM format.</returns>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x000170E4 File Offset: 0x000152E4
		public static ODataFormat Atom
		{
			get
			{
				return ODataFormat.atomFormat;
			}
		}

		/// <summary>Gets the verbose JSON format.</summary>
		/// <returns>The verbose JSON format.</returns>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x000170EB File Offset: 0x000152EB
		public static ODataFormat VerboseJson
		{
			get
			{
				return ODataFormat.verboseJsonFormat;
			}
		}

		/// <summary>Specifies the JSON format.</summary>
		/// <returns>The JSON format.</returns>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x000170F2 File Offset: 0x000152F2
		public static ODataFormat Json
		{
			get
			{
				return ODataFormat.jsonLightFormat;
			}
		}

		/// <summary>Specifies the RAW format; used for raw values.</summary>
		/// <returns>The RAW format.</returns>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x000170F9 File Offset: 0x000152F9
		public static ODataFormat RawValue
		{
			get
			{
				return ODataFormat.rawValueFormat;
			}
		}

		/// <summary>Gets the batch format instance.</summary>
		/// <returns>The batch format instance.</returns>
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00017100 File Offset: 0x00015300
		public static ODataFormat Batch
		{
			get
			{
				return ODataFormat.batchFormat;
			}
		}

		/// <summary>Gets the metadata format instance.</summary>
		/// <returns>The metadata format instance.</returns>
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x00017107 File Offset: 0x00015307
		public static ODataFormat Metadata
		{
			get
			{
				return ODataFormat.metadataFormat;
			}
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000654 RID: 1620
		internal abstract IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataResponseMessage responseMessage, ODataPayloadKindDetectionInfo detectionInfo);

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000655 RID: 1621
		internal abstract IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataRequestMessage requestMessage, ODataPayloadKindDetectionInfo detectionInfo);

		/// <summary>
		/// Creates an instance of the input context for this format.
		/// </summary>
		/// <param name="readerPayloadKind">The <see cref="T:Microsoft.Data.OData.ODataPayloadKind" /> to read.</param>
		/// <param name="message">The message to use.</param>
		/// <param name="contentType">The content type of the message to read.</param>
		/// <param name="encoding">The encoding to use.</param>
		/// <param name="messageReaderSettings">Configuration settings of the OData reader.</param>
		/// <param name="version">The OData protocol version to be used for reading the payload.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs read from the payload.</param>
		/// <param name="payloadKindDetectionFormatState">Format specific state stored during payload kind detection
		/// using the <see cref="M:Microsoft.Data.OData.ODataPayloadKindDetectionInfo.SetPayloadKindDetectionFormatState(System.Object)" />.</param>
		/// <returns>The newly created input context.</returns>
		// Token: 0x06000656 RID: 1622
		internal abstract ODataInputContext CreateInputContext(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState);

		/// <summary>
		/// Creates an instance of the output context for this format.
		/// </summary>
		/// <param name="message">The message to use.</param>
		/// <param name="mediaType">The specific media type being written.</param>
		/// <param name="encoding">The encoding to use.</param>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="writingResponse">true if writing a response message; otherwise false.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs written to the payload.</param>
		/// <returns>The newly created output context.</returns>
		// Token: 0x06000657 RID: 1623
		internal abstract ODataOutputContext CreateOutputContext(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver);

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000658 RID: 1624
		internal abstract Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataResponseMessageAsync responseMessage, ODataPayloadKindDetectionInfo detectionInfo);

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000659 RID: 1625
		internal abstract Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataRequestMessageAsync requestMessage, ODataPayloadKindDetectionInfo detectionInfo);

		/// <summary>
		/// Asynchronously creates an instance of the input context for this format.
		/// </summary>
		/// <param name="readerPayloadKind">The <see cref="T:Microsoft.Data.OData.ODataPayloadKind" /> to read.</param>
		/// <param name="message">The message to use.</param>
		/// <param name="contentType">The content type of the message to read.</param>
		/// <param name="encoding">The encoding to use.</param>
		/// <param name="messageReaderSettings">Configuration settings of the OData reader.</param>
		/// <param name="version">The OData protocol version to be used for reading the payload.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs read from the payload.</param>
		/// <param name="payloadKindDetectionFormatState">Format specific state stored during payload kind detection
		/// using the <see cref="M:Microsoft.Data.OData.ODataPayloadKindDetectionInfo.SetPayloadKindDetectionFormatState(System.Object)" />.</param>
		/// <returns>Task which when completed returned the newly created input context.</returns>
		// Token: 0x0600065A RID: 1626
		internal abstract Task<ODataInputContext> CreateInputContextAsync(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState);

		/// <summary>
		/// Creates an instance of the output context for this format.
		/// </summary>
		/// <param name="message">The message to use.</param>
		/// <param name="mediaType">The specific media type being written.</param>
		/// <param name="encoding">The encoding to use.</param>
		/// <param name="messageWriterSettings">Configuration settings of the OData writer.</param>
		/// <param name="writingResponse">true if writing a response message; otherwise false.</param>
		/// <param name="model">The model to use.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs written to the payload.</param>
		/// <returns>Task which represents the pending create operation.</returns>
		// Token: 0x0600065B RID: 1627
		internal abstract Task<ODataOutputContext> CreateOutputContextAsync(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver);

		/// <summary>The ATOM format instance.</summary>
		// Token: 0x04000283 RID: 643
		private static ODataAtomFormat atomFormat = new ODataAtomFormat();

		/// <summary>The verbose JSON format instance.</summary>
		// Token: 0x04000284 RID: 644
		private static ODataVerboseJsonFormat verboseJsonFormat = new ODataVerboseJsonFormat();

		/// <summary>The JSON Light format instance.</summary>
		// Token: 0x04000285 RID: 645
		private static ODataJsonLightFormat jsonLightFormat = new ODataJsonLightFormat();

		/// <summary>The RAW format instance.</summary>
		// Token: 0x04000286 RID: 646
		private static ODataRawValueFormat rawValueFormat = new ODataRawValueFormat();

		/// <summary>The batch format instance.</summary>
		// Token: 0x04000287 RID: 647
		private static ODataBatchFormat batchFormat = new ODataBatchFormat();

		/// <summary>The metadata format instance.</summary>
		// Token: 0x04000288 RID: 648
		private static ODataMetadataFormat metadataFormat = new ODataMetadataFormat();
	}
}
