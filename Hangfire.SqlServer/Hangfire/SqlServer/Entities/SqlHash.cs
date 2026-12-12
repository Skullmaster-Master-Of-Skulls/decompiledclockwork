using System;

namespace Hangfire.SqlServer.Entities
{
	// Token: 0x02000033 RID: 51
	internal class SqlHash
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00009708 File Offset: 0x00007908
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00009710 File Offset: 0x00007910
		public string Key { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000971C File Offset: 0x0000791C
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00009724 File Offset: 0x00007924
		public string Field { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00009730 File Offset: 0x00007930
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00009738 File Offset: 0x00007938
		public string Value { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00009744 File Offset: 0x00007944
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000974C File Offset: 0x0000794C
		public DateTime? ExpireAt { get; set; }
	}
}
