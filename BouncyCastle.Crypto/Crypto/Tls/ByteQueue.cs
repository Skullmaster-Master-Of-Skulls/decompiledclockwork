using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000421 RID: 1057
	public class ByteQueue
	{
		// Token: 0x06001C64 RID: 7268 RVA: 0x000979F8 File Offset: 0x000969F8
		public static int NextTwoPow(int i)
		{
			i |= i >> 1;
			i |= i >> 2;
			i |= i >> 4;
			i |= i >> 8;
			i |= i >> 16;
			return i + 1;
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x00097A2C File Offset: 0x00096A2C
		public ByteQueue()
			: this(1024)
		{
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00097A44 File Offset: 0x00096A44
		public ByteQueue(int capacity)
		{
			this.databuf = new byte[capacity];
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x00097A74 File Offset: 0x00096A74
		public void Read(byte[] buf, int offset, int len, int skip)
		{
			if (buf.Length - offset < len)
			{
				throw new ArgumentException(string.Concat(new object[] { "Buffer size of ", buf.Length, " is too small for a read of ", len, " bytes" }));
			}
			if (this.available - skip < len)
			{
				throw new InvalidOperationException("Not enough data to read");
			}
			Array.Copy(this.databuf, this.skipped + skip, buf, offset, len);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x00097AF8 File Offset: 0x00096AF8
		public void AddData(byte[] data, int offset, int len)
		{
			if (this.skipped + this.available + len > this.databuf.Length)
			{
				int num = ByteQueue.NextTwoPow(this.available + len);
				if (num > this.databuf.Length)
				{
					byte[] array = new byte[num];
					Array.Copy(this.databuf, this.skipped, array, 0, this.available);
					this.databuf = array;
				}
				else
				{
					Array.Copy(this.databuf, this.skipped, this.databuf, 0, this.available);
				}
				this.skipped = 0;
			}
			Array.Copy(data, offset, this.databuf, this.skipped + this.available, len);
			this.available += len;
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x00097BB0 File Offset: 0x00096BB0
		public void RemoveData(int i)
		{
			if (i > this.available)
			{
				throw new InvalidOperationException(string.Concat(new object[] { "Cannot remove ", i, " bytes, only got ", this.available }));
			}
			this.available -= i;
			this.skipped += i;
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x00097C1C File Offset: 0x00096C1C
		public void RemoveData(byte[] buf, int off, int len, int skip)
		{
			this.Read(buf, off, len, skip);
			this.RemoveData(skip + len);
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x00097C40 File Offset: 0x00096C40
		public byte[] RemoveData(int len, int skip)
		{
			byte[] array = new byte[len];
			this.RemoveData(array, 0, len, skip);
			return array;
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x00097C60 File Offset: 0x00096C60
		public int Available
		{
			get
			{
				return this.available;
			}
		}

		// Token: 0x0400111C RID: 4380
		private const int DefaultCapacity = 1024;

		// Token: 0x0400111D RID: 4381
		private byte[] databuf;

		// Token: 0x0400111E RID: 4382
		private int skipped = 0;

		// Token: 0x0400111F RID: 4383
		private int available = 0;
	}
}
