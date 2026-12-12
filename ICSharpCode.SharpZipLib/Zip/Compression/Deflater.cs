using System;

namespace ICSharpCode.SharpZipLib.Zip.Compression
{
	/// <summary>
	/// This is the Deflater class.  The deflater class compresses input
	/// with the deflate algorithm described in RFC 1951.  It has several
	/// compression levels and three different strategies described below.
	///
	/// This class is <i>not</i> thread safe.  This is inherent in the API, due
	/// to the split of deflate and setInput.
	///
	/// author of the original java version : Jochen Hoenicke
	/// </summary>
	// Token: 0x02000050 RID: 80
	public class Deflater
	{
		/// <summary>
		/// Creates a new deflater with default compression level.
		/// </summary>
		// Token: 0x06000370 RID: 880 RVA: 0x00014651 File Offset: 0x00013651
		public Deflater()
			: this(-1, false)
		{
		}

		/// <summary>
		/// Creates a new deflater with given compression level.
		/// </summary>
		/// <param name="level">
		/// the compression level, a value between NO_COMPRESSION
		/// and BEST_COMPRESSION, or DEFAULT_COMPRESSION.
		/// </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">if lvl is out of range.</exception>
		// Token: 0x06000371 RID: 881 RVA: 0x0001465B File Offset: 0x0001365B
		public Deflater(int level)
			: this(level, false)
		{
		}

		/// <summary>
		/// Creates a new deflater with given compression level.
		/// </summary>
		/// <param name="level">
		/// the compression level, a value between NO_COMPRESSION
		/// and BEST_COMPRESSION.
		/// </param>
		/// <param name="noZlibHeaderOrFooter">
		/// true, if we should suppress the Zlib/RFC1950 header at the
		/// beginning and the adler checksum at the end of the output.  This is
		/// useful for the GZIP/PKZIP formats.
		/// </param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">if lvl is out of range.</exception>
		// Token: 0x06000372 RID: 882 RVA: 0x00014668 File Offset: 0x00013668
		public Deflater(int level, bool noZlibHeaderOrFooter)
		{
			if (level == -1)
			{
				level = 6;
			}
			else if (level < 0 || level > 9)
			{
				throw new ArgumentOutOfRangeException("level");
			}
			this.pending = new DeflaterPending();
			this.engine = new DeflaterEngine(this.pending);
			this.noZlibHeaderOrFooter = noZlibHeaderOrFooter;
			this.SetStrategy(DeflateStrategy.Default);
			this.SetLevel(level);
			this.Reset();
		}

		/// <summary>
		/// Resets the deflater.  The deflater acts afterwards as if it was
		/// just created with the same compression level and strategy as it
		/// had before.
		/// </summary>
		// Token: 0x06000373 RID: 883 RVA: 0x000146CF File Offset: 0x000136CF
		public void Reset()
		{
			this.state = (this.noZlibHeaderOrFooter ? 16 : 0);
			this.totalOut = 0L;
			this.pending.Reset();
			this.engine.Reset();
		}

		/// <summary>
		/// Gets the current adler checksum of the data that was processed so far.
		/// </summary>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00014702 File Offset: 0x00013702
		public int Adler
		{
			get
			{
				return this.engine.Adler;
			}
		}

		/// <summary>
		/// Gets the number of input bytes processed so far.
		/// </summary>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0001470F File Offset: 0x0001370F
		public long TotalIn
		{
			get
			{
				return this.engine.TotalIn;
			}
		}

		/// <summary>
		/// Gets the number of output bytes so far.
		/// </summary>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0001471C File Offset: 0x0001371C
		public long TotalOut
		{
			get
			{
				return this.totalOut;
			}
		}

		/// <summary>
		/// Flushes the current input block.  Further calls to deflate() will
		/// produce enough output to inflate everything in the current input
		/// block.  This is not part of Sun's JDK so I have made it package
		/// private.  It is used by DeflaterOutputStream to implement
		/// flush().
		/// </summary>
		// Token: 0x06000377 RID: 887 RVA: 0x00014724 File Offset: 0x00013724
		public void Flush()
		{
			this.state |= 4;
		}

