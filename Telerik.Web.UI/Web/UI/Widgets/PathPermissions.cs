using System;

namespace Telerik.Web.UI.Widgets
{
	/// <summary>
	/// Represents the actions which will be allowed on the FileBrowserItem.
	/// </summary>
	/// <remarks>
	/// <p>
	/// If you want to specify multiple permissions, use the following syntax:
	/// </p>
	/// <pre>
	/// Dim permissions As PathPermissions = PathPermissions.Read Or PathPermissions.Upload Or PathPermissions.Delete
	/// </pre>
	/// </remarks>
	// Token: 0x02001333 RID: 4915
	[Flags]
	public enum PathPermissions
	{
		/// <summary>
		/// The default permission. The FileBrowserItem can only be displayed.
		/// </summary>
		// Token: 0x040036B9 RID: 14009
		Read = 1,
		/// <summary>
		/// Used for DirectoryItems. If enabled, the Upload tab of the dialog will be enabled when
		/// the DirectoryItem is opened.
		/// </summary>
		// Token: 0x040036BA RID: 14010
		Upload = 2,
		/// <summary>
		/// If enabled, the DirectoryItem or the FileItem can be deleted.
		/// </summary>
		// Token: 0x040036BB RID: 14011
		Delete = 4
	}
}
