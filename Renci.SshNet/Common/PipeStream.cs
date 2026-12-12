using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// PipeStream is a thread-safe read/write data stream for use between two threads in a 
	/// single-producer/single-consumer type problem.
	/// </summary>
	/// <version>2006/10/13 1.0</version>
	/// <remarks>Update on 2008/10/9 1.1 - uses Monitor instead of Manual Reset events for more elegant synchronicity.</remarks>
	/// <license>
	/// Copyright (c) 2006 James Kolpack (james dot kolpack at google mail)
	///
	/// Permission is hereby granted, free of charge, to any person obtaining a copy of this software and 
	/// associated documentation files (the "Software"), to deal in the Software without restriction, 
	/// including without limitation the rights to use, copy, modify, merge, publish, distribute, 
	/// sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is 
	/// furnished to do so, subject to the following conditions:
	///
	/// The above copyright notice and this permission notice shall be included in all copies or 
	/// substantial portions of the Software.
	///
	/// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, 
	/// INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR 
	/// PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE 
	/// LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT 
	/// OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR 
	/// OTHER DEALINGS IN THE SOFTWARE.
	/// </license>
	// Token: 0x020000F8 RID: 248
	public class PipeStream : Stream
	{
		/// <summary>
		/// Gets or sets the maximum number of bytes to store in the buffer.
		/// </summary>
		/// <value>The length of the max buffer.</value>
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x000247C5 File Offset: 0x000229C5
		// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x000247CD File Offset: 0x000229CD
		public long MaxBufferLength
		{
			get
			{
				return this._maxBufferLength;
			}
			set
			{
				this._maxBufferLength = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to block last read method before the buffer is empty.
		/// When true, Read() will block until it can fill the passed in buffer and count.
		/// When false, Read() will not block, returning all the available buffer data.
		/// </summary>
		/// <remarks>
		/// Setting to true will remove the possibility of ending a stream reader prematurely.
		/// </remarks>
		/// <value>
		/// 	<c>true</c> if block last read method before the buffer is empty; otherwise, <c>false</c>.
		/// </value>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x000247D6 File Offset: 0x000229D6
		// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x000247F0 File Offset: 0x000229F0
		public bool BlockLastReadBuffer
		{
			get
			{
				if (this._isDisposed)
				{
					throw this.CreateObjectDisposedException();
				}
				return this._canBlockLastRead;
			}
			set
			{
				if (this._isDisposed)
				{
					throw this.CreateObjectDisposedException();
				}
				this._canBlockLastRead = value;
				if (!this._canBlockLastRead)
				{
					Queue<byte> buffer = this._buffer;
					lock (buffer)
					{
						Monitor.Pulse(this._buffer);
					}
				}
			}
		}

		/// <summary>
		/// When overridden in a derived class, clears all buffers for this stream and causes any buffered data to be written to the underlying device.
		/// </summary>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		/// <remarks>
		/// Once flushed, any subsequent read operations no longer block until requested bytes are available. Any write operation reactivates blocking
		/// reads.
		/// </remarks>
		// Token: 0x06000ABA RID: 2746 RVA: 0x00024854 File Offset: 0x00022A54
		public override void Flush()
		{
			if (this._isDisposed)
			{
				throw this.CreateObjectDisposedException();
			}
			this._isFlushed = true;
			Queue<byte> buffer = this._buffer;
			lock (buffer)
			{
				Monitor.Pulse(this._buffer);
			}
		}

		/// <summary>
		/// When overridden in a derived class, sets the position within the current stream.
		/// </summary>
		/// <returns>
		/// The new position within the current stream.
		/// </returns>
		/// <param name="offset">A byte offset relative to the origin parameter.</param>
		/// <param name="origin">A value of type <see cref="T:System.IO.SeekOrigin" /> indicating the reference point used to obtain the new position.</param>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking, such as if the stream is constructed from a pipe or console output.</exception>
		// Token: 0x06000ABB RID: 2747 RVA: 0x0000CB58 File Offset: 0x0000AD58
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// When overridden in a derived class, sets the length of the current stream.
		/// </summary>
		/// <param name="value">The desired length of the current stream in bytes.</param>
		/// <exception cref="T:System.NotSupportedException">The stream does not support both writing and seeking, such as if the stream is constructed from a pipe or console output.</exception>
		// Token: 0x06000ABC RID: 2748 RVA: 0x0000CB58 File Offset: 0x0000AD58
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// When overridden in a derived class, reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read.
		/// </summary>
		/// <returns>
		/// The total number of bytes read into the buffer. This can be less than the number of bytes requested if that many bytes are not currently available, or zero if the stream is closed or end of the stream has been reached.
		/// </returns>
		/// <param name="offset">The zero-based byte offset in buffer at which to begin storing the data read from the current stream.</param>
		/// <param name="count">The maximum number of bytes to be read from the current stream.</param>
		/// <param name="buffer">An array of bytes. When this method returns, the buffer contains the specified byte array with the values between offset and (offset + count - 1) replaced by the bytes read from the current source.</param>
		/// <exception cref="T:System.ArgumentException">The sum of offset and count is larger than the buffer length.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">offset or count is negative.</exception>
		// Token: 0x06000ABD RID: 2749 RVA: 0x000248B0 File Offset: 0x00022AB0
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (offset != 0)
			{
				throw new NotSupportedException("Offsets with value of non-zero are not supported");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException("The sum of offset and count is greater than the buffer length.");
			}
			if (offset < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "offset or count is negative.");
			}
			if (this.BlockLastReadBuffer && (long)count >= this._maxBufferLength)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "count({0}) > mMaxBufferLength({1})", new object[] { count, this._maxBufferLength }));
			}
			if (this._isDisposed)
			{
				throw this.CreateObjectDisposedException();
			}
			if (count == 0)
			{
				return 0;
			}
			int num = 0;
			Queue<byte> buffer2 = this._buffer;
			lock (buffer2)
			{
				while (!this._isDisposed && !this.ReadAvailable(count))
				{
					Monitor.Wait(this._buffer);
				}
				if (this._isDisposed)
				{
					return 0;
				}
				while (num < count && this._buffer.Count > 0)
				{
					buffer[num] = this._buffer.Dequeue();
					num++;
				}
				Monitor.Pulse(this._buffer);
			}
			return num;
		}

		/// <summary>
		/// Returns true if there are
		/// </summary>
		/// <param name="count">The count.</param>
		/// <returns><c>True</c> if data available; otherwise<c>false</c>.</returns>
		// Token: 0x06000ABE RID: 2750 RVA: 0x000249E8 File Offset: 0x00022BE8
		private bool ReadAvailable(int count)
		{
			long length = this.Length;
			return (this._isFlushed || length >= (long)count) && (length >= (long)(count + 1) || !this.BlockLastReadBuffer);
		}

		/// <summary>
		/// When overridden in a derived class, writes a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written.
		/// </summary>
		/// <param name="offset">The zero-based byte offset in buffer at which to begin copying bytes to the current stream.</param>
		/// <param name="count">The number of bytes to be written to the current stream.</param>
		/// <param name="buffer">An array of bytes. This method copies count bytes from buffer to the current stream.</param>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs.</exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of offset and count is greater than the buffer length.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">offset or count is negative.</exception>
		// Token: 0x06000ABF RID: 2751 RVA: 0x00024A20 File Offset: 0x00022C20
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentException("The sum of offset and count is greater than the buffer length.");
			}
			if (offset < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "offset or count is negative.");
			}
			if (this._isDisposed)
			{
				throw this.CreateObjectDisposedException();
			}
			if (count == 0)
			{
				return;
			}
			Queue<byte> buffer2 = this._buffer;
			lock (buffer2)
			{
				while (this.Length >= this._maxBufferLength)
				{
					Monitor.Wait(this._buffer);
				}
				this._isFlushed = false;
				for (int i = offset; i < offset + count; i++)
				{
					this._buffer.Enqueue(buffer[i]);
				}
				Monitor.Pulse(this._buffer);
			}
		}

		/// <summary>
		/// Releases the unmanaged resources used by the Stream and optionally releases the managed resources.
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		/// <remarks>
		/// Disposing a <see cref="T:Renci.SshNet.Common.PipeStream" /> will interrupt blocking read and write operations.
		/// </remarks>
		// Token: 0x06000AC0 RID: 2752 RVA: 0x00024AF0 File Offset: 0x00022CF0
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (!this._isDisposed)
			{
				Queue<byte> buffer = this._buffer;
				lock (buffer)
				{
					this._isDisposed = true;
					Monitor.Pulse(this._buffer);
				}
			}
		}

		/// <summary>
		/// When overridden in a derived class, gets a value indicating whether the current stream supports reading.
		/// </summary>
		/// <returns>
		/// true if the stream supports reading; otherwise, false.
		/// </returns>
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00024B4C File Offset: 0x00022D4C
		public override bool CanRead
		{
			get
			{
				return !this._isDisposed;
			}
		}

		/// <summary>
		/// When overridden in a derived class, gets a value indicating whether the current stream supports seeking.
		/// </summary>
		/// <returns>
		/// <c>true</c> if the stream supports seeking; otherwise, <c>false</c>.
		///             </returns>
		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x0000CAD2 File Offset: 0x0000ACD2
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// When overridden in a derived class, gets a value indicating whether the current stream supports writing.
		/// </summary>
		/// <returns>
		/// <c>true</c> if the stream supports writing; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x00024B4C File Offset: 0x00022D4C
		public override bool CanWrite
		{
			get
			{
				return !this._isDisposed;
			}
		}

		/// <summary>
		/// When overridden in a derived class, gets the length in bytes of the stream.
		/// </summary>
		/// <returns>
		/// A long value representing the length of the stream in bytes.
		/// </returns>
		/// <exception cref="T:System.NotSupportedException">A class derived from Stream does not support seeking.</exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed.</exception>
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x00024B57 File Offset: 0x00022D57
		public override long Length
		{
			get
			{
				if (this._isDisposed)
				{
					throw this.CreateObjectDisposedException();
				}
				return (long)this._buffer.Count;
			}
		}

		/// <summary>
		/// When overridden in a derived class, gets or sets the position within the current stream.
		/// </summary>
		/// <returns>
		/// The current position within the stream.
		/// </returns>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking.</exception>
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x0000CB54 File Offset: 0x0000AD54
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x0000CB58 File Offset: 0x0000AD58
		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00024B74 File Offset: 0x00022D74
		private ObjectDisposedException CreateObjectDisposedException()
		{
			return new ObjectDisposedException(base.GetType().FullName);
		}

		/// <summary>
		/// Queue of bytes provides the datastructure for transmitting from an
		/// input stream to an output stream.
		/// </summary>
		/// <remarks>Possible more effecient ways to accomplish this.</remarks>
		// Token: 0x040003FC RID: 1020
		private readonly Queue<byte> _buffer = new Queue<byte>();

		/// <summary>
		/// Indicates that the input stream has been flushed and that
		/// all remaining data should be written to the output stream.
		/// </summary>
		// Token: 0x040003FD RID: 1021
		private bool _isFlushed;

		/// <summary>
		/// Maximum number of bytes to store in the buffer.
		/// </summary>
		// Token: 0x040003FE RID: 1022
		private long _maxBufferLength = 209715200L;

		/// <summary>
		/// Setting this to true will cause Read() to block if it appears
		/// that it will run out of data.
		/// </summary>
		// Token: 0x040003FF RID: 1023
		private bool _canBlockLastRead;

		/// <summary>
		/// Indicates whether the current <see cref="T:Renci.SshNet.Common.PipeStream" /> is disposed.
		/// </summary>
		// Token: 0x04000400 RID: 1024
		private bool _isDisposed;
	}
}
