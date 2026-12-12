using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core.Totals
{
	/// <summary>
	/// A <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.SiblingTotalsFormat" /> that formats each <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.TotalValue" /> to show the percent of the previous sibling.
	/// </summary>
	// Token: 0x02000C70 RID: 3184
	[DataContract]
	public sealed class PercentOfPrevious : PercentOfBase
	{
		/// <inheritdoc />
		// Token: 0x060077CE RID: 30670 RVA: 0x001BB5FB File Offset: 0x001B97FB
		protected override Cloneable CreateInstanceCore()
		{
			return new PercentOfPrevious();
		}
	}
}
