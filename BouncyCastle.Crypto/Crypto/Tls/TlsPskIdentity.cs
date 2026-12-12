using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200041E RID: 1054
	public interface TlsPskIdentity
	{
		// Token: 0x06001C59 RID: 7257
		void SkipIdentityHint();

		// Token: 0x06001C5A RID: 7258
		void NotifyIdentityHint(byte[] psk_identity_hint);

		// Token: 0x06001C5B RID: 7259
		byte[] GetPskIdentity();

		// Token: 0x06001C5C RID: 7260
		byte[] GetPsk();
	}
}
