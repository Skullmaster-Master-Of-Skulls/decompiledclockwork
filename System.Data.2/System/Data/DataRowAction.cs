using System;

namespace System.Data
{
	/// <summary>Describes an action performed on a <see cref="T:System.Data.DataRow" />.</summary>
	// Token: 0x020000BF RID: 191
	[Flags]
	public enum DataRowAction
	{
		/// <summary>The row has not changed.</summary>
		// Token: 0x0400035B RID: 859
		Nothing = 0,
		/// <summary>The row was deleted from the table.</summary>
		// Token: 0x0400035C RID: 860
		Delete = 1,
		/// <summary>The row has changed.</summary>
		// Token: 0x0400035D RID: 861
		Change = 2,
		/// <summary>The most recent change to the row has been rolled back.</summary>
		// Token: 0x0400035E RID: 862
		Rollback = 4,
		/// <summary>The changes to the row have been committed.</summary>
		// Token: 0x0400035F RID: 863
		Commit = 8,
		/// <summary>The row has been added to the table.</summary>
		// Token: 0x04000360 RID: 864
		Add = 16,
		/// <summary>The original version of the row has been changed.</summary>
		// Token: 0x04000361 RID: 865
		ChangeOriginal = 32,
		/// <summary>The original and the current versions of the row have been changed.</summary>
		// Token: 0x04000362 RID: 866
		ChangeCurrentAndOriginal = 64
	}
}
