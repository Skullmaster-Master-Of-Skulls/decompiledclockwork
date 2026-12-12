using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Atom;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// The metadata OData format.
	/// </summary>
	// Token: 0x020001D0 RID: 464
	internal sealed class ODataMetadataFormat : ODataFormat
	{
		/// <summary>
		/// The text representation - the name of the format.
		/// </summary>
		/// <returns>The name of the format.</returns>
		// Token: 0x06000E78 RID: 3704 RVA: 0x00033262 File Offset: 0x00031462
		public override string ToString()
		{
			return "Metadata";
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000E79 RID: 3705 RVA: 0x0003326C File Offset: 0x0003146C
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataResponseMessage responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessage>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			Stream stream = ((ODataMessage)responseMessage).GetStream();
			return ODataMetadataFormat.DetectPayloadKindImplementation(stream, detectionInfo);
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000E7A RID: 3706 RVA: 0x000332A2 File Offset: 0x000314A2
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataRequestMessage requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessage>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return Enumerable.Empty<ODataPayloadKind>();
		}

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
		// Token: 0x06000E7B RID: 3707 RVA: 0x000332C0 File Offset: 0x000314C0
		internal override ODataInputContext CreateInputContext(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			Stream stream = message.GetStream();
			return new ODataMetadataInputContext(this, stream, encoding, messageReaderSettings, version, readingResponse, true, model, urlResolver);
		}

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
		// Token: 0x06000E7C RID: 3708 RVA: 0x00033300 File Offset: 0x00031500
		internal override ODataOutputContext CreateOutputContext(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettings>(messageWriterSettings, "messageWriterSettings");
			Stream stream = message.GetStream();
			return new ODataMetadataOutputContext(this, stream, encoding, messageWriterSettings, writingResponse, true, model, urlResolver);
		}

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000E7D RID: 3709 RVA: 0x00033358 File Offset: 0x00031558
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataResponseMessageAsync responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessageAsync>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return ((ODataMessage)responseMessage).GetStreamAsync().FollowOnSuccessWith<Stream, IEnumerable<ODataPayloadKind>>((Task<Stream> streamTask) => ODataMetadataFormat.DetectPayloadKindImplementation(streamTask.Result, detectionInfo));
		}

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000E7E RID: 3710 RVA: 0x000333A9 File Offset: 0x000315A9
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataRequestMessageAsync requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessageAsync>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return TaskUtils.GetCompletedTask<IEnumerable<ODataPayloadKind>>(Enumerable.Empty<ODataPayloadKind>());
		}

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
		// Token: 0x06000E7F RID: 3711 RVA: 0x000333CB File Offset: 0x000315CB
		internal override Task<ODataInputContext> CreateInputContextAsync(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataMetadataFormat_CreateInputContextAsync));
		}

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
		// Token: 0x06000E80 RID: 3712 RVA: 0x000333F5 File Offset: 0x000315F5
		internal override Task<ODataOutputContext> CreateOutputContextAsync(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettings>(messageWriterSettings, "messageWriterSettings");
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataMetadataFormat_CreateOutputContextAsync));
		}

		/// <summary>
		/// Detects the payload kind(s) from the message stream.
		/// </summary>
		/// <param name="messageStream">The message stream to read from for payload kind detection.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>An enumerable of zero or one payload kinds depending on whether the metadata payload kind was detected or not.</returns>
		// Token: 0x06000E81 RID: 3713 RVA: 0x00033420 File Offset: 0x00031620
		private static IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(Stream messageStream, ODataPayloadKindDetectionInfo detectionInfo)
		{
			try
			{
				using (XmlReader xmlReader = ODataAtomReaderUtils.CreateXmlReader(messageStream, detectionInfo.GetEncoding(), detectionInfo.MessageReaderSettings))
				{
					string namespaceURI;
					if (xmlReader.TryReadToNextElement() && string.CompareOrdinal("Edmx", xmlReader.LocalName) == 0 && (namespaceURI = xmlReader.NamespaceURI) != null && (namespaceURI == "http://schemas.microsoft.com/ado/2007/06/edmx" || namespaceURI == "http://schemas.microsoft.com/ado/2008/10/edmx" || namespaceURI == "http://schemas.microsoft.com/ado/2009/11/edmx"))
					{
						return new ODataPayloadKind[] { ODataPayloadKind.MetadataDocument };
					}
				}
			}
			catch (XmlException)
			{
			}
			return Enumerable.Empty<ODataPayloadKind>();
		}
	}
}
