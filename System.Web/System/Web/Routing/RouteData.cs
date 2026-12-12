using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	/// <summary>Encapsulates information about a route.</summary>
	// Token: 0x0200014B RID: 331
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class RouteData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.RouteData" /> class. </summary>
		// Token: 0x06001356 RID: 4950 RVA: 0x000380C4 File Offset: 0x000362C4
		public RouteData()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.RouteData" /> class by using the specified route and route handler. </summary>
		/// <param name="route">An object that defines the route.</param>
		/// <param name="routeHandler">An object that processes the request.</param>
		// Token: 0x06001357 RID: 4951 RVA: 0x000380E2 File Offset: 0x000362E2
		public RouteData(RouteBase route, IRouteHandler routeHandler)
		{
			this.Route = route;
			this.RouteHandler = routeHandler;
		}

		/// <summary>Gets a collection of custom values that are passed to the route handler but are not used when ASP.NET routing determines whether the route matches a request.</summary>
		/// <returns>An object that contains custom values.</returns>
		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001358 RID: 4952 RVA: 0x0003810E File Offset: 0x0003630E
		public RouteValueDictionary DataTokens
		{
			get
			{
				return this._dataTokens;
			}
		}

		/// <summary>Gets or sets the object that represents a route.</summary>
		/// <returns>An object that represents the route definition.</returns>
		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x00038116 File Offset: 0x00036316
		// (set) Token: 0x0600135A RID: 4954 RVA: 0x0003811E File Offset: 0x0003631E
		public RouteBase Route { get; set; }

		/// <summary>Gets or sets the object that processes a requested route.</summary>
		/// <returns>An object that processes the route request.</returns>
		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x00038127 File Offset: 0x00036327
		// (set) Token: 0x0600135C RID: 4956 RVA: 0x0003812F File Offset: 0x0003632F
		public IRouteHandler RouteHandler
		{
			get
			{
				return this._routeHandler;
			}
			set
			{
				this._routeHandler = value;
			}
		}

		/// <summary>Gets a collection of URL parameter values and default values for the route.</summary>
		/// <returns>An object that contains values that are parsed from the URL and from default values.</returns>
		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x00038138 File Offset: 0x00036338
		public RouteValueDictionary Values
		{
			get
			{
				return this._values;
			}
		}

		/// <summary>Retrieves the value with the specified identifier.</summary>
		/// <param name="valueName">The key of the value to retrieve.</param>
		/// <returns>The element in the <see cref="P:System.Web.Routing.RouteData.Values" /> property whose key matches <paramref name="valueName" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">A value does not exist for <paramref name="valueName" />.</exception>
		// Token: 0x0600135E RID: 4958 RVA: 0x00038140 File Offset: 0x00036340
		public string GetRequiredString(string valueName)
		{
			object obj;
			if (this.Values.TryGetValue(valueName, out obj))
			{
				string text = obj as string;
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("RouteData_RequiredValue"), new object[] { valueName }));
		}

		// Token: 0x040014D7 RID: 5335
		private IRouteHandler _routeHandler;

		// Token: 0x040014D8 RID: 5336
		private RouteValueDictionary _values = new RouteValueDictionary();

		// Token: 0x040014D9 RID: 5337
		private RouteValueDictionary _dataTokens = new RouteValueDictionary();
	}
}
