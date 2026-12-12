using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x02000647 RID: 1607
	[Obsolete("Use 'ZInputStream' instead")]
	public class ZInflaterInputStream : Stream
	{
		// Token: 0x06003288 RID: 12936 RVA: 0x00116320 File Offset: 0x00115320
		public ZInflaterInputStream(Stream inp)
			: this(inp, false)
		{
		}

		// Token: 0x06003289 RID: 12937 RVA: 0x00116338 File Offset: 0x00115338
		public ZInflaterInputStream(Stream inp, bool nowrap)
		{
			this.inp = inp;
			this.z.inflateInit(nowrap);
			this.z.next_in = this.buf;
			this.z.next_in_index = 0;
			this.z.avail_in = 0;
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x0600328A RID: 12938 RVA: 0x001163C4 File Offset: 0x001153C4
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x0600328B RID: 12939 RVA: 0x001163D4 File Offset: 0x001153D4
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x0600328C RID: 12940 RVA: 0x001163E4 File Offset: 0x001153E4
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x0600328D RID: 12941 RVA: 0x001163F4 File Offset: 0x001153F4
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x0600328E RID: 12942 RVA: 0x00116404 File Offset: 0x00115404
		// (set) Token: 0x0600328F RID: 12943 RVA: 0x00116414 File Offset: 0x00115414
		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		// Token: 0x06003290 RID: 12944 RVA: 0x00116424 File Offset: 0x00115424
		public override void Write(byte[] b, int off, int len)
		{
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x00116434 File Offset: 0x00115434
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x00116444 File Offset: 0x00115444
		public override void SetLength(long value)
		{
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x00116454 File Offset: 0x00115454
		public override int Read(byte[] b, int off, int len)
		{
			if (len == 0)
			{
				return 0;
			}
			this.z.next_out = b;
			this.z.next_out_index = off;
			this.z.avail_out = len;
			for (;;)
			{
				if (this.z.avail_in == 0 && !this.nomoreinput)
				{
					this.z.next_in_index = 0;
					this.z.avail_in = this.inp.Read(this.buf, 0, 4192);
					if (this.z.avail_in <= 0)
					{
						this.z.avail_in = 0;
						this.nomoreinput = true;
					}
				}
				int num = this.z.inflate(this.flushLevel);
				if (this.nomoreinput && num == -5)
				{
					break;
				}
				if (num != 0 && num != 1)
				{
					goto Block_8;
				}
				if ((this.nomoreinput || num == 1) && this.z.avail_out == len)
				{
					return 0;
				}
				if (this.z.avail_out != len || num != 0)
				{
					goto IL_0100;
				}
			}
			return 0;
			Block_8:
			throw new IOException("inflating: " + this.z.msg);
			IL_0100:
			return len - this.z.avail_out;
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x00116570 File Offset: 0x00115570
		public override void Flush()
		{
			this.inp.Flush();
		}

		// Token: 0x06003295 RID: 12949 RVA: 0x00116588 File Offset: 0x00115588
		public override void WriteByte(byte b)
		{
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x00116598 File Offset: 0x00115598
		public override void Close()
		{
			Platform.Dispose(this.inp);
			base.Close();
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x001165B8 File Offset: 0x001155B8
		public override int ReadByte()
		{
			if (this.Read(this.buf1, 0, 1) <= 0)
			{
				return -1;
			}
			return (int)(this.buf1[0] & byte.MaxValue);
		}

		// Token: 0x0400199C RID: 6556
		private const int BUFSIZE = 4192;

		// Token: 0x0400199D RID: 6557
		protected ZStream z = new ZStream();

		// Token: 0x0400199E RID: 6558
		protected int flushLevel = 0;

		// Token: 0x0400199F RID: 6559
		protected byte[] buf = new byte[4192];

		// Token: 0x040019A0 RID: 6560
		private byte[] buf1 = new byte[1];

		// Token: 0x040019A1 RID: 6561
		protected Stream inp = null;

		// Token: 0x040019A2 RID: 6562
		private bool nomoreinput = false;
	}
}
