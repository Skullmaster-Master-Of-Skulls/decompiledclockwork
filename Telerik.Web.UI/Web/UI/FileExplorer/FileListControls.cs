using System;

namespace Telerik.Web.UI.FileExplorer
{
	/// <summary>
	/// Enumeration depicting the file list controls that the file explorer can use on the client-side
	/// </summary>
	// Token: 0x02000B5C RID: 2908
	[Flags]
	public enum FileListControls
	{
		/// <summary>
		/// Grid file list controls shows the files in a grid. It resembles the details view of the Windows Explorer
		/// </summary>
		// Token: 0x04001DBB RID: 7611
		Grid = 1,
		/// <summary>
		/// Shows the files using the List view control. By default this is associated with the thumbnail view. It resembles the icons view in Windows explorer
		/// </summary>
		// Token: 0x04001DBC RID: 7612
		Thumbnails = 2,
		/// <summary>
		/// All file list controls will be available on the client-side
		/// </summary>
		// Token: 0x04001DBD RID: 7613
		All = 65535
	}
}
