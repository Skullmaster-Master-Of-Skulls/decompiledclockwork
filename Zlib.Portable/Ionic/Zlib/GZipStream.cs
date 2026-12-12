using System;
using System.IO;
using System.Text;
using Ionic.Encoding;

namespace Ionic.Zlib
{
	/// <summary>
	///   A class for compressing and decompressing GZIP streams.
	/// </summary>
	/// <remarks>
	///
	/// <para>
	///   The <c>GZipStream</c> is a <see href="http://en.wikipedia.org/wiki/Decorator_pattern">Decorator</see> on a
	///   <see cref="T:System.IO.Stream" />. It adds GZIP compression or decompression to any
	///   stream.
	/// </para>
	///
	/// <para>
	///   Like the <c>System.IO.Compression.GZipStream</c> in the .NET Base Class Library, the
	///   <c>Ionic.Zlib.GZipStream</c> can compress while writing, or decompress while
	///   reading, but not vice versa.  The compression method used is GZIP, which is
	///   documented in <see href="http://www.ietf.org/rfc/rfc1952.txt">IETF RFC
	///   1952</see>, "GZIP file format specification version 4.3".</para>
	///
	/// <para>
	///   A <c>GZipStream</c> can be used to decompress data (through <c>Read()</c>) or
	///   to compress data (through <c>Write()</c>), but not both.
	/// </para>
	///
	/// <para>
	///   If you wish to use the <c>GZipStream</c> to compress data, you must wrap it
	///   around a write-able stream. As you call <c>Write()</c> on the <c>GZipStream</c>, the
	///   data will be compressed into the GZIP format.  If you want to decompress data,
	///   you must wrap the <c>GZipStream</c> around a readable stream that contains an
	///   IETF RFC 1952-compliant stream.  The data will be decompressed as you call
	///   <c>Read()</c> on the <c>GZipStream</c>.
	/// </para>
	///
	/// <para>
	///   Though the GZIP format allows data from multiple files to be concatenated
	///   together, this stream handles only a single segment of GZIP format, typically
	///   representing a single file.
	/// </para>
	///
	/// <para>
	///   This class is similar to <see cref="T:Ionic.Zlib.ZlibStream" /> and <see cref="T:Ionic.Zlib.DeflateStream" />.
	///   <c>ZlibStream</c> handles RFC1950-compliant streams.  <see cref="T:Ionic.Zlib.DeflateStream" />
	///   handles RFC1951-compliant streams. This class handles RFC1952-compliant streams.
	/// </para>
	///
	/// </remarks>
	///
	/// <seealso cref="T:Ionic.Zlib.DeflateStream" />
	/// <seealso cref="T:Ionic.Zlib.ZlibStream" />
	// Token: 0x02000008 RID: 8
	public class GZipStream : Stream
	{
		/// <summary>
		///   The comment on the GZIP stream.
		/// </summary>
		///
		/// <remarks>
		/// <para>
		///   The GZIP format allows for each file to optionally have an associated
		///   comment stored with the file.  The comment is encoded with the ISO-8859-1
		///   code page.  To include a comment in a GZIP stream you create, set this
		///   property before calling <c>Write()</c> for the first time on the
		///   <c>GZipStream</c>.
		/// </para>
		///
		/// <para>
		///   When using <c>GZipStream</c> to decompress, you can retrieve this property
		///   after the first call to <c>Read()</c>.  If no comment has been set in the
		///   GZIP bytestream, the Comment property will return <c>null</c>
		///   (<c>Nothing</c> in VB).
		/// </para>
		/// </remarks>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00004B84 File Offset: 0x00002D84
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00004B8C File Offset: 0x00002D8C
		public string Comment
		{
			get
			{
				return this._Comment;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._Comment = value;
			}
		}

