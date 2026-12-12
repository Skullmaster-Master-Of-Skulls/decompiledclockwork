using System;
using System.Collections.Generic;
using System.Net.Http;

namespace System.Web.Http.Routing
{
	/// <summary>
	///   <see cref="T:System.Web.Http.Routing.IHttpRoute" /> defines the interface for a route expressing how to map an incoming <see cref="T:System.Net.Http.HttpRequestMessage" /> to a particular controller and action. </summary>
	// Token: 0x0200007F RID: 127
	public interface IHttpRoute
	{
		/// <summary> Gets the route template describing the URI pattern to match against.  </summary>
		/// <returns>The route template.</returns>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600034B RID: 843
		string RouteTemplate { get; }

		/// <summary> Gets the default values for route parameters if not provided by the incoming <see cref="T:System.Net.Http.HttpRequestMessage" />. </summary>
		/// <returns>The default values for route parameters.</returns>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600034C RID: 844
		IDictionary<string, object> Defaults { get; }

		/// <summary> Gets the constraints for the route parameters. </summary>
		/// <returns>The constraints for the route parameters.</returns>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600034D RID: 845
		IDictionary<string, object> Constraints { get; }

		/// <summary> Gets any additional data tokens not used directly to determine whether a route matches an incoming <see cref="T:System.Net.Http.HttpRequestMessage" />. </summary>
		/// <returns>The additional data tokens.</returns>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600034E RID: 846
		IDictionary<string, object> DataTokens { get; }

		/// <summary>Gets the message handler that will be the recipient of the request.</summary>
		/// <returns>The message handler.</returns>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600034F RID: 847
		HttpMessageHandler Handler { get; }

		/// <summary> Determine whether this route is a match for the incoming request by looking up the &lt;see cref="!:IRouteData" /&gt; for the route. </summary>
		/// <returns>The &lt;see cref="!:RouteData" /&gt; for a route if matches; otherwise null.</returns>
		/// <param name="virtualPathRoot">The virtual path root.</param>
		/// <param name="request">The request.</param>
		// Token: 0x06000350 RID: 848
		IHttpRouteData GetRouteData(string virtualPathRoot, HttpRequestMessage request);

		/// <summary>Gets a virtual path data based on the route and the values provided.</summary>
		/// <returns>The virtual path data.</returns>
		/// <param name="request">The request message.</param>
		/// <param name="values">The values.</param>
		// Token: 0x06000351 RID: 849
		IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, IDictionary<string, object> values);
	}
}
