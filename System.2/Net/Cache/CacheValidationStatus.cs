using System;

namespace System.Net.Cache
{
	// Token: 0x02000317 RID: 791
	internal enum CacheValidationStatus
	{
		// Token: 0x04001B5F RID: 7007
		DoNotUseCache,
		// Token: 0x04001B60 RID: 7008
		Fail,
		// Token: 0x04001B61 RID: 7009
		DoNotTakeFromCache,
		// Token: 0x04001B62 RID: 7010
		RetryResponseFromCache,
		// Token: 0x04001B63 RID: 7011
		RetryResponseFromServer,
		// Token: 0x04001B64 RID: 7012
		ReturnCachedResponse,
		// Token: 0x04001B65 RID: 7013
		CombineCachedAndServerResponse,
		// Token: 0x04001B66 RID: 7014
		CacheResponse,
		// Token: 0x04001B67 RID: 7015
		UpdateResponseInformation,
		// Token: 0x04001B68 RID: 7016
		RemoveFromCache,
		// Token: 0x04001B69 RID: 7017
		DoNotUpdateCache,
		// Token: 0x04001B6A RID: 7018
		Continue
	}
}
