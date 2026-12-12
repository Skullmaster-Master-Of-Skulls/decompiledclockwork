using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Practices.ServiceLocation.Properties;

namespace Microsoft.Practices.ServiceLocation
{
	/// <summary>
	/// This class is a helper that provides a default implementation
	/// for most of the methods of <see cref="T:Microsoft.Practices.ServiceLocation.IServiceLocator" />.
	/// </summary>
	// Token: 0x02000005 RID: 5
	public abstract class ServiceLocatorImplBase : IServiceLocator, IServiceProvider
	{
		/// <summary>
		/// Implementation of <see cref="M:System.IServiceProvider.GetService(System.Type)" />.
		/// </summary>
		/// <param name="serviceType">The requested service.</param>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is an error in resolving the service instance.</exception>
		/// <returns>The requested object.</returns>
		// Token: 0x0600000D RID: 13 RVA: 0x0000211E File Offset: 0x0000031E
		public virtual object GetService(Type serviceType)
		{
			return this.GetInstance(serviceType, null);
		}

		/// <summary>
		/// Get an instance of the given <paramref name="serviceType" />.
		/// </summary>
		/// <param name="serviceType">Type of object requested.</param>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is an error resolving
		/// the service instance.</exception>
		/// <returns>The requested service instance.</returns>
		// Token: 0x0600000E RID: 14 RVA: 0x00002128 File Offset: 0x00000328
		public virtual object GetInstance(Type serviceType)
		{
			return this.GetInstance(serviceType, null);
		}

		/// <summary>
		/// Get an instance of the given named <paramref name="serviceType" />.
		/// </summary>
		/// <param name="serviceType">Type of object requested.</param>
		/// <param name="key">Name the object was registered with.</param>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is an error resolving
		/// the service instance.</exception>
		/// <returns>The requested service instance.</returns>
		// Token: 0x0600000F RID: 15 RVA: 0x00002134 File Offset: 0x00000334
		public virtual object GetInstance(Type serviceType, string key)
		{
			object obj;
			try
			{
				obj = this.DoGetInstance(serviceType, key);
			}
			catch (Exception ex)
			{
				throw new ActivationException(this.FormatActivationExceptionMessage(ex, serviceType, key), ex);
			}
			return obj;
		}

		/// <summary>
		/// Get all instances of the given <paramref name="serviceType" /> currently
		/// registered in the container.
		/// </summary>
		/// <param name="serviceType">Type of object requested.</param>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is are errors resolving
		/// the service instance.</exception>
		/// <returns>A sequence of instances of the requested <paramref name="serviceType" />.</returns>
		// Token: 0x06000010 RID: 16 RVA: 0x00002170 File Offset: 0x00000370
		public virtual IEnumerable<object> GetAllInstances(Type serviceType)
		{
			IEnumerable<object> enumerable;
			try
			{
				enumerable = this.DoGetAllInstances(serviceType);
			}
			catch (Exception ex)
			{
				throw new ActivationException(this.FormatActivateAllExceptionMessage(ex, serviceType), ex);
			}
			return enumerable;
		}

		/// <summary>
		/// Get an instance of the given <typeparamref name="TService" />.
		/// </summary>
		/// <typeparam name="TService">Type of object requested.</typeparam>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is are errors resolving
		/// the service instance.</exception>
		/// <returns>The requested service instance.</returns>
		// Token: 0x06000011 RID: 17 RVA: 0x000021A8 File Offset: 0x000003A8
		public virtual TService GetInstance<TService>()
		{
			return (TService)((object)this.GetInstance(typeof(TService), null));
		}

		/// <summary>
		/// Get an instance of the given named <typeparamref name="TService" />.
		/// </summary>
		/// <typeparam name="TService">Type of object requested.</typeparam>
		/// <param name="key">Name the object was registered with.</param>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is are errors resolving
		/// the service instance.</exception>
		/// <returns>The requested service instance.</returns>
		// Token: 0x06000012 RID: 18 RVA: 0x000021C0 File Offset: 0x000003C0
		public virtual TService GetInstance<TService>(string key)
		{
			return (TService)((object)this.GetInstance(typeof(TService), key));
		}

		/// <summary>
		/// Get all instances of the given <typeparamref name="TService" /> currently
		/// registered in the container.
		/// </summary>
		/// <typeparam name="TService">Type of object requested.</typeparam>
		/// <exception cref="T:Microsoft.Practices.ServiceLocation.ActivationException">if there is are errors resolving
		/// the service instance.</exception>
		/// <returns>A sequence of instances of the requested <typeparamref name="TService" />.</returns>
		// Token: 0x06000013 RID: 19 RVA: 0x0000237C File Offset: 0x0000057C
		public virtual IEnumerable<TService> GetAllInstances<TService>()
		{
			foreach (object item in this.GetAllInstances(typeof(TService)))
			{
				yield return (TService)((object)item);
			}
			yield break;
		}

		/// <summary>
		/// When implemented by inheriting classes, this method will do the actual work of resolving
		/// the requested service instance.
		/// </summary>
		/// <param name="serviceType">Type of instance requested.</param>
		/// <param name="key">Name of registered service you want. May be null.</param>
		/// <returns>The requested service instance.</returns>
		// Token: 0x06000014 RID: 20
		protected abstract object DoGetInstance(Type serviceType, string key);

		/// <summary>
		/// When implemented by inheriting classes, this method will do the actual work of
		/// resolving all the requested service instances.
		/// </summary>
		/// <param name="serviceType">Type of service requested.</param>
		/// <returns>Sequence of service instance objects.</returns>
		// Token: 0x06000015 RID: 21
		protected abstract IEnumerable<object> DoGetAllInstances(Type serviceType);

		/// <summary>
		/// Format the exception message for use in an <see cref="T:Microsoft.Practices.ServiceLocation.ActivationException" />
		/// that occurs while resolving a single service.
		/// </summary>
		/// <param name="actualException">The actual exception thrown by the implementation.</param>
		/// <param name="serviceType">Type of service requested.</param>
		/// <param name="key">Name requested.</param>
		/// <returns>The formatted exception message string.</returns>
		// Token: 0x06000016 RID: 22 RVA: 0x0000239C File Offset: 0x0000059C
		protected virtual string FormatActivationExceptionMessage(Exception actualException, Type serviceType, string key)
		{
			return string.Format(CultureInfo.CurrentUICulture, Resources.ActivationExceptionMessage, new object[] { serviceType.Name, key });
		}

		/// <summary>
		/// Format the exception message for use in an <see cref="T:Microsoft.Practices.ServiceLocation.ActivationException" />
		/// that occurs while resolving multiple service instances.
		/// </summary>
		/// <param name="actualException">The actual exception thrown by the implementation.</param>
		/// <param name="serviceType">Type of service requested.</param>
		/// <returns>The formatted exception message string.</returns>
		// Token: 0x06000017 RID: 23 RVA: 0x000023D0 File Offset: 0x000005D0
		protected virtual string FormatActivateAllExceptionMessage(Exception actualException, Type serviceType)
		{
			return string.Format(CultureInfo.CurrentUICulture, Resources.ActivateAllExceptionMessage, new object[] { serviceType.Name });
		}
	}
}
