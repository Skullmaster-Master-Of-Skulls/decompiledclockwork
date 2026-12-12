using System;

namespace Telerik.Web.UI.CloudUpload.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x020000CD RID: 205
	[ViewDescriptor(typeof(RadCloudUpload), "Telerik.Web.UI.CloudUpload.Views.LiteView.js", RenderMode.Lightweight)]
	[ClientScriptResource(null, "Telerik.Web.UI.CloudUpload.Views.LiteView.js", LoadOrder = 3)]
	public static class LiteView
	{
		// Token: 0x040001E0 RID: 480
		public const string ViewResourceName = "Telerik.Web.UI.CloudUpload.Views.LiteView.js";
	}
}
