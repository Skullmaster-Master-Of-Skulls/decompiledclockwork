using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003BE RID: 958
	public class IesWithCipherParameters : IesParameters
	{
		// Token: 0x060019D5 RID: 6613 RVA: 0x0008EB84 File Offset: 0x0008DB84
		public IesWithCipherParameters(byte[] derivation, byte[] encoding, int macKeySize, int cipherKeySize)
			: base(derivation, encoding, macKeySize)
		{
			this.cipherKeySize = cipherKeySize;
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060019D6 RID: 6614 RVA: 0x0008EBA4 File Offset: 0x0008DBA4
		public int CipherKeySize
		{
			get
			{
				return this.cipherKeySize;
			}
		}

		// Token: 0x04000FB7 RID: 4023
		private int cipherKeySize;
	}
}
