using System;

namespace System.Web.Util
{
	// Token: 0x020001D1 RID: 465
	internal interface IPerfCounters
	{
		// Token: 0x06001777 RID: 6007
		void IncrementCounter(AppPerfCounter counter);

		// Token: 0x06001778 RID: 6008
		void IncrementCounter(AppPerfCounter counter, int value);

		// Token: 0x06001779 RID: 6009
		void DecrementCounter(AppPerfCounter counter);

		// Token: 0x0600177A RID: 6010
		void SetCounter(AppPerfCounter counter, int value);
	}
}
