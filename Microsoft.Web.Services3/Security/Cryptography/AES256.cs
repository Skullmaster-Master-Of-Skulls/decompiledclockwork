using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x020001FE RID: 510
	public sealed class AES256 : AES
	{
		// Token: 0x06000EB5 RID: 3765 RVA: 0x00041CB6 File Offset: 0x00040CB6
		public AES256()
		{
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00041CBE File Offset: 0x00040CBE
		public AES256(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00041CC7 File Offset: 0x00040CC7
		public AES256(byte[] keyBytes)
			: base(keyBytes)
		{
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00041CD0 File Offset: 0x00040CD0
		public override EncryptionFormatter EncryptionFormatter
		{
			get
			{
				if (this.Key == null)
				{
					this.GenerateKey();
				}
				SymmetricEncryptionFormatter symmetricEncryptionFormatter = KeyAlgorithm.CreateEncryptionFormatter("http://www.w3.org/2001/04/xmlenc#aes256-cbc") as SymmetricEncryptionFormatter;
				if (symmetricEncryptionFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2365", new object[] { "http://www.w3.org/2001/04/xmlenc#aes256-cbc" }));
				}
				symmetricEncryptionFormatter.Key = this.Key;
				return symmetricEncryptionFormatter;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00041D2C File Offset: 0x00040D2C
		public override KeyExchangeFormatter KeyExchangeFormatter
		{
			get
			{
				if (this.Key == null)
				{
					this.GenerateKey();
				}
				SymmetricKeyExchangeFormatter symmetricKeyExchangeFormatter = KeyAlgorithm.CreateKeyExchangeFormatter("http://www.w3.org/2001/04/xmlenc#kw-aes256") as SymmetricKeyExchangeFormatter;
				if (symmetricKeyExchangeFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2366", new object[] { "http://www.w3.org/2001/04/xmlenc#kw-aes256" }));
				}
				symmetricKeyExchangeFormatter.Key = this.Key;
				return symmetricKeyExchangeFormatter;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00041D87 File Offset: 0x00040D87
		public override int KeySize
		{
			get
			{
				return 256;
			}
		}
	}
}
