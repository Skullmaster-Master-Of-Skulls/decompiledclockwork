using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200045B RID: 1115
	public abstract class HandshakeType
	{
		// Token: 0x04001307 RID: 4871
		public const byte hello_request = 0;

		// Token: 0x04001308 RID: 4872
		public const byte client_hello = 1;

		// Token: 0x04001309 RID: 4873
		public const byte server_hello = 2;

		// Token: 0x0400130A RID: 4874
		public const byte certificate = 11;

		// Token: 0x0400130B RID: 4875
		public const byte server_key_exchange = 12;

		// Token: 0x0400130C RID: 4876
		public const byte certificate_request = 13;

		// Token: 0x0400130D RID: 4877
		public const byte server_hello_done = 14;

		// Token: 0x0400130E RID: 4878
		public const byte certificate_verify = 15;

		// Token: 0x0400130F RID: 4879
		public const byte client_key_exchange = 16;

		// Token: 0x04001310 RID: 4880
		public const byte finished = 20;

		// Token: 0x04001311 RID: 4881
		public const byte certificate_url = 21;

		// Token: 0x04001312 RID: 4882
		public const byte certificate_status = 22;

		// Token: 0x04001313 RID: 4883
		public const byte hello_verify_request = 3;

		// Token: 0x04001314 RID: 4884
		public const byte supplemental_data = 23;

		// Token: 0x04001315 RID: 4885
		public const byte session_ticket = 4;
	}
}
