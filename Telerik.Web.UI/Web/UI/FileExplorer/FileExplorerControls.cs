using System;

namespace Telerik.Web.UI.FileExplorer
{
	/// <summary>
	/// This enumeration lists the available controls in the file explorer and allows customizing the look of the control.
	/// </summary>
	// Token: 0x0200184C RID: 6220
	[Flags]
	public enum FileExplorerControls
	{
		/// <summary>
		/// A treeview, which shows the folders in the file explorer.
		/// </summary>
		// Token: 0x04004580 RID: 17792
		TreeView = 1,
		/// <summary>
		/// A grid, which shows the files/folders in the current file explorer folder
		/// </summary>
		// Token: 0x04004581 RID: 17793
		Grid = 2,
		/// <summary>
		/// A toolbar, which provides shortcuts for the file explorer commands (delete, new folder, back, forward, etc.)
		/// </summary>
		// Token: 0x04004582 RID: 17794
		Toolbar = 4,
		/// <summary>
		/// A textbox, which shows the current selected path in the file explorer
		/// </summary>
		// Token: 0x04004583 RID: 17795
		AddressBox = 8,
		/// <summary>
		/// The grid and treeview context menus, which are shown when the user right clicks inside the controls.
		/// </summary>
		// Token: 0x04004584 RID: 17796
		ContextMenus = 16,
		/// <summary>
		/// The RadListView control to hold the thumbnails view
		/// </summary>
		// Token: 0x04004585 RID: 17797
		ListView = 32,
		/// <summary>
		/// FileList is a the place to show the file list. This could be either Grid, or Thumbnails. Therefore 0x2 + 0x20 = 0x22
		/// </summary>
		// Token: 0x04004586 RID: 17798
		FileList = 34,
		/// <summary>
		/// The default value for the RadFileExplorer control - all controls are shown
		/// </summary>
		// Token: 0x04004587 RID: 17799
		All = 65535
	}
}
