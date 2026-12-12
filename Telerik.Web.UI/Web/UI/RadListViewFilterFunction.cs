using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The <see cref="T:Telerik.Web.UI.RadListView" /> filter expression enumeration.
	/// </summary>
	// Token: 0x02001984 RID: 6532
	public enum RadListViewFilterFunction
	{
		/// <summary>Same as: dataField LIKE '/%value/%'</summary>
		// Token: 0x040047DC RID: 18396
		Contains,
		/// <summary>
		/// Same as: dataField = value
		/// </summary>
		// Token: 0x040047DD RID: 18397
		EqualTo,
		/// <summary>Same as: dataField != value</summary>
		// Token: 0x040047DE RID: 18398
		NotEqualTo,
		/// <summary>Same as: dataField &gt; value</summary>
		// Token: 0x040047DF RID: 18399
		GreaterThan,
		/// <summary>
		/// Same as: dataField &lt; value
		/// </summary>
		// Token: 0x040047E0 RID: 18400
		LessThan,
		/// <summary>Same as: dataField &gt;= value</summary>
		// Token: 0x040047E1 RID: 18401
		GreaterThanOrEqualTo,
		/// <summary>
		/// Same as: dataField &lt;= value
		/// </summary>
		// Token: 0x040047E2 RID: 18402
		LessThanOrEqualTo,
		/// <summary>
		/// Same as: dataField = ''
		/// </summary>
		// Token: 0x040047E3 RID: 18403
		IsEmpty,
		/// <summary>Same as: dataField != ''</summary>
		// Token: 0x040047E4 RID: 18404
		NotIsEmpty,
		/// <summary>
		/// Only null values
		/// </summary>
		// Token: 0x040047E5 RID: 18405
		IsNull,
		/// <summary>
		/// Only those records that does not contain null values within the corresponding column
		/// </summary>
		// Token: 0x040047E6 RID: 18406
		NotIsNull,
		/// <summary>Same as: dataField LIKE 'value/%'</summary>
		// Token: 0x040047E7 RID: 18407
		StartsWith,
		/// <summary>Same as: dataField LIKE '/%value'</summary>
		// Token: 0x040047E8 RID: 18408
		EndsWith,
		// Token: 0x040047E9 RID: 18409
		Group
	}
}
