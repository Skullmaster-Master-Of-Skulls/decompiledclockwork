using System;

namespace System.Web.Hosting
{
	// Token: 0x020007A5 RID: 1957
	internal class LockableAppDomainContext
	{
		// Token: 0x17001B13 RID: 6931
		// (get) Token: 0x06005CBD RID: 23741 RVA: 0x00140712 File Offset: 0x0013E912
		// (set) Token: 0x06005CBE RID: 23742 RVA: 0x0014071A File Offset: 0x0013E91A
		internal HostingEnvironment HostEnv { get; set; }

		// Token: 0x17001B14 RID: 6932
		// (get) Token: 0x06005CBF RID: 23743 RVA: 0x00140723 File Offset: 0x0013E923
		// (set) Token: 0x06005CC0 RID: 23744 RVA: 0x0014072B File Offset: 0x0013E92B
		internal string PreloadContext { get; set; }

		// Token: 0x17001B15 RID: 6933
		// (get) Token: 0x06005CC1 RID: 23745 RVA: 0x00140734 File Offset: 0x0013E934
		// (set) Token: 0x06005CC2 RID: 23746 RVA: 0x0014073C File Offset: 0x0013E93C
		internal bool RetryingPreload { get; set; }

		// Token: 0x06005CC3 RID: 23747 RVA: 0x000030B5 File Offset: 0x000012B5
		internal LockableAppDomainContext()
		{
		}
	}
}
