using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000207 RID: 519
	public sealed class AES128KeyExchangeFormatter : AESKeyExchangeFormatter
	{
		// Token: 0x06000EEF RID: 3823 RVA: 0x000426D0 File Offset: 0x000416D0
		public AES128KeyExchangeFormatter()
		{
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x000426D8 File Offset: 0x000416D8
		public AES128KeyExchangeFormatter(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x000426E1 File Offset: 0x000416E1
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#kw-aes128";
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x000426E8 File Offset: 0x000416E8
		// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x000426F0 File Offset: 0x000416F0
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
					throw new CryptographicException(SR.GetString("WSE2357"));
				}
				base.Key = value;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x00042742 File Offset: 0x00041742
		// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x0004275C File Offset: 0x0004175C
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
					throw new CryptographicException(SR.GetString("WSE2358"));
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
