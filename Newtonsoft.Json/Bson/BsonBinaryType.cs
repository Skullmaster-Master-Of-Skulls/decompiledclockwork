using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x020000F5 RID: 245
	internal enum BsonBinaryType : byte
	{
		// Token: 0x040003E2 RID: 994
		Binary,
		// Token: 0x040003E3 RID: 995
		Function,
		// Token: 0x040003E4 RID: 996
		[Obsolete("This type has been deprecated in the BSON specification. Use Binary instead.")]
		BinaryOld,
		// Token: 0x040003E5 RID: 997
		[Obsolete("This type has been deprecated in the BSON specification. Use Uuid instead.")]
		UuidOld,
		// Token: 0x040003E6 RID: 998
		Uuid,
		// Token: 0x040003E7 RID: 999
		Md5,
		// Token: 0x040003E8 RID: 1000
		UserDefined = 128
	}
}
