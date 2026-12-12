using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000282 RID: 642
	internal class CounterSignatureDigestCalculator : IDigestCalculator
	{
		// Token: 0x06000FB2 RID: 4018 RVA: 0x0003F3A8 File Offset: 0x0003E3A8
		internal CounterSignatureDigestCalculator(string alg, byte[] data)
		{
			this.alg = alg;
			this.data = data;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0003F3CC File Offset: 0x0003E3CC
		public byte[] GetDigest()
		{
			IDigest digestInstance = CmsSignedHelper.Instance.GetDigestInstance(this.alg);
			return DigestUtilities.DoFinal(digestInstance, this.data);
		}

		// Token: 0x040009C2 RID: 2498
		private readonly string alg;

		// Token: 0x040009C3 RID: 2499
		private readonly byte[] data;
	}
}
