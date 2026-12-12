using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001E8 RID: 488
	internal class DefiniteLengthInputStream : LimitedInputStream
	{
		// Token: 0x06000C1A RID: 3098 RVA: 0x00030334 File Offset: 0x0002F334
		internal DefiniteLengthInputStream(Stream inStream, int length)
			: base(inStream, length)
		{
			if (length < 0)
			{
				throw new ArgumentException("negative lengths not allowed", "length");
			}
			this._originalLength = length;
			this._remaining = length;
			if (length == 0)
			{
				this.SetParentEofDetect(true);
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00030378 File Offset: 0x0002F378
		internal int Remaining
		{
			get
			{
				return this._remaining;
			}
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0003038C File Offset: 0x0002F38C
		public override int ReadByte()
		{
			if (this._remaining == 0)
			{
				return -1;
			}
			int num = this._in.ReadByte();
			if (num < 0)
			{
				throw new EndOfStreamException(string.Concat(new object[] { "DEF length ", this._originalLength, " object truncated by ", this._remaining }));
			}
			if (--this._remaining == 0)
			{
				this.SetParentEofDetect(true);
			}
			return num;
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00030410 File Offset: 0x0002F410
		public override int Read(byte[] buf, int off, int len)
		{
			if (this._remaining == 0)
			{
				return 0;
			}
			int num = Math.Min(len, this._remaining);
			int num2 = this._in.Read(buf, off, num);
			if (num2 < 1)
			{
				throw new EndOfStreamException(string.Concat(new object[] { "DEF length ", this._originalLength, " object truncated by ", this._remaining }));
			}
			if ((this._remaining -= num2) == 0)
			{
				this.SetParentEofDetect(true);
			}
			return num2;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000304A4 File Offset: 0x0002F4A4
		internal void ReadAllIntoByteArray(byte[] buf)
		{
			if (this._remaining != buf.Length)
			{
				throw new ArgumentException("buffer length not right for data");
			}
			if ((this._remaining -= Streams.ReadFully(this._in, buf)) != 0)
			{
				throw new EndOfStreamException(string.Concat(new object[] { "DEF length ", this._originalLength, " object truncated by ", this._remaining }));
			}
			this.SetParentEofDetect(true);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0003052C File Offset: 0x0002F52C
		internal byte[] ToArray()
		{
			if (this._remaining == 0)
			{
				return DefiniteLengthInputStream.EmptyBytes;
			}
			byte[] array = new byte[this._remaining];
			if ((this._remaining -= Streams.ReadFully(this._in, array)) != 0)
			{
				throw new EndOfStreamException(string.Concat(new object[] { "DEF length ", this._originalLength, " object truncated by ", this._remaining }));
			}
			this.SetParentEofDetect(true);
			return array;
		}

		// Token: 0x040007B8 RID: 1976
		private static readonly byte[] EmptyBytes = new byte[0];

		// Token: 0x040007B9 RID: 1977
		private readonly int _originalLength;

		// Token: 0x040007BA RID: 1978
		private int _remaining;
	}
}
