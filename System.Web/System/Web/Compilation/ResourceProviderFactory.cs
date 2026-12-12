using System;

namespace System.Web.Compilation
{
	/// <summary>Serves as the base class for classes that create resource providers.</summary>
	// Token: 0x02000859 RID: 2137
	public abstract class ResourceProviderFactory
	{
		/// <summary>When overridden in a derived class, creates a global resource provider. </summary>
		/// <param name="classKey">The name of the resource class.</param>
		/// <returns>A global resource provider.</returns>
		// Token: 0x0600653A RID: 25914
		public abstract IResourceProvider CreateGlobalResourceProvider(string classKey);

		/// <summary>When overridden in a derived class, creates a local resource provider. </summary>
		/// <param name="virtualPath">The path to a resource file.</param>
		/// <returns>A local resource provider.</returns>
		// Token: 0x0600653B RID: 25915
		public abstract IResourceProvider CreateLocalResourceProvider(string virtualPath);
	}
}
