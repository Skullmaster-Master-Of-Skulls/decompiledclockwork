using System;

namespace System.Data.Services.Client
{
	/// <summary>Determines whether the client requests that the data service return inserted or updated entity data as an entry in the response message.</summary>
	// Token: 0x0200005C RID: 92
	public enum DataServiceResponsePreference
	{
		/// <summary>default option, no Prefer header is sent.</summary>
		// Token: 0x0400027A RID: 634
		None,
		/// <summary>Prefer header with value return-content is sent with all PUT/MERGE/POST requests to entities.</summary>
		// Token: 0x0400027B RID: 635
		IncludeContent,
		/// <summary>Prefer header with value return-no-content is sent with all PUT/MERGE/POST requests to entities.</summary>
		// Token: 0x0400027C RID: 636
		NoContent
	}
}
