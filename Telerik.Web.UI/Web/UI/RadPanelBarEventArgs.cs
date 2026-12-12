using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the events which represents an item in the
	///     <see cref="T:Telerik.Web.UI.RadPanelBar">RadPanelBar</see> control.
	/// </summary>
	// Token: 0x02001B47 RID: 6983
	public class RadPanelBarEventArgs : EventArgs
	{
		/// <summary>
		///     Initializes a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadPanelBarEventArgs">RadPanelBarEventArgs</see> class.
		/// </summary>
		/// <param name="item">
		///     A <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> which represents an item in the
		///     <see cref="T:Telerik.Web.UI.RadPanelBar">RadPanelBar</see> control.
		/// </param>
		// Token: 0x06010E1D RID: 69149 RVA: 0x003BE3F9 File Offset: 0x003BC5F9
		public RadPanelBarEventArgs(RadPanelItem item)
		{
			this.Item = item;
		}

		/// <summary>
		///     Gets the referenced <see cref="T:Telerik.Web.UI.RadPanelItem">RadPanelItem</see> in the
		///     <see cref="T:Telerik.Web.UI.RadMenu">RadPanelBar</see> control when the event is raised.
		/// </summary>
		/// <value>
		///     The referenced item in the <see cref="T:Telerik.Web.UI.RadPanelBar">RadPanelBar</see> control when
		///     the event is raised.
		/// </value>
		/// <remarks>
		///     Use this property to programmatically access the item referenced in the
		///     <see cref="T:Telerik.Web.UI.RadPanelBar">RadPanelBar</see> when the event is raised.
		/// </remarks>
		// Token: 0x17005258 RID: 21080
		// (get) Token: 0x06010E1E RID: 69150 RVA: 0x003BE408 File Offset: 0x003BC608
		// (set) Token: 0x06010E1F RID: 69151 RVA: 0x003BE410 File Offset: 0x003BC610
		public RadPanelItem Item
		{
			get
			{
				return this._item;
			}
			private set
			{
				this._item = value;
			}
		}

		// Token: 0x04004B93 RID: 19347
		private RadPanelItem _item;
	}
}
