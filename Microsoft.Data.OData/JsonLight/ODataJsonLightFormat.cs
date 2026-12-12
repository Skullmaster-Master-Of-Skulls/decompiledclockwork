using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// The JsonLight OData format.
	/// </summary>
	// Token: 0x02000192 RID: 402
	internal sealed class ODataJsonLightFormat : ODataFormat
	{
		/// <summary>
		/// The text representation - the name of the format.
		/// </summary>
		/// <returns>The name of the format.</returns>
		// Token: 0x06000B96 RID: 2966 RVA: 0x00028F17 File Offset: 0x00027117
		public override string ToString()
		{
			return "JsonLight";
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000B97 RID: 2967 RVA: 0x00028F20 File Offset: 0x00027120
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataResponseMessage responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessage>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			ODataMessage odataMessage = (ODataMessage)responseMessage;
			Stream stream = odataMessage.GetStream();
			return this.DetectPayloadKindImplementation(stream, odataMessage, true, detectionInfo);
		}

		/// <summary>
		/// Detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>The set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s that are supported with the specified payload.</returns>
		// Token: 0x06000B98 RID: 2968 RVA: 0x00028F5C File Offset: 0x0002715C
		internal override IEnumerable<ODataPayloadKind> DetectPayloadKind(IODataRequestMessage requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessage>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			ODataMessage odataMessage = (ODataMessage)requestMessage;
			Stream stream = odataMessage.GetStream();
			return this.DetectPayloadKindImplementation(stream, odataMessage, false, detectionInfo);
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
		// Token: 0x06000B99 RID: 2969 RVA: 0x00028F98 File Offset: 0x00027198
		internal override ODataInputContext CreateInputContext(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			Stream stream = message.GetStream();
			return new ODataJsonLightInputContext(this, stream, contentType, encoding, messageReaderSettings, version, readingResponse, true, model, urlResolver, (ODataJsonLightPayloadKindDetectionState)payloadKindDetectionFormatState);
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
		// Token: 0x06000B9A RID: 2970 RVA: 0x00028FE0 File Offset: 0x000271E0
		internal override ODataOutputContext CreateOutputContext(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettings>(messageWriterSettings, "messageWriterSettings");
			Stream stream = message.GetStream();
			return new ODataJsonLightOutputContext(this, stream, mediaType, encoding, messageWriterSettings, writingResponse, true, model, urlResolver);
		}

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="responseMessage">The response message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000B9B RID: 2971 RVA: 0x00029048 File Offset: 0x00027248
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataResponseMessageAsync responseMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessageAsync>(responseMessage, "responseMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			ODataMessage message = (ODataMessage)responseMessage;
			return message.GetStreamAsync().FollowOnSuccessWithTask<Stream, IEnumerable<ODataPayloadKind>>((Task<Stream> streamTask) => this.DetectPayloadKindImplementationAsync(streamTask.Result, message, true, detectionInfo));
		}

		/// <summary>
		/// Asynchronously detects the payload kinds supported by this format for the specified message payload.
		/// </summary>
		/// <param name="requestMessage">The request message with the payload stream.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task that when completed returns the set of <see cref="T:Microsoft.Data.OData.ODataPayloadKind" />s 
		/// that are supported with the specified payload.</returns>
		// Token: 0x06000B9C RID: 2972 RVA: 0x000290D4 File Offset: 0x000272D4
		internal override Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(IODataRequestMessageAsync requestMessage, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessageAsync>(requestMessage, "requestMessage");
			ExceptionUtils.CheckArgumentNotNull<ODataPayloadKindDetectionInfo>(detectionInfo, "detectionInfo");
			ODataMessage message = (ODataMessage)requestMessage;
			return message.GetStreamAsync().FollowOnSuccessWithTask<Stream, IEnumerable<ODataPayloadKind>>((Task<Stream> streamTask) => this.DetectPayloadKindImplementationAsync(streamTask.Result, message, false, detectionInfo));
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
		// Token: 0x06000B9D RID: 2973 RVA: 0x00029194 File Offset: 0x00027394
		internal override Task<ODataInputContext> CreateInputContextAsync(ODataPayloadKind readerPayloadKind, ODataMessage message, MediaType contentType, Encoding encoding, ODataMessageReaderSettings messageReaderSettings, ODataVersion version, bool readingResponse, IEdmModel model, IODataUrlResolver urlResolver, object payloadKindDetectionFormatState)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReaderSettings>(messageReaderSettings, "messageReaderSettings");
			return message.GetStreamAsync().FollowOnSuccessWith<Stream, ODataInputContext>((Task<Stream> streamTask) => new ODataJsonLightInputContext(this, streamTask.Result, contentType, encoding, messageReaderSettings, version, readingResponse, false, model, urlResolver, (ODataJsonLightPayloadKindDetectionState)payloadKindDetectionFormatState));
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
		// Token: 0x06000B9E RID: 2974 RVA: 0x0002926C File Offset: 0x0002746C
		internal override Task<ODataOutputContext> CreateOutputContextAsync(ODataMessage message, MediaType mediaType, Encoding encoding, ODataMessageWriterSettings messageWriterSettings, bool writingResponse, IEdmModel model, IODataUrlResolver urlResolver)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessage>(message, "message");
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriterSettings>(messageWriterSettings, "messageWriterSettings");
			return message.GetStreamAsync().FollowOnSuccessWith<Stream, ODataOutputContext>((Task<Stream> streamTask) => new ODataJsonLightOutputContext(this, streamTask.Result, mediaType, encoding, messageWriterSettings, writingResponse, false, model, urlResolver));
		}

		/// <summary>
		/// Detects the payload kind(s) from the message stream.
		/// </summary>
		/// <param name="messageStream">The message stream to read from for payload kind detection.</param>
		/// <param name="message">The message being read.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>An enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06000B9F RID: 2975 RVA: 0x000292E8 File Offset: 0x000274E8
		private IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(Stream messageStream, ODataMessage message, bool readingResponse, ODataPayloadKindDetectionInfo detectionInfo)
		{
			IEnumerable<ODataPayloadKind> enumerable;
			using (ODataJsonLightInputContext odataJsonLightInputContext = new ODataJsonLightInputContext(this, messageStream, detectionInfo.ContentType, detectionInfo.GetEncoding(), detectionInfo.MessageReaderSettings, ODataVersion.V3, readingResponse, true, detectionInfo.Model, null, null))
			{
				enumerable = odataJsonLightInputContext.DetectPayloadKind(detectionInfo);
			}
			return enumerable;
		}

		/// <summary>
		/// Detects the payload kind(s) from the message stream.
		/// </summary>
		/// <param name="messageStream">The message stream to read from for payload kind detection.</param>
		/// <param name="message">The message being read.</param>
		/// <param name="readingResponse">true if reading a response message; otherwise false.</param>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>An enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06000BA0 RID: 2976 RVA: 0x0002935C File Offset: 0x0002755C
		private Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindImplementationAsync(Stream messageStream, ODataMessage message, bool readingResponse, ODataPayloadKindDetectionInfo detectionInfo)
		{
			ODataJsonLightInputContext jsonLightInputContext = new ODataJsonLightInputContext(this, messageStream, detectionInfo.ContentType, detectionInfo.GetEncoding(), detectionInfo.MessageReaderSettings, ODataVersion.V3, readingResponse, false, detectionInfo.Model, null, null);
			return jsonLightInputContext.DetectPayloadKindAsync(detectionInfo).FollowAlwaysWith<IEnumerable<ODataPayloadKind>>(delegate(Task<IEnumerable<ODataPayloadKind>> t)
			{
				jsonLightInputContext.Dispose();
			});
		}
	}
}
