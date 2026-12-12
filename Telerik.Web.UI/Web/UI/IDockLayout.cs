using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Implements methods, needed by RadDock or RadDockZone to register with
	/// a control which will take care of the dock positions.
	/// </summary>
	// Token: 0x02000FB2 RID: 4018
	public interface IDockLayout
	{
		/// <summary>
		/// Each dock will use this method in its OnInit event to register
		/// with the IDockLayout. This is needed in order the layout to 
		/// be able to manage the dock position, set on the client.
		/// </summary>
		// Token: 0x06009A51 RID: 39505
		void RegisterDock(RadDock dock);

		/// <summary>
		/// Each dock will use this method in its OnUnload event to unregister
		/// with the IDockLayout. This is needed in order the layout to 
		/// be able to manage the dock state properly.
		/// </summary>
		// Token: 0x06009A52 RID: 39506
		void UnRegisterDock(RadDock dock);

		/// <summary>
		/// Each zone will use this method in its OnInit event to register
		/// with the IDockLayout. This is needed so that the layout is able to manage the dock positions, set on the client.
		/// </summary>
		// Token: 0x06009A53 RID: 39507
		void RegisterDockZone(RadDockZone zone);

		/// <summary>
		/// Each zone will use this method in its OnUnload event to unregister
		/// with the IDockLayout.
		/// </summary>
		// Token: 0x06009A54 RID: 39508
		void UnRegisterDockZone(RadDockZone zone);

		/// <summary>
		/// Docks the RadDock control inside a child zone with ID=newParentClientID.
		/// </summary>
		// Token: 0x06009A55 RID: 39509
		void SetDockParent(RadDock dock, string newParentClientID);
	}
}
