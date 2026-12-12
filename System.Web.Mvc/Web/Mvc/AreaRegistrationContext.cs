using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Routing;

namespace System.Web.Mvc
{
	/// <summary>Encapsulates the information that is required in order to register an area within an ASP.NET MVC application.</summary>
	// Token: 0x02000153 RID: 339
	public class AreaRegistrationContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.AreaRegistrationContext" /> class using the specified area name and routes collection.</summary>
		/// <param name="areaName">The name of the area to register.</param>
		/// <param name="routes">The collection of routes for the application.</param>
		// Token: 0x060008AA RID: 2218 RVA: 0x00017FF0 File Offset: 0x000161F0
		public AreaRegistrationContext(string areaName, RouteCollection routes)
			: this(areaName, routes, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.AreaRegistrationContext" /> class using the specified area name, routes collection, and user-defined data.</summary>
		/// <param name="areaName">The name of the area to register.</param>
		/// <param name="routes">The collection of routes for the application.</param>
		/// <param name="state">An object that contains user-defined information to pass to the area.</param>
		// Token: 0x060008AB RID: 2219 RVA: 0x00017FFC File Offset: 0x000161FC
		public AreaRegistrationContext(string areaName, RouteCollection routes, object state)
		{
			if (string.IsNullOrEmpty(areaName))
			{
				throw Error.ParameterCannotBeNullOrEmpty("areaName");
			}
			if (routes == null)
			{
				throw new ArgumentNullException("routes");
			}
			this.AreaName = areaName;
			this.Routes = routes;
			this.State = state;
		}

		/// <summary>Gets the name of the area to register.</summary>
		/// <returns>The name of the area to register.</returns>
		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x00018055 File Offset: 0x00016255
		// (set) Token: 0x060008AD RID: 2221 RVA: 0x0001805D File Offset: 0x0001625D
		public string AreaName { get; private set; }

		/// <summary>Gets the namespaces for the application.</summary>
		/// <returns>An enumerable set of namespaces for the application.</returns>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x00018066 File Offset: 0x00016266
		public ICollection<string> Namespaces
		{
			get
			{
				return this._namespaces;
			}
		}

		/// <summary>Gets a collection of defined routes for the application.</summary>
		/// <returns>A collection of defined routes for the application.</returns>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0001806E File Offset: 0x0001626E
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x00018076 File Offset: 0x00016276
		public RouteCollection Routes { get; private set; }

		/// <summary>Gets an object that contains user-defined information to pass to the area.</summary>
		/// <returns>An object that contains user-defined information to pass to the area.</returns>
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0001807F File Offset: 0x0001627F
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x00018087 File Offset: 0x00016287
		public object State { get; private set; }

		/// <summary>Maps the specified URL route and associates it with the area that is specified by the <see cref="P:System.Web.Mvc.AreaRegistrationContext.AreaName" /> property.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="name">The name of the route.</param>
		/// <param name="url">The URL pattern for the route.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="url" /> parameter is null.</exception>
		// Token: 0x060008B3 RID: 2227 RVA: 0x00018090 File Offset: 0x00016290
		public Route MapRoute(string name, string url)
		{
			return this.MapRoute(name, url, null);
		}

		/// <summary>Maps the specified URL route and associates it with the area that is specified by the <see cref="P:System.Web.Mvc.AreaRegistrationContext.AreaName" /> property, using the specified route default values.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="name">The name of the route.</param>
		/// <param name="url">The URL pattern for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="url" /> parameter is null.</exception>
		// Token: 0x060008B4 RID: 2228 RVA: 0x0001809B File Offset: 0x0001629B
		public Route MapRoute(string name, string url, object defaults)
		{
			return this.MapRoute(name, url, defaults, null);
		}

		/// <summary>Maps the specified URL route and associates it with the area that is specified by the <see cref="P:System.Web.Mvc.AreaRegistrationContext.AreaName" /> property, using the specified route default values and constraint.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="name">The name of the route.</param>
		/// <param name="url">The URL pattern for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		/// <param name="constraints">A set of expressions that specify valid values for a URL parameter.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="url" /> parameter is null.</exception>
		// Token: 0x060008B5 RID: 2229 RVA: 0x000180A7 File Offset: 0x000162A7
		public Route MapRoute(string name, string url, object defaults, object constraints)
		{
			return this.MapRoute(name, url, defaults, constraints, null);
		}

		/// <summary>Maps the specified URL route and associates it with the area that is specified by the <see cref="P:System.Web.Mvc.AreaRegistrationContext.AreaName" /> property, using the specified namespaces.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="name">The name of the route.</param>
		/// <param name="url">The URL pattern for the route.</param>
		/// <param name="namespaces">An enumerable set of namespaces for the application.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="url" /> parameter is null.</exception>
		// Token: 0x060008B6 RID: 2230 RVA: 0x000180B5 File Offset: 0x000162B5
		public Route MapRoute(string name, string url, string[] namespaces)
		{
			return this.MapRoute(name, url, null, namespaces);
		}

		/// <summary>Maps the specified URL route and associates it with the area that is specified by the <see cref="P:System.Web.Mvc.AreaRegistrationContext.AreaName" /> property, using the specified route default values and namespaces.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="name">The name of the route.</param>
		/// <param name="url">The URL pattern for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		/// <param name="namespaces">An enumerable set of namespaces for the application.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="url" /> parameter is null.</exception>
		// Token: 0x060008B7 RID: 2231 RVA: 0x000180C1 File Offset: 0x000162C1
		public Route MapRoute(string name, string url, object defaults, string[] namespaces)
		{
			return this.MapRoute(name, url, defaults, null, namespaces);
		}

		/// <summary>Maps the specified URL route and associates it with the area that is specified by the <see cref="P:System.Web.Mvc.AreaRegistrationContext.AreaName" /> property, using the specified route default values, constraints, and namespaces.</summary>
		/// <returns>A reference to the mapped route.</returns>
		/// <param name="name">The name of the route.</param>
		/// <param name="url">The URL pattern for the route.</param>
		/// <param name="defaults">An object that contains default route values.</param>
		/// <param name="constraints">A set of expressions that specify valid values for a URL parameter.</param>
		/// <param name="namespaces">An enumerable set of namespaces for the application.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="url" /> parameter is null.</exception>
		// Token: 0x060008B8 RID: 2232 RVA: 0x000180D0 File Offset: 0x000162D0
		public Route MapRoute(string name, string url, object defaults, object constraints, string[] namespaces)
		{
			if (namespaces == null && this.Namespaces != null)
			{
				namespaces = this.Namespaces.ToArray<string>();
			}
			Route route = this.Routes.MapRoute(name, url, defaults, constraints, namespaces);
			route.DataTokens["area"] = this.AreaName;
			bool flag = namespaces == null || namespaces.Length == 0;
			route.DataTokens["UseNamespaceFallback"] = flag;
			return route;
		}

		// Token: 0x04000273 RID: 627
		private readonly HashSet<string> _namespaces = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
	}
}
