using System;

namespace Telerik.Web.UI.FileExplorer
{
	/// <summary>
	/// This enumeration lists the possible FileExplorer control operation modes. 
	/// </summary>
	// Token: 0x0200184D RID: 6221
	public enum FileExplorerMode
	{
		/// <summary>
		/// The Default mode renders all controls in the FileExplorer (tree, grid, toolbar, etc.)
		/// </summary>
		// Token: 0x04004589 RID: 17801
		Default = 1,
		/// <summary>
		/// The FileTree mode renders both files and folders in the tree and removes the grid control.
		/// </summary>
		// Token: 0x0400458A RID: 17802
		FileTree,
		/// <summary>
		/// Replaces the grid from the default configuration with a listView, displaying the items as thumbnails
		/// </summary>
		// Token: 0x0400458B RID: 17803
		Thumbnails
	}
}
