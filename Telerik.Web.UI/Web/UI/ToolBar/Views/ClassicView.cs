using System;

namespace Telerik.Web.UI.ToolBar.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x02000956 RID: 2390
	[ViewDescriptor(typeof(RadToolBar), "Telerik.Web.UI.ToolBar.Views.ClassicView.js", RenderMode.Classic, LoadOrder = 4)]
	public static class ClassicView
	{
		// Token: 0x040015F3 RID: 5619
		public const string ViewResourceName = "Telerik.Web.UI.ToolBar.Views.ClassicView.js";
	}
}
