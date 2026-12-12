using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x02000367 RID: 871
	public class SipHash : IMac
	{
		// Token: 0x06001762 RID: 5986 RVA: 0x00085394 File Offset: 0x00084394
		public SipHash()
			: this(2, 4)
		{
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x000853AC File Offset: 0x000843AC
		public SipHash(int c, int d)
		{
			this.c = c;
			this.d = d;
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x000853E4 File Offset: 0x000843E4
		public virtual string AlgorithmName
		{
			get
			{
				return string.Concat(new object[] { "SipHash-", this.c, "-", this.d });
			}
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x0008542C File Offset: 0x0008442C
		public virtual int GetMacSize()
		{
			return 8;
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x0008543C File Offset: 0x0008443C
		public virtual void Init(ICipherParameters parameters)
		{
			KeyParameter keyParameter = parameters as KeyParameter;
			if (keyParameter == null)
			{
				throw new ArgumentException("must be an instance of KeyParameter", "parameters");
			}
			byte[] key = keyParameter.GetKey();
			if (key.Length != 16)
			{
				throw new ArgumentException("must be a 128-bit key", "parameters");
			}
			this.k0 = (long)Pack.LE_To_UInt64(key, 0);
			this.k1 = (long)Pack.LE_To_UInt64(key, 8);
			this.Reset();
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x000854A4 File Offset: 0x000844A4
		public virtual void Update(byte input)
		{
			this.m = (long)(((ulong)this.m >> 8) | ((ulong)input << 56));
			if (++this.wordPos == 8)
			{
				this.ProcessMessageWord();
				this.wordPos = 0;
			}
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x000854E8 File Offset: 0x000844E8
		public virtual void BlockUpdate(byte[] input, int offset, int length)
		{
			int i = 0;
			int num = length & -8;
			if (this.wordPos == 0)
			{
				while (i < num)
				{
					this.m = (long)Pack.LE_To_UInt64(input, offset + i);
					this.ProcessMessageWord();
					i += 8;
				}
				while (i < length)
				{
					this.m = (long)(((ulong)this.m >> 8) | ((ulong)input[offset + i] << 56));
					i++;
				}
				this.wordPos = length - num;
				return;
			}
			int num2 = this.wordPos << 3;
			while (i < num)
			{
				ulong num3 = Pack.LE_To_UInt64(input, offset + i);
				this.m = (long)((num3 << num2) | ((ulong)this.m >> -num2));
				this.ProcessMessageWord();
				this.m = (long)num3;
				i += 8;
			}
			while (i < length)
			{
				this.m = (long)(((ulong)this.m >> 8) | ((ulong)input[offset + i] << 56));
				if (++this.wordPos == 8)
				{
					this.ProcessMessageWord();
					this.wordPos = 0;
				}
				i++;
			}
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x000855D8 File Offset: 0x000845D8
		public virtual long DoFinal()
		{
			this.m = (long)((ulong)this.m >> (7 - this.wordPos << 3));
			this.m = (long)((ulong)this.m >> 8);
			this.m |= (long)((this.wordCount << 3) + this.wordPos) << 56;
			this.ProcessMessageWord();
			this.v2 ^= 255L;
			this.ApplySipRounds(this.d);
			long num = this.v0 ^ this.v1 ^ this.v2 ^ this.v3;
			this.Reset();
			return num;
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x00085678 File Offset: 0x00084678
		public virtual int DoFinal(byte[] output, int outOff)
		{
			long num = this.DoFinal();
			Pack.UInt64_To_LE((ulong)num, output, outOff);
			return 8;
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x00085698 File Offset: 0x00084698
		public virtual void Reset()
		{
			this.v0 = this.k0 ^ 8317987319222330741L;
			this.v1 = this.k1 ^ 7237128888997146477L;
			this.v2 = this.k0 ^ 7816392313619706465L;
			this.v3 = this.k1 ^ 8387220255154660723L;
			this.m = 0L;
			this.wordPos = 0;
			this.wordCount = 0;
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x00085714 File Offset: 0x00084714
		protected virtual void ProcessMessageWord()
		{
			this.wordCount++;
			this.v3 ^= this.m;
			this.ApplySipRounds(this.c);
			this.v0 ^= this.m;
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x00085764 File Offset: 0x00084764
		protected virtual void ApplySipRounds(int n)
		{
			long num = this.v0;
			long num2 = this.v1;
			long num3 = this.v2;
			long num4 = this.v3;
			for (int i = 0; i < n; i++)
			{
				num += num2;
				num3 += num4;
				num2 = SipHash.RotateLeft(num2, 13);
				num4 = SipHash.RotateLeft(num4, 16);
				num2 ^= num;
				num4 ^= num3;
				num = SipHash.RotateLeft(num, 32);
				num3 += num2;
				num += num4;
				num2 = SipHash.RotateLeft(num2, 17);
				num4 = SipHash.RotateLeft(num4, 21);
				num2 ^= num3;
				num4 ^= num;
				num3 = SipHash.RotateLeft(num3, 32);
			}
			this.v0 = num;
			this.v1 = num2;
			this.v2 = num3;
			this.v3 = num4;
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x00085810 File Offset: 0x00084810
		protected static long RotateLeft(long x, int n)
		{
			return (x << n) | (long)((ulong)x >> -n);
		}

		// Token: 0x04000EB8 RID: 3768
		protected readonly int c;

		// Token: 0x04000EB9 RID: 3769
		protected readonly int d;

		// Token: 0x04000EBA RID: 3770
		protected long k0;

		// Token: 0x04000EBB RID: 3771
		protected long k1;

		// Token: 0x04000EBC RID: 3772
		protected long v0;

		// Token: 0x04000EBD RID: 3773
		protected long v1;

		// Token: 0x04000EBE RID: 3774
		protected long v2;

		// Token: 0x04000EBF RID: 3775
		protected long v3;

		// Token: 0x04000EC0 RID: 3776
		protected long m = 0L;

		// Token: 0x04000EC1 RID: 3777
		protected int wordPos = 0;

		// Token: 0x04000EC2 RID: 3778
		protected int wordCount = 0;
	}
}
