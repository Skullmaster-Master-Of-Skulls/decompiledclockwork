using System;
using Org.BouncyCastle.Asn1;

namespace Org.BouncyCastle.Crypto.Agreement.Kdf
{
	// Token: 0x020002A9 RID: 681
	public class DHKdfParameters : IDerivationParameters
	{
		// Token: 0x060010B8 RID: 4280 RVA: 0x00043BB8 File Offset: 0x00042BB8
		public DHKdfParameters(DerObjectIdentifier algorithm, int keySize, byte[] z)
			: this(algorithm, keySize, z, null)
		{
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00043BD0 File Offset: 0x00042BD0
		public DHKdfParameters(DerObjectIdentifier algorithm, int keySize, byte[] z, byte[] extraInfo)
		{
			this.algorithm = algorithm;
			this.keySize = keySize;
			this.z = z;
			this.extraInfo = extraInfo;
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x00043C00 File Offset: 0x00042C00
		public DerObjectIdentifier Algorithm
		{
			get
			{
				return this.algorithm;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x00043C14 File Offset: 0x00042C14
		public int KeySize
		{
			get
			{
				return this.keySize;
			}
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x00043C28 File Offset: 0x00042C28
		public byte[] GetZ()
		{
			return this.z;
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x00043C3C File Offset: 0x00042C3C
		public byte[] GetExtraInfo()
		{
			return this.extraInfo;
		}

		// Token: 0x04000A3E RID: 2622
		private readonly DerObjectIdentifier algorithm;

		// Token: 0x04000A3F RID: 2623
		private readonly int keySize;

		// Token: 0x04000A40 RID: 2624
		private readonly byte[] z;

		// Token: 0x04000A41 RID: 2625
		private readonly byte[] extraInfo;
	}
}
