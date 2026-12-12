using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200047D RID: 1149
	public class SrpTlsClient : AbstractTlsClient
	{
		// Token: 0x06001E5E RID: 7774 RVA: 0x0009F614 File Offset: 0x0009E614
		public SrpTlsClient(byte[] identity, byte[] password)
			: this(new DefaultTlsCipherFactory(), new DefaultTlsSrpGroupVerifier(), identity, password)
		{
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x0009F634 File Offset: 0x0009E634
		public SrpTlsClient(TlsCipherFactory cipherFactory, byte[] identity, byte[] password)
			: this(cipherFactory, new DefaultTlsSrpGroupVerifier(), identity, password)
		{
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x0009F650 File Offset: 0x0009E650
		public SrpTlsClient(TlsCipherFactory cipherFactory, TlsSrpGroupVerifier groupVerifier, byte[] identity, byte[] password)
			: base(cipherFactory)
		{
			this.mGroupVerifier = groupVerifier;
			this.mIdentity = Arrays.Clone(identity);
			this.mPassword = Arrays.Clone(password);
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001E61 RID: 7777 RVA: 0x0009F684 File Offset: 0x0009E684
		protected virtual bool RequireSrpServerExtension
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0009F694 File Offset: 0x0009E694
		public override int[] GetCipherSuites()
		{
			return new int[] { 49182 };
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0009F6B4 File Offset: 0x0009E6B4
		public override IDictionary GetClientExtensions()
		{
			IDictionary dictionary = TlsExtensionsUtilities.EnsureExtensionsInitialised(base.GetClientExtensions());
			TlsSrpUtilities.AddSrpExtension(dictionary, this.mIdentity);
			return dictionary;
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x0009F6DC File Offset: 0x0009E6DC
		public override void ProcessServerExtensions(IDictionary serverExtensions)
		{
			if (!TlsUtilities.HasExpectedEmptyExtensionData(serverExtensions, 12, 47) && this.RequireSrpServerExtension)
			{
				throw new TlsFatalAlert(47);
			}
			base.ProcessServerExtensions(serverExtensions);
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x0009F70C File Offset: 0x0009E70C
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

		// Token: 0x06001E66 RID: 7782 RVA: 0x0009F750 File Offset: 0x0009E750
		public override TlsAuthentication GetAuthentication()
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x0009F764 File Offset: 0x0009E764
		protected virtual TlsKeyExchange CreateSrpKeyExchange(int keyExchange)
		{
			return new TlsSrpKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mGroupVerifier, this.mIdentity, this.mPassword);
		}

		// Token: 0x040013C3 RID: 5059
		protected TlsSrpGroupVerifier mGroupVerifier;

		// Token: 0x040013C4 RID: 5060
		protected byte[] mIdentity;

		// Token: 0x040013C5 RID: 5061
		protected byte[] mPassword;
	}
}
