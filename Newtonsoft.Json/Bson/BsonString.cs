using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000FF RID: 255
	internal class BsonString : BsonValue
	{
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00035537 File Offset: 0x00033737
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x0003553F File Offset: 0x0003373F
		public int ByteCount { get; set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x00035548 File Offset: 0x00033748
		public bool IncludeLength { get; }

		// Token: 0x06000D4D RID: 3405 RVA: 0x00035550 File Offset: 0x00033750
		public BsonString(object value, bool includeLength)
			: base(value, BsonType.String)
		{
			this.IncludeLength = includeLength;
		}
	}
}
