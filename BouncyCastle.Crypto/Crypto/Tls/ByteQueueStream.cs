using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000422 RID: 1058
	public class ByteQueueStream : Stream
	{
		// Token: 0x06001C6D RID: 7277 RVA: 0x00097C74 File Offset: 0x00096C74
		public ByteQueueStream()
		{
			this.buffer = new ByteQueue();
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x00097C94 File Offset: 0x00096C94
		public virtual int Available
		{
			get
			{
				return this.buffer.Available;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001C6F RID: 7279 RVA: 0x00097CAC File Offset: 0x00096CAC
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x00097CBC File Offset: 0x00096CBC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001C71 RID: 7281 RVA: 0x00097CCC File Offset: 0x00096CCC
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x00097CDC File Offset: 0x00096CDC
		public override void Flush()
		{
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001C73 RID: 7283 RVA: 0x00097CEC File Offset: 0x00096CEC
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00097D00 File Offset: 0x00096D00
		public virtual int Peek(byte[] buf)
		{
			int num = Math.Min(this.buffer.Available, buf.Length);
			this.buffer.Read(buf, 0, num, 0);
			return num;
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001C75 RID: 7285 RVA: 0x00097D34 File Offset: 0x00096D34
		// (set) Token: 0x06001C76 RID: 7286 RVA: 0x00097D48 File Offset: 0x00096D48
		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x00097D5C File Offset: 0x00096D5C
		public virtual int Read(byte[] buf)
		{
			return this.Read(buf, 0, buf.Length);
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x00097D74 File Offset: 0x00096D74
		public override int Read(byte[] buf, int off, int len)
		{
			int num = Math.Min(this.buffer.Available, len);
			this.buffer.RemoveData(buf, off, num, 0);
			return num;
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x00097DA4 File Offset: 0x00096DA4
		public override int ReadByte()
		{
			if (this.buffer.Available == 0)
			{
				return -1;
			}
			return (int)(this.buffer.RemoveData(1, 0)[0] & byte.MaxValue);
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x00097DD8 File Offset: 0x00096DD8
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x00097DEC File Offset: 0x00096DEC
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x00097E00 File Offset: 0x00096E00
		public virtual int Skip(int n)
		{
			int num = Math.Min(this.buffer.Available, n);
			this.buffer.RemoveData(num);
			return num;
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x00097E2C File Offset: 0x00096E2C
		public virtual void Write(byte[] buf)
		{
			this.buffer.AddData(buf, 0, buf.Length);
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x00097E4C File Offset: 0x00096E4C
		public override void Write(byte[] buf, int off, int len)
		{
			this.buffer.AddData(buf, off, len);
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x00097E68 File Offset: 0x00096E68
		public override void WriteByte(byte b)
		{
			this.buffer.AddData(new byte[] { b }, 0, 1);
		}

		// Token: 0x04001120 RID: 4384
		private readonly ByteQueue buffer;
	}
}
