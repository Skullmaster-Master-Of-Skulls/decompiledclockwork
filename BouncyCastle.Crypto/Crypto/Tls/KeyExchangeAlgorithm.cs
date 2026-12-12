using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000462 RID: 1122
	public abstract class KeyExchangeAlgorithm
	{
		// Token: 0x04001325 RID: 4901
		public const int NULL = 0;

		// Token: 0x04001326 RID: 4902
		public const int RSA = 1;

		// Token: 0x04001327 RID: 4903
		public const int RSA_EXPORT = 2;

		// Token: 0x04001328 RID: 4904
		public const int DHE_DSS = 3;

		// Token: 0x04001329 RID: 4905
		public const int DHE_DSS_EXPORT = 4;

		// Token: 0x0400132A RID: 4906
		public const int DHE_RSA = 5;

		// Token: 0x0400132B RID: 4907
		public const int DHE_RSA_EXPORT = 6;

		// Token: 0x0400132C RID: 4908
		public const int DH_DSS = 7;

		// Token: 0x0400132D RID: 4909
		public const int DH_DSS_EXPORT = 8;

		// Token: 0x0400132E RID: 4910
		public const int DH_RSA = 9;

		// Token: 0x0400132F RID: 4911
		public const int DH_RSA_EXPORT = 10;

		// Token: 0x04001330 RID: 4912
		public const int DH_anon = 11;

		// Token: 0x04001331 RID: 4913
		public const int DH_anon_EXPORT = 12;

		// Token: 0x04001332 RID: 4914
		public const int PSK = 13;

		// Token: 0x04001333 RID: 4915
		public const int DHE_PSK = 14;

		// Token: 0x04001334 RID: 4916
		public const int RSA_PSK = 15;

		// Token: 0x04001335 RID: 4917
		public const int ECDH_ECDSA = 16;

		// Token: 0x04001336 RID: 4918
		public const int ECDHE_ECDSA = 17;

		// Token: 0x04001337 RID: 4919
		public const int ECDH_RSA = 18;

		// Token: 0x04001338 RID: 4920
		public const int ECDHE_RSA = 19;

		// Token: 0x04001339 RID: 4921
		public const int ECDH_anon = 20;

		// Token: 0x0400133A RID: 4922
		public const int SRP = 21;

		// Token: 0x0400133B RID: 4923
		public const int SRP_DSS = 22;

		// Token: 0x0400133C RID: 4924
		public const int SRP_RSA = 23;

		// Token: 0x0400133D RID: 4925
		public const int ECDHE_PSK = 24;
	}
}
