using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Base class for the internal wrappers around IODataRequestMessageAsync and IODataResponseMessageAsync.
	/// </summary>
	// Token: 0x02000261 RID: 609
	internal abstract class ODataMessage
	{
		/// <summary>
		/// Constructs a new ODataMessage.
		/// </summary>
		/// <param name="writing">true if the message is being written; false when it is read.</param>
		/// <param name="disableMessageStreamDisposal">true if the stream returned should ignore dispose calls.</param>
		/// <param name="maxMessageSize">The maximum size of the message in bytes (or a negative value if no maximum applies).</param>
		// Token: 0x06001417 RID: 5143 RVA: 0x0004B6FE File Offset: 0x000498FE
		protected ODataMessage(bool writing, bool disableMessageStreamDisposal, long maxMessageSize)
		{
			this.writing = writing;
			this.disableMessageStreamDisposal = disableMessageStreamDisposal;
			this.maxMessageSize = maxMessageSize;
		}

		/// <summary>
		/// Returns an enumerable over all the headers for this message.
		/// </summary>
		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001418 RID: 5144
		public abstract IEnumerable<KeyValuePair<string, string>> Headers { get; }

		/// <summary>
		/// true to use a buffering read stream wrapper around the actual message stream; otherwise false.
		/// </summary>
		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001419 RID: 5145 RVA: 0x0004B71B File Offset: 0x0004991B
		protected internal BufferingReadStream BufferingReadStream
		{
			get
			{
				return this.bufferingReadStream;
			}
		}

		/// <summary>
		/// true to use a buffering read stream wrapper around the actual message stream; otherwise false.
		/// </summary>
		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x0600141A RID: 5146 RVA: 0x0004B723 File Offset: 0x00049923
		// (set) Token: 0x0600141B RID: 5147 RVA: 0x0004B72B File Offset: 0x0004992B
		protected internal bool? UseBufferingReadStream
		{
			get
			{
				return this.useBufferingReadStream;
			}
			set
			{
				this.useBufferingReadStream = value;
			}
		}

		/// <summary>
		/// Returns a value of an HTTP header.
		/// </summary>
		/// <param name="headerName">The name of the header to get.</param>
		/// <returns>The value of the HTTP header, or null if no such header was present on the message.</returns>
		// Token: 0x0600141C RID: 5148
		public abstract string GetHeader(string headerName);

		/// <summary>
		/// Sets the value of an HTTP header.
		/// </summary>
		/// <param name="headerName">The name of the header to set.</param>
		/// <param name="headerValue">The value for the header with name <paramref name="headerName" />.</param>
		// Token: 0x0600141D RID: 5149
		public abstract void SetHeader(string headerName, string headerValue);

		/// <summary>
		/// Get the stream backing this message.
		/// </summary>
		/// <returns>The stream for this message.</returns>
		// Token: 0x0600141E RID: 5150
		public abstract Stream GetStream();

		/// <summary>
		/// Asynchronously get the stream backing this message.
		/// </summary>
		/// <returns>The stream for this message.</returns>
		// Token: 0x0600141F RID: 5151
		public abstract Task<Stream> GetStreamAsync();

		/// <summary>
		/// Queries the message for the specified interface type.
		/// </summary>
		/// <typeparam name="TInterface">The type of the interface to query for.</typeparam>
		/// <returns>The instance of the interface asked for or null if it was not implemented by the message.</returns>
		/// <remarks>We need this method since the input contexts don't get access to the actual instance of the message given to us by the user
		/// instead they get this class, and thus they can't just cast to get to the interface they want.</remarks>
		// Token: 0x06001420 RID: 5152
		internal abstract TInterface QueryInterface<TInterface>() where TInterface : class;

		/// <summary>
		/// Synchronously get the stream backing this message.
		/// </summary>
		/// <param name="messageStreamFunc">A function that returns the stream backing the message.</param>
		/// <param name="isRequest">true if the message is a request message; false for a response message.</param>
		/// <returns>The <see cref="T:System.IO.Stream" /> backing the message.</returns>
		// Token: 0x06001421 RID: 5153 RVA: 0x0004B734 File Offset: 0x00049934
		protected internal Stream GetStream(Func<Stream> messageStreamFunc, bool isRequest)
		{
			if (!this.writing)
			{
				BufferingReadStream bufferingReadStream = this.TryGetBufferingReadStream();
				if (bufferingReadStream != null)
				{
					return bufferingReadStream;
				}
			}
			Stream stream = messageStreamFunc();
			ODataMessage.ValidateMessageStream(stream, isRequest);
			bool flag = !this.writing && this.maxMessageSize > 0L;
			if (this.disableMessageStreamDisposal && flag)
			{
				stream = MessageStreamWrapper.CreateNonDisposingStreamWithMaxSize(stream, this.maxMessageSize);
			}
			else if (this.disableMessageStreamDisposal)
			{
				stream = MessageStreamWrapper.CreateNonDisposingStream(stream);
			}
			else if (flag)
			{
				stream = MessageStreamWrapper.CreateStreamWithMaxSize(stream, this.maxMessageSize);
			}
			if (!this.writing && this.useBufferingReadStream == true)
			{
				this.bufferingReadStream = new BufferingReadStream(stream);
				stream = this.bufferingReadStream;
			}
			return stream;
		}

		/// <summary>
		/// Asynchronously get the stream backing this message.
		/// </summary>
		/// <param name="streamFuncAsync">A function that returns a task for the stream backing the message.</param>
		/// <param name="isRequest">true if the message is a request message; false for a response message.</param>
		/// <returns>A task that when completed returns the stream backing the message.</returns>
		// Token: 0x06001422 RID: 5154 RVA: 0x0004B8D4 File Offset: 0x00049AD4
		protected internal Task<Stream> GetStreamAsync(Func<Task<Stream>> streamFuncAsync, bool isRequest)
		{
			if (!this.writing)
			{
				Stream stream = this.TryGetBufferingReadStream();
				if (stream != null)
				{
					return TaskUtils.GetCompletedTask<Stream>(stream);
				}
			}
			Task<Stream> task = streamFuncAsync();
			ODataMessage.ValidateMessageStreamTask(task, isRequest);
			task = task.FollowOnSuccessWith<Stream, Stream>(delegate(Task<Stream> streamTask)
			{
				Stream stream2 = streamTask.Result;
				ODataMessage.ValidateMessageStream(stream2, isRequest);
				bool flag = !this.writing && this.maxMessageSize > 0L;
				if (this.disableMessageStreamDisposal && flag)
				{
					stream2 = MessageStreamWrapper.CreateNonDisposingStreamWithMaxSize(stream2, this.maxMessageSize);
				}
				else if (this.disableMessageStreamDisposal)
				{
					stream2 = MessageStreamWrapper.CreateNonDisposingStream(stream2);
				}
				else if (flag)
				{
					stream2 = MessageStreamWrapper.CreateStreamWithMaxSize(stream2, this.maxMessageSize);
				}
				return stream2;
			});
			if (!this.writing)
			{
				task = task.FollowOnSuccessWithTask<Stream, BufferedReadStream>((Task<Stream> streamTask) => BufferedReadStream.BufferStreamAsync(streamTask.Result)).FollowOnSuccessWith<BufferedReadStream, Stream>((Task<BufferedReadStream> streamTask) => streamTask.Result);
				if (this.useBufferingReadStream == true)
				{
					task = task.FollowOnSuccessWith<Stream, Stream>(delegate(Task<Stream> streamTask)
					{
						Stream result = streamTask.Result;
						this.bufferingReadStream = new BufferingReadStream(result);
						return this.bufferingReadStream;
					});
				}
			}
			return task;
		}

		/// <summary>
		/// Verifies that setting a header is allowed
		/// </summary>
		/// <remarks>
		/// We allow modifying the headers only if we are writing the message and we are not
		/// detecting the payload kind.
		/// </remarks>
		// Token: 0x06001423 RID: 5155 RVA: 0x0004B9BA File Offset: 0x00049BBA
		protected void VerifyCanSetHeader()
		{
			if (!this.writing)
			{
				throw new ODataException(Strings.ODataMessage_MustNotModifyMessage);
			}
		}

		/// <summary>
		/// Validates that a given message stream can be used.
		/// </summary>
		/// <param name="stream">The stream to validate.</param>
		/// <param name="isRequest">true if the message is a request message; false for a response message.</param>
		// Token: 0x06001424 RID: 5156 RVA: 0x0004B9D0 File Offset: 0x00049BD0
		private static void ValidateMessageStream(Stream stream, bool isRequest)
		{
			if (stream == null)
			{
				string text = (isRequest ? Strings.ODataRequestMessage_MessageStreamIsNull : Strings.ODataResponseMessage_MessageStreamIsNull);
				throw new ODataException(text);
			}
		}

		/// <summary>
		/// Validates that a given task providing the message stream can be used.
		/// </summary>
		/// <param name="streamTask">The task to validate.</param>
		/// <param name="isRequest">true if the message is a request message; false for a response message.</param>
		// Token: 0x06001425 RID: 5157 RVA: 0x0004B9F8 File Offset: 0x00049BF8
		private static void ValidateMessageStreamTask(Task<Stream> streamTask, bool isRequest)
		{
			if (streamTask == null)
			{
				string text = (isRequest ? Strings.ODataRequestMessage_StreamTaskIsNull : Strings.ODataResponseMessage_StreamTaskIsNull);
				throw new ODataException(text);
			}
		}

		/// <summary>
		/// Gets the buffering read stream if one is available; otherwise returns null.
		/// </summary>
		/// <returns>The <see cref="P:Microsoft.Data.OData.ODataMessage.BufferingReadStream" /> currently being used or null if no buffering stream is currently being used.</returns>
		// Token: 0x06001426 RID: 5158 RVA: 0x0004BA20 File Offset: 0x00049C20
		private BufferingReadStream TryGetBufferingReadStream()
		{
			if (this.bufferingReadStream == null)
			{
				return null;
			}
			BufferingReadStream bufferingReadStream = this.bufferingReadStream;
			if (this.bufferingReadStream.IsBuffering)
			{
				this.bufferingReadStream.ResetStream();
			}
			else
			{
				this.bufferingReadStream = null;
			}
			return bufferingReadStream;
		}

		/// <summary>true if the message is being written; false when it is read.</summary>
		// Token: 0x04000720 RID: 1824
		private readonly bool writing;

		/// <summary>true if the stream returned should ignore dispose calls.</summary>
		// Token: 0x04000721 RID: 1825
		private readonly bool disableMessageStreamDisposal;

		/// <summary>The maximum size of the message in bytes (or null if no maximum applies).</summary>
		// Token: 0x04000722 RID: 1826
		private readonly long maxMessageSize;

		/// <summary>true to use a buffering read stream wrapper around the actual message stream; otherwise false.</summary>
		// Token: 0x04000723 RID: 1827
		private bool? useBufferingReadStream;

		/// <summary>The buffering read stream used for payload kind detection; only non-null inside of payload kind detection.</summary>
		// Token: 0x04000724 RID: 1828
		private BufferingReadStream bufferingReadStream;
	}
}
