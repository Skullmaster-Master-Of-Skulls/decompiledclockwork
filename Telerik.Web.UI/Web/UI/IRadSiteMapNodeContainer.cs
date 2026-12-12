using System;

namespace Telerik.Web.UI
{
	/// <summary>
	///     Defines properties that node containers (<see cref="T:Telerik.Web.UI.RadSiteMap">RadSiteMap</see>,
	///     <see cref="T:Telerik.Web.UI.RadSiteMapNode">RadSiteMapNode</see>) should implement.
	/// </summary>
	// Token: 0x02000EF7 RID: 3831
	public interface IRadSiteMapNodeContainer
	{
		/// <summary>Gets the parent <see cref="T:Telerik.Web.UI.IRadSiteMapNodeContainer">IRadSiteMapNodeContainer</see>.</summary>
		// Token: 0x17002DFD RID: 11773
		// (get) Token: 0x06009137 RID: 37175
		IRadSiteMapNodeContainer Owner { get; }

		/// <summary>Gets the collection of child items.</summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.RadSiteMapNodeCollection">RadSiteMapNodeCollection</see> that represents the child
		///     items.
		/// </value>
		/// <remarks>
		/// Use this property to retrieve the child items. You can also use it to
		/// programmatically add or remove items.
		/// </remarks>
		// Token: 0x17002DFE RID: 11774
		// (get) Token: 0x06009138 RID: 37176
		RadSiteMapNodeCollection Nodes { get; }
	}
}
