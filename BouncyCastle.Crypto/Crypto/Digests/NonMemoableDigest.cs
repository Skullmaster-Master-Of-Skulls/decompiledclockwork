using System;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002C4 RID: 708
	public class NonMemoableDigest : IDigest
	{
		// Token: 0x060011B3 RID: 4531 RVA: 0x00049488 File Offset: 0x00048488
		public NonMemoableDigest(IDigest baseDigest)
		{
			if (baseDigest == null)
			{
				throw new ArgumentNullException("baseDigest");
			}
			this.mBaseDigest = baseDigest;
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x000494B0 File Offset: 0x000484B0
		public virtual string AlgorithmName
		{
			get
			{
				return this.mBaseDigest.AlgorithmName;
			}
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x000494C8 File Offset: 0x000484C8
		public virtual int GetDigestSize()
		{
			return this.mBaseDigest.GetDigestSize();
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x000494E0 File Offset: 0x000484E0
		public virtual void Update(byte input)
		{
			this.mBaseDigest.Update(input);
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x000494FC File Offset: 0x000484FC
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.mBaseDigest.BlockUpdate(input, inOff, len);
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00049518 File Offset: 0x00048518
		public virtual int DoFinal(byte[] output, int outOff)
		{
			return this.mBaseDigest.DoFinal(output, outOff);
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x00049534 File Offset: 0x00048534
		public virtual void Reset()
		{
			this.mBaseDigest.Reset();
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0004954C File Offset: 0x0004854C
		public virtual int GetByteLength()
		{
			return this.mBaseDigest.GetByteLength();
		}

		// Token: 0x04000B1B RID: 2843
		protected readonly IDigest mBaseDigest;
	}
}
