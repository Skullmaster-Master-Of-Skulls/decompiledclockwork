using System;

namespace Telerik.Web.UI.RibbonBar.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x020007D8 RID: 2008
	[ViewDescriptor(typeof(RadRibbonBar), "Telerik.Web.UI.RibbonBar.Views.LiteView.js", RenderMode.Lightweight, LoadOrder = 0)]
	public static class LiteView
	{
		// Token: 0x04001218 RID: 4632
		public const string ViewResourceName = "Telerik.Web.UI.RibbonBar.Views.LiteView.js";
	}
}
