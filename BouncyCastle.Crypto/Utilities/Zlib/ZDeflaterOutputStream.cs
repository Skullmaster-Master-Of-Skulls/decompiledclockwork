using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x02000646 RID: 1606
	[Obsolete("Use 'ZOutputStream' instead")]
	public class ZDeflaterOutputStream : Stream
	{
		// Token: 0x06003276 RID: 12918 RVA: 0x00115F78 File Offset: 0x00114F78
		public ZDeflaterOutputStream(Stream outp)
			: this(outp, 6, false)
		{
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x00115F90 File Offset: 0x00114F90
		public ZDeflaterOutputStream(Stream outp, int level)
			: this(outp, level, false)
		{
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x00115FA8 File Offset: 0x00114FA8
		public ZDeflaterOutputStream(Stream outp, int level, bool nowrap)
		{
			this.outp = outp;
			this.z.deflateInit(level, nowrap);
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06003279 RID: 12921 RVA: 0x00116000 File Offset: 0x00115000
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x0600327A RID: 12922 RVA: 0x00116010 File Offset: 0x00115010
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x0600327B RID: 12923 RVA: 0x00116020 File Offset: 0x00115020
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x00116030 File Offset: 0x00115030
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x0600327D RID: 12925 RVA: 0x00116040 File Offset: 0x00115040
		// (set) Token: 0x0600327E RID: 12926 RVA: 0x00116050 File Offset: 0x00115050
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

		// Token: 0x0600327F RID: 12927 RVA: 0x00116060 File Offset: 0x00115060
		public override void Write(byte[] b, int off, int len)
		{
			if (len == 0)
			{
				return;
			}
			this.z.next_in = b;
			this.z.next_in_index = off;
			this.z.avail_in = len;
			for (;;)
			{
				this.z.next_out = this.buf;
				this.z.next_out_index = 0;
				this.z.avail_out = 4192;
				int num = this.z.deflate(this.flushLevel);
				if (num != 0)
				{
					break;
				}
				if (this.z.avail_out < 4192)
				{
					this.outp.Write(this.buf, 0, 4192 - this.z.avail_out);
				}
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					return;
				}
			}
			throw new IOException("deflating: " + this.z.msg);
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x00116148 File Offset: 0x00115148
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x00116158 File Offset: 0x00115158
		public override void SetLength(long value)
		{
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x00116168 File Offset: 0x00115168
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x00116178 File Offset: 0x00115178
		public override void Flush()
		{
			this.outp.Flush();
		}

		// Token: 0x06003284 RID: 12932 RVA: 0x00116190 File Offset: 0x00115190
		public override void WriteByte(byte b)
		{
			this.buf1[0] = b;
			this.Write(this.buf1, 0, 1);
		}

		// Token: 0x06003285 RID: 12933 RVA: 0x001161B4 File Offset: 0x001151B4
		public void Finish()
		{
			for (;;)
			{
				this.z.next_out = this.buf;
				this.z.next_out_index = 0;
				this.z.avail_out = 4192;
				int num = this.z.deflate(4);
				if (num != 1 && num != 0)
				{
					break;
				}
				if (4192 - this.z.avail_out > 0)
				{
					this.outp.Write(this.buf, 0, 4192 - this.z.avail_out);
				}
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					goto Block_4;
				}
			}
			throw new IOException("deflating: " + this.z.msg);
			Block_4:
			this.Flush();
		}

		// Token: 0x06003286 RID: 12934 RVA: 0x0011627C File Offset: 0x0011527C
		public void End()
		{
			if (this.z == null)
			{
				return;
			}
			this.z.deflateEnd();
			this.z.free();
			this.z = null;
		}

		// Token: 0x06003287 RID: 12935 RVA: 0x001162B0 File Offset: 0x001152B0
		public override void Close()
		{
			try
			{
				this.Finish();
			}
			catch (IOException)
			{
			}
			finally
			{
				this.End();
				Platform.Dispose(this.outp);
				this.outp = null;
			}
			base.Close();
		}

		// Token: 0x04001996 RID: 6550
		private const int BUFSIZE = 4192;

		// Token: 0x04001997 RID: 6551
		protected ZStream z = new ZStream();

		// Token: 0x04001998 RID: 6552
		protected int flushLevel = 0;

		// Token: 0x04001999 RID: 6553
		protected byte[] buf = new byte[4192];

		// Token: 0x0400199A RID: 6554
		private byte[] buf1 = new byte[1];

		// Token: 0x0400199B RID: 6555
		protected Stream outp;
	}
}
