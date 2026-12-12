using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C3 RID: 963
	public class MqvPublicParameters : ICipherParameters
	{
		// Token: 0x060019E4 RID: 6628 RVA: 0x0008ED18 File Offset: 0x0008DD18
		public MqvPublicParameters(ECPublicKeyParameters staticPublicKey, ECPublicKeyParameters ephemeralPublicKey)
		{
			this.staticPublicKey = staticPublicKey;
			this.ephemeralPublicKey = ephemeralPublicKey;
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x0008ED3C File Offset: 0x0008DD3C
		public ECPublicKeyParameters StaticPublicKey
		{
			get
			{
				return this.staticPublicKey;
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060019E6 RID: 6630 RVA: 0x0008ED50 File Offset: 0x0008DD50
		public ECPublicKeyParameters EphemeralPublicKey
		{
			get
			{
				return this.ephemeralPublicKey;
			}
		}

		// Token: 0x04000FBF RID: 4031
		private readonly ECPublicKeyParameters staticPublicKey;

		// Token: 0x04000FC0 RID: 4032
		private readonly ECPublicKeyParameters ephemeralPublicKey;
	}
}
