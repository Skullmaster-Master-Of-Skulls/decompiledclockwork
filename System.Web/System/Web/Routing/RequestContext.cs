using System;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	/// <summary>Encapsulates information about an HTTP request that matches a defined route.</summary>
	// Token: 0x02000147 RID: 327
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class RequestContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.RequestContext" /> class.</summary>
		// Token: 0x06001319 RID: 4889 RVA: 0x000030B5 File Offset: 0x000012B5
		public RequestContext()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.RequestContext" /> class. </summary>
		/// <param name="httpContext">An object that contains information about the HTTP request.</param>
		/// <param name="routeData">An object that contains information about the route that matched the current request.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="httpContext" /> or <paramref name="routeData" /> is <see langword="null" />.</exception>
		// Token: 0x0600131A RID: 4890 RVA: 0x000375AB File Offset: 0x000357AB
		public RequestContext(HttpContextBase httpContext, RouteData routeData)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			if (routeData == null)
			{
				throw new ArgumentNullException("routeData");
			}
			this.HttpContext = httpContext;
			this.RouteData = routeData;
		}

		/// <summary>Gets information about the HTTP request.</summary>
		/// <returns>An object that contains information about the HTTP request.</returns>
		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x000375DD File Offset: 0x000357DD
		// (set) Token: 0x0600131C RID: 4892 RVA: 0x000375E5 File Offset: 0x000357E5
		public virtual HttpContextBase HttpContext { get; set; }

		/// <summary>Gets information about the requested route.</summary>
		/// <returns>An object that contains information about the requested route.</returns>
		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x000375EE File Offset: 0x000357EE
		// (set) Token: 0x0600131E RID: 4894 RVA: 0x000375F6 File Offset: 0x000357F6
		public virtual RouteData RouteData { get; set; }
	}
}
