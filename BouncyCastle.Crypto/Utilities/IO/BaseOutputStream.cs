using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x020001D6 RID: 470
	public abstract class BaseOutputStream : Stream
	{
		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x0002F21C File Offset: 0x0002E21C
		public sealed override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x0002F22C File Offset: 0x0002E22C
		public sealed override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x0002F23C File Offset: 0x0002E23C
		public sealed override bool CanWrite
		{
			get
			{
				return !this.closed;
			}
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0002F254 File Offset: 0x0002E254
		public override void Close()
		{
			this.closed = true;
			base.Close();
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0002F270 File Offset: 0x0002E270
		public override void Flush()
		{
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0002F280 File Offset: 0x0002E280
		public sealed override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x0002F294 File Offset: 0x0002E294
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x0002F2A8 File Offset: 0x0002E2A8
		public sealed override long Position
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

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0002F2BC File Offset: 0x0002E2BC
		public sealed override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0002F2D0 File Offset: 0x0002E2D0
		public sealed override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0002F2E4 File Offset: 0x0002E2E4
		public sealed override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0002F2F8 File Offset: 0x0002E2F8
		public override void Write(byte[] buffer, int offset, int count)
		{
			int num = offset + count;
			for (int i = offset; i < num; i++)
			{
				this.WriteByte(buffer[i]);
			}
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0002F320 File Offset: 0x0002E320
		public virtual void Write(params byte[] buffer)
		{
			this.Write(buffer, 0, buffer.Length);
		}

		// Token: 0x040007A3 RID: 1955
		private bool closed;
	}
}
