using System;
using System.IO;
using System.Text;

namespace ICSharpCode.SharpZipLib.Tar
{
	/// <summary>
	/// The TarInputStream reads a UNIX tar archive as an InputStream.
	/// methods are provided to position at each successive entry in
	/// the archive, and the read each entry as a normal input stream
	/// using read().
	/// </summary>
	// Token: 0x02000041 RID: 65
	public class TarInputStream : Stream
	{
		/// <summary>
		/// Construct a TarInputStream with default block factor
		/// </summary>
		/// <param name="inputStream">stream to source data from</param>
		// Token: 0x060002C5 RID: 709 RVA: 0x0000FFCB File Offset: 0x0000EFCB
		public TarInputStream(Stream inputStream)
			: this(inputStream, 20)
		{
		}

		/// <summary>
		/// Construct a TarInputStream with user specified block factor
		/// </summary>
		/// <param name="inputStream">stream to source data from</param>
		/// <param name="blockFactor">block factor to apply to archive</param>
		// Token: 0x060002C6 RID: 710 RVA: 0x0000FFD6 File Offset: 0x0000EFD6
		public TarInputStream(Stream inputStream, int blockFactor)
		{
			this.inputStream = inputStream;
			this.tarBuffer = TarBuffer.CreateInputTarBuffer(inputStream, blockFactor);
		}

