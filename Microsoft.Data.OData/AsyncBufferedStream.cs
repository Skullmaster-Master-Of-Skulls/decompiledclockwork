using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Write-only stream which buffers all synchronous write operations until FlushAsync is called.
	/// </summary>
	// Token: 0x02000287 RID: 647
	internal sealed class AsyncBufferedStream : Stream
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="stream">The underlying async stream to wrap. Note that only asynchronous write operation will be invoked on this stream.</param>
		// Token: 0x06001581 RID: 5505 RVA: 0x0004EC48 File Offset: 0x0004CE48
		internal AsyncBufferedStream(Stream stream)
		{
			this.innerStream = stream;
			this.bufferQueue = new Queue<AsyncBufferedStream.DataBuffer>();
		}

		/// <summary>
		/// Determines if the stream can read - this one cannot
		/// </summary>
		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x0004EC62 File Offset: 0x0004CE62
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Determines if the stream can seek - this one cannot
		/// </summary>
		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x0004EC65 File Offset: 0x0004CE65
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Determines if the stream can write - this one can
		/// </summary>
		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x0004EC68 File Offset: 0x0004CE68
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Returns the length of the stream, which this implementation doesn't support.
		/// </summary>
		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x0004EC6B File Offset: 0x0004CE6B
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Gets or sets the position in the stream, this stream doesn't support seeking, so position is also unsupported.
		/// </summary>
		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x0004EC72 File Offset: 0x0004CE72
		// (set) Token: 0x06001587 RID: 5511 RVA: 0x0004EC79 File Offset: 0x0004CE79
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
		/// Flush the stream to the underlying storage.
		/// </summary>
		// Token: 0x06001588 RID: 5512 RVA: 0x0004EC80 File Offset: 0x0004CE80
		public override void Flush()
		{
		}

		/// <summary>
		/// Reads data from the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="buffer">The buffer to read the data to.</param>
		/// <param name="offset">The offset in the buffer to write to.</param>
		/// <param name="count">The number of bytes to read.</param>
		/// <returns>The number of bytes actually read.</returns>
		// Token: 0x06001589 RID: 5513 RVA: 0x0004EC82 File Offset: 0x0004CE82
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Seeks the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="offset">The offset to seek to.</param>
		/// <param name="origin">The origin of the seek operation.</param>
		/// <returns>The new position in the stream.</returns>
		// Token: 0x0600158A RID: 5514 RVA: 0x0004EC89 File Offset: 0x0004CE89
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Sets the length of the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="value">The length in bytes to set.</param>
		// Token: 0x0600158B RID: 5515 RVA: 0x0004EC90 File Offset: 0x0004CE90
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
		// Token: 0x0600158C RID: 5516 RVA: 0x0004EC98 File Offset: 0x0004CE98
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				if (this.bufferToAppendTo == null)
				{
					this.QueueNewBuffer();
				}
				while (count > 0)
				{
					int num = this.bufferToAppendTo.Write(buffer, offset, count);
					if (num < count)
					{
						this.QueueNewBuffer();
					}
					count -= num;
					offset += num;
				}
			}
		}

		/// <summary>
		/// Clears any internal buffers without writing them to the underlying stream.
		/// </summary>
		// Token: 0x0600158D RID: 5517 RVA: 0x0004ECE0 File Offset: 0x0004CEE0
		internal void Clear()
		{
			this.bufferQueue.Clear();
			this.bufferToAppendTo = null;
		}

		/// <summary>
		/// Synchronous flush operation. This will flush all buffered bytes to the underlying stream through synchronous writes.
		/// </summary>
		// Token: 0x0600158E RID: 5518 RVA: 0x0004ECF4 File Offset: 0x0004CEF4
		internal void FlushSync()
		{
			Queue<AsyncBufferedStream.DataBuffer> queue = this.PrepareFlushBuffers();
			if (queue == null)
			{
				return;
			}
			while (queue.Count > 0)
			{
				AsyncBufferedStream.DataBuffer dataBuffer = queue.Dequeue();
				dataBuffer.WriteToStream(this.innerStream);
			}
		}

		/// <summary>
		/// Asynchronous flush operation. This will flush all buffered bytes to the underlying stream through asynchronous writes.
		/// </summary>
		/// <returns>The task representing the asynchronous flush operation.</returns>
		// Token: 0x0600158F RID: 5519 RVA: 0x0004ED28 File Offset: 0x0004CF28
		internal new Task FlushAsync()
		{
			return this.FlushAsyncInternal();
		}

		/// <summary>
		/// Asynchronous flush operation. This will flush all buffered bytes to the underlying stream through asynchronous writes.
		/// </summary>
		/// <returns>The task representing the asynchronous flush operation.</returns>
		// Token: 0x06001590 RID: 5520 RVA: 0x0004ED30 File Offset: 0x0004CF30
		internal Task FlushAsyncInternal()
		{
			Queue<AsyncBufferedStream.DataBuffer> queue = this.PrepareFlushBuffers();
			if (queue == null)
			{
				return TaskUtils.CompletedTask;
			}
			return Task.Factory.Iterate(this.FlushBuffersAsync(queue));
		}

		/// <summary>
		/// Disposes the object.
		/// </summary>
		/// <param name="disposing">True if called from Dispose; false if called from the finalizer.</param>
		// Token: 0x06001591 RID: 5521 RVA: 0x0004ED5E File Offset: 0x0004CF5E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.bufferQueue.Count > 0)
			{
				throw new ODataException(Strings.AsyncBufferedStream_WriterDisposedWithoutFlush);
			}
			base.Dispose(disposing);
		}

		/// <summary>
		/// Queues a new buffer to the queue of buffers
		/// </summary>
		// Token: 0x06001592 RID: 5522 RVA: 0x0004ED83 File Offset: 0x0004CF83
		private void QueueNewBuffer()
		{
			this.bufferToAppendTo = new AsyncBufferedStream.DataBuffer();
			this.bufferQueue.Enqueue(this.bufferToAppendTo);
		}

		/// <summary>
		/// Prepares all buffers for flushing and returns the queue of buffers to flush.
		/// </summary>
		/// <returns>The queue of buffer to flush.</returns>
		// Token: 0x06001593 RID: 5523 RVA: 0x0004EDA4 File Offset: 0x0004CFA4
		private Queue<AsyncBufferedStream.DataBuffer> PrepareFlushBuffers()
		{
			if (this.bufferQueue.Count == 0)
			{
				return null;
			}
			this.bufferToAppendTo = null;
			Queue<AsyncBufferedStream.DataBuffer> queue = this.bufferQueue;
			this.bufferQueue = new Queue<AsyncBufferedStream.DataBuffer>();
			return queue;
		}

		/// <summary>
		/// Returns enumeration of tasks to run to flush all pending buffers to the underlying stream.
		/// </summary>
		/// <param name="buffers">The queue of buffers that need to be flushed.</param>
		/// <returns>Enumeration of tasks to run to flush all buffers.</returns>
		/// <remarks>This method relies on lazy eval of the enumerator, never enumerate through it synchronously.</remarks>
		// Token: 0x06001594 RID: 5524 RVA: 0x0004EEEC File Offset: 0x0004D0EC
		private IEnumerable<Task> FlushBuffersAsync(Queue<AsyncBufferedStream.DataBuffer> buffers)
		{
			while (buffers.Count > 0)
			{
				AsyncBufferedStream.DataBuffer buffer = buffers.Dequeue();
				yield return buffer.WriteToStreamAsync(this.innerStream);
			}
			yield break;
		}

		/// <summary>
		/// The stream being wrapped.
		/// </summary>
		// Token: 0x040007D3 RID: 2003
		private readonly Stream innerStream;

		/// <summary>
		/// Queue of buffers to write.
		/// </summary>
		// Token: 0x040007D4 RID: 2004
		private Queue<AsyncBufferedStream.DataBuffer> bufferQueue;

		/// <summary>
		/// The last buffer in the bufferQueue. This is the buffer we're writing into.
		/// </summary>
		// Token: 0x040007D5 RID: 2005
		private AsyncBufferedStream.DataBuffer bufferToAppendTo;

		/// <summary>
		/// Class to wrap a byte buffer used to store portion of the buffered data.
		/// </summary>
		// Token: 0x02000288 RID: 648
		private sealed class DataBuffer
		{
			/// <summary>
			/// Constructor - creates a new buffer
			/// </summary>
			// Token: 0x06001595 RID: 5525 RVA: 0x0004EF10 File Offset: 0x0004D110
			public DataBuffer()
			{
				this.buffer = new byte[80896];
				this.storedCount = 0;
			}

			/// <summary>
			/// Writes data into the buffer.
			/// </summary>
			/// <param name="data">The buffer containing the data to write.</param>
			/// <param name="index">The index to start at.</param>
			/// <param name="count">Number of bytes to write.</param>
			/// <returns>How many bytes were written.</returns>
			// Token: 0x06001596 RID: 5526 RVA: 0x0004EF30 File Offset: 0x0004D130
			public int Write(byte[] data, int index, int count)
			{
				int num = count;
				if (num > this.buffer.Length - this.storedCount)
				{
					num = this.buffer.Length - this.storedCount;
				}
				if (num > 0)
				{
					Array.Copy(data, index, this.buffer, this.storedCount, num);
					this.storedCount += num;
				}
				return num;
			}

			/// <summary>
			/// Writes the buffer to the specified stream.
			/// </summary>
			/// <param name="stream">The stream to write the data into.</param>
			// Token: 0x06001597 RID: 5527 RVA: 0x0004EF88 File Offset: 0x0004D188
			public void WriteToStream(Stream stream)
			{
				stream.Write(this.buffer, 0, this.storedCount);
			}

			/// <summary>
			/// Creates a task which writes the buffer to the specified stream.
			/// </summary>
			/// <param name="stream">The stream to write the data into.</param>
			/// <returns>The task which represent the asynchronous write operation.</returns>
			// Token: 0x06001598 RID: 5528 RVA: 0x0004EFCC File Offset: 0x0004D1CC
			public Task WriteToStreamAsync(Stream stream)
			{
				return Task.Factory.FromAsync((AsyncCallback callback, object state) => stream.BeginWrite(this.buffer, 0, this.storedCount, callback, state), new Action<IAsyncResult>(stream.EndWrite), null);
			}

			/// <summary>
			/// The size of a buffer to allocate (80 KB is the limit for large object heap, so use 79 to be sure to avoid LOB)
			/// </summary>
			// Token: 0x040007D6 RID: 2006
			private const int BufferSize = 80896;

			/// <summary>
			/// The byte buffer used to store the data.
			/// </summary>
			// Token: 0x040007D7 RID: 2007
			private readonly byte[] buffer;

			/// <summary>
			/// Number of bytes being stored.
			/// </summary>
			// Token: 0x040007D8 RID: 2008
			private int storedCount;
		}
	}
}
