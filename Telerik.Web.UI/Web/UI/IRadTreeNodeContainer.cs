using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Defines properties that node containers (<see cref="T:Telerik.Web.UI.RadTreeView">RadTreeView</see>,
	///     <see cref="T:Telerik.Web.UI.RadTreeNode">RadTreeNode</see>) should implement.
	/// </summary>
	// Token: 0x0200129A RID: 4762
	public interface IRadTreeNodeContainer
	{
		/// <summary>Gets the parent <see cref="T:Telerik.Web.UI.IRadTreeNodeContainer">IRadTreeNodeContainer</see>.</summary>
		// Token: 0x17004012 RID: 16402
		// (get) Token: 0x0600C665 RID: 50789
		IRadTreeNodeContainer Owner { get; }

		/// <summary>Gets the collection of child items.</summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadTreeNodeCollection">RadTreeNodeCollection</see> that represents the child
		///     items.
		/// </value>
		/// <remarks>
		/// Use this property to retrieve the child items. You can also use it to
		/// programmatically add or remove items.
		/// </remarks>
		// Token: 0x17004013 RID: 16403
		// (get) Token: 0x0600C666 RID: 50790
		RadTreeNodeCollection Nodes { get; }
	}
}
