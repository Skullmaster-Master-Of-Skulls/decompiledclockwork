using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The event arguments passed when <see cref="T:Telerik.Web.UI.RadClientDataSource" />
	/// fires NeedDataSource event.
	/// </summary>
	// Token: 0x020000FC RID: 252
	public class RadClientDataSourceNeedDataSourceEventArgs : RadClientDataSourceBaseEventArgs
	{
		/// <summary>
		/// Gets or sets the object from which the <see cref="T:Telerik.Web.UI.RadClientDataSource" /> control retrieves its list of data items
		/// </summary>
		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00025A68 File Offset: 0x00023C68
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x00025A70 File Offset: 0x00023C70
		public object DataSource { get; set; }
	}
}
