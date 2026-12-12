using System;

namespace Telerik.Web.UI.Menu.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x020005E4 RID: 1508
	[ViewDescriptor(typeof(RadMenu), "Telerik.Web.UI.Menu.MenuItem.MobileMenuItem.js", RenderMode.Mobile)]
	public static class MobileView
	{
		// Token: 0x04000EC1 RID: 3777
		public const string PrototypeResourceName = "Telerik.Web.UI.Menu.MenuItem.MobileMenuItem.js";
	}
}
