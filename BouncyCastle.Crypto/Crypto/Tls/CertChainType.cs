using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000423 RID: 1059
	public abstract class CertChainType
	{
		// Token: 0x06001C80 RID: 7296 RVA: 0x00097E90 File Offset: 0x00096E90
		public static bool IsValid(byte certChainType)
		{
			return certChainType >= 0 && certChainType <= 1;
		}

		// Token: 0x04001121 RID: 4385
		public const byte individual_certs = 0;

		// Token: 0x04001122 RID: 4386
		public const byte pkipath = 1;
	}
}
