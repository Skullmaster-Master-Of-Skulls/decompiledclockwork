using System;

namespace Telerik.Web.UI.OrgChart.Views
{
	/// <summary>
	/// The view is conditionally loaded from DataBoundControl based on the ViewDescriptor attribute
	/// </summary>
	// Token: 0x02000637 RID: 1591
	[ViewDescriptor(typeof(RadOrgChart), "Telerik.Web.UI.OrgChart.Views.ClassicView.js", RenderMode.Classic, LoadOrder = 0)]
	public static class ClassicView
	{
		// Token: 0x04000F7A RID: 3962
		public const string ViewResourceName = "Telerik.Web.UI.OrgChart.Views.ClassicView.js";
	}
}
