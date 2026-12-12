using System;

namespace Telerik.Web.UI.PanelBar.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x02000652 RID: 1618
	[ViewDescriptor(typeof(RadPanelBar), "Telerik.Web.UI.PanelBar.Views.ClassicView.js", RenderMode.Classic)]
	[ClientScriptResource(null, "Telerik.Web.UI.PanelBar.Views.ClassicView.js", LoadOrder = 7)]
	public static class ClassicView
	{
		// Token: 0x0400101A RID: 4122
		public const string ViewResourceName = "Telerik.Web.UI.PanelBar.Views.ClassicView.js";
	}
}
