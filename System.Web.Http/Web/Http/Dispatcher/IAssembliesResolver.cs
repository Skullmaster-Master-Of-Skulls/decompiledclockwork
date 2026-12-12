using System;
using System.Collections.Generic;
using System.Reflection;

namespace System.Web.Http.Dispatcher
{
	/// <summary> Provides an abstraction for managing the assemblies of an application. A different implementation can be registered via the <see cref="T:System.Web.Http.Services.DependencyResolver" />. </summary>
	// Token: 0x020000B2 RID: 178
	public interface IAssembliesResolver
	{
		/// <summary> Returns a list of assemblies available for the application. </summary>
		/// <returns>An &lt;see cref="T:System.Collections.Generic.ICollection`1" /&gt; of assemblies.</returns>
		// Token: 0x0600040C RID: 1036
		ICollection<Assembly> GetAssemblies();
	}
}
