using System;

namespace Telerik.Web.UI.PanelBar.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x02000653 RID: 1619
	[ClientScriptResource(null, "Telerik.Web.UI.PanelBar.Views.LiteView.js", LoadOrder = 7)]
	[ViewDescriptor(typeof(RadPanelBar), "Telerik.Web.UI.PanelBar.Views.LiteView.js", RenderMode.Lightweight)]
	public static class LiteView
	{
		// Token: 0x0400101B RID: 4123
		public const string ViewResourceName = "Telerik.Web.UI.PanelBar.Views.LiteView.js";
	}
}
