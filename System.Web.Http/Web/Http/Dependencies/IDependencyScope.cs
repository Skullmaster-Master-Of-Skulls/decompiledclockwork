using System;
using System.Collections.Generic;

namespace System.Web.Http.Dependencies
{
	/// <summary>Represents an interface for the range of the dependencies.</summary>
	// Token: 0x020000B1 RID: 177
	public interface IDependencyScope : IDisposable
	{
		/// <summary>Retrieves a service from the scope.</summary>
		/// <returns>The retrieved service.</returns>
		/// <param name="serviceType">The service to be retrieved.</param>
		// Token: 0x0600040A RID: 1034
		object GetService(Type serviceType);

		/// <summary>Retrieves a collection of services from the scope.</summary>
		/// <returns>The retrieved collection of services.</returns>
		/// <param name="serviceType">The collection of services to be retrieved.</param>
		// Token: 0x0600040B RID: 1035
		IEnumerable<object> GetServices(Type serviceType);
	}
}
