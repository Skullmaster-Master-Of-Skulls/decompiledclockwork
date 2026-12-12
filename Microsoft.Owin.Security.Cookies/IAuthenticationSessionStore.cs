using System;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security.Cookies
{
	// Token: 0x02000014 RID: 20
	public interface IAuthenticationSessionStore
	{
		// Token: 0x0600007C RID: 124
		Task<string> StoreAsync(AuthenticationTicket ticket);

		// Token: 0x0600007D RID: 125
		Task RenewAsync(string key, AuthenticationTicket ticket);

		// Token: 0x0600007E RID: 126
		Task<AuthenticationTicket> RetrieveAsync(string key);

		// Token: 0x0600007F RID: 127
		Task RemoveAsync(string key);
	}
}
