using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000113 RID: 275
	public interface ISecureConversationEvents
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000911 RID: 2321
		// (remove) Token: 0x06000912 RID: 2322
		event EventHandler<SecureConversationEventArgs> SecureConversationCreated;
	}
}
