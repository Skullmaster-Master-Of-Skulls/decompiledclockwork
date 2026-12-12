using System;
using System.Collections.Generic;

namespace System.Web.Mvc
{
	/// <summary>Provides an interface for finding filters.</summary>
	// Token: 0x020000BD RID: 189
	public interface IFilterProvider
	{
		/// <summary>Returns an enumerator that contains all the <see cref="T:System.Web.Mvc.IFilterProvider" /> instances in the service locator.</summary>
		/// <returns>The enumerator that contains all the <see cref="T:System.Web.Mvc.IFilterProvider" /> instances in the service locator.</returns>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x060004FD RID: 1277
		IEnumerable<Filter> GetFilters(ControllerContext controllerContext, ActionDescriptor actionDescriptor);
	}
}
