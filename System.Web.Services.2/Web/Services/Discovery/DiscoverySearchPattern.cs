using System;
using System.Security.Permissions;

namespace System.Web.Services.Discovery
{
	/// <summary>Establishes an interface for file extension search patterns for discoverable file types.</summary>
	// Token: 0x020000B7 RID: 183
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class DiscoverySearchPattern
	{
		/// <summary>Gets the file name pattern to use as a search target.</summary>
		/// <returns>A file name pattern.</returns>
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000676 RID: 1654
		public abstract string Pattern { get; }

		/// <summary>When overridden in a derived class, returns the <see cref="T:System.Web.Services.Discovery.DiscoveryReference" /> object for a given file name.</summary>
		/// <param name="filename">The name of a discovery file or a file that appears in a dynamically generated discovery document. For example, an .asmx or .xsd file.</param>
		/// <returns>A file name.</returns>
		// Token: 0x06000677 RID: 1655
		public abstract DiscoveryReference GetDiscoveryReference(string filename);
	}
}
