using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x020001FC RID: 508
	public sealed class AES128 : AES
	{
		// Token: 0x06000EA9 RID: 3753 RVA: 0x00041B04 File Offset: 0x00040B04
		public AES128()
		{
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x00041B0C File Offset: 0x00040B0C
		public AES128(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00041B15 File Offset: 0x00040B15
		public AES128(byte[] keyBytes)
			: base(keyBytes)
		{
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x00041B20 File Offset: 0x00040B20
		public override EncryptionFormatter EncryptionFormatter
		{
			get
			{
				if (this.Key == null)
				{
					this.GenerateKey();
				}
				SymmetricEncryptionFormatter symmetricEncryptionFormatter = KeyAlgorithm.CreateEncryptionFormatter("http://www.w3.org/2001/04/xmlenc#aes128-cbc") as SymmetricEncryptionFormatter;
				if (symmetricEncryptionFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2353", new object[] { "http://www.w3.org/2001/04/xmlenc#aes128-cbc" }));
				}
				symmetricEncryptionFormatter.Key = this.Key;
				return symmetricEncryptionFormatter;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x00041B7C File Offset: 0x00040B7C
		public override KeyExchangeFormatter KeyExchangeFormatter
		{
			get
			{
				if (this.Key == null)
				{
					this.GenerateKey();
				}
				SymmetricKeyExchangeFormatter symmetricKeyExchangeFormatter = KeyAlgorithm.CreateKeyExchangeFormatter("http://www.w3.org/2001/04/xmlenc#kw-aes128") as SymmetricKeyExchangeFormatter;
				if (symmetricKeyExchangeFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2354", new object[] { "http://www.w3.org/2001/04/xmlenc#kw-aes128" }));
				}
				symmetricKeyExchangeFormatter.Key = this.Key;
				return symmetricKeyExchangeFormatter;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x00041BD7 File Offset: 0x00040BD7
		public override int KeySize
		{
			get
			{
				return 128;
			}
		}
	}
}
