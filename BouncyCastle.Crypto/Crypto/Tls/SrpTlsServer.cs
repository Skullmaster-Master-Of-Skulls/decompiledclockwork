using System;
using System.Collections;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200047E RID: 1150
	public class SrpTlsServer : AbstractTlsServer
	{
		// Token: 0x06001E68 RID: 7784 RVA: 0x0009F790 File Offset: 0x0009E790
		public SrpTlsServer(TlsSrpIdentityManager srpIdentityManager)
			: this(new DefaultTlsCipherFactory(), srpIdentityManager)
		{
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x0009F7AC File Offset: 0x0009E7AC
		public SrpTlsServer(TlsCipherFactory cipherFactory, TlsSrpIdentityManager srpIdentityManager)
			: base(cipherFactory)
		{
			this.mSrpIdentityManager = srpIdentityManager;
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x0009F7D8 File Offset: 0x0009E7D8
		protected virtual TlsSignerCredentials GetDsaSignerCredentials()
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x0009F7EC File Offset: 0x0009E7EC
		protected virtual TlsSignerCredentials GetRsaSignerCredentials()
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x0009F818 File Offset: 0x0009E818
		protected override int[] GetCipherSuites()
		{
			return new int[] { 49186, 49183, 49185, 49182, 49184, 49181 };
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x0009F838 File Offset: 0x0009E838
		public override void ProcessClientExtensions(IDictionary clientExtensions)
		{
			base.ProcessClientExtensions(clientExtensions);
			this.mSrpIdentity = TlsSrpUtilities.GetSrpExtension(clientExtensions);
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x0009F858 File Offset: 0x0009E858
		public override int GetSelectedCipherSuite()
		{
			int selectedCipherSuite = base.GetSelectedCipherSuite();
			if (TlsSrpUtilities.IsSrpCipherSuite(selectedCipherSuite))
			{
				if (this.mSrpIdentity != null)
				{
					this.mLoginParameters = this.mSrpIdentityManager.GetLoginParameters(this.mSrpIdentity);
				}
				if (this.mLoginParameters == null)
				{
					throw new TlsFatalAlert(115);
				}
			}
			return selectedCipherSuite;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x0009F8A4 File Offset: 0x0009E8A4
		public override TlsCredentials GetCredentials()
		{
			switch (TlsUtilities.GetKeyExchangeAlgorithm(this.mSelectedCipherSuite))
			{
			case 21:
				return null;
			case 22:
				return this.GetDsaSignerCredentials();
			case 23:
				return this.GetRsaSignerCredentials();
			default:
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x0009F8F0 File Offset: 0x0009E8F0
		public override TlsKeyExchange GetKeyExchange()
		{
			int keyExchangeAlgorithm = TlsUtilities.GetKeyExchangeAlgorithm(this.mSelectedCipherSuite);
			switch (keyExchangeAlgorithm)
			{
			case 21:
			case 22:
			case 23:
				return this.CreateSrpKeyExchange(keyExchangeAlgorithm);
			default:
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x0009F934 File Offset: 0x0009E934
		protected virtual TlsKeyExchange CreateSrpKeyExchange(int keyExchange)
		{
			return new TlsSrpKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mSrpIdentity, this.mLoginParameters);
		}

		// Token: 0x040013C6 RID: 5062
		protected TlsSrpIdentityManager mSrpIdentityManager;

		// Token: 0x040013C7 RID: 5063
		protected byte[] mSrpIdentity = null;

		// Token: 0x040013C8 RID: 5064
		protected TlsSrpLoginParameters mLoginParameters = null;
	}
}
