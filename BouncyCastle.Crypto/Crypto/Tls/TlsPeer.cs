using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200040C RID: 1036
	public interface TlsPeer
	{
		// Token: 0x06001B92 RID: 7058
		bool ShouldUseGmtUnixTime();

		// Token: 0x06001B93 RID: 7059
		void NotifySecureRenegotiation(bool secureRenegotiation);

		// Token: 0x06001B94 RID: 7060
		TlsCompression GetCompression();

		// Token: 0x06001B95 RID: 7061
		TlsCipher GetCipher();

		// Token: 0x06001B96 RID: 7062
		void NotifyAlertRaised(byte alertLevel, byte alertDescription, string message, Exception cause);

		// Token: 0x06001B97 RID: 7063
		void NotifyAlertReceived(byte alertLevel, byte alertDescription);

		// Token: 0x06001B98 RID: 7064
		void NotifyHandshakeComplete();
	}
}
