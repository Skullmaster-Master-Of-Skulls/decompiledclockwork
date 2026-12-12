using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Read-only stream which initially buffers all read data in order to replay it later.
	/// Once no more buffered data exists it reads from the underlying stream directly.
	/// </summary>
	// Token: 0x020000FE RID: 254
	internal sealed class BufferingReadStream : Stream
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="stream">The underlying stream to wrap. Note that only read operations will be invoked on this stream.</param>
		// Token: 0x060006C3 RID: 1731 RVA: 0x0001806B File Offset: 0x0001626B
		internal BufferingReadStream(Stream stream)
		{
			this.innerStream = stream;
			this.buffers = new LinkedList<byte[]>();
		}

		/// <summary>
		/// Determines if the stream can read - this one can.
		/// </summary>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00018085 File Offset: 0x00016285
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
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00018088 File Offset: 0x00016288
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
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0001808B File Offset: 0x0001628B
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
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0001808E File Offset: 0x0001628E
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
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00018095 File Offset: 0x00016295
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x0001809C File Offset: 0x0001629C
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
		/// true if the stream is in buffering mode; otherwise false.
		/// </summary>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x000180A3 File Offset: 0x000162A3
		internal bool IsBuffering
		{
			get
			{
				return !this.bufferingModeDisabled;
			}
		}

		/// <summary>
		/// Not supported since the stream only allows reading.
		/// </summary>
		// Token: 0x060006CB RID: 1739 RVA: 0x000180AE File Offset: 0x000162AE
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Reads data from the buffer or the underlying stream.
		/// </summary>
		/// <param name="userBuffer">The buffer to read the data to.</param>
		/// <param name="offset">The offset in the buffer to write to.</param>
		/// <param name="count">The number of bytes to read.</param>
		/// <returns>The number of bytes actually read.</returns>
		// Token: 0x060006CC RID: 1740 RVA: 0x000180B8 File Offset: 0x000162B8
		public override int Read(byte[] userBuffer, int offset, int count)
		{
			ExceptionUtils.CheckArgumentNotNull<byte[]>(userBuffer, "userBuffer");
			ExceptionUtils.CheckIntegerNotNegative(offset, "offset");
			ExceptionUtils.CheckIntegerPositive(count, "count");
			int num = 0;
			while (this.currentReadNode != null && count > 0)
			{
				byte[] value = this.currentReadNode.Value;
				int num2 = value.Length - this.positionInCurrentBuffer;
				if (num2 == count)
				{
					Buffer.BlockCopy(value, this.positionInCurrentBuffer, userBuffer, offset, count);
					num += count;
					this.MoveToNextBuffer();
					return num;
				}
				if (num2 > count)
				{
					Buffer.BlockCopy(value, this.positionInCurrentBuffer, userBuffer, offset, count);
					num += count;
					this.positionInCurrentBuffer += count;
					return num;
				}
				Buffer.BlockCopy(value, this.positionInCurrentBuffer, userBuffer, offset, num2);
				num += num2;
				offset += num2;
				count -= num2;
				this.MoveToNextBuffer();
			}
			int num3 = this.innerStream.Read(userBuffer, offset, count);
			if (!this.bufferingModeDisabled && num3 > 0)
			{
				byte[] array = new byte[num3];
				Buffer.BlockCopy(userBuffer, offset, array, 0, num3);
				this.buffers.AddLast(array);
			}
			return num + num3;
		}

		/// <summary>
		/// Seeks the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="offset">The offset to seek to.</param>
		/// <param name="origin">The origin of the seek operation.</param>
		/// <returns>The new position in the stream.</returns>
		// Token: 0x060006CD RID: 1741 RVA: 0x000181BB File Offset: 0x000163BB
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Sets the length of the stream. This operation is not supported by this stream.
		/// </summary>
		/// <param name="value">The length in bytes to set.</param>
		// Token: 0x060006CE RID: 1742 RVA: 0x000181C2 File Offset: 0x000163C2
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
		// Token: 0x060006CF RID: 1743 RVA: 0x000181C9 File Offset: 0x000163C9
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Stops the buffering mode and turns the reader into normal read mode where first
		/// the buffered data is re-read before the reads are performed on the underlying stream.
		/// </summary>
		// Token: 0x060006D0 RID: 1744 RVA: 0x000181D0 File Offset: 0x000163D0
		internal void ResetStream()
		{
			this.currentReadNode = this.buffers.First;
			this.positionInCurrentBuffer = 0;
		}

		/// <summary>
		/// Stop buffering.
		/// </summary>
		// Token: 0x060006D1 RID: 1745 RVA: 0x000181EA File Offset: 0x000163EA
		internal void StopBuffering()
		{
			this.ResetStream();
			this.bufferingModeDisabled = true;
		}

		/// <summary>
		/// Disposes the object.
		/// </summary>
		/// <param name="disposing">True if called from Dispose; false if called from the finalizer.</param>
		// Token: 0x060006D2 RID: 1746 RVA: 0x000181F9 File Offset: 0x000163F9
		protected override void Dispose(bool disposing)
		{
			if (this.bufferingModeDisabled)
			{
				if (disposing && this.innerStream != null)
				{
					this.innerStream.Dispose();
					this.innerStream = null;
				}
				base.Dispose(disposing);
			}
		}

		/// <summary>
		/// Moves the reader to the next buffer and drops already consumed
		/// data if not in buffering mode.
		/// </summary>
		// Token: 0x060006D3 RID: 1747 RVA: 0x00018227 File Offset: 0x00016427
		private void MoveToNextBuffer()
		{
			if (this.bufferingModeDisabled)
			{
				this.buffers.RemoveFirst();
				this.currentReadNode = this.buffers.First;
			}
			else
			{
				this.currentReadNode = this.currentReadNode.Next;
			}
			this.positionInCurrentBuffer = 0;
		}

		/// <summary>The list of buffered chunks of bytes as requested by callers.</summary>
		// Token: 0x0400029D RID: 669
		private readonly LinkedList<byte[]> buffers;

		/// <summary>
		/// The stream being wrapped.
		/// </summary>
		// Token: 0x0400029E RID: 670
		private Stream innerStream;

		/// <summary>The read position in the current buffer.</summary>
		// Token: 0x0400029F RID: 671
		private int positionInCurrentBuffer;

		/// <summary>
		/// true if the reader is not in buffering mode; otherwise false.
		/// </summary>
		// Token: 0x040002A0 RID: 672
		private bool bufferingModeDisabled;

		/// <summary>
		/// The current node in the buffer list to read from.
		/// </summary>
		// Token: 0x040002A1 RID: 673
		private LinkedListNode<byte[]> currentReadNode;
	}
}
