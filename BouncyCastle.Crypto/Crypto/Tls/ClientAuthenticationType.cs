using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000430 RID: 1072
	public abstract class ClientAuthenticationType
	{
		// Token: 0x04001244 RID: 4676
		public const byte anonymous = 0;

		// Token: 0x04001245 RID: 4677
		public const byte certificate_based = 1;

		// Token: 0x04001246 RID: 4678
		public const byte psk = 2;
	}
}
