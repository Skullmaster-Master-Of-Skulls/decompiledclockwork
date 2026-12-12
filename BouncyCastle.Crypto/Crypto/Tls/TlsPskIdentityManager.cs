using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200049D RID: 1181
	public interface TlsPskIdentityManager
	{
		// Token: 0x06001FA9 RID: 8105
		byte[] GetHint();

		// Token: 0x06001FAA RID: 8106
		byte[] GetPsk(byte[] identity);
	}
}
