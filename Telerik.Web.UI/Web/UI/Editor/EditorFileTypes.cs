using System;

namespace Telerik.Web.UI.Editor
{
	/// <summary>
	/// Specifies a FileBrowser dialog
	/// </summary>
	// Token: 0x02000B45 RID: 2885
	[Flags]
	public enum EditorFileTypes
	{
		/// <summary>
		/// ImageManager
		/// </summary>
		// Token: 0x04001D3F RID: 7487
		Images = 1,
		/// <summary>
		/// FlashManager
		/// </summary>
		// Token: 0x04001D40 RID: 7488
		Flash = 2,
		/// <summary>
		/// MediaManager
		/// </summary>
		// Token: 0x04001D41 RID: 7489
		Media = 4,
		/// <summary>
		/// TemplateManager
		/// </summary>
		// Token: 0x04001D42 RID: 7490
		Template = 8,
		/// <summary>
		/// DocumentManager
		/// </summary>
		// Token: 0x04001D43 RID: 7491
		Documents = 16,
		/// <summary>
		/// SilverlightManager
		/// </summary>
		// Token: 0x04001D44 RID: 7492
		Silverlight = 32,
		/// <summary>
		/// All FileBrowser dialogs
		/// </summary>
		// Token: 0x04001D45 RID: 7493
		All = 63
	}
}
