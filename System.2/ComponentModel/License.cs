using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides the <see langword="abstract" /> base class for all licenses. A license is granted to a specific instance of a component.</summary>
	// Token: 0x0200057A RID: 1402
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class License : IDisposable
	{
		/// <summary>When overridden in a derived class, gets the license key granted to this component.</summary>
		/// <returns>A license key granted to this component.</returns>
		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x060033DC RID: 13276
		public abstract string LicenseKey { get; }

		/// <summary>When overridden in a derived class, disposes of the resources used by the license.</summary>
		// Token: 0x060033DD RID: 13277
		public abstract void Dispose();
	}
}
