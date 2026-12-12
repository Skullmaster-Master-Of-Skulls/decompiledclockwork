using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200047B RID: 1147
	public interface TlsSrpIdentityManager
	{
		// Token: 0x06001E59 RID: 7769
		TlsSrpLoginParameters GetLoginParameters(byte[] identity);
	}
}
