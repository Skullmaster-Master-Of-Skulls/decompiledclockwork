using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Wrapper class around an IODataResponseMessageAsync to isolate our code from the interface implementation.
	/// </summary>
	/// <remarks>
	/// This class also implements the message interface since it is passed to the payload kind
	/// detection logic on the format implementations and manages the buffering read stream.
	/// </remarks>
	// Token: 0x0200028E RID: 654
	internal sealed class ODataResponseMessage : ODataMessage, IODataResponseMessageAsync, IODataResponseMessage
	{
		/// <summary>
		/// Constructs an internal wrapper around the <paramref name="responseMessage" />
		/// that isolates the internal implementation of the ODataLib from the interface.
		/// </summary>
		/// <param name="responseMessage">The response message to wrap.</param>
		/// <param name="writing">true if the message is being written; false when it is read.</param>
		/// <param name="disableMessageStreamDisposal">true if the stream returned should ignore dispose calls.</param>
		/// <param name="maxMessageSize">The maximum size of the message in bytes (or a negative number if no maximum applies).</param>
		// Token: 0x06001608 RID: 5640 RVA: 0x0005117B File Offset: 0x0004F37B
		internal ODataResponseMessage(IODataResponseMessage responseMessage, bool writing, bool disableMessageStreamDisposal, long maxMessageSize)
			: base(writing, disableMessageStreamDisposal, maxMessageSize)
		{
			this.responseMessage = responseMessage;
		}

		/// <summary>
		/// The result status code of the response message.
		/// </summary>
		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x0005118E File Offset: 0x0004F38E
		// (set) Token: 0x0600160A RID: 5642 RVA: 0x0005119B File Offset: 0x0004F39B
		public int StatusCode
		{
			get
			{
				return this.responseMessage.StatusCode;
			}
			set
			{
				throw new ODataException(Strings.ODataMessage_MustNotModifyMessage);
			}
		}

		/// <summary>
		/// Returns an enumerable over all the headers for this message.
		/// </summary>
		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x000511A7 File Offset: 0x0004F3A7
		public override IEnumerable<KeyValuePair<string, string>> Headers
		{
			get
			{
				return this.responseMessage.Headers;
			}
		}

		/// <summary>
		/// Returns a value of an HTTP header.
		/// </summary>
		/// <param name="headerName">The name of the header to get.</param>
		/// <returns>The value of the HTTP header, or null if no such header was present on the message.</returns>
		// Token: 0x0600160C RID: 5644 RVA: 0x000511B4 File Offset: 0x0004F3B4
		public override string GetHeader(string headerName)
		{
			return this.responseMessage.GetHeader(headerName);
		}

		/// <summary>
		/// Sets the value of an HTTP header.
		/// </summary>
		/// <param name="headerName">The name of the header to set.</param>
		/// <param name="headerValue">The value of the HTTP header or 'null' if the header should be removed.</param>
		// Token: 0x0600160D RID: 5645 RVA: 0x000511C2 File Offset: 0x0004F3C2
		public override void SetHeader(string headerName, string headerValue)
		{
			base.VerifyCanSetHeader();
			this.responseMessage.SetHeader(headerName, headerValue);
		}

		/// <summary>
		/// Get the stream backing this message.
		/// </summary>
		/// <returns>The stream for this message.</returns>
		// Token: 0x0600160E RID: 5646 RVA: 0x000511D7 File Offset: 0x0004F3D7
		public override Stream GetStream()
		{
			return base.GetStream(new Func<Stream>(this.responseMessage.GetStream), false);
		}

		/// <summary>
		/// Asynchronously get the stream backing this message.
		/// </summary>
		/// <returns>The stream for this message.</returns>
		// Token: 0x0600160F RID: 5647 RVA: 0x000511F4 File Offset: 0x0004F3F4
		public override Task<Stream> GetStreamAsync()
		{
			IODataResponseMessageAsync iodataResponseMessageAsync = this.responseMessage as IODataResponseMessageAsync;
			if (iodataResponseMessageAsync == null)
			{
				throw new ODataException(Strings.ODataResponseMessage_AsyncNotAvailable);
			}
			return base.GetStreamAsync(new Func<Task<Stream>>(iodataResponseMessageAsync.GetStreamAsync), false);
		}

		/// <summary>
		/// Queries the message for the specified interface type.
		/// </summary>
		/// <typeparam name="TInterface">The type of the interface to query for.</typeparam>
		/// <returns>The instance of the interface asked for or null if it was not implemented by the message.</returns>
		// Token: 0x06001610 RID: 5648 RVA: 0x0005122F File Offset: 0x0004F42F
		internal override TInterface QueryInterface<TInterface>()
		{
			return this.responseMessage as TInterface;
		}

		/// <summary>The response message this class is wrapping.</summary>
		// Token: 0x04000866 RID: 2150
		private readonly IODataResponseMessage responseMessage;
	}
}
