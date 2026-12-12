using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000201 RID: 513
	public sealed class AES128EncryptionFormatter : SymmetricEncryptionFormatter
	{
		// Token: 0x06000EC9 RID: 3785 RVA: 0x00042045 File Offset: 0x00041045
		public AES128EncryptionFormatter()
		{
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x0004204D File Offset: 0x0004104D
		public AES128EncryptionFormatter(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x00042056 File Offset: 0x00041056
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#aes128-cbc";
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x0004205D File Offset: 0x0004105D
		// (set) Token: 0x06000ECD RID: 3789 RVA: 0x00042068 File Offset: 0x00041068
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
				if (value.KeySize != 128)
				{
					throw new CryptographicException(SR.GetString("WSE2355"));
				}
				base.Key = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x000420BA File Offset: 0x000410BA
		// (set) Token: 0x06000ECF RID: 3791 RVA: 0x000420D4 File Offset: 0x000410D4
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
				if (value.Length != 16)
				{
					throw new CryptographicException(SR.GetString("WSE2356"));
				}
				Rijndael rijndael = Rijndael.Create();
				rijndael.KeySize = 128;
				rijndael.Key = value;
				rijndael.Padding = PaddingMode.None;
				base.Key = rijndael;
			}
		}
	}
}
