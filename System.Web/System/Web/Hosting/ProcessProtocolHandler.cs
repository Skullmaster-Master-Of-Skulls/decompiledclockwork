using System;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	/// <summary>Provides support for protocol handlers.</summary>
	// Token: 0x020007E5 RID: 2021
	public abstract class ProcessProtocolHandler : MarshalByRefObject
	{
		/// <summary>Gives the protocol handler an infinite lifetime by preventing a lease from being created.</summary>
		/// <returns>An object that is used to control the lifetime policy for this instance.</returns>
		// Token: 0x0600607A RID: 24698 RVA: 0x0000298D File Offset: 0x00000B8D
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
		public override object InitializeLifetimeService()
		{
			return null;
		}

		/// <summary>Starts a protocol listener channel.</summary>
		/// <param name="listenerChannelCallback">The callback for the listener channel.</param>
		/// <param name="AdphManager">The application domain handler manager that is associated with the listener channel.</param>
		// Token: 0x0600607B RID: 24699
		public abstract void StartListenerChannel(IListenerChannelCallback listenerChannelCallback, IAdphManager AdphManager);

		/// <summary>Stops the specified process protocol handler.</summary>
		/// <param name="listenerChannelId">The callback for the listener channel.</param>
		/// <param name="immediate">
		///       <see langword="true" /> to stop the protocol immediately; otherwise, <see langword="false" />.</param>
		// Token: 0x0600607C RID: 24700
		public abstract void StopListenerChannel(int listenerChannelId, bool immediate);

		/// <summary>Stops a process protocol handler.</summary>
		/// <param name="immediate">
		///       <see langword="true" /> to stop the protocol immediately; otherwise, <see langword="false" />.</param>
		// Token: 0x0600607D RID: 24701
		public abstract void StopProtocol(bool immediate);
	}
}
