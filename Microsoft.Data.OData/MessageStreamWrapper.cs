using System;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Factory class for the various wrapper streams around the actual message stream.
	/// </summary>
	// Token: 0x020001B6 RID: 438
	internal static class MessageStreamWrapper
	{
		/// <summary>
		/// Creates a non-disposing stream.
		/// </summary>
		/// <param name="innerStream">The inner <see cref="T:System.IO.Stream" /> to wrap.</param>
		/// <returns>A stream wrapping the <paramref name="innerStream" /> that ignores calls to Dispose.</returns>
		// Token: 0x06000D94 RID: 3476 RVA: 0x0002F66C File Offset: 0x0002D86C
		internal static Stream CreateNonDisposingStream(Stream innerStream)
		{
			return new MessageStreamWrapper.MessageStreamWrappingStream(innerStream, true, -1L);
		}

		/// <summary>
		/// Creates a stream with a given maximum size.
		/// </summary>
		/// <param name="innerStream">The inner <see cref="T:System.IO.Stream" /> to wrap.</param>
		/// <param name="maxBytesToBeRead">The maximum number of bytes to be read from the <paramref name="innerStream" />.</param>
		/// <returns>A stream wrapping the <paramref name="innerStream" /> that
		/// enforces the maximum number of bytes to be read from the stream.</returns>
		// Token: 0x06000D95 RID: 3477 RVA: 0x0002F677 File Offset: 0x0002D877
		internal static Stream CreateStreamWithMaxSize(Stream innerStream, long maxBytesToBeRead)
		{
			return new MessageStreamWrapper.MessageStreamWrappingStream(innerStream, false, maxBytesToBeRead);
		}

		/// <summary>
		/// Creates a non-disposing stream with a given maximum size.
		/// </summary>
		/// <param name="innerStream">The inner <see cref="T:System.IO.Stream" /> to wrap.</param>
		/// <param name="maxBytesToBeRead">The maximum number of bytes to be read from the <paramref name="innerStream" />.</param>
		/// <returns>A stream wrapping the <paramref name="innerStream" /> that ignores calls to Dispose and 
		/// enforces the maximum number of bytes to be read from the stream.</returns>
		// Token: 0x06000D96 RID: 3478 RVA: 0x0002F681 File Offset: 0x0002D881
		internal static Stream CreateNonDisposingStreamWithMaxSize(Stream innerStream, long maxBytesToBeRead)
		{
			return new MessageStreamWrapper.MessageStreamWrappingStream(innerStream, true, maxBytesToBeRead);
		}

		/// <summary>
		/// Checks whether the provided stream already ignores calls to Dispose.
		/// </summary>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> to check.</param>
		/// <returns>true if the <paramref name="stream" /> ignores calls to Dispose; otherwise false.</returns>
		// Token: 0x06000D97 RID: 3479 RVA: 0x0002F68C File Offset: 0x0002D88C
		internal static bool IsNonDisposingStream(Stream stream)
		{
			MessageStreamWrapper.MessageStreamWrappingStream messageStreamWrappingStream = stream as MessageStreamWrapper.MessageStreamWrappingStream;
			return messageStreamWrappingStream != null && messageStreamWrappingStream.IgnoreDispose;
		}

		/// <summary>
		/// Stream wrapper that supports counting the total number of bytes read from the stream and ensures
		/// that they don't exceed a specified maximum (used for security purposes) and ignoring calls
		/// to Dispose if the underlying stream should not be disposed.
		/// </summary>
		// Token: 0x020001B7 RID: 439
		private sealed class MessageStreamWrappingStream : Stream
		{
			/// <summary>
			/// Constructs an instance of the byte counting stream wrapper class.
			/// </summary>
			/// <param name="innerStream">Stream that is being wrapped.</param>
			/// <param name="ignoreDispose">true if calls to Dispose should be ignored; otherwise false.</param>
			/// <param name="maxBytesToBeRead">The maximum number of bytes to be read from the stream before reporting an error.</param>
			// Token: 0x06000D98 RID: 3480 RVA: 0x0002F6AB File Offset: 0x0002D8AB
			internal MessageStreamWrappingStream(Stream innerStream, bool ignoreDispose, long maxBytesToBeRead)
			{
				this.innerStream = innerStream;
				this.ignoreDispose = ignoreDispose;
				this.maxBytesToBeRead = maxBytesToBeRead;
			}

			/// <summary>
			/// Determines if the stream can read.
			/// </summary>
			// Token: 0x170002EF RID: 751
			// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0002F6C8 File Offset: 0x0002D8C8
			public override bool CanRead
			{
				get
				{
					return this.innerStream.CanRead;
				}
			}

			/// <summary>
			/// Determines if the stream can seek.
			/// </summary>
			// Token: 0x170002F0 RID: 752
			// (get) Token: 0x06000D9A RID: 3482 RVA: 0x0002F6D5 File Offset: 0x0002D8D5
			public override bool CanSeek
			{
				get
				{
					return this.innerStream.CanSeek;
				}
			}

			/// <summary>
			/// Determines if the stream can write.
			/// </summary>
			// Token: 0x170002F1 RID: 753
			// (get) Token: 0x06000D9B RID: 3483 RVA: 0x0002F6E2 File Offset: 0x0002D8E2
			public override bool CanWrite
			{
				get
				{
					return this.innerStream.CanWrite;
				}
			}

			/// <summary>
			/// Returns the length of the stream.
			/// </summary>
			// Token: 0x170002F2 RID: 754
			// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0002F6EF File Offset: 0x0002D8EF
			public override long Length
			{
				get
				{
					return this.innerStream.Length;
				}
			}

			/// <summary>
			/// Gets or sets the position in the stream.
			/// </summary>
			// Token: 0x170002F3 RID: 755
			// (get) Token: 0x06000D9D RID: 3485 RVA: 0x0002F6FC File Offset: 0x0002D8FC
			// (set) Token: 0x06000D9E RID: 3486 RVA: 0x0002F709 File Offset: 0x0002D909
			public override long Position
			{
				get
				{
					return this.innerStream.Position;
				}
				set
				{
					this.innerStream.Position = value;
				}
			}

			/// <summary>true if the wrapping stream ignores calls to Dispose; otherwise false.</summary>
			// Token: 0x170002F4 RID: 756
			// (get) Token: 0x06000D9F RID: 3487 RVA: 0x0002F717 File Offset: 0x0002D917
			internal bool IgnoreDispose
			{
				get
				{
					return this.ignoreDispose;
				}
			}

			/// <summary>
			/// Flush the stream to the underlying storage.
			/// </summary>
			// Token: 0x06000DA0 RID: 3488 RVA: 0x0002F71F File Offset: 0x0002D91F
			public override void Flush()
			{
				this.innerStream.Flush();
			}

			/// <summary>
			/// Reads data from the stream.
			/// </summary>
			/// <param name="buffer">The buffer to read the data to.</param>
			/// <param name="offset">The offset in the buffer to write to.</param>
			/// <param name="count">The number of bytes to read.</param>
			/// <returns>The number of bytes actually read.</returns>
			// Token: 0x06000DA1 RID: 3489 RVA: 0x0002F72C File Offset: 0x0002D92C
			public override int Read(byte[] buffer, int offset, int count)
			{
				int num = this.innerStream.Read(buffer, offset, count);
				this.IncreaseTotalBytesRead(num);
				return num;
			}

			/// <summary>
			/// Begins a read operation from the stream.
			/// </summary>
			/// <param name="buffer">The buffer to read the data to.</param>
			/// <param name="offset">The offset in the buffer to write to.</param>
			/// <param name="count">The number of bytes to read.</param>
			/// <param name="callback">The async callback.</param>
			/// <param name="state">The async state.</param>
			/// <returns>Async result representing the asynchornous operation.</returns>
			// Token: 0x06000DA2 RID: 3490 RVA: 0x0002F750 File Offset: 0x0002D950
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				return this.innerStream.BeginRead(buffer, offset, count, callback, state);
			}

			/// <summary>
			/// Ends a read operation from the stream.
			/// </summary>
			/// <param name="asyncResult">The async result representing the read operation.</param>
			/// <returns>The number of bytes actually read.</returns>
			// Token: 0x06000DA3 RID: 3491 RVA: 0x0002F764 File Offset: 0x0002D964
			public override int EndRead(IAsyncResult asyncResult)
			{
				int num = this.innerStream.EndRead(asyncResult);
				this.IncreaseTotalBytesRead(num);
				return num;
			}

			/// <summary>
			/// Seeks the stream.
			/// </summary>
			/// <param name="offset">The offset to seek to.</param>
			/// <param name="origin">The origin of the seek operation.</param>
			/// <returns>The new position in the stream.</returns>
			// Token: 0x06000DA4 RID: 3492 RVA: 0x0002F786 File Offset: 0x0002D986
			public override long Seek(long offset, SeekOrigin origin)
			{
				return this.innerStream.Seek(offset, origin);
			}

			/// <summary>
			/// Sets the length of the stream.
			/// </summary>
			/// <param name="value">The length in bytes to set.</param>
			// Token: 0x06000DA5 RID: 3493 RVA: 0x0002F795 File Offset: 0x0002D995
			public override void SetLength(long value)
			{
				this.innerStream.SetLength(value);
			}

			/// <summary>
			/// Writes to the stream.
			/// </summary>
			/// <param name="buffer">The buffer to get data from.</param>
			/// <param name="offset">The offset in the buffer to start from.</param>
			/// <param name="count">The number of bytes to write.</param>
			// Token: 0x06000DA6 RID: 3494 RVA: 0x0002F7A3 File Offset: 0x0002D9A3
			public override void Write(byte[] buffer, int offset, int count)
			{
				this.innerStream.Write(buffer, offset, count);
			}

			/// <summary>
			/// Begins an asynchronous write operation to the stream.
			/// </summary>
			/// <param name="buffer">The buffer to get data from.</param>
			/// <param name="offset">The offset in the buffer to start from.</param>
			/// <param name="count">The number of bytes to write.</param>
			/// <param name="callback">The async callback.</param>
			/// <param name="state">The async state.</param>
			/// <returns>Async result representing the write operation.</returns>
			// Token: 0x06000DA7 RID: 3495 RVA: 0x0002F7B3 File Offset: 0x0002D9B3
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				return this.innerStream.BeginWrite(buffer, offset, count, callback, state);
			}

			/// <summary>
			/// Ends the asynchronous write operation.
			/// </summary>
			/// <param name="asyncResult">Async result representing the write operation.</param>
			// Token: 0x06000DA8 RID: 3496 RVA: 0x0002F7C7 File Offset: 0x0002D9C7
			public override void EndWrite(IAsyncResult asyncResult)
			{
				this.innerStream.EndWrite(asyncResult);
			}

			/// <summary>
			/// Dispose this wrapping stream and the underlying stream.
			/// </summary>
			/// <param name="disposing">If 'true' this method is called from user code; if 'false' it is called by the runtime.</param>
			// Token: 0x06000DA9 RID: 3497 RVA: 0x0002F7D5 File Offset: 0x0002D9D5
			protected override void Dispose(bool disposing)
			{
				if (disposing && !this.ignoreDispose && this.innerStream != null)
				{
					this.innerStream.Dispose();
					this.innerStream = null;
				}
				base.Dispose(disposing);
			}

			/// <summary>
			/// Increases the number of total bytes read from the stream.
			/// </summary>
			/// <param name="bytesRead">The number of bytes read from the stream during the last read operation.</param>
			/// <remarks>Since we don't own the underlying stream we also have to prepare for streams returning &lt; 0 bytes read.</remarks>
			// Token: 0x06000DAA RID: 3498 RVA: 0x0002F804 File Offset: 0x0002DA04
			private void IncreaseTotalBytesRead(int bytesRead)
			{
				if (this.maxBytesToBeRead <= 0L)
				{
					return;
				}
				this.totalBytesRead += (long)((bytesRead < 0) ? 0 : bytesRead);
				if (this.totalBytesRead > this.maxBytesToBeRead)
				{
					throw new ODataException(Strings.MessageStreamWrappingStream_ByteLimitExceeded(this.totalBytesRead, this.maxBytesToBeRead));
				}
			}

			/// <summary>The maximum number of bytes to be read from the stream before reporting an error.</summary>
			// Token: 0x0400048F RID: 1167
			private readonly long maxBytesToBeRead;

			/// <summary>true to not dispose the inner stream when Dispose is called; otherwise false.</summary>
			// Token: 0x04000490 RID: 1168
			private readonly bool ignoreDispose;

			/// <summary>Stream that is being wrapped.</summary>
			// Token: 0x04000491 RID: 1169
			private Stream innerStream;

			/// <summary>The total number of bytes read from the stream so far.</summary>
			// Token: 0x04000492 RID: 1170
			private long totalBytesRead;
		}
	}
}
