using System;

namespace System.Web.UI
{
	/// <summary>Specifies a data operation performed by a data source control.</summary>
	// Token: 0x0200027C RID: 636
	public enum DataSourceOperation
	{
		/// <summary>The operation deletes records from a data source.</summary>
		// Token: 0x0400197A RID: 6522
		Delete,
		/// <summary>The operation inserts one or more records into a data source.</summary>
		// Token: 0x0400197B RID: 6523
		Insert,
		/// <summary>The operation retrieves records from a data source.</summary>
		// Token: 0x0400197C RID: 6524
		Select,
		/// <summary>The operation updates records in a data source.</summary>
		// Token: 0x0400197D RID: 6525
		Update,
		/// <summary>The operation retrieves the total number of records for a query from the data source.</summary>
		// Token: 0x0400197E RID: 6526
		SelectCount
	}
}
