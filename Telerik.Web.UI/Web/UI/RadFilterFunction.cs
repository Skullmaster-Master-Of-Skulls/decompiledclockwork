using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// An enumeration representing all filter functions supported by <see cref="T:Telerik.Web.UI.RadFilter" />.
	/// </summary>
	// Token: 0x020018C8 RID: 6344
	public enum RadFilterFunction
	{
		/// <summary>Same as: dataField LIKE '/%value/%'</summary>
		// Token: 0x04004652 RID: 18002
		Contains,
		/// <summary>Same as: dataField NOT LIKE '/%value/%'</summary>
		// Token: 0x04004653 RID: 18003
		DoesNotContain,
		/// <summary>Same as: dataField LIKE 'value/%'</summary>
		// Token: 0x04004654 RID: 18004
		StartsWith,
		/// <summary>Same as: dataField LIKE '/%value'</summary>
		// Token: 0x04004655 RID: 18005
		EndsWith,
		/// <summary>
		/// Same as: dataField = value
		/// </summary>
		// Token: 0x04004656 RID: 18006
		EqualTo,
		/// <summary>Same as: dataField != value</summary>
		// Token: 0x04004657 RID: 18007
		NotEqualTo,
		/// <summary>Same as: dataField &gt; value</summary>
		// Token: 0x04004658 RID: 18008
		GreaterThan,
		/// <summary>
		/// Same as: dataField &lt; value
		/// </summary>
		// Token: 0x04004659 RID: 18009
		LessThan,
		/// <summary>Same as: dataField &gt;= value</summary>
		// Token: 0x0400465A RID: 18010
		GreaterThanOrEqualTo,
		/// <summary>
		/// Same as: dataField &lt;= value
		/// </summary>
		// Token: 0x0400465B RID: 18011
		LessThanOrEqualTo,
		/// <summary>
		/// Same as: value1 &lt;= dataField &lt;= value2.<br />
		/// Note that value1 and value2 should be separated by [space] when entered as
		/// filter.
		/// </summary>
		// Token: 0x0400465C RID: 18012
		Between,
		/// <summary>
		/// Same as: dataField &lt;= value1 &amp;&amp; dataField &gt;= value2.<br />
		/// Note that value1 and value2 should be separated by [space] when entered as
		/// filter.
		/// </summary>
		// Token: 0x0400465D RID: 18013
		NotBetween,
		/// <summary>
		/// Same as: dataField = ''
		/// </summary>
		// Token: 0x0400465E RID: 18014
		IsEmpty,
		/// <summary>Same as: dataField != ''</summary>
		// Token: 0x0400465F RID: 18015
		NotIsEmpty,
		/// <summary>
		/// Only null values
		/// </summary>
		// Token: 0x04004660 RID: 18016
		IsNull,
		/// <summary>
		/// Only those records that does not contain null values within the corresponding column
		/// </summary>
		// Token: 0x04004661 RID: 18017
		NotIsNull,
		/// <summary>
		/// Only for expression group
		/// </summary>
		// Token: 0x04004662 RID: 18018
		Group
	}
}
