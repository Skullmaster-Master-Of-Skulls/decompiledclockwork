using System;

namespace Telerik.Web.UI.Editor
{
	/// <summary>
	/// Specifies which of the paths property to be set
	/// </summary>
	// Token: 0x02000B44 RID: 2884
	[Flags]
	public enum EditorFileOptions
	{
		/// <summary>
		/// Specifies that the ViewPaths FileBrowser's dialog property should be set
		/// </summary>
		// Token: 0x04001D3A RID: 7482
		Browse = 1,
		/// <summary>
		/// Specifies that the DeletePaths FileBrowser's dialog property should be set
		/// </summary>
		// Token: 0x04001D3B RID: 7483
		Delete = 2,
		/// <summary>
		/// Specifies that the UploadPaths FileBrowser's dialog property should be set
		/// </summary>
		// Token: 0x04001D3C RID: 7484
		Upload = 4,
		/// <summary>
		/// Specifies that all FileBrowser's paths dialog property should be set
		/// </summary>
		// Token: 0x04001D3D RID: 7485
		All = 7
	}
}
