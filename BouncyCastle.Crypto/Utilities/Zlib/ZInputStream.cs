using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x02000648 RID: 1608
	public class ZInputStream : Stream
	{
		// Token: 0x06003298 RID: 12952 RVA: 0x001165E8 File Offset: 0x001155E8
		public ZInputStream(Stream input)
			: this(input, false)
		{
		}

		// Token: 0x06003299 RID: 12953 RVA: 0x00116600 File Offset: 0x00115600
		public ZInputStream(Stream input, bool nowrap)
		{
			this.z = new ZStream();
			this.flushLevel = 0;
			this.buf = new byte[512];
			this.buf1 = new byte[1];
			this.nomoreinput = false;
			base..ctor();
			this.input = input;
			this.z.inflateInit(nowrap);
			this.compress = false;
			this.z.next_in = this.buf;
			this.z.next_in_index = 0;
			this.z.avail_in = 0;
		}

		// Token: 0x0600329A RID: 12954 RVA: 0x0011668C File Offset: 0x0011568C
		public ZInputStream(Stream input, int level)
		{
			this.z = new ZStream();
			this.flushLevel = 0;
			this.buf = new byte[512];
			this.buf1 = new byte[1];
			this.nomoreinput = false;
			base..ctor();
			this.input = input;
			this.z.deflateInit(level);
			this.compress = true;
			this.z.next_in = this.buf;
			this.z.next_in_index = 0;
			this.z.avail_in = 0;
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x0600329B RID: 12955 RVA: 0x00116718 File Offset: 0x00115718
		public sealed override bool CanRead
		{
			get
			{
				return !this.closed;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x0600329C RID: 12956 RVA: 0x00116730 File Offset: 0x00115730
		public sealed override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x0600329D RID: 12957 RVA: 0x00116740 File Offset: 0x00115740
		public sealed override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600329E RID: 12958 RVA: 0x00116750 File Offset: 0x00115750
		public override void Close()
		{
			if (this.closed)
			{
				return;
			}
			this.closed = true;
			Platform.Dispose(this.input);
			base.Close();
		}

		// Token: 0x0600329F RID: 12959 RVA: 0x00116780 File Offset: 0x00115780
		public sealed override void Flush()
		{
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060032A0 RID: 12960 RVA: 0x00116790 File Offset: 0x00115790
		// (set) Token: 0x060032A1 RID: 12961 RVA: 0x001167A4 File Offset: 0x001157A4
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

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060032A2 RID: 12962 RVA: 0x001167B8 File Offset: 0x001157B8
		public sealed override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060032A3 RID: 12963 RVA: 0x001167CC File Offset: 0x001157CC
		// (set) Token: 0x060032A4 RID: 12964 RVA: 0x001167E0 File Offset: 0x001157E0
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

		// Token: 0x060032A5 RID: 12965 RVA: 0x001167F4 File Offset: 0x001157F4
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
					this.z.avail_in = this.input.Read(this.buf, 0, this.buf.Length);
					if (this.z.avail_in <= 0)
					{
						this.z.avail_in = 0;
						this.nomoreinput = true;
					}
				}
				int num = (this.compress ? this.z.deflate(this.flushLevel) : this.z.inflate(this.flushLevel));
				if (this.nomoreinput && num == -5)
				{
					break;
				}
				if (num != 0 && num != 1)
				{
					goto Block_9;
				}
				if ((this.nomoreinput || num == 1) && this.z.avail_out == len)
				{
					return 0;
				}
				if (this.z.avail_out != len || num != 0)
				{
					goto IL_0132;
				}
			}
			return 0;
			Block_9:
			throw new IOException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
			IL_0132:
			return len - this.z.avail_out;
		}

		// Token: 0x060032A6 RID: 12966 RVA: 0x00116940 File Offset: 0x00115940
		public override int ReadByte()
		{
			if (this.Read(this.buf1, 0, 1) <= 0)
			{
				return -1;
			}
			return (int)this.buf1[0];
		}

		// Token: 0x060032A7 RID: 12967 RVA: 0x00116968 File Offset: 0x00115968
		public sealed override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060032A8 RID: 12968 RVA: 0x0011697C File Offset: 0x0011597C
		public sealed override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060032A9 RID: 12969 RVA: 0x00116990 File Offset: 0x00115990
		public virtual long TotalIn
		{
			get
			{
				return this.z.total_in;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060032AA RID: 12970 RVA: 0x001169A8 File Offset: 0x001159A8
		public virtual long TotalOut
		{
			get
			{
				return this.z.total_out;
			}
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x001169C0 File Offset: 0x001159C0
		public sealed override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x040019A3 RID: 6563
		private const int BufferSize = 512;

		// Token: 0x040019A4 RID: 6564
		protected ZStream z;

		// Token: 0x040019A5 RID: 6565
		protected int flushLevel;

		// Token: 0x040019A6 RID: 6566
		protected byte[] buf;

		// Token: 0x040019A7 RID: 6567
		protected byte[] buf1;

		// Token: 0x040019A8 RID: 6568
		protected bool compress;

		// Token: 0x040019A9 RID: 6569
		protected Stream input;

		// Token: 0x040019AA RID: 6570
		protected bool closed;

		// Token: 0x040019AB RID: 6571
		private bool nomoreinput;
	}
}
