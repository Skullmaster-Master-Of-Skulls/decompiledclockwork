using System;
using System.IO;

namespace Ionic.Crc
{
	/// <summary>
	/// A Stream that calculates a CRC32 (a checksum) on all bytes read,
	/// or on all bytes written.
	/// </summary>
	///
	/// <remarks>
	/// <para>
	/// This class can be used to verify the CRC of a ZipEntry when
	/// reading from a stream, or to calculate a CRC when writing to a
	/// stream.  The stream should be used to either read, or write, but
	/// not both.  If you intermix reads and writes, the results are not
	/// defined.
	/// </para>
	///
	/// <para>
	/// This class is intended primarily for use internally by the
	/// DotNetZip library.
	/// </para>
	/// </remarks>
	// Token: 0x02000020 RID: 32
	public class CrcCalculatorStream : Stream, IDisposable
	{
		/// <summary>
		/// The default constructor.
		/// </summary>
		/// <remarks>
		///   <para>
		///     Instances returned from this constructor will leave the underlying
		///     stream open upon Close().  The stream uses the default CRC32
		///     algorithm, which implies a polynomial of 0xEDB88320.
		///   </para>
		/// </remarks>
		/// <param name="stream">The underlying stream</param>
		// Token: 0x06000129 RID: 297 RVA: 0x0000B2CA File Offset: 0x000094CA
		public CrcCalculatorStream(Stream stream)
			: this(true, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		/// <summary>
		///   The constructor allows the caller to specify how to handle the
		///   underlying stream at close.
		/// </summary>
		/// <remarks>
		///   <para>
		///     The stream uses the default CRC32 algorithm, which implies a
		///     polynomial of 0xEDB88320.
		///   </para>
		/// </remarks>
		/// <param name="stream">The underlying stream</param>
		/// <param name="leaveOpen">true to leave the underlying stream
		/// open upon close of the <c>CrcCalculatorStream</c>; false otherwise.</param>
		// Token: 0x0600012A RID: 298 RVA: 0x0000B2DA File Offset: 0x000094DA
		public CrcCalculatorStream(Stream stream, bool leaveOpen)
			: this(leaveOpen, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		/// <summary>
		///   A constructor allowing the specification of the length of the stream
		///   to read.
		/// </summary>
		/// <remarks>
		///   <para>
		///     The stream uses the default CRC32 algorithm, which implies a
		///     polynomial of 0xEDB88320.
		///   </para>
		///   <para>
		///     Instances returned from this constructor will leave the underlying
		///     stream open upon Close().
		///   </para>
		/// </remarks>
		/// <param name="stream">The underlying stream</param>
		/// <param name="length">The length of the stream to slurp</param>
		// Token: 0x0600012B RID: 299 RVA: 0x0000B2EA File Offset: 0x000094EA
		public CrcCalculatorStream(Stream stream, long length)
			: this(true, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		/// <summary>
		///   A constructor allowing the specification of the length of the stream
		///   to read, as well as whether to keep the underlying stream open upon
		///   Close().
		/// </summary>
		/// <remarks>
		///   <para>
		///     The stream uses the default CRC32 algorithm, which implies a
		///     polynomial of 0xEDB88320.
		///   </para>
		/// </remarks>
		/// <param name="stream">The underlying stream</param>
		/// <param name="length">The length of the stream to slurp</param>
		/// <param name="leaveOpen">true to leave the underlying stream
		/// open upon close of the <c>CrcCalculatorStream</c>; false otherwise.</param>
		// Token: 0x0600012C RID: 300 RVA: 0x0000B306 File Offset: 0x00009506
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen)
			: this(leaveOpen, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		/// <summary>
		///   A constructor allowing the specification of the length of the stream
		///   to read, as well as whether to keep the underlying stream open upon
		///   Close(), and the CRC32 instance to use.
		/// </summary>
		/// <remarks>
		///   <para>
		///     The stream uses the specified CRC32 instance, which allows the
		///     application to specify how the CRC gets calculated.
		///   </para>
		/// </remarks>
		/// <param name="stream">The underlying stream</param>
		/// <param name="length">The length of the stream to slurp</param>
		/// <param name="leaveOpen">true to leave the underlying stream
		/// open upon close of the <c>CrcCalculatorStream</c>; false otherwise.</param>
		/// <param name="crc32">the CRC32 instance to use to calculate the CRC32</param>
		// Token: 0x0600012D RID: 301 RVA: 0x0000B322 File Offset: 0x00009522
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen, CRC32 crc32)
			: this(leaveOpen, length, stream, crc32)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000B33F File Offset: 0x0000953F
		private CrcCalculatorStream(bool leaveOpen, long length, Stream stream, CRC32 crc32)
		{
			this._innerStream = stream;
			this._Crc32 = crc32 ?? new CRC32();
			this._lengthLimit = length;
			this._leaveOpen = leaveOpen;
		}

		/// <summary>
		///   Gets the total number of bytes run through the CRC32 calculator.
		/// </summary>
		///
		/// <remarks>
		///   This is either the total number of bytes read, or the total number of
		///   bytes written, depending on the direction of this stream.
		/// </remarks>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000B376 File Offset: 0x00009576
		public long TotalBytesSlurped
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
		}

		/// <summary>
		///   Provides the current CRC for all blocks slurped in.
		/// </summary>
		/// <remarks>
		///   <para>
		///     The running total of the CRC is kept as data is written or read
		///     through the stream.  read this property after all reads or writes to
		///     get an accurate CRC for the entire stream.
		///   </para>
		/// </remarks>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000B383 File Offset: 0x00009583
		public int Crc
		{
			get
			{
				return this._Crc32.Crc32Result;
			}
		}

		/// <summary>
		///   Indicates whether the underlying stream will be left open when the
		///   <c>CrcCalculatorStream</c> is Closed.
		/// </summary>
		/// <remarks>
		///   <para>
		///     Set this at any point before calling <see cref="!:Close()" />.
		///   </para>
		/// </remarks>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000B390 File Offset: 0x00009590
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000B398 File Offset: 0x00009598
		public bool LeaveOpen
		{
			get
			{
				return this._leaveOpen;
			}
			set
			{
				this._leaveOpen = value;
			}
		}

		/// <summary>
		/// Read from the stream
		/// </summary>
		/// <param name="buffer">the buffer to read</param>
		/// <param name="offset">the offset at which to start</param>
		/// <param name="count">the number of bytes to read</param>
		/// <returns>the number of bytes actually read</returns>
		// Token: 0x06000133 RID: 307 RVA: 0x0000B3A4 File Offset: 0x000095A4
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = count;
			if (this._lengthLimit != CrcCalculatorStream.UnsetLengthLimit)
			{
				if (this._Crc32.TotalBytesRead >= this._lengthLimit)
				{
					return 0;
				}
				long num2 = this._lengthLimit - this._Crc32.TotalBytesRead;
				if (num2 < (long)count)
				{
					num = (int)num2;
				}
			}
			int num3 = this._innerStream.Read(buffer, offset, num);
			if (num3 > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, num3);
			}
			return num3;
		}

