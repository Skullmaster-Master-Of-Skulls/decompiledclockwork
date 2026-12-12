using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000208 RID: 520
	public sealed class AES192KeyExchangeFormatter : AESKeyExchangeFormatter
	{
		// Token: 0x06000EF6 RID: 3830 RVA: 0x000427B4 File Offset: 0x000417B4
		public AES192KeyExchangeFormatter()
		{
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000427BC File Offset: 0x000417BC
		public AES192KeyExchangeFormatter(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x000427C5 File Offset: 0x000417C5
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#kw-aes192";
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x000427CC File Offset: 0x000417CC
		// (set) Token: 0x06000EFA RID: 3834 RVA: 0x000427D4 File Offset: 0x000417D4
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
					throw new CryptographicException(SR.GetString("WSE2363"));
				}
				base.Key = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x00042826 File Offset: 0x00041826
		// (set) Token: 0x06000EFC RID: 3836 RVA: 0x00042840 File Offset: 0x00041840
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
					throw new CryptographicException(SR.GetString("WSE2364"));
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
