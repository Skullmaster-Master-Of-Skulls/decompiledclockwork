using System;

namespace Telerik.Web.UI
{
	/// <example>
	/// This example shows how to set event handler for OnNodeDataBound event.
	/// </example>
	///             <code lang="C#">
	/// protected void Page_Load(object sender, EventArgs e)
	/// {
	///     RadOrgChart1.NodeDataBound += new OrgChartNodeDataBoundEventHandler(RadOrgChart1_NodeDataBound);
	/// }
	///
	/// void RadOrgChart1_NodeDataBound(object sender, OrgChartNodeDataBoundEventArguments e)
	/// {
	///     e.Node.RenderedFields.Add(new OrgChartRenderedField() { Text = "SampleFieldText" });
	/// }
	/// </code>
	/// <code lang="VB">
	/// Protected Sub RadOrgChart2_NodeDataBound(sender As Object, e As Telerik.Web.UI.OrgChartNodeDataBoundEventArguments) Handles RadOrgChart1.NodeDataBound
	///     e.Node.RenderedFields.Add(New OrgChartRenderedField() With {.Text = "SampleFieldText"})
	/// End Sub
	/// </code>
	// Token: 0x02000BF6 RID: 3062
	// (Invoke) Token: 0x06007495 RID: 29845
	public delegate void OrgChartNodeDataBoundEventHandler(object sender, OrgChartNodeDataBoundEventArguments e);
}
