using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200046B RID: 1131
	public class PskTlsClient : AbstractTlsClient
	{
		// Token: 0x06001DEA RID: 7658 RVA: 0x0009E10C File Offset: 0x0009D10C
		public PskTlsClient(TlsPskIdentity pskIdentity)
			: this(new DefaultTlsCipherFactory(), pskIdentity)
		{
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x0009E128 File Offset: 0x0009D128
		public PskTlsClient(TlsCipherFactory cipherFactory, TlsPskIdentity pskIdentity)
			: base(cipherFactory)
		{
			this.mPskIdentity = pskIdentity;
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x0009E158 File Offset: 0x0009D158
		public override int[] GetCipherSuites()
		{
			return new int[] { 49207, 49205, 178, 144 };
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x0009E178 File Offset: 0x0009D178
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

		// Token: 0x06001DEE RID: 7662 RVA: 0x0009E1BC File Offset: 0x0009D1BC
		public override TlsAuthentication GetAuthentication()
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001DEF RID: 7663 RVA: 0x0009E1D0 File Offset: 0x0009D1D0
		protected virtual TlsKeyExchange CreatePskKeyExchange(int keyExchange)
		{
			return new TlsPskKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mPskIdentity, null, null, this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
		}

		// Token: 0x04001378 RID: 4984
		protected TlsPskIdentity mPskIdentity;
	}
}
