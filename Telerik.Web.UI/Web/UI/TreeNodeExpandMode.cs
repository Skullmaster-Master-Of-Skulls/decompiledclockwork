using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enumeration controls the expand behaviour of the nodes.	
	/// </summary>
	// Token: 0x02001B5E RID: 7006
	public enum TreeNodeExpandMode
	{
		/// <summary>
		/// The default behaviour - all nodes are loaded in the intial request and expand is performed on the client, without server interaction
		/// </summary>
		// Token: 0x04004BE9 RID: 19433
		ClientSide,
		/// <summary>
		/// Forces firing of the NodeExpand event - a postback occurs and developers can populate the node with its children in server side event handler
		/// </summary>
		// Token: 0x04004BEA RID: 19434
		ServerSide,
		/// <summary>
		/// Forces firing of the NodeExpand event asyncronously from the client without postback - the NodeExpand event fires and child nodes added to the node collection are automatically transferred to the client without postback.
		/// </summary>
		// Token: 0x04004BEB RID: 19435
		ServerSideCallBack,
		/// <summary>
		/// The child nodes are loaded from the web service specified by the RadTreeView.WebServicePath and RadTreeView.WebServiceMethod properties.
		/// </summary>
		// Token: 0x04004BEC RID: 19436
		WebService
	}
}
