using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000217 RID: 535
	public sealed class RSAOAEP : RSA
	{
		// Token: 0x06000F3F RID: 3903 RVA: 0x000430E5 File Offset: 0x000420E5
		public RSAOAEP()
		{
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x000430ED File Offset: 0x000420ED
		public RSAOAEP(RSA key)
			: base(key)
		{
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x000430F8 File Offset: 0x000420F8
		public override KeyExchangeFormatter KeyExchangeFormatter
		{
			get
			{
				AsymmetricKeyExchangeFormatter asymmetricKeyExchangeFormatter = KeyAlgorithm.CreateKeyExchangeFormatter("http://www.w3.org/2001/04/xmlenc#rsa-oaep-mgf1p") as AsymmetricKeyExchangeFormatter;
				if (asymmetricKeyExchangeFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2386", new object[] { "http://www.w3.org/2001/04/xmlenc#rsa-oaep-mgf1p" }));
				}
				asymmetricKeyExchangeFormatter.SetKey(this.Key);
				return asymmetricKeyExchangeFormatter;
			}
		}
	}
}
