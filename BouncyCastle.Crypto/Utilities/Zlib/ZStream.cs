using System;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x02000649 RID: 1609
	public sealed class ZStream
	{
		// Token: 0x060032AC RID: 12972 RVA: 0x001169D4 File Offset: 0x001159D4
		public int inflateInit()
		{
			return this.inflateInit(15);
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x001169EC File Offset: 0x001159EC
		public int inflateInit(bool nowrap)
		{
			return this.inflateInit(15, nowrap);
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x00116A04 File Offset: 0x00115A04
		public int inflateInit(int w)
		{
			return this.inflateInit(w, false);
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x00116A1C File Offset: 0x00115A1C
		public int inflateInit(int w, bool nowrap)
		{
			this.istate = new Inflate();
			return this.istate.inflateInit(this, nowrap ? (-w) : w);
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x00116A48 File Offset: 0x00115A48
		public int inflate(int f)
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflate(this, f);
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x00116A70 File Offset: 0x00115A70
		public int inflateEnd()
		{
			if (this.istate == null)
			{
				return -2;
			}
			int num = this.istate.inflateEnd(this);
			this.istate = null;
			return num;
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x00116AA0 File Offset: 0x00115AA0
		public int inflateSync()
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflateSync(this);
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x00116AC4 File Offset: 0x00115AC4
		public int inflateSetDictionary(byte[] dictionary, int dictLength)
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflateSetDictionary(this, dictionary, dictLength);
		}

		// Token: 0x060032B4 RID: 12980 RVA: 0x00116AEC File Offset: 0x00115AEC
		public int deflateInit(int level)
		{
			return this.deflateInit(level, 15);
		}

		// Token: 0x060032B5 RID: 12981 RVA: 0x00116B04 File Offset: 0x00115B04
		public int deflateInit(int level, bool nowrap)
		{
			return this.deflateInit(level, 15, nowrap);
		}

		// Token: 0x060032B6 RID: 12982 RVA: 0x00116B1C File Offset: 0x00115B1C
		public int deflateInit(int level, int bits)
		{
			return this.deflateInit(level, bits, false);
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x00116B34 File Offset: 0x00115B34
		public int deflateInit(int level, int bits, bool nowrap)
		{
			this.dstate = new Deflate();
			return this.dstate.deflateInit(this, level, nowrap ? (-bits) : bits);
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x00116B64 File Offset: 0x00115B64
		public int deflate(int flush)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflate(this, flush);
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x00116B8C File Offset: 0x00115B8C
		public int deflateEnd()
		{
			if (this.dstate == null)
			{
				return -2;
			}
			int num = this.dstate.deflateEnd();
			this.dstate = null;
			return num;
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x00116BB8 File Offset: 0x00115BB8
		public int deflateParams(int level, int strategy)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflateParams(this, level, strategy);
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x00116BE0 File Offset: 0x00115BE0
		public int deflateSetDictionary(byte[] dictionary, int dictLength)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflateSetDictionary(this, dictionary, dictLength);
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x00116C08 File Offset: 0x00115C08
		internal void flush_pending()
		{
			int pending = this.dstate.pending;
			if (pending > this.avail_out)
			{
				pending = this.avail_out;
			}
			if (pending == 0)
			{
				return;
			}
			if (this.dstate.pending_buf.Length > this.dstate.pending_out && this.next_out.Length > this.next_out_index && this.dstate.pending_buf.Length >= this.dstate.pending_out + pending)
			{
				int num = this.next_out.Length;
				int num2 = this.next_out_index + pending;
			}
			Array.Copy(this.dstate.pending_buf, this.dstate.pending_out, this.next_out, this.next_out_index, pending);
			this.next_out_index += pending;
			this.dstate.pending_out += pending;
			this.total_out += (long)pending;
			this.avail_out -= pending;
			this.dstate.pending -= pending;
			if (this.dstate.pending == 0)
			{
				this.dstate.pending_out = 0;
			}
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x00116D20 File Offset: 0x00115D20
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.avail_in;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.avail_in -= num;
			if (this.dstate.noheader == 0)
			{
				this.adler = this._adler.adler32(this.adler, this.next_in, this.next_in_index, num);
			}
			Array.Copy(this.next_in, this.next_in_index, buf, start, num);
			this.next_in_index += num;
			this.total_in += (long)num;
			return num;
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x00116DB0 File Offset: 0x00115DB0
		public void free()
		{
			this.next_in = null;
			this.next_out = null;
			this.msg = null;
			this._adler = null;
		}

		// Token: 0x040019AC RID: 6572
		private const int MAX_WBITS = 15;

		// Token: 0x040019AD RID: 6573
		private const int DEF_WBITS = 15;

		// Token: 0x040019AE RID: 6574
		private const int Z_NO_FLUSH = 0;

		// Token: 0x040019AF RID: 6575
		private const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x040019B0 RID: 6576
		private const int Z_SYNC_FLUSH = 2;

		// Token: 0x040019B1 RID: 6577
		private const int Z_FULL_FLUSH = 3;

		// Token: 0x040019B2 RID: 6578
		private const int Z_FINISH = 4;

		// Token: 0x040019B3 RID: 6579
		private const int MAX_MEM_LEVEL = 9;

		// Token: 0x040019B4 RID: 6580
		private const int Z_OK = 0;

		// Token: 0x040019B5 RID: 6581
		private const int Z_STREAM_END = 1;

		// Token: 0x040019B6 RID: 6582
		private const int Z_NEED_DICT = 2;

		// Token: 0x040019B7 RID: 6583
		private const int Z_ERRNO = -1;

		// Token: 0x040019B8 RID: 6584
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x040019B9 RID: 6585
		private const int Z_DATA_ERROR = -3;

		// Token: 0x040019BA RID: 6586
		private const int Z_MEM_ERROR = -4;

		// Token: 0x040019BB RID: 6587
		private const int Z_BUF_ERROR = -5;

		// Token: 0x040019BC RID: 6588
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x040019BD RID: 6589
		public byte[] next_in;

		// Token: 0x040019BE RID: 6590
		public int next_in_index;

		// Token: 0x040019BF RID: 6591
		public int avail_in;

		// Token: 0x040019C0 RID: 6592
		public long total_in;

		// Token: 0x040019C1 RID: 6593
		public byte[] next_out;

		// Token: 0x040019C2 RID: 6594
		public int next_out_index;

		// Token: 0x040019C3 RID: 6595
		public int avail_out;

		// Token: 0x040019C4 RID: 6596
		public long total_out;

		// Token: 0x040019C5 RID: 6597
		public string msg;

		// Token: 0x040019C6 RID: 6598
		internal Deflate dstate;

		// Token: 0x040019C7 RID: 6599
		internal Inflate istate;

		// Token: 0x040019C8 RID: 6600
		internal int data_type;

		// Token: 0x040019C9 RID: 6601
		public long adler;

		// Token: 0x040019CA RID: 6602
		internal Adler32 _adler = new Adler32();
	}
}
