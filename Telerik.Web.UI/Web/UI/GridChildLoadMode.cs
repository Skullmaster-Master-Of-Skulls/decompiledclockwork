using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Defines the possible modes for loading the child items when
	/// <strong>RadGrid</strong> displays hierarchy.
	/// </summary>
	// Token: 0x02001182 RID: 4482
	public enum GridChildLoadMode
	{
		/// <summary>
		/// All child GridTableViews will be bound immediately when DataBind occurs for a parent GridTableView or RadGrid. 
		/// </summary>
		// Token: 0x0400302F RID: 12335
		ServerBind,
		/// <seealso cref="P:Telerik.Web.UI.GridItem.Expanded" />
		/// <seealso cref="P:Telerik.Web.UI.GridItem.Expanded" />
		/// <seealso cref="P:Telerik.Web.UI.GridItem.Expanded" />
		/// <summary>
		/// DataBind of a child GridTableView would only take place when an item is Expanded  <seealso cref="P:Telerik.Web.UI.GridItem.Expanded" />. 
		/// This is the default value of <see cref="P:Telerik.Web.UI.GridTableView.HierarchyLoadMode" />
		/// </summary>
		// Token: 0x04003030 RID: 12336
		ServerOnDemand,
		/// <summary>
		/// 	<para>This mode is similar to ServerBind, but items are expanded client-side, using
		///     JavaScript manipulations, instead of postback to the server.</para>
		/// 	<para>
		///         In order to use client-side hierarchy expand, you will need to set also
		///         <see cref="P:Telerik.Web.UI.GridClientSettings.AllowExpandCollapse" /> to
		///         <strong>true</strong>.
		///     </para>
		/// </summary>
		// Token: 0x04003031 RID: 12337
		Client,
		/// <summary>
		/// 	Once expanded with postback the item can be expanded and collapsed on the client without additional postback, until the next rebinding of the control
		/// </summary>
		// Token: 0x04003032 RID: 12338
		Conditional
	}
}
