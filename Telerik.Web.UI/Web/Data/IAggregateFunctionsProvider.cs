using System;
using System.Collections.Generic;

namespace Telerik.Web.Data
{
	/// <summary>
	/// Defines property for collection of <see cref="T:Telerik.Web.Data.AggregateFunction" />.
	/// Used by the expression data engine to create aggregates for a given group.
	/// </summary>
	// Token: 0x02001BA4 RID: 7076
	public interface IAggregateFunctionsProvider
	{
		/// <summary>
		/// Gets the aggregate functions used when grouping is executed.
		/// </summary>
		/// <value>The aggregate functions that will be used in grouping.</value>
		// Token: 0x17005392 RID: 21394
		// (get) Token: 0x060111E9 RID: 70121
		IEnumerable<AggregateFunction> AggregateFunctions { get; }
	}
}
