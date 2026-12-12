using System;
using System.Collections.Generic;

namespace System.Web.Http.Controllers
{
	/// <summary> Represents a container for services that can be specific to a controller.  This shadows the services from its parent <see cref="T:System.Web.Http.Controllers.ServicesContainer" />. A controller can either set a service here, or fall through  to the more global set of services.  </summary>
	// Token: 0x0200012B RID: 299
	public class ControllerServices : ServicesContainer
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Controllers.ControllerServices" /> class.</summary>
		/// <param name="parent">The parent services container.</param>
		// Token: 0x0600075F RID: 1887 RVA: 0x0001898F File Offset: 0x00016B8F
		public ControllerServices(ServicesContainer parent)
		{
			if (parent == null)
			{
				throw Error.ArgumentNull("parent");
			}
			this._parent = parent;
		}

		/// <summary>Queries whether a service type is single-instance.</summary>
		/// <returns>true if the service type has at most one instance, or false if the service type supports multiple instances.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x06000760 RID: 1888 RVA: 0x000189AC File Offset: 0x00016BAC
		public override bool IsSingleService(Type serviceType)
		{
			return this._parent.IsSingleService(serviceType);
		}

		/// <summary>Gets a service of the specified type.</summary>
		/// <returns>The first instance of the service, or null if the service is not found.</returns>
		/// <param name="serviceType">The type of service.</param>
		// Token: 0x06000761 RID: 1889 RVA: 0x000189BC File Offset: 0x00016BBC
		public override object GetService(Type serviceType)
		{
			object obj;
			if (this._overrideSingle != null && this._overrideSingle.TryGetValue(serviceType, out obj))
			{
				return obj;
			}
			return this._parent.GetService(serviceType);
		}

		/// <summary>Gets the list of service objects for a given service type.</summary>
		/// <returns>The list of service objects of the specified type, or an empty list if the service is not found.</returns>
		/// <param name="serviceType">The type of service.</param>
		// Token: 0x06000762 RID: 1890 RVA: 0x000189F0 File Offset: 0x00016BF0
		public override IEnumerable<object> GetServices(Type serviceType)
		{
			List<object> list;
			if (this._overrideMulti != null && this._overrideMulti.TryGetValue(serviceType, out list))
			{
				return list;
			}
			return this._parent.GetServices(serviceType);
		}

		/// <summary>Replaces a single-instance service object.</summary>
		/// <param name="serviceType">The service type.</param>
		/// <param name="service">The service object that replaces the previous instance.</param>
		// Token: 0x06000763 RID: 1891 RVA: 0x00018A23 File Offset: 0x00016C23
		protected override void ReplaceSingle(Type serviceType, object service)
		{
			if (this._overrideSingle == null)
			{
				this._overrideSingle = new Dictionary<Type, object>();
			}
			this._overrideSingle[serviceType] = service;
		}

		/// <summary>Removes a single-instance service from the default services.</summary>
		/// <param name="serviceType">The type of service.</param>
		// Token: 0x06000764 RID: 1892 RVA: 0x00018A45 File Offset: 0x00016C45
		protected override void ClearSingle(Type serviceType)
		{
			if (this._overrideSingle == null)
			{
				return;
			}
			this._overrideSingle.Remove(serviceType);
		}

		/// <summary>Gets the list of service objects for a given service type, and validates the service type.</summary>
		/// <returns>The list of service objects of the specified type.</returns>
		/// <param name="serviceType">The service type.</param>
		// Token: 0x06000765 RID: 1893 RVA: 0x00018A60 File Offset: 0x00016C60
		protected override List<object> GetServiceInstances(Type serviceType)
		{
			if (this._overrideMulti == null)
			{
				this._overrideMulti = new Dictionary<Type, List<object>>();
			}
			List<object> list;
			if (!this._overrideMulti.TryGetValue(serviceType, out list))
			{
				list = new List<object>(this._parent.GetServices(serviceType));
				this._overrideMulti[serviceType] = list;
			}
			return list;
		}

		// Token: 0x0400021B RID: 539
		private Dictionary<Type, object> _overrideSingle;

		// Token: 0x0400021C RID: 540
		private Dictionary<Type, List<object>> _overrideMulti;

		// Token: 0x0400021D RID: 541
		private readonly ServicesContainer _parent;
	}
}
