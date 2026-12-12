using System;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001DC RID: 476
	public class SignatureFormatterCollection : FormatterCollection
	{
		// Token: 0x06000E1A RID: 3610 RVA: 0x0003FC3A File Offset: 0x0003EC3A
		public SignatureFormatterCollection()
		{
			base.Add(new Formatter("http://www.w3.org/2000/09/xmldsig#hmac-sha1", typeof(HMACSHA1SignatureFormatter)));
			base.Add(new Formatter("http://www.w3.org/2000/09/xmldsig#rsa-sha1", typeof(RSASHA1SignatureFormatter)));
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x0003FC76 File Offset: 0x0003EC76
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}
	}
}
