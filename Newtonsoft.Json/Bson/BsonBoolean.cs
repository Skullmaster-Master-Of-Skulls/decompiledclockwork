using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000FE RID: 254
	internal class BsonBoolean : BsonValue
	{
		// Token: 0x06000D48 RID: 3400 RVA: 0x00035510 File Offset: 0x00033710
		private BsonBoolean(bool value)
			: base(value, BsonType.Boolean)
		{
		}

		// Token: 0x04000406 RID: 1030
		public static readonly BsonBoolean False = new BsonBoolean(false);

		// Token: 0x04000407 RID: 1031
		public static readonly BsonBoolean True = new BsonBoolean(true);
	}
}
