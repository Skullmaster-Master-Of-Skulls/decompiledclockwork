using System;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// A base class for <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" /> comparers.
	/// </summary>
	// Token: 0x020006E2 RID: 1762
	[DataContract]
	public abstract class GroupComparer : SettingsNode
	{
		/// <summary>
		/// Compares two <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s based on the current aggregate results.
		/// </summary>
		/// <param name="results">The current aggregate results.</param>
		/// <param name="left">The first <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" /> to compare.</param>
		/// <param name="right">The second <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" /> to compare.</param>
		/// <param name="axis">Identifies if the groups are in <see cref="F:Telerik.Web.UI.PivotGrid.Core.PivotAxis.Rows" /> or <see cref="F:Telerik.Web.UI.PivotGrid.Core.PivotAxis.Columns" />.</param>
		/// <returns>
		/// A signed integer that indicates the relative values of x and y, as shown in the following table.
		/// <para>Value Meaning Less than zero x is less than y.</para>
		/// <para>Zero x equals y.</para>
		/// <para>Greater than zero x is greater than y.</para>
		/// </returns>
		// Token: 0x06003EE5 RID: 16101
		public abstract int CompareGroups(IAggregateResultProvider results, IGroup left, IGroup right, PivotAxis axis);
	}
}
