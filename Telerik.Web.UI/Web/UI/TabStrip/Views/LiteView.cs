using System;

namespace Telerik.Web.UI.TabStrip.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x020008F0 RID: 2288
	[ViewDescriptor(typeof(RadTabStrip), "Telerik.Web.UI.TabStrip.Views.LiteView.js", RenderMode.Lightweight)]
	[ClientScriptResource(null, "Telerik.Web.UI.TabStrip.Views.LiteView.js")]
	public static class LiteView
	{
		// Token: 0x04001525 RID: 5413
		public const string ResourceName = "Telerik.Web.UI.TabStrip.Views.LiteView.js";
	}
}
