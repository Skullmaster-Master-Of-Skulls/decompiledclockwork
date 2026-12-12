using System;
using System.Collections.Generic;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001AD RID: 429
	internal class UnattachedTokens
	{
		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x0003E632 File Offset: 0x0003D632
		public IssuedTokenCache Tokens
		{
			get
			{
				return this.tokens;
			}
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x0003E63C File Offset: 0x0003D63C
		public UnattachedTokens(IEnumerable<SecurityToken> tokens)
		{
			if (tokens == null)
			{
				throw new ArgumentNullException("tokens");
			}
			this.tokens = new IssuedTokenCache(4);
			foreach (SecurityToken securityToken in tokens)
			{
				if (securityToken != null)
				{
					this.tokens.Add(securityToken);
				}
			}
		}

		// Token: 0x04000825 RID: 2085
		private IssuedTokenCache tokens;
	}
}
