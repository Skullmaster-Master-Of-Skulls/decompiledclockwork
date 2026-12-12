using System;

namespace System.Web.Mvc
{
	/// <summary>Associates a route with an area in an ASP.NET MVC application.</summary>
	// Token: 0x02000155 RID: 341
	public interface IRouteWithArea
	{
		/// <summary>Gets the name of the area to associate the route with.</summary>
		/// <returns>The name of the area to associate the route with.</returns>
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060008C9 RID: 2249
		string Area { get; }
	}
}
