using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000492 RID: 1170
	public class TlsDssSigner : TlsDsaSigner
	{
		// Token: 0x06001F32 RID: 7986 RVA: 0x000A3E54 File Offset: 0x000A2E54
		public override bool IsValidPublicKey(AsymmetricKeyParameter publicKey)
		{
			return publicKey is DsaPublicKeyParameters;
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x000A3E6C File Offset: 0x000A2E6C
		protected override IDsa CreateDsaImpl(byte hashAlgorithm)
		{
			return new DsaSigner(new HMacDsaKCalculator(TlsUtilities.CreateHash(hashAlgorithm)));
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x000A3E8C File Offset: 0x000A2E8C
		protected override byte SignatureAlgorithm
		{
			get
			{
				return 2;
			}
		}
	}
}
