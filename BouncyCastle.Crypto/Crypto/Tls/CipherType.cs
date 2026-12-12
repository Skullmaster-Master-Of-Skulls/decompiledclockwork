using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200042F RID: 1071
	public abstract class CipherType
	{
		// Token: 0x04001241 RID: 4673
		public const int stream = 0;

		// Token: 0x04001242 RID: 4674
		public const int block = 1;

		// Token: 0x04001243 RID: 4675
		public const int aead = 2;
	}
}
