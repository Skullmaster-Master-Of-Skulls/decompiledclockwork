using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class which takes an input stream, buffers the entire content asynchronously and exposes it as a stream
	/// which can be read synchronously.
	/// </summary>
	// Token: 0x02000253 RID: 595
	internal sealed class BufferedReadStream : Stream
	{
		/// <summary>
		/// Private constructor.
		/// </summary>
		/// <param name="inputStream">The stream to read from.</param>
		// Token: 0x0600138B RID: 5003 RVA: 0x00049B44 File Offset: 0x00047D44
		private BufferedReadStream(Stream inputStream)
		{
			this.buffers = new List<BufferedReadStream.DataBuffer>();
			this.inputStream = inputStream;
			this.currentBufferIndex = -1;
		}

		/// <summary>
		/// Determines if the stream can read - this one can
		/// </summary>
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x00049B65 File Offset: 0x00047D65
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Determines if the stream can seek - this one cannot
		/// </summary>
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00049B68 File Offset: 0x00047D68
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Determines if the stream can write - this one cannot
		/// </summary>
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x00049B6B File Offset: 0x00047D6B
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Returns the length of the stream, which this implementation doesn't support.
		/// </summary>
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x00049B6E File Offset: 0x00047D6E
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
		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x00049B75 File Offset: 0x00047D75
		// (set) Token: 0x06001391 RID: 5009 RVA: 0x00049B7C File Offset: 0x00047D7C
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
		/// Flush the stream to the underlying storage. This operation is not supported by this stream.
		/// </summary>
		// Token: 0x06001392 RID: 5010 RVA: 0x00049B83 File Offset: 0x00047D83
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Reads data from the stream.
		/// </summary>
		/// <param name="buffer">The buffer to read the data to.</param>
		/// <param name="offset">The offset in the buffer to write to.</param>
		/// <param name="count">The number of bytes to read.</param>
		/// <returns>The number of bytes actually read.</returns>
		// Token: 0x06001393 RID: 5011 RVA: 0x00049B8C File Offset: 0x00047D8C
		public override int Read(byte[] buffer, int offset, int count)
		{
			ExceptionUtils.CheckArgumentNotNull<byte[]>(buffer, "buffer");
			if (this.currentBufferIndex == -1)
			{
				return 0;
			}
			BufferedReadStream.DataBuffer dataBuffer = this.buffers[this.currentBufferIndex];
			while (this.currentBufferReadCount >= dataBuffer.StoredCount)
			{
				this.currentBufferIndex++;
				if (this.currentBufferIndex >= this.buffers.Count)
				{
					this.currentBufferIndex = -1;
					return 0;
				}
				dataBuffer = this.buffers[this.currentBufferIndex];
				this.currentBufferReadCount = 0;
			}
			int num = count;
			if (count > dataBuffer.StoredCount - this.currentBufferReadCount)
			{
				num = dataBuffer.StoredCount - this.currentBufferReadCount;
			}
			Array.Copy(dataBuffer.Buffer, this.currentBufferReadCount, buffer, offset, num);
			this.currentBufferReadCount += num;
			return num;
		}

		/// <summary>
		/// Seeks the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="offset">The offset to seek to.</param>
		/// <param name="origin">The origin of the seek operation.</param>
		/// <returns>The new position in the stream.</returns>
		// Token: 0x06001394 RID: 5012 RVA: 0x00049C57 File Offset: 0x00047E57
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Sets the length of the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="value">The length in bytes to set.</param>
		// Token: 0x06001395 RID: 5013 RVA: 0x00049C5E File Offset: 0x00047E5E
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Writes to the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="buffer">The buffer to get data from.</param>
		/// <param name="offset">The offset in the buffer to start from.</param>
		/// <param name="count">The number of bytes to write.</param>
		// Token: 0x06001396 RID: 5014 RVA: 0x00049C65 File Offset: 0x00047E65
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Given the <paramref name="inputStream" /> this method returns a task which will asynchronously
		/// read the entire content of that stream and return a new synchronous stream from which the data can be read.
		/// </summary>
		/// <param name="inputStream">The input stream to asynchronously buffer.</param>
		/// <returns>A task which returns the buffered stream.</returns>
		// Token: 0x06001397 RID: 5015 RVA: 0x00049C94 File Offset: 0x00047E94
		internal static Task<BufferedReadStream> BufferStreamAsync(Stream inputStream)
		{
			BufferedReadStream bufferedReadStream = new BufferedReadStream(inputStream);
			return Task.Factory.Iterate(bufferedReadStream.BufferInputStream()).FollowAlwaysWith(delegate(Task task)
			{
				inputStream.Dispose();
			}).FollowOnSuccessWith<BufferedReadStream>(delegate(Task task)
			{
				bufferedReadStream.ResetForReading();
				return bufferedReadStream;
			});
		}

		/// <summary>
		/// Resets the stream to the begining and prepares it for reading.
		/// </summary>
		// Token: 0x06001398 RID: 5016 RVA: 0x00049CF6 File Offset: 0x00047EF6
		internal void ResetForReading()
		{
			this.currentBufferIndex = ((this.buffers.Count == 0) ? (-1) : 0);
			this.currentBufferReadCount = 0;
		}

		/// <summary>
		/// Disposes the object.
		/// </summary>
		/// <param name="disposing">True if called from Dispose; false if called from the finalizer.</param>
		// Token: 0x06001399 RID: 5017 RVA: 0x00049D16 File Offset: 0x00047F16
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		/// <summary>
		/// Returns enumeration of tasks to run to buffer the entire input stream.
		/// </summary>
		/// <returns>Enumeration of tasks to run to buffer the input stream.</returns>
		/// <remarks>This method relies on lazy eval of the enumerator, never enumerate through it synchronously.</remarks>
		// Token: 0x0600139A RID: 5018 RVA: 0x00049F7C File Offset: 0x0004817C
		private IEnumerable<Task> BufferInputStream()
		{
			while (this.inputStream != null)
			{
				BufferedReadStream.DataBuffer currentBuffer = ((this.currentBufferIndex == -1) ? null : this.buffers[this.currentBufferIndex]);
				if (currentBuffer != null && currentBuffer.FreeBytes < 1024)
				{
					currentBuffer = null;
				}
				if (currentBuffer == null)
				{
					currentBuffer = this.AddNewBuffer();
				}
				yield return Task.Factory.FromAsync((AsyncCallback asyncCallback, object asyncState) => this.inputStream.BeginRead(currentBuffer.Buffer, currentBuffer.OffsetToWriteTo, currentBuffer.FreeBytes, asyncCallback, asyncState), delegate(IAsyncResult asyncResult)
				{
					try
					{
						int num = this.inputStream.EndRead(asyncResult);
						if (num == 0)
						{
							this.inputStream = null;
						}
						else
						{
							currentBuffer.MarkBytesAsWritten(num);
						}
					}
					catch (Exception ex)
					{
						if (!ExceptionUtils.IsCatchableExceptionType(ex))
						{
							throw;
						}
						this.inputStream = null;
						throw;
					}
				}, null);
			}
			yield break;
		}

		/// <summary>
		/// Adds a new buffer to the list and makes it the current buffer.
		/// </summary>
		/// <returns>The newly added buffer.</returns>
		// Token: 0x0600139B RID: 5019 RVA: 0x00049F9C File Offset: 0x0004819C
		private BufferedReadStream.DataBuffer AddNewBuffer()
		{
			BufferedReadStream.DataBuffer dataBuffer = new BufferedReadStream.DataBuffer();
			this.buffers.Add(dataBuffer);
			this.currentBufferIndex = this.buffers.Count - 1;
			return dataBuffer;
		}

		/// <summary>
		/// List of buffers which store the data.
		/// </summary>
		// Token: 0x040006FD RID: 1789
		private readonly List<BufferedReadStream.DataBuffer> buffers;

		/// <summary>
		/// The input stream to read from. This is used only during the buffering and is set to null once we've buffered everything.
		/// </summary>
		// Token: 0x040006FE RID: 1790
		private Stream inputStream;

		/// <summary>
		/// Points to the buffer currently being processed.
		/// When writing into the buffers this points to the last buffer to which the bytes should be written.
		/// When reading from the buffers this points to the buffer from which we are currently reading.
		/// </summary>
		// Token: 0x040006FF RID: 1791
		private int currentBufferIndex;

		/// <summary>
		/// Number of bytes read from the current buffer.
		/// </summary>
		// Token: 0x04000700 RID: 1792
		private int currentBufferReadCount;

		/// <summary>
		/// Class to wrap a byte buffer used to store portion of the buffered data.
		/// </summary>
		// Token: 0x02000254 RID: 596
		private sealed class DataBuffer
		{
			/// <summary>
			/// Constructor - creates a new buffer;
			/// </summary>
			// Token: 0x0600139C RID: 5020 RVA: 0x00049FCF File Offset: 0x000481CF
			public DataBuffer()
			{
				this.buffer = new byte[65536];
				this.StoredCount = 0;
			}

			/// <summary>
			/// The byte buffer.
			/// </summary>
			// Token: 0x170003FF RID: 1023
			// (get) Token: 0x0600139D RID: 5021 RVA: 0x00049FEE File Offset: 0x000481EE
			public byte[] Buffer
			{
				get
				{
					return this.buffer;
				}
			}

			/// <summary>
			/// The offset into the buffer to which more data can be written.
			/// </summary>
			// Token: 0x17000400 RID: 1024
			// (get) Token: 0x0600139E RID: 5022 RVA: 0x00049FF6 File Offset: 0x000481F6
			public int OffsetToWriteTo
			{
				get
				{
					return this.StoredCount;
				}
			}

			/// <summary>
			/// The number of bytes stored in the buffer.
			/// </summary>
			// Token: 0x17000401 RID: 1025
			// (get) Token: 0x0600139F RID: 5023 RVA: 0x00049FFE File Offset: 0x000481FE
			// (set) Token: 0x060013A0 RID: 5024 RVA: 0x0004A006 File Offset: 0x00048206
			public int StoredCount { get; private set; }

			/// <summary>
			/// The number of bytes not yet used in the buffer.
			/// </summary>
			// Token: 0x17000402 RID: 1026
			// (get) Token: 0x060013A1 RID: 5025 RVA: 0x0004A00F File Offset: 0x0004820F
			public int FreeBytes
			{
				get
				{
					return this.buffer.Length - this.StoredCount;
				}
			}

			/// <summary>
			/// Marks specified count of bytes as written starting at the OffsetToWriteTo.
			/// </summary>
			/// <param name="count">The number of bytes to mark as written.</param>
			// Token: 0x060013A2 RID: 5026 RVA: 0x0004A020 File Offset: 0x00048220
			public void MarkBytesAsWritten(int count)
			{
				this.StoredCount += count;
			}

			/// <summary>
			/// The minimum size to ask for when reading from underlying stream.
			/// </summary>
			// Token: 0x04000701 RID: 1793
			internal const int MinReadBufferSize = 1024;

			/// <summary>
			/// The size of a buffer to allocate - use 64KB to be aligned which makes it likely that the underlying levels
			/// will be able to process the request in one go.
			/// </summary>
			// Token: 0x04000702 RID: 1794
			private const int BufferSize = 65536;

			/// <summary>
			/// The byte buffer which stored the data.
			/// </summary>
			// Token: 0x04000703 RID: 1795
			private readonly byte[] buffer;
		}
	}
}
