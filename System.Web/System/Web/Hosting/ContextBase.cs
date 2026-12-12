using System;
using System.Runtime.Remoting.Messaging;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	// Token: 0x020007A8 RID: 1960
	internal class ContextBase
	{
		// Token: 0x17001B1F RID: 6943
		// (get) Token: 0x06005D10 RID: 23824 RVA: 0x00142B24 File Offset: 0x00140D24
		// (set) Token: 0x06005D11 RID: 23825 RVA: 0x00142B2B File Offset: 0x00140D2B
		internal static object Current
		{
			get
			{
				return CallContext.HostContext;
			}
			[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
			set
			{
				CallContext.HostContext = value;
			}
		}

		// Token: 0x06005D12 RID: 23826 RVA: 0x00142B34 File Offset: 0x00140D34
		internal static object SwitchContext(object newContext)
		{
			object hostContext = CallContext.HostContext;
			if (hostContext != newContext)
			{
				CallContext.HostContext = newContext;
			}
			return hostContext;
		}
	}
}
