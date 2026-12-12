using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers
{
	/// <summary>An abstract class that provides a container for services used by ASP.NET Web API.</summary>
	// Token: 0x020000CA RID: 202
	public abstract class ServicesContainer : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.ServicesContainer" /> class.</summary>
		// Token: 0x060004AD RID: 1197 RVA: 0x0000F24C File Offset: 0x0000D44C
		protected ServicesContainer()
		{
			this.ExceptionServicesLogger = new Lazy<IExceptionLogger>(new Func<IExceptionLogger>(this.CreateExceptionServicesLogger));
			this.ExceptionServicesHandler = new Lazy<IExceptionHandler>(new Func<IExceptionHandler>(this.CreateExceptionServicesHandler));
		}

		/// <summary>Gets a service instance of a specified type.</summary>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x060004AE RID: 1198
		public abstract object GetService(Type serviceType);

		/// <summary>Gets a collection of service instanes of a specified type.</summary>
		/// <returns>A collection of service instances.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x060004AF RID: 1199
		public abstract IEnumerable<object> GetServices(Type serviceType);

		/// <summary>Gets a mutable list of service instances of a specified type.</summary>
		/// <returns>A mutable list of service instances.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x060004B0 RID: 1200
		protected abstract List<object> GetServiceInstances(Type serviceType);

		/// <summary>Removes the cached values for a single service type.</summary>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x060004B1 RID: 1201 RVA: 0x0000F282 File Offset: 0x0000D482
		protected virtual void ResetCache(Type serviceType)
		{
		}

		/// <summary> Determine whether the service type should be fetched with GetService or GetServices.  </summary>
		/// <returns>true iff the service is singular. </returns>
		/// <param name="serviceType">type of service to query</param>
		// Token: 0x060004B2 RID: 1202
		public abstract bool IsSingleService(Type serviceType);

		/// <summary> Adds a service to the end of services list for the given service type.  </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="service">The service instance.</param>
		// Token: 0x060004B3 RID: 1203 RVA: 0x0000F284 File Offset: 0x0000D484
		public void Add(Type serviceType, object service)
		{
			this.Insert(serviceType, int.MaxValue, service);
		}

		/// <summary> Adds the services of the specified collection to the end of the services list for the given service type. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="services">The services to add.</param>
		// Token: 0x060004B4 RID: 1204 RVA: 0x0000F293 File Offset: 0x0000D493
		public void AddRange(Type serviceType, IEnumerable<object> services)
		{
			this.InsertRange(serviceType, int.MaxValue, services);
		}

		/// <summary> Removes all the service instances of the given service type.  </summary>
		/// <param name="serviceType">The service type to clear from the services list.</param>
		// Token: 0x060004B5 RID: 1205 RVA: 0x0000F2A2 File Offset: 0x0000D4A2
		public virtual void Clear(Type serviceType)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (this.IsSingleService(serviceType))
			{
				this.ClearSingle(serviceType);
			}
			else
			{
				this.ClearMultiple(serviceType);
			}
			this.ResetCache(serviceType);
		}

		/// <summary>Removes a single-instance service type.</summary>
		/// <param name="serviceType">The service type to remove.</param>
		// Token: 0x060004B6 RID: 1206
		protected abstract void ClearSingle(Type serviceType);

		/// <summary>Removes all instances of a multi-instance service type.</summary>
		/// <param name="serviceType">The service type to remove.</param>
		// Token: 0x060004B7 RID: 1207 RVA: 0x0000F2D8 File Offset: 0x0000D4D8
		protected virtual void ClearMultiple(Type serviceType)
		{
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			serviceInstances.Clear();
		}

		/// <summary> Searches for a service that matches the conditions defined by the specified predicate, and returns the zero-based index of the first occurrence. </summary>
		/// <returns>The zero-based index of the first occurrence, if found; otherwise, -1.</returns>
		/// <param name="serviceType">The service type.</param>
		/// <param name="match">The delegate that defines the conditions of the element to search for. </param>
		// Token: 0x060004B8 RID: 1208 RVA: 0x0000F2F4 File Offset: 0x0000D4F4
		public int FindIndex(Type serviceType, Predicate<object> match)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (match == null)
			{
				throw Error.ArgumentNull("match");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			return serviceInstances.FindIndex(match);
		}

		/// <summary> Inserts a service into the collection at the specified index. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="index">The zero-based index at which the service should be inserted. If <see cref="F:System.Int32.MaxValue" /> is passed, ensures the element is added to the end.</param>
		/// <param name="service">The service to insert.</param>
		// Token: 0x060004B9 RID: 1209 RVA: 0x0000F334 File Offset: 0x0000D534
		public void Insert(Type serviceType, int index, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (service == null)
			{
				throw Error.ArgumentNull("service");
			}
			if (!serviceType.IsAssignableFrom(service.GetType()))
			{
				throw Error.Argument("service", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					service.GetType().Name,
					serviceType.Name
				});
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			if (index == 2147483647)
			{
				index = serviceInstances.Count;
			}
			serviceInstances.Insert(index, service);
			this.ResetCache(serviceType);
		}

		/// <summary> Inserts the elements of the collection into the service list at the specified index. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="index">The zero-based index at which the new elements should be inserted. If <see cref="F:System.Int32.MaxValue" /> is passed, ensures the elements are added to the end.</param>
		/// <param name="services">The collection of services to insert.</param>
		// Token: 0x060004BA RID: 1210 RVA: 0x0000F3F0 File Offset: 0x0000D5F0
		public void InsertRange(Type serviceType, int index, IEnumerable<object> services)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (services == null)
			{
				throw Error.ArgumentNull("services");
			}
			object[] array = services.Where<object>((object svc) => svc != null).ToArray<object>();
			object obj = array.FirstOrDefault<object>((object svc) => !serviceType.IsAssignableFrom(svc.GetType()));
			if (obj != null)
			{
				throw Error.Argument("services", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					obj.GetType().Name,
					serviceType.Name
				});
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			if (index == 2147483647)
			{
				index = serviceInstances.Count;
			}
			serviceInstances.InsertRange(index, array);
			this.ResetCache(serviceType);
		}

		/// <summary> Removes the first occurrence of the given service from the service list for the given service type. </summary>
		/// <returns>true if the item is successfully removed; otherwise, false.</returns>
		/// <param name="serviceType">The service type.</param>
		/// <param name="service">The service instance to remove.</param>
		// Token: 0x060004BB RID: 1211 RVA: 0x0000F4DC File Offset: 0x0000D6DC
		public bool Remove(Type serviceType, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (service == null)
			{
				throw Error.ArgumentNull("service");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			bool flag = serviceInstances.Remove(service);
			this.ResetCache(serviceType);
			return flag;
		}

		/// <summary> Removes all the elements that match the conditions defined by the specified predicate. </summary>
		/// <returns>The number of elements removed from the list.</returns>
		/// <param name="serviceType">The service type.</param>
		/// <param name="match">The delegate that defines the conditions of the elements to remove.</param>
		// Token: 0x060004BC RID: 1212 RVA: 0x0000F524 File Offset: 0x0000D724
		public int RemoveAll(Type serviceType, Predicate<object> match)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (match == null)
			{
				throw Error.ArgumentNull("match");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			int num = serviceInstances.RemoveAll(match);
			this.ResetCache(serviceType);
			return num;
		}

		/// <summary> Removes the service at the specified index. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="index">The zero-based index of the service to remove.</param>
		// Token: 0x060004BD RID: 1213 RVA: 0x0000F56C File Offset: 0x0000D76C
		public void RemoveAt(Type serviceType, int index)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			serviceInstances.RemoveAt(index);
			this.ResetCache(serviceType);
		}

		/// <summary> Replaces all existing services for the given service type with the given service instance. This works for both singular and plural services.  </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="service">The service instance.</param>
		// Token: 0x060004BE RID: 1214 RVA: 0x0000F5A4 File Offset: 0x0000D7A4
		public void Replace(Type serviceType, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (service != null && !serviceType.IsAssignableFrom(service.GetType()))
			{
				throw Error.Argument("service", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					service.GetType().Name,
					serviceType.Name
				});
			}
			if (this.IsSingleService(serviceType))
			{
				this.ReplaceSingle(serviceType, service);
			}
			else
			{
				this.ReplaceMultiple(serviceType, service);
			}
			this.ResetCache(serviceType);
		}

		/// <summary>Replaces a single-instance service of a specified type.</summary>
		/// <param name="serviceType">The service type. </param>
		/// <param name="service">The service instance.</param>
		// Token: 0x060004BF RID: 1215
		protected abstract void ReplaceSingle(Type serviceType, object service);

		/// <summary>Replaces all instances of a multi-instance service with a new instance.</summary>
		/// <param name="serviceType">The type of service.</param>
		/// <param name="service">The service instance that will replace the current services of this type.</param>
		// Token: 0x060004C0 RID: 1216 RVA: 0x0000F62A File Offset: 0x0000D82A
		protected virtual void ReplaceMultiple(Type serviceType, object service)
		{
			this.RemoveAll(serviceType, (object _) => true);
			this.Insert(serviceType, 0, service);
		}

		/// <summary> Replaces all existing services for the given service type with the given service instances. </summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="services">The service instances.</param>
		// Token: 0x060004C1 RID: 1217 RVA: 0x0000F65D File Offset: 0x0000D85D
		public void ReplaceRange(Type serviceType, IEnumerable<object> services)
		{
			if (services == null)
			{
				throw Error.ArgumentNull("services");
			}
			this.RemoveAll(serviceType, (object _) => true);
			this.InsertRange(serviceType, 0, services);
		}

		/// <summary>Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.</summary>
		// Token: 0x060004C2 RID: 1218 RVA: 0x0000F69B File Offset: 0x0000D89B
		public virtual void Dispose()
		{
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0000F69D File Offset: 0x0000D89D
		private IExceptionLogger CreateExceptionServicesLogger()
		{
			return ExceptionServices.CreateLogger(this);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0000F6A5 File Offset: 0x0000D8A5
		private IExceptionHandler CreateExceptionServicesHandler()
		{
			return ExceptionServices.CreateHandler(this);
		}

		// Token: 0x0400015E RID: 350
		internal readonly Lazy<IExceptionLogger> ExceptionServicesLogger;

		// Token: 0x0400015F RID: 351
		internal readonly Lazy<IExceptionHandler> ExceptionServicesHandler;
	}
}
