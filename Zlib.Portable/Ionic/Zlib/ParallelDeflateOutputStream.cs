using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Ionic.Crc;

namespace Ionic.Zlib
{
	/// <summary>
	///   A class for compressing streams using the
	///   Deflate algorithm with multiple threads.
	/// </summary>
	///
	/// <remarks>
	/// <para>
	///   This class performs DEFLATE compression through writing.  For
	///   more information on the Deflate algorithm, see IETF RFC 1951,
	///   "DEFLATE Compressed Data Format Specification version 1.3."
	/// </para>
	///
	/// <para>
	///   This class is similar to <see cref="T:Ionic.Zlib.DeflateStream" />, except
	///   that this class is for compression only, and this implementation uses an
	///   approach that employs multiple worker threads to perform the DEFLATE.  On
	///   a multi-cpu or multi-core computer, the performance of this class can be
	///   significantly higher than the single-threaded DeflateStream, particularly
	///   for larger streams.  How large?  Anything over 10mb is a good candidate
	///   for parallel compression.
	/// </para>
	///
	/// <para>
	///   The tradeoff is that this class uses more memory and more CPU than the
	///   vanilla DeflateStream, and also is less efficient as a compressor. For
	///   large files the size of the compressed data stream can be less than 1%
	///   larger than the size of a compressed data stream from the vanialla
	///   DeflateStream.  For smaller files the difference can be larger.  The
	///   difference will also be larger if you set the BufferSize to be lower than
	///   the default value.  Your mileage may vary. Finally, for small files, the
	///   ParallelDeflateOutputStream can be much slower than the vanilla
	///   DeflateStream, because of the overhead associated to using the thread
	///   pool.
	/// </para>
	///
	/// </remarks>
	/// <seealso cref="T:Ionic.Zlib.DeflateStream" />
	// Token: 0x0200000F RID: 15
	public class ParallelDeflateOutputStream : Stream
	{
		/// <summary>
		/// Create a ParallelDeflateOutputStream.
		/// </summary>
		/// <remarks>
		///
		/// <para>
		///   This stream compresses data written into it via the DEFLATE
		///   algorithm (see RFC 1951), and writes out the compressed byte stream.
		/// </para>
		///
		/// <para>
		///   The instance will use the default compression level, the default
		///   buffer sizes and the default number of threads and buffers per
		///   thread.
		/// </para>
		///
		/// <para>
		///   This class is similar to <see cref="T:Ionic.Zlib.DeflateStream" />,
		///   except that this implementation uses an approach that employs
		///   multiple worker threads to perform the DEFLATE.  On a multi-cpu or
		///   multi-core computer, the performance of this class can be
		///   significantly higher than the single-threaded DeflateStream,
		///   particularly for larger streams.  How large?  Anything over 10mb is
		///   a good candidate for parallel compression.
		/// </para>
		///
		/// </remarks>
		///
		/// <example>
		///
		/// This example shows how to use a ParallelDeflateOutputStream to compress
		/// data.  It reads a file, compresses it, and writes the compressed data to
		/// a second, output file.
		///
		/// <code>
		/// byte[] buffer = new byte[WORKING_BUFFER_SIZE];
		/// int n= -1;
		/// String outputFile = fileToCompress + ".compressed";
		/// using (System.IO.Stream input = System.IO.File.OpenRead(fileToCompress))
		/// {
		///     using (var raw = System.IO.File.Create(outputFile))
		///     {
		///         using (Stream compressor = new ParallelDeflateOutputStream(raw))
		///         {
		///             while ((n= input.Read(buffer, 0, buffer.Length)) != 0)
		///             {
		///                 compressor.Write(buffer, 0, n);
		///             }
		///         }
		///     }
		/// }
		/// </code>
		/// <code lang="VB">
		/// Dim buffer As Byte() = New Byte(4096) {}
		/// Dim n As Integer = -1
		/// Dim outputFile As String = (fileToCompress &amp; ".compressed")
		/// Using input As Stream = File.OpenRead(fileToCompress)
		///     Using raw As FileStream = File.Create(outputFile)
		///         Using compressor As Stream = New ParallelDeflateOutputStream(raw)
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
		/// <param name="stream">The stream to which compressed data will be written.</param>
		// Token: 0x06000095 RID: 149 RVA: 0x0000877E File Offset: 0x0000697E
		public ParallelDeflateOutputStream(Stream stream)
			: this(stream, CompressionLevel.Default, CompressionStrategy.Default, false)
		{
		}

