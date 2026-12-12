using System;

namespace Telerik.Web.UI.PivotGrid.Queryable.Groups
{
	/// <summary>
	/// Used for internal grouping by simple properties.
	/// This is for internal use only and is not intended to be used directly from your code.
	/// </summary>
	// Token: 0x02000739 RID: 1849
	public class QueryablePropertyGroup : QueryableGroup
	{
		/// <summary>
		/// Gets the value of the group.
		/// </summary>
		// Token: 0x17001577 RID: 5495
		// (get) Token: 0x060041CF RID: 16847 RVA: 0x000CE8DD File Offset: 0x000CCADD
		// (set) Token: 0x060041D0 RID: 16848 RVA: 0x000CE8E5 File Offset: 0x000CCAE5
		public object Value { get; set; }
	}
}
