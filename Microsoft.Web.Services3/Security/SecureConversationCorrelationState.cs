using System;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000193 RID: 403
	public class SecureConversationCorrelationState : SerializableTokenWrapper<SecurityContextToken>
	{
		// Token: 0x06000CB4 RID: 3252 RVA: 0x0003887D File Offset: 0x0003787D
		public SecureConversationCorrelationState()
		{
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00038885 File Offset: 0x00037885
		public SecureConversationCorrelationState(SecurityContextToken token)
			: base(token)
		{
		}
	}
}
