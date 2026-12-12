using System;

namespace System.Data
{
	/// <summary>Controls how the values from the data source will be applied to existing rows when using the <see cref="Overload:System.Data.DataTable.Load" /> or <see cref="Overload:System.Data.DataSet.Load" /> method.</summary>
	// Token: 0x0200010D RID: 269
	public enum LoadOption
	{
		/// <summary>The incoming values for this row will be written to both the current value and the original value versions of the data for each column.</summary>
		// Token: 0x0400057D RID: 1405
		OverwriteChanges = 1,
		/// <summary>The incoming values for this row will be written to the original value version of each column. The current version of the data in each column will not be changed.  This is the default.</summary>
		// Token: 0x0400057E RID: 1406
		PreserveChanges,
		/// <summary>The incoming values for this row will be written to the current version of each column. The original version of each column's data will not be changed.</summary>
		// Token: 0x0400057F RID: 1407
		Upsert
	}
}
