using System;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000222 RID: 546
	public interface IMutableSecurityToken
	{
		// Token: 0x06000FA8 RID: 4008
		void Mutate();

		// Token: 0x06000FA9 RID: 4009
		IMutableSecurityToken Clone();
	}
}
