using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000100 RID: 256
	internal class BsonBinary : BsonValue
	{
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x00035561 File Offset: 0x00033761
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x00035569 File Offset: 0x00033769
		public BsonBinaryType BinaryType { get; set; }

		// Token: 0x06000D50 RID: 3408 RVA: 0x00035572 File Offset: 0x00033772
		public BsonBinary(byte[] value, BsonBinaryType binaryType)
			: base(value, BsonType.Binary)
		{
			this.BinaryType = binaryType;
		}
	}
}
