using System;

namespace System.Data.SqlClient
{
	/// <summary>Specifies how rows of data are sorted.</summary>
	// Token: 0x02000232 RID: 562
	public enum SortOrder
	{
		/// <summary>The default. No sort order is specified.</summary>
		// Token: 0x0400152E RID: 5422
		Unspecified = -1,
		/// <summary>Rows are sorted in ascending order.</summary>
		// Token: 0x0400152F RID: 5423
		Ascending,
		/// <summary>Rows are sorted in descending order.</summary>
		// Token: 0x04001530 RID: 5424
		Descending
	}
}
