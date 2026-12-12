using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200043A RID: 1082
	public abstract class DefaultTlsClient : AbstractTlsClient
	{
		// Token: 0x06001CF4 RID: 7412 RVA: 0x00099390 File Offset: 0x00098390
		public DefaultTlsClient()
		{
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x000993A4 File Offset: 0x000983A4
		public DefaultTlsClient(TlsCipherFactory cipherFactory)
			: base(cipherFactory)
		{
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x000993F4 File Offset: 0x000983F4
		public override int[] GetCipherSuites()
		{
			return new int[]
			{
				49195, 49187, 49161, 49199, 49191, 49171, 162, 64, 50, 158,
				103, 51, 156, 60, 47
			};
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x00099414 File Offset: 0x00098414
		public override TlsKeyExchange GetKeyExchange()
		{
			int keyExchangeAlgorithm = TlsUtilities.GetKeyExchangeAlgorithm(this.mSelectedCipherSuite);
			int num = keyExchangeAlgorithm;
			switch (num)
			{
			case 1:
				return this.CreateRsaKeyExchange();
			case 2:
			case 4:
			case 6:
			case 8:
				break;
			case 3:
			case 5:
				return this.CreateDheKeyExchange(keyExchangeAlgorithm);
			case 7:
			case 9:
				return this.CreateDHKeyExchange(keyExchangeAlgorithm);
			default:
				switch (num)
				{
				case 16:
				case 18:
					return this.CreateECDHKeyExchange(keyExchangeAlgorithm);
				case 17:
				case 19:
					return this.CreateECDheKeyExchange(keyExchangeAlgorithm);
				}
				break;
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x000994A4 File Offset: 0x000984A4
		protected virtual TlsKeyExchange CreateDHKeyExchange(int keyExchange)
		{
			return new TlsDHKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, null);
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x000994C0 File Offset: 0x000984C0
		protected virtual TlsKeyExchange CreateDheKeyExchange(int keyExchange)
		{
			return new TlsDheKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, null);
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x000994DC File Offset: 0x000984DC
		protected virtual TlsKeyExchange CreateECDHKeyExchange(int keyExchange)
		{
			return new TlsECDHKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x00099508 File Offset: 0x00098508
		protected virtual TlsKeyExchange CreateECDheKeyExchange(int keyExchange)
		{
			return new TlsECDheKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x00099534 File Offset: 0x00098534
		protected virtual TlsKeyExchange CreateRsaKeyExchange()
		{
			return new TlsRsaKeyExchange(this.mSupportedSignatureAlgorithms);
		}
	}
}
