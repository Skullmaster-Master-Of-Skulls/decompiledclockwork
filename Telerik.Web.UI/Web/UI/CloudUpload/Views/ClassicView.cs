using System;

namespace Telerik.Web.UI.CloudUpload.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x020000CC RID: 204
	[ViewDescriptor(typeof(RadCloudUpload), "Telerik.Web.UI.CloudUpload.Views.ClassicView.js", RenderMode.Classic)]
	[ClientScriptResource(null, "Telerik.Web.UI.CloudUpload.Views.ClassicView.js", LoadOrder = 3)]
	public static class ClassicView
	{
		// Token: 0x040001DF RID: 479
		public const string ViewResourceName = "Telerik.Web.UI.CloudUpload.Views.ClassicView.js";
	}
}
