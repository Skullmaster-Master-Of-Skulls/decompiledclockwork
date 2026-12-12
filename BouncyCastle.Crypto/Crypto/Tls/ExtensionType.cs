using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000459 RID: 1113
	public abstract class ExtensionType
	{
		// Token: 0x040012F0 RID: 4848
		public const int server_name = 0;

		// Token: 0x040012F1 RID: 4849
		public const int max_fragment_length = 1;

		// Token: 0x040012F2 RID: 4850
		public const int client_certificate_url = 2;

		// Token: 0x040012F3 RID: 4851
		public const int trusted_ca_keys = 3;

		// Token: 0x040012F4 RID: 4852
		public const int truncated_hmac = 4;

		// Token: 0x040012F5 RID: 4853
		public const int status_request = 5;

		// Token: 0x040012F6 RID: 4854
		public const int user_mapping = 6;

		// Token: 0x040012F7 RID: 4855
		public const int elliptic_curves = 10;

		// Token: 0x040012F8 RID: 4856
		public const int ec_point_formats = 11;

		// Token: 0x040012F9 RID: 4857
		public const int srp = 12;

		// Token: 0x040012FA RID: 4858
		public const int signature_algorithms = 13;

		// Token: 0x040012FB RID: 4859
		public const int use_srtp = 14;

		// Token: 0x040012FC RID: 4860
		public const int heartbeat = 15;

		// Token: 0x040012FD RID: 4861
		public const int encrypt_then_mac = 22;

		// Token: 0x040012FE RID: 4862
		public const int extended_master_secret = 23;

		// Token: 0x040012FF RID: 4863
		public const int session_ticket = 35;

		// Token: 0x04001300 RID: 4864
		public const int renegotiation_info = 65281;

		// Token: 0x04001301 RID: 4865
		public static readonly int negotiated_ff_dhe_groups = 101;
	}
}
