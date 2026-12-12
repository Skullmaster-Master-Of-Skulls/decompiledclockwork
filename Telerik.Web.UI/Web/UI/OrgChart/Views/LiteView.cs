using System;

namespace Telerik.Web.UI.OrgChart.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x02000638 RID: 1592
	[ViewDescriptor(typeof(RadOrgChart), "Telerik.Web.UI.OrgChart.Views.LiteView.js", RenderMode.Lightweight, LoadOrder = 0)]
	public static class LiteView
	{
		// Token: 0x04000F7B RID: 3963
		public const string ViewResourceName = "Telerik.Web.UI.OrgChart.Views.LiteView.js";
	}
}
