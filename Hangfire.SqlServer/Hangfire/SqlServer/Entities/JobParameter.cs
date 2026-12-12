using System;

namespace Hangfire.SqlServer.Entities
{
	// Token: 0x02000034 RID: 52
	internal class JobParameter
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00009760 File Offset: 0x00007960
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00009768 File Offset: 0x00007968
		public long JobId { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00009774 File Offset: 0x00007974
		// (set) Token: 0x060001AD RID: 429 RVA: 0x0000977C File Offset: 0x0000797C
		public string Name { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00009788 File Offset: 0x00007988
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00009790 File Offset: 0x00007990
		public string Value { get; set; }
	}
}
