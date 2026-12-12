using System;
using System.Web.SessionState;

namespace System.Web.Services.Protocols
{
	// Token: 0x02000126 RID: 294
	internal class SyncSessionHandler : SyncSessionlessHandler, IRequiresSessionState
	{
		// Token: 0x060009FA RID: 2554 RVA: 0x00045082 File Offset: 0x00043282
		internal SyncSessionHandler(ServerProtocol protocol)
			: base(protocol)
		{
		}
	}
}
