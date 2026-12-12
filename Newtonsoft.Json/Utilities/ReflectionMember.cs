using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200005B RID: 91
	internal class ReflectionMember
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00017466 File Offset: 0x00015666
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x0001746E File Offset: 0x0001566E
		public Type MemberType { get; set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00017477 File Offset: 0x00015677
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x0001747F File Offset: 0x0001567F
		public Func<object, object> Getter { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00017488 File Offset: 0x00015688
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x00017490 File Offset: 0x00015690
		public Action<object, object> Setter { get; set; }
	}
}
