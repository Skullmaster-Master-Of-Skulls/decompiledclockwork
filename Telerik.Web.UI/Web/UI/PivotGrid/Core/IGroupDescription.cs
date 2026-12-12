using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Interface that describe GroupDescription.
	/// </summary>
	// Token: 0x020006F1 RID: 1777
	public interface IGroupDescription : IDescriptionBase, INamed
	{
		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.SortOrder" /> that will be used for group sorting.
		/// </summary>
		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x06003F33 RID: 16179
		SortOrder SortOrder { get; }

		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.GroupComparer" /> that will be used for group comparisons.
		/// </summary>
		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06003F34 RID: 16180
		GroupComparer GroupComparer { get; }
	}
}
