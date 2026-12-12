using System;

namespace Telerik.Web.UI
{
	/// <example>
	/// This example shows how to set event handler for OnGroupItemDataBound  event.
	/// </example>
	/// <code lang="C#">
	/// protected void Page_Load(object sender, EventArgs e)
	/// {
	///     RadOrgChart1.GroupItemDataBound += new OrgChartGroupItemDataBoundEventHandler(RadOrgChart1_GroupItemDataBound);
	/// }
	///
	/// void RadOrgChart1_GroupItemDataBound(object sender, OrgChartGroupItemDataBoundEventArguments e)
	/// {
	///     e.Item.RenderedFields.Add(new OrgChartRenderedField() { Text = "SampleFieldText" });
	/// }
	/// </code>
	/// <code lang="VB">
	/// Protected Sub RadOrgChart2_GroupItemDataBound(sender As Object, e As Telerik.Web.UI.OrgChartGroupItemDataBoundEventArguments) Handles RadOrgChart1.GroupItemDataBound
	///     e.Item.RenderedFields.Add(New OrgChartRenderedField() With {.Text = "SampleFieldText"})
	/// End Sub
	/// </code>
	// Token: 0x02000BF7 RID: 3063
	// (Invoke) Token: 0x06007499 RID: 29849
	public delegate void OrgChartGroupItemDataBoundEventHandler(object sender, OrgChartGroupItemDataBoundEventArguments e);
}
