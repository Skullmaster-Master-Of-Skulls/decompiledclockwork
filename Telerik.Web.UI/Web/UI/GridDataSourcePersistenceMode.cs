using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Indicate where RadGrid would store its data
	/// </summary>
	// Token: 0x02001185 RID: 4485
	public enum GridDataSourcePersistenceMode
	{
		/// <summary>
		/// DataSource (or generated html tables) data will not be stored.
		/// RadGrid will fire NeedDataSource event and will bind after each postback
		/// </summary>
		// Token: 0x0400303C RID: 12348
		NoPersistence,
		/// <summary>
		/// Default - RadGrid stores data in the view-state bag.
		/// </summary>
		// Token: 0x0400303D RID: 12349
		ViewState
	}
}
