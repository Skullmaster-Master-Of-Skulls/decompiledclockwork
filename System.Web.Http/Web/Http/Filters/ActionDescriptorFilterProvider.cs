using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	/// <summary>Provides information about an action method, such as its name, controller, parameters, attributes, and filters.</summary>
	// Token: 0x020000F5 RID: 245
	public class ActionDescriptorFilterProvider : IFilterProvider
	{
		/// <summary>Returns the filters that are associated with this action method.</summary>
		/// <returns>The filters that are associated with this action method.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x0600060E RID: 1550 RVA: 0x000142AC File Offset: 0x000124AC
		public IEnumerable<FilterInfo> GetFilters(HttpConfiguration configuration, HttpActionDescriptor actionDescriptor)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			if (actionDescriptor == null)
			{
				throw Error.ArgumentNull("actionDescriptor");
			}
			IEnumerable<FilterInfo> enumerable = from instance in actionDescriptor.ControllerDescriptor.GetFilters()
				select new FilterInfo(instance, FilterScope.Controller);
			IEnumerable<FilterInfo> enumerable2 = from instance in actionDescriptor.GetFilters()
				select new FilterInfo(instance, FilterScope.Action);
			return enumerable.Concat<FilterInfo>(enumerable2);
		}
	}
}
