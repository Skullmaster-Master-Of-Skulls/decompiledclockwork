using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Message representing an operation in a batch request.
	/// </summary>
	// Token: 0x02000266 RID: 614
	public sealed class ODataBatchOperationRequestMessage : IODataRequestMessageAsync, IODataRequestMessage, IODataUrlResolver
	{
		/// <summary>
		/// Constructor. Creates a request message for an operation of a batch request.
		/// </summary>
		/// <param name="contentStreamCreatorFunc">A function to create the content stream.</param>
		/// <param name="method">The HTTP method used for this request message.</param>
		/// <param name="requestUrl">The request Url for this request message.</param>
		/// <param name="headers">The headers for the this request message.</param>
		/// <param name="operationListener">Listener interface to be notified of operation changes.</param>
		/// <param name="urlResolver">The optional URL resolver to perform custom URL resolution for URLs written to the payload.</param>
		/// <param name="writing">true if the request message is being written; false when it is read.</param>
		// Token: 0x06001442 RID: 5186 RVA: 0x0004BD63 File Offset: 0x00049F63
		private ODataBatchOperationRequestMessage(Func<Stream> contentStreamCreatorFunc, string method, Uri requestUrl, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener, IODataUrlResolver urlResolver, bool writing)
		{
			this.Method = method;
			this.Url = requestUrl;
			this.message = new ODataBatchOperationMessage(contentStreamCreatorFunc, headers, operationListener, urlResolver, writing);
		}

		/// <summary>Gets an enumerable over all the headers for this message.</summary>
		/// <returns>An enumerable over all the headers for this message.</returns>
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x0004BD8D File Offset: 0x00049F8D
		public IEnumerable<KeyValuePair<string, string>> Headers
		{
			get
			{
				return this.message.Headers;
			}
		}

		/// <summary>Gets or sets the request URL for this request message.</summary>
		/// <returns>The request URL for this request message.</returns>
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x0004BD9A File Offset: 0x00049F9A
		// (set) Token: 0x06001445 RID: 5189 RVA: 0x0004BDA2 File Offset: 0x00049FA2
		public Uri Url { get; set; }

		/// <summary>Gets or Sets the HTTP method used for this request message.</summary>
		/// <returns>The HTTP method used for this request message.</returns>
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x0004BDAB File Offset: 0x00049FAB
		// (set) Token: 0x06001447 RID: 5191 RVA: 0x0004BDB3 File Offset: 0x00049FB3
		public string Method { get; set; }

		/// <summary>
		/// Returns the actual operation message which is being wrapped.
		/// </summary>
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x0004BDBC File Offset: 0x00049FBC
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
		// Token: 0x06001449 RID: 5193 RVA: 0x0004BDC4 File Offset: 0x00049FC4
		public string GetHeader(string headerName)
		{
			return this.message.GetHeader(headerName);
		}

		/// <summary>Sets the value of an HTTP header of this operation.</summary>
		/// <param name="headerName">The name of the header to set.</param>
		/// <param name="headerValue">The value of the HTTP header or 'null' if the header should be removed.</param>
		// Token: 0x0600144A RID: 5194 RVA: 0x0004BDD2 File Offset: 0x00049FD2
		public void SetHeader(string headerName, string headerValue)
		{
			this.message.SetHeader(headerName, headerValue);
		}

		/// <summary>Gets the stream backing for this message.</summary>
		/// <returns>The stream backing for this message.</returns>
		// Token: 0x0600144B RID: 5195 RVA: 0x0004BDE1 File Offset: 0x00049FE1
		public Stream GetStream()
		{
			return this.message.GetStream();
		}

		/// <summary>Asynchronously get the stream backing for this message.</summary>
		/// <returns>The stream backing for this message.</returns>
		// Token: 0x0600144C RID: 5196 RVA: 0x0004BDEE File Offset: 0x00049FEE
		public Task<Stream> GetStreamAsync()
		{
			return this.message.GetStreamAsync();
		}

		/// <summary>Implements a custom URL resolution scheme.</summary>
		/// <returns>A <see cref="T:System.Uri" /> instance that reflects the custom resolution of the method arguments into a URL or null if no custom resolution is desired; in that case the default resolution is used.</returns>
		/// <param name="baseUri">The (optional) base URI to use for the resolution.</param>
		/// <param name="payloadUri">The URI read from the payload.</param>
		// Token: 0x0600144D RID: 5197 RVA: 0x0004BDFB File Offset: 0x00049FFB
		Uri IODataUrlResolver.ResolveUrl(Uri baseUri, Uri payloadUri)
		{
			return this.message.ResolveUrl(baseUri, payloadUri);
		}

		/// <summary>
		/// Creates an operation request message that can be used to write the operation content to.
		/// </summary>
		/// <param name="outputStream">The output stream underlying the operation message.</param>
		/// <param name="method">The HTTP method to use for the message to create.</param>
		/// <param name="requestUrl">The request URL for the message to create.</param>
		/// <param name="operationListener">The operation listener.</param>
		/// <param name="urlResolver">The (optional) URL resolver for the message to create.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataBatchOperationRequestMessage" /> to write the request content to.</returns>
		// Token: 0x0600144E RID: 5198 RVA: 0x0004BE28 File Offset: 0x0004A028
		internal static ODataBatchOperationRequestMessage CreateWriteMessage(Stream outputStream, string method, Uri requestUrl, IODataBatchOperationListener operationListener, IODataUrlResolver urlResolver)
		{
			Func<Stream> func = () => ODataBatchUtils.CreateBatchOperationWriteStream(outputStream, operationListener);
			return new ODataBatchOperationRequestMessage(func, method, requestUrl, null, operationListener, urlResolver, true);
		}

		/// <summary>
		/// Creates an operation request message that can be used to read the operation content from.
		/// </summary>
		/// <param name="batchReaderStream">The batch stream underyling the operation response message.</param>
		/// <param name="method">The HTTP method to use for the message to create.</param>
		/// <param name="requestUrl">The request URL for the message to create.</param>
		/// <param name="headers">The headers to use for the operation request message.</param>
		/// <param name="operationListener">The operation listener.</param>
		/// <param name="urlResolver">The (optional) URL resolver for the message to create.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataBatchOperationRequestMessage" /> to read the request content from.</returns>
		// Token: 0x0600144F RID: 5199 RVA: 0x0004BE8C File Offset: 0x0004A08C
		internal static ODataBatchOperationRequestMessage CreateReadMessage(ODataBatchReaderStream batchReaderStream, string method, Uri requestUrl, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener, IODataUrlResolver urlResolver)
		{
			Func<Stream> func = () => ODataBatchUtils.CreateBatchOperationReadStream(batchReaderStream, headers, operationListener);
			return new ODataBatchOperationRequestMessage(func, method, requestUrl, headers, operationListener, urlResolver, false);
		}

		/// <summary>
		/// The actual implementation of the message.
		/// We don't derive from this class since we want the actual implementation to remain internal
		/// while this class is public.
		/// </summary>
		// Token: 0x0400072D RID: 1837
		private readonly ODataBatchOperationMessage message;
	}
}
