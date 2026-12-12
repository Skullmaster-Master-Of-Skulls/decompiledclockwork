using System;
using System.Collections.Generic;

namespace System.Web.Optimization
{
	/// <summary>Represents an interface used to query the BundleCollection for metadata.</summary>
	// Token: 0x02000010 RID: 16
	public interface IBundleResolver
	{
		/// <summary>Specifies whether the virtual path is to a bundle.</summary>
		/// <returns>true if the virtual path is to a bundle; Otherwise, false.</returns>
		/// <param name="virtualPath">The virtual path.</param>
		// Token: 0x06000099 RID: 153
		bool IsBundleVirtualPath(string virtualPath);

		/// <summary>Returns a list of all the virtualPaths of the contents of the bundle.</summary>
		/// <returns>The list of virtual path.</returns>
		/// <param name="virtualPath">The virtual path for the bundle.</param>
		// Token: 0x0600009A RID: 154
		IEnumerable<string> GetBundleContents(string virtualPath);

		/// <summary>Returns the versioned URL of the bundle.</summary>
		/// <returns>The versioned URL of the bundle.</returns>
		/// <param name="virtualPath">The virtual path.</param>
		// Token: 0x0600009B RID: 155
		string GetBundleUrl(string virtualPath);
	}
}
