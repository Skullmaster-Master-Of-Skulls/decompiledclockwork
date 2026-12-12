using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020002D4 RID: 724
	public class SkeinDigest : IDigest, IMemoable
	{
		// Token: 0x06001287 RID: 4743 RVA: 0x000526A4 File Offset: 0x000516A4
		public SkeinDigest(int stateSizeBits, int digestSizeBits)
		{
			this.engine = new SkeinEngine(stateSizeBits, digestSizeBits);
			this.Init(null);
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x000526CC File Offset: 0x000516CC
		public SkeinDigest(SkeinDigest digest)
		{
			this.engine = new SkeinEngine(digest.engine);
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x000526F0 File Offset: 0x000516F0
		public void Reset(IMemoable other)
		{
			SkeinDigest skeinDigest = (SkeinDigest)other;
			this.engine.Reset(skeinDigest.engine);
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00052718 File Offset: 0x00051718
		public IMemoable Copy()
		{
			return new SkeinDigest(this);
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x0005272C File Offset: 0x0005172C
		public string AlgorithmName
		{
			get
			{
				return string.Concat(new object[]
				{
					"Skein-",
					this.engine.BlockSize * 8,
					"-",
					this.engine.OutputSize * 8
				});
			}
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00052780 File Offset: 0x00051780
		public int GetDigestSize()
		{
			return this.engine.OutputSize;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00052798 File Offset: 0x00051798
		public int GetByteLength()
		{
			return this.engine.BlockSize;
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x000527B0 File Offset: 0x000517B0
		public void Init(SkeinParameters parameters)
		{
			this.engine.Init(parameters);
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x000527CC File Offset: 0x000517CC
		public void Reset()
		{
			this.engine.Reset();
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x000527E4 File Offset: 0x000517E4
		public void Update(byte inByte)
		{
			this.engine.Update(inByte);
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x00052800 File Offset: 0x00051800
		public void BlockUpdate(byte[] inBytes, int inOff, int len)
		{
			this.engine.Update(inBytes, inOff, len);
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x0005281C File Offset: 0x0005181C
		public int DoFinal(byte[] outBytes, int outOff)
		{
			return this.engine.DoFinal(outBytes, outOff);
		}

		// Token: 0x04000B76 RID: 2934
		public const int SKEIN_256 = 256;

		// Token: 0x04000B77 RID: 2935
		public const int SKEIN_512 = 512;

		// Token: 0x04000B78 RID: 2936
		public const int SKEIN_1024 = 1024;

		// Token: 0x04000B79 RID: 2937
		private readonly SkeinEngine engine;
	}
}
