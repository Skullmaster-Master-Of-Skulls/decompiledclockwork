using System;

namespace Telerik.Web.UI.TabStrip.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x020008EF RID: 2287
	[ClientScriptResource(null, "Telerik.Web.UI.TabStrip.Views.ClassicView.js")]
	[ViewDescriptor(typeof(RadTabStrip), "Telerik.Web.UI.TabStrip.Views.ClassicView.js", RenderMode.Classic)]
	public static class ClassicView
	{
		// Token: 0x04001524 RID: 5412
		public const string ResourceName = "Telerik.Web.UI.TabStrip.Views.ClassicView.js";
	}
}
