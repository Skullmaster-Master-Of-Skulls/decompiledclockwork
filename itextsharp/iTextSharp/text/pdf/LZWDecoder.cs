using System;
using System.IO;
using iTextSharp.text.error_messages;

namespace iTextSharp.text.pdf
{
	/// A class for performing LZW decoding.
	// Token: 0x020004E7 RID: 1255
	public class LZWDecoder
	{
		/// Method to decode LZW compressed data.
		///
		/// @param data            The compressed data.
		/// @param uncompData      Array to return the uncompressed data in.
		// Token: 0x06002AED RID: 10989 RVA: 0x00104AA8 File Offset: 0x00103AA8
		public void Decode(byte[] data, Stream uncompData)
		{
			if (data[0] == 0 && data[1] == 1)
			{
				throw new Exception(MessageLocalization.GetComposedMessage("lzw.flavour.not.supported"));
			}
			this.InitializeStringTable();
			this.data = data;
			this.uncompData = uncompData;
			this.bytePointer = 0;
			this.nextData = 0;
			this.nextBits = 0;
			int num = 0;
			int num2;
			while ((num2 = this.NextCode) != 257)
			{
				if (num2 == 256)
				{
					this.InitializeStringTable();
					num2 = this.NextCode;
					if (num2 == 257)
					{
						return;
					}
					this.WriteString(this.stringTable[num2]);
					num = num2;
				}
				else if (num2 < this.tableIndex)
				{
					byte[] array = this.stringTable[num2];
					this.WriteString(array);
					this.AddStringToTable(this.stringTable[num], array[0]);
					num = num2;
				}
				else
				{
					byte[] array = this.stringTable[num];
					array = this.ComposeString(array, array[0]);
					this.WriteString(array);
					this.AddStringToTable(array);
					num = num2;
				}
			}
		}

		/// Initialize the string table.
		// Token: 0x06002AEE RID: 10990 RVA: 0x00104B94 File Offset: 0x00103B94
		public void InitializeStringTable()
		{
			this.stringTable = new byte[8192][];
			for (int i = 0; i < 256; i++)
			{
				this.stringTable[i] = new byte[1];
				this.stringTable[i][0] = (byte)i;
			}
			this.tableIndex = 258;
			this.bitsToGet = 9;
		}

		/// Write out the string just uncompressed.
		// Token: 0x06002AEF RID: 10991 RVA: 0x00104BEE File Offset: 0x00103BEE
		public void WriteString(byte[] str)
		{
			this.uncompData.Write(str, 0, str.Length);
		}

		/// Add a new string to the string table.
		// Token: 0x06002AF0 RID: 10992 RVA: 0x00104C00 File Offset: 0x00103C00
		public void AddStringToTable(byte[] oldstring, byte newstring)
		{
			int num = oldstring.Length;
			byte[] array = new byte[num + 1];
			Array.Copy(oldstring, 0, array, 0, num);
			array[num] = newstring;
			this.stringTable[this.tableIndex++] = array;
			if (this.tableIndex == 511)
			{
				this.bitsToGet = 10;
				return;
			}
			if (this.tableIndex == 1023)
			{
				this.bitsToGet = 11;
				return;
			}
			if (this.tableIndex == 2047)
			{
				this.bitsToGet = 12;
			}
		}

		/// Add a new string to the string table.
		// Token: 0x06002AF1 RID: 10993 RVA: 0x00104C84 File Offset: 0x00103C84
		public void AddStringToTable(byte[] str)
		{
			this.stringTable[this.tableIndex++] = str;
			if (this.tableIndex == 511)
			{
				this.bitsToGet = 10;
				return;
			}
			if (this.tableIndex == 1023)
			{
				this.bitsToGet = 11;
				return;
			}
			if (this.tableIndex == 2047)
			{
				this.bitsToGet = 12;
			}
		}

		/// Append <code>newstring</code> to the end of <code>oldstring</code>.
		// Token: 0x06002AF2 RID: 10994 RVA: 0x00104CEC File Offset: 0x00103CEC
		public byte[] ComposeString(byte[] oldstring, byte newstring)
		{
			int num = oldstring.Length;
			byte[] array = new byte[num + 1];
			Array.Copy(oldstring, 0, array, 0, num);
			array[num] = newstring;
			return array;
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06002AF3 RID: 10995 RVA: 0x00104D18 File Offset: 0x00103D18
		public int NextCode
		{
			get
			{
				int num2;
				try
				{
					this.nextData = (this.nextData << 8) | (int)(this.data[this.bytePointer++] & byte.MaxValue);
					this.nextBits += 8;
					if (this.nextBits < this.bitsToGet)
					{
						this.nextData = (this.nextData << 8) | (int)(this.data[this.bytePointer++] & byte.MaxValue);
						this.nextBits += 8;
					}
					int num = (this.nextData >> this.nextBits - this.bitsToGet) & this.andTable[this.bitsToGet - 9];
					this.nextBits -= this.bitsToGet;
					num2 = num;
				}
				catch
				{
					num2 = 257;
				}
				return num2;
			}
		}

		// Token: 0x04001DB0 RID: 7600
		private byte[][] stringTable;

		// Token: 0x04001DB1 RID: 7601
		private byte[] data;

		// Token: 0x04001DB2 RID: 7602
		private Stream uncompData;

		// Token: 0x04001DB3 RID: 7603
		private int tableIndex;

		// Token: 0x04001DB4 RID: 7604
		private int bitsToGet = 9;

		// Token: 0x04001DB5 RID: 7605
		private int bytePointer;

		// Token: 0x04001DB6 RID: 7606
		private int nextData;

		// Token: 0x04001DB7 RID: 7607
		private int nextBits;

		// Token: 0x04001DB8 RID: 7608
		internal int[] andTable = new int[] { 511, 1023, 2047, 4095 };
	}
}
