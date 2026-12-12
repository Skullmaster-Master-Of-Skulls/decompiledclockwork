using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000053 RID: 83
	internal static class JsonTokenUtils
	{
		// Token: 0x06000527 RID: 1319 RVA: 0x00016B41 File Offset: 0x00014D41
		internal static bool IsEndToken(JsonToken token)
		{
			return token - JsonToken.EndObject <= 2;
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00016B4D File Offset: 0x00014D4D
		internal static bool IsStartToken(JsonToken token)
		{
			return token - JsonToken.StartObject <= 2;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00016B58 File Offset: 0x00014D58
		internal static bool IsPrimitiveToken(JsonToken token)
		{
			return token - JsonToken.Integer <= 5 || token - JsonToken.Date <= 1;
		}
	}
}
