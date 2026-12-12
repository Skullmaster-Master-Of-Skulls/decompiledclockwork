using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enumeration controls the expand behaviour of the nodes.
	/// </summary>
	// Token: 0x02000465 RID: 1125
	public enum DropDownTreeNodeExpandMode
	{
		/// <summary>
		/// The default behaviour - all nodes are loaded in the intial request and expand is performed on the client, without server interaction
		/// </summary>
		// Token: 0x04000A4B RID: 2635
		ClientSide,
		/// <summary>
		/// The child nodes are loaded from the web service.
		/// </summary>
		// Token: 0x04000A4C RID: 2636
		WebService = 3
	}
}