		/// <summary>
		///   The FileName for the GZIP stream.
		/// </summary>
		///
		/// <remarks>
		///
		/// <para>
		///   The GZIP format optionally allows each file to have an associated
		///   filename.  When compressing data (through <c>Write()</c>), set this
		///   FileName before calling <c>Write()</c> the first time on the <c>GZipStream</c>.
		///   The actual filename is encoded into the GZIP bytestream with the
		///   ISO-8859-1 code page, according to RFC 1952. It is the application's
		///   responsibility to insure that the FileName can be encoded and decoded
		///   correctly with this code page.
		/// </para>
		///
		/// <para>
		///   When decompressing (through <c>Read()</c>), you can retrieve this value
		///   any time after the first <c>Read()</c>.  In the case where there was no filename
		///   encoded into the GZIP bytestream, the property will return <c>null</c> (<c>Nothing</c>
		///   in VB).
		/// </para>
		/// </remarks>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00004BA8 File Offset: 0x00002DA8
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00004BB0 File Offset: 0x00002DB0
		public string FileName
		{
			get
			{
				return this._FileName;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._FileName = value;
				if (this._FileName == null)
				{
					return;
				}
				if (this._FileName.IndexOf("/") != -1)
				{
					this._FileName = this._FileName.Replace("/", "\\");
				}
				if (this._FileName.EndsWith("\\"))
				{
					throw new Exception("Illegal filename");
				}
				if (this._FileName.IndexOf("\\") != -1)
				{
					this._FileName = Path2.GetFileName(this._FileName);
				}
			}
		}

		/// <summary>
		/// The CRC on the GZIP stream.
		/// </summary>
		/// <remarks>
		/// This is used for internal error checking. You probably don't need to look at this property.
		/// </remarks>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00004C4F File Offset: 0x00002E4F
		public int Crc32
		{
			get
			{
				return this._Crc32;
			}
		}

