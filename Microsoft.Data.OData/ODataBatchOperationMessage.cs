using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Implementation class wrapped by the <see cref="T:Microsoft.Data.OData.ODataBatchOperationRequestMessage" /> and 
	/// <see cref="T:Microsoft.Data.OData.ODataBatchOperationResponseMessage" /> implementations.
	/// </summary>
	// Token: 0x02000262 RID: 610
	internal sealed class ODataBatchOperationMessage : ODataMessage
	{
		/// <summary>
		/// Constructor. Base class constructor to create a message for an operation of a batch request/response.
		/// </summary>
		/// <param name="contentStreamCreatorFunc">A function to retrieve the content stream for this batch operation message.</param>
		/// <param name="headers">The headers of the batch operation message.</param>
		/// <param name="operationListener">Listener interface to be notified of part changes.</param>
		/// <param name="urlResolver">The URL resolver to perform custom URL resolution for URLs read or written from/to the payload.</param>
		/// <param name="writing">true if the request message is being written; false when it is read.</param>
		// Token: 0x0600142A RID: 5162 RVA: 0x0004BA60 File Offset: 0x00049C60
		internal ODataBatchOperationMessage(Func<Stream> contentStreamCreatorFunc, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener, IODataUrlResolver urlResolver, bool writing)
			: base(writing, false, -1L)
		{
			this.contentStreamCreatorFunc = contentStreamCreatorFunc;
			this.operationListener = operationListener;
			this.headers = headers;
			this.urlResolver = urlResolver;
		}

		/// <summary>
		/// Returns an enumerable over all the headers for this message.
		/// </summary>
		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x0004BA8A File Offset: 0x00049C8A
		public override IEnumerable<KeyValuePair<string, string>> Headers
		{
			get
			{
				return this.headers ?? Enumerable.Empty<KeyValuePair<string, string>>();
			}
		}

		/// <summary>
		/// Returns a value of an HTTP header of this operation.
		/// </summary>
		/// <param name="headerName">The name of the header to get.</param>
		/// <returns>The value of the HTTP header, or null if no such header was present on the message.</returns>
		// Token: 0x0600142C RID: 5164 RVA: 0x0004BA9C File Offset: 0x00049C9C
		public override string GetHeader(string headerName)
		{
			string text;
			if (this.headers != null && this.headers.TryGetValue(headerName, out text))
			{
				return text;
			}
			return null;
		}

		/// <summary>
		/// Sets the value of an HTTP header of this operation.
		/// </summary>
		/// <param name="headerName">The name of the header to set.</param>
		/// <param name="headerValue">The value of the HTTP header or 'null' if the header should be removed.</param>
		// Token: 0x0600142D RID: 5165 RVA: 0x0004BAC4 File Offset: 0x00049CC4
		public override void SetHeader(string headerName, string headerValue)
		{
			this.VerifyNotCompleted();
			base.VerifyCanSetHeader();
			if (headerValue == null)
			{
				if (this.headers != null)
				{
					this.headers.Remove(headerName);
					return;
				}
			}
			else
			{
				if (this.headers == null)
				{
					this.headers = new ODataBatchOperationHeaders();
				}
				this.headers[headerName] = headerValue;
			}
		}

		/// <summary>
		/// Get the stream backing this message.
		/// </summary>
		/// <returns>The stream for this message.</returns>
		// Token: 0x0600142E RID: 5166 RVA: 0x0004BB18 File Offset: 0x00049D18
		public override Stream GetStream()
		{
			this.VerifyNotCompleted();
			this.operationListener.BatchOperationContentStreamRequested();
			Stream stream = this.contentStreamCreatorFunc();
			this.PartHeaderProcessingCompleted();
			return stream;
		}

		/// <summary>
		/// Asynchronously get the stream backing this message.
		/// </summary>
		/// <returns>The stream for this message.</returns>
		// Token: 0x0600142F RID: 5167 RVA: 0x0004BB5C File Offset: 0x00049D5C
		public override Task<Stream> GetStreamAsync()
		{
			this.VerifyNotCompleted();
			Task task2 = this.operationListener.BatchOperationContentStreamRequestedAsync();
			Stream contentStream = this.contentStreamCreatorFunc();
			this.PartHeaderProcessingCompleted();
			return task2.FollowOnSuccessWith<Stream>((Task task) => contentStream);
		}

		/// <summary>
		/// Queries the message for the specified interface type.
		/// </summary>
		/// <typeparam name="TInterface">The type of the interface to query for.</typeparam>
		/// <returns>The instance of the interface asked for or null if it was not implemented by the message.</returns>
		// Token: 0x06001430 RID: 5168 RVA: 0x0004BBAC File Offset: 0x00049DAC
		internal override TInterface QueryInterface<TInterface>()
		{
			return default(TInterface);
		}

		/// <summary>
		/// Method to implement a custom URL resolution scheme.
		/// This method returns null if not custom resolution is desired.
		/// If the method returns a non-null URL that value will be used without further validation.
		/// </summary>
		/// <param name="baseUri">The (optional) base URI to use for the resolution.</param>
		/// <param name="payloadUri">The URI read from the payload.</param>
		/// <returns>
		/// A <see cref="T:System.Uri" /> instance that reflects the custom resolution of the method arguments
		/// into a URL or null if no custom resolution is desired; in that case the default resolution is used.
		/// </returns>
		// Token: 0x06001431 RID: 5169 RVA: 0x0004BBC2 File Offset: 0x00049DC2
		internal Uri ResolveUrl(Uri baseUri, Uri payloadUri)
		{
			ExceptionUtils.CheckArgumentNotNull<Uri>(payloadUri, "payloadUri");
			if (this.urlResolver != null)
			{
				return this.urlResolver.ResolveUrl(baseUri, payloadUri);
			}
			return null;
		}

		/// <summary>
		/// Indicates that the headers and request/response line have been read or written.
		/// Can be called only once per batch part and headers cannot be modified 
		/// anymore after this method was called.
		/// </summary>
		// Token: 0x06001432 RID: 5170 RVA: 0x0004BBE6 File Offset: 0x00049DE6
		internal void PartHeaderProcessingCompleted()
		{
			this.contentStreamCreatorFunc = null;
		}

		/// <summary>
		/// Verifies that writing of the message has not been completed; this is called from all methods
		/// that are only valid to be called before the message content is written or the message
		/// </summary>
		// Token: 0x06001433 RID: 5171 RVA: 0x0004BBEF File Offset: 0x00049DEF
		internal void VerifyNotCompleted()
		{
			if (this.contentStreamCreatorFunc == null)
			{
				throw new ODataException(Strings.ODataBatchOperationMessage_VerifyNotCompleted);
			}
		}

		/// <summary>Listener interface to be notified of operation changes.</summary>
		// Token: 0x04000727 RID: 1831
		private readonly IODataBatchOperationListener operationListener;

		/// <summary>The URL resolver to perform custom URL resolution for URLs read or written from/to the payload.</summary>
		// Token: 0x04000728 RID: 1832
		private readonly IODataUrlResolver urlResolver;

		/// <summary>A function to retrieve the content stream for this batch operation message.</summary>
		// Token: 0x04000729 RID: 1833
		private Func<Stream> contentStreamCreatorFunc;

		/// <summary>The set of headers for this operation.</summary>
		// Token: 0x0400072A RID: 1834
		private ODataBatchOperationHeaders headers;
	}
}
