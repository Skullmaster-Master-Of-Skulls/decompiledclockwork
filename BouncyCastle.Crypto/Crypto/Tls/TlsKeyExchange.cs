using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000414 RID: 1044
	public interface TlsKeyExchange
	{
		// Token: 0x06001BE9 RID: 7145
		void Init(TlsContext context);

		// Token: 0x06001BEA RID: 7146
		void SkipServerCredentials();

		// Token: 0x06001BEB RID: 7147
		void ProcessServerCredentials(TlsCredentials serverCredentials);

		// Token: 0x06001BEC RID: 7148
		void ProcessServerCertificate(Certificate serverCertificate);

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001BED RID: 7149
		bool RequiresServerKeyExchange { get; }

		// Token: 0x06001BEE RID: 7150
		byte[] GenerateServerKeyExchange();

		// Token: 0x06001BEF RID: 7151
		void SkipServerKeyExchange();

		// Token: 0x06001BF0 RID: 7152
		void ProcessServerKeyExchange(Stream input);

		// Token: 0x06001BF1 RID: 7153
		void ValidateCertificateRequest(CertificateRequest certificateRequest);

		// Token: 0x06001BF2 RID: 7154
		void SkipClientCredentials();

		// Token: 0x06001BF3 RID: 7155
		void ProcessClientCredentials(TlsCredentials clientCredentials);

		// Token: 0x06001BF4 RID: 7156
		void ProcessClientCertificate(Certificate clientCertificate);

		// Token: 0x06001BF5 RID: 7157
		void GenerateClientKeyExchange(Stream output);

		// Token: 0x06001BF6 RID: 7158
		void ProcessClientKeyExchange(Stream input);

		// Token: 0x06001BF7 RID: 7159
		byte[] GeneratePremasterSecret();
	}
}
