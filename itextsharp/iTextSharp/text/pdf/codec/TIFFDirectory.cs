using System;
using System.Collections.Generic;
using System.IO;
using iTextSharp.text.error_messages;

namespace iTextSharp.text.pdf.codec
{
	// Token: 0x020000F0 RID: 240
	public class TIFFDirectory
	{
		/// The default constructor. 
		// Token: 0x060008E9 RID: 2281 RVA: 0x0003000B File Offset: 0x0002F00B
		private TIFFDirectory()
		{
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00030026 File Offset: 0x0002F026
		private static bool IsValidEndianTag(int endian)
		{
			return endian == 18761 || endian == 19789;
		}

		/// Constructs a TIFFDirectory from a SeekableStream.
		/// The directory parameter specifies which directory to read from
		/// the linked list present in the stream; directory 0 is normally
		/// read but it is possible to store multiple images in a single
		/// TIFF file by maintaing multiple directories.
		///
		/// @param stream a SeekableStream to read from.
		/// @param directory the index of the directory to read.
		// Token: 0x060008EB RID: 2283 RVA: 0x0003003C File Offset: 0x0002F03C
		public TIFFDirectory(RandomAccessFileOrArray stream, int directory)
		{
			long num = (long)stream.FilePointer;
			stream.Seek(0L);
			int num2 = stream.ReadUnsignedShort();
			if (!TIFFDirectory.IsValidEndianTag(num2))
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("bad.endianness.tag.not.0x4949.or.0x4d4d"));
			}
			this.isBigEndian = num2 == 19789;
			int num3 = this.ReadUnsignedShort(stream);
			if (num3 != 42)
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("bad.magic.number.should.be.42"));
			}
			long num4 = this.ReadUnsignedInt(stream);
			for (int i = 0; i < directory; i++)
			{
				if (num4 == 0L)
				{
					throw new ArgumentException(MessageLocalization.GetComposedMessage("directory.number.too.large"));
				}
				stream.Seek(num4);
				int num5 = this.ReadUnsignedShort(stream);
				stream.Skip((long)(12 * num5));
				num4 = this.ReadUnsignedInt(stream);
			}
			stream.Seek(num4);
			this.Initialize(stream);
			stream.Seek(num);
		}

		/// Constructs a TIFFDirectory by reading a SeekableStream.
		/// The ifd_offset parameter specifies the stream offset from which
		/// to begin reading; this mechanism is sometimes used to store
		/// private IFDs within a TIFF file that are not part of the normal
		/// sequence of IFDs.
		///
		/// @param stream a SeekableStream to read from.
		/// @param ifd_offset the long byte offset of the directory.
		/// @param directory the index of the directory to read beyond the
		///        one at the current stream offset; zero indicates the IFD
		///        at the current offset.
		// Token: 0x060008EC RID: 2284 RVA: 0x00030124 File Offset: 0x0002F124
		public TIFFDirectory(RandomAccessFileOrArray stream, long ifd_offset, int directory)
		{
			long num = (long)stream.FilePointer;
			stream.Seek(0L);
			int num2 = stream.ReadUnsignedShort();
			if (!TIFFDirectory.IsValidEndianTag(num2))
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("bad.endianness.tag.not.0x4949.or.0x4d4d"));
			}
			this.isBigEndian = num2 == 19789;
			stream.Seek(ifd_offset);
			for (int i = 0; i < directory; i++)
			{
				int num3 = this.ReadUnsignedShort(stream);
				stream.Seek(ifd_offset + (long)(12 * num3));
				ifd_offset = this.ReadUnsignedInt(stream);
				stream.Seek(ifd_offset);
			}
			this.Initialize(stream);
			stream.Seek(num);
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x000301D0 File Offset: 0x0002F1D0
		private void Initialize(RandomAccessFileOrArray stream)
		{
			long num = 0L;
			long num2 = (long)stream.Length;
			this.IFDOffset = (long)stream.FilePointer;
			this.numEntries = this.ReadUnsignedShort(stream);
			this.fields = new TIFFField[this.numEntries];
			for (int i = 0; i < this.numEntries; i++)
			{
				if (num >= num2)
				{
					break;
				}
				int num3 = this.ReadUnsignedShort(stream);
				int num4 = this.ReadUnsignedShort(stream);
				int num5 = (int)this.ReadUnsignedInt(stream);
				bool flag = true;
				num = (long)(stream.FilePointer + 4);
				try
				{
					if (num5 * TIFFDirectory.sizeOfType[num4] > 4)
					{
						long num6 = this.ReadUnsignedInt(stream);
						if (num6 < num2)
						{
							stream.Seek(num6);
						}
						else
						{
							flag = false;
						}
					}
				}
				catch (ArgumentOutOfRangeException)
				{
					flag = false;
				}
				if (flag)
				{
					this.fieldIndex[num3] = i;
					object obj = null;
					switch (num4)
					{
					case 1:
					case 2:
					case 6:
					case 7:
					{
						byte[] array = new byte[num5];
						stream.ReadFully(array, 0, num5);
						if (num4 == 2)
						{
							int j = 0;
							int num7 = 0;
							List<string> list = new List<string>();
							while (j < num5)
							{
								while (j < num5 && array[j++] != 0)
								{
								}
								char[] array2 = new char[j - num7];
								Array.Copy(array, num7, array2, 0, j - num7);
								list.Add(new string(array2));
								num7 = j;
							}
							num5 = list.Count;
							string[] array3 = new string[num5];
							for (int k = 0; k < num5; k++)
							{
								array3[k] = list[k];
							}
							obj = array3;
						}
						else
						{
							obj = array;
						}
						break;
					}
					case 3:
					{
						char[] array4 = new char[num5];
						for (int l = 0; l < num5; l++)
						{
							array4[l] = (char)this.ReadUnsignedShort(stream);
						}
						obj = array4;
						break;
					}
					case 4:
					{
						long[] array5 = new long[num5];
						for (int l = 0; l < num5; l++)
						{
							array5[l] = this.ReadUnsignedInt(stream);
						}
						obj = array5;
						break;
					}
					case 5:
					{
						long[][] array6 = new long[num5][];
						for (int l = 0; l < num5; l++)
						{
							long num8 = this.ReadUnsignedInt(stream);
							long num9 = this.ReadUnsignedInt(stream);
							array6[l] = new long[] { num8, num9 };
						}
						obj = array6;
						break;
					}
					case 8:
					{
						short[] array7 = new short[num5];
						for (int l = 0; l < num5; l++)
						{
							array7[l] = this.ReadShort(stream);
						}
						obj = array7;
						break;
					}
					case 9:
					{
						int[] array8 = new int[num5];
						for (int l = 0; l < num5; l++)
						{
							array8[l] = this.ReadInt(stream);
						}
						obj = array8;
						break;
					}
					case 10:
					{
						int[,] array9 = new int[num5, 2];
						for (int l = 0; l < num5; l++)
						{
							array9[l, 0] = this.ReadInt(stream);
							array9[l, 1] = this.ReadInt(stream);
						}
						obj = array9;
						break;
					}
					case 11:
					{
						float[] array10 = new float[num5];
						for (int l = 0; l < num5; l++)
						{
							array10[l] = this.ReadFloat(stream);
						}
						obj = array10;
						break;
					}
					case 12:
					{
						double[] array11 = new double[num5];
						for (int l = 0; l < num5; l++)
						{
							array11[l] = this.ReadDouble(stream);
						}
						obj = array11;
						break;
					}
					}
					this.fields[i] = new TIFFField(num3, num4, num5, obj);
				}
				stream.Seek(num);
			}
			try
			{
				this.nextIFDOffset = this.ReadUnsignedInt(stream);
			}
			catch
			{
				this.nextIFDOffset = 0L;
			}
		}

		/// Returns the number of directory entries. 
		// Token: 0x060008EE RID: 2286 RVA: 0x00030568 File Offset: 0x0002F568
		public int GetNumEntries()
		{
			return this.numEntries;
		}

		/// Returns the value of a given tag as a TIFFField,
		/// or null if the tag is not present.
		// Token: 0x060008EF RID: 2287 RVA: 0x00030570 File Offset: 0x0002F570
		public TIFFField GetField(int tag)
		{
			int num;
			if (this.fieldIndex.TryGetValue(tag, out num))
			{
				return this.fields[num];
			}
			return null;
		}

		/// Returns true if a tag appears in the directory.
		// Token: 0x060008F0 RID: 2288 RVA: 0x00030597 File Offset: 0x0002F597
		public bool IsTagPresent(int tag)
		{
			return this.fieldIndex.ContainsKey(tag);
		}

		/// Returns an ordered array of ints indicating the tag
		/// values.
		// Token: 0x060008F1 RID: 2289 RVA: 0x000305A8 File Offset: 0x0002F5A8
		public int[] GetTags()
		{
			int[] array = new int[this.fieldIndex.Count];
			this.fieldIndex.Keys.CopyTo(array, 0);
			return array;
		}

		/// Returns an array of TIFFFields containing all the fields
		/// in this directory.
		// Token: 0x060008F2 RID: 2290 RVA: 0x000305D9 File Offset: 0x0002F5D9
		public TIFFField[] GetFields()
		{
			return this.fields;
		}

		/// Returns the value of a particular index of a given tag as a
		/// byte.  The caller is responsible for ensuring that the tag is
		/// present and has type TIFFField.TIFF_SBYTE, TIFF_BYTE, or
		/// TIFF_UNDEFINED.
		// Token: 0x060008F3 RID: 2291 RVA: 0x000305E4 File Offset: 0x0002F5E4
		public byte GetFieldAsByte(int tag, int index)
		{
			int num = this.fieldIndex[tag];
			byte[] asBytes = this.fields[num].GetAsBytes();
			return asBytes[index];
		}

		/// Returns the value of index 0 of a given tag as a
		/// byte.  The caller is responsible for ensuring that the tag is
		/// present and has  type TIFFField.TIFF_SBYTE, TIFF_BYTE, or
		/// TIFF_UNDEFINED.
		// Token: 0x060008F4 RID: 2292 RVA: 0x0003060F File Offset: 0x0002F60F
		public byte GetFieldAsByte(int tag)
		{
			return this.GetFieldAsByte(tag, 0);
		}

		/// Returns the value of a particular index of a given tag as a
		/// long.  The caller is responsible for ensuring that the tag is
		/// present and has type TIFF_BYTE, TIFF_SBYTE, TIFF_UNDEFINED,
		/// TIFF_SHORT, TIFF_SSHORT, TIFF_SLONG or TIFF_LONG.
		// Token: 0x060008F5 RID: 2293 RVA: 0x0003061C File Offset: 0x0002F61C
		public long GetFieldAsLong(int tag, int index)
		{
			int num = this.fieldIndex[tag];
			return this.fields[num].GetAsLong(index);
		}

		/// Returns the value of index 0 of a given tag as a
		/// long.  The caller is responsible for ensuring that the tag is
		/// present and has type TIFF_BYTE, TIFF_SBYTE, TIFF_UNDEFINED,
		/// TIFF_SHORT, TIFF_SSHORT, TIFF_SLONG or TIFF_LONG.
		// Token: 0x060008F6 RID: 2294 RVA: 0x00030644 File Offset: 0x0002F644
		public long GetFieldAsLong(int tag)
		{
			return this.GetFieldAsLong(tag, 0);
		}

		/// Returns the value of a particular index of a given tag as a
		/// float.  The caller is responsible for ensuring that the tag is
		/// present and has numeric type (all but TIFF_UNDEFINED and
		/// TIFF_ASCII).
		// Token: 0x060008F7 RID: 2295 RVA: 0x00030650 File Offset: 0x0002F650
		public float GetFieldAsFloat(int tag, int index)
		{
			int num = this.fieldIndex[tag];
			return this.fields[num].GetAsFloat(index);
		}

		/// Returns the value of index 0 of a given tag as a float.  The
		/// caller is responsible for ensuring that the tag is present and
		/// has numeric type (all but TIFF_UNDEFINED and TIFF_ASCII).
		// Token: 0x060008F8 RID: 2296 RVA: 0x00030678 File Offset: 0x0002F678
		public float GetFieldAsFloat(int tag)
		{
			return this.GetFieldAsFloat(tag, 0);
		}

		/// Returns the value of a particular index of a given tag as a
		/// double.  The caller is responsible for ensuring that the tag is
		/// present and has numeric type (all but TIFF_UNDEFINED and
		/// TIFF_ASCII).
		// Token: 0x060008F9 RID: 2297 RVA: 0x00030684 File Offset: 0x0002F684
		public double GetFieldAsDouble(int tag, int index)
		{
			int num = this.fieldIndex[tag];
			return this.fields[num].GetAsDouble(index);
		}

		/// Returns the value of index 0 of a given tag as a double.  The
		/// caller is responsible for ensuring that the tag is present and
		/// has numeric type (all but TIFF_UNDEFINED and TIFF_ASCII).
		// Token: 0x060008FA RID: 2298 RVA: 0x000306AC File Offset: 0x0002F6AC
		public double GetFieldAsDouble(int tag)
		{
			return this.GetFieldAsDouble(tag, 0);
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x000306B6 File Offset: 0x0002F6B6
		private short ReadShort(RandomAccessFileOrArray stream)
		{
			if (this.isBigEndian)
			{
				return stream.ReadShort();
			}
			return stream.ReadShortLE();
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x000306CD File Offset: 0x0002F6CD
		private int ReadUnsignedShort(RandomAccessFileOrArray stream)
		{
			if (this.isBigEndian)
			{
				return stream.ReadUnsignedShort();
			}
			return stream.ReadUnsignedShortLE();
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x000306E4 File Offset: 0x0002F6E4
		private int ReadInt(RandomAccessFileOrArray stream)
		{
			if (this.isBigEndian)
			{
				return stream.ReadInt();
			}
			return stream.ReadIntLE();
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x000306FB File Offset: 0x0002F6FB
		private long ReadUnsignedInt(RandomAccessFileOrArray stream)
		{
			if (this.isBigEndian)
			{
				return stream.ReadUnsignedInt();
			}
			return stream.ReadUnsignedIntLE();
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00030712 File Offset: 0x0002F712
		private long ReadLong(RandomAccessFileOrArray stream)
		{
			if (this.isBigEndian)
			{
				return stream.ReadLong();
			}
			return stream.ReadLongLE();
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00030729 File Offset: 0x0002F729
		private float ReadFloat(RandomAccessFileOrArray stream)
		{
			if (this.isBigEndian)
			{
				return stream.ReadFloat();
			}
			return stream.ReadFloatLE();
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00030740 File Offset: 0x0002F740
		private double ReadDouble(RandomAccessFileOrArray stream)
		{
			if (this.isBigEndian)
			{
				return stream.ReadDouble();
			}
			return stream.ReadDoubleLE();
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00030757 File Offset: 0x0002F757
		private static int ReadUnsignedShort(RandomAccessFileOrArray stream, bool isBigEndian)
		{
			if (isBigEndian)
			{
				return stream.ReadUnsignedShort();
			}
			return stream.ReadUnsignedShortLE();
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x00030769 File Offset: 0x0002F769
		private static long ReadUnsignedInt(RandomAccessFileOrArray stream, bool isBigEndian)
		{
			if (isBigEndian)
			{
				return stream.ReadUnsignedInt();
			}
			return stream.ReadUnsignedIntLE();
		}

		/// Returns the number of image directories (subimages) stored in a
		/// given TIFF file, represented by a <code>SeekableStream</code>.
		// Token: 0x06000904 RID: 2308 RVA: 0x0003077C File Offset: 0x0002F77C
		public static int GetNumDirectories(RandomAccessFileOrArray stream)
		{
			long num = (long)stream.FilePointer;
			stream.Seek(0L);
			int num2 = stream.ReadUnsignedShort();
			if (!TIFFDirectory.IsValidEndianTag(num2))
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("bad.endianness.tag.not.0x4949.or.0x4d4d"));
			}
			bool flag = num2 == 19789;
			int num3 = TIFFDirectory.ReadUnsignedShort(stream, flag);
			if (num3 != 42)
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("bad.magic.number.should.be.42"));
			}
			stream.Seek(4L);
			long num4 = TIFFDirectory.ReadUnsignedInt(stream, flag);
			int num5 = 0;
			while (num4 != 0L)
			{
				num5++;
				try
				{
					stream.Seek(num4);
					int num6 = TIFFDirectory.ReadUnsignedShort(stream, flag);
					stream.Skip((long)(12 * num6));
					num4 = TIFFDirectory.ReadUnsignedInt(stream, flag);
				}
				catch (EndOfStreamException)
				{
					break;
				}
			}
			stream.Seek(num);
			return num5;
		}

		/// Returns a bool indicating whether the byte order used in the
		/// the TIFF file is big-endian (i.e. whether the byte order is from
		/// the most significant to the least significant)
		// Token: 0x06000905 RID: 2309 RVA: 0x00030848 File Offset: 0x0002F848
		public bool IsBigEndian()
		{
			return this.isBigEndian;
		}

		/// Returns the offset of the IFD corresponding to this
		/// <code>TIFFDirectory</code>.
		// Token: 0x06000906 RID: 2310 RVA: 0x00030850 File Offset: 0x0002F850
		public long GetIFDOffset()
		{
			return this.IFDOffset;
		}

		/// Returns the offset of the next IFD after the IFD corresponding to this
		/// <code>TIFFDirectory</code>.
		// Token: 0x06000907 RID: 2311 RVA: 0x00030858 File Offset: 0x0002F858
		public long GetNextIFDOffset()
		{
			return this.nextIFDOffset;
		}

		/// A bool storing the endianness of the stream. 
		// Token: 0x0400079C RID: 1948
		private bool isBigEndian;

		/// The number of entries in the IFD. 
		// Token: 0x0400079D RID: 1949
		private int numEntries;

		/// An array of TIFFFields. 
		// Token: 0x0400079E RID: 1950
		private TIFFField[] fields;

		/// A Hashtable indexing the fields by tag number. 
		// Token: 0x0400079F RID: 1951
		private Dictionary<int, int> fieldIndex = new Dictionary<int, int>();

		/// The offset of this IFD. 
		// Token: 0x040007A0 RID: 1952
		private long IFDOffset = 8L;

		/// The offset of the next IFD. 
		// Token: 0x040007A1 RID: 1953
		private long nextIFDOffset;

		// Token: 0x040007A2 RID: 1954
		private static int[] sizeOfType = new int[]
		{
			0, 1, 1, 2, 4, 8, 1, 1, 2, 4,
			8, 4, 8
		};
	}
}
