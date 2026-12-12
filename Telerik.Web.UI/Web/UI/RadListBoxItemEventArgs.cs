using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadListBox.ItemDataBound" />, <see cref="E:Telerik.Web.UI.RadListBox.ItemCreated" /> events of the
	/// <see cref="T:Telerik.Web.UI.RadListBox" /> control.
	/// </summary>
	// Token: 0x02001933 RID: 6451
	public class RadListBoxItemEventArgs : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadListBoxItemEventArgs" /> class.
		/// </summary>
		/// <param name="item">The referenced item.</param>
		// Token: 0x0600F9A1 RID: 63905 RVA: 0x0038510C File Offset: 0x0038330C
		public RadListBoxItemEventArgs(RadListBoxItem item)
		{
			this.Item = item;
		}

		/// <summary>
		/// Gets or sets the referenced item in the <see cref="T:Telerik.Web.UI.RadListBox" /> control when the event is raised.
		/// </summary>
		/// <value>The referenced item in the <see cref="T:Telerik.Web.UI.RadListBox" /> control when the event is raised.</value>
		// Token: 0x17004B62 RID: 19298
		// (get) Token: 0x0600F9A2 RID: 63906 RVA: 0x0038511B File Offset: 0x0038331B
		// (set) Token: 0x0600F9A3 RID: 63907 RVA: 0x00385123 File Offset: 0x00383323
		public RadListBoxItem Item { get; set; }
	}
}
