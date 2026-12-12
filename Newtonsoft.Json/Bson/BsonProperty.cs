using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000102 RID: 258
	internal class BsonProperty
	{
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x000355CB File Offset: 0x000337CB
		// (set) Token: 0x06000D58 RID: 3416 RVA: 0x000355D3 File Offset: 0x000337D3
		public BsonString Name { get; set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x000355DC File Offset: 0x000337DC
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x000355E4 File Offset: 0x000337E4
		public BsonToken Value { get; set; }
	}
}
