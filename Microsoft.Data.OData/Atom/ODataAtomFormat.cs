using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// The ATOM OData format.
	/// </summary>
	// Token: 0x020000F9 RID: 249
	internal sealed class ODataAtomFormat : ODataFormat
	{
		/// <summary>
		/// The text representation - the name of the format.
		/// </summary>
		/// <returns>The name of the format.</returns>
		// Token: 0x0600065E RID: 1630 RVA: 0x00017154 File Offset: 0x00015354
		public override string ToString()
		{
			return "Atom";
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x0600065F RID: 1631 RVA: 0x0001715C File Offset: 0x0001535C
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataResponseMessage responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessage>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			Stream stream = ((ODataMessage)responseMessage).GetStream();
			return this.DetectPayloadKindImplementation(stream, true, true, detectionInfo);
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000660 RID: 1632 RVA: 0x00017198 File Offset: 0x00015398
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataRequestMessage requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessage>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			Stream stream = ((ODataMessage)requestMessage).GetStream();
			return this.DetectPayloadKindImplementation(stream, false, true, detectionInfo);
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
		// Token: 0x06000661 RID: 1633 RVA: 0x000171D4 File Offset: 0x000153D4
		internal override ODataInputContext CreateInputContext(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			Stream stream = message.GetStream();
			return new ODataAtomInputContext(this, stream, encoding, messageReaderSettings, version, readingResponse, true, model, urlResolver);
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
		// Token: 0x06000662 RID: 1634 RVA: 0x00017214 File Offset: 0x00015414
		internal override ODataOutputContext CreateOutputContext(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettings>(messageWriterSettings, "messageWriterSettings");
			Stream stream = message.GetStream();
			return new ODataAtomOutputContext(this, stream, encoding, messageWriterSettings, writingResponse, true, model, urlResolver);
		}

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000663 RID: 1635 RVA: 0x00017274 File Offset: 0x00015474
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataResponseMessageAsync responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessageAsync>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return ((ODataMessage)responseMessage).GetStreamAsync().FollowOnSuccessWith<Stream, IEnumerable<ODataPayloadKind>>((Task<Stream> streamTask) => this.DetectPayloadKindImplementation(streamTask.Result, true, false, detectionInfo));
		}

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000664 RID: 1636 RVA: 0x000172F0 File Offset: 0x000154F0
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataRequestMessageAsync requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessageAsync>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return ((ODataMessage)requestMessage).GetStreamAsync().FollowOnSuccessWith<Stream, IEnumerable<ODataPayloadKind>>((Task<Stream> streamTask) => this.DetectPayloadKindImplementation(streamTask.Result, false, false, detectionInfo));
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
		// Token: 0x06000665 RID: 1637 RVA: 0x00017394 File Offset: 0x00015594
		internal override Task<ODataInputContext> CreateInputContextAsync(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			return message.GetStreamAsync().FollowOnSuccessWith<Stream, ODataInputContext>((Task<Stream> streamTask) => new ODataAtomInputContext(this, streamTask.Result, encoding, messageReaderSettings, version, readingResponse, false, model, urlResolver));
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
		// Token: 0x06000666 RID: 1638 RVA: 0x0001744C File Offset: 0x0001564C
		internal override Task<ODataOutputContext> CreateOutputContextAsync(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettings>(messageWriterSettings, "messageWriterSettings");
			return message.GetStreamAsync().FollowOnSuccessWith<Stream, ODataOutputContext>((Task<Stream> streamTask) => new ODataAtomOutputContext(this, streamTask.Result, encoding, messageWriterSettings, writingResponse, false, model, urlResolver));
		}

		/// <summary>
		/// Detects the payload kind(s) from the message stream.
		/// </summary>
		/// <param name="messageStream">The message stream to read from for payload kind detection.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="synchronous">true if the input should be read synchronously; false if it should be read asynchronously.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>An enumerable of zero or more payload kinds depending on what payload kinds were detected.</returns>
		// Token: 0x06000667 RID: 1639 RVA: 0x000174C0 File Offset: 0x000156C0
		private IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(Stream messageStream, bool readingResponse, bool synchronous, ODataPayloadKindDetectionInfo detectionInfo)
		{
			IEnumerable<ODataPayloadKind> enumerable;
			using (ODataAtomInputContext odataAtomInputContext = new ODataAtomInputContext(this, messageStream, detectionInfo.GetEncoding(), detectionInfo.MessageReaderSettings, ODataVersion.V3, readingResponse, synchronous, detectionInfo.Model, null))
			{
				enumerable = odataAtomInputContext.DetectPayloadKind(detectionInfo);
			}
			return enumerable;
		}
	}
}
