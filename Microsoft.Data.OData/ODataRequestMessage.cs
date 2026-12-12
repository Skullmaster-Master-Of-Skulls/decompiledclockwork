using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Wrapper class around an IODataRequestMessageAsync to isolate our code from the interface implementation.
	/// </summary>
	// Token: 0x0200028F RID: 655
	internal sealed class ODataRequestMessage : ODataMessage, IODataRequestMessageAsync, IODataRequestMessage
	{
		/// <summary>
		/// Constructs an internal wrapper around the <paramref name="requestMessage" />
		/// that isolates the internal implementation of the ODataLib from the interface.
		/// </summary>
		/// <param name="requestMessage">The request message to wrap.</param>
		/// <param name="writing">true if the request message is being written; false when it is read.</param>
		/// <param name="disableMessageStreamDisposal">true if the stream returned should ignore dispose calls.</param>
		/// <param name="maxMessageSize">The maximum size of the message in bytes (or a negative value if no maximum applies).</param>
		// Token: 0x06001611 RID: 5649 RVA: 0x00051241 File Offset: 0x0004F441
		internal ODataRequestMessage(IODataRequestMessage requestMessage, bool writing, bool disableMessageStreamDisposal, long maxMessageSize)
			: base(writing, disableMessageStreamDisposal, maxMessageSize)
		{
			this.requestMessage = requestMessage;
		}

		/// <summary>
		/// The request Url for this request message.
		/// </summary>
		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x00051254 File Offset: 0x0004F454
		// (set) Token: 0x06001613 RID: 5651 RVA: 0x00051261 File Offset: 0x0004F461
		public Uri Url
		{
			get
			{
				return this.requestMessage.Url;
			}
			set
			{
				throw new ODataException(Strings.ODataMessage_MustNotModifyMessage);
			}
		}

		/// <summary>
		/// The HTTP method used for this request message.
		/// </summary>
		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001614 RID: 5652 RVA: 0x0005126D File Offset: 0x0004F46D
		// (set) Token: 0x06001615 RID: 5653 RVA: 0x0005127A File Offset: 0x0004F47A
		public string Method
		{
			get
			{
				return this.requestMessage.Method;
			}
			set
			{
				throw new ODataException(Strings.ODataMessage_MustNotModifyMessage);
			}
		}

		/// <summary>
		/// Returns an enumerable over all the headers for this message.
		/// </summary>
		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001616 RID: 5654 RVA: 0x00051286 File Offset: 0x0004F486
		public override IEnumerable<KeyValuePair<string, string>> Headers
		{
			get
			{
				return this.requestMessage.Headers;
			}
		}

		/// <summary>
		/// Returns a value of an HTTP header.
		/// </summary>
		/// <param name="headerName">The name of the header to get.</param>
		/// <returns>The value of the HTTP header, or null if no such header was present on the message.</returns>
		// Token: 0x06001617 RID: 5655 RVA: 0x00051293 File Offset: 0x0004F493
		public override string GetHeader(string headerName)
		{
			return this.requestMessage.GetHeader(headerName);
		}

		/// <summary>
		/// Sets the value of an HTTP header.
		/// </summary>
		/// <param name="headerName">The name of the header to set.</param>
		/// <param name="headerValue">The value of the HTTP header or 'null' if the header should be removed.</param>
		// Token: 0x06001618 RID: 5656 RVA: 0x000512A1 File Offset: 0x0004F4A1
		public override void SetHeader(string headerName, string headerValue)
		{
			base.VerifyCanSetHeader();
			this.requestMessage.SetHeader(headerName, headerValue);
		}

		/// <summary>
		/// Synchronously get the stream backing this message.
		/// </summary>
		/// <returns>The stream for this message.</returns>
		// Token: 0x06001619 RID: 5657 RVA: 0x000512B6 File Offset: 0x0004F4B6
		public override Stream GetStream()
		{
			return base.GetStream(new Func<Stream>(this.requestMessage.GetStream), true);
		}

		/// <summary>
		/// Asynchronously get the stream backing this message.
		/// </summary>
		/// <returns>The stream for this message.</returns>
		// Token: 0x0600161A RID: 5658 RVA: 0x000512D4 File Offset: 0x0004F4D4
		public override Task<Stream> GetStreamAsync()
		{
			IODataRequestMessageAsync iodataRequestMessageAsync = this.requestMessage as IODataRequestMessageAsync;
			if (iodataRequestMessageAsync == null)
			{
				throw new ODataException(Strings.ODataRequestMessage_AsyncNotAvailable);
			}
			return base.GetStreamAsync(new Func<Task<Stream>>(iodataRequestMessageAsync.GetStreamAsync), true);
		}

		/// <summary>
		/// Queries the message for the specified interface type.
		/// </summary>
		/// <typeparam name="TInterface">The type of the interface to query for.</typeparam>
		/// <returns>The instance of the interface asked for or null if it was not implemented by the message.</returns>
		// Token: 0x0600161B RID: 5659 RVA: 0x0005130F File Offset: 0x0004F50F
		internal override TInterface QueryInterface<TInterface>()
		{
			return this.requestMessage as TInterface;
		}

		/// <summary>The request message this class is wrapping.</summary>
		// Token: 0x04000867 RID: 2151
		private readonly IODataRequestMessage requestMessage;
	}
}
