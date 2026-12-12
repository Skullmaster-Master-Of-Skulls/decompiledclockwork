using System;

namespace Telerik.Web.UI.ComboBox.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x02000138 RID: 312
	[ClientScriptResource(null, "Telerik.Web.UI.ComboBox.Views.LiteView.js")]
	[ViewDescriptor(typeof(RadComboBox), "Telerik.Web.UI.ComboBox.Views.LiteView.js", RenderMode.Lightweight)]
	public static class LiteView
	{
		// Token: 0x0400031E RID: 798
		public const string ResourceName = "Telerik.Web.UI.ComboBox.Views.LiteView.js";
	}
}
