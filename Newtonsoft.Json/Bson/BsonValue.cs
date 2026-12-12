using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000FD RID: 253
	internal class BsonValue : BsonToken
	{
		// Token: 0x06000D45 RID: 3397 RVA: 0x000354EA File Offset: 0x000336EA
		public BsonValue(object value, BsonType type)
		{
			this._value = value;
			this._type = type;
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x00035500 File Offset: 0x00033700
		public object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00035508 File Offset: 0x00033708
		public override BsonType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x04000404 RID: 1028
		private readonly object _value;

		// Token: 0x04000405 RID: 1029
		private readonly BsonType _type;
	}
}