		/// <summary>
		/// Write to the stream.
		/// </summary>
		/// <param name="buffer">the buffer from which to write</param>
		/// <param name="offset">the offset at which to start writing</param>
		/// <param name="count">the number of bytes to write</param>
		// Token: 0x06000134 RID: 308 RVA: 0x0000B412 File Offset: 0x00009612
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, count);
			}
			this._innerStream.Write(buffer, offset, count);
		}

		/// <summary>
		/// Indicates whether the stream supports reading.
		/// </summary>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000B434 File Offset: 0x00009634
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		/// <summary>
		///   Indicates whether the stream supports seeking.
		/// </summary>
		/// <remarks>
		///   <para>
		///     Always returns false.
		///   </para>
		/// </remarks>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00004975 File Offset: 0x00002B75
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Indicates whether the stream supports writing.
		/// </summary>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000B444 File Offset: 0x00009644
		public override bool CanWrite
		{
			get
			{
				return this._innerStream.CanWrite;
			}
		}

		/// <summary>
		/// Flush the stream.
		/// </summary>
		// Token: 0x06000138 RID: 312 RVA: 0x0000B451 File Offset: 0x00009651
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		/// <summary>
		///   Returns the length of the underlying stream.
		/// </summary>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000B45E File Offset: 0x0000965E
		public override long Length
		{
			get
			{
				if (this._lengthLimit == CrcCalculatorStream.UnsetLengthLimit)
				{
					return this._innerStream.Length;
				}
				return this._lengthLimit;
			}
		}

		/// <summary>
		///   The getter for this property returns the total bytes read.
		///   If you use the setter, it will throw
		/// <see cref="T:System.NotSupportedException" />.
		/// </summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0000B376 File Offset: 0x00009576
		// (set) Token: 0x0600013B RID: 315 RVA: 0x000090DB File Offset: 0x000072DB
		public override long Position
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Seeking is not supported on this stream. This method always throws
		/// <see cref="T:System.NotSupportedException" />
		/// </summary>
		/// <param name="offset">N/A</param>
		/// <param name="origin">N/A</param>
		/// <returns>N/A</returns>
		// Token: 0x0600013C RID: 316 RVA: 0x000090DB File Offset: 0x000072DB
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// This method always throws
		/// <see cref="T:System.NotSupportedException" />
		/// </summary>
		/// <param name="value">N/A</param>
		// Token: 0x0600013D RID: 317 RVA: 0x000090DB File Offset: 0x000072DB
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000B4A1 File Offset: 0x000096A1
		void IDisposable.Dispose()
		{
			base.Dispose();
			if (!this._leaveOpen)
			{
				this._innerStream.Dispose();
			}
		}

		// Token: 0x0400015E RID: 350
		private static readonly long UnsetLengthLimit = -99L;

		// Token: 0x0400015F RID: 351
		internal Stream _innerStream;

		// Token: 0x04000160 RID: 352
		private CRC32 _Crc32;

		// Token: 0x04000161 RID: 353
		private long _lengthLimit = -99L;

		// Token: 0x04000162 RID: 354
		private bool _leaveOpen;
	}
}