		/// <summary>
		/// Get/set flag indicating ownership of the underlying stream.
		/// When the flag is true <see cref="M:ICSharpCode.SharpZipLib.Tar.TarInputStream.Close"></see> will close the underlying stream also.
		/// </summary>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0000FFF2 File Offset: 0x0000EFF2
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x0000FFFF File Offset: 0x0000EFFF
		public bool IsStreamOwner
		{
			get
			{
				return this.tarBuffer.IsStreamOwner;
			}
			set
			{
				this.tarBuffer.IsStreamOwner = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current stream supports reading
		/// </summary>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0001000D File Offset: 0x0000F00D
		public override bool CanRead
		{
			get
			{
				return this.inputStream.CanRead;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the current stream supports seeking
		/// This property always returns false.
		/// </summary>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0001001A File Offset: 0x0000F01A
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets a value indicating if the stream supports writing.
		/// This property always returns false.
		/// </summary>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0001001D File Offset: 0x0000F01D
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// The length in bytes of the stream
		/// </summary>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00010020 File Offset: 0x0000F020
		public override long Length
		{
			get
			{
				return this.inputStream.Length;
			}
		}

		/// <summary>
		/// Gets or sets the position within the stream. 
		/// Setting the Position is not supported and throws a NotSupportedExceptionNotSupportedException
		/// </summary>
		/// <exception cref="T:System.NotSupportedException">Any attempt to set position</exception>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0001002D File Offset: 0x0000F02D
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0001003A File Offset: 0x0000F03A
		public override long Position
		{
			get
			{
				return this.inputStream.Position;
			}
			set
			{
				throw new NotSupportedException("TarInputStream Seek not supported");
			}
		}

		/// <summary>
		/// Flushes the baseInputStream
		/// </summary>
		// Token: 0x060002CF RID: 719 RVA: 0x00010046 File Offset: 0x0000F046
		public override void Flush()
		{
			this.inputStream.Flush();
		}

		/// <summary>
		/// Set the streams position.  This operation is not supported and will throw a NotSupportedException
		/// </summary>
		/// <param name="offset">The offset relative to the origin to seek to.</param>
		/// <param name="origin">The <see cref="T:System.IO.SeekOrigin" /> to start seeking from.</param>
		/// <returns>The new position in the stream.</returns>
		/// <exception cref="T:System.NotSupportedException">Any access</exception>
		// Token: 0x060002D0 RID: 720 RVA: 0x00010053 File Offset: 0x0000F053
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException("TarInputStream Seek not supported");
		}

		/// <summary>
		/// Sets the length of the stream
		/// This operation is not supported and will throw a NotSupportedException
		/// </summary>
		/// <param name="value">The new stream length.</param>
		/// <exception cref="T:System.NotSupportedException">Any access</exception>
		// Token: 0x060002D1 RID: 721 RVA: 0x0001005F File Offset: 0x0000F05F
		public override void SetLength(long value)
		{
			throw new NotSupportedException("TarInputStream SetLength not supported");
		}

		/// <summary>
		/// Writes a block of bytes to this stream using data from a buffer.
		/// This operation is not supported and will throw a NotSupportedException
		/// </summary>
		/// <param name="buffer">The buffer containing bytes to write.</param>
		/// <param name="offset">The offset in the buffer of the frist byte to write.</param>
		/// <param name="count">The number of bytes to write.</param>
		/// <exception cref="T:System.NotSupportedException">Any access</exception>
		// Token: 0x060002D2 RID: 722 RVA: 0x0001006B File Offset: 0x0000F06B
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException("TarInputStream Write not supported");
		}

		/// <summary>
		/// Writes a byte to the current position in the file stream.
		/// This operation is not supported and will throw a NotSupportedException
		/// </summary>
		/// <param name="value">The byte value to write.</param>
		/// <exception cref="T:System.NotSupportedException">Any access</exception>
		// Token: 0x060002D3 RID: 723 RVA: 0x00010077 File Offset: 0x0000F077
		public override void WriteByte(byte value)
		{
			throw new NotSupportedException("TarInputStream WriteByte not supported");
		}

		/// <summary>
		/// Reads a byte from the current tar archive entry.
		/// </summary>
		/// <returns>A byte cast to an int; -1 if the at the end of the stream.</returns>
		// Token: 0x060002D4 RID: 724 RVA: 0x00010084 File Offset: 0x0000F084
		public override int ReadByte()
		{
			byte[] array = new byte[1];
			int num = this.Read(array, 0, 1);
			if (num <= 0)
			{
				return -1;
			}
			return (int)array[0];
		}

		/// <summary>
		/// Reads bytes from the current tar archive entry.
		///
		/// This method is aware of the boundaries of the current
		/// entry in the archive and will deal with them appropriately
		/// </summary>
		/// <param name="buffer">
		/// The buffer into which to place bytes read.
		/// </param>
		/// <param name="offset">
		/// The offset at which to place bytes read.
		/// </param>
		/// <param name="count">
		/// The number of bytes to read.
		/// </param>
		/// <returns>
		/// The number of bytes read, or 0 at end of stream/EOF.
		/// </returns>
		// Token: 0x060002D5 RID: 725 RVA: 0x000100AC File Offset: 0x0000F0AC
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = 0;
			if (this.entryOffset >= this.entrySize)
			{
				return 0;
			}
			long num2 = (long)count;
			if (num2 + this.entryOffset > this.entrySize)
			{
				num2 = this.entrySize - this.entryOffset;
			}
			if (this.readBuffer != null)
			{
				int num3 = ((num2 > (long)this.readBuffer.Length) ? this.readBuffer.Length : ((int)num2));
				Array.Copy(this.readBuffer, 0, buffer, offset, num3);
				if (num3 >= this.readBuffer.Length)
				{
					this.readBuffer = null;
				}
				else
				{
					int num4 = this.readBuffer.Length - num3;
					byte[] array = new byte[num4];
					Array.Copy(this.readBuffer, num3, array, 0, num4);
					this.readBuffer = array;
				}
				num += num3;
				num2 -= (long)num3;
				offset += num3;
			}
			while (num2 > 0L)
			{
				byte[] array2 = this.tarBuffer.ReadBlock();
				if (array2 == null)
				{
					throw new TarException("unexpected EOF with " + num2 + " bytes unread");
				}
				int num5 = (int)num2;
				int num6 = array2.Length;
				if (num6 > num5)
				{
					Array.Copy(array2, 0, buffer, offset, num5);
					this.readBuffer = new byte[num6 - num5];
					Array.Copy(array2, num5, this.readBuffer, 0, num6 - num5);
				}
				else
				{
					num5 = num6;
					Array.Copy(array2, 0, buffer, offset, num6);
				}
				num += num5;
				num2 -= (long)num5;
				offset += num5;
			}
			this.entryOffset += (long)num;
			return num;
		}

		/// <summary>
		/// Closes this stream. Calls the TarBuffer's close() method.
		/// The underlying stream is closed by the TarBuffer.
		/// </summary>
		// Token: 0x060002D6 RID: 726 RVA: 0x00010227 File Offset: 0x0000F227
		public override void Close()
		{
			this.tarBuffer.Close();
		}

		/// <summary>
		/// Set the entry factory for this instance.
		/// </summary>
		/// <param name="factory">The factory for creating new entries</param>
		// Token: 0x060002D7 RID: 727 RVA: 0x00010234 File Offset: 0x0000F234
		public void SetEntryFactory(TarInputStream.IEntryFactory factory)
		{
			this.entryFactory = factory;
		}

		/// <summary>
		/// Get the record size being used by this stream's TarBuffer.
		/// </summary>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0001023D File Offset: 0x0000F23D
		public int RecordSize
		{
			get
			{
				return this.tarBuffer.RecordSize;
			}
		}

		/// <summary>
		/// Get the record size being used by this stream's TarBuffer.
		/// </summary>
		/// <returns>
		/// TarBuffer record size.
		/// </returns>
		// Token: 0x060002D9 RID: 729 RVA: 0x0001024A File Offset: 0x0000F24A
		[Obsolete("Use RecordSize property instead")]
		public int GetRecordSize()
		{
			return this.tarBuffer.RecordSize;
		}

		/// <summary>
		/// Get the available data that can be read from the current
		/// entry in the archive. This does not indicate how much data
		/// is left in the entire archive, only in the current entry.
		/// This value is determined from the entry's size header field
		/// and the amount of data already read from the current entry.
		/// </summary>
		/// <returns>
		/// The number of available bytes for the current entry.
		/// </returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00010257 File Offset: 0x0000F257
		public long Available
		{
			get
			{
				return this.entrySize - this.entryOffset;
			}
		}

		/// <summary>
		/// Skip bytes in the input buffer. This skips bytes in the
		/// current entry's data, not the entire archive, and will
		/// stop at the end of the current entry's data if the number
		/// to skip extends beyond that point.
		/// </summary>
		/// <param name="skipCount">
		/// The number of bytes to skip.
		/// </param>
		// Token: 0x060002DB RID: 731 RVA: 0x00010268 File Offset: 0x0000F268
		public void Skip(long skipCount)
		{
			byte[] array = new byte[8192];
			int num3;
			for (long num = skipCount; num > 0L; num -= (long)num3)
			{
				int num2 = ((num > (long)array.Length) ? array.Length : ((int)num));
				num3 = this.Read(array, 0, num2);
				if (num3 == -1)
				{
					return;
				}
			}
		}

		/// <summary>
		/// Return a value of true if marking is supported; false otherwise.
		/// </summary>
		/// <remarks>Currently marking is not supported, the return value is always false.</remarks>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002DC RID: 732 RVA: 0x000102AC File Offset: 0x0000F2AC
		public bool IsMarkSupported
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Since we do not support marking just yet, we do nothing.
		/// </summary>
		/// <param name="markLimit">
		/// The limit to mark.
		/// </param>
		// Token: 0x060002DD RID: 733 RVA: 0x000102AF File Offset: 0x0000F2AF
		public void Mark(int markLimit)
		{
		}

		/// <summary>
		/// Since we do not support marking just yet, we do nothing.
		/// </summary>
		// Token: 0x060002DE RID: 734 RVA: 0x000102B1 File Offset: 0x0000F2B1
		public void Reset()
		{
		}

		/// <summary>
		/// Get the next entry in this tar archive. This will skip
		/// over any remaining data in the current entry, if there
		/// is one, and place the input stream at the header of the
		/// next entry, and read the header and instantiate a new
		/// TarEntry from the header bytes and return that entry.
		/// If there are no more entries in the archive, null will
		/// be returned to indicate that the end of the archive has
		/// been reached.
		/// </summary>
		/// <returns>
		/// The next TarEntry in the archive, or null.
		/// </returns>
		// Token: 0x060002DF RID: 735 RVA: 0x000102B4 File Offset: 0x0000F2B4
		public TarEntry GetNextEntry()
		{
			if (this.hasHitEOF)
			{
				return null;
			}
			if (this.currentEntry != null)
			{
				this.SkipToNextEntry();
			}
			byte[] array = this.tarBuffer.ReadBlock();
			if (array == null)
			{
				this.hasHitEOF = true;
			}
			else if (TarBuffer.IsEndOfArchiveBlock(array))
			{
				this.hasHitEOF = true;
			}
			if (this.hasHitEOF)
			{
				this.currentEntry = null;
			}
			else
			{
				try
				{
					TarHeader tarHeader = new TarHeader();
					tarHeader.ParseBuffer(array);
					if (!tarHeader.IsChecksumValid)
					{
						throw new TarException("Header checksum is invalid");
					}
					this.entryOffset = 0L;
					this.entrySize = tarHeader.Size;
					StringBuilder stringBuilder = null;
					if (tarHeader.TypeFlag == 76)
					{
						byte[] array2 = new byte[512];
						long num = this.entrySize;
						stringBuilder = new StringBuilder();
						while (num > 0L)
						{
							int num2 = this.Read(array2, 0, (num > (long)array2.Length) ? array2.Length : ((int)num));
							if (num2 == -1)
							{
								throw new InvalidHeaderException("Failed to read long name entry");
							}
							stringBuilder.Append(TarHeader.ParseName(array2, 0, num2).ToString());
							num -= (long)num2;
						}
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					else if (tarHeader.TypeFlag == 103)
					{
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					else if (tarHeader.TypeFlag == 120)
					{
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					else if (tarHeader.TypeFlag == 86)
					{
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					else if (tarHeader.TypeFlag != 48 && tarHeader.TypeFlag != 0 && tarHeader.TypeFlag != 49 && tarHeader.TypeFlag != 50 && tarHeader.TypeFlag != 53)
					{
						this.SkipToNextEntry();
						array = this.tarBuffer.ReadBlock();
					}
					if (this.entryFactory == null)
					{
						this.currentEntry = new TarEntry(array);
						if (stringBuilder != null)
						{
							this.currentEntry.Name = stringBuilder.ToString();
						}
					}
					else
					{
						this.currentEntry = this.entryFactory.CreateEntry(array);
					}
					this.entryOffset = 0L;
					this.entrySize = this.currentEntry.Size;
				}
				catch (InvalidHeaderException ex)
				{
					this.entrySize = 0L;
					this.entryOffset = 0L;
					this.currentEntry = null;
					string text = string.Format("Bad header in record {0} block {1} {2}", this.tarBuffer.CurrentRecord, this.tarBuffer.CurrentBlock, ex.Message);
					throw new InvalidHeaderException(text);
				}
			}
			return this.currentEntry;
		}

		/// <summary>
		/// Copies the contents of the current tar archive entry directly into
		/// an output stream.
		/// </summary>
		/// <param name="outputStream">
		/// The OutputStream into which to write the entry's data.
		/// </param>
		// Token: 0x060002E0 RID: 736 RVA: 0x0001053C File Offset: 0x0000F53C
		public void CopyEntryContents(Stream outputStream)
		{
			byte[] array = new byte[32768];
			for (;;)
			{
				int num = this.Read(array, 0, array.Length);
				if (num <= 0)
				{
					break;
				}
				outputStream.Write(array, 0, num);
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00010570 File Offset: 0x0000F570
		private void SkipToNextEntry()
		{
			long num = this.entrySize - this.entryOffset;
			if (num > 0L)
			{
				this.Skip(num);
			}
			this.readBuffer = null;
		}

		/// <summary>
		/// Flag set when last block has been read
		/// </summary>
		// Token: 0x040001D8 RID: 472
		protected bool hasHitEOF;

		/// <summary>
		/// Size of this entry as recorded in header
		/// </summary>
		// Token: 0x040001D9 RID: 473
		protected long entrySize;

		/// <summary>
		/// Number of bytes read for this entry so far
		/// </summary>
		// Token: 0x040001DA RID: 474
		protected long entryOffset;

		/// <summary>
		/// Buffer used with calls to <code>Read()</code>
		/// </summary>		
		// Token: 0x040001DB RID: 475
		protected byte[] readBuffer;

		/// <summary>
		/// Working buffer
		/// </summary>
		// Token: 0x040001DC RID: 476
		protected TarBuffer tarBuffer;

		/// <summary>
		/// Current entry being read
		/// </summary>
		// Token: 0x040001DD RID: 477
		private TarEntry currentEntry;

		/// <summary>
		/// Factory used to create TarEntry or descendant class instance
		/// </summary>
		// Token: 0x040001DE RID: 478
		protected TarInputStream.IEntryFactory entryFactory;

		/// <summary>
		/// Stream used as the source of input data.
		/// </summary>
		// Token: 0x040001DF RID: 479
		private readonly Stream inputStream;

		/// <summary>
		/// This interface is provided, along with the method <see cref="M:ICSharpCode.SharpZipLib.Tar.TarInputStream.SetEntryFactory(ICSharpCode.SharpZipLib.Tar.TarInputStream.IEntryFactory)" />, to allow
		/// the programmer to have their own <see cref="T:ICSharpCode.SharpZipLib.Tar.TarEntry" /> subclass instantiated for the
		/// entries return from <see cref="M:ICSharpCode.SharpZipLib.Tar.TarInputStream.GetNextEntry" />.
		/// </summary>
		// Token: 0x02000042 RID: 66
		public interface IEntryFactory
		{
			/// <summary>
			/// Create an entry based on name alone
			/// </summary>
			/// <param name="name">
			/// Name of the new EntryPointNotFoundException to create
			/// </param>
			/// <returns>created TarEntry or descendant class</returns>
			// Token: 0x060002E2 RID: 738
			TarEntry CreateEntry(string name);

			/// <summary>
			/// Create an instance based on an actual file
			/// </summary>
			/// <param name="fileName">
			/// Name of file to represent in the entry
			/// </param>
			/// <returns>
			/// Created TarEntry or descendant class
			/// </returns>
			// Token: 0x060002E3 RID: 739
			TarEntry CreateEntryFromFile(string fileName);

			/// <summary>
			/// Create a tar entry based on the header information passed
			/// </summary>
			/// <param name="headerBuffer">
			/// Buffer containing header information to create an an entry from.
			/// </param>
			/// <returns>
			/// Created TarEntry or descendant class
			/// </returns>
			// Token: 0x060002E4 RID: 740
			TarEntry CreateEntry(byte[] headerBuffer);
		}

		/// <summary>
		/// Standard entry factory class creating instances of the class TarEntry
		/// </summary>
		// Token: 0x02000043 RID: 67
		public class EntryFactoryAdapter : TarInputStream.IEntryFactory
		{
			/// <summary>
			/// Create a <see cref="T:ICSharpCode.SharpZipLib.Tar.TarEntry" /> based on named
			/// </summary>
			/// <param name="name">The name to use for the entry</param>
			/// <returns>A new <see cref="T:ICSharpCode.SharpZipLib.Tar.TarEntry" /></returns>
			// Token: 0x060002E5 RID: 741 RVA: 0x0001059E File Offset: 0x0000F59E
			public TarEntry CreateEntry(string name)
			{
				return TarEntry.CreateTarEntry(name);
			}

			/// <summary>
			/// Create a tar entry with details obtained from <paramref name="fileName">file</paramref>
			/// </summary>
			/// <param name="fileName">The name of the file to retrieve details from.</param>
			/// <returns>A new <see cref="T:ICSharpCode.SharpZipLib.Tar.TarEntry" /></returns>
			// Token: 0x060002E6 RID: 742 RVA: 0x000105A6 File Offset: 0x0000F5A6
			public TarEntry CreateEntryFromFile(string fileName)
			{
				return TarEntry.CreateEntryFromFile(fileName);
			}

			/// <summary>
			/// Create an entry based on details in <paramref name="headerBuffer">header</paramref>
			/// </summary>			
			/// <param name="headerBuffer">The buffer containing entry details.</param>
			/// <returns>A new <see cref="T:ICSharpCode.SharpZipLib.Tar.TarEntry" /></returns>
			// Token: 0x060002E7 RID: 743 RVA: 0x000105AE File Offset: 0x0000F5AE
			public TarEntry CreateEntry(byte[] headerBuffer)
			{
				return new TarEntry(headerBuffer);
			}
		}
	}
}
