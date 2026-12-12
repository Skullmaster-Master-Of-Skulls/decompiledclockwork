using System;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>
	/// Describes the different "kinds" (classes) of command trees.
	/// </summary>
	// Token: 0x020000E4 RID: 228
	public enum DbCommandTreeKind
	{
		/// <summary>
		/// A query to retrieve data
		/// </summary>
		// Token: 0x040001C8 RID: 456
		Query,
		/// <summary>
		/// Update existing data
		/// </summary>
		// Token: 0x040001C9 RID: 457
		Update,
		/// <summary>
		/// Insert new data
		/// </summary>
		// Token: 0x040001CA RID: 458
		Insert,
		/// <summary>
		/// Deleted existing data
		/// </summary>
		// Token: 0x040001CB RID: 459
		Delete,
		/// <summary>
		/// Call a function
		/// </summary>
		// Token: 0x040001CC RID: 460
		Function
	}
}
