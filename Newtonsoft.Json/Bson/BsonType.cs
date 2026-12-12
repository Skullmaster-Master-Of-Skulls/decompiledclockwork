using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000103 RID: 259
	internal enum BsonType : sbyte
	{
		// Token: 0x04000410 RID: 1040
		Number = 1,
		// Token: 0x04000411 RID: 1041
		String,
		// Token: 0x04000412 RID: 1042
		Object,
		// Token: 0x04000413 RID: 1043
		Array,
		// Token: 0x04000414 RID: 1044
		Binary,
		// Token: 0x04000415 RID: 1045
		Undefined,
		// Token: 0x04000416 RID: 1046
		Oid,
		// Token: 0x04000417 RID: 1047
		Boolean,
		// Token: 0x04000418 RID: 1048
		Date,
		// Token: 0x04000419 RID: 1049
		Null,
		// Token: 0x0400041A RID: 1050
		Regex,
		// Token: 0x0400041B RID: 1051
		Reference,
		// Token: 0x0400041C RID: 1052
		Code,
		// Token: 0x0400041D RID: 1053
		Symbol,
		// Token: 0x0400041E RID: 1054
		CodeWScope,
		// Token: 0x0400041F RID: 1055
		Integer,
		// Token: 0x04000420 RID: 1056
		TimeStamp,
		// Token: 0x04000421 RID: 1057
		Long,
		// Token: 0x04000422 RID: 1058
		MinKey = -1,
		// Token: 0x04000423 RID: 1059
		MaxKey = 127
	}
}
