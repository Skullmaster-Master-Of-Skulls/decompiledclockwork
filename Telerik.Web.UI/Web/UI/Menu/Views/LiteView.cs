using System;

namespace Telerik.Web.UI.Menu.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x020005E3 RID: 1507
	[ViewDescriptor(typeof(RadMenu), "Telerik.Web.UI.Menu.MenuItem.RadMenuItem.js", RenderMode.Lightweight, LoadOrder = 0)]
	[ViewDescriptor(typeof(RadMenu), "Telerik.Web.UI.Menu.Views.LiteView.js", RenderMode.Lightweight, LoadOrder = 1)]
	public static class LiteView
	{
		// Token: 0x04000EBF RID: 3775
		public const string PrototypeResourceName = "Telerik.Web.UI.Menu.MenuItem.RadMenuItem.js";

		// Token: 0x04000EC0 RID: 3776
		public const string ViewResourceName = "Telerik.Web.UI.Menu.Views.LiteView.js";
	}
}
