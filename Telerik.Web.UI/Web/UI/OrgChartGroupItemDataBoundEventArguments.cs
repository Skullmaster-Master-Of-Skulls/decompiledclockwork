using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents an <see cref="T:Telerik.Web.UI.OrgChartGroupItemDataBoundEventArguments">OrgChartGroupItemDataBoundEventArguments</see> in the <see cref="T:Telerik.Web.UI.RadOrgChart">RadOrgChart</see> control.
	/// </summary>
	/// <remarks>
	/// OrgChartGroupItemDataBoundEventArguments is an event argument of the OnGroupItemDataBound event handler.
	/// </remarks>
	// Token: 0x02000BF1 RID: 3057
	public class OrgChartGroupItemDataBoundEventArguments : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.OrgChartGroupItemDataBoundEventArguments">OrgChartGroupItemDataBoundEventArguments</see> class.
		/// </summary>
		/// <param name="item">
		/// The <see cref="T:Telerik.Web.UI.OrgChartGroupItem">OrgChartGroupItem</see> which is bound.
		/// </param>
		// Token: 0x06007486 RID: 29830 RVA: 0x001B2C96 File Offset: 0x001B0E96
		public OrgChartGroupItemDataBoundEventArguments(OrgChartGroupItem item)
		{
			this._item = item;
		}

		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.OrgChartGroupItem">OrgChartGroupItem</see> which is created from a data source.
		/// </summary>
		/// <remarks>
		///  The item is added to it's <see cref="T:Telerik.Web.UI.OrgChartNode">parent-node's</see> <see cref="T:Telerik.Web.UI.OrgChartGroupItemCollection">GroupItems Collection</see>.
		/// </remarks>
		// Token: 0x170025FA RID: 9722
		// (get) Token: 0x06007487 RID: 29831 RVA: 0x001B2CA5 File Offset: 0x001B0EA5
		public OrgChartGroupItem Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x04001FB8 RID: 8120
		private OrgChartGroupItem _item;
	}
}
