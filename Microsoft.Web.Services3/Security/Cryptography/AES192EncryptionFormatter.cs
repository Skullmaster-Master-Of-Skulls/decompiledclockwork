using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000202 RID: 514
	public sealed class AES192EncryptionFormatter : SymmetricEncryptionFormatter
	{
		// Token: 0x06000ED0 RID: 3792 RVA: 0x0004212C File Offset: 0x0004112C
		public AES192EncryptionFormatter()
		{
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00042134 File Offset: 0x00041134
		public AES192EncryptionFormatter(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x0004213D File Offset: 0x0004113D
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#aes192-cbc";
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x00042144 File Offset: 0x00041144
		// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x0004214C File Offset: 0x0004114C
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
				if (value.KeySize != 192)
				{
					throw new CryptographicException(SR.GetString("WSE2361"));
				}
				base.Key = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x0004219E File Offset: 0x0004119E
		// (set) Token: 0x06000ED6 RID: 3798 RVA: 0x000421B8 File Offset: 0x000411B8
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
				if (value.Length != 24)
				{
					throw new CryptographicException(SR.GetString("WSE2362"));
				}
				Rijndael rijndael = Rijndael.Create();
				rijndael.KeySize = 192;
				rijndael.Key = value;
				rijndael.Padding = PaddingMode.None;
				base.Key = rijndael;
			}
		}
	}
}
