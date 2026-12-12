using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace System.Web.Routing
{
	/// <summary>Provides properties and methods for defining a route and for obtaining information about the route.</summary>
	// Token: 0x02000148 RID: 328
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class Route : RouteBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.Route" /> class, by using the specified URL pattern and handler class. </summary>
		/// <param name="url">The URL pattern for the route.</param>
		/// <param name="routeHandler">The object that processes requests for the route.</param>
		// Token: 0x0600131F RID: 4895 RVA: 0x000375FF File Offset: 0x000357FF
		public Route(string url, IRouteHandler routeHandler)
		{
			this.Url = url;
			this.RouteHandler = routeHandler;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.Route" /> class, by using the specified URL pattern, default parameter values, and handler class. </summary>
		/// <param name="url">The URL pattern for the route.</param>
		/// <param name="defaults">The values to use for any parameters that are missing in the URL.</param>
		/// <param name="routeHandler">The object that processes requests for the route.</param>
		// Token: 0x06001320 RID: 4896 RVA: 0x00037615 File Offset: 0x00035815
		public Route(string url, RouteValueDictionary defaults, IRouteHandler routeHandler)
		{
			this.Url = url;
			this.Defaults = defaults;
			this.RouteHandler = routeHandler;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.Route" /> class, by using the specified URL pattern, default parameter values, constraints, and handler class. </summary>
		/// <param name="url">The URL pattern for the route.</param>
		/// <param name="defaults">The values to use if the URL does not contain all the parameters.</param>
		/// <param name="constraints">A regular expression that specifies valid values for a URL parameter.</param>
		/// <param name="routeHandler">The object that processes requests for the route.</param>
		// Token: 0x06001321 RID: 4897 RVA: 0x00037632 File Offset: 0x00035832
		public Route(string url, RouteValueDictionary defaults, RouteValueDictionary constraints, IRouteHandler routeHandler)
		{
			this.Url = url;
			this.Defaults = defaults;
			this.Constraints = constraints;
			this.RouteHandler = routeHandler;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.Route" /> class, by using the specified URL pattern, default parameter values, constraints, custom values, and handler class. </summary>
		/// <param name="url">The URL pattern for the route.</param>
		/// <param name="defaults">The values to use if the URL does not contain all the parameters.</param>
		/// <param name="constraints">A regular expression that specifies valid values for a URL parameter.</param>
		/// <param name="dataTokens">Custom values that are passed to the route handler, but which are not used to determine whether the route matches a specific URL pattern. These values are passed to the route handler, where they can be used for processing the request.</param>
		/// <param name="routeHandler">The object that processes requests for the route.</param>
		// Token: 0x06001322 RID: 4898 RVA: 0x00037657 File Offset: 0x00035857
		public Route(string url, RouteValueDictionary defaults, RouteValueDictionary constraints, RouteValueDictionary dataTokens, IRouteHandler routeHandler)
		{
			this.Url = url;
			this.Defaults = defaults;
			this.Constraints = constraints;
			this.DataTokens = dataTokens;
			this.RouteHandler = routeHandler;
		}

		/// <summary>Gets or sets a dictionary of expressions that specify valid values for a URL parameter.</summary>
		/// <returns>An object that contains the parameter names and expressions.</returns>
		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x00037684 File Offset: 0x00035884
		// (set) Token: 0x06001324 RID: 4900 RVA: 0x0003768C File Offset: 0x0003588C
		public RouteValueDictionary Constraints { get; set; }

		/// <summary>Gets or sets custom values that are passed to the route handler, but which are not used to determine whether the route matches a URL pattern.</summary>
		/// <returns>An object that contains custom values.</returns>
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x00037695 File Offset: 0x00035895
		// (set) Token: 0x06001326 RID: 4902 RVA: 0x0003769D File Offset: 0x0003589D
		public RouteValueDictionary DataTokens { get; set; }

		/// <summary>Gets or sets the values to use if the URL does not contain all the parameters.</summary>
		/// <returns>An object that contains the parameter names and default values.</returns>
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x000376A6 File Offset: 0x000358A6
		// (set) Token: 0x06001328 RID: 4904 RVA: 0x000376AE File Offset: 0x000358AE
		public RouteValueDictionary Defaults { get; set; }

		/// <summary>Gets or sets the object that processes requests for the route.</summary>
		/// <returns>The object that processes the request.</returns>
		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x000376B7 File Offset: 0x000358B7
		// (set) Token: 0x0600132A RID: 4906 RVA: 0x000376BF File Offset: 0x000358BF
		public IRouteHandler RouteHandler { get; set; }

		/// <summary>Gets or sets the URL pattern for the route.</summary>
		/// <returns>The pattern for matching the route to a URL.</returns>
		/// <exception cref="T:System.ArgumentException">Any of the following:The value starts with ~ or /.The value contains a ? character.The catch-all parameter is not last.</exception>
		/// <exception cref="T:System.Exception">URL segments are not separated by a delimiter or a literal constant.</exception>
		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x000376C8 File Offset: 0x000358C8
		// (set) Token: 0x0600132C RID: 4908 RVA: 0x000376D9 File Offset: 0x000358D9
		public string Url
		{
			get
			{
				return this._url ?? string.Empty;
			}
			set
			{
				this._parsedRoute = RouteParser.Parse(value);
				this._url = value;
			}
		}

		/// <summary>Returns information about the requested route.</summary>
		/// <param name="httpContext">An object that encapsulates information about the HTTP request.</param>
		/// <returns>An object that contains the values from the route definition.</returns>
		// Token: 0x0600132D RID: 4909 RVA: 0x000376F0 File Offset: 0x000358F0
		public override RouteData GetRouteData(HttpContextBase httpContext)
		{
			string text = httpContext.Request.AppRelativeCurrentExecutionFilePath.Substring(2) + httpContext.Request.PathInfo;
			RouteValueDictionary routeValueDictionary = this._parsedRoute.Match(text, this.Defaults);
			if (routeValueDictionary == null)
			{
				return null;
			}
			RouteData routeData = new RouteData(this, this.RouteHandler);
			if (!this.ProcessConstraints(httpContext, routeValueDictionary, RouteDirection.IncomingRequest))
			{
				return null;
			}
			foreach (KeyValuePair<string, object> keyValuePair in routeValueDictionary)
			{
				routeData.Values.Add(keyValuePair.Key, keyValuePair.Value);
			}
			if (this.DataTokens != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair2 in this.DataTokens)
				{
					routeData.DataTokens[keyValuePair2.Key] = keyValuePair2.Value;
				}
			}
			return routeData;
		}

		/// <summary>Returns information about the URL that is associated with the route.</summary>
		/// <param name="requestContext">An object that encapsulates information about the requested route.</param>
		/// <param name="values">An object that contains the parameters for a route.</param>
		/// <returns>An object that contains information about the URL that is associated with the route.</returns>
		// Token: 0x0600132E RID: 4910 RVA: 0x00037804 File Offset: 0x00035A04
		public override VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary values)
		{
			BoundUrl boundUrl = this._parsedRoute.Bind(requestContext.RouteData.Values, values, this.Defaults, this.Constraints);
			if (boundUrl == null)
			{
				return null;
			}
			if (!this.ProcessConstraints(requestContext.HttpContext, boundUrl.Values, RouteDirection.UrlGeneration))
			{
				return null;
			}
			VirtualPathData virtualPathData = new VirtualPathData(this, boundUrl.Url);
			if (this.DataTokens != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in this.DataTokens)
				{
					virtualPathData.DataTokens[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			return virtualPathData;
		}

		/// <summary>Determines whether a parameter value matches the constraint for that parameter.</summary>
		/// <param name="httpContext">An object that encapsulates information about the HTTP request.</param>
		/// <param name="constraint">The regular expression or object to use to test <paramref name="parameterName" />.</param>
		/// <param name="parameterName">The name of the parameter to test.</param>
		/// <param name="values">The values to test.</param>
		/// <param name="routeDirection">A value that specifies whether URL routing is processing an incoming request or constructing a URL.</param>
		/// <returns>
		///     <see langword="true" /> if the parameter value matches the constraint; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="constraint" /> is not a string that contains a regular expression.</exception>
		// Token: 0x0600132F RID: 4911 RVA: 0x000378C0 File Offset: 0x00035AC0
		protected virtual bool ProcessConstraint(HttpContextBase httpContext, object constraint, string parameterName, RouteValueDictionary values, RouteDirection routeDirection)
		{
			IRouteConstraint routeConstraint = constraint as IRouteConstraint;
			if (routeConstraint != null)
			{
				return routeConstraint.Match(httpContext, this, parameterName, values, routeDirection);
			}
			string text = constraint as string;
			if (text == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("Route_ValidationMustBeStringOrCustomConstraint"), new object[] { parameterName, this.Url }));
			}
			object obj;
			values.TryGetValue(parameterName, out obj);
			string text2 = Convert.ToString(obj, CultureInfo.InvariantCulture);
			string text3 = "^(" + text + ")$";
			return Regex.IsMatch(text2, text3, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x00037954 File Offset: 0x00035B54
		private bool ProcessConstraints(HttpContextBase httpContext, RouteValueDictionary values, RouteDirection routeDirection)
		{
			if (this.Constraints != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in this.Constraints)
				{
					if (!this.ProcessConstraint(httpContext, keyValuePair.Value, keyValuePair.Key, values, routeDirection))
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x040014C9 RID: 5321
		private const string HttpMethodParameterName = "httpMethod";

		// Token: 0x040014CA RID: 5322
		private string _url;

		// Token: 0x040014CB RID: 5323
		private ParsedRoute _parsedRoute;
	}
}
