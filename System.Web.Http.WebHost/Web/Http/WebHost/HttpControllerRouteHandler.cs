using System;
using System.Web.Routing;

namespace System.Web.Http.WebHost
{
	/// <summary> A <see cref="T:System.Web.Routing.IRouteHandler" /> that returns instances of <see cref="T:System.Web.Http.WebHost.HttpControllerHandler" /> that can pass requests to a given <see cref="T:System.Web.Http.HttpServer" /> instance. </summary>
	// Token: 0x02000027 RID: 39
	public class HttpControllerRouteHandler : IRouteHandler
	{
		/// <summary> Initializes a new instance of the <see cref="T:System.Web.Http.WebHost.HttpControllerRouteHandler" /> class. </summary>
		// Token: 0x0600011A RID: 282 RVA: 0x00006B75 File Offset: 0x00004D75
		protected HttpControllerRouteHandler()
		{
		}

		/// <summary> Gets the singleton <see cref="T:System.Web.Http.WebHost.HttpControllerRouteHandler" /> instance. </summary>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00006B7D File Offset: 0x00004D7D
		public static HttpControllerRouteHandler Instance
		{
			get
			{
				return HttpControllerRouteHandler._instance.Value;
			}
		}

		/// <summary> Provides the object that processes the request. </summary>
		/// <returns> An object that processes the request. </returns>
		/// <param name="requestContext">An object that encapsulates information about the request.</param>
		// Token: 0x0600011C RID: 284 RVA: 0x00006B89 File Offset: 0x00004D89
		IHttpHandler IRouteHandler.GetHttpHandler(RequestContext requestContext)
		{
			return this.GetHttpHandler(requestContext);
		}

		/// <summary> Provides the object that processes the request. </summary>
		/// <returns> An object that processes the request. </returns>
		/// <param name="requestContext">An object that encapsulates information about the request.</param>
		// Token: 0x0600011D RID: 285 RVA: 0x00006B92 File Offset: 0x00004D92
		protected virtual IHttpHandler GetHttpHandler(RequestContext requestContext)
		{
			return new HttpControllerHandler(requestContext.RouteData);
		}

		// Token: 0x0400004C RID: 76
		private static readonly Lazy<HttpControllerRouteHandler> _instance = new Lazy<HttpControllerRouteHandler>(() => new HttpControllerRouteHandler(), true);
	}
}
