using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000436 RID: 1078
	public abstract class ContentType
	{
		// Token: 0x04001258 RID: 4696
		public const byte change_cipher_spec = 20;

		// Token: 0x04001259 RID: 4697
		public const byte alert = 21;

		// Token: 0x0400125A RID: 4698
		public const byte handshake = 22;

		// Token: 0x0400125B RID: 4699
		public const byte application_data = 23;

		// Token: 0x0400125C RID: 4700
		public const byte heartbeat = 24;
	}
}
