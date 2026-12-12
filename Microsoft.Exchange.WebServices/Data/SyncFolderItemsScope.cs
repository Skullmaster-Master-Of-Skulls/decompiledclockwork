using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Determines items to be included in a SyncFolderItems response.
	/// </summary>
	// Token: 0x02000247 RID: 583
	public enum SyncFolderItemsScope
	{
		/// <summary>
		/// Include only normal items in the response.
		/// </summary>
		// Token: 0x040011DA RID: 4570
		NormalItems,
		/// <summary>
		/// Include normal and associated items in the response.
		/// </summary>
		// Token: 0x040011DB RID: 4571
		NormalAndAssociatedItems
	}
}
