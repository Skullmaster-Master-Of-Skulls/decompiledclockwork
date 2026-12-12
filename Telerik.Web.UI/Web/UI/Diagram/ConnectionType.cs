using System;

namespace Telerik.Web.UI.Diagram
{
	/// <summary>
	/// The type of the connection that defines the way it routes.
	/// </summary>
	// Token: 0x02000220 RID: 544
	public enum ConnectionType
	{
		/// <summary>
		/// Connects the defined intermediate points of the connection. If no intermediate points are defined, just connects the endpoints.
		/// </summary>
		// Token: 0x0400058D RID: 1421
		Polyline,
		/// <summary>
		/// Discards given intermediate points and defines a cascading path between the endpoints of the connection.
		/// </summary>
		// Token: 0x0400058E RID: 1422
		Cascading
	}
}
