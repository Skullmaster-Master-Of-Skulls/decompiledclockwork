using System;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000194 RID: 404
	public class SecureConversationEventArgs : EventArgs
	{
		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x0003888E File Offset: 0x0003788E
		public SecurityContextToken SecurityContextToken
		{
			get
			{
				return this.securityContextToken;
			}
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00038896 File Offset: 0x00037896
		public SecureConversationEventArgs(SecurityContextToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			this.securityContextToken = token;
		}

		// Token: 0x040007C3 RID: 1987
		private SecurityContextToken securityContextToken;
	}
}
