using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000496 RID: 1174
	public class TlsECDsaSigner : TlsDsaSigner
	{
		// Token: 0x06001F71 RID: 8049 RVA: 0x000A5134 File Offset: 0x000A4134
		public override bool IsValidPublicKey(AsymmetricKeyParameter publicKey)
		{
			return publicKey is ECPublicKeyParameters;
		}

		// Token: 0x06001F72 RID: 8050 RVA: 0x000A514C File Offset: 0x000A414C
		protected override IDsa CreateDsaImpl(byte hashAlgorithm)
		{
			return new ECDsaSigner(new HMacDsaKCalculator(TlsUtilities.CreateHash(hashAlgorithm)));
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001F73 RID: 8051 RVA: 0x000A516C File Offset: 0x000A416C
		protected override byte SignatureAlgorithm
		{
			get
			{
				return 3;
			}
		}
	}
}
