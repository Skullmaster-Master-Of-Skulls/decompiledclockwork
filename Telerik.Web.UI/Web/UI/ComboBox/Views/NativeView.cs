using System;

namespace Telerik.Web.UI.ComboBox.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x02000139 RID: 313
	[ClientScriptResource(null, "Telerik.Web.UI.ComboBox.Views.NativeView.js")]
	[ViewDescriptor(typeof(RadComboBox), "Telerik.Web.UI.ComboBox.Views.NativeView.js", RenderMode.Native)]
	public static class NativeView
	{
		// Token: 0x0400031F RID: 799
		public const string ResourceName = "Telerik.Web.UI.ComboBox.Views.NativeView.js";
	}
}
