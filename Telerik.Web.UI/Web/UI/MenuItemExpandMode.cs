using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enumeration controls the expand behaviour of the items.	
	/// </summary>
	// Token: 0x02001B3D RID: 6973
	public enum MenuItemExpandMode
	{
		/// <summary>
		/// The default behaviour - all items are loaded in the intial request and expand is performed on the client, without server interaction
		/// </summary>
		// Token: 0x04004B78 RID: 19320
		ClientSide,
		/// <summary>
		/// The child items are loaded from the web service specified by the RadMenu.WebServicePath and RadMenu.WebServiceMethod properties.
		/// </summary>
		// Token: 0x04004B79 RID: 19321
		WebService
	}
}
