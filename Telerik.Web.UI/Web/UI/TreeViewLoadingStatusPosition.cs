using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies where the loading message is shown when Client-side load on demand is used.
	/// </summary>
	// Token: 0x02001B5F RID: 7007
	public enum TreeViewLoadingStatusPosition
	{
		/// <summary>
		/// If the node text is "Some Text", the text is changed to "(loading ...) Some Text" when child nodes are being loaded (Assuming the LoadingMessage property has been set to "(loading...)";
		/// </summary>
		// Token: 0x04004BEE RID: 19438
		BeforeNodeText,
		/// <summary>
		/// If the node text is "Some Text", the text is changed to "Some Text (loading ...)" when child nodes are being loaded (Assuming the LoadingMessage property has been set to "(loading...)";
		/// </summary>
		// Token: 0x04004BEF RID: 19439
		AfterNodeText,
		/// <summary>
		/// The text is not changed and (loading ...)" when child nodes are being loaded (Assuming the LoadingMessage property has been set to "(loading...)";
		/// </summary>
		// Token: 0x04004BF0 RID: 19440
		BelowNodeText,
		/// <summary>
		/// No loading text is displayed at all.
		/// </summary>
		// Token: 0x04004BF1 RID: 19441
		None
	}
}