		/// <summary>
		/// Finishes the deflater with the current input block.  It is an error
		/// to give more input after this method was called.  This method must
		/// be called to force all bytes to be flushed.
		/// </summary>
		// Token: 0x06000378 RID: 888 RVA: 0x00014734 File Offset: 0x00013734
		public void Finish()
		{
			this.state |= 12;
		}

		/// <summary>
		/// Returns true if the stream was finished and no more output bytes
		/// are available.
		/// </summary>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00014745 File Offset: 0x00013745
		public bool IsFinished
		{
			get
			{
				return this.state == 30 && this.pending.IsFlushed;
			}
		}

		/// <summary>
		/// Returns true, if the input buffer is empty.
		/// You should then call setInput(). 
		/// NOTE: This method can also return true when the stream
		/// was finished.
		/// </summary>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0001475E File Offset: 0x0001375E
		public bool IsNeedingInput
		{
			get
			{
				return this.engine.NeedsInput();
			}
		}

		/// <summary>
		/// Sets the data which should be compressed next.  This should be only
		/// called when needsInput indicates that more input is needed.
		/// If you call setInput when needsInput() returns false, the
		/// previous input that is still pending will be thrown away.
		/// The given byte array should not be changed, before needsInput() returns
		/// true again.
		/// This call is equivalent to <code>setInput(input, 0, input.length)</code>.
		/// </summary>
		/// <param name="input">
		/// the buffer containing the input data.
		/// </param>
		/// <exception cref="T:System.InvalidOperationException">
		/// if the buffer was finished() or ended().
		/// </exception>
		// Token: 0x0600037B RID: 891 RVA: 0x0001476B File Offset: 0x0001376B
		public void SetInput(byte[] input)
		{
			this.SetInput(input, 0, input.Length);
		}

		/// <summary>
		/// Sets the data which should be compressed next.  This should be
		/// only called when needsInput indicates that more input is needed.
		/// The given byte array should not be changed, before needsInput() returns
		/// true again.
		/// </summary>
		/// <param name="input">
		/// the buffer containing the input data.
		/// </param>
		/// <param name="offset">
		/// the start of the data.
		/// </param>
		/// <param name="count">
		/// the number of data bytes of input.
		/// </param>
		/// <exception cref="T:System.InvalidOperationException">
		/// if the buffer was Finish()ed or if previous input is still pending.
		/// </exception>
		// Token: 0x0600037C RID: 892 RVA: 0x00014778 File Offset: 0x00013778
		public void SetInput(byte[] input, int offset, int count)
		{
			if ((this.state & 8) != 0)
			{
				throw new InvalidOperationException("Finish() already called");
			}
			this.engine.SetInput(input, offset, count);
		}

		/// <summary>
		/// Sets the compression level.  There is no guarantee of the exact
		/// position of the change, but if you call this when needsInput is
		/// true the change of compression level will occur somewhere near
		/// before the end of the so far given input.
		/// </summary>
		/// <param name="level">
		/// the new compression level.
		/// </param>
		// Token: 0x0600037D RID: 893 RVA: 0x0001479D File Offset: 0x0001379D
		public void SetLevel(int level)
		{
			if (level == -1)
			{
				level = 6;
			}
			else if (level < 0 || level > 9)
			{
				throw new ArgumentOutOfRangeException("level");
			}
			if (this.level != level)
			{
				this.level = level;
				this.engine.SetLevel(level);
			}
		}

		/// <summary>
		/// Get current compression level
		/// </summary>
		/// <returns>Returns the current compression level</returns>
		// Token: 0x0600037E RID: 894 RVA: 0x000147D8 File Offset: 0x000137D8
		public int GetLevel()
		{
			return this.level;
		}

