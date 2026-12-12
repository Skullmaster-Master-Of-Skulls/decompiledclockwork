using System;
using System.Collections;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200040E RID: 1038
	public interface TlsClient : TlsPeer
	{
		// Token: 0x06001BA1 RID: 7073
		void Init(TlsClientContext context);

		// Token: 0x06001BA2 RID: 7074
		TlsSession GetSessionToResume();

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001BA3 RID: 7075
		ProtocolVersion ClientHelloRecordLayerVersion { get; }

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001BA4 RID: 7076
		ProtocolVersion ClientVersion { get; }

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001BA5 RID: 7077
		bool IsFallback { get; }

		// Token: 0x06001BA6 RID: 7078
		int[] GetCipherSuites();

		// Token: 0x06001BA7 RID: 7079
		byte[] GetCompressionMethods();

		// Token: 0x06001BA8 RID: 7080
		IDictionary GetClientExtensions();

		// Token: 0x06001BA9 RID: 7081
		void NotifyServerVersion(ProtocolVersion selectedVersion);

		// Token: 0x06001BAA RID: 7082
		void NotifySessionID(byte[] sessionID);

		// Token: 0x06001BAB RID: 7083
		void NotifySelectedCipherSuite(int selectedCipherSuite);

		// Token: 0x06001BAC RID: 7084
		void NotifySelectedCompressionMethod(byte selectedCompressionMethod);

		// Token: 0x06001BAD RID: 7085
		void ProcessServerExtensions(IDictionary serverExtensions);

		// Token: 0x06001BAE RID: 7086
		void ProcessServerSupplementalData(IList serverSupplementalData);

		// Token: 0x06001BAF RID: 7087
		TlsKeyExchange GetKeyExchange();

		// Token: 0x06001BB0 RID: 7088
		TlsAuthentication GetAuthentication();

		// Token: 0x06001BB1 RID: 7089
		IList GetClientSupplementalData();

		// Token: 0x06001BB2 RID: 7090
		void NotifyNewSessionTicket(NewSessionTicket newSessionTicket);
	}
}
