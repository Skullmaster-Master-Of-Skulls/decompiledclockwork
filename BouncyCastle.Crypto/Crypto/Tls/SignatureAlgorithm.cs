using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000477 RID: 1143
	public abstract class SignatureAlgorithm
	{
		// Token: 0x040013B7 RID: 5047
		public const byte anonymous = 0;

		// Token: 0x040013B8 RID: 5048
		public const byte rsa = 1;

		// Token: 0x040013B9 RID: 5049
		public const byte dsa = 2;

		// Token: 0x040013BA RID: 5050
		public const byte ecdsa = 3;
	}
}
