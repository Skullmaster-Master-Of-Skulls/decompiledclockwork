using System;
using System.Web.Compilation;

namespace System.Web.UI.Design
{
	/// <summary>Used by control localization to read and write resources at design time.</summary>
	// Token: 0x0200003A RID: 58
	public abstract class DesignTimeResourceProviderFactory
	{
		/// <summary>When overridden in a derived class, creates a global resource provider using the provided <see cref="T:System.IServiceProvider" /> interface and resource class name.</summary>
		/// <param name="serviceProvider">A reference to the design host.</param>
		/// <param name="classKey">The name of the resource class.</param>
		/// <returns>Either an <see cref="T:System.Web.Compilation.IResourceProvider" /> or an <see cref="T:System.Web.UI.Design.IDesignTimeResourceWriter" />.</returns>
		// Token: 0x06000208 RID: 520
		public abstract IResourceProvider CreateDesignTimeGlobalResourceProvider(IServiceProvider serviceProvider, string classKey);

		/// <summary>When overridden in a derived class, creates a local resource provider using the provided reference to the design host.</summary>
		/// <param name="serviceProvider">A reference to the design host.</param>
		/// <returns>An <see cref="T:System.Web.Compilation.IResourceProvider" /> or a class derived from <see cref="T:System.Web.Compilation.IResourceProvider" />.</returns>
		// Token: 0x06000209 RID: 521
		public abstract IResourceProvider CreateDesignTimeLocalResourceProvider(IServiceProvider serviceProvider);

		/// <summary>When overridden in a derived class, creates a local resource writer for using the provided reference to the design host.</summary>
		/// <param name="serviceProvider">A reference to the design host.</param>
		/// <returns>A local resource writer for using the provided reference to the design host.</returns>
		// Token: 0x0600020A RID: 522
		public abstract IDesignTimeResourceWriter CreateDesignTimeLocalResourceWriter(IServiceProvider serviceProvider);
	}
}
