using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core.Totals
{
	/// <summary>
	/// A base class <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.SiblingTotalsFormat" /> that calculate the percent of the difference for each <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.TotalValue" /> of its previous sibling.
	/// </summary>
	// Token: 0x02000C69 RID: 3177
	[DataContract]
	public sealed class PercentDifferenceFromPrevious : PercentDifferenceFromBase
	{
		/// <inheritdoc />
		// Token: 0x060077AB RID: 30635 RVA: 0x001BB357 File Offset: 0x001B9557
		protected override Cloneable CreateInstanceCore()
		{
			return new PercentDifferenceFromPrevious();
		}
	}
}
