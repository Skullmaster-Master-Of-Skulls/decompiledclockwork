using System;
using System.Net.WebSockets;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x02000207 RID: 519
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeWebSocketHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001360 RID: 4960 RVA: 0x00065FB2 File Offset: 0x000641B2
		internal SafeWebSocketHandle()
			: base(true)
		{
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x00065FBB File Offset: 0x000641BB
		protected override bool ReleaseHandle()
		{
			if (this.IsInvalid)
			{
				return true;
			}
			WebSocketProtocolComponent.WebSocketDeleteHandle(this.handle);
			return true;
		}
	}
}
