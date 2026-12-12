using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// The RAW OData format.
	/// </summary>
	// Token: 0x020001EB RID: 491
	internal sealed class ODataRawValueFormat : ODataFormat
	{
		/// <summary>
		/// The text representation - the name of the format.
		/// </summary>
		/// <returns>The name of the format.</returns>
		// Token: 0x06000F20 RID: 3872 RVA: 0x000366DD File Offset: 0x000348DD
		public override string ToString()
		{
			return "RawValue";
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000F21 RID: 3873 RVA: 0x000366E4 File Offset: 0x000348E4
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataResponseMessage responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessage>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return ODataRawValueFormat.DetectPayloadKindImplementation(detectionInfo.ContentType);
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000F22 RID: 3874 RVA: 0x00036707 File Offset: 0x00034907
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataRequestMessage requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessage>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return ODataRawValueFormat.DetectPayloadKindImplementation(detectionInfo.ContentType);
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
		// Token: 0x06000F23 RID: 3875 RVA: 0x0003672C File Offset: 0x0003492C
		internal override ODataInputContext CreateInputContext(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			Stream stream = message.GetStream();
			return new ODataRawInputContext(this, stream, encoding, messageReaderSettings, version, readingResponse, true, model, urlResolver, readerPayloadKind);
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
		// Token: 0x06000F24 RID: 3876 RVA: 0x0003676C File Offset: 0x0003496C
		internal override ODataOutputContext CreateOutputContext(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettings>(messageWriterSettings, "messageWriterSettings");
			Stream stream = message.GetStream();
			return new ODataRawOutputContext(this, stream, encoding, messageWriterSettings, writingResponse, true, model, urlResolver);
		}

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000F25 RID: 3877 RVA: 0x000367C4 File Offset: 0x000349C4
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataResponseMessageAsync responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessageAsync>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return TaskUtils.GetTaskForSynchronousOperation<IEnumerable<ODataPayloadKind>>(() => ODataRawValueFormat.DetectPayloadKindImplementation(detectionInfo.ContentType));
		}

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000F26 RID: 3878 RVA: 0x00036824 File Offset: 0x00034A24
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataRequestMessageAsync requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessageAsync>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return TaskUtils.GetTaskForSynchronousOperation<IEnumerable<ODataPayloadKind>>(() => ODataRawValueFormat.DetectPayloadKindImplementation(detectionInfo.ContentType));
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
		// Token: 0x06000F27 RID: 3879 RVA: 0x000368C0 File Offset: 0x00034AC0
		internal override Task<ODataInputContext> CreateInputContextAsync(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			return message.GetStreamAsync().FollowOnSuccessWith<Stream, ODataInputContext>((Task<Stream> streamTask) => new ODataRawInputContext(this, streamTask.Result, encoding, messageReaderSettings, version, readingResponse, false, model, urlResolver, readerPayloadKind));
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
		// Token: 0x06000F28 RID: 3880 RVA: 0x00036980 File Offset: 0x00034B80
		internal override Task<ODataOutputContext> CreateOutputContextAsync(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettings>(messageWriterSettings, "messageWriterSettings");
			return message.GetStreamAsync().FollowOnSuccessWith<Stream, ODataOutputContext>((Task<Stream> streamTask) => new ODataRawOutputContext(this, streamTask.Result, encoding, messageWriterSettings, writingResponse, false, model, urlResolver));
		}

		/// <summary>
		/// Detects the payload kind(s) from the message stream.
		/// </summary>
		/// <param name="contentType">The content type of the message.</param>
		/// <returns>An enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06000F29 RID: 3881 RVA: 0x000369F4 File Offset: 0x00034BF4
		private static IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(MediaType contentType)
		{
			if (HttpUtils.CompareMediaTypeNames("text", contentType.TypeName) && HttpUtils.CompareMediaTypeNames("text/plain", contentType.SubTypeName))
			{
				return new ODataPayloadKind[] { ODataPayloadKind.Value };
			}
			return new ODataPayloadKind[] { ODataPayloadKind.BinaryValue };
		}
	}
}
