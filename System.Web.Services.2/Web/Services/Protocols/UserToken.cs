using System;
using System.Threading;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000CA RID: 202
	internal class UserToken
	{
		// Token: 0x06000715 RID: 1813 RVA: 0x000372D9 File Offset: 0x000354D9
		internal UserToken(SendOrPostCallback callback, object userState)
		{
			this.callback = callback;
			this.userState = userState;
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x000372EF File Offset: 0x000354EF
		internal SendOrPostCallback Callback
		{
			get
			{
				return this.callback;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x000372F7 File Offset: 0x000354F7
		internal object UserState
		{
			get
			{
				return this.userState;
			}
		}

		// Token: 0x040004CF RID: 1231
		private SendOrPostCallback callback;

		// Token: 0x040004D0 RID: 1232
		private object userState;
	}
}
