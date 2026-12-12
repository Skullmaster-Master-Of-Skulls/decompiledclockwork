using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core.Totals
{
	/// <summary>
	/// Formats the aggregate value based on its own value and some relative values such as row/column subtotals or grand totals.
	/// </summary>
	// Token: 0x02000C64 RID: 3172
	[DataContract]
	public abstract class SingleTotalFormat : TotalFormat
	{
		// Token: 0x06007793 RID: 30611 RVA: 0x001BB051 File Offset: 0x001B9251
		internal SingleTotalFormat()
		{
		}

		/// <summary>
		/// Formats the value located at the <paramref name="groups" /> <see cref="T:Telerik.Web.UI.PivotGrid.Core.Coordinate" />. The current value could be retrieved from the <paramref name="results" />.
		/// </summary>
		/// <param name="groups">The <see cref="T:Telerik.Web.UI.PivotGrid.Core.Coordinate" /> for the formatted value.</param>
		/// <param name="results">The current results in the pivot grouping.</param>
		/// <param name="aggregateIndex">The index of the aggregate description we are formatting value for.</param>
		/// <returns>The formatted value.</returns>
		// Token: 0x06007794 RID: 30612
		internal abstract AggregateValue FormatValue(Coordinate groups, IAggregateResultProvider results, int aggregateIndex);
	}
}
