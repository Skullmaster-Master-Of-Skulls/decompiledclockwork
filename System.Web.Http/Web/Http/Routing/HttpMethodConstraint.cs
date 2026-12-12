using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;

namespace System.Web.Http.Routing
{
	/// <summary>Enables you to define which HTTP verbs are allowed when ASP.NET routing determines whether a URL matches a route.</summary>
	// Token: 0x02000105 RID: 261
	public class HttpMethodConstraint : IHttpRouteConstraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Routing.HttpMethodConstraint" /> class by using the HTTP verbs that are allowed for the route.</summary>
		/// <param name="allowedMethods">The HTTP verbs that are valid for the route.</param>
		// Token: 0x0600065B RID: 1627 RVA: 0x00014D5A File Offset: 0x00012F5A
		public HttpMethodConstraint(params HttpMethod[] allowedMethods)
		{
			if (allowedMethods == null)
			{
				throw Error.ArgumentNull("allowedMethods");
			}
			this.AllowedMethods = new Collection<HttpMethod>(allowedMethods);
		}

		/// <summary>Gets or sets the collection of allowed HTTP verbs for the route.</summary>
		/// <returns>A collection of allowed HTTP verbs for the route.</returns>
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00014D7C File Offset: 0x00012F7C
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00014D84 File Offset: 0x00012F84
		public Collection<HttpMethod> AllowedMethods { get; private set; }

		/// <summary>Determines whether the request was made with an HTTP verb that is one of the allowed verbs for the route.</summary>
		/// <returns>When ASP.NET routing is processing a request, true if the request was made by using an allowed HTTP verb; otherwise, false. When ASP.NET routing is constructing a URL, true if the supplied values contain an HTTP verb that matches one of the allowed HTTP verbs; otherwise, false. The default is true.</returns>
		/// <param name="request">The request that is being checked to determine whether it matches the URL.</param>
		/// <param name="route">The object that is being checked to determine whether it matches the URL.</param>
		/// <param name="parameterName">The name of the parameter that is being checked.</param>
		/// <param name="values">An object that contains the parameters for a route.</param>
		/// <param name="routeDirection">An object that indicates whether the constraint check is being performed when an incoming request is processed or when a URL is generated.</param>
		// Token: 0x0600065E RID: 1630 RVA: 0x00014D90 File Offset: 0x00012F90
		protected virtual bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			if (parameterName == null)
			{
				throw Error.ArgumentNull("parameterName");
			}
			if (values == null)
			{
				throw Error.ArgumentNull("values");
			}
			switch (routeDirection)
			{
			case HttpRouteDirection.UriResolution:
				return this.AllowedMethods.Contains(request.Method);
			case HttpRouteDirection.UriGeneration:
			{
				HttpMethod httpMethod;
				return !values.TryGetValue<HttpMethod>(parameterName, out httpMethod) || this.AllowedMethods.Contains(httpMethod);
			}
			default:
				throw Error.InvalidEnumArgument(string.Empty, (int)routeDirection, typeof(HttpRouteDirection));
			}
		}

		/// <summary>Determines whether the request was made with an HTTP verb that is one of the allowed verbs for the route.</summary>
		/// <returns>When ASP.NET routing is processing a request, true if the request was made by using an allowed HTTP verb; otherwise, false. When ASP.NET routing is constructing a URL, true if the supplied values contain an HTTP verb that matches one of the allowed HTTP verbs; otherwise, false. The default is true.</returns>
		/// <param name="request">The request that is being checked to determine whether it matches the URL.</param>
		/// <param name="route">The object that is being checked to determine whether it matches the URL.</param>
		/// <param name="parameterName">The name of the parameter that is being checked.</param>
		/// <param name="values">An object that contains the parameters for a route.</param>
		/// <param name="routeDirection">An object that indicates whether the constraint check is being performed when an incoming request is processed or when a URL is generated.</param>
		// Token: 0x0600065F RID: 1631 RVA: 0x00014E2C File Offset: 0x0001302C
		bool IHttpRouteConstraint.Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
		{
			return this.Match(request, route, parameterName, values, routeDirection);
		}
	}
}
