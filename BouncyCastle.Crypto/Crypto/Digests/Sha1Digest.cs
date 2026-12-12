using System;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002CA RID: 714
	public class Sha1Digest : GeneralDigest
	{
		// Token: 0x0600121D RID: 4637 RVA: 0x000501CC File Offset: 0x0004F1CC
		public Sha1Digest()
		{
			this.Reset();
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x000501F4 File Offset: 0x0004F1F4
		public Sha1Digest(Sha1Digest t)
			: base(t)
		{
			this.CopyIn(t);
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0005021C File Offset: 0x0004F21C
		private void CopyIn(Sha1Digest t)
		{
			base.CopyIn(t);
			this.H1 = t.H1;
			this.H2 = t.H2;
			this.H3 = t.H3;
			this.H4 = t.H4;
			this.H5 = t.H5;
			Array.Copy(t.X, 0, this.X, 0, t.X.Length);
			this.xOff = t.xOff;
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x00050294 File Offset: 0x0004F294
		public override string AlgorithmName
		{
			get
			{
				return "SHA-1";
			}
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x000502A8 File Offset: 0x0004F2A8
		public override int GetDigestSize()
		{
			return 20;
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x000502B8 File Offset: 0x0004F2B8
		internal override void ProcessWord(byte[] input, int inOff)
		{
			this.X[this.xOff] = Pack.BE_To_UInt32(input, inOff);
			if (++this.xOff == 16)
			{
				this.ProcessBlock();
			}
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x000502F4 File Offset: 0x0004F2F4
		internal override void ProcessLength(long bitLength)
		{
			if (this.xOff > 14)
			{
				this.ProcessBlock();
			}
			this.X[14] = (uint)((ulong)bitLength >> 32);
			this.X[15] = (uint)bitLength;
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x0005032C File Offset: 0x0004F32C
		public override int DoFinal(byte[] output, int outOff)
		{
			base.Finish();
			Pack.UInt32_To_BE(this.H1, output, outOff);
			Pack.UInt32_To_BE(this.H2, output, outOff + 4);
			Pack.UInt32_To_BE(this.H3, output, outOff + 8);
			Pack.UInt32_To_BE(this.H4, output, outOff + 12);
			Pack.UInt32_To_BE(this.H5, output, outOff + 16);
			this.Reset();
			return 20;
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00050394 File Offset: 0x0004F394
		public override void Reset()
		{
			base.Reset();
			this.H1 = 1732584193U;
			this.H2 = 4023233417U;
			this.H3 = 2562383102U;
			this.H4 = 271733878U;
			this.H5 = 3285377520U;
			this.xOff = 0;
			Array.Clear(this.X, 0, this.X.Length);
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x000503FC File Offset: 0x0004F3FC
		private static uint F(uint u, uint v, uint w)
		{
			return (u & v) | (~u & w);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00050414 File Offset: 0x0004F414
		private static uint H(uint u, uint v, uint w)
		{
			return u ^ v ^ w;
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00050428 File Offset: 0x0004F428
		private static uint G(uint u, uint v, uint w)
		{
			return (u & v) | (u & w) | (v & w);
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00050440 File Offset: 0x0004F440
		internal override void ProcessBlock()
		{
			for (int i = 16; i < 80; i++)
			{
				uint num = this.X[i - 3] ^ this.X[i - 8] ^ this.X[i - 14] ^ this.X[i - 16];
				this.X[i] = (num << 1) | (num >> 31);
			}
			uint num2 = this.H1;
			uint num3 = this.H2;
			uint num4 = this.H3;
			uint num5 = this.H4;
			uint num6 = this.H5;
			int num7 = 0;
			for (int j = 0; j < 4; j++)
			{
				num6 += ((num2 << 5) | (num2 >> 27)) + Sha1Digest.F(num3, num4, num5) + this.X[num7++] + 1518500249U;
				num3 = (num3 << 30) | (num3 >> 2);
				num5 += ((num6 << 5) | (num6 >> 27)) + Sha1Digest.F(num2, num3, num4) + this.X[num7++] + 1518500249U;
				num2 = (num2 << 30) | (num2 >> 2);
				num4 += ((num5 << 5) | (num5 >> 27)) + Sha1Digest.F(num6, num2, num3) + this.X[num7++] + 1518500249U;
				num6 = (num6 << 30) | (num6 >> 2);
				num3 += ((num4 << 5) | (num4 >> 27)) + Sha1Digest.F(num5, num6, num2) + this.X[num7++] + 1518500249U;
				num5 = (num5 << 30) | (num5 >> 2);
				num2 += ((num3 << 5) | (num3 >> 27)) + Sha1Digest.F(num4, num5, num6) + this.X[num7++] + 1518500249U;
				num4 = (num4 << 30) | (num4 >> 2);
			}
			for (int k = 0; k < 4; k++)
			{
				num6 += ((num2 << 5) | (num2 >> 27)) + Sha1Digest.H(num3, num4, num5) + this.X[num7++] + 1859775393U;
				num3 = (num3 << 30) | (num3 >> 2);
				num5 += ((num6 << 5) | (num6 >> 27)) + Sha1Digest.H(num2, num3, num4) + this.X[num7++] + 1859775393U;
				num2 = (num2 << 30) | (num2 >> 2);
				num4 += ((num5 << 5) | (num5 >> 27)) + Sha1Digest.H(num6, num2, num3) + this.X[num7++] + 1859775393U;
				num6 = (num6 << 30) | (num6 >> 2);
				num3 += ((num4 << 5) | (num4 >> 27)) + Sha1Digest.H(num5, num6, num2) + this.X[num7++] + 1859775393U;
				num5 = (num5 << 30) | (num5 >> 2);
				num2 += ((num3 << 5) | (num3 >> 27)) + Sha1Digest.H(num4, num5, num6) + this.X[num7++] + 1859775393U;
				num4 = (num4 << 30) | (num4 >> 2);
			}
			for (int l = 0; l < 4; l++)
			{
				num6 += ((num2 << 5) | (num2 >> 27)) + Sha1Digest.G(num3, num4, num5) + this.X[num7++] + 2400959708U;
				num3 = (num3 << 30) | (num3 >> 2);
				num5 += ((num6 << 5) | (num6 >> 27)) + Sha1Digest.G(num2, num3, num4) + this.X[num7++] + 2400959708U;
				num2 = (num2 << 30) | (num2 >> 2);
				num4 += ((num5 << 5) | (num5 >> 27)) + Sha1Digest.G(num6, num2, num3) + this.X[num7++] + 2400959708U;
				num6 = (num6 << 30) | (num6 >> 2);
				num3 += ((num4 << 5) | (num4 >> 27)) + Sha1Digest.G(num5, num6, num2) + this.X[num7++] + 2400959708U;
				num5 = (num5 << 30) | (num5 >> 2);
				num2 += ((num3 << 5) | (num3 >> 27)) + Sha1Digest.G(num4, num5, num6) + this.X[num7++] + 2400959708U;
				num4 = (num4 << 30) | (num4 >> 2);
			}
			for (int m = 0; m < 4; m++)
			{
				num6 += ((num2 << 5) | (num2 >> 27)) + Sha1Digest.H(num3, num4, num5) + this.X[num7++] + 3395469782U;
				num3 = (num3 << 30) | (num3 >> 2);
				num5 += ((num6 << 5) | (num6 >> 27)) + Sha1Digest.H(num2, num3, num4) + this.X[num7++] + 3395469782U;
				num2 = (num2 << 30) | (num2 >> 2);
				num4 += ((num5 << 5) | (num5 >> 27)) + Sha1Digest.H(num6, num2, num3) + this.X[num7++] + 3395469782U;
				num6 = (num6 << 30) | (num6 >> 2);
				num3 += ((num4 << 5) | (num4 >> 27)) + Sha1Digest.H(num5, num6, num2) + this.X[num7++] + 3395469782U;
				num5 = (num5 << 30) | (num5 >> 2);
				num2 += ((num3 << 5) | (num3 >> 27)) + Sha1Digest.H(num4, num5, num6) + this.X[num7++] + 3395469782U;
				num4 = (num4 << 30) | (num4 >> 2);
			}
			this.H1 += num2;
			this.H2 += num3;
			this.H3 += num4;
			this.H4 += num5;
			this.H5 += num6;
			this.xOff = 0;
			Array.Clear(this.X, 0, 16);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x000509D8 File Offset: 0x0004F9D8
		public override IMemoable Copy()
		{
			return new Sha1Digest(this);
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x000509EC File Offset: 0x0004F9EC
		public override void Reset(IMemoable other)
		{
			Sha1Digest sha1Digest = (Sha1Digest)other;
			this.CopyIn(sha1Digest);
		}

		// Token: 0x04000B44 RID: 2884
		private const int DigestLength = 20;

		// Token: 0x04000B45 RID: 2885
		private const uint Y1 = 1518500249U;

		// Token: 0x04000B46 RID: 2886
		private const uint Y2 = 1859775393U;

		// Token: 0x04000B47 RID: 2887
		private const uint Y3 = 2400959708U;

		// Token: 0x04000B48 RID: 2888
		private const uint Y4 = 3395469782U;

		// Token: 0x04000B49 RID: 2889
		private uint H1;

		// Token: 0x04000B4A RID: 2890
		private uint H2;

		// Token: 0x04000B4B RID: 2891
		private uint H3;

		// Token: 0x04000B4C RID: 2892
		private uint H4;

		// Token: 0x04000B4D RID: 2893
		private uint H5;

		// Token: 0x04000B4E RID: 2894
		private uint[] X = new uint[80];

		// Token: 0x04000B4F RID: 2895
		private int xOff;
	}
}
