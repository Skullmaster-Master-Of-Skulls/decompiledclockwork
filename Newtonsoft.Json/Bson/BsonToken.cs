using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000F9 RID: 249
	internal abstract class BsonToken
	{
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000D32 RID: 3378
		public abstract BsonType Type { get; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x000353EE File Offset: 0x000335EE
		// (set) Token: 0x06000D34 RID: 3380 RVA: 0x000353F6 File Offset: 0x000335F6
		public BsonToken Parent { get; set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x000353FF File Offset: 0x000335FF
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x00035407 File Offset: 0x00033607
		public int CalculatedSize { get; set; }
	}
}
