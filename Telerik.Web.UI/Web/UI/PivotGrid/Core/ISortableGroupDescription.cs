using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Specifies a sorting for a group description.
	/// </summary>
	// Token: 0x0200069C RID: 1692
	internal interface ISortableGroupDescription : IEditable, INamed
	{
		/// <summary>
		/// Gets or sets a <see cref="P:Telerik.Web.UI.PivotGrid.Core.ISortableGroupDescription.SortOrder" /> implementation used to sort the groups created by this instance.
		/// </summary>
		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06003D31 RID: 15665
		// (set) Token: 0x06003D32 RID: 15666
		SortOrder SortOrder { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.GroupComparer" /> that will be used for group comparisons.
		/// </summary>
		/// <value>A <see cref="T:Telerik.Web.UI.PivotGrid.Core.GroupComparer" /> implementation.</value>
		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06003D33 RID: 15667
		// (set) Token: 0x06003D34 RID: 15668
		GroupComparer GroupComparer { get; set; }
	}
}
