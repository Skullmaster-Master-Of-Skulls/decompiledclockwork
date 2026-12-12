using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the scope of a search folder.
	/// </summary>
	// Token: 0x02000237 RID: 567
	public enum SearchFolderTraversal
	{
		/// <summary>
		/// Items belonging to the root folder are retrieved.
		/// </summary>
		// Token: 0x04000FD8 RID: 4056
		Shallow,
		/// <summary>
		/// Items belonging to the root folder and its sub-folders are retrieved.
		/// </summary>
		// Token: 0x04000FD9 RID: 4057
		Deep
	}
}
