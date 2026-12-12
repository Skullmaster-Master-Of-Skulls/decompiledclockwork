using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the events of the <see cref="T:Telerik.Web.UI.RadMenu" /> control.
	/// </summary>
	// Token: 0x020011B9 RID: 4537
	public class RadMenuEventArgs : EventArgs
	{
		/// <summary>
		///     Initializes a new instance of the
		///     <see cref="T:Telerik.Web.UI.RadMenuEventArgs">RadMenuEventArgs</see> class.
		/// </summary>
		/// <param name="item">
		///     A <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> which represents an item in the
		///     <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> control.
		/// </param>
		// Token: 0x0600BA4B RID: 47691 RVA: 0x00297C9A File Offset: 0x00295E9A
		public RadMenuEventArgs(RadMenuItem item)
		{
			this.Item = item;
		}

		/// <summary>
		///     Gets the referenced <see cref="T:Telerik.Web.UI.RadMenuItem">RadMenuItem</see> in the
		///     <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> control when the event is raised.
		/// </summary>
		/// <value>
		///     The referenced item in the <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> control when
		///     the event is raised.
		/// </value>
		/// <remarks>
		///     Use this property to programmatically access the item referenced in the
		///     <see cref="T:Telerik.Web.UI.RadMenu">RadMenu</see> when the event is raised.
		/// </remarks>
		// Token: 0x17003C11 RID: 15377
		// (get) Token: 0x0600BA4C RID: 47692 RVA: 0x00297CA9 File Offset: 0x00295EA9
		// (set) Token: 0x0600BA4D RID: 47693 RVA: 0x00297CB1 File Offset: 0x00295EB1
		public RadMenuItem Item { get; private set; }
	}
}
