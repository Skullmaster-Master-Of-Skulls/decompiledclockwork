using System;

namespace Telerik.Web.UI.PivotGrid.Queryable.Groups
{
	/// <summary>
	/// Base class for groups used by <see cref="T:Telerik.Web.UI.PivotGrid.Queryable.QueryableDataProvider" />.
	/// This is for internal use only and is not intended to be used directly from your code.
	/// </summary>
	// Token: 0x02000738 RID: 1848
	public class QueryableGroup
	{
		/// <summary>
		/// Gets or sets a value indicating whether this instance is valid.
		/// </summary>
		/// <value>
		///   <c>true</c> if this instance is valid; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17001576 RID: 5494
		// (get) Token: 0x060041CC RID: 16844 RVA: 0x000CE8C4 File Offset: 0x000CCAC4
		// (set) Token: 0x060041CD RID: 16845 RVA: 0x000CE8CC File Offset: 0x000CCACC
		public bool IsValid { get; set; }
	}
}
