using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	/// <summary>Represents the configuration filter provider.</summary>
	// Token: 0x020000F9 RID: 249
	public class ConfigurationFilterProvider : IFilterProvider
	{
		/// <summary>Returns the filters that are associated with this configuration method.</summary>
		/// <returns>The filters that are associated with this configuration method.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x0600061B RID: 1563 RVA: 0x000143CA File Offset: 0x000125CA
		public IEnumerable<FilterInfo> GetFilters(HttpConfiguration configuration, HttpActionDescriptor actionDescriptor)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			return configuration.Filters;
		}
	}
}
