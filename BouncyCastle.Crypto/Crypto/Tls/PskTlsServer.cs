using System;
using Org.BouncyCastle.Crypto.Agreement;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200046C RID: 1132
	public class PskTlsServer : AbstractTlsServer
	{
		// Token: 0x06001DF0 RID: 7664 RVA: 0x0009E204 File Offset: 0x0009D204
		public PskTlsServer(TlsPskIdentityManager pskIdentityManager)
			: this(new DefaultTlsCipherFactory(), pskIdentityManager)
		{
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x0009E220 File Offset: 0x0009D220
		public PskTlsServer(TlsCipherFactory cipherFactory, TlsPskIdentityManager pskIdentityManager)
			: base(cipherFactory)
		{
			this.mPskIdentityManager = pskIdentityManager;
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x0009E23C File Offset: 0x0009D23C
		protected virtual TlsEncryptionCredentials GetRsaEncryptionCredentials()
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x0009E250 File Offset: 0x0009D250
		protected virtual DHParameters GetDHParameters()
		{
			return DHStandardGroups.rfc5114_2048_256;
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x0009E278 File Offset: 0x0009D278
		protected override int[] GetCipherSuites()
		{
			return new int[] { 49207, 49205, 178, 144 };
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x0009E298 File Offset: 0x0009D298
		public override TlsCredentials GetCredentials()
		{
			int keyExchangeAlgorithm = TlsUtilities.GetKeyExchangeAlgorithm(this.mSelectedCipherSuite);
			int num = keyExchangeAlgorithm;
			switch (num)
			{
			case 13:
			case 14:
				break;
			case 15:
				return this.GetRsaEncryptionCredentials();
			default:
				if (num != 24)
				{
					throw new TlsFatalAlert(80);
				}
				break;
			}
			return null;
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x0009E2E0 File Offset: 0x0009D2E0
		public override TlsKeyExchange GetKeyExchange()
		{
			int keyExchangeAlgorithm = TlsUtilities.GetKeyExchangeAlgorithm(this.mSelectedCipherSuite);
			int num = keyExchangeAlgorithm;
			switch (num)
			{
			case 13:
			case 14:
			case 15:
				break;
			default:
				if (num != 24)
				{
					throw new TlsFatalAlert(80);
				}
				break;
			}
			return this.CreatePskKeyExchange(keyExchangeAlgorithm);
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x0009E324 File Offset: 0x0009D324
		protected virtual TlsKeyExchange CreatePskKeyExchange(int keyExchange)
		{
			return new TlsPskKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, null, this.mPskIdentityManager, this.GetDHParameters(), this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
		}

		// Token: 0x04001379 RID: 4985
		protected TlsPskIdentityManager mPskIdentityManager;
	}
}
