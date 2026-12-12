using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadToolBar.ButtonDataBound">ButtonDataBound</see> event
	/// of the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
	/// </summary>
	// Token: 0x02001AE0 RID: 6880
	public class RadToolBarButtonEventArgs : EventArgs
	{
		/// <summary>
		///    Gets the referenced button in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control when the
		/// 	<see cref="E:Telerik.Web.UI.RadToolBar.ButtonDataBound">ButtonDataBound</see> event is raised.
		/// </summary>
		/// <value>
		///     The referenced button in the <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control when the
		/// 	<see cref="E:Telerik.Web.UI.RadToolBar.ButtonDataBound">ButtonDataBound</see> event is raised.
		/// </value>
		/// <remarks>
		///     Use this property to programmatically access the button referenced in the
		/// 	<see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control when the
		/// 	<see cref="E:Telerik.Web.UI.RadToolBar.ButtonDataBound">ButtonDataBound</see> event is raised.
		/// </remarks>
		// Token: 0x17005125 RID: 20773
		// (get) Token: 0x06010ACE RID: 68302 RVA: 0x003B75E8 File Offset: 0x003B57E8
		public RadToolBarButton Button
		{
			get
			{
				return this._button;
			}
		}

		/// <summary>
		///     Initializes a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadToolBarButtonEventArgs">RadToolBarButtonEventArgs</see> class.
		/// </summary>
		/// <param name="button">
		///     A <see cref="T:Telerik.Web.UI.RadToolBarItem">RadToolBarItem</see> which represents a button in the
		///     <see cref="T:Telerik.Web.UI.RadToolBar">RadToolBar</see> control.
		/// </param>
		// Token: 0x06010ACF RID: 68303 RVA: 0x003B75F0 File Offset: 0x003B57F0
		public RadToolBarButtonEventArgs(RadToolBarButton button)
		{
			this._button = button;
		}

		// Token: 0x04004A65 RID: 19045
		private RadToolBarButton _button;
	}
}
