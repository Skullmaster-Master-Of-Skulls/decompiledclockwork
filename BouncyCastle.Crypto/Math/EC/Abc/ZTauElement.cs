using System;

namespace Org.BouncyCastle.Math.EC.Abc
{
	// Token: 0x020004C0 RID: 1216
	internal class ZTauElement
	{
		// Token: 0x06002152 RID: 8530 RVA: 0x000AD714 File Offset: 0x000AC714
		public ZTauElement(BigInteger u, BigInteger v)
		{
			this.u = u;
			this.v = v;
		}

		// Token: 0x040014A6 RID: 5286
		public readonly BigInteger u;

		// Token: 0x040014A7 RID: 5287
		public readonly BigInteger v;
	}
}
