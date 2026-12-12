using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the events of the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
	/// </summary>
	// Token: 0x02001AE2 RID: 6882
	public class RadToolBarEventArgs : EventArgs
	{
		/// <summary>
		///    Gets the referenced item in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control when the
		/// 	event is raised.
		/// </summary>
		/// <value>
		///     The referenced item in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control when the event is raised.
		/// </value>
		/// <remarks>
		///     Use this property to programmatically access the item referenced in the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control when the event is raised.
		/// </remarks>
		// Token: 0x17005126 RID: 20774
		// (get) Token: 0x06010AD4 RID: 68308 RVA: 0x003B75FF File Offset: 0x003B57FF
		public RadToolBarItem Item
		{
			get
			{
				return this._item;
			}
		}

		/// <summary>
		///     Initializes a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadToolBarEventArgs">RadToolBarEventArgs</see> class.
		/// </summary>
		/// <param name="item">
		///     A <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> which represents an item in the
		///     <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
		/// </param>
		// Token: 0x06010AD5 RID: 68309 RVA: 0x003B7607 File Offset: 0x003B5807
		public RadToolBarEventArgs(RadToolBarItem item)
		{
			this._item = item;
		}

		// Token: 0x04004A66 RID: 19046
		private RadToolBarItem _item;
	}
}
