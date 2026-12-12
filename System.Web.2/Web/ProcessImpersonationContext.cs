using System;
using System.Runtime.InteropServices;

namespace System.Web
{
	// Token: 0x020000A6 RID: 166
	internal sealed class ProcessImpersonationContext : ImpersonationContext
	{
		// Token: 0x0600085F RID: 2143 RVA: 0x0002509C File Offset: 0x0002409C
		internal ProcessImpersonationContext()
		{
			base.ImpersonateToken(new HandleRef(this, IntPtr.Zero));
		}
	}
}
