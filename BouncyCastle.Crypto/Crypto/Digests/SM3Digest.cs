using System;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002DA RID: 730
	public class SM3Digest : GeneralDigest
	{
		// Token: 0x060012C1 RID: 4801 RVA: 0x0005379C File Offset: 0x0005279C
		static SM3Digest()
		{
			for (int i = 0; i < 16; i++)
			{
				uint num = 2043430169U;
				SM3Digest.T[i] = (num << i) | (num >> 32 - i);
			}
			for (int j = 16; j < 64; j++)
			{
				int num2 = j % 32;
				uint num3 = 2055708042U;
				SM3Digest.T[j] = (num3 << num2) | (num3 >> 32 - num2);
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00053814 File Offset: 0x00052814
		public SM3Digest()
		{
			this.Reset();
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x00053860 File Offset: 0x00052860
		public SM3Digest(SM3Digest t)
			: base(t)
		{
			this.CopyIn(t);
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x000538B0 File Offset: 0x000528B0
		private void CopyIn(SM3Digest t)
		{
			Array.Copy(t.V, 0, this.V, 0, this.V.Length);
			Array.Copy(t.inwords, 0, this.inwords, 0, this.inwords.Length);
			this.xOff = t.xOff;
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x00053900 File Offset: 0x00052900
		public override string AlgorithmName
		{
			get
			{
				return "SM3";
			}
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x00053914 File Offset: 0x00052914
		public override int GetDigestSize()
		{
			return 32;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00053924 File Offset: 0x00052924
		public override IMemoable Copy()
		{
			return new SM3Digest(this);
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x00053938 File Offset: 0x00052938
		public override void Reset(IMemoable other)
		{
			SM3Digest sm3Digest = (SM3Digest)other;
			base.CopyIn(sm3Digest);
			this.CopyIn(sm3Digest);
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x0005395C File Offset: 0x0005295C
		public override void Reset()
		{
			base.Reset();
			this.V[0] = 1937774191U;
			this.V[1] = 1226093241U;
			this.V[2] = 388252375U;
			this.V[3] = 3666478592U;
			this.V[4] = 2842636476U;
			this.V[5] = 372324522U;
			this.V[6] = 3817729613U;
			this.V[7] = 2969243214U;
			this.xOff = 0;
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x000539E0 File Offset: 0x000529E0
		public override int DoFinal(byte[] output, int outOff)
		{
			base.Finish();
			Pack.UInt32_To_BE(this.V[0], output, outOff);
			Pack.UInt32_To_BE(this.V[1], output, outOff + 4);
			Pack.UInt32_To_BE(this.V[2], output, outOff + 8);
			Pack.UInt32_To_BE(this.V[3], output, outOff + 12);
			Pack.UInt32_To_BE(this.V[4], output, outOff + 16);
			Pack.UInt32_To_BE(this.V[5], output, outOff + 20);
			Pack.UInt32_To_BE(this.V[6], output, outOff + 24);
			Pack.UInt32_To_BE(this.V[7], output, outOff + 28);
			this.Reset();
			return 32;
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x00053A88 File Offset: 0x00052A88
		internal override void ProcessWord(byte[] input, int inOff)
		{
			uint num = Pack.BE_To_UInt32(input, inOff);
			this.inwords[this.xOff] = num;
			this.xOff++;
			if (this.xOff >= 16)
			{
				this.ProcessBlock();
			}
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00053ACC File Offset: 0x00052ACC
		internal override void ProcessLength(long bitLength)
		{
			if (this.xOff > 14)
			{
				this.inwords[this.xOff] = 0U;
				this.xOff++;
				this.ProcessBlock();
			}
			while (this.xOff < 14)
			{
				this.inwords[this.xOff] = 0U;
				this.xOff++;
			}
			this.inwords[this.xOff++] = (uint)(bitLength >> 32);
			this.inwords[this.xOff++] = (uint)bitLength;
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x00053B64 File Offset: 0x00052B64
		private uint P0(uint x)
		{
			uint num = (x << 9) | (x >> 23);
			uint num2 = (x << 17) | (x >> 15);
			return x ^ num ^ num2;
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00053B8C File Offset: 0x00052B8C
		private uint P1(uint x)
		{
			uint num = (x << 15) | (x >> 17);
			uint num2 = (x << 23) | (x >> 9);
			return x ^ num ^ num2;
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00053BB4 File Offset: 0x00052BB4
		private uint FF0(uint x, uint y, uint z)
		{
			return x ^ y ^ z;
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00053BC8 File Offset: 0x00052BC8
		private uint FF1(uint x, uint y, uint z)
		{
			return (x & y) | (x & z) | (y & z);
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x00053BE0 File Offset: 0x00052BE0
		private uint GG0(uint x, uint y, uint z)
		{
			return x ^ y ^ z;
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x00053BF4 File Offset: 0x00052BF4
		private uint GG1(uint x, uint y, uint z)
		{
			return (x & y) | (~x & z);
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x00053C0C File Offset: 0x00052C0C
		internal override void ProcessBlock()
		{
			for (int i = 0; i < 16; i++)
			{
				this.W[i] = this.inwords[i];
			}
			for (int j = 16; j < 68; j++)
			{
				uint num = this.W[j - 3];
				uint num2 = (num << 15) | (num >> 17);
				uint num3 = this.W[j - 13];
				uint num4 = (num3 << 7) | (num3 >> 25);
				this.W[j] = this.P1(this.W[j - 16] ^ this.W[j - 9] ^ num2) ^ num4 ^ this.W[j - 6];
			}
			for (int k = 0; k < 64; k++)
			{
				this.W1[k] = this.W[k] ^ this.W[k + 4];
			}
			uint num5 = this.V[0];
			uint num6 = this.V[1];
			uint num7 = this.V[2];
			uint num8 = this.V[3];
			uint num9 = this.V[4];
			uint num10 = this.V[5];
			uint num11 = this.V[6];
			uint num12 = this.V[7];
			for (int l = 0; l < 16; l++)
			{
				uint num13 = (num5 << 12) | (num5 >> 20);
				uint num14 = num13 + num9 + SM3Digest.T[l];
				uint num15 = (num14 << 7) | (num14 >> 25);
				uint num16 = num15 ^ num13;
				uint num17 = this.FF0(num5, num6, num7) + num8 + num16 + this.W1[l];
				uint num18 = this.GG0(num9, num10, num11) + num12 + num15 + this.W[l];
				num8 = num7;
				num7 = (num6 << 9) | (num6 >> 23);
				num6 = num5;
				num5 = num17;
				num12 = num11;
				num11 = (num10 << 19) | (num10 >> 13);
				num10 = num9;
				num9 = this.P0(num18);
			}
			for (int m = 16; m < 64; m++)
			{
				uint num19 = (num5 << 12) | (num5 >> 20);
				uint num20 = num19 + num9 + SM3Digest.T[m];
				uint num21 = (num20 << 7) | (num20 >> 25);
				uint num22 = num21 ^ num19;
				uint num23 = this.FF1(num5, num6, num7) + num8 + num22 + this.W1[m];
				uint num24 = this.GG1(num9, num10, num11) + num12 + num21 + this.W[m];
				num8 = num7;
				num7 = (num6 << 9) | (num6 >> 23);
				num6 = num5;
				num5 = num23;
				num12 = num11;
				num11 = (num10 << 19) | (num10 >> 13);
				num10 = num9;
				num9 = this.P0(num24);
			}
			uint[] array;
			(array = this.V)[0] = array[0] ^ num5;
			(array = this.V)[1] = array[1] ^ num6;
			(array = this.V)[2] = array[2] ^ num7;
			(array = this.V)[3] = array[3] ^ num8;
			(array = this.V)[4] = array[4] ^ num9;
			(array = this.V)[5] = array[5] ^ num10;
			(array = this.V)[6] = array[6] ^ num11;
			(array = this.V)[7] = array[7] ^ num12;
			this.xOff = 0;
		}

		// Token: 0x04000B98 RID: 2968
		private const int DIGEST_LENGTH = 32;

		// Token: 0x04000B99 RID: 2969
		private const int BLOCK_SIZE = 16;

		// Token: 0x04000B9A RID: 2970
		private uint[] V = new uint[8];

		// Token: 0x04000B9B RID: 2971
		private uint[] inwords = new uint[16];

		// Token: 0x04000B9C RID: 2972
		private int xOff;

		// Token: 0x04000B9D RID: 2973
		private uint[] W = new uint[68];

		// Token: 0x04000B9E RID: 2974
		private uint[] W1 = new uint[64];

		// Token: 0x04000B9F RID: 2975
		private static readonly uint[] T = new uint[64];
	}
}
