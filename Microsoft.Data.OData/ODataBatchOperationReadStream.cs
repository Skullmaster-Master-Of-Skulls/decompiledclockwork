using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// A stream handed to clients from ODataBatchOperationMessage.GetStream or ODataBatchOperationMessage.GetStreamAsync. 
	/// This stream communicates status changes to the owning batch reader (via IODataBatchOperationListener) 
	/// to prevent clients to use the batch reader while a content stream is still in use.
	/// </summary>
	// Token: 0x020001D5 RID: 469
	internal abstract class ODataBatchOperationReadStream : ODataBatchOperationStream
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="batchReaderStream">The underlying stream to read from.</param>
		/// <param name="listener">Listener interface to be notified of operation changes.</param>
		// Token: 0x06000E95 RID: 3733 RVA: 0x000335F5 File Offset: 0x000317F5
		internal ODataBatchOperationReadStream(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener)
			: base(listener)
		{
			this.batchReaderStream = batchReaderStream;
		}

		/// <summary>
		/// Determines if the stream can read - this one can
		/// </summary>
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x00033605 File Offset: 0x00031805
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Determines if the stream can seek - this one can't
		/// </summary>
		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x00033608 File Offset: 0x00031808
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Determines if the stream can write - this one can't
		/// </summary>
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x0003360B File Offset: 0x0003180B
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Returns the length of the stream. Not supported by this stream.
		/// </summary>
		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x0003360E File Offset: 0x0003180E
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Gets or sets the position in the stream. Not supported by this stream.
		/// </summary>
		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x00033615 File Offset: 0x00031815
		// (set) Token: 0x06000E9B RID: 3739 RVA: 0x0003361C File Offset: 0x0003181C
		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Flush the stream; not supported for a read stream.
		/// </summary>
		// Token: 0x06000E9C RID: 3740 RVA: 0x00033623 File Offset: 0x00031823
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Sets the length of the stream.
		/// </summary>
		/// <param name="value">The length in bytes to set.</param>
		// Token: 0x06000E9D RID: 3741 RVA: 0x0003362A File Offset: 0x0003182A
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Writes to the stream.
		/// </summary>
		/// <param name="buffer">The buffer to get data from.</param>
		/// <param name="offset">The offset in the buffer to start from.</param>
		/// <param name="count">The number of bytes to write.</param>
		// Token: 0x06000E9E RID: 3742 RVA: 0x00033631 File Offset: 0x00031831
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Create a batch operation read stream over the specified batch stream with a given content length.
		/// </summary>
		/// <param name="batchReaderStream">The batch stream underlying the operation stream to create.</param>
		/// <param name="listener">The batch operation listener.</param>
		/// <param name="length">The content length of the operation stream.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.ODataBatchOperationReadStream" /> to read the content of a batch operation from.</returns>
		// Token: 0x06000E9F RID: 3743 RVA: 0x00033638 File Offset: 0x00031838
		internal static ODataBatchOperationReadStream Create(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener, int length)
		{
			return new ODataBatchOperationReadStream.ODataBatchOperationReadStreamWithLength(batchReaderStream, listener, length);
		}

		/// <summary>
		/// Create a batch operation read stream over the specified batch stream using the batch delimiter to detect the end of the stream.
		/// </summary>
		/// <param name="batchReaderStream">The batch stream underlying the operation stream to create.</param>
		/// <param name="listener">The batch operation listener.</param>
		/// <returns>A <see cref="T:Microsoft.Data.OData.ODataBatchOperationReadStream" /> to read the content of a batch operation from.</returns>
		// Token: 0x06000EA0 RID: 3744 RVA: 0x00033642 File Offset: 0x00031842
		internal static ODataBatchOperationReadStream Create(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener)
		{
			return new ODataBatchOperationReadStream.ODataBatchOperationReadStreamWithDelimiter(batchReaderStream, listener);
		}

		/// <summary>
		/// The batch stream underlying this operation stream.
		/// </summary>
		// Token: 0x04000501 RID: 1281
		protected ODataBatchReaderStream batchReaderStream;

		/// <summary>
		/// A batch operation stream with the content length specified.
		/// </summary>
		// Token: 0x020001D6 RID: 470
		private sealed class ODataBatchOperationReadStreamWithLength : ODataBatchOperationReadStream
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="batchReaderStream">The underlying batch stream to write the message to.</param>
			/// <param name="listener">Listener interface to be notified of operation changes.</param>
			/// <param name="length">The total length of the stream.</param>
			// Token: 0x06000EA1 RID: 3745 RVA: 0x0003364B File Offset: 0x0003184B
			internal ODataBatchOperationReadStreamWithLength(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener, int length)
				: base(batchReaderStream, listener)
			{
				ExceptionUtils.CheckIntegerNotNegative(length, "length");
				this.length = length;
			}

			/// <summary>
			/// Reads data from the stream.
			/// </summary>
			/// <param name="buffer">The buffer to read the data to.</param>
			/// <param name="offset">The offset in the buffer to write to.</param>
			/// <param name="count">The number of bytes to read.</param>
			/// <returns>The number of bytes actually read.</returns>
			// Token: 0x06000EA2 RID: 3746 RVA: 0x00033668 File Offset: 0x00031868
			public override int Read(byte[] buffer, int offset, int count)
			{
				ExceptionUtils.CheckArgumentNotNull<byte[]>(buffer, "buffer");
				ExceptionUtils.CheckIntegerNotNegative(offset, "offset");
				ExceptionUtils.CheckIntegerNotNegative(count, "count");
				base.ValidateNotDisposed();
				if (this.length == 0)
				{
					return 0;
				}
				int num = this.batchReaderStream.ReadWithLength(buffer, offset, Math.Min(count, this.length));
				this.length -= num;
				return num;
			}

			/// <summary>The length of the operation content.</summary>
			// Token: 0x04000502 RID: 1282
			private int length;
		}

		/// <summary>
		/// A batch operation read stream with no content length so we have to check for the boundary.
		/// </summary>
		// Token: 0x020001D7 RID: 471
		private sealed class ODataBatchOperationReadStreamWithDelimiter : ODataBatchOperationReadStream
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="batchReaderStream">The underlying batch stream to write the message to.</param>
			/// <param name="listener">Listener interface to be notified of operation changes.</param>
			// Token: 0x06000EA3 RID: 3747 RVA: 0x000336CF File Offset: 0x000318CF
			internal ODataBatchOperationReadStreamWithDelimiter(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener)
				: base(batchReaderStream, listener)
			{
			}

			/// <summary>
			/// Reads data from the stream.
			/// </summary>
			/// <param name="buffer">The buffer to read the data to.</param>
			/// <param name="offset">The offset in the buffer to write to.</param>
			/// <param name="count">The number of bytes to read.</param>
			/// <returns>The number of bytes actually read.</returns>
			// Token: 0x06000EA4 RID: 3748 RVA: 0x000336DC File Offset: 0x000318DC
			public override int Read(byte[] buffer, int offset, int count)
			{
				ExceptionUtils.CheckArgumentNotNull<byte[]>(buffer, "buffer");
				ExceptionUtils.CheckIntegerNotNegative(offset, "offset");
				ExceptionUtils.CheckIntegerNotNegative(count, "count");
				base.ValidateNotDisposed();
				if (this.exhausted)
				{
					return 0;
				}
				int num = this.batchReaderStream.ReadWithDelimiter(buffer, offset, count);
				if (num < count)
				{
					this.exhausted = true;
				}
				return num;
			}

			/// <summary>true if the stream has been exhausted and no further reads can happen; otherwise false.</summary>
			// Token: 0x04000503 RID: 1283
			private bool exhausted;
		}
	}
}
