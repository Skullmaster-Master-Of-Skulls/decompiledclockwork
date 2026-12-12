using System;
using System.Threading;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000053 RID: 83
	internal class ThreadTimeoutEntry : TimeoutEntry
	{
		// Token: 0x06000308 RID: 776 RVA: 0x0000BE8A File Offset: 0x0000AE8A
		internal ThreadTimeoutEntry(Thread thread, TimeSpan lifetime)
			: base(lifetime)
		{
			this._thread = thread;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000BE9A File Offset: 0x0000AE9A
		internal override bool Timeout(DateTime now)
		{
			if (now >= base.Expiry)
			{
				this._thread.Abort(new TimeoutException(SR.GetString("WSE832")));
				return true;
			}
			return false;
		}

		// Token: 0x040003D5 RID: 981
		private Thread _thread;
	}
}
