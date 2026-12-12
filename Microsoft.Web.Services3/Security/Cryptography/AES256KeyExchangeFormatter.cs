using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000209 RID: 521
	public sealed class AES256KeyExchangeFormatter : AESKeyExchangeFormatter
	{
		// Token: 0x06000EFD RID: 3837 RVA: 0x00042898 File Offset: 0x00041898
		public AES256KeyExchangeFormatter()
		{
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x000428A0 File Offset: 0x000418A0
		public AES256KeyExchangeFormatter(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x000428A9 File Offset: 0x000418A9
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#kw-aes256";
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x000428B0 File Offset: 0x000418B0
		// (set) Token: 0x06000F01 RID: 3841 RVA: 0x000428B8 File Offset: 0x000418B8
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
					throw new CryptographicException(SR.GetString("WSE2369"));
				}
				base.Key = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0004290A File Offset: 0x0004190A
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x00042924 File Offset: 0x00041924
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
					throw new CryptographicException(SR.GetString("WSE2370"));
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
