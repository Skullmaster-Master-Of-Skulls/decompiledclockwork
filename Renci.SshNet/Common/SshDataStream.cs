using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// Specialized <see cref="T:System.IO.MemoryStream" /> for reading and writing data SSH data.
	/// </summary>
	// Token: 0x02000108 RID: 264
	public class SshDataStream : MemoryStream
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.SshDataStream" /> class with an expandable capacity initialized
		/// as specified.
		/// </summary>
		/// <param name="capacity">The initial size of the internal array in bytes.</param>
		// Token: 0x06000B32 RID: 2866 RVA: 0x0002522B File Offset: 0x0002342B
		public SshDataStream(int capacity)
			: base(capacity)
		{
		}

		/// <summary>
		/// Initializes a new non-resizable instance of the <see cref="T:Renci.SshNet.Common.SshDataStream" /> class based on the specified byte array.
		/// </summary>
		/// <param name="buffer">The array of unsigned bytes from which to create the current stream.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		// Token: 0x06000B33 RID: 2867 RVA: 0x00025234 File Offset: 0x00023434
		public SshDataStream(byte[] buffer)
			: base(buffer)
		{
		}

		/// <summary>
		/// Gets a value indicating whether all data from the SSH data stream has been read.
		/// </summary>
		/// <value>
		/// <c>true</c> if this instance is end of data; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0002523D File Offset: 0x0002343D
		public bool IsEndOfData
		{
			get
			{
				return this.Position >= this.Length;
			}
		}

		/// <summary>
		/// Writes an <see cref="T:System.UInt32" /> to the SSH data stream.
		/// </summary>
		/// <param name="value"><see cref="T:System.UInt32" /> data to write.</param>
		// Token: 0x06000B35 RID: 2869 RVA: 0x00025250 File Offset: 0x00023450
		public void Write(uint value)
		{
			byte[] bytes = value.GetBytes();
			this.Write(bytes, 0, bytes.Length);
		}

		/// <summary>
		/// Writes an <see cref="T:System.UInt64" /> to the SSH data stream.
		/// </summary>
		/// <param name="value"><see cref="T:System.UInt64" /> data to write.</param>
		// Token: 0x06000B36 RID: 2870 RVA: 0x00025270 File Offset: 0x00023470
		public void Write(ulong value)
		{
			byte[] bytes = value.GetBytes();
			this.Write(bytes, 0, bytes.Length);
		}

		/// <summary>
		/// Writes a <see cref="T:Renci.SshNet.Common.BigInteger" /> into the SSH data stream.
		/// </summary>
		/// <param name="data">The <see cref="T:Renci.SshNet.Common.BigInteger" /> to write.</param>
		// Token: 0x06000B37 RID: 2871 RVA: 0x00025290 File Offset: 0x00023490
		public void Write(BigInteger data)
		{
			byte[] array = data.ToByteArray().Reverse<byte>();
			this.WriteBinary(array, 0, array.Length);
		}

		/// <summary>
		/// Writes bytes array data into the SSH data stream.
		/// </summary>
		/// <param name="data">Byte array data to write.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="data" /> is <c>null</c>.</exception>
		// Token: 0x06000B38 RID: 2872 RVA: 0x000252B5 File Offset: 0x000234B5
		public void Write(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.Write(data, 0, data.Length);
		}

		/// <summary>
		/// Reads a byte array from the SSH data stream.
		/// </summary>
		/// <returns>
		/// The byte array read from the SSH data stream.
		/// </returns>
		// Token: 0x06000B39 RID: 2873 RVA: 0x000252D0 File Offset: 0x000234D0
		public byte[] ReadBinary()
		{
			uint num = this.ReadUInt32();
			if (num > 2147483647U)
			{
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, "Data longer than {0} is not supported.", new object[] { int.MaxValue }));
			}
			return this.ReadBytes((int)num);
		}

		/// <summary>
		/// Writes a buffer preceded by its length into the SSH data stream.
		/// </summary>
		/// <param name="buffer">The data to write.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		// Token: 0x06000B3A RID: 2874 RVA: 0x0002531B File Offset: 0x0002351B
		public void WriteBinary(byte[] buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.WriteBinary(buffer, 0, buffer.Length);
		}

		/// <summary>
		/// Writes a buffer preceded by its length into the SSH data stream.
		/// </summary>
		/// <param name="buffer">An array of bytes. This method write <paramref name="count" /> bytes from buffer to the current SSH data stream.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="buffer" /> at which to begin writing bytes to the SSH data stream.</param>
		/// <param name="count">The number of bytes to be written to the current SSH data stream.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="buffer" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentException">The sum of <paramref name="offset" /> and <paramref name="count" /> is greater than the buffer length.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="offset" /> or <paramref name="count" /> is negative.</exception>
		// Token: 0x06000B3B RID: 2875 RVA: 0x00025336 File Offset: 0x00023536
		public void WriteBinary(byte[] buffer, int offset, int count)
		{
			this.Write((uint)count);
			this.Write(buffer, offset, count);
		}

		/// <summary>
		/// Writes string data to the SSH data stream using the specified encoding.
		/// </summary>
		/// <param name="s">The string data to write.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="s" /> is <c>null</c>.</exception>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="encoding" /> is <c>null</c>.</exception>
		// Token: 0x06000B3C RID: 2876 RVA: 0x00025348 File Offset: 0x00023548
		public void Write(string s, Encoding encoding)
		{
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			byte[] bytes = encoding.GetBytes(s);
			this.WriteBinary(bytes, 0, bytes.Length);
		}

		/// <summary>
		/// Reads a <see cref="T:Renci.SshNet.Common.BigInteger" /> from the SSH datastream.
		/// </summary>
		/// <returns>
		/// The <see cref="T:Renci.SshNet.Common.BigInteger" /> read from the SSH data stream.
		/// </returns>
		// Token: 0x06000B3D RID: 2877 RVA: 0x00025378 File Offset: 0x00023578
		public BigInteger ReadBigInt()
		{
			uint num = this.ReadUInt32();
			return new BigInteger(this.ReadBytes((int)num).Reverse<byte>());
		}

		/// <summary>
		/// Reads the next <see cref="T:System.UInt32" /> data type from the SSH data stream.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.UInt32" /> read from the SSH data stream.
		/// </returns>
		// Token: 0x06000B3E RID: 2878 RVA: 0x000253A0 File Offset: 0x000235A0
		public uint ReadUInt32()
		{
			byte[] array = this.ReadBytes(4);
			return (uint)(((int)array[0] << 24) | ((int)array[1] << 16) | ((int)array[2] << 8) | (int)array[3]);
		}

		/// <summary>
		/// Reads the next <see cref="T:System.UInt64" /> data type from the SSH data stream.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.UInt64" /> read from the SSH data stream.
		/// </returns>
		// Token: 0x06000B3F RID: 2879 RVA: 0x000253CC File Offset: 0x000235CC
		public ulong ReadUInt64()
		{
			byte[] array = this.ReadBytes(8);
			return ((ulong)array[0] << 56) | ((ulong)array[1] << 48) | ((ulong)array[2] << 40) | ((ulong)array[3] << 32) | ((ulong)array[4] << 24) | ((ulong)array[5] << 16) | ((ulong)array[6] << 8) | (ulong)array[7];
		}

		/// <summary>
		/// Reads the next <see cref="T:System.String" /> data type from the SSH data stream.
		/// </summary>
		/// <returns>
		/// The <see cref="T:System.String" /> read from the SSH data stream.
		/// </returns>
		// Token: 0x06000B40 RID: 2880 RVA: 0x0002541C File Offset: 0x0002361C
		public string ReadString(Encoding encoding)
		{
			uint num = this.ReadUInt32();
			if (num > 2147483647U)
			{
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, "Strings longer than {0} is not supported.", new object[] { int.MaxValue }));
			}
			byte[] array = this.ReadBytes((int)num);
			return encoding.GetString(array, 0, array.Length);
		}

		/// <summary>
		/// Reads next specified number of bytes data type from internal buffer.
		/// </summary>
		/// <param name="length">Number of bytes to read.</param>
		/// <returns>
		/// An array of bytes that was read from the internal buffer.
		/// </returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="length" /> is greater than the internal buffer size.</exception>
		// Token: 0x06000B41 RID: 2881 RVA: 0x00025474 File Offset: 0x00023674
		private byte[] ReadBytes(int length)
		{
			byte[] array = new byte[length];
			if (this.Read(array, 0, length) < length)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			return array;
		}

		/// <summary>
		/// Writes the stream contents to a byte array, regardless of the <see cref="P:System.IO.MemoryStream.Position" />.
		/// </summary>
		/// <returns>
		/// This method returns the contents of the <see cref="T:Renci.SshNet.Common.SshDataStream" /> as a byte array.
		/// </returns>
		/// <remarks>
		/// If the current instance was constructed on a provided byte array, a copy of the section of the array
		/// to which this instance has access is returned.
		/// </remarks>
		// Token: 0x06000B42 RID: 2882 RVA: 0x000254A0 File Offset: 0x000236A0
		public override byte[] ToArray()
		{
			if ((long)this.Capacity == this.Length)
			{
				return this.GetBuffer();
			}
			return base.ToArray();
		}
	}
}
