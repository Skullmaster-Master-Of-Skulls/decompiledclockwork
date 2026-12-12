using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x020001FD RID: 509
	public sealed class AES192 : AES
	{
		// Token: 0x06000EAF RID: 3759 RVA: 0x00041BDE File Offset: 0x00040BDE
		public AES192()
		{
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00041BE6 File Offset: 0x00040BE6
		public AES192(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x00041BEF File Offset: 0x00040BEF
		public AES192(byte[] keyBytes)
			: base(keyBytes)
		{
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x00041BF8 File Offset: 0x00040BF8
		public override EncryptionFormatter EncryptionFormatter
		{
			get
			{
				if (this.Key == null)
				{
					this.GenerateKey();
				}
				SymmetricEncryptionFormatter symmetricEncryptionFormatter = KeyAlgorithm.CreateEncryptionFormatter("http://www.w3.org/2001/04/xmlenc#aes192-cbc") as SymmetricEncryptionFormatter;
				if (symmetricEncryptionFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2359", new object[] { "http://www.w3.org/2001/04/xmlenc#aes192-cbc" }));
				}
				symmetricEncryptionFormatter.Key = this.Key;
				return symmetricEncryptionFormatter;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x00041C54 File Offset: 0x00040C54
		public override KeyExchangeFormatter KeyExchangeFormatter
		{
			get
			{
				if (this.Key == null)
				{
					this.GenerateKey();
				}
				SymmetricKeyExchangeFormatter symmetricKeyExchangeFormatter = KeyAlgorithm.CreateKeyExchangeFormatter("http://www.w3.org/2001/04/xmlenc#kw-aes192") as SymmetricKeyExchangeFormatter;
				if (symmetricKeyExchangeFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2360", new object[] { "http://www.w3.org/2001/04/xmlenc#kw-aes192" }));
				}
				symmetricKeyExchangeFormatter.Key = this.Key;
				return symmetricKeyExchangeFormatter;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x00041CAF File Offset: 0x00040CAF
		public override int KeySize
		{
			get
			{
				return 192;
			}
		}
	}
}
