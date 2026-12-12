using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides data for the <see cref="E:Telerik.Web.UI.RadDropDownList.ItemDataBound" /> event of the
	/// <see cref="T:Telerik.Web.UI.RadDropDownList" /> control.
	/// </summary>
	// Token: 0x02000B1E RID: 2846
	public class DropDownListItemEventArgs : EventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.DropDownListItemEventArgs" /> class.
		/// </summary>
		/// <param name="item">The referenced item.</param>
		// Token: 0x06006A64 RID: 27236 RVA: 0x0018EB91 File Offset: 0x0018CD91
		public DropDownListItemEventArgs(DropDownListItem item)
		{
			this.Item = item;
		}

		/// <summary>
		/// Gets or sets the referenced item in the <see cref="T:Telerik.Web.UI.RadDropDownList" /> control when the event is raised.
		/// </summary>
		/// <value>The referenced item in the <see cref="T:Telerik.Web.UI.RadDropDownList" /> control when the event is raised.</value>
		// Token: 0x170022D1 RID: 8913
		// (get) Token: 0x06006A65 RID: 27237 RVA: 0x0018EBA0 File Offset: 0x0018CDA0
		// (set) Token: 0x06006A66 RID: 27238 RVA: 0x0018EBA8 File Offset: 0x0018CDA8
		public DropDownListItem Item { get; set; }
	}
}
