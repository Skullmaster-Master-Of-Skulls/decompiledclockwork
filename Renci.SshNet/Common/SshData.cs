using System;
using System.Collections.Generic;
using System.Text;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// Base ssh data serialization type
	/// </summary>
	// Token: 0x02000103 RID: 259
	public abstract class SshData
	{
		/// <summary>
		/// Gets the underlying <see cref="T:Renci.SshNet.Common.SshDataStream" /> that is used for reading and writing SSH data.
		/// </summary>
		/// <value>
		/// The underlying <see cref="T:Renci.SshNet.Common.SshDataStream" /> that is used for reading and writing SSH data.
		/// </value>
		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00024E22 File Offset: 0x00023022
		protected SshDataStream DataStream
		{
			get
			{
				return this._stream;
			}
		}

		/// <summary>
		/// Gets a value indicating whether all data from the buffer has been read.
		/// </summary>
		/// <value>
		/// <c>true</c> if this instance is end of data; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00024E2A File Offset: 0x0002302A
		protected bool IsEndOfData
		{
			get
			{
				return this._stream.Position >= this._stream.Length;
			}
		}

		/// <summary>
		/// Gets the index that represents zero in current data type.
		/// </summary>
		/// <value>
		/// The index of the zero reader.
		/// </value>
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x0000CAD2 File Offset: 0x0000ACD2
		protected virtual int ZeroReaderIndex
		{
			get
			{
				return 0;
			}
		}

		/// <summary>
		/// Gets the size of the message in bytes.
		/// </summary>
		/// <value>
		/// The size of the messages in bytes.
		/// </value>
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0000CAD2 File Offset: 0x0000ACD2
		protected virtual int BufferCapacity
		{
			get
			{
				return 0;
			}
		}

		/// <summary>
		/// Gets data bytes array
		/// </summary>
		/// <returns>Byte array representation of data structure.</returns>
		// Token: 0x06000B02 RID: 2818 RVA: 0x00024E48 File Offset: 0x00023048
		public byte[] GetBytes()
		{
			int bufferCapacity = this.BufferCapacity;
			SshDataStream sshDataStream = new SshDataStream((bufferCapacity != -1) ? bufferCapacity : 64);
			this.WriteBytes(sshDataStream);
			return sshDataStream.ToArray();
		}

		/// <summary>
		/// Writes the current message to the specified <see cref="T:Renci.SshNet.Common.SshDataStream" />.
		/// </summary>
		/// <param name="stream">The <see cref="T:Renci.SshNet.Common.SshDataStream" /> to write the message to.</param>
		// Token: 0x06000B03 RID: 2819 RVA: 0x00024E78 File Offset: 0x00023078
		protected virtual void WriteBytes(SshDataStream stream)
		{
			this._stream = stream;
			this.SaveData();
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x00024E87 File Offset: 0x00023087
		internal T OfType<T>() where T : SshData, new()
		{
			T t = new T();
			t.LoadBytes(this._loadedData, this._offset);
			t.LoadData();
			return t;
		}

		/// <summary>
		/// Loads data from specified bytes.
		/// </summary>
		/// <param name="value">Bytes array.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="value" /> is <c>null</c>.</exception>
		// Token: 0x06000B05 RID: 2821 RVA: 0x00024EB0 File Offset: 0x000230B0
		public void Load(byte[] value)
		{
			this.Load(value, 0);
		}

		/// <summary>
		/// Loads data from the specified buffer.
		/// </summary>
		/// <param name="value">Bytes array.</param>
		/// <param name="offset">The zero-based offset in <paramref name="value" /> at which to begin reading SSH data.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="value" /> is <c>null</c>.</exception>
		// Token: 0x06000B06 RID: 2822 RVA: 0x00024EBA File Offset: 0x000230BA
		public void Load(byte[] value, int offset)
		{
			this.LoadBytes(value, offset);
			this.LoadData();
		}

		/// <summary>
		/// Called when type specific data need to be loaded.
		/// </summary>
		// Token: 0x06000B07 RID: 2823
		protected abstract void LoadData();

		/// <summary>
		/// Called when type specific data need to be saved.
		/// </summary>
		// Token: 0x06000B08 RID: 2824
		protected abstract void SaveData();

		/// <summary>
		/// Loads data bytes into internal buffer.
		/// </summary>
		/// <param name="bytes">The bytes.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="bytes" /> is <c>null</c>.</exception>
		// Token: 0x06000B09 RID: 2825 RVA: 0x00024ECA File Offset: 0x000230CA
		protected void LoadBytes(byte[] bytes)
		{
			this.LoadBytes(bytes, 0);
		}

		/// <summary>
		/// Loads data bytes into internal buffer.
		/// </summary>
		/// <param name="bytes">The bytes.</param>
		/// <param name="offset">The zero-based offset in <paramref name="bytes" /> at which to begin reading SSH data.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="bytes" /> is <c>null</c>.</exception>
		// Token: 0x06000B0A RID: 2826 RVA: 0x00024ED4 File Offset: 0x000230D4
		protected void LoadBytes(byte[] bytes, int offset)
		{
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes");
			}
			this._loadedData = bytes;
			this._offset = offset;
			this._stream = new SshDataStream(bytes);
			this.ResetReader();
		}

		/// <summary>
		/// Resets internal data reader index.
		/// </summary>
		// Token: 0x06000B0B RID: 2827 RVA: 0x00024F04 File Offset: 0x00023104
		protected void ResetReader()
		{
			this._stream.Position = (long)(this.ZeroReaderIndex + this._offset);
		}

		/// <summary>
		/// Reads all data left in internal buffer at current position.
		/// </summary>
		/// <returns>An array of bytes containing the remaining data in the internal buffer.</returns>
		// Token: 0x06000B0C RID: 2828 RVA: 0x00024F20 File Offset: 0x00023120
		protected byte[] ReadBytes()
		{
			int num = (int)(this._stream.Length - this._stream.Position);
			byte[] array = new byte[num];
			this._stream.Read(array, 0, num);
			return array;
		}

		/// <summary>
		/// Reads next specified number of bytes data type from internal buffer.
		/// </summary>
		/// <param name="length">Number of bytes to read.</param>
		/// <returns>An array of bytes that was read from the internal buffer.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="length" /> is greater than the internal buffer size.</exception>
		// Token: 0x06000B0D RID: 2829 RVA: 0x00024F60 File Offset: 0x00023160
		protected byte[] ReadBytes(int length)
		{
			byte[] array = new byte[length];
			if (this._stream.Read(array, 0, length) < length)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			return array;
		}

		/// <summary>
		/// Reads next byte data type from internal buffer.
		/// </summary>
		/// <returns>Byte read.</returns>
		// Token: 0x06000B0E RID: 2830 RVA: 0x00024F91 File Offset: 0x00023191
		protected byte ReadByte()
		{
			int num = this._stream.ReadByte();
			if (num == -1)
			{
				throw new InvalidOperationException("Attempt to read past the end of the SSH data stream.");
			}
			return (byte)num;
		}

		/// <summary>
		/// Reads next boolean data type from internal buffer.
		/// </summary>
		/// <returns>Boolean read.</returns>
		// Token: 0x06000B0F RID: 2831 RVA: 0x00024FAE File Offset: 0x000231AE
		protected bool ReadBoolean()
		{
			return this.ReadByte() > 0;
		}

		/// <summary>
		/// Reads next uint16 data type from internal buffer.
		/// </summary>
		/// <returns>uint16 read</returns>
		// Token: 0x06000B10 RID: 2832 RVA: 0x00024FBC File Offset: 0x000231BC
		protected ushort ReadUInt16()
		{
			byte[] array = this.ReadBytes(2);
			return (ushort)(((int)array[0] << 8) | (int)array[1]);
		}

		/// <summary>
		/// Reads next uint32 data type from internal buffer.
		/// </summary>
		/// <returns>uint32 read</returns>
		// Token: 0x06000B11 RID: 2833 RVA: 0x00024FDC File Offset: 0x000231DC
		protected uint ReadUInt32()
		{
			byte[] array = this.ReadBytes(4);
			return (uint)(((int)array[0] << 24) | ((int)array[1] << 16) | ((int)array[2] << 8) | (int)array[3]);
		}

		/// <summary>
		/// Reads next uint64 data type from internal buffer.
		/// </summary>
		/// <returns>uint64 read</returns>
		// Token: 0x06000B12 RID: 2834 RVA: 0x00025008 File Offset: 0x00023208
		protected ulong ReadUInt64()
		{
			byte[] array = this.ReadBytes(8);
			return ((ulong)array[0] << 56) | ((ulong)array[1] << 48) | ((ulong)array[2] << 40) | ((ulong)array[3] << 32) | ((ulong)array[4] << 24) | ((ulong)array[5] << 16) | ((ulong)array[6] << 8) | (ulong)array[7];
		}

		/// <summary>
		/// Reads next string data type from internal buffer using the specific encoding.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.String" /> read.
		/// </returns>
		// Token: 0x06000B13 RID: 2835 RVA: 0x00025058 File Offset: 0x00023258
		protected string ReadString(Encoding encoding)
		{
			return this._stream.ReadString(encoding);
		}

		/// <summary>
		/// Reads next data type as byte array from internal buffer.
		/// </summary>
		/// <returns>
		/// The bytes read.
		/// </returns>
		// Token: 0x06000B14 RID: 2836 RVA: 0x00025066 File Offset: 0x00023266
		protected byte[] ReadBinary()
		{
			return this._stream.ReadBinary();
		}

		/// <summary>
		/// Reads next name-list data type from internal buffer.
		/// </summary>
		/// <returns>
		/// String array or read data.
		/// </returns>
		// Token: 0x06000B15 RID: 2837 RVA: 0x00025073 File Offset: 0x00023273
		protected string[] ReadNamesList()
		{
			return this.ReadString(SshData.Ascii).Split(new char[] { ',' });
		}

		/// <summary>
		/// Reads next extension-pair data type from internal buffer.
		/// </summary>
		/// <returns>Extensions pair dictionary.</returns>
		// Token: 0x06000B16 RID: 2838 RVA: 0x00025090 File Offset: 0x00023290
		protected IDictionary<string, string> ReadExtensionPair()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			while (!this.IsEndOfData)
			{
				string text = this.ReadString(SshData.Ascii);
				string text2 = this.ReadString(SshData.Ascii);
				dictionary.Add(text, text2);
			}
			return dictionary;
		}

		/// <summary>
		/// Writes bytes array data into internal buffer.
		/// </summary>
		/// <param name="data">Byte array data to write.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="data" /> is <c>null</c>.</exception>
		// Token: 0x06000B17 RID: 2839 RVA: 0x000250CE File Offset: 0x000232CE
		protected void Write(byte[] data)
		{
			this._stream.Write(data);
		}

		/// <summary>
		/// Writes a sequence of bytes to the current SSH data stream and advances the current position
		/// within this stream by the number of bytes written.
		/// </summary>
		/// <param name="buffer">An array of bytes. This method write <paramref name="count" /> bytes from buffer to the current SSH data stream.</param>
		/// <param name="offset">The zero-based offset in <paramref name="buffer" /> at which to begin writing bytes to the SSH data stream.</param>
		/// <param name="count">The number of bytes to be written to the current SSH data stream.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is greater than the buffer length.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		// Token: 0x06000B18 RID: 2840 RVA: 0x000250DC File Offset: 0x000232DC
		protected void Write(byte[] buffer, int offset, int count)
		{
			this._stream.Write(buffer, offset, count);
		}

		/// <summary>
		/// Writes <see cref="T:System.Byte" /> data into internal buffer.
		/// </summary>
		/// <param name="data"><see cref="T:System.Byte" /> data to write.</param>
		// Token: 0x06000B19 RID: 2841 RVA: 0x000250EC File Offset: 0x000232EC
		protected void Write(byte data)
		{
			this._stream.WriteByte(data);
		}

		/// <summary>
		/// Writes <see cref="T:System.Boolean" /> into internal buffer.
		/// </summary>
		/// <param name="data"><see cref="T:System.Boolean" /> data to write.</param>
		// Token: 0x06000B1A RID: 2842 RVA: 0x000250FA File Offset: 0x000232FA
		protected void Write(bool data)
		{
			this.Write(data ? 1 : 0);
		}

		/// <summary>
		/// Writes <see cref="T:System.UInt32" /> data into internal buffer.
		/// </summary>
		/// <param name="data"><see cref="T:System.UInt32" /> data to write.</param>
		// Token: 0x06000B1B RID: 2843 RVA: 0x00025109 File Offset: 0x00023309
		protected void Write(uint data)
		{
			this._stream.Write(data);
		}

		/// <summary>
		/// Writes <see cref="T:System.UInt64" /> data into internal buffer.
		/// </summary>
		/// <param name="data"><see cref="T:System.UInt64" /> data to write.</param>
		// Token: 0x06000B1C RID: 2844 RVA: 0x00025117 File Offset: 0x00023317
		protected void Write(ulong data)
		{
			this._stream.Write(data);
		}

		/// <summary>
		/// Writes <see cref="T:System.String" /> data into internal buffer using default encoding.
		/// </summary>
		/// <param name="data"><see cref="T:System.String" /> data to write.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="data" /> is <c>null</c>.</exception>
		// Token: 0x06000B1D RID: 2845 RVA: 0x00025125 File Offset: 0x00023325
		protected void Write(string data)
		{
			this.Write(data, SshData.Utf8);
		}

		/// <summary>
		/// Writes <see cref="T:System.String" /> data into internal buffer using the specified encoding.
		/// </summary>
		/// <param name="data"><see cref="T:System.String" /> data to write.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="data" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="encoding" /> is <c>null</c>.</exception>
		// Token: 0x06000B1E RID: 2846 RVA: 0x00025133 File Offset: 0x00023333
		protected void Write(string data, Encoding encoding)
		{
			this._stream.Write(data, encoding);
		}

		/// <summary>
		/// Writes data into internal buffer.
		/// </summary>
		/// <param name="buffer">The data to write.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		// Token: 0x06000B1F RID: 2847 RVA: 0x00025142 File Offset: 0x00023342
		protected void WriteBinaryString(byte[] buffer)
		{
			this._stream.WriteBinary(buffer);
		}

		/// <summary>
		/// Writes data into internal buffer.
		/// </summary>
		/// <param name="buffer">An array of bytes. This method write <paramref name="count" /> bytes from buffer to the current SSH data stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin writing bytes to the SSH data stream.</param>
		/// <param name="count">The number of bytes to be written to the current SSH data stream.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is greater than the buffer length.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		// Token: 0x06000B20 RID: 2848 RVA: 0x00025150 File Offset: 0x00023350
		protected void WriteBinary(byte[] buffer, int offset, int count)
		{
			this._stream.WriteBinary(buffer, offset, count);
		}

		/// <summary>
		/// Writes mpint data into internal buffer.
		/// </summary>
		/// <param name="data">mpint data to write.</param>
		// Token: 0x06000B21 RID: 2849 RVA: 0x00025160 File Offset: 0x00023360
		protected void Write(BigInteger data)
		{
			this._stream.Write(data);
		}

		/// <summary>
		/// Writes name-list data into internal buffer.
		/// </summary>
		/// <param name="data">name-list data to write.</param>
		// Token: 0x06000B22 RID: 2850 RVA: 0x0002516E File Offset: 0x0002336E
		protected void Write(string[] data)
		{
			this.Write(string.Join(",", data), SshData.Ascii);
		}

		/// <summary>
		/// Writes extension-pair data into internal buffer.
		/// </summary>
		/// <param name="data">extension-pair data to write.</param>
		// Token: 0x06000B23 RID: 2851 RVA: 0x00025188 File Offset: 0x00023388
		protected void Write(IDictionary<string, string> data)
		{
			foreach (KeyValuePair<string, string> keyValuePair in data)
			{
				this.Write(keyValuePair.Key, SshData.Ascii);
				this.Write(keyValuePair.Value, SshData.Ascii);
			}
		}

		// Token: 0x0400040E RID: 1038
		internal const int DefaultCapacity = 64;

		// Token: 0x0400040F RID: 1039
		internal static readonly Encoding Ascii = Encoding.ASCII;

		// Token: 0x04000410 RID: 1040
		internal static readonly Encoding Utf8 = Encoding.UTF8;

		// Token: 0x04000411 RID: 1041
		private SshDataStream _stream;

		// Token: 0x04000412 RID: 1042
		private byte[] _loadedData;

		// Token: 0x04000413 RID: 1043
		private int _offset;
	}
}
