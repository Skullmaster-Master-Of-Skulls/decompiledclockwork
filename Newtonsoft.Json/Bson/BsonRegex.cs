using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000101 RID: 257
	internal class BsonRegex : BsonToken
	{
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x00035583 File Offset: 0x00033783
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x0003558B File Offset: 0x0003378B
		public BsonString Pattern { get; set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x00035594 File Offset: 0x00033794
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x0003559C File Offset: 0x0003379C
		public BsonString Options { get; set; }

		// Token: 0x06000D55 RID: 3413 RVA: 0x000355A5 File Offset: 0x000337A5
		public BsonRegex(string pattern, string options)
		{
			this.Pattern = new BsonString(pattern, false);
			this.Options = new BsonString(options, false);
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x000355C7 File Offset: 0x000337C7
		public override BsonType Type
		{
			get
			{
				return BsonType.Regex;
			}
		}
	}
}
