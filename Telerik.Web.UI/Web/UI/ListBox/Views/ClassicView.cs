using System;

namespace Telerik.Web.UI.ListBox.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x0200057E RID: 1406
	[ViewDescriptor(typeof(RadListBox), "Telerik.Web.UI.ListBox.Views.ClassicView.js", RenderMode.Classic)]
	[ClientScriptResource(null, "Telerik.Web.UI.ListBox.Views.ClassicView.js", LoadOrder = 5)]
	public static class ClassicView
	{
		// Token: 0x04000DDB RID: 3547
		public const string ViewResourceName = "Telerik.Web.UI.ListBox.Views.ClassicView.js";
	}
}
