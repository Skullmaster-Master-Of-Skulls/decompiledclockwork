using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core.Totals
{
	/// <summary>
	/// A <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.SiblingTotalsFormat" /> that compute the difference for each TotalValue from its previous sibling.
	/// </summary>
	// Token: 0x02000C61 RID: 3169
	[DataContract]
	public sealed class DifferenceFromPrevious : DifferenceFromBase
	{
		/// <inheritdoc />
		// Token: 0x0600778B RID: 30603 RVA: 0x001BAF73 File Offset: 0x001B9173
		protected override Cloneable CreateInstanceCore()
		{
			return new DifferenceFromPrevious();
		}
	}
}
