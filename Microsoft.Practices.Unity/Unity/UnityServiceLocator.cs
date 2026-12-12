using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.ServiceLocation;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// An implementation of <see cref="T:Microsoft.Practices.ServiceLocation.IServiceLocator" /> that wraps a Unity container.
	/// </summary>
	// Token: 0x0200009F RID: 159
	public sealed class UnityServiceLocator : ServiceLocatorImplBase, IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Practices.Unity.UnityServiceLocator" /> class for a container.
		/// </summary>
		/// <param name="container">The <see cref="T:Microsoft.Practices.Unity.IUnityContainer" /> to wrap with the <see cref="T:Microsoft.Practices.ServiceLocation.IServiceLocator" />
		/// interface implementation.</param>
		// Token: 0x060002D2 RID: 722 RVA: 0x000093BF File Offset: 0x000075BF
		public UnityServiceLocator(IUnityContainer container)
		{
			this.container = container;
			container.RegisterInstance(this, new ExternallyControlledLifetimeManager());
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060002D3 RID: 723 RVA: 0x000093DB File Offset: 0x000075DB
		[SuppressMessage("Microsoft.Usage", "CA1816:CallGCSuppressFinalizeCorrectly", Justification = "Object is not finalizable, no reason to call SuppressFinalize")]
		public void Dispose()
		{
			if (this.container != null)
			{
				this.container.Dispose();
				this.container = null;
			}
		}

		/// <summary>
		/// When implemented by inheriting classes, this method will do the actual work of resolving
		///             the requested service instance.
		/// </summary>
		/// <param name="serviceType">Type of instance requested.</param><param name="key">Name of registered service you want. May be null.</param>
		/// <returns>
		/// The requested service instance.
		/// </returns>
		// Token: 0x060002D4 RID: 724 RVA: 0x000093F7 File Offset: 0x000075F7
		protected override object DoGetInstance(Type serviceType, string key)
		{
			if (this.container == null)
			{
				throw new ObjectDisposedException("container");
			}
			return this.container.Resolve(serviceType, key, new ResolverOverride[0]);
		}

		/// <summary>
		/// When implemented by inheriting classes, this method will do the actual work of
		///             resolving all the requested service instances.
		/// </summary>
		/// <param name="serviceType">Type of service requested.</param>
		/// <returns>
		/// Sequence of service instance objects.
		/// </returns>
		// Token: 0x060002D5 RID: 725 RVA: 0x0000941F File Offset: 0x0000761F
		protected override IEnumerable<object> DoGetAllInstances(Type serviceType)
		{
			if (this.container == null)
			{
				throw new ObjectDisposedException("container");
			}
			return this.container.ResolveAll(serviceType, new ResolverOverride[0]);
		}

		// Token: 0x040000A0 RID: 160
		private IUnityContainer container;
	}
}
