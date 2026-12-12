using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents an <see cref="T:Telerik.Web.UI.OrgChartNodeDataBoundEventArguments">OrgChartNodeDataBoundEventArguments</see> in the <see cref="T:Telerik.Web.UI.RadOrgChart">RadOrgChart</see> control.
	/// </summary>
	/// <remarks>
	/// OrgChartNodeDataBoundEventArguments is an event argument of the OnNodeDataBound event handler.
	/// </remarks>
	// Token: 0x02000BF3 RID: 3059
	public class OrgChartNodeDataBoundEventArguments : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.OrgChartNodeDataBoundEventArguments">OrgChartNodeDataBoundEventArguments</see> class.
		/// </summary>
		/// <param name="node">The <see cref="T:Telerik.Web.UI.OrgChartNode">OrgChartNode</see> which is bound.</param>
		// Token: 0x0600748B RID: 29835 RVA: 0x001B2CD3 File Offset: 0x001B0ED3
		public OrgChartNodeDataBoundEventArguments(OrgChartNode node)
		{
			this._node = node;
		}

		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.OrgChartNode">OrgChartNode</see> which is created from a data source.
		/// </summary>
		/// <remarks>
		/// It is added to OrgChartNodeCollection and all of its OrgChartGroupItems are binded and inserted in its GroupItems collection.
		/// </remarks>
		// Token: 0x170025FD RID: 9725
		// (get) Token: 0x0600748C RID: 29836 RVA: 0x001B2CE2 File Offset: 0x001B0EE2
		public OrgChartNode Node
		{
			get
			{
				return this._node;
			}
		}

		// Token: 0x04001FBB RID: 8123
		private OrgChartNode _node;
	}
}
