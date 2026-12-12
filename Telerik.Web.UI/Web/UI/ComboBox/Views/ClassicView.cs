using System;

namespace Telerik.Web.UI.ComboBox.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x0200013A RID: 314
	[ClientScriptResource(null, "Telerik.Web.UI.ComboBox.Views.ClassicView.js")]
	[ViewDescriptor(typeof(RadComboBox), "Telerik.Web.UI.ComboBox.Views.ClassicView.js", RenderMode.Classic)]
	public static class ClassicView
	{
		// Token: 0x04000320 RID: 800
		public const string ResourceName = "Telerik.Web.UI.ComboBox.Views.ClassicView.js";
	}
}
