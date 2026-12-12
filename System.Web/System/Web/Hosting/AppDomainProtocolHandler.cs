using System;
using System.Security.Permissions;

namespace System.Web.Hosting
{
	/// <summary>Provides support for programmatic access to application domain protocols.</summary>
	// Token: 0x020007A0 RID: 1952
	public abstract class AppDomainProtocolHandler : MarshalByRefObject, IRegisteredObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Hosting.AppDomainProtocolHandler" /> class.</summary>
		// Token: 0x06005CAF RID: 23727 RVA: 0x00047478 File Offset: 0x00045678
		protected AppDomainProtocolHandler()
		{
			HostingEnvironment.RegisterObject(this);
		}

		/// <summary>Gives the protocol handler an infinite lifetime by preventing a lease from being created.</summary>
		/// <returns>
		///     <see langword="true" /> if the service is initiated; otherwise, <see langword="false" />.</returns>
		// Token: 0x06005CB0 RID: 23728 RVA: 0x0000298D File Offset: 0x00000B8D
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.Infrastructure)]
		public override object InitializeLifetimeService()
		{
			return null;
		}

		/// <summary>Starts a protocol listener channel.</summary>
		/// <param name="listenerChannelCallback">The callback for the listener channel.</param>
		// Token: 0x06005CB1 RID: 23729
		public abstract void StartListenerChannel(IListenerChannelCallback listenerChannelCallback);

		/// <summary>Stops the specified process protocol handler.</summary>
		/// <param name="listenerChannelId">The callback for the listener channel.</param>
		/// <param name="immediate">
		///       <see langword="true" /> to stop the protocol immediately; otherwise, <see langword="false" />.</param>
		// Token: 0x06005CB2 RID: 23730
		public abstract void StopListenerChannel(int listenerChannelId, bool immediate);

		/// <summary>Stops a protocol.</summary>
		/// <param name="immediate">
		///       <see langword="true" /> to stop the protocol immediately.</param>
		// Token: 0x06005CB3 RID: 23731
		public abstract void StopProtocol(bool immediate);

		/// <summary>Stops a queue.</summary>
		/// <param name="immediate">
		///       <see langword="true" /> to stop the queue immediately.</param>
		// Token: 0x06005CB4 RID: 23732 RVA: 0x00140642 File Offset: 0x0013E842
		public virtual void Stop(bool immediate)
		{
			this.StopProtocol(true);
			HostingEnvironment.UnregisterObject(this);
		}
	}
}
