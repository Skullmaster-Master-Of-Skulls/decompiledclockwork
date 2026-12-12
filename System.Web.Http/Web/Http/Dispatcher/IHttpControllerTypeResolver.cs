using System;
using System.Collections.Generic;

namespace System.Web.Http.Dispatcher
{
	/// <summary> Provides an abstraction for managing the controller types of an application. A different implementation can be registered via the DependencyResolver.</summary>
	// Token: 0x020000A8 RID: 168
	public interface IHttpControllerTypeResolver
	{
		/// <summary> Returns a list of controllers available for the application. </summary>
		/// <returns>An &lt;see cref="T:System.Collections.Generic.ICollection`1" /&gt; of controllers.</returns>
		/// <param name="assembliesResolver">The resolver for failed assemblies.</param>
		// Token: 0x060003EE RID: 1006
		ICollection<Type> GetControllerTypes(IAssembliesResolver assembliesResolver);
	}
}
