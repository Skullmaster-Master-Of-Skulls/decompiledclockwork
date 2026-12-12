using System;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001DA RID: 474
	public class EncryptionFormatterCollection : FormatterCollection
	{
		// Token: 0x06000E15 RID: 3605 RVA: 0x0003FAE8 File Offset: 0x0003EAE8
		public EncryptionFormatterCollection()
		{
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#aes128-cbc", typeof(AES128EncryptionFormatter)));
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#aes192-cbc", typeof(AES192EncryptionFormatter)));
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#aes256-cbc", typeof(AES256EncryptionFormatter)));
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#tripledes-cbc", typeof(TripleDESEncryptionFormatter)));
			base.Add(new Formatter("http://www.w3.org/2001/04/xmlenc#rsa-1_5", typeof(RSA15EncryptionFormatter)));
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0003FB7D File Offset: 0x0003EB7D
		protected override void InitializeDefault()
		{
			base.InitializeDefault();
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x0003FB85 File Offset: 0x0003EB85
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}
	}
}
