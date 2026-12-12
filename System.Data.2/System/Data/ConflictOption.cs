using System;

namespace System.Data
{
	/// <summary>Specifies how conflicting changes to the data source will be detected and resolved.</summary>
	// Token: 0x02000098 RID: 152
	public enum ConflictOption
	{
		/// <summary>Update and delete statements will include all searchable columns from the table in the WHERE clause. This is equivalent to specifying <see langword="CompareAllValuesUpdate" /> | <see langword="CompareAllValuesDelete" />.</summary>
		// Token: 0x040002D0 RID: 720
		CompareAllSearchableValues = 1,
		/// <summary>If any Timestamp columns exist in the table, they are used in the WHERE clause for all generated update statements. This is equivalent to specifying <see langword="CompareRowVersionUpdate" /> | <see langword="CompareRowVersionDelete" />.</summary>
		// Token: 0x040002D1 RID: 721
		CompareRowVersion,
		/// <summary>All update and delete statements include only <see cref="P:System.Data.DataTable.PrimaryKey" /> columns in the WHERE clause. If no <see cref="P:System.Data.DataTable.PrimaryKey" /> is defined, all searchable columns are included in the WHERE clause. This is equivalent to <see langword="OverwriteChangesUpdate" /> | <see langword="OverwriteChangesDelete" />.</summary>
		// Token: 0x040002D2 RID: 722
		OverwriteChanges
	}
}
