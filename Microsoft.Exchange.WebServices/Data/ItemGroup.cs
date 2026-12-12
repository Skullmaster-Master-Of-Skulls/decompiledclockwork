using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a group of items as returned by grouped item search operations.
	/// </summary>
	/// <typeparam name="TItem">The type of item in the group.</typeparam>
	// Token: 0x020002FC RID: 764
	public sealed class ItemGroup<TItem> where TItem : Item
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ItemGroup`1" /> class.
		/// </summary>
		/// <param name="groupIndex">Index of the group.</param>
		/// <param name="items">The items.</param>
		// Token: 0x06001B16 RID: 6934 RVA: 0x00048956 File Offset: 0x00047956
		internal ItemGroup(string groupIndex, IList<TItem> items)
		{
			EwsUtilities.Assert(items != null, "ItemGroup.ctor", "items is null");
			this.GroupIndex = groupIndex;
			this.Items = new Collection<TItem>(items);
		}

		/// <summary>
		/// Gets an index identifying the group.
		/// </summary>
		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x00048987 File Offset: 0x00047987
		// (set) Token: 0x06001B18 RID: 6936 RVA: 0x0004898F File Offset: 0x0004798F
		public string GroupIndex { get; private set; }

		/// <summary>
		/// Gets a collection of the items in this group.
		/// </summary>
		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x00048998 File Offset: 0x00047998
		// (set) Token: 0x06001B1A RID: 6938 RVA: 0x000489A0 File Offset: 0x000479A0
		public Collection<TItem> Items { get; private set; }
	}
}
