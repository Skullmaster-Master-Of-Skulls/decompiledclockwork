using System;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003C2 RID: 962
	public class MqvPrivateParameters : ICipherParameters
	{
		// Token: 0x060019DF RID: 6623 RVA: 0x0008EC9C File Offset: 0x0008DC9C
		public MqvPrivateParameters(ECPrivateKeyParameters staticPrivateKey, ECPrivateKeyParameters ephemeralPrivateKey)
			: this(staticPrivateKey, ephemeralPrivateKey, null)
		{
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x0008ECB4 File Offset: 0x0008DCB4
		public MqvPrivateParameters(ECPrivateKeyParameters staticPrivateKey, ECPrivateKeyParameters ephemeralPrivateKey, ECPublicKeyParameters ephemeralPublicKey)
		{
			this.staticPrivateKey = staticPrivateKey;
			this.ephemeralPrivateKey = ephemeralPrivateKey;
			this.ephemeralPublicKey = ephemeralPublicKey;
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x0008ECDC File Offset: 0x0008DCDC
		public ECPrivateKeyParameters StaticPrivateKey
		{
			get
			{
				return this.staticPrivateKey;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060019E2 RID: 6626 RVA: 0x0008ECF0 File Offset: 0x0008DCF0
		public ECPrivateKeyParameters EphemeralPrivateKey
		{
			get
			{
				return this.ephemeralPrivateKey;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x0008ED04 File Offset: 0x0008DD04
		public ECPublicKeyParameters EphemeralPublicKey
		{
			get
			{
				return this.ephemeralPublicKey;
			}
		}

		// Token: 0x04000FBC RID: 4028
		private readonly ECPrivateKeyParameters staticPrivateKey;

		// Token: 0x04000FBD RID: 4029
		private readonly ECPrivateKeyParameters ephemeralPrivateKey;

		// Token: 0x04000FBE RID: 4030
		private readonly ECPublicKeyParameters ephemeralPublicKey;
	}
}
