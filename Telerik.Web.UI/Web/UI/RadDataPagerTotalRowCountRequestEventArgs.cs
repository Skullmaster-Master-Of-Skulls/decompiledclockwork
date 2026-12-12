using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The event arguments passed when RadDataPager fires TotalRowCountRequest event.
	/// </summary>
	// Token: 0x02001968 RID: 6504
	public class RadDataPagerTotalRowCountRequestEventArgs : EventArgs
	{
		/// <summary>
		/// Gets the total row count which represents the count in the specified data source.
		/// </summary>
		/// <value>The total row count.</value>
		// Token: 0x17004C24 RID: 19492
		// (get) Token: 0x0600FC0E RID: 64526 RVA: 0x0038CE47 File Offset: 0x0038B047
		// (set) Token: 0x0600FC0F RID: 64527 RVA: 0x0038CE4F File Offset: 0x0038B04F
		public int TotalRowCount { get; set; }
	}
}
