using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003BF RID: 959
	public class Iso18033KdfParameters : IDerivationParameters
	{
		// Token: 0x060019D7 RID: 6615 RVA: 0x0008EBB8 File Offset: 0x0008DBB8
		public Iso18033KdfParameters(byte[] seed)
		{
			this.seed = seed;
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x0008EBD4 File Offset: 0x0008DBD4
		public byte[] GetSeed()
		{
			return this.seed;
		}

		// Token: 0x04000FB8 RID: 4024
		private byte[] seed;
	}
}
