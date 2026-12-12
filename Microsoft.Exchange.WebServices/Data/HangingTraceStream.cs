using System;
using System.IO;
using System.Text;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// A stream that traces everything it returns from its Read() call.
	/// That trace may be retrieved at the end of the stream.
	/// </summary>
	// Token: 0x02000298 RID: 664
	internal class HangingTraceStream : Stream
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.HangingTraceStream" /> class.
		/// </summary>
		/// <param name="stream">The stream.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06001761 RID: 5985 RVA: 0x0003FA96 File Offset: 0x0003EA96
		internal HangingTraceStream(Stream stream, ExchangeService service)
		{
			this.underlyingStream = stream;
			this.service = service;
		}

		/// <summary>
		/// Gets a value indicating whether the current stream supports reading.
		/// </summary>
		/// <returns>true</returns>
		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001762 RID: 5986 RVA: 0x0003FAAC File Offset: 0x0003EAAC
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current stream supports seeking.
		/// </summary>
		/// <returns>false</returns>
		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001763 RID: 5987 RVA: 0x0003FAAF File Offset: 0x0003EAAF
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current stream supports writing.
		/// </summary>
		/// <returns>false</returns>
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x0003FAB2 File Offset: 0x0003EAB2
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// When overridden in a derived class, clears all buffers for this stream and causes any buffered data to be written to the underlying device.
		/// </summary>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs. </exception>
		// Token: 0x06001765 RID: 5989 RVA: 0x0003FAB5 File Offset: 0x0003EAB5
		public override void Flush()
		{
		}

		/// <summary>
		/// Gets the length in bytes of the stream.
		/// </summary>
		/// <returns>A long value representing the length of the stream in bytes.</returns>
		/// <exception cref="T:System.NotSupportedException">This class does not support seeking. </exception>
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001766 RID: 5990 RVA: 0x0003FAB7 File Offset: 0x0003EAB7
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Gets or sets the position within the current stream.
		/// </summary>
		/// <value></value>
		/// <returns>The current position within the stream.</returns>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking. </exception>
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x0003FABE File Offset: 0x0003EABE
		// (set) Token: 0x06001768 RID: 5992 RVA: 0x0003FAC5 File Offset: 0x0003EAC5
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
		/// When overridden in a derived class, reads a sequence of bytes from the current stream and advances the position within the stream by the number of bytes read.
		/// </summary>
		/// <param name="buffer">An array of bytes. When this method returns, the buffer contains the specified byte array with the values between <paramref name="offset" /> and (<paramref name="offset" /> + <paramref name="count" /> - 1) replaced by the bytes read from the current source.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin storing the data read from the current stream.</param>
		/// <param name="count">The maximum number of bytes to be read from the current stream.</param>
		/// <returns>
		/// The total number of bytes read into the buffer. This can be less than the number of bytes requested if that many bytes are not currently available, or zero (0) if the end of the stream has been reached.
		/// </returns>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is larger than the buffer length. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///     <paramref name="buffer" /> is null. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///     <paramref name="offset" /> or <paramref name="count" /> is negative. </exception>
		/// <exception cref="T:System.IO.IOException">An I/O error occurs. </exception>
		/// <exception cref="T:System.NotSupportedException">The stream does not support reading. </exception>
		/// <exception cref="T:System.ObjectDisposedException">Methods were called after the stream was closed. </exception>
		// Token: 0x06001769 RID: 5993 RVA: 0x0003FACC File Offset: 0x0003EACC
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = this.underlyingStream.Read(buffer, offset, count);
			if (HangingServiceRequestBase.LogAllWireBytes)
			{
				string @string = Encoding.UTF8.GetString(buffer, offset, num);
				string text = string.Format("HangingTraceStream ID [{0}] returned {1} bytes. Bytes returned: [{2}]", this.GetHashCode(), num, @string);
				this.service.TraceMessage(TraceFlags.DebugMessage, text);
			}
			if (this.responseCopy != null)
			{
				this.responseCopy.Write(buffer, offset, num);
			}
			return num;
		}

		/// <summary>
		/// Sets the position within the current stream.
		/// </summary>
		/// <param name="offset">A byte offset relative to the <paramref name="origin" /> parameter.</param>
		/// <param name="origin">A value of type <see cref="T:System.IO.SeekOrigin" /> indicating the reference point used to obtain the new position.</param>
		/// <returns>
		/// The new position within the current stream.
		/// </returns>
		/// <exception cref="T:System.NotSupportedException">The stream does not support seeking. </exception>
		// Token: 0x0600176A RID: 5994 RVA: 0x0003FB43 File Offset: 0x0003EB43
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Sets the length of the current stream.
		/// </summary>
		/// <param name="value">The desired length of the current stream in bytes.</param>
		/// <exception cref="T:System.NotSupportedException">The stream does not support both writing and seeking, such as if the stream is constructed from a pipe or console output. </exception>
		// Token: 0x0600176B RID: 5995 RVA: 0x0003FB4A File Offset: 0x0003EB4A
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Writes a sequence of bytes to the current stream and advances the current position within this stream by the number of bytes written.
		/// </summary>
		/// <param name="buffer">An array of bytes. This method copies <paramref name="count" /> bytes from <paramref name="buffer" /> to the current stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin copying bytes to the current stream.</param>
		/// <param name="count">The number of bytes to be written to the current stream.</param>
		/// <exception cref="T:System.NotSupportedException">The stream does not support writing. </exception>
		// Token: 0x0600176C RID: 5996 RVA: 0x0003FB51 File Offset: 0x0003EB51
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Sets the response copy.
		/// </summary>
		/// <param name="responseCopy">A copy of the response.</param>
		/// <returns>A copy of the response.</returns>
		// Token: 0x0600176D RID: 5997 RVA: 0x0003FB58 File Offset: 0x0003EB58
		internal void SetResponseCopy(MemoryStream responseCopy)
		{
			this.responseCopy = responseCopy;
		}

		// Token: 0x04001353 RID: 4947
		private Stream underlyingStream;

		// Token: 0x04001354 RID: 4948
		private ExchangeService service;

		// Token: 0x04001355 RID: 4949
		private MemoryStream responseCopy;
	}
}
