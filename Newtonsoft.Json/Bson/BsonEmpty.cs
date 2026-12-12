using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000FC RID: 252
	internal class BsonEmpty : BsonToken
	{
		// Token: 0x06000D42 RID: 3394 RVA: 0x000354BA File Offset: 0x000336BA
		private BsonEmpty(BsonType type)
		{
			this.Type = type;
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x000354C9 File Offset: 0x000336C9
		public override BsonType Type { get; }

		// Token: 0x04000401 RID: 1025
		public static readonly BsonToken Null = new BsonEmpty(BsonType.Null);

		// Token: 0x04000402 RID: 1026
		public static readonly BsonToken Undefined = new BsonEmpty(BsonType.Undefined);
	}
}
