using System;
using System.Collections;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000416 RID: 1046
	public interface TlsServer : TlsPeer
	{
		// Token: 0x06001C09 RID: 7177
		void Init(TlsServerContext context);

		// Token: 0x06001C0A RID: 7178
		void NotifyClientVersion(ProtocolVersion clientVersion);

		// Token: 0x06001C0B RID: 7179
		void NotifyFallback(bool isFallback);

		// Token: 0x06001C0C RID: 7180
		void NotifyOfferedCipherSuites(int[] offeredCipherSuites);

		// Token: 0x06001C0D RID: 7181
		void NotifyOfferedCompressionMethods(byte[] offeredCompressionMethods);

		// Token: 0x06001C0E RID: 7182
		void ProcessClientExtensions(IDictionary clientExtensions);

		// Token: 0x06001C0F RID: 7183
		ProtocolVersion GetServerVersion();

		// Token: 0x06001C10 RID: 7184
		int GetSelectedCipherSuite();

		// Token: 0x06001C11 RID: 7185
		byte GetSelectedCompressionMethod();

		// Token: 0x06001C12 RID: 7186
		IDictionary GetServerExtensions();

		// Token: 0x06001C13 RID: 7187
		IList GetServerSupplementalData();

		// Token: 0x06001C14 RID: 7188
		TlsCredentials GetCredentials();

		// Token: 0x06001C15 RID: 7189
		CertificateStatus GetCertificateStatus();

		// Token: 0x06001C16 RID: 7190
		TlsKeyExchange GetKeyExchange();

		// Token: 0x06001C17 RID: 7191
		CertificateRequest GetCertificateRequest();

		// Token: 0x06001C18 RID: 7192
		void ProcessClientSupplementalData(IList clientSupplementalData);

		// Token: 0x06001C19 RID: 7193
		void NotifyClientCertificate(Certificate clientCertificate);

		// Token: 0x06001C1A RID: 7194
		NewSessionTicket GetNewSessionTicket();
	}
}
