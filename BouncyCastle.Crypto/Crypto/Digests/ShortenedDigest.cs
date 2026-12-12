using System;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002D3 RID: 723
	public class ShortenedDigest : IDigest
	{
		// Token: 0x0600127F RID: 4735 RVA: 0x00052558 File Offset: 0x00051558
		public ShortenedDigest(IDigest baseDigest, int length)
		{
			if (baseDigest == null)
			{
				throw new ArgumentNullException("baseDigest");
			}
			if (length > baseDigest.GetDigestSize())
			{
				throw new ArgumentException("baseDigest output not large enough to support length");
			}
			this.baseDigest = baseDigest;
			this.length = length;
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x0005259C File Offset: 0x0005159C
		public string AlgorithmName
		{
			get
			{
				return string.Concat(new object[]
				{
					this.baseDigest.AlgorithmName,
					"(",
					this.length * 8,
					")"
				});
			}
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x000525E4 File Offset: 0x000515E4
		public int GetDigestSize()
		{
			return this.length;
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x000525F8 File Offset: 0x000515F8
		public void Update(byte input)
		{
			this.baseDigest.Update(input);
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00052614 File Offset: 0x00051614
		public void BlockUpdate(byte[] input, int inOff, int length)
		{
			this.baseDigest.BlockUpdate(input, inOff, length);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00052630 File Offset: 0x00051630
		public int DoFinal(byte[] output, int outOff)
		{
			byte[] array = new byte[this.baseDigest.GetDigestSize()];
			this.baseDigest.DoFinal(array, 0);
			Array.Copy(array, 0, output, outOff, this.length);
			return this.length;
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00052674 File Offset: 0x00051674
		public void Reset()
		{
			this.baseDigest.Reset();
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x0005268C File Offset: 0x0005168C
		public int GetByteLength()
		{
			return this.baseDigest.GetByteLength();
		}

		// Token: 0x04000B74 RID: 2932
		private IDigest baseDigest;

		// Token: 0x04000B75 RID: 2933
		private int length;
	}
}
