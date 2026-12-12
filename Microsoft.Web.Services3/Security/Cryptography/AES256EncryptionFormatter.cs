using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000203 RID: 515
	public sealed class AES256EncryptionFormatter : SymmetricEncryptionFormatter
	{
		// Token: 0x06000ED7 RID: 3799 RVA: 0x00042210 File Offset: 0x00041210
		public AES256EncryptionFormatter()
		{
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00042218 File Offset: 0x00041218
		public AES256EncryptionFormatter(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x00042221 File Offset: 0x00041221
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#aes256-cbc";
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00042228 File Offset: 0x00041228
		// (set) Token: 0x06000EDB RID: 3803 RVA: 0x00042230 File Offset: 0x00041230
		public override SymmetricAlgorithm Key
		{
			get
			{
				return base.Key;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Key");
				}
				if (!(value is Rijndael))
				{
					throw new ArgumentNullException("Key");
				}
				if (value.KeySize != 256)
				{
					throw new CryptographicException(SR.GetString("WSE2367"));
				}
				base.Key = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00042282 File Offset: 0x00041282
		// (set) Token: 0x06000EDD RID: 3805 RVA: 0x0004229C File Offset: 0x0004129C
		public override byte[] KeyBytes
		{
			get
			{
				if (this.Key != null)
				{
					return this.Key.Key;
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("KeyBytes");
				}
				if (value.Length != 32)
				{
					throw new CryptographicException(SR.GetString("WSE2368"));
				}
				Rijndael rijndael = Rijndael.Create();
				rijndael.KeySize = 256;
				rijndael.Key = value;
				rijndael.Padding = PaddingMode.None;
				base.Key = rijndael;
			}
		}
	}
}