		/// <summary>
		/// Sets the compression strategy. Strategy is one of
		/// DEFAULT_STRATEGY, HUFFMAN_ONLY and FILTERED.  For the exact
		/// position where the strategy is changed, the same as for
		/// SetLevel() applies.
		/// </summary>
		/// <param name="strategy">
		/// The new compression strategy.
		/// </param>
		// Token: 0x0600037F RID: 895 RVA: 0x000147E0 File Offset: 0x000137E0
		public void SetStrategy(DeflateStrategy strategy)
		{
			this.engine.Strategy = strategy;
		}

		/// <summary>
		/// Deflates the current input block with to the given array.
		/// </summary>
		/// <param name="output">
		/// The buffer where compressed data is stored
		/// </param>
		/// <returns>
		/// The number of compressed bytes added to the output, or 0 if either
		/// IsNeedingInput() or IsFinished returns true or length is zero.
		/// </returns>
		// Token: 0x06000380 RID: 896 RVA: 0x000147EE File Offset: 0x000137EE
		public int Deflate(byte[] output)
		{
			return this.Deflate(output, 0, output.Length);
		}

		/// <summary>
		/// Deflates the current input block to the given array.
		/// </summary>
		/// <param name="output">
		/// Buffer to store the compressed data.
		/// </param>
		/// <param name="offset">
		/// Offset into the output array.
		/// </param>
		/// <param name="length">
		/// The maximum number of bytes that may be stored.
		/// </param>
		/// <returns>
		/// The number of compressed bytes added to the output, or 0 if either
		/// needsInput() or finished() returns true or length is zero.
		/// </returns>
		/// <exception cref="T:System.InvalidOperationException">
		/// If Finish() was previously called.
		/// </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// If offset or length don't match the array length.
		/// </exception>
		// Token: 0x06000381 RID: 897 RVA: 0x000147FC File Offset: 0x000137FC
		public int Deflate(byte[] output, int offset, int length)
		{
			int num = length;
			if (this.state == 127)
			{
				throw new InvalidOperationException("Deflater closed");
			}
			if (this.state < 16)
			{
				int num2 = 30720;
				int num3 = this.level - 1 >> 1;
				if (num3 < 0 || num3 > 3)
				{
					num3 = 3;
				}
				num2 |= num3 << 6;
				if ((this.state & 1) != 0)
				{
					num2 |= 32;
				}
				num2 += 31 - num2 % 31;
				this.pending.WriteShortMSB(num2);
				if ((this.state & 1) != 0)
				{
					int adler = this.engine.Adler;
					this.engine.ResetAdler();
					this.pending.WriteShortMSB(adler >> 16);
					this.pending.WriteShortMSB(adler & 65535);
				}
				this.state = 16 | (this.state & 12);
			}
			for (;;)
			{
				int num4 = this.pending.Flush(output, offset, length);
				offset += num4;
				this.totalOut += (long)num4;
				length -= num4;
				if (length == 0 || this.state == 30)
				{
					goto IL_01DE;
				}
				if (!this.engine.Deflate((this.state & 4) != 0, (this.state & 8) != 0))
				{
					if (this.state == 16)
					{
						break;
					}
					if (this.state == 20)
					{
						if (this.level != 0)
						{
							for (int i = 8 + (-this.pending.BitCount & 7); i > 0; i -= 10)
							{
								this.pending.WriteBits(2, 10);
							}
						}
						this.state = 16;
					}
					else if (this.state == 28)
					{
						this.pending.AlignToByte();
						if (!this.noZlibHeaderOrFooter)
						{
							int adler2 = this.engine.Adler;
							this.pending.WriteShortMSB(adler2 >> 16);
							this.pending.WriteShortMSB(adler2 & 65535);
						}
						this.state = 30;
					}
				}
			}
			return num - length;
			IL_01DE:
			return num - length;
		}

		/// <summary>
		/// Sets the dictionary which should be used in the deflate process.
		/// This call is equivalent to <code>setDictionary(dict, 0, dict.Length)</code>.
		/// </summary>
		/// <param name="dictionary">
		/// the dictionary.
		/// </param>
		/// <exception cref="T:System.InvalidOperationException">
		/// if SetInput () or Deflate () were already called or another dictionary was already set.
		/// </exception>
		// Token: 0x06000382 RID: 898 RVA: 0x000149EA File Offset: 0x000139EA
		public void SetDictionary(byte[] dictionary)
		{
			this.SetDictionary(dictionary, 0, dictionary.Length);
		}

