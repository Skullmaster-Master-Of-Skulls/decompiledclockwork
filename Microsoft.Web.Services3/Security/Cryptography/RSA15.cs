using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000216 RID: 534
	public sealed class RSA15 : RSA
	{
		// Token: 0x06000F3C RID: 3900 RVA: 0x00043086 File Offset: 0x00042086
		public RSA15()
		{
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0004308E File Offset: 0x0004208E
		public RSA15(RSA key)
			: base(key)
		{
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x00043098 File Offset: 0x00042098
		public override KeyExchangeFormatter KeyExchangeFormatter
		{
			get
			{
				AsymmetricKeyExchangeFormatter asymmetricKeyExchangeFormatter = KeyAlgorithm.CreateKeyExchangeFormatter("http://www.w3.org/2001/04/xmlenc#rsa-1_5") as AsymmetricKeyExchangeFormatter;
				if (asymmetricKeyExchangeFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2383", new object[] { "http://www.w3.org/2001/04/xmlenc#rsa-1_5" }));
				}
				asymmetricKeyExchangeFormatter.SetKey(this.Key);
				return asymmetricKeyExchangeFormatter;
			}
		}
	}
}
