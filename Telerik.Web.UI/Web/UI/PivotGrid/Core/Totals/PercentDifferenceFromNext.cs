using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core.Totals
{
	/// <summary>
	/// A base class <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.SiblingTotalsFormat" /> for all 'percent-difference' <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.TotalFormat" />s.
	/// </summary>
	// Token: 0x02000C68 RID: 3176
	[DataContract]
	public sealed class PercentDifferenceFromNext : PercentDifferenceFromBase
	{
		// Token: 0x060077A8 RID: 30632 RVA: 0x001BB345 File Offset: 0x001B9545
		internal override ComparedToItteration GetItteration()
		{
			return ComparedToItteration.Backward;
		}

		/// <inheritdoc />
		// Token: 0x060077A9 RID: 30633 RVA: 0x001BB348 File Offset: 0x001B9548
		protected override Cloneable CreateInstanceCore()
		{
			return new PercentDifferenceFromNext();
		}
	}
}
