using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000431 RID: 1073
	public abstract class ClientCertificateType
	{
		// Token: 0x04001247 RID: 4679
		public const byte rsa_sign = 1;

		// Token: 0x04001248 RID: 4680
		public const byte dss_sign = 2;

		// Token: 0x04001249 RID: 4681
		public const byte rsa_fixed_dh = 3;

		// Token: 0x0400124A RID: 4682
		public const byte dss_fixed_dh = 4;

		// Token: 0x0400124B RID: 4683
		public const byte rsa_ephemeral_dh_RESERVED = 5;

		// Token: 0x0400124C RID: 4684
		public const byte dss_ephemeral_dh_RESERVED = 6;

		// Token: 0x0400124D RID: 4685
		public const byte fortezza_dms_RESERVED = 20;

		// Token: 0x0400124E RID: 4686
		public const byte ecdsa_sign = 64;

		// Token: 0x0400124F RID: 4687
		public const byte rsa_fixed_ecdh = 65;

		// Token: 0x04001250 RID: 4688
		public const byte ecdsa_fixed_ecdh = 66;
	}
}
