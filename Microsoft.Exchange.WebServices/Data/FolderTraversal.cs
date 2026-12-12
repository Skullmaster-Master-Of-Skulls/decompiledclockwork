using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the scope of FindFolders operations.
	/// </summary>
	// Token: 0x0200020C RID: 524
	public enum FolderTraversal
	{
		/// <summary>
		/// Only direct sub-folders are retrieved.
		/// </summary>
		// Token: 0x04000E37 RID: 3639
		Shallow,
		/// <summary>
		/// The entire hierarchy of sub-folders is retrieved.
		/// </summary>
		// Token: 0x04000E38 RID: 3640
		Deep,
		/// <summary>
		/// Only soft deleted folders are retrieved.
		/// </summary>
		// Token: 0x04000E39 RID: 3641
		SoftDeleted
	}
}
