using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the events of the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control.
	/// </summary>
	// Token: 0x02000F11 RID: 3857
	public class RadTabStripEventArgs : EventArgs
	{
		/// <summary>
		///     Initializes a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadTabStripEventArgs">RadTabStripEventArgs</see> class.
		/// </summary>
		/// <param name="tab">
		///     A <see cref="T:Telerik.Web.UI.RadTab">RadTab</see> which represents a tab in the
		///     <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control.
		/// </param>
		// Token: 0x06009243 RID: 37443 RVA: 0x0020F25F File Offset: 0x0020D45F
		public RadTabStripEventArgs(RadTab tab)
		{
			this._tab = tab;
		}

		/// <summary>
		///    Gets the referenced tab in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control when the event is raised.
		/// </summary>
		/// <value>
		///     The referenced tab in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control when the event is raised.
		/// </value>
		/// <remarks>
		///     Use this property to programmatically access the tab referenced in the <see cref="T:Telerik.Web.UI.RadTabStrip">RadTabStrip</see> control when the event is raised.
		/// </remarks>
		// Token: 0x17002E38 RID: 11832
		// (get) Token: 0x06009244 RID: 37444 RVA: 0x0020F26E File Offset: 0x0020D46E
		// (set) Token: 0x06009245 RID: 37445 RVA: 0x0020F276 File Offset: 0x0020D476
		public RadTab Tab
		{
			get
			{
				return this._tab;
			}
			set
			{
				this._tab = value;
			}
		}

		// Token: 0x04002A38 RID: 10808
		private RadTab _tab;
	}
}
