using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// The $batch OData format.
	/// </summary>
	// Token: 0x020001CF RID: 463
	internal sealed class ODataBatchFormat : ODataFormat
	{
		/// <summary>
		/// The text representation - the name of the format.
		/// </summary>
		/// <returns>The name of the format.</returns>
		// Token: 0x06000E6C RID: 3692 RVA: 0x00032EB8 File Offset: 0x000310B8
		public override string ToString()
		{
			return "Batch";
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000E6D RID: 3693 RVA: 0x00032EBF File Offset: 0x000310BF
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataResponseMessage responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessage>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return ODataBatchFormat.DetectPayloadKindImplementation(detectionInfo.ContentType);
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000E6E RID: 3694 RVA: 0x00032EE2 File Offset: 0x000310E2
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataRequestMessage requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessage>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return ODataBatchFormat.DetectPayloadKindImplementation(detectionInfo.ContentType);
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
		// Token: 0x06000E6F RID: 3695 RVA: 0x00032F08 File Offset: 0x00031108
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
		// Token: 0x06000E70 RID: 3696 RVA: 0x00032F48 File Offset: 0x00031148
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
		// Token: 0x06000E71 RID: 3697 RVA: 0x00032FA0 File Offset: 0x000311A0
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataResponseMessageAsync responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessageAsync>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return TaskUtils.GetTaskForSynchronousOperation<IEnumerable<ODataPayloadKind>>(() => ODataBatchFormat.DetectPayloadKindImplementation(detectionInfo.ContentType));
		}

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000E72 RID: 3698 RVA: 0x00033000 File Offset: 0x00031200
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataRequestMessageAsync requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessageAsync>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			return TaskUtils.GetTaskForSynchronousOperation<IEnumerable<ODataPayloadKind>>(() => ODataBatchFormat.DetectPayloadKindImplementation(detectionInfo.ContentType));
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
		// Token: 0x06000E73 RID: 3699 RVA: 0x0003309C File Offset: 0x0003129C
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
		// Token: 0x06000E74 RID: 3700 RVA: 0x0003315C File Offset: 0x0003135C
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
		// Token: 0x06000E75 RID: 3701 RVA: 0x000331E4 File Offset: 0x000313E4
		private static IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(MediaType contentType)
		{
			if (HttpUtils.CompareMediaTypeNames("multipart", contentType.TypeName) && HttpUtils.CompareMediaTypeNames("mixed", contentType.SubTypeName) && contentType.Parameters != null)
			{
				if (contentType.Parameters.Any<KeyValuePair<string, string>>((KeyValuePair<string, string> kvp) => HttpUtils.CompareMediaTypeParameterNames("boundary", kvp.Key)))
				{
					return new ODataPayloadKind[] { ODataPayloadKind.Batch };
				}
			}
			return Enumerable.Empty<ODataPayloadKind>();
		}
	}
}
