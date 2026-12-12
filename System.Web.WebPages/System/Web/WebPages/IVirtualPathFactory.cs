using System;

namespace System.Web.WebPages
{
	/// <summary>Defines methods that are implemented by virtual path handler factories.</summary>
	// Token: 0x0200000A RID: 10
	public interface IVirtualPathFactory
	{
		/// <summary>Determines whether the specified virtual path is associated with a handler factory.</summary>
		/// <returns>true if a handler factory exists for the specified virtual path; otherwise, false.</returns>
		/// <param name="virtualPath">The virtual path.</param>
		// Token: 0x0600004A RID: 74
		bool Exists(string virtualPath);

		/// <summary>Creates a handler factory for the specified virtual path.</summary>
		/// <returns>A handler factory for the specified virtual path.</returns>
		/// <param name="virtualPath">The virtual path.</param>
		// Token: 0x0600004B RID: 75
		object CreateInstance(string virtualPath);
	}
}
