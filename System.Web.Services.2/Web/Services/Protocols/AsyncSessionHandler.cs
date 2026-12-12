using System;
using System.Web.SessionState;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000128 RID: 296
	internal class AsyncSessionHandler : AsyncSessionlessHandler, IRequiresSessionState
	{
		// Token: 0x060009FE RID: 2558 RVA: 0x00045144 File Offset: 0x00043344
		internal AsyncSessionHandler(ServerProtocol protocol)
			: base(protocol)
		{
		}
	}
}
