using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides a property that is used by the <see cref="T:System.Web.DynamicData.DynamicDataManager" /> control to enable selecting data in a data-bound control through the query string.</summary>
	// Token: 0x02000447 RID: 1095
	public interface IPersistedSelector
	{
		/// <summary>Gets or sets the data-key value for the selected record in a data-bound control.</summary>
		/// <returns>The data-key value for the selected record in a data-bound control.</returns>
		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06003507 RID: 13575
		// (set) Token: 0x06003508 RID: 13576
		DataKey DataKey { get; set; }
	}
}
