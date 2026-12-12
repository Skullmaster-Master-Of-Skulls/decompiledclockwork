using System;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x02000641 RID: 1601
	internal sealed class Inflate
	{
		// Token: 0x0600325B RID: 12891 RVA: 0x00112188 File Offset: 0x00111188
		internal int inflateReset(ZStream z)
		{
			if (z == null || z.istate == null)
			{
				return -2;
			}
			z.total_in = (z.total_out = 0L);
			z.msg = null;
			z.istate.mode = ((z.istate.nowrap != 0) ? 7 : 0);
			z.istate.blocks.reset(z, null);
			return 0;
		}

		// Token: 0x0600325C RID: 12892 RVA: 0x001121EC File Offset: 0x001111EC
		internal int inflateEnd(ZStream z)
		{
			if (this.blocks != null)
			{
				this.blocks.free(z);
			}
			this.blocks = null;
			return 0;
		}

		// Token: 0x0600325D RID: 12893 RVA: 0x00112218 File Offset: 0x00111218
		internal int inflateInit(ZStream z, int w)
		{
			z.msg = null;
			this.blocks = null;
			this.nowrap = 0;
			if (w < 0)
			{
				w = -w;
				this.nowrap = 1;
			}
			if (w < 8 || w > 15)
			{
				this.inflateEnd(z);
				return -2;
			}
			this.wbits = w;
			z.istate.blocks = new InfBlocks(z, (z.istate.nowrap != 0) ? null : this, 1 << w);
			this.inflateReset(z);
			return 0;
		}

		// Token: 0x0600325E RID: 12894 RVA: 0x00112298 File Offset: 0x00111298
		internal int inflate(ZStream z, int f)
		{
			if (z == null || z.istate == null || z.next_in == null)
			{
				return -2;
			}
			f = ((f == 4) ? (-5) : 0);
			int num = -5;
			for (;;)
			{
				switch (z.istate.mode)
				{
				case 0:
					if (z.avail_in == 0)
					{
						return num;
					}
					num = f;
					z.avail_in--;
					z.total_in += 1L;
					if (((z.istate.method = (int)z.next_in[z.next_in_index++]) & 15) != 8)
					{
						z.istate.mode = 13;
						z.msg = "unknown compression method";
						z.istate.marker = 5;
						continue;
					}
					if ((z.istate.method >> 4) + 8 > z.istate.wbits)
					{
						z.istate.mode = 13;
						z.msg = "invalid window size";
						z.istate.marker = 5;
						continue;
					}
					z.istate.mode = 1;
					goto IL_0142;
				case 1:
					goto IL_0142;
				case 2:
					goto IL_01EA;
				case 3:
					goto IL_0253;
				case 4:
					goto IL_02C3;
				case 5:
					goto IL_0332;
				case 6:
					goto IL_03AC;
				case 7:
					num = z.istate.blocks.proc(z, num);
					if (num == -3)
					{
						z.istate.mode = 13;
						z.istate.marker = 0;
						continue;
					}
					if (num == 0)
					{
						num = f;
					}
					if (num != 1)
					{
						return num;
					}
					num = f;
					z.istate.blocks.reset(z, z.istate.was);
					if (z.istate.nowrap != 0)
					{
						z.istate.mode = 12;
						continue;
					}
					z.istate.mode = 8;
					goto IL_045D;
				case 8:
					goto IL_045D;
				case 9:
					goto IL_04C7;
				case 10:
					goto IL_0538;
				case 11:
					goto IL_05A8;
				case 12:
					return 1;
				case 13:
					return -3;
				}
				break;
				IL_0142:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				int num2 = (int)(z.next_in[z.next_in_index++] & byte.MaxValue);
				if (((z.istate.method << 8) + num2) % 31 != 0)
				{
					z.istate.mode = 13;
					z.msg = "incorrect header check";
					z.istate.marker = 5;
					continue;
				}
				if ((num2 & 32) == 0)
				{
					z.istate.mode = 7;
					continue;
				}
				goto IL_01DE;
				IL_05A8:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need += (long)((ulong)z.next_in[z.next_in_index++] & 255UL);
				if ((int)z.istate.was[0] != (int)z.istate.need)
				{
					z.istate.mode = 13;
					z.msg = "incorrect data check";
					z.istate.marker = 5;
					continue;
				}
				goto IL_0648;
				IL_0538:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need += (long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 8) & 65280L;
				z.istate.mode = 11;
				goto IL_05A8;
				IL_04C7:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need += (long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 16) & 16711680L;
				z.istate.mode = 10;
				goto IL_0538;
				IL_045D:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need = (long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 24) & (long)((ulong)(-16777216));
				z.istate.mode = 9;
				goto IL_04C7;
			}
			return -2;
			IL_01DE:
			z.istate.mode = 2;
			IL_01EA:
			if (z.avail_in == 0)
			{
				return num;
			}
			num = f;
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need = (long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 24) & (long)((ulong)(-16777216));
			z.istate.mode = 3;
			IL_0253:
			if (z.avail_in == 0)
			{
				return num;
			}
			num = f;
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need += (long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 16) & 16711680L;
			z.istate.mode = 4;
			IL_02C3:
			if (z.avail_in == 0)
			{
				return num;
			}
			num = f;
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need += (long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 8) & 65280L;
			z.istate.mode = 5;
			IL_0332:
			if (z.avail_in == 0)
			{
				return num;
			}
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need += (long)((ulong)z.next_in[z.next_in_index++] & 255UL);
			z.adler = z.istate.need;
			z.istate.mode = 6;
			return 2;
			IL_03AC:
			z.istate.mode = 13;
			z.msg = "need dictionary";
			z.istate.marker = 0;
			return -2;
			IL_0648:
			z.istate.mode = 12;
			return 1;
		}

		// Token: 0x0600325F RID: 12895 RVA: 0x00112904 File Offset: 0x00111904
		internal int inflateSetDictionary(ZStream z, byte[] dictionary, int dictLength)
		{
			int num = 0;
			int num2 = dictLength;
			if (z == null || z.istate == null || z.istate.mode != 6)
			{
				return -2;
			}
			if (z._adler.adler32(1L, dictionary, 0, dictLength) != z.adler)
			{
				return -3;
			}
			z.adler = z._adler.adler32(0L, null, 0, 0);
			if (num2 >= 1 << z.istate.wbits)
			{
				num2 = (1 << z.istate.wbits) - 1;
				num = dictLength - num2;
			}
			z.istate.blocks.set_dictionary(dictionary, num, num2);
			z.istate.mode = 7;
			return 0;
		}

		// Token: 0x06003260 RID: 12896 RVA: 0x001129AC File Offset: 0x001119AC
		internal int inflateSync(ZStream z)
		{
			if (z == null || z.istate == null)
			{
				return -2;
			}
			if (z.istate.mode != 13)
			{
				z.istate.mode = 13;
				z.istate.marker = 0;
			}
			int num;
			if ((num = z.avail_in) == 0)
			{
				return -5;
			}
			int num2 = z.next_in_index;
			int num3 = z.istate.marker;
			while (num != 0 && num3 < 4)
			{
				if (z.next_in[num2] == Inflate.mark[num3])
				{
					num3++;
				}
				else if (z.next_in[num2] != 0)
				{
					num3 = 0;
				}
				else
				{
					num3 = 4 - num3;
				}
				num2++;
				num--;
			}
			z.total_in += (long)(num2 - z.next_in_index);
			z.next_in_index = num2;
			z.avail_in = num;
			z.istate.marker = num3;
			if (num3 != 4)
			{
				return -3;
			}
			long total_in = z.total_in;
			long total_out = z.total_out;
			this.inflateReset(z);
			z.total_in = total_in;
			z.total_out = total_out;
			z.istate.mode = 7;
			return 0;
		}

		// Token: 0x06003261 RID: 12897 RVA: 0x00112AB4 File Offset: 0x00111AB4
		internal int inflateSyncPoint(ZStream z)
		{
			if (z == null || z.istate == null || z.istate.blocks == null)
			{
				return -2;
			}
			return z.istate.blocks.sync_point();
		}

		// Token: 0x04001915 RID: 6421
		private const int MAX_WBITS = 15;

		// Token: 0x04001916 RID: 6422
		private const int PRESET_DICT = 32;

		// Token: 0x04001917 RID: 6423
		internal const int Z_NO_FLUSH = 0;

		// Token: 0x04001918 RID: 6424
		internal const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x04001919 RID: 6425
		internal const int Z_SYNC_FLUSH = 2;

		// Token: 0x0400191A RID: 6426
		internal const int Z_FULL_FLUSH = 3;

		// Token: 0x0400191B RID: 6427
		internal const int Z_FINISH = 4;

		// Token: 0x0400191C RID: 6428
		private const int Z_DEFLATED = 8;

		// Token: 0x0400191D RID: 6429
		private const int Z_OK = 0;

		// Token: 0x0400191E RID: 6430
		private const int Z_STREAM_END = 1;

		// Token: 0x0400191F RID: 6431
		private const int Z_NEED_DICT = 2;

		// Token: 0x04001920 RID: 6432
		private const int Z_ERRNO = -1;

		// Token: 0x04001921 RID: 6433
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x04001922 RID: 6434
		private const int Z_DATA_ERROR = -3;

		// Token: 0x04001923 RID: 6435
		private const int Z_MEM_ERROR = -4;

		// Token: 0x04001924 RID: 6436
		private const int Z_BUF_ERROR = -5;

		// Token: 0x04001925 RID: 6437
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x04001926 RID: 6438
		private const int METHOD = 0;

		// Token: 0x04001927 RID: 6439
		private const int FLAG = 1;

		// Token: 0x04001928 RID: 6440
		private const int DICT4 = 2;

		// Token: 0x04001929 RID: 6441
		private const int DICT3 = 3;

		// Token: 0x0400192A RID: 6442
		private const int DICT2 = 4;

		// Token: 0x0400192B RID: 6443
		private const int DICT1 = 5;

		// Token: 0x0400192C RID: 6444
		private const int DICT0 = 6;

		// Token: 0x0400192D RID: 6445
		private const int BLOCKS = 7;

		// Token: 0x0400192E RID: 6446
		private const int CHECK4 = 8;

		// Token: 0x0400192F RID: 6447
		private const int CHECK3 = 9;

		// Token: 0x04001930 RID: 6448
		private const int CHECK2 = 10;

		// Token: 0x04001931 RID: 6449
		private const int CHECK1 = 11;

		// Token: 0x04001932 RID: 6450
		private const int DONE = 12;

		// Token: 0x04001933 RID: 6451
		private const int BAD = 13;

		// Token: 0x04001934 RID: 6452
		internal int mode;

		// Token: 0x04001935 RID: 6453
		internal int method;

		// Token: 0x04001936 RID: 6454
		internal long[] was = new long[1];

		// Token: 0x04001937 RID: 6455
		internal long need;

		// Token: 0x04001938 RID: 6456
		internal int marker;

		// Token: 0x04001939 RID: 6457
		internal int nowrap;

		// Token: 0x0400193A RID: 6458
		internal int wbits;

		// Token: 0x0400193B RID: 6459
		internal InfBlocks blocks;

		// Token: 0x0400193C RID: 6460
		private static readonly byte[] mark = new byte[] { 0, 0, byte.MaxValue, byte.MaxValue };
	}
}
