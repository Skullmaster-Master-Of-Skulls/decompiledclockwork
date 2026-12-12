using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x0200048C RID: 1164
	public class ZOutputStream : Stream
	{
		// Token: 0x06001EE5 RID: 7909 RVA: 0x000A2B7C File Offset: 0x000A1B7C
		public ZOutputStream(Stream output)
			: this(output, null)
		{
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x000A2B94 File Offset: 0x000A1B94
		public ZOutputStream(Stream output, ZStream z)
		{
			this.flushLevel = 0;
			this.buf = new byte[512];
			this.buf1 = new byte[1];
			base..ctor();
			if (z == null)
			{
				z = new ZStream();
				z.inflateInit();
			}
			this.output = output;
			this.z = z;
			this.compress = false;
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x000A2BF0 File Offset: 0x000A1BF0
		public ZOutputStream(Stream output, int level)
			: this(output, level, false)
		{
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x000A2C08 File Offset: 0x000A1C08
		public ZOutputStream(Stream output, int level, bool nowrap)
		{
			this.flushLevel = 0;
			this.buf = new byte[512];
			this.buf1 = new byte[1];
			base..ctor();
			this.output = output;
			this.z = new ZStream();
			this.z.deflateInit(level, nowrap);
			this.compress = true;
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x000A2C68 File Offset: 0x000A1C68
		public sealed override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001EEA RID: 7914 RVA: 0x000A2C78 File Offset: 0x000A1C78
		public sealed override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001EEB RID: 7915 RVA: 0x000A2C88 File Offset: 0x000A1C88
		public sealed override bool CanWrite
		{
			get
			{
				return !this.closed;
			}
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x000A2CA0 File Offset: 0x000A1CA0
		public override void Close()
		{
			if (this.closed)
			{
				return;
			}
			this.DoClose();
			base.Close();
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x000A2CC4 File Offset: 0x000A1CC4
		private void DoClose()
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
				this.closed = true;
				this.End();
				Platform.Dispose(this.output);
				this.output = null;
			}
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x000A2D34 File Offset: 0x000A1D34
		public virtual void End()
		{
			if (this.z == null)
			{
				return;
			}
			if (this.compress)
			{
				this.z.deflateEnd();
			}
			else
			{
				this.z.inflateEnd();
			}
			this.z.free();
			this.z = null;
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x000A2D80 File Offset: 0x000A1D80
		public virtual void Finish()
		{
			for (;;)
			{
				this.z.next_out = this.buf;
				this.z.next_out_index = 0;
				this.z.avail_out = this.buf.Length;
				int num = (this.compress ? this.z.deflate(4) : this.z.inflate(4));
				if (num != 1 && num != 0)
				{
					break;
				}
				int num2 = this.buf.Length - this.z.avail_out;
				if (num2 > 0)
				{
					this.output.Write(this.buf, 0, num2);
				}
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					goto Block_6;
				}
			}
			throw new IOException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
			Block_6:
			this.Flush();
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x000A2E6C File Offset: 0x000A1E6C
		public override void Flush()
		{
			this.output.Flush();
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001EF1 RID: 7921 RVA: 0x000A2E84 File Offset: 0x000A1E84
		// (set) Token: 0x06001EF2 RID: 7922 RVA: 0x000A2E98 File Offset: 0x000A1E98
		public virtual int FlushMode
		{
			get
			{
				return this.flushLevel;
			}
			set
			{
				this.flushLevel = value;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x000A2EAC File Offset: 0x000A1EAC
		public sealed override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x000A2EC0 File Offset: 0x000A1EC0
		// (set) Token: 0x06001EF5 RID: 7925 RVA: 0x000A2ED4 File Offset: 0x000A1ED4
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

		// Token: 0x06001EF6 RID: 7926 RVA: 0x000A2EE8 File Offset: 0x000A1EE8
		public sealed override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x000A2EFC File Offset: 0x000A1EFC
		public sealed override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x000A2F10 File Offset: 0x000A1F10
		public sealed override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001EF9 RID: 7929 RVA: 0x000A2F24 File Offset: 0x000A1F24
		public virtual long TotalIn
		{
			get
			{
				return this.z.total_in;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001EFA RID: 7930 RVA: 0x000A2F3C File Offset: 0x000A1F3C
		public virtual long TotalOut
		{
			get
			{
				return this.z.total_out;
			}
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x000A2F54 File Offset: 0x000A1F54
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
				this.z.avail_out = this.buf.Length;
				int num = (this.compress ? this.z.deflate(this.flushLevel) : this.z.inflate(this.flushLevel));
				if (num != 0)
				{
					break;
				}
				this.output.Write(this.buf, 0, this.buf.Length - this.z.avail_out);
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					return;
				}
			}
			throw new IOException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x000A3060 File Offset: 0x000A2060
		public override void WriteByte(byte b)
		{
			this.buf1[0] = b;
			this.Write(this.buf1, 0, 1);
		}

		// Token: 0x04001421 RID: 5153
		private const int BufferSize = 512;

		// Token: 0x04001422 RID: 5154
		protected ZStream z;

		// Token: 0x04001423 RID: 5155
		protected int flushLevel;

		// Token: 0x04001424 RID: 5156
		protected byte[] buf;

		// Token: 0x04001425 RID: 5157
		protected byte[] buf1;

		// Token: 0x04001426 RID: 5158
		protected bool compress;

		// Token: 0x04001427 RID: 5159
		protected Stream output;

		// Token: 0x04001428 RID: 5160
		protected bool closed;
	}
}
