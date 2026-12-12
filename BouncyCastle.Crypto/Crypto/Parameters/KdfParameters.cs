using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C0 RID: 960
	public class KdfParameters : IDerivationParameters
	{
		// Token: 0x060019D9 RID: 6617 RVA: 0x0008EBE8 File Offset: 0x0008DBE8
		public KdfParameters(byte[] shared, byte[] iv)
		{
			this.shared = shared;
			this.iv = iv;
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x0008EC0C File Offset: 0x0008DC0C
		public byte[] GetSharedSecret()
		{
			return this.shared;
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x0008EC20 File Offset: 0x0008DC20
		public byte[] GetIV()
		{
			return this.iv;
		}

		// Token: 0x04000FB9 RID: 4025
		private byte[] iv;

		// Token: 0x04000FBA RID: 4026
		private byte[] shared;
	}
}
