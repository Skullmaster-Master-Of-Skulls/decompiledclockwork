using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003BD RID: 957
	public class IesParameters : ICipherParameters
	{
		// Token: 0x060019D1 RID: 6609 RVA: 0x0008EB20 File Offset: 0x0008DB20
		public IesParameters(byte[] derivation, byte[] encoding, int macKeySize)
		{
			this.derivation = derivation;
			this.encoding = encoding;
			this.macKeySize = macKeySize;
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x0008EB48 File Offset: 0x0008DB48
		public byte[] GetDerivationV()
		{
			return this.derivation;
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x0008EB5C File Offset: 0x0008DB5C
		public byte[] GetEncodingV()
		{
			return this.encoding;
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060019D4 RID: 6612 RVA: 0x0008EB70 File Offset: 0x0008DB70
		public int MacKeySize
		{
			get
			{
				return this.macKeySize;
			}
		}

		// Token: 0x04000FB4 RID: 4020
		private byte[] derivation;

		// Token: 0x04000FB5 RID: 4021
		private byte[] encoding;

		// Token: 0x04000FB6 RID: 4022
		private int macKeySize;
	}
}
