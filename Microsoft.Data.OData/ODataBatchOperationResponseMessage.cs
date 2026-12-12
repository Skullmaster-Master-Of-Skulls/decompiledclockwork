using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Message representing an operation in a batch response.
	/// </summary>
	// Token: 0x02000264 RID: 612
	public sealed class ODataBatchOperationResponseMessage : IODataResponseMessageAsync, IODataResponseMessage, IODataUrlResolver
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="contentStreamCreatorFunc">A function to retrieve the content stream for this batch operation message.</param>
		/// <param name="headers">The headers of the batch operation message.</param>
		/// <param name="operationListener">Listener interface to be notified of part changes.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs written to the payload.</param>
		/// <param name="writing">true if the request message is being written; false when it is read.</param>
		// Token: 0x06001435 RID: 5173 RVA: 0x0004BC04 File Offset: 0x00049E04
		private ODataBatchOperationResponseMessage(Func<Stream> contentStreamCreatorFunc, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener, IODataUrlResolver urlResolver, bool writing)
		{
			this.message = new ODataBatchOperationMessage(contentStreamCreatorFunc, headers, operationListener, urlResolver, writing);
		}

		/// <summary>Gets or sets the result status code of the response message.</summary>
		/// <returns>The result status code of the response message.</returns>
		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001436 RID: 5174 RVA: 0x0004BC1E File Offset: 0x00049E1E
		// (set) Token: 0x06001437 RID: 5175 RVA: 0x0004BC26 File Offset: 0x00049E26
		public int StatusCode
		{
			get
			{
				return this.statusCode;
			}
			set
			{
				this.message.VerifyNotCompleted();
				this.statusCode = value;
			}
		}

		/// <summary>Gets an enumerable over all the headers for this message.</summary>
		/// <returns>An enumerable over all the headers for this message.</returns>
		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x0004BC3A File Offset: 0x00049E3A
		public IEnumerable<KeyValuePair<string, string>> Headers
		{
			get
			{
				return this.message.Headers;
			}
		}

		/// <summary>
		/// Returns the actual operation message which is being wrapped.
		/// </summary>
		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x0004BC47 File Offset: 0x00049E47
		internal ODataBatchOperationMessage OperationMessage
		{
			get
			{
				return this.message;
			}
		}

		/// <summary>Returns a value of an HTTP header of this operation.</summary>
		/// <returns>The value of the HTTP header, or null if no such header was present on the message.</returns>
		/// <param name="headerName">The name of the header to get.</param>
		// Token: 0x0600143A RID: 5178 RVA: 0x0004BC4F File Offset: 0x00049E4F
		public string GetHeader(string headerName)
		{
			return this.message.GetHeader(headerName);
		}

		/// <summary>Sets the value of an HTTP header of this operation.</summary>
		/// <param name="headerName">The name of the header to set.</param>
		/// <param name="headerValue">The value of the HTTP header or null if the header should be removed.</param>
		// Token: 0x0600143B RID: 5179 RVA: 0x0004BC5D File Offset: 0x00049E5D
		public void SetHeader(string headerName, string headerValue)
		{
			this.message.SetHeader(headerName, headerValue);
		}

		/// <summary>Gets the stream backing for this message.</summary>
		/// <returns>The stream backing for this message.</returns>
		// Token: 0x0600143C RID: 5180 RVA: 0x0004BC6C File Offset: 0x00049E6C
		public Stream GetStream()
		{
			return this.message.GetStream();
		}

		/// <summary>Asynchronously get the stream backing for this message.</summary>
		/// <returns>The stream backing for this message.</returns>
		// Token: 0x0600143D RID: 5181 RVA: 0x0004BC79 File Offset: 0x00049E79
		public Task<Stream> GetStreamAsync()
		{
			return this.message.GetStreamAsync();
		}

		/// <summary> Method to implement a custom URL resolution scheme. This method returns null if not custom resolution is desired. If the method returns a non-null URL that value will be used without further validation. </summary>
		/// <returns> A <see cref="T:System.Uri" /> instance that reflects the custom resolution of the method arguments into a URL or null if no custom resolution is desired; in that case the default resolution is used. </returns>
		/// <param name="baseUri">The (optional) base URI to use for the resolution.</param>
		/// <param name="payloadUri">The URI read from the payload.</param>
		// Token: 0x0600143E RID: 5182 RVA: 0x0004BC86 File Offset: 0x00049E86
		Uri IODataUrlResolver.ResolveUrl(Uri baseUri, Uri payloadUri)
		{
			return this.message.ResolveUrl(baseUri, payloadUri);
		}

		/// <summary>
		/// Creates an operation response message that can be used to write the operation content to.
		/// </summary>
		/// <param name="outputStream">The output stream underlying the operation message.</param>
		/// <param name="operationListener">The operation listener.</param>
		/// <param name="urlResolver">The (optional) URL resolver for the message to create.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataBatchOperationResponseMessage" /> that can be used to write the operation content.</returns>
		// Token: 0x0600143F RID: 5183 RVA: 0x0004BCB0 File Offset: 0x00049EB0
		internal static ODataBatchOperationResponseMessage CreateWriteMessage(Stream outputStream, IODataBatchOperationListener operationListener, IODataUrlResolver urlResolver)
		{
			Func<Stream> func = () => ODataBatchUtils.CreateBatchOperationWriteStream(outputStream, operationListener);
			return new ODataBatchOperationResponseMessage(func, null, operationListener, urlResolver, true);
		}

		/// <summary>
		/// Creates an operation response message that can be used to read the operation content from.
		/// </summary>
		/// <param name="batchReaderStream">The batch stream underyling the operation response message.</param>
		/// <param name="statusCode">The status code to use for the operation response message.</param>
		/// <param name="headers">The headers to use for the operation response message.</param>
		/// <param name="operationListener">The operation listener.</param>
		/// <param name="urlResolver">The (optional) URL resolver for the message to create.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataBatchOperationResponseMessage" /> that can be used to read the operation content.</returns>
		// Token: 0x06001440 RID: 5184 RVA: 0x0004BD10 File Offset: 0x00049F10
		internal static ODataBatchOperationResponseMessage CreateReadMessage(ODataBatchReaderStream batchReaderStream, int statusCode, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener, IODataUrlResolver urlResolver)
		{
			Func<Stream> func = () => ODataBatchUtils.CreateBatchOperationReadStream(batchReaderStream, headers, operationListener);
			return new ODataBatchOperationResponseMessage(func, headers, operationListener, urlResolver, false)
			{
				statusCode = statusCode
			};
		}

		/// <summary>
		/// The actual implementation of the message.
		/// We don't derive from this class since we want the actual implementation to remain internal
		/// while this class is public.
		/// </summary>
		// Token: 0x0400072B RID: 1835
		private readonly ODataBatchOperationMessage message;

		/// <summary>The result status code of the response message.</summary>
		// Token: 0x0400072C RID: 1836
		private int statusCode;
	}
}
