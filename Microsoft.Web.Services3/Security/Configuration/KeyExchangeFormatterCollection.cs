using System;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001DB RID: 475
	public class KeyExchangeFormatterCollection : FormatterCollection
	{
		// Token: 0x06000E18 RID: 3608 RVA: 0x0003FB88 File Offset: 0x0003EB88
		public KeyExchangeFormatterCollection()
		{
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#kw-aes128", typeof(AES128KeyExchangeFormatter)));
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#kw-aes192", typeof(AES192KeyExchangeFormatter)));
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#kw-aes256", typeof(AES256KeyExchangeFormatter)));
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#kw-tripledes", typeof(TripleDESKeyExchangeFormatter)));
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#rsa-1_5", typeof(RSA15KeyExchangeFormatter)));
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#rsa-oaep-mgf1p", typeof(RSAOAEPKeyExchangeFormatter)));
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0003FC37 File Offset: 0x0003EC37
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}
	}
}
