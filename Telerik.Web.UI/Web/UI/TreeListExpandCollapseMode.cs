using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// An enumeration representing the three expand / collapse modes for RadTreeList's items: Server, Client and Combined.
	/// </summary>
	// Token: 0x02001265 RID: 4709
	public enum TreeListExpandCollapseMode
	{
		/// <summary>
		/// RadTreeList will expand items only on the server.
		/// </summary>
		// Token: 0x040033E6 RID: 13286
		Server,
		/// <summary>
		/// RadTreeList will expand and collapse items only on the client.
		/// </summary>
		// Token: 0x040033E7 RID: 13287
		Client,
		/// <summary>
		/// RadTreeList will initially expand items on the server but subsequent expand collapse will happen on the client.
		/// </summary>
		// Token: 0x040033E8 RID: 13288
		Combined
	}
}
