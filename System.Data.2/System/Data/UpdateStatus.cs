using System;

namespace System.Data
{
	/// <summary>Specifies the action to take with regard to the current and remaining rows during an <see cref="M:System.Data.Common.DbDataAdapter.Update(System.Data.DataSet)" />.</summary>
	// Token: 0x02000135 RID: 309
	public enum UpdateStatus
	{
		/// <summary>The <see cref="T:System.Data.Common.DataAdapter" /> is to continue proccessing rows.</summary>
		// Token: 0x04000654 RID: 1620
		Continue,
		/// <summary>The event handler reports that the update should be treated as an error.</summary>
		// Token: 0x04000655 RID: 1621
		ErrorsOccurred,
		/// <summary>The current row is not to be updated.</summary>
		// Token: 0x04000656 RID: 1622
		SkipCurrentRow,
		/// <summary>The current row and all remaining rows are not to be updated.</summary>
		// Token: 0x04000657 RID: 1623
		SkipAllRemainingRows
	}
}
