using System;

namespace System.Data.Common
{
	/// <summary>Specifies the relationship between the columns in a GROUP BY clause and the non-aggregated columns in the select-list of a SELECT statement.</summary>
	// Token: 0x02000301 RID: 769
	public enum GroupByBehavior
	{
		/// <summary>The support for the GROUP BY clause is unknown.</summary>
		// Token: 0x04001D5B RID: 7515
		Unknown,
		/// <summary>The GROUP BY clause is not supported.</summary>
		// Token: 0x04001D5C RID: 7516
		NotSupported,
		/// <summary>There is no relationship between the columns in the GROUP BY clause and the nonaggregated columns in the SELECT list. You may group by any column.</summary>
		// Token: 0x04001D5D RID: 7517
		Unrelated,
		/// <summary>The GROUP BY clause must contain all nonaggregated columns in the select list, and can contain other columns not in the select list.</summary>
		// Token: 0x04001D5E RID: 7518
		MustContainAll,
		/// <summary>The GROUP BY clause must contain all nonaggregated columns in the select list, and must not contain other columns not in the select list.</summary>
		// Token: 0x04001D5F RID: 7519
		ExactMatch
	}
}
