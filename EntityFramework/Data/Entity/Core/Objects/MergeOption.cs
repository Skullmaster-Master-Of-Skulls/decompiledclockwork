using System;

namespace System.Data.Entity.Core.Objects
{
	/// <summary>
	/// The different ways that new objects loaded from the database can be merged with existing objects already in memory.
	/// </summary>
	// Token: 0x0200059D RID: 1437
	public enum MergeOption
	{
		/// <summary>
		/// Will only append new (top level-unique) rows.  This is the default behavior.
		/// </summary>
		// Token: 0x040015A5 RID: 5541
		AppendOnly,
		/// <summary>
		/// Same behavior as LoadOption.OverwriteChanges.
		/// </summary>
		// Token: 0x040015A6 RID: 5542
		OverwriteChanges,
		/// <summary>
		/// Same behavior as LoadOption.PreserveChanges.
		/// </summary>
		// Token: 0x040015A7 RID: 5543
		PreserveChanges,
		/// <summary>
		/// Will not modify cache.
		/// </summary>
		// Token: 0x040015A8 RID: 5544
		NoTracking
	}
}