		/// <summary>
		///   Create a ParallelDeflateOutputStream using the specified CompressionLevel.
		/// </summary>
		/// <remarks>
		///   See the <see cref="M:Ionic.Zlib.ParallelDeflateOutputStream.#ctor(System.IO.Stream)" />
		///   constructor for example code.
		/// </remarks>
		/// <param name="stream">The stream to which compressed data will be written.</param>
		/// <param name="level">A tuning knob to trade speed for effectiveness.</param>
		// Token: 0x06000096 RID: 150 RVA: 0x0000878A File Offset: 0x0000698A
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level)
			: this(stream, level, CompressionStrategy.Default, false)
		{
		}

		/// <summary>
		/// Create a ParallelDeflateOutputStream and specify whether to leave the captive stream open
		/// when the ParallelDeflateOutputStream is closed.
		/// </summary>
		/// <remarks>
		///   See the <see cref="M:Ionic.Zlib.ParallelDeflateOutputStream.#ctor(System.IO.Stream)" />
		///   constructor for example code.
		/// </remarks>
		/// <param name="stream">The stream to which compressed data will be written.</param>
		/// <param name="leaveOpen">
		///    true if the application would like the stream to remain open after inflation/deflation.
		/// </param>
		// Token: 0x06000097 RID: 151 RVA: 0x00008796 File Offset: 0x00006996
		public ParallelDeflateOutputStream(Stream stream, bool leaveOpen)
			: this(stream, CompressionLevel.Default, CompressionStrategy.Default, leaveOpen)
		{
		}

