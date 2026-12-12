using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ServiceLocation
{
	/// <summary>
	/// The generic Service Locator interface. This interface is used
	/// to retrieve services (instances identified by type and optional
	/// name) from a container.
	/// </summary>
	// Token: 0x02000003 RID: 3
	public interface IServiceLocator : IServiceProvider
	{
		/// <summary>
		/// Get an instance of the given <paramref name="serviceType" />.
		/// </summary>
		/// <param name="serviceType">Type of object requested.</param>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is an error resolving
		/// the service instance.</exception>
		/// <returns>The requested service instance.</returns>
		// Token: 0x06000004 RID: 4
		object GetInstance(Type serviceType);

		/// <summary>
		/// Get an instance of the given named <paramref name="serviceType" />.
		/// </summary>
		/// <param name="serviceType">Type of object requested.</param>
		/// <param name="key">Name the object was registered with.</param>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is an error resolving
		/// the service instance.</exception>
		/// <returns>The requested service instance.</returns>
		// Token: 0x06000005 RID: 5
		object GetInstance(Type serviceType, string key);

		/// <summary>
		/// Get all instances of the given <paramref name="serviceType" /> currently
		/// registered in the container.
		/// </summary>
		/// <param name="serviceType">Type of object requested.</param>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is are errors resolving
		/// the service instance.</exception>
		/// <returns>A sequence of instances of the requested <paramref name="serviceType" />.</returns>
		// Token: 0x06000006 RID: 6
		IEnumerable<object> GetAllInstances(Type serviceType);

		/// <summary>
		/// Get an instance of the given <typeparamref name="TService" />.
		/// </summary>
		/// <typeparam name="TService">Type of object requested.</typeparam>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is are errors resolving
		/// the service instance.</exception>
		/// <returns>The requested service instance.</returns>
		// Token: 0x06000007 RID: 7
		TService GetInstance<TService>();

		/// <summary>
		/// Get an instance of the given named <typeparamref name="TService" />.
		/// </summary>
		/// <typeparam name="TService">Type of object requested.</typeparam>
		/// <param name="key">Name the object was registered with.</param>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is are errors resolving
		/// the service instance.</exception>
		/// <returns>The requested service instance.</returns>
		// Token: 0x06000008 RID: 8
		TService GetInstance<TService>(string key);

		/// <summary>
		/// Get all instances of the given <typeparamref name="TService" /> currently
		/// registered in the container.
		/// </summary>
		/// <typeparam name="TService">Type of object requested.</typeparam>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is are errors resolving
		/// the service instance.</exception>
		/// <returns>A sequence of instances of the requested <typeparamref name="TService" />.</returns>
		// Token: 0x06000009 RID: 9
		IEnumerable<TService> GetAllInstances<TService>();
	}
}
