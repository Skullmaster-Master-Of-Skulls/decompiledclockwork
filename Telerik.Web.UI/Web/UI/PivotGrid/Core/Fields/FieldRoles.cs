using System;

namespace Telerik.Web.UI.PivotGrid.Core.Fields
{
	/// <summary>
	/// Available roles for an <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" />.
	/// </summary>
	// Token: 0x02000CAA RID: 3242
	[Flags]
	public enum FieldRoles
	{
		/// <summary>
		/// This <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> is best use as source for aggregate.
		/// </summary>
		// Token: 0x0400213C RID: 8508
		None = 0,
		/// <summary>
		/// This <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> is best use as source for aggregate.
		/// </summary>
		// Token: 0x0400213D RID: 8509
		Value = 1,
		/// <summary>
		/// This <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> is best use for grouping in rows.
		/// </summary>
		// Token: 0x0400213E RID: 8510
		Row = 2,
		/// <summary>
		/// This <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> is best use for grouping in columns.
		/// </summary>
		// Token: 0x0400213F RID: 8511
		Column = 4,
		/// <summary>
		/// This <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> is best use for filtering.
		/// </summary>
		// Token: 0x04002140 RID: 8512
		Filter = 8,
		/// <summary>
		/// This <see cref="T:Telerik.Web.UI.PivotGrid.Core.Fields.IPivotFieldInfo" /> is best use for filtering.
		/// </summary>
		// Token: 0x04002141 RID: 8513
		All = 15
	}
}