		/// <summary>
		/// Create a ParallelDeflateOutputStream and specify whether to leave the captive stream open
		/// when the ParallelDeflateOutputStream is closed.
		/// </summary>
		/// <remarks>
		///   See the <see cref="M:Ionic.Zlib.ParallelDeflateOutputStream.#ctor(System.IO.Stream)" />
		///   constructor for example code.
		/// </remarks>
		/// <param name="stream">The stream to which compressed data will be written.</param>
		/// <param name="level">A tuning knob to trade speed for effectiveness.</param>
		/// <param name="leaveOpen">
		///    true if the application would like the stream to remain open after inflation/deflation.
		/// </param>
		// Token: 0x06000098 RID: 152 RVA: 0x000087A2 File Offset: 0x000069A2
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, bool leaveOpen)
			: this(stream, CompressionLevel.Default, CompressionStrategy.Default, leaveOpen)
		{
		}

		/// <summary>
		/// Create a ParallelDeflateOutputStream using the specified
		/// CompressionLevel and CompressionStrategy, and specifying whether to
		/// leave the captive stream open when the ParallelDeflateOutputStream is
		/// closed.
		/// </summary>
		/// <remarks>
		///   See the <see cref="M:Ionic.Zlib.ParallelDeflateOutputStream.#ctor(System.IO.Stream)" />
		///   constructor for example code.
		/// </remarks>
		/// <param name="stream">The stream to which compressed data will be written.</param>
		/// <param name="level">A tuning knob to trade speed for effectiveness.</param>
		/// <param name="strategy">
		///   By tweaking this parameter, you may be able to optimize the compression for
		///   data with particular characteristics.
		/// </param>
		/// <param name="leaveOpen">
		///    true if the application would like the stream to remain open after inflation/deflation.
		/// </param>
		// Token: 0x06000099 RID: 153 RVA: 0x000087B0 File Offset: 0x000069B0
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, CompressionStrategy strategy, bool leaveOpen)
		{
			this._outStream = stream;
			this._compressLevel = level;
			this.Strategy = strategy;
			this._leaveOpen = leaveOpen;
			this.MaxBufferPairs = 16;
		}

		/// <summary>
		///   The ZLIB strategy to be used during compression.
		/// </summary>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000881F File Offset: 0x00006A1F
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00008827 File Offset: 0x00006A27
		public CompressionStrategy Strategy { get; private set; }

		/// <summary>
		///   The maximum number of buffer pairs to use.
		/// </summary>
		///
		/// <remarks>
		/// <para>
		///   This property sets an upper limit on the number of memory buffer
		///   pairs to create.  The implementation of this stream allocates
		///   multiple buffers to facilitate parallel compression.  As each buffer
		///   fills up, this stream uses <see cref="M:System.Threading.ThreadPool.QueueUserWorkItem(System.Threading.WaitCallback)">
		///   ThreadPool.QueueUserWorkItem()</see>
		///   to compress those buffers in a background threadpool thread. After a
		///   buffer is compressed, it is re-ordered and written to the output
		///   stream.
		/// </para>
		///
		/// <para>
		///   A higher number of buffer pairs enables a higher degree of
		///   parallelism, which tends to increase the speed of compression on
		///   multi-cpu computers.  On the other hand, a higher number of buffer
		///   pairs also implies a larger memory consumption, more active worker
		///   threads, and a higher cpu utilization for any compression. This
		///   property enables the application to limit its memory consumption and
		///   CPU utilization behavior depending on requirements.
		/// </para>
		///
		/// <para>
		///   For each compression "task" that occurs in parallel, there are 2
		///   buffers allocated: one for input and one for output.  This property
		///   sets a limit for the number of pairs.  The total amount of storage
		///   space allocated for buffering will then be (N*S*2), where N is the
		///   number of buffer pairs, S is the size of each buffer (<see cref="P:Ionic.Zlib.ParallelDeflateOutputStream.BufferSize" />).  By default, DotNetZip allocates 4 buffer
		///   pairs per CPU core, so if your machine has 4 cores, and you retain
		///   the default buffer size of 128k, then the
		///   ParallelDeflateOutputStream will use 4 * 4 * 2 * 128kb of buffer
		///   memory in total, or 4mb, in blocks of 128kb.  If you then set this
		///   property to 8, then the number will be 8 * 2 * 128kb of buffer
		///   memory, or 2mb.
		/// </para>
		///
		/// <para>
		///   CPU utilization will also go up with additional buffers, because a
		///   larger number of buffer pairs allows a larger number of background
		///   threads to compress in parallel. If you find that parallel
		///   compression is consuming too much memory or CPU, you can adjust this
		///   value downward.
		/// </para>
		///
		/// <para>
		///   The default value is 16. Different values may deliver better or
		///   worse results, depending on your priorities and the dynamic
		///   performance characteristics of your storage and compute resources.
		/// </para>
		///
		/// <para>
		///   This property is not the number of buffer pairs to use; it is an
		///   upper limit. An illustration: Suppose you have an application that
		///   uses the default value of this property (which is 16), and it runs
		///   on a machine with 2 CPU cores. In that case, DotNetZip will allocate
		///   4 buffer pairs per CPU core, for a total of 8 pairs.  The upper
		///   limit specified by this property has no effect.
		/// </para>
		///
		/// <para>
		///   The application can set this value at any time, but it is effective
		///   only before the first call to Write(), which is when the buffers are
		///   allocated.
		/// </para>
		/// </remarks>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00008830 File Offset: 0x00006A30
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00008838 File Offset: 0x00006A38
		public int MaxBufferPairs
		{
			get
			{
				return this._maxBufferPairs;
			}
			set
			{
				if (value < 4)
				{
					throw new ArgumentException("MaxBufferPairs", "Value must be 4 or greater.");
				}
				this._maxBufferPairs = value;
			}
		}

		/// <summary>
		///   The size of the buffers used by the compressor threads.
		/// </summary>
		/// <remarks>
		///
		/// <para>
		///   The default buffer size is 128k. The application can set this value
		///   at any time, but it is effective only before the first Write().
		/// </para>
		///
		/// <para>
		///   Larger buffer sizes implies larger memory consumption but allows
		///   more efficient compression. Using smaller buffer sizes consumes less
		///   memory but may result in less effective compression.  For example,
		///   using the default buffer size of 128k, the compression delivered is
		///   within 1% of the compression delivered by the single-threaded <see cref="T:Ionic.Zlib.DeflateStream" />.  On the other hand, using a
		///   BufferSize of 8k can result in a compressed data stream that is 5%
		///   larger than that delivered by the single-threaded
		///   <c>DeflateStream</c>.  Excessively small buffer sizes can also cause
		///   the speed of the ParallelDeflateOutputStream to drop, because of
		///   larger thread scheduling overhead dealing with many many small
		///   buffers.
		/// </para>
		///
		/// <para>
		///   The total amount of storage space allocated for buffering will be
		///   (N*S*2), where N is the number of buffer pairs, and S is the size of
		///   each buffer (this property). There are 2 buffers used by the
		///   compressor, one for input and one for output.  By default, DotNetZip
		///   allocates 4 buffer pairs per CPU core, so if your machine has 4
		///   cores, then the number of buffer pairs used will be 16. If you
		///   accept the default value of this property, 128k, then the
		///   ParallelDeflateOutputStream will use 16 * 2 * 128kb of buffer memory
		///   in total, or 4mb, in blocks of 128kb.  If you set this property to
		///   64kb, then the number will be 16 * 2 * 64kb of buffer memory, or
		///   2mb.
		/// </para>
		///
		/// </remarks>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00008855 File Offset: 0x00006A55
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000885D File Offset: 0x00006A5D
		public int BufferSize
		{
			get
			{
				return this._bufferSize;
			}
			set
			{
				if (value < 1024)
				{
					throw new ArgumentOutOfRangeException("BufferSize", "BufferSize must be greater than 1024 bytes");
				}
				this._bufferSize = value;
			}
		}

		/// <summary>
		/// The CRC32 for the data that was written out, prior to compression.
		/// </summary>
		/// <remarks>
		/// This value is meaningful only after a call to Close().
		/// </remarks>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x0000887E File Offset: 0x00006A7E
		public int Crc32
		{
			get
			{
				return this._Crc32;
			}
		}

		/// <summary>
		/// The total number of uncompressed bytes processed by the ParallelDeflateOutputStream.
		/// </summary>
		/// <remarks>
		/// This value is meaningful only after a call to Close().
		/// </remarks>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00008886 File Offset: 0x00006A86
		public long BytesProcessed
		{
			get
			{
				return this._totalBytesProcessed;
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00008890 File Offset: 0x00006A90
		private void _InitializePoolOfWorkItems()
		{
			this._toWrite = new Queue<int>();
			this._toFill = new Queue<int>();
			this._pool = new List<WorkItem>();
			int num = ParallelDeflateOutputStream.BufferPairsPerCore * 4;
			num = Math.Min(num, this._maxBufferPairs);
			for (int i = 0; i < num; i++)
			{
				this._pool.Add(new WorkItem(this._bufferSize, this._compressLevel, this.Strategy, i));
				this._toFill.Enqueue(i);
			}
			this._newlyCompressedBlob = new AutoResetEvent(false);
			this._runningCrc = new CRC32();
			this._currentlyFilling = -1;
			this._lastFilled = -1;
			this._lastWritten = -1;
			this._latestCompressed = -1;
		}

		/// <summary>
		///   Write data to the stream.
		/// </summary>
		///
		/// <remarks>
		///
		/// <para>
		///   To use the ParallelDeflateOutputStream to compress data, create a
		///   ParallelDeflateOutputStream with CompressionMode.Compress, passing a
		///   writable output stream.  Then call Write() on that
		///   ParallelDeflateOutputStream, providing uncompressed data as input.  The
		///   data sent to the output stream will be the compressed form of the data
		///   written.
		/// </para>
		///
		/// <para>
		///   To decompress data, use the <see cref="T:Ionic.Zlib.DeflateStream" /> class.
		/// </para>
		///
		/// </remarks>
		/// <param name="buffer">The buffer holding data to write to the stream.</param>
		/// <param name="offset">the offset within that data array to find the first byte to write.</param>
		/// <param name="count">the number of bytes to write.</param>
		// Token: 0x060000A3 RID: 163 RVA: 0x00008944 File Offset: 0x00006B44
		public override void Write(byte[] buffer, int offset, int count)
		{
			bool flag = false;
			if (this._isClosed)
			{
				throw new InvalidOperationException();
			}
			if (this._pendingException != null)
			{
				this._handlingException = true;
				object pendingException = this._pendingException;
				this._pendingException = null;
				throw pendingException;
			}
			if (count == 0)
			{
				return;
			}
			if (!this._firstWriteDone)
			{
				this._InitializePoolOfWorkItems();
				this._firstWriteDone = true;
			}
			for (;;)
			{
				this.EmitPendingBuffers(false, flag);
				flag = false;
				int num;
				if (this._currentlyFilling >= 0)
				{
					num = this._currentlyFilling;
					goto IL_0098;
				}
				if (this._toFill.Count != 0)
				{
					num = this._toFill.Dequeue();
					this._lastFilled++;
					goto IL_0098;
				}
				flag = true;
				IL_0145:
				if (count <= 0)
				{
					return;
				}
				continue;
				IL_0098:
				WorkItem workItem = this._pool[num];
				int num2 = ((workItem.buffer.Length - workItem.inputBytesAvailable > count) ? count : (workItem.buffer.Length - workItem.inputBytesAvailable));
				workItem.ordinal = this._lastFilled;
				Buffer.BlockCopy(buffer, offset, workItem.buffer, workItem.inputBytesAvailable, num2);
				count -= num2;
				offset += num2;
				workItem.inputBytesAvailable += num2;
				if (workItem.inputBytesAvailable == workItem.buffer.Length)
				{
					if (!ThreadPool.QueueUserWorkItem(new WaitCallback(this._DeflateOne), workItem))
					{
						break;
					}
					this._currentlyFilling = -1;
				}
				else
				{
					this._currentlyFilling = num;
				}
				goto IL_0145;
			}
			throw new Exception("Cannot enqueue workitem");
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00008AA0 File Offset: 0x00006CA0
		private void _FlushFinish()
		{
			byte[] array = new byte[128];
			ZlibCodec zlibCodec = new ZlibCodec();
			int num = zlibCodec.InitializeDeflate(this._compressLevel, false);
			zlibCodec.InputBuffer = null;
			zlibCodec.NextIn = 0;
			zlibCodec.AvailableBytesIn = 0;
			zlibCodec.OutputBuffer = array;
			zlibCodec.NextOut = 0;
			zlibCodec.AvailableBytesOut = array.Length;
			num = zlibCodec.Deflate(FlushType.Finish);
			if (num != 1 && num != 0)
			{
				throw new Exception("deflating: " + zlibCodec.Message);
			}
			if (array.Length - zlibCodec.AvailableBytesOut > 0)
			{
				this._outStream.Write(array, 0, array.Length - zlibCodec.AvailableBytesOut);
			}
			zlibCodec.EndDeflate();
			this._Crc32 = this._runningCrc.Crc32Result;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00008B5C File Offset: 0x00006D5C
		private void _Flush(bool lastInput)
		{
			if (this._isClosed)
			{
				throw new InvalidOperationException();
			}
			if (this.emitting)
			{
				return;
			}
			if (this._currentlyFilling >= 0)
			{
				WorkItem workItem = this._pool[this._currentlyFilling];
				this._DeflateOne(workItem);
				this._currentlyFilling = -1;
			}
			if (lastInput)
			{
				this.EmitPendingBuffers(true, false);
				this._FlushFinish();
				return;
			}
			this.EmitPendingBuffers(false, false);
		}

		/// <summary>
		/// Flush the stream.
		/// </summary>
		// Token: 0x060000A6 RID: 166 RVA: 0x00008BC3 File Offset: 0x00006DC3
		public override void Flush()
		{
			if (this._pendingException != null)
			{
				this._handlingException = true;
				object pendingException = this._pendingException;
				this._pendingException = null;
				throw pendingException;
			}
			if (this._handlingException)
			{
				return;
			}
			this._Flush(false);
		}

		/// <summary>
		/// Close the stream.
		/// </summary>
		/// <remarks>
		/// You must call Close on the stream to guarantee that all of the data written in has
		/// been compressed, and the compressed data has been written out.
		/// </remarks>
		// Token: 0x060000A7 RID: 167 RVA: 0x00008BF8 File Offset: 0x00006DF8
		public void Close()
		{
			if (this._pendingException != null)
			{
				this._handlingException = true;
				object pendingException = this._pendingException;
				this._pendingException = null;
				throw pendingException;
			}
			if (this._handlingException)
			{
				return;
			}
			if (this._isClosed)
			{
				return;
			}
			this._Flush(true);
			if (!this._leaveOpen)
			{
				this._outStream.Dispose();
			}
			this._isClosed = true;
		}

		/// <summary>Dispose the object</summary>
		/// <remarks>
		///   <para>
		///     Because ParallelDeflateOutputStream is IDisposable, the
		///     application must call this method when finished using the instance.
		///   </para>
		///   <para>
		///     This method is generally called implicitly upon exit from
		///     a <c>using</c> scope in C# (<c>Using</c> in VB).
		///   </para>
		/// </remarks>
		// Token: 0x060000A8 RID: 168 RVA: 0x00008C5B File Offset: 0x00006E5B
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			this.Close();
			this._pool = null;
		}

		/// <summary>
		///   Resets the stream for use with another stream.
		/// </summary>
		/// <remarks>
		///   Because the ParallelDeflateOutputStream is expensive to create, it
		///   has been designed so that it can be recycled and re-used.  You have
		///   to call Close() on the stream first, then you can call Reset() on
		///   it, to use it again on another stream.
		/// </remarks>
		///
		/// <param name="stream">
		///   The new output stream for this era.
		/// </param>
		///
		/// <example>
		/// <code>
		/// ParallelDeflateOutputStream deflater = null;
		/// foreach (var inputFile in listOfFiles)
		/// {
		///     string outputFile = inputFile + ".compressed";
		///     using (System.IO.Stream input = System.IO.File.OpenRead(inputFile))
		///     {
		///         using (var outStream = System.IO.File.Create(outputFile))
		///         {
		///             if (deflater == null)
		///                 deflater = new ParallelDeflateOutputStream(outStream,
		///                                                            CompressionLevel.Best,
		///                                                            CompressionStrategy.Default,
		///                                                            true);
		///             deflater.Reset(outStream);
		///
		///             while ((n= input.Read(buffer, 0, buffer.Length)) != 0)
		///             {
		///                 deflater.Write(buffer, 0, n);
		///             }
		///         }
		///     }
		/// }
		/// </code>
		/// </example>
		// Token: 0x060000A9 RID: 169 RVA: 0x00008C74 File Offset: 0x00006E74
		public void Reset(Stream stream)
		{
			if (!this._firstWriteDone)
			{
				return;
			}
			this._toWrite.Clear();
			this._toFill.Clear();
			foreach (WorkItem workItem in this._pool)
			{
				this._toFill.Enqueue(workItem.index);
				workItem.ordinal = -1;
			}
			this._firstWriteDone = false;
			this._totalBytesProcessed = 0L;
			this._runningCrc = new CRC32();
			this._isClosed = false;
			this._currentlyFilling = -1;
			this._lastFilled = -1;
			this._lastWritten = -1;
			this._latestCompressed = -1;
			this._outStream = stream;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00008D3C File Offset: 0x00006F3C
		private void EmitPendingBuffers(bool doAll, bool mustWait)
		{
			if (this.emitting)
			{
				return;
			}
			this.emitting = true;
			if (doAll || mustWait)
			{
				this._newlyCompressedBlob.WaitOne();
			}
			do
			{
				int num = -1;
				int num2 = (doAll ? 200 : (mustWait ? (-1) : 0));
				int num3 = -1;
				do
				{
					if (Monitor.TryEnter(this._toWrite, num2))
					{
						num3 = -1;
						try
						{
							if (this._toWrite.Count > 0)
							{
								num3 = this._toWrite.Dequeue();
							}
						}
						finally
						{
							Monitor.Exit(this._toWrite);
						}
						if (num3 >= 0)
						{
							WorkItem workItem = this._pool[num3];
							if (workItem.ordinal != this._lastWritten + 1)
							{
								Queue<int> toWrite = this._toWrite;
								lock (toWrite)
								{
									this._toWrite.Enqueue(num3);
								}
								if (num == num3)
								{
									this._newlyCompressedBlob.WaitOne();
									num = -1;
								}
								else if (num == -1)
								{
									num = num3;
								}
							}
							else
							{
								num = -1;
								this._outStream.Write(workItem.compressed, 0, workItem.compressedBytesAvailable);
								this._runningCrc.Combine(workItem.crc, workItem.inputBytesAvailable);
								this._totalBytesProcessed += (long)workItem.inputBytesAvailable;
								workItem.inputBytesAvailable = 0;
								this._lastWritten = workItem.ordinal;
								this._toFill.Enqueue(workItem.index);
								if (num2 == -1)
								{
									num2 = 0;
								}
							}
						}
					}
					else
					{
						num3 = -1;
					}
				}
				while (num3 >= 0);
			}
			while (doAll && this._lastWritten != this._latestCompressed);
			this.emitting = false;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00008EDC File Offset: 0x000070DC
		private void _DeflateOne(object wi)
		{
			WorkItem workItem = (WorkItem)wi;
			try
			{
				int index = workItem.index;
				CRC32 crc = new CRC32();
				crc.SlurpBlock(workItem.buffer, 0, workItem.inputBytesAvailable);
				this.DeflateOneSegment(workItem);
				workItem.crc = crc.Crc32Result;
				object obj = this._latestLock;
				lock (obj)
				{
					if (workItem.ordinal > this._latestCompressed)
					{
						this._latestCompressed = workItem.ordinal;
					}
				}
				Queue<int> toWrite = this._toWrite;
				lock (toWrite)
				{
					this._toWrite.Enqueue(workItem.index);
				}
				this._newlyCompressedBlob.Set();
			}
			catch (Exception ex)
			{
				object obj = this._eLock;
				lock (obj)
				{
					if (this._pendingException != null)
					{
						this._pendingException = ex;
					}
				}
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00009004 File Offset: 0x00007204
		private bool DeflateOneSegment(WorkItem workitem)
		{
			ZlibCodec compressor = workitem.compressor;
			compressor.ResetDeflate();
			compressor.NextIn = 0;
			compressor.AvailableBytesIn = workitem.inputBytesAvailable;
			compressor.NextOut = 0;
			compressor.AvailableBytesOut = workitem.compressed.Length;
			do
			{
				compressor.Deflate(FlushType.None);
			}
			while (compressor.AvailableBytesIn > 0 || compressor.AvailableBytesOut == 0);
			compressor.Deflate(FlushType.Sync);
			workitem.compressedBytesAvailable = (int)compressor.TotalBytesOut;
			return true;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00009078 File Offset: 0x00007278
		[Conditional("Trace")]
		private void TraceOutput(ParallelDeflateOutputStream.TraceBits bits, string format, params object[] varParams)
		{
			if ((bits & this._DesiredTrace) != ParallelDeflateOutputStream.TraceBits.None)
			{
				object outputLock = this._outputLock;
				lock (outputLock)
				{
					Thread.CurrentThread.GetHashCode();
				}
			}
		}

		/// <summary>
		/// Indicates whether the stream supports Seek operations.
		/// </summary>
		/// <remarks>
		/// Always returns false.
		/// </remarks>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00004975 File Offset: 0x00002B75
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Indicates whether the stream supports Read operations.
		/// </summary>
		/// <remarks>
		/// Always returns false.
		/// </remarks>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00004975 File Offset: 0x00002B75
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Indicates whether the stream supports Write operations.
		/// </summary>
		/// <remarks>
		/// Returns true if the provided stream is writable.
		/// </remarks>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000090CE File Offset: 0x000072CE
		public override bool CanWrite
		{
			get
			{
				return this._outStream.CanWrite;
			}
		}

		/// <summary>
		/// Reading this property always throws a NotSupportedException.
		/// </summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000090DB File Offset: 0x000072DB
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Returns the current position of the output stream.
		/// </summary>
		/// <remarks>
		///   <para>
		///     Because the output gets written by a background thread,
		///     the value may change asynchronously.  Setting this
		///     property always throws a NotSupportedException.
		///   </para>
		/// </remarks>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000090E2 File Offset: 0x000072E2
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000090DB File Offset: 0x000072DB
		public override long Position
		{
			get
			{
				return this._outStream.Position;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// This method always throws a NotSupportedException.
		/// </summary>
		/// <param name="buffer">
		///   The buffer into which data would be read, IF THIS METHOD
		///   ACTUALLY DID ANYTHING.
		/// </param>
		/// <param name="offset">
		///   The offset within that data array at which to insert the
		///   data that is read, IF THIS METHOD ACTUALLY DID
		///   ANYTHING.
		/// </param>
		/// <param name="count">
		///   The number of bytes to write, IF THIS METHOD ACTUALLY DID
		///   ANYTHING.
		/// </param>
		/// <returns>nothing.</returns>
		// Token: 0x060000B4 RID: 180 RVA: 0x000090DB File Offset: 0x000072DB
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// This method always throws a NotSupportedException.
		/// </summary>
		/// <param name="offset">
		///   The offset to seek to....
		///   IF THIS METHOD ACTUALLY DID ANYTHING.
		/// </param>
		/// <param name="origin">
		///   The reference specifying how to apply the offset....  IF
		///   THIS METHOD ACTUALLY DID ANYTHING.
		/// </param>
		/// <returns>nothing. It always throws.</returns>
		// Token: 0x060000B5 RID: 181 RVA: 0x000090DB File Offset: 0x000072DB
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// This method always throws a NotSupportedException.
		/// </summary>
		/// <param name="value">
		///   The new value for the stream length....  IF
		///   THIS METHOD ACTUALLY DID ANYTHING.
		/// </param>
		// Token: 0x060000B6 RID: 182 RVA: 0x000090DB File Offset: 0x000072DB
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x040000CC RID: 204
		private static readonly int IO_BUFFER_SIZE_DEFAULT = 65536;

		// Token: 0x040000CD RID: 205
		private static readonly int BufferPairsPerCore = 4;

		// Token: 0x040000CE RID: 206
		private List<WorkItem> _pool;

		// Token: 0x040000CF RID: 207
		private bool _leaveOpen;

		// Token: 0x040000D0 RID: 208
		private bool emitting;

		// Token: 0x040000D1 RID: 209
		private Stream _outStream;

		// Token: 0x040000D2 RID: 210
		private int _maxBufferPairs;

		// Token: 0x040000D3 RID: 211
		private int _bufferSize = ParallelDeflateOutputStream.IO_BUFFER_SIZE_DEFAULT;

		// Token: 0x040000D4 RID: 212
		private AutoResetEvent _newlyCompressedBlob;

		// Token: 0x040000D5 RID: 213
		private object _outputLock = new object();

		// Token: 0x040000D6 RID: 214
		private bool _isClosed;

		// Token: 0x040000D7 RID: 215
		private bool _firstWriteDone;

		// Token: 0x040000D8 RID: 216
		private int _currentlyFilling;

		// Token: 0x040000D9 RID: 217
		private int _lastFilled;

		// Token: 0x040000DA RID: 218
		private int _lastWritten;

		// Token: 0x040000DB RID: 219
		private int _latestCompressed;

		// Token: 0x040000DC RID: 220
		private int _Crc32;

		// Token: 0x040000DD RID: 221
		private CRC32 _runningCrc;

		// Token: 0x040000DE RID: 222
		private object _latestLock = new object();

		// Token: 0x040000DF RID: 223
		private Queue<int> _toWrite;

		// Token: 0x040000E0 RID: 224
		private Queue<int> _toFill;

		// Token: 0x040000E1 RID: 225
		private long _totalBytesProcessed;

		// Token: 0x040000E2 RID: 226
		private CompressionLevel _compressLevel;

		// Token: 0x040000E3 RID: 227
		private volatile Exception _pendingException;

		// Token: 0x040000E4 RID: 228
		private bool _handlingException;

		// Token: 0x040000E5 RID: 229
		private object _eLock = new object();

		// Token: 0x040000E6 RID: 230
		private ParallelDeflateOutputStream.TraceBits _DesiredTrace = ParallelDeflateOutputStream.TraceBits.EmitLock | ParallelDeflateOutputStream.TraceBits.EmitEnter | ParallelDeflateOutputStream.TraceBits.EmitBegin | ParallelDeflateOutputStream.TraceBits.EmitDone | ParallelDeflateOutputStream.TraceBits.EmitSkip | ParallelDeflateOutputStream.TraceBits.Session | ParallelDeflateOutputStream.TraceBits.Compress | ParallelDeflateOutputStream.TraceBits.WriteEnter | ParallelDeflateOutputStream.TraceBits.WriteTake;

		// Token: 0x02000026 RID: 38
		[Flags]
		private enum TraceBits : uint
		{
			// Token: 0x04000199 RID: 409
			None = 0U,
			// Token: 0x0400019A RID: 410
			NotUsed1 = 1U,
			// Token: 0x0400019B RID: 411
			EmitLock = 2U,
			// Token: 0x0400019C RID: 412
			EmitEnter = 4U,
			// Token: 0x0400019D RID: 413
			EmitBegin = 8U,
			// Token: 0x0400019E RID: 414
			EmitDone = 16U,
			// Token: 0x0400019F RID: 415
			EmitSkip = 32U,
			// Token: 0x040001A0 RID: 416
			EmitAll = 58U,
			// Token: 0x040001A1 RID: 417
			Flush = 64U,
			// Token: 0x040001A2 RID: 418
			Lifecycle = 128U,
			// Token: 0x040001A3 RID: 419
			Session = 256U,
			// Token: 0x040001A4 RID: 420
			Synch = 512U,
			// Token: 0x040001A5 RID: 421
			Instance = 1024U,
			// Token: 0x040001A6 RID: 422
			Compress = 2048U,
			// Token: 0x040001A7 RID: 423
			Write = 4096U,
			// Token: 0x040001A8 RID: 424
			WriteEnter = 8192U,
			// Token: 0x040001A9 RID: 425
			WriteTake = 16384U,
			// Token: 0x040001AA RID: 426
			All = 4294967295U
		}
	}
}
