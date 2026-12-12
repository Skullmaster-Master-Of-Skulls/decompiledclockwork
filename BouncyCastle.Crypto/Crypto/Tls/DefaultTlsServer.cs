using System;
using Org.BouncyCastle.Crypto.Agreement;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200043C RID: 1084
	public abstract class DefaultTlsServer : AbstractTlsServer
	{
		// Token: 0x06001D00 RID: 7424 RVA: 0x0009961C File Offset: 0x0009861C
		public DefaultTlsServer()
		{
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x00099630 File Offset: 0x00098630
		public DefaultTlsServer(TlsCipherFactory cipherFactory)
			: base(cipherFactory)
		{
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x00099644 File Offset: 0x00098644
		protected virtual TlsSignerCredentials GetDsaSignerCredentials()
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x00099658 File Offset: 0x00098658
		protected virtual TlsSignerCredentials GetECDsaSignerCredentials()
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001D04 RID: 7428 RVA: 0x0009966C File Offset: 0x0009866C
		protected virtual TlsEncryptionCredentials GetRsaEncryptionCredentials()
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001D05 RID: 7429 RVA: 0x00099680 File Offset: 0x00098680
		protected virtual TlsSignerCredentials GetRsaSignerCredentials()
		{
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001D06 RID: 7430 RVA: 0x00099694 File Offset: 0x00098694
		protected virtual DHParameters GetDHParameters()
		{
			return DHStandardGroups.rfc5114_2048_256;
		}

		// Token: 0x06001D07 RID: 7431 RVA: 0x000996F0 File Offset: 0x000986F0
		protected override int[] GetCipherSuites()
		{
			return new int[]
			{
				49200, 49199, 49192, 49191, 49172, 49171, 159, 158, 107, 103,
				57, 51, 157, 156, 61, 60, 53, 47
			};
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x00099710 File Offset: 0x00098710
		public override TlsCredentials GetCredentials()
		{
			int keyExchangeAlgorithm = TlsUtilities.GetKeyExchangeAlgorithm(this.mSelectedCipherSuite);
			int num = keyExchangeAlgorithm;
			switch (num)
			{
			case 1:
				return this.GetRsaEncryptionCredentials();
			case 2:
			case 4:
			case 6:
				goto IL_0069;
			case 3:
			case 7:
				return this.GetDsaSignerCredentials();
			case 5:
				break;
			default:
				switch (num)
				{
				case 16:
				case 17:
					return this.GetECDsaSignerCredentials();
				case 18:
					goto IL_0069;
				case 19:
					break;
				default:
					goto IL_0069;
				}
				break;
			}
			return this.GetRsaSignerCredentials();
			IL_0069:
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001D09 RID: 7433 RVA: 0x00099790 File Offset: 0x00098790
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

		// Token: 0x06001D0A RID: 7434 RVA: 0x00099820 File Offset: 0x00098820
		protected virtual TlsKeyExchange CreateDHKeyExchange(int keyExchange)
		{
			return new TlsDHKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.GetDHParameters());
		}

		// Token: 0x06001D0B RID: 7435 RVA: 0x00099840 File Offset: 0x00098840
		protected virtual TlsKeyExchange CreateDheKeyExchange(int keyExchange)
		{
			return new TlsDheKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.GetDHParameters());
		}

		// Token: 0x06001D0C RID: 7436 RVA: 0x00099860 File Offset: 0x00098860
		protected virtual TlsKeyExchange CreateECDHKeyExchange(int keyExchange)
		{
			return new TlsECDHKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
		}

		// Token: 0x06001D0D RID: 7437 RVA: 0x0009988C File Offset: 0x0009888C
		protected virtual TlsKeyExchange CreateECDheKeyExchange(int keyExchange)
		{
			return new TlsECDheKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
		}

		// Token: 0x06001D0E RID: 7438 RVA: 0x000998B8 File Offset: 0x000988B8
		protected virtual TlsKeyExchange CreateRsaKeyExchange()
		{
			return new TlsRsaKeyExchange(this.mSupportedSignatureAlgorithms);
		}
	}
}
