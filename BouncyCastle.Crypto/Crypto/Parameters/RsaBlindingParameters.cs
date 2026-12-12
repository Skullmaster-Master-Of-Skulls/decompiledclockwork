using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003CD RID: 973
	public class RsaBlindingParameters : ICipherParameters
	{
		// Token: 0x06001A0C RID: 6668 RVA: 0x0008F1D4 File Offset: 0x0008E1D4
		public RsaBlindingParameters(RsaKeyParameters publicKey, BigInteger blindingFactor)
		{
			if (publicKey.IsPrivate)
			{
				throw new ArgumentException("RSA parameters should be for a public key");
			}
			this.publicKey = publicKey;
			this.blindingFactor = blindingFactor;
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001A0D RID: 6669 RVA: 0x0008F208 File Offset: 0x0008E208
		public RsaKeyParameters PublicKey
		{
			get
			{
				return this.publicKey;
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001A0E RID: 6670 RVA: 0x0008F21C File Offset: 0x0008E21C
		public BigInteger BlindingFactor
		{
			get
			{
				return this.blindingFactor;
			}
		}

		// Token: 0x04000FD2 RID: 4050
		private readonly RsaKeyParameters publicKey;

		// Token: 0x04000FD3 RID: 4051
		private readonly BigInteger blindingFactor;
	}
}
