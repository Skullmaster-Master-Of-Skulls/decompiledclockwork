using System;
using System.IO;

namespace Ionic.Zlib
{
	/// <summary>
	/// Represents a Zlib stream for compression or decompression.
	/// </summary>
	/// <remarks>
	///
	/// <para>
	/// The ZlibStream is a <see href="http://en.wikipedia.org/wiki/Decorator_pattern">Decorator</see> on a <see cref="T:System.IO.Stream" />.  It adds ZLIB compression or decompression to any
	/// stream.
	/// </para>
	///
	/// <para> Using this stream, applications can compress or decompress data via
	/// stream <c>Read()</c> and <c>Write()</c> operations.  Either compresssion or
	/// decompression can occur through either reading or writing. The compression
	/// format used is ZLIB, which is documented in <see href="http://www.ietf.org/rfc/rfc1950.txt">IETF RFC 1950</see>, "ZLIB Compressed
	/// Data Format Specification version 3.3". This implementation of ZLIB always uses
	/// DEFLATE as the compression method.  (see <see href="http://www.ietf.org/rfc/rfc1951.txt">IETF RFC 1951</see>, "DEFLATE
	/// Compressed Data Format Specification version 1.3.") </para>
	///
	/// <para>
	/// The ZLIB format allows for varying compression methods, window sizes, and dictionaries.
	/// This implementation always uses the DEFLATE compression method, a preset dictionary,
	/// and 15 window bits by default.
	/// </para>
	///
	/// <para>
	/// This class is similar to <see cref="T:Ionic.Zlib.DeflateStream" />, except that it adds the
	/// RFC1950 header and trailer bytes to a compressed stream when compressing, or expects
	/// the RFC1950 header and trailer bytes when decompressing.  It is also similar to the
	/// <see cref="T:Ionic.Zlib.GZipStream" />.
	/// </para>
	/// </remarks>
	/// <seealso cref="T:Ionic.Zlib.DeflateStream" />
	/// <seealso cref="T:Ionic.Zlib.GZipStream" />
	// Token: 0x0200001E RID: 30
	public class ZlibStream : Stream
	{
		/// <summary>
		/// Create a <c>ZlibStream</c> using the specified <c>CompressionMode</c>.
		/// </summary>
		/// <remarks>
		///
		/// <para>
		///   When mode is <c>CompressionMode.Compress</c>, the <c>ZlibStream</c>
		///   will use the default compression level. The "captive" stream will be
		///   closed when the <c>ZlibStream</c> is closed.
		/// </para>
		///
		/// </remarks>
		///
		/// <example>
		/// This example uses a <c>ZlibStream</c> to compress a file, and writes the
		/// compressed data to another file.
		/// <code>
		/// using (System.IO.Stream input = System.IO.File.OpenRead(fileToCompress))
		/// {
		///     using (var raw = System.IO.File.Create(fileToCompress + ".zlib"))
		///     {
		///         using (Stream compressor = new ZlibStream(raw, CompressionMode.Compress))
		///         {
		///             byte[] buffer = new byte[WORKING_BUFFER_SIZE];
		///             int n;
		///             while ((n= input.Read(buffer, 0, buffer.Length)) != 0)
		///             {
		///                 compressor.Write(buffer, 0, n);
		///             }
		///         }
		///     }
		/// }
		/// </code>
		/// <code lang="VB">
		/// Using input As Stream = File.OpenRead(fileToCompress)
		///     Using raw As FileStream = File.Create(fileToCompress &amp; ".zlib")
		///     Using compressor As Stream = New ZlibStream(raw, CompressionMode.Compress)
		///         Dim buffer As Byte() = New Byte(4096) {}
		///         Dim n As Integer = -1
		///         Do While (n &lt;&gt; 0)
		///             If (n &gt; 0) Then
		///                 compressor.Write(buffer, 0, n)
		///             End If
		///             n = input.Read(buffer, 0, buffer.Length)
		///         Loop
		///     End Using
		///     End Using
		/// End Using
		/// </code>
		/// </example>
		///
		/// <param name="stream">The stream which will be read or written.</param>
		/// <param name="mode">Indicates whether the ZlibStream will compress or decompress.</param>
		// Token: 0x060000FC RID: 252 RVA: 0x0000AA82 File Offset: 0x00008C82
		public ZlibStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		/// <summary>
		///   Create a <c>ZlibStream</c> using the specified <c>CompressionMode</c> and
		///   the specified <c>CompressionLevel</c>.
		/// </summary>
		///
		/// <remarks>
		///
		/// <para>
		///   When mode is <c>CompressionMode.Decompress</c>, the level parameter is ignored.
		///   The "captive" stream will be closed when the <c>ZlibStream</c> is closed.
		/// </para>
		///
		/// </remarks>
		///
		/// <example>
		///   This example uses a <c>ZlibStream</c> to compress data from a file, and writes the
		///   compressed data to another file.
		///
		/// <code>
		/// using (System.IO.Stream input = System.IO.File.OpenRead(fileToCompress))
		/// {
		///     using (var raw = System.IO.File.Create(fileToCompress + ".zlib"))
		///     {
		///         using (Stream compressor = new ZlibStream(raw,
		///                                                   CompressionMode.Compress,
		///                                                   CompressionLevel.BestCompression))
		///         {
		///             byte[] buffer = new byte[WORKING_BUFFER_SIZE];
		///             int n;
		///             while ((n= input.Read(buffer, 0, buffer.Length)) != 0)
		///             {
		///                 compressor.Write(buffer, 0, n);
		///             }
		///         }
		///     }
		/// }
		/// </code>
		///
		/// <code lang="VB">
		/// Using input As Stream = File.OpenRead(fileToCompress)
		///     Using raw As FileStream = File.Create(fileToCompress &amp; ".zlib")
		///         Using compressor As Stream = New ZlibStream(raw, CompressionMode.Compress, CompressionLevel.BestCompression)
		///             Dim buffer As Byte() = New Byte(4096) {}
		///             Dim n As Integer = -1
		///             Do While (n &lt;&gt; 0)
		///                 If (n &gt; 0) Then
		///                     compressor.Write(buffer, 0, n)
		///                 End If
		///                 n = input.Read(buffer, 0, buffer.Length)
		///             Loop
		///         End Using
		///     End Using
		/// End Using
		/// </code>
		/// </example>
		///
		/// <param name="stream">The stream to be read or written while deflating or inflating.</param>
		/// <param name="mode">Indicates whether the ZlibStream will compress or decompress.</param>
		/// <param name="level">A tuning knob to trade speed for effectiveness.</param>
		// Token: 0x060000FD RID: 253 RVA: 0x0000AA8E File Offset: 0x00008C8E
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		/// <summary>
		///   Create a <c>ZlibStream</c> using the specified <c>CompressionMode</c>, and
		///   explicitly specify whether the captive stream should be left open after
		///   Deflation or Inflation.
		/// </summary>
		///
		/// <remarks>
		///
		/// <para>
		///   When mode is <c>CompressionMode.Compress</c>, the <c>ZlibStream</c> will use
		///   the default compression level.
		/// </para>
		///
		/// <para>
		///   This constructor allows the application to request that the captive stream
		///   remain open after the deflation or inflation occurs.  By default, after
		///   <c>Close()</c> is called on the stream, the captive stream is also
		///   closed. In some cases this is not desired, for example if the stream is a
		///   <see cref="T:System.IO.MemoryStream" /> that will be re-read after
		///   compression.  Specify true for the <paramref name="leaveOpen" /> parameter to leave the stream
		///   open.
		/// </para>
		///
		/// <para>
		/// See the other overloads of this constructor for example code.
		/// </para>
		///
		/// </remarks>
		///
		/// <param name="stream">The stream which will be read or written. This is called the
		/// "captive" stream in other places in this documentation.</param>
		/// <param name="mode">Indicates whether the ZlibStream will compress or decompress.</param>
		/// <param name="leaveOpen">true if the application would like the stream to remain
		/// open after inflation/deflation.</param>
		// Token: 0x060000FE RID: 254 RVA: 0x0000AA9A File Offset: 0x00008C9A
		public ZlibStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		/// <summary>
		///   Create a <c>ZlibStream</c> using the specified <c>CompressionMode</c>
		///   and the specified <c>CompressionLevel</c>, and explicitly specify
		///   whether the stream should be left open after Deflation or Inflation.
		/// </summary>
		///
		/// <remarks>
		///
		/// <para>
		///   This constructor allows the application to request that the captive
		///   stream remain open after the deflation or inflation occurs.  By
		///   default, after <c>Close()</c> is called on the stream, the captive
		///   stream is also closed. In some cases this is not desired, for example
		///   if the stream is a <see cref="T:System.IO.MemoryStream" /> that will be
		///   re-read after compression.  Specify true for the <paramref name="leaveOpen" /> parameter to leave the stream open.
		/// </para>
		///
		/// <para>
		///   When mode is <c>CompressionMode.Decompress</c>, the level parameter is
		///   ignored.
		/// </para>
		///
		/// </remarks>
		///
		/// <example>
		///
		/// This example shows how to use a ZlibStream to compress the data from a file,
		/// and store the result into another file. The filestream remains open to allow
		/// additional data to be written to it.
		///
		/// <code>
		/// using (var output = System.IO.File.Create(fileToCompress + ".zlib"))
		/// {
		///     using (System.IO.Stream input = System.IO.File.OpenRead(fileToCompress))
		///     {
		///         using (Stream compressor = new ZlibStream(output, CompressionMode.Compress, CompressionLevel.BestCompression, true))
		///         {
		///             byte[] buffer = new byte[WORKING_BUFFER_SIZE];
		///             int n;
		///             while ((n= input.Read(buffer, 0, buffer.Length)) != 0)
		///             {
		///                 compressor.Write(buffer, 0, n);
		///             }
		///         }
		///     }
		///     // can write additional data to the output stream here
		/// }
		/// </code>
		/// <code lang="VB">
		/// Using output As FileStream = File.Create(fileToCompress &amp; ".zlib")
		///     Using input As Stream = File.OpenRead(fileToCompress)
		///         Using compressor As Stream = New ZlibStream(output, CompressionMode.Compress, CompressionLevel.BestCompression, True)
		///             Dim buffer As Byte() = New Byte(4096) {}
		///             Dim n As Integer = -1
		///             Do While (n &lt;&gt; 0)
		///                 If (n &gt; 0) Then
		///                     compressor.Write(buffer, 0, n)
		///                 End If
		///                 n = input.Read(buffer, 0, buffer.Length)
		///             Loop
		///         End Using
		///     End Using
		///     ' can write additional data to the output stream here.
		/// End Using
		/// </code>
		/// </example>
		///
		/// <param name="stream">The stream which will be read or written.</param>
		///
		/// <param name="mode">Indicates whether the ZlibStream will compress or decompress.</param>
		///
		/// <param name="leaveOpen">
		/// true if the application would like the stream to remain open after
		/// inflation/deflation.
		/// </param>
		///
		/// <param name="level">
		/// A tuning knob to trade speed for effectiveness. This parameter is
		/// effective only when mode is <c>CompressionMode.Compress</c>.
		/// </param>
		// Token: 0x060000FF RID: 255 RVA: 0x0000AAA6 File Offset: 0x00008CA6
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.ZLIB, leaveOpen);
		}

		/// <summary>
		/// This property sets the flush behavior on the stream.
		/// Sorry, though, not sure exactly how to describe all the various settings.
		/// </summary>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000AAC3 File Offset: 0x00008CC3
		// (set) Token: 0x06000101 RID: 257 RVA: 0x0000AAD0 File Offset: 0x00008CD0
		public virtual FlushType FlushMode
		{
			get
			{
				return this._baseStream._flushMode;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		/// <summary>
		///   The size of the working buffer for the compression codec.
		/// </summary>
		///
		/// <remarks>
		/// <para>
		///   The working buffer is used for all stream operations.  The default size is
		///   1024 bytes. The minimum size is 128 bytes. You may get better performance
		///   with a larger buffer.  Then again, you might not.  You would have to test
		///   it.
		/// </para>
		///
		/// <para>
		///   Set this before the first call to <c>Read()</c> or <c>Write()</c> on the
		///   stream. If you try to set it afterwards, it will throw.
		/// </para>
		/// </remarks>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000AAF1 File Offset: 0x00008CF1
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000AB00 File Offset: 0x00008D00
		public int BufferSize
		{
			get
			{
				return this._baseStream._bufferSize;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				if (this._baseStream._workingBuffer != null)
				{
					throw new ZlibException("The working buffer is already set.");
				}
				if (value < 1024)
				{
					throw new ZlibException(string.Format("Don't be silly. {0} bytes?? Use a bigger buffer, at least {1}.", new object[] { value, 1024 }));
				}
				this._baseStream._bufferSize = value;
			}
		}

		/// <summary> Returns the total number of bytes input so far.</summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000AB78 File Offset: 0x00008D78
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		/// <summary> Returns the total number of bytes output so far.</summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000105 RID: 261 RVA: 0x0000AB8A File Offset: 0x00008D8A
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		/// <summary>
		///   Dispose the stream.
		/// </summary>
		/// <remarks>
		///   <para>
		///     This may or may not result in a <c>Close()</c> call on the captive
		///     stream.  See the constructors that have a <c>leaveOpen</c> parameter
		///     for more information.
		///   </para>
		///   <para>
		///     This method may be invoked in two distinct scenarios.  If disposing
		///     == true, the method has been called directly or indirectly by a
		///     user's code, for example via the public Dispose() method. In this
		///     case, both managed and unmanaged resources can be referenced and
		///     disposed.  If disposing == false, the method has been called by the
		///     runtime from inside the object finalizer and this method should not
		///     reference other objects; in that case only unmanaged resources must
		///     be referenced or disposed.
		///   </para>
		/// </remarks>
		/// <param name="disposing">
		///   indicates whether the Dispose method was invoked by user code.
		/// </param>
		// Token: 0x06000106 RID: 262 RVA: 0x0000AB9C File Offset: 0x00008D9C
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		/// <summary>
		/// Indicates whether the stream can be read.
		/// </summary>
		/// <remarks>
		/// The return value depends on whether the captive stream supports reading.
		/// </remarks>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000ABE8 File Offset: 0x00008DE8
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		/// <summary>
		/// Indicates whether the stream supports Seek operations.
		/// </summary>
		/// <remarks>
		/// Always returns false.
		/// </remarks>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00004975 File Offset: 0x00002B75
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Indicates whether the stream can be written.
		/// </summary>
		/// <remarks>
		/// The return value depends on whether the captive stream supports writing.
		/// </remarks>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000AC10 File Offset: 0x00008E10
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		/// <summary>
		/// Flush the stream.
		/// </summary>
		// Token: 0x0600010A RID: 266 RVA: 0x0000AC35 File Offset: 0x00008E35
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Flush();
		}

		/// <summary>
		/// Reading this property always throws a <see cref="T:System.NotSupportedException" />.
		/// </summary>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600010B RID: 267 RVA: 0x000090DB File Offset: 0x000072DB
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		///   The position of the stream pointer.
		/// </summary>
		///
		/// <remarks>
		///   Setting this property always throws a <see cref="T:System.NotSupportedException" />. Reading will return the total bytes
		///   written out, if used in writing, or the total bytes read in, if used in
		///   reading.  The count may refer to compressed bytes or uncompressed bytes,
		///   depending on how you've used the stream.
		/// </remarks>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000AC5C File Offset: 0x00008E5C
		// (set) Token: 0x0600010D RID: 269 RVA: 0x000090DB File Offset: 0x000072DB
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn;
				}
				return 0L;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Read data from the stream.
		/// </summary>
		///
		/// <remarks>
		///
		/// <para>
		///   If you wish to use the <c>ZlibStream</c> to compress data while reading,
		///   you can create a <c>ZlibStream</c> with <c>CompressionMode.Compress</c>,
		///   providing an uncompressed data stream.  Then call <c>Read()</c> on that
		///   <c>ZlibStream</c>, and the data read will be compressed.  If you wish to
		///   use the <c>ZlibStream</c> to decompress data while reading, you can create
		///   a <c>ZlibStream</c> with <c>CompressionMode.Decompress</c>, providing a
		///   readable compressed data stream.  Then call <c>Read()</c> on that
		///   <c>ZlibStream</c>, and the data will be decompressed as it is read.
		/// </para>
		///
		/// <para>
		///   A <c>ZlibStream</c> can be used for <c>Read()</c> or <c>Write()</c>, but
		///   not both.
		/// </para>
		///
		/// </remarks>
		///
		/// <param name="buffer">
		/// The buffer into which the read data should be placed.</param>
		///
		/// <param name="offset">
		/// the offset within that data array to put the first byte read.</param>
		///
		/// <param name="count">the number of bytes to read.</param>
		///
		/// <returns>the number of bytes read</returns>
		// Token: 0x0600010E RID: 270 RVA: 0x0000ACAF File Offset: 0x00008EAF
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		/// <summary>
		/// Calling this method always throws a <see cref="T:System.NotSupportedException" />.
		/// </summary>
		/// <param name="offset">
		///   The offset to seek to....
		///   IF THIS METHOD ACTUALLY DID ANYTHING.
		/// </param>
		/// <param name="origin">
		///   The reference specifying how to apply the offset....  IF
		///   THIS METHOD ACTUALLY DID ANYTHING.
		/// </param>
		///
		/// <returns>nothing. This method always throws.</returns>
		// Token: 0x0600010F RID: 271 RVA: 0x000090DB File Offset: 0x000072DB
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Calling this method always throws a <see cref="T:System.NotSupportedException" />.
		/// </summary>
		/// <param name="value">
		///   The new value for the stream length....  IF
		///   THIS METHOD ACTUALLY DID ANYTHING.
		/// </param>
		// Token: 0x06000110 RID: 272 RVA: 0x000090DB File Offset: 0x000072DB
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Write data to the stream.
		/// </summary>
		///
		/// <remarks>
		///
		/// <para>
		///   If you wish to use the <c>ZlibStream</c> to compress data while writing,
		///   you can create a <c>ZlibStream</c> with <c>CompressionMode.Compress</c>,
		///   and a writable output stream.  Then call <c>Write()</c> on that
		///   <c>ZlibStream</c>, providing uncompressed data as input.  The data sent to
		///   the output stream will be the compressed form of the data written.  If you
		///   wish to use the <c>ZlibStream</c> to decompress data while writing, you
		///   can create a <c>ZlibStream</c> with <c>CompressionMode.Decompress</c>, and a
		///   writable output stream.  Then call <c>Write()</c> on that stream,
		///   providing previously compressed data. The data sent to the output stream
		///   will be the decompressed form of the data written.
		/// </para>
		///
		/// <para>
		///   A <c>ZlibStream</c> can be used for <c>Read()</c> or <c>Write()</c>, but not both.
		/// </para>
		/// </remarks>
		/// <param name="buffer">The buffer holding data to write to the stream.</param>
		/// <param name="offset">the offset within that data array to find the first byte to write.</param>
		/// <param name="count">the number of bytes to write.</param>
		// Token: 0x06000111 RID: 273 RVA: 0x0000ACE0 File Offset: 0x00008EE0
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		/// <summary>
		///   Compress a string into a byte array using ZLIB.
		/// </summary>
		///
		/// <remarks>
		///   Uncompress it with <see cref="M:Ionic.Zlib.ZlibStream.UncompressString(System.Byte[])" />.
		/// </remarks>
		///
		/// <seealso cref="M:Ionic.Zlib.ZlibStream.UncompressString(System.Byte[])" />
		/// <seealso cref="M:Ionic.Zlib.ZlibStream.CompressBuffer(System.Byte[])" />
		/// <seealso cref="M:Ionic.Zlib.GZipStream.CompressString(System.String)" />
		///
		/// <param name="s">
		///   A string to compress.  The string will first be encoded
		///   using UTF8, then compressed.
		/// </param>
		///
		/// <returns>The string in compressed form</returns>
		// Token: 0x06000112 RID: 274 RVA: 0x0000AD04 File Offset: 0x00008F04
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		/// <summary>
		///   Compress a byte array into a new byte array using ZLIB.
		/// </summary>
		///
		/// <remarks>
		///   Uncompress it with <see cref="M:Ionic.Zlib.ZlibStream.UncompressBuffer(System.Byte[])" />.
		/// </remarks>
		///
		/// <seealso cref="M:Ionic.Zlib.ZlibStream.CompressString(System.String)" />
		/// <seealso cref="M:Ionic.Zlib.ZlibStream.UncompressBuffer(System.Byte[])" />
		///
		/// <param name="b">
		/// A buffer to compress.
		/// </param>
		///
		/// <returns>The data in compressed form</returns>
		// Token: 0x06000113 RID: 275 RVA: 0x0000AD4C File Offset: 0x00008F4C
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		/// <summary>
		///   Uncompress a ZLIB-compressed byte array into a single string.
		/// </summary>
		///
		/// <seealso cref="M:Ionic.Zlib.ZlibStream.CompressString(System.String)" />
		/// <seealso cref="M:Ionic.Zlib.ZlibStream.UncompressBuffer(System.Byte[])" />
		///
		/// <param name="compressed">
		///   A buffer containing ZLIB-compressed data.
		/// </param>
		///
		/// <returns>The uncompressed string</returns>
		// Token: 0x06000114 RID: 276 RVA: 0x0000AD94 File Offset: 0x00008F94
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		/// <summary>
		///   Uncompress a ZLIB-compressed byte array into a byte array.
		/// </summary>
		///
		/// <seealso cref="M:Ionic.Zlib.ZlibStream.CompressBuffer(System.Byte[])" />
		/// <seealso cref="M:Ionic.Zlib.ZlibStream.UncompressString(System.Byte[])" />
		///
		/// <param name="compressed">
		///   A buffer containing ZLIB-compressed data.
		/// </param>
		///
		/// <returns>The data in uncompressed form</returns>
		// Token: 0x06000115 RID: 277 RVA: 0x0000ADD8 File Offset: 0x00008FD8
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x04000156 RID: 342
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000157 RID: 343
		private bool _disposed;
	}
}
