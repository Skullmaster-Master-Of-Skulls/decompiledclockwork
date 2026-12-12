using System;

namespace Telerik.Web.UI.RibbonBar.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x020007D7 RID: 2007
	[ViewDescriptor(typeof(RadRibbonBar), "Telerik.Web.UI.RibbonBar.Views.ClassicView.js", RenderMode.Classic, LoadOrder = 0)]
	public static class ClassicView
	{
		// Token: 0x04001217 RID: 4631
		public const string ViewResourceName = "Telerik.Web.UI.RibbonBar.Views.ClassicView.js";
	}
}
