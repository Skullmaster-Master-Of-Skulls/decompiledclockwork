using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000448 RID: 1096
	internal interface DtlsHandshakeRetransmit
	{
		// Token: 0x06001D56 RID: 7510
		void ReceivedHandshakeRecord(int epoch, byte[] buf, int off, int len);
	}
}
