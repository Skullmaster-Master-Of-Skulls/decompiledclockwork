using System;
using System.Collections.Generic;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that simplify service location and dependency resolution.</summary>
	// Token: 0x02000106 RID: 262
	public interface IDependencyResolver
	{
		/// <summary>Resolves singly registered services that support arbitrary object creation.</summary>
		/// <returns>The requested service or object.</returns>
		/// <param name="serviceType">The type of the requested service or object.</param>
		// Token: 0x0600071F RID: 1823
		object GetService(Type serviceType);

		/// <summary>Resolves multiply registered services.</summary>
		/// <returns>The requested services.</returns>
		/// <param name="serviceType">The type of the requested services.</param>
		// Token: 0x06000720 RID: 1824
		IEnumerable<object> GetServices(Type serviceType);
	}
}
