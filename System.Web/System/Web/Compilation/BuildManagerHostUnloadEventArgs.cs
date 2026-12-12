using System;
using System.Security.Permissions;

namespace System.Web.Compilation
{
	/// <summary>Contains event data for the <see cref="E:System.Web.Compilation.ClientBuildManager.AppDomainShutdown" /> event and the <see cref="E:System.Web.Compilation.ClientBuildManager.AppDomainUnloaded" /> event. </summary>
	// Token: 0x0200082A RID: 2090
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class BuildManagerHostUnloadEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.BuildManagerHostUnloadEventArgs" /> class. </summary>
		/// <param name="reason">The reason for the hosted application domain shutdown.</param>
		// Token: 0x060063DD RID: 25565 RVA: 0x0015DC49 File Offset: 0x0015BE49
		public BuildManagerHostUnloadEventArgs(ApplicationShutdownReason reason)
		{
			this._reason = reason;
		}

		/// <summary>Gets the reason the hosted application domain was shut down.</summary>
		/// <returns>One of the <see cref="T:System.Web.ApplicationShutdownReason" /> enumerated values.</returns>
		// Token: 0x17001C33 RID: 7219
		// (get) Token: 0x060063DE RID: 25566 RVA: 0x0015DC58 File Offset: 0x0015BE58
		public ApplicationShutdownReason Reason
		{
			get
			{
				return this._reason;
			}
		}

		// Token: 0x040033B7 RID: 13239
		private ApplicationShutdownReason _reason;
	}
}
