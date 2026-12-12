using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004A5 RID: 1189
	public interface TlsSession
	{
		// Token: 0x06001FE6 RID: 8166
		SessionParameters ExportSessionParameters();

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001FE7 RID: 8167
		byte[] SessionID { get; }

		// Token: 0x06001FE8 RID: 8168
		void Invalidate();

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001FE9 RID: 8169
		bool IsResumable { get; }
	}
}