		/// <summary>
		/// Sets the dictionary which should be used in the deflate process.
		/// The dictionary is a byte array containing strings that are
		/// likely to occur in the data which should be compressed.  The
		/// dictionary is not stored in the compressed output, only a
		/// checksum.  To decompress the output you need to supply the same
		/// dictionary again.
		/// </summary>
		/// <param name="dictionary">
		/// The dictionary data
		/// </param>
		/// <param name="index">
		/// The index where dictionary information commences.
		/// </param>
		/// <param name="count">
		/// The number of bytes in the dictionary.
		/// </param>
		/// <exception cref="T:System.InvalidOperationException">
		/// If SetInput () or Deflate() were already called or another dictionary was already set.
		/// </exception>
		// Token: 0x06000383 RID: 899 RVA: 0x000149F7 File Offset: 0x000139F7
		public void SetDictionary(byte[] dictionary, int index, int count)
		{
			if (this.state != 0)
			{
				throw new InvalidOperationException();
			}
			this.state = 1;
			this.engine.SetDictionary(dictionary, index, count);
		}

		/// <summary>
		/// The best and slowest compression level.  This tries to find very
		/// long and distant string repetitions.
		/// </summary>
		// Token: 0x04000280 RID: 640
		public const int BEST_COMPRESSION = 9;

		/// <summary>
		/// The worst but fastest compression level.
		/// </summary>
		// Token: 0x04000281 RID: 641
		public const int BEST_SPEED = 1;

		/// <summary>
		/// The default compression level.
		/// </summary>
		// Token: 0x04000282 RID: 642
		public const int DEFAULT_COMPRESSION = -1;

		/// <summary>
		/// This level won't compress at all but output uncompressed blocks.
		/// </summary>
		// Token: 0x04000283 RID: 643
		public const int NO_COMPRESSION = 0;

		/// <summary>
		/// The compression method.  This is the only method supported so far.
		/// There is no need to use this constant at all.
		/// </summary>
		// Token: 0x04000284 RID: 644
		public const int DEFLATED = 8;

		// Token: 0x04000285 RID: 645
		private const int IS_SETDICT = 1;

		// Token: 0x04000286 RID: 646
		private const int IS_FLUSHING = 4;

		// Token: 0x04000287 RID: 647
		private const int IS_FINISHING = 8;

		// Token: 0x04000288 RID: 648
		private const int INIT_STATE = 0;

		// Token: 0x04000289 RID: 649
		private const int SETDICT_STATE = 1;

		// Token: 0x0400028A RID: 650
		private const int BUSY_STATE = 16;

		// Token: 0x0400028B RID: 651
		private const int FLUSHING_STATE = 20;

		// Token: 0x0400028C RID: 652
		private const int FINISHING_STATE = 28;

		// Token: 0x0400028D RID: 653
		private const int FINISHED_STATE = 30;

		// Token: 0x0400028E RID: 654
		private const int CLOSED_STATE = 127;

		/// <summary>
		/// Compression level.
		/// </summary>
		// Token: 0x0400028F RID: 655
		private int level;

		/// <summary>
		/// If true no Zlib/RFC1950 headers or footers are generated
		/// </summary>
		// Token: 0x04000290 RID: 656
		private bool noZlibHeaderOrFooter;

		/// <summary>
		/// The current state.
		/// </summary>
		// Token: 0x04000291 RID: 657
		private int state;

		/// <summary>
		/// The total bytes of output written.
		/// </summary>
		// Token: 0x04000292 RID: 658
		private long totalOut;

		/// <summary>
		/// The pending output.
		/// </summary>
		// Token: 0x04000293 RID: 659
		private DeflaterPending pending;

		/// <summary>
		/// The deflater engine.
		/// </summary>
		// Token: 0x04000294 RID: 660
		private DeflaterEngine engine;
	}
}
