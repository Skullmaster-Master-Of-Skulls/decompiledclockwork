using System;
using System.Collections;
using System.Collections.ObjectModel;

namespace Telerik.Web.Data
{
	/// <summary>
	/// Represents an item that is created after grouping.
	/// </summary>
	// Token: 0x02001B9B RID: 7067
	public interface IGroup
	{
		/// <summary>
		/// Gets the key for this group.
		/// </summary>
		/// <value>The key for this group.</value>
		// Token: 0x1700537B RID: 21371
		// (get) Token: 0x060111A8 RID: 70056
		object Key { get; }

		/// <summary>
		/// Gets the items in this groups.
		/// </summary>
		/// <value>The items in this group.</value>
		// Token: 0x1700537C RID: 21372
		// (get) Token: 0x060111A9 RID: 70057
		IEnumerable Items { get; }

		/// <summary>
		/// Gets a value indicating whether this instance has sub groups.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance has sub groups; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700537D RID: 21373
		// (get) Token: 0x060111AA RID: 70058
		bool HasSubgroups { get; }

		/// <summary>
		/// Gets the <see cref="P:Telerik.Web.Data.IGroup.Items" /> count.
		/// </summary>
		/// <value>The <see cref="P:Telerik.Web.Data.IGroup.Items" /> count.</value>
		// Token: 0x1700537E RID: 21374
		// (get) Token: 0x060111AB RID: 70059
		int ItemCount { get; }

		/// <summary>
		/// Gets the subgroups, if <see cref="P:Telerik.Web.Data.IGroup.HasSubgroups" /> is true, otherwise empty collection.
		/// </summary>
		/// <value>The subgroups.</value>
		// Token: 0x1700537F RID: 21375
		// (get) Token: 0x060111AC RID: 70060
		ReadOnlyCollection<IGroup> Subgroups { get; }
	}
}