		/// <summary>
		///   Create a <c>GZipStream</c> using the specified <c>CompressionMode</c>.
		/// </summary>
		/// <remarks>
		///
		/// <para>
		///   When mode is <c>CompressionMode.Compress</c>, the <c>GZipStream</c> will use the
		///   default compression level.
		/// </para>
		///
		/// <para>
		///   As noted in the class documentation, the <c>CompressionMode</c> (Compress
		///   or Decompress) also establishes the "direction" of the stream.  A
		///   <c>GZipStream</c> with <c>CompressionMode.Compress</c> works only through
		///   <c>Write()</c>.  A <c>GZipStream</c> with
		///   <c>CompressionMode.Decompress</c> works only through <c>Read()</c>.
		/// </para>
		///
		/// </remarks>
		///
		/// <example>
		///   This example shows how to use a GZipStream to compress data.
		/// <code>
		/// using (System.IO.Stream input = System.IO.File.OpenRead(fileToCompress))
		/// {
		///     using (var raw = System.IO.File.Create(outputFile))
		///     {
		///         using (Stream compressor = new GZipStream(raw, CompressionMode.Compress))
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
		/// Dim outputFile As String = (fileToCompress &amp; ".compressed")
		/// Using input As Stream = File.OpenRead(fileToCompress)
		///     Using raw As FileStream = File.Create(outputFile)
		///     Using compressor As Stream = New GZipStream(raw, CompressionMode.Compress)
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
		/// <example>
		/// This example shows how to use a GZipStream to uncompress a file.
		/// <code>
		/// private void GunZipFile(string filename)
		/// {
		///     if (!filename.EndsWith(".gz))
		///         throw new ArgumentException("filename");
		///     var DecompressedFile = filename.Substring(0,filename.Length-3);
		///     byte[] working = new byte[WORKING_BUFFER_SIZE];
		///     int n= 1;
		///     using (System.IO.Stream input = System.IO.File.OpenRead(filename))
		///     {
		///         using (Stream decompressor= new Ionic.Zlib.GZipStream(input, CompressionMode.Decompress, true))
		///         {
		///             using (var output = System.IO.File.Create(DecompressedFile))
		///             {
		///                 while (n !=0)
		///                 {
		///                     n= decompressor.Read(working, 0, working.Length);
		///                     if (n &gt; 0)
		///                     {
		///                         output.Write(working, 0, n);
		///                     }
		///                 }
		///             }
		///         }
		///     }
		/// }
		/// </code>
		///
		/// <code lang="VB">
		/// Private Sub GunZipFile(ByVal filename as String)
		///     If Not (filename.EndsWith(".gz)) Then
		///         Throw New ArgumentException("filename")
		///     End If
		///     Dim DecompressedFile as String = filename.Substring(0,filename.Length-3)
		///     Dim working(WORKING_BUFFER_SIZE) as Byte
		///     Dim n As Integer = 1
		///     Using input As Stream = File.OpenRead(filename)
		///         Using decompressor As Stream = new Ionic.Zlib.GZipStream(input, CompressionMode.Decompress, True)
		///             Using output As Stream = File.Create(UncompressedFile)
		///                 Do
		///                     n= decompressor.Read(working, 0, working.Length)
		///                     If n &gt; 0 Then
		///                         output.Write(working, 0, n)
		///                     End IF
		///                 Loop While (n  &gt; 0)
		///             End Using
		///         End Using
		///     End Using
		/// End Sub
		/// </code>
		/// </example>
		///
		/// <param name="stream">The stream which will be read or written.</param>
		/// <param name="mode">Indicates whether the GZipStream will compress or decompress.</param>
		// Token: 0x06000058 RID: 88 RVA: 0x00004C57 File Offset: 0x00002E57
		public GZipStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		/// <summary>
		///   Create a <c>GZipStream</c> using the specified <c>CompressionMode</c> and
		///   the specified <c>CompressionLevel</c>.
		/// </summary>
		/// <remarks>
		///
		/// <para>
		///   The <c>CompressionMode</c> (Compress or Decompress) also establishes the
		///   "direction" of the stream.  A <c>GZipStream</c> with
		///   <c>CompressionMode.Compress</c> works only through <c>Write()</c>.  A
		///   <c>GZipStream</c> with <c>CompressionMode.Decompress</c> works only
		///   through <c>Read()</c>.
		/// </para>
		///
		/// </remarks>
		///
		/// <example>
		///
		/// This example shows how to use a <c>GZipStream</c> to compress a file into a .gz file.
		///
		/// <code>
		/// using (System.IO.Stream input = System.IO.File.OpenRead(fileToCompress))
		/// {
		///     using (var raw = System.IO.File.Create(fileToCompress + ".gz"))
		///     {
		///         using (Stream compressor = new GZipStream(raw,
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
		///     Using raw As FileStream = File.Create(fileToCompress &amp; ".gz")
		///         Using compressor As Stream = New GZipStream(raw, CompressionMode.Compress, CompressionLevel.BestCompression)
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
		/// <param name="stream">The stream to be read or written while deflating or inflating.</param>
		/// <param name="mode">Indicates whether the <c>GZipStream</c> will compress or decompress.</param>
		/// <param name="level">A tuning knob to trade speed for effectiveness.</param>
		// Token: 0x06000059 RID: 89 RVA: 0x00004C63 File Offset: 0x00002E63
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		/// <summary>
		///   Create a <c>GZipStream</c> using the specified <c>CompressionMode</c>, and
		///   explicitly specify whether the stream should be left open after Deflation
		///   or Inflation.
		/// </summary>
		///
		/// <remarks>
		/// <para>
		///   This constructor allows the application to request that the captive stream
		///   remain open after the deflation or inflation occurs.  By default, after
		///   <c>Close()</c> is called on the stream, the captive stream is also
		///   closed. In some cases this is not desired, for example if the stream is a
		///   memory stream that will be re-read after compressed data has been written
		///   to it.  Specify true for the <paramref name="leaveOpen" /> parameter to leave
		///   the stream open.
		/// </para>
		///
		/// <para>
		///   The <see cref="T:Ionic.Zlib.CompressionMode" /> (Compress or Decompress) also
		///   establishes the "direction" of the stream.  A <c>GZipStream</c> with
		///   <c>CompressionMode.Compress</c> works only through <c>Write()</c>.  A <c>GZipStream</c>
		///   with <c>CompressionMode.Decompress</c> works only through <c>Read()</c>.
		/// </para>
		///
		/// <para>
		///   The <c>GZipStream</c> will use the default compression level. If you want
		///   to specify the compression level, see <see cref="M:Ionic.Zlib.GZipStream.#ctor(System.IO.Stream,Ionic.Zlib.CompressionMode,Ionic.Zlib.CompressionLevel,System.Boolean)" />.
		/// </para>
		///
		/// <para>
		///   See the other overloads of this constructor for example code.
		/// </para>
		///
		/// </remarks>
		///
		/// <param name="stream">
		///   The stream which will be read or written. This is called the "captive"
		///   stream in other places in this documentation.
		/// </param>
		///
		/// <param name="mode">Indicates whether the GZipStream will compress or decompress.
		/// </param>
		///
		/// <param name="leaveOpen">
		///   true if the application would like the base stream to remain open after
		///   inflation/deflation.
		/// </param>
		// Token: 0x0600005A RID: 90 RVA: 0x00004C6F File Offset: 0x00002E6F
		public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		/// <summary>
		///   Create a <c>GZipStream</c> using the specified <c>CompressionMode</c> and the
		///   specified <c>CompressionLevel</c>, and explicitly specify whether the
		///   stream should be left open after Deflation or Inflation.
		/// </summary>
		///
		/// <remarks>
		///
		/// <para>
		///   This constructor allows the application to request that the captive stream
		///   remain open after the deflation or inflation occurs.  By default, after
		///   <c>Close()</c> is called on the stream, the captive stream is also
		///   closed. In some cases this is not desired, for example if the stream is a
		///   memory stream that will be re-read after compressed data has been written
		///   to it.  Specify true for the <paramref name="leaveOpen" /> parameter to
		///   leave the stream open.
		/// </para>
		///
		/// <para>
		///   As noted in the class documentation, the <c>CompressionMode</c> (Compress
		///   or Decompress) also establishes the "direction" of the stream.  A
		///   <c>GZipStream</c> with <c>CompressionMode.Compress</c> works only through
		///   <c>Write()</c>.  A <c>GZipStream</c> with <c>CompressionMode.Decompress</c> works only
		///   through <c>Read()</c>.
		/// </para>
		///
		/// </remarks>
		///
		/// <example>
		///   This example shows how to use a <c>GZipStream</c> to compress data.
		/// <code>
		/// using (System.IO.Stream input = System.IO.File.OpenRead(fileToCompress))
		/// {
		///     using (var raw = System.IO.File.Create(outputFile))
		///     {
		///         using (Stream compressor = new GZipStream(raw, CompressionMode.Compress, CompressionLevel.BestCompression, true))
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
		/// Dim outputFile As String = (fileToCompress &amp; ".compressed")
		/// Using input As Stream = File.OpenRead(fileToCompress)
		///     Using raw As FileStream = File.Create(outputFile)
		///     Using compressor As Stream = New GZipStream(raw, CompressionMode.Compress, CompressionLevel.BestCompression, True)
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
		/// <param name="stream">The stream which will be read or written.</param>
		/// <param name="mode">Indicates whether the GZipStream will compress or decompress.</param>
		/// <param name="leaveOpen">true if the application would like the stream to remain open after inflation/deflation.</param>
		/// <param name="level">A tuning knob to trade speed for effectiveness.</param>
		// Token: 0x0600005B RID: 91 RVA: 0x00004C7B File Offset: 0x00002E7B
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.GZIP, leaveOpen);
		}

		/// <summary>
		/// This property sets the flush behavior on the stream.
		/// </summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00004C98 File Offset: 0x00002E98
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00004CA5 File Offset: 0x00002EA5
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
					throw new ObjectDisposedException("GZipStream");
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
		///   1024 bytes.  The minimum size is 128 bytes. You may get better performance
		///   with a larger buffer.  Then again, you might not.  You would have to test
		///   it.
		/// </para>
		///
		/// <para>
		///   Set this before the first call to <c>Read()</c> or <c>Write()</c> on the
		///   stream. If you try to set it afterwards, it will throw.
		/// </para>
		/// </remarks>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00004CC6 File Offset: 0x00002EC6
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00004CD4 File Offset: 0x00002ED4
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
					throw new ObjectDisposedException("GZipStream");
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
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00004D4C File Offset: 0x00002F4C
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		/// <summary> Returns the total number of bytes output so far.</summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00004D5E File Offset: 0x00002F5E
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
		// Token: 0x06000062 RID: 98 RVA: 0x00004D70 File Offset: 0x00002F70
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
						this._Crc32 = this._baseStream.Crc32;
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
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00004DD0 File Offset: 0x00002FD0
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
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
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00004975 File Offset: 0x00002B75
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
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00004DF8 File Offset: 0x00002FF8
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		/// <summary>
		/// Flush the stream.
		/// </summary>
		// Token: 0x06000066 RID: 102 RVA: 0x00004E1D File Offset: 0x0000301D
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			this._baseStream.Flush();
		}

		/// <summary>
		/// Reading this property always throws a <see cref="T:System.NotImplementedException" />.
		/// </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000049BD File Offset: 0x00002BBD
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>
		///   The position of the stream pointer.
		/// </summary>
		///
		/// <remarks>
		///   Setting this property always throws a <see cref="T:System.NotImplementedException" />. Reading will return the total bytes
		///   written out, if used in writing, or the total bytes read in, if used in
		///   reading.  The count may refer to compressed bytes or uncompressed bytes,
		///   depending on how you've used the stream.
		/// </remarks>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00004E44 File Offset: 0x00003044
		// (set) Token: 0x06000069 RID: 105 RVA: 0x000049BD File Offset: 0x00002BBD
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut + (long)this._headerByteCount;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn + (long)this._baseStream._gzipHeaderByteCount;
				}
				return 0L;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>
		///   Read and decompress data from the source stream.
		/// </summary>
		///
		/// <remarks>
		///   With a <c>GZipStream</c>, decompression is done through reading.
		/// </remarks>
		///
		/// <example>
		/// <code>
		/// byte[] working = new byte[WORKING_BUFFER_SIZE];
		/// using (System.IO.Stream input = System.IO.File.OpenRead(_CompressedFile))
		/// {
		///     using (Stream decompressor= new Ionic.Zlib.GZipStream(input, CompressionMode.Decompress, true))
		///     {
		///         using (var output = System.IO.File.Create(_DecompressedFile))
		///         {
		///             int n;
		///             while ((n= decompressor.Read(working, 0, working.Length)) !=0)
		///             {
		///                 output.Write(working, 0, n);
		///             }
		///         }
		///     }
		/// }
		/// </code>
		/// </example>
		/// <param name="buffer">The buffer into which the decompressed data should be placed.</param>
		/// <param name="offset">the offset within that data array to put the first byte read.</param>
		/// <param name="count">the number of bytes to read.</param>
		/// <returns>the number of bytes actually read</returns>
		// Token: 0x0600006A RID: 106 RVA: 0x00004EAC File Offset: 0x000030AC
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			int num = this._baseStream.Read(buffer, offset, count);
			if (!this._firstReadDone)
			{
				this._firstReadDone = true;
				this.FileName = this._baseStream._GzipFileName;
				this.Comment = this._baseStream._GzipComment;
			}
			return num;
		}

		/// <summary>
		///   Calling this method always throws a <see cref="T:System.NotImplementedException" />.
		/// </summary>
		/// <param name="offset">irrelevant; it will always throw!</param>
		/// <param name="origin">irrelevant; it will always throw!</param>
		/// <returns>irrelevant!</returns>
		// Token: 0x0600006B RID: 107 RVA: 0x000049BD File Offset: 0x00002BBD
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		///   Calling this method always throws a <see cref="T:System.NotImplementedException" />.
		/// </summary>
		/// <param name="value">irrelevant; this method will always throw!</param>
		// Token: 0x0600006C RID: 108 RVA: 0x000049BD File Offset: 0x00002BBD
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		///   Write data to the stream.
		/// </summary>
		///
		/// <remarks>
		/// <para>
		///   If you wish to use the <c>GZipStream</c> to compress data while writing,
		///   you can create a <c>GZipStream</c> with <c>CompressionMode.Compress</c>, and a
		///   writable output stream.  Then call <c>Write()</c> on that <c>GZipStream</c>,
		///   providing uncompressed data as input.  The data sent to the output stream
		///   will be the compressed form of the data written.
		/// </para>
		///
		/// <para>
		///   A <c>GZipStream</c> can be used for <c>Read()</c> or <c>Write()</c>, but not
		///   both. Writing implies compression.  Reading implies decompression.
		/// </para>
		///
		/// </remarks>
		/// <param name="buffer">The buffer holding data to write to the stream.</param>
		/// <param name="offset">the offset within that data array to find the first byte to write.</param>
		/// <param name="count">the number of bytes to write.</param>
		// Token: 0x0600006D RID: 109 RVA: 0x00004F1C File Offset: 0x0000311C
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._baseStream._wantCompress)
				{
					throw new InvalidOperationException();
				}
				this._headerByteCount = this.EmitHeader();
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004F7C File Offset: 0x0000317C
		private int EmitHeader()
		{
			byte[] array = ((this.Comment == null) ? null : GZipStream.iso8859dash1.GetBytes(this.Comment));
			byte[] array2 = ((this.FileName == null) ? null : GZipStream.iso8859dash1.GetBytes(this.FileName));
			int num = ((this.Comment == null) ? 0 : (array.Length + 1));
			int num2 = ((this.FileName == null) ? 0 : (array2.Length + 1));
			byte[] array3 = new byte[10 + num + num2];
			int num3 = 0;
			array3[num3++] = 31;
			array3[num3++] = 139;
			array3[num3++] = 8;
			byte b = 0;
			if (this.Comment != null)
			{
				b ^= 16;
			}
			if (this.FileName != null)
			{
				b ^= 8;
			}
			array3[num3++] = b;
			if (this.LastModified == null)
			{
				this.LastModified = new DateTime?(DateTime.Now);
			}
			Array.Copy(BitConverter.GetBytes((int)(this.LastModified.Value - GZipStream._unixEpoch).TotalSeconds), 0, array3, num3, 4);
			num3 += 4;
			array3[num3++] = 0;
			array3[num3++] = byte.MaxValue;
			if (num2 != 0)
			{
				Array.Copy(array2, 0, array3, num3, num2 - 1);
				num3 += num2 - 1;
				array3[num3++] = 0;
			}
			if (num != 0)
			{
				Array.Copy(array, 0, array3, num3, num - 1);
				num3 += num - 1;
				array3[num3++] = 0;
			}
			this._baseStream._stream.Write(array3, 0, array3.Length);
			return array3.Length;
		}

		/// <summary>
		///   Compress a string into a byte array using GZip.
		/// </summary>
		///
		/// <remarks>
		///   Uncompress it with <see cref="M:Ionic.Zlib.GZipStream.UncompressString(System.Byte[])" />.
		/// </remarks>
		///
		/// <seealso cref="M:Ionic.Zlib.GZipStream.UncompressString(System.Byte[])" />
		/// <seealso cref="M:Ionic.Zlib.GZipStream.CompressBuffer(System.Byte[])" />
		///
		/// <param name="s">
		///   A string to compress. The string will first be encoded
		///   using UTF8, then compressed.
		/// </param>
		///
		/// <returns>The string in compressed form</returns>
		// Token: 0x0600006F RID: 111 RVA: 0x00005118 File Offset: 0x00003318
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		/// <summary>
		///   Compress a byte array into a new byte array using GZip.
		/// </summary>
		///
		/// <remarks>
		///   Uncompress it with <see cref="M:Ionic.Zlib.GZipStream.UncompressBuffer(System.Byte[])" />.
		/// </remarks>
		///
		/// <seealso cref="M:Ionic.Zlib.GZipStream.CompressString(System.String)" />
		/// <seealso cref="M:Ionic.Zlib.GZipStream.UncompressBuffer(System.Byte[])" />
		///
		/// <param name="b">
		///   A buffer to compress.
		/// </param>
		///
		/// <returns>The data in compressed form</returns>
		// Token: 0x06000070 RID: 112 RVA: 0x00005160 File Offset: 0x00003360
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		/// <summary>
		///   Uncompress a GZip'ed byte array into a single string.
		/// </summary>
		///
		/// <seealso cref="M:Ionic.Zlib.GZipStream.CompressString(System.String)" />
		/// <seealso cref="M:Ionic.Zlib.GZipStream.UncompressBuffer(System.Byte[])" />
		///
		/// <param name="compressed">
		///   A buffer containing GZIP-compressed data.
		/// </param>
		///
		/// <returns>The uncompressed string</returns>
		// Token: 0x06000071 RID: 113 RVA: 0x000051A8 File Offset: 0x000033A8
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		/// <summary>
		///   Uncompress a GZip'ed byte array into a byte array.
		/// </summary>
		///
		/// <seealso cref="M:Ionic.Zlib.GZipStream.CompressBuffer(System.Byte[])" />
		/// <seealso cref="M:Ionic.Zlib.GZipStream.UncompressString(System.Byte[])" />
		///
		/// <param name="compressed">
		///   A buffer containing data that has been compressed with GZip.
		/// </param>
		///
		/// <returns>The data in uncompressed form</returns>
		// Token: 0x06000072 RID: 114 RVA: 0x000051EC File Offset: 0x000033EC
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		/// <summary>
		///   The last modified time for the GZIP stream.
		/// </summary>
		///
		/// <remarks>
		///   GZIP allows the storage of a last modified time with each GZIP entry.
		///   When compressing data, you can set this before the first call to
		///   <c>Write()</c>.  When decompressing, you can retrieve this value any time
		///   after the first call to <c>Read()</c>.
		/// </remarks>
		// Token: 0x04000066 RID: 102
		public DateTime? LastModified;

		// Token: 0x04000067 RID: 103
		private int _headerByteCount;

		// Token: 0x04000068 RID: 104
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000069 RID: 105
		private bool _disposed;

		// Token: 0x0400006A RID: 106
		private bool _firstReadDone;

		// Token: 0x0400006B RID: 107
		private string _FileName;

		// Token: 0x0400006C RID: 108
		private string _Comment;

		// Token: 0x0400006D RID: 109
		private int _Crc32;

		// Token: 0x0400006E RID: 110
		internal static readonly DateTime _unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 1);

		// Token: 0x0400006F RID: 111
		internal static readonly Encoding iso8859dash1 = new Iso8859Dash1Encoding();
	}
}
