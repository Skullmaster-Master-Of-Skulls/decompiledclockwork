using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Determines the way RadTreeList will handle the controls when exporting
	/// </summary>
	// Token: 0x0200122B RID: 4651
	public enum TreeListExportMode
	{
		/// <summary>
		/// The rendered contents will be exported directly.
		/// </summary>
		// Token: 0x04003256 RID: 12886
		DefaultContent,
		/// <summary>
		/// All controls except the images will be removed.
		/// </summary>
		// Token: 0x04003257 RID: 12887
		RemoveControls,
		/// <summary>
		/// All controls that cannot be replaced by simple text will be removed. The rest of them will be converted to plain text.
		/// </summary>
		// Token: 0x04003258 RID: 12888
		ReplaceControls,
		/// <summary>
		/// All controls including images will be removed.
		/// </summary>
		// Token: 0x04003259 RID: 12889
		RemoveAll
	}
}
