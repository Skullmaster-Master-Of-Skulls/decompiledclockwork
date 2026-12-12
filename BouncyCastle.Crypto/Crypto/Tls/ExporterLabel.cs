using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000458 RID: 1112
	public abstract class ExporterLabel
	{
		// Token: 0x040012E7 RID: 4839
		public const string client_finished = "client finished";

		// Token: 0x040012E8 RID: 4840
		public const string server_finished = "server finished";

		// Token: 0x040012E9 RID: 4841
		public const string master_secret = "master secret";

		// Token: 0x040012EA RID: 4842
		public const string key_expansion = "key expansion";

		// Token: 0x040012EB RID: 4843
		public const string client_EAP_encryption = "client EAP encryption";

		// Token: 0x040012EC RID: 4844
		public const string ttls_keying_material = "ttls keying material";

		// Token: 0x040012ED RID: 4845
		public const string ttls_challenge = "ttls challenge";

		// Token: 0x040012EE RID: 4846
		public const string dtls_srtp = "EXTRACTOR-dtls_srtp";

		// Token: 0x040012EF RID: 4847
		public static readonly string extended_master_secret = "extended master secret";
	}
}
