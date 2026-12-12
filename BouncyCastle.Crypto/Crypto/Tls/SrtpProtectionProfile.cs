using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200047F RID: 1151
	public abstract class SrtpProtectionProfile
	{
		// Token: 0x040013C9 RID: 5065
		public const int SRTP_AES128_CM_HMAC_SHA1_80 = 1;

		// Token: 0x040013CA RID: 5066
		public const int SRTP_AES128_CM_HMAC_SHA1_32 = 2;

		// Token: 0x040013CB RID: 5067
		public const int SRTP_NULL_HMAC_SHA1_80 = 5;

		// Token: 0x040013CC RID: 5068
		public const int SRTP_NULL_HMAC_SHA1_32 = 6;
	}
}
