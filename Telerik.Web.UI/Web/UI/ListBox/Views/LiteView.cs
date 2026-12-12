using System;

namespace Telerik.Web.UI.ListBox.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x0200057F RID: 1407
	[ViewDescriptor(typeof(RadListBox), "Telerik.Web.UI.ListBox.Views.LiteView.js", RenderMode.Lightweight)]
	[ClientScriptResource(null, "Telerik.Web.UI.ListBox.Views.LiteView.js", LoadOrder = 5)]
	public static class LiteView
	{
		// Token: 0x04000DDC RID: 3548
		public const string ViewResourceName = "Telerik.Web.UI.ListBox.Views.LiteView.js";
	}
}
