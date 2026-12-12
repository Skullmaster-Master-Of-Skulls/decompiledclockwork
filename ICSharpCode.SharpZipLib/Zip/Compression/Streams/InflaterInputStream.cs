using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip.Compression.Streams
{
	/// <summary>
	/// This filter stream is used to decompress data compressed using the "deflate"
	/// format. The "deflate" format is described in RFC 1951.
	///
	/// This stream may form the basis for other decompression filters, such
	/// as the <see cref="T:ICSharpCode.SharpZipLib.GZip.GZipInputStream">GZipInputStream</see>.
	///
	/// Author of the original java version : John Leuner.
	/// </summary>
	// Token: 0x0200000D RID: 13
	public class InflaterInputStream : Stream
	{
		/// <summary>
		/// Create an InflaterInputStream with the default decompressor
		/// and a default buffer size of 4KB.
		/// </summary>
		/// <param name="baseInputStream">
		/// The InputStream to read bytes from
		/// </param>
		// Token: 0x06000072 RID: 114 RVA: 0x00003B64 File Offset: 0x00002B64
		public InflaterInputStream(Stream baseInputStream)
			: this(baseInputStream, new Inflater(), 4096)
		{
		}

		/// <summary>
		/// Create an InflaterInputStream with the specified decompressor
		/// and a default buffer size of 4KB.
		/// </summary>
		/// <param name="baseInputStream">
		/// The source of input data
		/// </param>
		/// <param name="inf">
		/// The decompressor used to decompress data read from baseInputStream
		/// </param>
		// Token: 0x06000073 RID: 115 RVA: 0x00003B77 File Offset: 0x00002B77
		public InflaterInputStream(Stream baseInputStream, Inflater inf)
			: this(baseInputStream, inf, 4096)
		{
		}

		/// <summary>
		/// Create an InflaterInputStream with the specified decompressor
		/// and the specified buffer size.
		/// </summary>
		/// <param name="baseInputStream">
		/// The InputStream to read bytes from
		/// </param>
		/// <param name="inflater">
		/// The decompressor to use
		/// </param>
		/// <param name="bufferSize">
		/// Size of the buffer to use
		/// </param>
		// Token: 0x06000074 RID: 116 RVA: 0x00003B88 File Offset: 0x00002B88
		public InflaterInputStream(Stream baseInputStream, Inflater inflater, int bufferSize)
		{
			if (baseInputStream == null)
			{
				throw new ArgumentNullException("baseInputStream");
			}
			if (inflater == null)
			{
				throw new ArgumentNullException("inflater");
			}
			if (bufferSize <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferSize");
			}
			this.baseInputStream = baseInputStream;
			this.inf = inflater;
			this.inputBuffer = new InflaterInputBuffer(baseInputStream, bufferSize);
		}

		/// <summary>
		/// Get/set flag indicating ownership of underlying stream.
		/// When the flag is true <see cref="M:ICSharpCode.SharpZipLib.Zip.Compression.Streams.InflaterInputStream.Close" /> will close the underlying stream also.
		/// </summary>
		/// <remarks>
		/// The default value is true.
		/// </remarks>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003BE8 File Offset: 0x00002BE8
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003BF0 File Offset: 0x00002BF0
		public bool IsStreamOwner
		{
			get
			{
				return this.isStreamOwner;
			}
			set
			{
				this.isStreamOwner = value;
			}
		}

		/// <summary>
		/// Skip specified number of bytes of uncompressed data
		/// </summary>
		/// <param name="count">
		/// Number of bytes to skip
		/// </param>
		/// <returns>
		/// The number of bytes skipped, zero if the end of 
		/// stream has been reached
		/// </returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// <paramref name="count">The number of bytes</paramref> to skip is less than or equal to zero.
		/// </exception>
		// Token: 0x06000077 RID: 119 RVA: 0x00003BFC File Offset: 0x00002BFC
		public long Skip(long count)
		{
			if (count <= 0L)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.baseInputStream.CanSeek)
			{
				this.baseInputStream.Seek(count, SeekOrigin.Current);
				return count;
			}
			int num = 2048;
			if (count < (long)num)
			{
				num = (int)count;
			}
			byte[] array = new byte[num];
			int num2 = 1;
			long num3 = count;
			while (num3 > 0L && num2 > 0)
			{
				if (num3 < (long)num)
				{
					num = (int)num3;
				}
				num2 = this.baseInputStream.Read(array, 0, num);
				num3 -= (long)num2;
			}
			return count - num3;
		}

		/// <summary>
		/// Clear any cryptographic state.
		/// </summary>		
		// Token: 0x06000078 RID: 120 RVA: 0x00003C79 File Offset: 0x00002C79
		protected void StopDecrypting()
		{
			this.inputBuffer.CryptoTransform = null;
		}

		/// <summary>
		/// Returns 0 once the end of the stream (EOF) has been reached.
		/// Otherwise returns 1.
		/// </summary>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003C87 File Offset: 0x00002C87
		public virtual int Available
		{
			get
			{
				if (!this.inf.IsFinished)
				{
					return 1;
				}
				return 0;
			}
		}

		/// <summary>
		/// Fills the buffer with more data to decompress.
		/// </summary>
		/// <exception cref="T:ICSharpCode.SharpZipLib.SharpZipBaseException">
		/// Stream ends early
		/// </exception>
		// Token: 0x0600007A RID: 122 RVA: 0x00003C9C File Offset: 0x00002C9C
		protected void Fill()
		{
			if (this.inputBuffer.Available <= 0)
			{
				this.inputBuffer.Fill();
				if (this.inputBuffer.Available <= 0)
				{
					throw new SharpZipBaseException("Unexpected EOF");
				}
			}
			this.inputBuffer.SetInflaterInput(this.inf);
		}

		/// <summary>
		/// Gets a value indicating whether the current stream supports reading
		/// </summary>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00003CEC File Offset: 0x00002CEC
		public override bool CanRead
		{
			get
			{
				return this.baseInputStream.CanRead;
			}
		}

		/// <summary>
		/// Gets a value of false indicating seeking is not supported for this stream.
		/// </summary>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003CF9 File Offset: 0x00002CF9
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets a value of false indicating that this stream is not writeable.
		/// </summary>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00003CFC File Offset: 0x00002CFC
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// A value representing the length of the stream in bytes.
		/// </summary>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003CFF File Offset: 0x00002CFF
		public override long Length
		{
			get
			{
				return (long)this.inputBuffer.RawLength;
			}
		}

		/// <summary>
		/// The current position within the stream.
		/// Throws a NotSupportedException when attempting to set the position
		/// </summary>
		/// <exception cref="T:System.NotSupportedException">Attempting to set the position</exception>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003D0D File Offset: 0x00002D0D
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00003D1A File Offset: 0x00002D1A
		public override long Position
		{
			get
			{
				return this.baseInputStream.Position;
			}
			set
			{
				throw new NotSupportedException("InflaterInputStream Position not supported");
			}
		}

		/// <summary>
		/// Flushes the baseInputStream
		/// </summary>
		// Token: 0x06000081 RID: 129 RVA: 0x00003D26 File Offset: 0x00002D26
		public override void Flush()
		{
			this.baseInputStream.Flush();
		}

		/// <summary>
		/// Sets the position within the current stream
		/// Always throws a NotSupportedException
		/// </summary>
		/// <param name="offset">The relative offset to seek to.</param>
		/// <param name="origin">The <see cref="T:System.IO.SeekOrigin" /> defining where to seek from.</param>
		/// <returns>The new position in the stream.</returns>
		/// <exception cref="T:System.NotSupportedException">Any access</exception>
		// Token: 0x06000082 RID: 130 RVA: 0x00003D33 File Offset: 0x00002D33
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException("Seek not supported");
		}

		/// <summary>
		/// Set the length of the current stream
		/// Always throws a NotSupportedException
		/// </summary>
		/// <param name="value">The new length value for the stream.</param>
		/// <exception cref="T:System.NotSupportedException">Any access</exception>
		// Token: 0x06000083 RID: 131 RVA: 0x00003D3F File Offset: 0x00002D3F
		public override void SetLength(long value)
		{
			throw new NotSupportedException("InflaterInputStream SetLength not supported");
		}

		/// <summary>
		/// Writes a sequence of bytes to stream and advances the current position
		/// This method always throws a NotSupportedException
		/// </summary>
		/// <param name="buffer">Thew buffer containing data to write.</param>
		/// <param name="offset">The offset of the first byte to write.</param>
		/// <param name="count">The number of bytes to write.</param>
		/// <exception cref="T:System.NotSupportedException">Any access</exception>
		// Token: 0x06000084 RID: 132 RVA: 0x00003D4B File Offset: 0x00002D4B
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException("InflaterInputStream Write not supported");
		}

		/// <summary>
		/// Writes one byte to the current stream and advances the current position
		/// Always throws a NotSupportedException
		/// </summary>
		/// <param name="value">The byte to write.</param>
		/// <exception cref="T:System.NotSupportedException">Any access</exception>
		// Token: 0x06000085 RID: 133 RVA: 0x00003D57 File Offset: 0x00002D57
		public override void WriteByte(byte value)
		{
			throw new NotSupportedException("InflaterInputStream WriteByte not supported");
		}

		/// <summary>
		/// Entry point to begin an asynchronous write.  Always throws a NotSupportedException.
		/// </summary>
		/// <param name="buffer">The buffer to write data from</param>
		/// <param name="offset">Offset of first byte to write</param>
		/// <param name="count">The maximum number of bytes to write</param>
		/// <param name="callback">The method to be called when the asynchronous write operation is completed</param>
		/// <param name="state">A user-provided object that distinguishes this particular asynchronous write request from other requests</param>
		/// <returns>An <see cref="T:System.IAsyncResult">IAsyncResult</see> that references the asynchronous write</returns>
		/// <exception cref="T:System.NotSupportedException">Any access</exception>
		// Token: 0x06000086 RID: 134 RVA: 0x00003D63 File Offset: 0x00002D63
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException("InflaterInputStream BeginWrite not supported");
		}

		/// <summary>
		/// Closes the input stream.  When <see cref="P:ICSharpCode.SharpZipLib.Zip.Compression.Streams.InflaterInputStream.IsStreamOwner"></see>
		/// is true the underlying stream is also closed.
		/// </summary>
		// Token: 0x06000087 RID: 135 RVA: 0x00003D6F File Offset: 0x00002D6F
		public override void Close()
		{
			if (!this.isClosed)
			{
				this.isClosed = true;
				if (this.isStreamOwner)
				{
					this.baseInputStream.Close();
				}
			}
		}

		/// <summary>
		/// Reads decompressed data into the provided buffer byte array
		/// </summary>
		/// <param name="buffer">
		/// The array to read and decompress data into
		/// </param>
		/// <param name="offset">
		/// The offset indicating where the data should be placed
		/// </param>
		/// <param name="count">
		/// The number of bytes to decompress
		/// </param>
		/// <returns>The number of bytes read.  Zero signals the end of stream</returns>
		/// <exception cref="T:ICSharpCode.SharpZipLib.SharpZipBaseException">
		/// Inflater needs a dictionary
		/// </exception>
		// Token: 0x06000088 RID: 136 RVA: 0x00003D94 File Offset: 0x00002D94
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.inf.IsNeedingDictionary)
			{
				throw new SharpZipBaseException("Need a dictionary");
			}
			int num = count;
			for (;;)
			{
				int num2 = this.inf.Inflate(buffer, offset, num);
				offset += num2;
				num -= num2;
				if (num == 0 || this.inf.IsFinished)
				{
					goto IL_0065;
				}
				if (this.inf.IsNeedingInput)
				{
					this.Fill();
				}
				else if (num2 == 0)
				{
					break;
				}
			}
			throw new ZipException("Dont know what to do");
			IL_0065:
			return count - num;
		}

		/// <summary>
		/// Decompressor for this stream
		/// </summary>
		// Token: 0x04000050 RID: 80
		protected Inflater inf;

		/// <summary>
		/// <see cref="T:ICSharpCode.SharpZipLib.Zip.Compression.Streams.InflaterInputBuffer">Input buffer</see> for this stream.
		/// </summary>
		// Token: 0x04000051 RID: 81
		protected InflaterInputBuffer inputBuffer;

		/// <summary>
		/// Base stream the inflater reads from.
		/// </summary>
		// Token: 0x04000052 RID: 82
		private Stream baseInputStream;

		/// <summary>
		/// The compressed size
		/// </summary>
		// Token: 0x04000053 RID: 83
		protected long csize;

		/// <summary>
		/// Flag indicating wether this instance has been closed or not.
		/// </summary>
		// Token: 0x04000054 RID: 84
		private bool isClosed;

		/// <summary>
		/// Flag indicating wether this instance is designated the stream owner.
		/// When closing if this flag is true the underlying stream is closed.
		/// </summary>
		// Token: 0x04000055 RID: 85
		private bool isStreamOwner = true;
	}
}
